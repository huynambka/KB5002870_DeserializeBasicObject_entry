using System;
using System.Collections;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Collections.Specialized;
using System.ComponentModel;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Reflection;
using System.Security.Permissions;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading;
using System.Web;
using System.Web.Configuration;
using System.Web.Script.Serialization;
using System.Web.UI;
using System.Web.UI.WebControls.WebParts;
using System.Xml;
using Microsoft.BusinessData.MetadataModel;
using Microsoft.Office.Audit.Schema.SLAPI.SharePoint;
using Microsoft.Office.OpenWebApplication;
using Microsoft.SharePoint.Activities;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.ApplicationRuntime;
using Microsoft.SharePoint.Client;
using Microsoft.SharePoint.ClientSideComponent;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.DirectorySoap;
using Microsoft.SharePoint.Flighting;
using Microsoft.SharePoint.Flighting.Runtime;
using Microsoft.SharePoint.GlobalEnums;
using Microsoft.SharePoint.Internal;
using Microsoft.SharePoint.JSGrid;
using Microsoft.SharePoint.JsonUtilities;
using Microsoft.SharePoint.Library;
using Microsoft.SharePoint.Meetings;
using Microsoft.SharePoint.MicroService.Internal;
using Microsoft.SharePoint.Navigation;
using Microsoft.SharePoint.PageInstrumentation;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Sharing;
using Microsoft.SharePoint.Upgrade;
using Microsoft.SharePoint.Utilities;
using Microsoft.SharePoint.Utilities.Syndication;
using Microsoft.SharePoint.WebControls;
using Microsoft.SharePoint.WebPartPages;
using Microsoft.SharePoint.Webhooks;
using Microsoft.SharePoint.Workflow;

namespace Microsoft.SharePoint;

[ClientCallableType(Name = "List", ServerTypeId = "{D89F0B18-614E-4b4a-BAC0-FD6142B55448}", FactoryType = typeof(SPObjectFactory), ObjectUrlPathPropertyName = "Microsoft.SharePoint.SPObjectUrlPath.GetUrlPath", ObjectIdentityPropertyName = "CanonicalId", ObjectVersionPropertyName = "Version", EntityKeyPropertyNames = "ID", PatchUpdateMethodClientName = "Update", PutUpdateMethodClientName = "Update", DeleteMethodClientName = "DeleteObject", SampleUrl = "{apiroot}/web/lists({listid})", ETagPropertyName = "Version")]
[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
[SubsetCallableType(ForcePolymorphicForReturnTypes = true)]
public class SPList : SPSecurableObject
{
	public interface IRenderList
	{
		void SetList(SPList list);

		Stream RenderListDataAsStream(SPRenderListDataParameters parameters, SPRenderListDataOverrideParameters overrideParameters, TextWriter textWriter);
	}

	internal enum ListUsageKind
	{
		ItemGet,
		ItemNew,
		ItemRemove,
		ItemSet,
		ItemsGet,
		ItemsMove
	}

	private const string ItemContentType = "Item";

	private const string ItemContentTypeId = "0x0";

	private const string k_strAlertTemplateName = "vti_AlertTemplateName";

	private const string k_strSmsAlertTemplateName = "vti_SmsAlertTemplateName";

	private const string k_strKnowledgePropertyName = "vti_Knowledge";

	internal const string k_strUseFormsForDisplayPropertyName = "vti_UseFormsForDisplay";

	private const string k_strHasUpdatedTitle = "vti_HasUpdatedTitle";

	private const string c_styleLibDatabaseLocation = "Style Library";

	private const string c_formsTempLibDatabaseLocation = "FormServerTemplates";

	private const int maxSendToNameLen = 255;

	private const int maxSendToUrlLen = 255;

	private const int DEFAULT_MAX_JSON_LENGTH = 2097152;

	private const string c_isEnterpriseGallery = "IsEnterpriseGallery";

	private const string ZeroRoundTripDisabledPropertyName = "DisableOpenFileAsync";

	private const string CheckoutUserIdFieldName = "CheckedOutUserId";

	private const string ViewFieldsStartTag = "<ViewFields>";

	private const string ViewFieldsEndTag = "</ViewFields>";

	private const string c_FilterOnly = "FilterOnly";

	private const string c_Filter = "Filter";

	internal const SPBasePermissions PermissionsToRemoveForReadOnlyUI = SPBasePermissions.AddListItems | SPBasePermissions.EditListItems | SPBasePermissions.DeleteListItems | SPBasePermissions.ApproveItems | SPBasePermissions.DeleteVersions | SPBasePermissions.CancelCheckout;

	private const string ForceNewExperienceForListsCookieName = "splfnu";

	private const string ForceNewExperienceForListsQueryStringParameterKey = "TryNewExperience";

	private static Guid s_guidMetadataNavFeatureGuid = new Guid("7201d6a4-a5d3-49a1-8c19-19c4bac6e668");

	private static Guid s_guidSingleItemQueryBypassThrottle = new Guid("{B0D1737B-681A-4516-98D1-92714CE8B47C}");

	private static Guid s_guidUseSPResourcePath = new Guid("{2E56261A-EB6F-41C7-9DF3-332E804A08C9}");

	private static Guid s_guidGetItemWIthDataViewFlag = new Guid("{E0985290-E6A6-49AC-892B-D72F6916757D}");

	private static Guid s_guidEncodePagePath = new Guid("{481B91EC-3BA0-4E61-9392-D175ACC2D1BA}");

	private static Guid s_guidReturnEnableAttachments = new Guid("{7FE5E99D-CE5B-4D18-A6FC-0AA3FC35B490}");

	internal static Guid s_guidSupportReplaceGroup = new Guid("{F710A7AF-2F3C-493C-8F3C-862B9AF110FB}");

	private static Guid s_guidLogThrottleInfo = new Guid("D7D9AAB0-6709-42A5-8DCB-BB10C2C11A45");

	private static Guid s_guidUseDecodedUrAttachments = new Guid("F43DF5EB-4EB1-4675-90AA-CCD23A368EA2");

	private static Guid s_guidSupportIncrementalFetch = new Guid("27A05397-D571-42A4-A476-1513E3D9B947");

	private static Guid s_guidReturnPageLimit = new Guid("2E076314-5C9D-4BB8-8D17-430F0E96268C");

	private static Guid s_guidSupportXLTXTemplateContentType = new Guid("A5325C4B-4F6F-46AC-9365-86913702260A");

	private static Guid s_guidMetadataNavFeatureEnabled = new Guid("A0BB7BF1-0C11-4140-826C-82CFCE3F14EF");

	private static Guid s_guidReturnFilterQueryString = new Guid("D34C3EC1-19D1-4BD4-B17F-5A764DFD6536");

	private static Guid s_guidReturnRootFolderExist = new Guid("6714A626-7F1B-4A7D-9C7B-D8BF3CAA117A");

	private static Guid s_guidMsFormCanBeEnabled = new Guid("F78E2BDA-D32D-430E-B42F-E96742BF4CBA");

	private static Guid s_guidReturnViewCustomFormatter = new Guid("5C9AB025-1985-4297-8A00-02057FD4B271");

	private static Guid s_guidCheckQueryString = new Guid("AE915124-CAAD-4073-89B3-3517E6787EF4");

	private static Guid s_guidRenderAppendOnlyInfo = new Guid("14090F13-4C07-4735-A72C-5E093D13E647");

	private static Guid s_guidReturnListContextEnabled = new Guid("C451EB69-3335-4FF9-ACBD-8380C4B51C3E");

	private static Guid s_guidReturnRequiredFields = new Guid("C4171A04-0338-409B-956D-ED9C5F7322A9");

	private static Guid s_guidVisioEditLicenseCheck = new Guid("75D2F2A7-BAAA-4FE4-A315-D9C10A9F33AE");

	private static Guid s_guidThrowForNoIndexableContent = new Guid("a9f299fc-36a0-4e63-b279-d2c0a65ec85f");

	private static Guid s_guidSetListGroupingFlag = new Guid("6006AC95-4C57-4ACD-9D20-73182BC3D1EB");

	private static Guid s_guidSendDoNotCrawlForNoIndexableContent = new Guid("6a4a68f2-7c72-4bbc-90f9-49d601bdbc3a");

	private static Guid s_guidAddFolderPathParameter = new Guid("FFF90477-96F8-4717-BB45-7F4F7DABD341");

	private static Guid s_guidEnforceVisioEditLicenseCheck = new Guid("aec820b0-20a9-4be2-abf8-106d4b42db09");

	private static Guid s_guidNoLocForModernListGetData = new Guid("{95FF7AAA-4D6B-4824-88B5-89AF68BB815F}");

	private static Guid s_guidStopSetIsCatalogLibrary = new Guid("B04696CD-BCFA-4058-A746-96375141AB02");

	private static Guid s_guidRemoveAggregateNode = new Guid("{97AD1D91-13BF-459D-9316-A6C9E9BF846B}");

	internal static Guid s_guidSupportQuickLaunchL3 = new Guid("869DDA5C-8273-4623-B04A-52878AC27748");

	private static Guid s_guidNormalizeTemplateUrl = new Guid("{BA6E9B3C-609D-41D6-9EA3-96A4360334BE}");

	private static Guid s_guidReturnViewColumnWidth = new Guid("1930B83E-04E7-4A35-8ABF-0602732B5B09");

	private static Guid s_guidHandleLookupIdQueryParam = new Guid("4a5e6af9-4de1-4907-b0c2-e157149ad210");

	private static Guid s_guidProgIdListContextInfo = new Guid("B71DFF47-0668-4E9C-B123-865A5BC7F571");

	protected internal SPListCollection m_Lists;

	internal bool m_bDataSourceInitialized;

	private SPListDataSource m_datasrc;

	protected internal object[,] m_arrListProps;

	protected internal uint m_iRow;

	protected internal ListDictionary m_ListAttributesDict;

	private string m_InternalName;

	private bool m_bOnQuickLaunchInited;

	private bool m_bOnQuickLaunch;

	private SPFieldCollection m_Fields;

	private SPFormCollection m_Forms;

	private SPFormCollection m_LightweightForms;

	private SPViewCollection m_Views;

	private SPViewCollection m_LightweightViews;

	private SPSecurableObjectImpl m_SecurableObjectImpl;

	private SPReusableAcl m_acl;

	protected SPPermissionCollection m_Permissions;

	private bool m_EmailAliasUpdated;

	private bool m_SilentlyIgnoreUnavailableEmailAliases;

	private bool m_ForceUpdateDms;

	private bool m_bMiscPropsDirty;

	private string m_strAlertTemplateName;

	private bool m_bAlertTemplateIdDirty;

	private string m_strSmsAlertTemplateName;

	private bool m_bSmsAlertTemplateIdDirty;

	private string m_OldEmailAlias;

	private static readonly Guid useDefaultViewSpotlightInfoGuid = Guid.Parse("{adfa2ed7-a2b9-454f-8285-cf8bc2931534}");

	private SPListWorkflowAssociationCollection m_associatedWorkflowTemplates;

	private bool m_bSendToLocationSet;

	private string m_SendToLocationName;

	private string m_SendToLocationUrl;

	private SPAudit m_Audit;

	private bool m_FetchedListsPlusProps;

	private SPFieldIndexCollection m_fieldIndexes;

	private SPUserResourceCollection m_resources;

	private SPUserResource m_TitleResource;

	private SPUserResource m_DescriptionResource;

	private SPUserCustomActionCollection m_UserCustomActions;

	private bool m_bUnrestrictedUpdate;

	private bool m_bUnrestrictedUpdateInited;

	private int m_cWns = -1;

	private int m_singleItemQueryItemId;

	internal SPListItemCollection filteredItemsForHierarchy;

	internal SPQuery queryForHierarchy;

	private SPWeb m_parentWeb;

	internal string projectFieldsString;

	internal string joinsString;

	private bool m_bFullBlownView;

	private static int m_maxJsonLength;

	private Dictionary<Guid, SpecialFolderType> m_specialFolderInfo;

	private SPFolder m_rootFolder;

	private bool? m_isAttachmentLibrary;

	private bool? m_isSystemList;

	private static readonly Guid UseAuthorInsteadOfCreatorKillSwitch = Guid.Parse("9ba403fe-5a2e-4d07-8c99-4372e2211fa8");

	private bool? m_isEnterpriseGallery;

	private SPUser m_author;

	private bool m_bSelectorsDirty;

	private string m_entityTypeName;

	private Dictionary<string, object> m_listData;

	private static readonly Guid PowerAppsWinOverClassic = new Guid("a5c4fd3d-a432-4ec6-909f-ba38b6128edd");

	private static readonly Guid PowerAppsFormsAdditionalData = new Guid("8A2B2E38-EB99-497A-9CEB-1488157E5016");

	internal static readonly Guid s_PageRenderTypeCacheKillSwitch = new Guid("776A1075-630F-48FF-BA54-2A1EC691CFA8");

	private static readonly Guid s_CheckDocIDFieldKillSwitch = new Guid("A4593420-BDBD-4EAE-AC30-BC109F1E1A78");

	private static readonly Guid PageContextInfoInRenderListDataAsStream = new Guid("D21839A9-9E25-4218-A27A-027176EF466C");

	private static readonly Guid NewExperienceInfoInRenderListDataAsStream = new Guid("0A11F208-C67B-4E45-BCBC-E960DD224295");

	private static readonly Guid ContentTypeFetchFolderKillSwitch = new Guid("595D9D0C-0103-4C88-9913-88F54491FD95");

	private static readonly Guid KillSwitchVisioEditFakeLicense = new Guid("BDE14C63-89F3-40C1-80AA-136EF1076BE6");

	private static readonly Guid RenderContentTypeRequiredFields = new Guid("C59F63CD-9E22-44FB-89EF-0C5E57255892");

	internal static readonly Guid IncludeSPFPageContextAndAssemblyUrl = new Guid("D39E9DCA-6F26-4E7F-8688-6EBDF0E80C80");

	private static readonly Guid ReturnContentTypeIdKillSwitch = new Guid("8FEB0CE8-0273-4F6D-A31D-05D9109CD400");

	private static readonly Guid s_guidSupportWhereInOverrideViewXml = new Guid("859A6D70-134C-4A87-8D77-73B6A5D00069");

	internal static readonly Guid s_guidUseOverrideParam = new Guid("84a995c4-a4d6-4312-b36e-3d2487cc080a");

	private SPContentTypeCollection m_ctcol;

	private SPEventReceiverDefinitionCollection m_eventReceivers;

	private bool m_bFetchedEffectivePermMask;

	private SPBasePermissions m_EffectivePermMask;

	private bool m_bFetchedInfoForCurrentFolder;

	private SPBasePermissions m_EffectivePermMaskForCurrentFolder;

	private int m_CurrentFolderId;

	private string m_CurrentFolderProgId;

	private string m_groupName;

	private bool m_bBadRootFolder;

	private string m_strEditFormUrl;

	private string m_encodedListId;

	private static readonly Guid CreatePublicAppViewKillSwitchId = new Guid("EBD26660-9D03-4B34-AD9C-16BCCDC0289C");

	private static SPVolatileCache<string, byte[]> s_templateFileDcit = new SPVolatileCache<string, byte[]>();

	private static Hashtable s_templateTypeInfo;

	private static Guid s_guidAutoIndexOrderBy2 = new Guid("e0d6ab52-e1ad-4de5-9f2d-2ff0b8abe18c");

	private static Guid s_guidDNSEntryReduction = new Guid("1228C333-218C-4EAA-A4D9-A12752072829");

	private static readonly Guid s_guidRemoveStaleAutoIndexes = new Guid("52d8c3a2-6f78-4d49-a52d-7d907d696204");

	private static Guid WacDocCreatePerfKillSwitch = new Guid("39D2CFD9-30D7-46EF-B2D0-2DA10FC9FEF3");

	private static Guid CreateDocumentKillSwitch = new Guid("7D3D260C-2441-4E50-97C1-F393EB3EC597");

	private static Guid WopiCreateNewKillSwitch = new Guid("DB7B05FB-5FFA-4AC9-A018-2551D8D73A53");

	internal static readonly Guid SPListNextWebOptOut = Guid.Parse("52E14B6F-B1BB-4969-B89B-C4FAA56745EF");

	internal static readonly Guid SPListNextSiteOptOut = Guid.Parse("E3540C7D-6BEA-403C-A224-1A12EAFEE4C4");

	private static readonly Guid ClassicVsModern = new Guid("e8eaacc2-89bf-4f85-919d-059ad3f0eb0b");

	private static readonly Guid AddTagNameToAuditLog = new Guid("8402CE2B-5B21-4620-8ECB-FD3DF59A04D4");

	public SPListCollection Lists => m_Lists;

	[ClientCallable]
	public SPWeb ParentWeb
	{
		get
		{
			if (Microsoft.SharePoint.Utilities.SPUtility.StsCompareStrings(m_Lists.Web.ServerRelativeUrl, ParentWebUrl))
			{
				return m_Lists.Web;
			}
			if (m_parentWeb == null)
			{
				m_parentWeb = m_Lists.Web.Site.OpenWeb(ParentWebUrl);
			}
			return m_parentWeb;
		}
	}

	[ClientCallableConstraint(Type = ClientCallableConstraintType.ServerRelativeUrl)]
	[ClientCallable]
	public string ParentWebUrl
	{
		get
		{
			EnsurePropsFresh();
			return (string)m_arrListProps[30u, m_iRow];
		}
	}

	[ClientCallable]
	public SPResourcePath ParentWebPath => SPResourcePath.FromDecodedUrl(ParentWebUrl);

	[ClientCallableConstraint(Type = ClientCallableConstraintType.NotNull)]
	[ClientCallable]
	public SPFieldCollection Fields
	{
		get
		{
			if (m_Fields == null || m_Fields.IsDirty)
			{
				m_Fields = new SPFieldCollection(this);
			}
			return m_Fields;
		}
	}

	[ClientCallableConstraint(Type = ClientCallableConstraintType.NotNull)]
	[ClientCallable]
	public SPViewCollection Views
	{
		get
		{
			if (m_Views == null || m_Views.IsDirty)
			{
				m_Views = new SPViewCollection(this);
			}
			return m_Views;
		}
	}

	[ClientCallableConstraint(Type = ClientCallableConstraintType.NotNull)]
	[ClientCallable]
	public SPUserCustomActionCollection UserCustomActions
	{
		get
		{
			if (m_UserCustomActions == null)
			{
				SPUserCustomActionCollection userCustomActions = new SPUserCustomActionCollection(this);
				m_UserCustomActions = userCustomActions;
			}
			else
			{
				m_UserCustomActions.UnDirty(rebuildCollection: true);
			}
			return m_UserCustomActions;
		}
	}

	internal bool FullBlownView
	{
		get
		{
			return m_bFullBlownView;
		}
		set
		{
			m_bFullBlownView = value;
		}
	}

	internal SPViewCollection LightweightViews
	{
		get
		{
			if (m_Views != null && !m_Views.IsDirty)
			{
				return m_Views;
			}
			if (m_LightweightViews == null || m_LightweightViews.IsDirty)
			{
				m_LightweightViews = new SPViewCollection(this, m_bFullBlownView, needInitAllViews: false);
			}
			return m_LightweightViews;
		}
	}

	private static int MaxJsonLength
	{
		get
		{
			if (m_maxJsonLength > 0)
			{
				return m_maxJsonLength;
			}
			try
			{
				SPSecurity.RunWithElevatedPrivileges(delegate
				{
					Configuration configuration = WebConfigurationManager.OpenWebConfiguration("/");
					ULS.SendTraceTag(538469326u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Verbose, "splist: Reading maxJsonLength from web.config {0}.", configuration.FilePath);
					ScriptingJsonSerializationSection scriptingJsonSerializationSection = configuration.GetSection("system.web.extensions/scripting/webServices/jsonSerialization") as ScriptingJsonSerializationSection;
					m_maxJsonLength = scriptingJsonSerializationSection.MaxJsonLength;
					ULS.SendTraceTag(538469325u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Verbose, "splist: Reading maxJsonLength from web.config successfully, value:{0}.", m_maxJsonLength);
				});
			}
			catch (Exception ex)
			{
				m_maxJsonLength = 2097152;
				ULS.SendTraceTag(538469324u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.High, "splist: A failure occurred while reading maxJsonLength from web.config, will use the default value {0}. Error:{1}", m_maxJsonLength, ex.ToString());
			}
			return m_maxJsonLength;
		}
	}

	internal IDictionary<Guid, SpecialFolderType> SpecialFolderInfo
	{
		get
		{
			if (m_specialFolderInfo == null)
			{
				m_specialFolderInfo = new Dictionary<Guid, SpecialFolderType>();
				Guid result = Guid.Empty;
				Hashtable properties = RootFolder.Properties;
				if (properties != null)
				{
					SpecialFolderType[] array = new SpecialFolderType[5]
					{
						SpecialFolderType.CameraRoll,
						SpecialFolderType.Desktop,
						SpecialFolderType.Documents,
						SpecialFolderType.Photos,
						SpecialFolderType.ScreenShots
					};
					SpecialFolderType[] array2 = array;
					foreach (SpecialFolderType specialFolderType in array2)
					{
						SpecialFolderTypeInfo specialFolderTypeInfo = new SpecialFolderTypeInfo(specialFolderType);
						string text = properties[specialFolderTypeInfo.FolderGuidPropertyName] as string;
						if (!string.IsNullOrEmpty(text) && Guid.TryParse(text, out result))
						{
							m_specialFolderInfo[result] = specialFolderType;
						}
					}
				}
			}
			return m_specialFolderInfo;
		}
	}

	[ClientCallableConstraint(Type = ClientCallableConstraintType.NotNull)]
	[ClientCallable]
	public SPFormCollection Forms
	{
		get
		{
			if (m_Forms == null || m_Forms.IsDirty)
			{
				m_Forms = new SPFormCollection(this);
			}
			return m_Forms;
		}
	}

	internal SPFormCollection LightWeightForms
	{
		get
		{
			if (m_Forms != null && !m_Forms.IsDirty)
			{
				return m_Forms;
			}
			if (m_LightweightForms == null || m_LightweightForms.IsDirty)
			{
				m_LightweightForms = new SPFormCollection(this, bNeedInitAll: false);
			}
			return m_LightweightForms;
		}
	}

	[ClientCallableProperty(SetProperty = false, ExcludeFromDefaultRetrieve = true)]
	public SPListDataSource DataSource
	{
		get
		{
			if (!m_bDataSourceInitialized)
			{
				if (HasExternalDataSource)
				{
					m_datasrc = SPExternalList.GetListDataSource(this);
				}
				m_bDataSourceInitialized = true;
			}
			return m_datasrc;
		}
		internal set
		{
			m_datasrc = value;
			m_datasrc.ParentList = this;
			m_bDataSourceInitialized = true;
		}
	}

	[ClientCallableProperty(SetProperty = false)]
	public bool HasExternalDataSource
	{
		get
		{
			return (Flags & 0x400000000000L) != 0;
		}
		internal set
		{
			if (value)
			{
				Flags |= 70368744177664uL;
			}
			else
			{
				Flags &= 18446673704965373951uL;
			}
			m_ListAttributesDict["HasExternalDataSource"] = value;
		}
	}

	internal bool HasListScopedUserCustomActions
	{
		get
		{
			return 0 != (Flags & 0x1000000000000L);
		}
		set
		{
			if (value)
			{
				Flags |= 281474976710656uL;
			}
			else
			{
				Flags &= 18446462598732840959uL;
			}
			DirtyProps();
		}
	}

	public virtual bool UseFormsForDisplay
	{
		get
		{
			object obj = Properties["vti_UseFormsForDisplay"];
			if (obj == null)
			{
				return true;
			}
			if ((int)obj != 0)
			{
				return true;
			}
			return false;
		}
		set
		{
			Properties["vti_UseFormsForDisplay"] = (value ? 1 : 0);
		}
	}

	public SPListItemCollection Items
	{
		[ClientCallableExceptionConstraint(FixedId = "c", ErrorType = typeof(SPQueryThrottledException), Condition = "There is a throttle failure.", ErrorCode = -2147024860)]
		get
		{
			SPFeatureUseProvider.LogFeatureUse("Content Management.Content.Lists.Items.Get");
			LogByTemplate(ListUsageKind.ItemsGet);
			SPQuery sPQuery = new SPQuery();
			sPQuery.ViewAttributes = "Scope=\"Recursive\"";
			return GetItems(sPQuery);
		}
	}

	[ClientCallable(ClientLibraryTargets = ClientLibraryTargets.RESTful)]
	internal SPWebhookSubscriptionCollection Subscriptions => new SPWebhookSubscriptionCollection(this);

	[ClientCallableProperty(Name = "Items", ClientLibraryTargets = ClientLibraryTargets.RESTful)]
	internal SPListItemEntityCollection ItemEntitySet
	{
		get
		{
			Guid id = new Guid("089FAD9A-B9A7-4764-9355-5187ABF99BAE");
			if (!SPKillSwitch.IsActivated(id, "3/24/2016", "Allow item creation in folder via RootFolder query param"))
			{
				string rootFolder = string.Empty;
				if (HttpContext.Current != null)
				{
					rootFolder = SPRequestParameterUtility.GetValue<string>(HttpContext.Current.Request, "RootFolder");
				}
				return new SPListItemEntityCollection(this, rootFolder);
			}
			return new SPListItemEntityCollection(this);
		}
	}

	public SPListItemCollection Folders
	{
		get
		{
			SPListItemCollection result = null;
			if (!HasExternalDataSource)
			{
				SPQuery sPQuery = new SPQuery();
				sPQuery.ViewAttributes = "Scope=\"RecursiveAll\"";
				sPQuery.Query = "<Where><Eq><FieldRef Name=\"FSObjType\" /><Value Type=\"Integer\">1</Value></Eq></Where>";
				result = GetItems(sPQuery);
			}
			return result;
		}
	}

	[Obsolete("Use the RoleAssignments property instead")]
	public SPPermissionCollection Permissions
	{
		get
		{
			if (m_Permissions == null)
			{
				m_Permissions = new SPPermissionCollection(ParentWeb, this);
			}
			return m_Permissions;
		}
	}

	[ClientCallableConstraint(Type = ClientCallableConstraintType.NotNull)]
	[ClientCallable]
	public SPWorkflowAssociationCollection WorkflowAssociations
	{
		get
		{
			if (m_associatedWorkflowTemplates == null)
			{
				m_associatedWorkflowTemplates = new SPListWorkflowAssociationCollection(this);
			}
			return m_associatedWorkflowTemplates;
		}
	}

	[ClientCallable]
	public DateTime Created
	{
		get
		{
			EnsurePropsFresh();
			return DateTime.SpecifyKind((DateTime)m_arrListProps[11u, m_iRow], DateTimeKind.Utc);
		}
	}

	[ClientCallable]
	public DateTime LastItemModifiedDate
	{
		get
		{
			EnsurePropsFresh();
			return DateTime.SpecifyKind((DateTime)m_arrListProps[12u, m_iRow], DateTimeKind.Utc);
		}
		internal set
		{
			if (value.Year >= 1970 && value.Year <= 6000)
			{
				m_arrListProps[12u, m_iRow] = value;
				string value2 = value.ToString("yyyyMMdd HH:mm:ss", CultureInfo.InvariantCulture);
				m_ListAttributesDict["LastItemModifiedDate"] = value2;
			}
			else
			{
				ULS.SendTraceTag(2102617u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.High, "Invalid Date: {0}. The year must be between 1970 and 6000.", value);
			}
		}
	}

	[ClientCallable]
	public DateTime LastItemUserModifiedDate
	{
		get
		{
			EnsurePropsFresh();
			return DateTime.SpecifyKind((DateTime)m_arrListProps[50u, m_iRow], DateTimeKind.Utc);
		}
		internal set
		{
			if (value.Year >= 1970 && value.Year <= 6000)
			{
				m_arrListProps[50u, m_iRow] = value;
				string value2 = value.ToString("yyyyMMdd HH:mm:ss", CultureInfo.InvariantCulture);
				m_ListAttributesDict["LastItemUserModifiedDate"] = value2;
			}
			else
			{
				ULS.SendTraceTag(19969479u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.High, "Invalid Date: {0}. The year must be between 1970 and 6000.", value);
			}
		}
	}

	[ClientCallable]
	public DateTime LastItemDeletedDate
	{
		get
		{
			EnsurePropsFresh();
			return DateTime.SpecifyKind((DateTime)m_arrListProps[13u, m_iRow], DateTimeKind.Utc);
		}
	}

	internal int ListSchemaVersion
	{
		get
		{
			EnsurePropsFresh();
			return (int)m_arrListProps[51u, m_iRow];
		}
	}

	internal bool? HasRelatedLists
	{
		get
		{
			EnsurePropsFresh();
			return (bool?)m_arrListProps[39u, m_iRow];
		}
	}

	internal bool? HasRelatedCascadeLists
	{
		get
		{
			bool? hasRelatedLists = HasRelatedLists;
			if (hasRelatedLists == true && hasRelatedLists.HasValue && BaseTemplate != SPListTemplateType.Posts)
			{
				SPRelatedFieldCollection relatedFields = GetRelatedFields(SPRelationshipDeleteBehavior.Cascade);
				return relatedFields.Count > 0;
			}
			return null;
		}
	}

	internal string InternalName
	{
		get
		{
			if (m_InternalName == null)
			{
				m_InternalName = ID.ToString("B").ToUpper(CultureInfo.InvariantCulture);
			}
			return m_InternalName;
		}
	}

	[ClientCallable(Name = "Id")]
	[ClientCallableConstraint(Type = ClientCallableConstraintType.NotEmpty)]
	public Guid ID => (Guid)m_arrListProps[3u, m_iRow];

	internal string CanonicalId => SPObjectFactory.GetListCanonicalId(this);

	internal PageImpressionManager PageImpressionManager { private get; set; }

	[ClientCallableConstraint(Type = ClientCallableConstraintType.NotNull)]
	[ClientCallable]
	public string Description
	{
		get
		{
			if (CultureInfo.CurrentUICulture.LCID == Lists.Web.UICulture.LCID)
			{
				object obj = m_ListAttributesDict["Description"];
				if (obj != null)
				{
					return (string)obj;
				}
				EnsurePropsFresh();
				return (string)m_arrListProps[5u, m_iRow];
			}
			return DescriptionResource.Value;
		}
		set
		{
			if (!Microsoft.SharePoint.Utilities.SPUtility.StsCompareStrings(Description, value))
			{
				DescriptionResource.Value = value;
			}
			if (CultureInfo.CurrentUICulture.LCID == Lists.Web.UICulture.LCID)
			{
				m_arrListProps[5u, m_iRow] = value;
				m_ListAttributesDict["Description"] = value;
			}
		}
	}

	internal string DescriptionNoResource
	{
		get
		{
			object obj = m_ListAttributesDict["Description"];
			if (obj != null)
			{
				return (string)obj;
			}
			EnsurePropsFresh();
			return (string)m_arrListProps[5u, m_iRow];
		}
	}

	[ClientCallableConstraint(Type = ClientCallableConstraintType.NotNull)]
	[ClientCallable]
	public SPFolder RootFolder
	{
		get
		{
			if (m_rootFolder == null)
			{
				m_rootFolder = new SPFolder(ParentWeb, RootFolderPath, bServerRel: true, RootFolderUniqueId);
			}
			return m_rootFolder;
		}
	}

	[ClientCallableProperty(SetProperty = false, ExcludeFromDefaultRetrieve = true)]
	public bool IsSiteAssetsLibrary
	{
		get
		{
			if (!m_isAttachmentLibrary.HasValue)
			{
				int? num = Properties["IsAttachmentLibrary"] as int?;
				if (num.HasValue)
				{
					m_isAttachmentLibrary = num > 0;
				}
				else
				{
					m_isAttachmentLibrary = false;
				}
			}
			return m_isAttachmentLibrary.Value;
		}
		set
		{
			m_isAttachmentLibrary = value;
			Properties["IsAttachmentLibrary"] = (value ? 1 : 0);
		}
	}

	[ClientCallableProperty(ExcludeFromDefaultRetrieve = true, IsBeta = true)]
	[SuppressPoundPercentUnsafeRef(new string[] { "decd4a3a-b1c8-4e9f-951a-fb21dbc1cd94" })]
	internal bool IsSystemList
	{
		get
		{
			if (!m_isSystemList.HasValue)
			{
				m_isSystemList = false;
				try
				{
					bool flag = false;
					flag = (SPKillSwitch.IsActivated(UseAuthorInsteadOfCreatorKillSwitch, "20180502", "UseAuthorInsteadOfCreatorKillSwitch") ? (Creator != null && SPSecurity.IsSystemAccountName(Creator.LoginName)) : (AuthorLookupId == 1073741823));
					if (Hidden || (Flags & 0x10) != 0 || IsSiteAssetsLibrary || (flag && ((BaseType == SPBaseType.GenericList && BaseTemplate == SPListTemplateType.GenericList) || (BaseTemplate >= SPListTemplateType.DataSources && BaseTemplate != SPListTemplateType.MySiteDocumentLibrary))))
					{
						m_isSystemList = true;
					}
					else if (BaseType == SPBaseType.DocumentLibrary && BaseTemplate == SPListTemplateType.DocumentLibrary)
					{
						if (SPGlobal.IsSPO)
						{
							string name = RootFolder.Name;
							if (!string.IsNullOrEmpty(name) && (name.Equals("Style Library", StringComparison.OrdinalIgnoreCase) || name.Equals("FormServerTemplates", StringComparison.OrdinalIgnoreCase)))
							{
								m_isSystemList = true;
							}
						}
						else
						{
							string serverRelativeUrl = RootFolder.ServerRelativeUrl;
							if (!string.IsNullOrEmpty(serverRelativeUrl) && (serverRelativeUrl.EndsWith("FormServerTemplates") || serverRelativeUrl.EndsWith("Style Library")))
							{
								m_isSystemList = true;
							}
						}
					}
				}
				catch (SPException ex)
				{
					ULS.SendTraceTag(19162651u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.High, "Error checking IsSystemList for list '{0}' type  {1}.  Exception: {2}", Title, BaseType, ex);
				}
			}
			return m_isSystemList.Value;
		}
	}

	internal bool IsCatalogLibrary
	{
		get
		{
			if (!SPKillSwitch.IsActivated(s_guidStopSetIsCatalogLibrary, "01/31/2018", "Stop set IsCatalogLibrary"))
			{
				object obj = m_ListAttributesDict["Catalog"];
				if (obj != null)
				{
					return (bool)obj;
				}
			}
			return (Flags & 0x10) != 0;
		}
		set
		{
			if (!SPKillSwitch.IsActivated(s_guidStopSetIsCatalogLibrary, "01/31/2018", "Stop set IsCatalogLibrary"))
			{
				if (value)
				{
					Flags |= 16uL;
				}
				else
				{
					Flags &= 18446744073709551599uL;
				}
				m_ListAttributesDict["Catalog"] = value;
			}
		}
	}

	[ClientCallableProperty(ExcludeFromDefaultRetrieve = true, IsBeta = true)]
	internal bool IsEnterpriseGalleryLibrary
	{
		get
		{
			if (!m_isEnterpriseGallery.HasValue)
			{
				int? num = Properties["IsEnterpriseGallery"] as int?;
				if (num.HasValue)
				{
					m_isEnterpriseGallery = num > 0;
				}
				else
				{
					m_isEnterpriseGallery = false;
				}
			}
			return m_isEnterpriseGallery.Value;
		}
		set
		{
			m_isEnterpriseGallery = value;
			Properties["IsEnterpriseGallery"] = (value ? 1 : 0);
		}
	}

	[ClientCallableConstraint(Type = ClientCallableConstraintType.MaxLength, Value = 255)]
	[ClientCallableConstraint(Type = ClientCallableConstraintType.NotNull)]
	[ClientCallable]
	public string Title
	{
		get
		{
			if (CultureInfo.CurrentUICulture.LCID == Lists.Web.UICulture.LCID)
			{
				object obj = m_ListAttributesDict["NewListTitle"];
				if (obj != null)
				{
					return (string)obj;
				}
				EnsurePropsFresh();
				return (string)m_arrListProps[4u, m_iRow];
			}
			return TitleResource.Value;
		}
		set
		{
			if (!Microsoft.SharePoint.Utilities.SPUtility.StsCompareStrings(Title, value))
			{
				TitleResource.Value = value;
			}
			if (CultureInfo.CurrentUICulture.LCID == Lists.Web.UICulture.LCID)
			{
				m_arrListProps[4u, m_iRow] = value;
				m_ListAttributesDict["NewListTitle"] = value;
			}
			HasUpdatedTitle = true;
		}
	}

	internal string TitleNoResource
	{
		get
		{
			object obj = m_ListAttributesDict["NewListTitle"];
			if (obj != null)
			{
				return (string)obj;
			}
			EnsurePropsFresh();
			return (string)m_arrListProps[4u, m_iRow];
		}
	}

	internal string PeekTitle
	{
		get
		{
			string result = null;
			if (m_arrListProps != null)
			{
				result = m_arrListProps[4u, m_iRow]?.ToString();
			}
			return result;
		}
	}

	[SuppressPoundPercentUnsafeRef(new string[] { "22b2eb0f-e7c2-4cdd-883e-009263f179e6", "db2a2444-c301-4d70-a6df-38e7ac709538" })]
	internal string TitleOrFolderName
	{
		get
		{
			string rootFolderUrl = SPContext.Current.RootFolderUrl;
			if (rootFolderUrl == RootFolderUrl)
			{
				return Title;
			}
			string text = rootFolderUrl;
			int num = rootFolderUrl.IndexOf('?');
			if (num > 0)
			{
				text = text.Substring(0, num);
			}
			int num2 = text.LastIndexOf('/');
			if (num2 > 0)
			{
				text = text.Substring(num2 + 1);
			}
			return HttpUtility.UrlDecode(text);
		}
	}

	[ClientCallableConstraint(Type = ClientCallableConstraintType.Custom, FixedId = "a", Value = "It MUST be a case insensitive 'none' or 'rtl' or 'ltr'.")]
	[ClientCallable]
	public string Direction
	{
		get
		{
			string result = "none";
			object obj = m_ListAttributesDict["Direction"];
			int num;
			if (obj != null)
			{
				num = (int)obj;
			}
			else
			{
				EnsurePropsFresh();
				num = (int)m_arrListProps[15u, m_iRow];
			}
			switch (num)
			{
			case 0:
				result = "none";
				break;
			case 1:
				result = "ltr";
				break;
			case 2:
				result = "rtl";
				break;
			}
			return result;
		}
		set
		{
			if (value == null)
			{
				throw new ArgumentNullException("value");
			}
			int num = 0;
			switch (value.ToLower())
			{
			case "none":
				num = 0;
				break;
			case "ltr":
				num = 1;
				break;
			case "rtl":
				num = 2;
				break;
			}
			m_arrListProps[15u, m_iRow] = num;
			m_ListAttributesDict["Direction"] = num;
		}
	}

	public string PropertiesXml
	{
		get
		{
			using SPChunkedStringBuffer sPChunkedStringBuffer = new SPChunkedStringBuffer();
			using (SPXmlTextWriter sPXmlTextWriter = new SPXmlTextWriter(sPChunkedStringBuffer))
			{
				GetPropertiesXml(sPXmlTextWriter, bLocalizeUsingWebUICulture: true);
				sPXmlTextWriter.Flush();
			}
			return sPChunkedStringBuffer.ToString();
		}
	}

	[ClientCallableConstraint(FixedId = "validstr", Type = ClientCallableConstraintType.Custom, Value = "It MUST be an XML document with root element's name \"List\" that conforms to ListDefinition type as defined in [MS-WSSCAML] section 2.3.2.6.")]
	[ClientCallableConstraint(Type = ClientCallableConstraintType.NotEmpty)]
	[ClientCallableConstraint(Type = ClientCallableConstraintType.NotNull)]
	[ClientCallableProperty(ExcludeFromDefaultRetrieve = true)]
	public string SchemaXml
	{
		get
		{
			using SPChunkedStringBuffer sPChunkedStringBuffer = new SPChunkedStringBuffer();
			using (SPXmlTextWriter sPXmlTextWriter = new SPXmlTextWriter(sPChunkedStringBuffer))
			{
				GetSchemaXml(sPXmlTextWriter, bLocalizeUsingWebUICulture: true);
				sPXmlTextWriter.Flush();
			}
			return sPChunkedStringBuffer.ToString();
		}
	}

	public string SchemaXmlInCurrentUICulture
	{
		get
		{
			using SPChunkedStringBuffer sPChunkedStringBuffer = new SPChunkedStringBuffer();
			using (SPXmlTextWriter sPXmlTextWriter = new SPXmlTextWriter(sPChunkedStringBuffer))
			{
				GetSchemaXml(sPXmlTextWriter, bLocalizeUsingWebUICulture: false);
				sPXmlTextWriter.Flush();
			}
			return sPChunkedStringBuffer.ToString();
		}
	}

	[ClientCallableConstraint(FixedId = "a", Type = ClientCallableConstraintType.Custom, Value = "It MUST be one of the following values: GenericList, DocumentLibrary, DiscussionBoard, Survey, or Issue as specified in Microsoft.SharePoint.Client.BaseType (section x.x.x.x).")]
	[ClientCallable]
	public SPBaseType BaseType => (SPBaseType)m_arrListProps[8u, m_iRow];

	public int Version
	{
		get
		{
			EnsurePropsFresh();
			return (int)m_arrListProps[14u, m_iRow];
		}
	}

	[ClientCallableConstraint(Type = ClientCallableConstraintType.Custom, FixedId = "a", Value = "It MUST be a server-relative URL or an absolute URL.")]
	[ClientCallableConstraint(Type = ClientCallableConstraintType.MaxLength, Value = 255)]
	[ClientCallableConstraint(Type = ClientCallableConstraintType.NotNull)]
	[ClientCallable]
	[PoundPercentUnsafe(Message = "Use ImagePath instead", ID = "6ebf8b9a-cd78-4cce-84ca-6bb1b79d6efe")]
	public string ImageUrl
	{
		get
		{
			EnsurePropsFresh();
			return (string)m_arrListProps[6u, m_iRow];
		}
		set
		{
			Uri result = null;
			if (string.IsNullOrWhiteSpace(value) || value.Length > 255 || !Uri.TryCreate(value, UriKind.RelativeOrAbsolute, out result))
			{
				throw new NotSupportedException();
			}
			m_arrListProps[6u, m_iRow] = value;
			m_ListAttributesDict["Image"] = value;
		}
	}

	[ClientCallableConstraint(Type = ClientCallableConstraintType.MaxLength, Value = 255)]
	[ClientCallableConstraint(Type = ClientCallableConstraintType.NotNull)]
	[ClientCallable]
	public SPResourcePath ImagePath
	{
		get
		{
			return SPResourcePath.FromDecodedUrl(ImageUrl);
		}
		set
		{
			ImageUrl = value.DecodedUrl;
		}
	}

	[ClientCallableConstraint(Type = ClientCallableConstraintType.Custom, FixedId = "a", Value = "It MUST be a greater than or equal to zero.")]
	[ClientCallable]
	public int ItemCount
	{
		get
		{
			EnsurePropsFresh();
			return (int)m_arrListProps[20u, m_iRow];
		}
	}

	[ClientCallable]
	public int MajorVersionLimit
	{
		get
		{
			if (!EnableVersioning)
			{
				return 0;
			}
			object obj = m_ListAttributesDict["MajorVersionLimit"];
			if (obj != null)
			{
				return (int)obj;
			}
			EnsurePropsFresh();
			return (int)m_arrListProps[34u, m_iRow];
		}
		set
		{
			if (!EnableVersioning || value < 0 || value > 50000)
			{
				throw new NotSupportedException();
			}
			m_arrListProps[34u, m_iRow] = value;
			m_ListAttributesDict["MajorVersionLimit"] = value;
		}
	}

	[ClientCallable]
	public int MajorWithMinorVersionsLimit
	{
		get
		{
			if (!EnableMinorVersions && !EnableModeration)
			{
				return 0;
			}
			object obj = m_ListAttributesDict["MajorWithMinorVersionsLimit"];
			if (obj != null)
			{
				return (int)obj;
			}
			EnsurePropsFresh();
			return (int)m_arrListProps[35u, m_iRow];
		}
		set
		{
			if ((!EnableMinorVersions && !EnableModeration) || value < 0 || value > 50000)
			{
				throw new NotSupportedException();
			}
			m_arrListProps[35u, m_iRow] = value;
			m_ListAttributesDict["MajorWithMinorVersionsLimit"] = value;
		}
	}

	internal SPUser Creator
	{
		get
		{
			if (m_author == null)
			{
				ParentWeb.SiteUsers.Undirty();
				m_author = Author;
			}
			return m_author;
		}
	}

	public SPUser Author
	{
		get
		{
			EnsurePropsFresh();
			int id = (int)m_arrListProps[25u, m_iRow];
			return ParentWeb.SiteUsers.GetByID(id);
		}
	}

	internal int AuthorLookupId
	{
		get
		{
			EnsurePropsFresh();
			return (int)m_arrListProps[25u, m_iRow];
		}
	}

	[Obsolete("Use V3 style events")]
	public string EventSinkAssembly
	{
		get
		{
			object obj = m_ListAttributesDict["EventSinkAssembly"];
			if (obj != null)
			{
				return (string)obj;
			}
			EnsurePropsFresh();
			return (string)m_arrListProps[26u, m_iRow];
		}
		set
		{
			if (SPBaseType.DocumentLibrary != BaseType)
			{
				throw new NotSupportedException();
			}
			CheckPermissions(SPBasePermissions.ManagePermissions);
			if (value == null)
			{
				value = string.Empty;
			}
			m_arrListProps[26u, m_iRow] = value;
			m_ListAttributesDict["EventSinkAssembly"] = value;
		}
	}

	[Obsolete("Use V3 style events")]
	public string EventSinkClass
	{
		get
		{
			object obj = m_ListAttributesDict["EventSinkClass"];
			if (obj != null)
			{
				return (string)obj;
			}
			EnsurePropsFresh();
			return (string)m_arrListProps[27u, m_iRow];
		}
		set
		{
			if (SPBaseType.DocumentLibrary != BaseType)
			{
				throw new NotSupportedException();
			}
			CheckPermissions(SPBasePermissions.ManagePermissions);
			if (value == null)
			{
				value = string.Empty;
			}
			m_arrListProps[27u, m_iRow] = value;
			m_ListAttributesDict["EventSinkClass"] = value;
		}
	}

	[Obsolete("Use V3 style events")]
	public string EventSinkData
	{
		get
		{
			object obj = m_ListAttributesDict["EventSinkData"];
			if (obj != null)
			{
				return (string)obj;
			}
			EnsurePropsFresh();
			return (string)m_arrListProps[28u, m_iRow];
		}
		set
		{
			if (SPBaseType.DocumentLibrary != BaseType)
			{
				throw new NotSupportedException();
			}
			CheckPermissions(SPBasePermissions.ManagePermissions);
			if (value == null)
			{
				value = string.Empty;
			}
			m_arrListProps[28u, m_iRow] = value;
			m_ListAttributesDict["EventSinkData"] = value;
		}
	}

	public SPBasePermissions AnonymousPermMask64
	{
		get
		{
			EnsurePropsFresh();
			return (SPBasePermissions)(long)m_arrListProps[21u, m_iRow];
		}
		set
		{
			if (!HasUniqueRoleAssignments)
			{
				throw new SPException(SPResource.GetString("InheritedWeb"));
			}
			if (value != AnonymousPermMask64)
			{
				if ((value & SPBasePermissions.AnonymousSearchAccessList) != 0 && !ParentWeb.DoesUserHavePermissions(SPBasePermissions.ManagePermissions))
				{
					SPGlobal.HandleUnauthorizedAccessException(new UnauthorizedAccessException(SPResource.GetString("AnonAccessManagePermissionsRequired")));
				}
				SPSecurity.SetListInHttpContext(HttpContext.Current, InternalName);
				SPWeb parentWeb = ParentWeb;
				parentWeb.Request.SetAnonymousAccessMask(parentWeb.Url, InternalName, (ulong)value);
				m_arrListProps[21u, m_iRow] = value;
			}
		}
	}

	[Obsolete("Use the AnonymousPermMask64 property instead")]
	public SPRights AnonymousPermMask
	{
		get
		{
			return (SPRights)AnonymousPermMask64;
		}
		set
		{
			AnonymousPermMask64 = (SPBasePermissions)value;
		}
	}

	[ClientCallable(Name = "BaseTemplate")]
	[ClientCallableConstraint(Type = ClientCallableConstraintType.MaxValue, Value = int.MaxValue)]
	[ClientCallableConstraint(Type = ClientCallableConstraintType.MinValue, Value = 0)]
	internal int BaseTemplate_Client => (int)BaseTemplate;

	public SPListTemplateType BaseTemplate
	{
		get
		{
			EnsurePropsFresh();
			return (SPListTemplateType)m_arrListProps[10u, m_iRow];
		}
	}

	[Obsolete("Use the DefaultContentApprovalWorkflowId property instead")]
	public Guid DefaultApprovalWorkflowId
	{
		get
		{
			return DefaultContentApprovalWorkflowId;
		}
		set
		{
			DefaultContentApprovalWorkflowId = value;
		}
	}

	[ClientCallable]
	public Guid DefaultContentApprovalWorkflowId
	{
		get
		{
			Guid guid = Guid.Empty;
			if (EnableMinorVersions && EnableModeration)
			{
				EnsurePropsFresh();
				object obj = m_arrListProps[36u, m_iRow];
				if (obj != null)
				{
					Type type = obj.GetType();
					if (type == typeof(Guid))
					{
						guid = (Guid)obj;
					}
					else if (type == typeof(byte[]))
					{
						guid = new Guid((byte[])obj);
					}
					else if (type == typeof(string))
					{
						guid = new Guid((string)obj);
					}
					SPWorkflowAssociation sPWorkflowAssociation = WorkflowAssociations[guid];
					if (sPWorkflowAssociation == null || sPWorkflowAssociation.Id == Guid.Empty)
					{
						guid = Guid.Empty;
					}
				}
			}
			return guid;
		}
		set
		{
			if (!(DefaultContentApprovalWorkflowId == value))
			{
				if (!EnableMinorVersions || !EnableModeration)
				{
					throw new SPException(SPResource.GetString("AddListWorkflowListSetting"));
				}
				SPWorkflowAssociation sPWorkflowAssociation = WorkflowAssociations[value];
				if (value != Guid.Empty && (sPWorkflowAssociation == null || sPWorkflowAssociation.Id != value))
				{
					throw new SPException(SPResource.GetString("AddListWorkflowNotExisting"));
				}
				m_arrListProps[36u, m_iRow] = value;
				m_ListAttributesDict["DefaultWorkflowId"] = value;
			}
		}
	}

	[ClientCallable]
	public Guid TemplateFeatureId
	{
		get
		{
			Guid result = Guid.Empty;
			uint num = 9u;
			EnsurePropsFresh();
			object obj = m_arrListProps[num, m_iRow];
			if (obj != null)
			{
				Type type = obj.GetType();
				if (type == typeof(Guid))
				{
					result = (Guid)obj;
				}
				else if (type == typeof(byte[]))
				{
					result = new Guid((byte[])obj);
				}
				else if (type == typeof(string))
				{
					string text = (string)obj;
					if (!string.IsNullOrEmpty(text))
					{
						result = new Guid(text);
					}
				}
			}
			return result;
		}
	}

	[ClientCallableConstraint(Type = ClientCallableConstraintType.NotEmpty)]
	[ClientCallableConstraint(Type = ClientCallableConstraintType.NotNull)]
	[ClientCallableConstraint(Type = ClientCallableConstraintType.ServerRelativeUrl)]
	[ClientCallableProperty(ExcludeFromDefaultRetrieve = true)]
	[PoundPercentUnsafe(Message = "Use DefaultViewPath instead", ID = "db4f906d-926d-4e8c-b00d-a1f89ed68db5", AlternateNotImplemented = false)]
	public string DefaultViewUrl
	{
		get
		{
			EnsurePropsFresh();
			string text = (string)m_arrListProps[1u, m_iRow];
			if (text != null)
			{
				return text;
			}
			if (DefaultView != null)
			{
				return DefaultView.ServerRelativeUrl;
			}
			return RootFolderUrl;
		}
	}

	[ClientCallableConstraint(Type = ClientCallableConstraintType.NotEmpty)]
	[ClientCallableConstraint(Type = ClientCallableConstraintType.NotNull)]
	[ClientCallableProperty(ExcludeFromDefaultRetrieve = true)]
	[SuppressPoundPercentUnsafeRef(new string[] { "db4f906d-926d-4e8c-b00d-a1f89ed68db5" })]
	public SPResourcePath DefaultViewPath => SPResourcePath.FromDecodedUrl(DefaultViewUrl);

	[ClientCallableConstraint(Type = ClientCallableConstraintType.Custom, FixedId = "a", Value = "Client MUST set a server-relative URL and the server MUST return a site-relative URL.")]
	[ClientCallableConstraint(Type = ClientCallableConstraintType.NotEmpty)]
	[ClientCallableConstraint(Type = ClientCallableConstraintType.NotNull)]
	[ClientCallableProperty(ExcludeFromDefaultRetrieve = true)]
	[PoundPercentUnsafe(ID = "53f8d2d4-6489-43b3-bfec-c4aa2e57199c", Message = "Use DefaultEditFormPath instead.")]
	public string DefaultEditFormUrl
	{
		get
		{
			return GetServerRelativeDefaultFormUrl(PAGETYPE.PAGE_EDITFORM, useMobileForm: false);
		}
		set
		{
			SetServerRelativeDefaultFormUrl(PAGETYPE.PAGE_EDITFORM, SPResourcePath.FromLegacyUrl(value));
		}
	}

	public SPResourcePath DefaultEditFormPath
	{
		get
		{
			return SPResourcePath.FromDecodedUrl(GetServerRelativeDefaultFormUrl(PAGETYPE.PAGE_EDITFORM, useMobileForm: false));
		}
		set
		{
			SetServerRelativeDefaultFormUrl(PAGETYPE.PAGE_EDITFORM, value);
		}
	}

	[ClientCallableConstraint(Type = ClientCallableConstraintType.Custom, FixedId = "a", Value = "Client MUST set a server-relative URL and the server MUST return a site-relative URL.")]
	[ClientCallableConstraint(Type = ClientCallableConstraintType.NotEmpty)]
	[ClientCallableConstraint(Type = ClientCallableConstraintType.NotNull)]
	[ClientCallableProperty(ExcludeFromDefaultRetrieve = true)]
	[PoundPercentUnsafe(ID = "7ab64396-22b0-4cb1-84d4-abd8ae28581d", Message = "Use DefaultNewFormPath instead.")]
	public string DefaultNewFormUrl
	{
		get
		{
			return GetServerRelativeDefaultFormUrl(PAGETYPE.PAGE_NEWFORM, useMobileForm: false);
		}
		set
		{
			SetServerRelativeDefaultFormUrl(PAGETYPE.PAGE_NEWFORM, SPResourcePath.FromLegacyUrl(value));
		}
	}

	public SPResourcePath DefaultNewFormPath
	{
		get
		{
			return SPResourcePath.FromDecodedUrl(GetServerRelativeDefaultFormUrl(PAGETYPE.PAGE_NEWFORM, useMobileForm: false));
		}
		set
		{
			SetServerRelativeDefaultFormUrl(PAGETYPE.PAGE_NEWFORM, value);
		}
	}

	[ClientCallableConstraint(Type = ClientCallableConstraintType.Custom, FixedId = "a", Value = "Client MUST set a server-relative URL and the server MUST return a site-relative URL.")]
	[ClientCallableConstraint(Type = ClientCallableConstraintType.NotEmpty)]
	[ClientCallableConstraint(Type = ClientCallableConstraintType.NotNull)]
	[ClientCallableProperty(ExcludeFromDefaultRetrieve = true)]
	[PoundPercentUnsafe(ID = "5e2f50ed-5be7-4ba3-924c-0698add70561", Message = "Use DefaultDisplayFormPath instead.")]
	public string DefaultDisplayFormUrl
	{
		get
		{
			return GetServerRelativeDefaultFormUrl(PAGETYPE.PAGE_DISPLAYFORM, useMobileForm: false);
		}
		set
		{
			SetServerRelativeDefaultFormUrl(PAGETYPE.PAGE_DISPLAYFORM, SPResourcePath.FromLegacyUrl(value));
		}
	}

	public SPResourcePath DefaultDisplayFormPath
	{
		get
		{
			return SPResourcePath.FromDecodedUrl(GetServerRelativeDefaultFormUrl(PAGETYPE.PAGE_DISPLAYFORM, useMobileForm: false));
		}
		set
		{
			SetServerRelativeDefaultFormUrl(PAGETYPE.PAGE_DISPLAYFORM, value);
		}
	}

	[PoundPercentUnsafe(ID = "2e141746-54c8-41e1-a8a6-c2095f9d1e67", AlternateNotImplemented = true)]
	public string MobileDefaultEditFormUrl => GetServerRelativeDefaultFormUrl(PAGETYPE.PAGE_EDITFORM, useMobileForm: true);

	[PoundPercentUnsafe(ID = "d3cc1874-ba3c-4c44-9894-4fb3591900de", AlternateNotImplemented = true)]
	public string MobileDefaultNewFormUrl => GetServerRelativeDefaultFormUrl(PAGETYPE.PAGE_NEWFORM, useMobileForm: true);

	[PoundPercentUnsafe(ID = "0c86a65e-b9ce-4b1b-91e5-04aba2ee2594", AlternateNotImplemented = true)]
	public string MobileDefaultDisplayFormUrl => GetServerRelativeDefaultFormUrl(PAGETYPE.PAGE_DISPLAYFORM, useMobileForm: true);

	[PoundPercentUnsafe(ID = "a7655720-9923-468a-bb70-bacf95557411", AlternateNotImplemented = true)]
	public string MobileDefaultViewUrl
	{
		get
		{
			EnsurePropsFresh();
			string text = (string)m_arrListProps[2u, m_iRow];
			if (text != null)
			{
				return text;
			}
			return "";
		}
	}

	internal bool SilentlyIgnoreUnavailableEmailAliases
	{
		get
		{
			return m_SilentlyIgnoreUnavailableEmailAliases;
		}
		set
		{
			m_SilentlyIgnoreUnavailableEmailAliases = value;
		}
	}

	public string EmailAlias
	{
		get
		{
			object obj = m_ListAttributesDict["EmailAlias"];
			string text;
			if (obj != null)
			{
				text = (string)obj;
			}
			else
			{
				EnsurePropsFresh();
				text = (string)m_arrListProps[29u, m_iRow];
			}
			if (text != null && text.Length == 0)
			{
				return null;
			}
			return text;
		}
		set
		{
			if (SPMeeting.IsMeetingWorkspaceWeb(ParentWeb))
			{
				throw new SPException(SPResource.GetString("EmailAliasNotAllowed"));
			}
			CheckPermissions(SPBasePermissions.ManageLists);
			if (value == null)
			{
				value = string.Empty;
			}
			if (!string.IsNullOrEmpty(value))
			{
				SPEmailMap.ValidateAlias(value);
			}
			if (!m_EmailAliasUpdated)
			{
				m_EmailAliasUpdated = true;
				m_OldEmailAlias = EmailAlias;
			}
			m_arrListProps[29u, m_iRow] = value;
			m_ListAttributesDict["EmailAlias"] = value;
		}
	}

	public bool CanReceiveEmail
	{
		get
		{
			if (SPEmailHandler.HasHandler(BaseTemplate) || HasExternalEmailHandler)
			{
				return !SPMeeting.IsMeetingWorkspaceWeb(ParentWeb);
			}
			return false;
		}
	}

	[ClientCallable]
	public SPUserResource TitleResource
	{
		get
		{
			if (m_TitleResource == null)
			{
				EnsurePropsFresh();
				string value = (string)m_arrListProps[4u, m_iRow];
				string text = m_arrListProps[43u, m_iRow] as string;
				if (text == null)
				{
					EnsureListsPlusPropertiesFresh();
					text = (string)m_arrListProps[43u, m_iRow];
				}
				bool isDataFetched = false;
				if (CultureInfo.CurrentUICulture.LCID != Lists.Web.UICulture.LCID && (string.IsNullOrEmpty(text) || !text.StartsWith("$Resources", StringComparison.Ordinal)))
				{
					m_TitleResource = UserResources["_ListTitle"];
					isDataFetched = true;
				}
				if (m_TitleResource == null)
				{
					m_TitleResource = new SPUserResource("_ListTitle", value, SPResourceType.SingleLine, this, text, Lists.Web.UICulture, isDataFetched);
				}
				m_TitleResource.Class = SPResourceCategory.ListTitle;
			}
			return m_TitleResource;
		}
	}

	[ClientCallable]
	public SPUserResource DescriptionResource
	{
		get
		{
			if (m_DescriptionResource == null)
			{
				EnsurePropsFresh();
				string value = (string)m_arrListProps[5u, m_iRow];
				string text = m_arrListProps[44u, m_iRow] as string;
				if (text == null)
				{
					EnsureListsPlusPropertiesFresh();
					text = (string)m_arrListProps[44u, m_iRow];
				}
				bool isDataFetched = false;
				if (CultureInfo.CurrentUICulture.LCID != Lists.Web.UICulture.LCID && (string.IsNullOrEmpty(text) || !text.StartsWith("$Resources", StringComparison.Ordinal)))
				{
					m_DescriptionResource = UserResources["_ListDescription"];
					isDataFetched = true;
				}
				if (m_DescriptionResource == null)
				{
					m_DescriptionResource = new SPUserResource("_ListDescription", value, SPResourceType.MultiLine, this, text, Lists.Web.UICulture, isDataFetched);
				}
				m_DescriptionResource.Class = SPResourceCategory.ListDescription;
			}
			return m_DescriptionResource;
		}
	}

	public SPUserResourceCollection UserResources
	{
		get
		{
			if (m_resources == null)
			{
				m_resources = new SPUserResourceCollection(this);
			}
			return m_resources;
		}
	}

	internal bool HasExternalEmailHandler
	{
		get
		{
			bool result = false;
			foreach (SPEventReceiverDefinition eventReceiver in EventReceivers)
			{
				if (eventReceiver.Type == SPEventReceiverType.EmailReceived)
				{
					result = true;
				}
			}
			return result;
		}
	}

	[ClientCallable]
	public SPView DefaultView => Views.DefaultView;

	public SPView MobileDefaultView => Views.MobileDefaultView;

	internal ulong Flags
	{
		get
		{
			EnsurePropsFresh();
			return Convert.ToUInt64(m_arrListProps[19u, m_iRow], CultureInfo.InvariantCulture);
		}
		set
		{
			m_arrListProps[19u, m_iRow] = value;
		}
	}

	internal uint Flags32 => (uint)(Flags & 0xFFFFFFFFu);

	private ulong Flags2
	{
		get
		{
			EnsurePropsFresh();
			return Convert.ToUInt64(m_arrListProps[46u, m_iRow], CultureInfo.InvariantCulture);
		}
		set
		{
			if (!ParentWeb.Site.ContentDatabase.SupportsAllListsFlags2)
			{
				if (value != 0)
				{
					throw new NotSupportedException();
				}
			}
			else
			{
				m_arrListProps[46u, m_iRow] = value;
			}
		}
	}

	[ClientCallableProperty(ExcludeFromDefaultRetrieve = true)]
	public bool AllowDeletion
	{
		get
		{
			return (Flags & 4) == 0;
		}
		set
		{
			if (value)
			{
				Flags &= 4294967291uL;
			}
			else
			{
				Flags |= 4uL;
			}
			m_ListAttributesDict["AllowDeletion"] = value;
		}
	}

	public bool EnableDeployWithDependentList
	{
		get
		{
			object obj = m_ListAttributesDict["DisableDeployWithDependentList"];
			if (obj != null)
			{
				return !(bool)obj;
			}
			return (Flags & 0x8000000) == 0;
		}
		set
		{
			if (value)
			{
				Flags &= 18446744073575333887uL;
			}
			else
			{
				Flags |= 134217728uL;
			}
			m_ListAttributesDict["DisableDeployWithDependentList"] = !value;
		}
	}

	[Obsolete("EnableDeployList has been deprecated")]
	public bool EnableDeployingList
	{
		get
		{
			return true;
		}
		set
		{
		}
	}

	public bool AllowMultiResponses
	{
		get
		{
			object obj = m_ListAttributesDict["AllowMultiVote"];
			if (obj != null)
			{
				return (string)obj == "on";
			}
			return (Flags & 0x800) != 0;
		}
		set
		{
			if (value)
			{
				if (BaseType != SPBaseType.Survey)
				{
					throw new SPException(SPResource.GetString("MultipleResponsesNotAllowed"));
				}
				Flags |= 2048uL;
				m_ListAttributesDict["AllowMultiVote"] = "on";
			}
			else
			{
				Flags &= 18446744073709549567uL;
				m_ListAttributesDict["AllowMultiVote"] = "off";
			}
		}
	}

	[ClientCallable]
	public bool EnableAttachments
	{
		get
		{
			if (BaseType == SPBaseType.DocumentLibrary || BaseType == SPBaseType.Survey)
			{
				return false;
			}
			if (BaseTemplate == SPListTemplateType.Comments || BaseTemplate == SPListTemplateType.Categories)
			{
				return false;
			}
			if (HasExternalDataSource)
			{
				return false;
			}
			object obj = m_ListAttributesDict["DisableAttachments"];
			if (obj != null)
			{
				return (int)obj == 1;
			}
			return (Flags & 8) == 0;
		}
		set
		{
			if (value)
			{
				if (BaseType == SPBaseType.DocumentLibrary || BaseType == SPBaseType.Survey || HasExternalDataSource)
				{
					throw new SPException(SPResource.GetString("AttachmentsNotAllowed"));
				}
				Flags &= 18446744073709551607uL;
				m_ListAttributesDict["DisableAttachments"] = 1;
			}
			else
			{
				Flags |= 8uL;
				m_ListAttributesDict["DisableAttachments"] = 2;
			}
		}
	}

	[ClientCallable]
	public bool ServerTemplateCanCreateFolders
	{
		get
		{
			if (BaseTemplate == SPListTemplateType.WebTemplateCatalog || BaseTemplate == SPListTemplateType.WebPartCatalog || BaseTemplate == SPListTemplateType.ListTemplateCatalog || BaseTemplate == SPListTemplateType.SolutionCatalog || BaseTemplate == SPListTemplateType.ThemeCatalog || BaseTemplate == SPListTemplateType.UserInformation || BaseTemplate == SPListTemplateType.Survey || (SPMeeting.IsMeetingWorkspaceWeb(ParentWeb) && BaseType != SPBaseType.DocumentLibrary) || HasExternalDataSource)
			{
				return false;
			}
			SPListTemplateCollection listTemplates = ParentWeb.ListTemplates;
			bool result = true;
			foreach (SPListTemplate item in listTemplates)
			{
				if (item.Type == BaseTemplate)
				{
					result = item.AllowsFolderCreation;
					break;
				}
			}
			return result;
		}
	}

	internal SPListTemplate ServerTemplate => ParentWeb.ListTemplates.FindServerTemplate(TemplateFeatureId, (int)BaseTemplate);

	[ClientCallable]
	public bool EnableFolderCreation
	{
		get
		{
			object obj = m_ListAttributesDict["DisableFolders"];
			if (obj != null)
			{
				return !(bool)obj;
			}
			return (Flags & 0x20000000) == 0;
		}
		set
		{
			bool enableFolderCreation = EnableFolderCreation;
			if (value)
			{
				if (!ServerTemplateCanCreateFolders)
				{
					throw new SPException(SPResource.GetString("FoldersNotAllowed"));
				}
				Flags &= 18446744073172680703uL;
				m_ListAttributesDict["DisableFolders"] = false;
			}
			else
			{
				Flags |= 536870912uL;
				m_ListAttributesDict["DisableFolders"] = true;
			}
			if (value != enableFolderCreation)
			{
				if (value)
				{
					SQM.DpIncrementOne(SQMDP.DATAID_LISTFOLDERSENABLED);
				}
				else
				{
					SQM.DpIncrementOne(SQMDP.DATAID_LISTFOLDERSDISABLED);
				}
			}
		}
	}

	[ClientCallable]
	public bool EnableModeration
	{
		get
		{
			object obj = m_ListAttributesDict["Moderated"];
			if (obj != null)
			{
				return (bool)obj;
			}
			return (Flags & 0x400) != 0;
		}
		[ClientCallableExceptionConstraint(FixedId = "b", Condition = "External list does not support setting the EnableModeration property to true.", ErrorType = typeof(NotSupportedException))]
		set
		{
			if (value)
			{
				if (HasExternalDataSource)
				{
					SPExternalList.ThrowNotSupportedValueForSetter("EnableModeration", value, GetType());
				}
				Flags |= 1024uL;
			}
			else
			{
				Flags &= 18446744073709550591uL;
			}
			m_ListAttributesDict["Moderated"] = value;
		}
	}

	public bool ForceDefaultContentType
	{
		get
		{
			object obj = m_ListAttributesDict["ForceDefaultContentType"];
			if (obj != null)
			{
				return (bool)obj;
			}
			return (Flags & 0x100000000L) != 0;
		}
		set
		{
			if (value)
			{
				Flags |= 4294967296uL;
			}
			else
			{
				Flags &= 18446744069414584319uL;
			}
			m_ListAttributesDict["ForceDefaultContentType"] = value;
		}
	}

	public bool FetchPropertyBagForListView
	{
		get
		{
			object obj = m_ListAttributesDict["FetchPropertyBagForListView"];
			if (obj != null)
			{
				return (bool)obj;
			}
			return (Flags & 0x40000000000L) != 0;
		}
		set
		{
			if (value)
			{
				Flags |= 4398046511104uL;
			}
			else
			{
				Flags &= 18446739675663040511uL;
			}
			m_ListAttributesDict["FetchPropertyBagForListView"] = value;
		}
	}

	public bool IsThrottled
	{
		get
		{
			if (EnableThrottling)
			{
				return ItemCount > ParentWeb.Site.WebApplication.MaxItemsPerThrottledOperation;
			}
			return false;
		}
	}

	internal bool IsIndexingThrottled
	{
		get
		{
			if (!EnableThrottling)
			{
				return false;
			}
			return ItemCount > (int)ParentWeb.Site.WebApplication.MaxItemsPerFieldIndexOperation;
		}
	}

	[ClientCallable]
	public bool EnableVersioning
	{
		get
		{
			object obj = m_ListAttributesDict["VersioningEnabled"];
			if (obj != null)
			{
				return (bool)obj;
			}
			return (Flags & 0x80) != 0;
		}
		[ClientCallableExceptionConstraint(FixedId = "b", Condition = "External list does not support setting the EnableVersioning property to true.", ErrorType = typeof(NotSupportedException))]
		set
		{
			if (BaseType == SPBaseType.Survey)
			{
				throw new ArgumentException();
			}
			if (value)
			{
				if (HasExternalDataSource)
				{
					SPExternalList.ThrowNotSupportedValueForSetter("EnableVersioning", value, GetType());
				}
				Flags |= 128uL;
			}
			else
			{
				Flags &= 18446744073709551487uL;
				Flags &= 18446744073709027327uL;
				m_ListAttributesDict["EnableMinorVersions"] = value;
			}
			m_ListAttributesDict["VersioningEnabled"] = value;
		}
	}

	[ClientCallable]
	public bool ForceCheckout
	{
		get
		{
			if (BaseType != SPBaseType.DocumentLibrary)
			{
				return false;
			}
			object obj = m_ListAttributesDict["ForceCheckout"];
			if (obj != null)
			{
				return (bool)obj;
			}
			return (Flags & 0x40000) != 0;
		}
		set
		{
			if (value)
			{
				if (HasExternalDataSource)
				{
					SPExternalList.ThrowNotSupportedValueForSetter("ForceCheckout", value, GetType());
				}
				if (BaseType != SPBaseType.DocumentLibrary)
				{
					throw new SPException(SPResource.GetString("ForceCheckoutNotAllowed"));
				}
				Flags |= 262144uL;
			}
			else
			{
				Flags &= 18446744073709289471uL;
			}
			m_ListAttributesDict["ForceCheckout"] = value;
		}
	}

	internal bool WorkflowsAssociated
	{
		get
		{
			object obj = m_ListAttributesDict["WorkflowsAssociated"];
			if (obj != null)
			{
				return (bool)obj;
			}
			return (Flags & 0x4000000) != 0;
		}
	}

	internal bool HasUniqueScopes
	{
		get
		{
			EnsurePropsFresh();
			return (bool)m_arrListProps[37u, m_iRow];
		}
	}

	public bool EnableThrottling
	{
		get
		{
			EnsurePropsFresh();
			bool flag = (bool)m_arrListProps[38u, m_iRow];
			return !flag;
		}
		set
		{
			bool listNoThrottle = !value;
			SetListNoThrottle(listNoThrottle);
		}
	}

	[ClientCallable]
	public bool EnableMinorVersions
	{
		get
		{
			if (BaseType != SPBaseType.DocumentLibrary)
			{
				return false;
			}
			object obj = m_ListAttributesDict["EnableMinorVersions"];
			if (obj != null)
			{
				return (bool)obj;
			}
			return (Flags & 0x80000) != 0;
		}
		set
		{
			if (value)
			{
				if (BaseType != SPBaseType.DocumentLibrary)
				{
					throw new SPException(SPResource.GetString("MinorVersionNotAllowed"));
				}
				Flags |= 524288uL;
				Flags |= 128uL;
				m_ListAttributesDict["VersioningEnabled"] = value;
			}
			else
			{
				Flags &= 18446744073709027327uL;
			}
			m_ListAttributesDict["EnableMinorVersions"] = value;
		}
	}

	[ClientCallable]
	public DraftVisibilityType DraftVersionVisibility
	{
		get
		{
			if (EnableMinorVersions || EnableModeration)
			{
				if ((Flags & 0x100000) != 0)
				{
					return DraftVisibilityType.Author;
				}
				if ((Flags & 0x200000) != 0)
				{
					return DraftVisibilityType.Approver;
				}
			}
			return DraftVisibilityType.Reader;
		}
		set
		{
			switch (value)
			{
			case DraftVisibilityType.Reader:
				Flags &= 18446744073708503039uL;
				Flags &= 18446744073707454463uL;
				break;
			case DraftVisibilityType.Author:
				Flags |= 1048576uL;
				Flags &= 18446744073707454463uL;
				break;
			case DraftVisibilityType.Approver:
				Flags &= 18446744073708503039uL;
				Flags |= 2097152uL;
				break;
			default:
				throw new ArgumentException();
			}
			m_ListAttributesDict["DraftVersionVisibility"] = (int)value;
		}
	}

	public DefaultItemOpen DefaultItemOpen
	{
		get
		{
			if (IrmEnabled && (Microsoft.SharePoint.Utilities.SPUtility.ContextCompatibilityLevel < 15 || SPWOPIHost.IsWacDisabledDueToIrm(this)))
			{
				return DefaultItemOpen.PreferClient;
			}
			if ((Flags & 0x8000000000000L) != 0)
			{
				if ((Flags & 0x10000000) != 0)
				{
					return DefaultItemOpen.Browser;
				}
				return DefaultItemOpen.PreferClient;
			}
			if (!ParentWeb.Site.BrowserDocumentsEnabled)
			{
				return DefaultItemOpen.PreferClient;
			}
			return DefaultItemOpen.Browser;
		}
		set
		{
			switch (value)
			{
			case DefaultItemOpen.PreferClient:
				Flags &= 18446744073441116159uL;
				break;
			case DefaultItemOpen.Browser:
				Flags |= 268435456uL;
				break;
			default:
				throw new ArgumentException();
			}
			Flags |= 2251799813685248uL;
			m_ListAttributesDict["DefaultItemOpen"] = (int)value;
			m_ListAttributesDict["DefaultItemOpenUseListSetting"] = true;
		}
	}

	[ClientCallableProperty(SetProperty = false, IsBeta = true)]
	public bool DefaultItemOpenUseListSetting
	{
		get
		{
			return (Flags & 0x8000000000000L) != 0;
		}
		set
		{
			if (value)
			{
				Flags |= 2251799813685248uL;
				m_ListAttributesDict["DefaultItemOpenUseListSetting"] = true;
			}
			else
			{
				Flags &= 18444492273895866367uL;
				m_ListAttributesDict["DefaultItemOpenUseListSetting"] = false;
			}
		}
	}

	public bool ExcludeFromTemplate
	{
		get
		{
			bool flag = false;
			if (HasExternalDataSource)
			{
				return true;
			}
			return (Flags & 0x2000) != 0;
		}
		internal set
		{
			if (!HasExternalDataSource)
			{
				if (value)
				{
					Flags |= 8192uL;
					m_ListAttributesDict["DontSaveInTemplate"] = true;
				}
				else
				{
					Flags &= 18446744073709543423uL;
					m_ListAttributesDict["DontSaveInTemplate"] = false;
				}
			}
		}
	}

	[ClientCallable]
	public bool Hidden
	{
		get
		{
			bool flag = false;
			object obj = m_ListAttributesDict["HiddenList"];
			if (obj != null)
			{
				return (bool)obj;
			}
			return (Flags & 0x100) != 0;
		}
		set
		{
			if (value)
			{
				Flags |= 256uL;
				OnQuickLaunch = false;
			}
			else
			{
				Flags &= 18446744073709551359uL;
			}
			m_ListAttributesDict["HiddenList"] = value;
		}
	}

	private static bool UseSPResourcePath => !SPKillSwitch.IsActivated(s_guidUseSPResourcePath, "09/05/2016", "Use SPResourcePath KillSwitch");

	private bool CanOpenFileAsync
	{
		get
		{
			if (IsZeroRoundTripDisabledOnFarm() || (IrmEnabled && SPIrmSettingsHelper.IsSiteSubscriptionIrmEnabled(ParentWeb.Site)) || ForceCheckout)
			{
				return false;
			}
			return true;
		}
	}

	internal bool EffectiveExcludeFromOfflineClient
	{
		get
		{
			if (ParentWeb.SiteSubscriptionSettingsCache.ExcludeOfflineClient)
			{
				return true;
			}
			return ExcludeFromOfflineClient;
		}
	}

	[ClientCallableProperty(ExcludeFromDefaultRetrieve = true)]
	public bool ExcludeFromOfflineClient
	{
		get
		{
			bool flag = false;
			object obj = m_ListAttributesDict["ExcludeFromOfflineClient"];
			if (obj != null)
			{
				return (bool)obj;
			}
			return (Flags & 0x2000000000000L) != 0;
		}
		set
		{
			if (HasExternalDataSource && value != ExcludeFromOfflineClient)
			{
				string text = SPResource.GetString(CultureInfo.CurrentUICulture, "ExternalDataLists_UnsupportedExcludeFromOfflineClientValue", value);
				ULS.SendTraceTag(1651521389u, ULSCat.msoulscat_WSS_Fields, ULSTraceLevel.High, text);
				throw new NotSupportedException(text);
			}
			if (value)
			{
				Flags |= 562949953421312uL;
			}
			else
			{
				Flags &= 18446181123756130303uL;
			}
			m_ListAttributesDict["ExcludeFromOfflineClient"] = value;
		}
	}

	[ClientCallableProperty]
	public bool IsApplicationList
	{
		get
		{
			bool flag = false;
			object obj = m_ListAttributesDict["IsApplicationList"];
			if (obj != null)
			{
				return (bool)obj;
			}
			return (Flags & 0x10000000000000L) != 0;
		}
		set
		{
			if (value)
			{
				Flags |= 4503599627370496uL;
			}
			else
			{
				Flags &= 18442240474082181119uL;
			}
			m_ListAttributesDict["IsApplicationList"] = value;
		}
	}

	[ClientCallableProperty(Name = "IsCatalog")]
	internal virtual bool IsCatalog_Client => false;

	[ClientCallable]
	public bool IsPrivate => (Flags & 0x20000) != 0;

	[ClientCallable]
	public bool AllowContentTypes
	{
		get
		{
			bool flag = true;
			if (BaseTemplate == SPListTemplateType.Survey || BaseTemplate == SPListTemplateType.ListTemplateCatalog || BaseTemplate == SPListTemplateType.SolutionCatalog || BaseTemplate == SPListTemplateType.WebPartCatalog || BaseTemplate == SPListTemplateType.WebTemplateCatalog || BaseTemplate == SPListTemplateType.Meetings || BaseTemplate == SPListTemplateType.MeetingObjective || BaseTemplate == SPListTemplateType.MeetingUser || BaseTemplate == SPListTemplateType.Agenda || BaseTemplate == SPListTemplateType.TextBox || BaseTemplate == SPListTemplateType.Decision || BaseTemplate == SPListTemplateType.ThingsToBring || BaseTemplate == SPListTemplateType.HomePageLibrary || HasExternalDataSource)
			{
				return false;
			}
			return (Flags & 0x2000000000L) == 0;
		}
	}

	[ClientCallableConstraint(Type = ClientCallableConstraintType.NotEmpty)]
	[ClientCallableConstraint(Type = ClientCallableConstraintType.ServerRelativeUrl)]
	[ClientCallableProperty(Name = "DocumentTemplateUrl")]
	internal virtual string DocumentTemplateUrl_Client
	{
		get
		{
			return null;
		}
		set
		{
		}
	}

	[ClientCallable]
	public bool ContentTypesEnabled
	{
		get
		{
			return (Flags & 0x400000) != 0;
		}
		set
		{
			if (value && !AllowContentTypes)
			{
				throw new InvalidOperationException("This list does not allow content types");
			}
			if (value)
			{
				Flags |= 4194304uL;
			}
			else
			{
				Flags &= 18446744073705357311uL;
			}
			m_ListAttributesDict["EnableContentTypes"] = value;
		}
	}

	[ClientCallable]
	public bool MultipleDataList
	{
		get
		{
			object obj = m_ListAttributesDict["GlobalMtgDataList"];
			if (obj != null)
			{
				return !(bool)obj;
			}
			return (Flags & 0x20) != 0;
		}
		set
		{
			if (value)
			{
				Flags |= 32uL;
			}
			else
			{
				Flags &= 18446744073709551583uL;
			}
			m_ListAttributesDict["GlobalMtgDataList"] = !value;
		}
	}

	public bool Ordered
	{
		get
		{
			object obj = m_ListAttributesDict["OrderedList"];
			if (obj != null)
			{
				return (bool)obj;
			}
			return (Flags & 1) != 0;
		}
		set
		{
			if (BaseType != SPBaseType.GenericList)
			{
				throw new NotSupportedException();
			}
			if (value)
			{
				Flags |= 1uL;
			}
			else
			{
				Flags &= 18446744073709551614uL;
			}
			m_ListAttributesDict["OrderedList"] = value;
		}
	}

	public bool RootWebOnly
	{
		get
		{
			return (Flags & 0x4000) != 0;
		}
		set
		{
			if (value && ParentWeb != ParentWeb.Site.RootWeb)
			{
				throw new NotSupportedException();
			}
			if (value)
			{
				Flags |= 16384uL;
			}
			else
			{
				Flags &= 18446744073709535231uL;
			}
			m_ListAttributesDict["RootWebOnly"] = value;
		}
	}

	public bool RequestAccessEnabled
	{
		get
		{
			return (Flags & 0x200) == 0;
		}
		set
		{
			SPWeb parentWeb = ParentWeb;
			if (value)
			{
				if (!parentWeb.Site.WebApplication.RequestAccessEnabled)
				{
					throw new NotSupportedException(SPResource.GetString("EmailServiceNotConfigured"));
				}
				if (SPWebService.ContentService.CreateActiveDirectoryAccounts)
				{
					throw new NotSupportedException(SPResource.GetString("RequestAccessNotAllowedOnVirtualServer"));
				}
				if (!parentWeb.RequestAccessEnabled)
				{
					throw new NotSupportedException(SPResource.GetString("RequestAccessNotAllowedOnWebSite"));
				}
				if (!HasUniqueRoleAssignments)
				{
					throw new InvalidOperationException(SPResource.GetString("ErrorInheritedPermissions"));
				}
			}
			SPSecurity.SetListInHttpContext(HttpContext.Current, InternalName);
			parentWeb.Request.SetRequestAccessInfo(parentWeb.Url, InternalName, 1u, value, null);
			if (value)
			{
				Flags &= 4294966783uL;
			}
			else
			{
				Flags |= 512uL;
			}
		}
	}

	internal bool CommentsSupported
	{
		get
		{
			if (BaseTemplate == SPListTemplateType.WebPageLibrary)
			{
				return true;
			}
			Guid subscriptionId = ParentWeb.Site.SiteSubscription?.Id.Id ?? Guid.Empty;
			if (BaseType == SPBaseType.DocumentLibrary)
			{
				return VariantConfiguration.IsExpFeatureToggleEnabled(ExpFeatureId.CommentsOnFiles, subscriptionId);
			}
			return false;
		}
	}

	public bool ShowUser
	{
		get
		{
			object obj = m_ListAttributesDict["showUsernames"];
			if (obj != null)
			{
				return (string)obj == "on";
			}
			return (Flags & 0x1000) != 0;
		}
		set
		{
			if (value)
			{
				Flags |= 4096uL;
				m_ListAttributesDict["showUsernames"] = "on";
			}
			else
			{
				Flags &= 18446744073709547519uL;
				m_ListAttributesDict["showUsernames"] = "off";
			}
		}
	}

	public bool EnablePeopleSelector
	{
		get
		{
			object obj = m_ListAttributesDict["enablePeopleSelector"];
			if (obj != null)
			{
				return (string)obj == "TRUE";
			}
			return (Flags & 0x80000000000L) != 0;
		}
		set
		{
			bool enablePeopleSelector = EnablePeopleSelector;
			if (!m_bSelectorsDirty)
			{
				m_bSelectorsDirty = enablePeopleSelector != value;
			}
			string text = "TRUE";
			if (value)
			{
				Flags |= 8796093022208uL;
				text = "TRUE";
			}
			else
			{
				Flags &= 18446735277616529407uL;
				text = "FALSE";
			}
			m_ListAttributesDict["enablePeopleSelector"] = text;
		}
	}

	public bool EnableResourceSelector
	{
		get
		{
			object obj = m_ListAttributesDict["enableResourceSelector"];
			if (obj != null)
			{
				return (string)obj == "TRUE";
			}
			return (Flags & 0x200000000000L) != 0;
		}
		set
		{
			bool enableResourceSelector = EnableResourceSelector;
			if (!m_bSelectorsDirty)
			{
				m_bSelectorsDirty = enableResourceSelector != value;
			}
			string text = "TRUE";
			if (value)
			{
				Flags |= 35184372088832uL;
				text = "TRUE";
			}
			else
			{
				Flags &= 18446708889337462783uL;
				text = "FALSE";
			}
			m_ListAttributesDict["enableResourceSelector"] = text;
		}
	}

	public bool AllowEveryoneViewItems
	{
		get
		{
			object obj = m_ListAttributesDict["AllowEveryoneViewItems"];
			if (obj != null)
			{
				return (string)obj == "TRUE";
			}
			return (Flags & 0x2000000) != 0;
		}
		set
		{
			if (value)
			{
				Flags |= 33554432uL;
				m_ListAttributesDict["AllowEveryoneViewItems"] = "TRUE";
			}
			else
			{
				Flags &= 18446744073675997183uL;
				m_ListAttributesDict["AllowEveryoneViewItems"] = "FALSE";
			}
		}
	}

	[ClientCallableProperty(ExcludeFromDefaultRetrieve = true)]
	public int ReadSecurity
	{
		get
		{
			object obj = m_ListAttributesDict["ReadSecurity"];
			if (obj != null)
			{
				return (int)obj;
			}
			EnsurePropsFresh();
			return (int)m_arrListProps[23u, m_iRow];
		}
		set
		{
			CheckPermissions(SPBasePermissions.CancelCheckout);
			if (value == 1 || value == 2)
			{
				m_arrListProps[23u, m_iRow] = value;
				m_ListAttributesDict["ReadSecurity"] = value;
				return;
			}
			throw new ArgumentException();
		}
	}

	[ClientCallableProperty(ExcludeFromDefaultRetrieve = true)]
	public int WriteSecurity
	{
		get
		{
			object obj = m_ListAttributesDict["WriteSecurity"];
			if (obj != null)
			{
				return (int)obj;
			}
			EnsurePropsFresh();
			return (int)m_arrListProps[24u, m_iRow];
		}
		set
		{
			CheckPermissions(SPBasePermissions.CancelCheckout);
			if (value == 1 || value == 2 || value == 4)
			{
				m_arrListProps[24u, m_iRow] = value;
				m_ListAttributesDict["WriteSecurity"] = value;
				return;
			}
			throw new ArgumentException();
		}
	}

	[ClientCallableProperty(ExcludeFromDefaultRetrieve = true)]
	public bool OnQuickLaunch
	{
		get
		{
			if (!m_bOnQuickLaunchInited)
			{
				string defaultViewUrl = DefaultViewUrl;
				if (defaultViewUrl == "")
				{
					m_bOnQuickLaunch = false;
				}
				else
				{
					SPSecurity.SetListInHttpContext(HttpContext.Current, InternalName);
					SPWeb parentWeb = ParentWeb;
					SPListTemplate serverTemplate = ServerTemplate;
					if (serverTemplate != null && serverTemplate.UseRootFolderForNavigation)
					{
						m_bOnQuickLaunch = parentWeb.Request.NavStructContainsPage(parentWeb.Url, RootFolderUrl);
					}
					else
					{
						m_bOnQuickLaunch = parentWeb.Request.NavStructContainsPage(parentWeb.Url, DefaultViewUrl);
					}
				}
				m_bOnQuickLaunchInited = true;
			}
			return m_bOnQuickLaunch;
		}
		set
		{
			m_bOnQuickLaunch = value;
			m_bOnQuickLaunchInited = true;
			if (value)
			{
				Hidden = false;
			}
			m_ListAttributesDict["displayOnLeft"] = (value ? "TRUE" : "FALSE");
		}
	}

	[ClientCallableProperty]
	public SPListExperience ListExperienceOptions
	{
		get
		{
			SPListExperience result = SPListExperience.Auto;
			if (m_ListAttributesDict["Experience"] is string text)
			{
				switch (text)
				{
				case "New":
					result = SPListExperience.NewExperience;
					break;
				case "Classic":
					result = SPListExperience.ClassicExperience;
					break;
				}
			}
			else
			{
				if ((Flags2 & 0x10) != 0 && (Flags2 & 0x20) == 0)
				{
					result = SPListExperience.NewExperience;
				}
				if ((Flags2 & 0x20) != 0 && (Flags2 & 0x10) == 0)
				{
					result = SPListExperience.ClassicExperience;
				}
			}
			return result;
		}
		set
		{
			if (value == SPListExperience.NewExperience)
			{
				Flags2 |= 16uL;
				m_ListAttributesDict["Experience"] = "New";
				ULS.SendTraceTag(17896966u, ULSCat.msoulscat_WSS_WebControls, ULSTraceLevel.Medium, "NewListExperience");
			}
			else
			{
				Flags2 &= 18446744073709551599uL;
			}
			if (value == SPListExperience.ClassicExperience)
			{
				Flags2 |= 32uL;
				m_ListAttributesDict["Experience"] = "Classic";
				ULS.SendTraceTag(17896967u, ULSCat.msoulscat_WSS_WebControls, ULSTraceLevel.Medium, "ClassicListExperience");
			}
			else
			{
				Flags2 &= 18446744073709551583uL;
			}
			if (value == SPListExperience.Auto)
			{
				m_ListAttributesDict["Experience"] = "Auto";
				ULS.SendTraceTag(17896968u, ULSCat.msoulscat_WSS_WebControls, ULSTraceLevel.Medium, "AutoListExperience");
			}
		}
	}

	[ClientCallableProperty(ExcludeFromDefaultRetrieve = true)]
	public bool EnableAssignToEmail
	{
		get
		{
			object obj = m_ListAttributesDict["EnableAssignToEmail"];
			if (obj != null)
			{
				return (bool)obj;
			}
			return (Flags & 0x40) != 0;
		}
		set
		{
			if (value)
			{
				Flags |= 64uL;
			}
			else
			{
				Flags &= 18446744073709551551uL;
			}
			m_ListAttributesDict["EnableAssignToEmail"] = value;
		}
	}

	public bool EnableSyndication
	{
		get
		{
			return (Flags & 0x4000000000L) == 0;
		}
		set
		{
			if (!value)
			{
				Flags |= 274877906944uL;
				m_ListAttributesDict["syndicationDisabled"] = "on";
				return;
			}
			if (HasExternalDataSource)
			{
				SPExternalList.ThrowNotSupportedValueForSetter("EnableSyndication", value, GetType());
			}
			Flags &= 18446743798831644671uL;
			m_ListAttributesDict["syndicationDisabled"] = "off";
		}
	}

	public bool AllowRssFeeds
	{
		get
		{
			if (ParentWeb.AllowRssFeeds)
			{
				return EnableSyndication;
			}
			return false;
		}
	}

	[ClientCallable]
	public bool IrmEnabled
	{
		get
		{
			return (Flags & 0x8000000000L) != 0;
		}
		[ClientCallableExceptionConstraint(FixedId = "a", Condition = "External list does not support setting the IrmEnabled property.", ErrorType = typeof(NotSupportedException))]
		set
		{
			if (value)
			{
				if (HasExternalDataSource)
				{
					SPExternalList.ThrowNotSupportedValueForSetter("IrmEnabled", value, GetType());
				}
				Flags |= 549755813888uL;
			}
			else
			{
				Flags &= 18446743523953737727uL;
			}
			m_ListAttributesDict["IrmEnabled"] = value;
		}
	}

	[ClientCallable]
	public bool IrmExpire
	{
		get
		{
			if (IrmEnabled)
			{
				return (Flags & 0x10000000000L) != 0;
			}
			return false;
		}
		[ClientCallableExceptionConstraint(FixedId = "a", Condition = "External list does not support setting the IrmExpire property.", ErrorType = typeof(NotSupportedException))]
		set
		{
			if (value)
			{
				if (HasExternalDataSource)
				{
					SPExternalList.ThrowNotSupportedValueForSetter("IrmExpire", value, GetType());
				}
				Flags |= 1099511627776uL;
			}
			else
			{
				Flags &= 18446742974197923839uL;
			}
			m_ListAttributesDict["IrmExpire"] = value;
		}
	}

	[ClientCallable]
	public bool IrmReject
	{
		get
		{
			if (IrmEnabled)
			{
				return (Flags & 0x20000000000L) != 0;
			}
			return false;
		}
		[ClientCallableExceptionConstraint(FixedId = "a", Condition = "External list does not support setting the IrmReject property.", ErrorType = typeof(NotSupportedException))]
		set
		{
			if (value)
			{
				if (HasExternalDataSource)
				{
					SPExternalList.ThrowNotSupportedValueForSetter("IrmReject", value, GetType());
				}
				Flags |= 2199023255552uL;
			}
			else
			{
				Flags &= 18446741874686296063uL;
			}
			m_ListAttributesDict["IrmReject"] = value;
		}
	}

	public bool EnableSchemaCaching
	{
		get
		{
			object obj = m_ListAttributesDict["CacheSchema"];
			if (obj != null)
			{
				return (bool)obj;
			}
			return (Flags & 0x200000000L) != 0;
		}
		set
		{
			if (value)
			{
				Flags |= 8589934592uL;
				m_ListAttributesDict["CacheSchema"] = "TRUE";
			}
			else
			{
				Flags &= 18446744065119617023uL;
				m_ListAttributesDict["CacheSchema"] = "FALSE";
			}
		}
	}

	[SubsetCallableExcludeMember(SubsetCallableExcludeMemberType.UnsupportedSPType)]
	public SPCalculationOptions CalculationOptions
	{
		get
		{
			SPCalculationOptions sPCalculationOptions = SPCalculationOptions.None;
			if ((Flags & 0x800000000000L) != 0)
			{
				sPCalculationOptions |= SPCalculationOptions.PreserveEmptyValues;
			}
			if ((Flags & 0x100000000000000L) != 0)
			{
				sPCalculationOptions |= SPCalculationOptions.StrictTypeCoercion;
			}
			return sPCalculationOptions;
		}
		set
		{
			if (value != SPCalculationOptions.None && HasExternalDataSource)
			{
				SPExternalList.ThrowNotSupportedValueForSetter("CalculationOptions", value, GetType());
			}
			if ((value & SPCalculationOptions.PreserveEmptyValues) != SPCalculationOptions.None)
			{
				Flags |= 140737488355328uL;
				m_ListAttributesDict["PreserveEmptyValues"] = "TRUE";
			}
			else
			{
				Flags &= 18446603336221196287uL;
				m_ListAttributesDict["PreserveEmptyValues"] = "FALSE";
			}
			if ((value & SPCalculationOptions.StrictTypeCoercion) != SPCalculationOptions.None)
			{
				Flags |= 72057594037927936uL;
				m_ListAttributesDict["StrictTypeCoercion"] = "TRUE";
			}
			else
			{
				Flags &= 18374686479671623679uL;
				m_ListAttributesDict["StrictTypeCoercion"] = "FALSE";
			}
		}
	}

	public bool DisableGridEditing
	{
		get
		{
			object obj = m_ListAttributesDict["DisableGridEditing"];
			if (obj != null)
			{
				return (bool)obj;
			}
			return (Flags & 0x20000000000000L) != 0;
		}
		set
		{
			if (value)
			{
				Flags |= 9007199254740992uL;
			}
			else
			{
				if (HasExternalDataSource)
				{
					SPExternalList.ThrowNotSupportedValueForSetter("DisableGridEditing", value, GetType());
				}
				Flags &= 18437736874454810623uL;
			}
			m_ListAttributesDict["DisableGridEditing"] = value;
		}
	}

	[ClientCallableProperty(SetProperty = false, ExcludeFromDefaultRetrieve = true)]
	public SPBrowserFileHandling BrowserFileHandling
	{
		get
		{
			bool flag = false;
			object obj = m_ListAttributesDict["BrowserFileHandling"];
			if (!((obj == null) ? (0 != (Flags & 0x40000000000000L)) : (!string.Equals((string)obj, "permissive", StringComparison.Ordinal))))
			{
				return SPBrowserFileHandling.Permissive;
			}
			return SPBrowserFileHandling.Strict;
		}
		[ClientCallableExceptionConstraint(FixedId = "1", ErrorType = typeof(ArgumentException), Condition = "The specified value MUST be SPBrowserFileHandling.Permissive or SPBrowserFileHandling.Strict")]
		set
		{
			switch (value)
			{
			case SPBrowserFileHandling.Permissive:
				Flags |= 18014398509481984uL;
				m_ListAttributesDict["BrowserFileHandling"] = "permissive";
				break;
			case SPBrowserFileHandling.Strict:
				Flags &= 18428729675200069631uL;
				m_ListAttributesDict["BrowserFileHandling"] = "strict";
				break;
			default:
				throw Microsoft.SharePoint.Utilities.SPUtility.GetStandardArgumentException("value");
			}
		}
	}

	public bool NeedUpdateSiteClientTag
	{
		get
		{
			object obj = m_ListAttributesDict["NeedUpdateSiteClientTag"];
			if (obj != null)
			{
				return (bool)obj;
			}
			return 0 != (Flags & 0x400000000000000L);
		}
		set
		{
			if (value)
			{
				Flags |= 288230376151711744uL;
			}
			else
			{
				Flags &= 18158513697557839871uL;
			}
			m_ListAttributesDict["NeedUpdateSiteClientTag"] = value;
		}
	}

	[ClientCallable]
	public string EntityTypeName
	{
		get
		{
			if (m_entityTypeName == null)
			{
				m_entityTypeName = SPListItemEntityMetadata.GetListEntityTypeName(this);
			}
			return m_entityTypeName;
		}
	}

	[ClientCallable]
	public string ListItemEntityTypeFullName => "SP.Data." + EntityTypeName + "Item";

	public bool NavigateForFormsPages
	{
		get
		{
			object obj = m_ListAttributesDict["NavigateForFormsPages"];
			if (obj != null)
			{
				return (bool)obj;
			}
			return 0 != (Flags & 0x80000000000000L);
		}
		set
		{
			if (value)
			{
				Flags |= 36028797018963968uL;
			}
			else
			{
				Flags &= 18410715276690587647uL;
			}
			m_ListAttributesDict["NavigateForFormsPages"] = value;
		}
	}

	public bool EnforceDataValidation
	{
		get
		{
			if (m_ListAttributesDict["EnforceDataValidation"] is string a)
			{
				return string.Equals(a, "TRUE", StringComparison.Ordinal);
			}
			return (Flags & 0x4000000000000L) != 0;
		}
		set
		{
			if (value)
			{
				if (HasExternalDataSource)
				{
					SPExternalList.ThrowNotSupportedValueForSetter("EnforceDataValidation", value, GetType());
				}
				Flags |= 1125899906842624uL;
				m_ListAttributesDict["EnforceDataValidation"] = "TRUE";
			}
			else
			{
				Flags &= 18445618173802708991uL;
				m_ListAttributesDict["EnforceDataValidation"] = "FALSE";
			}
		}
	}

	public bool ReadOnlyUI
	{
		get
		{
			object obj = m_ListAttributesDict["ReadOnlyUI"];
			if (obj != null)
			{
				return (bool)obj;
			}
			return (Flags & 0x800000000000000L) != 0;
		}
		set
		{
			if (value)
			{
				Flags |= 576460752303423488uL;
			}
			else
			{
				Flags &= 17870283321406128127uL;
			}
			m_ListAttributesDict["ReadOnlyUI"] = value;
		}
	}

	public bool IncludedInMyFilesScope
	{
		get
		{
			object obj = m_ListAttributesDict["IncludedInMyFilesScope"];
			if (obj != null)
			{
				bool result = false;
				if (!bool.TryParse(obj.ToString(), out result))
				{
					ULS.SendTraceTag(4863317u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Monitorable, "Unexpected value '{0}' found for '{1}' attibute for listId '{2}'", obj, "IncludedInMyFilesScope", ID);
				}
				return result;
			}
			return (Flags & 0x2000000000000000L) != 0;
		}
		set
		{
			if (ParentWeb.WebTemplateId == 21 && BaseTemplate == SPListTemplateType.MySiteDocumentLibrary)
			{
				if (value)
				{
					Flags |= 2305843009213693952uL;
				}
				else
				{
					if (!value)
					{
						ULS.SendTraceTag(4863318u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "Setting IncludedInMyFilesScope to 'true' for list [Id = '{0}', WebId = '{1}', ListTemplate = '{2}', WebTemplate = '{3}']", ID, ParentWeb.ID, BaseTemplate, ParentWeb.WebTemplateId);
					}
					Flags |= 2305843009213693952uL;
					value = true;
				}
			}
			else
			{
				if (value)
				{
					ULS.SendTraceTag(4863319u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Monitorable, "IncludedInMyFilesScope cannot be set to 'true' for list [Id = '{0}', WebId = '{1}', ListTemplate = '{2}', WebTemplate = '{3}']", ID, ParentWeb.ID, BaseTemplate, ParentWeb.WebTemplateId);
					throw new NotSupportedException();
				}
				Flags &= 16140901064495857663uL;
			}
			m_ListAttributesDict["IncludedInMyFilesScope"] = value;
		}
	}

	[SubsetCallableExcludeMember(SubsetCallableExcludeMemberType.UnsupportedSPType)]
	internal bool UnrestrictedUpdate
	{
		get
		{
			if (!m_bUnrestrictedUpdateInited && ParentWeb.CurrentUser != null && ParentWeb.CurrentUser.ID == 1073741823)
			{
				m_bUnrestrictedUpdate = true;
			}
			return m_bUnrestrictedUpdate;
		}
		set
		{
			m_bUnrestrictedUpdate = value;
		}
	}

	public bool RestrictUserUpdates
	{
		get
		{
			object obj = m_ListAttributesDict["RestrictUserUpdates"];
			if (obj != null)
			{
				return (bool)obj;
			}
			return (Flags & 0x1000000000000000L) != 0;
		}
		set
		{
			if (value && BaseType == SPBaseType.DocumentLibrary)
			{
				throw new NotSupportedException();
			}
			if (((RestrictUserUpdates && !value) || (!RestrictUserUpdates && value)) && !UnrestrictedUpdate && ItemCount != 0)
			{
				throw new NotSupportedException();
			}
			if (value)
			{
				Flags |= 1152921504606846976uL;
			}
			else
			{
				Flags &= 17293822569102704639uL;
			}
			m_ListAttributesDict["RestrictUserUpdates"] = value;
		}
	}

	internal override SPSecurableObjectImpl SecurableObjectImpl
	{
		get
		{
			if (m_SecurableObjectImpl == null)
			{
				Guid guid = (Guid)m_arrListProps[33u, m_iRow];
				bool hasUniquePerm = guid != ParentWeb.RoleAssignments.Id;
				m_SecurableObjectImpl = new SPSecurableObjectImpl(ParentWeb, this, guid, InternalName, hasUniquePerm, SPObjectType.List, InternalName);
			}
			return m_SecurableObjectImpl;
		}
	}

	[SubsetCallableExcludeMember(SubsetCallableExcludeMemberType.UnsupportedSPType)]
	public override SPReusableAcl ReusableAcl => GetReusableAcl(requirePermissionCheck: true, useCache: false);

	[PoundPercentUnsafe(ID = "db2a2444-c301-4d70-a6df-38e7ac709538")]
	internal string RootFolderUrl
	{
		get
		{
			EnsurePropsFresh();
			string text = (string)m_arrListProps[22u, m_iRow];
			if (text == null || text.Length == 0)
			{
				SPListCollection sPListCollection = new SPListCollection(ParentWeb);
				text = sPListCollection[ID].RootFolderUrl;
				m_arrListProps[22u, m_iRow] = text;
			}
			return text;
		}
	}

	[SuppressPoundPercentUnsafeRef(new string[] { "db2a2444-c301-4d70-a6df-38e7ac709538" })]
	internal SPResourcePath RootFolderPath => SPResourcePath.FromDecodedUrl(RootFolderUrl);

	internal Guid RootFolderUniqueId
	{
		get
		{
			EnsurePropsFresh();
			return (Guid)m_arrListProps[47u, m_iRow];
		}
	}

	internal Hashtable Properties => RootFolder.Properties;

	[SubsetCallableExcludeMember(SubsetCallableExcludeMemberType.PerSpec)]
	public ISet<string> IndexedRootFolderPropertyKeys => RootFolder.IndexedPropertyKeys;

	public SPAlertTemplate AlertTemplate
	{
		get
		{
			SPAlertTemplateCollection sPAlertTemplateCollection = new SPAlertTemplateCollection((SPWebService)m_Lists.Web.Site.WebApplication.Parent);
			SPAlertTemplate sPAlertTemplate = null;
			if (m_bAlertTemplateIdDirty)
			{
				sPAlertTemplate = sPAlertTemplateCollection[m_strAlertTemplateName];
			}
			else if (Properties["vti_AlertTemplateName"] != null)
			{
				string text = (string)Properties["vti_AlertTemplateName"];
				if (!string.IsNullOrEmpty(text))
				{
					sPAlertTemplate = sPAlertTemplateCollection[text];
				}
			}
			if (sPAlertTemplate == null)
			{
				sPAlertTemplate = sPAlertTemplateCollection.GetDefaultTemplateOnBaseListType(BaseTemplate, SPAlertDeliveryChannels.Email);
			}
			if (sPAlertTemplate == null)
			{
				SPListTemplateType sPListTemplateType = SPListTemplateType.InvalidType;
				switch (BaseType)
				{
				case SPBaseType.GenericList:
					sPListTemplateType = SPListTemplateType.GenericList;
					break;
				case SPBaseType.DocumentLibrary:
					sPListTemplateType = SPListTemplateType.DocumentLibrary;
					break;
				case SPBaseType.DiscussionBoard:
					sPListTemplateType = SPListTemplateType.DiscussionBoard;
					break;
				case SPBaseType.Survey:
					sPListTemplateType = SPListTemplateType.Survey;
					break;
				case SPBaseType.Issue:
					sPListTemplateType = SPListTemplateType.IssueTracking;
					break;
				}
				if (sPListTemplateType != SPListTemplateType.InvalidType && sPListTemplateType != BaseTemplate)
				{
					sPAlertTemplate = sPAlertTemplateCollection.GetDefaultTemplateOnBaseListType(sPListTemplateType, SPAlertDeliveryChannels.Email);
				}
			}
			return sPAlertTemplate;
		}
		set
		{
			if (value == null)
			{
				throw new ArgumentNullException("value");
			}
			m_strAlertTemplateName = value.Name;
			m_bAlertTemplateIdDirty = true;
			m_bMiscPropsDirty = true;
		}
	}

	public SPAlertTemplate SmsAlertTemplate
	{
		get
		{
			SPAlertTemplateCollection sPAlertTemplateCollection = new SPAlertTemplateCollection((SPWebService)m_Lists.Web.Site.WebApplication.Parent);
			SPAlertTemplate sPAlertTemplate = null;
			if (m_bSmsAlertTemplateIdDirty)
			{
				sPAlertTemplate = sPAlertTemplateCollection[m_strSmsAlertTemplateName];
			}
			else if (Properties["vti_SmsAlertTemplateName"] != null)
			{
				string text = (string)Properties["vti_SmsAlertTemplateName"];
				if (!string.IsNullOrEmpty(text))
				{
					sPAlertTemplate = sPAlertTemplateCollection[text];
				}
			}
			if (sPAlertTemplate == null)
			{
				sPAlertTemplate = sPAlertTemplateCollection.GetDefaultTemplateOnBaseListType(BaseTemplate, SPAlertDeliveryChannels.Sms);
			}
			if (sPAlertTemplate == null)
			{
				SPListTemplateType sPListTemplateType = SPListTemplateType.InvalidType;
				switch (BaseType)
				{
				case SPBaseType.GenericList:
					sPListTemplateType = SPListTemplateType.GenericList;
					break;
				case SPBaseType.DocumentLibrary:
					sPListTemplateType = SPListTemplateType.DocumentLibrary;
					break;
				case SPBaseType.DiscussionBoard:
					sPListTemplateType = SPListTemplateType.DiscussionBoard;
					break;
				case SPBaseType.Survey:
					sPListTemplateType = SPListTemplateType.Survey;
					break;
				case SPBaseType.Issue:
					sPListTemplateType = SPListTemplateType.IssueTracking;
					break;
				}
				if (sPListTemplateType != SPListTemplateType.InvalidType && sPListTemplateType != BaseTemplate)
				{
					sPAlertTemplate = sPAlertTemplateCollection.GetDefaultTemplateOnBaseListType(sPListTemplateType, SPAlertDeliveryChannels.Sms);
				}
			}
			return sPAlertTemplate;
		}
		set
		{
			if (value == null)
			{
				throw new ArgumentNullException("value");
			}
			m_strSmsAlertTemplateName = value.Name;
			m_bSmsAlertTemplateIdDirty = true;
			m_bMiscPropsDirty = true;
		}
	}

	[ClientCallableProperty]
	public bool NoCrawl
	{
		get
		{
			object obj = m_ListAttributesDict["NoCrawl"];
			if (obj != null)
			{
				return (bool)obj;
			}
			return (Flags & 0x800000000L) != 0;
		}
		[ClientCallableExceptionConstraint(FixedId = "a", Condition = "External list does not support setting the \"NoCrawl\" property to \"true\".", ErrorType = typeof(NotSupportedException))]
		set
		{
			if (value)
			{
				Flags |= 34359738368uL;
			}
			else
			{
				if (HasExternalDataSource)
				{
					SPExternalList.ThrowNotSupportedValueForSetter("NoCrawl", value, GetType());
				}
				Flags &= 18446744039349813247uL;
			}
			m_ListAttributesDict["NoCrawl"] = value;
		}
	}

	[ClientCallable]
	public bool ParserDisabled
	{
		get
		{
			object obj = m_ListAttributesDict["ParserDisabled"];
			if (obj != null)
			{
				return (bool)obj;
			}
			return (Flags2 & 1) != 0;
		}
		set
		{
			if (HasExternalDataSource)
			{
				SPExternalList.ThrowNotSupportedValueForSetter("ParserEnabled", value, GetType());
			}
			if (value)
			{
				Flags2 |= 1uL;
			}
			else
			{
				Flags2 &= 18446744073709551614uL;
			}
			m_ListAttributesDict["ParserDisabled"] = value;
		}
	}

	[ClientCallableProperty]
	public bool CrawlNonDefaultViews
	{
		get
		{
			object obj = m_ListAttributesDict["CrawlNonDefaultViews"];
			if (obj != null)
			{
				return (bool)obj;
			}
			return (Flags2 & 2) != 0;
		}
		[ClientCallableExceptionConstraint(FixedId = "a", Condition = "External list does not support setting the \"CrawlNonDefaultViews\" property to \"true\".", ErrorType = typeof(NotSupportedException))]
		set
		{
			if (value)
			{
				Flags2 |= 2uL;
			}
			else
			{
				if (HasExternalDataSource)
				{
					SPExternalList.ThrowNotSupportedValueForSetter("CrawlNonDefaultViews", value, GetType());
				}
				Flags2 &= 18446744073709551613uL;
			}
			m_ListAttributesDict["CrawlNonDefaultViews"] = value;
		}
	}

	[ClientCallableProperty(SetProperty = false)]
	public bool FileSavePostProcessingEnabled
	{
		get
		{
			object obj = m_ListAttributesDict["FileSavePostProcessingEnabled"];
			if (obj != null)
			{
				return (bool)obj;
			}
			return (Flags2 & 8) != 0;
		}
		set
		{
			if (HasExternalDataSource)
			{
				SPExternalList.ThrowNotSupportedValueForSetter("FileSavePostProcessingEnabled", value, GetType());
			}
			if (value)
			{
				Flags2 |= 8uL;
			}
			else
			{
				Flags2 &= 18446744073709551607uL;
			}
			m_ListAttributesDict["FileSavePostProcessingEnabled"] = value;
		}
	}

	public bool Followable
	{
		get
		{
			object obj = m_ListAttributesDict["Followable"];
			if (obj != null)
			{
				return (bool)obj;
			}
			EnsurePropsFresh();
			return (bool)m_arrListProps[40u, m_iRow];
		}
		set
		{
			if (value && HasExternalDataSource)
			{
				SPExternalList.ThrowNotSupportedValueForSetter("Followable", value, GetType());
			}
			m_ListAttributesDict["Followable"] = value;
		}
	}

	[SubsetCallableExcludeMember(SubsetCallableExcludeMemberType.UnsupportedSPType)]
	[SuppressPoundPercentUnsafeRef(new string[] { "decd4a3a-b1c8-4e9f-951a-fb21dbc1cd94" })]
	public SPAudit Audit
	{
		get
		{
			if (m_Audit == null)
			{
				m_Audit = new SPAudit(ParentWeb, RootFolder.ServerRelativeUrl, SPAuditItemType.List, this);
			}
			return m_Audit;
		}
	}

	public bool RestrictedTemplateList => (Flags & 0x40000000) != 0;

	[ClientCallableConstraint(Type = ClientCallableConstraintType.MaxLength, Value = 1023L, Sequence = 1)]
	[ClientCallableConstraint(Type = ClientCallableConstraintType.NotNull, Sequence = 0)]
	[ClientCallableProperty(ExcludeFromDefaultRetrieve = true)]
	public string ValidationFormula
	{
		get
		{
			string text = m_ListAttributesDict["ValidationFormula"] as string;
			if (text == null)
			{
				EnsureListsPlusPropertiesFresh();
				text = (string)m_arrListProps[41u, m_iRow];
			}
			return text;
		}
		set
		{
			value = ((!string.IsNullOrEmpty(value)) ? value.Trim() : string.Empty);
			if (value.Length > 0 && value[0] != '=')
			{
				value = "=" + value;
			}
			if ((long)value.Length > 1024L)
			{
				object[] resourceArgs = new object[1] { 1024L };
				Microsoft.SharePoint.Utilities.SPUtility.ThrowArgumentExceptionWithTraceTag(859060065u, ULSCat.msoulscat_WSS_General, "value", typeof(ArgumentException), "ValidationFormulaLengthExceeded", resourceArgs);
			}
			m_ListAttributesDict["ValidationFormula"] = value;
			m_arrListProps[41u, m_iRow] = value;
		}
	}

	internal string ValidationFormulaWithFieldInternalNames
	{
		get
		{
			string validationFormula = ValidationFormula;
			if (string.IsNullOrEmpty(validationFormula))
			{
				return validationFormula;
			}
			try
			{
				SPWeb web = Lists.Web;
				return web.Request.CallCalcEngine(6, web.Url, InternalName, validationFormula, null);
			}
			catch (SPException ex)
			{
				ULS.SendTraceTag(291791u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.High, "Error converting item validation formula '{0}' from display to internal form for list {1}.  Exception: {2}", validationFormula, InternalName, ex);
				return null;
			}
		}
	}

	[ClientCallableConstraint(Type = ClientCallableConstraintType.MaxLength, Value = 1024L, Sequence = 1)]
	[ClientCallableConstraint(Type = ClientCallableConstraintType.NotNull, Sequence = 0)]
	[ClientCallableProperty(ExcludeFromDefaultRetrieve = true)]
	public string ValidationMessage
	{
		get
		{
			string text = m_ListAttributesDict["ValidationMessage"] as string;
			if (text == null)
			{
				EnsureListsPlusPropertiesFresh();
				text = (string)m_arrListProps[42u, m_iRow];
			}
			return text;
		}
		set
		{
			value = ((!string.IsNullOrEmpty(value)) ? value.Trim() : string.Empty);
			if ((long)value.Length > 1024L)
			{
				object[] resourceArgs = new object[1] { 1024L };
				Microsoft.SharePoint.Utilities.SPUtility.ThrowArgumentExceptionWithTraceTag(859060066u, ULSCat.msoulscat_WSS_General, "value", typeof(ArgumentException), "ValidationMessageLengthExceeded", resourceArgs);
			}
			m_ListAttributesDict["ValidationMessage"] = value;
			m_arrListProps[42u, m_iRow] = value;
		}
	}

	public virtual Dictionary<string, object> ClientFormListData
	{
		get
		{
			if (m_listData == null)
			{
				m_listData = new Dictionary<string, object>();
				m_listData["Id"] = ID;
				m_listData["BaseType"] = BaseType;
				m_listData["Direction"] = Direction;
				m_listData["ListTemplateType"] = BaseTemplate;
				m_listData["DefaultItemOpen"] = DefaultItemOpen;
				m_listData["EnableVersioning"] = EnableVersioning;
			}
			return m_listData;
		}
	}

	[ClientCallable]
	[SubsetCallableExcludeMember(SubsetCallableExcludeMemberType.PerSpec)]
	public SPInformationRightsManagementSettings InformationRightsManagementSettings
	{
		[ClientCallableExceptionConstraint(FixedId = "a", ErrorCode = -2146232832, Condition = "Picture library does not support Information Rights Management settings.", ErrorType = typeof(NotSupportedException))]
		get
		{
			if (BaseTemplate == SPListTemplateType.PictureLibrary)
			{
				throw new NotSupportedException(SPResource.GetString("NotSupportedTemplateType"));
			}
			return new SPInformationRightsManagementSettings(this);
		}
	}

	public bool EnableManagedIndexes
	{
		get
		{
			object obj = m_ListAttributesDict["DisableAutoIndex"];
			if (obj != null)
			{
				return !(bool)obj;
			}
			return (Flags & 0x4000000000000000L) == 0;
		}
		set
		{
			if (value)
			{
				Flags &= 13835058055282163711uL;
			}
			else
			{
				Flags |= 4611686018427387904uL;
			}
			m_ListAttributesDict["DisableAutoIndex"] = !value;
		}
	}

	internal int WnsSubscriptionCount
	{
		get
		{
			EnsurePropsFresh();
			if (ParentWeb.Site.ContentDatabase.SupportsGetWnsCount && m_cWns == -1)
			{
				using SPSqlCommand sPSqlCommand = SPStoredProceduresContent.proc_GetListWnsSubscriptionCount(ParentWeb.Site.ID, ID);
				using SqlDataReader sqlDataReader = ParentWeb.Site.SqlSession.ExecuteReader(sPSqlCommand);
				if (sqlDataReader.Read())
				{
					m_cWns = sqlDataReader.GetInt32(0);
				}
			}
			return m_cWns;
		}
	}

	[ClientCallable(IsBeta = true)]
	public bool ExemptFromBlockDownloadOfNonViewableFiles
	{
		get
		{
			object obj = m_ListAttributesDict["ExemptFromBlockDownloadOfNonViewableFiles"];
			if (obj != null)
			{
				return (bool)obj;
			}
			return (Flags2 & 0x40) != 0;
		}
		internal set
		{
			if (HasExternalDataSource)
			{
				SPExternalList.ThrowNotSupportedValueForSetter("ExemptFromBlockDownloadOfNonViewableFiles", value, GetType());
			}
			if (value)
			{
				Flags2 |= 64uL;
			}
			else
			{
				Flags2 &= 18446744073709551551uL;
			}
			m_ListAttributesDict["ExemptFromBlockDownloadOfNonViewableFiles"] = value;
		}
	}

	[ClientCallable]
	internal SPCustomActionElementCollection CustomActionElements
	{
		get
		{
			using SPReliabilityMonitor sPReliabilityMonitor = new SPReliabilityMonitor("Get CustomAction elements", TaggingUtilities.ReserveTag(17568279u), TaggingUtilities.ReserveTag(17568280u), TaggingUtilities.ReserveTag(17568281u));
			try
			{
				SPElementProvider availableProvider = SPElementProvider.GetAvailableProvider();
				List<SPCustomActionElement> list = availableProvider.QueryForECBItems(ParentWeb, this, bExcludeWOPIActions: true);
				SPCustomActionElementCollection sPCustomActionElementCollection = new SPCustomActionElementCollection();
				foreach (SPCustomActionElement item in list)
				{
					if (!ExcludeCustomAction(item))
					{
						sPCustomActionElementCollection.Add(item);
					}
				}
				List<SPCustomActionElement> list2 = SPCustomActionElement.QueryForToolbarButtons(ParentWeb, this, null, PAGETYPE.PAGE_VIEW);
				foreach (SPCustomActionElement item2 in list2)
				{
					if (!ExcludeCustomAction(item2) && SetupRibbonCustomActionProperteis(item2))
					{
						sPCustomActionElementCollection.Add(item2);
					}
				}
				sPCustomActionElementCollection.AddRange(GetClientSideExtensionCustomActions(availableProvider));
				sPReliabilityMonitor.Success();
				return sPCustomActionElementCollection;
			}
			catch (Exception ex)
			{
				sPReliabilityMonitor.UnexpectedFailure(ex);
				throw;
			}
		}
	}

	internal SPView RenderView { get; set; }

	internal bool ShowStubFiles { get; set; }

	internal bool RequireFileRef { get; set; }

	internal string ViewId { get; set; }

	internal bool IsXLVWPGroupRendering { get; set; }

	internal bool ModernGroupInUTC { get; set; }

	[ClientCallableConstraint(Type = ClientCallableConstraintType.NotNull)]
	[ClientCallable]
	public SPContentTypeCollection ContentTypes
	{
		get
		{
			if (m_ctcol == null)
			{
				m_ctcol = new SPContentTypeCollection(this);
			}
			return m_ctcol;
		}
	}

	internal IList<SPContentType> DefaultContentTypeOrder
	{
		get
		{
			IList<SPContentType> list = new List<SPContentType>();
			foreach (SPContentType contentType in ContentTypes)
			{
				if (contentType.IsAllowedInContentTypeOrder)
				{
					list.Add(contentType);
				}
			}
			return list;
		}
	}

	[ClientCallable]
	public SPEventReceiverDefinitionCollection EventReceivers
	{
		get
		{
			if (m_eventReceivers == null)
			{
				m_eventReceivers = new SPEventReceiverDefinitionCollection(this);
			}
			return m_eventReceivers;
		}
	}

	[ClientCallableProperty(Name = "Activities", ClientLibraryTargets = ClientLibraryTargets.RESTful, IsBeta = true, ExcludeFromDefaultRetrieve = true)]
	[SubsetCallableExcludeMember(SubsetCallableExcludeMemberType.PerSpec)]
	internal SPActivityEntitySet Activities
	{
		get
		{
			if (SPContext.Current != null && !VariantConfiguration.IsExpFeatureToggleEnabled(SPContext.Current, ExpFeatureId.GetListActivities))
			{
				return null;
			}
			Dictionary<string, object> properties = new Dictionary<string, object>();
			using SPReliabilityMonitor sPReliabilityMonitor = new SPReliabilityMonitor("SPList.Activities", TaggingUtilities.ReserveTag(21780165u), TaggingUtilities.ReserveTag(21780166u), TaggingUtilities.ReserveTag(21780167u), SPLogType.Engagement, properties);
			SPActivityEntitySet sPActivityEntitySet = null;
			try
			{
				CheckPermissions(SPBasePermissions.ViewListItems);
				sPActivityEntitySet = new SPActivityEntitySet(this);
				sPReliabilityMonitor.Success(properties);
			}
			catch (UnauthorizedAccessException ex)
			{
				sPReliabilityMonitor.ExpectedFailure(TaggingUtilities.ReserveTag(21780168u), ex);
				throw;
			}
			catch (Exception ex2)
			{
				ULS.SendTraceTag(21780169u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.High, "SPList.Activities: Exception while getting SPList Activities. Exception: [{0}]", ex2);
				sPReliabilityMonitor.UnexpectedFailure(ex2);
				throw;
			}
			return sPActivityEntitySet;
		}
	}

	[ClientCallable]
	public SPChangeToken CurrentChangeToken => new SPChangeToken(this);

	internal SPChangeToken EarliestChangeToken => new SPChangeToken(this, earliestFirst: true);

	public override SPSecurableObject FirstUniqueAncestorSecurableObject
	{
		get
		{
			if (RoleAssignments.Id == ParentWeb.RoleAssignments.Id)
			{
				return ParentWeb.FirstUniqueAncestorSecurableObject;
			}
			return this;
		}
	}

	internal bool FetchedInfoForCurrentFolder => m_bFetchedInfoForCurrentFolder;

	public override SPBasePermissions EffectiveBasePermissions
	{
		get
		{
			if (!m_bFetchedEffectivePermMask)
			{
				m_EffectivePermMask = GetEffectiveBasePermissions(includeExternalDataSourcePerms: true);
				m_bFetchedEffectivePermMask = true;
			}
			return m_EffectivePermMask | SPSecurity.PermissionsAdded.Permissions;
		}
	}

	public SPBasePermissions EffectiveBasePermissionsForUI
	{
		get
		{
			if (!ReadOnlyUI)
			{
				return EffectiveBasePermissions;
			}
			return (SPBasePermissions)((ulong)EffectiveBasePermissions & 0xFFFFFFFFFFFFFE61uL);
		}
	}

	[ClientCallableConstraint(Type = ClientCallableConstraintType.NotNull)]
	[ClientCallableProperty(Name = "EffectiveBasePermissions", ExcludeFromDefaultRetrieve = true)]
	internal SPBasePermissions_Client EffectiveBasePermissions_Client => new SPBasePermissions_Client(EffectiveBasePermissions);

	[ClientCallableConstraint(Type = ClientCallableConstraintType.NotNull)]
	[ClientCallableProperty(Name = "EffectiveBasePermissionsForUI", ExcludeFromDefaultRetrieve = true)]
	internal SPBasePermissions_Client EffectiveBasePermissionsForUI_Client => new SPBasePermissions_Client(EffectiveBasePermissionsForUI);

	public SPBasePermissions EffectiveFolderPermissions
	{
		get
		{
			EnsureCurrentFolderInfo();
			return m_EffectivePermMaskForCurrentFolder | SPSecurity.PermissionsAdded.Permissions;
		}
	}

	public SPBasePermissions EffectiveFolderPermissionsForUI
	{
		get
		{
			if (!ReadOnlyUI)
			{
				return EffectiveFolderPermissions;
			}
			return (SPBasePermissions)((ulong)EffectiveFolderPermissions & 0xFFFFFFFFFFFFFE61uL);
		}
	}

	public string SendToLocationName
	{
		get
		{
			if (m_SendToLocationName == null)
			{
				SplitSendToLocationProperties();
			}
			return m_SendToLocationName;
		}
		set
		{
			if (value == null || value.Length > 255)
			{
				throw new ArgumentException();
			}
			m_bSendToLocationSet = true;
			m_SendToLocationName = value;
		}
	}

	public string SendToLocationUrl
	{
		get
		{
			if (m_SendToLocationUrl == null)
			{
				SplitSendToLocationProperties();
			}
			return m_SendToLocationUrl;
		}
		set
		{
			if (value == null || value.Length > 255)
			{
				throw new ArgumentException();
			}
			m_SendToLocationUrl = value;
			m_bSendToLocationSet = true;
		}
	}

	internal string ResourceListId
	{
		get
		{
			SPFieldLookup resourcesField = GetResourcesField();
			return resourcesField.LookupList;
		}
		set
		{
			if (value != null)
			{
				SPList listById = Lists.GetListById(new Guid(value), bThrowException: false);
				if (listById == null)
				{
					ULS.SendTraceTag(912815989u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.High, "Specified list does not exist, the guid of the list is {0}", value);
				}
				else if (listById.BaseTemplate != SPListTemplateType.Facility)
				{
					Microsoft.SharePoint.Utilities.SPUtility.ThrowSPExceptionWithTraceTag(912816177u, ULSCat.msoulscat_WSS_General, "AcceptOnlyIdForResourceList", listById.BaseTemplate);
				}
			}
			SPFieldLookup resourcesField = GetResourcesField();
			ULS.SendTraceTag(3441434u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Verbose, "SPList::ResourceListId_get() Setting value of ResourceListId for list {0} to {1}", ID, value);
			resourcesField.LookupList = value;
			resourcesField.Update();
		}
	}

	public SPFieldIndexCollection FieldIndexes
	{
		get
		{
			if (m_fieldIndexes == null)
			{
				m_fieldIndexes = new SPFieldIndexCollection(this);
			}
			return m_fieldIndexes;
		}
	}

	internal string SyncType
	{
		get
		{
			string text = null;
			if (TemplateFeatureId != Guid.Empty)
			{
				int baseTemplate = (int)BaseTemplate;
				SPFeatureDefinition definition = SPFeatureDefinition.GetDefinition(TemplateFeatureId, null, Lists.Web);
				SPListTemplateElement featureListTemplateElement = SPElementProvider.GetFeatureListTemplateElement(TemplateFeatureId, definition, baseTemplate.ToString(CultureInfo.InvariantCulture), Lists.Web.LanguageCulture);
				text = featureListTemplateElement.SyncType;
			}
			if (text == null && AllowContentTypes)
			{
				if (BaseType == SPBaseType.DocumentLibrary)
				{
					text = "documents";
				}
				else if (BaseTemplate == SPListTemplateType.Events)
				{
					text = "calendar";
				}
				else if (BaseTemplate == SPListTemplateType.Contacts)
				{
					text = "contacts";
				}
				else if (IsTaskBasedList())
				{
					text = "tasks";
				}
				else if (BaseTemplate == SPListTemplateType.DiscussionBoard)
				{
					text = "discussions";
				}
			}
			return text;
		}
	}

	[PoundPercentUnsafe(ID = "0fdb41cc-547b-4b0f-bee5-eb81188f4c9e", AlternateNotImplemented = true)]
	internal string EditFormUrl
	{
		get
		{
			if (m_strEditFormUrl == null)
			{
				m_strEditFormUrl = Forms[PAGETYPE.PAGE_EDITFORM].Url;
			}
			return m_strEditFormUrl;
		}
	}

	internal bool IsUserInformationList => ID.Equals(Lists.Web.UserInfoListId);

	internal int CurrentFolderId
	{
		get
		{
			EnsureCurrentFolderInfo();
			return m_CurrentFolderId;
		}
	}

	internal string CurrentFolderProgId
	{
		get
		{
			EnsureCurrentFolderInfo();
			return m_CurrentFolderProgId;
		}
	}

	public string ListViewWebPartKey => "lvwpguid:" + SPHttpUtility.UrlKeyValueEncode(ID.ToString()) + ";" + SPHttpUtility.UrlKeyValueEncode(Title);

	internal string IdForUrlKeyValue
	{
		get
		{
			if (m_encodedListId == null)
			{
				m_encodedListId = SPHttpUtility.UrlKeyValueEncode(InternalName);
			}
			return m_encodedListId;
		}
	}

	internal int SearchVersion
	{
		get
		{
			object obj = Properties["vti_searchversion"];
			return (obj is int) ? ((int)obj) : 0;
		}
		set
		{
			Properties["vti_searchversion"] = value;
			m_bMiscPropsDirty = true;
		}
	}

	internal bool HasUpdatedTitle
	{
		get
		{
			object obj = Properties["vti_HasUpdatedTitle"];
			if (obj != null)
			{
				return true;
			}
			return false;
		}
		private set
		{
			Properties["vti_HasUpdatedTitle"] = 1;
			m_bMiscPropsDirty = true;
		}
	}

	internal static Hashtable TemplateTypeInfo
	{
		get
		{
			if (s_templateTypeInfo == null)
			{
				Hashtable hashtable = new Hashtable();
				hashtable.Add(SPDocumentTemplateType.Word, new DocumentTemplateInformation(SPDocumentTemplateType.Word, ".dotx", "word\\wdtmpl.dotx"));
				hashtable.Add(SPDocumentTemplateType.Excel, new DocumentTemplateInformation(SPDocumentTemplateType.Excel, ".xlsx", "xl\\xltmpl.xlsx"));
				hashtable.Add(SPDocumentTemplateType.PowerPoint, new DocumentTemplateInformation(SPDocumentTemplateType.PowerPoint, ".pptx", "ppt\\pptmpl.pptx"));
				hashtable.Add(SPDocumentTemplateType.OneNote, new DocumentTemplateInformation(SPDocumentTemplateType.OneNote, ".onepkg", "onenote\\template.onepkg"));
				hashtable.Add(SPDocumentTemplateType.Visio, new DocumentTemplateInformation(SPDocumentTemplateType.Visio, ".vsdx", "visio\\vztmpl.vsdx"));
				hashtable.Add(SPDocumentTemplateType.ExcelForm, new DocumentTemplateInformation(SPDocumentTemplateType.ExcelForm, ".xlsx", "xl\\xltmpl.xlsx", SPWOPIAction.FormEdit));
				Interlocked.CompareExchange(ref s_templateTypeInfo, hashtable, null);
			}
			return s_templateTypeInfo;
		}
	}

	[ClientCallable]
	internal CreatablesInfo CreatablesInfo
	{
		get
		{
			if (!VariantConfiguration.IsExpFeatureToggleEnabled(SPContext.Current, ExpFeatureId.TouchAppDocCreation))
			{
				ULS.SendTraceTag(5646025u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Verbose, "The TouchAppDocCreation flight is not enabled.");
				throw new NotSupportedException();
			}
			return new CreatablesInfo(this);
		}
	}

	private bool ForceNewExperienceForLists
	{
		get
		{
			bool flag = false;
			HttpContext current = HttpContext.Current;
			if (current != null)
			{
				HttpCookie httpCookie = current.Request.Cookies["splfnu"];
				if (httpCookie != null && httpCookie.Value == "1")
				{
					flag = true;
				}
				else
				{
					flag = !string.IsNullOrEmpty(SPRequestParameterUtility.GetValue<string>(current.Request, "TryNewExperience"));
					if (flag)
					{
						httpCookie = new HttpCookie("splfnu");
						httpCookie.Value = "1";
						httpCookie.HttpOnly = true;
						if (!SPFarm.CheckFlag((ServerDebugFlags)114))
						{
							Uri contextUri = SPAlternateUrl.ContextUri;
							if (contextUri != null && string.Equals(Uri.UriSchemeHttps, contextUri.Scheme, StringComparison.OrdinalIgnoreCase))
							{
								httpCookie.Secure = true;
							}
						}
						current.Response.Cookies.Set(httpCookie);
					}
				}
			}
			return flag;
		}
	}

	internal bool CanRenderNewExperience
	{
		get
		{
			if (SPContext.Current != null && VariantConfiguration.IsExpFeatureToggleEnabled(SPContext.Current, ExpFeatureId.SPListNext))
			{
				if (BaseTemplate != SPListTemplateType.DocumentLibrary && BaseTemplate != SPListTemplateType.PictureLibrary && (!VariantConfiguration.IsExpFeatureToggleEnabled(SPContext.Current, ExpFeatureId.SupportIssueTrackingList) || (BaseTemplate != SPListTemplateType.Contacts && BaseTemplate != SPListTemplateType.IssueTracking && BaseTemplate != SPListTemplateType.CustomGrid)) && (!VariantConfiguration.IsExpFeatureToggleEnabled(SPContext.Current, ExpFeatureId.SupportMoreModernLibrary) || (BaseTemplate != SPListTemplateType.PromotedLinks && BaseTemplate != SPListTemplateType.XMLForm && BaseTemplate != (SPListTemplateType)850 && BaseTemplate != (SPListTemplateType)851)) && (BaseTemplate != SPListTemplateType.Announcements || !VariantConfiguration.IsExpFeatureToggleEnabled(SPContext.Current, ExpFeatureId.SPListNextAnnouncement)) && (BaseTemplate != SPListTemplateType.Links || !VariantConfiguration.IsExpFeatureToggleEnabled(SPContext.Current, ExpFeatureId.SPListNextLinkedList)) && BaseTemplate != SPListTemplateType.WebPageLibrary)
				{
					if (BaseTemplate == SPListTemplateType.GenericList)
					{
						if (VariantConfiguration.IsExpFeatureToggleEnabled(SPContext.Current, ExpFeatureId.SPListNextLibrariesOnly))
						{
							return ForceNewExperienceForLists;
						}
						return true;
					}
					return false;
				}
				return true;
			}
			return false;
		}
	}

	[ClientCallableProperty(ExcludeFromDefaultRetrieve = true, IsBeta = true)]
	internal SPFile.ListPageRenderType PageRenderType
	{
		get
		{
			if (ShouldRenderNewExperience(out var renderType, bLogging: false))
			{
				return SPFile.ListPageRenderType.Modern;
			}
			return renderType;
		}
	}

	internal string DefaultComplianceTag
	{
		get
		{
			EnsurePropsFresh();
			return (string)m_arrListProps[48u, m_iRow];
		}
	}

	internal int DefaultComplianceFlags
	{
		get
		{
			EnsurePropsFresh();
			return (int)m_arrListProps[49u, m_iRow];
		}
	}

	internal SPList(SPListCollection lists, object[,] arrListProps, uint iRow)
	{
		m_Lists = lists;
		m_arrListProps = arrListProps;
		m_iRow = iRow;
		m_ListAttributesDict = new ListDictionary();
	}

	internal void SetViewsAsDirty()
	{
		m_Views = null;
		m_LightweightViews = null;
	}

	internal SPUserCustomActionCollection GetUserCustomActionsIfExists()
	{
		if (m_UserCustomActions == null && !HasListScopedUserCustomActions)
		{
			return null;
		}
		return UserCustomActions;
	}

	public SPListItemCollection GetItems(params string[] fields)
	{
		SPFeatureUseProvider.LogFeatureUse("Content Management.Content.Lists.Items.Filtered.Columns.Get");
		LogByTemplate(ListUsageKind.ItemsGet);
		if (fields == null)
		{
			throw new ArgumentNullException("fields");
		}
		StringBuilder stringBuilder = new StringBuilder();
		foreach (string text in fields)
		{
			if (text != null)
			{
				stringBuilder.Append("<FieldRef Name=\"" + text + "\"/>");
			}
		}
		SPQuery sPQuery = new SPQuery();
		sPQuery.ViewAttributes = "Scope=\"Recursive\"";
		sPQuery.ViewFields = stringBuilder.ToString();
		return GetItems(sPQuery);
	}

	public SPListItem AddItem()
	{
		SPQuery query = (HasExternalDataSource ? SPQuery.TrivialQueryExternalList : SPQuery.TrivialQuery);
		SPListItemCollection items = GetItems(query);
		return items.Add();
	}

	[PoundPercentUnsafe(Message = "Use AddItem(SPResourcePath, SPFileSystemObjectType, SPResourcePath) instead", ID = "cb5207ed-dd3e-4b49-a244-89c2c0847780")]
	public SPListItem AddItem(string folderUrl, SPFileSystemObjectType underlyingObjectType)
	{
		return AddItem(folderUrl, underlyingObjectType, null);
	}

	[PoundPercentUnsafe(Message = "Use AddItem(SPResourcePath, SPFileSystemObjectType, SPResourcePath) instead", ID = "5f4bc141-6227-4bd5-b29a-4b5abcfd581d")]
	public SPListItem AddItem(string folderUrl, SPFileSystemObjectType underlyingObjectType, string leafName)
	{
		if (!string.IsNullOrEmpty(folderUrl))
		{
			folderUrl = ParentWeb.GetServerRelativeUrlFromUrl(folderUrl);
		}
		SPQuery trivialQuery = SPQuery.TrivialQuery;
		SPListItemCollection items = GetItems(trivialQuery);
		return items.Add(folderUrl, underlyingObjectType, leafName);
	}

	public SPListItem AddItem(SPResourcePath folderPath, SPFileSystemObjectType underlyingObjectType, SPResourcePath leafName)
	{
		if (!SPResourcePath.IsNullOrEmpty(folderPath))
		{
			folderPath = ParentWeb.GetServerRelativeUrlFromUrl(folderPath, includeQueryString: true, canonicalizeUrl: false);
		}
		SPQuery trivialQuery = SPQuery.TrivialQuery;
		SPListItemCollection items = GetItems(trivialQuery);
		return items.Add(folderPath, underlyingObjectType, leafName);
	}

	[ClientCallableMethod(ClientMethodEndCodeSnippet = "ret.InitFromCreationInformation({0});")]
	[PoundPercentUnsafe(Message = "Use AddItemUsingPath(SPListItemCreationInformationUsingPath parameters) instead", ID = "92664b0f-4fb7-4e65-969a-55abaf610fbf")]
	internal SPListItem AddItem(SPListItemCreationInformation parameters)
	{
		SPQuery trivialQueryUtc = SPQuery.TrivialQueryUtc;
		SPListItemCollection items = GetItems(trivialQueryUtc);
		return items.Add(parameters);
	}

	[ClientCallableMethod(ClientMethodEndCodeSnippet = "ret.InitFromCreationInformationUsingPath({0});", IsBeta = true)]
	internal SPListItem AddItemUsingPath(SPListItemCreationInformationUsingPath parameters)
	{
		SPQuery trivialQueryUtc = SPQuery.TrivialQueryUtc;
		SPListItemCollection items = GetItems(trivialQueryUtc);
		return items.Add(parameters);
	}

	[ClientCallableMethod(IsBeta = true, ClientLibraryTargets = ClientLibraryTargets.RESTful)]
	[PoundPercentUnsafe(Message = "Use AddValidateUpdateItem(SPListItemCreationInformationUsingPath, List<SPListItemFormUpdateValue>, bool, string) instead", ID = "e8995275-93cd-4310-ab80-8124d918716c")]
	internal List<SPListItemFormUpdateValue> AddValidateUpdateItem(SPListItemCreationInformation listItemCreateInfo, [ClientCallableConstraint(Type = ClientCallableConstraintType.NotNull)] List<SPListItemFormUpdateValue> formValues, bool bNewDocumentUpdate, string checkInComment)
	{
		SPListItem sPListItem = AddItem(listItemCreateInfo);
		formValues = sPListItem.ValidateUpdateListItem_Client(formValues, bNewDocumentUpdate, checkInComment);
		SPListItemFormUpdateValue sPListItemFormUpdateValue = new SPListItemFormUpdateValue();
		sPListItemFormUpdateValue.FieldName = "Id";
		sPListItemFormUpdateValue.FieldValue = sPListItem.ID.ToString();
		sPListItemFormUpdateValue.HasException = false;
		sPListItemFormUpdateValue.ErrorMessage = null;
		formValues.Add(sPListItemFormUpdateValue);
		return formValues;
	}

	[ClientCallableMethod(Name = "AddValidateUpdateItemUsingPath", IsBeta = true, ClientLibraryTargets = ClientLibraryTargets.RESTful)]
	internal List<SPListItemFormUpdateValue> AddValidateUpdateItem(SPListItemCreationInformationUsingPath listItemCreateInfo, [ClientCallableConstraint(Type = ClientCallableConstraintType.NotNull)] List<SPListItemFormUpdateValue> formValues, bool bNewDocumentUpdate, string checkInComment)
	{
		SPListItem sPListItem = AddItemUsingPath(listItemCreateInfo);
		formValues = sPListItem.ValidateUpdateListItem_Client(formValues, bNewDocumentUpdate, checkInComment);
		SPListItemFormUpdateValue sPListItemFormUpdateValue = new SPListItemFormUpdateValue();
		sPListItemFormUpdateValue.FieldName = "Id";
		sPListItemFormUpdateValue.FieldValue = sPListItem.ID.ToString();
		sPListItemFormUpdateValue.HasException = false;
		sPListItemFormUpdateValue.ErrorMessage = null;
		formValues.Add(sPListItemFormUpdateValue);
		return formValues;
	}

	[SuppressPoundPercentUnsafeRef(new string[] { "db4f906d-926d-4e8c-b00d-a1f89ed68db5" })]
	internal void GetPropertiesXml(XmlTextWriter w, bool bLocalizeUsingWebUICulture)
	{
		EnsurePropsFresh();
		w.WriteStartElement("List");
		uint num = 0u;
		while (true)
		{
			switch (num)
			{
			case 0u:
			case 1u:
			case 2u:
			case 3u:
			case 4u:
			case 5u:
			case 6u:
			case 7u:
			case 8u:
			case 9u:
			case 10u:
			case 11u:
			case 12u:
			case 13u:
			case 14u:
			case 15u:
			case 16u:
			case 17u:
			case 18u:
			case 19u:
			case 20u:
			case 21u:
			case 22u:
			case 23u:
			case 24u:
			case 25u:
			case 26u:
			case 27u:
			case 28u:
			case 29u:
			case 30u:
			case 31u:
			case 32u:
			case 33u:
			case 34u:
			case 35u:
			case 36u:
			case 37u:
			case 38u:
			case 39u:
			case 40u:
			case 45u:
			case 46u:
			case 47u:
			case 48u:
			case 49u:
			case 50u:
			case 51u:
			case 52u:
			{
				string text = Convert.ToString((SPListCollection.ListsFields)num, CultureInfo.InvariantCulture);
				string text2 = "";
				HttpContext current = HttpContext.Current;
				text2 = ((current != null && current.Request != null && Microsoft.SharePoint.Utilities.SPUtility.IsMangoRequest(current.Request) && num == 10 && BaseTemplate == SPListTemplateType.MySiteDocumentLibrary) ? "101" : ((num == 1 && !m_Lists.m_bFetchedAllLists) ? DefaultViewUrl : (num switch
				{
					3u => InternalName, 
					19u => Convert.ToString(Flags32, CultureInfo.InvariantCulture), 
					_ => (!(m_arrListProps[num, m_iRow] is DateTime)) ? (num switch
					{
						4u => (!bLocalizeUsingWebUICulture) ? Title : ((string)m_arrListProps[4u, m_iRow]), 
						5u => (!bLocalizeUsingWebUICulture) ? Description : ((string)m_arrListProps[5u, m_iRow]), 
						_ => Convert.ToString(m_arrListProps[num, m_iRow], CultureInfo.InvariantCulture), 
					}) : Microsoft.SharePoint.Utilities.SPUtility.CreateSqlStringFromDateTime((DateTime)m_arrListProps[num, m_iRow]), 
				})));
				if (text == "Direction")
				{
					switch (text2)
					{
					case "0":
						text2 = "none";
						break;
					case "1":
						text2 = "ltr";
						break;
					case "2":
						text2 = "rtl";
						break;
					}
				}
				w.WriteAttributeString(text, text2);
				break;
			}
			case 41u:
			case 42u:
			case 43u:
			case 44u:
				break;
			default:
				SetAttributesForPropertiesXML(w);
				w.WriteEndElement();
				return;
			}
			num++;
		}
	}

	internal void GetSchemaXml(XmlTextWriter writer, bool bLocalizeUsingWebUICulture)
	{
		using SPChunkedStringBuffer buf = new SPChunkedStringBuffer();
		using (SPXmlTextWriter sPXmlTextWriter = new SPXmlTextWriter(buf))
		{
			GetPropertiesXml(sPXmlTextWriter, bLocalizeUsingWebUICulture);
			sPXmlTextWriter.Flush();
		}
		using SPXmlTextReader sPXmlTextReader = new SPXmlTextReader(buf);
		sPXmlTextReader.WhitespaceHandling = WhitespaceHandling.Significant;
		SPWeb web = Lists.Web;
		SPContext context = SPContext.GetContext(web);
		if (sPXmlTextReader.Read() && sPXmlTextReader.NodeType == XmlNodeType.Element && sPXmlTextReader.IsStartElement())
		{
			writer.WriteStartElement(sPXmlTextReader.Name);
			writer.WriteAttributes(sPXmlTextReader, defattr: true);
			WriteValidationPropertiesXml(writer);
			if (bLocalizeUsingWebUICulture)
			{
				Fields.GetSchemaXml(writer);
			}
			else
			{
				Fields.GetSchemaXmlInCurrentUICulture(writer);
			}
			if (HasExternalDataSource)
			{
				writer.WriteRaw(DataSource.ToXml());
			}
			writer.WriteStartElement("RegionalSettings");
			writer.WriteElementString("Language", web.Language.ToString(CultureInfo.InvariantCulture));
			writer.WriteElementString("Locale", context.RegionalSettings.LocaleId.ToString(CultureInfo.InvariantCulture));
			writer.WriteElementString("AdvanceHijri", context.RegionalSettings.AdjustHijriDays.ToString(CultureInfo.InvariantCulture));
			writer.WriteElementString("CalendarType", context.RegionalSettings.CalendarType.ToString(CultureInfo.InvariantCulture));
			writer.WriteElementString("Time24", context.RegionalSettings.Time24.ToString(CultureInfo.InvariantCulture));
			writer.WriteElementString("TimeZone", context.RegionalSettings.TimeZone.Information.Bias.ToString(CultureInfo.InvariantCulture));
			writer.WriteElementString("SortOrder", context.RegionalSettings.CollationLCID.ToString(CultureInfo.InvariantCulture));
			writer.WriteElementString("Presence", web.EffectivePresenceEnabled.ToString(CultureInfo.InvariantCulture));
			writer.WriteEndElement();
			writer.WriteStartElement("ServerSettings");
			writer.WriteElementString("ServerVersion", Microsoft.SharePoint.Upgrade.SPUtility.CurrentBuildVersion.ToString());
			writer.WriteElementString("RecycleBinEnabled", (!HasExternalDataSource && web.Site.WebApplication.RecycleBinEnabled).ToString(CultureInfo.InvariantCulture));
			writer.WriteElementString("ServerRelativeUrl", web.ServerRelativeUrl);
			writer.WriteEndElement();
			writer.WriteEndElement();
		}
	}

	public static bool ServerTemplateCanReceiveEmail(SPListTemplateType templateType, SPWeb web)
	{
		if (web != null && SPMeeting.IsMeetingWorkspaceWeb(web))
		{
			return false;
		}
		if (SPEmailHandler.HasHandler(templateType))
		{
			return true;
		}
		SPElementProvider sPElementProvider = new SPElementProvider();
		List<SPEventElement> list = sPElementProvider.QueryForEventReceivers(web, templateType);
		foreach (SPEventElement item in list)
		{
			SPEventReceiverDefinitionCollection sPEventReceiverDefinitionCollection = new SPEventReceiverDefinitionCollection(web, item);
			foreach (SPEventReceiverDefinition item2 in sPEventReceiverDefinitionCollection)
			{
				if (item2.Type == SPEventReceiverType.EmailReceived)
				{
					return true;
				}
			}
		}
		return false;
	}

	[SubsetCallableExcludeMember(SubsetCallableExcludeMemberType.ShimmedTypeOutParam)]
	public DataTable GetDataTable(SPQuery query, SPListGetDataTableOptions flags, out SPListItemCollectionPosition position)
	{
		if (query == null)
		{
			throw Microsoft.SharePoint.Utilities.SPUtility.GetStandardArgumentNullException("query");
		}
		SPListItemCollection itemsForDataTable = GetItemsForDataTable(query, flags);
		DataTable dataTable = itemsForDataTable.GetDataTable();
		position = itemsForDataTable.ListItemCollectionPosition;
		return dataTable;
	}

	[SubsetCallableExcludeMember(SubsetCallableExcludeMemberType.ShimmedTypeOutParam)]
	public void AppendDataTable(SPQuery query, SPListGetDataTableOptions flags, DataTable dataTable, out SPListItemCollectionPosition position)
	{
		if (query == null)
		{
			throw Microsoft.SharePoint.Utilities.SPUtility.GetStandardArgumentNullException("query");
		}
		if (dataTable == null)
		{
			throw Microsoft.SharePoint.Utilities.SPUtility.GetStandardArgumentNullException("dataTable");
		}
		SPListItemCollection itemsForDataTable = GetItemsForDataTable(query, flags);
		itemsForDataTable.AppendDataTable(dataTable);
		position = itemsForDataTable.ListItemCollectionPosition;
	}

	internal void SetWorkflowsAssociated(bool bWorkflowsAssociated)
	{
		if (bWorkflowsAssociated)
		{
			Flags |= 67108864uL;
		}
		else
		{
			Flags &= 4227858431uL;
		}
		m_ListAttributesDict["WorkflowsAssociated"] = bWorkflowsAssociated;
	}

	internal void SetListNoThrottle(bool nothrottlevalue)
	{
		SPSite site = ParentWeb.Site;
		if (!site.WebApplication.Farm.CurrentUserIsAdministrator(allowContentApplicationAccess: true))
		{
			SPGlobal.HandleUnauthorizedAccessException(new UnauthorizedAccessException());
			return;
		}
		SqlSession sqlSession = site.SqlSession;
		using (SPSqlCommand sPSqlCommand = SPStoredProceduresContent.proc_MakeExceptionForThrottle(site.ID, ParentWeb.ID, ID, nothrottlevalue))
		{
			sqlSession.ExecuteNonQuery(sPSqlCommand);
		}
		if (nothrottlevalue)
		{
			ULS.SendTraceTag(19148809u, ULSCat.msoulscat_WSS_Performance, ULSTraceLevel.High, "SetListNoThrottle has disabled throttling for list [ListId:'{0}', WebId:'{1}', SiteId:'{2}']", ID, ParentWeb.ID, site.ID);
		}
		DirtyProps();
	}

	private static bool IsZeroRoundTripDisabledOnFarm()
	{
		bool flag = false;
		SPFarm local = SPFarm.Local;
		if (local == null)
		{
			ULS.SendTraceTag(2887832u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Unexpected, "Local farm does not exist.  Therefore, treating as if 0RT is enabled on the farm.");
		}
		else
		{
			object obj = local.Properties["DisableOpenFileAsync"];
			if (obj == null)
			{
				ULS.SendTraceTag(2887833u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Verbose, "Local farm does not have a '{0}' property.  Therefore, 0RT is enabled on the farm.", "DisableOpenFileAsync");
			}
			else
			{
				bool? flag2 = obj as bool?;
				if (!flag2.HasValue)
				{
					ULS.SendTraceTag(2887834u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Unexpected, "'{0}' property on local farm is not boolean (actual type:{1}).  Therefore, 0RT is enabled on the farm.", "DisableOpenFileAsync", obj.GetType().Name);
				}
				else
				{
					flag = flag2.Value;
					ULS.SendTraceTag(2887835u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Verbose, "Value of '{0}' property on local farm is {1}.", "DisableOpenFileAsync", flag);
				}
			}
		}
		return flag;
	}

	internal void SetRequestAccessOnImport(bool value)
	{
		SPWeb parentWeb = ParentWeb;
		SPSecurity.SetListInHttpContext(HttpContext.Current, InternalName);
		parentWeb.Request.SetRequestAccessInfo(parentWeb.Url, InternalName, 1u, value, null);
		if (value)
		{
			Flags &= 4294966783uL;
		}
		else
		{
			Flags |= 512uL;
		}
	}

	internal override SPReusableAcl GetReusableAcl(bool requirePermissionCheck, bool useCache)
	{
		if (useCache && !requirePermissionCheck)
		{
			if (m_acl == null)
			{
				m_acl = new SPReusableAcl(m_Lists.Web.Request, m_Lists.Web.DefaultUrl, SecurableObjectImpl.ScopeId, requirePermissionCheck);
			}
			return m_acl;
		}
		return new SPReusableAcl(m_Lists.Web.Request, m_Lists.Web.DefaultUrl, SecurableObjectImpl.ScopeId, requirePermissionCheck);
	}

	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	public override string ToString()
	{
		return Title;
	}

	[ClientCallable]
	public SPListItemCollection GetItems([ClientCallableConstraint(Type = ClientCallableConstraintType.NotNull)] SPQuery query)
	{
		SPFeatureUseProvider.LogFeatureUse("Content Management.Content.Lists.Query.Items.Get");
		LogByTemplate(ListUsageKind.ItemsGet);
		if (query != null)
		{
			query.LogFeatureUse("Content Management.Content.Lists.Query.", ".Items.Get");
			if (SPRequestModule.IsCsomRestRequest(HttpContext.Current) && !query.m_bExpandUserFieldState.HasValue)
			{
				query.ExpandUserField = true;
			}
		}
		SPListItemCollection result = new SPListItemCollection(this, query);
		if (VariantConfiguration.IsGlobalExpFeatureToggleEnabled(ExpFeatureId.UserEngagementLogging))
		{
			using (new SPMonitoredScope("UserEngagementLogging:GetItemsUserEvent", 5u, new SPSqlQueryCounter(0)))
			{
				LogGetItemsEngagementEvents();
			}
		}
		return result;
	}

	internal SPListItemCollection GetItemsByServerRelativePaths(string[] paths, string viewFieldsXml)
	{
		if (paths == null)
		{
			throw new ArgumentNullException("paths");
		}
		if (paths.Length > 15)
		{
			ULS.SendTraceTag(25276762u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.High, "Query for more than 15 paths: {0}", paths.Length);
			throw new NotSupportedException("Limit of 15 paths supported.");
		}
		SPSite site = ParentWeb.Site;
		SPStoredProceduresContent.tvpTwoStringColumnsTable Paths = null;
		List<int> list = new List<int>();
		using (new SPSecurityOnOperationScope(SPSecurity.SPOperationCode.ReadOnlyOpenPermissionCheck, ParentWeb))
		{
			using SqlCommand command = (SqlCommand)SPStoredProceduresContent.proc_GetItemIdsForPaths(site.ID, out Paths, false);
			foreach (string text in paths)
			{
				int num = text.LastIndexOf('/');
				string @string = text.Substring(0, (num >= 0) ? num : 0);
				string string2 = text.Substring(num + 1, text.Length - (num + 1));
				Paths.Add(@string, string2);
			}
			using SqlDataReader sqlDataReader = site.SqlSession.ExecuteReader(command);
			while (sqlDataReader.Read())
			{
				if (sqlDataReader.IsDBNull(0))
				{
					ULS.SendTraceTag(25276763u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.High, "Skipping item with NULL DocLibRowId in SiteId: {0}, ListId: {1}", site.ID, ID);
				}
				else
				{
					int @int = sqlDataReader.GetInt32(0);
					list.Add(@int);
				}
			}
		}
		return GetItemsFromIdsList(list, viewFieldsXml);
	}

	internal SPListItemCollection GetItemsByUniqueIds(Guid[] uniqueIds, string viewFieldsXml)
	{
		if (uniqueIds == null)
		{
			throw new ArgumentNullException("uniqueIds");
		}
		if (uniqueIds.Length > 15)
		{
			ULS.SendTraceTag(25276764u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.High, "Query for more than 15 uniqueIds: {0}", uniqueIds.Length);
			throw new NotSupportedException("Limit of 15 uniqueIds supported.");
		}
		SPSite site = ParentWeb.Site;
		if (!site.ContentDatabase.SupportsGetItemIdsForUniqueIds)
		{
			throw new NotSupportedException();
		}
		SPStoredProceduresContent.tvpArrayOfGuids UniqueIds = null;
		List<int> list = new List<int>();
		using (new SPSecurityOnOperationScope(SPSecurity.SPOperationCode.ReadOnlyOpenPermissionCheck, ParentWeb))
		{
			using SqlCommand command = (SqlCommand)SPStoredProceduresContent.proc_GetItemIdsForUniqueIds(site.ID, out UniqueIds);
			foreach (Guid guidValue in uniqueIds)
			{
				UniqueIds.Add(guidValue);
			}
			using SqlDataReader sqlDataReader = site.SqlSession.ExecuteReader(command);
			while (sqlDataReader.Read())
			{
				if (sqlDataReader.IsDBNull(0))
				{
					ULS.SendTraceTag(25276765u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.High, "Skipping item with NULL DocLibRowId in SiteId: {0}, ListId: {1}", site.ID, ID);
				}
				else
				{
					int @int = sqlDataReader.GetInt32(0);
					list.Add(@int);
				}
			}
		}
		return GetItemsFromIdsList(list, viewFieldsXml);
	}

	private SPListItemCollection GetItemsFromIdsList(List<int> ids, string viewFieldsXml)
	{
		if (ids == null)
		{
			throw new ArgumentNullException("ids");
		}
		if (ids.Count == 0)
		{
			throw new FileNotFoundException();
		}
		SPQuery sPQuery = new SPQuery();
		sPQuery.ViewAttributes = "Scope=\"RecursiveAll\"";
		sPQuery.ViewFields = viewFieldsXml;
		sPQuery.ViewFieldsOnly = true;
		sPQuery.QueryOpt = SPQuery.SPQueryOpt.ManyItemIds;
		sPQuery.QueryThrottleMode = SPQueryThrottleOption.Strict;
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.Append("<Where>");
		stringBuilder.Append("<In>");
		stringBuilder.Append("<FieldRef Name='ID' />");
		stringBuilder.Append("<Values>");
		foreach (int id in ids)
		{
			stringBuilder.AppendFormat("<Value Type='Counter'>{0}</Value>", id.ToString(CultureInfo.InvariantCulture));
		}
		stringBuilder.Append("</Values>");
		stringBuilder.Append("</In>");
		stringBuilder.Append("</Where>");
		stringBuilder.Append("<OrderBy Override='TRUE'><FieldRef Name='ID' Ascending='TRUE' /></OrderBy>");
		sPQuery.Query = stringBuilder.ToString();
		return GetItems(sPQuery);
	}

	[ClientCallableMethod(Name = "GetItemById", CacheReturnValue = true, OperationType = OperationType.Read, ClientLibraryTargets = (ClientLibraryTargets.DotNetFramework | ClientLibraryTargets.Silverlight | ClientLibraryTargets.RESTful))]
	internal SPListItem GetItemById_Client(int id)
	{
		return GetItemById_Client(id, bDatesInUtc: true);
	}

	[SuppressPoundPercentUnsafeRef(new string[] { "42ccab00-b30b-40b8-a910-575fa64079d5" })]
	internal SPListItem GetItemById_Client(int id, bool bDatesInUtc)
	{
		return GetItemById(id.ToString(CultureInfo.InvariantCulture), id, null, cacheRowsetAndId: false, null, bDatesInUtc);
	}

	[ClientCallableExceptionConstraint(FixedId = "invalidformat", Condition = "sId is not a list item identifier, and the list is not an external list.", ErrorType = typeof(FormatException))]
	[ClientCallableExceptionConstraint(FixedId = "listitemnotfound", ErrorCode = -2130575338, Condition = "List item does not exist, and the list is an external list.", ErrorType = typeof(SPException))]
	[ClientCallableMethod(Name = "GetItemByStringId", CacheReturnValue = true, OperationType = OperationType.Read, Internal = true)]
	internal SPListItem GetItemByStringId_Client([ClientCallableConstraint(Type = ClientCallableConstraintType.NotEmpty)][ClientCallableConstraint(Type = ClientCallableConstraintType.NotNull)] string sId)
	{
		if (HasExternalDataSource)
		{
			SPListDataSource dataSource = DataSource;
			SPQuery trivialQueryExternalListUtc = SPQuery.TrivialQueryExternalListUtc;
			SPListItemCollection items = GetItems(trivialQueryExternalListUtc);
			return dataSource.GetListItemByBdcIdentity(items, sId);
		}
		int id = Convert.ToInt32(sId, CultureInfo.InvariantCulture);
		return GetItemById_Client(id);
	}

	public SPListItemCollection GetItems(SPView view)
	{
		if (view == null)
		{
			throw new ArgumentNullException("view");
		}
		SPFeatureUseProvider.LogFeatureUse("Content Management.Content.Lists.View.Items.Get");
		LogByTemplate(ListUsageKind.ItemsGet);
		SPListItemCollection sPListItemCollection = null;
		return new SPListItemCollection(this, new SPQuery(), view.InternalName);
	}

	public SPListItemCollection GetItems(SPQuery query, string viewName)
	{
		SPFeatureUseProvider.LogFeatureUse("Content Management.Content.Lists.View.Query.Items.Get");
		LogByTemplate(ListUsageKind.ItemsGet);
		query?.LogFeatureUse("Content Management.Content.Lists.View.Query.", ".Items.Get");
		SPListItemCollection sPListItemCollection = null;
		return new SPListItemCollection(this, query, viewName);
	}

	public SPListItem GetItemById(int id)
	{
		return GetItemById(id, (SPResourcePath)null, cacheRowsetAndId: false, (string)null);
	}

	public SPListItem GetItemByIdSelectedFields(int id, params string[] fields)
	{
		if (fields == null)
		{
			throw new ArgumentNullException("fields");
		}
		StringBuilder stringBuilder = new StringBuilder();
		foreach (string text in fields)
		{
			if (text != null)
			{
				stringBuilder.Append("<FieldRef Name=\"" + text + "\"/>");
			}
		}
		foreach (SPField field in Fields)
		{
			bool flag = false;
			foreach (string text2 in fields)
			{
				if (text2 == field.InternalName)
				{
					flag = true;
					break;
				}
			}
			if (!flag && field.MustFetchByDefault)
			{
				stringBuilder.Append("<FieldRef Name=\"");
				stringBuilder.Append(field.InternalName);
				stringBuilder.Append("\"/>");
			}
		}
		return GetItemById(id, (SPResourcePath)null, cacheRowsetAndId: false, stringBuilder.ToString());
	}

	public SPListItem GetItemByIdAllFields(int id)
	{
		return GetItemById(id, (SPResourcePath)null, cacheRowsetAndId: false, (string)null);
	}

	[ClientCallableMethod(IsBeta = true)]
	public void SetExemptFromBlockDownloadOfNonViewableFiles(bool value)
	{
		if (!SPTenantAdmin.IsCurrentUserTenantAdministrator())
		{
			ULS.SendTraceTag(22140945u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.High, "Unable to set ExemptFromBlockDownloadOfNonViewableFiles, caller is not a tenant administrator.");
			throw new UnauthorizedAccessException(SPResource.GetString("PolicyEnforcement_MustBeTenantAdmin"));
		}
		SPSecurity.RunWithElevatedPrivileges(delegate
		{
			ULS.SendTraceTag(22140946u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "Setting ExemptFromBlockDownloadOfNonViewableFiles. Value:'{0}'.", value);
			ExemptFromBlockDownloadOfNonViewableFiles = value;
		});
	}

	internal SPListItem GetItemById(int id, bool cacheRowsetAndId)
	{
		return GetItemById(id, (SPResourcePath)null, cacheRowsetAndId, (string)null);
	}

	[PoundPercentUnsafe(Message = "Use GetItemById(string strId,\r\n                                        int id,\r\n                                        SPResourcePath rootFolderPath,\r\n                                        bool cacheRowsetAndId,\r\n                                        string strViewFields,\r\n                                        bool bDatesInUtc,\r\n                                        bool? bExpandQuery) instead", ID = "d3b667de-ff8c-43e7-bec5-30981c5fde9c")]
	internal SPListItem GetItemById(int id, string strRootFolder, bool cacheRowsetAndId, string strViewFields)
	{
		return GetItemById(id.ToString(CultureInfo.InvariantCulture), id, strRootFolder, cacheRowsetAndId, strViewFields);
	}

	private SPListItem GetItemById(int id, SPResourcePath rootFolder, bool cacheRowsetAndId, string strViewFields)
	{
		return GetItemById(id.ToString(CultureInfo.InvariantCulture), id, rootFolder, cacheRowsetAndId, strViewFields, bDatesInUtc: false, null);
	}

	[PoundPercentUnsafe(Message = "Use GetItemById(string strId,\r\n                                        int id,\r\n                                        SPResourcePath rootFolderPath,\r\n                                        bool cacheRowsetAndId,\r\n                                        string strViewFields,\r\n                                        bool bDatesInUtc,\r\n                                        bool? bExpandQuery) instead", ID = "1a76abca-1adc-4cb2-a960-66b7cbe731c3")]
	internal SPListItem GetItemById(string strId, int id, string strRootFolder, bool cacheRowsetAndId, string strViewFields)
	{
		return GetItemById(strId, id, strRootFolder, cacheRowsetAndId, strViewFields, bDatesInUtc: false);
	}

	[PoundPercentUnsafe(Message = "Use GetItemById(string strId,\r\n                                        int id,\r\n                                        SPResourcePath rootFolderPath,\r\n                                        bool cacheRowsetAndId,\r\n                                        string strViewFields,\r\n                                        bool bDatesInUtc,\r\n                                        bool? bExpandQuery) instead", ID = "42ccab00-b30b-40b8-a910-575fa64079d5")]
	internal SPListItem GetItemById(string strId, int id, string strRootFolder, bool cacheRowsetAndId, string strViewFields, bool bDatesInUtc)
	{
		return GetItemById(strId, id, strRootFolder, cacheRowsetAndId, strViewFields, bDatesInUtc, null);
	}

	[PoundPercentUnsafe(Message = "Use GetItemById(string strId,\r\n                                        int id,\r\n                                        SPResourcePath rootFolderPath,\r\n                                        bool cacheRowsetAndId,\r\n                                        string strViewFields,\r\n                                        bool bDatesInUtc,\r\n                                        bool? bExpandQuery) instead", ID = "e18bdcf4-0a95-4854-92df-9fecc2a399f6")]
	internal SPListItem GetItemById(string strId, int id, string strRootFolder, bool cacheRowsetAndId, string strViewFields, bool bDatesInUtc, bool? bExpandQuery)
	{
		SPResourcePath rootFolderPath = (UseSPResourcePath ? SPResourcePath.FromNonCanonicalUrl(strRootFolder) : SPResourcePath.FromDecodedUrlUnsafe(strRootFolder));
		return GetItemById(strId, id, rootFolderPath, cacheRowsetAndId, strViewFields, bDatesInUtc, bExpandQuery);
	}

	internal SPListItem GetItemById(string strId, int id, SPResourcePath rootFolderPath, bool cacheRowsetAndId, string strViewFields, bool bDatesInUtc, bool? bExpandQuery, bool bRenderForDataView = false)
	{
		SPQuery sPQuery = new SPQuery();
		if (id < 0)
		{
			sPQuery.Query = "<Where><Eq><FieldRef Name=\"BdcIdentity\"></FieldRef><Value>" + strId + "</Value></Eq></Where>";
		}
		else
		{
			sPQuery.Query = "<Where><Eq><FieldRef Name=\"ID\"></FieldRef><Value Type=\"Integer\">" + strId + "</Value></Eq></Where>";
		}
		if (id >= 0)
		{
			sPQuery.SingleItemId = id;
		}
		sPQuery.QueryOpt = SPQuery.SPQueryOpt.ItemId;
		string text;
		if (SPResourcePath.IsNullOrEmpty(rootFolderPath) || rootFolderPath.DecodedUrl == "*")
		{
			text = "Scope=\"RecursiveAll\" ";
		}
		else
		{
			text = string.Empty;
			sPQuery.Folder = new SPFolder(ParentWeb, rootFolderPath, bServerRel: true, Guid.Empty);
		}
		sPQuery.ViewAttributes = text + "ModerationType=\"Moderator\"";
		sPQuery.MeetingInstanceId = -2;
		sPQuery.CacheRowsetAndId = cacheRowsetAndId;
		if (!bExpandQuery.HasValue)
		{
			if (SPRequestModule.IsCsomRestRequest(HttpContext.Current))
			{
				sPQuery.ExpandUserField = true;
				sPQuery.RenderForDataView = true;
			}
			else
			{
				sPQuery.ExpandUserField = false;
			}
		}
		else
		{
			sPQuery.ExpandUserField = bExpandQuery.Value;
		}
		if (!SPKillSwitch.IsActivated(s_guidGetItemWIthDataViewFlag, "9/22/2015", "IncludeDataViewFlag"))
		{
			sPQuery.RenderForDataView = bRenderForDataView;
		}
		sPQuery.ViewFields = strViewFields;
		sPQuery.DatesInUtc = bDatesInUtc;
		sPQuery.RowLimit = 1u;
		SPListItemCollection items = GetItems(sPQuery);
		if ((!SPContext.RenderingFromCurrentMetainfo || !SPContext.GettingItemFromCurrentContextItem) && items.Count == 0)
		{
			if (IsUserInformationList)
			{
				throw new ArgumentException(SPResource.GetString("CannotFindUser"));
			}
			throw new ArgumentException(SPResource.GetString("ItemGone"));
		}
		return items[0];
	}

	internal SPListItemCollection GetItemsByManyIds(List<int> itemIds, uint limit, bool cacheRowsetAndId, string folderPath = "")
	{
		string format = "<Value Type='Counter'>{0}</Value>";
		StringBuilder stringBuilder = new StringBuilder();
		foreach (int itemId in itemIds)
		{
			stringBuilder.AppendFormat(CultureInfo.InvariantCulture, format, new object[1] { itemId });
		}
		SPQuery sPQuery = new SPQuery();
		if (!SPKillSwitch.IsActivated(s_guidAddFolderPathParameter, "12/6/2017", "Allow get many items with folder path param") && !string.IsNullOrEmpty(folderPath))
		{
			sPQuery.Folder = ParentWeb.GetFolder(SPResourcePath.FromDecodedUrl(folderPath));
		}
		sPQuery.Query = "<Where><In><FieldRef Name='ID' /><Values>" + stringBuilder.ToString() + "</Values></In></Where>";
		sPQuery.QueryOpt = SPQuery.SPQueryOpt.ManyItemIds;
		sPQuery.RowLimit = limit;
		sPQuery.MeetingInstanceId = -2;
		sPQuery.CacheRowsetAndId = cacheRowsetAndId;
		return GetItems(sPQuery);
	}

	internal SPListItemCollection GetItemsByTitle(string title, uint limit)
	{
		return GetItemsByTitle(title, limit, (SPResourcePath)null, cacheRowsetAndId: false);
	}

	[PoundPercentUnsafe(Message = "Use GetItemsByTitle(string title, uint limit, SPResourcePath rootFolderPath, bool cacheRowsetAndId) instead", ID = "9ddd71f4-d06b-486c-9183-aba59a983352")]
	internal SPListItemCollection GetItemsByTitle(string title, uint limit, string strRootFolder, bool cacheRowsetAndId)
	{
		SPResourcePath rootFolderPath = (UseSPResourcePath ? SPResourcePath.FromNonCanonicalUrl(strRootFolder) : SPResourcePath.FromDecodedUrlUnsafe(strRootFolder));
		return GetItemsByTitle(title, limit, rootFolderPath, cacheRowsetAndId);
	}

	internal SPListItemCollection GetItemsByTitle(string title, uint limit, SPResourcePath rootFolderPath, bool cacheRowsetAndId)
	{
		SPQuery sPQuery = new SPQuery();
		sPQuery.Query = "<Where><Eq><FieldRef Name=\"Title\"></FieldRef><Value Type=\"Text\">" + SPHttpUtility.XmlValueEncode(title) + "</Value></Eq></Where>";
		sPQuery.RowLimit = limit;
		string text;
		if (SPResourcePath.IsNullOrEmpty(rootFolderPath) || rootFolderPath.DecodedUrl == "*")
		{
			text = "Scope=\"RecursiveAll\" ";
		}
		else
		{
			text = string.Empty;
			sPQuery.Folder = new SPFolder(ParentWeb, rootFolderPath, bServerRel: true, Guid.Empty);
		}
		sPQuery.ViewAttributes = text + "ModerationType=\"Moderator\"";
		sPQuery.MeetingInstanceId = -2;
		sPQuery.CacheRowsetAndId = cacheRowsetAndId;
		return GetItems(sPQuery);
	}

	[ClientCallableMethod(Name = "GetItemByUniqueId", CacheReturnValue = true, OperationType = OperationType.Read, ClientLibraryTargets = (ClientLibraryTargets.DotNetFramework | ClientLibraryTargets.Silverlight | ClientLibraryTargets.RESTful), IsBeta = true)]
	internal SPListItem GetItemByUniqueId_Client(Guid uniqueId)
	{
		return GetItemByUniqueId(uniqueId, null, bDatesInUtc: true);
	}

	public SPListItem GetItemByUniqueId(Guid uniqueId)
	{
		return GetItemByUniqueId(uniqueId, null, bDatesInUtc: false);
	}

	internal SPListItem GetItemByUniqueId(Guid uniqueId, string strViewFields)
	{
		return GetItemByUniqueId(uniqueId, strViewFields, bDatesInUtc: false);
	}

	internal SPListItem GetItemByUniqueId(Guid uniqueId, string strViewFields, bool bDatesInUtc)
	{
		return GetItemByUniqueId(uniqueId, strViewFields, bDatesInUtc, bExpandQuery: false);
	}

	internal SPListItem GetItemByUniqueId(Guid uniqueId, string strViewFields, bool bDatesInUtc, bool bExpandQuery)
	{
		return GetItemByUniqueId(uniqueId, strViewFields, bDatesInUtc, bExpandQuery, bExpandUserField: false);
	}

	internal SPListItem GetItemByUniqueId(Guid uniqueId, string strViewFields, bool bDatesInUtc, bool bExpandQuery, bool bExpandUserField)
	{
		return GetItemByUniqueId(uniqueId, strViewFields, bDatesInUtc, bExpandQuery, bExpandUserField, bViewFieldsOnly: false);
	}

	internal SPListItem GetItemByUniqueId(Guid uniqueId, string strViewFields, bool bDatesInUtc, bool bExpandQuery, bool bExpandUserField, bool bViewFieldsOnly)
	{
		SPQuery sPQuery = new SPQuery();
		sPQuery.Query = "<Where><Eq><FieldRef Name=\"UniqueId\"></FieldRef><Value Type=\"Guid\">" + uniqueId.ToString("B") + "</Value></Eq></Where>";
		sPQuery.ViewAttributes = "Scope=\"RecursiveAll\" ModerationType=\"Moderator\"";
		sPQuery.ViewFields = strViewFields;
		sPQuery.ViewFieldsOnly = bViewFieldsOnly;
		sPQuery.MeetingInstanceId = -2;
		sPQuery.QueryOpt = SPQuery.SPQueryOpt.UniqueId;
		sPQuery.RowLimit = 1u;
		sPQuery.DatesInUtc = bDatesInUtc;
		sPQuery.ExpandUserField = bExpandUserField;
		SPListItemCollection items = GetItems(sPQuery);
		if (items.Count == 0)
		{
			if (IsUserInformationList)
			{
				throw new ArgumentException(SPResource.GetString("CannotFindUser"));
			}
			throw new ArgumentException();
		}
		return items[0];
	}

	internal SPListItem Search_GetItemByUniqueId(Guid uniqueId, bool bSecurityOnly)
	{
		SPQuery sPQuery = new SPQuery();
		sPQuery.Query = "<Where><Eq><FieldRef Name=\"UniqueId\"></FieldRef><Value Type=\"Guid\">" + uniqueId.ToString("B") + "</Value></Eq></Where>";
		sPQuery.ViewAttributes = "Scope=\"RecursiveAll\" ModerationType=\"Moderator\"";
		sPQuery.ViewFields = string.Empty;
		if (bSecurityOnly)
		{
			sPQuery.ViewFields = "<FieldRef Name=\"ID\"/><FieldRef Name=\"ScopeId\" />";
		}
		sPQuery.MeetingInstanceId = -2;
		sPQuery.QueryOpt = SPQuery.SPQueryOpt.UniqueId | SPQuery.SPQueryOpt.SearchCrawl;
		sPQuery.RowLimit = 1u;
		sPQuery.DatesInUtc = true;
		sPQuery.IncludeAllUserPermissions = true;
		sPQuery.ExpandUserField = true;
		SPListItemCollection items = GetItems(sPQuery);
		if (items.Count == 0)
		{
			ULS.SendTraceTag(20325408u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.High, "Search_GetItemByUniqueId: Unable to find Item {0} in List {1}", uniqueId.ToString("B"), ID.ToString("B"));
			return null;
		}
		return items[0];
	}

	[ClientCallableMethod(OperationType = OperationType.Read)]
	public SPRelatedFieldCollection GetRelatedFields()
	{
		return GetRelatedFieldsCore(null);
	}

	public SPRelatedFieldCollection GetRelatedFields(SPRelationshipDeleteBehavior deleteBehavior)
	{
		return GetRelatedFieldsCore(deleteBehavior);
	}

	internal SPRelatedFieldCollection GetRelatedFieldsCore(SPRelationshipDeleteBehavior? deleteBehavior)
	{
		return new SPRelatedFieldCollection(this, deleteBehavior);
	}

	[ClientCallableMethod(Name = "GetRelatedFieldsExtendedData", ClientLibraryTargets = ClientLibraryTargets.JavaScript)]
	[SubsetCallableExcludeMember(SubsetCallableExcludeMemberType.UnsupportedSPType)]
	internal SPRelatedFieldExtendedDataCollection GetRelatedFieldsExtendedData_Client()
	{
		List<SPRelatedFieldExtendedData> list = new List<SPRelatedFieldExtendedData>();
		SPRelatedFieldCollection relatedFieldsCore = GetRelatedFieldsCore(null);
		if (relatedFieldsCore.Count > 0)
		{
			Microsoft.SharePoint.Utilities.SPUtility.BuildExtendedRelatedFieldsData(ParentWeb, list, relatedFieldsCore, bNeverAppendFieldTitle: false);
		}
		list.Sort(SPRelatedFieldExtendedData.ComparerInstance);
		return new SPRelatedFieldExtendedDataCollection(list);
	}

	[PoundPercentUnsafe("Use GetContentTypeIdByPath(SPResourcePath path) instead", "6e642b50-6fb4-42e2-97e2-8fe29aac76be")]
	public SPContentTypeId GetContentTypeIdByUrl(string url)
	{
		if (string.IsNullOrEmpty(url))
		{
			return SPBuiltInContentTypeId.RootOfList;
		}
		SPResourcePath path = SPResourcePath.FromNonCanonicalUrl(url);
		return GetContentTypeIdByPath(path);
	}

	public SPContentTypeId GetContentTypeIdByPath(SPResourcePath path)
	{
		//IL_005a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0060: Unknown result type (might be due to invalid IL or missing references)
		if (SPResourcePath.IsNullOrEmpty(path))
		{
			return SPBuiltInContentTypeId.RootOfList;
		}
		SPWeb web = Lists.Web;
		path = web.GetServerRelativeUrlFromUrl(path, includeQueryString: true, canonicalizeUrl: false);
		SPResourcePath serverRelativeUrlFromUrl = web.GetServerRelativeUrlFromUrl(RootFolderPath, includeQueryString: true, canonicalizeUrl: false);
		if (path.DecodedUrl.Equals(SPResourcePath.GetDecodedUrlOrDefault(serverRelativeUrlFromUrl), StringComparison.OrdinalIgnoreCase))
		{
			return SPBuiltInContentTypeId.RootOfList;
		}
		web.Request.GetFolderContentTypeId(SPResourcePath.ToStorePath(web.Path), SPResourcePath.ToStorePath(path), out var pvarContentTypeId);
		if (pvarContentTypeId == null)
		{
			return SPBuiltInContentTypeId.RootOfList;
		}
		return new SPContentTypeId((byte[])pvarContentTypeId);
	}

	internal static void SetServerVariables(SPWeb web, string url, string QueryString)
	{
		if (url == null || QueryString == null || !(QueryString != string.Empty))
		{
			return;
		}
		string text = QueryString;
		int num = 0;
		int num2 = 0;
		text = QueryString;
		while (num2 != -1)
		{
			num = text.IndexOf('=');
			num2 = text.IndexOf('&');
			if (num2 == 0)
			{
				text = text.Substring(num2 + 1);
				continue;
			}
			if ((num > num2 && num2 != -1) || num == num2)
			{
				web.Request.SetVar(url, HttpUtility.UrlDecode(text), "");
				text = text.Substring(num + 1);
				continue;
			}
			if (num2 == -1)
			{
				web.Request.SetVar(url, HttpUtility.UrlDecode(text.Substring(0, num)), HttpUtility.UrlDecode(text.Substring(num + 1)));
				continue;
			}
			if (num > 0)
			{
				web.Request.SetVar(url, HttpUtility.UrlDecode(text.Substring(0, num)), HttpUtility.UrlDecode(text.Substring(num + 1, num2 - (num + 1))));
			}
			text = text.Substring(num2 + 1);
		}
	}

	internal static void SetServerVariables(SPWeb web, string url, string QueryString, int filterFieldIndex)
	{
		if (url == null && string.IsNullOrEmpty(QueryString))
		{
			return;
		}
		Regex regex = new Regex("(?<key>(((?<base>Filter((Field)|(Value)))(?<index>[0-9]+))|([^=&]+)))(=(?<value>[^&]*))?&?", RegexOptions.ExplicitCapture | RegexOptions.CultureInvariant);
		MatchCollection matchCollection = regex.Matches(QueryString);
		int num = int.MaxValue;
		foreach (Match item in matchCollection)
		{
			num = Math.Min(num, int.Parse(item.Groups["index"].Value, CultureInfo.InvariantCulture));
		}
		int num2 = filterFieldIndex - num + 1;
		foreach (Match item2 in matchCollection)
		{
			string text = item2.Groups["key"].Value;
			if (string.IsNullOrEmpty(text))
			{
				continue;
			}
			string value = item2.Groups["base"].Value;
			if (!string.IsNullOrEmpty(value))
			{
				int result = 0;
				if (int.TryParse(item2.Groups["index"].Value, out result))
				{
					text = value + (result + num2).ToString(CultureInfo.InvariantCulture);
				}
			}
			web.Request.SetVar(url, HttpUtility.UrlDecode(text), HttpUtility.UrlDecode(item2.Groups["value"].Value));
		}
	}

	[PoundPercentUnsafe(ID = "750a295a-5c3f-49b6-a495-44b07d1a93df", AlternateNotImplemented = true)]
	internal bool SubsumedByListRootFolder(string strUrl)
	{
		bool result = false;
		if (!string.IsNullOrEmpty(strUrl))
		{
			string serverRelativeUrl = RootFolder.ServerRelativeUrl;
			if (Microsoft.SharePoint.Utilities.SPUtility.StsCompareStrings(strUrl, serverRelativeUrl) || Microsoft.SharePoint.Utilities.SPUtility.StsStartsWith(strUrl, serverRelativeUrl + "/"))
			{
				result = true;
			}
		}
		return result;
	}

	internal void SetViewRenderParametersFromUrl(SPWeb web, string currentUrl, NameValueCollection coll, HttpContext context, ref string instanceID, ref string selectedID, ref string filterString, ref string rootFolder, ref string folderCtId, ref string paged, ref string pagedPrev, ref StringBuilder pagingTokens)
	{
		StringBuilder stringBuilder = new StringBuilder();
		string[] allKeys = coll.AllKeys;
		folderCtId = null;
		rootFolder = null;
		for (int i = 0; i < allKeys.Length; i++)
		{
			if (string.IsNullOrEmpty(allKeys[i]))
			{
				continue;
			}
			string[] values = coll.GetValues(allKeys[i]);
			if (allKeys[i] == "SelectedID")
			{
				selectedID = values[0];
			}
			else if (allKeys[i] == "RootFolder")
			{
				rootFolder = ValidateRootFolder(values[0], web, this);
			}
			else if (allKeys[i] == "FolderCTID")
			{
				folderCtId = values[0];
				if (string.IsNullOrEmpty(folderCtId))
				{
					continue;
				}
			}
			else if (allKeys[i] == "Paged")
			{
				paged = values[0];
			}
			else if (allKeys[i] == "PagedPrev")
			{
				pagedPrev = values[0];
			}
			else if (allKeys[i].StartsWith("p_") || allKeys[i] == "PageFirstRow" || allKeys[i] == "PageLastRow")
			{
				if (pagingTokens == null)
				{
					pagingTokens = new StringBuilder();
				}
				pagingTokens.Append(allKeys[i]);
				pagingTokens.Append("=");
				pagingTokens.Append(values[0]);
				pagingTokens.Append("&");
			}
			else if (allKeys[i] == "InstanceID")
			{
				instanceID = values[0];
			}
			else if (allKeys[i].StartsWith("Filter") || allKeys[i].StartsWith("Sort"))
			{
				if (allKeys[i] != "Filter")
				{
					stringBuilder.Append(allKeys[i]);
					stringBuilder.Append("=");
					stringBuilder.Append(values[0]);
					stringBuilder.Append("&");
				}
			}
			else if (allKeys[i] == "ListViewPageUrl" && !SPSite.ValidateDomainCompatibility(SPAlternateUrl.ContextUri.AbsoluteUri, values[0]))
			{
				continue;
			}
			web.Request.SetVar(currentUrl, allKeys[i], values[0]);
		}
		filterString = stringBuilder.ToString();
		if (string.IsNullOrEmpty(rootFolder))
		{
			string value = SPRequestParameterUtility.GetValue<string>(context.Request, "InplRootFolder", SPRequestParameterSource.Form);
			if (value != null)
			{
				rootFolder = ValidateRootFolder(value, web, this);
			}
		}
	}

	internal void SetViewRenderQueryParameters(HttpContext context, string currentUrl, SPWeb web, string listName, string viewGuid, SPView designerView, bool gridView)
	{
		string instanceID = null;
		string selectedID = null;
		string filterString = null;
		string rootFolder = null;
		string folderCtId = null;
		string paged = null;
		string pagedPrev = null;
		StringBuilder pagingTokens = null;
		int lastFilterIndex = 0;
		SetViewRenderQueryParameters(context, currentUrl, web, listName, viewGuid, designerView, gridView, ref instanceID, ref selectedID, ref filterString, ref rootFolder, ref folderCtId, ref paged, ref pagedPrev, ref pagingTokens, ref lastFilterIndex);
	}

	internal void SetViewRenderQueryParameters(HttpContext context, string currentUrl, SPWeb web, string listName, string viewGuid, SPView designerView, bool gridview, ref string instanceID, ref string selectedID, ref string filterString, ref string rootFolder, ref string folderCtId, ref string paged, ref string pagedPrev, ref StringBuilder pagingTokens, ref int lastFilterIndex)
	{
		SPViewContext sPViewContext = null;
		if (!string.IsNullOrEmpty(viewGuid) && !string.IsNullOrEmpty(listName))
		{
			try
			{
				sPViewContext = SPContext.GetContext(context, new Guid(viewGuid), new Guid(listName), web).ViewContext;
			}
			catch (Exception)
			{
			}
		}
		if (sPViewContext == null)
		{
			sPViewContext = SPContext.Current.ViewContext;
		}
		if (gridview && viewGuid != null)
		{
			bool flag = false;
			if (this != null)
			{
				SPView sPView = null;
				sPView = ((designerView == null) ? GetView(viewGuid) : designerView);
				if (sPView != null)
				{
					string moderationType = sPView.ModerationType;
					flag = EnableModeration && (moderationType == null || moderationType.Length == 0);
				}
			}
			web.Request.SetVar(currentUrl, "GridView", "1");
			if (flag)
			{
				web.Request.SetVar(currentUrl, "ModListAllItemsView", "1");
			}
		}
		NameValueCollection queryString = context.Request.QueryString;
		string[] values = queryString.GetValues("View");
		string[] allKeys = queryString.AllKeys;
		string text = null;
		if (values != null && viewGuid != null && (values[0] == viewGuid || HttpUtility.UrlDecode(values[0]) == viewGuid))
		{
			SetViewRenderParametersFromUrl(web, currentUrl, queryString, context, ref instanceID, ref selectedID, ref filterString, ref rootFolder, ref folderCtId, ref paged, ref pagedPrev, ref pagingTokens);
			if (string.IsNullOrEmpty(sPViewContext.RootFolder))
			{
				sPViewContext.RootFolder = rootFolder;
			}
			if (string.IsNullOrEmpty(folderCtId) && ContentTypesEnabled)
			{
				folderCtId = sPViewContext.FolderContentTypeId.ToString();
				web.Request.SetVar(currentUrl, "FolderCTID", folderCtId);
			}
		}
		else
		{
			if (!gridview)
			{
				StringBuilder stringBuilder = new StringBuilder();
				if (filterString != null && filterString.Length > 0)
				{
					int num = filterString.LastIndexOf("FilterField");
					if (num >= 0)
					{
						int num2 = filterString.Substring(num).IndexOf('=');
						text = ((num2 <= 0) ? filterString.Substring(num) : filterString.Substring(num, num2));
					}
					stringBuilder.Append(filterString);
					stringBuilder.Append("&");
				}
				if (selectedID != null && selectedID.Length > 0)
				{
					stringBuilder.Append("SelectedID=");
					stringBuilder.Append(selectedID);
					stringBuilder.Append("&");
				}
				if (rootFolder != null && rootFolder.Length > 0)
				{
					stringBuilder.Append("RootFolder");
					stringBuilder.Append("=");
					stringBuilder.Append(rootFolder);
					stringBuilder.Append("&");
				}
				if (folderCtId != null && folderCtId.Length > 0)
				{
					stringBuilder.Append("FolderCTID");
					stringBuilder.Append("=");
					stringBuilder.Append(folderCtId);
					stringBuilder.Append("&");
				}
				SetServerVariables(web, currentUrl, stringBuilder.ToString());
			}
			if (values == null)
			{
				for (int i = 0; i < allKeys.Length; i++)
				{
					if (string.IsNullOrEmpty(allKeys[i]))
					{
						continue;
					}
					string[] values2 = queryString.GetValues(allKeys[i]);
					if (allKeys[i] == "RootFolder")
					{
						rootFolder = ValidateRootFolder(values2[0], web, this);
					}
					else if (allKeys[i] == "FolderCTID")
					{
						folderCtId = values2[0];
						if (string.IsNullOrEmpty(folderCtId))
						{
							continue;
						}
					}
					else if (allKeys[i] == "InstanceID")
					{
						instanceID = values2[0];
					}
					web.Request.SetVar(currentUrl, allKeys[i], values2[0]);
				}
				if (string.IsNullOrEmpty(sPViewContext.RootFolder))
				{
					sPViewContext.RootFolder = rootFolder;
				}
				if (string.IsNullOrEmpty(folderCtId) && ContentTypesEnabled)
				{
					folderCtId = sPViewContext.FolderContentTypeId.ToString();
					web.Request.SetVar(currentUrl, "FolderCTID", folderCtId);
				}
			}
			else
			{
				string[] values3 = queryString.GetValues("PageView");
				if (values3 != null && values3[0] != null)
				{
					web.Request.SetVar(currentUrl, "PageView", values3[0]);
				}
			}
		}
		if (text != null && !int.TryParse(text.Substring("FilterField".Length), out lastFilterIndex))
		{
			lastFilterIndex = 0;
		}
		if (values == null || values[0] == viewGuid || HttpUtility.UrlDecode(values[0]) == viewGuid)
		{
			string value = "CAML_";
			NameValueCollection form = context.Request.Form;
			string[] allKeys2 = form.AllKeys;
			for (int j = 0; j < allKeys2.Length; j++)
			{
				if (allKeys2[j] != null && allKeys2[j].StartsWith(value))
				{
					web.Request.SetVar(web.Url, allKeys2[j], form.GetValues(allKeys2[j])[0]);
				}
			}
		}
		if (!SPMeeting.IsMeetingWorkspaceWeb(web))
		{
			return;
		}
		web.MeetingInformation.InitInstanceInfo();
		if (string.IsNullOrEmpty(rootFolder))
		{
			rootFolder = web.MeetingInformation.GetListViewRootFolder(listName, null, instanceID);
		}
		if (rootFolder != null)
		{
			web.Request.SetVar(currentUrl, "RootFolder", rootFolder);
			if (HttpContext.Current != null)
			{
				HttpContext.Current.Items["mws-rootfolder-" + ID.ToString("D")] = rootFolder;
			}
		}
	}

	[PoundPercentUnsafe(AlternateNotImplemented = true, ID = "74a2dfbe-5400-4c61-8134-f2dc6259a10c")]
	private string ValidateRootFolder(string strRootFolder, SPWeb web, SPList list)
	{
		string serverRelativeUrlFromUrl = web.GetServerRelativeUrlFromUrl(list.RootFolderUrl);
		string text = null;
		try
		{
			text = web.GetServerRelativeUrlFromUrl(strRootFolder);
		}
		catch (UriFormatException)
		{
			text = null;
		}
		if ((text != null && text == serverRelativeUrlFromUrl) || !list.SubsumedByListRootFolder(text))
		{
			strRootFolder = null;
		}
		return strRootFolder;
	}

	[ClientCallable]
	internal string RenderExtendedListFormData([ClientCallableConstraint(Type = ClientCallableConstraintType.NotNull)] int itemId, [ClientCallableConstraint(Type = ClientCallableConstraintType.NotNull)] string formId, [ClientCallableConstraint(Type = ClientCallableConstraintType.NotNull)] int mode, SPRenderExtendedListFormDataOptions options, int cutoffVersion)
	{
		if (itemId <= 0)
		{
			throw new ArgumentException(SPResource.GetString(CultureInfo.CurrentUICulture, "RenderListFormInvalidItemId"));
		}
		if (mode < 1 || mode > 3)
		{
			throw new ArgumentException(SPResource.GetString(CultureInfo.CurrentUICulture, "RenderListFormInvalidControlMode"));
		}
		SPFeatureUseProvider.LogFeatureUse("Content Management.Content.Lists.Items.Id.Int32.Form.Format");
		SPContext context = SPContext.GetContext(HttpContext.Current, itemId, ID, ParentWeb);
		context.FormContext.SetFormMode((SPControlMode)mode, forceSettingFormMlode: true);
		ClientFormManager clientFormManager = new ClientFormManager(context, formId);
		context.FormContext.ClientFormManager = clientFormManager;
		CSRListFieldIterator cSRListFieldIterator = new CSRListFieldIterator();
		cSRListFieldIterator.ControlMode = (SPControlMode)mode;
		cSRListFieldIterator.ItemContext = context;
		bool flag = (options & SPRenderExtendedListFormDataOptions.ExcludeListSchema) == SPRenderExtendedListFormDataOptions.ExcludeListSchema;
		foreach (SPContentType contentType in ContentTypes)
		{
			foreach (SPField field in contentType.Fields)
			{
				if (cSRListFieldIterator.FieldEnabledForClientForm(field) || IsDocIdField(field))
				{
					clientFormManager.RegisterFormField(field, (SPControlMode)mode);
				}
			}
		}
		SPListItem listItem = context.ListItem;
		if (mode != 3)
		{
			List<string> list = new List<string>();
			list.Add("Author");
			list.Add("Editor");
			list.Add("Created");
			list.Add("Modified");
			List<string> list2 = list;
			if ((SPRenderExtendedListFormDataOptions.IncludeAttachments & options) == SPRenderExtendedListFormDataOptions.IncludeAttachments)
			{
				list2.Add("Attachments");
			}
			if (BaseType == SPBaseType.DocumentLibrary && ParentWeb.TenantTagPolicyEnabled)
			{
				list2.Add("_ComplianceTag");
				if (listItem.Fields.ContainsField("ComplianceAssetId"))
				{
					list2.Add("ComplianceAssetId");
				}
			}
			foreach (string item in list2)
			{
				SPField fieldByInternalName = listItem.Fields.GetFieldByInternalName(item, bThrowException: false);
				if (fieldByInternalName != null)
				{
					clientFormManager.RegisterFormField(fieldByInternalName, SPControlMode.Display);
				}
			}
		}
		clientFormManager.ListDataOnly = flag;
		Dictionary<string, object> allFormData = clientFormManager.AllFormData;
		if (!flag)
		{
			allFormData["JSLinks"] = clientFormManager.AllJSLinkFiles;
		}
		JavaScriptSerializer javaScriptSerializer = new JavaScriptSerializer();
		string text = javaScriptSerializer.Serialize(allFormData);
		if (SPContext.Current != null && (SPRenderExtendedListFormDataOptions.IncludeListViewData & options) == SPRenderExtendedListFormDataOptions.IncludeListViewData)
		{
			SPQuery sPQuery = new SPQuery();
			sPQuery.Query = "<Where><Eq><FieldRef Name=\"ID\"></FieldRef><Value Type=\"Integer\">" + context.ListItem.ID.ToString(CultureInfo.InvariantCulture) + "</Value></Eq></Where>";
			sPQuery.ViewAttributes = "Scope=\"RecursiveAll\"";
			StringBuilder stringBuilder = new StringBuilder();
			foreach (ClientFormManager.ClientFormFieldRegistrationInfo value in clientFormManager.RegisteredClientFields.Values)
			{
				stringBuilder.AppendFormat("<FieldRef Name=\"{0}\" />", value.Field.InternalName);
			}
			sPQuery.ViewFields += stringBuilder.ToString();
			string viewXml = sPQuery.ViewXml;
			stringBuilder.Clear();
			m_singleItemQueryItemId = itemId;
			int num = text.LastIndexOf("}", StringComparison.Ordinal);
			if (num > 0)
			{
				stringBuilder.Append(text.Substring(0, num));
			}
			else
			{
				stringBuilder.Append(text);
			}
			stringBuilder.Append(",\"Data\":");
			RequireFileRef = CanRenderNewExperience;
			stringBuilder.Append(RenderListData(viewXml));
			if (!SPKillSwitch.IsActivated(s_guidRenderAppendOnlyInfo, "07/08/2017", "Render Appendonly Field values.") && (SPRenderExtendedListFormDataOptions.IncludeAppendOnlyData & options) == SPRenderExtendedListFormDataOptions.IncludeAppendOnlyData && clientFormManager.RegisteredClientFields.Values != null)
			{
				foreach (ClientFormManager.ClientFormFieldRegistrationInfo value2 in clientFormManager.RegisteredClientFields.Values)
				{
					if (value2 != null && value2.Field is SPFieldMultiLineText { AppendOnly: not false } sPFieldMultiLineText)
					{
						RenderAppendOnlyField(context, sPFieldMultiLineText, listItem, stringBuilder, cutoffVersion);
					}
				}
			}
			stringBuilder.Append("}");
			text = stringBuilder.ToString();
		}
		return text;
	}

	private void RenderAppendOnlyField(SPContext itemContext, SPFieldMultiLineText field, SPListItem item, StringBuilder sb, int cutoffVersion)
	{
		if (item == null || item.IsNew)
		{
			return;
		}
		if (cutoffVersion <= 0)
		{
			cutoffVersion = (itemContext.IsCurrentItemVersion ? int.MaxValue : itemContext.ItemVersion);
		}
		SPListItemVersionCollection versions = item.Versions;
		if (versions == null)
		{
			return;
		}
		JavaScriptSerializer javaScriptSerializer = new JavaScriptSerializer();
		List<Dictionary<string, object>> list = new List<Dictionary<string, object>>();
		foreach (SPListItemVersion item2 in versions)
		{
			if (item2.VersionId <= cutoffVersion)
			{
				Dictionary<string, object> dictionary = new Dictionary<string, object>();
				dictionary["value"] = field.GetFieldValueAsHtml(item2[field.InternalName]);
				dictionary["versionId"] = item2.VersionId;
				dictionary["createdEmail"] = item2.CreatedBy.Email;
				dictionary["createdTitle"] = item2.CreatedBy.Title;
				dictionary["createdId"] = item2.CreatedBy.LookupId;
				dictionary["createdTime"] = item2.Created;
				list.Add(dictionary);
			}
		}
		if (list.Count > 0)
		{
			sb.Append(",\"");
			sb.Append(field.InternalName);
			sb.Append("\":");
			sb.Append(javaScriptSerializer.Serialize(list));
		}
	}

	private bool SetupRibbonCustomActionProperteis(SPCustomActionElement ca)
	{
		XmlDocument xmlDocument = new XmlDocument();
		try
		{
			using XmlTextReader xmlTextReader = new XmlTextReader(new StringReader(ca.CommandUIExtension));
			xmlTextReader.DtdProcessing = DtdProcessing.Prohibit;
			xmlDocument.Load(xmlTextReader);
		}
		catch (Exception ex)
		{
			ULS.SendTraceTag(18686108u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "Ribbon CustomAction CommandUiExtension Value is not valid: {0} ", ex.Message);
			return false;
		}
		XmlNamespaceManager xmlNamespaceManager = new XmlNamespaceManager(new NameTable());
		xmlNamespaceManager.AddNamespace("wss", "http://schemas.microsoft.com/sharepoint/");
		XmlNode xmlNode = xmlDocument.SelectSingleNode("//wss:CommandUIHandlers//wss:CommandUIHandler", xmlNamespaceManager);
		XmlNode xmlNode2 = xmlDocument.SelectSingleNode("//wss:CommandUIDefinitions//wss:CommandUIDefinition/wss:Button", xmlNamespaceManager);
		if (xmlNode != null)
		{
			XmlAttributeCollection attributes = xmlNode.Attributes;
			XmlAttribute xmlAttribute = (XmlAttribute)attributes.GetNamedItem("CommandAction");
			if (xmlAttribute != null)
			{
				string value = xmlAttribute.Value;
				if (!string.IsNullOrEmpty(value))
				{
					if (value.StartsWith("javascript:", StringComparison.Ordinal))
					{
						xmlAttribute.Value = SPCustomActionElement.ReplaceUrlTokens(value, ParentWeb, this, null, bClientRender: true);
					}
					else
					{
						xmlAttribute.Value = SPCustomActionElement.ServerRelativeUrlFromTokenizedUrl(value, ParentWeb, this, null, bClientRender: true);
					}
					ca.UrlAction = xmlAttribute.Value;
				}
			}
			xmlAttribute = (XmlAttribute)attributes.GetNamedItem("EnabledScript");
			if (xmlAttribute != null)
			{
				ca.EnabledScript = xmlAttribute.Value;
			}
		}
		if (xmlNode2 != null)
		{
			XmlAttributeCollection attributes2 = xmlNode2.Attributes;
			XmlAttribute xmlAttribute2 = (XmlAttribute)attributes2.GetNamedItem("ToolTipTitle");
			if (xmlAttribute2 != null)
			{
				ca.Title = xmlAttribute2.Value;
			}
		}
		return true;
	}

	private bool ExcludeCustomAction(SPCustomActionElement customAction)
	{
		if (customAction == null || customAction.Id == "FollowDocOnECB" || customAction.Id == "Ribbon.Documents.Share.Follow")
		{
			return true;
		}
		if (customAction != null)
		{
			_ = customAction.ClientSideComponentId;
			if (customAction.ClientSideComponentId != Guid.Empty && customAction.Location != null && !customAction.Location.StartsWith("ClientSideExtension."))
			{
				return true;
			}
		}
		return false;
	}

	internal SPCustomActionElementCollection GetClientSideExtensionCustomActions(SPElementProvider elementProvider = null)
	{
		bool flag = !SPKillSwitch.IsActivated(SPClientSideFrameworkFlights.ClientSideExtensionTenantCheckKillSwitch, "05/17/2017", "Enable client side extensions via dev tenant") && ((SPContext.Current != null && VariantConfiguration.IsExpFeatureToggleEnabled(SPContext.Current, ExpFeatureId.CustomActionsInListNext)) || SPClientSideFrameworkFlights.IsTenantDevSite());
		SPCustomActionElementCollection sPCustomActionElementCollection = new SPCustomActionElementCollection();
		List<SPCustomActionElement> list = new List<SPCustomActionElement>();
		if (flag)
		{
			if (elementProvider == null)
			{
				elementProvider = SPElementProvider.GetAvailableProvider();
			}
			List<SPCustomActionElement> collection = elementProvider.QueryForCustomActions(ParentWeb, this, null, "ClientSideExtension.ListViewCommandSet.ContextMenu", null);
			list.AddRange(collection);
			List<SPCustomActionElement> collection2 = elementProvider.QueryForCustomActions(ParentWeb, this, null, "ClientSideExtension.ListViewCommandSet.CommandBar", null);
			list.AddRange(collection2);
			List<SPCustomActionElement> collection3 = elementProvider.QueryForCustomActions(ParentWeb, this, null, "ClientSideExtension.ListViewCommandSet", null);
			list.AddRange(collection3);
		}
		foreach (SPCustomActionElement item in list)
		{
			Guid result = Guid.Empty;
			int result2 = 0;
			if (item.RegistrationType != "List")
			{
				ULS.SendTraceTag(22951168u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "Skip client side custom action '{0}' because the registration type {1} is not List", item.Title, item.RegistrationType);
				continue;
			}
			SPUser currentUser = SPContext.Current.Web.CurrentUser;
			if (item.RequireSiteAdministrator)
			{
				if (currentUser == null || !currentUser.IsSiteAuditor)
				{
					ULS.SendTraceTag(22951169u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "Skip client side custom action '{0}' because it requires the user to be site admin", item.Title);
					continue;
				}
			}
			else if (item.Rights != SPBasePermissions.EmptyMask && !DoesUserHavePermissions(item.Rights))
			{
				ULS.SendTraceTag(22951170u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "Skip client side custom action '{0}' because user doesn't have the required rights: {1}", item.Title, item.Rights.ToString());
				continue;
			}
			if (string.IsNullOrWhiteSpace(item.RegistrationId))
			{
				sPCustomActionElementCollection.Add(item);
				continue;
			}
			if (Guid.TryParse(item.RegistrationId, out result) && ID == result)
			{
				sPCustomActionElementCollection.Add(item);
				continue;
			}
			if (int.TryParse(item.RegistrationId, out result2) && Convert.ToInt32(BaseTemplate, CultureInfo.InvariantCulture) == result2)
			{
				sPCustomActionElementCollection.Add(item);
				continue;
			}
			ULS.SendTraceTag(22951171u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "Skip client side custom action '{0}' because it was not registered for current context with RegistrationId: {1}", item.Title, item.RegistrationId);
		}
		return sPCustomActionElementCollection;
	}

	[ClientCallable]
	public string RenderListFormData([ClientCallableConstraint(Type = ClientCallableConstraintType.NotNull)] int itemId, [ClientCallableConstraint(Type = ClientCallableConstraintType.NotNull)] string formId, [ClientCallableConstraint(Type = ClientCallableConstraintType.NotNull)] int mode)
	{
		return RenderExtendedListFormData(itemId, formId, mode, SPRenderExtendedListFormDataOptions.IncludeAttachments, 0);
	}

	[ClientCallable]
	public string RenderListData([ClientCallableConstraint(Type = ClientCallableConstraintType.NotNull)] string viewXml)
	{
		SPFeatureUseProvider.LogFeatureUse("Content Management.Content.Lists.Query.Items.Json.Format");
		XmlDocument xmlDocument = new XmlDocument();
		using (XmlTextReader xmlTextReader = new XmlTextReader(new StringReader(viewXml)))
		{
			xmlTextReader.DtdProcessing = DtdProcessing.Prohibit;
			xmlDocument.Load(xmlTextReader);
		}
		SPView sPView = new SPView(this, xmlDocument);
		sPView.JSLinkInternal = "clienttemplates.js";
		return RenderListData(viewXml, sPView);
	}

	internal static void WriteJSONKeyValuePair(TextWriter writer, string key)
	{
		writer.Write("\"{0}\":null,", key);
	}

	internal static void WriteJSONKeyValuePair(TextWriter writer, string key, long value)
	{
		writer.Write("\"{0}\":{1},", key, value);
	}

	internal static void WriteJSONKeyValuePair(TextWriter writer, string key, bool value, bool omitTrailingComma = false)
	{
		writer.Write("\"{0}\":{1}", key, value ? "true" : "false");
		if (!omitTrailingComma)
		{
			writer.Write(",");
		}
	}

	internal static void WriteJSONKeyValuePair(TextWriter writer, string key, string value, bool omitQuotes = false, bool omitTrailingComma = false)
	{
		if (omitQuotes)
		{
			writer.Write("\"{0}\":{1}", key, value);
		}
		else
		{
			writer.Write("\"{0}\":\"{1}\"", key, HttpUtility.JavaScriptStringEncode(value));
		}
		if (!omitTrailingComma)
		{
			writer.Write(",");
		}
	}

	[PoundPercentUnsafe(ID = "df0079e9-991c-4656-b1b8-281f24ca6e45", AlternateNotImplemented = true)]
	private string ComputeTemplateUrl(string templateUrl, string contentTypeId, out string strOpenApp)
	{
		string text = templateUrl;
		string text2 = ParentWebUrl;
		strOpenApp = string.Empty;
		if (!text2.EndsWith("/", StringComparison.Ordinal))
		{
			text2 += "/";
		}
		string text3 = text2 + Microsoft.SharePoint.Utilities.SPUtility.ContextLayoutsFolder + "/";
		if (templateUrl.EndsWith("/Forms/_basicpage.htm", StringComparison.Ordinal))
		{
			text = text3 + "bpcf.aspx?List=" + IdForUrlKeyValue;
		}
		else if (templateUrl.EndsWith("/Forms/_webpartpage.htm", StringComparison.Ordinal))
		{
			text = text3 + "spcf.aspx?List=" + IdForUrlKeyValue;
		}
		else if (templateUrl.Length > "/_layouts/".Length + ".aspx".Length && templateUrl.StartsWith("/_layouts/", StringComparison.OrdinalIgnoreCase) && (templateUrl.EndsWith(".aspx", StringComparison.OrdinalIgnoreCase) || templateUrl.IndexOf(".aspx?", StringComparison.OrdinalIgnoreCase) >= 0))
		{
			string text4 = "?";
			if (!templateUrl.EndsWith(".aspx", StringComparison.OrdinalIgnoreCase))
			{
				text4 = "&";
			}
			int length = NewMenu.s_LayoutsFolderRegex.Match(templateUrl).Length;
			string text5 = templateUrl.Substring(length);
			string text6 = SPHttpUtility.UrlKeyValueEncode(RootFolderUrl);
			text = text3 + text5 + text4 + "List=" + IdForUrlKeyValue + "&RootFolder=" + text6 + "&ContentTypeId=" + contentTypeId;
		}
		else
		{
			if (templateUrl.StartsWith("/", StringComparison.Ordinal))
			{
				templateUrl = ParentWeb.Site.MakeFullUrl(templateUrl);
			}
			if (!SPKillSwitch.IsActivated(s_guidSupportXLTXTemplateContentType, "03/14/2017", "Fix contentType template url for xltx template"))
			{
				bool flag = DefaultItemOpen == DefaultItemOpen.PreferClient;
				text = Microsoft.SharePoint.Utilities.SPUtility.MapToServerFileRedirect(ParentWeb, templateUrl, "", 1);
				if (string.IsNullOrEmpty(text))
				{
					text = Microsoft.SharePoint.Utilities.SPUtility.MapToServerFileRedirect(ParentWeb, templateUrl, "");
					if (string.IsNullOrEmpty(text))
					{
						text = templateUrl;
						flag = true;
					}
				}
				if (flag)
				{
					Microsoft.SharePoint.Utilities.SPUtility.GetIconAndControl(ParentWeb, templateUrl, string.Empty, IconSize.Size16, out var _, out var _, out strOpenApp);
				}
			}
			else
			{
				if (DefaultItemOpen == DefaultItemOpen.PreferClient)
				{
					Microsoft.SharePoint.Utilities.SPUtility.GetIconAndControl(ParentWeb, templateUrl, string.Empty, IconSize.Size16, out var _, out var _, out strOpenApp);
				}
				text = Microsoft.SharePoint.Utilities.SPUtility.MapToServerFileRedirect(ParentWeb, templateUrl, "", 1);
				if (string.IsNullOrEmpty(text))
				{
					text = Microsoft.SharePoint.Utilities.SPUtility.MapToServerFileRedirect(ParentWeb, templateUrl, "");
				}
			}
		}
		return text;
	}

	private static bool IsDocIdField(SPField field)
	{
		if (SPKillSwitch.IsActivated(s_CheckDocIDFieldKillSwitch, "02/10/2018", "CheckDocIDFieldKillSwitch"))
		{
			return false;
		}
		return field.InternalName == "_dlc_DocIdUrl";
	}

	[SubsetCallableExcludeMember(SubsetCallableExcludeMemberType.PerSpec)]
	public IEnumerable<SPField> GetFieldsForClientForms(SPContentType contentType, SPControlMode mode)
	{
		SPContext context = SPContext.GetContext(HttpContext.Current, -1, ID, ParentWeb);
		context.FormContext.SetFormMode(mode, forceSettingFormMlode: true);
		CSRListFieldIterator cSRListFieldIterator = new CSRListFieldIterator();
		cSRListFieldIterator.ControlMode = mode;
		cSRListFieldIterator.ItemContext = context;
		List<SPField> list = new List<SPField>();
		foreach (SPField field in contentType.Fields)
		{
			if (cSRListFieldIterator.FieldEnabledForClientForm(field) || IsDocIdField(field))
			{
				list.Add(field);
			}
		}
		return list;
	}

	private Dictionary<string, object>[] GetFieldDataForClientForms(SPContentType contentType, SPControlMode mode)
	{
		SPContext context = SPContext.GetContext(HttpContext.Current, -1, ID, ParentWeb);
		context.FormContext.SetFormMode(mode, forceSettingFormMlode: true);
		CSRListFieldIterator cSRListFieldIterator = new CSRListFieldIterator();
		cSRListFieldIterator.ControlMode = mode;
		cSRListFieldIterator.ItemContext = context;
		List<Dictionary<string, object>> list = new List<Dictionary<string, object>>();
		SPFeature sPFeature = null;
		if (!SPKillSwitch.IsActivated(s_CheckDocIDFieldKillSwitch, "03/10/2018", "CheckDocIDFieldKillSwitch"))
		{
			sPFeature = ParentWeb.Site.Features[XsltListViewWebPart.s_guidDocIdFeatureGuid];
		}
		foreach (SPField field in contentType.Fields)
		{
			if (cSRListFieldIterator.FieldEnabledForClientForm(field) || (sPFeature != null && IsDocIdField(field)))
			{
				list.Add(field.GetJsonClientFormFieldSchema(mode));
			}
		}
		try
		{
			if (list.FindIndex((Dictionary<string, object> dict) => string.CompareOrdinal(dict["Name"].ToString(), "Attachments") == 0) <= 0)
			{
				SPField fieldByInternalName = Fields.GetFieldByInternalName("Attachments");
				if (fieldByInternalName != null)
				{
					list.Add(fieldByInternalName.GetJsonClientFormFieldSchema(mode));
				}
			}
		}
		catch (ArgumentException ex)
		{
			ULS.SendTraceTag(17621845u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.VerboseEx, "Error when getting Attachments field schema in List {0}: {1}", Title, ex);
		}
		return list.ToArray();
	}

	private Dictionary<string, object> GetFieldDataForClientForms(IList<SPContentType> contentTypes, SPControlMode mode)
	{
		Dictionary<string, object> dictionary = new Dictionary<string, object>();
		foreach (SPContentType contentType in contentTypes)
		{
			dictionary.Add(contentType.Name, GetFieldDataForClientForms(contentType, mode));
		}
		return dictionary;
	}

	private string GetFieldDataForClientForms(IList<SPContentType> contentTypes, SPControlMode[] modes)
	{
		JavaScriptSerializer javaScriptSerializer = new JavaScriptSerializer();
		javaScriptSerializer.MaxJsonLength = MaxJsonLength;
		Dictionary<string, object> dictionary = new Dictionary<string, object>();
		foreach (SPControlMode sPControlMode in modes)
		{
			dictionary.Add(sPControlMode.ToString(), GetFieldDataForClientForms(contentTypes, sPControlMode));
		}
		return javaScriptSerializer.Serialize(dictionary);
	}

	private string GetContentTypeIdToNameMapForClientForm(IList<SPContentType> contentTypes)
	{
		JavaScriptSerializer javaScriptSerializer = new JavaScriptSerializer();
		Dictionary<string, string> dictionary = new Dictionary<string, string>();
		foreach (SPContentType item in DefaultContentTypeOrder)
		{
			dictionary.Add(item.Id.ToString(), item.Name);
		}
		return javaScriptSerializer.Serialize(dictionary);
	}

	private void WriteRenderModesFromContentTypes(TextWriter writer, IList<SPContentType> contentTypes)
	{
		SPControlMode[] array = new SPControlMode[3]
		{
			SPControlMode.New,
			SPControlMode.Edit,
			SPControlMode.Display
		};
		JavaScriptSerializer javaScriptSerializer = new JavaScriptSerializer();
		Dictionary<string, object> dictionary = new Dictionary<string, object>();
		IPowerAppsFormInfo powerAppsFormData = SPFormsCustomization.GetPowerAppsFormData(this, noThrow: true);
		bool flag = SPFormsSettings.HasPowerAppsFormActivated(this);
		Dictionary<string, SPFile.ListPageRenderType> dictionary2 = new Dictionary<string, SPFile.ListPageRenderType>();
		foreach (SPContentType contentType in contentTypes)
		{
			Dictionary<string, object> dictionary3 = new Dictionary<string, object>();
			SPControlMode[] array2 = array;
			foreach (SPControlMode sPControlMode in array2)
			{
				PAGETYPE pageType = PAGETYPE.PAGE_INVALID;
				string text = string.Empty;
				switch (sPControlMode)
				{
				case SPControlMode.New:
					pageType = PAGETYPE.PAGE_NEWFORM;
					text = DefaultNewFormUrl;
					break;
				case SPControlMode.Edit:
					pageType = PAGETYPE.PAGE_EDITFORM;
					text = DefaultEditFormUrl;
					break;
				case SPControlMode.Display:
					pageType = PAGETYPE.PAGE_DISPLAYFORM;
					text = DefaultDisplayFormUrl;
					break;
				}
				SPFormRenderMode value = SPFormRenderMode.Classic;
				string value2 = ListFormWebPart.ComputeServerRelativePageUrl(pageType, contentType, this);
				if (string.IsNullOrEmpty(value2))
				{
					try
					{
						SPFile.ListPageRenderType listPageRenderType;
						if (!SPKillSwitch.IsActivated(s_PageRenderTypeCacheKillSwitch, "12/28/2017", "PageRenderTypeCacheKillSwitch"))
						{
							if (dictionary2.ContainsKey(text))
							{
								listPageRenderType = dictionary2[text];
							}
							else
							{
								SPFile file = ParentWeb.GetFile(text);
								listPageRenderType = (dictionary2[text] = file.PageRenderType);
							}
						}
						else
						{
							SPFile file2 = ParentWeb.GetFile(text);
							listPageRenderType = file2.PageRenderType;
						}
						value = (flag ? SPFormRenderMode.PowerApps : ((listPageRenderType != SPFile.ListPageRenderType.Modern) ? SPFormRenderMode.Classic : SPFormRenderMode.Modern));
					}
					catch (Exception arg)
					{
						ULS.SendTraceTag(21629153u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Unexpected, $"SPList.GetRenderModesFromContentTypes: Error when trying to get {sPControlMode} form file or render type from url {text}. Exception: {arg}");
					}
				}
				else
				{
					value = ((!flag) ? SPFormRenderMode.Customized : SPFormRenderMode.PowerApps);
				}
				dictionary3.Add(sPControlMode.ToString(), new Dictionary<string, int> { 
				{
					"RenderType",
					(int)value
				} });
			}
			dictionary.Add(contentType.Name, dictionary3);
		}
		writer.Write(", \"FormRenderModes\": ");
		writer.Write(javaScriptSerializer.Serialize(dictionary));
		if (powerAppsFormData != null)
		{
			writer.Write(", \"AppId\": ");
			writer.Write(javaScriptSerializer.Serialize(powerAppsFormData.AppId));
			writer.Write(", \"AppRenderInfo\": ");
			writer.Write(javaScriptSerializer.Serialize(powerAppsFormData.AppRenderInfo));
			if (!SPKillSwitch.IsActivated(PowerAppsFormsAdditionalData, "11/28/2017", "Support passing of additional app data from PowerApps service") && powerAppsFormData.AdditionalData != null)
			{
				writer.Write(", \"AppAdditionalData\": ");
				writer.Write(javaScriptSerializer.Serialize(powerAppsFormData.AdditionalData));
			}
		}
	}

	internal void RenderClientFormSchema(TextWriter writer)
	{
		writer.Write("\"ClientForms\": ");
		writer.Write(GetFieldDataForClientForms(DefaultContentTypeOrder, new SPControlMode[2]
		{
			SPControlMode.New,
			SPControlMode.Edit
		}));
		writer.Write(", \"ContentTypeIdToNameMap\": ");
		writer.Write(GetContentTypeIdToNameMapForClientForm(DefaultContentTypeOrder));
		RenderEnableAttachments(writer, needStartComma: true, needEndComma: false);
		WriteRenderModesFromContentTypes(writer, DefaultContentTypeOrder);
	}

	private void RenderEnableAttachments(TextWriter writer, bool needStartComma, bool needEndComma)
	{
		if (!SPKillSwitch.IsActivated(s_guidReturnEnableAttachments, "010/10/2016", "Client form return EnableContentTypes") && EnableAttachments)
		{
			if (needStartComma)
			{
				writer.Write(", ");
			}
			writer.Write("\"EnableAttachments\": \"true\"");
			if (needEndComma)
			{
				writer.Write(",");
			}
		}
	}

	internal void RenderSpotlightInfo(TextWriter writer, SPView view, int folderId)
	{
		writer.Write("\"SpotlightInfo\": {");
		string text = (SPKillSwitch.IsActivated(useDefaultViewSpotlightInfoGuid, "06/09/2016", "useDefaultViewSpotlightInfo") ? view.SpotlightInfo : ((view.ExistsInDatabase || DefaultView == null) ? view.SpotlightInfo : DefaultView.SpotlightInfo));
		if (!string.IsNullOrWhiteSpace(text) && SPContext.Current != null)
		{
			bool flag = false;
			if (!SPKillSwitch.IsActivated(SpotlightUtility.SpotlightMethodsHandleCategoriesGuid, "11/4/2016", "SpotlightMethodsHandleCategories") && SpotlightUtility.IsViewRecursive(view))
			{
				flag = true;
			}
			List<int> list = SpotlightUtility.ParseSpotlightFolderItemIds(text, folderId, flag);
			if (list != null && list.Count > 0)
			{
				int num = (SPKillSwitch.IsActivated(useDefaultViewSpotlightInfoGuid, "06/09/2016", "useDefaultViewSpotlightInfo") ? 3 : list.Count);
				writer.Write("\"Items\": ");
				string prefix = "<View><Query><OrderBy><FieldRef Name=\"Modified\" Ascending=\"false\"></FieldRef></OrderBy><Where><In><FieldRef Name=\"ID\" /><Values>";
				if (flag)
				{
					prefix = "<View Scope=\"RecursiveAll\"><Query><OrderBy><FieldRef Name=\"Modified\" Ascending=\"false\"></FieldRef></OrderBy><Where><In><FieldRef Name=\"ID\" /><Values>";
				}
				string viewXml = SpotlightUtility.GenerateSpotlightQueryViewXml(list, prefix, string.Format(CultureInfo.InvariantCulture, "</Values></In></Where></Query><ViewFields><FieldRef Name=\"FSObjType\"/><FieldRef Name=\"LinkFilename\"/><FieldRef Name=\"Modified\"/><FieldRef Name=\"Editor\"/><FieldRef Name=\"FileSizeDisplay\"/><FieldRef Name=\"SharedWith\"/><FieldRef Name=\"_ip_UnifiedCompliancePolicyUIAction\"/><FieldRef Name=\"ItemChildCount\"/><FieldRef Name=\"FolderChildCount\"/></ViewFields><RowLimit Paged=\"TRUE\">{0}</RowLimit></View>", new object[1] { num }));
				SPWeb web = Lists.Web;
				XsltListViewWebPart xsltListViewWebPart = InstantiateViewWithProperty(view, web, viewXml, RequireFileRef);
				xsltListViewWebPart.ClientRender = true;
				xsltListViewWebPart.RenderDataFromDataSource = true;
				xsltListViewWebPart.ecbmode = false;
				xsltListViewWebPart.RenderListDataParameters = null;
				string queryStringRootFolderUrl = SPContext.Current.QueryStringRootFolderUrl;
				if (!string.IsNullOrEmpty(queryStringRootFolderUrl))
				{
					xsltListViewWebPart.ParameterValues.Set("RootFolder", queryStringRootFolderUrl);
				}
				RenderListDataPrivate(xsltListViewWebPart, view, writer);
				writer.Write(", \"Order\": [");
				writer.Write(string.Join(",", list));
				writer.Write("] ");
			}
			else
			{
				writer.Write("\"Items\": {}, \"Order\": []");
			}
		}
		else
		{
			writer.Write("\"Items\": {}, \"Order\": []");
		}
		writer.Write("}");
	}

	[SuppressPoundPercentUnsafeRef(new string[] { "f155af96-da33-4593-a79f-2c195804f152" })]
	internal void RenderViewMetadata(TextWriter writer, SPView view)
	{
		writer.Write("\"ViewMetadata\":{");
		WriteJSONKeyValuePair(writer, "Id", view.ID.ToString());
		WriteJSONKeyValuePair(writer, "ListViewXml", view.ListViewXml);
		WriteJSONKeyValuePair(writer, "Paged", view.Paged);
		WriteJSONKeyValuePair(writer, "RowLimit", view.RowLimit);
		WriteJSONKeyValuePair(writer, "ServerRelativeUrl", view.ServerRelativeUrl);
		WriteJSONKeyValuePair(writer, "Title", view.Title);
		if (!string.IsNullOrEmpty(view.Aggregations))
		{
			WriteJSONKeyValuePair(writer, "Aggregations", view.Aggregations);
			WriteJSONKeyValuePair(writer, "AggregationsStatus", view.AggregationsStatus);
		}
		if (view.DefaultView)
		{
			WriteJSONKeyValuePair(writer, "DefaultView", view.DefaultView);
		}
		if (view.EditorModified)
		{
			WriteJSONKeyValuePair(writer, "EditorModified", view.EditorModified);
		}
		if (view.Hidden)
		{
			WriteJSONKeyValuePair(writer, "Hidden", view.Hidden);
		}
		if (view.PersonalView)
		{
			WriteJSONKeyValuePair(writer, "PersonalView", view.PersonalView);
		}
		if (view.Scope != SPViewScope.Default)
		{
			WriteJSONKeyValuePair(writer, "Scope", (long)view.Scope);
		}
		WriteJSONKeyValuePair(writer, "TabularView", view.TabularView);
		WriteJSONKeyValuePair(writer, "ViewType", view.Type, omitQuotes: false, omitTrailingComma: true);
		writer.Write("}");
	}

	internal void RenderListContextInfo(TextWriter writer, SPView view, SPRenderListDataParameters parameters, SPRenderListDataOverrideParameters overrideParameters, bool writeListData, bool writeListSchema, bool writeListContentType, bool writeClientFormSchema, bool writeNavigation, bool writeViewMetadata, bool writePageConctextInfo)
	{
		RenderListContextInfo(writer, view, parameters, overrideParameters, writeListData, writeListSchema, writeListContentType, writeClientFormSchema, writeNavigation, writeViewMetadata, writePageConctextInfo, writeClientSideComponentManifest: false);
	}

	private Tuple<string, string> GenerateContentRequiredFields(SPContentType ct)
	{
		List<string> list = new List<string>();
		List<bool> list2 = new List<bool>();
		foreach (SPFieldLink fieldLink in ct.FieldLinks)
		{
			if (fieldLink.Required && !(fieldLink.Name == "Title") && !(fieldLink.Name == "FileLeafRef"))
			{
				SPField fieldById = Fields.GetFieldById(fieldLink.Id, bThrowException: false);
				if (fieldById != null)
				{
					list.Add(fieldById.InternalName);
					list2.Add(fieldById is SPFieldLookup);
				}
			}
		}
		return Tuple.Create(string.Join(",", list), string.Join(",", list2));
	}

	internal void RenderListContextInfo(TextWriter writer, SPView view, SPRenderListDataParameters parameters, SPRenderListDataOverrideParameters overrideParameters, bool writeListData, bool writeListSchema, bool writeListContentType, bool writeClientFormSchema, bool writeNavigation, bool writeViewMetadata, bool writePageConctextInfo, bool writeClientSideComponentManifest)
	{
		XsltListViewWebPart xsltListViewWebPart = null;
		writer.Write("{");
		WriteJSONKeyValuePair(writer, "wpq", "");
		WriteJSONKeyValuePair(writer, "Templates", "{}", omitQuotes: true);
		writer.Write("\"ListData\":");
		XsltListViewWebPart xslWebPart = null;
		if (writeListData)
		{
			RenderListData(parameters.ViewXml, view, ecbMode: false, parameters, overrideParameters, writer, out xslWebPart);
			if (xsltListViewWebPart == null)
			{
				xsltListViewWebPart = xslWebPart;
			}
		}
		else
		{
			writer.Write("null");
		}
		if (xsltListViewWebPart == null)
		{
			xsltListViewWebPart = InstantiateViewWithProperty(view, ParentWeb, parameters.ViewXml);
		}
		xsltListViewWebPart.RenderDataFromDataSource = true;
		xsltListViewWebPart.PrepareAndPerformTransform();
		writer.Write(",");
		writer.Write("\"ListSchema\":");
		if (writeListSchema)
		{
			RenderListSchema(xsltListViewWebPart, view, writer);
		}
		else
		{
			writer.Write("null");
		}
		if (writeListContentType)
		{
			IList<SPContentType> list = ((!parameters.DeferredRender && SPKillSwitch.IsActivated(ContentTypeFetchFolderKillSwitch, "03/17/2017", "Fetch real folder for contenttype order")) ? new List<SPContentType>(DefaultContentTypeOrder) : (string.IsNullOrEmpty(SPContext.Current.RootFolderUrl) ? new List<SPContentType>(RootFolder.ContentTypeOrder) : new List<SPContentType>(ParentWeb.GetFolder(SPContext.Current.RootFolderPath).ContentTypeOrder)));
			writer.Write(", \"ListContenTypes\": [");
			bool flag = true;
			bool flag2 = view != null && (view.Scope == SPViewScope.FilesOnly || view.Scope == SPViewScope.Recursive);
			foreach (SPContentType item in list)
			{
				if ((item.Id.IsFolder && flag2 && !item.Id.IsChildOf(SPBuiltInContentTypeId.DocumentSet)) || item.Name == "_Hidden" || item.Hidden || (item.Id.IsChildOf(SitePagesFeatureReceiver.SitePageContentTypeId) && (SPContext.Current == null || !SPContext.Current.SiteSubscription.IsSitePagesEnabledOnSiteSubscription())))
				{
					continue;
				}
				if (flag)
				{
					flag = false;
				}
				else
				{
					writer.Write(",");
				}
				string text = item.DocumentTemplateUrl;
				if (!ContentTypesEnabled && this is SPDocumentLibrary sPDocumentLibrary && !string.IsNullOrEmpty(sPDocumentLibrary.DocumentTemplateUrl))
				{
					text = sPDocumentLibrary.DocumentTemplateUrl;
					if (!SPKillSwitch.IsActivated(s_guidNormalizeTemplateUrl, "03/05/2018", "Port template URL normalization behavior from SPToolBar.AddNewDocumentMenuItem") && !string.IsNullOrEmpty(text))
					{
						text = SPUrlUtility.CombineUrl(ParentWeb.Url, text);
					}
				}
				string value = string.Empty;
				if (string.IsNullOrEmpty(text) && item.Id.IsChildOf(SPBuiltInContentTypeId.DocumentSet))
				{
					value = NewMenu.NewFormUrl(this, SPContext.Current) + "&ContentTypeId=" + item.Id.ToString();
				}
				string name = item.Name;
				string value2 = ((!string.IsNullOrEmpty(item.Description)) ? item.Description : SPResource.GetString("ToolBarMenuBaseContentTypeDescription", item.Name));
				writer.Write("{");
				WriteJSONKeyValuePair(writer, "templateUrl", ComputeTemplateUrl(text, item.Id.ToString(), out var strOpenApp));
				if (!SPKillSwitch.IsActivated(ReturnContentTypeIdKillSwitch, "1/10/2018", "Return contentTypeId"))
				{
					WriteJSONKeyValuePair(writer, "contentTypeId", item.Id.ToString());
				}
				if (!string.IsNullOrEmpty(strOpenApp))
				{
					WriteJSONKeyValuePair(writer, "appMap", strOpenApp);
				}
				if (!string.IsNullOrEmpty(value))
				{
					WriteJSONKeyValuePair(writer, "docSetUrl", value);
				}
				if (!item.Id.IsFolder && BaseType == SPBaseType.DocumentLibrary)
				{
					if (!string.IsNullOrEmpty(text))
					{
						Microsoft.SharePoint.Utilities.SPUtility.GetIconAndControl(ParentWeb, text, "", IconSize.Size16, out var strIconUrl, out var _, out strOpenApp);
						WriteJSONKeyValuePair(writer, "iconUrl", strIconUrl);
					}
				}
				else
				{
					string value3;
					if (item.Id.IsFolder)
					{
						if (item.Id.IsChildOf(SPBuiltInContentTypeId.DocumentSet))
						{
							value3 = "NewDocumentSet16.png";
						}
						else
						{
							WriteJSONKeyValuePair(writer, "cTypeId", item.Id.ToString());
							value3 = "nfolder.gif";
						}
					}
					else
					{
						WriteJSONKeyValuePair(writer, "cTypeId", item.Id.ToString());
						value3 = "newitem.gif";
					}
					WriteJSONKeyValuePair(writer, "iconUrl", value3);
				}
				WriteJSONKeyValuePair(writer, "displayName", name);
				if (!SPKillSwitch.IsActivated(RenderContentTypeRequiredFields, "11/12/2017", "Render ContentType Required Fields in RenderListDataAsStream"))
				{
					Tuple<string, string> tuple = GenerateContentRequiredFields(item);
					if (!string.IsNullOrEmpty(tuple.Item1))
					{
						WriteJSONKeyValuePair(writer, "requiredFields", tuple.Item1);
						WriteJSONKeyValuePair(writer, "requiredLookups", tuple.Item2);
					}
				}
				WriteJSONKeyValuePair(writer, "description", value2, omitQuotes: false, omitTrailingComma: true);
				writer.Write("}");
			}
			writer.Write("]");
		}
		writer.Write(",");
		if (writeClientFormSchema)
		{
			RenderClientFormSchema(writer);
			writer.Write(",");
		}
		else
		{
			RenderEnableAttachments(writer, needStartComma: false, needEndComma: true);
		}
		if (SPContext.Current != null && VariantConfiguration.IsExpFeatureToggleEnabled(SPContext.Current, ExpFeatureId.Spotlight) && (parameters.RenderOptions & SPRenderListDataOptions.Spotlight) == SPRenderListDataOptions.Spotlight)
		{
			RenderSpotlightInfo(writer, view, CurrentFolderId);
			writer.Write(",");
		}
		if (!SPKillSwitch.IsActivated(new Guid("7A847683-B35C-4600-9755-6C2F048D181E"), "01/05/2016", "VisualizationInfoFlag") && (parameters.RenderOptions & SPRenderListDataOptions.Visualization) == SPRenderListDataOptions.Visualization)
		{
			SPVisualization visualizationInfo = view.VisualizationInfo;
			if (visualizationInfo != null)
			{
				WriteJSONKeyValuePair(writer, "VisualizationInfo", visualizationInfo.ToString());
			}
		}
		if (writeViewMetadata)
		{
			RenderViewMetadata(writer, view);
			writer.Write(",");
		}
		WriteJSONKeyValuePair(writer, "BaseViewID", xsltListViewWebPart.IsMapView ? "MapView" : xsltListViewWebPart.View.BaseViewID);
		WriteJSONKeyValuePair(writer, "ListTemplateType", xsltListViewWebPart.TemplateType);
		WriteJSONKeyValuePair(writer, "listBaseType", (long)BaseType);
		WriteJSONKeyValuePair(writer, "noGroupCollapse", !xsltListViewWebPart.GroupCollapse);
		WriteJSONKeyValuePair(writer, "InlineEdit", xsltListViewWebPart.InlineEdit);
		if (!string.IsNullOrEmpty(view.OverrideSelectCommand))
		{
			WriteJSONKeyValuePair(writer, "overrideSelectCommand", view.OverrideSelectCommand);
		}
		if (!string.IsNullOrEmpty(xsltListViewWebPart.CurrentFilterOperationsQString))
		{
			WriteJSONKeyValuePair(writer, "overrideFilterQstring", xsltListViewWebPart.CurrentFilterOperationsQString);
		}
		if (!string.IsNullOrEmpty(xsltListViewWebPart.OverrideScope))
		{
			WriteJSONKeyValuePair(writer, "overrideScope", xsltListViewWebPart.OverrideScope);
		}
		WriteJSONKeyValuePair(writer, "NavigateForFormsPages", NavigateForFormsPages);
		WriteJSONKeyValuePair(writer, "BasePermissions", xsltListViewWebPart.BasePermissionsForContextInfo, omitQuotes: true);
		SPUser currentUser = xsltListViewWebPart.Web.CurrentUser;
		WriteJSONKeyValuePair(writer, "CurrentUserIsSiteAdmin", currentUser?.IsSiteAdmin ?? false);
		WriteJSONKeyValuePair(writer, "IsAppWeb", xsltListViewWebPart.Web.IsAppWeb);
		WriteJSONKeyValuePair(writer, "AllowGridMode", xsltListViewWebPart.AllowGridMode);
		if (!SPKillSwitch.IsActivated(s_guidReturnListContextEnabled, "7/18/2017", "return DisableGridEditing and IRMEnabled flag"))
		{
			if (DisableGridEditing)
			{
				WriteJSONKeyValuePair(writer, "DisableGridEditing", DisableGridEditing);
			}
			if (IrmEnabled)
			{
				WriteJSONKeyValuePair(writer, "IrmEnabled", IrmEnabled);
			}
		}
		WriteJSONKeyValuePair(writer, "inGridMode", xsltListViewWebPart.InGridMode);
		WriteJSONKeyValuePair(writer, "listTemplate", xsltListViewWebPart.TemplateType);
		WriteJSONKeyValuePair(writer, "listName", InternalName);
		WriteJSONKeyValuePair(writer, "rootFolder", xsltListViewWebPart.RootFolder);
		WriteJSONKeyValuePair(writer, "view", xsltListViewWebPart.ViewForContextInfo);
		WriteJSONKeyValuePair(writer, "viewTitle", xsltListViewWebPart.ViewTitleForContextInfo);
		WriteJSONKeyValuePair(writer, "listUrlDir", xsltListViewWebPart.ListUrlDirForContextInfo);
		WriteJSONKeyValuePair(writer, "HttpPath", xsltListViewWebPart.HttpPathForContextInfo);
		WriteJSONKeyValuePair(writer, "HttpRoot", xsltListViewWebPart.HttpRootForContextInfo);
		if (SPContext.Current != null && SPContext.Current.HasRemoteContext)
		{
			WriteJSONKeyValuePair(writer, "RealHttpRoot", xsltListViewWebPart.m_realWeb.Url);
		}
		bool value4 = SPContext.Current != null && SPContext.Current.Site != null && Microsoft.SharePoint.Utilities.SPUtility.IsNoScriptEnabled(SPContext.Current.Site);
		WriteJSONKeyValuePair(writer, "NoScriptEnabled", value4);
		WriteJSONKeyValuePair(writer, "imagesPath", xsltListViewWebPart.ImagesPathForContextInfo);
		if (string.IsNullOrEmpty(xsltListViewWebPart.Web.PortalUrl))
		{
			WriteJSONKeyValuePair(writer, "PortalUrl");
		}
		else
		{
			WriteJSONKeyValuePair(writer, "PortalUrl", xsltListViewWebPart.Web.Site.PortalUrl);
		}
		WriteJSONKeyValuePair(writer, "SendToLocationName", SendToLocationName);
		WriteJSONKeyValuePair(writer, "SendToLocationUrl", SendToLocationUrl);
		WriteJSONKeyValuePair(writer, "RecycleBinEnabled", xsltListViewWebPart.Web.Site.WebApplication.RecycleBinEnabled ? 1 : 0);
		WriteJSONKeyValuePair(writer, "OfficialFileName", xsltListViewWebPart.Web.Site.WebApplication.OfficialFileName);
		WriteJSONKeyValuePair(writer, "OfficialFileNames", xsltListViewWebPart.OfficialFileNames);
		WriteJSONKeyValuePair(writer, "WriteSecurity", WriteSecurity.ToString(CultureInfo.InvariantCulture));
		WriteJSONKeyValuePair(writer, "SiteTitle", xsltListViewWebPart.Web.Title);
		WriteJSONKeyValuePair(writer, "ListTitle", Title);
		WriteJSONKeyValuePair(writer, "displayFormUrl", xsltListViewWebPart.FormUrls.DisplayFormUrl);
		WriteJSONKeyValuePair(writer, "newFormUrl", xsltListViewWebPart.FormUrls.NewFormUrl_Encoded);
		WriteJSONKeyValuePair(writer, "editFormUrl", xsltListViewWebPart.FormUrls.EditFormUrl);
		if (!SPKillSwitch.IsActivated(s_guidMetadataNavFeatureEnabled, "4/18/2017", "MetadataNavFeatureEnabled in RenderListDataAsStream") && SPContext.Current != null && SPContext.Current.Web != null && SPContext.Current.Web.Features[s_guidMetadataNavFeatureGuid] != null)
		{
			WriteJSONKeyValuePair(writer, "metadataNavFeatureEnabled", value: true);
		}
		WriteJSONKeyValuePair(writer, "ctxId", xsltListViewWebPart.ViewCounter);
		WriteJSONKeyValuePair(writer, "isXslView", value: true);
		WriteJSONKeyValuePair(writer, "IsClientRendering", value: true);
		if (currentUser != null)
		{
			WriteJSONKeyValuePair(writer, "CurrentUserId", currentUser.ID);
		}
		else
		{
			WriteJSONKeyValuePair(writer, "CurrentUserId");
		}
		WriteJSONKeyValuePair(writer, "isModerated", EnableModeration);
		WriteJSONKeyValuePair(writer, "isForceCheckout", ForceCheckout);
		WriteJSONKeyValuePair(writer, "EnableMinorVersions", EnableMinorVersions);
		WriteJSONKeyValuePair(writer, "verEnabled", EnableVersioning);
		WriteJSONKeyValuePair(writer, "recursiveView", (xsltListViewWebPart.View.Flags & 0x1000) != 0);
		WriteJSONKeyValuePair(writer, "WorkflowsAssociated", WorkflowsAssociated);
		Guid defaultContentApprovalWorkflowId = DefaultContentApprovalWorkflowId;
		if (defaultContentApprovalWorkflowId != Guid.Empty)
		{
			WriteJSONKeyValuePair(writer, "DefaultContentApprovalWorkflowId", defaultContentApprovalWorkflowId.ToString());
		}
		if (HasExternalDataSource)
		{
			WriteJSONKeyValuePair(writer, "ExternalDataList", value: true);
			SPListDataSource dataSource = DataSource;
			if (dataSource != null)
			{
				WriteJSONKeyValuePair(writer, "EntityName", dataSource.GetProperty("Entity"));
				WriteJSONKeyValuePair(writer, "EntityNamespace", dataSource.GetProperty("EntityNamespace"));
				WriteJSONKeyValuePair(writer, "SpecificFinderName", dataSource.GetProperty("SpecificFinder"));
				WriteJSONKeyValuePair(writer, "LobSystemInstanceName", dataSource.GetProperty("LobSystemInstance"));
			}
		}
		WriteJSONKeyValuePair(writer, "ContentTypesEnabled", ContentTypesEnabled);
		if (HasRelatedCascadeLists == true)
		{
			WriteJSONKeyValuePair(writer, "HasRelatedCascadeLists", 1L);
		}
		WriteJSONKeyValuePair(writer, "DocumentLibraryCalloutOfficeWebAppPreviewersDisabled", xsltListViewWebPart.Web.DocumentLibraryCalloutOfficeWebAppPreviewersDisabled);
		WriteJSONKeyValuePair(writer, "RegionalSettingsTimeZoneBias", xsltListViewWebPart.RegionalSettingsTimeZoneBias);
		WriteJSONKeyValuePair(writer, "NewWOPIDocumentEnabled", xsltListViewWebPart.NewWOPIDocumentEnabled);
		if (xsltListViewWebPart.NewWOPIDocumentEnabled && !string.IsNullOrEmpty(xsltListViewWebPart.NewWOPIDocumentUrl))
		{
			WriteJSONKeyValuePair(writer, "NewWOPIDocumentUrl", xsltListViewWebPart.NewWOPIDocumentUrl);
		}
		if (!SPKillSwitch.IsActivated(s_guidVisioEditLicenseCheck, "08/10/2017", "KillSwitchVisioEditLicense") && VariantConfiguration.IsExpFeatureToggleEnabled(SPContext.Current, ExpFeatureId.VisioEditLicenseCheck))
		{
			WriteJSONKeyValuePair(writer, "NewWOPIDocumentTypes", (long)xsltListViewWebPart.NewWOPIDocumentTypes);
		}
		if (!SPKillSwitch.IsActivated(s_guidMsFormCanBeEnabled, "6/21/2017", "MsFormsCanBeEnabled in RenderListDataAsStream"))
		{
			WriteJSONKeyValuePair(writer, "canUserCreateMicrosoftForm", ParentWeb.MsFormsCanBeEnabled);
		}
		WriteJSONKeyValuePair(writer, "AllowCreateFolder", EnableFolderCreation);
		WriteJSONKeyValuePair(writer, "CanShareLinkForNewDocument", xsltListViewWebPart.CanShareLinkForNewDocument);
		if (!SPKillSwitch.IsActivated(s_guidVisioEditLicenseCheck, "08/10/2017", "KillSwitchVisioEditLicense") && VariantConfiguration.IsExpFeatureToggleEnabled(SPContext.Current, ExpFeatureId.VisioEditLicenseCheck))
		{
			if (!SPKillSwitch.IsActivated(s_guidEnforceVisioEditLicenseCheck, "12/28/2017", "KillSwitchEnforceVisioEditLicense") && VariantConfiguration.IsExpFeatureToggleEnabled(SPContext.Current, ExpFeatureId.EnforceVisioEditLicenseCheck))
			{
				WriteJSONKeyValuePair(writer, "VisioDrawingCreationEnabled", ParentWeb.Site.WebApplication.IsUserLicensedForEntity("VisioOnlineEdit"));
			}
			else
			{
				WriteJSONKeyValuePair(writer, "VisioDrawingCreationEnabled", ParentWeb.Site.WebApplication.IsUserLicensedForEntity("VisioOnlineEdit") || ParentWeb.SiteSubscriptionSettingsCache.PreviewFeaturesEnabled || VariantConfiguration.IsExpFeatureToggleEnabled(SPContext.Current, ExpFeatureId.VisioDrawingCreation));
			}
		}
		else if (!SPKillSwitch.IsActivated(KillSwitchVisioEditFakeLicense, "06/18/2017", "KillSwitchVisioEditFakeLicense"))
		{
			WriteJSONKeyValuePair(writer, "VisioDrawingCreationEnabled", ParentWeb.SiteSubscriptionSettingsCache.PreviewFeaturesEnabled || VariantConfiguration.IsExpFeatureToggleEnabled(SPContext.Current, ExpFeatureId.VisioDrawingCreation));
		}
		WriteJSONKeyValuePair(writer, "SiteTemplateId", xsltListViewWebPart.Web.WebTemplateId);
		WriteJSONKeyValuePair(writer, "TenantTagPolicyEnabled", ParentWeb.TenantTagPolicyEnabled);
		WriteJSONKeyValuePair(writer, "WebExcludeFromOfflineClient", ParentWeb.ExcludeFromOfflineClient);
		WriteJSONKeyValuePair(writer, "ExcludeFromOfflineClient", EffectiveExcludeFromOfflineClient, omitTrailingComma: true);
		if (writeNavigation)
		{
			writer.Write(",");
			writer.Write("\"Navigation\":");
			int maxLevel = (SPKillSwitch.IsActivated(s_guidSupportQuickLaunchL3, "04/18/2018", "Support 3rd level of quick launch links in modern") ? 2 : 3);
			ParentWeb.RenderNavigation(1025, maxLevel, writer);
		}
		if ((parameters.RenderOptions & SPRenderListDataOptions.ParentInfo) == SPRenderListDataOptions.ParentInfo)
		{
			RenderParentFolderInfo(xsltListViewWebPart.RootFolderPath, writer);
		}
		if (!SPKillSwitch.IsActivated(PageContextInfoInRenderListDataAsStream, "11/02/2016", "Page Context Info in RenderListDataAsStream") && writePageConctextInfo && SPContext.Current != null)
		{
			writer.Write(",");
			SPContext.Current.UpdateContextFromTarget(this);
			if (SPContext.Current.ViewContext != null)
			{
				SPContext.Current.ViewContext.ViewId = LightweightViews.DefaultView.ID;
			}
			if (!SPKillSwitch.IsActivated(NewExperienceInfoInRenderListDataAsStream, "11/05/2016", "New Experience Info in RenderListDataAsStream"))
			{
				XsltListViewWebPart xlv = null;
				bool flag3 = WebPartPage.CheckShouldClientRenderBasedOnWeb(ParentWeb) ?? WebPartPage.CheckShouldClientRenderOnList(this, out xlv);
				WriteJSONKeyValuePair(writer, "NewExperienceRendering", flag3);
				if (flag3)
				{
					writeSPFrameworkInfo(writer, xlv);
				}
			}
			StringBuilder stringBuilder = new StringBuilder(2048);
			SPPageContextInfo.GetPageContextInfoJson(stringBuilder, includeODBSettings: false, emitNavigationInfo: true, -1);
			WriteJSONKeyValuePair(writer, "PageContextInfo", stringBuilder.ToString(), omitQuotes: false, omitTrailingComma: true);
		}
		writer.Write("}");
	}

	private void writeSPFrameworkInfo(TextWriter writer, XsltListViewWebPart xlvwp)
	{
		if (!SPKillSwitch.IsActivated(IncludeSPFPageContextAndAssemblyUrl, "11/16/2017", "Include client-side pageContenxt and assembly url for inpace navigation to work for a page that has client-side extensions"))
		{
			bool flag = false;
			try
			{
				Guid[] clientSideComponentIds = null;
				flag = WebPartPage.CheckShouldLoadSPFramework(ParentWeb, this, xlvwp, out clientSideComponentIds);
				if (!flag || clientSideComponentIds == null || clientSideComponentIds.Length <= 0)
				{
					return;
				}
				IClientSideComponentManifestReader clientSideComponentManifestReader = null;
				clientSideComponentManifestReader = ((!VariantConfiguration.IsGlobalExpFeatureToggleEnabled(ExpFeatureId.SppplatClientSideFrameworkRacerEnabled)) ? new SPClientSideComponentManifestReader() : RacerUtility.Instantiate<IClientSideComponentManifestReader>("SPClientSideComponentManifestReader", "splist.RenderListContextInfo"));
				if (clientSideComponentManifestReader == null)
				{
					throw new SPException("Fail to initialize SPClientSideComponentManifestReader.");
				}
				SPClientSideDevCookie devCookie = new SPClientSideDevCookie();
				SPClientSideComponentQueryResult clientSideComponentQueryResult = clientSideComponentManifestReader.GetClientSideComponentQueryResult(SPWellKnownComponentIds.ListViewHostApplicationId, devCookie);
				if (clientSideComponentQueryResult == null || clientSideComponentQueryResult.ManifestObject == null)
				{
					throw new SPException("Fail to obtain manifest for listVewHostApplication.");
				}
				if (!(clientSideComponentQueryResult.ManifestObject is SPClientSideApplicationManifest sPClientSideApplicationManifest))
				{
					throw new SPException("Fail to case application manifest as SPClientSideApplicationManifest.");
				}
				SPClientSideComponentQueryResultCollection clientSideComponentQueryResultCollection = clientSideComponentManifestReader.GetClientSideComponentQueryResultCollection(clientSideComponentIds, SPContext.Current.Web, devCookie);
				if (clientSideComponentQueryResultCollection == null || clientSideComponentQueryResultCollection.Items.Count() <= 0)
				{
					WriteJSONKeyValuePair(writer, "ShouldLoadSPFramework", value: false);
					return;
				}
				IClientSideAssemblyUrlGenerator clientSideAssemblyUrlGenerator = null;
				clientSideAssemblyUrlGenerator = ((!VariantConfiguration.IsGlobalExpFeatureToggleEnabled(ExpFeatureId.SppplatClientSideFrameworkRacerEnabled)) ? new SPClientSideAssemblyUrlGenerator() : RacerUtility.Instantiate<IClientSideAssemblyUrlGenerator>("SPClientSideAssemblyUrlGenerator", "splist.RenderListContextInfo"));
				if (clientSideAssemblyUrlGenerator == null)
				{
					throw new SPException("Fail to initialize SPClientSideAssemblyUrlGenerator.");
				}
				IClientSidePageContextGenerator clientSidePageContextGenerator = null;
				clientSidePageContextGenerator = ((!VariantConfiguration.IsGlobalExpFeatureToggleEnabled(ExpFeatureId.SppplatClientSideFrameworkRacerEnabled)) ? new SPClientSidePageContextGenerator() : RacerUtility.Instantiate<IClientSidePageContextGenerator>("SPClientSidePageContextGenerator", "splist.RenderListContextInfo"));
				if (clientSidePageContextGenerator == null)
				{
					throw new SPException("Fail to initialize SPClientSidePageContextGenerator.");
				}
				string assemblyUrl = clientSideAssemblyUrlGenerator.GetAssemblyUrl(sPClientSideApplicationManifest, CultureInfo.CurrentCulture, useDebugScript: false);
				string value = clientSidePageContextGenerator.GeneratePageContextJson(sPClientSideApplicationManifest, clientSideComponentQueryResultCollection);
				if (string.IsNullOrWhiteSpace(assemblyUrl))
				{
					throw new SPException("Empty assembly Url.");
				}
				if (string.IsNullOrWhiteSpace(value))
				{
					throw new SPException("Empty SPFramework page context json.");
				}
				WriteJSONKeyValuePair(writer, "ShouldLoadSPFramework", flag);
				writer.Write("\"SPFrameworkClientInfo\": {");
				WriteJSONKeyValuePair(writer, "AssemblyUrl", assemblyUrl);
				WriteJSONKeyValuePair(writer, "PageContextJson", value, omitQuotes: false, omitTrailingComma: true);
				writer.Write("}");
				writer.Write(",");
				return;
			}
			catch (Exception ex)
			{
				SPUserEngagement.WriteLog("SPFrameworkInfoInListContextError");
				ULS.SendTraceTag(33568396u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "SPList.RenderListContextInfo, error output SPFramework client info, exception: {0}", ex);
				WriteJSONKeyValuePair(writer, "ShouldLoadSPFramework", flag);
				SPUserEngagement.WriteLog("ShouldLoadSPFramework_" + (flag ? "TRUE" : "FALSE"));
				return;
			}
		}
		bool flag2 = WebPartPage.CheckShouldLoadSPFramework(ParentWeb, this, xlvwp);
		WriteJSONKeyValuePair(writer, "ShouldLoadSPFramework", flag2);
		SPUserEngagement.WriteLog("ShouldLoadSPFramework_" + (flag2 ? "TRUE" : "FALSE"));
	}

	internal static void SetViewFlags(SPView view, HttpContext Context)
	{
		view.IsGroupRender = SPRequestParameterUtility.QueryStringEquals(Context.Request, "IsGroupRender", "TRUE", StringComparison.Ordinal);
		bool flag = SPRequestParameterUtility.QueryStringEquals(Context.Request, "HasOverrideSelectCommand", "TRUE", StringComparison.Ordinal);
		string value = SPRequestParameterUtility.GetValue<string>(Context.Request, "OverrideSelectCommand", SPRequestParameterSource.Form);
		if (flag && !string.IsNullOrEmpty(value))
		{
			view.OverrideSelectCommand = value;
		}
		string value2 = SPRequestParameterUtility.GetValue<string>(Context.Request, "OverrideScope");
		if (!string.IsNullOrEmpty(value2))
		{
			SPViewScope scope = SPView.ConvertStringToViewScope(value2);
			view.Scope = scope;
		}
	}

	internal static NameValueCollection ConvertToNameValueCollection(object o)
	{
		NameValueCollection nameValueCollection = new NameValueCollection();
		PropertyDescriptorCollection properties = TypeDescriptor.GetProperties(o);
		foreach (PropertyDescriptor item in properties)
		{
			string name = item.Name;
			string text = (string)item.GetValue(o);
			if (text != null)
			{
				nameValueCollection[name] = text;
			}
		}
		return nameValueCollection;
	}

	[ClientCallableMethod(IsBeta = true, OperationType = OperationType.Read)]
	[PoundPercentUnsafe(ID = "b80f5334-1a82-4923-85d8-aff336b18208", AlternateNotImplemented = true)]
	internal static Stream GetListDataAsStream(string listFullUrl, [ClientCallableConstraint(Type = ClientCallableConstraintType.NotNull)] SPRenderListDataParameters parameters, [ClientCallableParameter(RESTfulParameterSource = RESTfulParameterSource.Path)] SPRenderListDataOverrideParameters overrideParameters)
	{
		_ = DateTime.UtcNow;
		try
		{
			ULS.SendTraceTag(18105561u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "SPList.GetListDataAsStream: Getting list data for: {0}", listFullUrl);
			SPRemoteWeb sPRemoteWeb = new SPRemoteWeb(listFullUrl);
			string serverRelUrlFromFullUrl = SPUtilityInternal.GetServerRelUrlFromFullUrl(listFullUrl);
			SPList sPList = ((!SPResourcePathFlight.UsePathAPIWithInactiveKillSwitch(s_guidUseDecodedUrAttachments, "2/10/2017", "Use DecodedURL for GetListDataAsStream url")) ? sPRemoteWeb.SPWeb.GetList(serverRelUrlFromFullUrl) : sPRemoteWeb.SPWeb.GetList(SPResourcePath.FromDecodedUrl(serverRelUrlFromFullUrl)));
			return sPList.RenderListDataAsStream(parameters, overrideParameters);
		}
		catch (Exception arg)
		{
			string output = $"SPList.GetListDataAsStream: Unhandled exception: {arg}";
			ULS.SendTraceTag(18105562u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Unexpected, output);
			throw;
		}
	}

	private static void SetQueryProperty(Dictionary<string, object> properties, string viewXml, string tagName, string propertyName)
	{
		int num = viewXml.IndexOf("<" + tagName, StringComparison.OrdinalIgnoreCase);
		if (num >= 0)
		{
			int num2 = viewXml.IndexOf("</" + tagName, StringComparison.OrdinalIgnoreCase);
			if (num2 > num)
			{
				properties.Add(propertyName, viewXml.Substring(num, num2 - num));
			}
		}
	}

	[ClientCallable]
	[SubsetCallableExcludeMember(SubsetCallableExcludeMemberType.PerSpec)]
	internal Stream RenderListDataAsStream([ClientCallableConstraint(Type = ClientCallableConstraintType.NotNull)] SPRenderListDataParameters parameters, [ClientCallableParameter(RESTfulParameterSource = RESTfulParameterSource.Path)] SPRenderListDataOverrideParameters overrideParameters)
	{
		bool allowUnsafeUpdates = ParentWeb.AllowUnsafeUpdates;
		using SPReliabilityMonitor sPReliabilityMonitor = new SPReliabilityMonitor("RenderListDataAsStream", TaggingUtilities.ReserveTag(20575622u), TaggingUtilities.ReserveTag(20575623u), TaggingUtilities.ReserveTag(20575624u));
		Dictionary<string, object> dictionary = new Dictionary<string, object>();
		dictionary.Add("ItemCount", ItemCount);
		dictionary.Add("ListTemplate", BaseTemplate.ToString());
		dictionary.Add("ListBaseTemplate", (int)BaseTemplate);
		dictionary.Add("WebTemplateId", ParentWeb.WebTemplateId.ToString());
		try
		{
			ParentWeb.AllowUnsafeUpdates = true;
			Stream result = RenderListDataAsStreamInternal(parameters, overrideParameters);
			sPReliabilityMonitor.Success(dictionary);
			return result;
		}
		catch (SPQueryThrottledException ex)
		{
			if (!SPKillSwitch.IsActivated(s_guidLogThrottleInfo, "03/20/2017", "Log Throttle Info"))
			{
				HttpResponse response = HttpContext.Current.Response;
				if (!string.IsNullOrEmpty(response.Headers["SPGroupThrottle"]))
				{
					sPReliabilityMonitor.ExpectedFailure(0u, ex, dictionary);
					throw;
				}
				if (!string.IsNullOrEmpty(overrideParameters.SortField))
				{
					dictionary.Add("RunTimeSort", overrideParameters.SortField + " " + overrideParameters.SortDir);
				}
				if (!string.IsNullOrEmpty(overrideParameters.FilterField))
				{
					dictionary.Add("RunTimeFilter", overrideParameters.FilterField + " " + overrideParameters.FilterData);
				}
				else if (!string.IsNullOrEmpty(parameters.ViewXml))
				{
					SetQueryProperty(dictionary, parameters.ViewXml, "Where>", "RunTimeFilter");
				}
				if (!string.IsNullOrEmpty(parameters.OverrideViewXml))
				{
					SetQueryProperty(dictionary, parameters.OverrideViewXml, "GroupBy ", "RunTimeGroup");
				}
				if (RenderView != null && RenderView.ListViewXml != parameters.ViewXml)
				{
					SetQueryProperty(dictionary, RenderView.ListViewXml, "OrderBy> ", "StaticSort");
					SetQueryProperty(dictionary, RenderView.ListViewXml, "Where> ", "StaticFilter");
					SetQueryProperty(dictionary, RenderView.ListViewXml, "GroupBy ", "StaticGroup");
				}
				if (SPAppRequestContext.Current != null)
				{
					SPAppPrincipal appPrincipal = SPAppRequestContext.Current.GetAppPrincipal(SPServiceContext.Current);
					if (appPrincipal != null)
					{
						dictionary.Add("AppId", SPWOPIHostUtility.GetAppPrincipalFromAppId(appPrincipal.NameIdentifier));
					}
				}
			}
			ULS.SendTraceTag(25778247u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.High, "RenderListDataAsStream query hit throttling error '{0}' with error: {1}.", dictionary, ex.Message);
			sPReliabilityMonitor.UnexpectedFailure(TaggingUtilities.ReserveTag(22152659u), ex, dictionary);
			throw;
		}
		catch (Exception ex2)
		{
			ULS.SendTraceTag(25778248u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.High, "RenderListDataAsStream query hit error: {0}.", ex2.Message);
			sPReliabilityMonitor.UnexpectedFailure(ex2, dictionary);
			throw;
		}
		finally
		{
			ParentWeb.AllowUnsafeUpdates = allowUnsafeUpdates;
		}
	}

	private void ReplaceGroupByNodeWitOrderBy(XmlNode queryNode)
	{
		if (SPKillSwitch.IsActivated(s_guidSupportReplaceGroup, "1/30/2017", "SPListRenderSeparartion") || queryNode == null)
		{
			return;
		}
		XmlNode xmlNode = queryNode.SelectSingleNode("GroupBy");
		if (xmlNode == null)
		{
			return;
		}
		XmlNode firstChild = xmlNode.FirstChild;
		if (firstChild != null)
		{
			XmlNode xmlNode2 = queryNode.SelectSingleNode("OrderBy");
			if (xmlNode2 == null)
			{
				xmlNode2 = xmlNode.OwnerDocument.CreateElement("OrderBy");
				xmlNode2 = queryNode.AppendChild(xmlNode2);
			}
			XmlAttribute xmlAttribute = xmlNode.OwnerDocument.CreateAttribute("Override");
			xmlAttribute.Value = "TRUE";
			xmlNode2.Attributes.SetNamedItem(xmlAttribute);
			xmlAttribute = xmlNode.OwnerDocument.CreateAttribute("UseIndexForOrderBy");
			xmlAttribute.Value = "TRUE";
			xmlNode2.Attributes.SetNamedItem(xmlAttribute);
			XmlAttribute xmlAttribute2 = firstChild.Attributes["Name"];
			bool flag = false;
			if (xmlAttribute2 != null)
			{
				m_groupName = xmlAttribute2.Value;
				XmlNode xmlNode3 = xmlNode2.SelectSingleNode("FieldRef[@Name='" + m_groupName + "']");
				if (xmlNode3 != null)
				{
					flag = true;
				}
			}
			if (!flag)
			{
				xmlNode2.RemoveAll();
				xmlNode2.AppendChild(firstChild);
			}
		}
		queryNode.RemoveChild(xmlNode);
		if (!SPKillSwitch.IsActivated(s_guidRemoveAggregateNode, "02/15/2018", "SPListRenderRemoveAggregateNode"))
		{
			XmlNode xmlNode4 = queryNode.SelectSingleNode("Aggregations");
			if (xmlNode4 != null)
			{
				queryNode.RemoveChild(xmlNode4);
			}
		}
	}

	internal void MergeOverrideViewXml(SPView view, SPRenderListDataParameters parameters, SPRenderListDataOverrideParameters overrideParameters)
	{
		if (view == null || (string.IsNullOrEmpty(parameters.OverrideViewXml) && !parameters.FirstGroupOnly && !parameters.ExpandGroups && !parameters.ReplaceGroup) || !VariantConfiguration.IsExpFeatureToggleEnabled(SPContext.Current, ExpFeatureId.SPListNext))
		{
			return;
		}
		if (!string.IsNullOrEmpty(parameters.OverrideViewXml))
		{
			try
			{
				string outerXmlFromOuterXml = SPView.GetOuterXmlFromOuterXml("GroupBy", parameters.OverrideViewXml);
				if (!string.IsNullOrEmpty(outerXmlFromOuterXml))
				{
					view.GroupBy = outerXmlFromOuterXml;
				}
				if (!SPKillSwitch.IsActivated(s_guidSupportWhereInOverrideViewXml, "5/8/2017", "SupportWhereInOverrideViewXml"))
				{
					string outerXmlFromOuterXml2 = SPView.GetOuterXmlFromOuterXml("Where", parameters.OverrideViewXml);
					if (!string.IsNullOrEmpty(outerXmlFromOuterXml2))
					{
						XmlDocument xmlDocument = new XmlDocument();
						using (XmlTextReader xmlTextReader = new XmlTextReader(new StringReader(outerXmlFromOuterXml2)))
						{
							xmlTextReader.DtdProcessing = DtdProcessing.Prohibit;
							xmlDocument.Load(xmlTextReader);
						}
						XmlNode xmlNode = xmlDocument.SelectSingleNode("Where");
						if (xmlNode != null && xmlNode.FirstChild != null)
						{
							XmlNode nodeFromXmlDom = view.GetNodeFromXmlDom("Query");
							nodeFromXmlDom = ((nodeFromXmlDom != null) ? xmlDocument.ImportNode(nodeFromXmlDom, deep: true) : xmlDocument.CreateElement("Query"));
							XmlNode xmlNode2 = nodeFromXmlDom.SelectSingleNode("Where");
							if (xmlNode2 == null || string.IsNullOrEmpty(xmlNode2.InnerXml))
							{
								nodeFromXmlDom.AppendChild(xmlNode);
							}
							else
							{
								XmlNode xmlNode3 = xmlDocument.CreateElement("And");
								xmlNode3.InnerXml = xmlNode2.InnerXml + xmlNode.InnerXml;
								xmlNode2.InnerXml = xmlNode3.OuterXml;
							}
							view.Query = nodeFromXmlDom.InnerXml;
						}
					}
				}
			}
			catch (Exception ex)
			{
				ULS.SendTraceTag(22889686u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.High, "Could not merge overrideViewXml '{0}' with error: {1}.", parameters.OverrideViewXml, ex.Message);
			}
		}
		else if (parameters.FirstGroupOnly || parameters.ExpandGroups)
		{
			XmlNode nodeFromXmlDom2 = view.GetNodeFromXmlDom("Query");
			if (nodeFromXmlDom2 != null)
			{
				XmlNode xmlNode4 = nodeFromXmlDom2.SelectSingleNode("GroupBy");
				if (xmlNode4 != null)
				{
					if (parameters.ExpandGroups && string.IsNullOrEmpty(overrideParameters.DrillDown) && string.IsNullOrEmpty(overrideParameters.GroupString) && overrideParameters.IsGroupRender != "TRUE")
					{
						XmlAttribute xmlAttribute = xmlNode4.Attributes["Collapse"];
						if (xmlAttribute != null)
						{
							xmlAttribute.Value = "FALSE";
						}
					}
					if (parameters.FirstGroupOnly)
					{
						XmlNode firstChild = xmlNode4.FirstChild;
						if (firstChild != null)
						{
							XmlNode xmlNode5 = firstChild.NextSibling;
							while (xmlNode5 != null)
							{
								XmlNode nextSibling = xmlNode5.NextSibling;
								xmlNode4.RemoveChild(xmlNode5);
								xmlNode5 = nextSibling;
							}
						}
					}
				}
			}
		}
		if (parameters.ReplaceGroup)
		{
			ReplaceGroupByNodeWitOrderBy(view.GetNodeFromXmlDom("Query"));
		}
	}

	internal Stream RenderListDataAsStreamInternal(SPRenderListDataParameters parameters, SPRenderListDataOverrideParameters overrideParameters, TextWriter textWriter = null)
	{
		ULS.SendTraceTag(19738636u, ULSCat.msoulscat_WSS_WebControls, ULSTraceLevel.Verbose, "SPListRender: RenderListDataAsStream");
		if (parameters == null)
		{
			parameters = new SPRenderListDataParameters();
		}
		if (CanRenderNewExperience)
		{
			parameters.RenderOptions |= SPRenderListDataOptions.DisableAutoHyperlink;
		}
		if (parameters.ShowStubFiles)
		{
			ShowStubFiles = true;
		}
		ULS.SendTraceTag(19738637u, ULSCat.msoulscat_WSS_WebControls, ULSTraceLevel.Verbose, "SPListRender:    Serializing with component manager");
		if (!(CompMgrRoot.CreateInstance("Microsoft.SharePoint.List.RenderList") is IRenderList renderList))
		{
			ULS.SendTraceTag(19738638u, ULSCat.msoulscat_WSS_WebControls, ULSTraceLevel.High, "SPListRender:    Component Manager returned null, fallback to old code path");
			return RenderListDataAsStreamWorker(parameters, overrideParameters, textWriter);
		}
		renderList.SetList(this);
		return renderList.RenderListDataAsStream(parameters, overrideParameters, textWriter);
	}

	internal Stream RenderListDataAsStreamWorker(SPRenderListDataParameters parameters, SPRenderListDataOverrideParameters overrideParameters, TextWriter textWriter)
	{
		//IL_0408: Unknown result type (might be due to invalid IL or missing references)
		//IL_040f: Expected O, but got Unknown
		if (parameters == null && overrideParameters == null)
		{
			throw Microsoft.SharePoint.Utilities.SPUtility.GetStandardArgumentNullException("parameters");
		}
		if (parameters == null)
		{
			parameters = new SPRenderListDataParameters();
		}
		SPView sPView = null;
		string text = parameters.ViewXml;
		RequireFileRef = CanRenderNewExperience;
		ViewId = overrideParameters.ViewId;
		if (HttpContext.Current != null && overrideParameters != null)
		{
			SPRequest request = ParentWeb.Request;
			string url = ParentWeb.Url;
			NameValueCollection nameValueCollection = ConvertToNameValueCollection(overrideParameters);
			string[] allKeys = nameValueCollection.AllKeys;
			for (int i = 0; i < allKeys.Length; i++)
			{
				if (string.IsNullOrEmpty(allKeys[i]))
				{
					continue;
				}
				string[] values = nameValueCollection.GetValues(allKeys[i]);
				request.SetVar(url, allKeys[i], values[0]);
				if (allKeys[i] == "View" && !string.IsNullOrEmpty(values[0]))
				{
					if (SPContext.Current != null && VariantConfiguration.IsExpFeatureToggleEnabled(SPContext.Current, ExpFeatureId.SPListNext) && LightweightViews.Count > 0)
					{
						sPView = LightweightViews[new Guid(values[0])];
						sPView.EnsureFullBlownXmlDocument();
					}
					else
					{
						sPView = Views[new Guid(values[0])];
					}
					SetViewFlags(sPView, HttpContext.Current);
					text = sPView.ListViewXml;
				}
				else if (allKeys[i] == "Cmd" && values[0] == "EcbView")
				{
					parameters.RenderOptions = SPRenderListDataOptions.MenuView;
				}
			}
		}
		if (string.IsNullOrWhiteSpace(text) && SPContext.Current != null && SPContext.Current.HasRemoteContext)
		{
			sPView = SPContext.Current.GetRemoteContext().ViewContext.View;
			if (sPView != null)
			{
				text = sPView.ListViewXml;
			}
		}
		else if (sPView == null && string.IsNullOrEmpty(text))
		{
			sPView = ((SPContext.Current == null || SPContext.Current.ViewContext == null || SPContext.Current.ViewContext.View == null) ? LightweightViews.DefaultView : SPContext.Current.ViewContext.View);
			sPView.EnsureFullBlownXmlDocument();
		}
		if (sPView != null)
		{
			MergeOverrideViewXml(sPView, parameters, overrideParameters);
			text = sPView.ListViewXml;
		}
		if (parameters.RenderOptions == SPRenderListDataOptions.None || parameters.RenderOptions == SPRenderListDataOptions.EnableMediaTAUrls)
		{
			parameters.RenderOptions |= SPRenderListDataOptions.ListData;
		}
		bool flag = (parameters.RenderOptions & SPRenderListDataOptions.ContextInfo) == SPRenderListDataOptions.ContextInfo;
		bool writePageConctextInfo = (parameters.RenderOptions & SPRenderListDataOptions.PageContextInfo) == SPRenderListDataOptions.PageContextInfo;
		bool flag2 = (parameters.RenderOptions & SPRenderListDataOptions.ListData) == SPRenderListDataOptions.ListData;
		bool flag3 = (parameters.RenderOptions & SPRenderListDataOptions.Spotlight) == SPRenderListDataOptions.Spotlight && SPContext.Current != null && VariantConfiguration.IsExpFeatureToggleEnabled(SPContext.Current, ExpFeatureId.Spotlight);
		bool flag4 = (parameters.RenderOptions & SPRenderListDataOptions.ListSchema) == SPRenderListDataOptions.ListSchema;
		bool writeListContentType = (parameters.RenderOptions & SPRenderListDataOptions.ListContentType) == SPRenderListDataOptions.ListContentType;
		bool flag5 = (parameters.RenderOptions & SPRenderListDataOptions.MenuView) == SPRenderListDataOptions.MenuView;
		bool flag6 = (parameters.RenderOptions & SPRenderListDataOptions.ClientFormSchema) == SPRenderListDataOptions.ClientFormSchema;
		bool flag7 = VariantConfiguration.IsExpFeatureToggleEnabled(SPContext.Current, ExpFeatureId.RenderListDataAsStreamLeftNavOpt);
		bool flag8 = (parameters.RenderOptions & SPRenderListDataOptions.QuickLaunch) == SPRenderListDataOptions.QuickLaunch;
		bool flag9 = flag7 && flag8;
		bool flag10 = (parameters.RenderOptions & SPRenderListDataOptions.ViewMetadata) == SPRenderListDataOptions.ViewMetadata;
		if (!flag7 && flag8)
		{
			throw new NotSupportedException();
		}
		if (flag2 && flag4 && !flag)
		{
			throw Microsoft.SharePoint.Utilities.SPUtility.GetStandardArgumentException("parameters.RenderOptions");
		}
		if (parameters.FolderServerRelativeUrl != null && !parameters.FolderServerRelativeUrl.StartsWith("/", StringComparison.Ordinal))
		{
			throw Microsoft.SharePoint.Utilities.SPUtility.GetStandardArgumentException("parameters.FolderServerRelativeUrl");
		}
		if (!string.IsNullOrWhiteSpace(parameters.Paging))
		{
			ULS.SendTraceTag(3541086u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Verbose, "Paging={0}", parameters.Paging);
		}
		if ((flag7 && parameters.RenderOptions != SPRenderListDataOptions.QuickLaunch) || !flag7)
		{
			if (string.IsNullOrWhiteSpace(text))
			{
				throw Microsoft.SharePoint.Utilities.SPUtility.GetStandardArgumentNullException("parameters.ViewXml");
			}
			if (sPView == null)
			{
				XmlDocument xmlDocument = new XmlDocument();
				using (XmlTextReader xmlTextReader = new XmlTextReader(new StringReader(text)))
				{
					xmlTextReader.DtdProcessing = DtdProcessing.Prohibit;
					xmlDocument.Load(xmlTextReader);
				}
				sPView = new SPView(this, xmlDocument);
				sPView.JSLinkInternal = "clienttemplates.js";
			}
		}
		TextWriter textWriter2 = textWriter;
		ChunkStringBuilder val = null;
		if (textWriter == null)
		{
			val = new ChunkStringBuilder();
			textWriter2 = val.CreateTextWriter((IFormatProvider)CultureInfo.InvariantCulture);
		}
		if (ContentTypesEnabled)
		{
			ParentWeb.Request.SetVar(ParentWeb.Url, "RenderForGetListDataAsStream", "0");
		}
		if (flag)
		{
			RenderListContextInfo(textWriter2, sPView, parameters, overrideParameters, flag2, flag4, writeListContentType, flag6, flag9, flag10, writePageConctextInfo);
		}
		else if (flag2 && flag3)
		{
			RenderListDataAndSpotlight(text, sPView, ecbMode: false, parameters, textWriter2);
		}
		else if (flag2)
		{
			bool flag11 = !SPKillSwitch.IsActivated(s_guidUseOverrideParam, "9/01/2017", "Use Override Parameters");
			RenderListData(text, sPView, ecbMode: false, parameters, flag11 ? overrideParameters : null, textWriter2);
		}
		else if (flag3)
		{
			textWriter2.Write("{");
			RenderSpotlightInfo(textWriter2, sPView, CurrentFolderId);
			textWriter2.Write("}");
		}
		else if (flag4)
		{
			XsltListViewWebPart xsltListViewWebPart = InstantiateViewWithProperty(sPView, ParentWeb, parameters.ViewXml);
			xsltListViewWebPart.PrepareAndPerformTransform();
			RenderListSchema(xsltListViewWebPart, sPView, textWriter2);
		}
		else if (flag5)
		{
			bool shouldGetCascadeDeleteWarningMessage = overrideParameters != null && overrideParameters.CascDelWarnMessage == "1";
			RenderEcbView(sPView, sPView.InternalName, IsXslView: true, shouldGetCascadeDeleteWarningMessage, textWriter2);
		}
		else if (flag6)
		{
			textWriter2.Write("{");
			RenderClientFormSchema(textWriter2);
			if (flag9)
			{
				textWriter2.Write(",");
				textWriter2.Write("\"Navigation\":");
				ParentWeb.RenderNavigation(1025, 2, textWriter2);
			}
			textWriter2.Write("}");
		}
		else if (flag10)
		{
			textWriter2.Write("{");
			RenderViewMetadata(textWriter2, sPView);
			textWriter2.Write("}");
		}
		if (RESTfulOperationContext.Current != null)
		{
			RESTfulOperationContext.Current.ResponseStreamContentType = "application/json; charset=utf-8";
		}
		if (textWriter == null && val != null)
		{
			textWriter2.Close();
			return val.CreateUTF8ReadonlyStream();
		}
		return null;
	}

	private string GetMultiFilter(string queryStr, string filterFieldName, HttpRequest Request)
	{
		if (Request == null)
		{
			return string.Empty;
		}
		Dictionary<int, string> dictionary = new Dictionary<int, string>();
		Dictionary<int, FilterOperation> dictionary2 = new Dictionary<int, FilterOperation>();
		NameValueCollection queryString = Request.QueryString;
		string[] allKeys = queryString.AllKeys;
		foreach (string text in allKeys)
		{
			if (string.IsNullOrEmpty(text))
			{
				continue;
			}
			if (text.StartsWith(BaseXsltListWebPart.FILTERFIELDS, StringComparison.Ordinal))
			{
				int key = int.Parse(text.Substring(BaseXsltListWebPart.FILTERFIELDSLENGTH), CultureInfo.InvariantCulture);
				string text2 = queryString.GetValues(text)[0];
				if (!(text2 == filterFieldName))
				{
					if (!dictionary2.ContainsKey(key))
					{
						FilterOperation filterOperation = new FilterOperation();
						filterOperation.IsFromQueryString = true;
						filterOperation.OperationType = "In";
						filterOperation.IsMultipleFilter = true;
						dictionary2[key] = filterOperation;
					}
					dictionary[key] = text2;
				}
			}
			else if (text.StartsWith(BaseXsltListWebPart.FILTERVALUES, StringComparison.Ordinal))
			{
				int key2 = int.Parse(text.Substring(BaseXsltListWebPart.FILTERVALUESLENGTH), CultureInfo.InvariantCulture);
				if (!dictionary2.ContainsKey(key2))
				{
					FilterOperation filterOperation2 = new FilterOperation();
					filterOperation2.IsFromQueryString = true;
					filterOperation2.OperationType = "In";
					filterOperation2.IsMultipleFilter = true;
					dictionary2[key2] = filterOperation2;
				}
				dictionary2[key2].FilterValue = queryString.GetValues(text)[0];
			}
		}
		Dictionary<string, FilterOperation> dictionary3 = new Dictionary<string, FilterOperation>();
		foreach (int key3 in dictionary.Keys)
		{
			string text3 = dictionary[key3];
			if (!string.IsNullOrEmpty(text3))
			{
				dictionary3[text3] = dictionary2[key3];
			}
		}
		XmlElement xmlElement = SPDataSourceView.ModifyQueryForMultipleFilters(this, "<View>" + queryStr + "</View>", dictionary3);
		if (xmlElement != null)
		{
			queryStr = "<Query>" + xmlElement.FirstChild.InnerXml + "</Query>";
		}
		return queryStr;
	}

	internal string GetDistinctValues(bool bProcessQString, SPView view, string fieldName)
	{
		return GetDistinctValues(bProcessQString, view, fieldName, excludeFieldFilteringHtml: false, allowPartialResults: false);
	}

	internal string GetDistinctValues(bool bProcessQString, SPView view, string fieldName, bool excludeFieldFilteringHtml, bool allowPartialResults)
	{
		try
		{
			HttpContext current = HttpContext.Current;
			string strInnerQueryXml;
			if (bProcessQString && current != null)
			{
				string s = (string)current.Items["ProcessedViewXml"];
				XmlDocument xmlDocument = new XmlDocument();
				using (XmlTextReader xmlTextReader = new XmlTextReader(new StringReader(s)))
				{
					xmlTextReader.DtdProcessing = DtdProcessing.Prohibit;
					xmlDocument.Load(xmlTextReader);
				}
				XmlNode xmlNode = xmlDocument.SelectSingleNode("/View/Query");
				strInnerQueryXml = xmlNode.InnerXml;
			}
			else
			{
				strInnerQueryXml = view.Query;
			}
			string empty = string.Empty;
			SPQuery.SPQueryOpt sPQueryOpt = SPQuery.SPQueryOpt.None;
			string text = "1";
			string text2 = string.Empty;
			DataFormDdwRuntime dataFormDdwRuntime = null;
			if (HasExternalDataSource)
			{
				string viewXml = view.GetViewXml();
				XsltListViewWebPart xsltListViewWebPart = InstantiateViewWithProperty(view, ParentWeb, viewXml);
				xsltListViewWebPart.ResolveQueryStringsToParameterValues();
				string selectCommand = xsltListViewWebPart.ApplyFilterToSelectCommand(viewXml);
				string filterQuery = DataFormWebPart.GetFilterQuery(xsltListViewWebPart, selectCommand);
				dataFormDdwRuntime = new DataFormDdwRuntime();
				dataFormDdwRuntime.Wp = xsltListViewWebPart;
				text = int.MaxValue.ToString(CultureInfo.InvariantCulture);
				text2 = view.Method;
				strInnerQueryXml = filterQuery + "<OrderBy><FieldRef Name=\"" + SPHttpUtility.HtmlEncode(fieldName) + "\"/></OrderBy>";
			}
			else if (allowPartialResults && IsThrottled)
			{
				sPQueryOpt = ReplaceOrderByForFilterValues(ref strInnerQueryXml);
			}
			empty = empty + "<Query>" + strInnerQueryXml + "</Query>";
			if (!string.IsNullOrEmpty(view.ProjectedFields))
			{
				empty = empty + "<ProjectedFields>" + view.ProjectedFields + "</ProjectedFields>";
			}
			if (!string.IsNullOrEmpty(view.Joins))
			{
				empty = empty + "<Joins>" + view.Joins + "</Joins>";
			}
			SPQuery sPQuery = new SPQuery();
			if (sPQueryOpt != SPQuery.SPQueryOpt.None)
			{
				sPQuery.AllowIncrementalResults = true;
				sPQuery.QueryOpt |= sPQueryOpt | SPQuery.SPQueryOpt.IncrementalResults;
			}
			sPQuery.ViewXml = view.PropertiesXml.Substring(0, view.PropertiesXml.Length - 2) + ">" + GetMultiFilter(empty, fieldName, current?.Request) + "<ViewFields><FieldRef Name='" + SPHttpUtility.HtmlEncode(fieldName) + "'/></ViewFields><RowLimit>" + text + "</RowLimit><ViewHeader><Fields><Field/></Fields></ViewHeader><ViewBody/><ViewFooter/><ViewEmpty><Fields><Field/></Fields></ViewEmpty>" + text2 + "</View>";
			string empty2 = string.Empty;
			if (HasExternalDataSource)
			{
				SPField fieldByInternalName = Fields.GetFieldByInternalName(fieldName);
				StringBuilder stringBuilder = new StringBuilder();
				stringBuilder.AppendFormat("<SELECT id=\"diidFilter{0}\" OnChange='FilterField(\"{1}\",\"{0}\",this.options[this.selectedIndex].value, this.selectedIndex);'dir=\"\">", fieldName, fieldByInternalName.Id.ToString("B"));
				stringBuilder.AppendFormat("<OPTION SELECTED value=\"\">{0}</OPTION>", WebPartPageResource.GetString("fld_all"));
				stringBuilder.Append(SPExternalList.RenderFilterOptions(sPQuery, ParentWeb, this, fieldName, dataFormDdwRuntime, string.Empty, clientRender: true));
				stringBuilder.Append("</SELECT>");
				empty2 = stringBuilder.ToString();
			}
			else
			{
				empty2 = RenderAsHtml(sPQuery, null, null, forceXslView: false, ecbMode: false, renderEcb: false, bProcessQString);
			}
			try
			{
				SPField fieldByInternalName2 = Fields.GetFieldByInternalName(fieldName);
				string text3 = fieldByInternalName2.GetCustomProperty("FilterAssemblyStrongName") as string;
				string text4 = fieldByInternalName2.GetCustomProperty("FilterClassName") as string;
				string text5 = "GetFilteringHtml";
				if (!excludeFieldFilteringHtml && !string.IsNullOrEmpty(text3) && !string.IsNullOrEmpty(text4) && !string.IsNullOrEmpty(text5) && current != null && current.Request != null)
				{
					Assembly assembly = Assembly.Load(text3);
					Type type = assembly.GetType(text4);
					object[] parameters = new object[3]
					{
						empty2,
						fieldByInternalName2,
						current.Request.ServerVariables["QUERY_STRING"]
					};
					MethodInfo method = type.GetMethod(text5);
					return (string)method.Invoke(null, parameters);
				}
				return empty2;
			}
			catch
			{
				return empty2;
			}
		}
		catch
		{
		}
		return string.Empty;
	}

	private SPQuery.SPQueryOpt ReplaceOrderByForFilterValues(ref string strInnerQueryXml)
	{
		SPQuery.SPQueryOpt result = SPQuery.SPQueryOpt.None;
		string text = strInnerQueryXml;
		string value = "<OrderBy";
		int num = strInnerQueryXml.IndexOf(value);
		if (num < 0)
		{
			text += "<OrderBy><FieldRef Name=\"ID\" Ascending=\"TRUE\" /></OrderBy>";
			result = SPQuery.SPQueryOpt.OrderByIndexID;
		}
		else
		{
			try
			{
				string text2 = "TRUE";
				string s = "<Query>" + strInnerQueryXml + "</Query>";
				XmlDocument xmlDocument = new XmlDocument();
				using (XmlTextReader xmlTextReader = new XmlTextReader(new StringReader(s)))
				{
					xmlTextReader.DtdProcessing = DtdProcessing.Prohibit;
					xmlDocument.Load(xmlTextReader);
				}
				XmlNode xmlNode = xmlDocument.SelectSingleNode("/Query/OrderBy");
				XmlAttributeCollection attributes = xmlNode.Attributes;
				if (attributes != null && attributes["UseIndexForOrderBy"] != null)
				{
					return SPQuery.SPQueryOpt.None;
				}
				XmlNode firstChild = xmlNode.FirstChild;
				string text3;
				if (firstChild == null)
				{
					text3 = "ID";
				}
				else
				{
					if (firstChild.Name != "FieldRef")
					{
						return SPQuery.SPQueryOpt.None;
					}
					attributes = firstChild.Attributes;
					text3 = (attributes?["Name"])?.Value;
					if (string.IsNullOrEmpty(text3))
					{
						return SPQuery.SPQueryOpt.None;
					}
					SPField fieldByInternalName = Fields.GetFieldByInternalName(text3, bThrowException: false);
					if (fieldByInternalName == null || (!fieldByInternalName.Indexed && !fieldByInternalName.IsIDField) || fieldByInternalName is SPFieldLookup)
					{
						text3 = "ID";
						result = SPQuery.SPQueryOpt.OrderByIndexID;
					}
					else
					{
						result = (fieldByInternalName.IsIDField ? SPQuery.SPQueryOpt.OrderByIndexID : SPQuery.SPQueryOpt.OrderByIndexNvp);
						if (firstChild.NextSibling == null)
						{
							return result;
						}
						XmlAttribute xmlAttribute = attributes["Ascending"];
						if (xmlAttribute != null && !string.IsNullOrEmpty(xmlAttribute.Value))
						{
							text2 = xmlAttribute.Value;
						}
					}
				}
				xmlNode.InnerXml = "<FieldRef Name=\"" + text3 + "\" Ascending=\"" + text2 + "\" />";
				text = xmlDocument.DocumentElement.InnerXml;
			}
			catch
			{
				ULS.SendTraceTag(22652316u, ULSCat.msoulscat_WSS_Fields, ULSTraceLevel.Verbose, "Unable to replace OrderBy for list view distinct values query.");
			}
		}
		strInnerQueryXml = text;
		return result;
	}

	internal static void PresetContext(HttpContext Context, SPList list, SPView view, string strOverrideScope, bool bProcessQString)
	{
		if (Context != null)
		{
			Context.Items["SPList"] = list;
		}
		if (!string.IsNullOrEmpty(strOverrideScope))
		{
			SPViewScope sPViewScope = SPViewScope.Default;
			view.Scope = strOverrideScope switch
			{
				"Recursive" => SPViewScope.Recursive, 
				"RecursiveAll" => SPViewScope.RecursiveAll, 
				"FilesOnly" => SPViewScope.FilesOnly, 
				_ => SPViewScope.Default, 
			};
		}
		if (bProcessQString && Context != null)
		{
			Context.Items["ProcessedViewXml"] = XsltListViewWebPart.GetFilteredViewXml(list, view, "<View><Query>" + view.Query + "</Query></View>");
		}
	}

	[ClientCallable]
	[SubsetCallableExcludeMember(SubsetCallableExcludeMemberType.PerSpec)]
	internal Stream RenderListFilterData([ClientCallableParameter(RESTfulParameterSource = RESTfulParameterSource.Path)] SPRenderListFilterDataParameters parameters)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0006: Expected O, but got Unknown
		ChunkStringBuilder val = new ChunkStringBuilder();
		val.Append(RenderRawListFilterData(parameters));
		return val.CreateUTF8ReadonlyStream();
	}

	internal string RenderRawListFilterData([ClientCallableParameter(RESTfulParameterSource = RESTfulParameterSource.Path)] SPRenderListFilterDataParameters parameters)
	{
		if (parameters == null)
		{
			throw Microsoft.SharePoint.Utilities.SPUtility.GetStandardArgumentNullException("parameters");
		}
		SPView sPView = null;
		if (parameters.ViewId != null)
		{
			sPView = Views[new Guid(parameters.ViewId)];
		}
		else if (!VariantConfiguration.IsExpFeatureToggleEnabled(SPContext.Current, ExpFeatureId.SPListPerfForOneDriveNext))
		{
			sPView = DefaultView;
		}
		string fieldInternalName = parameters.FieldInternalName;
		if (sPView == null)
		{
			throw Microsoft.SharePoint.Utilities.SPUtility.GetStandardArgumentNullException("parameters.View");
		}
		if (fieldInternalName == null)
		{
			throw Microsoft.SharePoint.Utilities.SPUtility.GetStandardArgumentNullException("parameters.Field");
		}
		bool bProcessQString = !string.IsNullOrEmpty(parameters.ProcessQStringToCAML);
		PresetContext(HttpContext.Current, this, sPView, parameters.OverrideScope, bProcessQString);
		ParentWeb.Request.SetVar(ParentWeb.Url, "Filter", "1");
		ParentWeb.Request.SetVar(ParentWeb.Url, "FilterOnly", "1");
		return GetDistinctValues(bProcessQString, sPView, fieldInternalName, parameters.ExcludeFieldFilteringHtml, allowPartialResults: true);
	}

	[ClientCallable]
	[SubsetCallableExcludeMember(SubsetCallableExcludeMemberType.PerSpec)]
	internal Stream RenderListContextMenuData([ClientCallableParameter(RESTfulParameterSource = RESTfulParameterSource.Path)] SPRenderListContextMenuDataParameters parameters)
	{
		//IL_00e9: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f0: Expected O, but got Unknown
		if (parameters == null)
		{
			throw Microsoft.SharePoint.Utilities.SPUtility.GetStandardArgumentNullException("parameters");
		}
		SPView sPView = null;
		string field = parameters.Field;
		string itemId = parameters.ItemId;
		bool shouldGetCascadeDeleteWarningMessage = parameters.CascDelWarnMessage == "1";
		if (parameters.View != null)
		{
			sPView = Views[new Guid(parameters.View)];
		}
		if (sPView == null)
		{
			throw Microsoft.SharePoint.Utilities.SPUtility.GetStandardArgumentNullException("parameters.View");
		}
		if (field == null)
		{
			throw Microsoft.SharePoint.Utilities.SPUtility.GetStandardArgumentNullException("parameters.Field");
		}
		if (itemId == null)
		{
			throw Microsoft.SharePoint.Utilities.SPUtility.GetStandardArgumentNullException("parameters.ItemId");
		}
		if (HttpContext.Current != null)
		{
			SPRequest request = ParentWeb.Request;
			string url = ParentWeb.Url;
			NameValueCollection nameValueCollection = ConvertToNameValueCollection(parameters);
			string[] allKeys = nameValueCollection.AllKeys;
			for (int i = 0; i < allKeys.Length; i++)
			{
				if (!string.IsNullOrEmpty(allKeys[i]))
				{
					string[] values = nameValueCollection.GetValues(allKeys[i]);
					request.SetVar(url, allKeys[i], values[0]);
				}
			}
		}
		ChunkStringBuilder val = new ChunkStringBuilder();
		TextWriter textWriter = val.CreateTextWriter((IFormatProvider)CultureInfo.InvariantCulture);
		RenderCtxMenuView(sPView, string.Empty, field, itemId, shouldGetCascadeDeleteWarningMessage, IsXslView: true, IsCSR: true, textWriter);
		if (RESTfulOperationContext.Current != null)
		{
			RESTfulOperationContext.Current.ResponseStreamContentType = "application/json; charset=utf-8";
		}
		textWriter.Close();
		return val.CreateUTF8ReadonlyStream();
	}

	internal void RenderEcbView(SPView View, string ViewId, bool IsXslView, bool ShouldGetCascadeDeleteWarningMessage, TextWriter writer)
	{
		SPQuery sPQuery = new SPQuery(View);
		string fieldName = null;
		string itemId = null;
		PopulateEcbQuery(View, sPQuery, IsXslView, fieldName, itemId, out var useXslRendering);
		switch (BaseTemplate)
		{
		case SPListTemplateType.SolutionCatalog:
			sPQuery.ViewFields += "<FieldRef Name='SolutionHash'/><FieldRef Name='Hash'/><FieldRef Name='SolutionGalleryItemId'/><FieldRef Name='Status'/>";
			break;
		case SPListTemplateType.Events:
			sPQuery.ViewFields += "<FieldRef Name='MasterSeriesItemID'/><FieldRef Name='EventType'/>";
			break;
		}
		if (View.RecurrenceRowset)
		{
			sPQuery.ExpandRecurrence = true;
			sPQuery.ViewFields += "<FieldRef Name='fRecurrence'/>";
		}
		if (ShouldGetCascadeDeleteWarningMessage)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("<CascadeDeleteWarningMessage>");
			stringBuilder.Append(Microsoft.SharePoint.Utilities.SPUtility.GetCascadeDeleteWarningMessage(GetRelatedFields(SPRelationshipDeleteBehavior.Cascade), ParentWeb));
			stringBuilder.Append("</CascadeDeleteWarningMessage>");
			writer.Write(stringBuilder.ToString());
		}
		if (View.RecurrenceRowset)
		{
			sPQuery.ExpandRecurrence = true;
			sPQuery.ViewFields += "<FieldRef Name='fRecurrence'/>";
		}
		string value = RenderAsHtml(sPQuery, useXslRendering ? View : null, ViewId, useXslRendering, ecbMode: true, renderEcb: true, useXslRendering);
		writer.Write(value);
	}

	internal void RenderCtxMenuView(SPView View, string ViewId, string FieldName, string ItemId, bool ShouldGetCascadeDeleteWarningMessage, bool IsXslView, bool IsCSR, TextWriter writer)
	{
		SPQuery sPQuery = new SPQuery(View);
		PopulateEcbQuery(View, sPQuery, IsXslView, FieldName, ItemId, out var useXslRendering);
		int num = ItemId.IndexOf(".", StringComparison.Ordinal);
		string text = ItemId;
		if (num > 0)
		{
			sPQuery.ExpandRecurrence = true;
			text = text.Substring(0, num);
			num = ItemId.LastIndexOf(".", StringComparison.Ordinal);
			string text2 = ItemId.Substring(num + 1);
			sPQuery.Query = "<Where><And><Eq><FieldRef Name='ID'/><Value Type='Counter'>" + text + "</Value></Eq><DateRangesOverlap><FieldRef Name='EventDate'/><FieldRef Name='EndDate'/><FieldRef Name='RecurrenceID'/><Value Type='DateTime'>" + text2 + "</Value></DateRangesOverlap></And></Where>";
		}
		if (num > 0)
		{
			sPQuery.ViewFields += "<FieldRef Name='fRecurrence' />";
		}
		string text3 = RenderAsHtml(sPQuery, useXslRendering ? View : null, ViewId, useXslRendering, ecbMode: true);
		if (ShouldGetCascadeDeleteWarningMessage)
		{
			if (IsCSR)
			{
				text3 = text3.TrimEnd("}".ToCharArray()).TrimEnd() + ", \"CascadeDeleteWarningMessage\": \"" + Microsoft.SharePoint.JsonUtilities.JsonUtility.JsonEncode(Microsoft.SharePoint.Utilities.SPUtility.GetCascadeDeleteWarningMessage(GetRelatedFields(SPRelationshipDeleteBehavior.Cascade), ParentWeb)) + "\"}";
			}
			else
			{
				StringBuilder stringBuilder = new StringBuilder();
				stringBuilder.Append("<CascadeDeleteWarningMessage>");
				stringBuilder.Append(Microsoft.SharePoint.Utilities.SPUtility.GetCascadeDeleteWarningMessage(GetRelatedFields(SPRelationshipDeleteBehavior.Cascade), ParentWeb));
				stringBuilder.Append("</CascadeDeleteWarningMessage>");
				writer.Write(stringBuilder.ToString());
			}
		}
		writer.Write(text3);
	}

	private void RenderNavigationNode(SPSiteMapNode node, int levelToExpand, TextWriter writer, SPSiteMapProvider provider)
	{
		if (node != null && writer != null)
		{
			writer.Write("{");
			WriteJSONKeyValuePair(writer, "Id", node.Id);
			WriteJSONKeyValuePair(writer, "Title", node.Title);
			WriteJSONKeyValuePair(writer, "Url", node.Url);
			WriteJSONKeyValuePair(writer, "IsDocLib", node.IsDocLib);
			WriteJSONKeyValuePair(writer, "IsExternal", value: false);
			WriteJSONKeyValuePair(writer, "ParentId", node.ParentId);
			writer.Write("\"Children\": [");
			if (levelToExpand > 0)
			{
				levelToExpand--;
				IterateNavigationNode(node, provider, levelToExpand, writer);
			}
			writer.Write("]");
			writer.Write("}");
		}
	}

	private void IterateNavigationNode(SPSiteMapNode node, SPSiteMapProvider provider, int levelToExpand, TextWriter writer)
	{
		for (int i = 0; i < node.NumberOfChildren; i++)
		{
			SPSiteMapNode childNode;
			try
			{
				childNode = ParentWeb.CachedNavigation.GetChildNode(provider, node.Id, i);
			}
			catch (SPException)
			{
				break;
			}
			if (childNode != null)
			{
				RenderNavigationNode(childNode, levelToExpand, writer, provider);
				if (i < node.NumberOfChildren - 1)
				{
					writer.Write(",");
				}
			}
		}
	}

	private void PopulateEcbQuery(SPView View, SPQuery qry, bool IsXslView, string FieldName, string ItemId, out bool useXslRendering)
	{
		string text = FieldName;
		string text2 = string.Empty;
		useXslRendering = false;
		if (IsXslView)
		{
			text2 = " ListItemMenu=\"TRUE\" ";
			useXslRendering = true;
			if (string.IsNullOrEmpty(text))
			{
				SPFieldCollection fields = Fields;
				if (fields.GetFieldByInternalName("LinkFilename", bThrowException: false) != null && BaseType == SPBaseType.DocumentLibrary)
				{
					text = "LinkFilename";
				}
				else if (fields.GetFieldByInternalName("LinkDiscussionTitle", bThrowException: false) != null)
				{
					text = "LinkDiscussionTitle";
				}
				else if (fields.GetFieldByInternalName("DisplayResponse", bThrowException: false) != null)
				{
					text = "DisplayResponse";
				}
				else if (fields.GetFieldByInternalName("RefWhereabout", bThrowException: false) != null)
				{
					text = "RefWhereabout";
				}
				else if (fields.GetFieldByInternalName("LinkTitle", bThrowException: false) != null)
				{
					text = "LinkTitle";
				}
				else if (fields.GetFieldByInternalName("URLwMenu", bThrowException: false) != null)
				{
					text = "URLwMenu";
				}
				else
				{
					text2 += "LinkToItem=\"TRUE\" ";
				}
			}
			else if (!string.Equals("LinkFilename", text) && !string.Equals("LinkDiscussionTitle", text) && !string.Equals("DisplayResponse", text) && !string.Equals("URLwMenu", text) && !string.Equals("RefWhereabout", text) && !string.Equals("LinkTitle", text))
			{
				text2 += "LinkToItem=\"TRUE\" ";
			}
		}
		else
		{
			SPFieldCollection fields2 = Fields;
			if (string.Equals("LinkFilename", FieldName) || (string.IsNullOrEmpty(FieldName) && fields2.GetFieldByInternalName("LinkFilename2", bThrowException: false) != null && BaseType == SPBaseType.DocumentLibrary))
			{
				text = "LinkFilename2";
			}
			else if (string.Equals("LinkDiscussionTitle", FieldName) || (string.IsNullOrEmpty(FieldName) && fields2.GetFieldByInternalName("LinkDiscussionTitle2", bThrowException: false) != null))
			{
				text = "LinkDiscussionTitle2";
			}
			else if (string.Equals("DisplayResponse", FieldName) || (string.IsNullOrEmpty(FieldName) && fields2.GetFieldByInternalName("DisplayResponse2", bThrowException: false) != null))
			{
				text = "DisplayResponse2";
			}
			else if (string.Equals("RefWhereabout", FieldName) || (string.IsNullOrEmpty(FieldName) && fields2.GetFieldByInternalName("RefWhereabout2", bThrowException: false) != null))
			{
				text = "RefWhereabout2";
			}
			else if (string.Equals("LinkTitle", FieldName) || (string.IsNullOrEmpty(FieldName) && fields2.GetFieldByInternalName("LinkTitle2", bThrowException: false) != null))
			{
				text = "LinkTitle2";
			}
			else if (string.Equals("URLwMenu", FieldName) || (string.IsNullOrEmpty(FieldName) && fields2.GetFieldByInternalName("URLwMenu2", bThrowException: false) != null))
			{
				text = "URLwMenu2";
			}
			else
			{
				text2 = " ListItemMenu=\"TRUE\" LinkToItem=\"TRUE\"";
				useXslRendering = true;
			}
		}
		qry.ViewFields = "<FieldRef Name=\"" + text + "\"" + text2 + " />";
		if (!HasExternalDataSource)
		{
			qry.ViewFields += "<FieldRef Name=\"FileLeafRef\" Explicit=\"TRUE\"/><FieldRef Name=\"FSObjType\" Explicit=\"TRUE\"/><FieldRef Name=\"Created_x0020_Date\" Explicit=\"TRUE\"/><FieldRef Name=\"FileRef\" Explicit=\"TRUE\"/><FieldRef Name=\"FileDirRef\" Explicit=\"TRUE\"/><FieldRef Name=\"ID\" Explicit=\"TRUE\"/><FieldRef Name=\"ServerUrl\" Explicit=\"TRUE\"/><FieldRef Name=\"HTML_x0020_File_x0020_Type\" Explicit=\"TRUE\"/><FieldRef Name=\"File_x0020_Type\" Explicit=\"TRUE\"/><FieldRef Name=\"PermMask\" Explicit=\"TRUE\"/><FieldRef Name=\"Author\" Explicit=\"TRUE\"/><FieldRef Name=\"CheckedOutUserId\" Explicit=\"TRUE\"/><FieldRef Name=\"_SourceUrl\" Explicit=\"TRUE\"/><FieldRef Name=\"_HasCopyDestinations\" Explicit=\"TRUE\"/><FieldRef Name=\"_CopySource\" Explicit=\"TRUE\"/><FieldRef Name=\"_ModerationStatus\" Explicit=\"TRUE\"/><FieldRef Name=\"_UIVersion\" Explicit=\"TRUE\"/><FieldRef Name=\"ContentTypeId\" Explicit=\"TRUE\"/>";
		}
		if (ItemId != null)
		{
			if (HasExternalDataSource)
			{
				qry.Query = "<Where><Eq><FieldRef Name='BdcIdentity'/><Value Type='Text'>" + SPHttpUtility.UrlKeyValueDecode(ItemId) + "</Value></Eq></Where>";
			}
			else
			{
				qry.Query = "<Where><Eq><FieldRef Name='ID'/><Value Type='Counter'>" + ItemId + "</Value></Eq></Where>";
			}
		}
		EnsureEcbViewFieldsInOverrideSelectCommand(View, qry);
	}

	private void EnsureEcbViewFieldsInOverrideSelectCommand(SPView view, SPQuery qry)
	{
		string text = string.Empty;
		string text2 = string.Empty;
		try
		{
			SPFieldCollection fields = Fields;
			if (view == null || string.IsNullOrEmpty(view.OverrideSelectCommand) || qry == null || string.IsNullOrEmpty(qry.ViewFields) || fields.GetFieldByInternalName("CheckedOutUserId", bThrowException: false) == null)
			{
				return;
			}
			text = view.OverrideSelectCommand;
			text2 = qry.ViewFields;
			int num = text.IndexOf("<ViewFields>", StringComparison.OrdinalIgnoreCase);
			int num2 = text.IndexOf("</ViewFields>", StringComparison.OrdinalIgnoreCase);
			if (num > 0 && num2 > 0)
			{
				int count = num2 - num;
				int num3 = text.IndexOf("CheckedOutUserId", num, count, StringComparison.OrdinalIgnoreCase);
				if (-1 == num3)
				{
					string text3 = text.Substring(0, num + "<ViewFields>".Length) + qry.ViewFields + text.Substring(num2);
					ULS.SendTraceTag(4203344u, ULSCat.msoulscat_WSS_WebControls, ULSTraceLevel.Medium, "InplaceViewEditor.EnsureEcbViewFieldsInOverrideSelectCommand: Replaced ViewFields with [{0}] in OverrideSelectCommand for ECB menu [{1}].  New OverrideSelectCommand[{2}]", qry.ViewFields, text, text3);
					view.OverrideSelectCommand = text3;
				}
			}
		}
		catch (Exception ex)
		{
			ULS.SendTraceTag(4203345u, ULSCat.msoulscat_WSS_WebControls, ULSTraceLevel.High, "InplaceViewEditor.EnsureEcbViewFieldsInOverrideSelectCommand: Failed add ECB ViewFields [{0}] to OverrideSelectCommand for ECB menu [{1}]: {2}", text2, text, ex.ToString());
		}
	}

	public string RenderListData(string viewXml, Guid viewId)
	{
		return RenderListData(viewXml, Views[viewId]);
	}

	private string RenderListDataPrivate(XsltListViewWebPart xslWebPart, SPView view, TextWriter writer)
	{
		StringWriter stringWriter = null;
		if (writer == null)
		{
			stringWriter = new StringWriter(CultureInfo.InvariantCulture);
			writer = stringWriter;
		}
		RenderListData(xslWebPart, view, writer);
		return stringWriter?.ToString();
	}

	private void OutputFieldList(TextWriter output, XmlNodeList fieldList, SPView view, XsltListViewWebPart webpart, bool bGroupField, bool bHasFilterRender)
	{
		int num = 0;
		foreach (XmlNode field in fieldList)
		{
			int num2 = 0;
			bool flag = true;
			output.Write("{");
			foreach (XmlAttribute attribute in field.Attributes)
			{
				if (flag)
				{
					flag = false;
				}
				else
				{
					output.Write(",\n");
				}
				output.Write("\"");
				string text = attribute.Name;
				if (string.CompareOrdinal(text, "ListItemMenu") == 0)
				{
					text = "listItemMenu";
				}
				output.Write(text);
				output.Write("\": \"");
				output.Write(JsonWriter.EscapeJScriptString(attribute.Value));
				output.Write("\"");
				num2++;
			}
			if (bGroupField)
			{
				output.Write(",\n\"GroupField\" : \"TRUE\"");
			}
			if (bHasFilterRender)
			{
				output.Write(",\n\"Filter\" : \"");
				output.Write(JsonWriter.EscapeJScriptString(SPListNavigator.RenderFilter(field.Attributes["Name"].Value, view, webpart)));
				output.Write("\"");
			}
			XmlAttribute xmlAttribute2 = field.Attributes["Type"];
			if (xmlAttribute2 != null && xmlAttribute2.Value == "Choice" && view.ParentList.Fields.TryGetFieldByStaticName(field.Attributes["Name"].Value) is SPFieldMultiChoice { Choices: var choices })
			{
				output.Write(",\n\"Choices\" : [");
				flag = true;
				StringEnumerator enumerator3 = choices.GetEnumerator();
				try
				{
					while (enumerator3.MoveNext())
					{
						string current = enumerator3.Current;
						if (flag)
						{
							flag = false;
						}
						else
						{
							output.Write(", ");
						}
						output.Write("\"");
						output.Write(JsonWriter.EscapeJScriptString(current));
						output.Write("\"");
					}
				}
				finally
				{
					if (enumerator3 is IDisposable disposable)
					{
						disposable.Dispose();
					}
				}
				output.Write("]");
			}
			output.Write("}\n");
			num++;
			if (num < fieldList.Count)
			{
				output.Write(",");
			}
		}
	}

	private void OutputArgument(ArgumentClassWrapper arc, TextWriter output, string argumentName)
	{
		OutputArgument(arc, output, argumentName, bCheckNull: false);
	}

	private void OutputArgument(ArgumentClassWrapper arc, TextWriter output, string argumentName, bool bCheckNull, bool bEncode = false)
	{
		string text = arc.GetParameter(argumentName, string.Empty) as string;
		if (!bCheckNull || !string.IsNullOrEmpty(text))
		{
			output.Write(",\"");
			output.Write(argumentName);
			output.Write("\" : \"");
			if (bEncode)
			{
				output.Write(JsonWriter.EscapeJScriptString(text));
			}
			else
			{
				output.Write(arc.GetParameter(argumentName, string.Empty));
			}
			output.Write("\"\n");
		}
	}

	private void RenderRequiredFields(TextWriter output)
	{
		if (SPKillSwitch.IsActivated(s_guidReturnRequiredFields, "07/25/2017", "Return required fields") || HasExternalDataSource || Fields.FieldsSafeArray == null)
		{
			return;
		}
		output.Write("\"RequiredFields\" : [");
		bool flag = true;
		for (int i = 0; i < Fields.FieldsSafeArray.Dimension1Length; i++)
		{
			if (!SPField.GetBoolValueFromString((string)Fields.FieldsSafeArray[7, i], Fields.Web.UICulture.LCID))
			{
				continue;
			}
			string text = (string)Fields.FieldsSafeArray[0, i];
			if (!(text == "Title") && !(text == "FileLeafRef"))
			{
				if (flag)
				{
					flag = false;
				}
				else
				{
					output.Write(", ");
				}
				output.Write("\"");
				output.Write((string)Fields.FieldsSafeArray[0, i]);
				output.Write("\"");
			}
		}
		output.Write("],");
	}

	internal void RenderListSchema(XsltListViewWebPart xslWebPart, SPView view, TextWriter output)
	{
		if (xslWebPart == null || output == null || view == null)
		{
			return;
		}
		ArgumentClassWrapper arc = xslWebPart.Arc;
		bool flag = arc.GetParameter("Filter", string.Empty) as string == "1";
		output.Write("{ \"Field\": [ \n");
		XmlNodeList xmlNodeList = xslWebPart.ListViewXmlDom.SelectNodes("ViewFields/FieldRef[not(@Explicit='TRUE')]");
		XmlNodeList xmlNodeList2 = xslWebPart.ListViewXmlDom.SelectNodes("ViewFields/FieldRef[@Explicit='TRUE'] | Query/GroupBy/FieldRef[not(@Name=ViewFields/FieldRef/@Name)]");
		OutputFieldList(output, xmlNodeList, view, xslWebPart, bGroupField: false, flag);
		if (xmlNodeList2.Count > 0 && xmlNodeList.Count > 0)
		{
			output.Write(",");
		}
		OutputFieldList(output, xmlNodeList2, view, xslWebPart, bGroupField: true, flag);
		if (!string.IsNullOrEmpty(m_groupName))
		{
			xmlNodeList2 = xslWebPart.ListViewXmlDom.SelectNodes("Query/OrderBy/FieldRef[@Name='" + m_groupName + "']");
			if (xmlNodeList2.Count > 0 && xmlNodeList.Count > 0)
			{
				output.Write(",");
			}
			OutputFieldList(output, xmlNodeList2, view, xslWebPart, bGroupField: true, flag);
		}
		output.Write("],");
		XmlNodeList xmlNodeList3 = xslWebPart.ListViewXmlDom.SelectNodes("Aggregations/FieldRef");
		if (xmlNodeList3.Count > 0)
		{
			output.Write("\"Aggregate\" : {");
			int num = 0;
			foreach (XmlNode item in xmlNodeList3)
			{
				output.Write("\"");
				output.Write(item.Attributes["Name"].Value);
				output.Write("\" : \"");
				output.Write(item.Attributes["Type"].Value);
				output.Write("\"");
				num++;
				if (num < xmlNodeList3.Count)
				{
					output.Write(",");
				}
			}
			output.Write("},");
		}
		RenderRequiredFields(output);
		if (!string.IsNullOrEmpty(xslWebPart.JSLink))
		{
			xslWebPart.fieldJSLinkUrls.Add(xslWebPart.JSLink);
		}
		if (xslWebPart.fieldJSLinkUrls.Count > 0)
		{
			output.Write("\"JSLink\" : [");
			bool flag2 = true;
			foreach (string fieldJSLinkUrl in xslWebPart.fieldJSLinkUrls)
			{
				string[] array = fieldJSLinkUrl.Split('|');
				string[] array2 = array;
				foreach (string text2 in array2)
				{
					if (!(text2 == "clienttemplates.js") && !string.IsNullOrEmpty(text2))
					{
						if (flag2)
						{
							flag2 = false;
						}
						else
						{
							output.Write(", ");
						}
						output.Write("\"");
						string text3 = text2;
						if (text3.StartsWith("~", StringComparison.OrdinalIgnoreCase))
						{
							text3 = Microsoft.SharePoint.Utilities.SPUtility.GetServerRelativeUrlFromPrefixedUrl(text3);
						}
						output.Write(JsonWriter.EscapeJScriptString(SPHttpUtility.UrlPathEncode(text3, allowHashParameter: false)));
						output.Write("\"");
					}
				}
			}
			output.Write("],");
		}
		output.Write("\"LCID\" : \"");
		output.Write(arc.GetParameter("LCID", string.Empty));
		output.Write("\"");
		OutputArgument(arc, output, "Userid");
		if (!SPKillSwitch.IsActivated(s_guidEncodePagePath, "9/25/2016", "Encode Page Path"))
		{
			OutputArgument(arc, output, "PagePath", bCheckNull: false, bEncode: true);
		}
		else
		{
			OutputArgument(arc, output, "PagePath");
		}
		OutputArgument(arc, output, "ShowWebPart");
		OutputArgument(arc, output, "View");
		OutputArgument(arc, output, "RootFolderParam");
		OutputArgument(arc, output, "FieldSortParam");
		OutputArgument(arc, output, "HttpVDir");
		OutputArgument(arc, output, "IsDocLib");
		OutputArgument(arc, output, "IRMEnabled", bCheckNull: true);
		output.Write(",\"UIVersion\" : \"");
		output.Write(arc.GetParameter("MasterVersion", string.Empty));
		output.Write("\",\"NoListItem\" : \"");
		object parameter = arc.GetParameter("NoAnnouncements", string.Empty);
		output.Write(JsonWriter.EscapeJScriptString((parameter != null) ? parameter.ToString() : string.Empty));
		output.Write("\",\"NoListItemHowTo\" : \"");
		parameter = arc.GetParameter("NoAnnouncementsHowTo", string.Empty);
		output.Write(JsonWriter.EscapeJScriptString((parameter != null) ? parameter.ToString() : string.Empty));
		output.Write("\"");
		Guid tenantId = Guid.Empty;
		SPWeb parentWeb = ParentWeb;
		if (parentWeb.Site.SiteSubscription != null)
		{
			tenantId = parentWeb.Site.SiteSubscription.Id.Id;
		}
		if (SPIrmSettingsHelper.IsRMSSettingsUIEnabled(tenantId) && SPIrmSettingsHelper.IsSiteSubscriptionIrmEnabled(parentWeb))
		{
			string supportedExtensions = SPInformationRightsManagementSettingsCommon.SupportedExtensions;
			output.Write(",\"RmsSupportedExtensions\" : \"");
			output.Write(JsonWriter.EscapeJScriptString(supportedExtensions));
			output.Write("\"");
		}
		XmlNode xmlNode2 = xslWebPart.ListViewXmlDom.SelectSingleNode("List");
		string[] array3 = new string[3] { "DefaultItemOpen", "ForceCheckout", "Direction" };
		foreach (string text4 in array3)
		{
			output.Write(",\"" + text4 + "\" : \"");
			if (xmlNode2 != null)
			{
				XmlAttribute xmlAttribute = xmlNode2.Attributes[text4];
				if (xmlAttribute != null)
				{
					output.Write(xmlAttribute.Value);
				}
			}
			output.Write("\"");
		}
		if (xslWebPart != null && xslWebPart.ShouldRenderAsParentHierarchy)
		{
			output.Write(",\"UseParentHierarchy\" : \"");
			output.Write(xslWebPart.ShouldRenderAsParentHierarchy ? "1" : "");
			output.Write("\"");
			StringCollection stringCollection = view.ViewFields.ToStringCollection();
			string value = null;
			if (stringCollection.Contains("LinkTitle"))
			{
				value = "LinkTitle";
			}
			else if (stringCollection.Contains("LinkTitleNoMenu"))
			{
				value = "LinkTitleNoMenu";
			}
			else if (stringCollection.Contains("Title"))
			{
				value = "Title";
			}
			if (!string.IsNullOrEmpty(value))
			{
				output.Write(",\"ParentHierarchyDisplayField\" : \"");
				output.Write(value);
				output.Write("\"");
			}
		}
		bool flag3 = false;
		if (view != null)
		{
			if (view.TabularView)
			{
				flag3 = true;
			}
		}
		else
		{
			XmlNode namedItem = xslWebPart.ListViewXmlDom.Attributes.GetNamedItem("TabularView");
			if (namedItem == null || string.Compare(namedItem.Value, "FALSE", StringComparison.OrdinalIgnoreCase) != 0)
			{
				XmlNode namedItem2 = xslWebPart.ListViewXmlDom.Attributes.GetNamedItem("BaseViewID");
				if (namedItem2 == null || !(namedItem2.Value == "0"))
				{
					flag3 = true;
				}
			}
		}
		output.Write(",\"TabularView\" : \"");
		output.Write(flag3 ? "1" : "0");
		output.Write("\"");
		output.Write(",\"ItemCount\" : \"");
		output.Write(ItemCount);
		output.Write("\"");
		if (!SPKillSwitch.IsActivated(s_guidReturnViewCustomFormatter, "11/04/2017", "Return view customformatter") && view != null && !string.IsNullOrEmpty(view.CustomFormatter))
		{
			output.Write(",\"CustomFormatter\" : \"");
			output.Write(JsonWriter.EscapeJScriptString(view.CustomFormatter));
			output.Write("\"");
		}
		if (!SPKillSwitch.IsActivated(s_guidReturnViewColumnWidth, "03/16/2018", "Return view ColumnWidth") && view != null && !string.IsNullOrEmpty(view.ColumnWidth))
		{
			output.Write(",\"ColumnWidth\" : \"");
			output.Write(JsonWriter.EscapeJScriptString(view.ColumnWidth));
			output.Write("\"");
		}
		string text5 = arc.GetParameter("EffectivePresenceEnabled", string.Empty) as string;
		if (!string.IsNullOrEmpty(text5) && text5 == "1")
		{
			output.Write(",\"EffectivePresenceEnabled\" : \"");
			output.Write(arc.GetParameter("EffectivePresenceEnabled", string.Empty));
			output.Write("\"");
		}
		if (flag)
		{
			OutputArgument(arc, output, "Filter");
		}
		OutputArgument(arc, output, "PresenceAlt", bCheckNull: true);
		OutputArgument(arc, output, "UserVanilla", bCheckNull: true);
		OutputArgument(arc, output, "UserDispUrl", bCheckNull: true);
		OutputArgument(arc, output, "SelectedID", bCheckNull: true);
		OutputArgument(arc, output, "ListRight_AddListItems", bCheckNull: true);
		OutputArgument(arc, output, "FolderRight_AddListItems", bCheckNull: true);
		if (xslWebPart.InplaceSearchEnabled)
		{
			output.Write(",\"InplaceSearchEnabled\" : \"1\"\n");
		}
		if (xslWebPart.hasTitleField)
		{
			output.Write(",\"HasTitle\" : \"1\"\n");
		}
		if (view.ViewSupportsStrikeThroughOnCompleted)
		{
			output.Write(",\"StrikeThroughOnCompletedEnabled\" : \"1\"\n");
		}
		if (xslWebPart.ClientRender && !xslWebPart.DisableViewSelectorMenu)
		{
			if (xslWebPart.UseFullPivotViewSelector)
			{
				OutputArgument(arc, output, "RenderViewSelectorPivotMenu", bCheckNull: true);
				OutputArgument(arc, output, "ViewSelectorPivotMenuOptions", bCheckNull: true);
			}
			else
			{
				OutputArgument(arc, output, "RenderViewSelectorPivotMenuAsync", bCheckNull: true);
				OutputArgument(arc, output, "ViewSelector_ViewParameters", bCheckNull: true);
			}
		}
		OutputArgument(arc, output, "RenderSaveAsNewViewButton", bCheckNull: true);
		XmlNode xmlNode3 = xslWebPart.ListViewXmlDom.SelectSingleNode("Query/GroupBy/FieldRef[1]");
		string value2 = ((xmlNode3 != null) ? xmlNode3.Attributes["Name"].Value : string.Empty);
		if (string.IsNullOrEmpty(value2))
		{
			value2 = m_groupName;
		}
		if (!string.IsNullOrEmpty(value2))
		{
			output.Write(",\"group1\" : \"");
			output.Write(value2);
			output.Write("\"");
		}
		XmlNode xmlNode4 = xslWebPart.ListViewXmlDom.SelectSingleNode("Query/GroupBy/FieldRef[2]");
		if (xmlNode4 != null)
		{
			output.Write(",\"group2\" : \"");
			output.Write(xmlNode4.Attributes["Name"].Value);
			output.Write("\"");
		}
		XmlNode xmlNode5 = xslWebPart.ListViewXmlDom.SelectSingleNode("Query/GroupBy[@Collapse='TRUE']");
		if (xmlNode5 != null)
		{
			output.Write(",\"Collapse\" : \"TRUE\"");
		}
		output.Write(",\"Toolbar\" : \"");
		output.Write(view.ToolbarType);
		output.WriteLine("\"");
		if (xslWebPart.SPList != null && xslWebPart.SPList.FetchPropertyBagForListView)
		{
			output.Write(",\"PropertyBag\" : ");
			output.Write("{");
			IDictionaryEnumerator enumerator3 = xslWebPart.SPList.Properties.GetEnumerator();
			bool flag4 = true;
			while (enumerator3.MoveNext())
			{
				string text6 = enumerator3.Key.ToString();
				if (!string.IsNullOrEmpty(text6))
				{
					if (flag4)
					{
						flag4 = false;
					}
					else
					{
						output.Write(",");
					}
					output.Write("\"");
					output.Write(JsonWriter.EscapeJScriptString(text6));
					output.Write("\":\"");
					string text7 = ((enumerator3.Value != null) ? enumerator3.Value.ToString() : string.Empty);
					if (!string.IsNullOrEmpty(text7))
					{
						output.Write(JsonWriter.EscapeJScriptString(text7));
					}
					output.Write("\"");
				}
			}
			output.Write("}");
		}
		if (SPContext.Current != null && VariantConfiguration.IsExpFeatureToggleEnabled(SPContext.Current, ExpFeatureId.MediaTAEnableDriveToken) && xslWebPart.RenderListDataParameters != null && xslWebPart.RenderListDataParameters.RenderOptions.HasFlag(SPRenderListDataOptions.EnableMediaTAUrls) && xslWebPart.SPList != null && xslWebPart.SPList.BaseType == SPBaseType.DocumentLibrary && xslWebPart.SPList.ParentWeb != null && xslWebPart.SPList.ParentWeb.Site != null)
		{
			Guid iD = xslWebPart.SPList.ID;
			_ = xslWebPart.SPList.ParentWeb.ID;
			Guid iD2 = xslWebPart.SPList.ParentWeb.Site.ID;
			string serverUrl = xslWebPart.SPList.ParentWeb.Site.ServerUrl;
			RenderMediaTAServiceInListSchema(output, xslWebPart.SPList.ParentWeb, iD2, iD, serverUrl);
		}
		output.Write("}");
	}

	private static void RenderMediaTAServiceInListSchema(TextWriter output, SPWeb spWeb, Guid siteId, Guid listId, string spServerHostUrl)
	{
		string text = string.Empty;
		if (output == null)
		{
			text = "output";
		}
		else if (spWeb == null)
		{
			text = "SPWeb";
		}
		else if (siteId == Guid.Empty)
		{
			text = "Site ID";
		}
		else if (listId == Guid.Empty)
		{
			text = "List ID";
		}
		else if (string.IsNullOrWhiteSpace(spServerHostUrl))
		{
			text = "SP ServerHost Url";
		}
		if (!string.IsNullOrEmpty(text))
		{
			ULS.SendTraceTag(21378458u, ULSCat.msoulscat_WSS_MicroServices, ULSTraceLevel.High, "{0}: {1} is null", "splist:RenderMediaTAServiceInListSchema", text);
			return;
		}
		Dictionary<string, string> listSchemaData;
		try
		{
			listSchemaData = MediaTAUrlGenerator.GetListSchemaData(spWeb, siteId, listId, spServerHostUrl);
		}
		catch (Exception ex)
		{
			ULS.SendTraceTag(21378459u, ULSCat.msoulscat_WSS_MicroServices, ULSTraceLevel.Unexpected, "Exception in RenderMediaTAServiceInListSchema: {0}", ex.ToString());
			return;
		}
		foreach (KeyValuePair<string, string> item in listSchemaData)
		{
			output.Write(string.Format(CultureInfo.InvariantCulture, ", \"{0}\" : \"", new object[1] { item.Key }));
			output.Write(JsonWriter.EscapeJScriptString(item.Value));
			output.WriteLine("\"");
		}
	}

	[SuppressPoundPercentUnsafeRef(new string[] { "decd4a3a-b1c8-4e9f-951a-fb21dbc1cd94" })]
	private void RenderParentFolderInfo(SPResourcePath rootfolder, TextWriter output)
	{
		if (SPResourcePath.IsNullOrEmpty(rootfolder))
		{
			return;
		}
		SPFolder sPFolder = new SPFolder(ParentWeb, rootfolder, bServerRel: true, Guid.Empty);
		if (string.Equals(sPFolder.ServerRelativeUrl, sPFolder.ParentWeb.RootFolder.ServerRelativeUrl, StringComparison.InvariantCultureIgnoreCase) || !sPFolder.Exists)
		{
			return;
		}
		bool flag = true;
		string empty = string.Empty;
		try
		{
			do
			{
				sPFolder = sPFolder.ParentFolder;
				empty = sPFolder.ServerRelativeUrl;
				ulong effectiveRawPermissions = (ulong)sPFolder.EffectiveRawPermissions;
				if (effectiveRawPermissions != 0)
				{
					if (flag)
					{
						flag = false;
						output.WriteLine(", ");
						output.WriteLine("\"ParentInfo\":{\"ParentFolderInfo\": [");
						output.WriteLine("{");
					}
					else
					{
						output.WriteLine(",{");
					}
					output.WriteLine("\"{0}\": \"{1}\",", JsonWriter.EscapeJScriptString("ServerRelativeUrl"), JsonWriter.EscapeJScriptString(empty));
					output.WriteLine("\"{0}\": \"{1}\"", JsonWriter.EscapeJScriptString("Permissions"), JsonWriter.EscapeJScriptString(effectiveRawPermissions.ToString("x", NumberFormatInfo.InvariantInfo)));
					output.WriteLine("}");
					continue;
				}
				break;
			}
			while (!string.Equals(sPFolder.ServerRelativeUrl, sPFolder.ParentWeb.RootFolder.ServerRelativeUrl, StringComparison.InvariantCultureIgnoreCase));
		}
		catch (UnauthorizedAccessException ex)
		{
			ULS.SendTraceTag(19708126u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "Unauthorized to access parent spFolder permission : {0} ", ex.Message);
		}
		finally
		{
			if (!flag)
			{
				output.WriteLine("]}");
			}
		}
	}

	[SuppressPoundPercentUnsafeRef(new string[] { "6c8a13aa-3755-4381-9241-02d009a462dd" })]
	private void RenderFolderPermissions(SPResourcePath rootfolder, TextWriter output)
	{
		SPContext current = SPContext.Current;
		ulong num = 0uL;
		if (current != null && (rootfolder.DecodedUrl.Equals(current.QueryStringRootFolderUrl) || (rootfolder.DecodedUrl.Equals("*") && current.QueryStringRootFolderUrl.Equals(""))))
		{
			num = (ulong)EffectiveFolderPermissions;
		}
		else
		{
			SPResourcePath strUrl = (SPResourcePath.IsNullOrEmpty(rootfolder) ? RootFolderPath : rootfolder);
			SPFolder sPFolder = new SPFolder(ParentWeb, strUrl, bServerRel: true, Guid.Empty);
			if (sPFolder.Exists)
			{
				num = (ulong)sPFolder.EffectiveRawPermissions;
			}
		}
		output.WriteLine("\"FolderPermissions\" : \"0x{0}\"", num.ToString("x", NumberFormatInfo.InvariantInfo));
	}

	private string GetListAuthor()
	{
		try
		{
			return Author.Name;
		}
		catch
		{
			return string.Empty;
		}
	}

	[PoundPercentUnsafe(ID = "a5eb546f-fb48-44af-9e92-3a7d812bb89a", AlternateNotImplemented = true)]
	internal string GetDefaultViewItemUrl()
	{
		string text = DefaultDisplayFormUrl;
		if (string.IsNullOrEmpty(text))
		{
			text = string.Empty;
		}
		return text;
	}

	internal uint GetCRC()
	{
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.Append(NoCrawl.ToString());
		stringBuilder.Append(ReadSecurity.ToString());
		stringBuilder.Append(GetDefaultViewItemUrl());
		stringBuilder.Append(UseFormsForDisplay.ToString());
		stringBuilder.Append(DraftVersionVisibility.ToString());
		try
		{
			foreach (SPField field in Fields)
			{
				if (field.NoCrawl)
				{
					stringBuilder.Append(field.Id.ToString("N"));
				}
			}
		}
		catch (OutOfMemoryException)
		{
			throw;
		}
		stringBuilder.Append(SearchVersion.ToString(CultureInfo.InvariantCulture));
		return (uint)stringBuilder.ToString().GetHashCode();
	}

	internal static bool IsViewExcluded(SPView spView)
	{
		if (!spView.PersonalView)
		{
			return spView.Hidden;
		}
		return true;
	}

	[SubsetCallableExcludeMember(SubsetCallableExcludeMemberType.PerSpec)]
	internal void Search_GetXml(XmlTextWriter w)
	{
		if (!SPKillSwitch.IsActivated(s_guidThrowForNoIndexableContent, "9/25/2017", "CPS - throw for non-indexable content"))
		{
			bool flag = false;
			if (Hidden)
			{
				ULS.SendTraceTag(24949847u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "The list with ID {0} is hidden. Send empty xml.", ID.ToString("B"));
				flag = true;
			}
			else if (NoCrawl)
			{
				ULS.SendTraceTag(24949848u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "The list with ID {0} is set with NoCrawl = true. Send empty xml.", ID.ToString("B"));
				flag = true;
			}
			if (flag)
			{
				if (!SPKillSwitch.IsActivated(s_guidSendDoNotCrawlForNoIndexableContent, "10/19/2017", "CPS - send do not crawl for non-indexable content"))
				{
					w.WriteStartElement("DoNotCrawl");
					w.WriteEndElement();
					return;
				}
				throw new SPException("The list is set with NoCrawl = true, should not be crawled.", -2130575225);
			}
		}
		w.WriteStartElement("List");
		w.WriteStartElement("Metadata");
		bool flag2 = false;
		bool flag3 = true;
		flag2 = AnonymousPermMask64 != SPBasePermissions.EmptyMask;
		flag3 = (AnonymousPermMask64 & SPBasePermissions.ViewListItems) != 0;
		SPBasePermissions anonymousPermMask = AnonymousPermMask64;
		w.WriteAttributeString("ID", ID.ToString("B"));
		w.WriteAttributeString("LastModified", LastItemModifiedDate.ToString("u", CultureInfo.InvariantCulture));
		Guid id = new Guid("17ce30d6-5be7-4b66-8ca8-a2b0b0683cc5");
		if (!SPKillSwitch.IsActivated(id, "02/05/2018", "CPS - Send title and description with LCID check "))
		{
			w.WriteAttributeString("Title", TitleNoResource);
			w.WriteAttributeString("Description", DescriptionNoResource);
		}
		else
		{
			w.WriteAttributeString("Title", Title);
			w.WriteAttributeString("Description", Description);
		}
		bool flag4 = !(ParentWeb.Site.WebApplication is SPAdministrationWebApplication) && ParentWeb.Site.WebApplication.IsAnonymousEnabledOnAnyZone() && SPSecurity.WebConfigAllowsAnonymous;
		w.WriteAttributeString("DefaultTitle", (!HasUpdatedTitle).ToString());
		w.WriteAttributeString("BaseType", BaseType.ToString());
		w.WriteAttributeString("BaseTemplate", BaseTemplate.ToString());
		w.WriteAttributeString("DefaultViewUrl", (DefaultViewUrl == null) ? RootFolderUrl : DefaultViewUrl);
		w.WriteAttributeString("DefaultViewItemUrl", GetDefaultViewItemUrl());
		w.WriteAttributeString("RootFolder", RootFolder.Url);
		w.WriteAttributeString("RootFolderId", RootFolder.UniqueId.ToString("B"));
		w.WriteAttributeString("Author", GetListAuthor());
		w.WriteAttributeString("ItemCount", ItemCount.ToString(CultureInfo.InvariantCulture));
		w.WriteAttributeString("ReadSecurity", ReadSecurity.ToString(CultureInfo.InvariantCulture));
		if (flag4)
		{
			w.WriteAttributeString("AllowAnonymousAccess", flag2.ToString());
			w.WriteAttributeString("AnonymousViewListItems", flag3.ToString());
			w.WriteAttributeString("AnonymousPermMask", anonymousPermMask.ToString("d"));
		}
		else
		{
			w.WriteAttributeString("AllowAnonymousAccess", false.ToString());
			w.WriteAttributeString("AnonymousViewListItems", false.ToString());
			w.WriteAttributeString("AnonymousPermMask", SPBasePermissions.EmptyMask.ToString("d"));
		}
		w.WriteAttributeString("AnonymousPermMaskRaw", AnonymousPermMask64.ToString("d"));
		w.WriteAttributeString("CRC", GetCRC().ToString(CultureInfo.InvariantCulture));
		w.WriteAttributeString("NoIndex", NoCrawl.ToString());
		w.WriteAttributeString("UseFormsForDisplay", UseFormsForDisplay.ToString());
		w.WriteAttributeString("CrawlNonDefaultViews", CrawlNonDefaultViews.ToString());
		using (new SPSecurity.SuppressAccessDeniedRedirectInScope())
		{
			w.WriteAttributeString("ScopeID", RoleAssignments.Id.ToString("B"));
		}
		if (IrmEnabled && !IrmExpire)
		{
			w.WriteAttributeString("IsIRMProtected", true.ToString());
			w.WriteAttributeString("IRMPolicyTitle", InformationRightsManagementSettings.PolicyTitle);
		}
		SPGlobal.SearchXMLHelper.WriteIndexedProperties(w, IndexedRootFolderPropertyKeys, RootFolder.Properties);
		w.WriteEndElement();
		using (new SPSecurity.SuppressAccessDeniedRedirectInScope())
		{
			w.WriteStartElement("ACL");
			RoleAssignments.GetXml(w, SPRoleAssignmentCollection.GetXmlFlags.IncludeDenyMask);
			w.WriteEndElement();
		}
		w.WriteStartElement("Views");
		foreach (SPView view in Views)
		{
			try
			{
				if (!IsViewExcluded(view))
				{
					string url = view.Url;
					string value = view.ID.ToString("B");
					string title = view.Title;
					bool allowedInRootOfList = view.AllowedInRootOfList;
					w.WriteStartElement("View");
					w.WriteAttributeString("URL", url);
					w.WriteAttributeString("ID", value);
					w.WriteAttributeString("Title", title);
					w.WriteAttributeString("AllowedInRoot", allowedInRootOfList.ToString());
					w.WriteEndElement();
				}
			}
			catch (OutOfMemoryException)
			{
				throw;
			}
			catch (Exception ex2)
			{
				ULS.SendTraceTag(18216929u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.High, "Exception writing view XML in GetListXml for list ID={0}. {1}", ID.ToString("B"), ex2);
			}
		}
		w.WriteEndElement();
		w.WriteStartElement("Schema");
		foreach (SPField field in Fields)
		{
			bool flag5 = BaseType == SPBaseType.Survey && !field.FromBaseType;
			if ((field.Hidden || field.NoCrawl) && !(field.InternalName == "AccessPolicy"))
			{
				continue;
			}
			w.WriteStartElement("Field");
			w.WriteAttributeString("Name", field.InternalName);
			w.WriteAttributeString("Title", field.Title);
			w.WriteAttributeString("ID", field.Id.ToString("N"));
			w.WriteAttributeString("SourceId", field.SourceId);
			w.WriteAttributeString("Indexed", field.Indexed.ToString());
			if (field.Type == SPFieldType.Invalid)
			{
				try
				{
					w.WriteAttributeString("Type", field.FieldTypeDefinition.BaseRenderingTypeName);
					w.WriteAttributeString("TypeAsString", field.TypeAsString);
				}
				catch
				{
					w.WriteAttributeString("Type", field.Type.ToString());
				}
			}
			else
			{
				w.WriteAttributeString("Type", field.Type.ToString());
				w.WriteAttributeString("IsSurveyQuestion", flag5.ToString());
			}
			if (field is SPFieldMultiLineText { RichText: not false })
			{
				w.WriteAttributeString("IsRichText", true.ToString());
			}
			w.WriteAttributeString("IsMultiValued", field.IsMultiValued.ToString());
			w.WriteEndElement();
		}
		w.WriteEndElement();
		w.WriteEndElement();
	}

	[SubsetCallableExcludeMember(SubsetCallableExcludeMemberType.PerSpec)]
	internal void Search_GetItemXml(XmlTextWriter w, string uniqueId, bool securityOnly, bool removeInvalidXmlChars)
	{
		w.WriteStartElement("Item");
		SPListItem sPListItem = Search_GetItemByUniqueId(new Guid(uniqueId), securityOnly);
		if (sPListItem != null)
		{
			w.WriteStartElement("Metadata");
			w.WriteStartElement("Scope".ToLower(CultureInfo.InvariantCulture));
			bool flag = false;
			using (new SPSecurity.SuppressAccessDeniedRedirectInScope())
			{
				SPRoleAssignmentCollection roleAssignments = sPListItem.RoleAssignments;
				w.WriteAttributeString("ID".ToLowerInvariant(), roleAssignments.Id.ToString("B"));
				roleAssignments.GetXml(w, SPRoleAssignmentCollection.GetXmlFlags.IncludeDenyMask);
				flag = true;
			}
			if (!flag)
			{
				w.WriteAttributeString("ID".ToLower(CultureInfo.InvariantCulture), string.Empty);
			}
			w.WriteEndElement();
			w.WriteEndElement();
			XmlHelperFlags target = XmlHelperFlags.SkipFieldsWithInvalidName | XmlHelperFlags.ForceBrowserRender | XmlHelperFlags.IncludeDenyMask | XmlHelperFlags.TrimScopes;
			target = target.SetFlag(XmlHelperFlags.AllowRichText, set: true);
			target = target.SetFlag(XmlHelperFlags.RemoveInvalidXmlChars, removeInvalidXmlChars);
			using SPChunkedStringBuffer sPChunkedStringBuffer = sPListItem.GetXmlInternal(target);
			sPChunkedStringBuffer.WriteRaw(w);
		}
		w.WriteEndElement();
	}

	[SubsetCallableExcludeMember(SubsetCallableExcludeMemberType.PerSpec)]
	internal void Search_GetAttachmentsXml(XmlTextWriter w, string uniqueId)
	{
		w.WriteStartElement("Item");
		SPListItem sPListItem = Search_GetItemByUniqueId(new Guid(uniqueId), bSecurityOnly: false);
		if (sPListItem != null)
		{
			w.WriteAttributeString("Count", sPListItem.Attachments.Count.ToString());
			for (int i = 0; i < sPListItem.Attachments.Count; i++)
			{
				w.WriteStartElement("Attachment");
				w.WriteAttributeString("URL", sPListItem.Attachments.UrlPrefix + sPListItem.Attachments[i]);
				w.WriteEndElement();
			}
		}
		w.WriteEndElement();
	}

	internal bool RenderListData(XsltListViewWebPart xslWebPart, SPView view, TextWriter output)
	{
		if (xslWebPart == null || view == null || output == null)
		{
			return false;
		}
		IEnumerator<IHierarchyQueryNode> hierarchyNodes = null;
		bool flag = false;
		bool flag2 = xslWebPart.ShouldRenderAsParentHierarchy && xslWebPart.GridDataSerializer != null;
		if (flag2)
		{
			int num = SPRequestParameterUtility.GetValue<int>(xslWebPart.CurrentContext.Request, "FirstRow");
			if (num < 1)
			{
				num = 1;
			}
			hierarchyNodes = xslWebPart.GridDataSerializer.GetHierarchyQueryInterface().GetPagedHierachyRows(num - 1, (int)view.RowLimit).GetEnumerator();
		}
		SPListNavigator navigator = xslWebPart.SingleDataSource.GetXPathNavigator() as SPListNavigator;
		XmlDocument xmlDocument = null;
		output.Write("{ \"Row\" : \n");
		if (navigator == null || navigator.ListItems == null || (navigator.ListItems.Count == 0 && (!xslWebPart.IsModernUI || SPKillSwitch.IsActivated(s_guidSupportIncrementalFetch, "2/10/2016", "Support Incremental Fetch"))))
		{
			output.Write("[]");
			if (xslWebPart.ParameterValues.GetAt(DataFormWebPart.DVT_FILTERLINK) != null)
			{
				output.Write(",\"FilterLink\" : \"");
				output.Write(xslWebPart.ParameterValues.GetAt(DataFormWebPart.DVT_FILTERLINK));
				output.Write("\"");
			}
			if (SPContext.Current != null && VariantConfiguration.IsExpFeatureToggleEnabled(SPContext.Current, ExpFeatureId.OneDriveNext))
			{
				output.Write(",");
				RenderFolderPermissions(xslWebPart.RootFolderPath, output);
			}
			AddFilterFields(xslWebPart, output);
		}
		else
		{
			output.Write("[");
			Dictionary<int, int> idToRowIndexMap = null;
			if (xslWebPart.ShouldRenderAsParentHierarchy)
			{
				idToRowIndexMap = new Dictionary<int, int>();
				int num2 = -1;
				for (int i = 0; i < navigator.AttributeNames.Count; i++)
				{
					if (((SchemaFieldInfo)navigator.AttributeNames[i]).spField.Id == SPBuiltInFieldId.ID)
					{
						num2 = i;
						break;
					}
				}
				if (num2 < 0)
				{
					throw new InvalidOperationException("Can't create a hierarchy list without the ID field.");
				}
				for (int j = 0; j < navigator.ListItems.Count; j++)
				{
					navigator._rowIndex = j;
					idToRowIndexMap.Add(Convert.ToInt32(navigator.GetRowValue(num2), CultureInfo.InvariantCulture), j);
				}
			}
			Func<bool> func = ((hierarchyNodes != null) ? ((Func<bool>)delegate
			{
				if (hierarchyNodes.MoveNext())
				{
					navigator._rowIndex = idToRowIndexMap[(int)hierarchyNodes.Current.Key];
					return true;
				}
				return false;
			}) : ((Func<bool>)delegate
			{
				if (navigator._rowIndex + 1 < navigator.ListItems.Count)
				{
					navigator._rowIndex++;
					return true;
				}
				return false;
			}));
			PageImpressionList pageImpressionList = xslWebPart.AddPageImpressionList();
			string text = null;
			string text2 = null;
			bool flag3 = false;
			if (PageImpressionManager == null)
			{
				PageImpressionManager = PageImpressionManager.GetCurrent(xslWebPart.Page);
			}
			if (PageImpressionManager != null && PageImpressionManager.Page != null)
			{
				flag3 = PageImpressionManager.Page.IsPaging();
				text2 = PageImpressionManager.Page.PageCorrelationId.ToString();
				text = PageImpressionManager.Page.BasePageCorrelationId.ToString();
			}
			bool flag4 = true;
			navigator._rowIndex = -1;
			navigator._groupIndex = 0;
			bool flag5 = !ShowStubFiles && xslWebPart.IsModernUI && !SPRequestParameterUtility.GetValue<bool>(xslWebPart.CurrentContext.Request, "ShowStubFiles");
			while (func())
			{
				if (flag5 && navigator.IsStubFile())
				{
					continue;
				}
				PageImpressionListItem pageImpressionListItem = null;
				if (pageImpressionList != null)
				{
					pageImpressionListItem = pageImpressionList.AddListItem();
				}
				if (flag4)
				{
					output.WriteLine("{");
				}
				else
				{
					output.WriteLine(",{");
				}
				if (navigator._dsManager._groupInfo != null)
				{
					if (navigator.IsRowNewGroup(navigator._dsManager._groupInfo, navigator._dsManager._groupName))
					{
						navigator._groupIndex++;
						navigator._groupIndex2 = 1;
					}
					else if (navigator.IsRowNewGroup(navigator._dsManager._groupInfo2, navigator._dsManager._groupName2))
					{
						navigator._groupIndex2++;
					}
				}
				if (hierarchyNodes != null)
				{
					output.WriteLine("\"{0}\": \"{1}\",", JsonWriter.EscapeJScriptString("outlineLevel"), JsonWriter.EscapeJScriptString(hierarchyNodes.Current.OutlineLevel.ToString(CultureInfo.InvariantCulture)));
					if (hierarchyNodes.Current.IsParent)
					{
						output.WriteLine("\"{0}\": \"{1}\",", JsonWriter.EscapeJScriptString("isParent"), JsonWriter.EscapeJScriptString("1"));
					}
					if (hierarchyNodes.Current.ParentKey != null)
					{
						output.WriteLine("\"{0}\": \"{1}\",", JsonWriter.EscapeJScriptString("parentID"), JsonWriter.EscapeJScriptString(hierarchyNodes.Current.ParentKey.ToString()));
					}
					if (hierarchyNodes.Current.OutlineLevel > 1)
					{
						flag = true;
					}
				}
				bool flag6 = false;
				string originalValue = string.Empty;
				string bdcIdentity = string.Empty;
				ArrayList arrayList = new ArrayList(SPExternalList.AdditionalExternalListField.Keys);
				for (int num3 = 0; num3 < navigator.AttributeNames.Count; num3++)
				{
					SchemaFieldInfo schemaFieldInfo = (SchemaFieldInfo)navigator.AttributeNames[num3];
					SPField spField = schemaFieldInfo.spField;
					string empty = string.Empty;
					string fieldName = schemaFieldInfo.fieldName;
					try
					{
						if (spField == null || schemaFieldInfo.spField is SPBusinessDataField || spField.Type != SPFieldType.Invalid || !string.IsNullOrEmpty(spField.JSLink))
						{
							if (spField != null && spField.HasJSonRenderer && !schemaFieldInfo.bDotField && schemaFieldInfo.virtualField == VirtualFieldType.None && !spField.IsStrFileRef && !(spField is SPFieldModStat))
							{
								spField.IsXLVWPRendering = true;
								if (spField is SPFieldUser sPFieldUser)
								{
									sPFieldUser.m_listItems = navigator.ListItems;
									sPFieldUser.m_rowIndex = navigator._rowIndex;
									sPFieldUser.m_fieldIndex = schemaFieldInfo.fieldIndex;
								}
								object rowValue = navigator.GetRowValue(schemaFieldInfo);
								output.WriteLine("\"{0}\": {1}{2}", JsonWriter.EscapeJScriptString(schemaFieldInfo.fieldName), spField.RenderFieldValueAsJson(rowValue), (num3 < navigator.AttributeNames.Count - 1 || pageImpressionListItem != null) ? "," : string.Empty);
								pageImpressionListItem?.AddField(schemaFieldInfo.fieldName, rowValue);
								continue;
							}
							empty = schemaFieldInfo.fieldRenderer.RenderField(schemaFieldInfo, navigator);
							if (spField != null && spField.ParentList is SPDocumentLibrary && spField.InternalName == "FileLeafRef" && spField.Title == "Name" && Microsoft.SharePoint.Utilities.SPUtility.NeedsClientFileRestore(empty))
							{
								empty = Microsoft.SharePoint.Utilities.SPUtility.GetOriginalClientFilename(empty, encoded: false);
							}
						}
						else
						{
							if (xmlDocument == null)
							{
								string s = RenderAsHtml(new SPQuery(view), view, view.InternalName, forceXslView: true, ecbMode: false, renderEcb: false, ignoreQString: false, renderForRenderListData: true, forceXslRender: true);
								xmlDocument = new XmlDocument();
								using XmlTextReader xmlTextReader = new XmlTextReader(new StringReader(s));
								xmlTextReader.DtdProcessing = DtdProcessing.Prohibit;
								xmlDocument.Load(xmlTextReader);
							}
							string empty2 = string.Empty;
							empty2 = ((!HasExternalDataSource) ? navigator.ListItems[navigator._rowIndex].ID.ToString(NumberFormatInfo.InvariantInfo) : navigator.ListItems[navigator._rowIndex].m_bdcid);
							XmlNode xmlNode = xmlDocument.SelectSingleNode("rows/row/field[@name='" + schemaFieldInfo.spField.InternalName + "' and @rowid='" + empty2 + "']");
							empty = xmlNode.InnerText;
						}
					}
					catch (Exception)
					{
						empty = string.Empty;
					}
					pageImpressionListItem?.AddField(fieldName, empty);
					if (HasExternalDataSource)
					{
						if (fieldName == "BdcIdentity")
						{
							bdcIdentity = empty;
						}
						else
						{
							if (!flag6)
							{
								flag6 = true;
								originalValue = empty;
							}
							arrayList.Remove(fieldName);
							empty = GetValueForAdditionalExternalListField(fieldName, bdcIdentity, empty);
						}
					}
					output.WriteLine("\"{0}\": \"{1}\"{2}", JsonWriter.EscapeJScriptString(fieldName), JsonWriter.EscapeJScriptString(empty), (num3 < navigator.AttributeNames.Count - 1 || pageImpressionListItem != null) ? "," : string.Empty);
				}
				if (pageImpressionListItem != null)
				{
					output.WriteLine("\"{0}\": \"{1}\"", JsonWriter.EscapeJScriptString("piCD"), JsonWriter.EscapeJScriptString(pageImpressionListItem.GetItemClickData()));
					if (flag3 && !string.IsNullOrEmpty(text2))
					{
						output.WriteLine(",");
						output.WriteLine("\"{0}\": \"{1}\"", JsonWriter.EscapeJScriptString("piPC"), JsonWriter.EscapeJScriptString(text2));
					}
				}
				if (HasExternalDataSource)
				{
					int count = arrayList.Count;
					if (count > 0)
					{
						output.WriteLine(",");
						for (int num4 = 0; num4 < count; num4++)
						{
							string text3 = (string)arrayList[num4];
							string valueForAdditionalExternalListField = GetValueForAdditionalExternalListField(text3, bdcIdentity, originalValue);
							output.WriteLine("\"{0}\": \"{1}\"{2}", JsonWriter.EscapeJScriptString(text3), JsonWriter.EscapeJScriptString(valueForAdditionalExternalListField), (num4 < count - 1) ? "," : string.Empty);
						}
					}
				}
				output.WriteLine("}");
				flag4 = false;
			}
			output.Write("],");
			xslWebPart.PostQueryPagingProcess();
			int num5 = (flag2 ? SPRequestParameterUtility.GetValue<int>(xslWebPart.CurrentContext.Request, "FirstRow") : Convert.ToInt32(xslWebPart._firstRow, CultureInfo.InvariantCulture));
			if (num5 < 1)
			{
				num5 = 1;
			}
			if (flag2 && xslWebPart.GridDataSerializer.ExplicitRowFilterCount.Value < num5)
			{
				num5 = 1;
			}
			output.WriteLine("\"FirstRow\" : {0},", num5);
			if (SPContext.Current != null && VariantConfiguration.IsExpFeatureToggleEnabled(SPContext.Current, ExpFeatureId.OneDriveNext))
			{
				RenderFolderPermissions(xslWebPart.RootFolderPath, output);
				output.Write(",");
				if (!SPKillSwitch.IsActivated(s_guidReturnRootFolderExist, "4/30/2017", "Return RowLimit") && m_bBadRootFolder)
				{
					output.WriteLine("\"RootFolderNotExist\" : true,");
				}
			}
			int num7;
			if (!flag2)
			{
				XmlNode xmlNode2 = xslWebPart.ListViewXmlDom.SelectSingleNode("Query/GroupBy[@Collapse='TRUE']");
				int num6 = ((navigator._groupIndex == 0 || xmlNode2 == null || HasExternalDataSource) ? navigator.RowCount : navigator._groupIndex);
				num7 = num5 + num6 - 1;
				if (BaseTemplate == SPListTemplateType.DiscussionBoard && view.IncludeRootFolder)
				{
					num7--;
				}
			}
			else
			{
				num7 = Math.Min(num5 + (int)view.RowLimit - 1, xslWebPart.GridDataSerializer.ExplicitRowFilterCount.Value);
			}
			if (!SPKillSwitch.IsActivated(s_guidReturnPageLimit, "3/10/2017", "Return RowLimit"))
			{
				output.WriteLine("\"LastRow\" : {0},", num7);
				output.WriteLine("\"RowLimit\" : {0}", view.RowLimit);
			}
			else
			{
				output.WriteLine("\"LastRow\" : {0}", num7);
			}
			StringBuilder stringBuilder = new StringBuilder();
			StringBuilder sb = new StringBuilder();
			string currentFilterOperationsQString = xslWebPart.CurrentFilterOperationsQString;
			string text4 = ((!SPKillSwitch.IsActivated(s_guidReturnFilterQueryString, "4/17/2017", "Return filter querystring.")) ? xslWebPart.CurrentMultiFilterQString : string.Empty);
			string value = null;
			if (flag2 && HttpContext.Current != null)
			{
				value = string.Format(CultureInfo.InvariantCulture, "SortField={0}&SortDir={1}&", new object[2]
				{
					SPRequestParameterUtility.GetValue<string>(HttpContext.Current.Request, "SortField"),
					SPRequestParameterUtility.GetValue<string>(HttpContext.Current.Request, "SortDir")
				});
			}
			string remoteListQueryStringParameters = Microsoft.SharePoint.Utilities.SPUtility.GetRemoteListQueryStringParameters(includeRemoteFolderId: true, includeMountPointPrefix: true);
			if (num5 > 1 && !flag2)
			{
				output.Write(",\"PrevHref\" : \"");
				stringBuilder.Append(xslWebPart._pagePath);
				stringBuilder.Append("?");
				stringBuilder.Append(xslWebPart.ParameterValues.GetAt(DataFormWebPart.DVT_PREVPAGEDATA));
				xslWebPart.SetShowWebPart(out sb);
				if (sb != null)
				{
					stringBuilder.Append(sb.ToString());
				}
				stringBuilder.Append("&PageFirstRow=");
				int num8 = num5 - (int)(((int)xslWebPart.RealRowLimit > 0) ? xslWebPart.RealRowLimit : view.RowLimit);
				if (num8 <= 0)
				{
					num8 = 1;
				}
				stringBuilder.Append(num8);
				stringBuilder.Append("&");
				if ((!SPRequestModule.IsCsomRestRequest(HttpContext.Current) || VariantConfiguration.IsExpFeatureToggleEnabled(SPContext.Current, ExpFeatureId.SPListPerfForOneDriveNext)) && !string.IsNullOrEmpty(currentFilterOperationsQString))
				{
					stringBuilder.Append(currentFilterOperationsQString + "&");
				}
				else if (!string.IsNullOrEmpty(text4) && SPRequestModule.IsCsomRestRequest(HttpContext.Current))
				{
					stringBuilder.Append(text4 + "&");
				}
				stringBuilder.Append("View=");
				stringBuilder.Append(view.ID);
				if (!string.IsNullOrEmpty(text))
				{
					stringBuilder.Append("&");
					stringBuilder.Append("BpId");
					stringBuilder.Append("=");
					stringBuilder.Append(SPHttpUtility.UrlKeyValueEncode(text));
				}
				if (HasExternalDataSource)
				{
					if (!string.IsNullOrWhiteSpace(xslWebPart.ParameterValues.GetAt("dvt_sortdir")))
					{
						string text5 = xslWebPart.ParameterValues.GetAt("dvt_sortdir");
						if (text5.Equals(BaseXsltListWebPart.DESCENDING, StringComparison.OrdinalIgnoreCase))
						{
							text5 = BaseXsltListWebPart.DESC;
						}
						else if (text5.Equals(BaseXsltListWebPart.ASCENDING, StringComparison.OrdinalIgnoreCase))
						{
							text5 = BaseXsltListWebPart.ASC;
						}
						stringBuilder.AppendFormat("&{0}={1}", BaseXsltListWebPart.SORTDIR, text5);
					}
					if (!string.IsNullOrWhiteSpace(xslWebPart.ParameterValues.GetAt("dvt_sortfield")))
					{
						stringBuilder.AppendFormat("&{0}={1}", BaseXsltListWebPart.SORTFIELD, xslWebPart.ParameterValues.GetAt("dvt_sortfield"));
					}
				}
				if (remoteListQueryStringParameters != null)
				{
					stringBuilder.Append(remoteListQueryStringParameters);
				}
				output.Write(JsonWriter.EscapeJScriptString(stringBuilder.ToString()));
				output.Write("\"\n");
			}
			else if (num5 > 1 && flag2)
			{
				output.Write(",\"PrevHref\" : \"");
				stringBuilder.Append(xslWebPart._pagePath);
				stringBuilder.Append("?FirstRow=");
				stringBuilder.Append(Math.Max(num5 - view.RowLimit, 1L));
				if (!string.IsNullOrEmpty(text))
				{
					stringBuilder.Append("&");
					stringBuilder.Append("BpId");
					stringBuilder.Append("=");
					stringBuilder.Append(SPHttpUtility.UrlKeyValueEncode(text));
				}
				stringBuilder.Append("&");
				stringBuilder.Append(currentFilterOperationsQString);
				stringBuilder.Append(value);
				if (remoteListQueryStringParameters != null)
				{
					stringBuilder.Append(remoteListQueryStringParameters);
				}
				output.Write(JsonWriter.EscapeJScriptString(stringBuilder.ToString()));
				output.Write("\"\n");
			}
			if (xslWebPart.ParameterValues.GetAt(DataFormWebPart.DVT_NEXTPAGEDATA) != null && view.Paged && !flag2)
			{
				stringBuilder = new StringBuilder();
				output.Write(",\"NextHref\" : \"");
				stringBuilder.Append(xslWebPart._pagePath);
				stringBuilder.Append("?");
				stringBuilder.Append(xslWebPart.ParameterValues.GetAt(DataFormWebPart.DVT_NEXTPAGEDATA));
				if (sb != null)
				{
					stringBuilder.Append(sb.ToString());
				}
				stringBuilder.Append("&PageFirstRow=");
				int value2 = num7 + 1;
				stringBuilder.Append(value2);
				stringBuilder.Append("&");
				if ((!SPRequestModule.IsCsomRestRequest(HttpContext.Current) || VariantConfiguration.IsExpFeatureToggleEnabled(SPContext.Current, ExpFeatureId.SPListPerfForOneDriveNext)) && !string.IsNullOrEmpty(currentFilterOperationsQString))
				{
					stringBuilder.Append(currentFilterOperationsQString + "&");
				}
				else if (!string.IsNullOrEmpty(text4) && SPRequestModule.IsCsomRestRequest(HttpContext.Current))
				{
					stringBuilder.Append(text4 + "&");
				}
				stringBuilder.Append("View=");
				stringBuilder.Append(view.ID);
				if (!string.IsNullOrEmpty(text))
				{
					stringBuilder.Append("&");
					stringBuilder.Append("BpId");
					stringBuilder.Append("=");
					stringBuilder.Append(SPHttpUtility.UrlKeyValueEncode(text));
				}
				if (HasExternalDataSource)
				{
					if (!string.IsNullOrWhiteSpace(xslWebPart.ParameterValues.GetAt("dvt_sortdir")))
					{
						string text6 = xslWebPart.ParameterValues.GetAt("dvt_sortdir");
						if (text6.Equals(BaseXsltListWebPart.DESCENDING, StringComparison.OrdinalIgnoreCase))
						{
							text6 = BaseXsltListWebPart.DESC;
						}
						else if (text6.Equals(BaseXsltListWebPart.ASCENDING, StringComparison.OrdinalIgnoreCase))
						{
							text6 = BaseXsltListWebPart.ASC;
						}
						stringBuilder.AppendFormat("&{0}={1}", BaseXsltListWebPart.SORTDIR, text6);
					}
					if (!string.IsNullOrWhiteSpace(xslWebPart.ParameterValues.GetAt("dvt_sortfield")))
					{
						stringBuilder.AppendFormat("&{0}={1}", BaseXsltListWebPart.SORTFIELD, xslWebPart.ParameterValues.GetAt("dvt_sortfield"));
					}
				}
				if (remoteListQueryStringParameters != null)
				{
					stringBuilder.Append(remoteListQueryStringParameters);
				}
				output.Write(JsonWriter.EscapeJScriptString(stringBuilder.ToString()));
				output.Write("\"\n");
			}
			else if (flag2 && num7 != xslWebPart.GridDataSerializer.ExplicitRowFilterCount.Value && view.Paged)
			{
				stringBuilder = new StringBuilder();
				output.Write(",\"NextHref\" : \"");
				stringBuilder.Append(xslWebPart._pagePath);
				stringBuilder.Append("?FirstRow=");
				stringBuilder.Append(num7 + 1);
				if (!string.IsNullOrEmpty(text))
				{
					stringBuilder.Append("&");
					stringBuilder.Append("BpId");
					stringBuilder.Append("=");
					stringBuilder.Append(SPHttpUtility.UrlKeyValueEncode(text));
				}
				stringBuilder.Append("&");
				stringBuilder.Append(currentFilterOperationsQString);
				stringBuilder.Append(value);
				if (remoteListQueryStringParameters != null)
				{
					stringBuilder.Append(remoteListQueryStringParameters);
				}
				output.Write(JsonWriter.EscapeJScriptString(stringBuilder.ToString()));
				output.Write("\"\n");
			}
			if (xslWebPart.ParameterValues.GetAt(DataFormWebPart.DVT_FILTERLINK) != null)
			{
				output.Write(",\"FilterLink\" : \"");
				output.Write(JsonWriter.EscapeJScriptString(xslWebPart.ParameterValues.GetAt(DataFormWebPart.DVT_FILTERLINK)));
				output.Write("\"\n");
			}
			if (xslWebPart.ParameterValues.GetAt("dvt_sortfield") != null)
			{
				output.Write(",\"SortField\" : \"");
				output.Write(JsonWriter.EscapeJScriptString(xslWebPart.ParameterValues.GetAt("dvt_sortfield")));
				output.Write("\"\n");
			}
			AddFilterFields(xslWebPart, output);
			if (xslWebPart.ParameterValues.GetAt("dvt_sortdir") != null)
			{
				output.Write(",\"SortDir\" : \"");
				output.Write(JsonWriter.EscapeJScriptString(xslWebPart.ParameterValues.GetAt("dvt_sortdir")));
				output.Write("\"\n");
			}
			output.Write(",\"ForceNoHierarchy\" : \"");
			output.Write((!flag2) ? "1" : "");
			output.Write("\"\n");
			output.Write(",\"HierarchyHasIndention\" : \"");
			output.Write(flag ? "1" : "");
			output.Write("\"\n");
		}
		if (Microsoft.SharePoint.Utilities.SPUtility.IsCompatibilityLevel15Up && CurrentFolderId != 0)
		{
			output.Write(",\"FolderId\" : \"");
			output.Write(CurrentFolderId.ToString());
			output.Write("\"\n");
		}
		if (!SPKillSwitch.IsActivated(s_guidProgIdListContextInfo, "4/23/2018", "Add ProgId to ListContextInfo"))
		{
			string currentFolderProgId = CurrentFolderProgId;
			if (Microsoft.SharePoint.Utilities.SPUtility.IsCompatibilityLevel15Up && currentFolderProgId != null)
			{
				output.Write(",\"CurrentFolderProgId\" : \"");
				output.Write(currentFolderProgId);
				output.Write("\"\n");
			}
		}
		output.Write("\n}");
		return true;
	}

	private void AddFilterFields(BaseXsltListWebPart xslWebPart, TextWriter output)
	{
		string filterFields = xslWebPart.FilterFields;
		if (!string.IsNullOrEmpty(filterFields))
		{
			output.Write(",\"FilterFields\" : \"");
			output.Write(JsonWriter.EscapeJScriptString(filterFields));
			output.Write("\"\n");
		}
	}

	private string GetValueForAdditionalExternalListField(string fieldName, string bdcIdentity, string originalValue)
	{
		string result = originalValue;
		switch (fieldName)
		{
		case "ID":
			result = bdcIdentity;
			break;
		case "ContentTypeId":
			result = "0x0";
			break;
		case "ContentType":
			result = "Item";
			break;
		case "PermMask":
			result = "0x" + ((ulong)EffectiveBasePermissionsForUI).ToString("x", NumberFormatInfo.InvariantInfo);
			break;
		case "FSObjType":
			result = "0";
			break;
		case "Attachments":
			result = "0";
			break;
		}
		return result;
	}

	private string RenderListData(string viewXml, SPView view)
	{
		return RenderListData(viewXml, view, ecbMode: false, null, null, null);
	}

	internal string RenderListData(string viewXml, SPView view, bool ecbMode, SPRenderListDataParameters parameters, SPRenderListDataOverrideParameters overrideParameters, TextWriter writer)
	{
		XsltListViewWebPart xslWebPart;
		return RenderListData(viewXml, view, ecbMode, parameters, overrideParameters, writer, out xslWebPart);
	}

	internal void RenderListDataAndSpotlight(string viewXml, SPView view, bool ecbMode, SPRenderListDataParameters parameters, TextWriter writer)
	{
		writer.Write("{");
		WriteJSONKeyValuePair(writer, "wpq", "");
		WriteJSONKeyValuePair(writer, "Templates", "{}", omitQuotes: true);
		writer.Write("\"ListData\":");
		RenderListData(viewXml, view, ecbMode, parameters, null, writer, out var _);
		writer.Write(",");
		RenderSpotlightInfo(writer, view, CurrentFolderId);
		writer.Write("}");
	}

	private string RenderListData(string viewXml, SPView view, bool ecbMode, SPRenderListDataParameters parameters, SPRenderListDataOverrideParameters overrideParameters, TextWriter writer, out XsltListViewWebPart xslWebPart)
	{
		SPWeb web = Lists.Web;
		xslWebPart = InstantiateViewWithProperty(view, web, viewXml, RequireFileRef, parameters?.ReplaceGroup ?? false, parameters?.AddRequiredFields ?? false);
		xslWebPart.ClientRender = true;
		xslWebPart.RenderDataFromDataSource = true;
		xslWebPart.ecbmode = ecbMode;
		xslWebPart.RenderListDataParameters = parameters;
		if (overrideParameters != null)
		{
			xslWebPart.RenderListDataOverrideParameters = overrideParameters;
		}
		IDataSource dataSource = xslWebPart.GetDataSource();
		if (dataSource != null)
		{
			IsXLVWPGroupRendering = xslWebPart.GroupCollapse && view != null && !view.IsGroupRender;
			if (!SPKillSwitch.IsActivated(s_guidSetListGroupingFlag, "10/10/2017", "Set List Grouping flag"))
			{
				ModernGroupInUTC = xslWebPart.ModernGroupInUTC;
			}
			if (dataSource is SPDataSource sPDataSource)
			{
				if (!string.IsNullOrEmpty(view.OverrideSelectCommand))
				{
					sPDataSource.SelectCommand = view.OverrideSelectCommand;
					sPDataSource.Scope = view.Scope;
					xslWebPart.HasOverrideSelectCommand = true;
				}
				if (!SPKillSwitch.IsActivated(s_guidSingleItemQueryBypassThrottle, "6/1/2016", "Bypass lookup field throttle") && m_singleItemQueryItemId != 0)
				{
					sPDataSource.SelectParameters.Add("ListItemId", m_singleItemQueryItemId.ToString());
					sPDataSource.DataSourceMode = SPDataSourceMode.ListItem;
					sPDataSource.DataViewRender = true;
					m_singleItemQueryItemId = 0;
				}
			}
		}
		xslWebPart.ResolveQueryStringsToParameterValues();
		if (!SPKillSwitch.IsActivated(s_guidNoLocForModernListGetData, "01/23/2018", "Don't do resolve for REST") && !RequireFileRef)
		{
			xslWebPart.ResolveParameterBindingsToParameterValues();
		}
		if (xslWebPart.ShouldRenderAsParentHierarchy)
		{
			xslWebPart.EnsureJSonObject();
		}
		return RenderListDataPrivate(xslWebPart, view, writer);
	}

	public string RenderAsHtml(SPQuery query)
	{
		SPFeatureUseProvider.LogFeatureUse("Content Management.Content.Lists.Query.Items.Html.Format");
		if (HasExternalDataSource)
		{
			SPExternalList.ThrowNotSupportedExceptionForMethod("RenderAsHtml", GetType());
		}
		return RenderAsHtml(query, null);
	}

	internal string RenderAsHtml(SPQuery query, SPView view)
	{
		return RenderAsHtml(query, view, null, forceXslView: false, ecbMode: false);
	}

	internal string RenderAsHtml(SPQuery query, SPView view, string viewGuid)
	{
		return RenderAsHtml(query, view, viewGuid, forceXslView: false, ecbMode: false);
	}

	internal string RenderAsHtml(SPQuery query, SPView view, string viewGuid, bool forceXslView, bool ecbMode)
	{
		return RenderAsHtml(query, view, viewGuid, forceXslView, ecbMode, renderEcb: true, ignoreQString: false);
	}

	internal string RenderAsHtml(SPQuery query, SPView view, string viewGuid, bool forceXslView, bool ecbMode, bool renderEcb, bool ignoreQString)
	{
		return RenderAsHtml(query, view, viewGuid, forceXslView, ecbMode, renderEcb, ignoreQString, renderForRenderListData: false, forceXslRender: false);
	}

	internal string RenderAsHtml(SPQuery query, SPView view, string viewGuid, bool forceXslView, bool ecbMode, bool renderEcb, bool ignoreQString, bool renderForRenderListData, bool forceXslRender)
	{
		string text = null;
		SPWeb web = Lists.Web;
		string text2 = null;
		text2 = ((!forceXslView && view != null) ? view.SchemaXml : query.ViewXml);
		string text3 = null;
		if (view != null)
		{
			_ = view.ID;
			text3 = view.InternalName;
		}
		if (SPMeeting.IsMeetingWorkspaceWeb(web))
		{
			web.MeetingInformation.InitInstanceInfo();
		}
		HttpContext current = HttpContext.Current;
		if (current != null)
		{
			SPSecurity.SetListInHttpContext(current, InternalName);
			string text4 = SPAlternateUrl.ContextUri.ToString();
			bool? flag = SPRequestParameterUtility.TryGetValue<bool?>(current.Request, "ShowInGrid", SPRequestParameterSource.QueryStringValues);
			bool gridView = flag.HasValue && flag.Value;
			SetViewRenderQueryParameters(current, text4, web, InternalName, (text3 != null) ? text3 : viewGuid, view, gridView);
			if (ignoreQString)
			{
				web.Request.SetVar(text4, "IgnoreQString", "True");
			}
		}
		if (forceXslView || (view != null && view.IsXslView))
		{
			bool flag2 = !SPKillSwitch.IsActivated(s_guidCheckQueryString, "7/10/2017", "Check Full QueryString for inplview");
			bool flag3 = (flag2 ? SPRequestParameterUtility.QueryStringEquals(current.Request, "IsCSR", "TRUE", StringComparison.Ordinal) : SPRequestParameterUtility.HasParameter(current.Request, "IsCSR"));
			bool flag4 = (flag2 ? SPRequestParameterUtility.QueryStringEquals(current.Request, "IsRibbon", "TRUE", StringComparison.Ordinal) : SPRequestParameterUtility.HasParameter(current.Request, "IsRibbon"));
			bool flag5 = SPRequestParameterUtility.QueryStringEquals(current.Request, "Cmd", "Grid", StringComparison.OrdinalIgnoreCase);
			bool flag6 = SPRequestParameterUtility.QueryStringEquals(current.Request, "Cmd", "GridCSRHybrid", StringComparison.OrdinalIgnoreCase);
			if (ecbMode && flag3 && !flag4)
			{
				if (SPRequestParameterUtility.QueryStringEquals(current.Request, "CustomAction", "TRUE", StringComparison.OrdinalIgnoreCase))
				{
					text = SPCustomActionElement.RenderECBItemsAsHtml(ParentWeb, this);
					text += "<CustomAction/>";
				}
				if (!HasExternalDataSource)
				{
					text += RenderListData(text2, view, ecbMode, null, null, null);
				}
			}
			else
			{
				if (ecbMode || flag5 || flag6 || !flag3 || flag4 || forceXslRender)
				{
					XsltListViewWebPart xsltListViewWebPart = InstantiateViewWithProperty(view, web, text2);
					xsltListViewWebPart.InGridMode = flag5;
					xsltListViewWebPart.ecbmode = ecbMode;
					xsltListViewWebPart.renderForRenderListData = renderForRenderListData;
					IDataSource dataSource = xsltListViewWebPart.GetDataSource();
					if (dataSource != null && !string.IsNullOrEmpty(view.OverrideSelectCommand) && dataSource is SPDataSource sPDataSource)
					{
						sPDataSource.SelectCommand = view.OverrideSelectCommand;
						sPDataSource.Scope = view.Scope;
						xsltListViewWebPart.HasOverrideSelectCommand = true;
					}
					if (flag6)
					{
						return RenderJsGridCSRHybrid(view, text2, xsltListViewWebPart);
					}
					if (flag5)
					{
						xsltListViewWebPart.ResolveQueryStringsToParameterValues();
						xsltListViewWebPart.EnsureJSonObject();
						return Serializer.Shared.SerializeToJson(xsltListViewWebPart.GridDataSerializer);
					}
					xsltListViewWebPart.PrepareAndPerformTransform();
					return xsltListViewWebPart._partContent;
				}
				text = RenderListData(text2, view);
			}
		}
		else
		{
			bool pbSharedList = false;
			bool pbThrottled = false;
			SPStringCallback sPStringCallback = new SPStringCallback();
			SetFilterQryOptRequestVar(web, query);
			web.Request.RenderViewAsHtml(web.Url, InternalName, text3, text2, null, (ISPDataCallback)(object)sPStringCallback, out pbSharedList, out pbThrottled);
			string text5 = null;
			if (renderEcb)
			{
				SPCustomActionElement.RenderECBItemsAsHtml(web, this);
			}
			if (string.IsNullOrEmpty(text5))
			{
				text = sPStringCallback.StringResult;
			}
			else
			{
				StringBuilder stringBuilder = new StringBuilder(sPStringCallback.StringResult.Length + text5.Length);
				stringBuilder.Append(sPStringCallback.StringResult);
				stringBuilder.Append(text5);
				text = stringBuilder.ToString();
			}
		}
		return text;
	}

	private static void SetFilterQryOptRequestVar(SPWeb web, SPQuery query)
	{
		if (web != null && query != null && (query.QueryOpt & (SPQuery.SPQueryOpt.OrderByIndexNvp | SPQuery.SPQueryOpt.OrderByIndexID)) != SPQuery.SPQueryOpt.None && (query.QueryOpt & SPQuery.SPQueryOpt.IncrementalResults) != SPQuery.SPQueryOpt.None)
		{
			web.Request.SetVar(web.Url, "FilterQryOpt", ((uint)query.QueryOpt).ToString(CultureInfo.InvariantCulture));
		}
	}

	internal string RenderJsGridCSRHybrid(SPView view, string viewXml, XsltListViewWebPart xslWebPart)
	{
		HttpContext.Current.Response.ContentType = "application/json";
		string value = RenderListData(viewXml, view);
		xslWebPart.ResolveQueryStringsToParameterValues();
		xslWebPart.EnsureJSonObject();
		string value2 = Serializer.Shared.SerializeToJson(xslWebPart.GridDataSerializer);
		Dictionary<string, string> dictionary = new Dictionary<string, string>();
		dictionary.Add("CSRData", value);
		dictionary.Add("JSGridSchema", value2);
		Dictionary<string, string> o = dictionary;
		return Serializer.Shared.SerializeToJson(o);
	}

	internal XsltListViewWebPart InstantiateViewWithProperty(SPView view, SPWeb web, string viewXml, bool bRequireFileRef = false, bool bReplaceGroup = false, bool bAddRequiredFields = false)
	{
		XsltListViewWebPart xsltListViewWebPart = new XsltListViewWebPart();
		xsltListViewWebPart.RequireFileRefField = bRequireFileRef;
		xsltListViewWebPart.AddRequiredFields = bAddRequiredFields;
		xsltListViewWebPart.GroupName = m_groupName;
		if (view != null && web != null && (view.AllUsersProperties != null || view.PerUserProperties != null))
		{
			XmlNamespaceManager xmlnsManager = new XmlNamespaceManager(WebPartNameTable.GlobalNameTable());
			SPWebPartManager sPWebPartManager = web.WebPartManager;
			if (sPWebPartManager == null)
			{
				sPWebPartManager = new SPWebPartManager();
			}
			Type type = xsltListViewWebPart.GetType();
			Guid webPartTypeID = SPWebPartReflectionHelper.GetWebPartTypeID(type);
			SPSerializationBinder serializationBinder = new SPSerializationBinder(sPWebPartManager);
			BinaryWebPartDeserializer binaryWebPartDeserializer = BinaryWebPartDeserializer.CreateBinaryDeserializer(sPWebPartManager, serializationBinder, xmlnsManager, webPartTypeID, type.Assembly.FullName, type.FullName, Guid.Empty, null, null, null, null, view.PerUserProperties, view.AllUsersProperties, view.WebPartIdProperty, null, null, type, web, null, BinaryWebPartDeserializerFlag.None);
			xsltListViewWebPart = (XsltListViewWebPart)binaryWebPartDeserializer.Deserialize();
			xsltListViewWebPart.InitializeCacheType(sPWebPartManager);
			xsltListViewWebPart.PartCacheUpdate(sPWebPartManager, view.PartCache, null);
		}
		xsltListViewWebPart.ListName = InternalName;
		xsltListViewWebPart.SPList = this;
		xsltListViewWebPart.XmlDefinition = viewXml;
		if (bReplaceGroup && !string.IsNullOrEmpty(viewXml))
		{
			ReplaceGroupByNodeWitOrderBy(xsltListViewWebPart.ListViewXmlDom.SelectSingleNode("Query"));
			if (view != null && !SPKillSwitch.IsActivated(s_guidSupportReplaceGroup, "2/20/2017", "SPListGroupSupport"))
			{
				XmlNode xmlNode = xsltListViewWebPart.ListViewXmlDom.SelectSingleNode("ViewFields");
				if (xmlNode == null)
				{
					XmlNode nodeFromXmlDom = view.GetNodeFromXmlDom("ViewFields");
					if (nodeFromXmlDom != null)
					{
						xsltListViewWebPart.ListViewXmlDom.AppendChild(xsltListViewWebPart.ListViewXmlDom.OwnerDocument.ImportNode(nodeFromXmlDom, deep: true));
					}
				}
			}
		}
		if (bRequireFileRef && !string.IsNullOrEmpty(ViewId) && !string.IsNullOrEmpty(viewXml) && xsltListViewWebPart.ListViewXmlDom != null)
		{
			XmlNode xmlNode2 = xsltListViewWebPart.ListViewXmlDom.SelectSingleNode("ViewFields");
			if (xmlNode2 == null)
			{
				SPView sPView = LightweightViews[new Guid(ViewId)];
				if (sPView != null)
				{
					xsltListViewWebPart.ListViewXmlDom.AppendChild(xsltListViewWebPart.ListViewXmlDom.OwnerDocument.ImportNode(sPView.GetNodeFromXmlDom("ViewFields"), deep: true));
				}
			}
		}
		xsltListViewWebPart.view = view;
		if (view != null)
		{
			xsltListViewWebPart.StorageKeyInternal = view.ID;
		}
		if (PageImpressionManager != null)
		{
			xsltListViewWebPart.RegisterWebPartForLogging(PageImpressionManager);
		}
		return xsltListViewWebPart;
	}

	[Obsolete("Use SPList.GetItems(SPQuery) instead.")]
	public uint GetDistinctFieldValues(SPField field, out object[,] columnItems)
	{
		uint num = 0u;
		columnItems = null;
		if (field == null)
		{
			throw new ArgumentNullException("field");
		}
		if (field.Type != SPFieldType.Text && field.Type != SPFieldType.Number && field.Type != SPFieldType.Currency && field.Type != SPFieldType.DateTime && field.Type != SPFieldType.Boolean)
		{
			throw new Exception(SPResource.GetString("CantGetDistinctValuesException"));
		}
		string text = string.Empty;
		string text2 = "<SELECT";
		string text3 = "</SELECT>";
		string value = "OPTION";
		string name = "Value";
		try
		{
			SPQuery sPQuery = new SPQuery();
			sPQuery.DatesInUtc = true;
			sPQuery.ViewXml = "<View><Query></Query><ViewFields><FieldRef Name='" + SPHttpUtility.HtmlEncode(field.InternalName) + "'/></ViewFields><RowLimit>1</RowLimit><ViewHeader><Fields><Field/></Fields></ViewHeader><ViewBody/><ViewFooter/><ViewEmpty><Fields><Field/></Fields></ViewEmpty></View>";
			SPWeb parentWeb = ParentWeb;
			parentWeb.Request.SetVar(parentWeb.Url, "Filter", "1");
			parentWeb.Request.SetVar(parentWeb.Url, "FilterOnly", "1");
			text = RenderAsHtml(sPQuery);
		}
		catch (SPException)
		{
		}
		int num2 = text.IndexOf(text2, StringComparison.Ordinal);
		int num3 = text.IndexOf(text3, num2 + text2.Length, StringComparison.Ordinal);
		if (num2 > -1 && num3 > num2)
		{
			List<string> list = new List<string>();
			string text4 = text.Substring(num2, num3 + text3.Length - num2);
			text4 = text4.Replace("SELECTED", "");
			using (StringReader input = new StringReader(text4))
			{
				using XmlTextReader xmlTextReader = new XmlTextReader(input);
				xmlTextReader.DtdProcessing = DtdProcessing.Prohibit;
				string text5 = string.Empty;
				xmlTextReader.Normalization = true;
				while (xmlTextReader.Read())
				{
					switch (xmlTextReader.NodeType)
					{
					case XmlNodeType.Element:
						if (xmlTextReader.LocalName.Equals(value))
						{
							text5 = xmlTextReader.GetAttribute(name);
						}
						break;
					case XmlNodeType.Text:
						xmlTextReader.ReadContentAsString();
						if (!string.IsNullOrEmpty(text5))
						{
							list.Add(text5);
						}
						text5 = null;
						break;
					}
				}
			}
			num = (uint)list.Count;
			columnItems = new object[1, num];
			int num4 = 0;
			foreach (string item in list)
			{
				columnItems[0, num4] = item;
				num4++;
			}
		}
		return num;
	}

	[ClientCallable]
	public void SaveAsTemplate(string strFileName, string strName, string strDescription, bool bSaveData)
	{
		try
		{
			ULS.SendTraceTag(3536675u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Monitorable, "SPList.SaveAsTemplate: begin");
			if (HasExternalDataSource)
			{
				SPExternalList.ThrowNotSupportedExceptionForMethod("SaveAsTemplate", GetType());
			}
			try
			{
				SPWeb parentWeb = ParentWeb;
				if (SPMeeting.IsMeetingWorkspaceWeb(parentWeb))
				{
					parentWeb.MeetingInformation.InitInstanceInfo();
				}
				SPRequest request = parentWeb.Request;
				string url = parentWeb.Url;
				string internalName = InternalName;
				SPSecurity.SetListInHttpContext(HttpContext.Current, InternalName);
				if (!Microsoft.SharePoint.Utilities.SPUtility.StsEndsWith(strFileName, ".stp"))
				{
					strFileName += ".stp";
				}
				request.SaveListAsTemplate(url, internalName, strFileName, strName, strDescription, bSaveData);
				ULS.SendTraceTag(3536704u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Monitorable, "SPList.SaveAsTemplate: success");
			}
			catch (Exception ex)
			{
				SPGlobal.HandleException(ex);
			}
		}
		catch (Exception ex2)
		{
			ULS.SendTraceTag(3536705u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Monitorable, "SPList.SaveAsTemplate: fail. {0}", ex2);
			throw;
		}
	}

	private SPListItemCollection GetItemsForDataTable(SPQuery query, SPListGetDataTableOptions flags)
	{
		query.ViewFieldsOnly = true;
		query.ConsiderManagedPipe = true;
		query.DataTableOptions = flags;
		return GetItems(query);
	}

	private void UpdateDirectoryManagementService(string oldAlias, string newAlias)
	{
		if (oldAlias == newAlias && !m_ForceUpdateDms)
		{
			return;
		}
		SPIncomingEmailService value = SPFarm.Local.Services.GetValue<SPIncomingEmailService>("");
		SPDirectoryManagementProxy directoryManagementService = value.DirectoryManagementService;
		if (oldAlias != null)
		{
			RequestStatus requestStatus;
			try
			{
				using (SecurityContext.RevertToSelf())
				{
					requestStatus = directoryManagementService.DeleteContact(oldAlias, ParentWeb.CurrentUser.LoginName);
				}
			}
			catch
			{
				throw;
			}
			if (requestStatus != RequestStatus.Success && RequestStatus.PendingApproval != requestStatus && RequestStatus.ObjectNotFound != requestStatus)
			{
				ULS.SendTraceTag(1860692u, ULSCat.msoulscat_WSS_Email, ULSTraceLevel.High, "Unexpected RequestStatus received from the directory service when deleting alias: {1}. Status: {0}", requestStatus, oldAlias);
				throw new SPException();
			}
		}
		if (newAlias == null)
		{
			return;
		}
		RequestStatus requestStatus2;
		try
		{
			using (SecurityContext.RevertToSelf())
			{
				ContactFlags flags = (value.DLsRequireAuthenticatedSenders ? ContactFlags.OnlyAllowAuthenticatedEmail : ContactFlags.None);
				string text = ParentWeb.Site.WebApplication.IncomingEmailServerAddress;
				if (string.IsNullOrEmpty(text))
				{
					text = value.ServerAddress;
				}
				string text2 = ParentWeb.Title;
				string text3 = Title;
				if (text2.Length > 64)
				{
					text2 = text2.Substring(0, 64);
				}
				if (text3.Length > 64)
				{
					text3 = text3.Substring(0, 64);
				}
				requestStatus2 = directoryManagementService.CreateContact(newAlias, text2, text3, newAlias + "@" + text, flags, ParentWeb.CurrentUser.LoginName);
			}
		}
		catch
		{
			throw;
		}
		if (RequestStatus.DuplicateAlias == requestStatus2)
		{
			throw new SPException(SPResource.GetString("EmailAliasInUse"));
		}
		if (requestStatus2 != RequestStatus.Success && RequestStatus.PendingApproval != requestStatus2)
		{
			ULS.SendTraceTag(1860693u, ULSCat.msoulscat_WSS_Email, ULSTraceLevel.High, "Unexpected RequestStatus received from the directory service when creating new alias: {1}. Status: {0}", requestStatus2, newAlias);
			throw new SPException();
		}
	}

	[ClientCallableMethod]
	internal int ReserveListItemId()
	{
		uint pdwFirstReservedItemId = 0u;
		SPWeb parentWeb = ParentWeb;
		SPSecurity.SetListInHttpContext(HttpContext.Current, InternalName);
		if (!DoesUserHavePermissions(SPBasePermissions.AddListItems))
		{
			ULS.SendTraceTag(505427791u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Unexpected, "ReserveListItemId SPBasePermissions.AddListItems failed on SiteId: {0} WebId: {1} ListId: {2}", ParentWeb.Site.ID, ParentWeb.ID, ID);
		}
		parentWeb.Request.ReserveItemIdsForWorkflow(parentWeb.Url, InternalName, 1, out pdwFirstReservedItemId);
		return (int)pdwFirstReservedItemId;
	}

	internal void RefreshEmailAlias()
	{
		EmailAlias = EmailAlias;
		m_ForceUpdateDms = true;
	}

	private void TraceListOperation(string operation, bool recordStack)
	{
		ULSTraceLevel level = ULSTraceLevel.Verbose;
		ULSCat msoulscat_WSS_General = ULSCat.msoulscat_WSS_General;
		if (ULS.ShouldTrace(msoulscat_WSS_General, level))
		{
			string text = string.Empty;
			if (recordStack)
			{
				text = Microsoft.SharePoint.Utilities.SPUtility.StackTraceString(1);
			}
			ULS.SendTraceTag(959802230u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Verbose, "Executing list operation ({0}) on list id {1}, version@{2} :\n{3}", operation, InternalName, Version, text);
		}
	}

	[ClientCallableExceptionConstraint(FixedId = "c", ErrorCode = -2130575342, Condition = "List with this title already exists.", ErrorType = typeof(SPException))]
	[ClientCallableExceptionConstraint(FixedId = "formula1", ErrorCode = -2130575273, Condition = "Data validation criteria in the ValidataionFormula property is not supported.", ErrorType = typeof(SPException))]
	[ClientCallableExceptionConstraint(FixedId = "versionmismatch", ErrorCode = -2130575305, Condition = "Current version of the list is older than one in the database.", ErrorType = typeof(SPException))]
	[ClientCallable]
	public void Update()
	{
		Update(bFromMigration: false);
	}

	[SuppressPoundPercentUnsafeRef(new string[] { "db2a2444-c301-4d70-a6df-38e7ac709538" })]
	public void Update(bool bFromMigration)
	{
		SPFeatureUseProvider.LogFeatureUse("Content Management.Content.Lists.Set");
		using SPReliabilityMonitor sPReliabilityMonitor = new SPReliabilityMonitor("ListUpdate", TaggingUtilities.ReserveTag(4248661u), TaggingUtilities.ReserveTag(4248662u), TaggingUtilities.ReserveTag(4536030u), PCID.SPListUpdateStart, PCID.SPListUpdateSuccess);
		try
		{
			if (m_bSendToLocationSet)
			{
				m_ListAttributesDict["SendToLocationName"] = m_SendToLocationName;
				m_ListAttributesDict["SendToLocationUrl"] = m_SendToLocationUrl;
			}
			if (m_EmailAliasUpdated)
			{
				SPIncomingEmailService value = SPFarm.Local.Services.GetValue<SPIncomingEmailService>("");
				bool useDirectoryManagementService = value.UseDirectoryManagementService;
				if (useDirectoryManagementService)
				{
					UpdateDirectoryManagementService(m_OldEmailAlias, EmailAlias);
				}
				try
				{
					SPEmailMap sPEmailMap = new SPEmailMap();
					if (EmailAlias == null)
					{
						sPEmailMap.DeleteAliasForList(this);
					}
					else
					{
						sPEmailMap.AssignAlias(EmailAlias, this);
					}
				}
				catch (Exception ex)
				{
					if (useDirectoryManagementService)
					{
						UpdateDirectoryManagementService(EmailAlias, m_OldEmailAlias);
					}
					if (!SilentlyIgnoreUnavailableEmailAliases)
					{
						throw;
					}
					m_arrListProps[29u, m_iRow] = string.Empty;
					m_ListAttributesDict["EmailAlias"] = string.Empty;
					ULS.SendTraceTag(946433640u, ULSCat.msoulscat_WSS_Email, ULSTraceLevel.Verbose, "The e-mail alias {0} could not be added to the list with URL {1}.  The error was: {2}", EmailAlias, RootFolderUrl, ex.Message);
				}
			}
			EnsurePropsFresh();
			SPWeb parentWeb = ParentWeb;
			SPRequest request = parentWeb.Request;
			string url = parentWeb.Url;
			request.ClearAllVars(url);
			IDictionaryEnumerator enumerator = m_ListAttributesDict.GetEnumerator();
			while (enumerator.MoveNext())
			{
				request.SetVar(url, enumerator.Key.ToString(), (enumerator.Value == null) ? null : enumerator.Value.ToString());
			}
			string bstrValue = m_arrListProps[14u, m_iRow].ToString();
			request.SetVar(url, "owshiddenversion", bstrValue);
			SPSecurity.SetListInHttpContext(HttpContext.Current, InternalName);
			if (m_TitleResource != null)
			{
				m_TitleResource.Update();
			}
			if (m_DescriptionResource != null)
			{
				m_DescriptionResource.Update();
			}
			TraceListOperation("Update", recordStack: true);
			request.SetListProps(url, InternalName, bFromMigration);
			m_ListAttributesDict.Clear();
			DirtyProps();
			if (m_EmailAliasUpdated && !string.IsNullOrEmpty(EmailAlias))
			{
				SPEmailHandler.GetHandler(this)?.EnsureFields();
			}
			m_EmailAliasUpdated = false;
			m_OldEmailAlias = null;
			m_ForceUpdateDms = false;
			bool flag = SPKillSwitch.IsActivated(new Guid("dfe70779-f080-4c07-a276-4c1499c90fe9"), "01/31/2018", "Support ListUpdated audit event while suppressing FolderModified.");
			using (flag ? null : SPAuditLog.SuppressActivityLoggingScope.CreateGlobalSuppression())
			{
				if (m_bMiscPropsDirty || m_rootFolder != null)
				{
					SPFolder rootFolder = RootFolder;
					if (m_bAlertTemplateIdDirty)
					{
						rootFolder.Properties["vti_AlertTemplateName"] = m_strAlertTemplateName;
					}
					if (m_bSmsAlertTemplateIdDirty)
					{
						rootFolder.Properties["vti_SmsAlertTemplateName"] = m_strSmsAlertTemplateName;
					}
					rootFolder.Update();
					m_bMiscPropsDirty = false;
					m_bAlertTemplateIdDirty = false;
				}
				if (m_bSelectorsDirty)
				{
					UpdateEventListDefaultContentType();
					RootFolder.Update();
					m_bSelectorsDirty = false;
				}
			}
			if (!flag)
			{
				WriteListActivityLog(this, SharePointAuditOperation.ListUpdated);
			}
			sPReliabilityMonitor.Success();
		}
		catch (Exception ex2)
		{
			if (ex2 is SPException)
			{
				SPException ex3 = ex2 as SPException;
				switch (ex3.ErrorCode)
				{
				case -2130575305:
					sPReliabilityMonitor.ExpectedFailure(TaggingUtilities.ReserveTag(4536026u), ex2);
					break;
				case -2130575342:
					sPReliabilityMonitor.ExpectedFailure(TaggingUtilities.ReserveTag(4536027u), ex2);
					break;
				case -2147023080:
				case -2130575282:
				case -2130245277:
				case -2130239147:
					sPReliabilityMonitor.ExpectedFailure(TaggingUtilities.ReserveTag(4536028u), ex2);
					break;
				case -2130575258:
					sPReliabilityMonitor.ExpectedFailure(TaggingUtilities.ReserveTag(4845983u), ex2);
					break;
				case -2130575273:
				case -2130575272:
				case -2130575271:
				case -2130575270:
				case -2130575199:
					sPReliabilityMonitor.ExpectedFailure(TaggingUtilities.ReserveTag(5615884u), ex2);
					break;
				case -2130575309:
					sPReliabilityMonitor.ExpectedFailure(TaggingUtilities.ReserveTag(6112515u), ex2);
					break;
				case -2130239206:
					sPReliabilityMonitor.ExpectedFailure(TaggingUtilities.ReserveTag(8235168u), ex2);
					break;
				}
				if (!string.IsNullOrWhiteSpace(ex3.Message) && ex3.Message.Equals(SPResource.GetString("EmailAliasInUse"), StringComparison.CurrentCulture))
				{
					sPReliabilityMonitor.ExpectedFailure(TaggingUtilities.ReserveTag(6112516u), ex2);
				}
			}
			else if (ex2 is UnauthorizedAccessException)
			{
				sPReliabilityMonitor.ExpectedFailure(TaggingUtilities.ReserveTag(4536029u), ex2);
			}
			sPReliabilityMonitor.UnexpectedFailure(ex2);
			throw;
		}
	}

	[ClientCallableMethod(OperationType = OperationType.Read, CacheReturnValue = true)]
	public SPView GetView(Guid viewGuid)
	{
		SPFeatureUseProvider.LogFeatureUse("Content Management.Content.Lists.Views.Items.Id.Guid.Get");
		SPViewCollection views = Views;
		if (viewGuid != Guid.Empty)
		{
			return views[viewGuid];
		}
		return views.DefaultView;
	}

	[ClientCallableMethod(Name = "BulkValidateUpdateListItems", IsBeta = true, ClientLibraryTargets = ClientLibraryTargets.RESTful)]
	internal List<SPListItemFormUpdateValue> BulkValidateUpdateListItems_Client([ClientCallableConstraint(Type = ClientCallableConstraintType.NotNull)] List<int> itemIds, [ClientCallableConstraint(Type = ClientCallableConstraintType.NotNull)] List<SPListItemFormUpdateValue> formValues, bool bNewDocumentUpdate, string checkInComment, string folderPath = "")
	{
		using SPReliabilityMonitor sPReliabilityMonitor = new SPReliabilityMonitor("Validate and update multiple list items", TaggingUtilities.ReserveTag(24663699u), TaggingUtilities.ReserveTag(24663700u), TaggingUtilities.ReserveTag(24663701u));
		SPListItemCollection itemsByManyIds = GetItemsByManyIds(itemIds, (uint)itemIds.Count, cacheRowsetAndId: true, folderPath);
		List<SPListItem> list = new List<SPListItem>();
		foreach (SPListItem item in itemsByManyIds)
		{
			list.Add(item);
		}
		List<SPListItemFormUpdateValue> list2 = new List<SPListItemFormUpdateValue>();
		foreach (SPListItem item2 in list)
		{
			try
			{
				List<SPListItemFormUpdateValue> collection = item2.ValidateUpdateListItem_Client(formValues, bNewDocumentUpdate, checkInComment);
				list2.AddRange(collection);
			}
			catch (Exception ex)
			{
				ULS.SendTraceTag(24663702u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.High, "Could not update list item {0} with Error: {1}", item2.ID, ex.Message);
				SPListItemFormUpdateValue sPListItemFormUpdateValue = new SPListItemFormUpdateValue();
				sPListItemFormUpdateValue.ItemId = item2.ID;
				sPListItemFormUpdateValue.HasException = true;
				sPListItemFormUpdateValue.ErrorMessage = ex.Message;
				list2.Add(sPListItemFormUpdateValue);
			}
		}
		sPReliabilityMonitor.Success();
		return list2;
	}

	internal SPView TryGetView(Guid viewGuid)
	{
		SPViewCollection views = Views;
		if (viewGuid != Guid.Empty)
		{
			return views.TryGetById(viewGuid);
		}
		return views.DefaultView;
	}

	internal SPView GetView(string viewGuid)
	{
		if (viewGuid != null && viewGuid != "")
		{
			return GetView(new Guid(viewGuid));
		}
		return GetView(Guid.Empty);
	}

	public SPView GetUncustomizedViewByBaseViewId(int baseViewId)
	{
		SPWeb parentWeb = ParentWeb;
		parentWeb.Request.GetUncustomizedViewByBaseViewId(parentWeb.Url, InternalName, baseViewId, out var pbstrXml);
		XmlDocument xmlDocument = new XmlDocument();
		using (XmlTextReader xmlTextReader = new XmlTextReader(new StringReader(pbstrXml)))
		{
			xmlTextReader.DtdProcessing = DtdProcessing.Prohibit;
			xmlDocument.Load(xmlTextReader);
		}
		return new SPView(Views, xmlDocument);
	}

	public SPView GetDefaultViewForContentType(SPContentTypeId id)
	{
		return Views.GetDefaultViewForContentType(id);
	}

	public string GetPropertiesXmlForUncustomizedViews()
	{
		SPWeb parentWeb = ParentWeb;
		parentWeb.Request.GetPropertiesXmlForUncustomizedViews(parentWeb.Url, InternalName, out var pbstrXml);
		return pbstrXml;
	}

	internal List<SPView> GetUncustomizedViewsMinimal()
	{
		List<SPView> list = new List<SPView>();
		string propertiesXmlForUncustomizedViews = GetPropertiesXmlForUncustomizedViews();
		XmlDocument xmlDocument = new XmlDocument();
		using (XmlTextReader xmlTextReader = new XmlTextReader(new StringReader(propertiesXmlForUncustomizedViews)))
		{
			xmlTextReader.DtdProcessing = DtdProcessing.Prohibit;
			xmlDocument.Load(xmlTextReader);
		}
		XmlNodeList childNodes = xmlDocument.FirstChild.ChildNodes;
		foreach (XmlNode item in childNodes)
		{
			XmlDocument xmlDocument2 = new XmlDocument();
			using (XmlTextReader xmlTextReader2 = new XmlTextReader(new StringReader(item.OuterXml)))
			{
				xmlTextReader2.DtdProcessing = DtdProcessing.Prohibit;
				xmlDocument2.Load(xmlTextReader2);
			}
			list.Add(new SPView(Views, xmlDocument2));
		}
		return list;
	}

	[Obsolete("Use WorkflowAssociations.Add() instead")]
	public SPWorkflowAssociation AddWorkflowAssociation(SPWorkflowAssociation workflowAssociation)
	{
		if (SPWorkflowManager.IsLegacyWorkflowDisabled(ParentWeb.Site))
		{
			throw new ArgumentException(SPResource.GetString("AssociateWorkflowTemplateDisabled"));
		}
		if (workflowAssociation == null)
		{
			throw new ArgumentNullException();
		}
		if (string.IsNullOrEmpty(workflowAssociation.Name) || (string.IsNullOrEmpty(workflowAssociation.TaskListTitle) && workflowAssociation.TaskListId == Guid.Empty) || (string.IsNullOrEmpty(workflowAssociation.HistoryListTitle) && workflowAssociation.HistoryListId == Guid.Empty))
		{
			throw new ArgumentException();
		}
		if (workflowAssociation.IsDeclarative && !ParentWeb.Site.UserDefinedWorkflowsEnabled)
		{
			throw new ArgumentException(SPResource.GetString("AssociateWorkflowTemplateDisabled"));
		}
		if ((workflowAssociation.HistoryListId != Guid.Empty && Lists.GetListById(workflowAssociation.HistoryListId, bThrowException: false) == null) || (workflowAssociation.TaskListId != Guid.Empty && Lists.GetListById(workflowAssociation.TaskListId, bThrowException: false) == null))
		{
			throw new ArgumentException(SPResource.GetString("WorkflowAssociationListNotInWeb"));
		}
		SPWorkflowAssociation result = WorkflowAssociations.Add(workflowAssociation);
		Lists.SetListsStateAsDirty();
		return result;
	}

	[Obsolete("Use WorkflowAssociations.Remove() instead")]
	public void RemoveWorkflowAssociation(SPWorkflowAssociation workflowAssociation)
	{
		DeleteWorkflowStatusColumn(workflowAssociation);
		WorkflowAssociations.Remove(workflowAssociation.Id);
		Lists.SetListsStateAsDirty();
	}

	[Obsolete("Use WorkflowAssociations.Update() instead")]
	public void UpdateWorkflowAssociation(SPWorkflowAssociation workflowAssociation)
	{
		WorkflowAssociations.Update(workflowAssociation);
		Lists.SetListsStateAsDirty();
	}

	internal string CreateWorkflowStatusColumn(SPWorkflowAssociation wa)
	{
		if (wa.StatusColumn)
		{
			return CreateWorkflowStatusColumn(wa.Name, wa.BaseTemplate);
		}
		return null;
	}

	internal string CreateWorkflowStatusColumn(string name, SPWorkflowTemplate workflowTemplate)
	{
		string text = null;
		if (DefaultView != null && DefaultView.GetLookupFieldCount() >= ParentWeb.Site.WebApplication.MaxQueryLookupFields)
		{
			return "ows_";
		}
		StringCollection statusChoices = workflowTemplate.GetStatusChoices(ParentWeb);
		text = Fields.Add(name, SPFieldType.WorkflowStatus, bRequired: false, bCompactName: true, statusChoices);
		string statusUrl = workflowTemplate.StatusUrl;
		SPFieldWorkflowStatus sPFieldWorkflowStatus = Fields.GetFieldByInternalName(text) as SPFieldWorkflowStatus;
		sPFieldWorkflowStatus.Init(statusUrl, null);
		sPFieldWorkflowStatus.Update();
		return text;
	}

	internal void DeleteWorkflowStatusColumn(SPWorkflowAssociation wa)
	{
		try
		{
			if (wa.InternalNameStatusField == null)
			{
				return;
			}
			bool flag = false;
			foreach (SPWorkflowAssociation workflowAssociation in WorkflowAssociations)
			{
				if (!(workflowAssociation.Id == wa.Id) && string.CompareOrdinal(workflowAssociation.InternalNameStatusField, wa.InternalNameStatusField) == 0)
				{
					flag = true;
					break;
				}
			}
			if (!flag)
			{
				string internalNameStatusField = wa.InternalNameStatusField;
				SPField fieldByInternalName = Fields.GetFieldByInternalName(internalNameStatusField);
				fieldByInternalName.ReadOnlyField = false;
				fieldByInternalName.Update();
				Fields.Delete(internalNameStatusField);
			}
		}
		catch (Exception ex)
		{
			ULS.SendTraceTag(913585781u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Verbose, "Could not delete workflow status column: {0} ", ex.Message);
		}
	}

	internal void PrepForWorkflowTemplate(SPWorkflowTemplate wt)
	{
		if (BaseTemplate != SPListTemplateType.Tasks)
		{
			throw new ArgumentException(SPResource.GetString("NonTaskListForWorkflow"));
		}
		bool flag = false;
		bool flag2 = ContentTypes.ContainsDescendantOf(SPBuiltInContentTypeId.WorkflowTask);
		SPContentTypeId[] taskListContentTypeIds = wt.TaskListContentTypeIds;
		for (int i = 0; i < taskListContentTypeIds.Length; i++)
		{
			SPContentTypeId sPContentTypeId = taskListContentTypeIds[i];
			if (ContentTypes.ContainsImmediateChildOf(sPContentTypeId))
			{
				continue;
			}
			SPContentType sPContentType = ParentWeb.AvailableContentTypes[sPContentTypeId];
			if (sPContentType == null)
			{
				throw new ArgumentException(SPResource.GetString("RequestedWorkflowTaskContentTypeNotFound"));
			}
			if (!sPContentTypeId.IsChildOf(SPBuiltInContentTypeId.WorkflowTask))
			{
				throw new ArgumentException(SPResource.GetString("NonWorkflowTaskUsedForWorkflow"));
			}
			if (!flag2 || (sPContentType.List == null && !ContentTypes.ContainsImmediateChildOf(sPContentType.Id)) || (sPContentType.List != null && ContentTypes[sPContentType.Id] == null))
			{
				if (ContentTypes[sPContentType.Name] != null)
				{
					sPContentType = new SPContentType(sPContentTypeId, ContentTypes, sPContentType.Name + wt.Id.ToString());
				}
				ContentTypes.Add(sPContentType);
				flag = true;
			}
		}
		if (!flag2)
		{
			SPView defaultView = Views.DefaultView;
			SPFieldCollection sPFieldCollection = ParentWeb.AvailableContentTypes[wt.TaskListContentTypeId]?.Fields;
			if (sPFieldCollection != null && defaultView != null && !defaultView.ReadOnlyView)
			{
				defaultView.ViewFields.Add(sPFieldCollection[SPBuiltInFieldId.WorkflowLink]);
				defaultView.ViewFields.Add(sPFieldCollection[SPBuiltInFieldId.WorkflowOutcome]);
				defaultView.Update();
			}
			EnableAssignToEmail = true;
			EnableVersioning = true;
			flag = true;
		}
		if (FieldIndexes.GetFieldIndexById(SPBuiltInFieldId.GUID, bThrowException: false) == null)
		{
			FieldIndexes.Add(Fields[SPBuiltInFieldId.GUID]);
			flag = true;
		}
		if (FieldIndexes.GetFieldIndexById(SPBuiltInFieldId.WorkflowInstanceID, bThrowException: false) == null)
		{
			FieldIndexes.Add(Fields[SPBuiltInFieldId.WorkflowInstanceID]);
			flag = true;
		}
		if (flag)
		{
			Update();
		}
	}

	internal bool IsTaskBasedList()
	{
		if (BaseTemplate != SPListTemplateType.Tasks && BaseTemplate != SPListTemplateType.GanttTasks)
		{
			return BaseTemplate == SPListTemplateType.TasksWithTimelineAndHierarchy;
		}
		return true;
	}

	internal void PrepForWorkflow(SPContentType ct)
	{
		if (BaseTemplate != SPListTemplateType.Tasks)
		{
			throw new ArgumentException(SPResource.GetString("NonTaskListForWorkflow"));
		}
		if (ct == null)
		{
			throw new ArgumentNullException();
		}
		if (!ct.Id.IsChildOf(SPBuiltInContentTypeId.WorkflowTask))
		{
			throw new ArgumentException(SPResource.GetString("NonWorkflowTaskUsedForWorkflow"));
		}
		SPContentTypeCollection contentTypes = ContentTypes;
		bool flag = contentTypes.ContainsDescendantOf(SPBuiltInContentTypeId.WorkflowTask);
		if (!flag || (ct.List == null && !contentTypes.ContainsImmediateChildOf(ct.Id)) || (ct.List != null && contentTypes[ct.Id] == null))
		{
			contentTypes.Add(ct);
		}
		if (!flag)
		{
			SPView defaultView = Views.DefaultView;
			SPFieldCollection fields = ct.Fields;
			if (defaultView != null && !defaultView.ReadOnlyView)
			{
				defaultView.ViewFields.Add(fields[SPBuiltInFieldId.WorkflowLink]);
				defaultView.ViewFields.Add(fields[SPBuiltInFieldId.WorkflowOutcome]);
				defaultView.Update();
			}
			EnableAssignToEmail = true;
			EnableVersioning = true;
			Update();
		}
	}

	internal void ShowWorkflowStatusField(SPWorkflowAssociation wa, int itemId)
	{
		ShowHideWorkflowStatusField(wa, itemId, bShow: true);
	}

	internal void ShowWorkflowStatusFieldElev(SPWorkflowAssociation waElev)
	{
		ShowHideWorkflowStatusFieldElev(waElev, bShow: true);
	}

	private void ShowHideWorkflowStatusField(SPWorkflowAssociation wa, int itemId, bool bShow)
	{
		try
		{
			if ((bShow && wa.StatusColumnShown) || !wa.StatusColumn)
			{
				return;
			}
			SPView sPView = ((BaseType != SPBaseType.Survey) ? DefaultView : Views.GetViewByBaseViewId("2"));
			if (sPView == null || sPView.ReadOnlyView || sPView.ViewFields.Exists(wa.InternalNameStatusField) == bShow)
			{
				return;
			}
			SPSecurity.RunWithElevatedPrivileges(delegate
			{
				using SPSite sPSite = new SPSite(ParentWeb.Site.ID);
				sPSite.AllowUnsafeUpdates = true;
				using SPWeb sPWeb = sPSite.OpenWeb(ParentWeb.ID);
				sPWeb.AllowUnsafeUpdates = true;
				lock (SPWorkflowManager.LockObjects.ObjForString("ShowHideWorkflowStatus" + ID.ToString()))
				{
					SPList sPList = sPWeb.Lists[ID];
					sPList.ShowHideWorkflowStatusFieldElev(wa.InternalNameStatusField, null, wa.Id, itemId, bShow, bCheckedNoOp: false);
				}
			});
		}
		catch
		{
		}
	}

	private void ShowHideWorkflowStatusFieldElev(SPWorkflowAssociation waElev, bool bShow)
	{
		try
		{
			if ((!bShow || !waElev.StatusColumnShown) && waElev.StatusColumn)
			{
				ShowHideWorkflowStatusFieldElev(waElev.InternalNameStatusField, waElev, Guid.Empty, -1, bShow, bCheckedNoOp: false);
			}
		}
		catch
		{
		}
	}

	private void ShowHideWorkflowStatusFieldElev(string strInternalNameStatusField, SPWorkflowAssociation waElev, Guid associationId, int itemId, bool bShow, bool bCheckedNoOp)
	{
		if (string.IsNullOrEmpty(strInternalNameStatusField) || (bShow && waElev == null && (associationId == Guid.Empty || itemId < 0)))
		{
			return;
		}
		SPView sPView = ((BaseType != SPBaseType.Survey) ? DefaultView : Views.GetViewByBaseViewId("2"));
		if (sPView == null || sPView.ReadOnlyView || (!bCheckedNoOp && sPView.ViewFields.Exists(waElev.InternalNameStatusField) == bShow))
		{
			return;
		}
		bool catchAccessDeniedException = SPSecurity.CatchAccessDeniedException;
		try
		{
			SPSecurity.CatchAccessDeniedException = false;
			if (bShow)
			{
				sPView.ViewFields.Add(strInternalNameStatusField);
				if (waElev == null)
				{
					waElev = SPWorkflowAssociationCollection.GetAssociationForListItemById(GetItemById(itemId), associationId);
				}
				else if (waElev.IsReadOnly)
				{
					waElev = SPWorkflowAssociationCollection.RefreshAssociationForListItem(GetItemById(itemId), waElev);
				}
				waElev.StatusColumnShown = true;
				waElev.Update();
			}
			else
			{
				sPView.ViewFields.Delete(strInternalNameStatusField);
			}
			sPView.Update();
		}
		catch (SPException)
		{
			DirtyProps();
		}
		catch (UnauthorizedAccessException)
		{
			DirtyProps();
		}
		finally
		{
			SPSecurity.CatchAccessDeniedException = catchAccessDeniedException;
		}
	}

	protected internal virtual void SetAttributesForPropertiesXML(XmlTextWriter w)
	{
		w.WriteAttributeString("AllowDeletion", AllowDeletion.ToString());
		w.WriteAttributeString("AllowMultiResponses", AllowMultiResponses.ToString());
		w.WriteAttributeString("EnableAttachments", EnableAttachments.ToString());
		w.WriteAttributeString("EnableModeration", EnableModeration.ToString());
		w.WriteAttributeString("EnableVersioning", EnableVersioning.ToString());
		w.WriteAttributeString("HasExternalDataSource", HasExternalDataSource.ToString(CultureInfo.InvariantCulture));
		w.WriteAttributeString("Hidden", Hidden.ToString());
		w.WriteAttributeString("MultipleDataList", MultipleDataList.ToString());
		w.WriteAttributeString("Ordered", Ordered.ToString());
		w.WriteAttributeString("ShowUser", ShowUser.ToString());
		w.WriteAttributeString("EnablePeopleSelector", EnablePeopleSelector.ToString());
		w.WriteAttributeString("EnableResourceSelector", EnableResourceSelector.ToString());
		w.WriteAttributeString("EnableMinorVersion", EnableMinorVersions.ToString());
		w.WriteAttributeString("RequireCheckout", ForceCheckout.ToString());
		w.WriteAttributeString("ThrottleListOperations", IsThrottled.ToString());
		w.WriteAttributeString("ExcludeFromOfflineClient", EffectiveExcludeFromOfflineClient.ToString());
		w.WriteAttributeString("CanOpenFileAsync", CanOpenFileAsync.ToString());
		w.WriteAttributeString("EnableFolderCreation", EnableFolderCreation.ToString());
		w.WriteAttributeString("IrmEnabled", IrmEnabled.ToString());
		w.WriteAttributeString("IrmSyncable", IrmEnabled.ToString());
		w.WriteAttributeString("IsApplicationList", IsApplicationList.ToString());
		w.WriteAttributeString("PreserveEmptyValues", ((Flags & 0x800000000000L) != 0).ToString());
		w.WriteAttributeString("StrictTypeCoercion", ((Flags & 0x100000000000000L) != 0).ToString());
		w.WriteAttributeString("EnforceDataValidation", EnforceDataValidation.ToString());
		w.WriteAttributeString("MaxItemsPerThrottledOperation", ParentWeb.Site.WebApplication.MaxItemsPerThrottledOperation.ToString(CultureInfo.InvariantCulture));
	}

	private void WriteValidationPropertiesXml(XmlTextWriter w)
	{
		string validationFormulaWithFieldInternalNames = ValidationFormulaWithFieldInternalNames;
		string validationMessage = ValidationMessage;
		if (!string.IsNullOrEmpty(validationFormulaWithFieldInternalNames) || !string.IsNullOrEmpty(validationMessage))
		{
			w.WriteStartElement("Validation");
			if (!string.IsNullOrEmpty(validationMessage))
			{
				w.WriteAttributeString("Message", validationMessage);
			}
			if (!string.IsNullOrEmpty(validationFormulaWithFieldInternalNames))
			{
				w.WriteString(validationFormulaWithFieldInternalNames);
			}
			w.WriteEndElement();
			if (!string.IsNullOrEmpty(validationFormulaWithFieldInternalNames))
			{
				w.WriteStartElement("ValidationDisplayNames");
				w.WriteString(validationFormulaWithFieldInternalNames);
				w.WriteEndElement();
			}
		}
	}

	private Guid DeleteCore(DeleteOp deleteOp)
	{
		using SPReliabilityMonitor sPReliabilityMonitor = new SPReliabilityMonitor("ListDelete", TaggingUtilities.ReserveTag(4248664u), TaggingUtilities.ReserveTag(4248665u), TaggingUtilities.ReserveTag(4536064u));
		try
		{
			SPWeb parentWeb = ParentWeb;
			parentWeb.Request.DeleteList(parentWeb.Url, InternalName, (uint)deleteOp, out var pgDeleteTransactionId);
			m_Lists.SetListsStateAsDirty();
			sPReliabilityMonitor.Success();
			return pgDeleteTransactionId;
		}
		catch (Exception ex)
		{
			if (ex is SPException)
			{
				SPException ex2 = ex as SPException;
				if (ex2 is SPQueryThrottledException)
				{
					sPReliabilityMonitor.ExpectedFailure(TaggingUtilities.ReserveTag(4536031u), ex);
				}
				else
				{
					switch (ex2.ErrorCode)
					{
					case -2147016498:
						sPReliabilityMonitor.ExpectedFailure(TaggingUtilities.ReserveTag(4536032u), ex);
						break;
					case -2130575299:
						sPReliabilityMonitor.ExpectedFailure(TaggingUtilities.ReserveTag(4536033u), ex);
						break;
					case -2130575157:
						sPReliabilityMonitor.ExpectedFailure(TaggingUtilities.ReserveTag(4536034u), ex);
						break;
					}
				}
			}
			else if (ex is UnauthorizedAccessException)
			{
				sPReliabilityMonitor.ExpectedFailure(TaggingUtilities.ReserveTag(4536035u), ex);
			}
			sPReliabilityMonitor.UnexpectedFailure(ex);
			throw;
		}
	}

	[ClientCallableExceptionConstraint(FixedId = "a", ErrorCode = -2130575157, Condition = "This list cannot be deleted because it has related lists with relationship behavior constraints.", ErrorType = typeof(SPException))]
	[ClientCallableExceptionConstraint(FixedId = "listnotdeletable", ErrorCode = -2147016498, Condition = "The list can not be deleted.", ErrorType = typeof(SPException))]
	[ClientCallableExceptionConstraint(FixedId = "listuniquenotdeletable", ErrorCode = -2130575299, Condition = "The list can not be deleted.", ErrorType = typeof(SPException))]
	[ClientCallableMethod(Name = "DeleteObject", RemoveThisObjectFromParentCollection = true)]
	public void Delete()
	{
		SPFeatureUseProvider.LogFeatureUse("Content Management.Content.Lists.Remove");
		DeleteCore(DeleteOp.Delete);
	}

	[ClientCallableExceptionConstraint(FixedId = "a", ErrorCode = -2130575157, Condition = "This list cannot be deleted because it has related lists with relationship behavior constraints.", ErrorType = typeof(SPException))]
	[ClientCallableExceptionConstraint(FixedId = "listnotdeletable", ErrorCode = -2147016498, Condition = "The list can not be deleted.", ErrorType = typeof(SPException))]
	[ClientCallableExceptionConstraint(FixedId = "listuniquenotdeletable", ErrorCode = -2130575299, Condition = "The list can not be deleted.", ErrorType = typeof(SPException))]
	[ClientCallableMethod(RemoveThisObjectFromParentCollection = true)]
	public Guid Recycle()
	{
		SPFeatureUseProvider.LogFeatureUse("Content Management.Content.Lists.Close");
		return DeleteCore(DeleteOp.Recycle);
	}

	internal SPContentTypeCollection GetContentTypes(IList<Exception> exceptions)
	{
		if (m_ctcol == null)
		{
			m_ctcol = new SPContentTypeCollection(this, exceptions);
		}
		return m_ctcol;
	}

	public SPContentTypeId GetDirectChildContentType(SPContentTypeId contentTypeId)
	{
		SPContentTypeCollection contentTypes = ContentTypes;
		int generations = contentTypeId.Generations;
		foreach (SPContentType item in contentTypes)
		{
			SPContentTypeId id = item.Id;
			if (id.IsChildOf(contentTypeId) && id.Generations == generations + 1)
			{
				return id;
			}
		}
		throw new ArgumentException();
	}

	internal void ResetContentTypes()
	{
		m_ctcol = null;
	}

	[SubsetCallableExcludeMember(SubsetCallableExcludeMemberType.ProtectedMethod)]
	protected void EnsurePropsFresh()
	{
		//IL_0068: Unknown result type (might be due to invalid IL or missing references)
		if ((int)m_arrListProps[14u, m_iRow] == -1)
		{
			SPSecurity.SetListInHttpContext(HttpContext.Current, InternalName);
			SP2DSafeArrayWriter sP2DSafeArrayWriter = new SP2DSafeArrayWriter();
			uint num = 0u;
			int plRecycleBinCount = 0;
			m_Lists.Web.Request.GetListsWithCallback(m_Lists.Web.DefaultUrl, SPResourcePath.ToStorePath(m_Lists.Web.DefaultPath), m_Lists.Web.ID, InternalName, (int)BaseType, -1, -1, m_Lists.m_dwGetListFlags, (uint)m_Lists.m_filterFlags, m_Lists.m_bPrefetchMetadata, m_Lists.m_bSecurityTrim, m_Lists.m_bGetSecurityData, m_Lists.m_bPrefetchRelatedFields, (ISP2DSafeArrayWriter)(object)sP2DSafeArrayWriter, out plRecycleBinCount);
			_ = sP2DSafeArrayWriter.RowCount;
			num = (uint)sP2DSafeArrayWriter.ColumnCount;
			for (uint num2 = 0u; num2 < num; num2++)
			{
				m_arrListProps[num2, m_iRow] = sP2DSafeArrayWriter.ChunkedDataArray[(int)num2, 0];
			}
		}
	}

	private void EnsureListsPlusPropertiesFresh()
	{
		if (!m_FetchedListsPlusProps)
		{
			uint dwGetListFlags = m_Lists.m_dwGetListFlags;
			try
			{
				m_Lists.m_dwGetListFlags |= 32u;
				DirtyProps();
				EnsurePropsFresh();
				m_FetchedListsPlusProps = true;
			}
			finally
			{
				m_Lists.m_dwGetListFlags = dwGetListFlags;
			}
		}
	}

	internal void DirtyProps()
	{
		m_arrListProps[14u, m_iRow] = -1;
		m_cWns = -1;
		m_fieldIndexes = null;
		m_Lists.Web.Request.ClearListCache();
	}

	[SubsetCallableExcludeMember(SubsetCallableExcludeMemberType.MarshalByRefObject)]
	public void WriteRssFeed(Stream outputStream)
	{
		WriteRssFeed(outputStream, -1);
	}

	internal void EnsureRssView()
	{
		StringCollection strCollViewFields = new StringCollection();
		if (Views.GetViewByDisplayName("RssView") == null)
		{
			Views.Add("RssView", strCollViewFields, string.Empty, 25u, bPaged: false, bMakeViewDefault: false);
		}
		SPView sPView = Views["RssView"];
		sPView.Hidden = true;
		SPViewFieldCollection viewFields = sPView.ViewFields;
		viewFields.DeleteAll();
		foreach (SPField field in Fields)
		{
			if (SPRssUtility.CanIncludeInDescription(field) && !SPRssUtility.IsAutomaticallyMapped(field) && field.Reorderable)
			{
				viewFields.Add(field);
			}
		}
		sPView.Update();
	}

	public void EnsureRssSettings()
	{
		string value = RssDefault.ListChannelTitle(ParentWeb, this);
		string value2 = RssDefault.ListChannelDescription(ParentWeb, this);
		string value3 = RssDefault.ImageUrl(ParentWeb);
		SPFolder rootFolder = RootFolder;
		Hashtable properties = rootFolder.Properties;
		string text = "vti_rss_";
		properties[text + "DisplayOnQuicklaunch"] = 0;
		properties[text + "DisplayRssIcon"] = 1;
		properties[text + "LimitDescriptionLength"] = RssDefault.LimitDescriptionLength;
		properties[text + "ChannelTitle"] = value;
		properties[text + "ChannelDescription"] = value2;
		properties[text + "ChannelImageUrl"] = value3;
		properties[text + "ItemLimit"] = (int)RssDefault.ItemLimit;
		properties[text + "DayLimit"] = (int)RssDefault.DayLimit;
		rootFolder.Update();
		EnsureRssView();
	}

	[SubsetCallableExcludeMember(SubsetCallableExcludeMemberType.MarshalByRefObject)]
	public void WriteRssFeed(Stream outputStream, int meetingInstanceId)
	{
		WriteRssFeed(outputStream, meetingInstanceId, null);
	}

	[SubsetCallableExcludeMember(SubsetCallableExcludeMemberType.MarshalByRefObject)]
	public void WriteRssFeed(Stream outputStream, int meetingInstanceId, SPView spView)
	{
		new SPRssUtility().GenerateRssListFeed(this, outputStream, meetingInstanceId, spView);
	}

	public SPChangeCollection GetChanges()
	{
		return GetChanges(new SPChangeQuery(AllChangeObjectTypes: true, AllChangeTypes: true));
	}

	public SPChangeCollection GetChanges(SPChangeToken changeToken)
	{
		SPChangeQuery sPChangeQuery = new SPChangeQuery(AllChangeObjectTypes: true, AllChangeTypes: true);
		sPChangeQuery.ChangeTokenStart = changeToken;
		return new SPChangeCollection(this, sPChangeQuery);
	}

	public SPChangeCollection GetChanges(SPChangeToken changeToken, SPChangeToken changeTokenEnd)
	{
		return GetChanges(changeToken, changeTokenEnd, ignoreStartNotFoundError: false, 1000L);
	}

	internal SPChangeCollection GetChanges(SPChangeToken changeToken, SPChangeToken changeTokenEnd, bool ignoreStartNotFoundError, long fetchLimit)
	{
		SPChangeQuery sPChangeQuery = new SPChangeQuery(AllChangeObjectTypes: true, AllChangeTypes: true);
		sPChangeQuery.ChangeTokenStart = changeToken;
		sPChangeQuery.ChangeTokenEnd = changeTokenEnd;
		sPChangeQuery.IgnoreStartTokenNotFoundError = ignoreStartNotFoundError;
		sPChangeQuery.FetchLimit = fetchLimit;
		return new SPChangeCollection(this, sPChangeQuery);
	}

	[ClientCallable]
	public SPChangeCollection GetChanges([ClientCallableConstraint(Type = ClientCallableConstraintType.NotNull)] SPChangeQuery query)
	{
		return new SPChangeCollection(this, query);
	}

	[ClientCallableMethod(Name = "GetListItemChangesSinceToken", CacheReturnValue = false, ClientLibraryTargets = ClientLibraryTargets.RESTful)]
	[SubsetCallableExcludeMember(SubsetCallableExcludeMemberType.UnsupportedSPType)]
	internal Stream GetListItemChangesSinceToken(SPChangeLogItemQuery query)
	{
		if (query == null)
		{
			throw new ArgumentNullException("query");
		}
		if (RESTfulOperationContext.Current != null && HttpContext.Current != null)
		{
			HttpContext.Current.Response.ContentType = "text/xml";
		}
		if (string.IsNullOrEmpty(query.Query))
		{
			query.Query = "<Query />";
		}
		if (string.IsNullOrEmpty(query.Contains))
		{
			query.Contains = "<Contains />";
		}
		if (string.IsNullOrEmpty(query.ViewFields))
		{
			query.ViewFields = "<ViewFields />";
		}
		if (string.IsNullOrEmpty(query.RowLimit))
		{
			query.RowLimit = "0";
		}
		SPListItemChangesHelper sPListItemChangesHelper = new SPListItemChangesHelper(HttpContext.Current, this, query.ViewName);
		SPChunkedStringBuffer listItemChangesSinceTokenCore = sPListItemChangesHelper.GetListItemChangesSinceTokenCore(ID.ToString(), query.ViewName, query.Query, query.ViewFields, query.RowLimit, query.QueryOptions, string.IsNullOrEmpty(query.ChangeToken) ? null : query.ChangeToken, query.Contains, null, null, useKnowledge: false);
		if (listItemChangesSinceTokenCore != null)
		{
			listItemChangesSinceTokenCore.Insert(0, "<?xml version=\"1.0\" encoding=\"utf-8\" ?><GetListItemChangesSinceTokenResult>");
			listItemChangesSinceTokenCore.Append("</GetListItemChangesSinceTokenResult>");
			return listItemChangesSinceTokenCore.CreateUTF8ReadonlyStream();
		}
		return null;
	}

	[ClientCallableMethod(ClientLibraryTargets = ClientLibraryTargets.RESTful, Name = "getFileExtendedActivities", OperationType = OperationType.Read, IsBeta = true)]
	[SubsetCallableExcludeMember(SubsetCallableExcludeMemberType.PerSpec)]
	internal SPActivityEntitySet GetFileExtendedActivities(List<Guid> docIds, bool badgeOnly = false)
	{
		if (docIds == null || docIds.Count < 1)
		{
			ULS.SendTraceTag(34940114u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "SPList.GetFileExtendedActivities: the input docIds is empty");
			throw new ArgumentNullException("docIds");
		}
		if (SPContext.Current != null && !VariantConfiguration.IsExpFeatureToggleEnabled(SPContext.Current, ExpFeatureId.GetListFileExtendedActivities))
		{
			return null;
		}
		if (docIds.Count() > 50)
		{
			ULS.SendTraceTag(34940115u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Unexpected, "SPList.GetFileExtendedActivities: Number of DocIDs should not be more than 50.");
			throw new ArgumentOutOfRangeException("Max number of DocIDs allowed = 50.");
		}
		if (ParentWeb == null || ParentWeb.CurrentUser == null)
		{
			ULS.SendTraceTag(34940116u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Unexpected, "SPList.GetFileExtendedActivities: Cannot get current user information.");
			throw new InvalidOperationException("SPList.GetFileExtendedActivities: Cannot get current user information");
		}
		Dictionary<string, object> dictionary = new Dictionary<string, object>();
		dictionary.Add("DocIds", string.Join(",", Enumerable.ToArray(docIds)));
		using SPReliabilityMonitor sPReliabilityMonitor = new SPReliabilityMonitor("SPList.GetFileExtendedActivities", TaggingUtilities.ReserveTag(34940117u), TaggingUtilities.ReserveTag(34940118u), TaggingUtilities.ReserveTag(34940119u), SPComponentId.SPActivities, SPFeatureId.SPActivities_Badging, SPOperationId.SPActivities_GetFileExtendedActivities, SPLogType.Engagement, dictionary);
		SPActivityEntitySet sPActivityEntitySet = null;
		try
		{
			CheckPermissions(SPBasePermissions.ViewListItems);
			sPActivityEntitySet = SPActivityEntitySet.GetFileExtendedActivityEntitySet(this, docIds, ParentWeb.CurrentUser.ID, badgeOnly);
			sPReliabilityMonitor.Success(dictionary);
		}
		catch (UnauthorizedAccessException ex)
		{
			sPReliabilityMonitor.ExpectedFailure(TaggingUtilities.ReserveTag(34940120u), ex);
			throw;
		}
		catch (Exception ex2)
		{
			ULS.SendTraceTag(34940121u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Unexpected, "SPList.GetFileExtendedActivities: Exception while getting SPList FileExtendedActivities. Exception: [{0}]", ex2);
			sPReliabilityMonitor.UnexpectedFailure(ex2);
			throw;
		}
		return sPActivityEntitySet;
	}

	internal SPActivityCollection GetFileExtendedActivityProperties(List<Guid> docIds, bool badgeOnly = false)
	{
		if (docIds == null || docIds.Count < 1)
		{
			ULS.SendTraceTag(33855327u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "SPList.GetFileExtendedActivityProperties: the input docIds is empty");
			throw new ArgumentNullException("docIds");
		}
		if (SPContext.Current != null && !VariantConfiguration.IsExpFeatureToggleEnabled(SPContext.Current, ExpFeatureId.GetListFileExtendedActivities))
		{
			return null;
		}
		if (docIds.Count > 50)
		{
			ULS.SendTraceTag(33855328u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Unexpected, "SPList.GetFileExtendedActivityProperties: Number of DocIDs should not be more than 50.");
			throw new ArgumentException("Max number of DocIDs allowed = 50.");
		}
		if (ParentWeb == null || ParentWeb.CurrentUser == null)
		{
			ULS.SendTraceTag(33855329u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Unexpected, "SPList.GetFileExtendedActivityProperties: Cannot get current user information.");
			throw new InvalidOperationException("SPList.GetFileExtendedActivityProperties: Cannot get current user information");
		}
		Dictionary<string, object> dictionary = new Dictionary<string, object>();
		dictionary.Add("DocIds", string.Join(",", Enumerable.ToArray(docIds)));
		using SPReliabilityMonitor sPReliabilityMonitor = new SPReliabilityMonitor("SPList.GetFileExtendedActivityProperties", TaggingUtilities.ReserveTag(33855330u), TaggingUtilities.ReserveTag(33855331u), TaggingUtilities.ReserveTag(33855360u), SPComponentId.SPActivities, SPFeatureId.SPActivities_Badging, SPOperationId.SPActivities_GetFileExtendedActivities, SPLogType.Engagement, dictionary);
		SPActivityCollection sPActivityCollection = null;
		try
		{
			CheckPermissions(SPBasePermissions.ViewListItems);
			SPActivityQuery fileExtendedActivityQuery = SPActivityQuery.GetFileExtendedActivityQuery(docIds, ParentWeb.CurrentUser.ID);
			fileExtendedActivityQuery.RequireSecurityTrim = true;
			sPActivityCollection = new SPActivityCollection(this, fileExtendedActivityQuery, null, SPActivityCollection.ActivityQueryScope.BadgeQuery, badgeOnly);
			sPReliabilityMonitor.Success(dictionary);
		}
		catch (UnauthorizedAccessException ex)
		{
			sPReliabilityMonitor.ExpectedFailure(TaggingUtilities.ReserveTag(33855361u), ex);
			throw;
		}
		catch (Exception ex2)
		{
			ULS.SendTraceTag(33855362u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Unexpected, "SPList.GetFileExtendedActivityProperties: Exception while getting SPList FileExtendedActivities. Exception: [{0}]", ex2);
			sPReliabilityMonitor.UnexpectedFailure(ex2);
			throw;
		}
		return sPActivityCollection;
	}

	internal SPBasePermissions GetEffectiveBasePermissions(bool includeExternalDataSourcePerms)
	{
		SPWeb parentWeb = ParentWeb;
		SPBasePermissions sPBasePermissions = (SPBasePermissions)parentWeb.Request.GetWebListPermMask(parentWeb.Url, InternalName);
		if (includeExternalDataSourcePerms && HasExternalDataSource)
		{
			try
			{
				SPListDataSource dataSource = DataSource;
				if (!dataSource.HasCreator)
				{
					sPBasePermissions = (SPBasePermissions)((ulong)sPBasePermissions & 0xFFFFFFFFFFFFFFFDuL);
				}
				if (!dataSource.HasUpdater)
				{
					sPBasePermissions = (SPBasePermissions)((ulong)sPBasePermissions & 0xFFFFFFFFFFFFFFFBuL);
				}
				if (!dataSource.SupportsDelete)
				{
					sPBasePermissions = (SPBasePermissions)((ulong)sPBasePermissions & 0xFFFFFFFFFFFFFFF7uL);
				}
			}
			catch (SPException ex)
			{
				Exception ex2;
				for (ex2 = ex; ex2 != null; ex2 = ex2.InnerException)
				{
					if (ex2 is MetadataObjectNotFoundException)
					{
						ULS.SendTraceTag(2213650u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Verbose, "Entity has been deleted, ListItems permissions removed as they can not be evaluated.");
						sPBasePermissions = (SPBasePermissions)((ulong)sPBasePermissions & 0xFFFFFFFFFFFFFFFDuL);
						sPBasePermissions = (SPBasePermissions)((ulong)sPBasePermissions & 0xFFFFFFFFFFFFFFFBuL);
						sPBasePermissions = (SPBasePermissions)((ulong)sPBasePermissions & 0xFFFFFFFFFFFFFFF7uL);
						break;
					}
				}
				if (ex2 == null)
				{
					throw;
				}
			}
		}
		return sPBasePermissions;
	}

	private void EnsureCurrentFolderInfo()
	{
		if (m_bFetchedInfoForCurrentFolder)
		{
			return;
		}
		SPWeb parentWeb = ParentWeb;
		string text = null;
		SPContext current = SPContext.Current;
		if (current != null)
		{
			text = current.QueryStringRootFolderUrl;
		}
		if (string.IsNullOrEmpty(text))
		{
			m_EffectivePermMaskForCurrentFolder = EffectiveBasePermissions;
		}
		else
		{
			bool pbPreFetched;
			SPBasePermissions listCurrentFolderInfo = (SPBasePermissions)parentWeb.Request.GetListCurrentFolderInfo(parentWeb.Url, InternalName, out m_CurrentFolderId, out pbPreFetched);
			if (pbPreFetched)
			{
				m_EffectivePermMaskForCurrentFolder = listCurrentFolderInfo;
			}
			else
			{
				SPListItem sPListItem = null;
				try
				{
					sPListItem = ((!UseSPResourcePath) ? parentWeb.GetItem(text, false, false, false) : parentWeb.GetItem(SPResourcePath.FromDecodedUrl(text), false, false, false));
				}
				catch (UriFormatException)
				{
					sPListItem = null;
				}
				if (sPListItem == null)
				{
					m_EffectivePermMaskForCurrentFolder = EffectiveBasePermissions;
					if (current != null)
					{
						current.QueryStringRootFolderUrl = null;
					}
					m_bBadRootFolder = true;
				}
				else
				{
					m_EffectivePermMaskForCurrentFolder = sPListItem.EffectiveBasePermissions;
					m_CurrentFolderId = sPListItem.ID;
					if (!SPKillSwitch.IsActivated(s_guidProgIdListContextInfo, "4/23/2018", "Add ProgId to ListContextInfo"))
					{
						m_CurrentFolderProgId = sPListItem.ProgId;
					}
				}
			}
		}
		m_bFetchedInfoForCurrentFolder = true;
	}

	public override void CheckPermissions(SPBasePermissions permissionMask)
	{
		SPSecurity.SetListInHttpContext(HttpContext.Current, InternalName);
		base.CheckPermissions(permissionMask);
	}

	public bool DoesUserHavePermissionsForUI(SPBasePermissions permissionMask)
	{
		if (permissionMask != SPBasePermissions.EmptyMask)
		{
			return (EffectiveBasePermissionsForUI & permissionMask) == permissionMask;
		}
		return true;
	}

	public bool DoesUserHavePermissions(SPBasePermissions permissionMask, bool checkFolder)
	{
		if (checkFolder)
		{
			return (EffectiveFolderPermissions & permissionMask) == permissionMask;
		}
		return (EffectiveBasePermissions & permissionMask) == permissionMask;
	}

	public bool DoesUserHavePermissionsForUI(SPBasePermissions permissionMask, bool checkFolder)
	{
		if (checkFolder)
		{
			return (EffectiveFolderPermissionsForUI & permissionMask) == permissionMask;
		}
		return (EffectiveBasePermissionsForUI & permissionMask) == permissionMask;
	}

	public override SPBasePermissions GetUserEffectivePermissions(string userName)
	{
		return Microsoft.SharePoint.Utilities.SPUtility.GetPermissions(userName, ParentWeb, this, useCache: false);
	}

	[ClientCallableMethod(Name = "GetUserEffectivePermissions", OperationType = OperationType.Read)]
	internal SPBasePermissions_Client GetUserEffectivePermissions_Client([ClientCallableConstraint(Type = ClientCallableConstraintType.NotNull)] string userName)
	{
		if (string.IsNullOrEmpty(userName))
		{
			throw new ArgumentNullException("userName");
		}
		return new SPBasePermissions_Client(GetUserEffectivePermissions(userName));
	}

	internal override SPBasePermissions GetUserEffectivePermissionsOptimized(SPUser user)
	{
		return Microsoft.SharePoint.Utilities.SPUtility.GetPermissionsOptimized(user, ParentWeb, this);
	}

	public override SPPermissionInfo GetUserEffectivePermissionInfo(string userName)
	{
		return Microsoft.SharePoint.Utilities.SPUtility.GetPermissionInfo(userName, ParentWeb, this);
	}

	public bool DoesUserHavePermissions(SPUser user, SPBasePermissions permissionMask)
	{
		return Microsoft.SharePoint.Utilities.SPUtility.DoesUserHavePermissions(user, permissionMask, this);
	}

	internal void ThrowIfResetRoleInheritanceNotAllowed()
	{
	}

	[ClientCallable]
	public override void ResetRoleInheritance()
	{
		ThrowIfResetRoleInheritanceNotAllowed();
		base.ResetRoleInheritance();
		m_arrListProps[33u, m_iRow] = SecurableObjectImpl.ScopeId;
	}

	[ClientCallable]
	public override void BreakRoleInheritance(bool copyRoleAssignments, bool clearSubscopes)
	{
		base.BreakRoleInheritance(copyRoleAssignments, clearSubscopes);
		m_arrListProps[33u, m_iRow] = SecurableObjectImpl.ScopeId;
	}

	private void SplitSendToLocationProperties()
	{
		string text = (string)m_arrListProps[32u, m_iRow];
		if (text == null)
		{
			m_SendToLocationName = "";
			m_SendToLocationUrl = "";
			return;
		}
		string[] array = text.Split('|');
		if (array.Length != 2)
		{
			m_SendToLocationName = "";
			m_SendToLocationUrl = "";
		}
		else
		{
			m_SendToLocationName = array[0];
			m_SendToLocationUrl = array[1];
		}
	}

	internal string CalculateCompositeSendToLocation()
	{
		string text = "";
		string text2 = "";
		if (!string.IsNullOrEmpty(SendToLocationName))
		{
			text = SendToLocationName.Replace("|", "");
		}
		if (!string.IsNullOrEmpty(SendToLocationUrl))
		{
			text2 = SendToLocationUrl.Replace("|", "");
		}
		return text + "|" + text2;
	}

	private SPFieldLookup GetResourcesField()
	{
		SPFieldLookup sPFieldLookup = Fields.GetFieldByInternalName("Facilities", bThrowException: false) as SPFieldLookup;
		if (sPFieldLookup == null)
		{
			Microsoft.SharePoint.Utilities.SPUtility.ThrowSPExceptionWithTraceTag(912816185u, ULSCat.msoulscat_WSS_General, "CantFindFacilitiesField", BaseTemplate);
		}
		return sPFieldLookup;
	}

	internal void FixFieldsFromColumnTemplate()
	{
		SPWeb parentWeb = ParentWeb;
		SPSite site = parentWeb.Site;
		SqlSession sqlSession = site.SqlSession;
		HybridDictionary hybridDictionary = new HybridDictionary();
		using (new SPSecurityOnOperationScope(SPSecurity.SPOperationCode.ReadOnlyOpenPermissionCheck, this))
		{
			using SPSqlCommand sPSqlCommand = SPStoredProceduresContent.proc_ListUnghostedFieldTemplatesInList(site.ID, parentWeb.ID, ID);
			((SqlCommand)sPSqlCommand).CommandTimeout = 0;
			using SqlDataReader sqlDataReader = sqlSession.ExecuteReader(sPSqlCommand);
			while (sqlDataReader.Read())
			{
				Guid guid = (Guid)sqlDataReader[0];
				hybridDictionary[guid] = sqlDataReader[1] as string;
			}
		}
		Dictionary<Guid, bool> dictionary = SPBaseFieldId.FieldIdsOfBaseType(BaseType);
		if (dictionary != null)
		{
			string text = site.ServerRelativeUrl;
			if (Microsoft.SharePoint.Utilities.SPUtility.StsStartsWith(text, "/"))
			{
				text = text.Substring(1);
			}
			using (new SPSecurityOnOperationScope(SPSecurity.SPOperationCode.ReadOnlyOpenPermissionCheck, this))
			{
				SPStoredProceduresContent.tvpArrayOfGuids FieldIdData;
				using SPSqlCommand sPSqlCommand2 = SPStoredProceduresContent.proc_GetUnghostedBaseFieldTemplateInSite(site.ID, text, out FieldIdData);
				foreach (Guid key in dictionary.Keys)
				{
					FieldIdData.Add(key);
				}
				using SqlDataReader sqlDataReader2 = sqlSession.ExecuteReader(sPSqlCommand2);
				while (true)
				{
					if (sqlDataReader2.Read())
					{
						if (!sqlDataReader2.IsDBNull(1))
						{
							Guid guid2 = (Guid)sqlDataReader2[0];
							hybridDictionary[guid2] = sqlDataReader2[1] as string;
						}
					}
					else if (!sqlDataReader2.NextResult())
					{
						break;
					}
				}
			}
		}
		HybridDictionary hybridDictionary2 = new HybridDictionary();
		foreach (Guid key2 in hybridDictionary.Keys)
		{
			SPField sPField = Fields[key2];
			string text2 = hybridDictionary[key2] as string;
			if (sPField != null)
			{
				if (sPField.Type == SPFieldType.Calculated || sPField.Type == SPFieldType.Computed)
				{
					hybridDictionary2[key2] = text2;
				}
				else
				{
					fixFieldShema(sPField, text2);
				}
			}
		}
		foreach (Guid key3 in hybridDictionary2.Keys)
		{
			SPField fld = Fields[key3];
			string strXml = hybridDictionary[key3] as string;
			fixFieldShema(fld, strXml);
		}
	}

	private void fixFieldShema(SPField fld, string strXml)
	{
		bool flag = false;
		Guid id = fld.Id;
		SPWeb parentWeb = ParentWeb;
		if (!string.IsNullOrEmpty(strXml) && fld.FromBaseType)
		{
			string fieldAttributeValue = fld.GetFieldAttributeValue("Type");
			string text = null;
			string schemaXml = fld.SchemaXml;
			int num = strXml.IndexOf(">", StringComparison.OrdinalIgnoreCase);
			int startIndex = schemaXml.IndexOf(">", StringComparison.OrdinalIgnoreCase);
			if (num >= 0)
			{
				string text2 = strXml.Substring(0, num);
				int num2 = text2.IndexOf(" Type=", StringComparison.OrdinalIgnoreCase);
				if (num2 > 0)
				{
					num2++;
					text2 = text2.Substring(num2);
					num2 = text2.IndexOf("\"", StringComparison.OrdinalIgnoreCase);
					if (num2 > 0)
					{
						int num3 = text2.IndexOf("\"", num2 + 1, StringComparison.OrdinalIgnoreCase);
						if (num3 > num2)
						{
							text = text2.Substring(num2 + 1, num3 - num2 - 1);
						}
					}
				}
				flag = fieldAttributeValue != text;
				if (fld.Type == SPFieldType.Computed)
				{
					strXml = strXml.Substring(0, num) + schemaXml.Substring(startIndex);
				}
			}
		}
		if (fld.Type == SPFieldType.Lookup && !flag && fld is SPFieldLookup sPFieldLookup)
		{
			strXml = EnsureLookupFieldSchemaXmlHasList(sPFieldLookup.LookupList, strXml);
		}
		if (fld.FromBaseType && flag)
		{
			return;
		}
		if (SPLocalizationCollection.HasLocalizations(strXml))
		{
			using (new SPSecurity.SuppressAccessDeniedRedirectInScope())
			{
				try
				{
					ParentWeb.FieldLocalizations?.Localize(strXml, out strXml);
				}
				catch (UnauthorizedAccessException)
				{
				}
			}
		}
		try
		{
			if (fld is SPFieldDateTime && parentWeb.RegionalSettings.CalendarType != 1)
			{
				SPField sPField = parentWeb.AvailableFields[id] as SPFieldDateTime;
				if (sPField != null && !string.IsNullOrEmpty(sPField.DefaultValue) && sPField.DefaultValue.EndsWith("Z", StringComparison.OrdinalIgnoreCase))
				{
					XmlDocument xmlDocument = new XmlDocument();
					using (XmlTextReader xmlTextReader = new XmlTextReader(new StringReader(strXml)))
					{
						xmlTextReader.DtdProcessing = DtdProcessing.Prohibit;
						xmlDocument.Load(xmlTextReader);
					}
					if (xmlDocument.DocumentElement.SelectSingleNode("Default") is XmlElement xmlElement)
					{
						if (!SPGlobal.GetNamedIntItem(xmlDocument.DocumentElement, "CalType", out var iValue) || iValue == 0)
						{
							iValue = parentWeb.RegionalSettings.CalendarType;
						}
						string innerText = xmlElement.InnerText;
						xmlElement.InnerText = Microsoft.SharePoint.Utilities.SPUtility.GregorianISOToIntlISODate(parentWeb, innerText, iValue);
						fld.SchemaXml = xmlDocument.DocumentElement.OuterXml;
					}
					else
					{
						fld.SchemaXml = strXml;
					}
				}
				else
				{
					fld.SchemaXml = strXml;
				}
			}
			else
			{
				fld.SchemaXml = strXml;
			}
		}
		catch (SPException ex2)
		{
			ULS.SendTraceTag(2142736u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.High, "Error Update Field with id '{0}' for list {1} with schema {2},  Exception: {3}", id.ToString("B"), InternalName, strXml, ex2);
		}
	}

	private string EnsureLookupFieldSchemaXmlHasList(string strLookupList, string strXml)
	{
		if (string.IsNullOrEmpty(strLookupList))
		{
			return strXml;
		}
		if (string.IsNullOrEmpty(strXml))
		{
			return strXml;
		}
		XmlDocument xmlDocument = new XmlDocument();
		try
		{
			using XmlTextReader xmlTextReader = new XmlTextReader(new StringReader(strXml));
			xmlTextReader.DtdProcessing = DtdProcessing.Prohibit;
			xmlDocument.Load(xmlTextReader);
		}
		catch (Exception)
		{
			using XmlTextReader xmlTextReader2 = new XmlTextReader(new StringReader(SPStringUtility.RemoveControlChars(strXml)));
			xmlTextReader2.DtdProcessing = DtdProcessing.Prohibit;
			xmlDocument.Load(xmlTextReader2);
		}
		XmlNode documentElement = xmlDocument.DocumentElement;
		string namedStringItem = SPGlobal.GetNamedStringItem(documentElement, "Type");
		if (string.IsNullOrEmpty(namedStringItem) || SPField.GetFieldType(namedStringItem) != SPFieldType.Lookup)
		{
			return strXml;
		}
		if (string.IsNullOrEmpty(SPGlobal.GetNamedStringItem(documentElement, "List")))
		{
			SPGlobal.SetNamedStringItem(documentElement.OwnerDocument, documentElement, "List", strLookupList);
			return documentElement.OuterXml;
		}
		return strXml;
	}

	public bool IsContentTypeAllowed(SPContentTypeId id)
	{
		if (BaseType == SPBaseType.DocumentLibrary)
		{
			if (id.IsFile || id.IsNonDiscussionFolder)
			{
				if (id.IsChildOf(SPBuiltInContentTypeId.WikiDocument) && BaseTemplate != SPListTemplateType.WebPageLibrary)
				{
					return false;
				}
				return true;
			}
			return false;
		}
		if (id.IsFile)
		{
			return false;
		}
		return true;
	}

	public bool IsContentTypeAllowed(SPContentType ct)
	{
		if (ct == null)
		{
			throw new ArgumentNullException("ct");
		}
		return IsContentTypeAllowed(ct.Id);
	}

	internal void ProvisionField(SPField fld, SPAddFieldOptions op, bool bRecurAllowed, bool bAddToDefaultView, Dictionary<Guid, bool> dictAdd)
	{
		SPField fieldById = Fields.GetFieldById(fld.Id, bThrowException: false);
		if (fieldById != null)
		{
			return;
		}
		dictAdd[fld.Id] = true;
		if (bRecurAllowed)
		{
			IList<Guid> fieldRefIds = fld.FieldRefIds;
			if (fieldRefIds != null)
			{
				foreach (Guid item in fieldRefIds)
				{
					if (!dictAdd.ContainsKey(item))
					{
						SPField sPField = ParentWeb.AvailableFields[item];
						ProvisionField(sPField, op, sPField.FieldRefIds != null && sPField.FieldRefIds.Count > 0, bAddToDefaultView: false, dictAdd);
					}
				}
			}
		}
		SPFieldMultiLineText sPFieldMultiLineText = fld as SPFieldMultiLineText;
		if (fld is SPFieldCalculated sPFieldCalculated)
		{
			sPFieldCalculated.Formula = sPFieldCalculated.DisplayFormulaFromListFields(Fields);
		}
		if (sPFieldMultiLineText != null && sPFieldMultiLineText.RichText && BaseType == SPBaseType.DocumentLibrary)
		{
			sPFieldMultiLineText.RichText = false;
			Fields.AddFieldAsXml(sPFieldMultiLineText.SchemaXmlWithResourceTokens, bAddToDefaultView, op);
		}
		else
		{
			Fields.AddFieldAsXml(fld.SchemaXmlWithResourceTokens, bAddToDefaultView, op);
		}
		if (!fld.TitleResource.ResxBased)
		{
			SPField sPField2 = Fields[fld.Id];
			sPField2.TitleResource.CopyValues(fld.TitleResource);
			sPField2.TitleResource.UpdateInternal();
		}
		if (!fld.DescriptionResource.ResxBased)
		{
			SPField sPField3 = Fields[fld.Id];
			sPField3.DescriptionResource.CopyValues(fld.DescriptionResource);
			sPField3.DescriptionResource.UpdateInternal();
		}
	}

	internal string GetKnowledge(string syncScope)
	{
		string text = "vti_Knowledge";
		if (!string.IsNullOrEmpty(syncScope))
		{
			text = text + "_" + syncScope;
		}
		return (string)Properties[text];
	}

	internal static string GenerateKnowledgePropertyName(string syncScope)
	{
		string text = "vti_Knowledge";
		if (!string.IsNullOrEmpty(syncScope))
		{
			text = text + "_" + syncScope;
		}
		return text;
	}

	internal void DirtySPFormCollection()
	{
		if (m_Forms != null)
		{
			ULS.SendTraceTag(842490987u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Verbose, "Dirty the SPFormCollection and list cache for list {0}", ID.ToString("B"));
			m_Forms.SetDirty();
			DirtyProps();
		}
		if (m_LightweightForms != null)
		{
			ULS.SendTraceTag(842490988u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Verbose, "Dirty the light weight SPFormCollection and list cache for list {0}", ID.ToString("B"));
			m_LightweightForms.SetDirty();
			DirtyProps();
		}
	}

	[SuppressPoundPercentUnsafeRef(new string[] { "84f83502-8ddb-49c4-bef3-cb34efedf683" })]
	private void SetServerRelativeDefaultFormUrl(PAGETYPE pageType, SPResourcePath serverRelativeUrl)
	{
		bool flag = false;
		bool flag2 = false;
		SPForm sPForm = null;
		SPFile sPFile = null;
		SPLimitedWebPartManager sPLimitedWebPartManager = null;
		if (PAGETYPE.PAGE_EDITFORM != pageType && PAGETYPE.PAGE_DISPLAYFORM != pageType && PAGETYPE.PAGE_NEWFORM != pageType)
		{
			Microsoft.SharePoint.Utilities.SPUtility.ThrowSPExceptionWithTraceTag(859060067u, ULSCat.msoulscat_WSS_General, "InvalidPageTypeForAForm", pageType.ToString(), PAGETYPE.PAGE_EDITFORM.ToString(), PAGETYPE.PAGE_DISPLAYFORM.ToString(), PAGETYPE.PAGE_NEWFORM.ToString());
		}
		if (SPResourcePath.IsNullOrEmpty(serverRelativeUrl))
		{
			Microsoft.SharePoint.Utilities.SPUtility.ThrowArgumentExceptionWithTraceTag(859060068u, ULSCat.msoulscat_WSS_General, "serverRelativeUrl", typeof(ArgumentNullException));
		}
		if (IsUserInformationList)
		{
			Microsoft.SharePoint.Utilities.SPUtility.ThrowSPExceptionWithTraceTag(1647600234u, ULSCat.msoulscat_WSS_General, "CantCustomizeFormsForUserInformationList");
		}
		try
		{
			sPForm = Forms[serverRelativeUrl];
		}
		catch (ArgumentException ex)
		{
			ULS.SendTraceTag(842490989u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Monitorable, "An ArgumentException was thrown trying to get an SPForm for Url {0}.  This may indicate that the SPFormCollection is out of date.  Will refresh the collection and try again.  Details: {1}", SPResourcePath.ToDecodedUrl(serverRelativeUrl), ex.ToString());
			DirtySPFormCollection();
			sPForm = Forms[serverRelativeUrl];
		}
		if (pageType != sPForm.Type)
		{
			Microsoft.SharePoint.Utilities.SPUtility.ThrowSPExceptionWithTraceTag(859060069u, ULSCat.msoulscat_WSS_General, "SPFormUrlDoesNotMatchPageType", SPResourcePath.ToDecodedUrl(serverRelativeUrl), pageType.ToString(), sPForm.Type.ToString(), pageType.ToString());
		}
		sPFile = ParentWeb.GetFile(sPForm.ServerRelativePath);
		sPLimitedWebPartManager = sPFile.GetLimitedWebPartManager(PersonalizationScope.Shared);
		foreach (System.Web.UI.WebControls.WebParts.WebPart webPart3 in sPLimitedWebPartManager.WebParts)
		{
			if (webPart3 is IListWebPart listWebPart && pageType == listWebPart.PageType)
			{
				flag = true;
				ULS.SendTraceTag(842490990u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Verbose, "The web part {0} of page type {1} implements IListWebPart.  SPViewFlags for the web part are {2}.", webPart3.GetType().ToString(), pageType.ToString(), listWebPart.ViewFlags.ToString());
				if (SPViewFlags.Default != (listWebPart.ViewFlags & SPViewFlags.Default))
				{
					listWebPart.ViewFlags |= SPViewFlags.Default;
					ULS.SendTraceTag(842490991u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Verbose, "The {0} SPViewFlag was added and current SPViewFlags were changed to {1}.", SPViewFlags.Default.ToString(), listWebPart.ViewFlags.ToString());
					sPLimitedWebPartManager.SaveChanges(webPart3);
					flag2 = true;
				}
			}
		}
		if (!flag)
		{
			Microsoft.SharePoint.Utilities.SPUtility.ThrowSPExceptionWithTraceTag(859060070u, ULSCat.msoulscat_WSS_General, "SPFormNotFoundThatImplementsIListWebPart", SPResourcePath.ToDecodedUrl(serverRelativeUrl));
		}
		ULS.SendTraceTag(842490992u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Verbose, "New default form is {0}, page type {1}", sPForm.Url, sPForm.Type.ToString());
		foreach (SPForm form in Forms)
		{
			bool flag3 = Microsoft.SharePoint.Utilities.SPUtility.StsCompareStrings(sPForm.Url, form.Url);
			ULS.SendTraceTag(842490993u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Verbose, "Inspecting form {0}, page type {1} to change it to a non-default form.", form.Url, form.Type.ToString());
			if (flag3 || sPForm.Type != form.Type)
			{
				continue;
			}
			sPFile = ParentWeb.GetFile(form.ServerRelativePath);
			sPLimitedWebPartManager = sPFile.GetLimitedWebPartManager(PersonalizationScope.Shared);
			foreach (System.Web.UI.WebControls.WebParts.WebPart webPart4 in sPLimitedWebPartManager.WebParts)
			{
				if (!(webPart4 is IListWebPart listWebPart2) || pageType != listWebPart2.PageType)
				{
					continue;
				}
				ULS.SendTraceTag(842490994u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Verbose, "The web part {0} of page type {1} implements IListWebPart.  SPViewFlags for the web part are {2}.", webPart4.GetType().ToString(), pageType.ToString(), listWebPart2.ViewFlags.ToString());
				if (SPViewFlags.Default == (listWebPart2.ViewFlags & SPViewFlags.Default))
				{
					listWebPart2.ViewFlags &= ~SPViewFlags.Default;
					if (SPViewFlags.None == listWebPart2.ViewFlags)
					{
						listWebPart2.ViewFlags = SPViewFlags.Html;
					}
					ULS.SendTraceTag(842490995u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Verbose, "The {0} SPViewFlag was removed and current SPViewFlags were changed to {1}.", SPViewFlags.Default.ToString(), listWebPart2.ViewFlags.ToString());
					sPLimitedWebPartManager.SaveChanges(webPart4);
					flag2 = true;
				}
			}
		}
		if (flag2)
		{
			DirtySPFormCollection();
		}
	}

	private string GetServerRelativeDefaultFormUrl(PAGETYPE pageType, bool useMobileForm)
	{
		SPForm sPForm = null;
		string text = null;
		if (PAGETYPE.PAGE_EDITFORM != pageType && PAGETYPE.PAGE_DISPLAYFORM != pageType && PAGETYPE.PAGE_NEWFORM != pageType)
		{
			Microsoft.SharePoint.Utilities.SPUtility.ThrowSPExceptionWithTraceTag(859060071u, ULSCat.msoulscat_WSS_General, "InvalidPageTypeForAForm", pageType.ToString(), PAGETYPE.PAGE_EDITFORM.ToString(), PAGETYPE.PAGE_DISPLAYFORM.ToString(), PAGETYPE.PAGE_NEWFORM.ToString());
		}
		sPForm = Forms[pageType];
		if (sPForm == null)
		{
			ULS.SendTraceTag(842490996u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Monitorable, "Failed to find the default form for PAGETYPE {0}.  Details: {1}", pageType.ToString(), Microsoft.SharePoint.Utilities.SPUtility.StackTraceString(ULSCat.msoulscat_WSS_General, ULSTraceLevel.Monitorable));
			return null;
		}
		if (useMobileForm)
		{
			text = sPForm.MobileUrl;
			if (!string.IsNullOrEmpty(text))
			{
				text = ParentWeb.GetServerRelativeUrlFromUrl(text);
			}
		}
		else
		{
			text = sPForm.ServerRelativeUrl;
		}
		return text;
	}

	[SubsetCallableExcludeMember(SubsetCallableExcludeMemberType.CollectionOfSPTypesReturnType)]
	public Collection<SPListItemInfo> GetItemsWithUniquePermissions()
	{
		return GetItemsWithUniquePermissions(int.MaxValue, folderOnly: false);
	}

	[SubsetCallableExcludeMember(SubsetCallableExcludeMemberType.CollectionOfSPTypesReturnType)]
	public Collection<SPListItemInfo> GetItemsWithUniquePermissions(int maxItemToReturn, bool folderOnly)
	{
		ParentWeb.CheckCurrentUserIsSiteAdmin();
		return GetItemsWithUniquePermissionsInternal(maxItemToReturn, folderOnly);
	}

	[ClientCallableMethod(Name = "GetBloomFilter", IsBeta = true)]
	public SPListBloomFilter GetBloomFilter(int startItemId)
	{
		if (!VariantConfiguration.IsExpFeatureToggleEnabled(SPContext.Current, ExpFeatureId.SPListBloomFilter))
		{
			ULS.SendTraceTag(24168466u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Monitorable, "The SPListBloomFilter flight is not enabled.");
			throw new SPExperimentalFeatureException();
		}
		SPListBloomFilterGenerator sPListBloomFilterGenerator = new SPListBloomFilterGenerator(this);
		sPListBloomFilterGenerator.GenerateBloomFilter(startItemId);
		return sPListBloomFilterGenerator.BloomFilter;
	}

	[ClientCallableMethod(Name = "GetBloomFilterWithCustomFields", IsBeta = true)]
	public SPListBloomFilter GetBloomFilterWithCustomFields(int listItemStartingID, List<string> internalFieldNames)
	{
		if (!VariantConfiguration.IsExpFeatureToggleEnabled(SPContext.Current, ExpFeatureId.SPListBloomFilter))
		{
			ULS.SendTraceTag(24168467u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Monitorable, "The SPListBloomFilter flight is not enabled.");
			throw new SPExperimentalFeatureException();
		}
		SPListBloomFilterGenerator sPListBloomFilterGenerator = new SPListBloomFilterGenerator(this, internalFieldNames);
		sPListBloomFilterGenerator.GenerateBloomFilter(listItemStartingID);
		return sPListBloomFilterGenerator.BloomFilter;
	}

	internal Collection<SPListItemInfo> GetItemsWithUniquePermissionsInternal(int maxItemToReturn, bool folderOnly)
	{
		Collection<SPListItemInfo> collection = new Collection<SPListItemInfo>();
		if (!HasUniqueScopes)
		{
			return collection;
		}
		bool flag = SPBaseType.DocumentLibrary == BaseType;
		bool flag2 = SPBaseType.Issue == BaseType;
		bool flag3 = SPListTemplateType.Links == BaseTemplate;
		int value = ((!flag) ? ((flag2 || flag3) ? 1 : 2) : 0);
		using (SPSqlCommand sPSqlCommand = SPStoredProceduresContent.proc_SecGetItemsWithUniquePermissions(ParentWeb.Site.ID, ParentWeb.ID, ID, value, maxItemToReturn, folderOnly))
		{
			using SqlDataReader sqlDataReader = ParentWeb.Site.SqlSession.ExecuteReader(sPSqlCommand);
			if (sqlDataReader.HasRows)
			{
				while (sqlDataReader.Read())
				{
					string url = sqlDataReader.GetString(0);
					int @int = sqlDataReader.GetInt32(1);
					string title = (sqlDataReader.IsDBNull(2) ? null : sqlDataReader.GetString(2));
					bool boolean = sqlDataReader.GetBoolean(3);
					SPListItemInfo item = new SPListItemInfo(url, @int, title, boolean);
					collection.Add(item);
				}
			}
		}
		return collection;
	}

	internal Collection<SPListItemInfo> GetItemsWithUniquePermissionsPaged(int maxItemToReturn, bool folderOnly, string lastScopeUrl)
	{
		ParentWeb.CheckCurrentUserIsSiteAdmin();
		if (lastScopeUrl == null)
		{
			lastScopeUrl = "";
		}
		return GetItemsWithUniquePermissionsPagedInternal(maxItemToReturn, folderOnly, lastScopeUrl);
	}

	internal Collection<SPListItemInfo> GetItemsWithUniquePermissionsPagedInternal(int maxItemToReturn, bool folderOnly, string lastScopeUrl)
	{
		Collection<SPListItemInfo> collection = new Collection<SPListItemInfo>();
		if (!HasUniqueScopes)
		{
			return collection;
		}
		if (!ParentWeb.Site.ContentDatabase.SupportsGetItemsWithUniquePermissionsPaged)
		{
			ULS.SendTraceTag(21878107u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "SPList.GetItemsWithUniquePermissionsPagedInternal: Cannot get items with unique permissions because the ContentDB is not upgraded");
			throw new NotSupportedException("Cannot support paging since ContentDB is not upgraded");
		}
		bool flag = SPBaseType.DocumentLibrary == BaseType;
		bool flag2 = SPBaseType.Issue == BaseType;
		bool flag3 = SPListTemplateType.Links == BaseTemplate;
		int value = ((!flag) ? ((flag2 || flag3) ? 1 : 2) : 0);
		using (SPSqlCommand sPSqlCommand = SPStoredProceduresContent.proc_SecGetItemsWithUniquePermissionsPaged(ParentWeb.Site.ID, ParentWeb.ID, ID, value, maxItemToReturn, folderOnly, lastScopeUrl))
		{
			using SqlDataReader sqlDataReader = ParentWeb.Site.SqlSession.ExecuteReader(sPSqlCommand);
			if (sqlDataReader.HasRows)
			{
				while (sqlDataReader.Read())
				{
					string url = sqlDataReader.GetString(0);
					int @int = sqlDataReader.GetInt32(1);
					string title = (sqlDataReader.IsDBNull(2) ? null : sqlDataReader.GetString(2));
					bool boolean = sqlDataReader.GetBoolean(3);
					SPListItemInfo item = new SPListItemInfo(url, @int, title, boolean);
					collection.Add(item);
				}
			}
		}
		return collection;
	}

	private void UpdateEventListDefaultContentType()
	{
		if (BaseTemplate != SPListTemplateType.Events || !ContentTypesEnabled)
		{
			return;
		}
		SPContentTypeId[] array = new SPContentTypeId[4]
		{
			SPBuiltInContentTypeId.ScheduleAndResourceReservation,
			SPBuiltInContentTypeId.ResourceReservation,
			SPBuiltInContentTypeId.Schedule,
			SPBuiltInContentTypeId.Event
		};
		Dictionary<SPContentTypeId, SPContentType> dictionary = new Dictionary<SPContentTypeId, SPContentType>();
		SPContentTypeId[] array2 = array;
		for (int i = 0; i < array2.Length; i++)
		{
			SPContentTypeId sPContentTypeId = array2[i];
			foreach (SPContentType contentType in ContentTypes)
			{
				SPContentTypeId id = contentType.Id;
				if (id.IsChildOf(sPContentTypeId) && id.Generations == sPContentTypeId.Generations + 1)
				{
					dictionary[sPContentTypeId] = contentType;
					break;
				}
			}
		}
		HashSet<SPContentTypeId> hashSet = new HashSet<SPContentTypeId>();
		if (!EnablePeopleSelector && !EnableResourceSelector)
		{
			hashSet.Add(SPBuiltInContentTypeId.Event);
		}
		else if (EnablePeopleSelector && !EnableResourceSelector)
		{
			hashSet.Add(SPBuiltInContentTypeId.Schedule);
		}
		else if (!EnablePeopleSelector && EnableResourceSelector)
		{
			hashSet.Add(SPBuiltInContentTypeId.ResourceReservation);
		}
		else
		{
			hashSet.Add(SPBuiltInContentTypeId.ResourceReservation);
			hashSet.Add(SPBuiltInContentTypeId.ScheduleAndResourceReservation);
		}
		List<SPContentType> list = new List<SPContentType>();
		SPContentTypeId[] array3 = array;
		foreach (SPContentTypeId sPContentTypeId2 in array3)
		{
			if (!hashSet.Contains(sPContentTypeId2))
			{
				continue;
			}
			if (!dictionary.ContainsKey(sPContentTypeId2))
			{
				SPContentType sPContentType2 = ParentWeb.AvailableContentTypes[sPContentTypeId2];
				if (sPContentType2 == null)
				{
					continue;
				}
				dictionary[sPContentTypeId2] = ContentTypes.Add(sPContentType2);
			}
			list.Add(dictionary[sPContentTypeId2]);
		}
		RootFolder.UniqueContentTypeOrder = list;
	}

	[ClientCallable]
	public string SaveAsNewView(string oldName, string newName, bool privateView, Uri uri)
	{
		using SPReliabilityMonitor sPReliabilityMonitor = new SPReliabilityMonitor("SPListSaveAsNewView", TaggingUtilities.ReserveTag(17597505u), TaggingUtilities.ReserveTag(17597506u), TaggingUtilities.ReserveTag(17597507u));
		SPView sPView = null;
		SPView sPView2 = null;
		NameValueCollection nameValueCollection = new NameValueCollection();
		Dictionary<string, FilterOperation> dictionary = new Dictionary<string, FilterOperation>();
		if (!Guid.TryParse(oldName, out var result))
		{
			ArgumentException ex = new ArgumentException("oldName is not a valid GUID", "oldName");
			sPReliabilityMonitor.UnexpectedFailure(TaggingUtilities.ReserveTag(17597508u), ex);
			throw ex;
		}
		string text = string.Empty;
		string sortDir = string.Empty;
		string empty = string.Empty;
		sPView2 = Views[result];
		empty = sPView2.ListViewXml;
		string url = uri.ToString();
		nameValueCollection = parseUrlInplaceview(url);
		if (nameValueCollection != null)
		{
			try
			{
				dictionary = GetFilterOperationsFromUrl(nameValueCollection);
			}
			catch (ArgumentException ex2)
			{
				sPReliabilityMonitor.UnexpectedFailure(TaggingUtilities.ReserveTag(17597509u), ex2);
				throw new ArgumentException(ex2.Message, "uri");
			}
			string[] values = nameValueCollection.GetValues("SortField");
			string[] values2 = nameValueCollection.GetValues("SortDir");
			if (values != null && values2 != null)
			{
				if (values.Length > 1 || values2.Length > 1)
				{
					ArgumentException ex3 = new ArgumentException("More than one sort field or direction specified", "uri");
					sPReliabilityMonitor.UnexpectedFailure(TaggingUtilities.ReserveTag(17597510u), ex3);
					throw ex3;
				}
				try
				{
					Fields.GetField(values[0]);
				}
				catch (Exception ex4)
				{
					sPReliabilityMonitor.UnexpectedFailure(TaggingUtilities.ReserveTag(17597511u), ex4);
					throw ex4;
				}
				text = values[0];
				sortDir = ((values2[0] == "Desc") ? "descending" : "ascending");
			}
			else if (values != null || values2 != null)
			{
				ArgumentException ex5 = new ArgumentException("Must specify both SortField and SortDir, or neither", "uri");
				sPReliabilityMonitor.UnexpectedFailure(TaggingUtilities.ReserveTag(17597512u), ex5);
				throw ex5;
			}
		}
		if (dictionary != null)
		{
			XmlElement xmlElement = SPDataSourceView.ModifyQueryForMultipleFilters(this, empty, dictionary);
			empty = ((xmlElement == null) ? DataFormWebPart.ApplyFilterToSelectCommandHelper(empty, dictionary, bCalledForceDataBind: false, newName, this) : xmlElement.OuterXml);
		}
		if (text.Length > 0)
		{
			XmlElement xmlElement2 = DataFormWebPart.SetAdHocSortClauseForSPDataSource(text, sortDir, empty);
			empty = xmlElement2.OuterXml;
		}
		sPView = Views.GetViewByDisplayName(newName);
		if (sPView == null)
		{
			SPViewCollection.SPViewType type = SPViewCollection.StringToSPViewType(sPView2.Type);
			sPView = Views.Add(newName, sPView2.ViewFields.ToStringCollection(), sPView2.Query, sPView2.RowLimit, sPView2.Paged, bMakeViewDefault: false, type, privateView);
		}
		sPView.SetViewXml(empty);
		sPView.Update();
		url = sPView.ServerRelativeUrl;
		if (privateView)
		{
			url = url.Substring(0, url.LastIndexOf('/'));
			url += "/PersonalViews.aspx?PageView=Personal&ShowWebPart=";
			url += sPView.InternalName;
		}
		sPReliabilityMonitor.Success();
		return url;
	}

	[ClientCallable(IsBeta = true)]
	internal SPView CreateMappedView(SPAppViewCreationInfo appViewCreationInfo, SPVisualizationAppTarget visualizationTarget)
	{
		if (!SPKillSwitch.IsActivated(CreatePublicAppViewKillSwitchId, "11/15/2016", "Create public app view by default"))
		{
			return PowerAppUtilities.CreateAppView(this, appViewCreationInfo, visualizationTarget);
		}
		return PowerAppUtilities.CreateAppView(this, appViewCreationInfo, personalView: true, visualizationTarget);
	}

	[ClientCallable(IsBeta = true)]
	internal SPVisualizationAppSynchronizationResult ValidateAppName(string appDisplayName)
	{
		SPVisualizationAppSynchronizationResult sPVisualizationAppSynchronizationResult = new SPVisualizationAppSynchronizationResult();
		using SPReliabilityMonitor sPReliabilityMonitor = new SPReliabilityMonitor("ValidateAppName", TaggingUtilities.ReserveTag(22873570u), TaggingUtilities.ReserveTag(22873571u), TaggingUtilities.ReserveTag(22873600u));
		try
		{
			ULS.SendTraceTag(22873601u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Monitorable, "Validating app name " + appDisplayName);
			ResourceProviderSyncUtility.ValidateAppName(sPVisualizationAppSynchronizationResult, this, appDisplayName);
			sPReliabilityMonitor.Success();
			return sPVisualizationAppSynchronizationResult;
		}
		catch (Exception ex)
		{
			ULS.SendExceptionTag(22873602u, ULSCat.msoulscat_WSS_General, ex);
			throw;
		}
	}

	[ClientCallable(IsBeta = true)]
	internal SPView PublishMappedView(Guid appId, SPVisualizationAppTarget visualizationTarget)
	{
		return PowerAppUtilities.PublishAppView(this, appId, visualizationTarget);
	}

	[ClientCallable(IsBeta = true)]
	internal SPView UnpublishMappedView(Guid appId, SPVisualizationAppTarget visualizationTarget)
	{
		return PowerAppUtilities.UnpublishAppView(this, appId, visualizationTarget);
	}

	[ClientCallable(IsBeta = true)]
	internal SPVisualizationAppSynchronizationResult GetMappedApp(Guid appId, SPVisualizationAppTarget visualizationAppTarget)
	{
		return PowerAppUtilities.GetMappedApp(this, appId, visualizationAppTarget);
	}

	[ClientCallable(IsBeta = true)]
	internal SPVisualizationAppSynchronizationResult GetMappedApps(SPVisualizationAppTarget visualizationAppTarget)
	{
		return PowerAppUtilities.GetMappedApps(this, visualizationAppTarget);
	}

	[ClientCallable(IsBeta = true)]
	internal SPFlowSynchronizationResult SyncFlowTemplates(string category = null)
	{
		SPFlowSynchronizationResult sPFlowSynchronizationResult = new SPFlowSynchronizationResult();
		using SPReliabilityMonitor sPReliabilityMonitor = new SPReliabilityMonitor("SyncFlowTemplates", TaggingUtilities.ReserveTag(19173848u), TaggingUtilities.ReserveTag(19173849u), TaggingUtilities.ReserveTag(19173850u));
		ResourceProviderSyncUtility.SyncFlowTemplatesInfo(sPFlowSynchronizationResult, this, category);
		sPReliabilityMonitor.Success();
		return sPFlowSynchronizationResult;
	}

	[ClientCallable(IsBeta = true)]
	internal SPFlowSynchronizationResult SyncFlowInstances()
	{
		SPFlowSynchronizationResult sPFlowSynchronizationResult = new SPFlowSynchronizationResult();
		using SPReliabilityMonitor sPReliabilityMonitor = new SPReliabilityMonitor("SyncFlowInstances", TaggingUtilities.ReserveTag(19173851u), TaggingUtilities.ReserveTag(19173852u), TaggingUtilities.ReserveTag(19173853u));
		ResourceProviderSyncUtility.SyncFlowInstancesInfo(sPFlowSynchronizationResult, this);
		sPReliabilityMonitor.Success();
		return sPFlowSynchronizationResult;
	}

	[ClientCallable(IsBeta = true)]
	internal SPFlowSynchronizationResult SyncFlowInstance(Guid flowID)
	{
		SPFlowSynchronizationResult sPFlowSynchronizationResult = new SPFlowSynchronizationResult();
		Guid id = new Guid("27F85AEA-E8BE-4295-AF38-056FFE0A6920");
		if (!SPKillSwitch.IsActivated(id, "11/10/2017", "Allow fetching information about a single flow instance"))
		{
			using SPReliabilityMonitor sPReliabilityMonitor = new SPReliabilityMonitor("SyncFlowInstance", TaggingUtilities.ReserveTag(25448471u), TaggingUtilities.ReserveTag(25448472u), TaggingUtilities.ReserveTag(25448473u));
			ResourceProviderSyncUtility.SyncFlowInstance(sPFlowSynchronizationResult, this, flowID);
			sPReliabilityMonitor.Success();
		}
		return sPFlowSynchronizationResult;
	}

	[ClientCallable(IsBeta = true)]
	internal SPFlowSynchronizationResult SyncFlowCallbackUrl(string flowId)
	{
		SPFlowSynchronizationResult sPFlowSynchronizationResult = new SPFlowSynchronizationResult();
		using SPReliabilityMonitor sPReliabilityMonitor = new SPReliabilityMonitor("SyncFlowCallbackUrl", TaggingUtilities.ReserveTag(20490315u), TaggingUtilities.ReserveTag(20490316u), TaggingUtilities.ReserveTag(20490317u));
		ResourceProviderSyncUtility.SyncFlowInstanceCallbackUrl(sPFlowSynchronizationResult, this, flowId);
		sPReliabilityMonitor.Success();
		return sPFlowSynchronizationResult;
	}

	private NameValueCollection parseUrlInplaceview(string url)
	{
		NameValueCollection nameValueCollection = new NameValueCollection();
		url = url.Replace('-', '&').Replace("&&", "-");
		url = HttpUtility.UrlDecode(url);
		int num = url.IndexOf('=');
		if (num == -1)
		{
			return null;
		}
		NameValueCollection nameValueCollection2 = HttpUtility.ParseQueryString(url.Substring(num + 1));
		foreach (string item in nameValueCollection2)
		{
			string text2 = nameValueCollection2[item];
			if (item.StartsWith("FilterField", StringComparison.Ordinal))
			{
				SPField field = Fields.GetField(text2);
				string displayNameSrcField = field.DisplayNameSrcField;
				if (displayNameSrcField != null)
				{
					nameValueCollection.Add(item, displayNameSrcField);
				}
				else
				{
					nameValueCollection.Add(item, text2);
				}
			}
			else
			{
				nameValueCollection.Add(item, text2);
			}
		}
		return nameValueCollection;
	}

	internal Dictionary<string, FilterOperation> GetFilterOperationsFromUrl(NameValueCollection coll)
	{
		Dictionary<string, FilterOperation> dictionary = new Dictionary<string, FilterOperation>();
		Dictionary<int, string> dictionary2 = new Dictionary<int, string>();
		Dictionary<int, string> dictionary3 = new Dictionary<int, string>();
		HashSet<int> hashSet = new HashSet<int>();
		HashSet<int> hashSet2 = new HashSet<int>();
		Regex regex = (SPKillSwitch.IsActivated(s_guidHandleLookupIdQueryParam, "4/23/2018", "Handle lookupId query param") ? new Regex("^Filter(Field|Value)s?([1-9]|10)$") : new Regex("^Filter(Field|Value|LookupId)s?([1-9]|10)$"));
		string[] allKeys = coll.AllKeys;
		foreach (string text in allKeys)
		{
			string value = coll.GetValues(text)[0];
			if (string.IsNullOrEmpty(text))
			{
				continue;
			}
			Match match = regex.Match(text);
			if (!match.Success)
			{
				continue;
			}
			int num = int.Parse(match.Groups[2].Value);
			if (match.Groups[1].Value == "Field" && !dictionary2.ContainsKey(num))
			{
				dictionary2.Add(num, value);
			}
			else if (match.Groups[1].Value == "Value" && !dictionary3.ContainsKey(num))
			{
				dictionary3.Add(num, value);
				if (text.StartsWith("FilterValues"))
				{
					hashSet.Add(num);
				}
			}
			else if (text.StartsWith("FilterLookupId") && !SPKillSwitch.IsActivated(s_guidHandleLookupIdQueryParam, "4/23/2018", "Handle lookupId query param"))
			{
				hashSet2.Add(num);
			}
		}
		for (int j = 1; j <= 10; j++)
		{
			string value2;
			bool flag = dictionary2.TryGetValue(j, out value2);
			string value3;
			bool flag2 = dictionary3.TryGetValue(j, out value3);
			if (flag && flag2)
			{
				FilterOperation filterOperation = new FilterOperation();
				filterOperation.FilterValue = value3;
				filterOperation.IsFromQueryString = true;
				filterOperation.OperationType = "Eq";
				FilterOperation filterOperation2 = filterOperation;
				if (hashSet.Contains(j))
				{
					filterOperation2.IsMultipleFilter = true;
					filterOperation2.OperationType = "In";
				}
				if (hashSet2.Contains(j) && !SPKillSwitch.IsActivated(s_guidHandleLookupIdQueryParam, "4/23/2018", "Handle lookupId query param"))
				{
					filterOperation2.IsFieldLookupId = true;
				}
				dictionary.Add(value2, filterOperation2);
				continue;
			}
			if (flag)
			{
				throw new ArgumentException("Found FilterField(s)" + j + " but not FilterValue(s)" + j);
			}
			if (flag2)
			{
				throw new ArgumentException("Found FilterValue(s)" + j + " but not FilterField(s)" + j);
			}
		}
		return dictionary;
	}

	internal bool CanManageSharingLinkForNewDocument(bool isReadWrite, bool checkFolder)
	{
		return SPShareByLinkImplementation.CanManageSharingLinkForNewDocument(this, checkFolder, isReadWrite, SPShareByLinkHelper.SharingType.Default);
	}

	[ClientCallable]
	[PoundPercentUnsafe(ID = "bcc9d538-f45d-4e8e-9903-ffaa2143af43", AlternateNotImplemented = true)]
	internal string CreateDocumentAndGetEditLink(string fileName, string folderPath, int documentTemplateType, string templateUrl)
	{
		if (!VariantConfiguration.IsExpFeatureToggleEnabled(SPContext.Current, ExpFeatureId.TouchAppDocCreation))
		{
			ULS.SendTraceTag(5646024u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Verbose, "The TouchAppDocCreation flight is not enabled.");
			throw new NotSupportedException();
		}
		if (documentTemplateType <= 0 || documentTemplateType >= 9)
		{
			throw new ArgumentException("Document template type is out of range.", "documentTemplateType");
		}
		SPFolder folder;
		if (UseSPResourcePath)
		{
			SPResourcePath sPResourcePath = RootFolderPath;
			if (!string.IsNullOrEmpty(folderPath))
			{
				sPResourcePath = SPUrlUtility.CombineUrl(sPResourcePath, SPResourcePath.FromDecodedUrl(folderPath));
			}
			folder = ParentWeb.GetFolder(sPResourcePath);
		}
		else
		{
			folder = ParentWeb.GetFolder(RootFolderUrl + "/" + folderPath);
		}
		if (!folder.Exists)
		{
			throw new ArgumentException("The folder does not exist.", "folderPath");
		}
		if (folder.ParentList.ID != ID)
		{
			throw new ArgumentException("The folder does not exist in the current list.", "folderPath");
		}
		if (documentTemplateType == 4)
		{
			SPResourcePath filePath = (SPKillSwitch.IsActivated(CreateDocumentKillSwitch, "10/31/2016", "CreateDocumentKillSwitch") ? SPResourcePath.FromNonCanonicalUrl(fileName) : SPResourcePath.FromDecodedUrl(fileName));
			return CreateContainerDocument(filePath, folder, "OneNote.Notebook").GetWOPIFrameUrl(SPWOPIFrameAction.Edit);
		}
		if (!string.IsNullOrEmpty(templateUrl))
		{
			if (!SPKillSwitch.IsActivated(WacDocCreatePerfKillSwitch, "9/30/2016", "WacDocCrationPerf"))
			{
				return CreateDocumentInternal(fileName, folder, templateUrl).GetWOPIFrameUrl(SPWOPIFrameAction.Edit);
			}
			return CreateDocument(fileName, folder, templateUrl).GetWOPIFrameUrl(SPWOPIFrameAction.Edit);
		}
		if (!SPKillSwitch.IsActivated(WacDocCreatePerfKillSwitch, "9/30/2016", "WacDocCrationPerf"))
		{
			return CreateDocumentInternal(fileName, folder, (SPDocumentTemplateType)documentTemplateType).GetWOPIFrameUrl(SPWOPIFrameAction.Edit);
		}
		return CreateDocument(fileName, folder, (SPDocumentTemplateType)documentTemplateType).GetWOPIFrameUrl(SPWOPIFrameAction.Edit);
	}

	[ClientCallable(IsBeta = true)]
	[PoundPercentUnsafe(ID = "a3139c2a-55c1-4de3-b671-78e781696f74", AlternateNotImplemented = true)]
	internal string CreateDocumentWithDefaultName(string folderPath, string extension)
	{
		if (!SPKillSwitch.IsActivated(WopiCreateNewKillSwitch, "4/14/2017", "WopiCreateDocument support."))
		{
			return CreateDocumentWithDefaultNameEx(folderPath, extension).Name;
		}
		using SPReliabilityMonitor sPReliabilityMonitor = new SPReliabilityMonitor("CreateDocumentWithDefaultName", TaggingUtilities.ReserveTag(16835525u), TaggingUtilities.ReserveTag(16835526u), TaggingUtilities.ReserveTag(16835527u));
		try
		{
			if (string.IsNullOrWhiteSpace(extension) || extension.Contains('.'))
			{
				sPReliabilityMonitor.ExpectedFailure(TaggingUtilities.ReserveTag(22913416u), "CreateDocumentWithDefaultName extension is null.");
				throw new ArgumentException(SPResource.GetString("InvalidExtension"), "extension");
			}
			SPFolder folder;
			if (UseSPResourcePath)
			{
				SPResourcePath sPResourcePath = RootFolderPath;
				if (!string.IsNullOrEmpty(folderPath))
				{
					sPResourcePath = SPUrlUtility.CombineUrl(sPResourcePath, SPResourcePath.FromDecodedUrl(folderPath));
				}
				folder = ParentWeb.GetFolder(sPResourcePath);
			}
			else
			{
				folder = ParentWeb.GetFolder(SPUrlUtility.CombineUrl(RootFolderUrl, folderPath));
			}
			if (!folder.Exists)
			{
				sPReliabilityMonitor.ExpectedFailure(TaggingUtilities.ReserveTag(22913417u), "CreateDocumentWithDefaultName target folder does not exist.");
				throw new ArgumentException(SPResource.GetString("FolderDoesNotExist"), "folderPath");
			}
			if (folder.ParentList.ID != ID)
			{
				sPReliabilityMonitor.ExpectedFailure(TaggingUtilities.ReserveTag(22913418u), "CreateDocumentWithDefaultName target folder parentID mismatch.");
				throw new ArgumentException(SPResource.GetString("FolderDoesNotExistInCurrentList"), "folderPath");
			}
			byte[] bytes = Encoding.ASCII.GetBytes("");
			using MemoryStream templateStream = new MemoryStream(bytes);
			string name = CreateDocument(string.Empty, folder, extension, templateStream).Name;
			sPReliabilityMonitor.Success();
			return name;
		}
		catch (Exception ex)
		{
			sPReliabilityMonitor.UnexpectedFailure(ex);
			throw;
		}
	}

	internal SPListItem CreateDocumentWithDefaultNameEx(string folderPath, string extension, bool isAbsoluteUrl = false)
	{
		using SPReliabilityMonitor sPReliabilityMonitor = new SPReliabilityMonitor("CreateDocumentWithDefaultName", TaggingUtilities.ReserveTag(22913419u), TaggingUtilities.ReserveTag(22913420u), TaggingUtilities.ReserveTag(22913421u));
		try
		{
			if (string.IsNullOrWhiteSpace(extension) || extension.Contains('.'))
			{
				sPReliabilityMonitor.ExpectedFailure(TaggingUtilities.ReserveTag(22913422u), "CreateDocumentWithDefaultNameEx extension is null.");
				throw new ArgumentException(SPResource.GetString("InvalidExtension"), "extension");
			}
			Guid id = new Guid("7C305D5A-C5B8-498D-B361-8A2529163554");
			SPFolder folder;
			if (!SPKillSwitch.IsActivated(id, "02/12/2018", "support createNew in DocLib SubFolder."))
			{
				if (isAbsoluteUrl)
				{
					folder = ParentWeb.GetFolder(SPResourcePath.FromDecodedUrl(folderPath));
				}
				else if (UseSPResourcePath)
				{
					SPResourcePath sPResourcePath = RootFolderPath;
					if (!string.IsNullOrEmpty(folderPath))
					{
						sPResourcePath = SPUrlUtility.CombineUrl(sPResourcePath, SPResourcePath.FromDecodedUrl(folderPath));
					}
					folder = ParentWeb.GetFolder(sPResourcePath);
				}
				else
				{
					folder = ParentWeb.GetFolder(SPUrlUtility.CombineUrl(RootFolderUrl, folderPath));
				}
			}
			else if (UseSPResourcePath)
			{
				SPResourcePath sPResourcePath2 = RootFolderPath;
				if (!string.IsNullOrEmpty(folderPath))
				{
					sPResourcePath2 = SPUrlUtility.CombineUrl(sPResourcePath2, SPResourcePath.FromDecodedUrl(folderPath));
				}
				folder = ParentWeb.GetFolder(sPResourcePath2);
			}
			else
			{
				folder = ParentWeb.GetFolder(SPUrlUtility.CombineUrl(RootFolderUrl, folderPath));
			}
			if (!folder.Exists)
			{
				sPReliabilityMonitor.ExpectedFailure(TaggingUtilities.ReserveTag(22913423u), "CreateDocumentWithDefaultName target folder does not exist.");
				throw new ArgumentException(SPResource.GetString("FolderDoesNotExist"), "folderPath");
			}
			if (folder.ParentList.ID != ID)
			{
				sPReliabilityMonitor.ExpectedFailure(TaggingUtilities.ReserveTag(22913424u), "CreateDocumentWithDefaultName target folder parentID mismatch.");
				throw new ArgumentException(SPResource.GetString("FolderDoesNotExistInCurrentList"), "folderPath");
			}
			byte[] bytes = Encoding.ASCII.GetBytes("");
			using MemoryStream templateStream = new MemoryStream(bytes);
			SPListItem result = CreateDocument(string.Empty, folder, extension, templateStream);
			sPReliabilityMonitor.Success();
			return result;
		}
		catch (Exception ex)
		{
			sPReliabilityMonitor.UnexpectedFailure(ex);
			throw;
		}
	}

	internal SPListItem CreateContainerDocument(SPResourcePath filePath, SPFolder targetFolder, string progId)
	{
		using SPReliabilityMonitor sPReliabilityMonitor = new SPReliabilityMonitor("CreateContainerDocument", TaggingUtilities.ReserveTag(7120342u), TaggingUtilities.ReserveTag(7120343u), TaggingUtilities.ReserveTag(7120344u));
		if (SPResourcePath.IsNullOrEmpty(filePath))
		{
			sPReliabilityMonitor.UnexpectedFailure(TaggingUtilities.ReserveTag(7120345u), "fileName is not set.");
			throw new ArgumentException("fileName is not set", "fileName");
		}
		try
		{
			if (targetFolder.SubFolders[filePath].Exists)
			{
				sPReliabilityMonitor.UnexpectedFailure(TaggingUtilities.ReserveTag(7120346u), SPResource.GetString("FileNameExists"));
				throw new SPException(SPResource.GetString("FileNameExists"));
			}
		}
		catch (ArgumentException)
		{
		}
		try
		{
			SPFolder sPFolder = null;
			SPListItem sPListItem = null;
			SPList documentLibrary = targetFolder.DocumentLibrary;
			if (documentLibrary != null)
			{
				sPListItem = documentLibrary.AddItem(targetFolder.Path, SPFileSystemObjectType.Folder, filePath);
			}
			if (sPListItem == null)
			{
				sPFolder = targetFolder.SubFolders.Add(filePath, null);
				targetFolder.Update();
				sPListItem = sPFolder.Item;
			}
			sPListItem.ProgId = progId;
			sPListItem.Update();
			sPReliabilityMonitor.Success();
			return sPListItem;
		}
		catch (Exception ex2)
		{
			sPReliabilityMonitor.UnexpectedFailure(ex2);
			throw;
		}
	}

	[ClientCallable]
	[PoundPercentUnsafe(AlternateNotImplemented = true, ID = "3b35949b-f117-483b-8322-da8f244e1489")]
	internal SPListItem CreateDocument(string fileName, SPFolder targetFolder, SPDocumentTemplateType templateType)
	{
		return CreateDocumentInternal(fileName, targetFolder, templateType)?.Item;
	}

	[PoundPercentUnsafe(AlternateNotImplemented = true, ID = "f7b7593a-65e7-4530-81ca-057461d4c0ff")]
	internal SPFile CreateDocumentInternal(string fileName, SPFolder targetFolder, SPDocumentTemplateType templateType)
	{
		using SPReliabilityMonitor sPReliabilityMonitor = new SPReliabilityMonitor("CreateDocumentFromTemplateType", TaggingUtilities.ReserveTag(5252418u), TaggingUtilities.ReserveTag(5252420u), TaggingUtilities.ReserveTag(6104333u));
		try
		{
			if (templateType <= SPDocumentTemplateType.Invalid || templateType >= SPDocumentTemplateType.Max)
			{
				sPReliabilityMonitor.UnexpectedFailure(TaggingUtilities.ReserveTag(5252419u), "invalid templateType.");
				throw new SPException(SPResource.GetString("InvalidDoclibTemplateType", templateType));
			}
			SPFile sPFile = CreateDocumentCore(fileName, targetFolder, string.Empty, null, null, templateType);
			if (sPFile != null)
			{
				sPReliabilityMonitor.Success();
			}
			else
			{
				sPReliabilityMonitor.UnexpectedFailure(TaggingUtilities.ReserveTag(5252421u), "CreateDocument newItem is null.");
			}
			return sPFile;
		}
		catch (Exception ex)
		{
			if (ex is SPException)
			{
				SPException ex2 = ex as SPException;
				switch (ex2.ErrorCode)
				{
				case -2147023080:
				case -2130575282:
				case -2130245277:
				case -2130239147:
					sPReliabilityMonitor.ExpectedFailure(TaggingUtilities.ReserveTag(6354594u), ex);
					break;
				case -2130575257:
					sPReliabilityMonitor.ExpectedFailure(TaggingUtilities.ReserveTag(6104334u), ex);
					break;
				case -2147024738:
				case -2130245361:
					sPReliabilityMonitor.ExpectedFailure(TaggingUtilities.ReserveTag(6165398u), ex);
					break;
				case -2147018894:
				case -2130245250:
					sPReliabilityMonitor.ExpectedFailure(TaggingUtilities.ReserveTag(6165399u), ex);
					break;
				}
			}
			sPReliabilityMonitor.UnexpectedFailure(ex);
			throw;
		}
	}

	[ClientCallableMethod(Name = "CreateDocumentFromTemplateStream")]
	[PoundPercentUnsafe(AlternateNotImplemented = true, ID = "269942b9-b4dd-4f20-908a-ab0332596cd6")]
	internal SPListItem CreateDocument(string fileName, SPFolder targetFolder, string extension, Stream templateStream)
	{
		using SPReliabilityMonitor sPReliabilityMonitor = new SPReliabilityMonitor("CreateDocumentFromTemplateStream", TaggingUtilities.ReserveTag(6898949u), TaggingUtilities.ReserveTag(6898950u), TaggingUtilities.ReserveTag(6898951u));
		if (templateStream == null)
		{
			sPReliabilityMonitor.UnexpectedFailure(TaggingUtilities.ReserveTag(6898952u), "CreateDocumentFromTemplateBytes templateStream is null.");
			throw new ArgumentNullException("templateStream");
		}
		return CreateDocumentInternal(fileName, targetFolder, extension, null, templateStream, sPReliabilityMonitor);
	}

	[ClientCallableMethod(Name = "CreateDocumentFromTemplateBytes")]
	[PoundPercentUnsafe(AlternateNotImplemented = true, ID = "a55dbd9d-66e7-4ad1-94a3-f8457f6d1baf")]
	internal SPListItem CreateDocument(string fileName, SPFolder targetFolder, byte[] templateBytes, string extension)
	{
		using SPReliabilityMonitor sPReliabilityMonitor = new SPReliabilityMonitor("CreateDocumentFromTemplateBytes", TaggingUtilities.ReserveTag(5252422u), TaggingUtilities.ReserveTag(6104335u), TaggingUtilities.ReserveTag(6104336u));
		if (templateBytes == null || templateBytes.Length == 0)
		{
			sPReliabilityMonitor.UnexpectedFailure(TaggingUtilities.ReserveTag(5252423u), "CreateDocumentFromTemplateBytes templateBytes is empty or null.");
			throw new ArgumentNullException("templateBytes");
		}
		return CreateDocumentInternal(fileName, targetFolder, extension, templateBytes, null, sPReliabilityMonitor);
	}

	[PoundPercentUnsafe(AlternateNotImplemented = true, ID = "f7b7593a-65e7-4530-81ca-057461d4c0ff")]
	internal SPListItem CreateDocumentInternal(string fileName, SPFolder targetFolder, string extension, byte[] templateBytes, Stream templateStream, SPReliabilityMonitor monitor)
	{
		return CreateDocumentInternalWorker(fileName, targetFolder, extension, templateBytes, templateStream, monitor)?.Item;
	}

	[PoundPercentUnsafe(ID = "d270f1b0-d355-4b90-9b06-707a6063e59e")]
	internal SPFile CreateDocumentInternalWorker(string fileName, SPFolder targetFolder, string extension, byte[] templateBytes, Stream templateStream, SPReliabilityMonitor monitor)
	{
		try
		{
			SPFile sPFile = null;
			sPFile = ((sPFile == null) ? CreateDocumentCore(fileName, targetFolder, extension, null, templateStream, SPDocumentTemplateType.Invalid) : CreateDocumentCore(fileName, targetFolder, extension, templateBytes, null, SPDocumentTemplateType.Invalid));
			if (sPFile != null)
			{
				monitor.Success();
			}
			else
			{
				monitor.UnexpectedFailure(TaggingUtilities.ReserveTag(5252425u), "CreateDocumentFromTemplateBytes newItem is null.");
			}
			return sPFile;
		}
		catch (Exception ex)
		{
			monitor.UnexpectedFailure(ex);
			throw;
		}
	}

	private bool SupportsZeroByteTemplateFile(SPDocumentTemplateType templateType)
	{
		if (templateType != SPDocumentTemplateType.Word && templateType != SPDocumentTemplateType.Excel)
		{
			return templateType == SPDocumentTemplateType.PowerPoint;
		}
		return true;
	}

	[PoundPercentUnsafe(AlternateNotImplemented = true, ID = "fd45d33b-7053-4d33-9bf2-f9083846e5b3")]
	private SPFile CreateDocumentCore(string fileName, SPFolder targetFolder, string extension, byte[] templateBytes, Stream templateStream, SPDocumentTemplateType templateType)
	{
		uint startTag = TaggingUtilities.ReserveTag(5252426u);
		uint successTag = TaggingUtilities.ReserveTag(5252431u);
		uint unexpectedFailureTag = TaggingUtilities.ReserveTag(6165400u);
		using (new SPMonitoredScope("CreateDocumentCore", TraceSeverity.High))
		{
			using SPReliabilityMonitor sPReliabilityMonitor = new SPReliabilityMonitor("CreateDocumentCore", startTag, successTag, unexpectedFailureTag);
			try
			{
				if (targetFolder == null)
				{
					sPReliabilityMonitor.UnexpectedFailure(TaggingUtilities.ReserveTag(5252427u), "targetFolder Null");
					throw new ArgumentNullException("targetFolder");
				}
				if (targetFolder.ParentList.ID != ID)
				{
					sPReliabilityMonitor.UnexpectedFailure(TaggingUtilities.ReserveTag(5252428u), "targetFolder does not belong to the current list");
					throw new ArgumentException("targetFolder does not belong to the current list", "targetFolder");
				}
				if (templateType == SPDocumentTemplateType.Invalid && string.IsNullOrEmpty(fileName) && string.IsNullOrEmpty(extension))
				{
					sPReliabilityMonitor.UnexpectedFailure(TaggingUtilities.ReserveTag(5252429u), "fileName and file extension both undefined while templateType is not used");
					throw new ArgumentNullException("fileName");
				}
				ULS.SendTraceTag(3991680u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "CreateDocument Start: creating new document " + (string.IsNullOrEmpty(fileName) ? "<default file>" : fileName) + ", folder: " + targetFolder.Name + ((templateType != SPDocumentTemplateType.Invalid) ? (", templateType:" + templateType) : (", templateBytes length: " + ((templateBytes != null) ? templateBytes.Length : templateStream.Length))));
				if (templateType != SPDocumentTemplateType.Invalid)
				{
					string text = string.Empty;
					if (TemplateTypeInfo.ContainsKey(templateType))
					{
						text = ((DocumentTemplateInformation)TemplateTypeInfo[templateType]).filePath;
					}
					string versionedGenericSetupPath = Microsoft.SharePoint.Utilities.SPUtility.GetVersionedGenericSetupPath("template\\" + ParentWeb.Language.ToString(CultureInfo.InvariantCulture) + "\\sts\\doctemp\\", ParentWeb.Site.CompatibilityLevel);
					if (!string.IsNullOrEmpty(text))
					{
						text = versionedGenericSetupPath + text;
					}
					if (string.IsNullOrEmpty(fileName))
					{
						fileName = GetNewFileNameForTemplate(targetFolder, Path.GetExtension(text));
					}
					Guid id = new Guid("BE7AE367-8300-44DC-AAFF-DF41B15DAF49");
					if (!SPKillSwitch.IsActivated(id, "1/24/2016", "UseZeroByteTemplate") && SupportsZeroByteTemplateFile(templateType))
					{
						templateBytes = new byte[0];
					}
					else if (s_templateFileDcit.ContainsKey(text))
					{
						templateBytes = s_templateFileDcit[text];
					}
					else
					{
						using (SecurityContext.RevertToSelf())
						{
							using (FileStream fileStream = File.OpenRead(text))
							{
								templateBytes = new byte[fileStream.Length];
								fileStream.Read(templateBytes, 0, (int)fileStream.Length);
								fileStream.Close();
							}
							s_templateFileDcit[text] = templateBytes;
						}
					}
				}
				else if (string.IsNullOrEmpty(fileName))
				{
					fileName = GetNewFileNameForTemplate(targetFolder, extension);
				}
				SPFile sPFile = null;
				try
				{
					sPFile = CommitFileToFolder(fileName, templateBytes, templateStream, targetFolder);
				}
				catch (Exception ex)
				{
					sPReliabilityMonitor.UnexpectedFailure(TaggingUtilities.ReserveTag(5252430u), ex);
					throw;
				}
				if (sPFile != null)
				{
					sPReliabilityMonitor.Success();
					ULS.SendTraceTag(3991681u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "CreateDocument Success: created new document " + sPFile.Name);
				}
				else if (templateBytes == null && templateStream == null)
				{
					sPReliabilityMonitor.UnexpectedFailure(TaggingUtilities.ReserveTag(6165401u), "CreateDocumentCore failed with null item created, template bytes/stream empty");
				}
				else
				{
					sPReliabilityMonitor.UnexpectedFailure(TaggingUtilities.ReserveTag(5252432u), "CreateDocumentCore failed with null item created");
				}
				return sPFile;
			}
			catch (Exception ex2)
			{
				if (ex2 is SPException)
				{
					SPException ex3 = ex2 as SPException;
					switch (ex3.ErrorCode)
					{
					case -2147023080:
					case -2130575282:
					case -2130245277:
					case -2130239147:
						sPReliabilityMonitor.ExpectedFailure(TaggingUtilities.ReserveTag(6354595u), ex2);
						break;
					case -2130575257:
						sPReliabilityMonitor.ExpectedFailure(TaggingUtilities.ReserveTag(6165402u), ex2);
						break;
					case -2147024738:
					case -2130245361:
						sPReliabilityMonitor.ExpectedFailure(TaggingUtilities.ReserveTag(6165403u), ex2);
						break;
					case -2147018894:
					case -2130245250:
						sPReliabilityMonitor.ExpectedFailure(TaggingUtilities.ReserveTag(6165404u), ex2);
						break;
					}
				}
				sPReliabilityMonitor.UnexpectedFailure(ex2);
				throw;
			}
		}
	}

	[ClientCallableMethod(Name = "CreateDocumentFromTemplate")]
	[PoundPercentUnsafe(Message = "Use CreateDocument(SPResoucePath, SPFolder, SPResourcePath) instead", ID = "9a2eb328-afe8-49b4-b8e4-dbbaf6c29cdf")]
	internal SPListItem CreateDocument(string fileName, SPFolder targetFolder, string templateUrl)
	{
		return CreateDocumentInternal(SPResourcePath.FromLegacyUrl(fileName), targetFolder, SPResourcePath.FromLegacyUrl(templateUrl))?.Item;
	}

	[ClientCallableMethod(Name = "CreateDocumentFromTemplateUsingPath")]
	internal SPListItem CreateDocument(SPResourcePath filePath, SPFolder targetFolder, SPResourcePath templatePath)
	{
		if (SPResourcePath.IsNullOrEmpty(filePath))
		{
			filePath = SPResourcePath.EmptyPath;
		}
		if (SPResourcePath.IsNullOrEmpty(templatePath))
		{
			templatePath = SPResourcePath.EmptyPath;
		}
		return CreateDocumentInternal(filePath, targetFolder, templatePath)?.Item;
	}

	[PoundPercentUnsafe(Message = "Use CreateDocumentInternal(SPResourcePath, SPFolder, SPResourcePath) instead", ID = "f1e3e168-632b-4347-a67e-b236c3b579d9")]
	private SPFile CreateDocumentInternal(string fileName, SPFolder targetFolder, string templateUrl)
	{
		return CreateDocumentInternal(SPResourcePath.FromLegacyUrl(fileName), targetFolder, SPResourcePath.FromLegacyUrl(templateUrl));
	}

	private SPFile CreateDocumentInternal(SPResourcePath filePath, SPFolder targetFolder, SPResourcePath templatePath)
	{
		using SPReliabilityMonitor sPReliabilityMonitor = new SPReliabilityMonitor("CreateDocumentFromTemplatePath", TaggingUtilities.ReserveTag(22062242u), TaggingUtilities.ReserveTag(22062243u), TaggingUtilities.ReserveTag(22062272u));
		try
		{
			if (targetFolder == null)
			{
				sPReliabilityMonitor.UnexpectedFailure(TaggingUtilities.ReserveTag(22062273u), "CreateDocument targetFolder is null");
				throw new ArgumentNullException("targetFolder");
			}
			if (targetFolder.ParentList.ID != ID)
			{
				sPReliabilityMonitor.UnexpectedFailure(TaggingUtilities.ReserveTag(22062274u), "CreateDocument targetFolder parentID is not current listID");
				throw new ArgumentException("targetFolder does not belong to the current list", "targetFolder");
			}
			if (SPResourcePath.IsNullOrEmpty(templatePath))
			{
				sPReliabilityMonitor.UnexpectedFailure(TaggingUtilities.ReserveTag(22062275u), "CreateDocument templatePath is null");
				throw new ArgumentNullException("templatePath");
			}
			ULS.SendTraceTag(22062276u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "CreateDocument Start: creating new document " + (SPResourcePath.IsNullOrEmpty(filePath) ? "<default file>" : filePath.ToString()) + ", folder: " + targetFolder.Name + ", templatePath: " + templatePath.ToString());
			if (SPResourcePath.IsNullOrEmpty(filePath))
			{
				filePath = SPResourcePath.FromDecodedUrl(GetNewFileNameForTemplate(targetFolder, Path.GetExtension(templatePath.DecodedUrl)));
			}
			SPFile sPFile;
			using (Stream stream = ParentWeb.GetFileFromWeb(ParentWeb.GetServerRelativePathFromPath(templatePath)).OpenBinaryStream())
			{
				sPFile = CommitFileToFolder(filePath.DecodedUrl, null, stream, targetFolder);
			}
			if (sPFile != null)
			{
				sPReliabilityMonitor.Success();
				ULS.SendTraceTag(22062277u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "CreateDocument Success: created new document " + sPFile.Name);
			}
			else
			{
				sPReliabilityMonitor.UnexpectedFailure(TaggingUtilities.ReserveTag(22062278u), "CreateDocumentFromTemplate newItem is not created.");
			}
			return sPFile;
		}
		catch (Exception ex)
		{
			sPReliabilityMonitor.UnexpectedFailure(TaggingUtilities.ReserveTag(22062279u), ex);
			throw;
		}
	}

	[PoundPercentUnsafe(ID = "0b666e56-60ef-4ee5-9b48-60955ab507dc", AlternateNotImplemented = true)]
	private SPFile CommitFileToFolder(string fileName, byte[] fileContents, Stream stream, SPFolder targetFolder)
	{
		SPFileCollectionAddParameters sPFileCollectionAddParameters = new SPFileCollectionAddParameters();
		sPFileCollectionAddParameters.AutoCheckoutOnInvalidData = true;
		sPFileCollectionAddParameters.CheckRequiredFields = true;
		sPFileCollectionAddParameters.Overwrite = false;
		if (fileContents != null)
		{
			return targetFolder.Files.Add(SPResourcePath.FromDecodedUrl(fileName), fileContents, sPFileCollectionAddParameters);
		}
		if (stream != null)
		{
			return targetFolder.Files.Add(SPResourcePath.FromDecodedUrl(fileName), stream, sPFileCollectionAddParameters);
		}
		return null;
	}

	[PoundPercentUnsafe(ID = "0cd6cdf4-d818-4fd4-8f05-73b927721b16", AlternateNotImplemented = true)]
	private static string GetNewFileNameForTemplate(SPFolder folder, string templateExtension)
	{
		if (folder == null)
		{
			throw new ArgumentNullException("folder");
		}
		string name = string.Empty;
		string empty = string.Empty;
		bool flag = false;
		templateExtension = ((templateExtension.IndexOf('.') == -1) ? ('.' + templateExtension) : templateExtension);
		switch (templateExtension)
		{
		case ".dotx":
		case ".docx":
			name = "WOPIDefaultName_Word";
			break;
		case ".xlsx":
			name = "WOPIDefaultName_Excel";
			break;
		case ".pptx":
			name = "WOPIDefaultName_PowerPoint";
			break;
		case ".vsdx":
			if (!SPKillSwitch.IsActivated(KillSwitchVisioEditFakeLicense, "06/18/2017", "KillSwitchVisioEditFakeLicense"))
			{
				name = "WOPIDefaultName_Visio";
			}
			else if (VariantConfiguration.IsExpFeatureToggleEnabled(SPContext.Current, ExpFeatureId.VisioDrawingCreation))
			{
				name = "WOPIDefaultName_Visio";
			}
			else
			{
				flag = true;
			}
			break;
		default:
			flag = true;
			break;
		}
		if (!flag)
		{
			name = SPResource.GetString(CultureInfo.CurrentUICulture, name);
			ActionEntry actionEntryForTemplate = GetActionEntryForTemplate(templateExtension, null);
			empty = GetNewFileExtension(actionEntryForTemplate, templateExtension);
		}
		else
		{
			templateExtension = templateExtension.Trim('.');
			name = SPResource.GetString(CultureInfo.CurrentUICulture, "DefaultName_File", templateExtension.ToUpper(CultureInfo.CurrentUICulture));
			empty = "." + templateExtension.ToLower(CultureInfo.CurrentUICulture);
		}
		return folder.GetUniqueFilename(name + empty, string.Empty, string.Empty);
	}

	internal static ActionEntry GetActionEntryForTemplate(string extension, string progId)
	{
		List<ActionEntry> discoveryActionEntries = SPWOPIHost.DiscoveryActionEntries;
		WopiZone wOPIZone = SPWOPIHost.GetWOPIZone();
		return WopiOM.GetActionEntryForDocType(discoveryActionEntries, wOPIZone, WopiAction.EditNew, extension, progId);
	}

	internal static string GetNewFileExtension(ActionEntry entry, string templateExtension)
	{
		string text = string.Empty;
		if (entry == null)
		{
			ULS.SendTraceTag(5252439u, ULSCat.msoulscat_WSS_WOPI, ULSTraceLevel.Unexpected, "GetNewFileExtension: the wac discovery ActionEntry is null for WopiHost Zone: {0} extension: {1}", SPWOPIHost.GetWOPIZone(), templateExtension);
		}
		else
		{
			text = (string.IsNullOrEmpty(entry.NewExtension) ? templateExtension : entry.NewExtension);
		}
		if (string.IsNullOrEmpty(text))
		{
			return null;
		}
		if (text[0] != '.')
		{
			return string.Format(CultureInfo.InvariantCulture, ".{0}", new object[1] { text });
		}
		return text;
	}

	internal string EnsureWnsNotification(Uri channel, string notificationId, uint expirationHours, string webPushAppServerPublicKey, out DateTime creationTime, out DateTime expirationTime)
	{
		if (string.IsNullOrWhiteSpace(notificationId))
		{
			notificationId = Guid.NewGuid().ToString("D");
		}
		SPWnsNotifcationMgr.EnsureNotificationChannel(this, channel, notificationId, expirationHours, webPushAppServerPublicKey, out creationTime, out expirationTime);
		m_cWns = -1;
		return notificationId;
	}

	public bool ClearWnsNotification(string notificationId)
	{
		m_cWns = -1;
		return SPWnsNotifcationMgr.ClearNotificationChannel(this, notificationId, deleteAll: false);
	}

	internal bool ClearWnsNotification(string notificationId, bool deleteAll)
	{
		m_cWns = -1;
		return SPWnsNotifcationMgr.ClearNotificationChannel(this, notificationId, deleteAll);
	}

	internal bool GetWnsNotification(string notificationId, out Uri channelUri, out DateTime creationTime, out DateTime expirationTime)
	{
		return SPWnsNotifcationMgr.GetNotificationChannel(this, notificationId, out channelUri, out creationTime, out expirationTime);
	}

	internal void NotifyWnsSubscribers(WnsReasonCode reasonCode)
	{
		//IL_0011: Unknown result type (might be due to invalid IL or missing references)
		ParentWeb.Request.NotifyWnsSubscribers(ID, reasonCode);
	}

	internal void RequestResetResync(Guid deviceId)
	{
		if (deviceId == Guid.Empty)
		{
			throw new ArgumentException("deviceId cannot be the empty Guid.");
		}
		ULS.SendTraceTag(23086225u, ULSCat.msoulscat_WSS_SkySync, ULSTraceLevel.High, "SPList.RequestResetResync called on device: {0}", deviceId.ToString());
		ParentWeb.Site.LogChange(SPChangeCollection.SPChangeTypeSQL.SystemModify, SPChangeCollection.SPChangeObjectType.Folder, ParentWeb, this, null, deviceId, RootFolderUniqueId, RootFolder.ServerRelativeUrl.TrimStart('/'));
		NotifyWnsSubscribers((WnsReasonCode)31);
	}

	internal void LogByTemplate(ListUsageKind usageKind)
	{
		string text = null;
		string text2 = null;
		switch (BaseType)
		{
		case SPBaseType.GenericList:
			switch (BaseTemplate)
			{
			case SPListTemplateType.Categories:
			{
				string text6 = "Blog";
				switch (usageKind)
				{
				case ListUsageKind.ItemGet:
					text = text6 + "Passive";
					break;
				case ListUsageKind.ItemNew:
					text = text6 + "Active";
					break;
				case ListUsageKind.ItemRemove:
					text = text6 + "Active";
					break;
				case ListUsageKind.ItemSet:
					text = text6 + "Active";
					break;
				case ListUsageKind.ItemsGet:
					text = text6 + "Passive";
					break;
				case ListUsageKind.ItemsMove:
					text = text6 + "Passive";
					break;
				}
				break;
			}
			case SPListTemplateType.Comments:
			{
				string text5 = "Blog";
				switch (usageKind)
				{
				case ListUsageKind.ItemGet:
					text = text5 + "Passive";
					break;
				case ListUsageKind.ItemNew:
					text = text5 + "Active";
					break;
				case ListUsageKind.ItemRemove:
					text = text5 + "Active";
					break;
				case ListUsageKind.ItemSet:
					text = text5 + "Active";
					break;
				case ListUsageKind.ItemsGet:
					text = text5 + "Passive";
					break;
				case ListUsageKind.ItemsMove:
					text = text5 + "Passive";
					break;
				}
				break;
			}
			case SPListTemplateType.Posts:
			{
				string text4 = "Blog";
				switch (usageKind)
				{
				case ListUsageKind.ItemGet:
					text = text4 + "Passive";
					break;
				case ListUsageKind.ItemNew:
					text = text4 + "Active";
					break;
				case ListUsageKind.ItemRemove:
					text = text4 + "Active";
					break;
				case ListUsageKind.ItemSet:
					text = text4 + "Active";
					break;
				case ListUsageKind.ItemsGet:
					text = text4 + "Passive";
					break;
				case ListUsageKind.ItemsMove:
					text = text4 + "Passive";
					break;
				}
				break;
			}
			}
			break;
		case SPBaseType.DocumentLibrary:
		{
			SPListTemplateType baseTemplate = BaseTemplate;
			if (baseTemplate == SPListTemplateType.WebPageLibrary)
			{
				string text3 = "Wiki";
				switch (usageKind)
				{
				case ListUsageKind.ItemGet:
					text = text3 + "Passive";
					break;
				case ListUsageKind.ItemNew:
					text = text3 + "Active";
					break;
				case ListUsageKind.ItemRemove:
					text = text3 + "Active";
					break;
				case ListUsageKind.ItemSet:
					text = text3 + "Active";
					break;
				case ListUsageKind.ItemsGet:
					text = text3 + "Passive";
					break;
				case ListUsageKind.ItemsMove:
					text = text3 + "Passive";
					break;
				}
			}
			break;
		}
		}
		string text7 = "Content Management.Content." + ListTempateTypeFeatureName(BaseTemplate);
		switch (usageKind)
		{
		case ListUsageKind.ItemGet:
			text2 = text7 + ".Item.Get";
			break;
		case ListUsageKind.ItemNew:
			text2 = text7 + ".Item.New";
			break;
		case ListUsageKind.ItemRemove:
			text2 = text7 + ".Item.Remove";
			break;
		case ListUsageKind.ItemSet:
			text2 = text7 + ".Item.Set";
			break;
		case ListUsageKind.ItemsGet:
			text2 = text7 + ".Items.Get";
			break;
		case ListUsageKind.ItemsMove:
			text2 = text7 + ".Items.Move";
			break;
		}
		if (text != null)
		{
			SPUserEngagement.WriteLog(text);
		}
		if (text2 != null)
		{
			SPFeatureUseProvider.LogFeatureUse(text2);
		}
	}

	internal static string ListTempateTypeFeatureName(SPListTemplateType listTemplateType)
	{
		string text = null;
		return listTemplateType switch
		{
			SPListTemplateType.InvalidType => "InvalidList", 
			SPListTemplateType.NoListTemplate => "NoTemplateList", 
			SPListTemplateType.GenericList => "CustomList", 
			SPListTemplateType.DocumentLibrary => "Document.Library", 
			SPListTemplateType.Survey => "Survey.Responses", 
			SPListTemplateType.Links => "Link", 
			SPListTemplateType.Announcements => "Announcement", 
			SPListTemplateType.Contacts => "Contact", 
			SPListTemplateType.Events => "Calendar", 
			SPListTemplateType.Tasks => "Task", 
			SPListTemplateType.DiscussionBoard => "DiscussionBoard", 
			SPListTemplateType.PictureLibrary => "Picture.Library", 
			SPListTemplateType.DataSources => "Site.DataSources", 
			SPListTemplateType.WebTemplateCatalog => "WebTemplate.Catalog", 
			SPListTemplateType.UserInformation => "User", 
			SPListTemplateType.WebPartCatalog => "WebPart.Catalog", 
			SPListTemplateType.ListTemplateCatalog => "ListTemplate.Catalog", 
			SPListTemplateType.XMLForm => "XMLForm", 
			SPListTemplateType.MasterPageCatalog => "MasterPage.Catalog", 
			SPListTemplateType.NoCodeWorkflows => "Workflow.Declarative.Library", 
			SPListTemplateType.WorkflowProcess => "Workflow.CustomAction.Library", 
			SPListTemplateType.WebPageLibrary => "Wiki", 
			SPListTemplateType.CustomGrid => "CustomGrid.List", 
			SPListTemplateType.SolutionCatalog => "Site.SolutionCatalog", 
			SPListTemplateType.NoCodePublic => "Workflow.Declarative.Site.Library", 
			SPListTemplateType.ThemeCatalog => "Site.Theme.Catalog", 
			SPListTemplateType.DesignCatalog => "Design.Catalog", 
			SPListTemplateType.AppDataCatalog => "AppData.Catalog", 
			SPListTemplateType.DataConnectionLibrary => "DataConnection.Library", 
			SPListTemplateType.WorkflowHistory => "Workflow.History", 
			SPListTemplateType.GanttTasks => "Project.Tasks", 
			SPListTemplateType.HelpLibrary => "Help.Library", 
			SPListTemplateType.AccessRequest => "AccessRequest.List", 
			SPListTemplateType.TasksWithTimelineAndHierarchy => "TasksWithTimelineAndHierarchy.List", 
			SPListTemplateType.MaintenanceLogs => "MaintenanceLog.List", 
			SPListTemplateType.Meetings => "MeetingWorkspace.Series.List", 
			SPListTemplateType.Agenda => "MeetingWorkspace.Agenda.List", 
			SPListTemplateType.MeetingUser => "MeetingWorkspace.Attendee.List", 
			SPListTemplateType.Decision => "MeetingWorkspace.Decision.List", 
			SPListTemplateType.MeetingObjective => "MeetingWorkspace.Objective.List", 
			SPListTemplateType.TextBox => "MeetingWorkspace.TextBox.List", 
			SPListTemplateType.ThingsToBring => "MeetingWorkspace.ThingsToBring.List", 
			SPListTemplateType.HomePageLibrary => "MeetingWorkspace.Page.Library", 
			SPListTemplateType.Posts => "Blog.Post", 
			SPListTemplateType.Comments => "Blog.Comment", 
			SPListTemplateType.Categories => "Blog.Category", 
			SPListTemplateType.Facility => "GroupWorkSite.Facility", 
			SPListTemplateType.Whereabouts => "GroupWorkSite.Whereabouts", 
			SPListTemplateType.CallTrack => "GroupWorkSite.CallTrack", 
			SPListTemplateType.Circulation => "GroupWorkSite.Circulation", 
			SPListTemplateType.Timecard => "GroupWorkSite.Timecard", 
			SPListTemplateType.Holidays => "Holiday", 
			SPListTemplateType.IMEDic => "GroupWorkSite.IME.Dictionary", 
			SPListTemplateType.ExternalList => "External.List", 
			SPListTemplateType.MySiteDocumentLibrary => "PersonalSite.DocumentLibrary", 
			SPListTemplateType.IssueTracking => "IssueTracking", 
			SPListTemplateType.AdminTasks => "Administration.Task", 
			SPListTemplateType.HealthRules => "HealthAnalyzer.Rule", 
			SPListTemplateType.HealthReports => "HealthAnalyzer.Report", 
			SPListTemplateType.DeveloperSiteDraftApps => "DeveloperSites.DraftApp", 
			SPListTemplateType.AccessApp => "AccessApps", 
			_ => "UnknownList(" + listTemplateType.ToString("D") + ")", 
		};
	}

	[ClientCallable]
	internal string GetSpecialFolderUrl(SpecialFolderType type, bool bForceCreate, Guid existingFolderGuid)
	{
		SPResourcePath specialFolderPath = GetSpecialFolderPath(type, bForceCreate, existingFolderGuid);
		return SPResourcePath.GetDecodedUrlOrDefault(specialFolderPath);
	}

	[SuppressPoundPercentUnsafeRef(new string[] { "decd4a3a-b1c8-4e9f-951a-fb21dbc1cd94", "a87ae0f8-dfb2-4a68-b320-d94a97bd1f34", "d874fd62-9113-478a-8779-38c4cd6387de" })]
	internal SPResourcePath GetSpecialFolderPath(SpecialFolderType type, bool bForceCreate, Guid existingFolderGuid)
	{
		SaveToOneDriveFailure saveToOneDriveFailure = SaveToOneDriveFailure.NoFailure;
		using SPReliabilityMonitor sPReliabilityMonitor = new SPReliabilityMonitor("SaveToOneDrive", TaggingUtilities.ReserveTag(6821463u), TaggingUtilities.ReserveTag(6821464u), TaggingUtilities.ReserveTag(6821465u));
		try
		{
			if (type == SpecialFolderType.AppRoot && SPAppRequestContext.Current == null)
			{
				ULS.SendTraceTag(17115328u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Monitorable, "GetSpecialFolderUrl :: The type is set to AppRoot but SPAppRequestContext.Current is null");
				SPUserEngagement.WriteLog("SaveToOneDriveReturnEmpty");
				return SPResourcePath.EmptyPath;
			}
			if (BaseTemplate != SPListTemplateType.MySiteDocumentLibrary)
			{
				ULS.SendTraceTag(6821466u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Monitorable, "Unsupported List Template (ListTemplate = {0}). Only MySiteDocumentLibrary is supported.", BaseTemplate);
				saveToOneDriveFailure = SaveToOneDriveFailure.ListTemplateNotSupported;
				throw new InvalidOperationException("Unsupported List Template. Only MySiteDocumentLibrary is supported.");
			}
			SpecialFolderTypeInfo specialFolderTypeInfo = new SpecialFolderTypeInfo(type);
			ULS.SendTraceTag(6821467u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "Fetching the {0} Folder in List [ParentWebUrl = {1}, ListId = {2}].", specialFolderTypeInfo.TypeName, ParentWeb.Url.ToString(), ID.ToString());
			bool flag = false;
			Guid result;
			if (!RootFolder.Properties.ContainsKey(specialFolderTypeInfo.FolderGuidPropertyName))
			{
				result = Guid.Empty;
			}
			else
			{
				Guid.TryParse(RootFolder.Properties[specialFolderTypeInfo.FolderGuidPropertyName].ToString(), out result);
			}
			if (result == Guid.Empty && existingFolderGuid != Guid.Empty)
			{
				result = existingFolderGuid;
			}
			if (result != Guid.Empty)
			{
				ULS.SendTraceTag(6821468u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "Folder's UniqueId retrieved from the List (FolderUniqueId = {0}).", result.ToString());
				SPFolder folder = ParentWeb.GetFolder(result);
				if (folder.Exists)
				{
					ULS.SendTraceTag(6821469u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "Folder with UniqueId {0} found in the List (FolderServerRelativeUrl = {1}).", result.ToString(), folder.ServerRelativeUrl.ToString());
					SPUserEngagement.WriteLog("SaveToOneDriveReturnFolder");
					return folder.ServerRelativePath;
				}
				ULS.SendTraceTag(6821470u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "Folder with UniqueId {0} no longer exists in the List. Need to recreate the Folder.", result.ToString());
				flag = true;
			}
			else
			{
				ULS.SendTraceTag(6821471u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "No Folder UniqueId stored in the List. Need to create the Folder.");
			}
			if (!bForceCreate)
			{
				ULS.SendTraceTag(6821472u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "ForceCreate = {0}. Returning without creating the Folder.", bForceCreate.ToString());
				SPUserEngagement.WriteLog("SaveToOneDriveReturnEmpty");
				return SPResourcePath.EmptyPath;
			}
			if (!EnableFolderCreation)
			{
				ULS.SendTraceTag(6821473u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Monitorable, "Folder creation is disabled in the List.");
				saveToOneDriveFailure = SaveToOneDriveFailure.FolderCreationDisabled;
				string message = $"Can't create the {specialFolderTypeInfo.TypeName} Folder in this List right now.";
				throw new InvalidOperationException(message);
			}
			SPSite site = SPContext.Current.Site;
			SPUser owner = site.Owner;
			SPUser currentUser = SPContext.Current.Web.CurrentUser;
			bool flag2 = SPAppRequestContext.Current?.IsAppOnlyRequest ?? false;
			bool flag3 = false;
			if (DarkDeploymentUtility.IsFeatureEnabled(ExpFeatureId.AllowCreationOfSpecialFoldersFromPersonalSiteHost, null, null) && SPContext.Current != null && SPContext.Current.Web != null && SPContext.Current.Web.WebTemplateId == 54 && currentUser != null && currentUser.LoginName != null && currentUser.LoginName.Equals(ParentWeb.Site.Owner.LoginName))
			{
				ULS.SendTraceTag(17069595u, ULSCat.msoulscat_WSS_RESTfulListData, ULSTraceLevel.Medium, "AllowCreationOfSpecialFoldersFromPersonalSiteHost feature is enabled. WebTemplateId is MySiteHost. Current user is site owner. Hence, setting allowCreationFromPersonalSiteHost to true");
				flag3 = true;
			}
			if (currentUser == null || (!currentUser.LoginName.Equals(owner.LoginName) && !flag3 && !flag2))
			{
				ULS.SendTraceTag(6821474u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Monitorable, "Current User (UserLoginName = {0}) is not the Site Owner (SiteUrl = {1}, OwnerLoginName = {2}). Only the Site Owner can create the {3} Folder.", (currentUser == null) ? "Anonymous User" : currentUser.LoginName, site.Url, owner.LoginName, specialFolderTypeInfo.TypeName);
				saveToOneDriveFailure = SaveToOneDriveFailure.CurrentUserNotSiteOwner;
				string message2 = $"Current User is not the Site Owner. Only the Site Owner can create the {specialFolderTypeInfo.TypeName} Folder.";
				throw new InvalidOperationException(message2);
			}
			SPFolder orCreateSpecialFolder;
			switch (type)
			{
			case SpecialFolderType.AppRoot:
			{
				ULS.SendTraceTag(17115329u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "SpecialFolderType is AppRoot and hence we will create the special folder under Apps folder.");
				SPFolder folder4 = ParentWeb.GetFolder(GetSpecialFolderPath(SpecialFolderType.Apps, bForceCreate, Guid.Empty));
				orCreateSpecialFolder = GetOrCreateSpecialFolder(specialFolderTypeInfo.FolderLocalizedName, folder4);
				break;
			}
			case SpecialFolderType.CameraRoll:
			case SpecialFolderType.ScreenShots:
			{
				ULS.SendTraceTag(23343307u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "SpecialFolderType is {0} and hence we will create the special folder under Photos.", type);
				SPFolder folder3 = ParentWeb.GetFolder(GetSpecialFolderPath(SpecialFolderType.Photos, bForceCreate, Guid.Empty));
				orCreateSpecialFolder = GetOrCreateSpecialFolder(specialFolderTypeInfo.FolderLocalizedName, folder3);
				break;
			}
			case SpecialFolderType.Templates:
			{
				ULS.SendTraceTag(23343308u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "SpecialFolderType is {0} and hence we will create the special folder under Documents.", type);
				SPFolder folder2 = ParentWeb.GetFolder(GetSpecialFolderPath(SpecialFolderType.Documents, bForceCreate, Guid.Empty));
				orCreateSpecialFolder = GetOrCreateSpecialFolder(specialFolderTypeInfo.FolderLocalizedName, folder2);
				break;
			}
			default:
				ULS.SendTraceTag(17115330u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "SpecialFolderType is not AppRoot and hence we will create the special folder under the list root folder.");
				orCreateSpecialFolder = GetOrCreateSpecialFolder(specialFolderTypeInfo.FolderLocalizedName, RootFolder);
				break;
			}
			RootFolder.Properties[specialFolderTypeInfo.FolderGuidPropertyName] = orCreateSpecialFolder.UniqueId.ToString();
			RootFolder.Update();
			ULS.SendTraceTag(6821475u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "Created the {0} Folder (FolderName = {1}, FolderServerRelativeUrl = {2}, FolderUniqueId = {3}).", specialFolderTypeInfo.TypeName, orCreateSpecialFolder.Name, orCreateSpecialFolder.ServerRelativeUrl, orCreateSpecialFolder.UniqueId);
			if (flag)
			{
				SPUserEngagement.WriteLog("SaveToOneDriveRecreateAndReturnFolder");
			}
			else
			{
				SPUserEngagement.WriteLog("SaveToOneDriveCreateAndReturnFolder");
			}
			return orCreateSpecialFolder.ServerRelativePath;
		}
		catch (Exception ex)
		{
			if (ex is InvalidOperationException)
			{
				ex.Data["GetSpecialFolderUrlFailure"] = saveToOneDriveFailure;
				switch (saveToOneDriveFailure)
				{
				case SaveToOneDriveFailure.ListTemplateNotSupported:
					sPReliabilityMonitor.ExpectedFailure(TaggingUtilities.ReserveTag(6821504u), ex);
					break;
				case SaveToOneDriveFailure.FolderCreationDisabled:
					sPReliabilityMonitor.ExpectedFailure(TaggingUtilities.ReserveTag(6821505u), ex);
					break;
				case SaveToOneDriveFailure.CurrentUserNotSiteOwner:
					sPReliabilityMonitor.ExpectedFailure(TaggingUtilities.ReserveTag(6821506u), ex);
					break;
				}
			}
			sPReliabilityMonitor.UnexpectedFailure(ex);
			throw;
		}
	}

	private SPFolder GetOrCreateSpecialFolder(string localizedName, SPFolder parentFolder)
	{
		SPFolder sPFolder = null;
		try
		{
			sPFolder = ParentWeb.GetFolder(SPResourcePath.FromDecodedUrl(SPUrlUtility.CombineUrl(parentFolder.ServerRelativeUrl, localizedName)));
			if (sPFolder.Exists && !sPFolder.Item.HasUniqueRoleAssignments && !RootFolder.Properties.ContainsValue(sPFolder.UniqueId.ToString()))
			{
				return sPFolder;
			}
		}
		catch (Exception ex)
		{
			ULS.SendTraceTag(23343309u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "Exception querying for existing special folder : {0}", ex.ToString());
		}
		ULS.SendTraceTag(23343310u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "No item found matching the criteria. Creating a new folder.");
		SPResourcePath uniqueFilename = parentFolder.GetUniqueFilename(SPResourcePath.FromDecodedUrl(localizedName), SPResourcePath.FromDecodedUrl(" "), SPResourcePath.EmptyPath);
		return parentFolder.SubFolders.Add(uniqueFilename, null);
	}

	[ClientCallable]
	internal string GetWebDavUrl(string sourceUrl)
	{
		string text = "";
		using SPReliabilityMonitor sPReliabilityMonitor = new SPReliabilityMonitor("SPList_GetWebDavUrl", TaggingUtilities.ReserveTag(7350159u), TaggingUtilities.ReserveTag(7350160u), TaggingUtilities.ReserveTag(7350161u), SPLogType.Diagnostic);
		if (Microsoft.SharePoint.Utilities.SPUtility.RemoveIETrustZoneEnabled(this) && !string.IsNullOrEmpty(sourceUrl))
		{
			SPSite site = ParentWeb.Site;
			string absoluteUri = site.PrimaryUri.AbsoluteUri;
			if (SPUrlUtility.IsUrlFull(sourceUrl) && sourceUrl.IndexOf(absoluteUri, StringComparison.OrdinalIgnoreCase) == -1)
			{
				string message = "GetWebDavUrl - the source url must be a full url under the specified site";
				sPReliabilityMonitor.UnexpectedFailure(TaggingUtilities.ReserveTag(17131547u), message);
				throw new ArgumentException(message);
			}
			ULS.SendTraceTag(7685248u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "GetWebDavUrl - Site has primaryUri, {0}", absoluteUri);
			string text2 = ConstructWebDavHostName(absoluteUri);
			ULS.SendTraceTag(7685250u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "GetWebDavUrl - Constructed webDavHostName {0}", text2);
			if (!string.IsNullOrEmpty(text2))
			{
				List<SPSiteUrl> urls;
				try
				{
					urls = site.GetUrls();
				}
				catch (ArgumentException ex)
				{
					sPReliabilityMonitor.UnexpectedFailure(TaggingUtilities.ReserveTag(7350162u), ex);
					throw;
				}
				text = sourceUrl.Replace(absoluteUri, text2);
				Uri webDavUri = new Uri(text2);
				if (!urls.Exists((SPSiteUrl spSiteUrl) => spSiteUrl.Url.Equals(webDavUri)))
				{
					try
					{
						ULS.SendTraceTag(7935895u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "GetWebDavUrl - Setting url {0}", text2);
						site.SetWebDavUrl(webDavUri);
					}
					catch (ArgumentException ex2)
					{
						sPReliabilityMonitor.UnexpectedFailure(TaggingUtilities.ReserveTag(7350163u), ex2);
						throw;
					}
				}
				ULS.SendTraceTag(7685251u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "GetWebDavUrl - WebDavUrl to return {0}", text);
				sPReliabilityMonitor.Success();
				return text;
			}
			string message2 = "GetWebDavUrl - Site host name doesn't have 3 segments: " + absoluteUri;
			sPReliabilityMonitor.UnexpectedFailure(TaggingUtilities.ReserveTag(7350164u), message2);
			throw new FormatException(message2);
		}
		sPReliabilityMonitor.UnexpectedFailure(TaggingUtilities.ReserveTag(7350165u), $"GetWebDavUrl - Unexpected API access - url: {sourceUrl}, flightEnabled: {VariantConfiguration.IsExpFeatureToggleEnabled(SPContext.Current, ExpFeatureId.RemoveIETrustZone).ToString()}");
		throw new NotSupportedException();
	}

	private string ConstructWebDavHostName(string hostName)
	{
		string result = "";
		string[] array = hostName.Split('.');
		if (array.Length == 3)
		{
			string[] array2;
			(array2 = array)[0] = array2[0] + ((BaseTemplate == SPListTemplateType.MySiteDocumentLibrary) ? "files" : "-files");
			result = string.Join(".", array);
		}
		return result;
	}

	internal Tuple<int, int, int> EnsureManagedIndexes()
	{
		ULS.SendTraceTag(5908499u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Verbose, "Start processing managed indexes for list [SiteID={0}, ListID={1}, IsDocLib={2}, ItemCount={3}, ViewCount={4}, IndexCount={5}].", ParentWeb.ID.ToString(), ID.ToString(), BaseType == SPBaseType.DocumentLibrary, ItemCount, Views.Count, FieldIndexes.Count);
		Dictionary<SPView, HashSet<SPField>> dictionary = new Dictionary<SPView, HashSet<SPField>>();
		HashSet<SPField> hashSet = null;
		bool flag = false;
		int num = 0;
		int num2 = 0;
		int num3 = 0;
		foreach (SPView view in Views)
		{
			if (SPKillSwitch.IsActivated(s_guidAutoIndexOrderBy2, "4/5/2017", "SNAP_AutoIndexOrderBy2"))
			{
				HashSet<SPField> indexableFieldsFromQuery = view.GetIndexableFieldsFromQuery();
				if (indexableFieldsFromQuery == null || indexableFieldsFromQuery.Count <= 0)
				{
					continue;
				}
				dictionary.Add(view, indexableFieldsFromQuery);
				bool flag2 = false;
				foreach (SPField item in indexableFieldsFromQuery)
				{
					if (item.Indexed)
					{
						flag2 = true;
						break;
					}
				}
				if (!flag2)
				{
					flag = true;
				}
				num++;
				continue;
			}
			IndexableFieldInfo indexableFieldInfoFromQuery = view.GetIndexableFieldInfoFromQuery();
			if (indexableFieldInfoFromQuery == null)
			{
				continue;
			}
			HashSet<SPField> whereFields = indexableFieldInfoFromQuery.WhereFields;
			if (whereFields != null && whereFields.Count > 0)
			{
				bool flag3 = false;
				dictionary.Add(view, indexableFieldInfoFromQuery.WhereFields);
				foreach (SPField whereField in indexableFieldInfoFromQuery.WhereFields)
				{
					if (whereField.Indexed && !whereField.IsIndexExpired)
					{
						flag3 = true;
						break;
					}
				}
				if (!flag3)
				{
					flag = true;
				}
			}
			SPField orderByField = indexableFieldInfoFromQuery.OrderByField;
			if (orderByField != null)
			{
				if (hashSet == null)
				{
					hashSet = new HashSet<SPField>();
				}
				hashSet.Add(orderByField);
				if (!orderByField.Indexed || orderByField.IsIndexExpired)
				{
					flag = true;
				}
			}
			num++;
		}
		HashSet<SPField> indexableFields = null;
		if (flag)
		{
			indexableFields = CalculateManagedIndexes(dictionary, hashSet);
		}
		num2 = RemoveAutoIndexesForFields(indexableFields);
		num3 = AddAutoIndexesForFields(indexableFields);
		ULS.SendTraceTag(5908501u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Verbose, "Done with processing managed indexes for list [SiteID={0}, ListID={1}, IsDocLib={2}, ItemCount={3}, ViewCount={4}, IndexCount={5}].", ParentWeb.ID.ToString(), ID.ToString(), BaseType == SPBaseType.DocumentLibrary, ItemCount, Views.Count, FieldIndexes.Count);
		return new Tuple<int, int, int>(num, num2, num3);
	}

	private HashSet<SPField> CalculateManagedIndexes(Dictionary<SPView, HashSet<SPField>> indexableFieldLists, HashSet<SPField> orderByFields)
	{
		HashSet<SPField> hashSet = new HashSet<SPField>();
		while (indexableFieldLists != null && indexableFieldLists.Count > 0)
		{
			Dictionary<SPField, HashSet<SPView>> dictionary = new Dictionary<SPField, HashSet<SPView>>();
			foreach (KeyValuePair<SPView, HashSet<SPField>> indexableFieldList in indexableFieldLists)
			{
				foreach (SPField item in indexableFieldList.Value)
				{
					if (!dictionary.ContainsKey(item))
					{
						HashSet<SPView> value = new HashSet<SPView>();
						dictionary.Add(item, value);
					}
					dictionary[item].Add(indexableFieldList.Key);
				}
			}
			KeyValuePair<SPField, HashSet<SPView>> keyValuePair = dictionary.OrderByDescending((KeyValuePair<SPField, HashSet<SPView>> x) => x.Value.Count).First();
			hashSet.Add(keyValuePair.Key);
			foreach (SPView item2 in keyValuePair.Value)
			{
				if (indexableFieldLists.ContainsKey(item2))
				{
					indexableFieldLists.Remove(item2);
				}
			}
		}
		if (orderByFields != null)
		{
			foreach (SPField orderByField in orderByFields)
			{
				if (!hashSet.Contains(orderByField))
				{
					hashSet.Add(orderByField);
				}
			}
		}
		return hashSet;
	}

	private int RemoveAutoIndexesForFields(HashSet<SPField> indexableFields)
	{
		int num = FieldIndexes.Count;
		int num2 = 0;
		if (num == 0)
		{
			ULS.SendTraceTag(5908502u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Verbose, "List contains no indexed fields. [SiteID={0}, ListID={1}, IsDocLib={2}, ItemCount={3}, ViewCount={4}, IndexCount={5}]", ParentWeb.ID.ToString(), ID.ToString(), BaseType == SPBaseType.DocumentLibrary, ItemCount, Views.Count, num);
			return num2;
		}
		bool flag = SPKillSwitch.IsActivated(s_guidRemoveStaleAutoIndexes, "8/4/2017", "SNAP_RemoveStaleAutoIndexes");
		SPFieldIndex[] array = new SPFieldIndex[num];
		FieldIndexes.CopyTo(array, 0);
		SPFieldIndex[] array2 = array;
		foreach (SPFieldIndex sPFieldIndex in array2)
		{
			if (flag)
			{
				SPField fieldById = Fields.GetFieldById(sPFieldIndex.GetField(0), bThrowException: true);
				if (fieldById.AutoIndexed && (!fieldById.IndexExpiration.HasValue || fieldById.IsIndexExpired) && (indexableFields == null || !indexableFields.Contains(fieldById)))
				{
					sPFieldIndex.Delete();
					num--;
					num2++;
				}
			}
			else
			{
				if (sPFieldIndex.FieldCount > 1)
				{
					continue;
				}
				SPField fieldById2 = Fields.GetFieldById(sPFieldIndex.GetField(0), bThrowException: false);
				if (fieldById2 == null || !fieldById2.AutoIndexed)
				{
					continue;
				}
				bool flag2 = false;
				if (indexableFields == null)
				{
					if (fieldById2.IsIndexExpired)
					{
						flag2 = true;
					}
				}
				else if ((!fieldById2.IndexExpiration.HasValue || fieldById2.IsIndexExpired) && !indexableFields.Contains(fieldById2))
				{
					flag2 = true;
				}
				if (flag2)
				{
					sPFieldIndex.Delete();
					num--;
					num2++;
					ULS.SendTraceTag(5908504u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Verbose, "The managed index [{0}] on field [ID={1}, Name={2}, Type={3}] for list [SiteID={4}, ListID={5}, IsDocLib={6}, ItemCount={7}, ViewCount={8}, IndexCount={9}] is no longer used or has expired, and has been deleted.", sPFieldIndex.ToString(), fieldById2.Id.ToString(), fieldById2.Title, fieldById2.Type.ToString(), ParentWeb.ID.ToString(), ID.ToString(), BaseType == SPBaseType.DocumentLibrary, ItemCount, Views.Count, num);
				}
			}
		}
		return num2;
	}

	private int AddAutoIndexesForFields(HashSet<SPField> indexableFields)
	{
		int num = FieldIndexes.Count;
		int num2 = 0;
		if (indexableFields == null || indexableFields.Count == 0)
		{
			ULS.SendTraceTag(5908505u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Verbose, "There are no indexable fields available for list [SiteID={0}, ListID={1}, IsDocLib={2}, ItemCount={3}, ViewCount={4}, IndexCount={5}]. No indexes will be added.", ParentWeb.ID.ToString(), ID.ToString(), BaseType == SPBaseType.DocumentLibrary, ItemCount, Views.Count, num);
			return num2;
		}
		foreach (SPField indexableField in indexableFields)
		{
			if (!indexableField.Indexed)
			{
				if (num >= SPFieldIndexCollection.Capacity)
				{
					ULS.SendTraceTag(5908507u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Verbose, "Cannot create new managed indexes. This list has reached the limit of [{0}] field indexes. ListID={2}, IsDocLib={3}, ItemCount={4}, ViewCount={5}, IndexCount={6}]", SPFieldIndexCollection.Capacity.ToString(), ParentWeb.ID.ToString(), ID.ToString(), BaseType == SPBaseType.DocumentLibrary, ItemCount, Views.Count, num);
					break;
				}
				FieldIndexes.Add(indexableField, autoIndexed: true);
				num++;
				num2++;
				ULS.SendTraceTag(5908506u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Verbose, "Added new managed index on field [ID={0}, Name={1}, Type={2}] for list [SiteID={3}, ListID={4}, IsDocLib={5}, ItemCount={6}, ViewCount={7}, IndexCount={8}].", indexableField.Id.ToString(), indexableField.Title, indexableField.Type.ToString(), ParentWeb.ID.ToString(), ID.ToString(), BaseType == SPBaseType.DocumentLibrary, ItemCount, Views.Count, num);
			}
			else if (indexableField.IndexExpiration.HasValue)
			{
				indexableField.RemoveFieldAttributeValue("IndexExpiration");
				indexableField.Update();
			}
		}
		return num2;
	}

	private void LogGetItemsEngagementEvents()
	{
		string eventName = "VisitedListOrLibrary";
		if (BaseTemplate == (SPListTemplateType)550)
		{
			eventName = "VisitedFollowedDocumentsLibrary";
		}
		if (SPContext.IsCurrentContextInitialized && SPContext.Current.ViewContext != null && SPContext.Current.ViewContext.View != null && SPContext.Current.ViewContext.View.BaseViewID == "54")
		{
			eventName = "VisitedSharedWithMe";
		}
		WriteListEngagementEvent(eventName);
	}

	private void WriteListEngagementEvent(string eventName)
	{
		if (this != null)
		{
			SPUserEngagement.WriteLog(eventName, new Dictionary<string, object>
			{
				{
					"WebTemplateId",
					(ParentWeb != null) ? ParentWeb.WebTemplateId : 0
				},
				{ "ListTemplateId", BaseTemplate }
			});
		}
	}

	internal bool ShouldRenderNewExperience(out SPFile.ListPageRenderType renderType, bool bLogging)
	{
		renderType = SPFile.ListPageRenderType.Undefined;
		if (SPContext.Current == null)
		{
			return false;
		}
		Dictionary<string, object> dictionary = null;
		string arg = (SPFarm.IsSPO ? "Tenant" : "Farm Setting");
		if (!SPKillSwitch.IsActivated(ClassicVsModern, "12/12/2016", "Instrumentation for classic versus modern") && bLogging)
		{
			dictionary = new Dictionary<string, object>();
			dictionary.Add("ListTemplate", SPContext.Current.ListTemplate.ToString());
			dictionary.Add("WebTemplateId", SPContext.Current.Web.WebTemplateId.ToString());
		}
		if (!CanRenderNewExperience)
		{
			ULS.SendTraceTag(18124889u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "SPListNext - Not Supported");
			SPUserEngagement.WriteLog("SPListNext_NotSupported");
			renderType = SPFile.ListPageRenderType.ListTypeNoSupportForModernMode;
			if (dictionary != null)
			{
				dictionary.Add("Reason", "FeatureNotAvailable");
				dictionary.Add("IsModern", false);
				SPUserEngagement.WriteLog("RenderModernOrCLassic", dictionary);
			}
			return false;
		}
		if (Microsoft.SharePoint.Utilities.SPUtility.ConvertToServiceRelUrl(RootFolderUrl, ParentWebUrl) == "DropOffLibrary" && BaseTemplate == SPListTemplateType.DocumentLibrary)
		{
			ULS.SendTraceTag(22593988u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "SPListNext - DropOffLibrary");
			SPUserEngagement.WriteLog("SPListNext_DropOffLibrary");
			renderType = SPFile.ListPageRenderType.ListTypeNoSupportForModernMode;
			if (dictionary != null)
			{
				dictionary.Add("Reason", "DropOffLibrary");
				dictionary.Add("IsModern", false);
				SPUserEngagement.WriteLog("RenderModernOrCLassic", dictionary);
			}
			return false;
		}
		if (Microsoft.SharePoint.Utilities.SPUtility.IsShareByLinkGuestUser())
		{
			ULS.SendTraceTag(19789142u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "SPListNext - Force anonymous user");
			SPUserEngagement.WriteLog("SPListNext_ForceAnonymousUser");
			renderType = SPFile.ListPageRenderType.AnonymousUser;
			if (dictionary != null)
			{
				dictionary.Add("Reason", "AnonymousUser");
				dictionary.Add("IsModern", true);
				SPUserEngagement.WriteLog("RenderModernOrCLassic", dictionary);
			}
			return true;
		}
		if (Microsoft.SharePoint.Utilities.SPUtility.IsEmailAuthenticationGuestUser())
		{
			ULS.SendTraceTag(23738381u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "SPListNext - Force email authentication guest user");
			SPUserEngagement.WriteLog("SPListNext_ForceEmailAuthenticationGuestUser");
			renderType = SPFile.ListPageRenderType.AnonymousUser;
			if (dictionary != null)
			{
				dictionary.Add("Reason", "EmailAuthenticationGuestUser");
				dictionary.Add("IsModern", true);
				SPUserEngagement.WriteLog("RenderModernOrCLassic", dictionary);
			}
			return true;
		}
		if (ListExperienceOptions == SPListExperience.ClassicExperience)
		{
			ULS.SendTraceTag(18124890u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "SPListNext - ListSettings OFF");
			SPUserEngagement.WriteLog("SPListNext_ListSettingsOFF");
			renderType = SPFile.ListPageRenderType.ListSettingOff;
			if (dictionary != null)
			{
				dictionary.Add("Reason", "ListSetting_OFF");
				dictionary.Add("IsModern", false);
				SPUserEngagement.WriteLog("RenderModernOrCLassic", dictionary);
			}
			return false;
		}
		if (ListExperienceOptions == SPListExperience.NewExperience)
		{
			ULS.SendTraceTag(18124891u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "SPListNext - ListSettings ON");
			SPUserEngagement.WriteLog("SPListNext_ListSettingsON");
			renderType = SPFile.ListPageRenderType.Modern;
			if (dictionary != null)
			{
				dictionary.Add("Reason", "ListSetting_ON");
				dictionary.Add("IsModern", true);
				SPUserEngagement.WriteLog("RenderModernOrCLassic", dictionary);
			}
			return true;
		}
		if (ParentWeb.Site.Features[SPListNextSiteOptOut] != null)
		{
			ULS.SendTraceTag(18124892u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "SPListNext - Site OFF");
			SPUserEngagement.WriteLog("SPListNext_SiteOFF");
			renderType = SPFile.ListPageRenderType.SiteSettingOff;
			if (dictionary != null)
			{
				dictionary.Add("Reason", "SiteSetting_OFF");
				dictionary.Add("IsModern", false);
				SPUserEngagement.WriteLog("RenderModernOrCLassic", dictionary);
			}
			return false;
		}
		if (ParentWeb.Features[SPListNextWebOptOut] != null)
		{
			ULS.SendTraceTag(18124893u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "SPListNext - Web OFF");
			SPUserEngagement.WriteLog("SPListNext_WebOFF");
			renderType = SPFile.ListPageRenderType.WebSettingOff;
			if (dictionary != null)
			{
				dictionary.Add("Reason", "WebSetting_OFF");
				dictionary.Add("IsModern", false);
				SPUserEngagement.WriteLog("RenderModernOrCLassic", dictionary);
			}
			return false;
		}
		if ((!SPFarm.IsSPO && SPFarm.Local.SPListUserExperienceVersion == SPListUserExperienceVersion.Version2) || !VariantConfiguration.IsExpFeatureToggleEnabled(SPContext.Current, ExpFeatureId.SPListNextSettings) || !ParentWeb.SiteSubscriptionSettingsCache.SPListNewUXOff)
		{
			ULS.SendTraceTag(18124894u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, $"SPListNext - {arg} ON");
			SPUserEngagement.WriteLog($"SPListNext_{arg}ON");
			renderType = SPFile.ListPageRenderType.Modern;
			if (dictionary != null)
			{
				dictionary.Add("Reason", "TenantSetting_ON");
				dictionary.Add("IsModern", true);
				SPUserEngagement.WriteLog("RenderModernOrCLassic", dictionary);
			}
			return true;
		}
		ULS.SendTraceTag(18124895u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, $"SPListNext - {arg} OFF");
		SPUserEngagement.WriteLog($"SPListNext_{arg}OFF");
		renderType = SPFile.ListPageRenderType.TenantSettingOff;
		if (dictionary != null)
		{
			dictionary.Add("Reason", "TenantSetting_OFF");
			dictionary.Add("IsModern", false);
			SPUserEngagement.WriteLog("RenderModernOrCLassic", dictionary);
		}
		return false;
	}

	internal void SetListDefaultComplianceTag(string complianceTag, int complianceFlags, bool bSyncToItems)
	{
		SetListDefaultComplianceTagInternal(complianceTag, complianceFlags, 0, DateTime.MinValue, bSyncToItems);
	}

	internal void SetListDefaultComplianceTagInternal(string complianceTag, int complianceFlags, int complianceTagUserId, DateTime complianceTagWrittentime, bool bSyncToItems)
	{
		using SPReliabilityMonitor sPReliabilityMonitor = new SPReliabilityMonitor("SetListDefaultTag", TaggingUtilities.ReserveTag(36741524u), TaggingUtilities.ReserveTag(36741525u), TaggingUtilities.ReserveTag(36741526u));
		if (ParentWeb.Site.ContentDatabase.SupportsComplianceTag)
		{
			if ((complianceFlags | 1 | 4) != 5)
			{
				string text = "The complianceFlags has unsupported bit.";
				ULS.SendTraceTag(18715271u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Verbose, text);
				throw new NotSupportedException(text);
			}
			if (BaseType != SPBaseType.DocumentLibrary && SPKillSwitch.IsActivated(SPListItem.ComplianceTagEveryWhereKillSwitch, "8/31/2017", "ComplianceTagEveryWhereKillSwitch"))
			{
				string text2 = "Sorry, labels can only be applied to document library.";
				ULS.SendTraceTag(24508320u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.High, text2);
				Exception ex = new NotSupportedException(text2);
				throw ex;
			}
			if (SPKillSwitch.IsActivated(AddTagNameToAuditLog, "3/31/2017", "AddTagNameToAuditLog"))
			{
				SPFile.WriteFolderActivityLog(RootFolder, SharePointAuditOperation.ComplianceSettingChanged, null, null);
			}
			else
			{
				SPFile.WriteFileActivityLog(ParentWeb, RootFolderUniqueId, ID, RootFolderUrl, SPFileSystemObjectType.Folder, null, RootFolderUrl, ParentWeb.WebTemplateId, ParentWeb.CurrentUser.LoginName, null, null, SharePointAuditOperation.ComplianceSettingChanged, default(Guid), default(Guid), ParentWeb.ID, null, DefaultComplianceTag, complianceTag, 0L);
			}
			if (string.IsNullOrEmpty(complianceTag) && ((complianceFlags & 1) == 1 || (complianceFlags & 4) == 4))
			{
				string text3 = "When ComplianceTag is NULL, The complianceFlags cannot have TagPolicyHold  bit.";
				ULS.SendTraceTag(18715272u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Verbose, text3);
				throw new NotSupportedException(text3);
			}
			int value = ~complianceFlags;
			ParentWeb.Request.SetListItemComplianceTag(ParentWeb.Url, InternalName, 0, complianceTag, Convert.ToInt32(complianceFlags), Convert.ToInt32(complianceTagUserId), (complianceTagWrittentime == DateTime.MinValue) ? null : ((object)(ulong)complianceTagWrittentime.Ticks), Convert.ToInt32(value), bKeepOldComplianceTag: false, bSynctoChildren: false, bAllowToggleRecordLabel: false, bToggleRecordPermissionChecked: false);
			DirtyProps();
			if (bSyncToItems)
			{
				using (new SPSecurity.GrantAdditionalPermissionsInScope(SPBasePermissions.ManageWeb))
				{
					SPWorkItemCollection sPWorkItemCollection = new SPWorkItemCollection(ParentWeb.Site, ParentWeb, null, SPComplianceSyncDefaultTagWIJD.SyncDefaultComplianceTagsWIType, ID);
					sPWorkItemCollection.GetAllWorkItems = true;
					foreach (SPWorkItem item in sPWorkItemCollection)
					{
						item.Delete();
					}
					ParentWeb.Site.AddWorkItem(Guid.NewGuid(), DateTime.UtcNow, SPComplianceSyncDefaultTagWIJD.SyncDefaultComplianceTagsWIType, Guid.Empty, ParentWeb.ID, ID, 0, fSetWebId: false, Guid.Empty, Guid.Empty, ParentWeb.CurrentUser.ID, null, "", Guid.Empty, useExponentialRetryBackOff: true, noAdminCheck: true);
				}
			}
		}
		sPReliabilityMonitor.Success();
	}

	internal static void WriteListActivityLog(SPList list, SharePointAuditOperation listActivity, string userLoginName = "", Guid webIdForAuditing = default(Guid), bool auditUserListsOnly = true)
	{
		if (list == null || list.ParentWeb == null || !SPAuditLog.Enabled)
		{
			return;
		}
		if (auditUserListsOnly && (list.IsCatalogLibrary || list.Hidden || list.IsSystemList || list.IsApplicationList))
		{
			ULS.SendTraceTag(36230234u, ULSCat.msoulscat_WSS_UnifiedAudit, ULSTraceLevel.Medium, "SPList.WriteListActivityLog: Skipping List Auditing event [{0}] because List [{1}] is a non-user facing list.", listActivity, list.InternalName);
			return;
		}
		if (list.ParentWeb == null)
		{
			ULS.SendTraceTag(36230235u, ULSCat.msoulscat_WSS_UnifiedAudit, ULSTraceLevel.Unexpected, "SPList.WriteListActivityLog: spWeb is null, skipping audit.");
			return;
		}
		try
		{
			SPWeb parentWeb = list.ParentWeb;
			SharePointListOperationAuditRecord sharePointListOperationAuditRecord = new SharePointListOperationAuditRecord();
			sharePointListOperationAuditRecord.ItemType = ItemType.List.ToString();
			sharePointListOperationAuditRecord.ListId = list.ID;
			sharePointListOperationAuditRecord.Operation = listActivity.FastToString();
			sharePointListOperationAuditRecord.SetUserProperties(parentWeb);
			sharePointListOperationAuditRecord.SetOrganizationId(parentWeb);
			Uri uri = new Uri(parentWeb.Url.EndsWith("/") ? parentWeb.Url : (parentWeb.Url + "/"));
			sharePointListOperationAuditRecord.ObjectId = SPUrlUtility.CombineUrl(uri.ToString(), list.RootFolderUrl);
			Guid guid = parentWeb?.Site.ID ?? Guid.Empty;
			if (guid != Guid.Empty)
			{
				sharePointListOperationAuditRecord.Site = guid;
			}
			Guid guid2 = ((webIdForAuditing != Guid.Empty) ? webIdForAuditing : (parentWeb?.ID ?? Guid.Empty));
			if (guid2 != Guid.Empty)
			{
				sharePointListOperationAuditRecord.WebId = guid2;
			}
			Dictionary<string, KeyValuePair<bool, string>> dictionary = new Dictionary<string, KeyValuePair<bool, string>>();
			dictionary.Add("SiteId", new KeyValuePair<bool, string>(key: false, guid.ToString()));
			dictionary.Add("WebId", new KeyValuePair<bool, string>(key: false, guid2.ToString()));
			dictionary.Add("ListId", new KeyValuePair<bool, string>(key: false, list.ID.ToString()));
			dictionary.Add("WebTemplateId", new KeyValuePair<bool, string>(key: false, list.ParentWeb.WebTemplateId.ToString()));
			dictionary.Add("Type", new KeyValuePair<bool, string>(key: false, sharePointListOperationAuditRecord.ItemType));
			if (parentWeb != null && parentWeb.Site != null)
			{
				dictionary.Add("ContentDbId", new KeyValuePair<bool, string>(key: false, parentWeb.Site.ContentDatabaseId.ToString()));
			}
			SPAuditLog.WriteAudit(sharePointListOperationAuditRecord, dictionary);
		}
		catch (Exception ex)
		{
			ULS.SendTraceTag(36230236u, ULSCat.msoulscat_WSS_UnifiedAudit, ULSTraceLevel.Unexpected, "Exception in SPList.LogAuditListActivityRecord() Error message: {0}", ex);
		}
	}

	[ClientCallableMethod(IsBeta = true, OperationType = OperationType.Read)]
	public SPCheckedOutFileCollection GetCheckedOutFiles()
	{
		if (BaseType != SPBaseType.DocumentLibrary)
		{
			throw new NotSupportedException("List does not support Checked Out Files");
		}
		SPDocumentLibrary sPDocumentLibrary = (SPDocumentLibrary)this;
		return new SPCheckedOutFileCollection(sPDocumentLibrary, sPDocumentLibrary.CheckedOutFiles);
	}
}
