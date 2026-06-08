using System;
using System.Collections;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Security;
using System.Security.Permissions;
using System.Text;
using System.Web;
using System.Xml;
using Microsoft.BusinessData.MetadataModel;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Client;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Internal;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;
using Microsoft.SharePoint.WebPartPages;

namespace Microsoft.SharePoint
{
	// Token: 0x020016F4 RID: 5876
	[SubsetCallableType]
	[ClientCallableType(Name = "View", ServerTypeId = "{2399F45D-1784-4965-9A5F-A3415790A0D0}", FactoryType = typeof(SPObjectFactory), ObjectUrlPathPropertyName = "Microsoft.SharePoint.SPObjectUrlPath.GetUrlPath", EntityKeyPropertyNames = "ID", PatchUpdateMethodClientName = "Update", PutUpdateMethodClientName = "Update", DeleteMethodClientName = "DeleteObject", ObjectIdentityPropertyName = "CanonicalId", SampleUrl = "{apiroot}/web/lists({listid})/Views({viewid})")]
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
	public class SPView
	{
		// Token: 0x0600EF5B RID: 61275 RVA: 0x005DE450 File Offset: 0x005DC650
		internal SPView(SPViewCollection views, object[,] arrViewSchema, int index)
		{
			this.m_Views = views;
			this.m_arrViewSchema = arrViewSchema;
			this.m_Index = index;
			this.m_bExistsInDatabase = true;
		}

		// Token: 0x0600EF5C RID: 61276 RVA: 0x005DE487 File Offset: 0x005DC687
		[SubsetCallableExcludeMember(SubsetCallableExcludeMemberType.UnsupportedExternalType)]
		internal SPView(SPViewCollection views, XmlDocument xd)
		{
			this.m_Views = views;
			this.m_Index = -1;
			this.m_xdView = xd;
			this.m_bFullBlownXmlDoc = true;
		}

		// Token: 0x0600EF5D RID: 61277 RVA: 0x005DE4BE File Offset: 0x005DC6BE
		[SubsetCallableExcludeMember(SubsetCallableExcludeMemberType.UnsupportedExternalType)]
		public SPView(SPList list, XmlDocument xd)
			: this(list.Views, xd)
		{
		}

		// Token: 0x17004936 RID: 18742
		// (get) Token: 0x0600EF5E RID: 61278 RVA: 0x005DE4CD File Offset: 0x005DC6CD
		public SPViewCollection Views
		{
			get
			{
				return this.m_Views;
			}
		}

		// Token: 0x17004937 RID: 18743
		// (get) Token: 0x0600EF5F RID: 61279 RVA: 0x005DE4D5 File Offset: 0x005DC6D5
		public SPList ParentList
		{
			get
			{
				return this.m_Views.List;
			}
		}

		// Token: 0x17004938 RID: 18744
		// (get) Token: 0x0600EF60 RID: 61280 RVA: 0x005DE4E2 File Offset: 0x005DC6E2
		[ClientCallableConstraint(Type = ClientCallableConstraintType.NotNull)]
		[ClientCallable]
		public SPViewFieldCollection ViewFields
		{
			get
			{
				if (this.m_xdView != null && this.m_bFullBlownXmlDoc)
				{
					return new SPViewFieldCollection(this, this.Node);
				}
				return new SPViewFieldCollection(this, this.GetInnerXmlForNode("ViewFields"));
			}
		}

		// Token: 0x0600EF61 RID: 61281 RVA: 0x005DE514 File Offset: 0x005DC714
		public bool AllowsField(SPField fldCandidate)
		{
			bool flag = true;
			if (this.ParentList != null && this.ParentList.HasExternalDataSource)
			{
				flag = SPExternalList.FieldAllowedForSPView(fldCandidate, this);
			}
			return flag;
		}

		// Token: 0x17004939 RID: 18745
		// (get) Token: 0x0600EF62 RID: 61282 RVA: 0x005DE544 File Offset: 0x005DC744
		internal IView FinderView
		{
			get
			{
				if (this.m_iviewFinder == null)
				{
					SPList parentList = this.ParentList;
					if (parentList != null && parentList.HasExternalDataSource)
					{
						XmlNode nodeFromXmlDom = this.GetNodeFromXmlDom("Method");
						SPListDataSource dataSource = parentList.DataSource;
						IMethodInstance methodInstance = dataSource.DetermineFinderByMethodXml(nodeFromXmlDom);
						this.m_iviewFinder = dataSource.Entity.GetFinderView(methodInstance.Name);
					}
				}
				return this.m_iviewFinder;
			}
		}

		// Token: 0x1700493A RID: 18746
		// (get) Token: 0x0600EF63 RID: 61283 RVA: 0x005DE5A3 File Offset: 0x005DC7A3
		// (set) Token: 0x0600EF64 RID: 61284 RVA: 0x005DE5B0 File Offset: 0x005DC7B0
		internal string InternalName
		{
			get
			{
				return this.GetAttributeValue("Name");
			}
			set
			{
				this.SetAttributeValue("Name", value);
			}
		}

		// Token: 0x1700493B RID: 18747
		// (get) Token: 0x0600EF65 RID: 61285 RVA: 0x005DE5BF File Offset: 0x005DC7BF
		// (set) Token: 0x0600EF66 RID: 61286 RVA: 0x005DE5C7 File Offset: 0x005DC7C7
		internal bool ExistsInDatabase
		{
			get
			{
				return this.m_bExistsInDatabase;
			}
			set
			{
				this.m_bExistsInDatabase = value;
			}
		}

		// Token: 0x1700493C RID: 18748
		// (get) Token: 0x0600EF67 RID: 61287 RVA: 0x005DE5D0 File Offset: 0x005DC7D0
		public SPFileLevel Level
		{
			get
			{
				string attributeValue = this.GetAttributeValue("Level");
				if (attributeValue != null)
				{
					return (SPFileLevel)Convert.ToByte(attributeValue, 10);
				}
				return SPFileLevel.Published;
			}
		}

		// Token: 0x1700493D RID: 18749
		// (get) Token: 0x0600EF68 RID: 61288 RVA: 0x005DE5F6 File Offset: 0x005DC7F6
		internal uint Flags
		{
			get
			{
				if (this.m_arrViewSchema != null)
				{
					return (uint)this.m_arrViewSchema[2, this.m_Index];
				}
				return 0U;
			}
		}

		// Token: 0x1700493E RID: 18750
		// (get) Token: 0x0600EF69 RID: 61289 RVA: 0x005DE619 File Offset: 0x005DC819
		[ClientCallableConstraint(Type = ClientCallableConstraintType.NotEmpty)]
		[ClientCallable(Name = "Id")]
		public Guid ID
		{
			get
			{
				if (!this.m_bExistsInDatabase)
				{
					return Guid.Empty;
				}
				return new Guid(this.InternalName);
			}
		}

		// Token: 0x1700493F RID: 18751
		// (get) Token: 0x0600EF6A RID: 61290 RVA: 0x005DE634 File Offset: 0x005DC834
		internal string CanonicalId
		{
			get
			{
				return SPObjectFactory.GetViewCanonicalId(this);
			}
		}

		// Token: 0x17004940 RID: 18752
		// (get) Token: 0x0600EF6B RID: 61291 RVA: 0x005DE63C File Offset: 0x005DC83C
		// (set) Token: 0x0600EF6C RID: 61292 RVA: 0x005DE6D0 File Offset: 0x005DC8D0
		[ClientCallableConstraint(Type = ClientCallableConstraintType.MaxLength, Value = 255)]
		[ClientCallableConstraint(Type = ClientCallableConstraintType.NotNull)]
		[ClientCallable]
		public string Title
		{
			get
			{
				string text;
				if (this.PersonalView || CultureInfo.CurrentUICulture.LCID == this.m_Views.List.Lists.Web.UICulture.LCID || this.TitleResource == null)
				{
					text = this.GetAttributeValue("DisplayName");
					if (!string.IsNullOrEmpty(text) && text.StartsWith("$Resources", StringComparison.Ordinal))
					{
						text = SPUtility.GetLocalizedString(text, "core", (uint)CultureInfo.CurrentUICulture.LCID);
					}
				}
				else
				{
					text = this.TitleResource.Value;
				}
				return text;
			}
			set
			{
				if (!SPUtility.StsCompareStrings(this.Title, value))
				{
					if (!this.PersonalView && this.TitleResource != null)
					{
						this.TitleResource.Value = value;
					}
					if (this.PersonalView || CultureInfo.CurrentUICulture.LCID == this.m_Views.List.Lists.Web.UICulture.LCID)
					{
						this.SetAttributeValue("DisplayName", value);
						this.m_bTitleDirty = true;
					}
				}
			}
		}

		// Token: 0x17004941 RID: 18753
		// (get) Token: 0x0600EF6D RID: 61293 RVA: 0x005DE750 File Offset: 0x005DC950
		public SPUserResource TitleResource
		{
			get
			{
				if (this.m_titleResource == null && !string.IsNullOrEmpty(this.InternalName))
				{
					SPWeb web = this.m_Views.List.Lists.Web;
					this.m_titleResource = this.m_Views.List.UserResources["_ViewTitle" + this.InternalName];
					if (this.m_titleResource == null)
					{
						string text = this.GetAttributeValue("DisplayName");
						if (!string.IsNullOrEmpty(text))
						{
							string text2 = text;
							if (text.StartsWith("$Resources", StringComparison.Ordinal))
							{
								text = SPUtility.GetLocalizedString(text2, "core", web.Language);
							}
							this.m_titleResource = new SPUserResource("_ViewTitle" + this.InternalName, text, SPResourceType.SingleLine, this.m_Views.List, text2, web.UICulture, false);
						}
					}
				}
				return this.m_titleResource;
			}
		}

		// Token: 0x17004942 RID: 18754
		// (get) Token: 0x0600EF6E RID: 61294 RVA: 0x005DE82F File Offset: 0x005DCA2F
		[ClientCallableConstraint(FixedId = "a", Type = ClientCallableConstraintType.RegularExpression, Value = "HTML|GRID|CALENDAR|RECURRENCE|CHART|GANTT")]
		[ClientCallable(Name = "ViewType")]
		public string Type
		{
			get
			{
				return this.GetAttributeValue("Type");
			}
		}

		// Token: 0x17004943 RID: 18755
		// (get) Token: 0x0600EF6F RID: 61295 RVA: 0x005DE83C File Offset: 0x005DCA3C
		// (set) Token: 0x0600EF70 RID: 61296 RVA: 0x005DE849 File Offset: 0x005DCA49
		private SPViewCollection.SPViewType InternalType
		{
			get
			{
				return SPViewCollection.StringToSPViewType(this.Type);
			}
			set
			{
				this.SetAttributeValue("Type", SPViewCollection.SPViewTypeToString(value));
			}
		}

		// Token: 0x17004944 RID: 18756
		// (get) Token: 0x0600EF71 RID: 61297 RVA: 0x005DE85D File Offset: 0x005DCA5D
		[ClientCallable]
		[PoundPercentUnsafe(ID = "219a3f2c-979d-40f0-8ea0-82bc4d30ae89", AlternateNotImplemented = true)]
		[ClientCallableConstraint(FixedId = "validUrl", Type = ClientCallableConstraintType.Custom, Value = "It MUST be a server-relative URL or an absolute URL.")]
		public string ImageUrl
		{
			get
			{
				return this.GetAttributeValue("ImageUrl");
			}
		}

		// Token: 0x17004945 RID: 18757
		// (get) Token: 0x0600EF72 RID: 61298 RVA: 0x005DE86A File Offset: 0x005DCA6A
		[ClientCallableConstraint(FixedId = "valid", Type = ClientCallableConstraintType.Custom, Value = "It MUST be null or conform to ViewModerationType as specified in [MS-WSSCAML].")]
		[ClientCallable]
		public string ModerationType
		{
			get
			{
				return this.GetAttributeValue("ModerationType");
			}
		}

		// Token: 0x17004946 RID: 18758
		// (get) Token: 0x0600EF73 RID: 61299 RVA: 0x005DE877 File Offset: 0x005DCA77
		[PoundPercentUnsafe(Message = "Use Path instead", ID = "bae4d077-53b7-4a79-8fb7-717da4d0c603")]
		public string Url
		{
			get
			{
				if (!this.m_bExistsInDatabase)
				{
					return null;
				}
				return SPUtility.ConvertToServiceRelUrl(this.GetAttributeValue("Url"), this.ParentList.ParentWebUrl);
			}
		}

		// Token: 0x17004947 RID: 18759
		// (get) Token: 0x0600EF74 RID: 61300 RVA: 0x005DE89E File Offset: 0x005DCA9E
		[SuppressPoundPercentUnsafeRef(new string[] { "bae4d077-53b7-4a79-8fb7-717da4d0c603" })]
		public SPResourcePath Path
		{
			get
			{
				return SPResourcePath.FromDecodedUrl(this.Url);
			}
		}

		// Token: 0x17004948 RID: 18760
		// (get) Token: 0x0600EF75 RID: 61301 RVA: 0x005DE8AB File Offset: 0x005DCAAB
		[ClientCallable]
		[ClientCallableConstraint(Type = ClientCallableConstraintType.NotEmpty)]
		[ClientCallableConstraint(Type = ClientCallableConstraintType.ServerRelativeUrl)]
		[ClientCallableConstraint(Type = ClientCallableConstraintType.NotNull)]
		[PoundPercentUnsafe(Message = "Use ServerRelativePath instead", ID = "f155af96-da33-4593-a79f-2c195804f152")]
		public string ServerRelativeUrl
		{
			get
			{
				return this.GetAttributeValue("Url");
			}
		}

		// Token: 0x17004949 RID: 18761
		// (get) Token: 0x0600EF76 RID: 61302 RVA: 0x005DE8B8 File Offset: 0x005DCAB8
		[SuppressPoundPercentUnsafeRef(new string[] { "f155af96-da33-4593-a79f-2c195804f152" })]
		[ClientCallable(IsBeta = true)]
		[ClientCallableConstraint(Type = ClientCallableConstraintType.NotNull)]
		public SPResourcePath ServerRelativePath
		{
			get
			{
				return SPResourcePath.FromDecodedUrl(this.ServerRelativeUrl);
			}
		}

		// Token: 0x1700494A RID: 18762
		// (get) Token: 0x0600EF77 RID: 61303 RVA: 0x005DE8C5 File Offset: 0x005DCAC5
		// (set) Token: 0x0600EF78 RID: 61304 RVA: 0x005DE8D2 File Offset: 0x005DCAD2
		[ClientCallable]
		public bool Hidden
		{
			get
			{
				return this.GetBooleanAttributeValue("Hidden");
			}
			set
			{
				this.SetBooleanAttributeValue("Hidden", value);
			}
		}

		// Token: 0x1700494B RID: 18763
		// (get) Token: 0x0600EF79 RID: 61305 RVA: 0x005DE8E1 File Offset: 0x005DCAE1
		[ClientCallable]
		public bool ReadOnlyView
		{
			get
			{
				return this.GetBooleanAttributeValue("ReadOnly");
			}
		}

