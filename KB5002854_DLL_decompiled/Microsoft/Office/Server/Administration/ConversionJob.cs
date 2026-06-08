using System;
using System.Runtime.InteropServices;
using Microsoft.SharePoint.Administration;
using Microsoft.Win32;

namespace Microsoft.Office.Server.Administration;

[Guid("97B5A57E-419D-4EFF-8F95-36CBBEB7BDE9")]
internal abstract class ConversionJob : SPServiceJobDefinition
{
	[Persisted]
	protected Guid m_FromProduct;

	[Persisted]
	protected Guid m_ToProduct;

	internal Guid FromProduct
	{
		get
		{
			return m_FromProduct;
		}
		set
		{
			m_FromProduct = value;
		}
	}

	internal Guid ToProduct
	{
		get
		{
			return m_ToProduct;
		}
		set
		{
			m_ToProduct = value;
		}
	}

	internal ConversionJob()
	{
	}

	internal ConversionJob(string name, SPService service)
		: base(name, service)
	{
	}

	internal virtual void ConvertLicenseState()
	{
		bool flag = false;
		if (FromProduct == SetupLicensingConstants.Acid.ProjectServerTrial && ToProduct == SetupLicensingConstants.Acid.ProjectServer)
		{
			flag = true;
		}
		using RegistryKey registryKey = Registry.LocalMachine.OpenSubKey("SOFTWARE\\Microsoft\\Shared Tools\\Web Server Extensions\\16.0\\WSS\\InstalledProducts", writable: true);
		string[] valueNames = registryKey.GetValueNames();
		string[] array = valueNames;
		foreach (string name in array)
		{
			string text = registryKey.GetValue(name, string.Empty).ToString();
			if (text.Equals(FromProduct.ToString(), StringComparison.OrdinalIgnoreCase))
			{
				registryKey.SetValue(name, ToProduct.ToString().ToUpperInvariant(), RegistryValueKind.String);
			}
			else if (flag && text.Equals(SetupLicensingConstants.Acid.OfficeServerPremiumTrial.ToString(), StringComparison.OrdinalIgnoreCase))
			{
				registryKey.SetValue(name, SetupLicensingConstants.Acid.OfficeServerPremium.ToString().ToUpperInvariant(), RegistryValueKind.String);
			}
		}
	}

	public override void Execute(SPJobState jobState)
	{
		if (jobState == null)
		{
			throw new ArgumentNullException("jobState");
		}
		ConvertLicenseState();
	}
}
