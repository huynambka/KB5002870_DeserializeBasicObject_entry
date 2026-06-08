using System;

namespace Microsoft.Office.Server.Utilities.Win32;

internal sealed class RegistryValueNotFoundException : ArgumentException
{
	internal RegistryValueNotFoundException(Exception innerException)
		: base("The specified name is not a valid reference to a registry value.", innerException)
	{
	}
}