		// Token: 0x0600EF7A RID: 61306 RVA: 0x005DE8EE File Offset: 0x005DCAEE
		internal void SetReadOnly(bool value)
		{
			this.SetBooleanAttributeValue("ReadOnly", value);
		}

		// Token: 0x1700494C RID: 18764
		// (get) Token: 0x0600EF7B RID: 61307 RVA: 0x005DE8FD File Offset: 0x005DCAFD
		// (set) Token: 0x0600EF7C RID: 61308 RVA: 0x005DE905 File Offset: 0x005DCB05
		internal bool IsXslView
		{
			get
			{
				return this.m_isXslView;
			}
			set
			{
				this.m_isXslView = value;
			}
		}

		// Token: 0x1700494D RID: 18765
		// (get) Token: 0x0600EF7D RID: 61309 RVA: 0x005DE90E File Offset: 0x005DCB0E
		// (set) Token: 0x0600EF7E RID: 61310 RVA: 0x005DE916 File Offset: 0x005DCB16
		internal bool IsGroupRender
		{
			get
			{
				return this.m_isGroupRender;
			}
			set
			{
				this.m_isGroupRender = value;
			}
		}

		// Token: 0x1700494E RID: 18766
		// (get) Token: 0x0600EF7F RID: 61311 RVA: 0x005DE920 File Offset: 0x005DCB20
		internal bool IsGroupByView
		{
			get
			{
				if (this.m_isGroupByView != null)
				{
					return this.m_isGroupByView.Value;
				}
				this.m_isGroupByView = new bool?(false);
				if (this.ListViewXml != null)
				{
					XmlDocument xmlDocument = new XmlDocument();
					using (XmlTextReader xmlTextReader = new XmlTextReader(new StringReader(this.ListViewXml)))
					{
						xmlTextReader.DtdProcessing = DtdProcessing.Prohibit;
						xmlDocument.Load(xmlTextReader);
					}
					XmlNode xmlNode = xmlDocument.SelectSingleNode("descendant::Query");
					if (xmlNode != null)
					{
						XmlNode xmlNode2 = xmlNode.SelectSingleNode("GroupBy");
						if (xmlNode2 != null)
						{
							this.m_isGroupByView = new bool?(true);
						}
					}
				}
				return this.m_isGroupByView.Value;
			}
		}

		// Token: 0x1700494F RID: 18767
		// (get) Token: 0x0600EF80 RID: 61312 RVA: 0x005DE9D0 File Offset: 0x005DCBD0
		[ClientCallable]
		public bool RequiresClientIntegration
		{
			get
			{
				return this.GetBooleanAttributeValue("RequiresClientIntegration");
			}
		}

		// Token: 0x17004950 RID: 18768
		// (get) Token: 0x0600EF81 RID: 61313 RVA: 0x005DE9DD File Offset: 0x005DCBDD
		// (set) Token: 0x0600EF82 RID: 61314 RVA: 0x005DE9EA File Offset: 0x005DCBEA
		[ClientCallable]
		public bool EditorModified
		{
			get
			{
				return this.GetBooleanAttributeValue("FPModified");
			}
			set
			{
				this.SetBooleanAttributeValue("FPModified", value);
			}
		}

		// Token: 0x17004951 RID: 18769
		// (get) Token: 0x0600EF83 RID: 61315 RVA: 0x005DE9FC File Offset: 0x005DCBFC
		// (set) Token: 0x0600EF84 RID: 61316 RVA: 0x005DEA2C File Offset: 0x005DCC2C
		[ClientCallable]
		public bool TabularView
		{
			get
			{
				string attributeValue = this.GetAttributeValue("TabularView");
				return attributeValue == null || string.Compare(attributeValue, "FALSE", StringComparison.OrdinalIgnoreCase) != 0;
			}
			set
			{
				if (this.ParentList != null)
				{
					SPListTemplateType baseTemplate = this.ParentList.BaseTemplate;
					if (baseTemplate == SPListTemplateType.Survey || (baseTemplate == SPListTemplateType.PictureLibrary && SPUtility.ContextCompatibilityLevel < 15) || baseTemplate == SPListTemplateType.UserInformation)
					{
						return;
					}
				}
				this.SetBooleanAttributeValue("TabularView", value);
			}
		}

		// Token: 0x17004952 RID: 18770
		// (get) Token: 0x0600EF85 RID: 61317 RVA: 0x005DEA73 File Offset: 0x005DCC73
		internal bool ViewStyleSupportsCbx
		{
			get
			{
				return this.StyleID == null || int.Parse(this.StyleID, CultureInfo.InvariantCulture) == 17;
			}
		}

		// Token: 0x17004953 RID: 18771
		// (get) Token: 0x0600EF86 RID: 61318 RVA: 0x005DEA96 File Offset: 0x005DCC96
		[ClientCallable]
		public bool Threaded
		{
			get
			{
				return this.GetBooleanAttributeValue("Threaded");
			}
		}

		// Token: 0x0600EF87 RID: 61319 RVA: 0x005DEAA4 File Offset: 0x005DCCA4
		internal static SPViewScope ConvertStringToViewScope(string str)
		{
			if (str != null)
			{
				if (str == "Recursive")
				{
					return SPViewScope.Recursive;
				}
				if (str == "RecursiveAll")
				{
					return SPViewScope.RecursiveAll;
				}
				if (str == "FilesOnly")
				{
					return SPViewScope.FilesOnly;
				}
			}
			return SPViewScope.Default;
		}

		// Token: 0x0600EF88 RID: 61320 RVA: 0x005DEAE8 File Offset: 0x005DCCE8
		internal static string ConvertViewScopeToExportableString(SPViewScope viewScope)
		{
			string text;
			switch (viewScope)
			{
			case SPViewScope.Default:
				text = "";
				break;
			case SPViewScope.Recursive:
				text = "Recursive";
				break;
			case SPViewScope.RecursiveAll:
				text = "RecursiveAll";
				break;
			case SPViewScope.FilesOnly:
				text = "FilesOnly";
				break;
			default:
				throw new ArgumentException();
			}
			return text;
		}

		// Token: 0x17004954 RID: 18772
		// (get) Token: 0x0600EF89 RID: 61321 RVA: 0x005DEB38 File Offset: 0x005DCD38
		// (set) Token: 0x0600EF8A RID: 61322 RVA: 0x005DEB58 File Offset: 0x005DCD58
		[ClientCallable]
		public SPViewScope Scope
		{
			get
			{
				string attributeValue = this.GetAttributeValue("Scope");
				return SPView.ConvertStringToViewScope(attributeValue);
			}
			set
			{
				string text = SPView.ConvertViewScopeToExportableString(value);
				this.SetAttributeValue("Scope", text);
			}
		}

		// Token: 0x17004955 RID: 18773
		// (get) Token: 0x0600EF8B RID: 61323 RVA: 0x005DEB79 File Offset: 0x005DCD79
		// (set) Token: 0x0600EF8C RID: 61324 RVA: 0x005DEB86 File Offset: 0x005DCD86
		[ClientCallable]
		public bool IncludeRootFolder
		{
			get
			{
				return this.GetBooleanAttributeValue("IncludeRootFolder");
			}
			set
			{
				this.SetBooleanAttributeValue("IncludeRootFolder", value);
			}
		}

		// Token: 0x17004956 RID: 18774
		// (get) Token: 0x0600EF8D RID: 61325 RVA: 0x005DEB95 File Offset: 0x005DCD95
		// (set) Token: 0x0600EF8E RID: 61326 RVA: 0x005DEBA2 File Offset: 0x005DCDA2
		[ClientCallable]
		public bool DefaultView
		{
			get
			{
				return this.GetBooleanAttributeValue("DefaultView");
			}
			set
			{
				this.SetBooleanAttributeValue("DefaultView", value);
			}
		}

		// Token: 0x17004957 RID: 18775
		// (get) Token: 0x0600EF8F RID: 61327 RVA: 0x005DEBB1 File Offset: 0x005DCDB1
		// (set) Token: 0x0600EF90 RID: 61328 RVA: 0x005DEBBE File Offset: 0x005DCDBE
		internal bool CanHaveServerControl
		{
			get
			{
				return this.GetBooleanAttributeValue("CanHaveServerControl");
			}
			set
			{
				this.SetBooleanAttributeValue("CanHaveServerControl", value);
			}
		}

		// Token: 0x17004958 RID: 18776
		// (get) Token: 0x0600EF91 RID: 61329 RVA: 0x005DEBCD File Offset: 0x005DCDCD
		// (set) Token: 0x0600EF92 RID: 61330 RVA: 0x005DEBDC File Offset: 0x005DCDDC
		[ClientCallable]
		public bool MobileView
		{
			get
			{
				return this.GetBooleanAttributeValue("MobileView");
			}
			set
			{
				if ((this.Type != "HTML" && this.Type != "CALENDAR" && this.Type != "RECURRENCE") || this.PersonalView)
				{
					throw new SPException(SPResource.GetString("MobileViewCannotBeEnabled", new object[0]));
				}
				this.SetBooleanAttributeValue("MobileView", value);
				if (!value)
				{
					this.SetBooleanAttributeValue("MobileDefaultView", false);
				}
			}
		}

		// Token: 0x17004959 RID: 18777
		// (get) Token: 0x0600EF93 RID: 61331 RVA: 0x005DEC5C File Offset: 0x005DCE5C
		public Uri MobileUrl
		{
			get
			{
				string text = this.GetAttributeValue("MobileUrl");
				if (string.IsNullOrEmpty(text))
				{
					if (this.Type.ToUpper(CultureInfo.InvariantCulture) == "CALENDAR")
					{
						text = SPMobileUtility.GetAppRootDirName() + "viewdaily.aspx";
					}
					else
					{
						text = SPMobileUtility.GetAppRootDirName() + SPMobileUtility.GetViewFileNameForVersion(SPUtility.ContextCompatibilityLevel);
					}
				}
				if (SPUtility.StsStartsWith(text, "/"))
				{
					text = text.Substring(1);
				}
				return new Uri(text, UriKind.Relative);
			}
		}

		// Token: 0x1700495A RID: 18778
		// (get) Token: 0x0600EF94 RID: 61332 RVA: 0x005DECDC File Offset: 0x005DCEDC
		// (set) Token: 0x0600EF95 RID: 61333 RVA: 0x005DECEC File Offset: 0x005DCEEC
		[ClientCallable]
		public bool MobileDefaultView
		{
			get
			{
				return this.GetBooleanAttributeValue("MobileDefaultView");
			}
			set
			{
				if ((this.Type != "HTML" && this.Type != "CALENDAR" && this.Type != "RECURRENCE") || this.PersonalView)
				{
					throw new SPException(SPResource.GetString("MobileViewCannotBeEnabled", new object[0]));
				}
				this.SetBooleanAttributeValue("MobileDefaultView", value);
				if (value)
				{
					this.SetBooleanAttributeValue("MobileView", true);
				}
			}
		}

		// Token: 0x1700495B RID: 18779
		// (get) Token: 0x0600EF96 RID: 61334 RVA: 0x005DED6C File Offset: 0x005DCF6C
		// (set) Token: 0x0600EF97 RID: 61335 RVA: 0x005DED94 File Offset: 0x005DCF94
		[ClientCallable]
		public SPContentTypeId ContentTypeId
		{
			get
			{
				string attributeValue = this.GetAttributeValue("ContentTypeID");
				if (attributeValue == null)
				{
					return SPBuiltInContentTypeId.System;
				}
				return new SPContentTypeId(attributeValue);
			}
			set
			{
				this.SetAttributeValue("ContentTypeID", value.ToString());
			}
		}

		// Token: 0x1700495C RID: 18780
		// (get) Token: 0x0600EF98 RID: 61336 RVA: 0x005DEDB0 File Offset: 0x005DCFB0
		internal bool AllowedInRootOfList
		{
			get
			{
				SPContentTypeId contentTypeId = this.ContentTypeId;
				return contentTypeId.Equals(SPBuiltInContentTypeId.System) || contentTypeId.Equals(SPBuiltInContentTypeId.RootOfList);
			}
		}

		// Token: 0x1700495D RID: 18781
		// (get) Token: 0x0600EF99 RID: 61337 RVA: 0x005DEDF6 File Offset: 0x005DCFF6
		// (set) Token: 0x0600EF9A RID: 61338 RVA: 0x005DEE03 File Offset: 0x005DD003
		[ClientCallable]
		public bool DefaultViewForContentType
		{
			get
			{
				return this.GetBooleanAttributeValue("DefaultViewForContentType");
			}
			set
			{
				this.SetBooleanAttributeValue("DefaultViewForContentType", value);
			}
		}

		// Token: 0x1700495E RID: 18782
		// (get) Token: 0x0600EF9B RID: 61339 RVA: 0x005DEE12 File Offset: 0x005DD012
		[ClientCallable]
		public bool PersonalView
		{
			get
			{
				return this.GetBooleanAttributeValue("Personal");
			}
		}

		// Token: 0x1700495F RID: 18783
		// (get) Token: 0x0600EF9C RID: 61340 RVA: 0x005DEE1F File Offset: 0x005DD01F
		public bool RecurrenceRowset
		{
			get
			{
				return this.GetBooleanAttributeValue("RecurrenceRowset");
			}
		}

		// Token: 0x17004960 RID: 18784
		// (get) Token: 0x0600EF9D RID: 61341 RVA: 0x005DEE2C File Offset: 0x005DD02C
		[ClientCallable]
		public bool OrderedView
		{
			get
			{
				return this.GetBooleanAttributeValue("OrderedView");
			}
		}

		// Token: 0x17004961 RID: 18785
		// (get) Token: 0x0600EF9E RID: 61342 RVA: 0x005DEE39 File Offset: 0x005DD039
		// (set) Token: 0x0600EF9F RID: 61343 RVA: 0x005DEE46 File Offset: 0x005DD046
		[ClientCallable(Name = "ViewQuery")]
		[ClientCallableConstraint(FixedId = "SPViewViewQuery", Type = ClientCallableConstraintType.Custom, Value = "It MUST be null, or be a valid XML fragment that conforms to CamlQueryRoot as specified in [MS-WSSCAML].")]
		public string Query
		{
			get
			{
				return this.GetInnerXmlForNode("Query");
			}
			set
			{
				this.SetInnerXmlForNode("Query", value);
			}
		}

		// Token: 0x17004962 RID: 18786
		// (get) Token: 0x0600EFA0 RID: 61344 RVA: 0x005DEE55 File Offset: 0x005DD055
		// (set) Token: 0x0600EFA1 RID: 61345 RVA: 0x005DEE62 File Offset: 0x005DD062
		[ClientCallable]
		[ClientCallableConstraint(FixedId = "validxml", Type = ClientCallableConstraintType.Custom, Value = "It MUST be null, or be a valid XML Document according to [XML] where the root XML element conforms to a Method Xml Fragment as specified in [MS-WSSCAP].")]
		public string Method
		{
			get
			{
				return this.GetOuterXmlForNode("Method");
			}
			set
			{
				this.SetMethod(value);
			}
		}

