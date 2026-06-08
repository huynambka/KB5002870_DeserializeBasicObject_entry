using System;

namespace Microsoft.Office.SecureStoreService.Server;

internal static class ArgumentValidator
{
	internal static void Validate<T1>(T1 argument, string argumentName)
	{
		if (argument == null)
		{
			throw new ArgumentNullException(argumentName);
		}
		if (argument.GetType() == typeof(string) && string.IsNullOrEmpty((argument as string).Trim()))
		{
			throw new ArgumentNullException(argumentName);
		}
	}
}
