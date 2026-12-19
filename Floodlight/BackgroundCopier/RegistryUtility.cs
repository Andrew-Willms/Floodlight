using System.Security;
using Microsoft.Win32;

namespace BackgroundCopier;



public record UnexpectedException(
	Exception Exception
);

public record RegistryKeyNotFound(
	string KeyPath
);

public record RegistryKeyValueHasWrongType(
	string KeyPath,
	string ValueName,
	Type ExpectedType,
	Type ActualType
);

public union GetValueError(
	SecurityException,
	IOException,
	ArgumentException,
	UnexpectedException,
	RegistryKeyNotFound,
	RegistryKeyValueHasWrongType
);



// TODO: Autogenerate the implicit conversions.
public union GetValueResult<T>(
	T,
	GetValueError
) {

	public static implicit operator GetValueResult<T>(SecurityException securityException) {
		return new GetValueError(securityException);
	}

	public static implicit operator GetValueResult<T>(IOException ioException) {
		return new GetValueError(ioException);
	}

	public static implicit operator GetValueResult<T>(ArgumentException argumentException) {
		return new GetValueError(argumentException);
	}

	public static implicit operator GetValueResult<T>(UnexpectedException unexpectedException) {
		return new GetValueError(unexpectedException);
	}

	public static implicit operator GetValueResult<T>(RegistryKeyNotFound registryKeyNotFound) {
		return new GetValueError(registryKeyNotFound);
	}

	public static implicit operator GetValueResult<T>(RegistryKeyValueHasWrongType registryKeyValueHasWrongType) {
		return new GetValueError(registryKeyValueHasWrongType);
	}

}



public static class RegistryUtility {

	public static GetValueResult<T> GetValue<T>(string keyPath, string valueName, T defaultValue) {

		object? result;
		try {
			result = Registry.GetValue(keyPath, valueName, defaultValue);

		} catch (SecurityException exception) {
			return exception;

		} catch (IOException exception) {
			return exception;

		} catch (ArgumentException exception) {
			return exception;

		} catch (Exception exception) {
			return new UnexpectedException(exception);
		}

		if (result is null) {
			return new RegistryKeyNotFound(keyPath);
		}

		if (result is not T value) {
			return new RegistryKeyValueHasWrongType(keyPath, valueName, typeof(string), result.GetType());
		}

		return value;
	}

}