		// Token: 0x17004963 RID: 18787
		// (get) Token: 0x0600EFA2 RID: 61346 RVA: 0x005DEE6B File Offset: 0x005DD06B
		internal byte[] AllUsersProperties
		{
			get
			{
				if (this.m_arrViewSchema != null)
				{
					return (byte[])this.m_arrViewSchema[21, this.m_Index];
				}
				return null;
			}
		}

		// Token: 0x17004964 RID: 18788
		// (get) Token: 0x0600EFA3 RID: 61347 RVA: 0x005DEE8F File Offset: 0x005DD08F
		internal byte[] PerUserProperties
		{
			get
			{
				if (this.m_arrViewSchema != null)
				{
					return (byte[])this.m_arrViewSchema[20, this.m_Index];
				}
				return null;
			}
		}

		// Token: 0x17004965 RID: 18789
		// (get) Token: 0x0600EFA4 RID: 61348 RVA: 0x005DEEB4 File Offset: 0x005DD0B4
		// (set) Token: 0x0600EFA5 RID: 61349 RVA: 0x005DEEF9 File Offset: 0x005DD0F9
		internal string WebPartIdProperty
		{
			get
			{
				string attributeValue = this.GetAttributeValue("WebPartIdProperty");
				if (!string.IsNullOrEmpty(attributeValue))
				{
					return attributeValue;
				}
				if (this.m_arrViewSchema != null)
				{
					return (string)this.m_arrViewSchema[23, this.m_Index];
				}
				return null;
			}
			set
			{
				this.SetAttributeValue("WebPartIdProperty", value);
			}
		}

		// Token: 0x17004966 RID: 18790
		// (get) Token: 0x0600EFA6 RID: 61350 RVA: 0x005DEF08 File Offset: 0x005DD108
		internal byte[] PartCache
		{
			get
			{
				if (this.m_arrViewSchema != null)
				{
					return (byte[])this.m_arrViewSchema[22, this.m_Index];
				}
				return null;
			}
		}

		// Token: 0x17004967 RID: 18791
		// (get) Token: 0x0600EFA7 RID: 61351 RVA: 0x005DEF2C File Offset: 0x005DD12C
		// (set) Token: 0x0600EFA8 RID: 61352 RVA: 0x005DEF39 File Offset: 0x005DD139
		[ClientCallableConstraint(FixedId = "SPViewProjectedFields", Type = ClientCallableConstraintType.Custom, Value = "It MUST be null or be an XML fragment that conforms to ProjectedFieldsDefinition as specified in [MS-WSSCAML].")]
		[ClientCallable(Name = "ViewProjectedFields")]
		public string ProjectedFields
		{
			get
			{
				return this.GetInnerXmlForNode("ProjectedFields");
			}
			set
			{
				this.SetInnerXmlForNode("ProjectedFields", value);
			}
		}

		// Token: 0x17004968 RID: 18792
		// (get) Token: 0x0600EFA9 RID: 61353 RVA: 0x005DEF48 File Offset: 0x005DD148
		// (set) Token: 0x0600EFAA RID: 61354 RVA: 0x005DEF55 File Offset: 0x005DD155
		[ClientCallableConstraint(FixedId = "SPViewViewJoins", Type = ClientCallableConstraintType.Custom, Value = "It MUST be null or be an XML fragment that conforms to ListJoinsDefinition as specified in [MS-WSSCAML].")]
		[ClientCallable(Name = "ViewJoins")]
		public string Joins
		{
			get
			{
				return this.GetInnerXmlForNode("Joins");
			}
			set
			{
				this.SetInnerXmlForNode("Joins", value);
			}
		}

		// Token: 0x17004969 RID: 18793
		// (get) Token: 0x0600EFAB RID: 61355 RVA: 0x005DEF64 File Offset: 0x005DD164
		// (set) Token: 0x0600EFAC RID: 61356 RVA: 0x005DEF71 File Offset: 0x005DD171
		public string CalendarSettings
		{
			get
			{
				return this.GetInnerXmlForNode("CalendarSettings");
			}
			set
			{
				this.SetInnerXmlForNode("CalendarSettings", value);
			}
		}

		// Token: 0x1700496A RID: 18794
		// (get) Token: 0x0600EFAD RID: 61357 RVA: 0x005DEF80 File Offset: 0x005DD180
		// (set) Token: 0x0600EFAE RID: 61358 RVA: 0x005DEFB2 File Offset: 0x005DD1B2
		[ClientCallableProperty(RESTfulPropertyType = typeof(int))]
		[ClientCallableConstraint(Type = ClientCallableConstraintType.MaxValue, Value = 2147483647U)]
		public uint RowLimit
		{
			get
			{
				string innerXmlForNode = this.GetInnerXmlForNode("RowLimit");
				if (innerXmlForNode == null || string.Empty == innerXmlForNode)
				{
					return 30U;
				}
				return Convert.ToUInt32(innerXmlForNode);
			}
			set
			{
				if (value > 2147483647U)
				{
					this.SetInnerXmlForNode("RowLimit", "2147483647");
					return;
				}
				this.SetInnerXmlForNode("RowLimit", Convert.ToString(value));
			}
		}

		// Token: 0x1700496B RID: 18795
		// (get) Token: 0x0600EFAF RID: 61359 RVA: 0x005DEFE0 File Offset: 0x005DD1E0
		// (set) Token: 0x0600EFB0 RID: 61360 RVA: 0x005DF024 File Offset: 0x005DD224
		public uint MobileItemLimit
		{
			get
			{
				XmlNode node = this.GetNode("Mobile");
				string text = ((node == null) ? string.Empty : SPGlobal.GetNamedStringItem(node, "MobileItemLimit"));
				if (string.IsNullOrEmpty(text))
				{
					return 3U;
				}
				return Convert.ToUInt32(text, CultureInfo.InvariantCulture);
			}
			set
			{
				XmlNode xmlNode = this.GetNodeFromXmlDom("Mobile");
				if (xmlNode == null)
				{
					xmlNode = SPGlobal.CreateNodeAndSetInnerXml(this.m_xdView, "Mobile", string.Empty);
					this.Node.AppendChild(xmlNode);
				}
				if (value > 2147483647U)
				{
					SPGlobal.SetNamedStringItem(this.m_xdView, xmlNode, "MobileItemLimit", "2147483647");
					return;
				}
				SPGlobal.SetNamedStringItem(this.m_xdView, xmlNode, "MobileItemLimit", Convert.ToString(value, CultureInfo.InvariantCulture));
			}
		}

		// Token: 0x1700496C RID: 18796
		// (get) Token: 0x0600EFB1 RID: 61361 RVA: 0x005DF0A0 File Offset: 0x005DD2A0
		// (set) Token: 0x0600EFB2 RID: 61362 RVA: 0x005DF0D0 File Offset: 0x005DD2D0
		public string MobileSimpleViewField
		{
			get
			{
				XmlNode node = this.GetNode("Mobile");
				if (node != null)
				{
					return SPGlobal.GetNamedStringItem(node, "MobileSimpleViewField");
				}
				return string.Empty;
			}
			set
			{
				XmlNode xmlNode = this.GetNodeFromXmlDom("Mobile");
				if (xmlNode == null)
				{
					xmlNode = SPGlobal.CreateNodeAndSetInnerXml(this.m_xdView, "Mobile", string.Empty);
					this.Node.AppendChild(xmlNode);
				}
				SPGlobal.SetNamedStringItem(this.m_xdView, xmlNode, "MobileSimpleViewField", value);
			}
		}

		// Token: 0x1700496D RID: 18797
		// (get) Token: 0x0600EFB3 RID: 61363 RVA: 0x005DF124 File Offset: 0x005DD324
		// (set) Token: 0x0600EFB4 RID: 61364 RVA: 0x005DF15C File Offset: 0x005DD35C
		internal string GroupBy
		{
			get
			{
				XmlNode node = this.GetNode("Query");
				if (node != null)
				{
					XmlNode xmlNode = node.SelectSingleNode("GroupBy");
					if (xmlNode != null)
					{
						return xmlNode.OuterXml;
					}
				}
				return string.Empty;
			}
			set
			{
				XmlNode xmlNode = this.GetNodeFromXmlDom("Query");
				if (xmlNode == null)
				{
					xmlNode = SPGlobal.CreateNodeAndSetInnerXml(this.m_xdView, "Query", string.Empty);
					xmlNode = this.Node.AppendChild(xmlNode);
				}
				XmlNode xmlNode2 = xmlNode.SelectSingleNode("GroupBy");
				if (xmlNode2 == null)
				{
					xmlNode2 = SPGlobal.CreateNodeAndSetInnerXml(this.m_xdView, "GroupBy", string.Empty);
					xmlNode2 = xmlNode.AppendChild(xmlNode2);
				}
				xmlNode2.InnerXml = value;
				XmlNode firstChild = xmlNode2.FirstChild;
				if (firstChild != null)
				{
					xmlNode.ReplaceChild(firstChild, xmlNode2);
				}
			}
		}

		// Token: 0x1700496E RID: 18798
		// (get) Token: 0x0600EFB5 RID: 61365 RVA: 0x005DF1E4 File Offset: 0x005DD3E4
		// (set) Token: 0x0600EFB6 RID: 61366 RVA: 0x005DF210 File Offset: 0x005DD410
		[ClientCallable]
		public bool Paged
		{
			get
			{
				XmlNode node = this.GetNode("RowLimit");
				return node != null && SPGlobal.GetNamedBoolItem(node, "Paged");
			}
			set
			{
				XmlNode xmlNode = this.GetNodeFromXmlDom("RowLimit");
				if (xmlNode == null)
				{
					xmlNode = SPGlobal.CreateNodeAndSetInnerXml(this.m_xdView, "RowLimit", "2147483647");
					this.Node.AppendChild(xmlNode);
				}
				SPGlobal.SetNamedBoolItem(this.m_xdView, xmlNode, "Paged", value);
			}
		}

		// Token: 0x1700496F RID: 18799
		// (get) Token: 0x0600EFB7 RID: 61367 RVA: 0x005DF262 File Offset: 0x005DD462
		// (set) Token: 0x0600EFB8 RID: 61368 RVA: 0x005DF26F File Offset: 0x005DD46F
		public string RowLimitExceeded
		{
			get
			{
				return this.GetInnerXmlForNode("RowLimitExceeded");
			}
			set
			{
				this.SetInnerXmlForNode("RowLimitExceeded", value);
			}
		}

		// Token: 0x17004970 RID: 18800
		// (get) Token: 0x0600EFB9 RID: 61369 RVA: 0x005DF27E File Offset: 0x005DD47E
		// (set) Token: 0x0600EFBA RID: 61370 RVA: 0x005DF28B File Offset: 0x005DD48B
		public string ParameterBindings
		{
			get
			{
				return this.GetInnerXmlForNode("ParameterBindings");
			}
			set
			{
				this.SetInnerXmlForNode("ParameterBindings", value);
			}
		}

		// Token: 0x17004971 RID: 18801
		// (get) Token: 0x0600EFBB RID: 61371 RVA: 0x005DF29A File Offset: 0x005DD49A
		// (set) Token: 0x0600EFBC RID: 61372 RVA: 0x005DF2A7 File Offset: 0x005DD4A7
		public string XslLink
		{
			get
			{
				return this.GetInnerXmlForNode("XslLink");
			}
			set
			{
				this.SetInnerXmlForNode("XslLink", value);
			}
		}

		// Token: 0x17004972 RID: 18802
		// (get) Token: 0x0600EFBD RID: 61373 RVA: 0x005DF2B6 File Offset: 0x005DD4B6
		// (set) Token: 0x0600EFBE RID: 61374 RVA: 0x005DF2C3 File Offset: 0x005DD4C3
		public string Xsl
		{
			get
			{
				return this.GetInnerXmlForNode("Xsl");
			}
			set
			{
				this.SetInnerXmlForNode("Xsl", value);
			}
		}

		// Token: 0x17004973 RID: 18803
		// (get) Token: 0x0600EFBF RID: 61375 RVA: 0x005DF2D2 File Offset: 0x005DD4D2
		// (set) Token: 0x0600EFC0 RID: 61376 RVA: 0x005DF2DF File Offset: 0x005DD4DF
		internal string SpotlightInfo
		{
			get
			{
				return this.GetInnerXmlForNode("SpotlightInfo");
			}
			set
			{
				this.SetInnerXmlForNode("SpotlightInfo", value);
			}
		}

		// Token: 0x17004974 RID: 18804
		// (get) Token: 0x0600EFC1 RID: 61377 RVA: 0x005DF2F0 File Offset: 0x005DD4F0
		// (set) Token: 0x0600EFC2 RID: 61378 RVA: 0x005DF311 File Offset: 0x005DD511
		[ClientCallable(IsBeta = true)]
		internal SPVisualization VisualizationInfo
		{
			get
			{
				return SPVisualization.FromString(this.GetInnerTextForNode("Visualization"));
			}
			set
			{
				this.SetInnerTextForNode("Visualization", (value == null) ? null : value.ToString());
			}
		}

		// Token: 0x17004975 RID: 18805
		// (get) Token: 0x0600EFC3 RID: 61379 RVA: 0x005DF32B File Offset: 0x005DD52B
		// (set) Token: 0x0600EFC4 RID: 61380 RVA: 0x005DF338 File Offset: 0x005DD538
		[ClientCallable]
		public string JSLink
		{
			get
			{
				return this.GetInnerXmlForNode("JSLink");
			}
			set
			{
				if (this.m_Views.List == null || SPWebPartManager.CanUserScript(this.m_Views.List.ParentWeb))
				{
					this.SetInnerXmlForNode("JSLink", value);
					return;
				}
				ULS.SendTraceTag(9200711U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Monitorable, "Failed to Set SPView.JSLink for View {0} in List{1} at Web {2}", new object[]
				{
					this.Title,
					this.m_Views.List.Title,
					this.m_Views.List.ParentWeb.Url
				});
			}
		}

		// Token: 0x17004976 RID: 18806
		// (get) Token: 0x0600EFC5 RID: 61381 RVA: 0x005DF3C9 File Offset: 0x005DD5C9
		// (set) Token: 0x0600EFC6 RID: 61382 RVA: 0x005DF3D6 File Offset: 0x005DD5D6
		[ClientCallable]
		public string CustomFormatter
		{
			get
			{
				return this.GetInnerXmlForNode("CustomFormatter");
			}
			set
			{
				this.SetInnerXmlForNode("CustomFormatter", value);
			}
		}

		// Token: 0x17004977 RID: 18807
		// (get) Token: 0x0600EFC7 RID: 61383 RVA: 0x005DF3E5 File Offset: 0x005DD5E5
		// (set) Token: 0x0600EFC8 RID: 61384 RVA: 0x005DF3F2 File Offset: 0x005DD5F2
		[ClientCallable]
		public string ColumnWidth
		{
			get
			{
				return this.GetInnerXmlForNode("ColumnWidth");
			}
			set
			{
				this.SetInnerXmlForNode("ColumnWidth", value);
			}
		}

		// Token: 0x17004978 RID: 18808
		// (set) Token: 0x0600EFC9 RID: 61385 RVA: 0x005DF401 File Offset: 0x005DD601
		internal string JSLinkInternal
		{
			set
			{
				this.SetInnerXmlForNode("JSLink", value);
			}
		}

