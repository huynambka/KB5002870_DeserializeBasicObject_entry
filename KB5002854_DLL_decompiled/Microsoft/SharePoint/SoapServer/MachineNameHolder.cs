using System;

namespace Microsoft.SharePoint.SoapServer;

internal static class MachineNameHolder
{
	private static string _name = Environment.MachineName;

	internal static string Name => _name;
}
