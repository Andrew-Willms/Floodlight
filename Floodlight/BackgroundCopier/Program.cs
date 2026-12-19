using BackgroundCopier;



string userFolder = Environment.GetFolderPath(Environment.SpecialFolder.UserProfile);
string downloadsFolder = Path.Combine(userFolder, "Downloads");



// Copy desktop background
//string themesFolder = Path.Combine(userFolder, "AppData", "Roaming", "Microsoft", "Windows", "Themes");
//string desktopBackgroundSource = Path.Combine(themesFolder, "TranscodedWallpaper");
//string desktopBackgroundDestination = Path.Combine(downloadsFolder, "Desktop Background.png");

//if (!File.TryCopy(desktopBackgroundSource, desktopBackgroundDestination, out Exception? error1, overwrite: true)) {
//	Console.WriteLine($"Error copying file:\r\n{error1.Message}");
//}



// Copy lockscreen background
//string assetsFolder = Path.Combine(userFolder, "AppData", "Local", "Packages", "Microsoft.Windows.ContentDeliveryManager_cw5n1h2txyewy", "LocalState", "Assets");
//if (!Directory.TryGetFiles(assetsFolder, out string[]? assetFiles, out Exception? error4)) {
//	Console.WriteLine($"Error getting files from directory:\r\n{error4.Message}");
//	return;
//}

//foreach (string assetFile in assetFiles) {

//	if (!Image.TryFromFile(assetFile, out Image? image, out Exception? error2)) {
//		Console.WriteLine($"Error parsing image file:\r\n{error2.Message}");
//		continue;
//	}

//	if (image.Height > image.Width) {
//		continue;
//	}

//	string destinationFile = Path.Combine(downloadsFolder, $"{Path.GetFileName(assetFile)}.png");

//	if (!File.TryCopy(assetFile, destinationFile, out Exception? error3, overwrite: true)) {
//		Console.WriteLine($"Error copying file:\r\n{error3.Message}");
//	}
//}

List<ImageInfo> desktopBackgrounds = SpotlightExtractor.GetDesktopBackgrounds();

foreach (ImageInfo desktopBackground in desktopBackgrounds) {

	string destinationFile = Path.Combine(downloadsFolder, $"{desktopBackground.Location.Replace("\"", "")}.jpg");

	if (!File.TryCopy(desktopBackground.FilePath, destinationFile, out Exception? error3, overwrite: true)) {
		Console.WriteLine($"Error copying file:\r\n{error3.Message}");
	}

}

List<ImageInfo> lockscreenImages = SpotlightExtractor.GetLockScreenBackgrounds();

foreach (ImageInfo lockscreenImage in lockscreenImages) {

	string destinationFile = Path.Combine(downloadsFolder, $"{lockscreenImage.Location.Replace("\"", "")}.jpg");

	if (!File.TryCopy(lockscreenImage.FilePath, destinationFile, out Exception? error3, overwrite: true)) {
		Console.WriteLine($"Error copying file:\r\n{error3.Message}");
	}

}

