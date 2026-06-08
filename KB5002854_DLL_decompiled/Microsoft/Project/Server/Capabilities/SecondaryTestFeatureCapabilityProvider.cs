using System;
using Microsoft.Win32;

namespace Microsoft.Project.Server.Capabilities;

internal sealed class SecondaryTestFeatureCapabilityProvider : TestFeatureCapabilityProvider
{
	internal const string CapabilityName = "SecondaryTestFeatureCapabilityProvider";

	internal const string RegKeyValueName = "SecondaryCapabilitySitesTestHook";

	internal static readonly Guid CapabilityId = new Guid("22222222-2222-2222-2222-222222222222");

	internal static DateTime LastRegKeyRecalculate = DateTime.MinValue;

	private static string keyValueCached = null;

	protected internal override string GetCapabilityName()
	{
		return "SecondaryTestFeatureCapabilityProvider";
	}

	protected internal override Guid GetCapabilityId()
	{
		return CapabilityId;
	}

	protected internal override string GetKeyValue()
	{
		if (LastRegKeyRecalculate < DateTime.UtcNow.Subtract(TimeSpan.FromSeconds(3.0)))
		{
			LastRegKeyRecalculate = DateTime.UtcNow;
			keyValueCached = null;
			bool writable = false;
			using RegistryKey registryKey = Registry.LocalMachine.OpenSubKey("SOFTWARE\\Microsoft\\Shared Tools\\Web Server Extensions\\16.0", writable);
			if (registryKey != null)
			{
				keyValueCached = (string)registryKey.GetValue("SecondaryCapabilitySitesTestHook");
			}
		}
		return keyValueCached;
	}
}
