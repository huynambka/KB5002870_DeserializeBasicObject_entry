using System;
using System.Collections.Generic;
using System.Globalization;
using System.Net;
using System.Security.Permissions;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.Administration.AppDeployment
{
	// Token: 0x02000D1E RID: 3358
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	public sealed class WindowsAzureAppHostingEnvironment : SPPersistedObject
	{
		// Token: 0x06008F63 RID: 36707 RVA: 0x003E4130 File Offset: 0x003E2330
		public WindowsAzureAppHostingEnvironment()
		{
		}

		// Token: 0x06008F64 RID: 36708 RVA: 0x003E4138 File Offset: 0x003E2338
		private WindowsAzureAppHostingEnvironment(string name, SPPersistedObject parent, Guid id)
			: base(name, parent, id)
		{
		}

		// Token: 0x17002AF2 RID: 10994
		// (get) Token: 0x06008F65 RID: 36709 RVA: 0x003E4144 File Offset: 0x003E2344
		public static WindowsAzureAppHostingEnvironment Local
		{
			get
			{
				if (WindowsAzureAppHostingEnvironment.local == null)
				{
					SPFarm spfarm = SPFarm.Local;
					WindowsAzureAppHostingEnvironment.local = spfarm.GetObject(WindowsAzureAppHostingEnvironment.persistedObjectGuid) as WindowsAzureAppHostingEnvironment;
					if (WindowsAzureAppHostingEnvironment.local == null)
					{
						WindowsAzureAppHostingEnvironment.local = new WindowsAzureAppHostingEnvironment(WindowsAzureAppHostingEnvironment.persistedObjectName, SPFarm.Local, WindowsAzureAppHostingEnvironment.persistedObjectGuid);
						string value = spfarm.InitializationSettings.GetValue<string>("Deployment_TargetEnvironment");
						string text = (value.Equals("DataCenter") ? "NetworkAppProperties_{0}" : "DefaultNetworkAppProperties_{0}");
						string text2 = "DefaultServiceAppProperties_{0}";
						WindowsAzureAppHostingEnvironment.local.WebSpaceGeoRegion = spfarm.InitializationSettings.GetValue<string>(string.Format(CultureInfo.InvariantCulture, text, new object[] { "PublicAzureAppDeployment.WebSpaceGeoRegion" }));
						WindowsAzureAppHostingEnvironment.local.WebSpaceName = spfarm.InitializationSettings.GetValue<string>(string.Format(CultureInfo.InvariantCulture, text, new object[] { "PublicAzureAppDeployment.WebSpaceName" }));
						WindowsAzureAppHostingEnvironment.local.WebSiteHostNameFormat = spfarm.InitializationSettings.GetValue<string>(string.Format(CultureInfo.InvariantCulture, text2, new object[] { "PublicAzureAppDeployment.WebSiteHostNameFormat" }));
						Uri uri = null;
						if (Uri.TryCreate(spfarm.InitializationSettings.GetValue<string>(string.Format(CultureInfo.InvariantCulture, text2, new object[] { "PublicAzureAppDeployment.ManagementPortalUri" })), UriKind.Absolute, out uri))
						{
							WindowsAzureAppHostingEnvironment.local.ManagementPortalUri = uri;
						}
						Uri uri2 = null;
						if (Uri.TryCreate(spfarm.InitializationSettings.GetValue<string>(string.Format(CultureInfo.InvariantCulture, text2, new object[] { "PublicAzureAppDeployment.AccountPortalUri" })), UriKind.Absolute, out uri2))
						{
							WindowsAzureAppHostingEnvironment.local.AccountPortalUri = uri2;
						}
						Uri uri3 = null;
						if (Uri.TryCreate(spfarm.InitializationSettings.GetValue<string>(string.Format(CultureInfo.InvariantCulture, text2, new object[] { "PublicAzureAppDeployment.WebSiteManagementEndPointUri" })), UriKind.Absolute, out uri3))
						{
							WindowsAzureAppHostingEnvironment.local.WebSiteManagementEndpointUri = uri3;
						}
						WindowsAzureAppHostingEnvironment.local.Update();
					}
				}
				return WindowsAzureAppHostingEnvironment.local;
			}
		}

		// Token: 0x17002AF3 RID: 10995
		// (get) Token: 0x06008F66 RID: 36710 RVA: 0x003E4344 File Offset: 0x003E2544
		// (set) Token: 0x06008F67 RID: 36711 RVA: 0x003E434C File Offset: 0x003E254C
		public string WebSpaceGeoRegion
		{
			get
			{
				return this.webSpaceRegion;
			}
			set
			{
				this.webSpaceRegion = value;
			}
		}

		// Token: 0x17002AF4 RID: 10996
		// (get) Token: 0x06008F68 RID: 36712 RVA: 0x003E4355 File Offset: 0x003E2555
		// (set) Token: 0x06008F69 RID: 36713 RVA: 0x003E435D File Offset: 0x003E255D
		public string WebSpaceName
		{
			get
			{
				return this.webSpaceName;
			}
			set
			{
				this.webSpaceName = value;
			}
		}

		// Token: 0x17002AF5 RID: 10997
		// (get) Token: 0x06008F6A RID: 36714 RVA: 0x003E4366 File Offset: 0x003E2566
		// (set) Token: 0x06008F6B RID: 36715 RVA: 0x003E436E File Offset: 0x003E256E
		public Uri ManagementPortalUri
		{
			get
			{
				return this.azureManagementPortal;
			}
			set
			{
				this.azureManagementPortal = value;
			}
		}

		// Token: 0x17002AF6 RID: 10998
		// (get) Token: 0x06008F6C RID: 36716 RVA: 0x003E4377 File Offset: 0x003E2577
		// (set) Token: 0x06008F6D RID: 36717 RVA: 0x003E437F File Offset: 0x003E257F
		public Uri AccountPortalUri
		{
			get
			{
				return this.azureAccountPortal;
			}
			set
			{
				this.azureAccountPortal = value;
			}
		}

		// Token: 0x17002AF7 RID: 10999
		// (get) Token: 0x06008F6E RID: 36718 RVA: 0x003E4388 File Offset: 0x003E2588
		// (set) Token: 0x06008F6F RID: 36719 RVA: 0x003E4390 File Offset: 0x003E2590
		public Uri WebSiteManagementEndpointUri
		{
			get
			{
				return this.webSiteManagementEndpoint;
			}
			set
			{
				this.webSiteManagementEndpoint = value;
			}
		}

		// Token: 0x17002AF8 RID: 11000
		// (get) Token: 0x06008F70 RID: 36720 RVA: 0x003E4399 File Offset: 0x003E2599
		// (set) Token: 0x06008F71 RID: 36721 RVA: 0x003E43A1 File Offset: 0x003E25A1
		public string WebSiteHostNameFormat
		{
			get
			{
				return this.hostNameFormat;
			}
			set
			{
				this.hostNameFormat = value;
			}
		}

		// Token: 0x17002AF9 RID: 11001
		// (get) Token: 0x06008F72 RID: 36722 RVA: 0x003E43AA File Offset: 0x003E25AA
		// (set) Token: 0x06008F73 RID: 36723 RVA: 0x003E43B2 File Offset: 0x003E25B2
		public Uri DatabaseManagementEndpointUri
		{
			get
			{
				return this.databaseManagementEndpoint;
			}
			set
			{
				this.databaseManagementEndpoint = value;
			}
		}

		// Token: 0x17002AFA RID: 11002
		// (get) Token: 0x06008F74 RID: 36724 RVA: 0x003E43BC File Offset: 0x003E25BC
		// (set) Token: 0x06008F75 RID: 36725 RVA: 0x003E4444 File Offset: 0x003E2644
		public IEnumerable<IPAddressRange> DatabaseFirewallIpAddressRanges
		{
			get
			{
				List<IPAddressRange> list = new List<IPAddressRange>();
				string[] array = this.databaseFirewallIpAddressRanges.Split(new char[] { ';' }, StringSplitOptions.RemoveEmptyEntries);
				foreach (string text in array)
				{
					string[] array3 = text.Split(new char[] { '-' });
					IPAddress ipaddress = IPAddress.Parse(array3[0]);
					IPAddress ipaddress2 = IPAddress.Parse(array3[1]);
					list.Add(new IPAddressRange(ipaddress, ipaddress2));
				}
				return list;
			}
			set
			{
				foreach (IPAddressRange ipaddressRange in value)
				{
					string text = this.databaseFirewallIpAddressRanges;
					this.databaseFirewallIpAddressRanges = string.Concat(new string[]
					{
						text,
						ipaddressRange.StartIPAddress.ToString(),
						"-",
						ipaddressRange.EndIPAddress.ToString(),
						";"
					});
				}
			}
		}

		// Token: 0x04005024 RID: 20516
		private static Guid persistedObjectGuid = new Guid("6F2F4EEA-5807-4D9D-A9E7-817B595AC3D3");

		// Token: 0x04005025 RID: 20517
		private static string persistedObjectName = "WindowsAzureAppHostingEnvironmentPersistedObject";

		// Token: 0x04005026 RID: 20518
		private static WindowsAzureAppHostingEnvironment local = null;

		// Token: 0x04005027 RID: 20519
		[Persisted]
		private string webSpaceRegion;

		// Token: 0x04005028 RID: 20520
		[Persisted]
		private string webSpaceName;

		// Token: 0x04005029 RID: 20521
		[Persisted]
		private Uri azureManagementPortal;

		// Token: 0x0400502A RID: 20522
		[Persisted]
		private Uri azureAccountPortal;

		// Token: 0x0400502B RID: 20523
		[Persisted]
		private Uri webSiteManagementEndpoint;

		// Token: 0x0400502C RID: 20524
		[Persisted]
		private string hostNameFormat;

		// Token: 0x0400502D RID: 20525
		[Persisted]
		private Uri databaseManagementEndpoint;

		// Token: 0x0400502E RID: 20526
		[Persisted]
		private string databaseFirewallIpAddressRanges;
	}
}
