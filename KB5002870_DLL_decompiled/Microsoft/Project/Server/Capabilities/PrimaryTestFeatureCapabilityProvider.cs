using System;
using Microsoft.Win32;

namespace Microsoft.Project.Server.Capabilities;

internal sealed class PrimaryTestFeatureCapabilityProvider : TestFeatureCapabilityProvider
{
	internal const string CapabilityName = "PrimaryTestFeatureCapabilityProvider";

	internal const string RegKeyValueName = "PrimaryCapabilitySitesTestHook";

	internal static readonly Guid CapabilityId = new Guid("11111111-1111-1111-1111-111111111111");

	internal static DateTime LastRegKeyRecalculate = DateTime.MinValue;

	private static string keyValueCached = null;

	protected internal override string GetCapabilityName()
	{
		return "PrimaryTestFeatureCapabilityProvider";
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
				keyValueCached = (string)registryKey.GetValue("PrimaryCapabilitySitesTestHook");
			}
		}
		return keyValueCached;
	}
}
