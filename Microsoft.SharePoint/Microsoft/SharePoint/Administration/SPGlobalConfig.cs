using System;
using System.Collections.ObjectModel;
using System.Collections.Specialized;
using System.Security.Permissions;
using Microsoft.SharePoint.Search.Administration;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.Administration
{
	// Token: 0x020008F3 RID: 2291
	[Obsolete("Most of the functionality in this class is available in SPFarm or SPWebService.", false)]
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
	public class SPGlobalConfig
	{
		// Token: 0x17001A90 RID: 6800
		// (get) Token: 0x06005EC5 RID: 24261 RVA: 0x002D273D File Offset: 0x002D093D
		public static Guid ClusterGuid
		{
			get
			{
				return SPGlobalConfig.s_ClusterGuid;
			}
		}

		// Token: 0x06005EC6 RID: 24262 RVA: 0x002D2744 File Offset: 0x002D0944
		internal SPGlobalConfig()
		{
		}

		// Token: 0x06005EC7 RID: 24263 RVA: 0x002D274C File Offset: 0x002D094C
		internal SPGlobalConfig(SPGlobalAdmin globalAdmin)
		{
			this.m_GlobalAdmin = globalAdmin;
		}

		// Token: 0x17001A91 RID: 6801
		// (get) Token: 0x06005EC8 RID: 24264 RVA: 0x002D275B File Offset: 0x002D095B
		public SPGlobalAdmin GlobalAdmin
		{
			get
			{
				return this.m_GlobalAdmin;
			}
		}

		// Token: 0x17001A92 RID: 6802
		// (get) Token: 0x06005EC9 RID: 24265 RVA: 0x002D2763 File Offset: 0x002D0963
		// (set) Token: 0x06005ECA RID: 24266 RVA: 0x002D276C File Offset: 0x002D096C
		public string AdminGroup
		{
			get
			{
				return string.Empty;
			}
			set
			{
				bool flag;
				SPFarm.Local.PerformCentralAdministratorsGroupOperation(SPFarm.AdminGroupOperation.UpdateUsers, new string[] { value }, null, out flag);
			}
		}

		// Token: 0x17001A93 RID: 6803
		// (get) Token: 0x06005ECB RID: 24267 RVA: 0x002D2794 File Offset: 0x002D0994
		// (set) Token: 0x06005ECC RID: 24268 RVA: 0x002D27CA File Offset: 0x002D09CA
		[Obsolete("FullTextSearchEnabled is no longer supported; Use the Status property of the WSS Search Service (SPSearchService) object instead.", false)]
		public bool FullTextSearchEnabled
		{
			get
			{
				SPService value = SPFarm.Local.Services.GetValue<SPSearchService>("SPSearch4");
				return !(value == null) && value.Status == SPObjectStatus.Online;
			}
			set
			{
			}
		}

		// Token: 0x17001A94 RID: 6804
		// (get) Token: 0x06005ECD RID: 24269 RVA: 0x002D27CC File Offset: 0x002D09CC
		[Obsolete("FullTextSearchSupported is no longer supported; It always returns true.", false)]
		public bool FullTextSearchSupported
		{
			get
			{
				return true;
			}
		}

		// Token: 0x17001A95 RID: 6805
		// (get) Token: 0x06005ECE RID: 24270 RVA: 0x002D27CF File Offset: 0x002D09CF
		public SPPropertyBag Properties
		{
			get
			{
				if (this.m_Properties == null)
				{
					this.m_Properties = new SPClusterPropertyBagger(SPAdministrationWebApplication.Local).PropertyBag;
				}
				return this.m_Properties;
			}
		}

		// Token: 0x17001A96 RID: 6806
		// (get) Token: 0x06005ECF RID: 24271 RVA: 0x002D27F4 File Offset: 0x002D09F4
		// (set) Token: 0x06005ED0 RID: 24272 RVA: 0x002D2850 File Offset: 0x002D0A50
		public StringCollection BlockedFileTypes
		{
			get
			{
				StringCollection stringCollection = new StringCollection();
				foreach (string text in SPAdministrationWebApplication.Local.BlockedFileExtensions)
				{
					stringCollection.Add(text);
				}
				return stringCollection;
			}
			set
			{
				SPAdministrationWebApplication local = SPAdministrationWebApplication.Local;
				Collection<string> blockedFileExtensions = local.BlockedFileExtensions;
				blockedFileExtensions.Clear();
				foreach (string text in value)
				{
					blockedFileExtensions.Add(text);
				}
				local.Update();
			}
		}

		// Token: 0x17001A97 RID: 6807
		// (get) Token: 0x06005ED1 RID: 24273 RVA: 0x002D28BC File Offset: 0x002D0ABC
		public SPWebServerCollection WebServers
		{
			get
			{
				if (this.m_WebServers == null)
				{
					return this.m_WebServers = new SPWebServerCollection();
				}
				return this.m_WebServers;
			}
		}

		// Token: 0x17001A98 RID: 6808
		// (get) Token: 0x06005ED2 RID: 24274 RVA: 0x002D28E6 File Offset: 0x002D0AE6
		public SPQuotaTemplateCollection QuotaTemplates
		{
			get
			{
				return SPFarm.Local.Services.GetValue<SPWebService>().QuotaTemplates;
			}
		}

		// Token: 0x04003923 RID: 14627
		internal const string TAG_Exclusion = "exclusion";

		// Token: 0x04003924 RID: 14628
		internal const string TAG_Exclusions = "exclusions";

		// Token: 0x04003925 RID: 14629
		internal const string TAG_Filter = "filter";

		// Token: 0x04003926 RID: 14630
		internal const string TAG_Inclusion = "inclusion";

		// Token: 0x04003927 RID: 14631
		internal const string TAG_Inclusions = "inclusions";

		// Token: 0x04003928 RID: 14632
		private static Guid s_ClusterGuid = new Guid(347081780, 16137, 17439, 175, 93, 107, 190, 58, 181, 230, 48);

		// Token: 0x04003929 RID: 14633
		private SPPropertyBag m_Properties;

		// Token: 0x0400392A RID: 14634
		private SPWebServerCollection m_WebServers;

		// Token: 0x0400392B RID: 14635
		private SPGlobalAdmin m_GlobalAdmin;
	}
}