		// Token: 0x17004979 RID: 18809
		// (get) Token: 0x0600EFCA RID: 61386 RVA: 0x005DF410 File Offset: 0x005DD610
		// (set) Token: 0x0600EFCB RID: 61387 RVA: 0x005DF41D File Offset: 0x005DD61D
		public string JS
		{
			get
			{
				return this.GetInnerXmlForNode("JS");
			}
			set
			{
				this.SetInnerXmlForNode("JS", value);
			}
		}

		// Token: 0x1700497A RID: 18810
		// (get) Token: 0x0600EFCC RID: 61388 RVA: 0x005DF42C File Offset: 0x005DD62C
		// (set) Token: 0x0600EFCD RID: 61389 RVA: 0x005DF439 File Offset: 0x005DD639
		[ClientCallableConstraint(FixedId = "SPViewToolbar", Type = ClientCallableConstraintType.Custom, Value = "It MUST be null or be a CAMLViewRoot as specified in [MS-WSSCAML].")]
		[ClientCallable]
		public string Toolbar
		{
			get
			{
				return this.GetInnerXmlForNode("Toolbar");
			}
			set
			{
				this.SetInnerXmlForNode("Toolbar", value);
			}
		}

		// Token: 0x1700497B RID: 18811
		// (get) Token: 0x0600EFCE RID: 61390 RVA: 0x005DF448 File Offset: 0x005DD648
		// (set) Token: 0x0600EFCF RID: 61391 RVA: 0x005DF455 File Offset: 0x005DD655
		public string InlineEdit
		{
			get
			{
				return this.GetInnerXmlForNode("InlineEdit");
			}
			set
			{
				this.SetInnerXmlForNode("InlineEdit", value);
			}
		}

		// Token: 0x1700497C RID: 18812
		// (get) Token: 0x0600EFD0 RID: 61392 RVA: 0x005DF464 File Offset: 0x005DD664
		public string ToolbarType
		{
			get
			{
				string text = string.Empty;
				if (this.m_arrViewSchema != null)
				{
					text = (string)this.m_arrViewSchema[8, this.m_Index];
				}
				if (string.IsNullOrEmpty(text))
				{
					XmlNode nodeFromXmlDom = this.GetNodeFromXmlDom("Toolbar");
					if (nodeFromXmlDom == null)
					{
						text = "None";
					}
					else
					{
						text = SPGlobal.GetNamedStringItem(nodeFromXmlDom, "Type");
						if (string.IsNullOrEmpty(text))
						{
							text = "None";
						}
					}
				}
				else if (string.Equals(text, "Standard", StringComparison.OrdinalIgnoreCase))
				{
					XmlNode nodeFromXmlDom2 = this.GetNodeFromXmlDom("Toolbar");
					if (nodeFromXmlDom2 != null && SPGlobal.GetNamedBoolItem(nodeFromXmlDom2, "ShowAlways"))
					{
						text = "ShowToolbar";
					}
				}
				SPWeb web = this.ParentList.Lists.Web;
				if (web.UIVersion <= 3 && text == "ShowToolbar")
				{
					text = "Standard";
				}
				return text;
			}
		}

		// Token: 0x0600EFD1 RID: 61393 RVA: 0x005DF530 File Offset: 0x005DD730
		internal void SetToolbarType(uint toolbarType)
		{
			string text;
			switch (toolbarType)
			{
			case 0U:
				text = "Standard";
				goto IL_0044;
			case 1U:
				text = "FreeForm";
				goto IL_0044;
			case 2U:
				text = "None";
				goto IL_0044;
			case 4U:
				text = "ShowToolbar";
				goto IL_0044;
			}
			text = "Standard";
			IL_0044:
			this.SetToolbarType(text);
		}

		// Token: 0x0600EFD2 RID: 61394 RVA: 0x005DF588 File Offset: 0x005DD788
		internal void SetToolbarType(string strType)
		{
			string text = strType;
			if (strType == "ShowToolbar")
			{
				text = "Standard";
			}
			if (this.m_arrViewSchema != null)
			{
				this.m_arrViewSchema[8, this.m_Index] = text;
			}
			XmlNode xmlNode = this.GetNodeFromXmlDom("Toolbar");
			if (xmlNode == null)
			{
				xmlNode = this.m_xdView.CreateElement("Toolbar");
				XmlNode nodeFromXmlDom = this.GetNodeFromXmlDom("ViewFields");
				this.Node.InsertBefore(xmlNode, nodeFromXmlDom);
			}
			SPGlobal.SetNamedStringItem(this.m_xdView, xmlNode, "Type", text);
			if (strType == "ShowToolbar")
			{
				SPGlobal.SetNamedStringItem(this.m_xdView, xmlNode, "ShowAlways", "TRUE");
			}
		}

		// Token: 0x1700497D RID: 18813
		// (get) Token: 0x0600EFD3 RID: 61395 RVA: 0x005DF636 File Offset: 0x005DD836
		[ClientCallable]
		public string ToolbarTemplateName
		{
			get
			{
				return this.GetAttributeValue("ToolbarTemplate");
			}
		}

		// Token: 0x1700497E RID: 18814
		// (get) Token: 0x0600EFD4 RID: 61396 RVA: 0x005DF644 File Offset: 0x005DD844
		internal bool ViewSupportsTimeline
		{
			get
			{
				if (this._evaluatedViewDataForTimeline == null)
				{
					this._evaluatedViewDataForTimeline = new bool?(false);
					if (((this.ParentList != null) & (this.ParentList.ParentWeb.UIVersion >= 15)) && this.ParentList.BaseTemplate == SPListTemplateType.TasksWithTimelineAndHierarchy)
					{
						using (XmlTextReader xmlTextReader = new XmlTextReader(new StringReader("<ViewData>" + this.ViewData + "</ViewData>")))
						{
							xmlTextReader.DtdProcessing = DtdProcessing.Prohibit;
							while (xmlTextReader.Read())
							{
								if (string.Compare(xmlTextReader.LocalName, "FieldRef", StringComparison.OrdinalIgnoreCase) == 0)
								{
									string attribute = xmlTextReader.GetAttribute("Type");
									if (!string.IsNullOrEmpty(attribute) && string.Compare(attribute, "TimelineDueDate", StringComparison.OrdinalIgnoreCase) == 0)
									{
										this._evaluatedViewDataForTimeline = new bool?(!string.IsNullOrEmpty(xmlTextReader.GetAttribute("Name")));
										break;
									}
								}
							}
						}
					}
				}
				return this._evaluatedViewDataForTimeline.Value;
			}
		}

		// Token: 0x1700497F RID: 18815
		// (get) Token: 0x0600EFD5 RID: 61397 RVA: 0x005DF758 File Offset: 0x005DD958
		internal bool ViewSupportsStrikeThroughOnCompleted
		{
			get
			{
				if (this._evaluatedViewDataForStrikethroughOnCompleted == null)
				{
					this._evaluatedViewDataForStrikethroughOnCompleted = new bool?(false);
					if (((this.ParentList != null) & (this.ParentList.ParentWeb.UIVersion >= 15)) && this.ParentList.BaseTemplate == SPListTemplateType.TasksWithTimelineAndHierarchy)
					{
						using (XmlTextReader xmlTextReader = new XmlTextReader(new StringReader("<ViewData>" + this.ViewData + "</ViewData>")))
						{
							xmlTextReader.DtdProcessing = DtdProcessing.Prohibit;
							while (xmlTextReader.Read())
							{
								if (string.Compare(xmlTextReader.LocalName, "FieldRef", StringComparison.OrdinalIgnoreCase) == 0)
								{
									string attribute = xmlTextReader.GetAttribute("Type");
									if (!string.IsNullOrEmpty(attribute) && string.Compare(attribute, "StrikeThroughPercentComplete", StringComparison.OrdinalIgnoreCase) == 0)
									{
										this._evaluatedViewDataForStrikethroughOnCompleted = new bool?(!string.IsNullOrEmpty(xmlTextReader.GetAttribute("Name")));
										break;
									}
								}
							}
						}
					}
				}
				return this._evaluatedViewDataForStrikethroughOnCompleted.Value;
			}
		}

		// Token: 0x17004980 RID: 18816
		// (get) Token: 0x0600EFD6 RID: 61398 RVA: 0x005DF86C File Offset: 0x005DDA6C
		internal bool UseSchemaXmlToolbar
		{
			get
			{
				return this.GetBooleanAttributeValue("UseSchemaXmlToolbar");
			}
		}

		// Token: 0x17004981 RID: 18817
		// (get) Token: 0x0600EFD7 RID: 61399 RVA: 0x005DF879 File Offset: 0x005DDA79
		// (set) Token: 0x0600EFD8 RID: 61400 RVA: 0x005DF881 File Offset: 0x005DDA81
		internal bool IsListView
		{
			get
			{
				return this.m_isListView;
			}
			set
			{
				this.m_isListView = value;
			}
		}

		// Token: 0x17004982 RID: 18818
		// (get) Token: 0x0600EFD9 RID: 61401 RVA: 0x005DF88A File Offset: 0x005DDA8A
		internal bool IsFreeFormView
		{
			get
			{
				return this.GetBooleanAttributeValue("FreeForm");
			}
		}

		// Token: 0x17004983 RID: 18819
		// (get) Token: 0x0600EFDA RID: 61402 RVA: 0x005DF898 File Offset: 0x005DDA98
		[ClientCallableProperty(ExcludeFromDefaultRetrieve = true, IsBeta = true)]
		internal SPFile.ListPageRenderType PageRenderType
		{
			get
			{
				SPFile.ListPageRenderType listPageRenderType;
				if (this.ShouldRenderNewExperience(out listPageRenderType, false))
				{
					return SPFile.ListPageRenderType.Modern;
				}
				return listPageRenderType;
			}
		}

		// Token: 0x0600EFDB RID: 61403 RVA: 0x005DF8B4 File Offset: 0x005DDAB4
		internal bool ShouldRenderNewExperience(out SPFile.ListPageRenderType renderType, bool bLogging)
		{
			renderType = SPFile.ListPageRenderType.Undefined;
			Dictionary<string, object> dictionary = null;
			if (!SPKillSwitch.IsActivated(SPView.ClassicVsModern, "12/12/2016", "Instrumentation for classic versus modern") && bLogging)
			{
				dictionary = new Dictionary<string, object>();
				if (this.m_Views.List != null)
				{
					dictionary.Add("ListTemplate", this.m_Views.List.BaseTemplate.ToString());
					dictionary.Add("WebTemplateId", this.m_Views.List.ParentWeb.WebTemplateId.ToString());
				}
				else
				{
					dictionary.Add("ListTemplate", "na");
					dictionary.Add("WebTemplateId", "na");
				}
			}
			if ((this.Flags & 67108864U) != 0U || (this.Flags & 524288U) != 0U)
			{
				if (dictionary != null)
				{
					dictionary.Add("Reason", "GANTTOrCalendarOrGridView");
					dictionary.Add("IsModern", false);
					SPUserEngagement.WriteLog("RenderModernOrCLassic", dictionary);
				}
				renderType = SPFile.ListPageRenderType.SpecialViewType;
				return false;
			}
			return this.ParentList.ShouldRenderNewExperience(out renderType, bLogging);
		}

		// Token: 0x17004984 RID: 18820
		// (get) Token: 0x0600EFDC RID: 61404 RVA: 0x005DF9C5 File Offset: 0x005DDBC5
		// (set) Token: 0x0600EFDD RID: 61405 RVA: 0x005DF9D2 File Offset: 0x005DDBD2
		[ClientCallableConstraint(FixedId = "viewformatdefinitions", Type = ClientCallableConstraintType.Custom, Value = "It MUST be null or be an XML fragment that conforms to a ViewFormatDefinitions as specified by [MS-WSSCAML].")]
		[ClientCallable]
		public string Formats
		{
			get
			{
				return this.GetInnerXmlForNode("Formats");
			}
			set
			{
				this.SetInnerXmlForNode("Formats", value);
			}
		}

		// Token: 0x17004985 RID: 18821
		// (get) Token: 0x0600EFDE RID: 61406 RVA: 0x005DF9E1 File Offset: 0x005DDBE1
		// (set) Token: 0x0600EFDF RID: 61407 RVA: 0x005DF9EE File Offset: 0x005DDBEE
		[ClientCallableConstraint(FixedId = "validcaml", Type = ClientCallableConstraintType.Custom, Value = "It MUST be null or be an XML fragment that conforms to the following XML schema, where FieldRefDefinitionAggregation is defined in [MS-WSSCAML]: <xs:sequence><xs:element name=\"FieldRef\" type=\"FieldRefDefinitionAggregation\" minOccurs=\"0\" maxOccurs=\"unbounded\" /></xs:sequence>")]
		[ClientCallable]
		public string Aggregations
		{
			get
			{
				return this.GetInnerXmlForNode("Aggregations");
			}
			set
			{
				this.SetInnerXmlForNode("Aggregations", value);
			}
		}

		// Token: 0x17004986 RID: 18822
		// (get) Token: 0x0600EFE0 RID: 61408 RVA: 0x005DFA00 File Offset: 0x005DDC00
		// (set) Token: 0x0600EFE1 RID: 61409 RVA: 0x005DFA2C File Offset: 0x005DDC2C
		[ClientCallableConstraint(FixedId = "validstr", Type = ClientCallableConstraintType.Custom, Value = "If the Aggregations property is null, it MUST be null; otherwise it MUST conform to AggregationsValueType as defined in [MS-WSSCAML].")]
		[ClientCallable]
		public string AggregationsStatus
		{
			get
			{
				XmlNode node = this.GetNode("Aggregations");
				if (node != null)
				{
					return SPGlobal.GetNamedStringItem(node, "Value");
				}
				return null;
			}
			set
			{
				XmlNode nodeFromXmlDom = this.GetNodeFromXmlDom("Aggregations");
				if (nodeFromXmlDom == null)
				{
					throw new ArgumentException();
				}
				SPGlobal.SetNamedStringItem(this.m_xdView, nodeFromXmlDom, "Value", value);
			}
		}

		// Token: 0x17004987 RID: 18823
		// (get) Token: 0x0600EFE2 RID: 61410 RVA: 0x005DFA64 File Offset: 0x005DDC64
		private bool HasAggregations
		{
			get
			{
				string aggregationsStatus = this.AggregationsStatus;
				return aggregationsStatus == "On";
			}
		}

		// Token: 0x17004988 RID: 18824
		// (get) Token: 0x0600EFE3 RID: 61411 RVA: 0x005DFA84 File Offset: 0x005DDC84
		[ClientCallable]
		[ClientCallableConstraint(FixedId = "validstr", Type = ClientCallableConstraintType.Custom, Value = "It MUST be an XML document that conforms to ViewDefinitions as defined in [MS-WSSCAML].")]
		[ClientCallableConstraint(Type = ClientCallableConstraintType.NotNull)]
		public string HtmlSchemaXml
		{
			get
			{
				string text;
				using (SPChunkedStringBuffer spchunkedStringBuffer = new SPChunkedStringBuffer())
				{
					using (SPXmlTextWriter spxmlTextWriter = new SPXmlTextWriter(spchunkedStringBuffer))
					{
						this.GetHtmlSchemaXml(spxmlTextWriter);
						spxmlTextWriter.Flush();
					}
					text = spchunkedStringBuffer.ToString();
				}
				return text;
			}
		}

