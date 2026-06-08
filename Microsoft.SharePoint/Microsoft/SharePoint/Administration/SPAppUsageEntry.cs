using System;
using System.Security.Permissions;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.Administration
{
	// Token: 0x02000745 RID: 1861
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
	[Serializable]
	public sealed class SPAppUsageEntry : SPUsageEntry, ISerializableUsageEntry
	{
		// Token: 0x06004889 RID: 18569 RVA: 0x002395CC File Offset: 0x002377CC
		public SPAppUsageEntry()
		{
		}

		// Token: 0x0600488A RID: 18570 RVA: 0x002395D4 File Offset: 0x002377D4
		public SPAppUsageEntry(Guid siteId, Guid webId, int eventId, string value, Guid appId, Guid appInstanceId, string installLocation)
		{
			this.Initialize(siteId, webId, eventId, value, appId, appInstanceId, installLocation);
		}

		// Token: 0x0600488B RID: 18571 RVA: 0x002395F0 File Offset: 0x002377F0
		internal SPAppUsageEntry(SPKeyValuePairSerializationInfo info)
			: base(info)
		{
			info.TryGetValue<Guid>("SiteId", out this.siteId);
			info.TryGetValue<Guid>("WebId", out this.webId);
			info.TryGetValue<Guid>("AppId", out this.appId);
			info.TryGetValue<Guid>("AppInstanceId", out this.appInstanceId);
			info.TryGetValue<int>("EventId", out this.eventId);
			info.TryGetValue<string>("Value", out this._value);
			info.TryGetValue<string>("InstallLocation", out this.installLocation);
		}

		// Token: 0x0600488C RID: 18572 RVA: 0x00239684 File Offset: 0x00237884
		public SPAppUsageEntry(object[] objArray)
			: base(objArray)
		{
			this.Initialize((Guid)objArray[SPUsageEntry.CommonColumnCount], (Guid)objArray[SPUsageEntry.CommonColumnCount + 1], (int)objArray[SPUsageEntry.CommonColumnCount + 2], (string)objArray[SPUsageEntry.CommonColumnCount + 3], (Guid)objArray[SPUsageEntry.CommonColumnCount + 4], (Guid)objArray[SPUsageEntry.CommonColumnCount + 5], (string)objArray[SPUsageEntry.CommonColumnCount + 6]);
		}

		// Token: 0x0600488D RID: 18573 RVA: 0x002396FE File Offset: 0x002378FE
		private void Initialize(Guid siteId, Guid webId, int eventId, string value, Guid appId, Guid appInstanceId, string installLocation)
		{
			this.appId = appId;
			this.appInstanceId = appInstanceId;
			this.siteId = siteId;
			this.webId = webId;
			this.eventId = eventId;
			this._value = value;
			this.installLocation = installLocation;
		}

		// Token: 0x170013DB RID: 5083
		// (get) Token: 0x0600488E RID: 18574 RVA: 0x00239735 File Offset: 0x00237935
		// (set) Token: 0x0600488F RID: 18575 RVA: 0x0023973D File Offset: 0x0023793D
		public Guid AppId
		{
			get
			{
				return this.appId;
			}
			set
			{
				this.appId = value;
			}
		}

		// Token: 0x170013DC RID: 5084
		// (get) Token: 0x06004890 RID: 18576 RVA: 0x00239746 File Offset: 0x00237946
		// (set) Token: 0x06004891 RID: 18577 RVA: 0x0023974E File Offset: 0x0023794E
		public Guid AppInstanceId
		{
			get
			{
				return this.appInstanceId;
			}
			set
			{
				this.appInstanceId = value;
			}
		}

		// Token: 0x170013DD RID: 5085
		// (get) Token: 0x06004892 RID: 18578 RVA: 0x00239757 File Offset: 0x00237957
		// (set) Token: 0x06004893 RID: 18579 RVA: 0x0023975F File Offset: 0x0023795F
		public Guid SiteId
		{
			get
			{
				return this.siteId;
			}
			set
			{
				this.siteId = value;
			}
		}

		// Token: 0x170013DE RID: 5086
		// (get) Token: 0x06004894 RID: 18580 RVA: 0x00239768 File Offset: 0x00237968
		// (set) Token: 0x06004895 RID: 18581 RVA: 0x00239770 File Offset: 0x00237970
		public Guid WebId
		{
			get
			{
				return this.webId;
			}
			set
			{
				this.webId = value;
			}
		}

		// Token: 0x170013DF RID: 5087
		// (get) Token: 0x06004896 RID: 18582 RVA: 0x00239779 File Offset: 0x00237979
		// (set) Token: 0x06004897 RID: 18583 RVA: 0x00239781 File Offset: 0x00237981
		public int EventId
		{
			get
			{
				return this.eventId;
			}
			set
			{
				this.eventId = value;
			}
		}

		// Token: 0x170013E0 RID: 5088
		// (get) Token: 0x06004898 RID: 18584 RVA: 0x0023978A File Offset: 0x0023798A
		// (set) Token: 0x06004899 RID: 18585 RVA: 0x00239792 File Offset: 0x00237992
		public string Value
		{
			get
			{
				return this._value;
			}
			set
			{
				this._value = value;
			}
		}

		// Token: 0x170013E1 RID: 5089
		// (get) Token: 0x0600489A RID: 18586 RVA: 0x0023979B File Offset: 0x0023799B
		// (set) Token: 0x0600489B RID: 18587 RVA: 0x002397A3 File Offset: 0x002379A3
		public string InstallLocation
		{
			get
			{
				return this.installLocation;
			}
			set
			{
				this.installLocation = value;
			}
		}

		// Token: 0x170013E2 RID: 5090
		// (get) Token: 0x0600489C RID: 18588 RVA: 0x002397AC File Offset: 0x002379AC
		public override Type ParentType
		{
			get
			{
				return typeof(SPAppUsageProvider);
			}
		}

		// Token: 0x0600489D RID: 18589 RVA: 0x002397B8 File Offset: 0x002379B8
		public void GetObjectData(SPKeyValuePairSerializationInfo info)
		{
			info.AddValue("SiteId", this.SiteId);
			info.AddValue("WebId", this.WebId);
			info.AddValue("EventId", this.EventId);
			info.AddValue("Value", this.Value);
			info.AddValue("AppId", this.AppId);
			info.AddValue("AppInstanceId", this.AppInstanceId);
			info.AddValue("InstallLocation", this.InstallLocation);
		}

		// Token: 0x04002D5D RID: 11613
		private Guid siteId;

		// Token: 0x04002D5E RID: 11614
		private Guid webId;

		// Token: 0x04002D5F RID: 11615
		private int eventId;

		// Token: 0x04002D60 RID: 11616
		private string _value;

		// Token: 0x04002D61 RID: 11617
		private Guid appId;

		// Token: 0x04002D62 RID: 11618
		private Guid appInstanceId;

		// Token: 0x04002D63 RID: 11619
		private string installLocation;
	}
}
