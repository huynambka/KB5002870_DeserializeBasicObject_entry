using System;
using System.Collections.Generic;
using System.Globalization;
using System.Security.Permissions;
using System.Threading;
using Microsoft.SharePoint.Client;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Upgrade;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint
{
	// Token: 0x02001335 RID: 4917
	[SubsetCallableType]
	[Upgradable]
	[ClientCallableType(Name = "WebTemplate", ServerTypeId = "{2be10268-4be1-4b5a-850d-d06b137a9c40}", SampleUrl = "{apiroot}/web/GetAvailableWebTemplates({languageid},{includecrosslanguage})/getbyname({templatename})")]
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
	public class SPWebTemplate
	{
		// Token: 0x0600C4D3 RID: 50387 RVA: 0x004F7684 File Offset: 0x004F5884
		internal SPWebTemplate(int nID, string strName, string strTitle, string strDescription, string strImageUrl, int verProduct, bool bUnique, bool bHidden, uint LCID, string strProvisionAssembly, string strProvisionClass, string strProvisionData, bool bRootWebOnly, bool bSubWebOnly, string strFilterCategories, string strDisplayCategory, string strSetupPath, bool bAllowGlobalFeatureAssociations, Guid visibilityFeatureDependencyId, bool bSupportsMultilingualUI, string strUserLicensingId)
			: this(nID, strName, strTitle, strDescription, strImageUrl, verProduct, bUnique, bHidden, LCID, strProvisionAssembly, strProvisionClass, strProvisionData, bRootWebOnly, bSubWebOnly, strFilterCategories, strDisplayCategory, strSetupPath, bAllowGlobalFeatureAssociations, visibilityFeatureDependencyId, bSupportsMultilingualUI, false, strUserLicensingId, string.Empty)
		{
		}

		// Token: 0x0600C4D4 RID: 50388 RVA: 0x004F76C4 File Offset: 0x004F58C4
		internal SPWebTemplate(int nID, string strName, string strTitle, string strDescription, string strImageUrl, int verProduct, bool bUnique, bool bHidden, uint LCID, string strProvisionAssembly, string strProvisionClass, string strProvisionData, bool bRootWebOnly, bool bSubWebOnly, string strFilterCategories, string strDisplayCategory, string strSetupPath, bool bAllowGlobalFeatureAssociations, Guid visibilityFeatureDependencyId, bool bSupportsMultilingualUI, bool bHideInSelfServiceCreation, string strUserLicensingId, string strDarkDeploymentFeatureId)
		{
			this.m_nID = nID;
			this.m_strTitle = strTitle;
			this.m_strName = strName;
			this.InitBaseNameAndConfig();
			this.m_strDescription = strDescription;
			this.m_strImageUrl = strImageUrl;
			this.m_verProduct = verProduct;
			this.m_bUnique = bUnique;
			this.m_bHidden = bHidden;
			this.m_LCID = LCID;
			this.m_strProvisionAssembly = strProvisionAssembly;
			this.m_strProvisionClass = strProvisionClass;
			this.m_strProvisionData = strProvisionData;
			this.m_bRootWebOnly = bRootWebOnly;
			this.m_bSubWebOnly = bSubWebOnly;
			this.m_strFilterCategories = strFilterCategories;
			this.m_strFilterCategoryDisplay = strDisplayCategory;
			this.m_strSetupPath = strSetupPath;
			this.m_bAllowGlobalFeatureAssociations = bAllowGlobalFeatureAssociations;
			this.m_VisibilityFeatureDependencyId = visibilityFeatureDependencyId;
			this.m_bSupportsMultilingualUI = bSupportsMultilingualUI;
			this.m_bHideInSelfServiceCreation = bHideInSelfServiceCreation;
			this.m_strUserLicensingId = strUserLicensingId;
			this.m_strDarkDeploymentFeatureId = strDarkDeploymentFeatureId;
		}

		// Token: 0x17003B3A RID: 15162
		// (get) Token: 0x0600C4D5 RID: 50389 RVA: 0x004F7792 File Offset: 0x004F5992
		internal SPUpgradeContext UpgradeContext
		{
			get
			{
				if (this.m_UpgradeContext == null)
				{
					this.m_UpgradeContext = new SPUpgradeContext();
				}
				return this.m_UpgradeContext;
			}
		}

		// Token: 0x17003B3B RID: 15163
		// (get) Token: 0x0600C4D6 RID: 50390 RVA: 0x004F77AD File Offset: 0x004F59AD
		public virtual bool IsFarmWideTemplate
		{
			get
			{
				return true;
			}
		}

		// Token: 0x0600C4D7 RID: 50391 RVA: 0x004F77B0 File Offset: 0x004F59B0
		[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
		public override string ToString()
		{
			string text = string.Format(CultureInfo.InvariantCulture, "{0} - %LCID%{1} - %GTID%_GLOBAL_#{2} - %TMPLID%{3}", new object[] { this.Title, this.Lcid, this.ID, this.Name });
			if (this.Description.Length > 0)
			{
				text += string.Format(CultureInfo.InvariantCulture, "\r\n     {0}", new object[] { this.Description });
			}
			return text + string.Format(CultureInfo.InvariantCulture, "\r\n\r\n", new object[0]);
		}

		// Token: 0x0600C4D8 RID: 50392 RVA: 0x004F7858 File Offset: 0x004F5A58
		private void InitBaseNameAndConfig()
		{
			string[] array = this.m_strName.Split(new char[] { '#' });
			this.m_strBaseName = array[0];
			if (array.Length > 1)
			{
				try
				{
					this.m_iConfiguration = Convert.ToInt32(array[1], CultureInfo.InvariantCulture);
					return;
				}
				catch
				{
					this.m_iConfiguration = 0;
					return;
				}
			}
			this.m_iConfiguration = 0;
		}

		// Token: 0x17003B3C RID: 15164
		// (get) Token: 0x0600C4D9 RID: 50393 RVA: 0x004F78F8 File Offset: 0x004F5AF8
		internal static Dictionary<int, int> LanguageReplacementMapping
		{
			get
			{
				return LazyInitializer.EnsureInitialized<Dictionary<int, int>>(ref SPWebTemplate.languageReplacementMapping, () => new Dictionary<int, int>
				{
					{ 2074, 9242 },
					{ 3098, 10266 }
				});
			}
		}

		// Token: 0x17003B3D RID: 15165
		// (get) Token: 0x0600C4DA RID: 50394 RVA: 0x004F7921 File Offset: 0x004F5B21
		[ClientCallableProperty(RESTfulPropertyType = typeof(int))]
		public uint Lcid
		{
			get
			{
				return this.m_LCID;
			}
		}

		// Token: 0x17003B3E RID: 15166
		// (get) Token: 0x0600C4DB RID: 50395 RVA: 0x004F7929 File Offset: 0x004F5B29
		[ClientCallable(Name = "Id")]
		public int ID
		{
			get
			{
				return this.m_nID;
			}
		}

		// Token: 0x17003B3F RID: 15167
		// (get) Token: 0x0600C4DC RID: 50396 RVA: 0x004F7931 File Offset: 0x004F5B31
		[ClientCallable]
		public string Title
		{
			get
			{
				return this.m_strTitle;
			}
		}

		// Token: 0x17003B40 RID: 15168
		// (get) Token: 0x0600C4DD RID: 50397 RVA: 0x004F7939 File Offset: 0x004F5B39
		[ClientCallable]
		public string Name
		{
			get
			{
				return this.m_strName;
			}
		}

		// Token: 0x17003B41 RID: 15169
		// (get) Token: 0x0600C4DE RID: 50398 RVA: 0x004F7941 File Offset: 0x004F5B41
		internal string BaseName
		{
			get
			{
				return this.m_strBaseName;
			}
		}

		// Token: 0x17003B42 RID: 15170
		// (get) Token: 0x0600C4DF RID: 50399 RVA: 0x004F7949 File Offset: 0x004F5B49
		internal int Configuration
		{
			get
			{
				return this.m_iConfiguration;
			}
		}

		// Token: 0x17003B43 RID: 15171
		// (get) Token: 0x0600C4E0 RID: 50400 RVA: 0x004F7951 File Offset: 0x004F5B51
		[Obsolete("IsUnique has been deprecated.")]
		public bool IsUnique
		{
			get
			{
				return this.m_bUnique;
			}
		}

		// Token: 0x17003B44 RID: 15172
		// (get) Token: 0x0600C4E1 RID: 50401 RVA: 0x004F7959 File Offset: 0x004F5B59
		[ClientCallable]
		public bool IsHidden
		{
			get
			{
				return this.m_bHidden;
			}
		}

		// Token: 0x17003B45 RID: 15173
		// (get) Token: 0x0600C4E2 RID: 50402 RVA: 0x004F7961 File Offset: 0x004F5B61
		[ClientCallable]
		public string Description
		{
			get
			{
				return this.m_strDescription;
			}
		}

		// Token: 0x17003B46 RID: 15174
		// (get) Token: 0x0600C4E3 RID: 50403 RVA: 0x004F7969 File Offset: 0x004F5B69
		[ClientCallable]
		public string ImageUrl
		{
			get
			{
				return this.m_strImageUrl;
			}
		}

		// Token: 0x17003B47 RID: 15175
		// (get) Token: 0x0600C4E4 RID: 50404 RVA: 0x004F7971 File Offset: 0x004F5B71
		public bool IsCustomTemplate
		{
			get
			{
				return this is SPCustomWebTemplate || this is SPFeatureWebTemplate;
			}
		}

		// Token: 0x17003B48 RID: 15176
		// (get) Token: 0x0600C4E5 RID: 50405 RVA: 0x004F7986 File Offset: 0x004F5B86
		public string ProvisionAssembly
		{
			get
			{
				return this.m_strProvisionAssembly;
			}
		}

		// Token: 0x17003B49 RID: 15177
		// (get) Token: 0x0600C4E6 RID: 50406 RVA: 0x004F798E File Offset: 0x004F5B8E
		public string ProvisionClass
		{
			get
			{
				return this.m_strProvisionClass;
			}
		}

		// Token: 0x17003B4A RID: 15178
		// (get) Token: 0x0600C4E7 RID: 50407 RVA: 0x004F7996 File Offset: 0x004F5B96
		public string ProvisionData
		{
			get
			{
				return this.m_strProvisionData;
			}
		}

		// Token: 0x17003B4B RID: 15179
		// (get) Token: 0x0600C4E8 RID: 50408 RVA: 0x004F799E File Offset: 0x004F5B9E
		[ClientCallable]
		public bool IsRootWebOnly
		{
			get
			{
				return this.m_bRootWebOnly;
			}
		}

		// Token: 0x17003B4C RID: 15180
		// (get) Token: 0x0600C4E9 RID: 50409 RVA: 0x004F79A6 File Offset: 0x004F5BA6
		internal bool IsHideInSelfServiceCreation
		{
			get
			{
				return this.m_bHideInSelfServiceCreation;
			}
		}

		// Token: 0x17003B4D RID: 15181
		// (get) Token: 0x0600C4EA RID: 50410 RVA: 0x004F79AE File Offset: 0x004F5BAE
		internal string DarkDeploymentFeatureId
		{
			get
			{
				return this.m_strDarkDeploymentFeatureId;
			}
		}

		// Token: 0x17003B4E RID: 15182
		// (get) Token: 0x0600C4EB RID: 50411 RVA: 0x004F79B6 File Offset: 0x004F5BB6
		[ClientCallable]
		public bool IsSubWebOnly
		{
			get
			{
				return this.m_bSubWebOnly;
			}
		}

		// Token: 0x17003B4F RID: 15183
		// (get) Token: 0x0600C4EC RID: 50412 RVA: 0x004F79BE File Offset: 0x004F5BBE
		public string FilterCategories
		{
			get
			{
				return this.m_strFilterCategories;
			}
		}

		// Token: 0x17003B50 RID: 15184
		// (get) Token: 0x0600C4ED RID: 50413 RVA: 0x004F79C6 File Offset: 0x004F5BC6
		[ClientCallable]
		public string DisplayCategory
		{
			get
			{
				return this.m_strFilterCategoryDisplay;
			}
		}

		// Token: 0x17003B51 RID: 15185
		// (get) Token: 0x0600C4EE RID: 50414 RVA: 0x004F79CE File Offset: 0x004F5BCE
		public bool AllowGlobalFeatureAssociations
		{
			get
			{
				return this.m_bAllowGlobalFeatureAssociations;
			}
		}

		// Token: 0x17003B52 RID: 15186
		// (get) Token: 0x0600C4EF RID: 50415 RVA: 0x004F79D6 File Offset: 0x004F5BD6
		public Guid VisibilityFeatureDependencyId
		{
			get
			{
				return this.m_VisibilityFeatureDependencyId;
			}
		}

		// Token: 0x17003B53 RID: 15187
		// (get) Token: 0x0600C4F0 RID: 50416 RVA: 0x004F79DE File Offset: 0x004F5BDE
		public bool SupportsMultilingualUI
		{
			get
			{
				return this.m_bSupportsMultilingualUI;
			}
		}

		// Token: 0x17003B54 RID: 15188
		// (get) Token: 0x0600C4F1 RID: 50417 RVA: 0x004F79E6 File Offset: 0x004F5BE6
		[SubsetCallableExcludeMember(SubsetCallableExcludeMemberType.PerSpec)]
		public string UserLicensingId
		{
			get
			{
				return this.m_strUserLicensingId;
			}
		}

		// Token: 0x17003B55 RID: 15189
		// (get) Token: 0x0600C4F2 RID: 50418 RVA: 0x004F79EE File Offset: 0x004F5BEE
		public virtual int CompatibilityLevel
		{
			get
			{
				return Microsoft.SharePoint.Utilities.SPUtility.GetNormalizedProductVersion(this.m_verProduct);
			}
		}

		// Token: 0x17003B56 RID: 15190
		// (get) Token: 0x0600C4F3 RID: 50419 RVA: 0x004F79FB File Offset: 0x004F5BFB
		internal int ProductVersion
		{
			get
			{
				return this.m_verProduct;
			}
		}

		// Token: 0x17003B57 RID: 15191
		// (get) Token: 0x0600C4F4 RID: 50420 RVA: 0x004F7A03 File Offset: 0x004F5C03
		internal string SetupPath
		{
			get
			{
				return this.m_strSetupPath;
			}
		}

		// Token: 0x17003B58 RID: 15192
		// (get) Token: 0x0600C4F5 RID: 50421 RVA: 0x004F7A0B File Offset: 0x004F5C0B
		// (set) Token: 0x0600C4F6 RID: 50422 RVA: 0x004F7A13 File Offset: 0x004F5C13
		internal bool UpgradeRootWebs
		{
			get
			{
				return this.m_bUpgradeRootWebs;
			}
			set
			{
				this.m_bUpgradeRootWebs = value;
			}
		}

		// Token: 0x17003B59 RID: 15193
		// (get) Token: 0x0600C4F7 RID: 50423 RVA: 0x004F7A1C File Offset: 0x004F5C1C
		internal bool IsWebTemplateFromFeature
		{
			get
			{
				return this is SPFeatureWebTemplate;
			}
		}

		// Token: 0x040073B7 RID: 29623
		public const string WebTemplateSTS = "STS";

		// Token: 0x040073B8 RID: 29624
		public const string WebTemplateMWS = "MPS";

		// Token: 0x040073B9 RID: 29625
		public const string WebTemplateWIKI = "WIKI";

		// Token: 0x040073BA RID: 29626
		public const string WebTemplateBLOG = "BLOG";

		// Token: 0x040073BB RID: 29627
		internal const string WebTemplateCentralAdmin = "CENTRALADMIN";

		// Token: 0x040073BC RID: 29628
		internal const string WebTemplateGlobal = "GLOBAL";

		// Token: 0x040073BD RID: 29629
		internal const string WebTemplateGlobal_ = "GLOBAL#";

		// Token: 0x040073BE RID: 29630
		internal const int WebTemplateIdRedirectSite = 301;

		// Token: 0x040073BF RID: 29631
		internal const int GlobalWebTemplateId = 0;

		// Token: 0x040073C0 RID: 29632
		internal const int GlobalWebTemplateAddOnConfigId = 0;

		// Token: 0x040073C1 RID: 29633
		internal const int GlobalWebTemplateAddOnSolutionGallery = 1;

		// Token: 0x040073C2 RID: 29634
		internal const int GlobalWebTemplateAddOnThemeGallery = 2;

		// Token: 0x040073C3 RID: 29635
		internal const int GlobalWebTemplateAddOnStyleLibrary = 3;

		// Token: 0x040073C4 RID: 29636
		internal const int GlobalWebTemplateMWSAddOnConfigId = 5;

		// Token: 0x040073C5 RID: 29637
		internal const int GlobalWebTemplateAddOnDesignGallery = 6;

		// Token: 0x040073C6 RID: 29638
		internal const int GlobalWebTemplateAddOnAppDataCatalog = 7;

		// Token: 0x040073C7 RID: 29639
		internal const int GlobalWebTemplateAddOnAppFilesCatalog = 8;

		// Token: 0x040073C8 RID: 29640
		internal const string OnetXmlFileName = "onet.xml";

		// Token: 0x040073C9 RID: 29641
		private SPUpgradeContext m_UpgradeContext;

		// Token: 0x040073CA RID: 29642
		private int m_nID;

		// Token: 0x040073CB RID: 29643
		private uint m_LCID;

		// Token: 0x040073CC RID: 29644
		private string m_strTitle;

		// Token: 0x040073CD RID: 29645
		private string m_strName;

		// Token: 0x040073CE RID: 29646
		private string m_strBaseName;

		// Token: 0x040073CF RID: 29647
		private int m_iConfiguration;

		// Token: 0x040073D0 RID: 29648
		private bool m_bUnique;

		// Token: 0x040073D1 RID: 29649
		private bool m_bHidden;

		// Token: 0x040073D2 RID: 29650
		private string m_strDescription;

		// Token: 0x040073D3 RID: 29651
		private string m_strImageUrl;

		// Token: 0x040073D4 RID: 29652
		private int m_verProduct;

		// Token: 0x040073D5 RID: 29653
		private string m_strProvisionAssembly;

		// Token: 0x040073D6 RID: 29654
		private string m_strProvisionClass;

		// Token: 0x040073D7 RID: 29655
		private string m_strProvisionData;

		// Token: 0x040073D8 RID: 29656
		private bool m_bRootWebOnly;

		// Token: 0x040073D9 RID: 29657
		private bool m_bHideInSelfServiceCreation;

		// Token: 0x040073DA RID: 29658
		private string m_strDarkDeploymentFeatureId;

		// Token: 0x040073DB RID: 29659
		private bool m_bSubWebOnly;

		// Token: 0x040073DC RID: 29660
		private string m_strFilterCategories;

		// Token: 0x040073DD RID: 29661
		private string m_strFilterCategoryDisplay;

		// Token: 0x040073DE RID: 29662
		private string m_strSetupPath;

		// Token: 0x040073DF RID: 29663
		private bool m_bUpgradeRootWebs;

		// Token: 0x040073E0 RID: 29664
		private bool m_bAllowGlobalFeatureAssociations;

		// Token: 0x040073E1 RID: 29665
		private Guid m_VisibilityFeatureDependencyId;

		// Token: 0x040073E2 RID: 29666
		private bool m_bSupportsMultilingualUI;

		// Token: 0x040073E3 RID: 29667
		private string m_strUserLicensingId;

		// Token: 0x040073E4 RID: 29668
		private static Dictionary<int, int> languageReplacementMapping;

		// Token: 0x02001336 RID: 4918
		public enum WebTemplate
		{
			// Token: 0x040073E7 RID: 29671
			Invalid = -1,
			// Token: 0x040073E8 RID: 29672
			TeamCollaborationSite = 1,
			// Token: 0x040073E9 RID: 29673
			Meetings,
			// Token: 0x040073EA RID: 29674
			CentralAdmin,
			// Token: 0x040073EB RID: 29675
			Wiki,
			// Token: 0x040073EC RID: 29676
			Blog = 9,
			// Token: 0x040073ED RID: 29677
			TenantAdmin = 16,
			// Token: 0x040073EE RID: 29678
			App,
			// Token: 0x040073EF RID: 29679
			AppCatalog,
			// Token: 0x040073F0 RID: 29680
			MySitePersonalWebTemplate = 21,
			// Token: 0x040073F1 RID: 29681
			MySiteHostWebTemplateID = 54,
			// Token: 0x040073F2 RID: 29682
			GroupWebTemplateID = 64,
			// Token: 0x040073F3 RID: 29683
			SitePagePublishing = 68
		}

		// Token: 0x02001337 RID: 4919
		public enum TeamCollaborationSiteConfiguration : short
		{
			// Token: 0x040073F5 RID: 29685
			Default,
			// Token: 0x040073F6 RID: 29686
			Blank,
			// Token: 0x040073F7 RID: 29687
			DocumentWorkspace,
			// Token: 0x040073F8 RID: 29688
			TeamSiteV2
		}
	}
}
