using System.Text.Json;

namespace BackgroundCopier;



public record ImageInfo {

	public required string FilePath { get; init; }

	public required string Location { get; init; }

}

public record RegistryKeyValueNameNotFound(
	string KeyPath,
	string ValueName
);

public record JsonPropertyNotFount(
	JsonElement JsonElement,
	string MissingPropertyName
);

public record JsonPropertyEmpty(
	JsonElement JsonElement
);

public union ImageInfoResult(
	List<ImageInfo>,
	GetValueError,
	RegistryKeyValueNameNotFound,
	JsonPropertyNotFount,
	JsonPropertyEmpty
);



// Desktop Background:
// Get package names from C:\Users\Andrew\AppData\Local\Packages\MicrosoftWindows.Client.CBS_cw5n1h2txyewy\LocalCache\Microsoft\IrisService subfolders
// Look up folders in Computer\HKEY_CURRENT_USER\Software\Microsoft\Windows\CurrentVersion\IrisService\Cache
// Get metadata from RawJson value

// Lock Screen Background:
// Look at all files in C:\Users\Andrew\AppData\Local\Packages\Microsoft.Windows.ContentDeliveryManager_cw5n1h2txyewy\LocalState\TargetedContentCache\v3\338387
// Get read the metadata and the name of the corresponding image file from them
// Assume the other three images in /assets will get cycles through later

// This data also appears to be available in C:\Users\Andrew\AppData\Local\Packages\Microsoft.Windows.ContentDeliveryManager_cw5n1h2txyewy\LocalState\ContentManagementSDK\Creatives\338387
// It sometimes contains information for the other three images, but that info can be incomplete.


public static class SpotlightExtractor {

	public static List<ImageInfo> GetLockScreenBackgrounds() {

		string root = Path.Combine(
			Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData),
			@"Packages\Microsoft.Windows.ContentDeliveryManager_cw5n1h2txyewy\LocalState"
		);

		List<ImageInfo> images = [];

		string cacheDirectory = Path.Combine(root, @"TargetedContentCache\v3\338387");
		string[] cacheFiles = Directory.GetFiles(cacheDirectory, "*", SearchOption.AllDirectories);

		foreach (string cacheFile in cacheFiles) {

			string fileText = File.ReadAllText(cacheFile);
			using JsonDocument document = JsonDocument.Parse(fileText);

			JsonElement properties = document.RootElement.GetProperty("properties");

			string landscapeImagePath = properties
				.GetProperty("landscapeImage")
				.GetProperty("image")
				.GetString()!;

			JsonElement itemsArray = document.RootElement.GetProperty("items");
			JsonElement firstItem = itemsArray.EnumerateArray().First();
			JsonElement imageLocation = firstItem.GetProperty("properties").GetProperty("description").GetProperty("text");

			images.Add(new() { FilePath = landscapeImagePath, Location = imageLocation.GetRawText() });
		}

		return images;
	}

	public static List<ImageInfo> GetDesktopBackgrounds() {

		List<ImageInfo> images = [];

		const string basePath = @"HKEY_CURRENT_USER\Software\Microsoft\Windows\CurrentVersion\IrisService\Cache\";
		const string valueName = "RawJson";
		string defaultValue = string.Empty;

		string[] irisServicePackages = GetIrisServicePackages();

		foreach (string irisServicePackage in irisServicePackages) {

			string keyPath = basePath + irisServicePackage;

			GetValueResult<string> result = RegistryUtility.GetValue(keyPath, valueName, defaultValue);

			string text = null!;
			switch (result) {
				case GetValueError getValueError:
					Console.WriteLine($"error getting value from registry {keyPath}, {keyPath}");
					continue;
				case string resultText:
					text = resultText;
					break;
			}

			using JsonDocument json = JsonDocument.Parse(text);

			if (!json.RootElement.TryGetProperty("batchrsp", out JsonElement batchRsp)) {
				Console.WriteLine("Error getting value 'batchrsp' from json");
				continue;
			}

			if (!batchRsp.TryGetProperty("items", out JsonElement items)) {
				Console.WriteLine("Error getting value 'items' from json");
				continue;
			}

			foreach (JsonElement arrayElement in items.EnumerateArray()) {

				if (!arrayElement.TryGetProperty("item", out JsonElement item)) {
					Console.WriteLine("Error getting value 'item' from json");
					continue;
				}

				string? itemText = item.GetString();
				if (string.IsNullOrWhiteSpace(itemText)) {
					Console.WriteLine("Error: 'item' is empty");
					continue;
				}

				JsonDocument itemDocument = JsonDocument.Parse(itemText);

				if (!itemDocument.RootElement.TryGetProperty("ad", out JsonElement ad)) {
					Console.WriteLine("Error getting value 'ad' from json");
					continue;
				}

				// Get file path.
				if (!ad.TryGetProperty("landscapeImage", out JsonElement landscapeImage)) {
					Console.WriteLine("Error getting value 'landscapeImage' from json");
					continue;
				}

				if (!landscapeImage.TryGetProperty("asset", out JsonElement asset)) {
					Console.WriteLine("Error getting value 'asset' from json");
					continue;
				}

				string? filePath = asset.GetString();
				if (string.IsNullOrWhiteSpace(filePath)) {
					Console.WriteLine("Error: 'asset' is empty");
					continue;
				}

				// Get image location.
				if (!ad.TryGetProperty("iconHoverText", out JsonElement hoverText)) {
					Console.WriteLine("Error getting value 'iconHoverText' from json");
					continue;
				}

				string? hoverTextString = hoverText.GetString();
				if (string.IsNullOrWhiteSpace(hoverTextString)) {
					Console.WriteLine("Error: 'iconHoverText' is empty");
					continue;
				}

				string location = hoverTextString.Split("\r\n")[0].Trim();

				images.Add(new() { FilePath = filePath, Location = location });
			}
		}

		return images;
	}

	private static string[] GetIrisServicePackages() {

		string irisServiceFolder = Path.Combine(
			Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData),
			@"Packages\MicrosoftWindows.Client.CBS_cw5n1h2txyewy\LocalCache\Microsoft\IrisService"
		);

		string[] irisServiceDirectories = new DirectoryInfo(irisServiceFolder)
			.GetDirectories()
			.Select(d => d.Name)
			.ToArray();

		return irisServiceDirectories;
	}

}