		// Token: 0x0600EFE4 RID: 61412 RVA: 0x005DFAE8 File Offset: 0x005DDCE8
		internal void GetHtmlSchemaXml(XmlTextWriter w)
		{
			this.EnsureFullBlownXmlDocument();
			XmlNode xmlNode = this.m_xdView.Clone();
			XmlNode namedItem = xmlNode.FirstChild.Attributes.GetNamedItem("DisplayName");
			if (namedItem != null)
			{
				namedItem.Value = this.Title;
			}
			xmlNode.WriteTo(w);
		}

		// Token: 0x0600EFE5 RID: 61413 RVA: 0x005DFB34 File Offset: 0x005DDD34
		internal static bool IsViewIdFreeForm(string ID)
		{
			return ID == "12" || ID == "13" || ID == "14" || ID == "15" || ID == "16" || ID == "18" || ID == "19" || ID == "20";
		}

		// Token: 0x17004989 RID: 18825
		// (get) Token: 0x0600EFE6 RID: 61414 RVA: 0x005DFBAC File Offset: 0x005DDDAC
		internal bool StyleWithVanillaUserField
		{
			get
			{
				if (this._vanillaUser == null)
				{
					XmlNode node = this.GetNode("ViewStyle");
					string text = ((node == null) ? null : SPGlobal.GetNamedStringItem(node, "ID"));
					if (!string.IsNullOrEmpty(text) && SPView.IsViewIdFreeForm(text))
					{
						this._vanillaUser = new bool?(true);
					}
					else
					{
						this._vanillaUser = new bool?(false);
					}
				}
				return this._vanillaUser.Value;
			}
		}

		// Token: 0x1700498A RID: 18826
		// (get) Token: 0x0600EFE7 RID: 61415 RVA: 0x005DFC1C File Offset: 0x005DDE1C
		[ClientCallableConstraint(FixedId = "viewstylereference", Type = ClientCallableConstraintType.Custom, Value = "Specifies a value that MUST either be null or conform to ViewStyleReference as defined in [MS-WSSCAML].")]
		[ClientCallable(Name = "StyleId")]
		public string StyleID
		{
			get
			{
				XmlNode node = this.GetNode("ViewStyle");
				if (node != null)
				{
					return SPGlobal.GetNamedStringItem(node, "ID");
				}
				return null;
			}
		}

		// Token: 0x1700498B RID: 18827
		// (get) Token: 0x0600EFE8 RID: 61416 RVA: 0x005DFC45 File Offset: 0x005DDE45
		[ClientCallableConstraint(Type = ClientCallableConstraintType.Custom, FixedId = "a", Value = "It MUST be an integer encoded as a string. Its value MUST be equal to or greater than 0. Its value MUST be equal to or less than 255.")]
		[ClientCallable(Name = "BaseViewId")]
		public string BaseViewID
		{
			get
			{
				if (this._baseViewID != null)
				{
					return this._baseViewID;
				}
				this._baseViewID = this.GetAttributeValue("BaseViewID");
				return this._baseViewID;
			}
		}

		// Token: 0x1700498C RID: 18828
		// (get) Token: 0x0600EFE9 RID: 61417 RVA: 0x005DFC6D File Offset: 0x005DDE6D
		// (set) Token: 0x0600EFEA RID: 61418 RVA: 0x005DFC7A File Offset: 0x005DDE7A
		public string ViewBody
		{
			get
			{
				return this.GetInnerXmlForNode("ViewBody");
			}
			set
			{
				this.SetInnerXmlForNode("ViewBody", value);
			}
		}

		// Token: 0x1700498D RID: 18829
		// (get) Token: 0x0600EFEB RID: 61419 RVA: 0x005DFC89 File Offset: 0x005DDE89
		// (set) Token: 0x0600EFEC RID: 61420 RVA: 0x005DFC96 File Offset: 0x005DDE96
		public string ViewEmpty
		{
			get
			{
				return this.GetInnerXmlForNode("ViewEmpty");
			}
			set
			{
				this.SetInnerXmlForNode("ViewEmpty", value);
			}
		}

		// Token: 0x1700498E RID: 18830
		// (get) Token: 0x0600EFED RID: 61421 RVA: 0x005DFCA5 File Offset: 0x005DDEA5
		// (set) Token: 0x0600EFEE RID: 61422 RVA: 0x005DFCB2 File Offset: 0x005DDEB2
		public string ViewFooter
		{
			get
			{
				return this.GetInnerXmlForNode("ViewFooter");
			}
			set
			{
				this.SetInnerXmlForNode("ViewFooter", value);
			}
		}

		// Token: 0x1700498F RID: 18831
		// (get) Token: 0x0600EFEF RID: 61423 RVA: 0x005DFCC1 File Offset: 0x005DDEC1
		// (set) Token: 0x0600EFF0 RID: 61424 RVA: 0x005DFCCE File Offset: 0x005DDECE
		public string ViewHeader
		{
			get
			{
				return this.GetInnerXmlForNode("ViewHeader");
			}
			set
			{
				this.SetInnerXmlForNode("ViewHeader", value);
			}
		}

		// Token: 0x17004990 RID: 18832
		// (get) Token: 0x0600EFF1 RID: 61425 RVA: 0x005DFCDD File Offset: 0x005DDEDD
		// (set) Token: 0x0600EFF2 RID: 61426 RVA: 0x005DFCEA File Offset: 0x005DDEEA
		public string GroupByFooter
		{
			get
			{
				return this.GetInnerXmlForNode("GroupByFooter");
			}
			set
			{
				this.SetInnerXmlForNode("GroupByFooter", value);
			}
		}

		// Token: 0x17004991 RID: 18833
		// (get) Token: 0x0600EFF3 RID: 61427 RVA: 0x005DFCF9 File Offset: 0x005DDEF9
		// (set) Token: 0x0600EFF4 RID: 61428 RVA: 0x005DFD06 File Offset: 0x005DDF06
		public string GroupByHeader
		{
			get
			{
				return this.GetInnerXmlForNode("GroupByHeader");
			}
			set
			{
				this.SetInnerXmlForNode("GroupByHeader", value);
			}
		}

		// Token: 0x17004992 RID: 18834
		// (get) Token: 0x0600EFF5 RID: 61429 RVA: 0x005DFD18 File Offset: 0x005DDF18
		// (set) Token: 0x0600EFF6 RID: 61430 RVA: 0x005DFD4D File Offset: 0x005DDF4D
		public string OpenApplicationExtension
		{
			get
			{
				string text = string.Empty;
				if (this.m_arrViewSchema != null)
				{
					text = (string)this.m_arrViewSchema[9, this.m_Index];
				}
				return text;
			}
			set
			{
				this.SetInnerXmlForNode("OpenApplicationExtension", value);
			}
		}

		// Token: 0x17004993 RID: 18835
		// (get) Token: 0x0600EFF7 RID: 61431 RVA: 0x005DFD5C File Offset: 0x005DDF5C
		public string PropertiesXml
		{
			get
			{
				return this.GetPropertiesXml(true, false);
			}
		}

		// Token: 0x0600EFF8 RID: 61432 RVA: 0x005DFD68 File Offset: 0x005DDF68
		internal string GetPropertiesXml(bool closeViewTag, bool noDefaultViewAttribute)
		{
			string text;
			using (SPChunkedStringBuffer spchunkedStringBuffer = new SPChunkedStringBuffer())
			{
				using (SPXmlTextWriter spxmlTextWriter = new SPXmlTextWriter(spchunkedStringBuffer))
				{
					this.GetPropertiesXml(spxmlTextWriter, closeViewTag, noDefaultViewAttribute);
					spxmlTextWriter.Flush();
				}
				text = spchunkedStringBuffer.ToString();
			}
			return text;
		}

		// Token: 0x0600EFF9 RID: 61433 RVA: 0x005DFDD0 File Offset: 0x005DDFD0
		internal void GetPropertiesXml(XmlTextWriter xwtr, bool closeViewTag)
		{
			this.GetPropertiesXml(xwtr, closeViewTag, false);
		}

		// Token: 0x0600EFFA RID: 61434 RVA: 0x005DFDDC File Offset: 0x005DDFDC
		internal void GetPropertiesXml(XmlTextWriter xwtr, bool closeViewTag, bool noDefaultViewAttribute)
		{
			if (this.m_xdView != null && this.m_bFullBlownXmlDoc)
			{
				xwtr.WriteStartElement("View");
				XmlAttributeCollection attributes = this.m_xdView.DocumentElement.Attributes;
				int count = attributes.Count;
				for (int i = 0; i < count; i++)
				{
					XmlAttribute xmlAttribute = attributes[i];
					if (!noDefaultViewAttribute || (string.Compare(xmlAttribute.Name, "DefaultView", StringComparison.OrdinalIgnoreCase) != 0 && string.Compare(xmlAttribute.Name, "MobileView", StringComparison.OrdinalIgnoreCase) != 0))
					{
						if (string.Compare(xmlAttribute.Name, "DisplayName", StringComparison.OrdinalIgnoreCase) == 0)
						{
							xwtr.WriteAttributeString(xmlAttribute.Name, this.Title);
						}
						else
						{
							xwtr.WriteAttributeString(xmlAttribute.Name, xmlAttribute.Value);
						}
					}
				}
				if (closeViewTag)
				{
					xwtr.WriteEndElement();
					return;
				}
			}
			else
			{
				string text = (string)this.m_arrViewSchema[1, this.m_Index];
				if (!closeViewTag)
				{
					xwtr.WriteStartElement("View");
					using (StringReader stringReader = new StringReader(text))
					{
						using (XmlTextReader xmlTextReader = new XmlTextReader(stringReader))
						{
							xmlTextReader.DtdProcessing = DtdProcessing.Prohibit;
							if (!xmlTextReader.Read() || !SPUtility.StsCompareStrings("view", xmlTextReader.Name))
							{
								throw new FormatException();
							}
							if (xmlTextReader.HasAttributes)
							{
								while (xmlTextReader.MoveToNextAttribute())
								{
									if (!noDefaultViewAttribute || (string.Compare(xmlTextReader.Name, "DefaultView", StringComparison.OrdinalIgnoreCase) != 0 && string.Compare(xmlTextReader.Name, "MobileDefaultView", StringComparison.OrdinalIgnoreCase) != 0))
									{
										if (string.Compare(xmlTextReader.Name, "DisplayName", StringComparison.OrdinalIgnoreCase) == 0)
										{
											xwtr.WriteAttributeString(xmlTextReader.Name, this.Title);
										}
										else
										{
											xwtr.WriteAttributeString(xmlTextReader.Name, xmlTextReader.Value);
										}
									}
								}
							}
							if (xmlTextReader.MoveToElement())
							{
								xwtr.WriteRaw(xmlTextReader.ReadInnerXml());
							}
						}
						return;
					}
				}
				XmlDocument xmlDocument = new XmlDocument();
				using (StringReader stringReader2 = new StringReader(text))
				{
					using (XmlTextReader xmlTextReader2 = new XmlTextReader(stringReader2))
					{
						xmlTextReader2.DtdProcessing = DtdProcessing.Prohibit;
						xmlDocument.Load(xmlTextReader2);
					}
				}
				XmlNode namedItem = xmlDocument.FirstChild.Attributes.GetNamedItem("DisplayName");
				if (namedItem != null)
				{
					namedItem.Value = this.Title;
				}
				xwtr.WriteRaw(xmlDocument.OuterXml);
			}
		}

		// Token: 0x17004994 RID: 18836
		// (get) Token: 0x0600EFFB RID: 61435 RVA: 0x005E006C File Offset: 0x005DE26C
		// (set) Token: 0x0600EFFC RID: 61436 RVA: 0x005E0079 File Offset: 0x005DE279
		[ClientCallableConstraint(FixedId = "SPViewViewData", Type = ClientCallableConstraintType.Custom, Value = "It MUST be null or be an XML fragment that conforms to the following XML schema where FieldRefDefinitionViewData is defined in [MS-WSSCAML]: <xs:sequence><xs:element name=\"FieldRef\" type=\"FieldRefDefinitionViewData\" minOccurs=\"3\" maxOccurs=\"5\" /></xs:sequence>")]
		[ClientCallable]
		public string ViewData
		{
			get
			{
				return this.GetInnerXmlForNode("ViewData");
			}
			set
			{
				this.SetInnerXmlForNode("ViewData", value);
				this._evaluatedViewDataForTimeline = null;
			}
		}

		// Token: 0x17004995 RID: 18837
		// (get) Token: 0x0600EFFD RID: 61437 RVA: 0x005E0094 File Offset: 0x005DE294
		public string CssStyleSheet
		{
			get
			{
				return this.GetAttributeValue("CssStyleSheet");
			}
		}

		// Token: 0x17004996 RID: 18838
		// (get) Token: 0x0600EFFE RID: 61438 RVA: 0x005E00A4 File Offset: 0x005DE2A4
		public string SchemaXml
		{
			get
			{
				string text;
				using (SPChunkedStringBuffer spchunkedStringBuffer = new SPChunkedStringBuffer())
				{
					using (SPXmlTextWriter spxmlTextWriter = new SPXmlTextWriter(spchunkedStringBuffer))
					{
						this.GetSchemaXml(spxmlTextWriter);
						spxmlTextWriter.Flush();
					}
					text = spchunkedStringBuffer.ToString();
				}
				return text;
			}
		}

		// Token: 0x0600EFFF RID: 61439 RVA: 0x005E0108 File Offset: 0x005DE308
		internal void GetSchemaXml(XmlTextWriter w)
		{
			this.GetPropertiesXml(w, false);
			this.GetOuterXmlForNode(w, "Method");
			this.GetOuterXmlForNode(w, "Query");
			this.GetOuterXmlForNode(w, "ViewFields");
			this.GetOuterXmlForNode(w, "Joins");
			this.GetOuterXmlForNode(w, "ProjectedFields");
			if ((this.Flags & 67108864U) != 0U || (this.Flags & 524288U) != 0U)
			{
				this.GetOuterXmlForNode(w, "ViewData");
			}
			this.GetOuterXmlForNode(w, "CalendarViewStyles");
			this.GetOuterXmlForNode(w, "RowLimit");
			this.GetOuterXmlForNode(w, "Formats");
			this.GetOuterXmlForNode(w, "Aggregations");
			this.GetOuterXmlForNode(w, "ViewStyle");
			this.GetOuterXmlForNode(w, "OpenApplicationExtension");
			this.GetOuterXmlForNode(w, "CustomFormatter");
			this.GetOuterXmlForNode(w, "ColumnWidth");
			w.WriteEndElement();
		}

		// Token: 0x17004997 RID: 18839
		// (get) Token: 0x0600F000 RID: 61440 RVA: 0x005E01E7 File Offset: 0x005DE3E7
		// (set) Token: 0x0600F001 RID: 61441 RVA: 0x005E01EF File Offset: 0x005DE3EF
		internal string OverrideSelectCommand
		{
			get
			{
				return this._overrideSelectCommand;
			}
			set
			{
				this._overrideSelectCommand = value;
			}
		}

