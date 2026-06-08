using System;
using System.Runtime.InteropServices;
using System.Security.Permissions;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.Administration;

[Guid("F2A13CD8-B539-44D8-A0D4-A2CDC4B6E1B0")]
[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public sealed class SPFarmConfigurationWizardSettings : SPPersistedObject
{
	[Persisted]
	private Guid m_DefaultWebApplicationId;

	public static SPFarmConfigurationWizardSettings Local => SPFarm.Local.GetObject(SPConstants.AdminObjectName, SPFarm.Local.Id, typeof(SPFarmConfigurationWizardSettings)) as SPFarmConfigurationWizardSettings;

	public SPWebApplication DefaultWebApplication
	{
		get
		{
			SPWebApplication sPWebApplication = null;
			if (Guid.Empty != m_DefaultWebApplicationId)
			{
				sPWebApplication = SPFarm.Local.GetObject(m_DefaultWebApplicationId) as SPWebApplication;
			}
			if (null == sPWebApplication)
			{
				foreach (SPWebApplication webApplication in SPWebService.ContentService.WebApplications)
				{
					Uri responseUri = webApplication.GetResponseUri(SPUrlZone.Default);
					if (responseUri.Port == 80)
					{
						sPWebApplication = webApplication;
						break;
					}
				}
			}
			return sPWebApplication;
		}
		internal set
		{
			if (null == value)
			{
				throw new ArgumentNullException();
			}
			m_DefaultWebApplicationId = value.Id;
		}
	}

	public SPFarmConfigurationWizardSettings()
	{
	}

	private SPFarmConfigurationWizardSettings(string name, SPFarm parent)
		: base(name, parent)
	{
	}

	internal static SPFarmConfigurationWizardSettings Create(SPFarm farm)
	{
		if (null == farm)
		{
			throw new SPException(SPResource.GetString("NoFarmObject"));
		}
		SPFarmConfigurationWizardSettings sPFarmConfigurationWizardSettings = farm.GetObject(SPConstants.AdminObjectName, farm.Id, typeof(SPFarmConfigurationWizardSettings)) as SPFarmConfigurationWizardSettings;
		if (null == sPFarmConfigurationWizardSettings)
		{
			sPFarmConfigurationWizardSettings = new SPFarmConfigurationWizardSettings(SPConstants.AdminObjectName, farm);
			sPFarmConfigurationWizardSettings.Update();
		}
		return sPFarmConfigurationWizardSettings;
	}
}
