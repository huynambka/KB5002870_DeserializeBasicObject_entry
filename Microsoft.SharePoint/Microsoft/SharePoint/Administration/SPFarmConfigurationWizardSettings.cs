using System;
using System.Runtime.InteropServices;
using System.Security.Permissions;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.Administration
{
	// Token: 0x020008A8 RID: 2216
	[Guid("F2A13CD8-B539-44D8-A0D4-A2CDC4B6E1B0")]
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
	public sealed class SPFarmConfigurationWizardSettings : SPPersistedObject
	{
		// Token: 0x06005B53 RID: 23379 RVA: 0x002BA2E4 File Offset: 0x002B84E4
		public SPFarmConfigurationWizardSettings()
		{
		}

		// Token: 0x06005B54 RID: 23380 RVA: 0x002BA2EC File Offset: 0x002B84EC
		private SPFarmConfigurationWizardSettings(string name, SPFarm parent)
			: base(name, parent)
		{
		}

		// Token: 0x06005B55 RID: 23381 RVA: 0x002BA2F8 File Offset: 0x002B84F8
		internal static SPFarmConfigurationWizardSettings Create(SPFarm farm)
		{
			if (null == farm)
			{
				throw new SPException(SPResource.GetString("NoFarmObject", new object[0]));
			}
			SPFarmConfigurationWizardSettings spfarmConfigurationWizardSettings = farm.GetObject(SPConstants.AdminObjectName, farm.Id, typeof(SPFarmConfigurationWizardSettings)) as SPFarmConfigurationWizardSettings;
			if (null == spfarmConfigurationWizardSettings)
			{
				spfarmConfigurationWizardSettings = new SPFarmConfigurationWizardSettings(SPConstants.AdminObjectName, farm);
				spfarmConfigurationWizardSettings.Update();
			}
			return spfarmConfigurationWizardSettings;
		}

		// Token: 0x1700198D RID: 6541
		// (get) Token: 0x06005B56 RID: 23382 RVA: 0x002BA361 File Offset: 0x002B8561
		public static SPFarmConfigurationWizardSettings Local
		{
			get
			{
				return SPFarm.Local.GetObject(SPConstants.AdminObjectName, SPFarm.Local.Id, typeof(SPFarmConfigurationWizardSettings)) as SPFarmConfigurationWizardSettings;
			}
		}

		// Token: 0x1700198E RID: 6542
		// (get) Token: 0x06005B57 RID: 23383 RVA: 0x002BA38C File Offset: 0x002B858C
		// (set) Token: 0x06005B58 RID: 23384 RVA: 0x002BA420 File Offset: 0x002B8620
		public SPWebApplication DefaultWebApplication
		{
			get
			{
				SPWebApplication spwebApplication = null;
				if (Guid.Empty != this.m_DefaultWebApplicationId)
				{
					spwebApplication = SPFarm.Local.GetObject(this.m_DefaultWebApplicationId) as SPWebApplication;
				}
				if (null == spwebApplication)
				{
					foreach (SPWebApplication spwebApplication2 in SPWebService.ContentService.WebApplications)
					{
						Uri responseUri = spwebApplication2.GetResponseUri(SPUrlZone.Default);
						if (responseUri.Port == 80)
						{
							spwebApplication = spwebApplication2;
							break;
						}
					}
				}
				return spwebApplication;
			}
			internal set
			{
				if (null == value)
				{
					throw new ArgumentNullException();
				}
				this.m_DefaultWebApplicationId = value.Id;
			}
		}

		// Token: 0x040036FF RID: 14079
		[Persisted]
		private Guid m_DefaultWebApplicationId;
	}
}
