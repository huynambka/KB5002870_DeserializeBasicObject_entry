using System;

namespace Microsoft.Office.Server.Utilities.Win32;

internal sealed class RegistryKeyNotFoundException : ArgumentException
{
	internal RegistryKeyNotFoundException(Exception innerException)
		: base("The specified subkey is not a valid reference to a registry key.", innerException)
	{
	}
}
