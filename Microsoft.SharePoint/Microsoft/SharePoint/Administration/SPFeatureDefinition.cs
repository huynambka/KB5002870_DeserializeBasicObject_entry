using System;
using System.Collections;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Globalization;
using System.IO;
using System.Reflection;
using System.Runtime.InteropServices;
using System.Security;
using System.Security.Permissions;
using System.Text;
using System.Xml;
using System.Xml.Schema;
using Microsoft.SharePoint.Client;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Flighting;
using Microsoft.SharePoint.Flighting.Runtime;
using Microsoft.SharePoint.Library;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Upgrade;
using Microsoft.SharePoint.UserCode;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.Administration
{
	// Token: 0x020008C1 RID: 2241
	[Guid("6F6F021A-1055-4718-AB6E-FE85743C5FD9")]
	[SubsetCallableType]
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	public sealed class SPFeatureDefinition : SPPersistedObject
	{
		// Token: 0x170019D8 RID: 6616
		// (get) Token: 0x06005C83 RID: 23683 RVA: 0x002C314B File Offset: 0x002C134B
		[SubsetCallableForceNewKeyword]
		public new string Name
		{
			get
			{
				return base.Name;
			}
		}

		// Token: 0x170019D9 RID: 6617
		// (get) Token: 0x06005C84 RID: 23684 RVA: 0x002C3153 File Offset: 0x002C1353
		[SubsetCallableForceNewKeyword]
		public new Guid Id
		{
			get
			{
				return this.m_featid;
			}
		}

		// Token: 0x170019DA RID: 6618
		// (get) Token: 0x06005C85 RID: 23685 RVA: 0x002C315C File Offset: 0x002C135C
		public override string DisplayName
		{
			get
			{
				int num = this.m_pathDefinition.LastIndexOf('\\');
				return this.m_pathDefinition.Substring(0, num);
			}
		}

		// Token: 0x170019DB RID: 6619
		// (get) Token: 0x06005C86 RID: 23686 RVA: 0x002C3186 File Offset: 0x002C1386
		public Guid SolutionId
		{
			get
			{
				return this.m_guidSolutionId;
			}
		}

		// Token: 0x170019DC RID: 6620
		// (get) Token: 0x06005C87 RID: 23687 RVA: 0x002C318E File Offset: 0x002C138E
		public int CompatibilityLevel
		{
			get
			{
				return this.m_compatibilityLevel;
			}
		}

		// Token: 0x170019DD RID: 6621
		// (get) Token: 0x06005C88 RID: 23688 RVA: 0x002C3196 File Offset: 0x002C1396
		public string ReceiverAssembly
		{
			get
			{
				this.EnsureGlobalDefinition();
				return Microsoft.SharePoint.Utilities.SPUtility.XmlGetAttrVal(this.m_xnGlobalDefinition, "ReceiverAssembly");
			}
		}

		// Token: 0x170019DE RID: 6622
		// (get) Token: 0x06005C89 RID: 23689 RVA: 0x002C31AE File Offset: 0x002C13AE
		public string ReceiverClass
		{
			get
			{
				this.EnsureGlobalDefinition();
				return Microsoft.SharePoint.Utilities.SPUtility.XmlGetAttrVal(this.m_xnGlobalDefinition, "ReceiverClass");
			}
		}

		// Token: 0x170019DF RID: 6623
		// (get) Token: 0x06005C8A RID: 23690 RVA: 0x002C31C6 File Offset: 0x002C13C6
		internal string ExpFeatureToggle
		{
			get
			{
				this.EnsureGlobalDefinition();
				return Microsoft.SharePoint.Utilities.SPUtility.XmlGetAttrVal(this.m_xnGlobalDefinition, "CustomActionsFlightId");
			}
		}

		// Token: 0x170019E0 RID: 6624
		// (get) Token: 0x06005C8B RID: 23691 RVA: 0x002C31DE File Offset: 0x002C13DE
		internal bool ExpFeatureFlightOn
		{
			get
			{
				return string.IsNullOrEmpty(this.ExpFeatureToggle) || VariantConfiguration.IsExpFeatureToggleEnabled(SPContext.Current, (ExpFeatureId)Enum.Parse(typeof(ExpFeatureId), this.ExpFeatureToggle));
			}
		}

		// Token: 0x170019E1 RID: 6625
		// (get) Token: 0x06005C8C RID: 23692 RVA: 0x002C3213 File Offset: 0x002C1413
		internal string AsyncActivationFlightId
		{
			get
			{
				this.EnsureGlobalDefinition();
				return Microsoft.SharePoint.Utilities.SPUtility.XmlGetAttrVal(this.m_xnGlobalDefinition, "AsyncActivationFlightId");
			}
		}

		// Token: 0x170019E2 RID: 6626
		// (get) Token: 0x06005C8D RID: 23693 RVA: 0x002C322C File Offset: 0x002C142C
		internal bool AsyncActivationFlightOn
		{
			get
			{
				if (!string.IsNullOrEmpty(this.AsyncActivationFlightId))
				{
					try
					{
						return VariantConfiguration.IsGlobalExpFeatureToggleEnabled((ExpFeatureId)Enum.Parse(typeof(ExpFeatureId), this.AsyncActivationFlightId));
					}
					catch
					{
						ULS.SendTraceTag(17846359U, ULSCat.msoulscat_WSS_FeaturesInfrastructure, ULSTraceLevel.High, "Flight Definition {0} is not Found in the Farm", new object[] { this.AsyncActivationFlightId });
						return false;
					}
					return true;
				}
				return true;
			}
		}

		// Token: 0x170019E3 RID: 6627
		// (get) Token: 0x06005C8E RID: 23694 RVA: 0x002C32A8 File Offset: 0x002C14A8
		internal SPActivateFeatureOnSiteMaster ActivateOnSiteMasterOverride
		{
			get
			{
				try
				{
					this.EnsureGlobalDefinition();
					string text = Microsoft.SharePoint.Utilities.SPUtility.XmlGetAttrVal(this.m_xnGlobalDefinition, "ActivateOnSiteMasterOverride");
					if (!string.IsNullOrEmpty(text))
					{
						return (SPActivateFeatureOnSiteMaster)Enum.Parse(typeof(SPActivateFeatureOnSiteMaster), text, true);
					}
				}
				catch
				{
					ULS.SendTraceTag(18384389U, ULSCat.msoulscat_WSS_FeaturesInfrastructure, ULSTraceLevel.High, "Failed to retrieve  ActivateOnSiteMasterOverride Setting for feature {0} [{1}]", new object[]
					{
						this.DisplayName,
						this.m_featid.ToString()
					});
				}
				return this.ActivateOnSiteMaster;
			}
		}

		// Token: 0x06005C8F RID: 23695 RVA: 0x002C3348 File Offset: 0x002C1548
		internal SPActivateFeatureOnSiteMaster GetActivateOnSiteMasterOverride(SPSite site, SPWeb web)
		{
			try
			{
				this.EnsureGlobalDefinition();
				string text = Microsoft.SharePoint.Utilities.SPUtility.XmlGetAttrVal(this.m_xnGlobalDefinition, "ActivateOnSiteMasterOverride");
				if (!string.IsNullOrEmpty(text))
				{
					return (SPActivateFeatureOnSiteMaster)Enum.Parse(typeof(SPActivateFeatureOnSiteMaster), text, true);
				}
			}
			catch
			{
				ULS.SendTraceTag(20230405U, ULSCat.msoulscat_WSS_FeaturesInfrastructure, ULSTraceLevel.High, "GetActivateOnSiteMasterOverride: Failed to retrieve  ActivateOnSiteMasterOverride Setting for feature {0} [{1}]", new object[]
				{
					this.DisplayName,
					this.m_featid.ToString()
				});
			}
			return this.GetActivateOnSiteMasterRecursive(site, web);
		}

		// Token: 0x170019E4 RID: 6628
		// (get) Token: 0x06005C90 RID: 23696 RVA: 0x002C33E8 File Offset: 0x002C15E8
		public string UIVersion
		{
			get
			{
				this.EnsureGlobalDefinition();
				return Microsoft.SharePoint.Utilities.SPUtility.XmlGetAttrVal(this.m_xnGlobalDefinition, "UIVersion");
			}
		}

		// Token: 0x170019E5 RID: 6629
		// (get) Token: 0x06005C91 RID: 23697 RVA: 0x002C3400 File Offset: 0x002C1600
		public string UpgradeReceiverAssembly
		{
			get
			{
				this.EnsureUpgradeActionsDefinition();
				if (this.m_upgradeAssemblyName == null)
				{
					this.m_upgradeAssemblyName = this.m_upgradeActionsDefinition.ReceiverAssembly;
				}
				return this.m_upgradeAssemblyName;
			}
		}

		// Token: 0x170019E6 RID: 6630
		// (get) Token: 0x06005C92 RID: 23698 RVA: 0x002C3427 File Offset: 0x002C1627
		public string UpgradeReceiverClass
		{
			get
			{
				this.EnsureUpgradeActionsDefinition();
				if (this.m_upgradeClassName == null)
				{
					this.m_upgradeClassName = this.m_upgradeActionsDefinition.ReceiverClass;
				}
				return this.m_upgradeClassName;
			}
		}

		// Token: 0x170019E7 RID: 6631
		// (get) Token: 0x06005C93 RID: 23699 RVA: 0x002C3450 File Offset: 0x002C1650
		[SubsetCallableForceNewKeyword]
		public new SPFeaturePropertyCollection Properties
		{
			get
			{
				if (this.m_props == null)
				{
					this.EnsureGlobalDefinition();
					SPFeaturePropertyCollection spfeaturePropertyCollection = new SPFeaturePropertyCollection(null);
					string text = "*[name()='Properties']";
					XmlNode xmlNode = this.m_xnGlobalDefinition.SelectSingleNode(text);
					if (xmlNode != null)
					{
						spfeaturePropertyCollection.BuildPropertyCollectionFromXmlNode(xmlNode);
					}
					this.m_props = spfeaturePropertyCollection;
				}
				return this.m_props;
			}
		}

		// Token: 0x170019E8 RID: 6632
		// (get) Token: 0x06005C94 RID: 23700 RVA: 0x002C349C File Offset: 0x002C169C
		[SubsetCallableForceNewKeyword]
		public new Version Version
		{
			get
			{
				this.EnsureGlobalDefinition();
				XmlAttributeCollection attributes = this.m_xnGlobalDefinition.Attributes;
				XmlAttribute xmlAttribute = attributes["Version"];
				return Microsoft.SharePoint.Utilities.SPUtility.CanonicalizeVersion((xmlAttribute == null) ? null : xmlAttribute.Value);
			}
		}

		// Token: 0x170019E9 RID: 6633
		// (get) Token: 0x06005C95 RID: 23701 RVA: 0x002C34D8 File Offset: 0x002C16D8
		public SPFeatureScope Scope
		{
			get
			{
				this.EnsureGlobalDefinition();
				XmlAttributeCollection attributes = this.m_xnGlobalDefinition.Attributes;
				XmlAttribute xmlAttribute = attributes["Scope"];
				if (xmlAttribute == null)
				{
					throw new ArgumentException(SPResource.GetString("RequiredFeatureAttribute", new object[]
					{
						"Scope",
						this.m_xnGlobalDefinition.Name,
						this.m_featid.ToString()
					}));
				}
				return SPFeature.StringToScope(xmlAttribute.Value);
			}
		}

		// Token: 0x170019EA RID: 6634
		// (get) Token: 0x06005C96 RID: 23702 RVA: 0x002C3553 File Offset: 0x002C1753
		internal string VisibilityFlight
		{
			get
			{
				this.EnsureGlobalDefinition();
				return Microsoft.SharePoint.Utilities.SPUtility.XmlGetAttrVal(this.m_xnGlobalDefinition, "VisibilityFlight");
			}
		}

		// Token: 0x170019EB RID: 6635
		// (get) Token: 0x06005C97 RID: 23703 RVA: 0x002C356B File Offset: 0x002C176B
		internal string LocalizedScope
		{
			get
			{
				return SPFeatureDefinition.GetLocalizedScope(this.Scope);
			}
		}

		// Token: 0x06005C98 RID: 23704 RVA: 0x002C3578 File Offset: 0x002C1778
		internal static string GetLocalizedScope(SPFeatureScope scope)
		{
			switch (scope)
			{
			case SPFeatureScope.Farm:
				return SPResource.GetString("FarmScopeFeature", new object[0]);
			case SPFeatureScope.WebApplication:
				return SPResource.GetString("WebApplicationScopeFeature", new object[0]);
			case SPFeatureScope.Site:
				return SPResource.GetString("SiteScopeFeature", new object[0]);
			case SPFeatureScope.Web:
				return SPResource.GetString("WebScopeFeature", new object[0]);
			}
			return SPResource.GetString("InvalidScopeFeature", new object[0]);
		}

		// Token: 0x170019EC RID: 6636
		// (get) Token: 0x06005C99 RID: 23705 RVA: 0x002C35F9 File Offset: 0x002C17F9
		public bool AutoActivateInCentralAdmin
		{
			get
			{
				this.EnsureGlobalDefinition();
				return Microsoft.SharePoint.Utilities.SPUtility.XmlIsAttrTrue(this.m_xnGlobalDefinition, "AutoActivateInCentralAdmin");
			}
		}

		// Token: 0x170019ED RID: 6637
		// (get) Token: 0x06005C9A RID: 23706 RVA: 0x002C3611 File Offset: 0x002C1811
		public bool ActivateOnDefault
		{
			get
			{
				this.EnsureGlobalDefinition();
				return !Microsoft.SharePoint.Utilities.SPUtility.XmlIsAttrFalse(this.m_xnGlobalDefinition, "ActivateOnDefault");
			}
		}

		// Token: 0x170019EE RID: 6638
		// (get) Token: 0x06005C9B RID: 23707 RVA: 0x002C362C File Offset: 0x002C182C
		[SubsetCallableExcludeMember(SubsetCallableExcludeMemberType.UnsupportedExternalType)]
		public SPActivateFeatureOnSiteMaster ActivateOnSiteMaster
		{
			get
			{
				this.EnsureGlobalDefinition();
				if (Microsoft.SharePoint.Utilities.SPUtility.XmlGetAttrVal(this.m_xnGlobalDefinition, "ActivateOnSiteMaster") == null)
				{
					return (SPActivateFeatureOnSiteMaster)Enum.Parse(typeof(SPActivateFeatureOnSiteMaster), SPWebService.ContentService.DefaultActivateOnSiteMasterValue.ToString(), true);
				}
				string text = Microsoft.SharePoint.Utilities.SPUtility.XmlGetAttrVal(this.m_xnGlobalDefinition, "ActivateOnSiteMaster");
				return (SPActivateFeatureOnSiteMaster)Enum.Parse(typeof(SPActivateFeatureOnSiteMaster), text, true);
			}
		}

		// Token: 0x170019EF RID: 6639
		// (get) Token: 0x06005C9C RID: 23708 RVA: 0x002C36A0 File Offset: 0x002C18A0
		[SubsetCallableExcludeMember(SubsetCallableExcludeMemberType.PerSpec)]
		public string RootDirectory
		{
			get
			{
				if (this.m_rootDirectory == null)
				{
					this.m_rootDirectory = this.SPFeatureDefinitionContext.GetRootDirectoryFullPath(this);
				}
				return this.m_rootDirectory;
			}
		}

		// Token: 0x170019F0 RID: 6640
		// (get) Token: 0x06005C9D RID: 23709 RVA: 0x002C36C2 File Offset: 0x002C18C2
		public bool Hidden
		{
			get
			{
				this.EnsureGlobalDefinition();
				return Microsoft.SharePoint.Utilities.SPUtility.XmlIsAttrTrue(this.m_xnGlobalDefinition, "Hidden");
			}
		}

		// Token: 0x170019F1 RID: 6641
		// (get) Token: 0x06005C9E RID: 23710 RVA: 0x002C36DC File Offset: 0x002C18DC
		public SPFeatureDependencyCollection ActivationDependencies
		{
			get
			{
				if (this.m_featdepcoll == null)
				{
					this.EnsureGlobalDefinition();
					string text = SPFeatureDefinition.WssPrefix + "ActivationDependencies/" + SPFeatureDefinition.WssPrefix + "ActivationDependency";
					XmlNamespaceManager namespaceManager = this.NamespaceManager;
					XmlNodeList xmlNodeList = this.m_xnGlobalDefinition.SelectNodes(text, namespaceManager);
					SPFeatureDependencyCollection spfeatureDependencyCollection = new SPFeatureDependencyCollection(this, xmlNodeList);
					this.m_featdepcoll = spfeatureDependencyCollection;
				}
				return this.m_featdepcoll;
			}
		}

		// Token: 0x170019F2 RID: 6642
		// (get) Token: 0x06005C9F RID: 23711 RVA: 0x002C373B File Offset: 0x002C193B
		public bool AlwaysForceInstall
		{
			get
			{
				this.EnsureGlobalDefinition();
				return Microsoft.SharePoint.Utilities.SPUtility.XmlIsAttrTrue(this.m_xnGlobalDefinition, "AlwaysForceInstall");
			}
		}

		// Token: 0x170019F3 RID: 6643
		// (get) Token: 0x06005CA0 RID: 23712 RVA: 0x002C3753 File Offset: 0x002C1953
		public bool RequireResources
		{
			get
			{
				this.EnsureGlobalDefinition();
				return Microsoft.SharePoint.Utilities.SPUtility.XmlIsAttrTrue(this.m_xnGlobalDefinition, "RequireResources");
			}
		}

		// Token: 0x170019F4 RID: 6644
		// (get) Token: 0x06005CA1 RID: 23713 RVA: 0x002C376B File Offset: 0x002C196B
		public string DefaultResourceFile
		{
			get
			{
				this.EnsureGlobalDefinition();
				return Microsoft.SharePoint.Utilities.SPUtility.XmlGetAttrVal(this.m_xnGlobalDefinition, "DefaultResourceFile");
			}
		}

		// Token: 0x170019F5 RID: 6645
		// (get) Token: 0x06005CA2 RID: 23714 RVA: 0x002C3783 File Offset: 0x002C1983
		internal bool ShowInStoreFront
		{
			get
			{
				if (this.m_fShowInStorefront == null)
				{
					this.m_fShowInStorefront = new bool?(this.GetAppDisplayDataDefinition(null) != null);
				}
				return this.m_fShowInStorefront.Value;
			}
		}

		// Token: 0x170019F6 RID: 6646
		// (get) Token: 0x06005CA3 RID: 23715 RVA: 0x002C37B5 File Offset: 0x002C19B5
		internal string ManifestPath
		{
			get
			{
				return this.m_pathDefinition;
			}
		}

		// Token: 0x170019F7 RID: 6647
		// (get) Token: 0x06005CA4 RID: 23716 RVA: 0x002C37BD File Offset: 0x002C19BD
		internal Guid FeatureId
		{
			get
			{
				return this.m_featid;
			}
		}

		// Token: 0x170019F8 RID: 6648
		// (get) Token: 0x06005CA5 RID: 23717 RVA: 0x002C37C5 File Offset: 0x002C19C5
		internal SPFeatureDefinitionContext SPFeatureDefinitionContext
		{
			get
			{
				if (this.m_featureDefinitionContext == null)
				{
					this.m_featureDefinitionContext = new SPFarmFeatureDefinitionContext();
				}
				return this.m_featureDefinitionContext;
			}
		}

		// Token: 0x170019F9 RID: 6649
		// (get) Token: 0x06005CA6 RID: 23718 RVA: 0x002C37E0 File Offset: 0x002C19E0
		internal IList<SPFeatureUpgradeAction> UpgradeActions
		{
			get
			{
				this.EnsureUpgradeActionsList(true);
				return this.m_upgradeActions;
			}
		}

		// Token: 0x06005CA7 RID: 23719 RVA: 0x002C37F0 File Offset: 0x002C19F0
		public string GetImageUrl(CultureInfo culture)
		{
			XmlNode xmlDefinition = this.GetXmlDefinition(culture);
			XmlAttributeCollection attributes = xmlDefinition.Attributes;
			XmlAttribute xmlAttribute = attributes["ImageUrl"];
			if (xmlAttribute == null)
			{
				return null;
			}
			return xmlAttribute.Value;
		}

		// Token: 0x06005CA8 RID: 23720 RVA: 0x002C3823 File Offset: 0x002C1A23
		[SubsetCallableExcludeMember(SubsetCallableExcludeMemberType.MarshalByRefObject)]
		public Stream GetFile(string featureRelativePath)
		{
			if (string.IsNullOrEmpty(featureRelativePath))
			{
				Microsoft.SharePoint.Utilities.SPUtility.ThrowArgumentExceptionWithTraceTag(1647600185U, ULSCat.msoulscat_WSS_General, "featureRelativePath", typeof(ArgumentNullException));
			}
			return this.SPFeatureDefinitionContext.LoadFileAsStream(this, featureRelativePath);
		}

		// Token: 0x06005CA9 RID: 23721 RVA: 0x002C3858 File Offset: 0x002C1A58
		internal string GetImageUrlWithDefault(CultureInfo ci)
		{
			string text = this.GetImageUrl(ci);
			if (string.IsNullOrEmpty(text))
			{
				text = SPFeatureDefinition.GetImageUrlDefault();
			}
			return text;
		}

		// Token: 0x06005CAA RID: 23722 RVA: 0x002C387C File Offset: 0x002C1A7C
		internal static string GetImageUrlDefault()
		{
			return "GenericFeature.gif";
		}

		// Token: 0x06005CAB RID: 23723 RVA: 0x002C3884 File Offset: 0x002C1A84
		public string GetImageAltText(CultureInfo culture)
		{
			XmlNode xmlDefinition = this.GetXmlDefinition(culture);
			XmlAttributeCollection attributes = xmlDefinition.Attributes;
			XmlAttribute xmlAttribute = attributes["ImageUrlAltText"];
			if (xmlAttribute == null)
			{
				return string.Empty;
			}
			return xmlAttribute.Value;
		}

		// Token: 0x06005CAC RID: 23724 RVA: 0x002C38BC File Offset: 0x002C1ABC
		public string GetTitle(CultureInfo culture)
		{
			XmlNode xmlDefinition = this.GetXmlDefinition(culture);
			XmlAttributeCollection attributes = xmlDefinition.Attributes;
			XmlAttribute xmlAttribute = attributes["Title"];
			if (xmlAttribute == null)
			{
				return null;
			}
			return xmlAttribute.Value;
		}

		// Token: 0x06005CAD RID: 23725 RVA: 0x002C38F0 File Offset: 0x002C1AF0
		internal string GetTitleWithDefault(CultureInfo ci)
		{
			string text = this.GetTitle(ci);
			if (string.IsNullOrEmpty(text))
			{
				text = SPResource.GetString("UntitledFeature", new object[0]);
			}
			return text;
		}

		// Token: 0x06005CAE RID: 23726 RVA: 0x002C3920 File Offset: 0x002C1B20
		public string GetDescription(CultureInfo culture)
		{
			XmlNode xmlDefinition = this.GetXmlDefinition(culture);
			XmlAttributeCollection attributes = xmlDefinition.Attributes;
			XmlAttribute xmlAttribute = attributes["Description"];
			if (xmlAttribute == null)
			{
				return null;
			}
			return xmlAttribute.Value;
		}

		// Token: 0x06005CAF RID: 23727 RVA: 0x002C3954 File Offset: 0x002C1B54
		[SubsetCallableExcludeMember(SubsetCallableExcludeMemberType.UnsupportedExternalType)]
		public XmlNode GetXmlDefinition(CultureInfo culture)
		{
			XmlDocument xmlDocument = this.SPFeatureDefinitionContext.LoadFileAsLocalizedXmlDocument(this, "feature.xml", culture);
			XmlNode xmlNode = null;
			if (xmlDocument != null)
			{
				xmlNode = xmlDocument.DocumentElement;
			}
			return xmlNode;
		}

		// Token: 0x06005CB0 RID: 23728 RVA: 0x002C3981 File Offset: 0x002C1B81
		[SubsetCallableExcludeMember(SubsetCallableExcludeMemberType.PerSpec)]
		public SPElementDefinitionCollection GetElementDefinitions(CultureInfo ciElements)
		{
			this.EnsureElementManifestList();
			return this.GetCachedElementDefinitions(ciElements, this.m_lstmfstActivate, null);
		}

		// Token: 0x06005CB1 RID: 23729 RVA: 0x002C3998 File Offset: 0x002C1B98
		internal SPElementDefinitionCollection GetCachedElementDefinitions(CultureInfo ciElements, IList<SPElementManifest> lstmfst, string hashKeySuffix)
		{
			int num = 0;
			if (ciElements != null && ciElements != CultureInfo.InvariantCulture)
			{
				num = ciElements.LCID;
			}
			string text = string.Format(CultureInfo.InvariantCulture, "{0}-{1}", new object[]
			{
				this.m_compatibilityLevel.ToString(CultureInfo.InvariantCulture),
				num.ToString(CultureInfo.InvariantCulture)
			});
			if (!string.IsNullOrEmpty(hashKeySuffix))
			{
				text = text + "_" + hashKeySuffix;
			}
			SPElementDefinitionCollection spelementDefinitionCollection = this.m_dictElementCollections[text];
			if (spelementDefinitionCollection == null)
			{
				spelementDefinitionCollection = new SPElementDefinitionCollection(this, ciElements);
				SPFeatureDefinition.AddElementDefinitionsToCollection(ciElements, spelementDefinitionCollection, lstmfst);
				this.m_dictElementCollections[text] = spelementDefinitionCollection;
			}
			return spelementDefinitionCollection;
		}

		// Token: 0x06005CB2 RID: 23730 RVA: 0x002C3A38 File Offset: 0x002C1C38
		public bool SupportsLanguage(CultureInfo culture)
		{
			if (!this.RequireResources)
			{
				return true;
			}
			if (culture == null)
			{
				return false;
			}
			if (this.m_dictSupportsLanguage == null)
			{
				SPVolatileCache<int, bool> spvolatileCache = new SPVolatileCache<int, bool>("Feature Required Resources Cache");
				this.m_dictSupportsLanguage = spvolatileCache;
			}
			int lcid = culture.LCID;
			bool flag;
			if (this.m_dictSupportsLanguage.ContainsKey(lcid))
			{
				flag = this.m_dictSupportsLanguage[lcid];
			}
			else
			{
				flag = this.SPFeatureDefinitionContext.SupportsLanguage(this, culture);
				this.m_dictSupportsLanguage[lcid] = flag;
			}
			return flag;
		}

		// Token: 0x06005CB3 RID: 23731 RVA: 0x002C3AB0 File Offset: 0x002C1CB0
		internal SPAppDisplayData GetAppDisplayData(CultureInfo cultureInfo)
		{
			if (cultureInfo == null)
			{
				throw new ArgumentNullException("cultureInfo");
			}
			XmlNode appDisplayDataDefinition = this.GetAppDisplayDataDefinition(cultureInfo);
			return new SPAppDisplayData(appDisplayDataDefinition);
		}

		// Token: 0x06005CB4 RID: 23732 RVA: 0x002C3AD9 File Offset: 0x002C1CD9
		public SPFeatureDefinition()
		{
		}

		// Token: 0x06005CB5 RID: 23733 RVA: 0x002C3AEC File Offset: 0x002C1CEC
		[SubsetCallableExcludeMember(SubsetCallableExcludeMemberType.PerSpec)]
		public override void Delete()
		{
			base.Delete();
			if (this.FeatureDefinitionScope == SPFeatureDefinitionScope.Farm)
			{
				SPXmlDocCacheRefreshSentinel.FlushAllCachesInFarm(base.Farm);
			}
			SPAdministratorActionProvider.LogAdministratorAction("Administration.Feature.Remove", this.DisplayName, null);
		}

		// Token: 0x06005CB6 RID: 23734 RVA: 0x002C3B1C File Offset: 0x002C1D1C
		private List<SPFeatureDependency> TransitiveClosureActivationDependencies(SPSite site, SPWeb web, bool throwOnMissingDef)
		{
			if (this.m_lstfeatDependenciesTransitiveClosure == null)
			{
				List<SPFeatureDependency> list = new List<SPFeatureDependency>();
				foreach (object obj in this.ActivationDependencies)
				{
					SPFeatureDependency spfeatureDependency = (SPFeatureDependency)obj;
					SPFeatureDefinition definition = SPFeatureDefinition.GetDefinition(spfeatureDependency.FeatureId, site, web);
					if (definition != null)
					{
						list.Add(spfeatureDependency);
						using (List<SPFeatureDependency>.Enumerator enumerator2 = definition.TransitiveClosureActivationDependencies(site, web, throwOnMissingDef).GetEnumerator())
						{
							while (enumerator2.MoveNext())
							{
								SPFeatureDependency spfeatureDependency2 = enumerator2.Current;
								list.Add(spfeatureDependency2);
							}
							continue;
						}
					}
					if (throwOnMissingDef)
					{
						throw new ArgumentException(SPResource.GetString("FeatureActivationDependencyNotInstalled", new object[] { spfeatureDependency.FeatureId, this.DisplayName, this.Id }));
					}
				}
				this.m_lstfeatDependenciesTransitiveClosure = list;
			}
			return this.m_lstfeatDependenciesTransitiveClosure;
		}

		// Token: 0x06005CB7 RID: 23735 RVA: 0x002C3C44 File Offset: 0x002C1E44
		private IList<SPFeatureDependency> UniqueSortedActivationDepedencies(SPSite site, SPWeb web, bool throwOnMissingDef)
		{
			List<SPFeatureDependency> list = this.TransitiveClosureActivationDependencies(site, web, throwOnMissingDef);
			if (!this.m_activationDependenciesSorted)
			{
				if (list.Count > 1)
				{
					SPFeatureDefinition.ActivationDependencyComparerUsingDep activationDependencyComparerUsingDep = new SPFeatureDefinition.ActivationDependencyComparerUsingDep(site, web);
					IComparer<SPFeatureDependency> comparer = activationDependencyComparerUsingDep;
					list.Sort(comparer);
					IDictionary<Guid, bool> dictionary = new Dictionary<Guid, bool>();
					List<int> list2 = null;
					int num = 0;
					foreach (SPFeatureDependency spfeatureDependency in list)
					{
						if (dictionary.ContainsKey(spfeatureDependency.FeatureId))
						{
							if (list2 == null)
							{
								list2 = new List<int>(2);
							}
							list2.Add(num);
						}
						else
						{
							dictionary[spfeatureDependency.FeatureId] = true;
						}
						num++;
					}
					if (list2 != null)
					{
						list2.Reverse();
						foreach (int num2 in list2)
						{
							list.RemoveAt(num2);
						}
					}
				}
				this.m_activationDependenciesSorted = true;
			}
			return list;
		}

		// Token: 0x06005CB8 RID: 23736 RVA: 0x002C3D5C File Offset: 0x002C1F5C
		internal static SPFeatureDefinition GetDefinition(Guid featureId, SPFeatureDefinitionScope featdefScope, SPSite site, SPWeb web)
		{
			int num;
			if (site != null)
			{
				num = site.CompatibilityLevel;
			}
			else if (web != null && web.Site != null)
			{
				num = web.Site.CompatibilityLevel;
			}
			else
			{
				num = 15;
			}
			return SPFeatureDefinition.GetDefinition(featureId, featdefScope, site, web, num);
		}

		// Token: 0x06005CB9 RID: 23737 RVA: 0x002C3D9C File Offset: 0x002C1F9C
		internal static SPFeatureDefinition GetDefinition(Guid featureId, SPFeatureDefinitionScope featdefScope, SPSite site, SPWeb web, int compatibilityLevel)
		{
			if (!Microsoft.SharePoint.Utilities.SPUtility.IsValidCompatibilityLevel(compatibilityLevel))
			{
				throw new SPException(SPResource.GetString("InvalidCompatibilityLevel", new object[] { compatibilityLevel }));
			}
			SPFeatureDefinition spfeatureDefinition = null;
			switch (featdefScope)
			{
			case SPFeatureDefinitionScope.None:
				break;
			case SPFeatureDefinitionScope.Farm:
				spfeatureDefinition = SPFarm.Local.FeatureDefinitions[featureId, compatibilityLevel];
				break;
			case SPFeatureDefinitionScope.Site:
				if (site != null || web != null)
				{
					if (site == null)
					{
						site = web.Site;
					}
					spfeatureDefinition = site.FeatureDefinitions[featureId, site.CompatibilityLevel];
				}
				break;
			case SPFeatureDefinitionScope.Web:
				if (web != null)
				{
					spfeatureDefinition = web.FeatureDefinitions[featureId];
				}
				break;
			default:
				Microsoft.SharePoint.Utilities.SPUtility.ThrowArgumentExceptionWithTraceTag(1668232559U, ULSCat.msoulscat_WSS_FeaturesInfrastructure, "featdefScope", typeof(ArgumentException));
				break;
			}
			return spfeatureDefinition;
		}

		// Token: 0x06005CBA RID: 23738 RVA: 0x002C3E5C File Offset: 0x002C205C
		internal static SPFeatureDefinition GetDefinition(Guid featureId, SPSite site, SPWeb web)
		{
			int num;
			if (site != null)
			{
				num = site.CompatibilityLevel;
			}
			else if (web != null && web.Site != null)
			{
				num = web.Site.CompatibilityLevel;
			}
			else
			{
				num = 15;
			}
			return SPFeatureDefinition.GetDefinition(featureId, site, web, num);
		}

		// Token: 0x06005CBB RID: 23739 RVA: 0x002C3E9C File Offset: 0x002C209C
		internal static SPFeatureDefinition GetDefinition(Guid featureId, SPSite site, SPWeb web, int compatibilityLevel)
		{
			SPFeature spfeature = null;
			if (web != null)
			{
				site = web.Site;
				spfeature = web.Features[featureId];
			}
			if (spfeature == null && site != null)
			{
				spfeature = site.Features[featureId];
			}
			SPFeatureDefinition spfeatureDefinition;
			if (spfeature != null)
			{
				spfeatureDefinition = spfeature.Definition;
			}
			else
			{
				SPFeatureDefinitionScope spfeatureDefinitionScope = SPFeatureDefinition.DetermineFeatureDefinitionScopeToActivateFeature(featureId, site, web, compatibilityLevel);
				spfeatureDefinition = SPFeatureDefinition.GetDefinition(featureId, spfeatureDefinitionScope, site, web, compatibilityLevel);
			}
			return spfeatureDefinition;
		}

		// Token: 0x06005CBC RID: 23740 RVA: 0x002C3EFC File Offset: 0x002C20FC
		internal static SPFeatureDefinitionScope DetermineFeatureDefinitionScopeToActivateFeature(Guid featureId, SPSite site, SPWeb web)
		{
			int num;
			if (site != null)
			{
				num = site.CompatibilityLevel;
			}
			else if (web != null && web.Site != null)
			{
				num = web.Site.CompatibilityLevel;
			}
			else
			{
				num = 15;
			}
			return SPFeatureDefinition.DetermineFeatureDefinitionScopeToActivateFeature(featureId, site, web, num);
		}

		// Token: 0x06005CBD RID: 23741 RVA: 0x002C3F3C File Offset: 0x002C213C
		internal static SPFeatureDefinitionScope DetermineFeatureDefinitionScopeToActivateFeature(Guid featureId, SPSite site, SPWeb web, int compatibilityLevel)
		{
			if (!Microsoft.SharePoint.Utilities.SPUtility.IsValidCompatibilityLevel(compatibilityLevel))
			{
				throw new SPException(SPResource.GetString("InvalidCompatibilityLevel", new object[] { compatibilityLevel }));
			}
			SPFeatureDefinitionScope spfeatureDefinitionScope = SPFeatureDefinitionScope.None;
			if (null != SPFarm.Local.FeatureDefinitions[featureId, compatibilityLevel])
			{
				spfeatureDefinitionScope = SPFeatureDefinitionScope.Farm;
			}
			else if (web != null && null != web.FeatureDefinitions[featureId, web.Site.CompatibilityLevel])
			{
				spfeatureDefinitionScope = SPFeatureDefinitionScope.Web;
			}
			else if (site != null && null != site.FeatureDefinitions[featureId, site.CompatibilityLevel])
			{
				spfeatureDefinitionScope = SPFeatureDefinitionScope.Site;
			}
			return spfeatureDefinitionScope;
		}

		// Token: 0x06005CBE RID: 23742 RVA: 0x002C3FD8 File Offset: 0x002C21D8
		internal void SetIdFromXml(XmlNode xnFeature)
		{
			Guid guid;
			SPFeatureScope spfeatureScope;
			SPFeatureDefinition.GetFeatureIdAndScope(this.m_pathDefinition, this.m_compatibilityLevel, xnFeature, out guid, out spfeatureScope);
			this.m_featid = guid;
		}

		// Token: 0x06005CBF RID: 23743 RVA: 0x002C4004 File Offset: 0x002C2204
		internal bool HasElementType(Type typeElementOfInterest)
		{
			if (this.m_dictHasElement == null)
			{
				SPVolatileCache<Type, bool> spvolatileCache = this.ConstructHasElementDict();
				this.m_dictHasElement = spvolatileCache;
			}
			return this.m_dictHasElement[typeElementOfInterest];
		}

		// Token: 0x170019FA RID: 6650
		// (get) Token: 0x06005CC0 RID: 23744 RVA: 0x002C4038 File Offset: 0x002C2238
		internal SPFeatureReceiver ReceiverObject
		{
			get
			{
				if (this.m_frcv == null)
				{
					Assembly assembly = null;
					try
					{
						assembly = SPFeatureReceiver.LoadAssembly(this.ReceiverAssembly);
					}
					catch (Exception ex)
					{
						ULS.SendTraceTag(943219322U, ULSCat.msoulscat_WSS_FeaturesInfrastructure, ULSTraceLevel.High, "{0}", new object[] { SPResource.GetString("FeatureLoadAssemblyFailed", new object[]
						{
							this.ReceiverAssembly,
							this.DisplayName,
							this.m_featid.ToString()
						}) + ": " + ex.ToString() });
					}
					if (null == assembly)
					{
						int num = this.m_compatibilityLevel;
						if (this.m_compatibilityLevel == 15)
						{
							num = 16;
						}
						string text = string.Format(CultureInfo.InvariantCulture, "{0}.0.0.0", new object[] { num });
						string text2 = string.Format(CultureInfo.InvariantCulture, "{0}.0.0.0", new object[] { (14 == this.m_compatibilityLevel) ? 16 : 14 });
						string text3 = this.ReceiverAssembly.Replace(text, text2);
						ULS.SendTraceTag(591523U, ULSCat.msoulscat_WSS_FeaturesInfrastructure, ULSTraceLevel.High, "Trying to load assembly {0} for feature {1} [{2}] as fallback", new object[]
						{
							text3,
							this.DisplayName,
							this.m_featid.ToString()
						});
						try
						{
							assembly = Assembly.Load(text3);
						}
						catch (Exception ex2)
						{
							throw new ArgumentException(SPResource.GetString("FeatureLoadAssemblyFailed", new object[]
							{
								text3,
								this.DisplayName,
								this.m_featid.ToString()
							}) + ": " + ex2.ToString());
						}
					}
					try
					{
						Type type = assembly.GetType(this.ReceiverClass);
						object obj = Activator.CreateInstance(type);
						this.m_frcv = (SPFeatureReceiver)obj;
					}
					catch (Exception ex3)
					{
						throw new InvalidOperationException(SPResource.GetString("FeatureCreateReceiverFailed", new object[]
						{
							this.ReceiverAssembly,
							this.ReceiverClass,
							this.DisplayName,
							this.m_featid.ToString()
						}) + ": " + ex3.ToString());
					}
				}
				return this.m_frcv;
			}
		}

		// Token: 0x06005CC1 RID: 23745 RVA: 0x002C42B4 File Offset: 0x002C24B4
		internal SPFeatureDefinition(SPPersistedObject objParent, string pathFeatureDefinition, int compatibilityLevel, Guid guidSolutionId, SPFeatureDefinitionContext featureDefinitionContext)
			: base("", objParent)
		{
			if (!Microsoft.SharePoint.Utilities.SPUtility.IsValidCompatibilityLevel(compatibilityLevel))
			{
				throw new SPException(SPResource.GetString("InvalidCompatibilityLevel", new object[] { compatibilityLevel }));
			}
			this.m_featureDefinitionContext = featureDefinitionContext;
			this.m_compatibilityLevel = compatibilityLevel;
			this.m_guidSolutionId = guidSolutionId;
			SPFeatureDefinition.ValidatePath(pathFeatureDefinition);
			this.m_pathDefinition = pathFeatureDefinition;
			this.EnsureGlobalDefinition();
			base.Name = SPFeatureDefinition.BuildFeatureDefintionName(this.m_featid, this.m_compatibilityLevel);
		}

		// Token: 0x06005CC2 RID: 23746 RVA: 0x002C4344 File Offset: 0x002C2544
		internal static string BuildFeatureDefintionName(Guid featId, int compatibilityLevel)
		{
			if (!Microsoft.SharePoint.Utilities.SPUtility.IsValidCompatibilityLevel(compatibilityLevel))
			{
				throw new SPException(SPResource.GetString("InvalidCompatibilityLevel", new object[] { compatibilityLevel }));
			}
			return string.Concat(new object[] { "FeatureDefinition/", compatibilityLevel, "/", featId });
		}

		// Token: 0x06005CC3 RID: 23747 RVA: 0x002C43A9 File Offset: 0x002C25A9
		internal void Install()
		{
			this.Install(null, null);
		}

		// Token: 0x06005CC4 RID: 23748 RVA: 0x002C43B4 File Offset: 0x002C25B4
		internal void Install(SPSite site, string solutionHash)
		{
			string text = string.Format(CultureInfo.InvariantCulture, "Feature Installation: Installing Feature '{0}' (ID: '{1}') into the farm.", new object[] { this.DisplayName, this.m_featid });
			ULS.SendTraceTag(946108784U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, text);
			Dictionary<string, string> dictionary = new Dictionary<string, string> { 
			{
				"Id",
				Convert.ToString(this.Id)
			} };
			if (site != null)
			{
				dictionary["Site"] = site.Url;
			}
			SPAdministratorActionProvider.LogAdministratorAction("Administration.Feature.Install", this.DisplayName, dictionary);
			using (new SPMonitoredScope(text, TraceSeverity.High, new ISPScopedPerformanceMonitor[]
			{
				new SPExecutionTimeCounter(60000U),
				new SPSqlQueryCounter(),
				new SPRequestUsageCounter()
			}))
			{
				this.DoInstallationCallout(site, solutionHash, true);
			}
			if (this.AutoActivateInCentralAdmin)
			{
				SPUpgradeSession spupgradeSession = SPManager.FindActiveFarmUpgradeSession();
				if (spupgradeSession == null || !spupgradeSession.MajorVersionUpgrade)
				{
					this.ActivateInCentralAdmin();
				}
			}
		}

		// Token: 0x06005CC5 RID: 23749 RVA: 0x002C44D0 File Offset: 0x002C26D0
		internal void Uninstall()
		{
			this.Uninstall(null);
		}

		// Token: 0x06005CC6 RID: 23750 RVA: 0x002C44DC File Offset: 0x002C26DC
		internal void Uninstall(SPSite site)
		{
			string text = string.Format(CultureInfo.InvariantCulture, "Feature Uninstallation: Uninstalling Feature '{0}' (ID: '{1}') from the farm.", new object[] { this.DisplayName, this.m_featid });
			ULS.SendTraceTag(946108786U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, text);
			if (this.FeatureDefinitionScope == SPFeatureDefinitionScope.Web)
			{
				return;
			}
			if (this.FeatureDefinitionScope == SPFeatureDefinitionScope.Site && site == null)
			{
				throw new ArgumentNullException("site");
			}
			string text2 = string.Empty;
			if (this.FeatureDefinitionScope == SPFeatureDefinitionScope.Site)
			{
				text2 = site.Solutions[this.SolutionId].Signature;
			}
			using (new SPMonitoredScope(text, TraceSeverity.High, new ISPScopedPerformanceMonitor[]
			{
				new SPExecutionTimeCounter(60000U),
				new SPSqlQueryCounter(),
				new SPRequestUsageCounter()
			}))
			{
				this.DoInstallationCallout(site, text2, false);
			}
			this.SPFeatureDefinitionContext.Invalidate(this, "feature.xml", CultureInfo.InvariantCulture);
			Dictionary<string, string> dictionary = new Dictionary<string, string>
			{
				{
					"FeatureDefinitionScope",
					Convert.ToString(this.Scope)
				},
				{
					"IsAdminScoped",
					Convert.ToString(this.IsAdminScoped)
				}
			};
			SPAdministratorActionProvider.LogAdministratorAction("Administration.Feature.Uninstall", this.DisplayName, dictionary);
		}

		// Token: 0x06005CC7 RID: 23751 RVA: 0x002C4630 File Offset: 0x002C2830
		internal IEnumerable<Exception> Upgrade(SPFeature feature, SPWebService webService, SPWebApplication webApp, SPSite site, SPWeb web, bool fForce)
		{
			SPLog instance = SPLog.GetInstance(base.GetType());
			if (!this.ExpFeatureFlightOn)
			{
				instance.VerboseTag(4490323U, string.Format(CultureInfo.InvariantCulture, "Skipping upgrade of feature [{0}] when flight {1} is off, {2}", new object[] { this.NameAndIdString, this.ExpFeatureToggle, feature.ScopeAndLocationString }));
				return null;
			}
			if (feature.Version >= this.Version)
			{
				try
				{
					if (instance != null && instance.ShouldLog(LogLevel.Verbose))
					{
						instance.VerboseTag(2474014U, string.Format(CultureInfo.InvariantCulture, "Skipping upgrade of feature [{0}] with instance version {1} >= {2} definition version {3}", new object[]
						{
							this.NameAndIdString,
							feature.Version.ToString(),
							this.Version.ToString(),
							feature.ScopeAndLocationString
						}));
					}
				}
				catch (Exception ex)
				{
					ULS.SendTraceTag(800338U, ULSCat.msoulscat_WSS_FeaturesInfrastructure, ULSTraceLevel.High, "Unexpected exception while tracing skip of feature upgrade: {0}.", new object[] { ex.ToString() });
				}
				return null;
			}
			using (SPMonitoredScope spmonitoredScope = new SPMonitoredScope(this.NameAndIdString, 120000U, new ISPScopedPerformanceMonitor[]
			{
				new SPSqlQueryCounter(),
				new SPRequestUsageCounter()
			}))
			{
				try
				{
					if (instance != null && instance.ShouldLog(LogLevel.Info))
					{
						instance.InfoTag(2474015U, string.Format(CultureInfo.InvariantCulture, "Beginning upgrade for [{0}] with instance version {1} < {2} definition version {3}", new object[]
						{
							this.NameAndIdString,
							feature.Version.ToString(),
							this.Version.ToString(),
							feature.ScopeAndLocationString
						}));
					}
				}
				catch (Exception ex2)
				{
					ULS.SendTraceTag(800339U, ULSCat.msoulscat_WSS_FeaturesInfrastructure, ULSTraceLevel.High, "Unexpected exception while tracing beginning of feature upgrade: {0}.", new object[] { ex2.ToString() });
				}
				SPFeatureDefinition.GetWebSiteAppService(web, site, webApp, webService, out web, out site, out webApp, out webService);
				try
				{
					try
					{
						if (instance != null && instance.ShouldLog(LogLevel.Debug))
						{
							instance.DebugTag(2474016U, string.Format(CultureInfo.InvariantCulture, "Beginning feature activation dependency checks for feature [{0}] {1}", new object[] { this.NameAndIdString, feature.ScopeAndLocationString }));
						}
					}
					catch (Exception ex3)
					{
						ULS.SendTraceTag(899295U, ULSCat.msoulscat_WSS_FeaturesInfrastructure, ULSTraceLevel.High, "Unexpected exception while tracing beginning of feature upgrade activation dependency checks: {0}.", new object[] { ex3.ToString() });
					}
					IList<SPFeatureDependency> list = this.UniqueSortedActivationDepedencies(site, web, true);
					if (list.Count > 0)
					{
						foreach (SPFeatureDependency spfeatureDependency in list)
						{
							SPFeatureDefinition definition = SPFeatureDefinition.GetDefinition(spfeatureDependency.FeatureId, site, web);
							try
							{
								if (instance != null && instance.ShouldLog(LogLevel.Verbose))
								{
									instance.VerboseTag(2474017U, string.Format(CultureInfo.InvariantCulture, "Beginning feature activation dependency check of feature dependency {0} for feature [{1}] {2}", new object[] { definition.NameAndIdString, this.NameAndIdString, feature.ScopeAndLocationString }));
								}
							}
							catch (Exception ex4)
							{
								ULS.SendTraceTag(899296U, ULSCat.msoulscat_WSS_FeaturesInfrastructure, ULSTraceLevel.High, "Unexpected exception while tracing beginning of individual feature upgrade activation dependency checks: {0}.", new object[] { ex4.ToString() });
							}
							if (definition.Hidden && definition.ActivationDependencies.Count != 0)
							{
								SPException ex5 = new SPException(SPResource.GetString("FeatureHiddenDependencyHasDependencies", new object[] { definition.DisplayName, definition.Id, this.DisplayName, this.Id }));
								feature.HandleUpgradeException(ex5, true, true, fForce);
							}
							if (definition.Scope > this.Scope)
							{
								SPException ex6 = new SPException(SPResource.GetString("FeatureActivationDependencyNotUpScope", new object[]
								{
									definition.DisplayName,
									definition.Id,
									this.DisplayName,
									this.Id,
									definition.Scope.ToString(),
									this.Scope.ToString()
								}));
								feature.HandleUpgradeException(ex6, true, true, fForce);
							}
							SPFeatureCollection features = SPFeatureDefinition.GetFeatures(definition.Scope, web, site, webApp, webService);
							SPFeature spfeature = features[definition.Id];
							if (spfeature == null)
							{
								try
								{
									if (instance != null && instance.ShouldLog(LogLevel.Verbose))
									{
										instance.VerboseTag(2474018U, string.Format(CultureInfo.InvariantCulture, "Feature dependency {0} not currently activated for feature [{1}] {2}", new object[] { definition.NameAndIdString, this.NameAndIdString, feature.ScopeAndLocationString }));
									}
								}
								catch (Exception ex7)
								{
									ULS.SendTraceTag(899297U, ULSCat.msoulscat_WSS_FeaturesInfrastructure, ULSTraceLevel.High, "Unexpected exception while tracing non-activated feature dependency: {0}.", new object[] { ex7.ToString() });
								}
								if (definition.Hidden)
								{
									if (definition.Version < spfeatureDependency.MinimumVersion)
									{
										SPException ex8 = new SPException(SPResource.GetString("FeatureDependencyInsufficentVersion", new object[] { definition.DisplayName, definition.Id, this.DisplayName, this.Id, definition.Version, spfeatureDependency.MinimumVersion }));
										feature.HandleUpgradeException(ex8, false, false, fForce);
									}
									try
									{
										if (instance != null && instance.ShouldLog(LogLevel.Verbose))
										{
											instance.VerboseTag(2474019U, string.Format(CultureInfo.InvariantCulture, "Activating feature dependency {0} for feature [{1}] {2}", new object[] { definition.NameAndIdString, this.NameAndIdString, feature.ScopeAndLocationString }));
										}
									}
									catch (Exception ex9)
									{
										ULS.SendTraceTag(899298U, ULSCat.msoulscat_WSS_FeaturesInfrastructure, ULSTraceLevel.High, "Unexpected exception while tracing activation feature dependency: {0}.", new object[] { ex9.ToString() });
									}
									try
									{
										features.AddInternal(definition, null, null, SPFeatureActivateFlags.Activate, fForce, false);
										goto IL_0892;
									}
									catch (Exception ex10)
									{
										string text = string.Format(CultureInfo.InvariantCulture, "Feature Upgrade: Hidden activation dependency {0} could not be activated.  Exception: {1}.", new object[] { definition.NameAndIdString, ex10.Message });
										try
										{
											if (instance != null && instance.ShouldLog(LogLevel.Warning))
											{
												instance.WarningTag(2474048U, text);
											}
										}
										catch (Exception ex11)
										{
											ULS.SendTraceTag(899299U, ULSCat.msoulscat_WSS_FeaturesInfrastructure, ULSTraceLevel.High, "Unexpected exception while tracing error activating hidden feature dependency: {0}.", new object[] { ex11.ToString() });
										}
										ULS.SendTraceTag(1731225464U, ULSCat.msoulscat_WSS_FeaturesInfrastructure, ULSTraceLevel.High, text);
										feature.HandleUpgradeException(ex10, true, false, fForce);
										goto IL_0892;
									}
								}
								SPException ex12 = new SPFeatureDependencyNotActivatedException(SPResource.GetString("FeatureActivationDependencyNotPresent", new object[] { definition.DisplayName, definition.Id, this.DisplayName, this.Id }));
								feature.HandleUpgradeException(ex12, true, true, fForce);
							}
							else
							{
								try
								{
									if (instance != null && instance.ShouldLog(LogLevel.Verbose))
									{
										instance.VerboseTag(2474049U, string.Format(CultureInfo.InvariantCulture, "Found feature activation dependency [{0}] {1} with instance version {2} vs. definition version {3} and minimum dependency version {4} for feature [{5}] {6}", new object[]
										{
											definition.NameAndIdString,
											spfeature.ScopeAndLocationString,
											spfeature.Version.ToString(),
											definition.Version.ToString(),
											spfeatureDependency.MinimumVersion.ToString(),
											this.NameAndIdString,
											feature.ScopeAndLocationString
										}));
									}
								}
								catch (Exception ex13)
								{
									ULS.SendTraceTag(901120U, ULSCat.msoulscat_WSS_FeaturesInfrastructure, ULSTraceLevel.High, "Unexpected exception while tracing feature activation dependency version check: {0}.", new object[] { ex13.ToString() });
								}
								if (spfeature.Version < spfeatureDependency.MinimumVersion)
								{
									if (definition.Version < spfeatureDependency.MinimumVersion)
									{
										SPException ex14 = new SPException(SPResource.GetString("FeatureDependencyInsufficentVersion", new object[] { definition.DisplayName, definition.Id, this.DisplayName, this.Id, definition.Version, spfeatureDependency.MinimumVersion }));
										feature.HandleUpgradeException(ex14, false, false, fForce);
									}
									try
									{
										if (definition.Version > spfeature.Version)
										{
											definition.UpgradeCore(spfeature, webApp, site, web, fForce);
											if (feature.ParentQueryResultCollection != null)
											{
												feature.ParentQueryResultCollection.AddUpgradedDependency(spfeature, webApp, site, web);
											}
										}
									}
									catch (Exception ex15)
									{
										feature.HandleUpgradeException(ex15, true, true, fForce);
									}
								}
							}
							try
							{
								IL_0892:
								if (instance != null && instance.ShouldLog(LogLevel.Verbose))
								{
									instance.VerboseTag(2474050U, string.Format(CultureInfo.InvariantCulture, "Ending feature activation dependency check of feature dependency {0} for feature [{1}] {2}", new object[] { definition.NameAndIdString, this.NameAndIdString, feature.ScopeAndLocationString }));
								}
							}
							catch (Exception ex16)
							{
								ULS.SendTraceTag(901121U, ULSCat.msoulscat_WSS_FeaturesInfrastructure, ULSTraceLevel.High, "Unexpected exception while tracing ending of individual feature upgrade activation dependency checks: {0}.", new object[] { ex16.ToString() });
							}
						}
					}
					try
					{
						if (instance != null && instance.ShouldLog(LogLevel.Debug))
						{
							instance.DebugTag(2474051U, string.Format(CultureInfo.InvariantCulture, "Ending feature activation dependency checks for feature [{0}] {1}", new object[] { this.NameAndIdString, feature.ScopeAndLocationString }));
						}
					}
					catch (Exception ex17)
					{
						ULS.SendTraceTag(901122U, ULSCat.msoulscat_WSS_FeaturesInfrastructure, ULSTraceLevel.High, "Unexpected exception while tracing ending of feature upgrade activation dependency checks: {0}.", new object[] { ex17.ToString() });
					}
					this.UpgradeCore(feature, webApp, site, web, fForce);
				}
				catch (Exception ex18)
				{
					feature.HandleUpgradeException(ex18, false, false, fForce);
				}
				finally
				{
					try
					{
						if (instance != null && instance.ShouldLog(LogLevel.Info))
						{
							instance.InfoTag(2474052U, string.Format(CultureInfo.InvariantCulture, "Ending upgrade for [{0}] with instance version {1} and definition version {2} {3}", new object[]
							{
								this.NameAndIdString,
								feature.Version.ToString(),
								this.Version.ToString(),
								feature.ScopeAndLocationString
							}));
							foreach (ISPPerformanceMonitor ispperformanceMonitor in spmonitoredScope.Monitors)
							{
								ISPScopedPerformanceMonitor ispscopedPerformanceMonitor = (ISPScopedPerformanceMonitor)ispperformanceMonitor;
								instance.DebugTag(2479201U, string.Format(CultureInfo.InvariantCulture, "[{0}={1}] for [{2}] with instance version {3} and definition version {4} {5}", new object[]
								{
									ispscopedPerformanceMonitor.Name,
									ispscopedPerformanceMonitor.Value.ToString(),
									this.NameAndIdString,
									feature.Version.ToString(),
									this.Version.ToString(),
									feature.ScopeAndLocationString
								}));
							}
							if (spmonitoredScope.m_ExecutionTime.ValueIsExcessive)
							{
								instance.DebugTag(2479202U, string.Format(CultureInfo.InvariantCulture, "Upgrading [{0}] with instance version {1} and definition version {2} {3} took longer than the allowed threshold [{4}].", new object[]
								{
									this.NameAndIdString,
									feature.Version.ToString(),
									this.Version.ToString(),
									feature.ScopeAndLocationString,
									120U
								}));
							}
						}
					}
					catch (Exception ex19)
					{
						ULS.SendTraceTag(800340U, ULSCat.msoulscat_WSS_FeaturesInfrastructure, ULSTraceLevel.High, "Unexpected exception while ending tracing for feature upgrade: {0}.", new object[] { ex19.ToString() });
					}
				}
			}
			return feature.UpgradeExceptions;
		}

		// Token: 0x06005CC8 RID: 23752 RVA: 0x002C537C File Offset: 0x002C357C
		private static void GetWebSiteAppService(SPWeb inWeb, SPSite inSite, SPWebApplication inWebApp, SPWebService inWebService, out SPWeb web, out SPSite site, out SPWebApplication webApp, out SPWebService webService)
		{
			web = inWeb;
			site = inSite;
			webApp = inWebApp;
			webService = inWebService;
			if (inWeb == null && inSite == null && null == inWebApp && null == inWebService)
			{
				throw new ArgumentNullException("inWeb, inSite, inWebApp, inWebService");
			}
			if (site == null && web != null)
			{
				site = web.Site;
			}
			if (null == webApp && site != null)
			{
				webApp = site.WebApplication;
			}
			if (null == webService)
			{
				webService = webApp.WebService;
			}
		}

		// Token: 0x06005CC9 RID: 23753 RVA: 0x002C5404 File Offset: 0x002C3604
		private static SPFeatureCollection GetFeatures(SPFeatureScope scope, SPWeb web, SPSite site, SPWebApplication webApp, SPWebService webService)
		{
			SPFeatureCollection spfeatureCollection;
			switch (scope)
			{
			case SPFeatureScope.Farm:
				spfeatureCollection = webService.Features;
				break;
			case SPFeatureScope.WebApplication:
				spfeatureCollection = webApp.Features;
				break;
			case SPFeatureScope.Site:
				spfeatureCollection = site.Features;
				break;
			case SPFeatureScope.Web:
				spfeatureCollection = web.Features;
				break;
			default:
				throw new NotImplementedException();
			}
			return spfeatureCollection;
		}

		// Token: 0x06005CCA RID: 23754 RVA: 0x002C545C File Offset: 0x002C365C
		private void UpgradeCore(SPFeature feature, SPWebApplication webApp, SPSite site, SPWeb web, bool fForce)
		{
			this.EnsureUpgradeActionsList(fForce);
			foreach (SPFeatureUpgradeAction spfeatureUpgradeAction in this.m_upgradeActions)
			{
				SPLog instance = SPLog.GetInstance(base.GetType());
				TimeSpan actionTimeThresholdInCompatibleMode = SPManager.ActionTimeThresholdInCompatibleMode;
				using (SPMonitoredScope spmonitoredScope = new SPMonitoredScope(this.NameAndIdString, (uint)actionTimeThresholdInCompatibleMode.TotalMilliseconds, new ISPScopedPerformanceMonitor[]
				{
					new SPSqlQueryCounter(),
					new SPRequestUsageCounter()
				}))
				{
					try
					{
						try
						{
							if (instance != null && instance.ShouldLog(LogLevel.Verbose))
							{
								instance.VerboseTag(2474053U, string.Format(CultureInfo.InvariantCulture, "Inspecting feature upgrade action {0} applying to version range [{1}, {2}) for [{3}] with instance version {4} {5}", new object[]
								{
									spfeatureUpgradeAction.ActionName,
									(spfeatureUpgradeAction.VersionRange == null || spfeatureUpgradeAction.VersionRange.BeginVersion == null) ? "null" : spfeatureUpgradeAction.VersionRange.BeginVersion.ToString(),
									(spfeatureUpgradeAction.VersionRange == null || spfeatureUpgradeAction.VersionRange.EndVersion == null) ? "null" : spfeatureUpgradeAction.VersionRange.EndVersion.ToString(),
									this.NameAndIdString,
									feature.Version.ToString(),
									feature.ScopeAndLocationString
								}));
							}
						}
						catch (Exception ex)
						{
							ULS.SendTraceTag(800341U, ULSCat.msoulscat_WSS_FeaturesInfrastructure, ULSTraceLevel.High, "Unexpected exception while tracing feature upgrade action: {0}.", new object[] { ex.ToString() });
						}
						try
						{
							if (!SPVersionRange.InRange(spfeatureUpgradeAction.VersionRange, feature.Version))
							{
								try
								{
									if (instance != null && instance.ShouldLog(LogLevel.Verbose))
									{
										instance.VerboseTag(2474054U, string.Format(CultureInfo.InvariantCulture, "Skipping feature upgrade action {0} applying to version range [{1}, {2}) for [{3}] with instance version {4} {5}", new object[]
										{
											spfeatureUpgradeAction.ActionName,
											(spfeatureUpgradeAction.VersionRange == null || spfeatureUpgradeAction.VersionRange.BeginVersion == null) ? "null" : spfeatureUpgradeAction.VersionRange.BeginVersion.ToString(),
											(spfeatureUpgradeAction.VersionRange == null || spfeatureUpgradeAction.VersionRange.EndVersion == null) ? "null" : spfeatureUpgradeAction.VersionRange.EndVersion.ToString(),
											this.NameAndIdString,
											feature.Version.ToString(),
											feature.ScopeAndLocationString
										}));
									}
								}
								catch (Exception ex2)
								{
									ULS.SendTraceTag(800342U, ULSCat.msoulscat_WSS_FeaturesInfrastructure, ULSTraceLevel.High, "Unexpected exception while tracing skip of feature upgrade action: {0}.", new object[] { ex2.ToString() });
								}
							}
							else
							{
								using (SPFeatureReceiverProperties spfeatureReceiverProperties = new SPFeatureReceiverProperties())
								{
									try
									{
										if (instance != null)
										{
											instance.InfoTag(2474055U, string.Format(CultureInfo.InvariantCulture, "Performing feature upgrade action {0} applying to version range [{1}, {2}) for [{3}] with instance version {4} {5}", new object[]
											{
												spfeatureUpgradeAction.ActionName,
												(spfeatureUpgradeAction.VersionRange == null || spfeatureUpgradeAction.VersionRange.BeginVersion == null) ? "null" : spfeatureUpgradeAction.VersionRange.BeginVersion.ToString(),
												(spfeatureUpgradeAction.VersionRange == null || spfeatureUpgradeAction.VersionRange.EndVersion == null) ? "null" : spfeatureUpgradeAction.VersionRange.EndVersion.ToString(),
												this.NameAndIdString,
												feature.Version.ToString(),
												feature.ScopeAndLocationString
											}));
										}
									}
									catch (Exception ex3)
									{
										ULS.SendTraceTag(800343U, ULSCat.msoulscat_WSS_FeaturesInfrastructure, ULSTraceLevel.High, "Unexpected exception while tracing feature upgrade action: {0}.", new object[] { ex3.ToString() });
									}
									spfeatureReceiverProperties.SetFeature(feature);
									spfeatureReceiverProperties.Definition = this;
									spfeatureUpgradeAction.Upgrading(spfeatureReceiverProperties, webApp, site, web, fForce);
									try
									{
										if (instance != null)
										{
											instance.InfoTag(2474056U, string.Format(CultureInfo.InvariantCulture, "Completed feature upgrade action {0} applying to version range [{1}, {2}) for [{3}] with instance version {4} {5}", new object[]
											{
												spfeatureUpgradeAction.ActionName,
												(spfeatureUpgradeAction.VersionRange == null || spfeatureUpgradeAction.VersionRange.BeginVersion == null) ? "null" : spfeatureUpgradeAction.VersionRange.BeginVersion.ToString(),
												(spfeatureUpgradeAction.VersionRange == null || spfeatureUpgradeAction.VersionRange.EndVersion == null) ? "null" : spfeatureUpgradeAction.VersionRange.EndVersion.ToString(),
												this.NameAndIdString,
												feature.Version.ToString(),
												feature.ScopeAndLocationString
											}));
										}
									}
									catch (Exception ex4)
									{
										ULS.SendTraceTag(2134102U, ULSCat.msoulscat_WSS_FeaturesInfrastructure, ULSTraceLevel.High, "Unexpected exception while tracing feature upgrade action completion: {0}.", new object[] { ex4.ToString() });
									}
								}
							}
						}
						catch (Exception ex5)
						{
							string text = string.Format(CultureInfo.InvariantCulture, "Feature upgrade action '{0}' threw an exception upgrading {1} {2}: {3}", new object[] { spfeatureUpgradeAction.ActionName, this.NameAndIdString, feature.ScopeAndLocationString, ex5.Message });
							bool flag = ex5 is SPFeatureUpgradeInformativeWarningException;
							ULS.SendTraceTag(963014247U, ULSCat.msoulscat_WSS_FeaturesInfrastructure, flag ? ULSTraceLevel.Medium : ULSTraceLevel.High, text);
							if (instance != null)
							{
								if (flag)
								{
									instance.WarningTag(3457999U, text);
								}
								else
								{
									instance.ErrorTag(2474057U, text);
								}
							}
							feature.HandleUpgradeException(ex5, true, false, fForce);
						}
					}
					finally
					{
						foreach (ISPPerformanceMonitor ispperformanceMonitor in spmonitoredScope.Monitors)
						{
							ISPScopedPerformanceMonitor ispscopedPerformanceMonitor = (ISPScopedPerformanceMonitor)ispperformanceMonitor;
							instance.DebugTag(2479203U, string.Format(CultureInfo.InvariantCulture, "[{0}={1}] for feature upgrade action {2} applying to version range [{3}, {4}) for [{5}] with instance version {6} {7}", new object[]
							{
								ispscopedPerformanceMonitor.Name,
								ispscopedPerformanceMonitor.Value.ToString(),
								spfeatureUpgradeAction.ActionName,
								(spfeatureUpgradeAction.VersionRange == null || spfeatureUpgradeAction.VersionRange.BeginVersion == null) ? "null" : spfeatureUpgradeAction.VersionRange.BeginVersion.ToString(),
								(spfeatureUpgradeAction.VersionRange == null || spfeatureUpgradeAction.VersionRange.EndVersion == null) ? "null" : spfeatureUpgradeAction.VersionRange.EndVersion.ToString(),
								this.NameAndIdString,
								feature.Version.ToString(),
								feature.ScopeAndLocationString
							}));
						}
						if (spmonitoredScope.m_ExecutionTime.ValueIsExcessive)
						{
							instance.DebugTag(2479232U, string.Format(CultureInfo.InvariantCulture, "Upgrade action {0} applying to version range [{1}, {2}) for [{3}] with instance version {4} {5} took longer than the allowed threshold [{6}]", new object[]
							{
								spfeatureUpgradeAction.ActionName,
								(spfeatureUpgradeAction.VersionRange == null || spfeatureUpgradeAction.VersionRange.BeginVersion == null) ? "null" : spfeatureUpgradeAction.VersionRange.BeginVersion.ToString(),
								(spfeatureUpgradeAction.VersionRange == null || spfeatureUpgradeAction.VersionRange.EndVersion == null) ? "null" : spfeatureUpgradeAction.VersionRange.EndVersion.ToString(),
								this.NameAndIdString,
								feature.Version.ToString(),
								feature.ScopeAndLocationString,
								actionTimeThresholdInCompatibleMode
							}));
						}
					}
				}
			}
			feature.UpdateCachedFeatureDefinitionInformation(site, web, fForce);
			feature.UpdateFeatureVersion(fForce);
		}

		// Token: 0x170019FB RID: 6651
		// (get) Token: 0x06005CCB RID: 23755 RVA: 0x002C5CC4 File Offset: 0x002C3EC4
		internal string NameAndIdString
		{
			get
			{
				if (this.m_nameAndIdString == null)
				{
					this.m_nameAndIdString = string.Format(CultureInfo.InvariantCulture, "Feature '{0}' (Id: {1}/'{2}')", new object[] { this.DisplayName, this.CompatibilityLevel, this.Id });
				}
				return this.m_nameAndIdString;
			}
		}

		// Token: 0x06005CCC RID: 23756 RVA: 0x002C5D24 File Offset: 0x002C3F24
		internal CultureInfo GetCultureInfo(SPWeb web, SPSite site, SPFeatureScope scope)
		{
			switch (scope)
			{
			case SPFeatureScope.Site:
				return site.RootWeb.LanguageCulture;
			case SPFeatureScope.Web:
				return web.LanguageCulture;
			default:
				return CultureInfo.CurrentCulture;
			}
		}

		// Token: 0x06005CCD RID: 23757 RVA: 0x002C5D60 File Offset: 0x002C3F60
		internal void ProvisionElements(SPFeature feature, CultureInfo culture, IList<SPElementManifest> lstmfst, SPWebApplication webapp, SPSite site, SPWeb web, SPFeatureActivateFlags activateFlags, bool fForce, string hashKeySuffix)
		{
			if (lstmfst != null && lstmfst.Count > 0)
			{
				SPElementDefinitionCollection cachedElementDefinitions = this.GetCachedElementDefinitions(culture, lstmfst, SPElementManifestOperation.Activate.ToString() + "_" + hashKeySuffix);
				feature.ProvisionElements(cachedElementDefinitions, feature.Properties, webapp, site, web, activateFlags, fForce);
			}
		}

		// Token: 0x06005CCE RID: 23758 RVA: 0x002C5DB0 File Offset: 0x002C3FB0
		internal void UnprovisionElements(SPFeature feature, CultureInfo culture, IList<SPElementManifest> lstmfst, SPWebApplication webapp, SPSite site, SPWeb web, bool fForce, string hashKeySuffix)
		{
			if (lstmfst != null && lstmfst.Count > 0)
			{
				this.GetCachedElementDefinitions(culture, lstmfst, SPElementManifestOperation.Deactivate.ToString() + "_" + hashKeySuffix);
			}
		}

		// Token: 0x06005CCF RID: 23759 RVA: 0x002C5DE0 File Offset: 0x002C3FE0
		internal void ValidateFeatureXml(string pathToFeatureAndElementManifestXsdFile)
		{
			XmlTextReader xmlTextReader = this.SPFeatureDefinitionContext.LoadFileAsXmlTextReader(this, "feature.xml");
			Microsoft.SharePoint.Utilities.SPUtility.XsdValidateXml(xmlTextReader, "feature.xml", pathToFeatureAndElementManifestXsdFile, "Feature", new ValidationEventHandler(this.FeatureXmlValidationCallBack));
		}

		// Token: 0x06005CD0 RID: 23760 RVA: 0x002C5E1C File Offset: 0x002C401C
		private void ValidateElementManifestXml(string pathToFeatureAndElementManifestXsdFile)
		{
			this.EnsureElementManifestList();
			foreach (SPElementManifest spelementManifest in this.m_lstmfstActivate)
			{
				spelementManifest.ValidateDefinition(pathToFeatureAndElementManifestXsdFile);
			}
		}

		// Token: 0x06005CD1 RID: 23761 RVA: 0x002C5E78 File Offset: 0x002C4078
		private void ValidateElementFiles()
		{
			this.EnsureGlobalDefinition();
			string text = SPFeatureDefinition.WssPrefix + "ElementManifests/" + SPFeatureDefinition.WssPrefix + "ElementFile";
			XmlNamespaceManager namespaceManager = this.NamespaceManager;
			XmlNodeList xmlNodeList = this.m_xnGlobalDefinition.SelectNodes(text, namespaceManager);
			foreach (object obj in xmlNodeList)
			{
				XmlNode xmlNode = (XmlNode)obj;
				string text2 = Microsoft.SharePoint.Utilities.SPUtility.XmlGetAttrVal(xmlNode, "Location");
				if (string.IsNullOrEmpty(text2))
				{
					throw new ArgumentException(SPResource.GetString("RequiredFeatureAttribute", new object[]
					{
						"Location",
						xmlNode.Name,
						this.Id.ToString()
					}));
				}
				if (!this.SPFeatureDefinitionContext.FileExists(this, text2))
				{
					throw new ArgumentException(SPResource.GetString("MissingFeatureElementFile", new object[] { text2, this.DisplayName, this.Id }));
				}
			}
		}

		// Token: 0x06005CD2 RID: 23762 RVA: 0x002C5FAC File Offset: 0x002C41AC
		private void ValidateElements()
		{
			SPElementDefinitionCollection elementDefinitions = this.GetElementDefinitions(CultureInfo.InvariantCulture);
			foreach (object obj in ((IEnumerable)elementDefinitions))
			{
				SPElementDefinition spelementDefinition = (SPElementDefinition)obj;
				spelementDefinition.Validate();
			}
		}

		// Token: 0x06005CD3 RID: 23763 RVA: 0x002C600C File Offset: 0x002C420C
		private void ValidateActivationDependencies()
		{
			if (this.ActivationDependencies.Count > 0 && this.Hidden && this.FeatureId != new Guid("695B6570-A48B-4A8E-8EA5-26EA7FC1D162"))
			{
				string @string = SPResource.GetString("IllegalHiddenFeatureWithDependencies", new object[] { this.DisplayName, this.Id });
				throw new ArgumentException(@string);
			}
		}

		// Token: 0x06005CD4 RID: 23764 RVA: 0x002C6078 File Offset: 0x002C4278
		internal void ValidateDefinition(string pathToFeatureAndElementManifestXsdFile)
		{
			this.ValidateFeatureXml(pathToFeatureAndElementManifestXsdFile);
			this.ValidateElementManifestXml(pathToFeatureAndElementManifestXsdFile);
			this.ValidateElements();
			this.ValidateElementFiles();
			this.ValidateActivationDependencies();
			if ((this.FeatureDefinitionScope == SPFeatureDefinitionScope.Site || this.FeatureDefinitionScope == SPFeatureDefinitionScope.Web) && ((this.FeatureDefinitionScope == SPFeatureDefinitionScope.Site && this.Scope != SPFeatureScope.Site && this.Scope != SPFeatureScope.Web) || (this.FeatureDefinitionScope == SPFeatureDefinitionScope.Web && this.Scope != SPFeatureScope.Web)))
			{
				string @string = SPResource.GetString(CultureInfo.CurrentCulture, "FeatureActivatedAtWrongScope", new object[]
				{
					this.Id,
					this.Scope.ToString(),
					(this.FeatureDefinitionScope == SPFeatureDefinitionScope.Site) ? SPFeatureScope.Site : SPFeatureScope.Web
				});
				string text = SPResource.GetString(CultureInfo.CurrentCulture, "FeatureFailedValidation", new object[] { this.Id, this.m_pathDefinition }) + ":\n" + @string;
				throw new XmlSchemaException(text);
			}
		}

		// Token: 0x06005CD5 RID: 23765 RVA: 0x002C617C File Offset: 0x002C437C
		internal static void GetFarmFeatureIdSolutionIdAndScope(string pathFeatureDefinition, int compatibilityLevel, out Guid featureId, out Guid solutionId, out SPFeatureScope scope)
		{
			string text = "Features" + Path.DirectorySeparatorChar + pathFeatureDefinition;
			XmlDocument globalXmlDocument = SPXmlDocCache.GetGlobalXmlDocument(text, null, compatibilityLevel);
			SPFeatureDefinition.GetFarmFeatureIdSolutionIdAndScope(pathFeatureDefinition, compatibilityLevel, globalXmlDocument.DocumentElement, out featureId, out solutionId, out scope);
		}

		// Token: 0x06005CD6 RID: 23766 RVA: 0x002C61BC File Offset: 0x002C43BC
		internal static void GetFarmFeatureIdSolutionIdAndScope(string pathFeatureDefinition, int compatibilityLevel, XmlNode xnFeature, out Guid featid, out Guid solid, out SPFeatureScope scope)
		{
			featid = Guid.Empty;
			solid = Guid.Empty;
			scope = SPFeatureScope.ScopeInvalid;
			SPFeatureDefinition.GetFeatureIdAndScope(pathFeatureDefinition, compatibilityLevel, xnFeature, out featid, out scope);
			XmlAttributeCollection attributes = xnFeature.Attributes;
			XmlAttribute xmlAttribute = attributes["SolutionId"];
			if (xmlAttribute != null)
			{
				try
				{
					solid = new Guid(xmlAttribute.Value);
				}
				catch (FormatException)
				{
					throw new ArgumentException(SPResource.GetString(CultureInfo.InvariantCulture, "IllegalSolutionIdentifier", new object[] { xmlAttribute.Value }));
				}
			}
		}

		// Token: 0x06005CD7 RID: 23767 RVA: 0x002C6250 File Offset: 0x002C4450
		[SubsetCallableExcludeMember(SubsetCallableExcludeMemberType.ShimmedTypeOutParam)]
		public static void GetFeatureIdAndScope(string pathFeatureDefinition, out Guid featid, out SPFeatureScope scope)
		{
			SPFeatureDefinition.GetFeatureIdAndScope(pathFeatureDefinition, 15, out featid, out scope);
		}

		// Token: 0x06005CD8 RID: 23768 RVA: 0x002C625C File Offset: 0x002C445C
		internal static void GetFeatureIdAndScope(string pathFeatureDefinition, int compatibilityLevel, out Guid featid, out SPFeatureScope scope)
		{
			if (!Microsoft.SharePoint.Utilities.SPUtility.IsValidCompatibilityLevel(compatibilityLevel))
			{
				throw new SPException(SPResource.GetString("InvalidCompatibilityLevel", new object[] { compatibilityLevel }));
			}
			string text = "Features" + Path.DirectorySeparatorChar + pathFeatureDefinition;
			XmlDocument globalXmlDocument = SPXmlDocCache.GetGlobalXmlDocument(text, null, compatibilityLevel);
			SPFeatureDefinition.GetFeatureIdAndScope(pathFeatureDefinition, compatibilityLevel, globalXmlDocument.DocumentElement, out featid, out scope);
		}

		// Token: 0x06005CD9 RID: 23769 RVA: 0x002C62C0 File Offset: 0x002C44C0
		internal static void GetFeatureIdAndScope(string featureDefinitionPathForErrorMessage, XmlNode xnFeature, out Guid featid, out SPFeatureScope scope)
		{
			SPFeatureDefinition.GetFeatureIdAndScope(featureDefinitionPathForErrorMessage, 15, xnFeature, out featid, out scope);
		}

		// Token: 0x06005CDA RID: 23770 RVA: 0x002C62D0 File Offset: 0x002C44D0
		internal static void GetFeatureIdAndScope(string featureDefinitionPathForErrorMessage, int compatibilityLevel, XmlNode xnFeature, out Guid featid, out SPFeatureScope scope)
		{
			if (!Microsoft.SharePoint.Utilities.SPUtility.IsValidCompatibilityLevel(compatibilityLevel))
			{
				throw new SPException(SPResource.GetString("InvalidCompatibilityLevel", new object[] { compatibilityLevel }));
			}
			featid = Guid.Empty;
			scope = SPFeatureScope.ScopeInvalid;
			if (xnFeature.Name != "Feature")
			{
				throw new ArgumentException(SPResource.GetString(CultureInfo.InvariantCulture, "RequiredFeatureTag", new object[] { "Feature" }));
			}
			XmlAttributeCollection attributes = xnFeature.Attributes;
			XmlAttribute xmlAttribute = attributes["Id"];
			XmlAttribute xmlAttribute2 = attributes["Scope"];
			if (xmlAttribute == null)
			{
				throw new ArgumentException(SPResource.GetString(CultureInfo.InvariantCulture, "RequiredFeatureAttribute", new object[]
				{
					"Id",
					xnFeature.Name,
					Guid.Empty.ToString()
				}));
			}
			if (xmlAttribute2 == null)
			{
				throw new ArgumentException(SPResource.GetString(CultureInfo.InvariantCulture, "RequiredFeatureAttribute", new object[] { "Scope", xnFeature.Name, xmlAttribute.Value }));
			}
			string text = string.Format(CultureInfo.InvariantCulture, "{0}|{1}", new object[] { compatibilityLevel, featureDefinitionPathForErrorMessage });
			try
			{
				featid = new Guid(xmlAttribute.Value);
			}
			catch (FormatException)
			{
				throw new ArgumentException(SPResource.GetString(CultureInfo.InvariantCulture, "IllegalFeatureIdentifier", new object[] { text, xmlAttribute.Value }));
			}
			if (featid == Guid.Empty)
			{
				throw new ArgumentException(SPResource.GetString(CultureInfo.InvariantCulture, "NullFeatureIdentifier", new object[] { text }));
			}
			scope = SPFeature.StringToScope(xmlAttribute2.Value);
		}

		// Token: 0x06005CDB RID: 23771 RVA: 0x002C64BC File Offset: 0x002C46BC
		internal void ActivateInCentralAdmin()
		{
			ULS.SendTraceTag(1668232560U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "Feature Activation: Auto-activating Feature '{0}' (ID: '{1}') in Central Admin context.", new object[] { this.DisplayName, this.m_featid });
			string text = null;
			SPAdministrationWebApplication local = SPAdministrationWebApplication.Local;
			if (local != null)
			{
				text = SPAdministrationWebApplication.Local.GetResponseUri(SPUrlZone.Default).ToString();
			}
			switch (this.Scope)
			{
			case SPFeatureScope.WebApplication:
				SPFeature.ActivateDeactivateFeatureAtWebApplication(true, true, this.FeatureId, this, text, false);
				return;
			case SPFeatureScope.Site:
				SPFeature.ActivateDeactivateFeatureAtSite(true, true, this.FeatureId, this, text, null, false);
				return;
			case SPFeatureScope.Web:
				SPFeature.ActivateDeactivateFeatureAtWeb(true, true, this.FeatureId, this, text, null, false);
				return;
			default:
				return;
			}
		}

		// Token: 0x06005CDC RID: 23772 RVA: 0x002C6574 File Offset: 0x002C4774
		internal void DeactivateOnAllScopes(bool fForce)
		{
			if (this.Scope == SPFeatureScope.Farm)
			{
				SPWebService value = base.Parent.Farm.Services.GetValue<SPWebService>(SPConstants.DefaultLocalObjectName);
				if (value.Features[this.Id] != null && value.Features[this.Id].Definition.CompatibilityLevel == this.CompatibilityLevel)
				{
					value.Features.Remove(this.Id, fForce);
					return;
				}
			}
			else if (this.Scope == SPFeatureScope.WebApplication)
			{
				foreach (SPService spservice in base.Parent.Farm.Services)
				{
					SPWebService spwebService = spservice as SPWebService;
					if (spwebService != null)
					{
						foreach (SPWebApplication spwebApplication in spwebService.WebApplications)
						{
							SPFeature feature = spwebApplication.Features.GetFeature(this.Id);
							if (feature != null && feature.Definition.CompatibilityLevel == this.CompatibilityLevel)
							{
								spwebApplication.Features.Remove(this.Id, fForce);
							}
						}
					}
				}
			}
		}

		// Token: 0x06005CDD RID: 23773 RVA: 0x002C66D4 File Offset: 0x002C48D4
		internal static void ValidatePath(string pathFeatureDefinition)
		{
			if (pathFeatureDefinition != null)
			{
				int num = pathFeatureDefinition.LastIndexOf('\\');
				if (num > 0 && num == pathFeatureDefinition.IndexOf('\\'))
				{
					string text = pathFeatureDefinition.Substring(num + 1);
					if (!string.IsNullOrEmpty(text) && string.Compare(text, "feature.xml", true, CultureInfo.InvariantCulture) == 0)
					{
						return;
					}
				}
			}
			throw new ArgumentException(SPResource.GetString("InvalidFeatureDefinitionPath", new object[] { pathFeatureDefinition }));
		}

		// Token: 0x06005CDE RID: 23774 RVA: 0x002C6740 File Offset: 0x002C4940
		internal static string GetResourceFileFeatureRelativePath(CultureInfo ci)
		{
			string text = "Resources." + ci.Name + ".resx";
			return "Resources" + Path.DirectorySeparatorChar + text;
		}

		// Token: 0x170019FC RID: 6652
		// (get) Token: 0x06005CDF RID: 23775 RVA: 0x002C677A File Offset: 0x002C497A
		internal string SetupFullPath
		{
			get
			{
				if (this.m_setupFullPath == null)
				{
					this.m_setupFullPath = this.SPFeatureDefinitionContext.GetSetupFullPath(this);
				}
				return this.m_setupFullPath;
			}
		}

		// Token: 0x170019FD RID: 6653
		// (get) Token: 0x06005CE0 RID: 23776 RVA: 0x002C679C File Offset: 0x002C499C
		internal bool ForceUnghost
		{
			get
			{
				return this.SPFeatureDefinitionContext.ForceUnghost;
			}
		}

		// Token: 0x170019FE RID: 6654
		// (get) Token: 0x06005CE1 RID: 23777 RVA: 0x002C67A9 File Offset: 0x002C49A9
		internal SPFeatureDefinitionScope FeatureDefinitionScope
		{
			get
			{
				return this.SPFeatureDefinitionContext.FeatureDefinitionScope;
			}
		}

		// Token: 0x170019FF RID: 6655
		// (get) Token: 0x06005CE2 RID: 23778 RVA: 0x002C67B6 File Offset: 0x002C49B6
		internal static string FarmFeaturesRoot
		{
			get
			{
				return SPFeatureDefinition.GetFarmFeaturesRoot(15);
			}
		}

		// Token: 0x06005CE3 RID: 23779 RVA: 0x002C67BF File Offset: 0x002C49BF
		internal static string GetFarmFeaturesRoot(int compatibilityLevel)
		{
			return Microsoft.SharePoint.Utilities.SPUtility.GetVersionedGenericSetupPath("Template" + Path.DirectorySeparatorChar + "Features", compatibilityLevel);
		}

		// Token: 0x06005CE4 RID: 23780 RVA: 0x002C67E0 File Offset: 0x002C49E0
		internal static int GetFeatureManifestVersionFallback(string relativePathToFeatureManifest)
		{
			int num = 15;
			for (int i = 15; i >= 14; i--)
			{
				string text = SPFeatureDefinition.GetFarmFeaturesRoot(i) + Path.DirectorySeparatorChar + relativePathToFeatureManifest;
				new FileIOPermission(FileIOPermissionAccess.Read, text).Assert();
				try
				{
					if (global::System.IO.File.Exists(text))
					{
						num = i;
						break;
					}
				}
				finally
				{
					CodeAccessPermission.RevertAssert();
				}
			}
			return num;
		}

		// Token: 0x06005CE5 RID: 23781 RVA: 0x002C6848 File Offset: 0x002C4A48
		internal static string GetFeaturesRoot(int version, string preVersion)
		{
			if (preVersion == null)
			{
				return SPFeatureDefinition.GetFarmFeaturesRoot(version);
			}
			if (version > 15)
			{
				throw new SPException(SPResource.GetString("InvalidCompatibilityLevel", new object[] { version }));
			}
			version = Microsoft.SharePoint.Utilities.SPUtility.GetSetupPathNumberFromCompatibilityLevel((VcompatibilityLevel)version);
			StringBuilder stringBuilder = new StringBuilder(256);
			stringBuilder.Append(preVersion);
			stringBuilder.Append(version.ToString(CultureInfo.InvariantCulture));
			stringBuilder.Append(Path.DirectorySeparatorChar);
			stringBuilder.Append("Template");
			stringBuilder.Append(Path.DirectorySeparatorChar);
			stringBuilder.Append("Features");
			return stringBuilder.ToString();
		}

		// Token: 0x17001A00 RID: 6656
		// (get) Token: 0x06005CE6 RID: 23782 RVA: 0x002C68EC File Offset: 0x002C4AEC
		internal bool IsAdminScoped
		{
			get
			{
				SPFeatureScope scope = this.Scope;
				return scope == SPFeatureScope.WebApplication || scope == SPFeatureScope.Farm;
			}
		}

		// Token: 0x17001A01 RID: 6657
		// (get) Token: 0x06005CE7 RID: 23783 RVA: 0x002C690C File Offset: 0x002C4B0C
		internal bool Batchable
		{
			get
			{
				if (this.m_fBatchable == null)
				{
					this.m_fBatchable = new bool?((this.ReceiverAssembly == null || this.ReceiverClass == null) && !this.HasElementType(typeof(SPFieldElement)) && !this.HasElementType(typeof(SPContentTypeElement)) && !this.HasElementType(typeof(SPListInstanceElement)) && !this.HasElementType(typeof(SPContentTypeBindingElement)) && !this.HasElementType(typeof(SPEventElement)) && !this.HasElementType(typeof(SPModuleElement)) && !this.HasElementType(typeof(SPDocumentConverterElement)) && !this.HasElementType(typeof(SPWorkflowAssociationElement)) && !this.HasElementType(typeof(SPPropertyBagElement)));
					if (this.HasElementType(typeof(SPCustomActionElement)) && this.FeatureDefinitionScope != SPFeatureDefinitionScope.Farm)
					{
						this.m_fBatchable = new bool?(false);
					}
				}
				return this.m_fBatchable.Value;
			}
		}

		// Token: 0x17001A02 RID: 6658
		// (get) Token: 0x06005CE8 RID: 23784 RVA: 0x002C6A25 File Offset: 0x002C4C25
		internal XmlNamespaceManager NamespaceManager
		{
			get
			{
				if (this.m_nsmgr == null)
				{
					this.m_nsmgr = SPFeatureDefinition.CreateNamespaceManager();
				}
				return this.m_nsmgr;
			}
		}

		// Token: 0x06005CE9 RID: 23785 RVA: 0x002C6A40 File Offset: 0x002C4C40
		internal static XmlNamespaceManager CreateNamespaceManager()
		{
			XmlNameTable xmlNameTable = new NameTable();
			XmlNamespaceManager xmlNamespaceManager = new XmlNamespaceManager(xmlNameTable);
			xmlNamespaceManager.AddNamespace("wss", "http://schemas.microsoft.com/sharepoint/");
			return xmlNamespaceManager;
		}

		// Token: 0x17001A03 RID: 6659
		// (get) Token: 0x06005CEA RID: 23786 RVA: 0x002C6A6B File Offset: 0x002C4C6B
		internal static string WssPrefix
		{
			get
			{
				return "wss:";
			}
		}

		// Token: 0x17001A04 RID: 6660
		// (get) Token: 0x06005CEB RID: 23787 RVA: 0x002C6A74 File Offset: 0x002C4C74
		internal bool HasActivations
		{
			get
			{
				if (this.FeatureDefinitionScope != SPFeatureDefinitionScope.Farm)
				{
					throw new InvalidOperationException();
				}
				bool flag = false;
				if (this.Scope == SPFeatureScope.Farm)
				{
					SPWebService value = base.Parent.Farm.Services.GetValue<SPWebService>(SPConstants.DefaultLocalObjectName);
					if (value.Features[this.Id] != null)
					{
						flag = true;
					}
				}
				else if (this.Scope == SPFeatureScope.WebApplication || this.Scope == SPFeatureScope.Site || this.Scope == SPFeatureScope.Web)
				{
					foreach (SPService spservice in base.Parent.Farm.Services)
					{
						SPWebService spwebService = spservice as SPWebService;
						if (spwebService != null)
						{
							foreach (SPWebApplication spwebApplication in spwebService.WebApplications)
							{
								if (this.Scope == SPFeatureScope.WebApplication)
								{
									SPFeature feature = spwebApplication.Features.GetFeature(this.Id);
									if (feature != null)
									{
										flag = true;
									}
								}
								else
								{
									foreach (SPContentDatabase spcontentDatabase in spwebApplication.ContentDatabases)
									{
										SqlSession sqlSession = spcontentDatabase.SqlSession;
										using (SPSqlCommand spsqlCommand = new SPSqlCommand())
										{
											spsqlCommand.SetQuery("SELECT TOP 1 SiteId, WebId FROM Features where FeatureId='" + this.Id.ToString() + "'");
											using (SqlDataReader sqlDataReader = sqlSession.ExecuteReader(spsqlCommand))
											{
												flag = flag || sqlDataReader.HasRows;
											}
										}
									}
								}
							}
						}
					}
				}
				return flag;
			}
		}

		// Token: 0x17001A05 RID: 6661
		// (get) Token: 0x06005CEC RID: 23788 RVA: 0x002C6CC8 File Offset: 0x002C4EC8
		internal string DirectoryName
		{
			get
			{
				if (this.m_directoryName == null)
				{
					this.m_directoryName = Path.GetDirectoryName(this.ManifestPath);
				}
				return this.m_directoryName;
			}
		}

		// Token: 0x06005CED RID: 23789 RVA: 0x002C6CEC File Offset: 0x002C4EEC
		private void FeatureXmlValidationCallBack(object sender, ValidationEventArgs evtargs)
		{
			XmlSchemaException exception = evtargs.Exception;
			string text;
			if (exception != null)
			{
				text = SPResource.GetString("FeatureFailedValidationWithDetails", new object[] { this.Id, this.m_pathDefinition, exception.LineNumber, exception.LinePosition }) + ":\n" + evtargs.Message;
			}
			else
			{
				text = SPResource.GetString("FeatureFailedValidation", new object[] { this.Id, this.m_pathDefinition }) + ":\n" + evtargs.Message;
			}
			throw new XmlSchemaException(text, exception);
		}

		// Token: 0x06005CEE RID: 23790 RVA: 0x002C6D9C File Offset: 0x002C4F9C
		internal void EnsureGlobalDefinition()
		{
			if (this.m_xnGlobalDefinition == null)
			{
				XmlDocument xmlDocument = this.SPFeatureDefinitionContext.LoadFileAsXmlDocument(this, "feature.xml");
				this.m_xnGlobalDefinition = xmlDocument.DocumentElement;
				this.SetIdFromXml(this.m_xnGlobalDefinition);
			}
		}

		// Token: 0x06005CEF RID: 23791 RVA: 0x002C6DDC File Offset: 0x002C4FDC
		private void EnsureElementManifestList()
		{
			if (this.m_lstmfstActivate == null)
			{
				this.EnsureGlobalDefinition();
				List<SPElementManifest> list = new List<SPElementManifest>();
				string text = SPFeatureDefinition.WssPrefix + "ElementManifests/" + SPFeatureDefinition.WssPrefix + "ElementManifest";
				XmlNamespaceManager namespaceManager = this.NamespaceManager;
				XmlNodeList xmlNodeList = this.m_xnGlobalDefinition.SelectNodes(text, namespaceManager);
				this.AddElementManifestsToList(xmlNodeList, list, null);
				this.m_lstmfstActivate = list;
			}
		}

		// Token: 0x06005CF0 RID: 23792 RVA: 0x002C6E3C File Offset: 0x002C503C
		private void AddElementManifestsToList(XmlNodeList xnlElementManifests, List<SPElementManifest> lstmfstActivate, List<SPElementManifest> lstmfstDeactivate)
		{
			foreach (object obj in xnlElementManifests)
			{
				XmlNode xmlNode = (XmlNode)obj;
				string text = Microsoft.SharePoint.Utilities.SPUtility.XmlGetAttrVal(xmlNode, "Location");
				if (string.IsNullOrEmpty(text))
				{
					throw new ArgumentException(SPResource.GetString("RequiredFeatureAttribute", new object[]
					{
						"Location",
						xmlNode.Name,
						this.Id.ToString()
					}));
				}
				if (!this.SPFeatureDefinitionContext.IsPathSubsumed(this, text))
				{
					throw new ArgumentException(SPResource.GetString("ElementManifestPathInvalidFeatureAttribute", new object[]
					{
						text,
						this.DisplayName,
						this.Id.ToString()
					}));
				}
				SPElementManifest spelementManifest = new SPElementManifest(this, text, SPElementManifestOperation.Activate);
				lstmfstActivate.Add(spelementManifest);
			}
		}

		// Token: 0x06005CF1 RID: 23793 RVA: 0x002C6F50 File Offset: 0x002C5150
		internal static XmlNode GetUpgradeActionsDefinition(XmlNode xnGlobalDefinition, XmlNamespaceManager namespaceManager)
		{
			if (xnGlobalDefinition == null)
			{
				throw new ArgumentNullException("xnGlobalDefinition");
			}
			if (namespaceManager == null)
			{
				throw new ArgumentNullException("namespaceManager");
			}
			string text = SPFeatureDefinition.WssPrefix + "UpgradeActions";
			return xnGlobalDefinition.SelectSingleNode(text, namespaceManager);
		}

		// Token: 0x06005CF2 RID: 23794 RVA: 0x002C6F94 File Offset: 0x002C5194
		private void EnsureUpgradeActionsDefinition()
		{
			if (this.m_upgradeActionsDefinition == null)
			{
				this.EnsureGlobalDefinition();
				XmlNode upgradeActionsDefinition = SPFeatureDefinition.GetUpgradeActionsDefinition(this.m_xnGlobalDefinition, this.NamespaceManager);
				this.m_upgradeActionsDefinition = new SPFeatureUpgradeActionsDefinition(this, upgradeActionsDefinition);
			}
		}

		// Token: 0x06005CF3 RID: 23795 RVA: 0x002C6FCE File Offset: 0x002C51CE
		private void EnsureUpgradeActionsList(bool fForce)
		{
			if (this.m_upgradeActions == null)
			{
				this.EnsureUpgradeActionsDefinition();
				this.m_upgradeActions = this.m_upgradeActionsDefinition.GetUpgradeActions(fForce);
			}
		}

		// Token: 0x06005CF4 RID: 23796 RVA: 0x002C6FF0 File Offset: 0x002C51F0
		internal void DoSPUserFeatureCallout(SPSite site, SPWeb web, SPFeatureCallOutOperation operation, string solutionHash)
		{
			this.DoSPUserFeatureCallout(site, web, operation, solutionHash, null, null, null, null, null);
		}

		// Token: 0x06005CF5 RID: 23797 RVA: 0x002C7038 File Offset: 0x002C5238
		internal void DoSPUserFeatureCallout(SPSite site, SPWeb web, SPFeatureCallOutOperation operation, string solutionHash, string solutionValidatorHash, string solutionValidationErrorUrl, string solutionValidationErrorMessage, string customActionName, IDictionary<string, string> parameters)
		{
			Verify.ArgumentNotNullTag(1717908341U, ULSCat.msoulscat_WSS_UserCode, site, "site");
			SPUserCodeFeatureCallOutContext context = new SPUserCodeFeatureCallOutContext();
			context.AssemblyName = this.ReceiverAssembly;
			context.TypeName = this.ReceiverClass;
			context.Operation = operation;
			context.SiteId = site.ID;
			if (solutionHash == null)
			{
				double num = 0.0;
				bool flag = false;
				SPUserCodeSolutionPackage.GetSolutionInfo(site, null, this.m_guidSolutionId, SPSolutionLevel.Active, out solutionHash, out solutionValidatorHash, out solutionValidationErrorUrl, out solutionValidationErrorMessage, out num, out flag);
				context.ResourceValue = new double?(num);
				context.ResourceQuotaExceeded = new bool?(flag);
			}
			context.SolutionId = this.m_guidSolutionId;
			context.SolutionHash = solutionHash;
			context.SolutionValidatorsHash = solutionValidatorHash;
			context.SolutionValidationErrorUrl = solutionValidationErrorUrl;
			context.SolutionValidationErrorMessage = solutionValidationErrorMessage;
			context.FeatureScope = this.Scope;
			context.FeatureId = this.FeatureId;
			if (web != null)
			{
				context.WebId = web.ID;
			}
			context.CustomActionName = customActionName;
			context.SetParameters(parameters);
			Microsoft.SharePoint.Utilities.SecurityContext.RunAsProcess(delegate
			{
				SPUserCodeExecutionManager.Current.Execute(typeof(SPUserCodeFeatureCallOutWrapper), site, context);
			});
		}

		// Token: 0x06005CF6 RID: 23798 RVA: 0x002C71B4 File Offset: 0x002C53B4
		private void DoInstallationCallout(SPSite site, string solutionHash, bool fInstall)
		{
			if (this.ReceiverAssembly != null && this.ReceiverClass != null)
			{
				string text = "FeatureInstalled";
				if (!fInstall)
				{
					text = "FeatureUninstalling";
				}
				ULS.SendTraceTag(946614383U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, string.Format(CultureInfo.InvariantCulture, "Feature Installation: Calling {0} method for Feature '{1}' (ID: '{2}', Compatibility Level: {3}).", new object[] { text, this.DisplayName, this.m_featid, this.m_compatibilityLevel }));
				bool flag = false;
				try
				{
					if (this.ReceiverObject != null)
					{
						flag = true;
					}
				}
				catch (ArgumentException)
				{
				}
				catch (InvalidOperationException)
				{
				}
				if (!flag && this.FeatureDefinitionScope == SPFeatureDefinitionScope.Site)
				{
					SPFeatureCallOutOperation spfeatureCallOutOperation = (fInstall ? SPFeatureCallOutOperation.FeatureInstalled : SPFeatureCallOutOperation.FeatureUninstalling);
					this.DoSPUserFeatureCallout(site, null, spfeatureCallOutOperation, solutionHash);
					return;
				}
				try
				{
					using (SPFeatureReceiverProperties spfeatureReceiverProperties = new SPFeatureReceiverProperties())
					{
						spfeatureReceiverProperties.Definition = this;
						if (fInstall)
						{
							this.ReceiverObject.FeatureInstalled(spfeatureReceiverProperties);
						}
						else
						{
							this.ReceiverObject.FeatureUninstalling(spfeatureReceiverProperties);
						}
					}
				}
				catch (Exception ex)
				{
					string text2 = string.Format(CultureInfo.InvariantCulture, "Feature receiver assembly '{0}', class '{1}', method '{2}' for feature '{3}' threw an exception: {4}", new object[]
					{
						this.ReceiverAssembly,
						this.ReceiverClass,
						text,
						this.m_featid,
						ex.ToString()
					});
					ULS.SendTraceTag(591552U, ULSCat.msoulscat_WSS_FeaturesInfrastructure, ULSTraceLevel.High, "{0}", new object[] { text2 });
					throw;
				}
			}
		}

		// Token: 0x06005CF7 RID: 23799 RVA: 0x002C7354 File Offset: 0x002C5554
		internal static void AddElementDefinitionsToCollection(CultureInfo culture, SPElementDefinitionCollection elemdefcoll, IList<SPElementManifest> lstmfst)
		{
			foreach (SPElementManifest spelementManifest in lstmfst)
			{
				XmlNodeList xmlNodeList = null;
				XmlNodeList xmlNodeList2 = null;
				spelementManifest.GetElementNodes(culture, out xmlNodeList, out xmlNodeList2);
				if (xmlNodeList != null && xmlNodeList2 != null)
				{
					for (int i = 0; i < xmlNodeList.Count; i++)
					{
						XmlNode xmlNode = xmlNodeList.Item(i);
						XmlNode xmlNode2 = xmlNodeList2.Item(i);
						if (xmlNode.NodeType == XmlNodeType.Element)
						{
							elemdefcoll.AddFromXml(xmlNode, xmlNode2, spelementManifest);
						}
					}
				}
			}
		}

		// Token: 0x06005CF8 RID: 23800 RVA: 0x002C73E8 File Offset: 0x002C55E8
		internal void FlushCachedDefinition()
		{
			this.m_xnGlobalDefinition = null;
		}

		// Token: 0x06005CF9 RID: 23801 RVA: 0x002C73F1 File Offset: 0x002C55F1
		internal void RemoveSolutionId()
		{
			this.m_guidSolutionId = Guid.Empty;
		}

		// Token: 0x17001A06 RID: 6662
		// (get) Token: 0x06005CFA RID: 23802 RVA: 0x002C7400 File Offset: 0x002C5600
		internal int Hash
		{
			get
			{
				if (this.Version != null)
				{
					return this.Version.GetHashCode() ^ this.Id.GetHashCode();
				}
				return this.Id.GetHashCode();
			}
		}

		// Token: 0x06005CFB RID: 23803 RVA: 0x002C7450 File Offset: 0x002C5650
		internal SPActivateFeatureOnSiteMaster GetActivateOnSiteMasterRecursive(SPSite site, SPWeb web)
		{
			if (this.m_activateOnSiteMaster == null)
			{
				this.m_activateOnSiteMaster = new SPActivateFeatureOnSiteMaster?(this.ActivateOnSiteMaster);
				if (this.m_activateOnSiteMaster != SPActivateFeatureOnSiteMaster.False)
				{
					IList<SPFeatureDependency> list = this.UniqueSortedActivationDepedencies(site, web, true);
					foreach (SPFeatureDependency spfeatureDependency in list)
					{
						SPFeatureDefinition definition = SPFeatureDefinition.GetDefinition(spfeatureDependency.FeatureId, site, web);
						if (definition.Scope == SPFeatureScope.Web || definition.Scope == SPFeatureScope.Site)
						{
							if (definition.ActivateOnSiteMaster == SPActivateFeatureOnSiteMaster.False)
							{
								this.m_activateOnSiteMaster = new SPActivateFeatureOnSiteMaster?(SPActivateFeatureOnSiteMaster.False);
								break;
							}
							if (definition.ActivateOnSiteMaster == SPActivateFeatureOnSiteMaster.Partial)
							{
								if (this.m_activateOnSiteMaster == SPActivateFeatureOnSiteMaster.True)
								{
									throw new ArgumentException(SPResource.GetString("FeatureActivateOnSiteMasterDependencyException", new object[] { this.DisplayName, this.Id, definition.DisplayName, definition.Id }));
								}
								this.m_activateOnSiteMaster = new SPActivateFeatureOnSiteMaster?(SPActivateFeatureOnSiteMaster.Partial);
							}
						}
					}
				}
			}
			return this.m_activateOnSiteMaster.Value;
		}

		// Token: 0x06005CFC RID: 23804 RVA: 0x002C75B0 File Offset: 0x002C57B0
		private SPVolatileCache<Type, bool> ConstructHasElementDict()
		{
			SPElementDefinitionCollection elementDefinitions = this.GetElementDefinitions(CultureInfo.InvariantCulture);
			SPVolatileCache<Type, bool> spvolatileCache = new SPVolatileCache<Type, bool>();
			Dictionary<string, Type> elementTypesDict = SPElementDefinition.ElementTypesDict;
			foreach (Type type in elementTypesDict.Values)
			{
				spvolatileCache[type] = false;
			}
			foreach (object obj in ((IEnumerable)elementDefinitions))
			{
				SPElementDefinition spelementDefinition = (SPElementDefinition)obj;
				Type type2 = spelementDefinition.GetType();
				spvolatileCache[type2] = true;
			}
			return spvolatileCache;
		}

		// Token: 0x06005CFD RID: 23805 RVA: 0x002C7674 File Offset: 0x002C5874
		private XmlNode GetAppDisplayDataDefinition(CultureInfo cultureInfo)
		{
			if (SPFeatureDefinitionScope.Farm != this.FeatureDefinitionScope)
			{
				return null;
			}
			XmlNode xmlNode;
			if (cultureInfo == null)
			{
				this.EnsureGlobalDefinition();
				xmlNode = this.m_xnGlobalDefinition;
			}
			else
			{
				xmlNode = this.GetXmlDefinition(cultureInfo);
			}
			string text = SPFeatureDefinition.WssPrefix + "AppDisplayData";
			XmlNamespaceManager namespaceManager = this.NamespaceManager;
			return xmlNode.SelectSingleNode(text, namespaceManager);
		}

		// Token: 0x040037C7 RID: 14279
		internal const string m_tagActivationDependency = "ActivationDependency";

		// Token: 0x040037C8 RID: 14280
		internal const string m_tagActivationDependencies = "ActivationDependencies";

		// Token: 0x040037C9 RID: 14281
		internal const string m_tagFeature = "Feature";

		// Token: 0x040037CA RID: 14282
		internal const string m_tagProperties = "Properties";

		// Token: 0x040037CB RID: 14283
		internal const string m_tagProperty = "Property";

		// Token: 0x040037CC RID: 14284
		internal const string m_tagElementFile = "ElementFile";

		// Token: 0x040037CD RID: 14285
		internal const string m_tagElementManifests = "ElementManifests";

		// Token: 0x040037CE RID: 14286
		internal const string m_tagElementManifest = "ElementManifest";

		// Token: 0x040037CF RID: 14287
		internal const string m_tagUpgradeActions = "UpgradeActions";

		// Token: 0x040037D0 RID: 14288
		internal const string m_tagAppDisplayData = "AppDisplayData";

		// Token: 0x040037D1 RID: 14289
		internal const string m_attrActivateOnDefault = "ActivateOnDefault";

		// Token: 0x040037D2 RID: 14290
		internal const string m_attrActivateOnSiteMaster = "ActivateOnSiteMaster";

		// Token: 0x040037D3 RID: 14291
		internal const string m_attrAlwaysForceInstall = "AlwaysForceInstall";

		// Token: 0x040037D4 RID: 14292
		internal const string m_attrAutoActivateInCentralAdmin = "AutoActivateInCentralAdmin";

		// Token: 0x040037D5 RID: 14293
		internal const string m_attrDefaultResourceFile = "DefaultResourceFile";

		// Token: 0x040037D6 RID: 14294
		internal const string m_attrDescription = "Description";

		// Token: 0x040037D7 RID: 14295
		internal const string m_attrFeatureId = "FeatureId";

		// Token: 0x040037D8 RID: 14296
		internal const string m_attrHidden = "Hidden";

		// Token: 0x040037D9 RID: 14297
		internal const string m_attrReceiverAssembly = "ReceiverAssembly";

		// Token: 0x040037DA RID: 14298
		internal const string m_attrReceiverClass = "ReceiverClass";

		// Token: 0x040037DB RID: 14299
		internal const string m_attrImageUrl = "ImageUrl";

		// Token: 0x040037DC RID: 14300
		internal const string m_attrImageUrlAltText = "ImageUrlAltText";

		// Token: 0x040037DD RID: 14301
		internal const string m_attrId = "Id";

		// Token: 0x040037DE RID: 14302
		internal const string m_attrVisibilityFlight = "VisibilityFlight";

		// Token: 0x040037DF RID: 14303
		internal const string m_attrKey = "Key";

		// Token: 0x040037E0 RID: 14304
		internal const string m_attrLocation = "Location";

		// Token: 0x040037E1 RID: 14305
		internal const string m_attrRequireResources = "RequireResources";

		// Token: 0x040037E2 RID: 14306
		internal const string m_attrScope = "Scope";

		// Token: 0x040037E3 RID: 14307
		internal const string m_attrSolutionId = "SolutionId";

		// Token: 0x040037E4 RID: 14308
		internal const string m_attrTitle = "Title";

		// Token: 0x040037E5 RID: 14309
		internal const string m_attrValue = "Value";

		// Token: 0x040037E6 RID: 14310
		internal const string m_attrVersion = "Version";

		// Token: 0x040037E7 RID: 14311
		internal const string m_attrUIVersion = "UIVersion";

		// Token: 0x040037E8 RID: 14312
		internal const string m_attrSkipForGhostedViews = "MayExcludeGhostedViews";

		// Token: 0x040037E9 RID: 14313
		internal const string m_attrExpFeatureToggle = "CustomActionsFlightId";

		// Token: 0x040037EA RID: 14314
		internal const string s_attrAsyncActivationFlightId = "AsyncActivationFlightId";

		// Token: 0x040037EB RID: 14315
		internal const string s_attrActivateOnSiteMasterOverride = "ActivateOnSiteMasterOverride";

		// Token: 0x040037EC RID: 14316
		internal const string m_pathFeatureXml = "feature.xml";

		// Token: 0x040037ED RID: 14317
		internal const string m_pathFeatures = "Features";

		// Token: 0x040037EE RID: 14318
		internal const string m_pathTemplate = "Template";

		// Token: 0x040037EF RID: 14319
		internal const int MinimumFeatureLocation = 12;

		// Token: 0x040037F0 RID: 14320
		internal const int MinimumCompatibilityLevel = 14;

		// Token: 0x040037F1 RID: 14321
		private const string s_pathResourcesBaseFileName = "Resources";

		// Token: 0x040037F2 RID: 14322
		private const string s_pathResourcesSubdir = "Resources";

		// Token: 0x040037F3 RID: 14323
		internal const string m_msgFeatureReceiverThrewException = "Feature receiver assembly '{0}', class '{1}', method '{2}' for feature '{3}' threw an exception: {4}";

		// Token: 0x040037F4 RID: 14324
		internal const string m_msgElementManifestSchemaException = "Schema validation failed for feature '{0}', element manifest '{1}': {2}";

		// Token: 0x040037F5 RID: 14325
		internal const string m_msgFailedToAddFeatureIdsToList = "Feature collection is null when adding feature IDs in element querying, web '{1}'. Skipping.";

		// Token: 0x040037F6 RID: 14326
		internal const string m_msgNoDefinitionSkipFeature = "Failed to determine definition for Feature with ID '{0}'.  Skipping this feature for element querying consideration.";

		// Token: 0x040037F7 RID: 14327
		internal const string m_msgFallbackFailedSkipFeature = "Failed to fallback to the definition of version '{0}' for Feature with ID '{1}'.  Skipping this feature for element querying consideration.";

		// Token: 0x040037F8 RID: 14328
		internal const string m_msgExceptionThrownSkipFeature = "Exception thrown while determining definition for Feature with ID '{0}': {2}.  Skipping this feature for element querying consideration.";

		// Token: 0x040037F9 RID: 14329
		internal const string m_msgFeatureUpgrade = "Feature Upgrade: Upgrading Feature '{0}' (ID: '{1}').  ";

		// Token: 0x040037FA RID: 14330
		private string m_upgradeAssemblyName;

		// Token: 0x040037FB RID: 14331
		private string m_upgradeClassName;

		// Token: 0x040037FC RID: 14332
		[Persisted]
		private string m_pathDefinition;

		// Token: 0x040037FD RID: 14333
		private XmlNode m_xnGlobalDefinition;

		// Token: 0x040037FE RID: 14334
		private XmlNamespaceManager m_nsmgr;

		// Token: 0x040037FF RID: 14335
		[Persisted]
		private Guid m_guidSolutionId;

		// Token: 0x04003800 RID: 14336
		private SPFeatureDefinitionContext m_featureDefinitionContext;

		// Token: 0x04003801 RID: 14337
		private string m_directoryName;

		// Token: 0x04003802 RID: 14338
		private string m_rootDirectory;

		// Token: 0x04003803 RID: 14339
		private string m_setupFullPath;

		// Token: 0x04003804 RID: 14340
		[Persisted]
		private Guid m_featid;

		// Token: 0x04003805 RID: 14341
		[Persisted]
		private int m_compatibilityLevel;

		// Token: 0x04003806 RID: 14342
		private List<SPElementManifest> m_lstmfstActivate;

		// Token: 0x04003807 RID: 14343
		private SPFeatureUpgradeActionsDefinition m_upgradeActionsDefinition;

		// Token: 0x04003808 RID: 14344
		private IList<SPFeatureUpgradeAction> m_upgradeActions;

		// Token: 0x04003809 RID: 14345
		private bool? m_fShowInStorefront;

		// Token: 0x0400380A RID: 14346
		private bool? m_fBatchable;

		// Token: 0x0400380B RID: 14347
		private string m_nameAndIdString;

		// Token: 0x0400380C RID: 14348
		private bool m_activationDependenciesSorted;

		// Token: 0x0400380D RID: 14349
		private SPFeatureReceiver m_frcv;

		// Token: 0x0400380E RID: 14350
		private SPFeaturePropertyCollection m_props;

		// Token: 0x0400380F RID: 14351
		private SPFeatureDependencyCollection m_featdepcoll;

		// Token: 0x04003810 RID: 14352
		private List<SPFeatureDependency> m_lstfeatDependenciesTransitiveClosure;

		// Token: 0x04003811 RID: 14353
		private SPVolatileCache<string, SPElementDefinitionCollection> m_dictElementCollections = new SPVolatileCache<string, SPElementDefinitionCollection>();

		// Token: 0x04003812 RID: 14354
		private SPVolatileCache<Type, bool> m_dictHasElement;

		// Token: 0x04003813 RID: 14355
		private SPVolatileCache<int, bool> m_dictSupportsLanguage;

		// Token: 0x04003814 RID: 14356
		private SPActivateFeatureOnSiteMaster? m_activateOnSiteMaster;

		// Token: 0x04003815 RID: 14357
		internal static Guid ms_featidTeamCollab = new Guid("00BFEA71-4EA5-48D4-A4AD-7EA5C011ABE5");

		// Token: 0x020008C2 RID: 2242
		internal class ActivationDependencyComparer : IComparer<SPFeatureDefinition>
		{
			// Token: 0x06005CFF RID: 23807 RVA: 0x002C76DA File Offset: 0x002C58DA
			internal ActivationDependencyComparer(SPSite site, SPWeb web)
			{
				this.m_site = site;
				this.m_web = web;
			}

			// Token: 0x06005D00 RID: 23808 RVA: 0x002C76F0 File Offset: 0x002C58F0
			int IComparer<SPFeatureDefinition>.Compare(SPFeatureDefinition featdef1, SPFeatureDefinition featdef2)
			{
				int num = 0;
				if (featdef1 == null)
				{
					if (featdef2 == null)
					{
						num = 0;
					}
					else
					{
						num = 1;
					}
				}
				else if (featdef2 == null)
				{
					num = -1;
				}
				else if (featdef1.Scope < featdef2.Scope)
				{
					num = -1;
				}
				else if (featdef1.Scope > featdef2.Scope)
				{
					num = 1;
				}
				else
				{
					foreach (SPFeatureDependency spfeatureDependency in featdef1.TransitiveClosureActivationDependencies(this.m_site, this.m_web, false))
					{
						if (spfeatureDependency.FeatureId == featdef2.Id)
						{
							num = 1;
						}
					}
					foreach (SPFeatureDependency spfeatureDependency2 in featdef2.TransitiveClosureActivationDependencies(this.m_site, this.m_web, false))
					{
						if (spfeatureDependency2.FeatureId == featdef1.Id)
						{
							num = -1;
						}
					}
				}
				return num;
			}

			// Token: 0x04003816 RID: 14358
			private SPSite m_site;

			// Token: 0x04003817 RID: 14359
			private SPWeb m_web;
		}

		// Token: 0x020008C3 RID: 2243
		internal class ActivationDependencyComparerUsingDep : IComparer<SPFeatureDependency>
		{
			// Token: 0x06005D01 RID: 23809 RVA: 0x002C781C File Offset: 0x002C5A1C
			internal ActivationDependencyComparerUsingDep(SPSite site, SPWeb web)
			{
				this.m_site = site;
				this.m_web = web;
			}

			// Token: 0x06005D02 RID: 23810 RVA: 0x002C7834 File Offset: 0x002C5A34
			int IComparer<SPFeatureDependency>.Compare(SPFeatureDependency featdep1, SPFeatureDependency featdep2)
			{
				int num = 0;
				if (featdep1 == null)
				{
					if (featdep2 == null)
					{
						num = 0;
					}
					else
					{
						num = 1;
					}
				}
				else if (featdep2 == null)
				{
					num = -1;
				}
				else
				{
					SPFeatureDefinition definition = SPFeatureDefinition.GetDefinition(featdep1.FeatureId, this.m_site, this.m_web);
					SPFeatureDefinition definition2 = SPFeatureDefinition.GetDefinition(featdep2.FeatureId, this.m_site, this.m_web);
					if (definition.Scope < definition2.Scope)
					{
						num = -1;
					}
					else if (definition.Scope > definition2.Scope)
					{
						num = 1;
					}
					else
					{
						foreach (SPFeatureDependency spfeatureDependency in definition.TransitiveClosureActivationDependencies(this.m_site, this.m_web, false))
						{
							if (spfeatureDependency.FeatureId == featdep2.FeatureId)
							{
								num = 1;
							}
						}
						foreach (SPFeatureDependency spfeatureDependency2 in definition2.TransitiveClosureActivationDependencies(this.m_site, this.m_web, false))
						{
							if (spfeatureDependency2.FeatureId == featdep1.FeatureId)
							{
								num = -1;
							}
						}
					}
				}
				return num;
			}

			// Token: 0x04003818 RID: 14360
			private SPSite m_site;

			// Token: 0x04003819 RID: 14361
			private SPWeb m_web;
		}
	}
}
