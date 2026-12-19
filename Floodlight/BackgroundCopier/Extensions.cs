using System.Diagnostics.CodeAnalysis;
using System.Drawing;

namespace BackgroundCopier;



public static class Extensions {

	extension(Image) {

		public static bool TryFromFile(string filePath, [NotNullWhen(true)] out Image? image, [NotNullWhen(false)] out Exception? error) {

			try {
				image = Image.FromFile(filePath);
				error = null;
				return true;

			} catch (Exception exception) {
				image = null;
				error = exception;
				return false;
			}
		}

	}

	extension(File) {

		public static bool TryCopy(string sourcePath, string destinationPath, [NotNullWhen(false)] out Exception? error, bool overwrite = false) {

			try {
				File.Copy(sourcePath, destinationPath, overwrite);
				error = null;
				return true;

			} catch (Exception exception) {
				error = exception;
				return false;
			}
		}

	}
	extension(Directory) {

		public static bool TryGetFiles(string path, [NotNullWhen(true)] out string[]? files, [NotNullWhen(false)] out Exception? error) {

			try {
				files = Directory.GetFiles(path);
				error = null;
				return true;

			} catch (Exception exception) {
				files = null;
				error = exception;
				return false;
			}
		}

	}

}