		// Token: 0x0600F002 RID: 61442 RVA: 0x005E01F8 File Offset: 0x005DE3F8
		internal string GetListViewXml(bool noDefaultViewAttribute)
		{
			if (this.GetOuterXmlForNode("ViewFields") == null)
			{
				return null;
			}
			StringBuilder stringBuilder = new StringBuilder(8192);
			if (noDefaultViewAttribute)
			{
				stringBuilder.Append(this.GetPropertiesXml(false, noDefaultViewAttribute));
			}
			else
			{
				stringBuilder.Append(this.PropertiesXml);
				stringBuilder.Remove(stringBuilder.Length - 2, 1);
			}
			stringBuilder.Append(this.GetOuterXmlForNode("Method"));
			stringBuilder.Append(this.GetOuterXmlForNode("Query"));
			stringBuilder.Append(this.GetOuterXmlForNode("ViewFields"));
			stringBuilder.Append(this.GetOuterXmlForNode("Joins"));
			stringBuilder.Append(this.GetOuterXmlForNode("ProjectedFields"));
			stringBuilder.Append(this.GetOuterXmlForNode("RowLimit"));
			stringBuilder.Append(this.GetOuterXmlForNode("Aggregations"));
			stringBuilder.Append(this.GetOuterXmlForNode("ViewStyle"));
			stringBuilder.Append(this.GetOuterXmlForNode("InlineEdit"));
			stringBuilder.Append(this.GetOuterXmlForNode("JS"));
			stringBuilder.Append(this.GetOuterXmlForNode("JSLink"));
			stringBuilder.Append(this.GetOuterXmlForNode("Xsl"));
			stringBuilder.Append(this.GetOuterXmlForNode("XslLink"));
			stringBuilder.Append(this.GetOuterXmlForNode("SpotlightInfo"));
			stringBuilder.Append(this.GetOuterXmlForNode("Visualization"));
			stringBuilder.Append(this.GetOuterXmlForNode("CustomFormatter"));
			stringBuilder.Append(this.GetOuterXmlForNode("ColumnWidth"));
			stringBuilder.Append("<Toolbar Type=\"");
			if (this.ToolbarType == "ShowToolbar")
			{
				stringBuilder.Append("Standard\"");
				stringBuilder.Append(" ShowAlways=\"");
				stringBuilder.Append("TRUE");
				stringBuilder.Append("\"");
			}
			else
			{
				stringBuilder.Append(this.ToolbarType);
				stringBuilder.Append("\"");
			}
			stringBuilder.Append("/>");
			stringBuilder.Append("</View>");
			return stringBuilder.ToString();
		}

		// Token: 0x17004998 RID: 18840
		// (get) Token: 0x0600F003 RID: 61443 RVA: 0x005E0409 File Offset: 0x005DE609
		// (set) Token: 0x0600F004 RID: 61444 RVA: 0x005E0412 File Offset: 0x005DE612
		[ClientCallable]
		internal string ListViewXml
		{
			get
			{
				return this.GetListViewXml(false);
			}
			set
			{
				this._listViewXml = value;
			}
		}

		// Token: 0x0600F005 RID: 61445 RVA: 0x005E041C File Offset: 0x005DE61C
		public void SetViewXml(string viewXml)
		{
			XmlDocument xmlDocument = new XmlDocument();
			using (XmlTextReader xmlTextReader = new XmlTextReader(new StringReader(viewXml)))
			{
				xmlTextReader.DtdProcessing = DtdProcessing.Prohibit;
				xmlDocument.Load(xmlTextReader);
			}
			this.ListViewXml = xmlDocument.FirstChild.InnerXml;
		}

		// Token: 0x0600F006 RID: 61446 RVA: 0x005E0478 File Offset: 0x005DE678
		[ClientCallable(Name = "SetViewXml", ClientLibraryTargets = ClientLibraryTargets.RESTful)]
		internal void SetViewXml_Client(string viewXml)
		{
			this.SetViewXml(viewXml);
			this.Update();
		}

		// Token: 0x0600F007 RID: 61447 RVA: 0x005E0487 File Offset: 0x005DE687
		public string GetViewXml()
		{
			return this.ListViewXml;
		}

		// Token: 0x17004999 RID: 18841
		// (get) Token: 0x0600F008 RID: 61448 RVA: 0x005E048F File Offset: 0x005DE68F
		internal XmlNode Node
		{
			get
			{
				this.EnsureHeaderXmlDocument();
				return this.m_xdView.DocumentElement;
			}
		}

		// Token: 0x0600F009 RID: 61449 RVA: 0x005E04A2 File Offset: 0x005DE6A2
		[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
		public override string ToString()
		{
			return this.Title;
		}

		// Token: 0x0600F00A RID: 61450 RVA: 0x005E04AA File Offset: 0x005DE6AA
		[ClientCallableMethod(OperationType = OperationType.Read)]
		[return: ClientCallableConstraint(FixedId = "validhtml", Type = ClientCallableConstraintType.Custom, Value = "It MUST be HTML as specified in [HTML].")]
		public string RenderAsHtml()
		{
			return this.m_Views.List.RenderAsHtml(null, this);
		}

		// Token: 0x0600F00B RID: 61451 RVA: 0x005E04C0 File Offset: 0x005DE6C0
		[SuppressPoundPercentUnsafeRef(new string[] { "db4f906d-926d-4e8c-b00d-a1f89ed68db5" })]
		public string RenderAsHtml(bool bInFrameset, bool bIncludeNewItem, string strSourceAbsoluteUrl)
		{
			SPWeb spweb = null;
			if (bInFrameset)
			{
				spweb = this.m_Views.List.Lists.Web;
				spweb.Request.SetVar(spweb.Url, "ListUrl", this.ParentList.DefaultViewUrl);
				spweb.Request.SetVar(spweb.Url, "IncludeNewItem", bIncludeNewItem.ToString());
				if (strSourceAbsoluteUrl != null)
				{
					spweb.Request.SetVar(spweb.Url, "Source", strSourceAbsoluteUrl);
				}
			}
			string text = this.RenderAsHtml();
			if (bInFrameset)
			{
				spweb.Request.ClearAllVars(spweb.Url);
			}
			return text;
		}

		// Token: 0x0600F00C RID: 61452 RVA: 0x005E055C File Offset: 0x005DE75C
		[ClientCallable]
		[ClientCallableExceptionConstraint(FixedId = "viewdne1", Condition = "View does not exist.", ErrorType = typeof(InvalidOperationException))]
		public void Update()
		{
			int num = -1;
			if (!this.m_bExistsInDatabase)
			{
				throw new InvalidOperationException();
			}
			this.EnsureFullBlownXmlDocument();
			string baseViewID = this.BaseViewID;
			if (baseViewID != null)
			{
				num = Convert.ToInt32(baseViewID);
			}
			if (this.GetNodeFromXmlDom("RowLimit") == null)
			{
				this.RowLimit = 2147483647U;
			}
			SPSecurity.SetListInHttpContext(HttpContext.Current, this.m_Views.List.InternalName);
			SPViewScope scope = this.Scope;
			uint num2 = this.Flags & 4292866039U;
			if (scope == SPViewScope.Recursive || scope == SPViewScope.RecursiveAll)
			{
				num2 |= 4096U;
			}
			if (scope == SPViewScope.Recursive || scope == SPViewScope.FilesOnly)
			{
				num2 |= 2097152U;
			}
			if (this.EditorModified)
			{
				num2 |= 2U;
			}
			num2 = (this.IncludeRootFolder ? (num2 | 134217728U) : (num2 & 4160749567U));
			if (this.Hidden)
			{
				num2 |= 8U;
			}
			num2 = (this.MobileView ? (num2 | 8388608U) : (num2 & 4286578687U));
			num2 = (this.MobileDefaultView ? (num2 | 16777216U) : (num2 & 4278190079U));
			num2 = (this.TabularView ? (num2 | 4U) : (num2 & 4294967291U));
			num2 = (this.DefaultViewForContentType ? (num2 | 268435456U) : (num2 & 4026531839U));
			num2 = (this.ReadOnlyView ? (num2 | 32U) : (num2 & 4294967263U));
			this.m_Views.List.Lists.Web.Request.UpdateView(this.m_Views.List.Lists.Web.Url, this.m_Views.List.InternalName, this.InternalName, this.m_bTitleDirty ? this.Title : null, num, string.IsNullOrEmpty(this._listViewXml) ? this.Node.InnerXml : this._listViewXml, this.ContentTypeId.ToString(), this.DefaultView, this.PersonalView, (int)num2, (byte)this.Level);
			this.m_Views.SetViewsStateAsDirty();
			this.m_bTitleDirty = false;
			if (this.m_titleResource != null)
			{
				this.m_titleResource.UpdateInternal();
			}
		}

		// Token: 0x0600F00D RID: 61453 RVA: 0x005E0767 File Offset: 0x005DE967
		[ClientCallable(ClientLibraryTargets = ClientLibraryTargets.RESTful, IsBeta = true)]
		internal SPSpotlightResult AddToSpotlight(int itemId, string folderPath, int afterItemId)
		{
			return SpotlightUtility.AddToSpotlight(this, itemId, folderPath, afterItemId);
		}

		// Token: 0x0600F00E RID: 61454 RVA: 0x005E0772 File Offset: 0x005DE972
		[ClientCallable(ClientLibraryTargets = ClientLibraryTargets.RESTful, IsBeta = true)]
		internal SPSpotlightResult RemoveFromSpotlight(int itemId, string folderPath)
		{
			return SpotlightUtility.RemoveFromSpotlight(this, itemId, folderPath);
		}

		// Token: 0x0600F00F RID: 61455 RVA: 0x005E077C File Offset: 0x005DE97C
		public string GetAggregationString(string name)
		{
			if (this.m_aggrDict != null)
			{
				return (string)this.m_aggrDict[name];
			}
			this.EnsureFullBlownXmlDocument();
			XmlNode node = this.GetNode("Aggregations");
			if (node == null || node.ChildNodes.Count == 0)
			{
				return string.Empty;
			}
			XmlNodeList childNodes = node.ChildNodes;
			this.m_aggrDict = new Hashtable(childNodes.Count);
			foreach (object obj in childNodes)
			{
				XmlNode xmlNode = (XmlNode)obj;
				if (xmlNode.Name == "FieldRef")
				{
					string namedStringItem = SPGlobal.GetNamedStringItem(xmlNode, "Name");
					if (!this.m_aggrDict.Contains(namedStringItem))
					{
						this.m_aggrDict[namedStringItem] = SPGlobal.GetNamedStringItem(xmlNode, "Type");
					}
				}
			}
			return (string)this.m_aggrDict[name];
		}

		// Token: 0x0600F010 RID: 61456 RVA: 0x005E0880 File Offset: 0x005DEA80
		[SubsetCallableExcludeMember(SubsetCallableExcludeMemberType.UnsupportedExternalType)]
		public static void OptOutTabularView(IEnumerable<SPTabularViewUpgradeInfo> viewsToUpgrade)
		{
			if (viewsToUpgrade == null)
			{
				throw new ArgumentNullException("viewsToUpgrade");
			}
			SPFarm local = SPFarm.Local;
			if (!local.CurrentUserIsAdministrator())
			{
				throw new SecurityException(SPResource.GetString("AccessDenied", new object[0]));
			}
			SPSqlCommand spsqlCommand = null;
			SPSqlCommand spsqlCommand2;
			spsqlCommand = (spsqlCommand2 = new SPSqlCommand());
			try
			{
				spsqlCommand.SetQuery("UPDATE AllWebParts\n");
				spsqlCommand.AppendQuery("  SET AllWebParts.tp_Flags = (AllWebParts.tp_Flags & ~4)\n");
				spsqlCommand.AppendQuery("  FROM AllWebParts\n");
				spsqlCommand.AppendQuery("  INNER JOIN AllLists\n");
				spsqlCommand.AppendQuery("  ON (AllLists.tp_ID=AllWebParts.tp_ListId) AND\n");
				spsqlCommand.AppendQuery("     (");
				bool flag = true;
				foreach (SPTabularViewUpgradeInfo sptabularViewUpgradeInfo in viewsToUpgrade)
				{
					if (sptabularViewUpgradeInfo == null)
					{
						throw new ArgumentNullException("viewInfo object");
					}
					if (sptabularViewUpgradeInfo.HasValidParameters)
					{
						if (flag)
						{
							flag = false;
						}
						else
						{
							spsqlCommand.AppendQuery(" OR ");
						}
						spsqlCommand.AppendQuery("(");
						spsqlCommand.AppendQuery(sptabularViewUpgradeInfo.BuildListClause());
						spsqlCommand.AppendQuery(" AND ");
						spsqlCommand.AppendQuery(sptabularViewUpgradeInfo.BuildViewClause());
						spsqlCommand.AppendQuery(")");
					}
				}
				if (flag)
				{
					throw new ArgumentException();
				}
				spsqlCommand.AppendQuery(")\n");
				spsqlCommand.AppendQuery("  WHERE AllWebParts.tp_Flags IS NOT NULL AND (AllWebParts.tp_Flags & 1) = 1\n");
				SPWebServiceCollection spwebServiceCollection = new SPWebServiceCollection(local);
				foreach (SPWebService spwebService in spwebServiceCollection)
				{
					foreach (SPWebApplication spwebApplication in spwebService.WebApplications)
					{
						foreach (SPContentDatabase spcontentDatabase in spwebApplication.ContentDatabases)
						{
							SqlSession sqlSession = spcontentDatabase.SqlSession;
							sqlSession.ExecuteNonQuery(spsqlCommand);
						}
					}
				}
			}
			finally
			{
				if (spsqlCommand2 != null)
				{
					((IDisposable)spsqlCommand2).Dispose();
				}
			}
		}

		// Token: 0x0600F011 RID: 61457 RVA: 0x005E0AF4 File Offset: 0x005DECF4
		public SPView Clone(string strNewViewName, uint iRowLimit, bool bPaged, bool bMakeViewDefault)
		{
			this.EnsureFullBlownXmlDocument();
			XmlDocument xmlDocument = new XmlDocument();
			using (XmlTextReader xmlTextReader = new XmlTextReader(new StringReader(this.Node.OuterXml)))
			{
				xmlTextReader.DtdProcessing = DtdProcessing.Prohibit;
				xmlDocument.Load(xmlTextReader);
			}
			XmlElement documentElement = xmlDocument.DocumentElement;
			SPWeb web = this.m_Views.List.Lists.Web;
			string text = null;
			string baseViewID = this.BaseViewID;
			int num = -1;
			SPSecurity.SetListInHttpContext(HttpContext.Current, this.m_Views.List.InternalName);
			web.Request.GetFileUrlFromViewTitle(web.Url, this.m_Views.List.InternalName, SPUtility.GetLocalizedString(strNewViewName, "core", web.Language), out text);
			string text2 = text;
			string text3 = this.ParentList.ParentWebUrl;
			if (!SPUtilityInternal.StsEndsWith(text3, "/"))
			{
				text3 += "/";
			}
			text2 = text3 + text2;
			SPGlobal.SetNamedStringItem(xmlDocument, documentElement, "Url", text2);
			SPGlobal.SetNamedStringItem(xmlDocument, documentElement, "DisplayName", strNewViewName);
			if (baseViewID != null)
			{
				SPGlobal.SetNamedStringItem(xmlDocument, documentElement, "BaseViewID", baseViewID);
				num = Convert.ToInt32(baseViewID);
			}
			SPView spview = new SPView(this.m_Views, xmlDocument);
			spview.DefaultView = bMakeViewDefault;
			spview.RowLimit = iRowLimit;
			spview.Paged = bPaged;
			spview.InternalType = this.InternalType;
			uint num2 = this.Flags;
			if (num2 == 0U)
			{
				try
				{
					num2 = Convert.ToUInt32(this.InternalType, CultureInfo.InvariantCulture);
				}
				catch
				{
				}
			}
			num2 &= 4293918719U;
			string text4 = null;
			web.Request.CreateView(web.Url, this.m_Views.List.InternalName, strNewViewName, num, spview.Node.InnerXml, text, num2, bMakeViewDefault, out text4);
			SPGlobal.SetNamedStringItem(xmlDocument, spview.Node, "Name", text4);
			spview.ExistsInDatabase = true;
			this.m_Views.SetViewsStateAsDirty();
			return spview;
		}

		// Token: 0x0600F012 RID: 61458 RVA: 0x005E0D10 File Offset: 0x005DEF10
		public void ApplyStyle(SPViewStyle viewStyle)
		{
			XmlNode xmlNode = this.GetNodeFromXmlDom("ViewStyle");
			if (xmlNode == null)
			{
				XmlNode xmlNode2 = SPGlobal.CreateNodeAndSetInnerXml(this.m_xdView, "ViewStyle", string.Empty);
				this.Node.AppendChild(xmlNode2);
				xmlNode = xmlNode2;
			}
			SPGlobal.SetNamedIntItem(this.m_xdView, xmlNode, "ID", viewStyle.ID);
			this.ViewHeader = null;
			this.ViewBody = null;
			this.ViewFooter = null;
			this.ViewEmpty = null;
			this.GroupByHeader = null;
			this.GroupByFooter = null;
		}

		// Token: 0x0600F013 RID: 61459 RVA: 0x005E0D94 File Offset: 0x005DEF94
		private void EnsureHeaderXmlDocument()
		{
			if (this.m_xdView != null)
			{
				return;
			}
			this.m_xdView = new XmlDocument();
			using (XmlTextReader xmlTextReader = new XmlTextReader(new StringReader((string)this.m_arrViewSchema[1, this.m_Index])))
			{
				xmlTextReader.DtdProcessing = DtdProcessing.Prohibit;
				this.m_xdView.Load(xmlTextReader);
			}
			this.m_bFullBlownXmlDoc = false;
		}

		// Token: 0x0600F014 RID: 61460 RVA: 0x005E0E10 File Offset: 0x005DF010
		internal void EnsureFullBlownXmlDocument()
		{
			if (this.m_xdView != null && this.m_bFullBlownXmlDoc)
			{
				return;
			}
			SPList list = this.m_Views.List;
			SPWeb web = list.Lists.Web;
			SPSecurity.SetListInHttpContext(HttpContext.Current, list.InternalName);
			try
			{
				using (SPChunkedStringBuffer spchunkedStringBuffer = new SPChunkedStringBuffer())
				{
					using (SPXmlTextWriter spxmlTextWriter = new SPXmlTextWriter(spchunkedStringBuffer))
					{
						SPXmlStringCallback spxmlStringCallback = new SPXmlStringCallback(spxmlTextWriter);
						web.Request.GetSingleViewSchemaXml(web.Url, list.InternalName, this.InternalName, (byte)this.Level, spxmlStringCallback);
						using (SPXmlTextReader spxmlTextReader = new SPXmlTextReader(spchunkedStringBuffer))
						{
							spxmlTextReader.DtdProcessing = DtdProcessing.Prohibit;
							this.m_xdView.Load(spxmlTextReader);
						}
					}
				}
			}
			catch (Exception ex)
			{
				ULS.SendTraceTag(1664961U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Unexpected, "SPView.EnsureFullBlownXmlDocument: failed with {0}", new object[] { ex.Message });
				SPStringCallback spstringCallback = new SPStringCallback();
				web.Request.GetSingleViewSchemaXml(web.Url, list.InternalName, this.InternalName, (byte)this.Level, spstringCallback);
				using (XmlTextReader xmlTextReader = new XmlTextReader(new StringReader(spstringCallback.StringResult)))
				{
					xmlTextReader.DtdProcessing = DtdProcessing.Prohibit;
					this.m_xdView.Load(xmlTextReader);
				}
			}
			this.m_bFullBlownXmlDoc = true;
		}

		// Token: 0x0600F015 RID: 61461 RVA: 0x005E0FB0 File Offset: 0x005DF1B0
		private string GetAttributeValue(string attrName)
		{
			this.EnsureHeaderXmlDocument();
			XmlNode namedItem = this.Node.Attributes.GetNamedItem(attrName);
			if (namedItem == null)
			{
				return null;
			}
			return namedItem.Value;
		}

		// Token: 0x0600F016 RID: 61462 RVA: 0x005E0FE0 File Offset: 0x005DF1E0
		private bool GetBooleanAttributeValue(string attrName)
		{
			string attributeValue = this.GetAttributeValue(attrName);
			return attributeValue != null && (string.Compare(attributeValue, "TRUE", StringComparison.OrdinalIgnoreCase) == 0 || attributeValue == "-1");
		}

		// Token: 0x0600F017 RID: 61463 RVA: 0x005E1018 File Offset: 0x005DF218
		private string SetAttributeValue(string attrName, string attrValue)
		{
			this.EnsureFullBlownXmlDocument();
			XmlNode namedItem = this.Node.Attributes.GetNamedItem(attrName);
			if (namedItem != null)
			{
				namedItem.Value = attrValue;
			}
			else
			{
				XmlAttribute xmlAttribute = this.m_xdView.CreateAttribute(attrName);
				xmlAttribute.Value = attrValue;
				this.Node.Attributes.SetNamedItem(xmlAttribute);
			}
			return attrValue;
		}

		// Token: 0x0600F018 RID: 61464 RVA: 0x005E1070 File Offset: 0x005DF270
		private bool SetBooleanAttributeValue(string attrName, bool attrValue)
		{
			this.EnsureFullBlownXmlDocument();
			XmlNode namedItem = this.Node.Attributes.GetNamedItem(attrName);
			if (namedItem != null)
			{
				namedItem.Value = (attrValue ? "TRUE" : "FALSE");
			}
			else
			{
				XmlAttribute xmlAttribute = this.m_xdView.CreateAttribute(attrName);
				xmlAttribute.Value = (attrValue ? "TRUE" : "FALSE");
				this.Node.Attributes.SetNamedItem(xmlAttribute);
			}
			return attrValue;
		}

		// Token: 0x0600F019 RID: 61465 RVA: 0x005E10E4 File Offset: 0x005DF2E4
		internal XmlNode GetNode(string nodeName)
		{
			string outerXmlForNode = this.GetOuterXmlForNode(nodeName);
			if (string.IsNullOrEmpty(outerXmlForNode))
			{
				return null;
			}
			XmlDocument xmlDocument = new XmlDocument();
			using (XmlTextReader xmlTextReader = new XmlTextReader(new StringReader(outerXmlForNode)))
			{
				xmlTextReader.DtdProcessing = DtdProcessing.Prohibit;
				xmlDocument.Load(xmlTextReader);
			}
			return xmlDocument.DocumentElement;
		}

		// Token: 0x0600F01A RID: 61466 RVA: 0x005E1148 File Offset: 0x005DF348
		internal XmlNode GetNodeFromXmlDom(string nodeName)
		{
			this.EnsureFullBlownXmlDocument();
			XmlNodeList childNodes = this.Node.ChildNodes;
			for (int i = 0; i < childNodes.Count; i++)
			{
				if (childNodes.Item(i).Name == nodeName)
				{
					return childNodes.Item(i);
				}
			}
			return null;
		}

		// Token: 0x0600F01B RID: 61467 RVA: 0x005E1195 File Offset: 0x005DF395
		internal void GetOuterXmlForNode(XmlTextWriter w, string nodeName)
		{
			w.WriteRaw(this.GetOuterXmlForNode(nodeName));
		}

		// Token: 0x0600F01C RID: 61468 RVA: 0x005E11A4 File Offset: 0x005DF3A4
		private string GetOuterXmlForNode(string nodeName)
		{
			if (this.m_xdView != null && this.m_bFullBlownXmlDoc)
			{
				XmlNode nodeFromXmlDom = this.GetNodeFromXmlDom(nodeName);
				if (nodeFromXmlDom != null)
				{
					return nodeFromXmlDom.OuterXml;
				}
				return null;
			}
			else
			{
				switch (nodeName)
				{
				case "Query":
					return (string)this.m_arrViewSchema[3, this.m_Index];
				case "ViewFields":
					return (string)this.m_arrViewSchema[4, this.m_Index];
				case "RowLimit":
					return (string)this.m_arrViewSchema[5, this.m_Index];
				case "Formats":
					return (string)this.m_arrViewSchema[6, this.m_Index];
				case "Aggregations":
					return (string)this.m_arrViewSchema[7, this.m_Index];
				case "OpenApplicationExtension":
					return (string)this.m_arrViewSchema[9, this.m_Index];
				case "ViewStyle":
					return (string)this.m_arrViewSchema[10, this.m_Index];
				case "ParameterBindings":
					return (string)this.m_arrViewSchema[11, this.m_Index];
				case "XslLink":
					return (string)this.m_arrViewSchema[13, this.m_Index];
				case "Xsl":
					return (string)this.m_arrViewSchema[12, this.m_Index];
				case "SpotlightInfo":
					return (string)this.m_arrViewSchema[26, this.m_Index];
				case "Visualization":
					return (string)this.m_arrViewSchema[27, this.m_Index];
				case "JSLink":
					return (string)this.m_arrViewSchema[25, this.m_Index];
				case "CustomFormatter":
					return (string)this.m_arrViewSchema[28, this.m_Index];
				case "ColumnWidth":
					return (string)this.m_arrViewSchema[29, this.m_Index];
				case "JS":
					return (string)this.m_arrViewSchema[24, this.m_Index];
				case "InlineEdit":
					return (string)this.m_arrViewSchema[14, this.m_Index];
				case "Mobile":
					return (string)this.m_arrViewSchema[15, this.m_Index];
				case "CalendarViewStyles":
					return (string)this.m_arrViewSchema[16, this.m_Index];
				case "Method":
					return (string)this.m_arrViewSchema[17, this.m_Index];
				case "Joins":
					return (string)this.m_arrViewSchema[18, this.m_Index];
				case "ProjectedFields":
					return (string)this.m_arrViewSchema[19, this.m_Index];
				}
				XmlNode nodeFromXmlDom2 = this.GetNodeFromXmlDom(nodeName);
				if (nodeFromXmlDom2 != null)
				{
					return nodeFromXmlDom2.OuterXml;
				}
				return null;
			}
		}

		// Token: 0x0600F01D RID: 61469 RVA: 0x005E15B8 File Offset: 0x005DF7B8
		private string GetInnerXmlFromOuterXml(string nodeName, string xml)
		{
			if (xml == null)
			{
				return xml;
			}
			using (StringReader stringReader = new StringReader(xml))
			{
				using (XmlTextReader xmlTextReader = new XmlTextReader(stringReader))
				{
					xmlTextReader.DtdProcessing = DtdProcessing.Prohibit;
					xmlTextReader.WhitespaceHandling = WhitespaceHandling.Significant;
					bool flag = xmlTextReader.MoveToContent() != XmlNodeType.None;
					if (flag && xmlTextReader.NodeType == XmlNodeType.Element && xmlTextReader.Name == nodeName)
					{
						return xmlTextReader.ReadInnerXml();
					}
				}
			}
			throw new ArgumentException();
		}

		// Token: 0x0600F01E RID: 61470 RVA: 0x005E1654 File Offset: 0x005DF854
		private string GetInnerTextFromOuterXml(string nodeName, string xml)
		{
			if (xml == null)
			{
				return xml;
			}
			using (StringReader stringReader = new StringReader(xml))
			{
				using (XmlTextReader xmlTextReader = new XmlTextReader(stringReader))
				{
					xmlTextReader.DtdProcessing = DtdProcessing.Prohibit;
					xmlTextReader.WhitespaceHandling = WhitespaceHandling.Significant;
					bool flag = xmlTextReader.MoveToContent() != XmlNodeType.None;
					if (flag && xmlTextReader.NodeType == XmlNodeType.Element && xmlTextReader.Name == nodeName)
					{
						return xmlTextReader.ReadString();
					}
				}
			}
			throw new ArgumentException();
		}

		// Token: 0x0600F01F RID: 61471 RVA: 0x005E16F0 File Offset: 0x005DF8F0
		internal static string GetOuterXmlFromOuterXml(string nodeName, string xml)
		{
			if (xml == null)
			{
				return xml;
			}
			using (StringReader stringReader = new StringReader(xml))
			{
				using (XmlTextReader xmlTextReader = new XmlTextReader(stringReader))
				{
					xmlTextReader.DtdProcessing = DtdProcessing.Prohibit;
					xmlTextReader.WhitespaceHandling = WhitespaceHandling.Significant;
					if (SPKillSwitch.IsActivated(SPView.s_guidSupportWhereInOverrideViewXml, "5/8/2017", "SupportWhereInOverrideViewXml"))
					{
						bool flag = xmlTextReader.MoveToContent() != XmlNodeType.None;
						if (flag && xmlTextReader.NodeType == XmlNodeType.Element && xmlTextReader.Name == nodeName)
						{
							return xmlTextReader.ReadOuterXml();
						}
					}
					else
					{
						while (xmlTextReader.Read())
						{
							if (xmlTextReader.Name == nodeName && xmlTextReader.NodeType == XmlNodeType.Element)
							{
								return xmlTextReader.ReadOuterXml();
							}
						}
					}
				}
			}
			return string.Empty;
		}

		// Token: 0x0600F020 RID: 61472 RVA: 0x005E17C8 File Offset: 0x005DF9C8
		private string GetInnerXmlForNode(string nodeName)
		{
			return this.GetInnerXmlFromOuterXml(nodeName, this.GetOuterXmlForNode(nodeName));
		}

		// Token: 0x0600F021 RID: 61473 RVA: 0x005E17D8 File Offset: 0x005DF9D8
		private string GetInnerTextForNode(string nodeName)
		{
			return this.GetInnerTextFromOuterXml(nodeName, this.GetOuterXmlForNode(nodeName));
		}

		// Token: 0x0600F022 RID: 61474 RVA: 0x005E17E8 File Offset: 0x005DF9E8
		private string SetInnerXmlForNode(string nodeName, string xml)
		{
			XmlNode xmlNode = this.GetNodeFromXmlDom(nodeName);
			if (xml != null)
			{
				if (xmlNode == null)
				{
					xmlNode = this.m_xdView.CreateElement(nodeName);
					this.Node.AppendChild(xmlNode);
				}
				xmlNode.InnerXml = xml;
				return xml;
			}
			if (xmlNode != null)
			{
				xmlNode.ParentNode.RemoveChild(xmlNode);
			}
			return null;
		}

		// Token: 0x0600F023 RID: 61475 RVA: 0x005E1838 File Offset: 0x005DFA38
		private string SetInnerTextForNode(string nodeName, string xml)
		{
			XmlNode xmlNode = this.GetNodeFromXmlDom(nodeName);
			if (xml != null)
			{
				if (xmlNode == null)
				{
					xmlNode = this.m_xdView.CreateElement(nodeName);
					this.Node.AppendChild(xmlNode);
				}
				xmlNode.InnerText = xml;
				return xml;
			}
			if (xmlNode != null)
			{
				xmlNode.ParentNode.RemoveChild(xmlNode);
			}
			return null;
		}

		// Token: 0x0600F024 RID: 61476 RVA: 0x005E1888 File Offset: 0x005DFA88
		internal bool IsProjectedField(string strField)
		{
			string projectedFields = this.ProjectedFields;
			if (!string.IsNullOrEmpty(projectedFields))
			{
				XmlTextReader xmlTextReader = new XmlTextReader(projectedFields, XmlNodeType.Element, null);
				xmlTextReader.DtdProcessing = DtdProcessing.Prohibit;
				while (xmlTextReader.Read())
				{
					if (xmlTextReader.Name == "Field" && xmlTextReader.NodeType == XmlNodeType.Element)
					{
						string attribute = xmlTextReader.GetAttribute("Name");
						if (attribute == strField)
						{
							return true;
						}
					}
				}
			}
			return false;
		}

		// Token: 0x0600F025 RID: 61477 RVA: 0x005E18F4 File Offset: 0x005DFAF4
		private void SetMethod(string xmlMethod)
		{
			XmlNode xmlNode = null;
			if (!string.IsNullOrEmpty(xmlMethod))
			{
				XmlDocument xmlDocument = new XmlDocument();
				using (XmlTextReader xmlTextReader = new XmlTextReader(new StringReader(xmlMethod)))
				{
					xmlTextReader.DtdProcessing = DtdProcessing.Prohibit;
					xmlDocument.Load(xmlTextReader);
				}
				XmlNode documentElement = xmlDocument.DocumentElement;
				if (documentElement.Name == "Method")
				{
					string text = SPUtility.XmlGetAttrVal(documentElement, "Name");
					if (string.IsNullOrEmpty(text))
					{
						throw new SPException(SPResource.GetString("SPViewMethod_NameMustBeSpecified", new object[] { xmlMethod }));
					}
					this.EnsureFullBlownXmlDocument();
					XmlAttribute xmlAttribute = this.m_xdView.CreateAttribute("Name");
					xmlAttribute.Value = text;
					xmlNode = this.m_xdView.CreateElement("Method");
					xmlNode.Attributes.SetNamedItem(xmlAttribute);
					foreach (object obj in documentElement.ChildNodes)
					{
						XmlNode xmlNode2 = (XmlNode)obj;
						if (!(xmlNode2.Name != "Filter"))
						{
							string text2 = SPUtility.XmlGetAttrVal(xmlNode2, "Name");
							string text3 = SPUtility.XmlGetAttrVal(xmlNode2, "Value");
							if (string.IsNullOrEmpty(text2) || text3 == null)
							{
								throw new SPException(SPResource.GetString("SPViewMethod_FilterNameAndValueMustBeSpecified", new object[] { xmlMethod }));
							}
							XmlNode xmlNode3 = this.m_xdView.CreateElement("Filter");
							XmlAttribute xmlAttribute2 = this.m_xdView.CreateAttribute("Name");
							xmlAttribute2.Value = text2;
							xmlNode3.Attributes.SetNamedItem(xmlAttribute2);
							XmlAttribute xmlAttribute3 = this.m_xdView.CreateAttribute("Value");
							xmlAttribute3.Value = text3;
							xmlNode3.Attributes.SetNamedItem(xmlAttribute3);
							xmlNode.AppendChild(xmlNode3);
						}
					}
				}
			}
			XmlNode nodeFromXmlDom = this.GetNodeFromXmlDom("Method");
			if (nodeFromXmlDom != null)
			{
				nodeFromXmlDom.ParentNode.RemoveChild(nodeFromXmlDom);
			}
			if (xmlNode != null)
			{
				this.Node.AppendChild(xmlNode);
			}
		}

		// Token: 0x0600F026 RID: 61478 RVA: 0x005E1B28 File Offset: 0x005DFD28
		[ClientCallableMethod(Name = "DeleteObject", RemoveThisObjectFromParentCollection = true)]
		[ClientCallableExceptionConstraint(FixedId = "viewalreadydeleted", ErrorCode = -2130575320, Condition = "The view has already been deleted.", ErrorType = typeof(SPException))]
		internal void Delete()
		{
			this.Views.Delete(this.ID);
		}

		// Token: 0x0600F027 RID: 61479 RVA: 0x005E1B3C File Offset: 0x005DFD3C
		internal uint GetLookupFieldCount()
		{
			uint num = 0U;
			foreach (object obj in this.ViewFields)
			{
				string text = (string)obj;
				SPField fieldByInternalName = this.ParentList.Fields.GetFieldByInternalName(text);
				SPFieldType spfieldType = fieldByInternalName.Type;
				if (spfieldType == SPFieldType.Invalid)
				{
					try
					{
						spfieldType = (SPFieldType)Enum.Parse(typeof(SPFieldType), fieldByInternalName.FieldTypeDefinition.BaseRenderingTypeName);
					}
					catch (ArgumentException)
					{
					}
				}
				if (spfieldType == SPFieldType.Lookup || spfieldType == SPFieldType.User || spfieldType == SPFieldType.WorkflowStatus)
				{
					num += 1U;
				}
			}
			return num;
		}

		// Token: 0x0600F028 RID: 61480 RVA: 0x005E1BF8 File Offset: 0x005DFDF8
		[SuppressPoundPercentUnsafeRef(new string[] { "bae4d077-53b7-4a79-8fb7-717da4d0c603" })]
		internal HashSet<SPField> GetIndexableFieldsFromQuery()
		{
			HashSet<SPField> hashSet = new HashSet<SPField>();
			XmlReaderSettings xmlReaderSettings = new XmlReaderSettings();
			xmlReaderSettings.ConformanceLevel = ConformanceLevel.Auto;
			using (XmlReader xmlReader = XmlReader.Create(new XmlTextReader(this.Query, XmlNodeType.Element, null)
			{
				DtdProcessing = DtdProcessing.Prohibit
			}, xmlReaderSettings))
			{
				bool flag = false;
				SPField spfield = null;
				SPViewScope scope = this.Scope;
				bool flag2 = scope == SPViewScope.Recursive || scope == SPViewScope.RecursiveAll || !this.ParentList.EnableFolderCreation;
				while (xmlReader.Read())
				{
					if (xmlReader.NodeType == XmlNodeType.Element)
					{
						if (SPUtility.StsCompareStrings("Where", xmlReader.Name))
						{
							flag = true;
							break;
						}
						if (flag2)
						{
							if (SPUtility.StsCompareStrings("OrderBy", xmlReader.Name))
							{
								spfield = SPListItemCollection.GetQueryOrderByField(this.ParentList, xmlReader, false);
							}
							else if (SPUtility.StsCompareStrings("GroupBy", xmlReader.Name))
							{
								flag2 = false;
								spfield = null;
							}
						}
					}
				}
				if (!flag)
				{
					if (spfield != null && spfield.Indexable && !this.HasAggregations)
					{
						hashSet.Add(spfield);
					}
					return hashSet;
				}
				while (!xmlReader.EOF && (xmlReader.NodeType != XmlNodeType.EndElement || !SPUtility.StsCompareStrings("Where", xmlReader.Name)))
				{
					if (xmlReader.NodeType == XmlNodeType.Element)
					{
						if (this.isQueryElementNotIndexable(xmlReader.Name))
						{
							xmlReader.Skip();
							continue;
						}
						if (SPUtility.StsCompareStrings("FieldRef", xmlReader.Name))
						{
							string attribute = xmlReader.GetAttribute("Name");
							if (!string.IsNullOrEmpty(attribute))
							{
								SPField fieldByInternalName = this.ParentList.Fields.GetFieldByInternalName(attribute, false);
								if (fieldByInternalName != null && fieldByInternalName.Indexable)
								{
									hashSet.Add(fieldByInternalName);
								}
							}
						}
					}
					if (!xmlReader.Read())
					{
						break;
					}
				}
			}
			if (hashSet.Count == 0)
			{
				ULS.SendTraceTag(5908508U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Verbose, "SPView.GetIndexableFieldsFromQuery: Not able to find any fields to index for the view [ID={0}, Name={1}, Url={2}]", new object[]
				{
					this.ID.ToString(),
					this.InternalName,
					this.Url
				});
			}
			return hashSet;
		}

		// Token: 0x0600F029 RID: 61481 RVA: 0x005E1E1C File Offset: 0x005E001C
		private bool isQueryElementNotIndexable(string elementName)
		{
			HashSet<string> hashSet = new HashSet<string> { "Or" };
			return hashSet.Contains(elementName);
		}

		// Token: 0x0600F02A RID: 61482 RVA: 0x005E1E44 File Offset: 0x005E0044
		[SuppressPoundPercentUnsafeRef(new string[] { "bae4d077-53b7-4a79-8fb7-717da4d0c603" })]
		internal IndexableFieldInfo GetIndexableFieldInfoFromQuery()
		{
			SPField spfield = null;
			HashSet<SPField> hashSet = null;
			XmlReaderSettings xmlReaderSettings = new XmlReaderSettings();
			xmlReaderSettings.ConformanceLevel = ConformanceLevel.Auto;
			using (XmlReader xmlReader = XmlReader.Create(new XmlTextReader(this.Query, XmlNodeType.Element, null)
			{
				DtdProcessing = DtdProcessing.Prohibit
			}, xmlReaderSettings))
			{
				spfield = null;
				while (xmlReader.Read())
				{
					if (xmlReader.NodeType == XmlNodeType.Element)
					{
						if (SPUtility.StsCompareStrings("Where", xmlReader.Name))
						{
							hashSet = this.GetIndexableFieldsFromWhere(xmlReader);
						}
						else if (SPUtility.StsCompareStrings("OrderBy", xmlReader.Name))
						{
							spfield = SPListItemCollection.GetQueryOrderByField(this.ParentList, xmlReader, false);
							if (spfield != null && !spfield.Indexable)
							{
								spfield = null;
							}
						}
					}
				}
			}
			if (hashSet != null && spfield != null && hashSet.Count > 1 && hashSet.Contains(spfield))
			{
				hashSet.Clear();
				hashSet.Add(spfield);
			}
			IndexableFieldInfo indexableFieldInfo = null;
			if (spfield == null && (hashSet == null || hashSet.Count == 0))
			{
				ULS.SendTraceTag(22816473U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Verbose, "SPView.GetIndexableFieldsFromQuery: Not able to find any fields to index for the view [ID={0}, Name={1}, Url={2}]", new object[]
				{
					this.ID.ToString(),
					this.InternalName,
					this.Url
				});
			}
			else
			{
				indexableFieldInfo = new IndexableFieldInfo(hashSet, spfield);
			}
			return indexableFieldInfo;
		}

		// Token: 0x0600F02B RID: 61483 RVA: 0x005E1F94 File Offset: 0x005E0194
		internal HashSet<SPField> GetIndexableFieldsFromWhere(XmlReader reader)
		{
			HashSet<SPField> hashSet = null;
			while (reader.Read() && (reader.NodeType != XmlNodeType.EndElement || !SPUtility.StsCompareStrings("Where", reader.Name)))
			{
				if (reader.NodeType == XmlNodeType.Element)
				{
					if (SPUtility.StsCompareStrings("FieldRef", reader.Name))
					{
						string attribute = reader.GetAttribute("Name");
						if (!string.IsNullOrEmpty(attribute))
						{
							SPField fieldByInternalName = this.ParentList.Fields.GetFieldByInternalName(attribute, false);
							if (fieldByInternalName != null && fieldByInternalName.Indexable)
							{
								if (hashSet == null)
								{
									hashSet = new HashSet<SPField>();
								}
								hashSet.Add(fieldByInternalName);
							}
						}
					}
					else if (!this.isQueryElementIndexable(reader.Name))
					{
						reader.Skip();
					}
				}
			}
			return hashSet;
		}

		// Token: 0x0600F02C RID: 61484 RVA: 0x005E2044 File Offset: 0x005E0244
		private bool isQueryElementIndexable(string elementName)
		{
			return SPView.m_hsetIndexableElements.Contains(elementName);
		}

		// Token: 0x040095E7 RID: 38375
		private readonly SPViewCollection m_Views;

		// Token: 0x040095E8 RID: 38376
		private readonly object[,] m_arrViewSchema;

		// Token: 0x040095E9 RID: 38377
		private readonly int m_Index;

		// Token: 0x040095EA RID: 38378
		private XmlDocument m_xdView;

		// Token: 0x040095EB RID: 38379
		private bool m_bFullBlownXmlDoc;

		// Token: 0x040095EC RID: 38380
		private bool m_isXslView;

		// Token: 0x040095ED RID: 38381
		private bool m_isGroupRender;

		// Token: 0x040095EE RID: 38382
		private bool m_bExistsInDatabase;

		// Token: 0x040095EF RID: 38383
		private Hashtable m_aggrDict;

		// Token: 0x040095F0 RID: 38384
		private SPUserResource m_titleResource;

		// Token: 0x040095F1 RID: 38385
		private bool m_bTitleDirty;

		// Token: 0x040095F2 RID: 38386
		private IView m_iviewFinder;

		// Token: 0x040095F3 RID: 38387
		private bool? m_isGroupByView;

		// Token: 0x040095F4 RID: 38388
		private bool? _evaluatedViewDataForTimeline;

		// Token: 0x040095F5 RID: 38389
		private bool? _evaluatedViewDataForStrikethroughOnCompleted;

		// Token: 0x040095F6 RID: 38390
		private bool m_isListView = true;

		// Token: 0x040095F7 RID: 38391
		private static readonly Guid ClassicVsModern = new Guid("e8eaacc2-89bf-4f85-919d-059ad3f0eb0b");

		// Token: 0x040095F8 RID: 38392
		private bool? _vanillaUser = null;

		// Token: 0x040095F9 RID: 38393
		private string _baseViewID;

		// Token: 0x040095FA RID: 38394
		private string _overrideSelectCommand;

		// Token: 0x040095FB RID: 38395
		private string _listViewXml;

		// Token: 0x040095FC RID: 38396
		private static readonly Guid s_guidSupportWhereInOverrideViewXml = new Guid("859A6D70-134C-4A87-8D77-73B6A5D00069");

		// Token: 0x040095FD RID: 38397
		private static HashSet<string> m_hsetIndexableElements = new HashSet<string> { "And", "BeginsWith", "Eq", "Gt", "Geq", "In", "Lt", "Leq" };
	}
}
