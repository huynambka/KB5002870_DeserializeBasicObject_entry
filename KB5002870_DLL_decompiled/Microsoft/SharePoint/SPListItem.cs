using System;
using System.Collections;
using System.Collections.Generic;
using System.Collections.Specialized;
using System.Data;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Security;
using System.Security.Permissions;
using System.Web;
using System.Web.Script.Serialization;
using Microsoft.BusinessData.MetadataModel;
using Microsoft.BusinessData.Runtime;
using Microsoft.Data.OData;
using Microsoft.Office.Audit.Schema.SLAPI.SharePoint;
using Microsoft.SharePoint.Activities;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Client;
using Microsoft.SharePoint.Client.Rest;
using Microsoft.SharePoint.Comments;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Flighting;
using Microsoft.SharePoint.Flighting.Runtime;
using Microsoft.SharePoint.GlobalEnums;
using Microsoft.SharePoint.Internal;
using Microsoft.SharePoint.Library;
using Microsoft.SharePoint.Likes;
using Microsoft.SharePoint.Meetings;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Sharing;
using Microsoft.SharePoint.Utilities;
using Microsoft.SharePoint.WebControls;
using Microsoft.SharePoint.WebPartPages;
using Microsoft.SharePoint.Workflow;

namespace Microsoft.SharePoint;

[ClientCallableType(Name = "ListItem", ServerTypeId = "{53CC48C0-1777-47b7-99CA-729390F06602}", FactoryType = typeof(SPObjectFactory), ObjectUrlPathPropertyName = "Microsoft.SharePoint.SPObjectUrlPath.GetUrlPath", ObjectIdentityPropertyName = "CanonicalId", ObjectVersionPropertyName = "OwsHiddenVersion", ExpandoFieldsPropertyName = "FieldNames", GetExpandoFieldValueMethodName = "GetFieldValue_Client", PatchUpdateMethodClientName = "UpdateWithFieldValues", DeleteMethodClientName = "DeleteObject", ETagPropertyName = "OwsHiddenVersion", SampleUrl = "{apiroot}/web/lists({listid})/items({itemid})")]
[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
[SubsetCallableType]
public class SPListItem : SPItem
{
	private enum SPListItemType
	{
		Standard,
		DiscussionRoot,
		DiscussionReply
	}

	[Flags]
	internal enum ComplianceFlags
	{
		TagPolicyNone = 0,
		TagPolicyHold = 1,
		TagPolicyExplicit = 2,
		TagPolicyRecord = 4,
		TagPolicyReviewing = 8,
		TagPolicyReviewed = 0x10,
		TagPolicyInheritFromFolder = 0x40
	}

	[Flags]
	internal enum GWFDI
	{
		None = 0,
		ListAssoc = 1,
		CTAssoc = 2,
		Workflows = 4,
		WebAssoc = 8,
		All = 0xF
	}

	internal class SharedWithDetail
	{
		public DateTime dateTime;

		public string LoginName;
	}

	internal const string g_LastModifiedByField = "Modified_x0020_By";

	internal const string g_LastModifiedDateField = "Last_x0020_Modified";

	internal const string g_CreatedByField = "Created_x0020_By";

	internal const string g_CreatedDateField = "Created_x0020_Date";

	internal const string s_guidIconOverride = "{B77CDBCF-5DCE-4937-85A7-9FC202705C91}";

	private const string mediaTAServiceAppId = "944f0bd1-117b-4b1c-af26-804ed95e767e";

	private const int E_FILE_OVER_SIZE = -2147024872;

	private static Guid g_guidIconOverride = new Guid("{B77CDBCF-5DCE-4937-85A7-9FC202705C91}");

	private bool m_IsItemFromContext;

	private static readonly Guid CloneFormValuesKillSwitchId = new Guid("3C94E340-D6F1-4C0F-AA0B-7E06EB0974BA");

	private static readonly Guid LikedByClientKSId = new Guid("4445F21E-D18B-4A60-8EE4-B3AF01887A73");

	private SPListItemCollection m_Items;

	private SPListItemCollection m_ItemsFallback;

	private int m_iIndex;

	private bool m_bNewItem;

	private bool m_bCSOMSetField;

	private int m_OldModStatus;

	private Guid m_ItemGuid = Guid.Empty;

	private string m_recurID;

	private int m_ID;

	private SPResourcePath m_strNewBaseName;

	private SPResourcePath m_strNewFolderName;

	private SPFileSystemObjectType m_fsoType = SPFileSystemObjectType.Invalid;

	private SPFileSystemObjectType m_fsoSortType = SPFileSystemObjectType.Invalid;

	private Hashtable m_ListDict;

	private Hashtable m_ExtraSettingsDict;

	private bool m_bDirtyItem;

	private SPAttachmentCollection m_Attachments;

	private SPCopyDestinationCollection m_copyDests;

	private SPCopyFieldMask m_mskdFlds;

	private SPSecurableObjectImpl m_SecurableObjectImpl;

	private SPResourcePath m_strPermUrl;

	private bool m_ChangedStatus;

	private SPReusableAcl m_acl;

	internal static readonly int MAX_MINORVERSION = 512;

	private object m_PropertyArray;

	private Hashtable m_htProperties;

	private SPListItemPropertyValues m_allProps;

	private SPListItemVersionCollection m_ItemVersions;

	private bool m_HasPublishVersion;

	private bool m_HasPublishVersionInited;

	private SPAudit m_Audit;

	private SPLinkCollectionPair m_lcp;

	private bool m_bCtSwitched;

	private SPListItemType m_listItemType;

	private uint m_uiItemsUpdateVersion;

	internal string m_bdcid;

	private IEntityInstance m_entityInstance;

	private object[] m_entityRow;

	private Dictionary<string, int> m_columnMap;

	private SPFile m_file;

	private bool m_fileInit;

	private SPFolder m_folder;

	private bool m_folderInit;

	private bool m_bIsNewForWorkflow;

	private bool m_bUnrestrictedUpdate;

	private SPDlpPolicyTip m_DlpPolicyTip;

	private static readonly object[] getDlpPolicyTipArgs = new object[2];

	private static readonly object[] overridePolicyTipArgs = new object[3];

	private Uri m_downloadUrl;

	private SPComplianceInformation m_ComplianceInformation;

	internal static readonly Guid ComplianceTagEveryWhereKillSwitch = new Guid("0A617435-633F-4B97-A66C-2B129AD5B77D");

	private bool m_bRecurIDSet;

	private bool m_isInstanceId;

	private bool m_isExceptionId;

	private bool m_isDelExceptionId;

	private SPFieldStringValues m_fieldValuesAsHtml;

	private SPFieldStringValues m_fieldValuesAsText;

	private SPFieldStringValues m_fieldValuesForEdit;

	private SPAttachmentCollection_Client m_Attachments_Client;

	private Dictionary<string, object> m_itemData;

	private SPWorkflowCollection m_workflows;

	private bool m_EffectivePermMaskCalculated;

	private SPBasePermissions m_EffectivePermMask;

	private bool? commentsDisabled = null;

	private SPCommentsDisabledScope? commentsDisabledScope = null;

	private bool m_bWorkflowFinalize;

	private bool? m_irmEnabled;

	private bool? m_irmEnabledByPolicy;

	internal override SPSecurableObjectImpl SecurableObjectImpl
	{
		get
		{
			InitSecurity();
			return m_SecurableObjectImpl;
		}
	}

	public SPListItemCollection ListItems => m_Items;

	[ClientCallableConstraint(Type = ClientCallableConstraintType.NotNull)]
	[ClientCallable]
	public SPList ParentList => m_Items.List;

	public SPCopyDestinationCollection CopyDestinations
	{
		get
		{
			if (m_copyDests == null && ListItems.List.BaseType == SPBaseType.DocumentLibrary)
			{
				m_copyDests = new SPCopyDestinationCollection(this);
			}
			return m_copyDests;
		}
	}

	public SPCopyFieldMask CopyFieldMask
	{
		get
		{
			if (HasExternalDataSource)
			{
				SPExternalList.ThrowNotSupportedExceptionForProperty("CopyFieldMask", fInPropertyGetter: true, GetType());
			}
			if (m_mskdFlds == null)
			{
				m_mskdFlds = new SPCopyFieldMask(this);
			}
			return m_mskdFlds;
		}
	}

	[ClientCallable(Name = "Id")]
	public override int ID
	{
		get
		{
			if (m_ID == 0)
			{
				if (SPContext.RenderingFromCurrentMetainfo)
				{
					return GetItemID();
				}
				InitItemID();
			}
			return m_ID;
		}
	}

	internal string CanonicalId => SPObjectFactory.GetListItemCanonicalId(this);

	internal string OwsHiddenVersion
	{
		get
		{
			if (HasExternalDataSource)
			{
				return null;
			}
			object value = GetValue("owshiddenversion", bThrowException: false);
			if (value == null)
			{
				return null;
			}
			if (value is int num)
			{
				return num.ToString(CultureInfo.InvariantCulture);
			}
			if (value is string)
			{
				return (string)value;
			}
			return null;
		}
	}

	public Guid UniqueId
	{
		get
		{
			if (HasExternalDataSource)
			{
				return Guid.Empty;
			}
			return (Guid)this["UniqueId"];
		}
	}

	internal Guid ParentUniqueId
	{
		get
		{
			if (HasExternalDataSource)
			{
				return Guid.Empty;
			}
			return Guid.Parse((string)this["ParentUniqueId"]);
		}
	}

	internal byte[] XorHash => SPFile.GetHashFromStreamHash((string)this["StreamHash"]);

	[SubsetCallableExcludeMember(SubsetCallableExcludeMemberType.DebugOnly)]
	internal SPFileBITSStreamInfo LastBITSCommit
	{
		get
		{
			string text = (string)Properties["vti_lastbitscommit"];
			if (string.IsNullOrEmpty(text))
			{
				return null;
			}
			return SPFileBITSStreamInfo.FromString(text);
		}
	}

	internal Guid OriginatorId
	{
		get
		{
			string text = null;
			if (Web.Site.ContentDatabase.SupportsOriginatorId && !HasExternalDataSource)
			{
				text = this["OriginatorId"] as string;
			}
			if (!string.IsNullOrEmpty(text) && Guid.TryParse(text, out var result))
			{
				return result;
			}
			return Guid.Empty;
		}
	}

	internal byte[] WriteValidationToken
	{
		get
		{
			string text = Properties["vti_writevalidationtoken"] as string;
			if (string.IsNullOrEmpty(text))
			{
				return null;
			}
			return Convert.FromBase64String(text);
		}
	}

	internal int ETagVersion
	{
		get
		{
			try
			{
				return int.Parse((string)this["DocConcurrencyNumber"]);
			}
			catch
			{
				if (!Web.Site.ContentDatabase.SupportsNewETagComputation)
				{
					return 1;
				}
				throw;
			}
		}
	}

	internal string ETag => FileSystemObjectType switch
	{
		SPFileSystemObjectType.Folder => SPFolder.BuildETag(UniqueId, ETagVersion), 
		SPFileSystemObjectType.File => SPFile.BuildETag(UniqueId, ETagVersion, (ETagFlags)0), 
		_ => throw new InvalidOperationException(), 
	};

	public bool IsRestricted
	{
		get
		{
			bool result = false;
			object value = GetValue("Restricted", bThrowException: false);
			if (value != null)
			{
				string text = (string)value;
				if (!string.IsNullOrEmpty(text))
				{
					result = text.Equals("1");
				}
			}
			return result;
		}
	}

	internal int ContentVersion => int.Parse((string)this["ContentVersion"], CultureInfo.InvariantCulture);

	public SPComplianceInformation ComplianceInfo
	{
		get
		{
			if (m_ComplianceInformation == null)
			{
				m_ComplianceInformation = new SPComplianceInformation(this);
			}
			return m_ComplianceInformation;
		}
	}

	internal int? ListSchemaVersion
	{
		get
		{
			int? result = null;
			object value = GetValue("_ListSchemaVersion", bThrowException: false);
			if (value != null && !string.IsNullOrEmpty((string)value))
			{
				result = int.Parse((string)value, CultureInfo.InvariantCulture);
			}
			return result;
		}
	}

	internal bool IsDirty
	{
		get
		{
			bool result = false;
			object value = GetValue("_Dirty", bThrowException: false);
			if (value != null)
			{
				string text = (string)value;
				if (!string.IsNullOrEmpty(text))
				{
					result = text.Equals("1");
				}
			}
			return result;
		}
	}

	internal bool IsParsable
	{
		get
		{
			bool result = false;
			object value = GetValue("_Parsable", bThrowException: false);
			if (value != null)
			{
				string text = (string)value;
				if (!string.IsNullOrEmpty(text))
				{
					result = text.Equals("1");
				}
			}
			return result;
		}
	}

	internal bool IsStubFile
	{
		get
		{
			bool result = false;
			object value = GetValue("_StubFile", bThrowException: false);
			if (value != null)
			{
				string text = (string)value;
				if (!string.IsNullOrEmpty(text))
				{
					result = text.Equals("1");
				}
			}
			return result;
		}
	}

	[ClientCallableProperty(Name = "Activities", ClientLibraryTargets = ClientLibraryTargets.RESTful, IsBeta = true, ExcludeFromDefaultRetrieve = true)]
	[SubsetCallableExcludeMember(SubsetCallableExcludeMemberType.PerSpec)]
	internal SPActivityEntitySet Activities
	{
		get
		{
			if (SPContext.Current != null && !VariantConfiguration.IsExpFeatureToggleEnabled(SPContext.Current, ExpFeatureId.GetListItemActivities))
			{
				return null;
			}
			Dictionary<string, object> properties = new Dictionary<string, object>();
			using SPReliabilityMonitor sPReliabilityMonitor = new SPReliabilityMonitor("SPListItem.Activities", TaggingUtilities.ReserveTag(21500235u), TaggingUtilities.ReserveTag(21500236u), TaggingUtilities.ReserveTag(21500237u), SPLogType.Engagement, properties);
			SPActivityEntitySet sPActivityEntitySet = null;
			try
			{
				CheckPermissions(SPBasePermissions.ViewListItems);
				sPActivityEntitySet = new SPActivityEntitySet(this);
				sPReliabilityMonitor.Success(properties);
			}
			catch (UnauthorizedAccessException ex)
			{
				sPReliabilityMonitor.ExpectedFailure(TaggingUtilities.ReserveTag(21500239u), ex);
				throw;
			}
			catch (Exception ex2)
			{
				ULS.SendTraceTag(21500240u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.High, "SPListItem.Activities: Exception while getting ListItem Activities. Exception: [{0}]", ex2);
				sPReliabilityMonitor.UnexpectedFailure(ex2);
				throw;
			}
			return sPActivityEntitySet;
		}
	}

	[ClientCallableProperty(ExcludeFromDefaultRetrieve = true)]
	public string IconOverlay
	{
		get
		{
			if (HasExternalDataSource)
			{
				return null;
			}
			string text = (string)this[g_guidIconOverride];
			string result = string.Empty;
			if (!string.IsNullOrEmpty(text))
			{
				string[] array = text.Split("|".ToCharArray(), StringSplitOptions.RemoveEmptyEntries);
				if (array.Length > 0)
				{
					result = array[array.Length - 1];
				}
			}
			return result;
		}
		set
		{
			string progid = (string)this["HTML_x0020_File_x0020_Type"];
			string fileType = (string)this["File_x0020_Type"];
			if (ParentList.Fields.Contains(g_guidIconOverride))
			{
				string text = (string)this[g_guidIconOverride];
				if (!string.IsNullOrEmpty(text))
				{
					string[] array = text.Split("|".ToCharArray(), StringSplitOptions.None);
					if (array.Length == 3)
					{
						progid = array[0];
						fileType = array[1];
					}
				}
			}
			AddIconAndOverlay(progid, fileType, value);
		}
	}

	internal object[] EntityRow
	{
		get
		{
			if (m_entityRow == null)
			{
				InitializeEntityRowAndColumnMap();
			}
			return m_entityRow;
		}
	}

	internal IEntityInstance EntityInstance => m_entityInstance;

	internal Dictionary<string, int> ColumnMap
	{
		get
		{
			if (m_columnMap == null)
			{
				InitializeEntityRowAndColumnMap();
			}
			return m_columnMap;
		}
	}

	internal bool? BdcEntityInstanceInitializationFailed { get; private set; }

	private Guid ItemGuid
	{
		get
		{
			if (m_ItemGuid == Guid.Empty)
			{
				string text = (string)GetValue("GUID", bThrowException: false);
				if (!string.IsNullOrEmpty(text))
				{
					m_ItemGuid = new Guid(text);
				}
				else if (m_bNewItem)
				{
					m_ItemGuid = Guid.NewGuid();
					this["GUID"] = m_ItemGuid;
				}
			}
			return m_ItemGuid;
		}
	}

	internal string[] FieldNames
	{
		get
		{
			List<string> list = new List<string>();
			if (m_Items.HasExternalDataSource)
			{
				foreach (SPField field in Fields)
				{
					if (field.Type != SPFieldType.PageSeparator && field.Type != SPFieldType.Computed && (m_Items.m_dictColumnsUsed == null || m_Items.m_dictColumnsUsed.Count <= 0 || m_Items.m_dictColumnsUsed.ContainsKey(field.InternalName)))
					{
						list.Add(field.InternalName);
					}
				}
			}
			else
			{
				StringEnumerator enumerator2 = m_Items.QueryFieldNames.GetEnumerator();
				try
				{
					while (enumerator2.MoveNext())
					{
						string current = enumerator2.Current;
						SPField fieldByInternalName = Fields.GetFieldByInternalName(current);
						if (fieldByInternalName.Type != SPFieldType.PageSeparator && fieldByInternalName.Type != SPFieldType.Computed)
						{
							list.Add(fieldByInternalName.InternalName);
						}
					}
				}
				finally
				{
					if (enumerator2 is IDisposable disposable)
					{
						disposable.Dispose();
					}
				}
			}
			return list.ToArray();
		}
	}

	internal bool IsInstanceId
	{
		get
		{
			EnsureRecurrenceID();
			return m_isInstanceId;
		}
	}

	internal bool IsExceptionId
	{
		get
		{
			EnsureRecurrenceID();
			return m_isExceptionId;
		}
	}

	internal bool IsDeletedExceptionId
	{
		get
		{
			EnsureRecurrenceID();
			return m_isDelExceptionId;
		}
	}

	public string RecurrenceID
	{
		get
		{
			EnsureRecurrenceID();
			return m_recurID;
		}
	}

	public SPWeb Web => m_Items.List.Lists.Web;

	public override SPFieldCollection Fields
	{
		get
		{
			EnsureFieldCollection();
			return m_Fields;
		}
		set
		{
			throw new SPException(SPResource.GetString("BadSetFieldCollection"));
		}
	}

	public string Xml
	{
		get
		{
			XmlHelperFlags flags = XmlHelperFlags.AllowRichText;
			using SPChunkedStringBuffer sPChunkedStringBuffer = GetXmlInternal(flags);
			return sPChunkedStringBuffer?.ToString();
		}
	}

	public SPModerationInformation ModerationInformation
	{
		get
		{
			if (!ParentList.EnableModeration)
			{
				return null;
			}
			return new SPModerationInformation(this);
		}
	}

	public override object this[int index]
	{
		get
		{
			return GetValue(m_Items.GetFieldObjectForColumnNumber(index), index, bRaw: false);
		}
		set
		{
			SPField fieldObjectForColumnNumber = m_Items.GetFieldObjectForColumnNumber(index);
			SetValue(fieldObjectForColumnNumber.InternalName, value, fieldObjectForColumnNumber, protectFields: true);
		}
	}

	public SPLinkCollection ForwardLinks
	{
		get
		{
			EnsureLinkCollectionPair();
			return m_lcp.ForwardLinks;
		}
	}

	public SPLinkCollection BackwardLinks
	{
		get
		{
			EnsureLinkCollectionPair();
			return m_lcp.BackwardLinks;
		}
	}

	internal bool HasExternalDataSource
	{
		get
		{
			bool result = false;
			if (ParentList != null && ParentList.HasExternalDataSource)
			{
				result = true;
			}
			return result;
		}
	}

	public override object this[string fieldName]
	{
		get
		{
			return GetValue(fieldName);
		}
		set
		{
			SetValue(fieldName, value, !HasExternalDataSource);
		}
	}

	[ClientCallable(Name = "FieldValuesAsHtml")]
	[ClientCallableConstraint(Type = ClientCallableConstraintType.NotNull)]
	internal SPFieldStringValues FieldValuesAsHtml_Client
	{
		get
		{
			if (m_fieldValuesAsHtml == null)
			{
				m_fieldValuesAsHtml = new SPFieldStringValues(this, SPFieldValuesType.FieldValueAsHtml);
			}
			return m_fieldValuesAsHtml;
		}
	}

	[ClientCallable(Name = "FieldValuesAsText")]
	[ClientCallableConstraint(Type = ClientCallableConstraintType.NotNull)]
	internal SPFieldStringValues FieldValuesAsText_Client
	{
		get
		{
			if (m_fieldValuesAsText == null)
			{
				m_fieldValuesAsText = new SPFieldStringValues(this, SPFieldValuesType.FieldValueAsText);
			}
			return m_fieldValuesAsText;
		}
	}

	[ClientCallable(Name = "FieldValuesForEdit")]
	[ClientCallableConstraint(Type = ClientCallableConstraintType.NotNull)]
	internal SPFieldStringValues FieldValuesForEdit_Client
	{
		get
		{
			if (m_fieldValuesForEdit == null)
			{
				m_fieldValuesForEdit = new SPFieldStringValues(this, SPFieldValuesType.FieldValueForEdit);
			}
			return m_fieldValuesForEdit;
		}
	}

	public object this[Guid fieldId]
	{
		get
		{
			SPField sPField = Fields[fieldId];
			if (sPField == null)
			{
				throw new ArgumentException();
			}
			return GetValue(sPField, -1, bRaw: false);
		}
		set
		{
			SPField sPField = Fields[fieldId];
			if (sPField == null)
			{
				throw new ArgumentException();
			}
			SetValue(null, value, sPField, protectFields: true);
		}
	}

	public SPAttachmentCollection Attachments
	{
		get
		{
			if (m_Attachments != null)
			{
				return m_Attachments;
			}
			string pbstrUrlPrefix = null;
			object[,] objArrAttachments = null;
			uint pdwRowCount = 0u;
			bool flag = false;
			if (!HasExternalDataSource && ID != 0)
			{
				object value = GetValue("Attachments");
				if (value != null)
				{
					flag = value.ToString() != "0";
				}
				SPSecurity.SetListInHttpContext(HttpContext.Current, m_Items.List.InternalName);
				SPWeb web = Web;
				web.Request.GetAttachmentsInfo(web.Url, m_Items.List.InternalName, Convert.ToInt32(ID), flag, out pbstrUrlPrefix, out pdwRowCount, out var pvarAttachments);
				if (flag)
				{
					objArrAttachments = (object[,])pvarAttachments;
				}
			}
			m_Attachments = new SPAttachmentCollection(this, SPResourcePath.FromDecodedUrlUnsafe(pbstrUrlPrefix), pdwRowCount, objArrAttachments);
			return m_Attachments;
		}
	}

	[ClientCallable(Name = "AttachmentFiles")]
	internal SPAttachmentCollection_Client Attachments_Client
	{
		get
		{
			if (m_Attachments_Client == null)
			{
				m_Attachments_Client = new SPAttachmentCollection_Client(this);
			}
			return m_Attachments_Client;
		}
	}

	public string Name
	{
		get
		{
			if (m_iIndex == -1 || m_strNewBaseName != null)
			{
				return SPResourcePath.GetDecodedUrlOrDefault(m_strNewBaseName);
			}
			if (ListItems.List.BaseType == SPBaseType.DocumentLibrary || FileSystemObjectType == SPFileSystemObjectType.Folder)
			{
				return (string)GetValue("FileLeafRef");
			}
			object value = GetValue("ContentTypeId", bThrowException: false);
			if (value != null && ((SPContentTypeId)value).IsChildOf(SPBuiltInContentTypeId.Link))
			{
				SPFieldUrlValue sPFieldUrlValue = new SPFieldUrlValue((string)GetValue("URL", bThrowException: false));
				return sPFieldUrlValue.Description;
			}
			return Title;
		}
		internal set
		{
			m_strNewBaseName = SPResourcePath.FromDecodedUrlUnsafe(value);
		}
	}

	internal SPResourcePath LeafName
	{
		get
		{
			if (m_iIndex == -1 || m_strNewBaseName != null)
			{
				return m_strNewBaseName;
			}
			if (ListItems.List.BaseType == SPBaseType.DocumentLibrary || FileSystemObjectType == SPFileSystemObjectType.Folder)
			{
				string path = (string)GetValue("FileLeafRef");
				return SPResourcePath.FromDecodedUrl(path);
			}
			throw new InvalidOperationException("LeafName is not applicable");
		}
		set
		{
			m_strNewBaseName = value;
		}
	}

	[ClientCallableConstraint(Type = ClientCallableConstraintType.NotEmpty)]
	[ClientCallableConstraint(Type = ClientCallableConstraintType.NotNull)]
	[ClientCallableProperty(ExcludeFromDefaultRetrieve = true)]
	public string DisplayName
	{
		get
		{
			if (HasExternalDataSource)
			{
				return SPResource.GetString("NoTitle");
			}
			if (IsNew && !IsNewForWorkflow)
			{
				SPContext current = SPContext.Current;
				if (ParentList.BaseType == SPBaseType.Survey)
				{
					return SPResource.GetString("ToolBarMenuRespondToSurvey");
				}
				if (current != null && current.FormContext.IsNonDiscussionFolder)
				{
					return SPResource.GetString("ButtonTextNewFolder");
				}
				return SPResource.GetString("NewFormTitleNewItem");
			}
			if ((!ParentList.AllowContentTypes && ParentList.BaseType == SPBaseType.DocumentLibrary) || (ParentList.AllowContentTypes && (ContentTypeId.IsNonDiscussionFolder || ContentTypeId.IsChildOf(SPBuiltInContentTypeId.Document))))
			{
				string text = (string)GetValue("BaseName", bThrowException: false);
				if (!string.IsNullOrEmpty(text))
				{
					return SPHttpUtility.HtmlDecode(text);
				}
			}
			SPField fieldByInternalName = Fields.GetFieldByInternalName("Title", bThrowException: false);
			if (fieldByInternalName != null)
			{
				string fieldValueAsText = fieldByInternalName.GetFieldValueAsText(GetValue(fieldByInternalName, -1, bRaw: false));
				if (!string.IsNullOrEmpty(fieldValueAsText))
				{
					return fieldValueAsText;
				}
			}
			if (ParentList.AllowContentTypes)
			{
				if (ContentTypeId.IsChildOf(SPBuiltInContentTypeId.Link))
				{
					SPFieldUrlValue sPFieldUrlValue = new SPFieldUrlValue((string)GetValue("URL", bThrowException: false));
					if (!string.IsNullOrEmpty(sPFieldUrlValue.Description))
					{
						return sPFieldUrlValue.Description;
					}
					if (!string.IsNullOrEmpty(sPFieldUrlValue.Url))
					{
						return sPFieldUrlValue.Url;
					}
				}
				if (ContentTypeId.IsChildOf(SPBuiltInContentTypeId.Message))
				{
					Guid discussionTitleLookup = SPBuiltInFieldId.DiscussionTitleLookup;
					SPField sPField = Fields[discussionTitleLookup];
					string fieldValueAsText2 = sPField.GetFieldValueAsText(GetValue(sPField, -1, bRaw: false));
					if (!string.IsNullOrEmpty(fieldValueAsText2))
					{
						return fieldValueAsText2;
					}
				}
			}
			if (ParentList.BaseType == SPBaseType.Survey)
			{
				string text2 = null;
				SPContext current2 = SPContext.Current;
				if (current2 != null && current2.FormContext.FormMode == SPControlMode.Edit)
				{
					return SPResource.GetString("ToolBarMenuRespondToSurvey");
				}
				return SPResource.GetString("ViewResponseTitle", ID.ToString("N0", Web.Locale));
			}
			foreach (SPField field in Fields)
			{
				if (field.GetFieldBoolValue("TitleField"))
				{
					string fieldValueAsText3 = field.GetFieldValueAsText(GetValue(field, -1, bRaw: false));
					if (!string.IsNullOrEmpty(fieldValueAsText3))
					{
						if (field is SPFieldMultiLineText && fieldValueAsText3.Length > 255)
						{
							return fieldValueAsText3.Substring(0, 255);
						}
						return fieldValueAsText3;
					}
					break;
				}
			}
			return SPResource.GetString("NoTitle");
		}
	}

	[ClientCallable]
	public SPFile File
	{
		get
		{
			if (!m_fileInit)
			{
				if (ListItems.List.BaseType != SPBaseType.DocumentLibrary)
				{
					m_file = null;
				}
				else if (FileSystemObjectType != SPFileSystemObjectType.File)
				{
					m_file = null;
				}
				else
				{
					object value = GetValue("FileRef");
					if (value != null)
					{
						m_file = Web.GetFile(SPResourcePath.FromDecodedUrl(value.ToString()));
					}
				}
				if (m_file != null)
				{
					m_file.InitializeItem(this);
				}
				m_fileInit = true;
			}
			return m_file;
		}
	}

	[ClientCallable]
	public SPFolder Folder
	{
		get
		{
			if (!m_folderInit)
			{
				if (HasExternalDataSource || FileSystemObjectType != SPFileSystemObjectType.Folder)
				{
					m_folder = null;
				}
				else
				{
					m_folder = Web.GetFolder(SPResourcePath.FromDecodedUrl(GetValue("FileRef").ToString()));
				}
				if (m_folder != null)
				{
					m_folder.InitializeItem(this);
				}
				m_folderInit = true;
			}
			return m_folder;
		}
	}

	public Hashtable Properties
	{
		get
		{
			if (m_htProperties == null)
			{
				object obj = null;
				if (!HasExternalDataSource)
				{
					obj = GetValue("MetaInfo");
				}
				string bstrMetaInfo = ((obj != null) ? obj.ToString() : string.Empty);
				m_PropertyArray = m_Items.List.Lists.Web.Request.ParseMetaInfo(bstrMetaInfo);
				m_htProperties = SPUtility.HashtableFromArray(m_PropertyArray);
			}
			return m_htProperties;
		}
	}

	public bool ServerRedirected => ServerRedirectedUrl != null;

	[SuppressPoundPercentUnsafeRef(new string[] { "bf217e6e-5f10-48d3-8027-d90262c941c3" })]
	internal string ServerRedirectedUrl
	{
		get
		{
			if (ListItems.List.BaseType == SPBaseType.DocumentLibrary)
			{
				string strProgId = (string)this["ProgId"];
				if (!SPMountPointManager.IsFolderMountPoint(this))
				{
					return SPUtility.MapToServerFileRedirect(Web, Web.GetServerRelativeUrlFromUrl(Path, includeQueryString: true, canonicalizeUrl: false), strProgId, UniqueId, bForHtmlRender: false, -1);
				}
				if (SPMountPointManager.TryGetMountPointInfo(this, out var mountPointInfo))
				{
					if (mountPointInfo == null || !(mountPointInfo.ViewUrl != null))
					{
						return null;
					}
					return mountPointInfo.ViewUrl.ToString();
				}
			}
			return null;
		}
	}

	internal string SharedWithDetails
	{
		get
		{
			if (ListItems.List.BaseType == SPBaseType.DocumentLibrary && GetValue("SharedWithDetails", bThrowException: false) is string result)
			{
				return result;
			}
			return string.Empty;
		}
	}

	internal string LastSharedByUser
	{
		get
		{
			if (ListItems.List.BaseType == SPBaseType.DocumentLibrary && GetValue("LastSharedByUser", bThrowException: false) is string result)
			{
				return result;
			}
			return string.Empty;
		}
	}

	internal DateTime LastSharedByTime
	{
		get
		{
			if (ListItems.List.BaseType == SPBaseType.DocumentLibrary)
			{
				DateTime? dateTime = (DateTime)GetValue("LastSharedByTime", bThrowException: false);
				if (dateTime.HasValue)
				{
					return dateTime.Value;
				}
			}
			return DateTime.MinValue;
		}
	}

	[PoundPercentUnsafe(Message = "Use property LinkingUri instead", ID = "14f108b4-6a70-42ef-b30e-97111b474133")]
	internal string LinkingUrl => GetLinkingUrlInternal(encode: false);

	internal Uri LinkingUri
	{
		get
		{
			string linkingUrlInternal = GetLinkingUrlInternal(encode: true);
			if (string.IsNullOrEmpty(linkingUrlInternal))
			{
				return null;
			}
			return new Uri(linkingUrlInternal);
		}
	}

	public string ServerRedirectedPreviewUrl
	{
		get
		{
			try
			{
				if (ListItems.List.BaseType != SPBaseType.DocumentLibrary)
				{
					return string.Empty;
				}
				SPWOPIAction sPWOPIAction = SPWOPIAction.ImagePreview;
				if (!SPWOPIHost.IsWOPIEnabled(ListItems.List, sPWOPIAction))
				{
					return string.Empty;
				}
				return SPWOPIHost.TryGetFrameUrl(Web.Url, SPUrlUtility.CombineUrl(Web.ServerRelativeUrl, Url), UniqueId, ProgId, sPWOPIAction);
			}
			catch (Exception ex)
			{
				if (SPUtility.FIsFatalException(ex))
				{
					throw;
				}
				ULS.SendTraceTag(3549208u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.High, "Exception in ServerRedirectedPreviewUrl: {0}", ex);
				return string.Empty;
			}
		}
	}

	[ClientCallableProperty(Name = "ServerRedirectedEmbedUrl")]
	[PoundPercentUnsafe(ID = "d9922168-654f-4b3e-a296-4736a0e7dd75", Message = "Use ServerRedirectedEmbedUri instead")]
	public string ServerRedirectedEmbedUrl
	{
		get
		{
			try
			{
				if (ListItems.List.BaseType != SPBaseType.DocumentLibrary)
				{
					return string.Empty;
				}
				SPWOPIAction spWopiAction = SPWOPIAction.InteractivePreview;
				if (!SPWOPIHost.IsWOPIEnabled(ListItems.List, spWopiAction))
				{
					return string.Empty;
				}
				Uri uri = SPWOPIHost.TryGetFrameUri(Web.Url, SPResourcePath.Concat(Web.ServerRelativePath, Path), UniqueId, ProgId, SPWOPIAction.InteractivePreview);
				if (uri != null)
				{
					return uri.ToString();
				}
				return string.Empty;
			}
			catch (Exception ex)
			{
				if (SPUtility.FIsFatalException(ex))
				{
					throw;
				}
				ULS.SendTraceTag(3549209u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.High, "Exception in ServerRedirectedEmbedUrl: {0}", ex);
				return string.Empty;
			}
		}
	}

	[ClientCallableProperty(Name = "ServerRedirectedEmbedUri")]
	public Uri ServerRedirectedEmbedUri
	{
		get
		{
			string serverRedirectedEmbedUrl = ServerRedirectedEmbedUrl;
			if (!string.IsNullOrEmpty(serverRedirectedEmbedUrl))
			{
				return new Uri(serverRedirectedEmbedUrl);
			}
			return null;
		}
	}

	internal Uri DownloadUrl
	{
		get
		{
			if (m_downloadUrl == null && FileSystemObjectType == SPFileSystemObjectType.File)
			{
				string baseUrlPath = SPUtility.DetermineLayoutsUrl(Web, null, includeLCID: false, doNotInitWeb: true);
				UriBuilder uriBuilder = new UriBuilder(SPUrlUtility.CombineUrl(baseUrlPath, "download.aspx"));
				uriBuilder.Query = "UniqueId=" + UniqueId.ToString("N", CultureInfo.InvariantCulture);
				m_downloadUrl = uriBuilder.Uri;
			}
			return m_downloadUrl;
		}
	}

	[ClientCallableProperty(Name = "GetDlpPolicyTip", SetProperty = false)]
	[SuppressPoundPercentUnsafeRef(new string[] { "bf217e6e-5f10-48d3-8027-d90262c941c3" })]
	internal SPDlpPolicyTip DlpPolicyTip
	{
		get
		{
			using SPReliabilityMonitor sPReliabilityMonitor = new SPReliabilityMonitor($"SpUxGetDlpPolicyTip. CurrentLanguage:{CultureInfo.CurrentCulture.TwoLetterISOLanguageName}, CurrentUILanauage:{CultureInfo.CurrentUICulture.TwoLetterISOLanguageName}.", TaggingUtilities.ReserveTag(8982871u), TaggingUtilities.ReserveTag(8982872u), TaggingUtilities.ReserveTag(8982873u));
			try
			{
				if (!VariantConfiguration.IsExpFeatureToggleEnabled(SPContext.Current, ExpFeatureId.IPSiteLevelPolicy))
				{
					throw new NotImplementedException();
				}
				getDlpPolicyTipArgs[0] = SPPolicyTipListItemOperation.GetDLPPolicyTip;
				getDlpPolicyTipArgs[1] = CultureInfo.CurrentUICulture.TwoLetterISOLanguageName;
				CallPolicyInformationMethod(getDlpPolicyTipArgs);
				sPReliabilityMonitor.Success();
				return m_DlpPolicyTip;
			}
			catch (NotImplementedException ex)
			{
				sPReliabilityMonitor.ExpectedFailure(TaggingUtilities.ReserveTag(8982874u), ex);
				throw;
			}
			catch (SPException ex2)
			{
				sPReliabilityMonitor.UnexpectedFailure(TaggingUtilities.ReserveTag(8982875u), ex2);
				ULSEvent.eventWSS_SpUxGetPolicyTipError.Send(Web.Url, Url, ex2.Message, ex2.StackTrace);
				throw;
			}
			catch (Exception ex3)
			{
				sPReliabilityMonitor.UnexpectedFailure(TaggingUtilities.ReserveTag(8982876u), ex3);
				ULSEvent.eventWSS_SpUxGetPolicyTipError.Send(Web.Url, Url, ex3.Message, ex3.StackTrace);
				throw;
			}
		}
		set
		{
			m_DlpPolicyTip = value;
		}
	}

	internal SPPolicyTipUserActionResult OverridePolicyTipResult { get; set; }

	public string ProgId
	{
		get
		{
			if (ListItems.List.BaseType != SPBaseType.DocumentLibrary)
			{
				return string.Empty;
			}
			string text = (string)GetValue("HTML_x0020_File_x0020_Type", bThrowException: false);
			if (text != null)
			{
				return text;
			}
			return string.Empty;
		}
		set
		{
			if (ListItems.List.BaseType != SPBaseType.DocumentLibrary)
			{
				throw new InvalidOperationException(SPResource.GetString("CannotSetProgIdOnItemsInDocumentLibraries"));
			}
			if (FileSystemObjectType == SPFileSystemObjectType.File)
			{
				throw new InvalidOperationException(SPResource.GetString("CannotSetProgIdOnFiles"));
			}
			Properties["vti_progid"] = value;
			if (-1 == m_iIndex)
			{
				this["HTML_x0020_File_x0020_Type"] = value;
			}
		}
	}

	internal bool IsNew => m_bNewItem;

	internal bool IsNewForWorkflow
	{
		get
		{
			return m_bIsNewForWorkflow;
		}
		set
		{
			m_bIsNewForWorkflow = value;
		}
	}

	[SubsetCallableExcludeMember(SubsetCallableExcludeMemberType.UnsupportedSPType)]
	internal bool UnrestrictedUpdate
	{
		get
		{
			if (!m_bUnrestrictedUpdate)
			{
				m_bUnrestrictedUpdate = ParentList.UnrestrictedUpdate;
			}
			return m_bUnrestrictedUpdate;
		}
		set
		{
			m_bUnrestrictedUpdate = value;
		}
	}

	internal int Index => m_iIndex;

	[ClientCallable(RequiredRight = ResourceRight.SignInAnonymousUserOrDefault)]
	[ClientCallableConstraint(Type = ClientCallableConstraintType.NotNull)]
	public SPListItemVersionCollection Versions
	{
		get
		{
			if (m_ItemVersions == null)
			{
				CheckPermissions(SPBasePermissions.ViewVersions);
				m_ItemVersions = new SPListItemVersionCollection(Web, this);
			}
			return m_ItemVersions;
		}
	}

	public bool HasPublishedVersion
	{
		get
		{
			if (m_HasPublishVersionInited)
			{
				return m_HasPublishVersion;
			}
			m_HasPublishVersion = false;
			if (!IsNew)
			{
				if (Level == SPFileLevel.Published)
				{
					m_HasPublishVersion = true;
				}
				else
				{
					using (new SPSecurityOnOperationScope(SPSecurity.SPOperationCode.ReadOnlyOpenPermissionCheck, this))
					{
						using SPSqlCommand sPSqlCommand = SPStoredProceduresContent.proc_HasCurrentPublishVersion(Web.Site.ID, ParentList.ID, ID);
						Web.Site.SqlSession.ExecuteNonQuery(sPSqlCommand);
						if (sPSqlCommand.ReturnValue == 1)
						{
							m_HasPublishVersion = true;
						}
					}
				}
			}
			m_HasPublishVersionInited = true;
			return m_HasPublishVersion;
		}
	}

	[ClientCallableConstraint(FixedId = "filetype", Type = ClientCallableConstraintType.Custom, Value = "It MUST be either FileSystemObjectType.File or FileSystemObjectType.Folder")]
	[ClientCallableProperty(SetProperty = false)]
	public SPFileSystemObjectType FileSystemObjectType
	{
		get
		{
			if (m_fsoType == SPFileSystemObjectType.Invalid)
			{
				if (HasExternalDataSource)
				{
					m_fsoType = SPFileSystemObjectType.File;
				}
				else
				{
					m_fsoType = (SPFileSystemObjectType)Convert.ToInt32(GetValue("FSObjType", bThrowException: false), CultureInfo.InvariantCulture);
				}
			}
			return m_fsoType;
		}
		set
		{
			if (m_iIndex != -1)
			{
				throw new ArgumentException();
			}
			m_fsoType = value;
		}
	}

	public SPFileSystemObjectType SortType
	{
		get
		{
			if (m_fsoSortType == SPFileSystemObjectType.Invalid)
			{
				string text = GetValue(SPBuiltInFieldId.SortBehavior, bThrowException: false) as string;
				if (!string.IsNullOrEmpty(text))
				{
					string lookupValue = new SPFieldLookupValue(text).LookupValue;
					m_fsoSortType = (SPFileSystemObjectType)Convert.ToInt32(lookupValue, CultureInfo.InvariantCulture);
				}
			}
			return m_fsoSortType;
		}
		set
		{
			if (m_iIndex != -1)
			{
				throw new InvalidOperationException(SPResource.GetString("CannotSetSortTypeOnAnExistingItem"));
			}
			if (value == SPFileSystemObjectType.Folder)
			{
				throw new ArgumentException(SPResource.GetString("CannotSetSortTypeToFolder"));
			}
			m_fsoSortType = value;
		}
	}

	[SubsetCallableExcludeMember(SubsetCallableExcludeMemberType.UnsupportedSPType)]
	[SuppressPoundPercentUnsafeRef(new string[] { "bf217e6e-5f10-48d3-8027-d90262c941c3" })]
	public SPAudit Audit
	{
		get
		{
			if (HasExternalDataSource)
			{
				SPExternalList.ThrowNotSupportedExceptionForProperty("Audit", fInPropertyGetter: true, GetType());
			}
			if (m_Audit == null)
			{
				m_Audit = new SPAudit(Web, (Web.ServerRelativeUrl == "/") ? ("/" + Url) : (Web.ServerRelativeUrl + "/" + Url), (ListItems.List.BaseType == SPBaseType.DocumentLibrary) ? SPAuditItemType.Document : SPAuditItemType.ListItem, this);
			}
			return m_Audit;
		}
	}

	internal bool IsItemFromContext
	{
		get
		{
			return m_IsItemFromContext;
		}
		set
		{
			m_IsItemFromContext = value;
		}
	}

	[SuppressPoundPercentUnsafeRef(new string[] { "fb551de2-6edc-4f36-a180-137ebc8cb031" })]
	public override Dictionary<string, object> ClientFormItemData
	{
		get
		{
			if (m_itemData == null)
			{
				m_itemData = new Dictionary<string, object>();
				m_itemData["Id"] = ID;
				m_itemData["FsObjType"] = FileSystemObjectType;
				m_itemData["ExternalListItem"] = HasExternalDataSource;
				m_itemData["Url"] = GetValue("FileRef", bThrowException: false);
				if (File != null)
				{
					m_itemData["FileSize"] = File.Length;
					m_itemData["FileIcon"] = File.IconUrl;
				}
				if (!IsNew)
				{
					m_itemData["EffectiveBasePermissionsLow"] = EffectiveBasePermissions_Client.Low;
					m_itemData["EffectiveBasePermissionsHigh"] = EffectiveBasePermissions_Client.High;
				}
			}
			return m_itemData;
		}
	}

	internal bool NoExecute
	{
		get
		{
			bool result = false;
			if (FileSystemObjectType == SPFileSystemObjectType.File && ParentList.Fields.GetFieldByInternalName("NoExecute", bThrowException: false) != null)
			{
				string text = GetValue("NoExecute", bThrowException: false) as string;
				result = text == "1";
			}
			return result;
		}
	}

	internal bool IsItemDirty => m_bDirtyItem;

	public SPWorkflowCollection Workflows
	{
		get
		{
			if (m_workflows == null)
			{
				m_workflows = SPGlobal.WorkflowManager.GetItemWorkflows(this, null);
			}
			return m_workflows;
		}
	}

	public SPWorkflowTaskCollection Tasks => SPGlobal.WorkflowManager.GetItemTasks(this, null);

	internal bool DirtyListWorkflowAssociatons
	{
		get
		{
			if (ParentList.WorkflowsAssociated)
			{
				return ParentList.WorkflowAssociations.IsDirty;
			}
			return false;
		}
	}

	internal bool DirtyContentTypeWorkflowAssociatons
	{
		get
		{
			if (ParentList.WorkflowsAssociated && ContentTypeId.Length > 0)
			{
				return ContentType?.WorkflowAssociations.IsDirty ?? false;
			}
			return false;
		}
	}

	internal bool DirtyWorkflows
	{
		get
		{
			if (ParentList.WorkflowsAssociated)
			{
				if (m_workflows != null)
				{
					return m_workflows.IsDirty;
				}
				return true;
			}
			return false;
		}
	}

	public string CopySource
	{
		get
		{
			if (HasExternalDataSource)
			{
				return null;
			}
			return (string)this["_CopySource"];
		}
	}

	[ClientCallableProperty(ExcludeFromDefaultRetrieve = true)]
	public override bool HasUniqueRoleAssignments
	{
		get
		{
			if (IsNew)
			{
				return false;
			}
			return base.HasUniqueRoleAssignments;
		}
	}

	public override SPBasePermissions EffectiveBasePermissions
	{
		get
		{
			if (IsNew)
			{
				throw new InvalidOperationException();
			}
			if (!m_EffectivePermMaskCalculated)
			{
				SPBasePermissions permIn = SPBasePermissions.FullMask;
				if (ParentList != null && ParentList.HasExternalDataSource)
				{
					permIn = ParentList.EffectiveBasePermissions;
				}
				else
				{
					string text = GetValue("PermMask", bThrowException: false) as string;
					if (!string.IsNullOrEmpty(text) && text.Length > 2)
					{
						text = text.Remove(0, 2);
						permIn = (SPBasePermissions)ulong.Parse(text, NumberStyles.HexNumber, CultureInfo.InvariantCulture);
					}
				}
				CalculateEffectivePermMask(permIn);
				m_EffectivePermMaskCalculated = true;
			}
			return m_EffectivePermMask | SPSecurity.PermissionsAdded.Permissions;
		}
	}

	public SPBasePermissions EffectiveBasePermissionsForUI
	{
		get
		{
			if (!ParentList.ReadOnlyUI)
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

	public override SPSecurableObject FirstUniqueAncestorSecurableObject
	{
		get
		{
			InitSecurity();
			if (RoleAssignments.Id == ParentList.RoleAssignments.Id)
			{
				return ParentList.FirstUniqueAncestorSecurableObject;
			}
			if (HasUniqueRoleAssignments)
			{
				return this;
			}
			return Web.GetFolder(m_strPermUrl).Item;
		}
	}

	[SubsetCallableExcludeMember(SubsetCallableExcludeMemberType.UnsupportedSPType)]
	public override SPReusableAcl ReusableAcl => GetReusableAcl(requirePermissionCheck: true, useCache: false);

	[ClientCallableProperty(Name = "Client_Title", ExcludeFromDefaultRetrieve = true)]
	public string Title
	{
		get
		{
			object obj = null;
			if (!HasExternalDataSource)
			{
				obj = GetValue("Title", bThrowIfValueMissing: true, bThrowIfFieldMissing: false);
			}
			if (obj == null)
			{
				return string.Empty;
			}
			return (string)obj;
		}
	}

	[PoundPercentUnsafe(ID = "bf217e6e-5f10-48d3-8027-d90262c941c3")]
	public string Url => SPResourcePath.GetDecodedUrlOrDefault(Path);

	public SPResourcePath Path
	{
		get
		{
			object obj = null;
			if (!HasExternalDataSource)
			{
				obj = GetValue("FileRef");
			}
			if (obj == null)
			{
				return SPResourcePath.EmptyPath;
			}
			return Web.GetWebRelativeUrlFromUrl(SPResourcePath.FromDecodedUrl(obj.ToString()), includeQueryString: true, canonicalizeUrl: false);
		}
	}

	public SPFileLevel Level
	{
		get
		{
			if (HasExternalDataSource)
			{
				return SPFileLevel.Published;
			}
			int num = (int)this["_Level"];
			return (SPFileLevel)num;
		}
	}

	public SPContentTypeId ContentTypeId
	{
		get
		{
			if (ParentList.AllowContentTypes)
			{
				object obj = null;
				try
				{
					obj = GetValue("ContentTypeId");
				}
				catch (ArgumentException)
				{
				}
				if (obj == null)
				{
					return SPContentTypeId.Empty;
				}
				return (SPContentTypeId)obj;
			}
			return SPContentTypeId.Empty;
		}
	}

	[ClientCallable]
	public SPContentType ContentType => ParentList.ContentTypes[ContentTypeId];

	[ClientCallableProperty(IsBeta = true, ExcludeFromDefaultRetrieve = true, ClientLibraryTargets = ClientLibraryTargets.RESTful, Name = "LikedByInformation")]
	internal LikedByInformation LikedByInformation_Client
	{
		get
		{
			if (SPKillSwitch.IsActivated(LikedByClientKSId, "04/17/2018", "LikedByInformation"))
			{
				ULS.SendTraceTag(36844556u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "ListItem.LikedByInformation_Client: Kill switch is active, returning null.");
				return null;
			}
			using SPReliabilityMonitor sPReliabilityMonitor = new SPReliabilityMonitor("LikedByInformation_Client", TaggingUtilities.ReserveTag(36844557u), TaggingUtilities.ReserveTag(36844558u), TaggingUtilities.ReserveTag(36844559u), SPComponentId.SharePoint, SPFeatureId.SharePoint_SitePage, SPOperationId.SharePoint_SitePage_LikedByInformation);
			try
			{
				RESTfulQuery query = ((RESTfulOperationContext.Current != null) ? RESTfulOperationContext.Current.Query : null);
				SPLikeableListItem sPLikeableListItem = new SPLikeableListItem(this);
				LikedByQuery likedByQuery = new LikedByQuery(query);
				likedByQuery.User = ((Web != null) ? Web.CurrentUser : null);
				LikedByQueryResult likedBy = sPLikeableListItem.GetLikedBy(likedByQuery);
				sPReliabilityMonitor.Success();
				return new LikedByInformation(sPLikeableListItem, likedBy);
			}
			catch (Exception ex)
			{
				sPReliabilityMonitor.UnexpectedFailure(ex);
				throw;
			}
		}
	}

	internal int CommentFlags
	{
		get
		{
			int result = 0;
			if (ParentList.Fields.GetFieldById(SPBuiltInFieldId._CommentFlags, bThrowException: false) != null)
			{
				try
				{
					string s = GetValue(SPBuiltInFieldId._CommentFlags, bThrowException: false) as string;
					if (!int.TryParse(s, out result))
					{
						ULS.SendTraceTag(24654276u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "ListItem.CommentFlags: Couldn't parse the comment flags.");
					}
				}
				catch (Exception ex)
				{
					ULS.SendTraceTag(34669848u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.High, "ListItem.CommentFlags: Couldn't parse the count. Exception {0}", ex);
				}
			}
			return result;
		}
	}

	internal int CommentCount
	{
		get
		{
			int result = 0;
			if (ParentList.Fields.GetFieldById(SPBuiltInFieldId._CommentCount, bThrowException: false) != null)
			{
				try
				{
					string s = GetValue(SPBuiltInFieldId._CommentCount, bThrowException: false) as string;
					if (!int.TryParse(s, out result))
					{
						ULS.SendTraceTag(24654277u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "ListItem.CommentCount: Couldn't parse the comment count.");
					}
				}
				catch (Exception ex)
				{
					ULS.SendTraceTag(34669849u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.High, "ListItem.CommentCount: Couldn't parse the comment count. Exception {0}", ex);
				}
			}
			return result;
		}
	}

	internal int LikeCount
	{
		get
		{
			int result = 0;
			if (ParentList.Fields.GetFieldById(SPBuiltInFieldId._LikeCount, bThrowException: false) != null)
			{
				try
				{
					string s = GetValue(SPBuiltInFieldId._LikeCount, bThrowException: false) as string;
					if (!int.TryParse(s, out result))
					{
						ULS.SendTraceTag(24654278u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "ListItem.LikeCount: Couldn't parse the like count.");
					}
				}
				catch (Exception ex)
				{
					ULS.SendTraceTag(34669850u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.High, "ListItem.LikeCount: Couldn't parse the count. Exception {0}", ex);
				}
			}
			return result;
		}
	}

	[ClientCallableProperty(IsBeta = true, ExcludeFromDefaultRetrieve = true)]
	public bool CommentsDisabled
	{
		get
		{
			if (!ParentList.CommentsSupported)
			{
				return true;
			}
			if (!commentsDisabled.HasValue)
			{
				using ISPCommentStorage iSPCommentStorage = SPCommentStorageFactory.GetCommentStorage(this);
				commentsDisabled = iSPCommentStorage.GetCommentsDisabled(this);
			}
			return commentsDisabled.Value;
		}
	}

	[ClientCallableProperty(IsBeta = true, ExcludeFromDefaultRetrieve = true)]
	internal SPCommentsDisabledScope CommentsDisabledScope
	{
		get
		{
			if (!ParentList.CommentsSupported)
			{
				return SPCommentsDisabledScope.Item;
			}
			if (!commentsDisabledScope.HasValue)
			{
				commentsDisabledScope = Web.CommentsOnSitePagesDisabledScope;
				SPCommentsDisabledScope? sPCommentsDisabledScope = commentsDisabledScope;
				if (sPCommentsDisabledScope.GetValueOrDefault() == SPCommentsDisabledScope.None && sPCommentsDisabledScope.HasValue && CommentsDisabled)
				{
					commentsDisabledScope = SPCommentsDisabledScope.Item;
				}
			}
			return commentsDisabledScope.Value;
		}
	}

	public bool EffectiveCommentsDisabled
	{
		get
		{
			if (!CommentsDisabled)
			{
				return Web.EffectiveCommentsOnSitePagesDisabled;
			}
			return true;
		}
	}

	public bool MissingRequiredFields
	{
		get
		{
			SPFieldCollection fields = ParentList.Fields;
			if (ParentList.AllowContentTypes)
			{
				SPContentType contentType = ContentType;
				if (contentType != null)
				{
					foreach (SPFieldLink fieldLink in contentType.FieldLinks)
					{
						if (fieldLink.Required && fieldLink.Name != "FileLeafRef")
						{
							SPField field = fields.GetField(fieldLink.Name, bThrowException: false);
							if (field != null && field.CanBeDisplayedInEditForm && !FieldHasValue(fieldLink.Name, field))
							{
								return true;
							}
						}
					}
				}
			}
			else
			{
				foreach (SPField item in fields)
				{
					if (item.Required && item.CanBeDisplayedInEditForm && !FieldHasValue(item.InternalName, item))
					{
						return true;
					}
				}
			}
			return false;
		}
	}

	internal bool WorkflowFinalize
	{
		get
		{
			return m_bWorkflowFinalize;
		}
		set
		{
			m_bWorkflowFinalize = value;
		}
	}

	[ClientCallableConstraint(Type = ClientCallableConstraintType.NotNull)]
	[ClientCallableProperty(Name = "Properties", ExcludeFromDefaultRetrieve = true)]
	internal SPPropertyValues Properties_Client
	{
		get
		{
			ThrowIfNullProperties();
			if (m_allProps == null)
			{
				m_allProps = new SPListItemPropertyValues(this);
			}
			return m_allProps;
		}
	}

	internal bool IrmEnabled
	{
		get
		{
			if (!m_irmEnabled.HasValue)
			{
				Guid tenantId = Guid.Empty;
				if (Web.Site.SiteSubscription != null)
				{
					tenantId = Web.Site.SiteSubscription.Id.Id;
				}
				object obj = null;
				m_irmEnabled = (obj = Properties["vti_irm_IrmEnabled"]) != null && obj is int && (int)obj == 2 && SPInformationRightsManagementFileSettings.IsFlightingEnabledForUser(tenantId);
			}
			return m_irmEnabled.Value;
		}
	}

	internal bool IrmEnabledByPolicy
	{
		get
		{
			if (!m_irmEnabledByPolicy.HasValue)
			{
				Guid tenantId = Guid.Empty;
				if (Web.Site.SiteSubscription != null)
				{
					tenantId = Web.Site.SiteSubscription.Id.Id;
				}
				object obj = null;
				m_irmEnabledByPolicy = (obj = Properties["vti_irm_dlp_IrmEnabled"]) != null && obj is int && (int)obj == 2 && SPInformationRightsManagementFileSettings.IsFlightingEnabledForPolicy(tenantId);
			}
			return m_irmEnabledByPolicy.Value;
		}
	}

	internal bool EffectiveIndividualIrmEnabled
	{
		get
		{
			string extension = System.IO.Path.GetExtension(LeafName.DecodedUrl);
			SPFileExtensionsCollection sPFileExtensionsCollection = null;
			if (string.IsNullOrEmpty(extension) || (sPFileExtensionsCollection = SPInformationRightsManagementSettingsCommon.GetSupportedFileExtensionCollection()) == null || !sPFileExtensionsCollection.ContainExtension(extension))
			{
				return false;
			}
			if (!IrmEnabled && !IrmEnabledByPolicy)
			{
				return false;
			}
			if (!SPIrmSettingsHelper.IsSiteSubscriptionIrmEnabled(ParentList.ParentWeb))
			{
				return false;
			}
			return true;
		}
	}

	internal bool DocumentAccessExpireEnabled
	{
		get
		{
			string key = (IrmEnabledByPolicy ? "vti_irm_dlp_IrmOffline" : "vti_irm_IrmOffline");
			object obj = Properties[key];
			if (obj != null && obj is int)
			{
				return (int)obj == 2;
			}
			return false;
		}
	}

	internal int DocumentAccessExpireDays
	{
		get
		{
			string key = (IrmEnabledByPolicy ? "vti_irm_dlp_IrmOfflineDays" : "vti_irm_IrmOfflineDays");
			object obj = Properties[key];
			if (obj != null && obj is int)
			{
				return (int)obj;
			}
			return 0;
		}
	}

	internal SPListItem(SPListItemCollection items, int iIndex)
	{
		m_Items = items;
		m_ItemsFallback = null;
		m_uiItemsUpdateVersion = items.UpdateVersion;
		m_iIndex = iIndex;
		m_fsoType = SPFileSystemObjectType.Invalid;
		if (!SPContext.RenderingFromCurrentMetainfo || !SPContext.GettingItemFromCurrentContextItem)
		{
			InitItemID();
		}
	}

	internal SPListItem(SPListItemCollection items, int iIndex, int ID)
	{
		m_Items = items;
		m_ItemsFallback = null;
		m_uiItemsUpdateVersion = items.UpdateVersion;
		m_iIndex = iIndex;
		m_fsoType = SPFileSystemObjectType.Invalid;
		m_ID = ID;
	}

	[PoundPercentUnsafe(Message = "Use SPListItem(SPListItemCollection items,\r\n                            SPResourcePath folderUrl,\r\n                            SPFileSystemObjectType underlyingObjectType,\r\n                            SPResourcePath leafName) instead", ID = "02291f7e-58ab-44a8-a20f-a11330538eff")]
	internal SPListItem(SPListItemCollection items, string folderUrl, SPFileSystemObjectType underlyingObjectType, string leafName)
	{
		if (underlyingObjectType != SPFileSystemObjectType.File && underlyingObjectType != SPFileSystemObjectType.Folder)
		{
			throw new ArgumentOutOfRangeException("underlyingObjectType");
		}
		if (!string.IsNullOrEmpty(folderUrl))
		{
			folderUrl = Microsoft.SharePoint.WebPartPages.Utility.CanonicalizeFullOrRelativeUrl(folderUrl, includeQueryString: false);
		}
		if (!string.IsNullOrEmpty(leafName))
		{
			leafName = Microsoft.SharePoint.WebPartPages.Utility.CanonicalizeFullOrRelativeUrl(leafName, includeQueryString: false);
		}
		SPListItemConstructorInternal(items, SPResourcePath.FromDecodedUrl(folderUrl), underlyingObjectType, SPResourcePath.FromDecodedUrl(leafName));
	}

	internal SPListItem(SPListItemCollection items, SPResourcePath folderUrl, SPFileSystemObjectType underlyingObjectType, SPResourcePath leafName)
	{
		SPListItemConstructorInternal(items, folderUrl, underlyingObjectType, leafName);
	}

	private void SPListItemConstructorInternal(SPListItemCollection items, SPResourcePath folderUrl, SPFileSystemObjectType underlyingObjectType, SPResourcePath leafName)
	{
		if (underlyingObjectType != SPFileSystemObjectType.File && underlyingObjectType != SPFileSystemObjectType.Folder)
		{
			throw new ArgumentOutOfRangeException("underlyingObjectType");
		}
		m_Items = items;
		m_ItemsFallback = null;
		m_uiItemsUpdateVersion = items.UpdateVersion;
		m_iIndex = -1;
		m_strNewFolderName = folderUrl;
		m_fsoType = underlyingObjectType;
		m_strNewBaseName = leafName;
		m_bNewItem = true;
	}

	internal SPListItem(SPListItemCollection items, object[] entityRow, Dictionary<string, int> columnMap, int iIndex)
	{
		m_Items = items;
		m_entityRow = entityRow;
		m_columnMap = columnMap;
		int num = columnMap["BdcIdentity"];
		m_bdcid = (string)entityRow[num];
		m_ItemsFallback = null;
		m_iIndex = iIndex;
	}

	internal SPListItem(SPListItemCollection items, string bdcid, int iIndex)
	{
		m_Items = items;
		m_ItemsFallback = null;
		m_bdcid = bdcid;
		m_iIndex = iIndex;
	}

	internal SPListItem(SPListItemCollection items, IEntityInstance entityInstance, int iIndex)
	{
		m_Items = items;
		m_ItemsFallback = null;
		IEntity entity = entityInstance.Entity;
		if (entity == null)
		{
			throw new InvalidOperationException("EntityInstance not associated with any Entity");
		}
		SPListDataSource dataSource = items.List.DataSource;
		if (((IMetadataStruct)entity).Name != dataSource.EntityName || ((IDataClass)entity).Namespace != dataSource.EntityNamespace)
		{
			throw new InvalidOperationException("entityInstance does not belong to this list");
		}
		InitializeEntityRowAndColumnMapFromEntityInstance(entityInstance);
		if (m_columnMap == null || m_entityRow == null)
		{
			ULS.SendTraceTag(1071235u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.High, "entityInstance is invalid. ColumnMap and EntityRow is not initializaed");
			throw new InvalidOperationException("entityInstance is invalid.");
		}
		int num = m_columnMap["BdcIdentity"];
		m_bdcid = m_entityRow[num] as string;
		m_iIndex = iIndex;
	}

	[ClientCallable]
	public override void ResetRoleInheritance()
	{
		SPSharingByLinkHelper.RemoveAllLinksIfExists(this, removeCompanyLinks: true);
		base.ResetRoleInheritance();
	}

	[ClientCallable]
	public override void BreakRoleInheritance(bool copyRoleAssignments, bool clearSubscopes)
	{
		bool dontCopyLimitedPerms = copyRoleAssignments && FileSystemObjectType == SPFileSystemObjectType.File;
		SecurableObjectImpl.BreakRoleInheritance(copyRoleAssignments, clearSubscopes, dontCopyLimitedPerms);
	}

	private void InitItemID()
	{
		m_ID = GetItemID();
	}

	private int GetItemID()
	{
		if (HasExternalDataSource)
		{
			return 0;
		}
		try
		{
			return Convert.ToInt32(GetValue("ID", bThrowException: false), CultureInfo.InvariantCulture);
		}
		catch (ArgumentException)
		{
			return 0;
		}
		catch (FormatException)
		{
			return 0;
		}
	}

	[ClientCallable(RequiredRight = ResourceRight.DefaultExceptAnonymous)]
	public SPChangeCollection GetChanges([ClientCallableConstraint(Type = ClientCallableConstraintType.NotNull)] SPChangeQuery query)
	{
		uint startTag;
		uint successTag;
		uint tag;
		uint unexpectedFailureTag;
		if (RESTfulOperationContext.Current != null)
		{
			startTag = TaggingUtilities.ReserveTag(19232929u);
			successTag = TaggingUtilities.ReserveTag(19232930u);
			tag = TaggingUtilities.ReserveTag(19232931u);
			unexpectedFailureTag = TaggingUtilities.ReserveTag(19232960u);
		}
		else
		{
			startTag = TaggingUtilities.ReserveTag(19232961u);
			successTag = TaggingUtilities.ReserveTag(19232962u);
			tag = TaggingUtilities.ReserveTag(19232963u);
			unexpectedFailureTag = TaggingUtilities.ReserveTag(19232964u);
		}
		using SPReliabilityMonitor sPReliabilityMonitor = new SPReliabilityMonitor("SPListItemGetChanges", startTag, successTag, unexpectedFailureTag);
		try
		{
			if (DoesUserHavePermissions(SPBasePermissions.OpenItems))
			{
				query.ItemId = ID;
				query.ListItem = this;
				SPChangeCollection sPChangeCollection = new SPChangeCollection(ParentList, query);
				sPChangeCollection.RequireSecurityTrim = true;
				query.ItemId = 0;
				sPReliabilityMonitor.Success();
				return sPChangeCollection;
			}
			throw new UnauthorizedAccessException();
		}
		catch (UnauthorizedAccessException ex)
		{
			sPReliabilityMonitor.ExpectedFailure(tag, ex);
			throw;
		}
		catch (Exception ex2)
		{
			sPReliabilityMonitor.UnexpectedFailure(ex2);
			throw;
		}
	}

	public void SetAccessRestriction(bool restrictAccess)
	{
		Web.Request.SetListItemAccessRestriction(Web.Url, m_Items.List.InternalName, Convert.ToInt32(ID), restrictAccess);
		DirtyItem();
	}

	private bool IsMediaTAAppIdentity()
	{
		bool result = false;
		if (SPAppRequestContext.Current != null)
		{
			string clientId = SPAppRequestContext.Current.ClientId;
			if (!string.IsNullOrWhiteSpace(clientId) && clientId.Equals("944f0bd1-117b-4b1c-af26-804ed95e767e", StringComparison.OrdinalIgnoreCase))
			{
				result = true;
			}
			else
			{
				ULS.SendTraceTag(24147936u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.High, "The app appId={0} is not allowed to call this API", string.IsNullOrWhiteSpace(clientId) ? Guid.Empty.ToString() : clientId);
			}
		}
		else
		{
			ULS.SendTraceTag(24147937u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Unexpected, "No app request is present.");
		}
		return result;
	}

	internal void SetComplianceTagWithMetaInfo(string complianceTag, bool blockDelete, bool blockEdit, DateTime complianceTagWrittenTime, string userEmailAddress)
	{
		if (!Web.CurrentUser.IsSiteAdmin)
		{
			throw new UnauthorizedAccessException();
		}
		int num = 0;
		if (blockDelete)
		{
			num |= 1;
		}
		if (blockEdit)
		{
			num |= 4;
		}
		SetComplianceTagWithMetaInfo(complianceTag, num, complianceTagWrittenTime, userEmailAddress);
	}

	internal void SetComplianceTag(string complianceTag, int complianceFlags, DateTime complianceTagWrittenTime, string userEmailAddress)
	{
		if (!IsMediaTAAppIdentity())
		{
			throw new UnauthorizedAccessException();
		}
		if (!(complianceTagWrittenTime <= ComplianceInfo.ComplianceTagWrittenTime) || !ComplianceInfo.TagPolicyExplicit)
		{
			SetComplianceTagWithMetaInfo(complianceTag, complianceFlags, complianceTagWrittenTime, userEmailAddress);
		}
	}

	private void SetComplianceTagWithMetaInfo(string complianceTag, int complianceFlags, DateTime complianceTagWrittenTime, string userEmailAddress)
	{
		int complianceTagUserId = 0;
		if (!string.IsNullOrWhiteSpace(userEmailAddress))
		{
			SPPrincipalInfo sPPrincipalInfo = SPUtility.ResolvePrincipal(Web, userEmailAddress, SPPrincipalType.All, SPPrincipalSource.All, null, inputIsEmailOnly: false);
			if (sPPrincipalInfo == null)
			{
				ULS.SendTraceTag(24147938u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Unexpected, "The email addresss {0} can't be resolved", userEmailAddress);
			}
			if (sPPrincipalInfo != null)
			{
				SPUser sPUser = Web.EnsureUser(sPPrincipalInfo.LoginName);
				complianceTagUserId = sPUser.ID;
			}
		}
		int num = 0;
		int num2 = 0;
		if ((complianceFlags & 1) == 1)
		{
			num |= 1;
		}
		else
		{
			num2 |= 1;
		}
		if ((complianceFlags & 4) == 4)
		{
			num |= 4;
		}
		else
		{
			num2 |= 4;
		}
		SetListItemComplianceTag(complianceTag, num, num2, complianceTagWrittenTime, complianceTagUserId);
	}

	internal void SetComplianceTag(string complianceTag, bool isTagPolicyHold, bool isTagPolicyRecord, bool isEventBasedTag)
	{
		int num = 0;
		int num2 = 0;
		if (isTagPolicyHold || isEventBasedTag)
		{
			num |= 1;
		}
		else
		{
			num2 |= 1;
		}
		if (isTagPolicyRecord)
		{
			num |= 4;
		}
		else
		{
			num2 |= 4;
		}
		SetListItemComplianceTag(complianceTag, num, num2);
	}

	internal void SetComplianceTagWithHold(string complianceTag)
	{
		SetListItemComplianceTag(complianceTag, 1, 4);
	}

	internal void SetComplianceTagWithRecord(string complianceTag)
	{
		SetListItemComplianceTag(complianceTag, 5, 0);
	}

	internal void SetComplianceTagWithNoHold(string complianceTag)
	{
		SetListItemComplianceTag(complianceTag, 0, 5);
	}

	internal void SetListItemComplianceTag(string complianceTag, int complianceFlagsToSet, int complianceFlagsToClear, DateTime? complianceTagWrittenTime = null, int complianceTagUserId = 0, bool bkeepoldcomplianceTag = false)
	{
		if (string.IsNullOrEmpty(complianceTag) && (complianceFlagsToSet & 1) == 1)
		{
			string text = "When complianceTag is NULL, The complianceflags cannot have TagPolicyHold bit.";
			ULS.SendTraceTag(18715273u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.High, text);
			throw new NotSupportedException(text);
		}
		if (!string.IsNullOrEmpty(complianceTag) && !bkeepoldcomplianceTag && ((complianceFlagsToSet & 1) == 1 || (complianceFlagsToClear & 1) == 1))
		{
			complianceFlagsToSet |= 2;
			complianceFlagsToClear &= -3;
			complianceFlagsToClear = complianceFlagsToClear | 8 | 0x10;
			if (FileSystemObjectType == SPFileSystemObjectType.Folder)
			{
				complianceFlagsToSet |= 0x40;
				complianceFlagsToClear &= -65;
			}
			else
			{
				complianceFlagsToClear |= 0x40;
				complianceFlagsToSet &= -65;
			}
		}
		else if (string.IsNullOrEmpty(complianceTag) && (complianceFlagsToClear & 1) == 1)
		{
			complianceFlagsToClear = complianceFlagsToClear | 2 | 4 | 0x40 | 8 | 0x10;
		}
		SetListItemComplianceTagInternal(complianceTag, complianceFlagsToSet, complianceTagUserId, (!complianceTagWrittenTime.HasValue) ? DateTime.MinValue : complianceTagWrittenTime.Value, complianceFlagsToClear, bkeepoldcomplianceTag, bSynctoChildren: true);
	}

	[SuppressPoundPercentUnsafeRef(new string[] { "4bfb69d4-33a9-4a8d-881d-2fdbffbb0634" })]
	internal void SetListItemComplianceTagInternal(string complianceTag, int complianceFlagsToSet, int ComplianceTagUserId, DateTime ComplianceTagWrittenTime, int complianceFlagsToClear, bool bkeepoldcomplianceTag = false, bool bSynctoChildren = false)
	{
		SPFolder sPFolder = null;
		sPFolder = Folder;
		SPFile sPFile = null;
		sPFile = File;
		uint startTag;
		uint successTag;
		uint unexpectedFailureTag;
		string scenarioName;
		if (sPFolder != null)
		{
			startTag = TaggingUtilities.ReserveTag(36741527u);
			successTag = TaggingUtilities.ReserveTag(36741528u);
			unexpectedFailureTag = TaggingUtilities.ReserveTag(36741529u);
			scenarioName = "SPFolderListItemChangeComplianceTag";
		}
		else if (sPFile != null)
		{
			startTag = TaggingUtilities.ReserveTag(21291277u);
			successTag = TaggingUtilities.ReserveTag(21291278u);
			unexpectedFailureTag = TaggingUtilities.ReserveTag(21291279u);
			scenarioName = "SPListItemChangeComplianceTag";
		}
		else
		{
			startTag = TaggingUtilities.ReserveTag(36741530u);
			successTag = TaggingUtilities.ReserveTag(36741531u);
			unexpectedFailureTag = TaggingUtilities.ReserveTag(36741532u);
			scenarioName = "SPNonFileListItemChangeComplianceTag";
		}
		using SPReliabilityMonitor sPReliabilityMonitor = new SPReliabilityMonitor(scenarioName, startTag, successTag, unexpectedFailureTag);
		if (complianceFlagsToSet == 0 && complianceFlagsToClear == 0)
		{
			string text = " Do not support Calling the Method with no bit in complianceFlagsToSet and  complianceFlagsToClear.";
			ULS.SendTraceTag(18715274u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.High, text);
			Exception ex = new NotSupportedException(text);
			sPReliabilityMonitor.UnexpectedFailure(ex);
			throw ex;
		}
		if (!Web.TenantTagPolicyEnabled)
		{
			string text2 = " This tenant does not support label based policy.";
			ULS.SendTraceTag(22349592u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.High, text2);
			Exception ex2 = new NotSupportedException(text2);
			sPReliabilityMonitor.UnexpectedFailure(ex2);
			throw ex2;
		}
		if (sPFile == null && SPKillSwitch.IsActivated(ComplianceTagEveryWhereKillSwitch, "8/31/2017", "ComplianceTagEveryWhereKillSwitch"))
		{
			string text3 = "Sorry, labels can’t be applied to folders, OneNote files, or list items (like tasks or announcements).";
			ULS.SendTraceTag(19181647u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.High, text3);
			Exception ex3 = new NotSupportedException(text3);
			sPReliabilityMonitor.ExpectedFailure(TaggingUtilities.ReserveTag(21553501u), ex3);
			throw ex3;
		}
		if ((complianceFlagsToSet & 4) == 4)
		{
			complianceFlagsToSet |= 1;
			complianceFlagsToClear &= -2;
		}
		if ((complianceFlagsToClear & 1) == 1)
		{
			complianceFlagsToClear |= 4;
			complianceFlagsToSet &= -5;
		}
		if (bkeepoldcomplianceTag)
		{
			complianceTag = null;
		}
		string text4 = null;
		string dstLabel = complianceTag;
		try
		{
			text4 = (string)this["_ComplianceTag"];
		}
		catch (ArgumentException ex4)
		{
			ULS.SendTraceTag(23349017u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Unexpected, string.Format(CultureInfo.InvariantCulture, "Failed to get the tag value. Site: {0}, Web: {1}, List: {2}, ListItem: {3}. Error: {4}", Web.Site.ID, Web.ID, ParentList.ID, ID, ex4.ToString()));
			text4 = null;
		}
		if (bkeepoldcomplianceTag)
		{
			dstLabel = text4;
		}
		if (sPFile != null)
		{
			SPFile.WriteFileActivityLogWithLabel(sPFile, SharePointAuditOperation.ComplianceSettingChanged, sPFile.Path, text4, dstLabel);
			if ((complianceFlagsToSet & 0x10) == 16)
			{
				SPFile.WriteFileActivityLogWithLabel(sPFile, SharePointAuditOperation.ApproveForDelete, sPFile.Path, text4, dstLabel);
			}
		}
		else if (sPFolder != null)
		{
			SPFile.WriteFileActivityLog(Web, UniqueId, ParentList.ID, Name, SPFileSystemObjectType.Folder, null, sPFolder.ParentFolder.Url, Web.WebTemplateId, Web.CurrentUser.LoginName, null, null, SharePointAuditOperation.ComplianceSettingChanged, default(Guid), default(Guid), Web.ID, null, text4, dstLabel, 0L);
		}
		else
		{
			SPFile.WriteFileActivityLog(Web, UniqueId, ParentList.ID, ID.ToString(CultureInfo.InvariantCulture), FileSystemObjectType, null, Url, Web.WebTemplateId, Web.CurrentUser.LoginName, null, null, SharePointAuditOperation.ComplianceSettingChanged, default(Guid), default(Guid), Web.ID, null, text4, dstLabel, 0L);
		}
		bool bAllowToggleRecordLabel = false;
		bool bToggleRecordPermissionChecked = false;
		if (VariantConfiguration.IsExpFeatureToggleEnabled(SPContext.Current, ExpFeatureId.IPRecordManager))
		{
			bToggleRecordPermissionChecked = true;
			if (Web.CurrentUser.UserToken.IsSystemAccount)
			{
				bAllowToggleRecordLabel = true;
			}
			else if (SPAppRequestContext.Current != null && !string.IsNullOrWhiteSpace(SPAppRequestContext.Current.ClientId) && SPAppRequestContext.Current.ClientId.Equals("00000007-0000-0ff1-ce00-000000000000", StringComparison.OrdinalIgnoreCase))
			{
				bAllowToggleRecordLabel = true;
			}
			else if (!bkeepoldcomplianceTag && (ComplianceInfo.ComplianceFlags & ComplianceFlags.TagPolicyRecord) == ComplianceFlags.TagPolicyRecord)
			{
				string text5 = SPResource.GetString("NeedRecordManager");
				ULS.SendTraceTag(34748573u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.High, text5);
				SPException ex5 = new SPException(text5);
				sPReliabilityMonitor.ExpectedFailure(TaggingUtilities.ReserveTag(36491528u), ex5);
				throw ex5;
			}
		}
		if (Web.Site.ContentDatabase.SupportsComplianceTag)
		{
			try
			{
				Web.Request.SetListItemComplianceTag(Web.Url, m_Items.List.InternalName, Convert.ToInt32(ID), complianceTag, Convert.ToInt32(complianceFlagsToSet), Convert.ToInt32(ComplianceTagUserId), (ComplianceTagWrittenTime == DateTime.MinValue) ? null : ((object)(ulong)ComplianceTagWrittenTime.Ticks), Convert.ToInt32(complianceFlagsToClear), bkeepoldcomplianceTag, bSynctoChildren, bAllowToggleRecordLabel, bToggleRecordPermissionChecked);
				if (m_ComplianceInformation != null)
				{
					m_ComplianceInformation.Dirty();
				}
				DirtyItem();
			}
			catch (Exception ex6)
			{
				ULS.SendTraceTag(22349593u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Unexpected, "SetListItemComplianceTag: Failed for File {0}, exception {1} .", Path, ex6.ToString());
				SPException ex7 = ex6 as SPException;
				if (ex7 != null && ex7.ErrorCode == -2147023636)
				{
					sPReliabilityMonitor.ExpectedFailure(TaggingUtilities.ReserveTag(36491529u), ex6);
				}
				else if (ex7 != null && ex7.ErrorCode == -2147024593)
				{
					sPReliabilityMonitor.ExpectedFailure(TaggingUtilities.ReserveTag(36491530u), ex6);
				}
				else
				{
					sPReliabilityMonitor.UnexpectedFailure(ex6);
				}
				throw;
			}
		}
		sPReliabilityMonitor.Success();
	}

	private void InitializeEntityRowAndColumnMap()
	{
		if (!string.IsNullOrEmpty(m_bdcid))
		{
			SPListDataSource dataSource = ParentList.DataSource;
			IEntityInstance val = null;
			try
			{
				val = SPExternalList.GetEntityInstanceUsingBdcIdentity(dataSource, m_bdcid);
			}
			catch (CannotConnectException)
			{
				BdcEntityInstanceInitializationFailed = true;
				throw;
			}
			InitializeEntityRowAndColumnMapFromEntityInstance(val);
		}
	}

	private void InitializeEntityRowAndColumnMapFromEntityInstance(IEntityInstance entinst)
	{
		DataTable entityAsFormattedDataTable = entinst.EntityAsFormattedDataTable;
		DataRow dataRow = entityAsFormattedDataTable.Rows[0];
		m_entityRow = dataRow.ItemArray;
		m_columnMap = new Dictionary<string, int>(entityAsFormattedDataTable.Columns.Count);
		for (int i = 0; i < entityAsFormattedDataTable.Columns.Count; i++)
		{
			string key = SPExternalList.ComputeSPFieldNameFromBdcFieldName(ParentList.ParentWeb, entityAsFormattedDataTable.Columns[i].ColumnName);
			m_columnMap[key] = i;
		}
		m_entityInstance = entinst;
	}

	internal void AddIconAndOverlay(string progid, string fileType, string overlayUrl)
	{
		if (HasExternalDataSource)
		{
			SPExternalList.ThrowNotSupportedExceptionForProperty("IconOverlay", fInPropertyGetter: false, GetType());
		}
		string value = (string.IsNullOrEmpty(overlayUrl) ? null : (progid + "|" + fileType + "|" + overlayUrl));
		if (EnsureIconOverlayField())
		{
			this[g_guidIconOverride] = value;
		}
	}

	private bool EnsureIconOverlayField()
	{
		SPField fieldById = ParentList.Fields.GetFieldById(g_guidIconOverride, bThrowException: false);
		bool canEnsure = true;
		if (fieldById == null)
		{
			canEnsure = Web.DoesUserHavePermissions(SPBasePermissions.EditListItems);
			bool flag = Web.DoesUserHavePermissions(SPBasePermissions.ManageLists);
			if (canEnsure)
			{
				if (flag)
				{
					canEnsure = AddOverlayField(ParentList);
				}
				else
				{
					Guid siteId = Web.Site.ID;
					Guid webId = Web.ID;
					string listServerRelativeUrl = ParentList.RootFolder.ServerRelativeUrl;
					SPSecurity.RunWithElevatedPrivileges(delegate
					{
						using (SPSite sPSite = new SPSite(siteId))
						{
							using SPWeb sPWeb = sPSite.OpenWeb(webId);
							bool allowUnsafeUpdates = sPWeb.AllowUnsafeUpdates;
							try
							{
								sPWeb.AllowUnsafeUpdates = true;
								SPList list = sPWeb.GetList(listServerRelativeUrl);
								canEnsure = AddOverlayField(list);
							}
							finally
							{
								sPWeb.AllowUnsafeUpdates = allowUnsafeUpdates;
							}
						}
						canEnsure = false;
					});
				}
			}
		}
		return canEnsure;
	}

	private static bool AddOverlayField(SPList parentList)
	{
		bool flag = parentList.Fields.Contains(g_guidIconOverride);
		if (!flag)
		{
			SPWeb parentWeb = parentList.ParentWeb;
			ULS.SendTraceTag(1664251765u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Verbose, "Adding IconOverlay field since list {0} in site {1} does not already have it", parentList.Title, parentWeb.Url);
			SPField fieldById = parentWeb.AvailableFields.GetFieldById(g_guidIconOverride, bThrowException: false);
			if (fieldById != null)
			{
				string text = parentList.Fields.Add(fieldById);
				ULS.SendTraceTag(1664251766u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Verbose, "Added IconOverlay field {0} to list {1}", text, parentList.Title);
				flag = true;
			}
			else
			{
				ULS.SendTraceTag(1664251768u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Unexpected, "Icon overlay field {0} was not provisioned for site {1}", "IconOverlay", parentWeb.Url);
			}
		}
		return flag;
	}

	internal int GetColumnNumber(string groupName, bool bThrowException)
	{
		if (HasExternalDataSource)
		{
			if (string.IsNullOrEmpty(m_bdcid))
			{
				return ListItems.GetColumnNumber(groupName, bThrowException);
			}
			if (ColumnMap.ContainsKey(groupName))
			{
				return ColumnMap[groupName];
			}
			if (bThrowException)
			{
				throw new ArgumentException();
			}
			return -1;
		}
		return ListItems.GetColumnNumber(groupName, bThrowException);
	}

	internal object GetFieldValue(string fieldName)
	{
		SPField fieldByInternalName = Fields.GetFieldByInternalName(fieldName, bThrowException: false);
		if (fieldByInternalName == null)
		{
			throw new ArgumentOutOfRangeException(fieldName);
		}
		object obj = this[fieldName];
		if (obj is string)
		{
			try
			{
				if (fieldByInternalName.Type == SPFieldType.Guid)
				{
					obj = new Guid((string)obj);
				}
				else if (fieldByInternalName.Type != SPFieldType.Text && fieldByInternalName.Type != SPFieldType.Note && !IsLookupToDocsField(fieldByInternalName.InternalName))
				{
					object fieldValue = fieldByInternalName.GetFieldValue((string)obj);
					obj = fieldValue;
				}
			}
			catch (Exception)
			{
			}
		}
		if (fieldByInternalName.Type == SPFieldType.DateTime && obj is DateTime && ListItems.QueryInternal != null && ListItems.QueryInternal.DatesInUtc)
		{
			obj = DateTime.SpecifyKind((DateTime)obj, DateTimeKind.Utc);
		}
		return obj;
	}

	internal object GetFieldValue_Client(string fieldName)
	{
		SPField fieldByInternalName = Fields.GetFieldByInternalName(fieldName);
		object obj = this[fieldName];
		string strValue = obj as string;
		SPListItemCollection listItems = ListItems;
		return FormatFieldValue(fieldByInternalName, ref obj, strValue, listItems);
	}

	internal static object FormatFieldValue(SPField field, ref object obj, string strValue, SPListItemCollection listItems)
	{
		if (strValue != null)
		{
			try
			{
				if (field.Type == SPFieldType.Guid)
				{
					obj = new Guid(strValue);
				}
				else if (field.Type != SPFieldType.Text && field.Type != SPFieldType.Note && !IsLookupToDocsField(field.InternalName))
				{
					object fieldValue = field.GetFieldValue(strValue);
					obj = fieldValue;
				}
			}
			catch (ArgumentException)
			{
			}
			catch (FormatException)
			{
			}
			catch (SPException)
			{
			}
		}
		object result = obj;
		if (obj is DateTime)
		{
			if (listItems.QueryInternal != null && listItems.QueryInternal.DatesInUtc)
			{
				return DateTime.SpecifyKind((DateTime)obj, DateTimeKind.Utc);
			}
			return obj;
		}
		SPFieldType type = field.Type;
		if (type == SPFieldType.Calculated)
		{
			return GetCalculatedFieldValue_Client(obj);
		}
		if (obj is SPFieldMultiChoiceValue multiChoiceValue)
		{
			return MultiChoiceValueToStringArray(multiChoiceValue);
		}
		if (obj is SPFieldRatingScaleValue ratingScaleValue)
		{
			return RatingScaleValueToRatingScaleQuestionAnswers(ratingScaleValue);
		}
		if (obj is SPFieldLookupValueCollection sPFieldLookupValueCollection)
		{
			return sPFieldLookupValueCollection.ToArray();
		}
		if (obj is SPFieldUserValueCollection sPFieldUserValueCollection)
		{
			return sPFieldUserValueCollection.ToArray();
		}
		return result;
	}

	private static object GetCalculatedFieldValue_Client(object value)
	{
		if (value == null)
		{
			return null;
		}
		string text = Convert.ToString(value, CultureInfo.InvariantCulture);
		int num = SPUtility.StsBinaryCompareIndexOf(text, ";#");
		object obj = value;
		if (num > 0)
		{
			string text2 = text.Substring(0, num).ToUpperInvariant();
			text = text.Substring(num + 2);
			obj = text;
			try
			{
				switch (text2)
				{
				case "INT":
				case "I4":
				case "I2":
				case "UI1":
					obj = Convert.ToInt32(text, CultureInfo.InvariantCulture);
					break;
				case "DATETIME":
					obj = Convert.ToDateTime(text, DateTimeFormatInfo.InvariantInfo);
					break;
				case "BOOLEAN":
					obj = Convert.ToBoolean(text, CultureInfo.InvariantCulture);
					break;
				case "FLOAT":
					obj = Convert.ToDouble(text, CultureInfo.InvariantCulture);
					break;
				case "STRING":
					obj = text;
					break;
				case "ERROR":
				{
					SPFieldCalculatedErrorValue sPFieldCalculatedErrorValue = new SPFieldCalculatedErrorValue();
					sPFieldCalculatedErrorValue.ErrorMessage = text;
					obj = sPFieldCalculatedErrorValue;
					break;
				}
				}
			}
			catch (FormatException)
			{
			}
			catch (OverflowException)
			{
			}
		}
		else
		{
			obj = value;
		}
		return obj;
	}

	private static string[] MultiChoiceValueToStringArray(SPFieldMultiChoiceValue multiChoiceValue)
	{
		string[] array = new string[multiChoiceValue.Count];
		for (int i = 0; i < multiChoiceValue.Count; i++)
		{
			array[i] = multiChoiceValue[i];
		}
		return array;
	}

	private static SPFieldRatingScaleQuestionAnswer[] RatingScaleValueToRatingScaleQuestionAnswers(SPFieldRatingScaleValue ratingScaleValue)
	{
		SPFieldRatingScaleQuestionAnswer[] array = new SPFieldRatingScaleQuestionAnswer[ratingScaleValue.Count];
		for (int i = 0; i < ratingScaleValue.Count; i++)
		{
			string text = ratingScaleValue[i];
			SPFieldRatingScaleQuestionAnswer sPFieldRatingScaleQuestionAnswer;
			if (string.IsNullOrEmpty(text))
			{
				sPFieldRatingScaleQuestionAnswer = null;
			}
			else
			{
				sPFieldRatingScaleQuestionAnswer = new SPFieldRatingScaleQuestionAnswer();
				int num = text.IndexOf(";#", StringComparison.Ordinal);
				if (num > 0 && num < text.Length - 1)
				{
					sPFieldRatingScaleQuestionAnswer.Question = text.Substring(0, num);
					if (int.TryParse(text.Substring(num + ";#".Length), NumberStyles.Integer, CultureInfo.InvariantCulture, out var result))
					{
						sPFieldRatingScaleQuestionAnswer.Answer = result;
					}
				}
				else
				{
					sPFieldRatingScaleQuestionAnswer.Question = text;
				}
			}
			array[i] = sPFieldRatingScaleQuestionAnswer;
		}
		return array;
	}

	[ClientCallableExceptionConstraint(FixedId = "2", ErrorCode = -2130575155, Condition = "A field is required and the value is null or empty. fieldName is '_CopySource' '_HasCopyDestinations' or 'ID'. fieldName is 'Attachments'. The value is not parsing to the field type. Invalid value for the field", ErrorType = typeof(SPFieldValueException))]
	[ClientCallableMethod(Name = "SetFieldValue", SetExpandoFieldValueIndexer = true)]
	internal void SetFieldValue_Client(string fieldName, object value)
	{
		SetFieldValueFromClientCore(fieldName, value, csomRestIsCsom: true, enforceDataValidation: false);
	}

	private void SetFieldValueFromClientCore(string fieldName, object value, bool csomRestIsCsom, bool enforceDataValidation)
	{
		SPField fieldByInternalName = Fields.GetFieldByInternalName(fieldName);
		try
		{
			object value2 = value;
			if (value is DateTime dateTime)
			{
				if (ListItems.QueryInternal.DatesInUtc)
				{
					if (dateTime.Kind == DateTimeKind.Local)
					{
						dateTime = dateTime.ToUniversalTime();
					}
					else if (dateTime.Kind == DateTimeKind.Unspecified)
					{
						dateTime = SPContext.Current.RegionalSettings.TimeZone.LocalTimeToUTC(dateTime);
					}
				}
				else
				{
					if (dateTime.Kind == DateTimeKind.Local)
					{
						dateTime = dateTime.ToUniversalTime();
					}
					if (dateTime.Kind == DateTimeKind.Utc)
					{
						dateTime = SPContext.Current.RegionalSettings.TimeZone.UTCToLocalTime(dateTime);
					}
				}
				value2 = dateTime;
			}
			else if (value != null)
			{
				switch (fieldByInternalName.Type)
				{
				case SPFieldType.MultiChoice:
					if (value is Array array7)
					{
						SPFieldMultiChoiceValue sPFieldMultiChoiceValue = new SPFieldMultiChoiceValue();
						for (int num = 0; num < array7.Length; num++)
						{
							sPFieldMultiChoiceValue.Add(array7.GetValue(num) as string);
						}
						value2 = sPFieldMultiChoiceValue;
					}
					break;
				case SPFieldType.GridChoice:
				{
					if (!(value is Array array3))
					{
						break;
					}
					SPFieldRatingScaleValue sPFieldRatingScaleValue = new SPFieldRatingScaleValue();
					for (int k = 0; k < array3.Length; k++)
					{
						if (array3.GetValue(k) is SPFieldRatingScaleQuestionAnswer sPFieldRatingScaleQuestionAnswer)
						{
							sPFieldRatingScaleValue.Add(sPFieldRatingScaleQuestionAnswer.Question, sPFieldRatingScaleQuestionAnswer.Answer);
						}
					}
					value2 = sPFieldRatingScaleValue;
					break;
				}
				case SPFieldType.User:
					if (csomRestIsCsom)
					{
						m_bCSOMSetField = true;
						if (value is Array array4)
						{
							SPFieldUserValueCollection sPFieldUserValueCollection = new SPFieldUserValueCollection();
							for (int l = 0; l < array4.Length; l++)
							{
								sPFieldUserValueCollection.Add(array4.GetValue(l) as SPFieldUserValue);
							}
							value2 = sPFieldUserValueCollection;
						}
						break;
					}
					if (value is int[] array5)
					{
						bool flag2 = DarkDeploymentUtility.IsFeatureEnabled(ExpFeatureId.CsomRestMultiValuedUpdate, null, null);
						SPFieldUserValueCollection sPFieldUserValueCollection2 = new SPFieldUserValueCollection();
						for (int m = 0; m < array5.Length; m++)
						{
							sPFieldUserValueCollection2.Add(new SPFieldUserValue(Web, array5[m], flag2 ? array5[m].ToString(CultureInfo.InvariantCulture) : string.Empty));
						}
						value2 = sPFieldUserValueCollection2;
					}
					if (!SPListItemEntityMetadata.IsUserFieldStringIdPropertyKillSwitchActivated() && value is string[] array6)
					{
						SPFieldUserValueCollection sPFieldUserValueCollection3 = new SPFieldUserValueCollection();
						for (int n = 0; n < array6.Length; n++)
						{
							sPFieldUserValueCollection3.Add(new SPFieldUserValue(Web, array6[n]));
						}
						value2 = sPFieldUserValueCollection3;
					}
					break;
				case SPFieldType.Lookup:
					if (csomRestIsCsom)
					{
						if (value is Array array)
						{
							SPFieldLookupValueCollection sPFieldLookupValueCollection = new SPFieldLookupValueCollection();
							for (int i = 0; i < array.Length; i++)
							{
								sPFieldLookupValueCollection.Add(array.GetValue(i) as SPFieldLookupValue);
							}
							value2 = sPFieldLookupValueCollection;
						}
					}
					else if (value is int[] array2)
					{
						bool flag = DarkDeploymentUtility.IsFeatureEnabled(ExpFeatureId.CsomRestMultiValuedUpdate, null, null);
						SPFieldLookupValueCollection sPFieldLookupValueCollection2 = new SPFieldLookupValueCollection();
						for (int j = 0; j < array2.Length; j++)
						{
							sPFieldLookupValueCollection2.Add(new SPFieldLookupValue(array2[j], flag ? array2[j].ToString(CultureInfo.InvariantCulture) : string.Empty));
						}
						value2 = sPFieldLookupValueCollection2;
					}
					break;
				}
			}
			if (!csomRestIsCsom && enforceDataValidation)
			{
				this[fieldName] = fieldByInternalName.ValidateAndParseValue(this, fieldByInternalName.GetFieldValueAsText(value2));
			}
			else
			{
				this[fieldName] = value2;
			}
		}
		catch (ArgumentException ex)
		{
			throw new SPFieldValueException(this, fieldByInternalName, ex.Message, ex);
		}
		catch (FormatException ex2)
		{
			throw new SPFieldValueException(this, fieldByInternalName, ex2.Message, ex2);
		}
		catch (SPException ex3)
		{
			throw new SPFieldValueException(this, fieldByInternalName, ex3.Message, ex3);
		}
	}

	[ClientCallableExceptionConstraint(FixedId = "2", ErrorCode = -2130575155, Condition = "A field is required and the value is null or empty. fieldName is '_CopySource' '_HasCopyDestinations' or 'ID'. fieldName is 'Attachments'. The value is not parsing to the field type. Invalid value for the field", ErrorType = typeof(SPFieldValueException))]
	[ClientCallableMethod(Name = "ParseAndSetFieldValue", SetExpandoFieldValue = true)]
	internal void ParseAndSetFieldValue_Client(string fieldName, string value)
	{
		SPField fieldByInternalName = Fields.GetFieldByInternalName(fieldName);
		try
		{
			fieldByInternalName.ParseAndSetValue(this, value);
		}
		catch (Exception ex)
		{
			throw new SPFieldValueException(this, fieldByInternalName, ex.Message, ex);
		}
	}

	[ClientCallableExceptionConstraint(FixedId = "1", Condition = "A column with the specified internal name does not exist.", ErrorType = typeof(ArgumentException))]
	[ClientCallableMethod(Name = "ValidateUpdateListItem")]
	[SuppressPoundPercentUnsafeRef(new string[] { "84b03d49-433e-4675-8c81-45bd5395adc9" })]
	internal List<SPListItemFormUpdateValue> ValidateUpdateListItem_Client([ClientCallableConstraint(Type = ClientCallableConstraintType.NotNull)] List<SPListItemFormUpdateValue> formValues, bool bNewDocumentUpdate, string checkInComment)
	{
		if (formValues == null)
		{
			throw new ArgumentNullException("formValues");
		}
		bool flag = false;
		if (!SPKillSwitch.IsActivated(CloneFormValuesKillSwitchId, "9/06/2017", "Clone form values in ValidateUpdateListItem method"))
		{
			List<SPListItemFormUpdateValue> list = new List<SPListItemFormUpdateValue>();
			foreach (SPListItemFormUpdateValue formValue in formValues)
			{
				SPListItemFormUpdateValue sPListItemFormUpdateValue = formValue.Clone() as SPListItemFormUpdateValue;
				sPListItemFormUpdateValue.ItemId = ID;
				list.Add(sPListItemFormUpdateValue);
			}
			formValues = list;
		}
		foreach (SPListItemFormUpdateValue formValue2 in formValues)
		{
			SPField fieldByInternalName = Fields.GetFieldByInternalName(formValue2.FieldName);
			try
			{
				fieldByInternalName.ValidateParseAndSetValue(this, formValue2.FieldValue);
			}
			catch (Exception ex)
			{
				formValue2.ErrorMessage = ex.Message;
				flag = (formValue2.HasException = true);
			}
		}
		try
		{
			if (!flag && formValues.Count > 0)
			{
				if (bNewDocumentUpdate)
				{
					if (SPUtility.IsCheckedOut(this))
					{
						using (SPAuditLog.SuppressActivityLoggingScope.CreateTargetedSuppression(File.FullUrl))
						{
							Update();
						}
						File.CheckIn(checkInComment);
					}
					else
					{
						UpdateOverwriteVersion();
					}
				}
				else
				{
					Update();
				}
			}
		}
		catch (SPListDataValidationException ex2)
		{
			if (ex2.ItemFailure != null)
			{
				throw new SPFieldValidationException(ex2.ItemFailure.Message);
			}
			foreach (SPListDataValidationException.SPFailure fieldFailure in ex2.FieldFailures)
			{
				string name = fieldFailure.Name;
				foreach (SPListItemFormUpdateValue formValue3 in formValues)
				{
					if (string.Equals(name, formValue3.FieldName, StringComparison.OrdinalIgnoreCase))
					{
						formValue3.HasException = true;
						formValue3.ErrorMessage = fieldFailure.Message;
					}
				}
			}
		}
		catch (SPDuplicateValuesFoundException ex3)
		{
			foreach (Guid uniqueFieldsWithDuplicateValue in ex3.UniqueFieldsWithDuplicateValues)
			{
				SPField fieldById = Fields.GetFieldById(uniqueFieldsWithDuplicateValue, bThrowException: false);
				if (fieldById == null)
				{
					continue;
				}
				string internalName = fieldById.InternalName;
				foreach (SPListItemFormUpdateValue formValue4 in formValues)
				{
					if (string.Equals(internalName, formValue4.FieldName, StringComparison.OrdinalIgnoreCase))
					{
						formValue4.HasException = true;
						formValue4.ErrorMessage = SPResource.GetString("HasDuplicatesFormErrorMessage");
					}
				}
			}
		}
		return formValues;
	}

	private void EnsureRecurrenceID()
	{
		if (m_recurID != null || m_bRecurIDSet || HasExternalDataSource)
		{
			return;
		}
		EnsureFieldCollection();
		SPField field = m_Fields.GetField("ID");
		SPField fieldByInternalName = m_Fields.GetFieldByInternalName("fRecurrence", bThrowException: false);
		object value = GetValue(field, -1, bRaw: true);
		string text = Convert.ToString(value, CultureInfo.InvariantCulture);
		m_recurID = text.Replace(";#", ".");
		m_isInstanceId = SPUtility.IsInstanceID(m_recurID);
		if (!m_isInstanceId)
		{
			m_isExceptionId = SPUtility.IsExceptionID(m_recurID);
			m_isDelExceptionId = SPUtility.IsDeletedExceptionID(m_recurID);
		}
		if (!m_isInstanceId && !m_isExceptionId && !m_isDelExceptionId && !string.IsNullOrEmpty(m_recurID) && fieldByInternalName != null)
		{
			try
			{
				string fieldRefAttrValueByType = SPGlobal.GetFieldRefAttrValueByType(fieldByInternalName.Node, "Name", "EventType");
				string fieldRefAttrValueByType2 = SPGlobal.GetFieldRefAttrValueByType(fieldByInternalName.Node, "Name", "MasterSeriesItemID");
				if ((bool)this["fRecurrence"] && (int)this[fieldRefAttrValueByType] > 1)
				{
					int num = (int)this[fieldRefAttrValueByType2];
					if (num > 0)
					{
						int num2 = (int)this[fieldRefAttrValueByType];
						m_recurID = string.Format(CultureInfo.InvariantCulture, (num2 == 3) ? "{0}.2.{1}" : "{0}.1.{1}", new object[2] { m_recurID, num });
						if (num2 == 3)
						{
							m_isDelExceptionId = true;
						}
						else
						{
							m_isExceptionId = true;
						}
					}
				}
			}
			catch
			{
				m_recurID = null;
			}
		}
		m_bRecurIDSet = true;
	}

	internal SPChunkedStringBuffer GetXmlInternal(XmlHelperFlags flags)
	{
		if (-1 == m_iIndex || HasExternalDataSource)
		{
			return null;
		}
		SPChunkedStringBuffer strXml = new SPChunkedStringBuffer();
		flags |= XmlHelperFlags.AddNameSpace | XmlHelperFlags.AddServerRedir;
		m_Items.XmlHelper(ref strXml, m_iIndex, null, flags);
		return strXml;
	}

	internal string GetAttachmentDetails()
	{
		return m_Items.GetAttachmentDetails(m_iIndex);
	}

	[SuppressPoundPercentUnsafeRef(new string[] { "bf217e6e-5f10-48d3-8027-d90262c941c3" })]
	private void EnsureLinkCollectionPair()
	{
		if (m_lcp == null)
		{
			m_lcp = new SPLinkCollectionPair(Web, Url);
		}
	}

	[PoundPercentUnsafe(ID = "97811221-1ea4-4f5e-8e5b-9c456226743b", AlternateNotImplemented = true)]
	public void ReplaceLink(string oldUrl, string newUrl)
	{
		Web.Request.PatchUrl(Web.Url, Url, oldUrl, newUrl, 0);
		DirtyItem();
	}

	[PoundPercentUnsafe(ID = "7d867b81-ea00-4c1b-b60b-a0c6eacb2094", AlternateNotImplemented = true)]
	internal void ReplaceLinkPrefix(string oldUrl, string newUrl)
	{
		Web.Request.PatchUrl(Web.Url, Url, oldUrl, newUrl, 1);
		DirtyItem();
	}

	public string GetFormattedValue(string fieldName)
	{
		return Fields.GetField(fieldName)?.GetFieldValueAsHtml(this[fieldName]);
	}

	[SuppressPoundPercentUnsafeRef(new string[] { "bf217e6e-5f10-48d3-8027-d90262c941c3" })]
	private string GetLinkingUrlInternal(bool encode)
	{
		if (ListItems.List.BaseType == SPBaseType.DocumentLibrary)
		{
			string text = (string)this["ProgId"];
			string text2 = (encode ? SPUtility.GetServerFileRedirectForLinking2(Web, Web.GetServerRelativeUrlFromUrl(Path, includeQueryString: true, canonicalizeUrl: false), text, text, UniqueId, bForHtmlRender: false, ListItems.List.DefaultItemOpen) : SPUtility.GetServerFileRedirectForLinking2(Web, Web.GetServerRelativeUrlFromUrl(Url), text, text, UniqueId, bForHtmlRender: false));
			if (text2 == null)
			{
				return string.Empty;
			}
			return text2;
		}
		return string.Empty;
	}

	internal string GetPreAuthorizedAccessUrl(int expirationHours)
	{
		return GetPreAuthorizedAccessUrl(TimeSpan.FromHours(expirationHours));
	}

	internal string GetPreAuthorizedAccessUrl(TimeSpan expireIn)
	{
		if (ListItems.List.BaseType != SPBaseType.DocumentLibrary)
		{
			throw new InvalidOperationException();
		}
		if (FileSystemObjectType != SPFileSystemObjectType.File)
		{
			throw new InvalidOperationException();
		}
		return SPShareByLinkImplementation.GetPreAuthorizedAccessUrl(Web, this, isContainer: false, UniqueId, expireIn);
	}

	[ClientCallableMethod]
	[SuppressPoundPercentUnsafeRef(new string[] { "bf217e6e-5f10-48d3-8027-d90262c941c3" })]
	internal SPPolicyTipUserActionResult OverridePolicyTip(SPPolicyTipUserAction userAction, string justification)
	{
		using SPReliabilityMonitor sPReliabilityMonitor = new SPReliabilityMonitor("SpUxOverrideDlpPolicyTip", TaggingUtilities.ReserveTag(8982877u), TaggingUtilities.ReserveTag(8982878u), TaggingUtilities.ReserveTag(8982879u));
		try
		{
			if (!VariantConfiguration.IsExpFeatureToggleEnabled(SPContext.Current, ExpFeatureId.IPSiteLevelPolicy))
			{
				throw new NotImplementedException();
			}
			overridePolicyTipArgs[0] = SPPolicyTipListItemOperation.OverridePolicyTip;
			overridePolicyTipArgs[1] = userAction;
			overridePolicyTipArgs[2] = justification;
			CallPolicyInformationMethod(overridePolicyTipArgs);
			sPReliabilityMonitor.Success();
			return OverridePolicyTipResult;
		}
		catch (NotImplementedException ex)
		{
			sPReliabilityMonitor.ExpectedFailure(TaggingUtilities.ReserveTag(8982880u), ex);
			throw;
		}
		catch (SPException ex2)
		{
			sPReliabilityMonitor.UnexpectedFailure(TaggingUtilities.ReserveTag(8982881u), ex2);
			ULSEvent.eventWSS_SpUxOverridePolicyTipError.Send(Web.Url, Url, ex2.Message, ex2.StackTrace);
			throw;
		}
		catch (Exception ex3)
		{
			sPReliabilityMonitor.UnexpectedFailure(TaggingUtilities.ReserveTag(8982882u), ex3);
			ULSEvent.eventWSS_SpUxOverridePolicyTipError.Send(Web.Url, Url, ex3.Message, ex3.StackTrace);
			throw;
		}
	}

	[ClientCallable]
	[SubsetCallableExcludeMember(SubsetCallableExcludeMemberType.UnsupportedSPType)]
	public string GetWOPIFrameUrl(SPWOPIFrameAction action)
	{
		return action switch
		{
			SPWOPIFrameAction.View => SPWOPIHost.GetFrameUrl(this, SPWOPIAction.View), 
			SPWOPIFrameAction.Edit => SPWOPIHost.GetFrameUrl(this, SPWOPIAction.Edit), 
			SPWOPIFrameAction.MobileView => SPWOPIHost.GetFrameUrl(this, SPWOPIAction.MobileView), 
			SPWOPIFrameAction.InteractivePreview => SPWOPIHost.GetFrameUrl(this, SPWOPIAction.InteractivePreview), 
			_ => string.Empty, 
		};
	}

	[SuppressPoundPercentUnsafeRef(new string[] { "bf217e6e-5f10-48d3-8027-d90262c941c3" })]
	private void InitSecurity()
	{
		//IL_003b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0046: Unknown result type (might be due to invalid IL or missing references)
		if (IsNew)
		{
			throw new InvalidOperationException();
		}
		if (m_SecurableObjectImpl == null)
		{
			SPWeb web = Web;
			StorePath pspPermUrl = default(StorePath);
			pspPermUrl.strPath = SPResourcePath.GetDecodedUrlOrDefault(m_strPermUrl);
			Guid pguidScopeId;
			ulong pEffectivePermMask;
			bool pbHasUniquePerm;
			try
			{
				web.Request.GetSecurityInfo(SPResourcePath.ToStorePath(web.Path), SPResourcePath.ToStorePath(Path), out pguidScopeId, out pEffectivePermMask, out pbHasUniquePerm, out pspPermUrl);
			}
			finally
			{
				m_strPermUrl = SPResourcePath.FromDecodedUrl(pspPermUrl.strPath);
			}
			CalculateEffectivePermMask((SPBasePermissions)pEffectivePermMask);
			m_SecurableObjectImpl = new SPSecurableObjectImpl(web, this, pguidScopeId, Url, pbHasUniquePerm, SPObjectType.Item, ParentList.InternalName);
		}
	}

	private void EnsureFieldCollection()
	{
		if (m_Fields == null)
		{
			if (m_Items.UsesProjectedFields && (m_Items.QueryInternal == null || !m_Items.QueryInternal.RenderForDataView))
			{
				m_Fields = m_Items.Fields;
			}
			else
			{
				m_Fields = m_Items.List.Fields;
			}
		}
	}

	internal object GetValue(string strName)
	{
		return GetValue(strName, bThrowIfValueMissing: true, bThrowIfFieldMissing: true);
	}

	internal object GetValue(string strName, bool bThrowException)
	{
		return GetValue(strName, bThrowException, bThrowException);
	}

	private object GetValue(string strName, bool bThrowIfValueMissing, bool bThrowIfFieldMissing)
	{
		object result = null;
		EnsureFieldCollection();
		SPField field = m_Fields.GetField(strName, bThrowIfFieldMissing);
		if (field != null)
		{
			result = GetValue(field, -1, bRaw: false, bThrowIfValueMissing);
		}
		return result;
	}

	internal object GetValue(Guid fieldId, bool bThrowException)
	{
		SPField fieldById = Fields.GetFieldById(fieldId, bThrowException);
		if (fieldById == null)
		{
			return null;
		}
		return GetValue(fieldById, -1, bRaw: false);
	}

	internal object GetValue(SPField fld, int columnNumber, bool bRaw)
	{
		return GetValue(fld, columnNumber, bRaw, bThrowException: true);
	}

	internal object GetValue(SPField fld, int columnNumber, bool bRaw, bool bThrowException)
	{
		if (!SPContext.RenderingFromCurrentMetainfo || !SPContext.GettingItemFromCurrentContextItem)
		{
			EnsureItemIsValid();
		}
		string internalName = fld.InternalName;
		if (SPFieldType.Computed == fld.Type && !fld.HasFieldReferences)
		{
			return string.Empty;
		}
		object obj = null;
		if (m_ListDict != null)
		{
			obj = m_ListDict[internalName];
		}
		if ((-1 == m_iIndex && !HasExternalDataSource) || obj != null)
		{
			switch (fld.Type)
			{
			case SPFieldType.Invalid:
			case SPFieldType.Integer:
			case SPFieldType.DateTime:
			case SPFieldType.Counter:
			case SPFieldType.Boolean:
			case SPFieldType.Number:
			case SPFieldType.Currency:
			case SPFieldType.Attachments:
			case SPFieldType.Recurrence:
			case SPFieldType.CrossProjectLink:
			case SPFieldType.ContentTypeId:
			case SPFieldType.AllDayEvent:
			{
				object obj2 = ValueFromSafeArrayObject(obj, fld);
				if (obj2 == null && SPContext.Current != null && SPContext.Current.IsDesignTime)
				{
					return fld.PreviewValueTyped;
				}
				return obj2;
			}
			default:
				if (obj == null && SPContext.Current != null && SPContext.Current.IsDesignTime)
				{
					return fld.PreviewValueTyped;
				}
				return obj;
			}
		}
		try
		{
			if (IsItemFromContext)
			{
				if (SPContext.RenderingFromCurrentMetainfo)
				{
					if (SPContext.Current.GetValueFromPageData(internalName, out var objValue))
					{
						if (bRaw)
						{
							return objValue;
						}
						return ValueFromSafeArrayObject(objValue, fld);
					}
					ULS.SendTraceTag(1651799609u, ULSCat.msoulscat_WSS_Performance, ULSTraceLevel.Verbose, "Performance degradation: unfetched field [{0}] caused extra roundtrip.\r\n", internalName);
					m_Items.InvalidateFieldMap();
					m_Items.SetOnlyListItemsStateAsDirty();
					EnsureItemIsValid();
					SPContext.RenderingFromCurrentMetainfo = false;
				}
				else if (ShouldRetrieveFromPageData(fld, bIgnoreQuery: false))
				{
					if (SPContext.Current.GetValueFromPageData(internalName, out var objValue2))
					{
						if (bRaw)
						{
							return objValue2;
						}
						return ValueFromSafeArrayObject(objValue2, fld);
					}
					ULS.SendTraceTag(1731492452u, ULSCat.msoulscat_WSS_Performance, ULSTraceLevel.High, "Performance degradation: note field [{0}] was not in demoted fields.\r\n", internalName);
					ListItems.QueryInternal.ViewFields = null;
					ListItems.SetListItemsStateAsDirty();
				}
			}
			if (columnNumber >= 0)
			{
				obj = m_Items.GetRawValue(columnNumber, m_iIndex);
			}
			else if (HasExternalDataSource)
			{
				obj = SPExternalList.GetFieldValueForListItem(this, fld, !m_Items.QueryInternal.DatesInUtc);
			}
			else
			{
				obj = m_Items.GetRawValue(internalName, m_iIndex, (!IsItemFromContext && bThrowException) ? true : false);
				if (obj == null && IsItemFromContext && m_Items.Fields.HasNameDict && !m_Items.Fields.InternalNameDict.ContainsKey(internalName))
				{
					if (m_ItemsFallback == null)
					{
						ULS.SendTraceTag(963016761u, ULSCat.msoulscat_WSS_Performance, ULSTraceLevel.Medium, "Performance degradation: unfetched field [{0}] caused extra roundtrip.\r\n{1}", internalName, SPUtility.StackTraceString(ULSCat.msoulscat_WSS_Performance, ULSTraceLevel.Medium));
						SPQuery sPQuery = new SPQuery(m_Items.QueryInternal);
						sPQuery.ViewFields = null;
						m_ItemsFallback = ParentList.GetItems(sPQuery);
					}
					obj = m_ItemsFallback.GetRawValue(internalName, m_iIndex);
				}
			}
		}
		catch (ArgumentException)
		{
			if (SPContext.Current == null || !SPContext.Current.IsDesignTime)
			{
				ULS.SendTraceTag(963016801u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Verbose, "Unable to get value for field [{0}]\r\n{1}", internalName, SPUtility.StackTraceString(ULSCat.msoulscat_WSS_General, ULSTraceLevel.Verbose));
				throw;
			}
			obj = DBNull.Value;
		}
		if (obj == DBNull.Value)
		{
			if (SPContext.Current != null && SPContext.Current.IsDesignTime)
			{
				return fld.PreviewValueTyped;
			}
			return null;
		}
		if (bRaw)
		{
			return obj;
		}
		return ValueFromSafeArrayObject(obj, fld);
	}

	internal bool ShouldRetrieveFromPageData(SPField field, bool bIgnoreQuery)
	{
		bool result = false;
		if (ListItems != null && field != null && (ListItems.QueryInternal.ViewFields != null || bIgnoreQuery) && field.GetTypeOrBaseTypeIfTypeIsInvalid() == SPFieldType.Note)
		{
			result = true;
		}
		return result;
	}

	internal static bool IsLookupToDocsField(string strInternalName)
	{
		switch (strInternalName)
		{
		case "FileRef":
		case "FileDirRef":
		case "FileLeafRef":
		case "ClientId":
		case "Last_x0020_Modified":
		case "Created_x0020_Date":
		case "File_x0020_Size":
		case "FSObjType":
		case "UniqueId":
		case "MetaInfo":
		case "ProgId":
		case "ScopeId":
		case "IsCheckedoutToLocal":
		case "DocConcurrencyNumber":
		case "ItemChildCount":
		case "FolderChildCount":
		case "_CheckinComment":
		case "ParentUniqueId":
		case "StreamHash":
		case "Restricted":
		case "OriginatorId":
		case "NoExecute":
		case "ContentVersion":
		case "_ComplianceTag":
		case "_ComplianceFlags":
		case "_ComplianceTagUserId":
		case "_ComplianceTagWrittenTime":
		case "AccessPolicy":
		case "_ListSchemaVersion":
		case "_Dirty":
		case "_Parsable":
		case "SMTotalFileStreamSize":
		case "_VirusStatus":
		case "_VirusVendorID":
		case "_VirusInfo":
		case "_CommentCount":
		case "_LikeCount":
		case "_CommentFlags":
			return true;
		default:
			return false;
		}
	}

	internal static object ValueFromSafeArrayObject(object obj, SPField fld)
	{
		if (obj == DBNull.Value || obj == null)
		{
			return null;
		}
		string text = Convert.ToString(obj, CultureInfo.InvariantCulture);
		switch (fld.Type)
		{
		case SPFieldType.Integer:
		case SPFieldType.Counter:
		{
			int num3 = SPUtility.StsBinaryCompareIndexOf(text, ";#");
			if (num3 >= 0)
			{
				text = text.Substring(0, num3);
			}
			if (text.IndexOf(".0.") >= 0 || text.IndexOf(".1.") >= 0 || text.IndexOf(".2.") >= 0)
			{
				num3 = text.IndexOf(".");
				text = text.Substring(0, num3);
			}
			if (string.IsNullOrEmpty(text))
			{
				return 0;
			}
			return Convert.ToInt32(text, CultureInfo.InvariantCulture);
		}
		case SPFieldType.Number:
		case SPFieldType.Currency:
			return Convert.ToDouble(text, CultureInfo.InvariantCulture);
		case SPFieldType.Boolean:
		case SPFieldType.Attachments:
		case SPFieldType.Recurrence:
		case SPFieldType.CrossProjectLink:
		case SPFieldType.AllDayEvent:
			switch (text)
			{
			case "TRUE":
			case "True":
			case "-1":
			case "1":
				return true;
			default:
				return false;
			}
		case SPFieldType.DateTime:
			if (obj == null)
			{
				return null;
			}
			if (obj is DateTime)
			{
				return obj;
			}
			try
			{
				DateTime dateTime = SPUtility.CreateSystemDateTimeFromXmlDataDateTimeFormat(text, fld.HasExternalDataSource, fld.HasExternalDataSource);
				return dateTime;
			}
			catch (IndexOutOfRangeException)
			{
				return SPUtility.ParseDate(fld.Fields.Web, text, SPDateFormat.DateTime, bToUTC: true);
			}
		case SPFieldType.ContentTypeId:
			if (obj is SPContentTypeId)
			{
				return obj;
			}
			return new SPContentTypeId(text);
		case SPFieldType.Geolocation:
			if (obj == null)
			{
				return null;
			}
			if (obj is SPFieldGeolocationValue)
			{
				return obj;
			}
			return fld.GetFieldValue(text);
		default:
		{
			string internalName = fld.InternalName;
			if (IsLookupToDocsField(internalName))
			{
				string text2 = text;
				int num = SPUtility.StsBinaryCompareIndexOf(text2, ";#");
				if (num <= 0)
				{
					return text2;
				}
				switch (internalName)
				{
				case "FileRef":
				case "FileDirRef":
					return "/" + text2.Substring(num + 2);
				case "UniqueId":
					return new Guid(text2.Substring(num + 2));
				default:
					return text2.Substring(num + 2);
				}
			}
			if (fld.IsLookupStorageMetricsList || fld.IsLookupToDocsToStreams)
			{
				int num2 = SPUtility.StsBinaryCompareIndexOf(text, ";#");
				if (num2 <= 0)
				{
					return text;
				}
				return text.Substring(num2 + 2);
			}
			if (fld.Type == SPFieldType.Invalid)
			{
				return fld.GetFieldValue(text);
			}
			if (fld.Type == SPFieldType.Lookup && (fld as SPFieldLookup).AllowMultipleValues)
			{
				return new SPFieldLookupValueCollection(text);
			}
			if (fld.Type == SPFieldType.User && (fld as SPFieldUser).AllowMultipleValues)
			{
				return fld.GetFieldValue(text);
			}
			return text;
		}
		}
	}

	internal static string StringFromSafeArrayObject(object obj, SPField fld)
	{
		if (obj == DBNull.Value || obj == null)
		{
			return string.Empty;
		}
		string text = ((obj is string) ? ((string)obj) : Convert.ToString(obj, CultureInfo.InvariantCulture));
		if (fld.IsLookupToDocsField)
		{
			string text2 = text;
			int num = SPUtility.StsBinaryCompareIndexOf(text2, ";#");
			if (num <= 0)
			{
				return text2;
			}
			string internalName = fld.InternalName;
			if (internalName == "FileRef" || internalName == "FileDirRef")
			{
				return "/" + text2.Substring(num + 2);
			}
			return text2.Substring(num + 2);
		}
		if (fld.Type == SPFieldType.Invalid)
		{
			return fld.GetFieldValue(text).ToString();
		}
		if (fld.Type == SPFieldType.Lookup && (fld as SPFieldLookup).AllowMultipleValues)
		{
			SPFieldLookupValueCollection sPFieldLookupValueCollection = new SPFieldLookupValueCollection(text);
			return sPFieldLookupValueCollection.ToString();
		}
		if (fld.Type == SPFieldType.User && (fld as SPFieldUser).AllowMultipleValues)
		{
			return fld.GetFieldValue(text).ToString();
		}
		return text;
	}

	internal object GetOriginalValue(SPField field)
	{
		object rawValue = m_Items.GetRawValue(field.InternalName, m_iIndex);
		if (rawValue == DBNull.Value)
		{
			if (SPContext.Current != null && SPContext.Current.IsDesignTime)
			{
				return field.PreviewValueTyped;
			}
			return null;
		}
		return ValueFromSafeArrayObject(rawValue, field);
	}

	internal object GetRawValue(SPField field)
	{
		object rawValue = m_Items.GetRawValue(field.InternalName, m_iIndex);
		if (rawValue == DBNull.Value)
		{
			return string.Empty;
		}
		return rawValue;
	}

	internal object GetRawValue(int fieldIndex)
	{
		object rawValue = m_Items.GetRawValue(fieldIndex, m_iIndex);
		if (rawValue == DBNull.Value)
		{
			return string.Empty;
		}
		return rawValue;
	}

	internal void DirtyItem()
	{
		m_bDirtyItem = true;
		m_ItemsFallback = null;
		m_ChangedStatus = false;
		m_ListDict = null;
		m_ExtraSettingsDict = null;
		m_Attachments = null;
		m_strNewBaseName = null;
		m_PropertyArray = null;
		m_htProperties = null;
		m_file = null;
		m_fileInit = false;
		m_folder = null;
		m_folderInit = false;
		m_HasPublishVersion = false;
		m_HasPublishVersionInited = false;
		if (m_lcp != null)
		{
			m_lcp.Dirty();
		}
		m_entityRow = null;
		m_columnMap = null;
	}

	private void EnsureItemIsValid()
	{
		if (!m_bDirtyItem)
		{
			if (-1 == m_iIndex || m_ID == 0)
			{
				return;
			}
			if (!ListItems.IsDirty)
			{
				if (m_uiItemsUpdateVersion == ListItems.UpdateVersion)
				{
					return;
				}
				try
				{
					object rawValue = ListItems.GetRawValue("ID", m_iIndex);
					if (rawValue != null && Convert.ToInt32(rawValue, CultureInfo.InvariantCulture) == m_ID)
					{
						m_uiItemsUpdateVersion = ListItems.UpdateVersion;
						return;
					}
				}
				catch (ArgumentOutOfRangeException)
				{
				}
			}
		}
		bool flag = -1 == m_iIndex || !m_bDirtyItem || ListItems.IsDirty;
		if (m_Items.ListVersion < ParentList.Version)
		{
			m_Items.InvalidateFieldMap();
			m_Items.SetOnlyListItemsStateAsDirty();
			m_ItemsFallback = null;
		}
		if (flag && !HasExternalDataSource)
		{
			m_iIndex = ListItems.GetItemIndexById(m_ID);
			if (m_iIndex < 0)
			{
				throw new SPException(SPResource.GetString("ItemGone", -2130575338));
			}
		}
		else if (!HasExternalDataSource)
		{
			SPQuery sPQuery = new SPQuery(m_Items.QueryInternal);
			sPQuery.SingleItemId = m_ID;
			sPQuery.Query = "<Where><Eq><FieldRef Name=\"ID\"></FieldRef><Value Type=\"Integer\">" + m_ID + "</Value></Eq></Where>";
			sPQuery.ListItemCollectionPosition = null;
			if (sPQuery.ViewFields == null)
			{
				sPQuery.ViewFields = m_Items.ViewFields;
			}
			SPListItem sPListItem = ParentList.GetItems(sPQuery)[0];
			ListItems.CopyRow(sPListItem.ListItems, 0, m_iIndex);
		}
		m_uiItemsUpdateVersion = ListItems.UpdateVersion;
		m_bDirtyItem = false;
	}

	internal void SetValue(string strName, object value, bool protectFields)
	{
		SetValue(strName, value, null, protectFields);
	}

	internal void SetValue(string strName, object value, SPField field, bool protectFields)
	{
		SetValue(strName, value, field, protectFields, skipValidation: false);
	}

	internal void SetValue(string strName, object value, SPField field, bool protectFields, bool skipValidation)
	{
		if (protectFields)
		{
			switch (strName)
			{
			case "_CopySource":
			case "_HasCopyDestinations":
			case "ID":
			case "Restricted":
			case "NoExecute":
			case "ContentVersion":
			case "_ListSchemaVersion":
			case "_Dirty":
			case "_Parsable":
			case "_VirusStatus":
			case "_VirusVendorID":
			case "_VirusInfo":
				throw new SPException(SPResource.GetString("UpdatesToThisFieldNotAllowed"));
			}
		}
		if (strName == "Attachments")
		{
			throw new SPException(SPResource.GetString("AttachmentFieldUpdatesNotAllowed"));
		}
		if (strName == "_ModerationStatus" && !m_ChangedStatus)
		{
			m_OldModStatus = Convert.ToInt32(this["_ModerationStatus"], CultureInfo.InvariantCulture);
			m_ChangedStatus = true;
		}
		if (strName == "BaseName")
		{
			if (GetValue("BaseName") != value)
			{
				Name = value.ToString();
			}
			return;
		}
		if (strName == "FSObjType")
		{
			FileSystemObjectType = (SPFileSystemObjectType)Convert.ToInt32(value, CultureInfo.InvariantCulture);
			return;
		}
		SPField sPField;
		if (field == null)
		{
			EnsureFieldCollection();
			sPField = m_Fields.GetField(strName);
		}
		else
		{
			sPField = field;
		}
		if (sPField.Id == SPBuiltInFieldId.ContentType || sPField.Id == SPBuiltInFieldId.ContentTypeId)
		{
			m_bCtSwitched = true;
		}
		string internalName = sPField.InternalName;
		string text;
		if (value == null)
		{
			text = null;
		}
		else
		{
			switch (sPField.Type)
			{
			case SPFieldType.DateTime:
			{
				DateTime date = ((value == null || !(value is string)) ? ((DateTime)value) : ((m_Items.QueryInternal == null || !m_Items.QueryInternal.DatesInUtc) ? DateTime.Parse(value.ToString(), DateTimeFormatInfo.InvariantInfo) : DateTime.Parse(value.ToString(), DateTimeFormatInfo.InvariantInfo, DateTimeStyles.AdjustToUniversal)));
				string text3 = "yyyy-MM-dd'T'HH:mm:ss'Z'";
				if (sPField.HasExternalDataSource)
				{
					if (!m_Items.QueryInternal.DatesInUtc)
					{
						SPTimeZone timeZone = SPContext.GetContext(sPField.Fields.Web).RegionalSettings.TimeZone;
						date = timeZone.LocalTimeToUTC(date);
					}
					text3 = "yyyy-MM-dd'T'HH:mm:ss.fff'Z'";
				}
				text = date.ToString(text3, DateTimeFormatInfo.InvariantInfo);
				break;
			}
			case SPFieldType.User:
			{
				if (value is SPPrincipal sPPrincipal)
				{
					if (!sPPrincipal.ParentWeb.Site.ID.Equals(Web.Site.ID))
					{
						throw new ArgumentException();
					}
					value = sPPrincipal.ID.ToString(CultureInfo.InvariantCulture);
				}
				text = value.ToString();
				int num3 = SPUtility.StsBinaryCompareIndexOf(text, ";#");
				SPFieldUser sPFieldUser = (SPFieldUser)sPField;
				if (num3 >= 0 && !sPFieldUser.AllowMultipleValues && !SPUtility.StsStartsWith(text, "-1;#"))
				{
					text = text.Substring(0, num3);
				}
				break;
			}
			case SPFieldType.Number:
			case SPFieldType.Currency:
				text = Convert.ToString(value, CultureInfo.InvariantCulture);
				break;
			case SPFieldType.File:
			{
				if (FileSystemObjectType == SPFileSystemObjectType.Folder)
				{
					LeafName = SPResourcePath.FromDecodedUrl(value.ToString());
					return;
				}
				string text2 = value.ToString();
				int num2 = text2.LastIndexOf('.');
				if (num2 > 0)
				{
					LeafName = SPResourcePath.FromDecodedUrl(text2.Substring(0, num2));
				}
				else
				{
					LeafName = SPResourcePath.FromDecodedUrl(text2);
				}
				return;
			}
			case SPFieldType.Lookup:
			{
				SPFieldLookup sPFieldLookup = sPField as SPFieldLookup;
				if (!sPFieldLookup.AllowMultipleValues && value is SPListItem { ID: var iD })
				{
					value = iD.ToString(CultureInfo.InvariantCulture);
				}
				text = value.ToString();
				if (!sPFieldLookup.AllowMultipleValues)
				{
					int num = SPUtility.StsBinaryCompareIndexOf(text, ";#");
					if (num >= 0)
					{
						text = text.Substring(0, num);
					}
				}
				break;
			}
			default:
			{
				if (value == null || !(value is string))
				{
					text = ((!skipValidation) ? sPField.GetValidatedString(value) : ((string)value));
					break;
				}
				object fieldValue = sPField.GetFieldValue((string)value);
				text = ((!skipValidation) ? sPField.GetValidatedString(fieldValue) : fieldValue.ToString());
				break;
			}
			}
		}
		if (m_ListDict == null)
		{
			m_ListDict = new Hashtable();
		}
		m_ListDict[internalName] = text;
	}

	private void SetRequiredInfoForUpdateItem(bool bDocLib, bool bAdd, bool bMigrate)
	{
		//IL_0070: Unknown result type (might be due to invalid IL or missing references)
		//IL_0080: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c6: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d2: Unknown result type (might be due to invalid IL or missing references)
		SPWeb web = Web;
		SPRequest request = web.Request;
		string url = web.Url;
		SPResourcePath path = web.Path;
		if (m_strNewBaseName == null)
		{
			if (bDocLib && bAdd)
			{
				throw new SPException(SPResource.GetString("MissingFileRef"));
			}
			if (bAdd && FileSystemObjectType == SPFileSystemObjectType.Folder && Title != null)
			{
				request.SetVar(url, "owsnewfileref", Title);
			}
		}
		else
		{
			request.SetStorePathVar(SPResourcePath.ToStorePath(path), "owsnewfileref", SPResourcePath.ToStorePath(m_strNewBaseName));
		}
		if (!bAdd)
		{
			SPResourcePath sPResourcePath = SPResourcePath.FromDecodedUrl((string)GetValue("FileRef"));
			if (sPResourcePath == null)
			{
				throw new SPException(SPResource.GetString("MissingFileRef"));
			}
			request.SetStorePathVar(SPResourcePath.ToStorePath(path), "owsfileref", SPResourcePath.ToStorePath(sPResourcePath));
		}
		if (bDocLib && m_Items.List.BaseTemplate == SPListTemplateType.PictureLibrary && FileSystemObjectType == SPFileSystemObjectType.File)
		{
			object value = GetValue("ImageWidth");
			object value2 = GetValue("ImageHeight");
			if (value != null && value2 != null)
			{
				request.SetVar(url, "urn:schemas-microsoft-com:office:office#ImageWidth", value.ToString());
				request.SetVar(url, "urn:schemas-microsoft-com:office:office#ImageHeight", value2.ToString());
			}
		}
		if (m_fsoType != SPFileSystemObjectType.Invalid)
		{
			request.SetVar(url, "Type", Convert.ToString((int)m_fsoType, CultureInfo.InvariantCulture));
		}
		if (m_fsoSortType != SPFileSystemObjectType.Invalid)
		{
			request.SetVar(url, "SortBehavior", Convert.ToString((int)m_fsoSortType, CultureInfo.InvariantCulture));
		}
		if (ModerationInformation != null && m_ChangedStatus)
		{
			if (bDocLib && !bMigrate && (m_ListDict.Count > 2 || (m_ListDict.Count == 2 && !m_ListDict.ContainsKey("_ModerationComments"))))
			{
				throw new SPException(SPResource.GetString("ChangeStateError"));
			}
			if (!bAdd || !bMigrate)
			{
				SPFile file = File;
				if (file != null && (file.CheckOutType == SPFile.SPCheckOutType.Online || file.CheckOutType == SPFile.SPCheckOutType.Offline))
				{
					throw new SPException(SPResource.GetString("ChangeStateCheckoutError"));
				}
			}
			request.SetVar(url, "ChangeApproval", "TRUE");
		}
		else
		{
			request.SetVar(url, "ChangeApproval", "FALSE");
		}
	}

	internal void SetIDForMigration(int id)
	{
		m_ID = id;
	}

	internal void MigrationAddOrUpdate(bool bAddNew, bool bIsPublish, Guid newGuidOnAdd, bool bNoVersion, bool suppressAfterEvents, bool isCopy)
	{
		Guid newGuidOnAdd2 = Guid.Empty;
		if (bAddNew && newGuidOnAdd != Guid.Empty)
		{
			newGuidOnAdd2 = newGuidOnAdd;
		}
		UpdateInternal(isCopy, bPreserveItemVersion: false, newGuidOnAdd2, !isCopy, bIsPublish, bNoVersion, bCheckOut: false, bCheckin: false, suppressAfterEvents, bPreserveItemUIVersion: false, bNoDemote: false);
	}

	internal void Checkout()
	{
		UpdateInternal(bSystem: false, bPreserveItemVersion: true, Guid.Empty, bMigration: false, bPublish: false, bNoVersion: false, bCheckOut: true, bCheckin: false, suppressAfterEvents: false, bPreserveItemUIVersion: false, bNoDemote: false);
	}

	internal void Checkin()
	{
		UpdateInternal(bSystem: false, bPreserveItemVersion: false, Guid.Empty, bMigration: false, bPublish: false, bNoVersion: false, bCheckOut: false, bCheckin: true, suppressAfterEvents: false, bPreserveItemUIVersion: false, bNoDemote: false);
	}

	[ClientCallableExceptionConstraint(FixedId = "9", Condition = "Operation is not supported.", ErrorType = typeof(InvalidOperationException))]
	[ClientCallableExceptionConstraint(FixedId = "saveconflict", ErrorCode = -2130575305, Condition = "Save Conflict. Your changes conflict with those made concurrently by another user. If you want your changes to be applied, click Back in your Web browser, refresh the page, and resubmit your changes.", ErrorType = typeof(SPException))]
	[ClientCallableMethod(ReturnThisObjectState = true, CheckObjectVersion = true)]
	public override void Update()
	{
		UpdateInternal(bSystem: false, bPreserveItemVersion: false, Guid.Empty, bMigration: false, bPublish: false, bNoVersion: false, bCheckOut: false, bCheckin: false, suppressAfterEvents: false, bPreserveItemUIVersion: false, bNoDemote: false);
	}

	public void SystemUpdate()
	{
		UpdateInternal(bSystem: true, bPreserveItemVersion: false, Guid.Empty, bMigration: false, bPublish: false, bNoVersion: false, bCheckOut: false, bCheckin: false, suppressAfterEvents: false, bPreserveItemUIVersion: false, bNoDemote: false);
	}

	[ClientCallableExceptionConstraint(FixedId = "9", Condition = "Operation is not supported.", ErrorType = typeof(InvalidOperationException))]
	[ClientCallableExceptionConstraint(FixedId = "saveconflict", ErrorCode = -2130575305, Condition = "Save Conflict. Your changes conflict with those made concurrently by another user. If you want your changes to be applied, click Back in your Web browser, refresh the page, and resubmit your changes.", ErrorType = typeof(SPException))]
	[ClientCallableMethod(Name = "SystemUpdate", ReturnThisObjectState = true, CheckObjectVersion = true)]
	internal void SystemUpdate_Client()
	{
		if (!DoesUserHavePermissions(SPBasePermissions.ManageLists))
		{
			Guid guid = Guid.Empty;
			Guid guid2 = Guid.Empty;
			if (ParentList != null)
			{
				guid = ParentList.ParentWeb.Site.ID;
				guid2 = ParentList.ID;
			}
			ULS.SendTraceTag(21631381u, ULSCat.msoulscat_WSS_Auth, ULSTraceLevel.Medium, "SystemUpdate_Client: Identity does not have ManageLists. This will result in access denied. SiteId: {0} ListId: {1} ItemId {2}", guid.ToString(), guid2.ToString(), m_ID);
		}
		CheckPermissions(SPBasePermissions.ManageLists);
		SystemUpdate();
	}

	public void SystemUpdate(bool incrementListItemVersion)
	{
		UpdateInternal(bSystem: true, !incrementListItemVersion, Guid.Empty, bMigration: false, bPublish: false, bNoVersion: false, bCheckOut: false, bCheckin: false, suppressAfterEvents: false, bPreserveItemUIVersion: false, bNoDemote: false);
	}

	[ClientCallable]
	public void UpdateOverwriteVersion()
	{
		UpdateInternal(bSystem: false, bPreserveItemVersion: false, Guid.Empty, bMigration: false, bPublish: false, bNoVersion: true, bCheckOut: false, bCheckin: false, suppressAfterEvents: false, bPreserveItemUIVersion: true, bNoDemote: false);
	}

	[ClientCallableMethod(ClientLibraryTargets = ClientLibraryTargets.IntrinsicRESTful)]
	internal void UpdateWithFieldValues()
	{
		if (RESTfulUpdateOperationContext.Current == null)
		{
			throw new InvalidOperationException();
		}
		if (RESTfulUpdateOperationContext.Current.UpdateOperationType != RESTfulUpdateOperationType.Patch)
		{
			throw new InvalidOperationException();
		}
		SetFieldValuesFromRequestValues(ParentList, RESTfulUpdateOperationContext.Current.RequestValues, bCreate: false, RESTfulUpdateOperationContext.Current.EnforceDataValidation);
		Update();
	}

	internal void SetFieldValuesFromRequestValues(SPList list, NamedClientValueCollection requestValues, bool bCreate, bool bEnforceDataValidation)
	{
		SPListItemEntityMetadata sPListItemEntityMetadata = new SPListItemEntityMetadata(list);
		bool flag = false;
		DateTime dateTime = DateTime.MaxValue;
		DateTime dateTime2 = DateTime.MaxValue;
		string text = null;
		string text2 = null;
		string text3 = null;
		foreach (SPListItemEntityScalarPropertyInfo scalarFieldPropInfo in sPListItemEntityMetadata.ScalarFieldPropInfos)
		{
			if ((scalarFieldPropInfo.PropertyInfo.ReadOnly && (!bCreate || !AllowReadonlyFieldValueUpdateInItemCreation(scalarFieldPropInfo.PropertyInfo.OriginalName, list))) || !requestValues.TryGetValue(scalarFieldPropInfo.PropertyInfo.Name, out var value) || value == null)
			{
				continue;
			}
			SPField fieldByInternalName = list.Fields.GetFieldByInternalName(scalarFieldPropInfo.PropertyInfo.OriginalName, bThrowException: false);
			if (fieldByInternalName == null)
			{
				continue;
			}
			if (value.IsNull.HasValue && value.IsNull.Value)
			{
				SetFieldValueFromClientCore(fieldByInternalName.InternalName, null, csomRestIsCsom: false, bEnforceDataValidation);
				continue;
			}
			object obj = value.ConvertTo(scalarFieldPropInfo.PropertyInfo.PropertyType);
			SetFieldValueFromClientCore(fieldByInternalName.InternalName, obj, csomRestIsCsom: false, bEnforceDataValidation);
			if (SPFieldType.AllDayEvent == fieldByInternalName.Type)
			{
				flag = (bool)obj;
			}
			else if (SPBuiltInFieldId.TimeZone == fieldByInternalName.Id)
			{
				text3 = fieldByInternalName.InternalName;
			}
			else if (obj is DateTime)
			{
				if (SPBuiltInFieldId.StartDate == fieldByInternalName.Id)
				{
					dateTime = (DateTime)obj;
					text = fieldByInternalName.InternalName;
				}
				else if (SPBuiltInFieldId.EndDate == fieldByInternalName.Id)
				{
					dateTime2 = (DateTime)obj;
					text2 = fieldByInternalName.InternalName;
				}
			}
		}
		if (!flag)
		{
			return;
		}
		if (DateTime.MaxValue != dateTime && !string.IsNullOrEmpty(text))
		{
			if (dateTime.Kind == DateTimeKind.Utc)
			{
				dateTime = SPContext.Current.RegionalSettings.TimeZone.UTCToLocalTime(dateTime);
			}
			DateTime dateTime3 = new DateTime(dateTime.Year, dateTime.Month, dateTime.Day, 0, 0, 0, 0, new GregorianCalendar(), DateTimeKind.Utc);
			SetFieldValueFromClientCore(text, dateTime3, csomRestIsCsom: false, bEnforceDataValidation);
		}
		if (DateTime.MaxValue != dateTime2 && !string.IsNullOrEmpty(text2))
		{
			if (dateTime2.Kind == DateTimeKind.Utc)
			{
				dateTime2 = SPContext.Current.RegionalSettings.TimeZone.UTCToLocalTime(dateTime2);
			}
			DateTime dateTime4 = new DateTime(dateTime2.Year, dateTime2.Month, dateTime2.Day, 23, 59, 0, 0, new GregorianCalendar(), DateTimeKind.Utc);
			SetFieldValueFromClientCore(text2, dateTime4, csomRestIsCsom: false, bEnforceDataValidation);
		}
		if (!string.IsNullOrEmpty(text3))
		{
			SetFieldValueFromClientCore(text3, 0, csomRestIsCsom: false, bEnforceDataValidation);
		}
	}

	private bool AllowReadonlyFieldValueUpdateInItemCreation(string fieldName, SPList list)
	{
		if (fieldName == "GUID")
		{
			return true;
		}
		SPField fieldByInternalName = list.Fields.GetFieldByInternalName(fieldName, bThrowException: false);
		if (fieldByInternalName != null && fieldByInternalName.HasExternalDataSource)
		{
			return true;
		}
		return false;
	}

	internal void SetExtraInfo(string strName, string strValue, string strNamePrefix)
	{
		if (m_ExtraSettingsDict == null)
		{
			m_ExtraSettingsDict = new Hashtable();
		}
		m_ExtraSettingsDict[strNamePrefix + strName] = strValue;
	}

	private void SetVarFromDict(SPRequest request, string url, Hashtable dict)
	{
		if (dict != null)
		{
			IDictionaryEnumerator enumerator = dict.GetEnumerator();
			while (enumerator.MoveNext())
			{
				object value = enumerator.Value;
				request.SetVar(bstrValue: (value != null) ? value.ToString() : string.Empty, bstrUrl: url, bstrName: "urn:schemas-microsoft-com:office:office#" + enumerator.Key.ToString());
			}
		}
	}

	internal void SetAsStandardListItem()
	{
		m_listItemType = SPListItemType.Standard;
	}

	internal void SetAsDiscussionRoot()
	{
		m_listItemType = SPListItemType.DiscussionRoot;
	}

	internal void SetAsDiscussionReply()
	{
		m_listItemType = SPListItemType.DiscussionReply;
	}

	internal void PrepareItemForUpdate(SPWeb web, bool bMigration, out bool bAdd, ref bool bPublish, ref object objAttachmentNames, ref object objAttachmentContents)
	{
		//IL_034b: Unknown result type (might be due to invalid IL or missing references)
		//IL_035b: Unknown result type (might be due to invalid IL or missing references)
		//IL_049e: Unknown result type (might be due to invalid IL or missing references)
		//IL_04aa: Unknown result type (might be due to invalid IL or missing references)
		SPRequest request = web.Request;
		string url = web.Url;
		SPResourcePath path = web.Path;
		bool expandRecurrence = m_Items.QueryInternal.ExpandRecurrence;
		if (expandRecurrence)
		{
			if (m_ExtraSettingsDict == null && !IsExceptionId)
			{
				throw new SPException(SPResource.GetString("CannotUpdateRecurrentItems"));
			}
			m_iIndex = (IsInstanceId ? (-1) : m_iIndex);
		}
		request.ClearAllVars(url);
		if (m_bCSOMSetField)
		{
			request.SetVar(url, "CSOMSetFieldValue", "TRUE");
			m_bCSOMSetField = false;
		}
		EnsureFieldCollection();
		EnsureItemIsValid();
		bAdd = -1 == m_iIndex && m_bNewItem;
		if (bAdd && !bMigration && m_Items.List.BaseType == SPBaseType.DocumentLibrary && m_fsoType == SPFileSystemObjectType.File)
		{
			throw new SPException(SPResource.GetString("DocumentLibrary"));
		}
		if (bAdd && bMigration && m_fsoType == SPFileSystemObjectType.Folder)
		{
			request.SetVar(url, "IgnoreDeletedFields", "TRUE");
		}
		if (!bAdd && WorkflowTaskUpdateMailUtil.FIsWorkflowTask(this))
		{
			string bstrValue = null;
			bool flag = m_bWorkflowFinalize || (!(bool)this[SPBuiltInFieldId.Completed] && !SPEventManager.EventFiringDisabled);
			if (flag)
			{
				if (m_bWorkflowFinalize)
				{
					bstrValue = "1";
				}
				else
				{
					try
					{
						PermissionSet permissionSet = new PermissionSet(PermissionState.Unrestricted);
						permissionSet.Demand();
					}
					catch (SecurityException e)
					{
						SPWorkflowUtility.TraceChannelException(e);
						throw new SPException(SPResource.GetString("WorkflowTaskUpdateNotAllowedFromUntrustedCode"));
					}
					if (ParentList.Fields.Contains(SPBuiltInFieldId.WorkflowListId) && this[SPBuiltInFieldId.WorkflowListId] != null && !web.Site.WorkflowManager.WorkflowHasVisibleParentItem(web, SPUtility.ObjectToGuid(this[SPBuiltInFieldId.WorkflowInstanceID])))
					{
						throw new SPException(SPResource.GetString("WorkflowTaskMissingParentItemError"));
					}
					if ((int)this[SPBuiltInFieldId.WorkflowVersion] != 1)
					{
						throw new SPException(SPResource.GetString("WorkflowTaskLocked"));
					}
					bstrValue = ((int)this[SPBuiltInFieldId._UIVersion]).ToString(CultureInfo.InvariantCulture);
				}
				m_bWorkflowFinalize = false;
			}
			string text = GenerateEmailBody(bAdd);
			if (text != null)
			{
				request.SetVar(url, "urn:schemas-microsoft-com:office:office#EmailBody", text);
			}
			if (flag)
			{
				request.SetVar(url, "urn:schemas-microsoft-com:office:office#WorkflowVersion", bstrValue);
			}
		}
		request.SetVar(url, "DatesInGregorian", "TRUE");
		if (m_Items.QueryInternal.DatesInUtc)
		{
			request.SetVar(url, "TimesInUTC", "TRUE");
		}
		if ((m_strNewFolderName != null || m_fsoType == SPFileSystemObjectType.Folder) && m_strNewBaseName != null && Fields.GetFieldByInternalName("Title", bThrowException: false) != null && m_ListDict != null && m_ListDict["Title"] == null && (!bMigration || m_fsoType != SPFileSystemObjectType.File))
		{
			m_ListDict["Title"] = SPResourcePath.GetDecodedUrlOrDefault(m_strNewBaseName);
		}
		EnsureProgId();
		SetVarFromDict(request, url, m_ListDict);
		SetVarFromDict(request, url, m_ExtraSettingsDict);
		if (m_strNewFolderName != null)
		{
			request.SetStorePathVar(SPResourcePath.ToStorePath(path), "RootFolder", SPResourcePath.ToStorePath(m_strNewFolderName));
		}
		if (m_Items.List.BaseType == SPBaseType.DocumentLibrary || m_fsoType == SPFileSystemObjectType.Folder || (!bAdd && (!expandRecurrence || !IsInstanceId) && (m_htProperties != null || (m_ListDict != null && m_ListDict.ContainsKey("MetaInfo")))))
		{
			SetRequiredInfoForUpdateItem(m_Items.List.BaseType == SPBaseType.DocumentLibrary, bAdd, bMigration);
		}
		else if (ModerationInformation != null && m_ChangedStatus)
		{
			request.SetVar(url, "ChangeApproval", "TRUE");
			if (ModerationInformation.Status == SPModerationStatusType.Approved && bMigration)
			{
				bPublish = true;
			}
		}
		if (!bAdd && !HasExternalDataSource)
		{
			if (!m_ChangedStatus)
			{
				m_OldModStatus = Convert.ToInt32(this["_ModerationStatus"], CultureInfo.InvariantCulture);
			}
			request.SetVar(url, "owshiddenmodstatus", m_OldModStatus.ToString(CultureInfo.InvariantCulture));
			request.SetVar(url, "owsitemlevel", Convert.ToString(this["_Level"], CultureInfo.InvariantCulture));
			SPResourcePath path2 = SPResourcePath.FromDecodedUrl((string)GetValue("FileRef"));
			if (!string.IsNullOrEmpty(SPResourcePath.GetDecodedUrlOrDefault(path2)))
			{
				request.SetStorePathVar(SPResourcePath.ToStorePath(path), "owsfileref", SPResourcePath.ToStorePath(path2));
			}
		}
		if (SPMeeting.IsMeetingWorkspaceWeb(web))
		{
			web.MeetingInformation.InitInstanceInfo();
		}
		if (m_Attachments != null)
		{
			request.SetVar(url, "attachmentsToBeRecycledFromServer", Attachments.FilesToBeRecycled);
			request.SetVar(url, "attachmentsToBeDeletedFromServer", Attachments.FilesToBeDeleted);
			request.SetVar(url, "attachmentNamesToBeRecycledFromServer", Attachments.FileNamesToBeRecycled);
			request.SetVar(url, "attachmentNamesToBeDeletedFromServer", Attachments.FileNamesToBeDeleted);
			objAttachmentNames = Attachments.FileNamesToBeAdded;
			objAttachmentContents = Attachments.FileContentsToBeAdded;
		}
		if ((!expandRecurrence || !IsInstanceId) && m_htProperties != null)
		{
			SPUtility.UpdateArrayFromHashtable(ref m_PropertyArray, m_htProperties);
		}
	}

	internal void DirtyListItemAfterUpdate(bool failed, bool bAdd, bool bMigration, int ulID)
	{
		if ((!bAdd || !bMigration) && File != null)
		{
			uint version = 0u;
			bool flag = false;
			if (m_copyDests != null && m_copyDests.IsDirty)
			{
				flag = true;
				version = m_copyDests.Update();
			}
			if (m_mskdFlds != null && m_mskdFlds.IsDirty)
			{
				if (flag)
				{
					m_mskdFlds.Update(version);
				}
				else
				{
					m_mskdFlds.Update();
				}
			}
		}
		if (failed)
		{
			return;
		}
		if (bAdd || m_Items.QueryInternal.ExpandRecurrence)
		{
			m_bNewItem = false;
			m_ID = ulID;
			bool datesInUtc = ListItems.QueryInternal != null && ListItems.QueryInternal.DatesInUtc;
			m_Items.SetListItemsStateAsDirty();
			SPFolder rootfolder = null;
			if (m_strNewFolderName != null)
			{
				SPUtility.RecordFolderCreated();
				rootfolder = new SPFolder(Web, m_strNewFolderName, bServerRel: true, Guid.Empty);
			}
			m_Items = new SPListItemCollection(m_Items.List, SPQuery.TrivialItemQuery(m_ID, rootfolder));
			m_ItemsFallback = null;
			m_Items.QueryInternal.DatesInUtc = datesInUtc;
			if (m_bCtSwitched)
			{
				m_bCtSwitched = false;
			}
		}
		else
		{
			Web.Request.ClearAllVars(Web.Url);
			if (bMigration && !m_bCtSwitched)
			{
				SetValue("owshiddenversion", -1, protectFields: false);
				return;
			}
			if (m_bCtSwitched && FileSystemObjectType == SPFileSystemObjectType.Folder)
			{
				m_Items.InvalidateFieldMap();
				m_Items.SetOnlyListItemsStateAsDirty();
				m_bCtSwitched = false;
				m_ItemsFallback = null;
			}
			m_Items.SetListItemStateAsDirty(m_iIndex);
		}
		DirtyItem();
		if (Web.UIVersion < 15 && m_listItemType == SPListItemType.DiscussionReply && bAdd)
		{
			DiscussionListHelpers.HandleDiscussionItemAdded(Web, this);
		}
	}

	internal void AddOrUpdateItem(bool bAdd, bool bSystem, bool bPreserveItemVersion, bool bNoVersion, bool bMigration, bool bPublish, bool bCheckOut, bool bCheckin, Guid newGuidOnAdd, ref int ulID, ref object objAttachmentNames, ref object objAttachmentContents, bool suppressAfterEvents)
	{
		AddOrUpdateItem(bAdd, bSystem, bPreserveItemVersion, bNoVersion, bMigration, bPublish, bCheckOut, bCheckin, newGuidOnAdd, ref ulID, ref objAttachmentNames, ref objAttachmentContents, suppressAfterEvents, null, bPreserveItemUIVersion: false, bNoDemote: false);
	}

	internal void AddOrUpdateItem(bool bAdd, bool bSystem, bool bPreserveItemVersion, bool bNoVersion, bool bMigration, bool bPublish, bool bCheckOut, bool bCheckin, Guid newGuidOnAdd, ref int ulID, ref object objAttachmentNames, ref object objAttachmentContents, bool suppressAfterEvents, string filename, bool bPreserveItemUIVersion, bool bNoDemote)
	{
		if (!bAdd && ParentList != null)
		{
			ParentList.LogByTemplate(SPList.ListUsageKind.ItemSet);
		}
		if (HasExternalDataSource)
		{
			SPUtility.ValidateFormDigest();
			if (m_ListDict == null)
			{
				ULS.SendTraceTag(1680880241u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Verbose, "The item update dictionary is empty. No Add or Update is necessary.");
				return;
			}
			SPListDataSource dataSource = ParentList.DataSource;
			if (bAdd)
			{
				m_bdcid = dataSource.InsertItem(this, m_ListDict);
			}
			else
			{
				dataSource.UpdateItem(this, m_ListDict);
			}
			return;
		}
		SPWeb web = Web;
		SPRequest request = web.Request;
		string url = web.Url;
		ulID = Convert.ToInt32(ID);
		string bstrVersion = null;
		Guid empty = Guid.Empty;
		Guid guid = Guid.Empty;
		string pbstrGuid = null;
		if (bAdd)
		{
			if (newGuidOnAdd != Guid.Empty)
			{
				guid = newGuidOnAdd;
			}
			try
			{
				empty = ItemGuid;
				if (empty != Guid.Empty)
				{
					pbstrGuid = empty.ToString("B").ToUpper(CultureInfo.InvariantCulture);
				}
			}
			catch
			{
			}
		}
		else
		{
			m_ID = ulID;
			bstrVersion = GetValue("owshiddenversion").ToString();
		}
		SPSecurity.SetListInHttpContext(HttpContext.Current, m_Items.List.InternalName);
		SPContext sPContext = null;
		try
		{
			sPContext = SPContext.Current;
		}
		catch (InvalidOperationException)
		{
		}
		if (bAdd)
		{
			request.SetVar(url, "EventProperty#" + SPEventManager.FileSystemObjectTypePropertyName, m_fsoType.ToString());
		}
		if (sPContext != null && sPContext.ContentTypeSetInQueryString && bAdd)
		{
			if (ContentTypeId != SPContentTypeId.Empty)
			{
				request.SetVar(url, "LastUsedContentTypeId", ContentTypeId.ToString());
			}
			SPContentType sPContentType = null;
			try
			{
				sPContentType = sPContext.ContentType;
			}
			catch (InvalidOperationException)
			{
			}
			if (sPContentType != null)
			{
				SPContentTypeId id = sPContentType.Id;
				if (id != SPContentTypeId.Empty)
				{
					request.SetVar(url, "urn:schemas-microsoft-com:office:office#ContentTypeId", id.ToString());
				}
			}
		}
		bool disableAfterEvents = request.SetDisableAfterEvents(suppressAfterEvents);
		SP2DSafeArrayWriter sP2DSafeArrayWriter = new SP2DSafeArrayWriter();
		SP2DSafeArrayWriter sP2DSafeArrayWriter2 = new SP2DSafeArrayWriter();
		SP2DSafeArrayWriter sP2DSafeArrayWriter3 = new SP2DSafeArrayWriter();
		try
		{
			using (bSystem ? SPAuditLog.SuppressActivityLoggingScope.CreateGlobalSuppression() : null)
			{
				request.AddOrUpdateItem(url, m_Items.List.InternalName, bAdd, bSystem, bPreserveItemVersion, bPreserveItemUIVersion, bNoVersion, bNoDemote, ref ulID, ref pbstrGuid, guid, guid != Guid.Empty, bstrVersion, ref objAttachmentNames, ref objAttachmentContents, ref m_PropertyArray, bCheckOut, bCheckin, UnrestrictedUpdate, bMigration, bPublish, filename, (ISP2DSafeArrayWriter)(object)sP2DSafeArrayWriter, (ISP2DSafeArrayWriter)(object)sP2DSafeArrayWriter2, (ISP2DSafeArrayWriter)(object)sP2DSafeArrayWriter3);
			}
		}
		catch (PathTooLongException ex3)
		{
			throw new SPException(ex3.Message);
		}
		catch (SPException ex4)
		{
			switch (ex4.ErrorCode)
			{
			case -2147024872:
				throw new SPException(SPResource.GetString("AttachmentsTooBigError"), ex4.ErrorCode);
			case -2130575163:
			case -2130575162:
			case -2130575161:
				throw new SPListDataValidationException(ParentList, ex4.ErrorCode, sP2DSafeArrayWriter.DataArray);
			case -2130575169:
			{
				SPDuplicateValuesFoundException.SPUniqueFieldsInformation uniqueFieldsInformation = SPDuplicateValuesFoundException.SPUniqueFieldsInformation.DeserializeFromSafeArray(ParentList, sP2DSafeArrayWriter3.DataArray);
				throw new SPDuplicateValuesFoundException(ex4.ErrorCode, uniqueFieldsInformation);
			}
			case -2130575159:
			{
				SPInvalidLookupValuesException.SPInvalidLookupFieldsInformation invalidLookupValuesInformation = SPInvalidLookupValuesException.SPInvalidLookupFieldsInformation.DeserializeFromSafeArray(ParentList, sP2DSafeArrayWriter2.DataArray);
				throw new SPInvalidLookupValuesException(ex4.ErrorCode, invalidLookupValuesInformation);
			}
			case -2147023080:
			case -2130575282:
			case -2130245277:
			case -2130239147:
				SPUtility.SetupOverQuotaWorkItem(ParentList.ParentWeb);
				ULS.SendTraceTag(5637529u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "SpListItem created over quota work item for web {0}", ParentList.ParentWeb.ID);
				throw;
			default:
				throw;
			}
		}
		finally
		{
			request.SetDisableAfterEvents(disableAfterEvents);
		}
	}

	internal void UpdateInternal(bool bSystem, bool bPreserveItemVersion, Guid newGuidOnAdd, bool bMigration, bool bPublish, bool bNoVersion, bool bCheckOut, bool bCheckin, bool suppressAfterEvents, bool bPreserveItemUIVersion, bool bNoDemote)
	{
		UpdateInternal(bSystem, bPreserveItemVersion, newGuidOnAdd, bMigration, bPublish, bNoVersion, bCheckOut, bCheckin, suppressAfterEvents, null, bPreserveItemUIVersion, bNoDemote);
	}

	internal void UpdateInternal(bool bSystem, bool bPreserveItemVersion, Guid newGuidOnAdd, bool bMigration, bool bPublish, bool bNoVersion, bool bCheckOut, bool bCheckin, bool suppressAfterEvents, string filename, bool bPreserveItemUIVersion, bool bNoDemote)
	{
		using SPReliabilityMonitor sPReliabilityMonitor = new SPReliabilityMonitor("ListItemUpdate", TaggingUtilities.ReserveTag(4248667u), TaggingUtilities.ReserveTag(4248668u), TaggingUtilities.ReserveTag(4536074u), PCID.SPListItemUpdateStart, PCID.SPListItemUpdateSuccess);
		try
		{
			ULS.SendTraceTag(3536712u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "SPListItem.UpdateInternal Start");
			if (ParentList != null && ParentList.BaseTemplate == SPListTemplateType.DiscussionBoard)
			{
				if (m_listItemType == SPListItemType.DiscussionRoot && -1 == m_iIndex && m_bNewItem)
				{
					CreateNewDiscussionRoot(bSystem, bPreserveItemVersion, newGuidOnAdd, bMigration, bPublish, bNoVersion, bCheckOut, bCheckin);
					sPReliabilityMonitor.Success();
					return;
				}
				if (Web.UIVersion < 15)
				{
					DiscussionListHelpers.HandleDiscussionItemUpdated(this);
				}
			}
			if (m_bNewItem && ContentTypeId.IsChildOf(new SPContentTypeId("0x0120D520")))
			{
				SortType = SPFileSystemObjectType.File;
			}
			object objAttachmentNames = null;
			object objAttachmentContents = null;
			PrepareItemForUpdate(Web, bMigration, out var bAdd, ref bPublish, ref objAttachmentNames, ref objAttachmentContents);
			bool failed = false;
			int ulID = 0;
			try
			{
				AddOrUpdateItem(bAdd, bSystem, bPreserveItemVersion, bNoVersion, bMigration, bPublish, bCheckOut, bCheckin, newGuidOnAdd, ref ulID, ref objAttachmentNames, ref objAttachmentContents, suppressAfterEvents, filename, bPreserveItemUIVersion, bNoDemote);
			}
			catch (SPException)
			{
				failed = true;
				throw;
			}
			finally
			{
				DirtyListItemAfterUpdate(failed, bAdd, bMigration, ulID);
			}
			sPReliabilityMonitor.Success();
		}
		catch (Exception ex2)
		{
			if (ex2 is SPException)
			{
				SPException ex3 = ex2 as SPException;
				if (ex3 is SPListDataValidationException)
				{
					sPReliabilityMonitor.ExpectedFailure(TaggingUtilities.ReserveTag(4536065u), ex2);
				}
				else if (ex3 is SPDuplicateValuesFoundException)
				{
					sPReliabilityMonitor.ExpectedFailure(TaggingUtilities.ReserveTag(4536066u), ex2);
				}
				else if (ex3 is SPInvalidPropertyException)
				{
					sPReliabilityMonitor.ExpectedFailure(TaggingUtilities.ReserveTag(4536067u), ex2);
				}
				else if (!string.IsNullOrWhiteSpace(ex3.Message) && ex3.Message.Equals(SPResource.GetString("DocumentLibrary"), StringComparison.CurrentCulture))
				{
					sPReliabilityMonitor.ExpectedFailure(TaggingUtilities.ReserveTag(6112517u), ex2);
				}
				else
				{
					switch (ex3.ErrorCode)
					{
					case -2130575339:
					case -2130575305:
					case -2130246326:
						sPReliabilityMonitor.ExpectedFailure(TaggingUtilities.ReserveTag(4536068u), ex2);
						break;
					case -2130575338:
						sPReliabilityMonitor.ExpectedFailure(TaggingUtilities.ReserveTag(4536069u), ex2);
						break;
					case -2130575276:
						sPReliabilityMonitor.ExpectedFailure(TaggingUtilities.ReserveTag(4536070u), ex2);
						break;
					case -2130575257:
					case -2130247151:
					case -2130245374:
					case -2130245363:
						sPReliabilityMonitor.ExpectedFailure(TaggingUtilities.ReserveTag(4536071u), ex2);
						break;
					case -2130575336:
					case -2130575335:
					case -2130575334:
					case -2130575333:
					case -2130575332:
					case -2130575331:
					case -2130575330:
					case -2130575329:
					case -2130575328:
					case -2130575327:
						sPReliabilityMonitor.ExpectedFailure(TaggingUtilities.ReserveTag(4536072u), ex2);
						break;
					case -2147023080:
					case -2130575282:
					case -2130245277:
					case -2130239147:
						sPReliabilityMonitor.ExpectedFailure(TaggingUtilities.ReserveTag(4845984u), ex2);
						break;
					case -2130247057:
						sPReliabilityMonitor.ExpectedFailure(TaggingUtilities.ReserveTag(5615885u), ex2);
						break;
					case -2130575245:
						sPReliabilityMonitor.ExpectedFailure(TaggingUtilities.ReserveTag(6112518u), ex2);
						break;
					case -2130575306:
						sPReliabilityMonitor.ExpectedFailure(TaggingUtilities.ReserveTag(7648595u), ex2);
						break;
					case -2130245361:
						sPReliabilityMonitor.ExpectedFailure(TaggingUtilities.ReserveTag(9286111u), ex2);
						break;
					}
				}
			}
			else if (ex2 is UnauthorizedAccessException)
			{
				sPReliabilityMonitor.ExpectedFailure(TaggingUtilities.ReserveTag(4536073u), ex2);
			}
			sPReliabilityMonitor.UnexpectedFailure(ex2);
			throw;
		}
	}

	private void CreateNewDiscussionRoot(bool bSystem, bool bPreserveItemVersion, Guid newGuidOnAdd, bool bMigration, bool bPublish, bool bNoVersion, bool bCheckOut, bool bCheckin)
	{
		ULS.SendTraceTag(3465311u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Monitorable, "SPListItem.CreateNewDiscussionRoot: begin");
		m_listItemType = SPListItemType.Standard;
		if (Web.UIVersion < 15)
		{
			DiscussionListHelpers.HandleDiscussionItemAdded(Web, this);
		}
		string text = Name;
		if (string.IsNullOrEmpty(text))
		{
			text = Title;
		}
		if (!string.IsNullOrEmpty(text))
		{
			text = SPUtility.SanitizeFilenameAndTruncate(text, string.Empty, SPGlobal.MAX_LEAFNAME_LENGTH + 1, !SPUtilityInternal.AllowPoundPercentInPathKillSwitchActivated() && Web.IsPoundPercentLegalInStorePath);
		}
		if (string.IsNullOrEmpty(text))
		{
			text = SPResource.GetString("NoTitle");
		}
		SPUtility.AddUniqueFile(text, string.Empty, SPGlobal.MAX_LEAFNAME_LENGTH, !SPUtilityInternal.AllowPoundPercentInPathKillSwitchActivated() && Web.IsPoundPercentLegalInStorePath, delegate(string name)
		{
			ULS.SendTraceTag(3465312u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Monitorable, "SPListItem.CreateNewDiscussionRoot: AddUniqueFile Delegate begin");
			Name = name;
			UpdateInternal(bSystem, bPreserveItemVersion, newGuidOnAdd, bMigration, bPublish, bNoVersion, bCheckOut, bCheckin, suppressAfterEvents: false, bPreserveItemUIVersion: false, bNoDemote: false);
			ULS.SendTraceTag(3465313u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Monitorable, "SPListItem.CreateNewDiscussionRoot: AddUniqueFile Delegate success");
			return true;
		});
		ULS.SendTraceTag(3465314u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Monitorable, "SPListItem.CreateNewDiscussionRoot: success");
	}

	internal void DirtyWorkflowsCache()
	{
		if (m_workflows != null)
		{
			m_workflows.MakeDirty();
		}
	}

	public void EnsureWorkflowInformation()
	{
		EnsureWorkflowInformation(retrieveAssociations: true, retrieveWorkflows: true);
	}

	public void EnsureWorkflowInformation(bool retrieveAssociations, bool retrieveWorkflows)
	{
		GWFDI gWFDI = GWFDI.None;
		if (retrieveAssociations && DirtyListWorkflowAssociatons)
		{
			gWFDI |= GWFDI.ListAssoc;
		}
		if (retrieveAssociations && DirtyContentTypeWorkflowAssociatons)
		{
			gWFDI |= GWFDI.CTAssoc;
		}
		if (retrieveWorkflows && DirtyWorkflows)
		{
			gWFDI |= GWFDI.Workflows;
		}
		if (gWFDI == GWFDI.None)
		{
			return;
		}
		uint pdwColCountListAssoc = 0u;
		uint pdwRowCountListAssoc = 0u;
		object pvarDataSetListAssoc = null;
		uint pdwColCountCTAssoc = 0u;
		uint pdwRowCountCTAssoc = 0u;
		object pvarDataSetCTAssoc = null;
		uint pdwColCountWorkflows = 0u;
		uint pdwRowCountWorkflows = 0u;
		object pvarDataSetWorkflows = null;
		SPRequest request = Web.Request;
		request.GetWorkflowDataForItemAsSafeArrays(Web.Url, ParentList.InternalName, ID, ContentTypeId.ToByteArray(), (int)gWFDI, 4095, 0, out pdwColCountListAssoc, out pdwRowCountListAssoc, out pvarDataSetListAssoc, out pdwColCountCTAssoc, out pdwRowCountCTAssoc, out pvarDataSetCTAssoc, out pdwColCountWorkflows, out pdwRowCountWorkflows, out pvarDataSetWorkflows);
		if ((gWFDI & GWFDI.ListAssoc) != GWFDI.None)
		{
			((SPListWorkflowAssociationCollection)ParentList.WorkflowAssociations).InitFromArrData(pdwColCountListAssoc, pdwRowCountListAssoc, pvarDataSetListAssoc);
		}
		if ((gWFDI & GWFDI.CTAssoc) != GWFDI.None)
		{
			((SPContentTypeWorkflowAssociationCollection)ContentType.WorkflowAssociations).InitFromArrData(pdwColCountCTAssoc, pdwRowCountCTAssoc, pvarDataSetCTAssoc);
		}
		if ((gWFDI & GWFDI.Workflows) != GWFDI.None)
		{
			if (m_workflows == null)
			{
				m_workflows = new SPWorkflowCollection(this);
			}
			m_workflows.InitFromArrData(pdwColCountWorkflows, pdwRowCountWorkflows, pvarDataSetWorkflows);
		}
	}

	private Guid DeleteCore(DeleteOp deleteOp, bool ignoreCompliancePolicy = false)
	{
		if (m_Items.QueryInternal.ExpandRecurrence)
		{
			throw new SPException(SPResource.GetString("CannotUpdateRecurrentItems"));
		}
		using SPReliabilityMonitor sPReliabilityMonitor = new SPReliabilityMonitor("ListItemDelete", TaggingUtilities.ReserveTag(4248670u), TaggingUtilities.ReserveTag(4248671u), TaggingUtilities.ReserveTag(4536078u));
		try
		{
			if (ParentList.BaseType == SPBaseType.DocumentLibrary)
			{
				m_Items.SetFileRefForDeleteDocLibItem(this);
			}
			else if (Web.UIVersion < 15 && ParentList.BaseTemplate == SPListTemplateType.DiscussionBoard)
			{
				DiscussionListHelpers.HandleDiscussionItemDeleted(Web, ParentList, this);
			}
			SPSecurity.SetListInHttpContext(HttpContext.Current, ParentList.InternalName);
			bool isDirty = m_Items.IsDirty;
			m_Items.SetIsDirty(bDirty: false);
			if (ContentType != null && ContentType.Name != null)
			{
				Web.Request.SetVar(Web.Url, "EventContentTypeName", ContentType.Name);
			}
			if (isDirty)
			{
				m_Items.SetIsDirty(isDirty);
			}
			Web.Request.DeleteItem(Web.Url, ParentList.InternalName, ID, (uint)deleteOp, UnrestrictedUpdate, ignoreCompliancePolicy, out var pgDeleteTransactionId);
			m_Items.SetListItemsStateAsDirty();
			m_bDirtyItem = true;
			m_ItemsFallback = null;
			sPReliabilityMonitor.Success();
			return pgDeleteTransactionId;
		}
		catch (Exception ex)
		{
			if (ex is SPException)
			{
				SPException ex2 = ex as SPException;
				switch (ex2.ErrorCode)
				{
				case -2130575306:
					sPReliabilityMonitor.ExpectedFailure(TaggingUtilities.ReserveTag(4536075u), ex);
					break;
				case -2130575338:
					sPReliabilityMonitor.ExpectedFailure(TaggingUtilities.ReserveTag(4536076u), ex);
					break;
				}
			}
			else if (ex is UnauthorizedAccessException)
			{
				sPReliabilityMonitor.ExpectedFailure(TaggingUtilities.ReserveTag(4536077u), ex);
			}
			sPReliabilityMonitor.UnexpectedFailure(ex);
			throw;
		}
	}

	[ClientCallableExceptionConstraint(FixedId = "4", Condition = "Operation is not supported.Cannot find the Entity Instance to delete.", ErrorType = typeof(InvalidOperationException))]
	[ClientCallableMethod(Name = "DeleteObject", RemoveThisObjectFromParentCollection = true)]
	public override void Delete()
	{
		if (HasExternalDataSource)
		{
			SPUtility.ValidateFormDigest();
			string bdcid = (string)GetValue("BdcIdentity");
			SPListDataSource dataSource = ParentList.DataSource;
			dataSource.DeleteItem(bdcid);
		}
		else
		{
			DeleteCore(DeleteOp.Delete);
		}
	}

	internal void DeleteByRetention()
	{
		if (!Web.CurrentUser.UserToken.IsSystemAccount)
		{
			ULS.SendTraceTag(24508321u, ULSCat.msoulscat_WSS_Files, ULSTraceLevel.Unexpected, "Delete  with ignoreCompliancePolicy for file {0} by non-admin user", Url);
			throw new UnauthorizedAccessException(SPResource.GetString("NeedToBeSiteAdmin"));
		}
		if (HasExternalDataSource)
		{
			SPExternalList.ThrowNotSupportedExceptionForMethod("DeleteByRetention", GetType());
		}
		DeleteCore(DeleteOp.Delete, ignoreCompliancePolicy: true);
	}

	[ClientCallableExceptionConstraint(FixedId = "2", ErrorCode = -2130575338, Condition = "Item does not exist.The page you selected contains an item that does not exist.  It may have been deleted by another user.", ErrorType = typeof(SPException))]
	[ClientCallableExceptionConstraint(FixedId = "3", Condition = "Method 'Recycle' is not supported on Microsoft.SharePoint.SPListItem for external lists.", ErrorType = typeof(NotSupportedException))]
	[ClientCallableMethod(RemoveThisObjectFromParentCollection = true)]
	public Guid Recycle()
	{
		if (HasExternalDataSource)
		{
			SPExternalList.ThrowNotSupportedExceptionForMethod("Recycle", GetType());
		}
		return DeleteCore(DeleteOp.Recycle);
	}

	internal Guid RecycleByRetention()
	{
		if (!Web.CurrentUser.UserToken.IsSystemAccount)
		{
			ULS.SendTraceTag(24508322u, ULSCat.msoulscat_WSS_Files, ULSTraceLevel.Unexpected, "Recycle  with ignoreCompliancePolicy for file {0} by non-admin user", Url);
			throw new UnauthorizedAccessException(SPResource.GetString("NeedToBeSiteAdmin"));
		}
		if (HasExternalDataSource)
		{
			SPExternalList.ThrowNotSupportedExceptionForMethod("RecycleByRetention", GetType());
		}
		return DeleteCore(DeleteOp.Recycle, ignoreCompliancePolicy: true);
	}

	public void CopyFrom(string sourceUrl)
	{
		if (sourceUrl == null || sourceUrl.Length == 0)
		{
			throw new ArgumentException();
		}
		if (HasExternalDataSource)
		{
			SPExternalList.ThrowNotSupportedExceptionForMethod("CopyFrom", GetType());
		}
		SPCopy.CopyIntoItem(SPResourcePath.FromNonCanonicalUrl(sourceUrl), this);
	}

	public void CopyFrom(string sourceUrl, Hashtable properties, byte[] stream)
	{
		if (sourceUrl == null || sourceUrl.Length == 0 || properties == null || stream == null)
		{
			throw new ArgumentException();
		}
		if (HasExternalDataSource)
		{
			SPExternalList.ThrowNotSupportedExceptionForMethod("CopyFrom", GetType());
		}
		using Stream stream2 = new MemoryStream(stream);
		SPCopy.CopyIntoItem(sourceUrl, this, properties, stream2, saveStream: true, SPFileCollectionAddParameters.Empty);
	}

	public void CopyTo(string destinationUrl)
	{
		if (destinationUrl == null || destinationUrl.Length == 0)
		{
			throw new ArgumentException();
		}
		if (HasExternalDataSource)
		{
			SPExternalList.ThrowNotSupportedExceptionForMethod("CopyTo", GetType());
		}
		SPCopy.CopyIntoItem(this, SPResourcePath.FromNonCanonicalUrl(destinationUrl));
	}

	public static void Copy(string sourceUrl, string destinationUrl)
	{
		if (sourceUrl == null || sourceUrl.Length == 0 || destinationUrl == null || destinationUrl.Length == 0)
		{
			throw new ArgumentException();
		}
		SPCopy.CopyIntoItem(sourceUrl, destinationUrl);
	}

	public static void Copy(string sourceUrl, string destinationUrl, Hashtable properties, byte[] stream)
	{
		if (sourceUrl == null || sourceUrl.Length == 0 || destinationUrl == null || destinationUrl.Length == 0 || properties == null || stream == null)
		{
			throw new ArgumentException();
		}
		using Stream stream2 = new MemoryStream(stream);
		SPCopy.CopyIntoItem(SPResourcePath.FromNonCanonicalUrl(sourceUrl), SPResourcePath.FromNonCanonicalUrl(destinationUrl), properties, stream2);
	}

	public void UnlinkFromCopySource()
	{
		try
		{
			SetValue("_CopySource", "", protectFields: false);
		}
		catch (ArgumentException)
		{
		}
	}

	private void CalculateEffectivePermMask(SPBasePermissions permIn)
	{
		SPBasePermissions sPBasePermissions = SPBasePermissions.ManageLists | SPBasePermissions.AddAndCustomizePages;
		if ((ParentList.Flags & 0x20000) != 0 && (permIn & sPBasePermissions) != sPBasePermissions)
		{
			permIn &= SPBasePermissions.ViewListItems | SPBasePermissions.OpenItems | SPBasePermissions.ViewVersions | SPBasePermissions.ViewFormPages | SPBasePermissions.Open | SPBasePermissions.ViewPages | SPBasePermissions.CreateSSCSite | SPBasePermissions.BrowseUserInfo | SPBasePermissions.UseClientIntegration | SPBasePermissions.UseRemoteAPIs | SPBasePermissions.CreateAlerts;
		}
		if (ParentList is SPDocumentLibrary && ((SPDocumentLibrary)ParentList).IsCatalog)
		{
			if ((permIn & sPBasePermissions) != sPBasePermissions)
			{
				permIn &= SPBasePermissions.ViewListItems | SPBasePermissions.OpenItems | SPBasePermissions.ViewVersions | SPBasePermissions.ViewFormPages | SPBasePermissions.Open | SPBasePermissions.ViewPages | SPBasePermissions.CreateSSCSite | SPBasePermissions.BrowseUserInfo | SPBasePermissions.UseClientIntegration | SPBasePermissions.UseRemoteAPIs | SPBasePermissions.CreateAlerts | SPBasePermissions.EnumeratePermissions;
			}
		}
		else if (ParentList.ID == Web.UserInfoListId)
		{
			SPContentTypeId id = (SPContentTypeId)GetValue("ContentTypeId");
			bool bIsPeople = (SPBuiltInContentTypeId.Person.IsParentOf(id) ? true : false);
			permIn = (SPBasePermissions)Web.Request.GetListItemPerm(Web.Url, ParentList.InternalName, ID, bIsPeople);
		}
		_ = m_EffectivePermMaskCalculated;
		m_EffectivePermMask = permIn;
		m_EffectivePermMaskCalculated = true;
	}

	public bool DoesUserHavePermissionsForUI(SPBasePermissions permissionMask)
	{
		if (permissionMask != SPBasePermissions.EmptyMask)
		{
			return (EffectiveBasePermissionsForUI & permissionMask) == permissionMask;
		}
		return true;
	}

	public bool DoesUserHavePermissions(SPUser user, SPBasePermissions permissionMask)
	{
		if (IsNew)
		{
			throw new InvalidOperationException();
		}
		return SPUtility.DoesUserHavePermissions(user, permissionMask, this);
	}

	public override SPBasePermissions GetUserEffectivePermissions(string userName)
	{
		if (IsNew)
		{
			throw new InvalidOperationException();
		}
		return SPUtility.GetPermissions(userName, ParentList.ParentWeb, this, useCache: false);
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
		if (IsNew)
		{
			throw new InvalidOperationException();
		}
		return SPUtility.GetPermissionsOptimized(user, ParentList.ParentWeb, this);
	}

	public override SPPermissionInfo GetUserEffectivePermissionInfo(string userName)
	{
		if (IsNew)
		{
			throw new InvalidOperationException();
		}
		return SPUtility.GetPermissionInfo(userName, ParentList.ParentWeb, this);
	}

	internal override SPReusableAcl GetReusableAcl(bool requirePermissionCheck, bool useCache)
	{
		if (useCache && !requirePermissionCheck)
		{
			if (m_acl == null)
			{
				m_acl = new SPReusableAcl(Web.Request, Web.DefaultUrl, SecurableObjectImpl.ScopeId, requirePermissionCheck);
			}
			return m_acl;
		}
		return new SPReusableAcl(Web.Request, Web.DefaultUrl, SecurableObjectImpl.ScopeId, requirePermissionCheck);
	}

	[ClientCallableMethod(IsBeta = true)]
	public void SetCommentsDisabled(bool value)
	{
		using SPReliabilityMonitor sPReliabilityMonitor = new SPReliabilityMonitor("SPListItem.SetCommentsDisabled", TaggingUtilities.ReserveTag(22904962u), TaggingUtilities.ReserveTag(22904963u), TaggingUtilities.ReserveTag(22904964u));
		if (!ParentList.CommentsSupported)
		{
			sPReliabilityMonitor.ExpectedFailure(TaggingUtilities.ReserveTag(22904965u), "Comments not supported in this item");
			throw new InvalidOperationException(SPResource.GetString("CannotSetCommentsDisabled"));
		}
		if (!DoesUserHavePermissions(SPBasePermissions.EditListItems))
		{
			sPReliabilityMonitor.ExpectedFailure(TaggingUtilities.ReserveTag(22904966u), "Not enough permissions to disable comments.");
			SPGlobal.HandleUnauthorizedAccessException(new UnauthorizedAccessException());
		}
		try
		{
			using (ISPCommentStorage iSPCommentStorage = SPCommentStorageFactory.GetCommentStorage(this))
			{
				iSPCommentStorage.SetCommentsDisabled(this, value);
				commentsDisabled = value;
			}
			sPReliabilityMonitor.Success();
		}
		catch (SPException ex)
		{
			if (ex.ErrorCode == -2130575305)
			{
				sPReliabilityMonitor.ExpectedFailure(TaggingUtilities.ReserveTag(23963597u), ex);
			}
			else
			{
				sPReliabilityMonitor.UnexpectedFailure(TaggingUtilities.ReserveTag(23963598u), ex);
			}
			throw;
		}
		catch (Exception ex2)
		{
			sPReliabilityMonitor.UnexpectedFailure(ex2);
			throw;
		}
	}

	internal void SetCommentFlags(int value)
	{
		if (!DoesUserHavePermissions(SPBasePermissions.EditListItems))
		{
			SPGlobal.HandleUnauthorizedAccessException(new UnauthorizedAccessException());
		}
		try
		{
			using SPSqlCommand sPSqlCommand = SPStoredProceduresContent.proc_SetCommentFlags(Web.Site.ID, UniqueId, value, null);
			Web.Site.SqlSession.ExecuteNonQuery(sPSqlCommand);
		}
		catch (Exception ex)
		{
			ULS.SendTraceTag(34669851u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.High, "SetCommentFlags: Failed to set the flags. Exception: {0}.", ex);
			throw;
		}
	}

	private void EnsureProgId()
	{
		try
		{
			if (m_iIndex != -1 || ParentList.BaseType != SPBaseType.DocumentLibrary || !ParentList.AllowContentTypes)
			{
				return;
			}
			if (!string.IsNullOrEmpty(ProgId))
			{
				ProgId = ProgId;
				return;
			}
			SPContentType sPContentType = null;
			try
			{
				string text = (string)GetValue(SPBuiltInFieldId.ContentType, bThrowException: false);
				if (!string.IsNullOrEmpty(text))
				{
					sPContentType = ParentList.ContentTypes[text];
				}
			}
			catch (ArgumentException)
			{
			}
			if (sPContentType == null)
			{
				try
				{
					sPContentType = ContentType;
				}
				catch (ArgumentException)
				{
				}
			}
			if (sPContentType != null && !string.IsNullOrEmpty(sPContentType.ProgId))
			{
				ProgId = sPContentType.ProgId;
			}
		}
		catch
		{
		}
	}

	internal static bool FieldHasValue(SPField field, object value)
	{
		return field?.HasValue(value) ?? true;
	}

	internal bool FieldHasValue(string internalName, SPField field)
	{
		object obj = null;
		try
		{
			obj = GetValue(internalName);
		}
		catch (ArgumentException)
		{
			return false;
		}
		return FieldHasValue(field, obj);
	}

	internal string GenerateEmailBody(bool bAdd)
	{
		try
		{
			if (m_ListDict == null)
			{
				return null;
			}
			bool isComplete = m_ListDict.ContainsKey("Completed") && Convert.ToBoolean((string)m_ListDict["Completed"], CultureInfo.InvariantCulture);
			object originalValue = GetOriginalValue(m_Fields[SPBuiltInFieldId.AssignedTo]);
			string assigneeBefore = ((bAdd || originalValue == null) ? null : originalValue.ToString());
			object obj = m_ListDict["AssignedTo"];
			string assigneeAfter = ((obj == null) ? null : m_ListDict["AssignedTo"].ToString());
			return WorkflowTaskUpdateMailUtil.GenerateEmailBodyForTaskUpdate(this, isComplete, assigneeBefore, assigneeAfter);
		}
		catch
		{
			return null;
		}
	}

	[PoundPercentUnsafe(Message = "Use SetParentFolderForNewListItem(SPResourcePath url) instead", ID = "971c5475-b939-447a-9773-988b3487579f")]
	internal void SetParentFolderForNewListItem(string url)
	{
		if (!IsNew)
		{
			throw new InvalidOperationException();
		}
		m_strNewFolderName = SPResourcePath.FromDecodedUrl(Web.GetServerRelativeUrlFromUrl(url, includeQueryString: false, canonicalizeUrl: true));
	}

	internal void SetParentFolderForNewListItem(SPResourcePath url)
	{
		if (!IsNew)
		{
			throw new InvalidOperationException();
		}
		m_strNewFolderName = Web.GetServerRelativeUrlFromUrl(url, includeQueryString: true, canonicalizeUrl: false);
	}

	private void CallPolicyInformationMethod(object[] args)
	{
		DelegateControl delegateControl = new DelegateControl();
		delegateControl.ControlId = "PolicyInformationControl";
		try
		{
			ULS.SendTraceTag(6944841u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "SPListItem - Calling policy information delegate control with method: " + args[0]);
			delegateControl.CreateChildControlsInternal();
			delegateControl.CallFormInitForChildren(new KeyValuePair<object, object>(this, args));
		}
		catch (Exception ex)
		{
			ULS.SendTraceTag(6944842u, ULSCat.msoulscat_WSS_WebParts, ULSTraceLevel.High, "Error when creating delegate control '" + delegateControl.ControlId + "' : " + ex.ToString());
			throw;
		}
	}

	internal SharedWithUserCollection FetchSharedWithArray(DateTime time, bool bSharedByUser)
	{
		if (Web.SiteUserInfoList.ItemCount > SPWeb.UserInfoListLargeLimit)
		{
			ULS.SendTraceTag(9286112u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "UserInfo list is too large to fetch shared with user info at Web {0}, site {1}", Web.ID, Web.Site.ID);
			return null;
		}
		string sharedWithDetails = SharedWithDetails;
		if (string.IsNullOrEmpty(sharedWithDetails))
		{
			return null;
		}
		try
		{
			JavaScriptSerializer javaScriptSerializer = new JavaScriptSerializer();
			Dictionary<string, SharedWithDetail> dictionary = javaScriptSerializer.Deserialize<Dictionary<string, SharedWithDetail>>(sharedWithDetails);
			List<string> list = new List<string>();
			foreach (KeyValuePair<string, SharedWithDetail> item in dictionary)
			{
				if (Math.Abs((time - item.Value.dateTime).TotalMilliseconds) < 1000.0)
				{
					if (list.Count == 0 && bSharedByUser)
					{
						list.Add(item.Value.LoginName);
						break;
					}
					list.Add(item.Key);
				}
			}
			SharedWithUserCollection sharedWithUserCollection = new SharedWithUserCollection();
			foreach (string item2 in list)
			{
				SPUser sPUser = ParentList.ParentWeb.SiteUsers.GetByLoginNoThrow(item2);
				if (sPUser == null)
				{
					sPUser = ParentList.ParentWeb.SiteUsers.GetByEmailCore(item2, bNoThrow: true);
				}
				if (sPUser != null)
				{
					SharedWithUser sharedWithUser = new SharedWithUser();
					sharedWithUser.Email = sPUser.Email;
					sharedWithUser.Name = sPUser.Name;
					sharedWithUserCollection.Add(sharedWithUser);
				}
				else
				{
					ULS.SendTraceTag(9286113u, ULSCat.msoulscat_WSS_ApplicationAuthentication, ULSTraceLevel.Medium, "Can't resolve User Name for LoginName: {0}", item2);
				}
			}
			return sharedWithUserCollection;
		}
		catch (Exception ex)
		{
			ULS.SendTraceTag(9286114u, ULSCat.msoulscat_WSS_ApplicationAuthentication, ULSTraceLevel.Medium, "Metadata couldn't be parsed as JSON object. Exception: {0}", ex.ToString());
			return null;
		}
	}

	private void ThrowIfNullProperties()
	{
		if (Properties == null)
		{
			throw new FileNotFoundException(SPResource.GetString(CultureInfo.CurrentUICulture, "FileNotFound"));
		}
	}

	internal bool TryWriteAsOData(ServerStub serverStub, Uri path, ODataWriter writer, RESTfulQuery query, ProxyContext proxyContext)
	{
		//IL_0010: Unknown result type (might be due to invalid IL or missing references)
		//IL_0016: Expected O, but got Unknown
		//IL_009a: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a0: Expected O, but got Unknown
		ODataEntry val = new ODataEntry();
		if (ODataMetadataHelper.IsJsonLight(proxyContext.MetadataLevel))
		{
			JsonLightUtility.LightupJsonLightWriter((ODataItem)(object)val, proxyContext, null, ParentList.ListItemEntityTypeFullName, SPListItemEntityMetadata.GetEntitySetFullNameFromListItemEntityTypeName(SPListItemEntityMetadata.GetListItemEntityTypeName(ParentList)));
		}
		val.Id = Microsoft.SharePoint.Client.Utility.GetUniqueODataId();
		if (path == null)
		{
			path = SPObjectUrlPath.GetUrlPath(this);
		}
		val.EditLink = path;
		val.TypeName = ParentList.ListItemEntityTypeFullName;
		if (ODataMetadataHelper.ShouldAddTypeNameAnnotation(proxyContext.MetadataLevel))
		{
			SerializationTypeNameAnnotation val2 = new SerializationTypeNameAnnotation();
			val2.TypeName = ParentList.ListItemEntityTypeFullName;
			((ODataAnnotatable)val).SetAnnotation<SerializationTypeNameAnnotation>(val2);
		}
		string owsHiddenVersion = OwsHiddenVersion;
		if (!string.IsNullOrEmpty(owsHiddenVersion))
		{
			val.ETag = "\"" + owsHiddenVersion + "\"";
		}
		IEnumerable<RESTfulODataProperty> clientServiceODataScalarProperties = serverStub.GetClientServiceODataScalarProperties(this, query, proxyContext, includeExpandoField: false);
		IEnumerable<RESTfulODataProperty> second = ((m_Items.EntitySetQuery != null) ? GetScalarFieldPropertiesUsingEntitySetQuery(query, proxyContext) : GetScalarFieldPropertiesUsingListEntityMetadata(query, proxyContext));
		val.Properties = from p in clientServiceODataScalarProperties.Concat(second)
			select ODataConvert.ToODataProperty(p, proxyContext);
		writer.WriteStart(val);
		serverStub.WriteNavigationProperties(this, path, writer, query, proxyContext);
		if (m_Items.EntitySetQuery == null)
		{
			CheckExpandedLookupField(query);
		}
		else
		{
			WriteLookupFields(path, writer, null, proxyContext, query);
		}
		writer.WriteEnd();
		return true;
	}

	internal bool TryWriteAsOData(ServerStub serverStub, Uri path, RESTfulODataWriter writer, RESTfulQuery query, ProxyContext proxyContext)
	{
		RESTfulODataEntry rESTfulODataEntry = new RESTfulODataEntry();
		if (ODataMetadataHelper.IsJsonLight(proxyContext.MetadataLevel))
		{
			Microsoft.SharePoint.Client.Utility.LightupJsonLightWriter(proxyContext, rESTfulODataEntry, null, ParentList.ListItemEntityTypeFullName, SPListItemEntityMetadata.GetEntitySetFullNameFromListItemEntityTypeName(SPListItemEntityMetadata.GetListItemEntityTypeName(ParentList)));
		}
		rESTfulODataEntry.Id = new Uri(Microsoft.SharePoint.Client.Utility.GetUniqueODataId(), UriKind.Relative);
		if (path == null)
		{
			path = SPObjectUrlPath.GetUrlPath(this);
		}
		rESTfulODataEntry.EditLink = path;
		rESTfulODataEntry.TypeName = ParentList.ListItemEntityTypeFullName;
		string owsHiddenVersion = OwsHiddenVersion;
		if (!string.IsNullOrEmpty(owsHiddenVersion))
		{
			rESTfulODataEntry.ETag = "\"" + owsHiddenVersion + "\"";
		}
		IEnumerable<RESTfulODataProperty> clientServiceODataScalarProperties = serverStub.GetClientServiceODataScalarProperties(this, query, proxyContext, includeExpandoField: false);
		int vid = 0;
		if (SPContext.Current != null && SPContext.Current.ListItem != null && SPContext.Current.ListItem.ItemGuid == ItemGuid)
		{
			vid = SPContext.Current.ItemVersion;
		}
		IEnumerable<RESTfulODataProperty> second = ((m_Items.EntitySetQuery != null) ? GetScalarFieldPropertiesUsingEntitySetQuery(query, proxyContext, vid) : GetScalarFieldPropertiesUsingListEntityMetadata(query, proxyContext, vid));
		rESTfulODataEntry.Properties = clientServiceODataScalarProperties.Concat(second);
		writer.WriteStart(rESTfulODataEntry);
		serverStub.WriteNavigationProperties(this, path, writer, query, proxyContext);
		if (m_Items.EntitySetQuery == null)
		{
			CheckExpandedLookupField(query);
		}
		else
		{
			WriteLookupFields(path, null, writer, proxyContext, query);
		}
		writer.WriteEnd();
		return true;
	}

	private void CheckExpandedLookupField(RESTfulQuery query)
	{
		if (query.Expand == null)
		{
			return;
		}
		foreach (string key in query.Expand.Properties.Keys)
		{
			foreach (SPFieldLookup navigationField in m_Items.ListEntityMetadata.NavigationFields)
			{
				if (key == navigationField.InternalName)
				{
					throw SPListItemEntityMetadata.CreateInvalidQueryException(SPResource.GetString("REST_ExpandNotSupported", key));
				}
			}
		}
	}

	private void WriteLookupFields(Uri path, ODataWriter writer, RESTfulODataWriter v4Writer, ProxyContext proxyContext, RESTfulQuery query)
	{
		//IL_00b1: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b8: Expected O, but got Unknown
		foreach (SPListItemEntityLookupPropertyInfo lookupPropInfo in m_Items.EntitySetQuery.CamlQueryBuilder.LookupPropInfos)
		{
			string fieldName = lookupPropInfo.FieldName;
			SPField fieldByInternalName = m_Items.Fields.GetFieldByInternalName(fieldName);
			if (!(fieldByInternalName is SPFieldLookup sPFieldLookup))
			{
				continue;
			}
			if (v4Writer != null)
			{
				RESTfulODataNavigationLink rESTfulODataNavigationLink = new RESTfulODataNavigationLink();
				rESTfulODataNavigationLink.IsCollection = sPFieldLookup.AllowMultipleValues;
				Uri url = Microsoft.SharePoint.Client.Utility.AppendRelativeUrl(path, fieldName);
				rESTfulODataNavigationLink.Name = SPListItemEntityMetadata.GetEntityPropertyName(fieldName);
				rESTfulODataNavigationLink.Url = url;
				v4Writer.WriteStart(rESTfulODataNavigationLink);
				if (GetFieldValue(fieldName) != null)
				{
					WriteLookupFieldValue(writer, v4Writer, sPFieldLookup, lookupPropInfo, proxyContext, query);
				}
				v4Writer.WriteEnd();
				continue;
			}
			ODataNavigationLink val = new ODataNavigationLink();
			val.IsCollection = sPFieldLookup.AllowMultipleValues;
			Uri url2 = Microsoft.SharePoint.Client.Utility.AppendRelativeUrl(path, fieldName);
			val.Name = SPListItemEntityMetadata.GetEntityPropertyName(fieldName);
			val.Url = url2;
			if (ODataMetadataHelper.IsJsonLight(proxyContext.MetadataLevel))
			{
				val.AssociationLinkUrl = null;
			}
			writer.WriteStart(val);
			if (GetFieldValue(fieldName) != null)
			{
				WriteLookupFieldValue(writer, v4Writer, sPFieldLookup, lookupPropInfo, proxyContext, query);
			}
			writer.WriteEnd();
		}
	}

	private void WriteLookupFieldValue(ODataWriter writer, RESTfulODataWriter v4Writer, SPFieldLookup lookupField, SPListItemEntityLookupPropertyInfo lookupPropInfo, ProxyContext proxyContext, RESTfulQuery query)
	{
		if (lookupField.AllowMultipleValues)
		{
			WriteMultiLookupFieldValue(writer, v4Writer, lookupField, lookupPropInfo, proxyContext, query);
		}
		else
		{
			WriteSingleLookupFieldValue(writer, v4Writer, lookupField, lookupPropInfo, proxyContext, query);
		}
	}

	private void WriteSingleLookupFieldValue(ODataWriter writer, RESTfulODataWriter v4Writer, SPFieldLookup lookupField, SPListItemEntityLookupPropertyInfo lookupPropInfo, ProxyContext proxyContext, RESTfulQuery query)
	{
		//IL_01af: Unknown result type (might be due to invalid IL or missing references)
		//IL_01b6: Expected O, but got Unknown
		//IL_0223: Unknown result type (might be due to invalid IL or missing references)
		//IL_022a: Expected O, but got Unknown
		List<SPListItemEntityScalarPropertyInfo> targetItemPropInfos = lookupPropInfo.TargetItemPropInfos;
		List<RESTfulODataProperty> list = new List<RESTfulODataProperty>();
		foreach (SPListItemEntityScalarPropertyInfo item in targetItemPropInfos)
		{
			string name = item.PropertyInfo.Name;
			object value;
			if (item.PropertyInfo.Name == "Id" || item.PropertyInfo.Name == "ID")
			{
				SPFieldLookupValue sPFieldLookupValue = (SPFieldLookupValue)GetFieldValue(lookupField.InternalName);
				value = sPFieldLookupValue.LookupId;
			}
			else
			{
				string text = this[item.FieldRefName] as string;
				string strValue = null;
				if (!string.IsNullOrEmpty(text))
				{
					int num = text.IndexOf(";#", StringComparison.Ordinal);
					if (num > 0)
					{
						strValue = ((num >= text.Length - 2) ? string.Empty : text.Substring(num + 2));
					}
				}
				value = GetLookupTargetFieldODataValueFromLookupValue(strValue, item);
			}
			list.Add(new RESTfulODataProperty
			{
				Name = name,
				Value = value
			});
		}
		if (v4Writer != null)
		{
			RESTfulODataEntry rESTfulODataEntry = new RESTfulODataEntry();
			if (ODataMetadataHelper.IsJsonLight(proxyContext.MetadataLevel))
			{
				Microsoft.SharePoint.Client.Utility.LightupJsonLightWriter(proxyContext, rESTfulODataEntry, lookupPropInfo.TargetListItemEntityTypeFullName, lookupPropInfo.TargetListItemEntityTypeFullName, lookupPropInfo.TargetListItemEntitySetFullName);
			}
			rESTfulODataEntry.EditLink = null;
			rESTfulODataEntry.Id = new Uri(Microsoft.SharePoint.Client.Utility.GetUniqueODataId(), UriKind.Relative);
			rESTfulODataEntry.TypeName = lookupPropInfo.TargetListItemEntityTypeFullName;
			rESTfulODataEntry.Properties = list;
			v4Writer.WriteStart(rESTfulODataEntry);
			v4Writer.WriteEnd();
			return;
		}
		ODataEntry val = new ODataEntry();
		if (ODataMetadataHelper.IsJsonLight(proxyContext.MetadataLevel))
		{
			JsonLightUtility.LightupJsonLightWriter((ODataItem)(object)val, proxyContext, lookupPropInfo.TargetListItemEntityTypeFullName, lookupPropInfo.TargetListItemEntityTypeFullName, lookupPropInfo.TargetListItemEntitySetFullName);
		}
		val.EditLink = null;
		val.Id = Microsoft.SharePoint.Client.Utility.GetUniqueODataId();
		val.TypeName = lookupPropInfo.TargetListItemEntityTypeFullName;
		if (ODataMetadataHelper.ShouldAddTypeNameAnnotation(proxyContext.MetadataLevel))
		{
			SerializationTypeNameAnnotation val2 = new SerializationTypeNameAnnotation();
			val2.TypeName = lookupPropInfo.TargetListItemEntityTypeFullName;
			((ODataAnnotatable)val).SetAnnotation<SerializationTypeNameAnnotation>(val2);
		}
		val.Properties = list.Select((RESTfulODataProperty p) => ODataConvert.ToODataProperty(p, proxyContext));
		writer.WriteStart(val);
		writer.WriteEnd();
	}

	private object GetLookupTargetFieldODataValueFromLookupValue(string strValue, SPListItemEntityScalarPropertyInfo targetItemPropInfo)
	{
		Type propertyType = targetItemPropInfo.PropertyInfo.PropertyType;
		if (propertyType == typeof(string))
		{
			return strValue;
		}
		if (propertyType == typeof(int))
		{
			if (string.IsNullOrEmpty(strValue))
			{
				return null;
			}
			return int.Parse(strValue, NumberStyles.Integer, CultureInfo.InvariantCulture);
		}
		if (propertyType == typeof(DateTime))
		{
			if (string.IsNullOrEmpty(strValue))
			{
				return null;
			}
			DateTime dateTime = SPUtility.CreateSystemDateTimeFromXmlDataDateTimeFormat(strValue);
			if (ListItems.QueryInternal.DatesInUtc)
			{
				dateTime = DateTime.SpecifyKind(dateTime, DateTimeKind.Utc);
			}
			return dateTime;
		}
		if (propertyType == typeof(Guid))
		{
			if (string.IsNullOrEmpty(strValue))
			{
				return null;
			}
			return new Guid(strValue);
		}
		if (propertyType == typeof(double))
		{
			if (string.IsNullOrEmpty(strValue))
			{
				return null;
			}
			return double.Parse(strValue, CultureInfo.InvariantCulture);
		}
		ULS.SendTraceTag(2216095u, ULSCat.msoulscat_WSS_RESTfulListData, ULSTraceLevel.High, "Cannot deseriaize data for the lookup field {0}", targetItemPropInfo.FieldRefName);
		throw new SPException(SPResource.GetString("REST_CannotSerializeData", propertyType.FullName));
	}

	private void WriteMultiLookupFieldValue(ODataWriter writer, RESTfulODataWriter v4Writer, SPFieldLookup lookupField, SPListItemEntityLookupPropertyInfo lookupPropInfo, ProxyContext proxyContext, RESTfulQuery query)
	{
		//IL_006d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0073: Expected O, but got Unknown
		//IL_0455: Unknown result type (might be due to invalid IL or missing references)
		//IL_045c: Expected O, but got Unknown
		//IL_04c9: Unknown result type (might be due to invalid IL or missing references)
		//IL_04d0: Expected O, but got Unknown
		List<SPListItemEntityScalarPropertyInfo> targetItemPropInfos = lookupPropInfo.TargetItemPropInfos;
		if (v4Writer != null)
		{
			RESTfulODataFeed rESTfulODataFeed = new RESTfulODataFeed();
			rESTfulODataFeed.Id = new Uri(Microsoft.SharePoint.Client.Utility.GetUniqueODataId(), UriKind.Relative);
			if (ODataMetadataHelper.IsJsonLight(proxyContext.MetadataLevel))
			{
				Microsoft.SharePoint.Client.Utility.LightupJsonLightWriter(proxyContext, rESTfulODataFeed, null, lookupPropInfo.TargetListItemEntityTypeFullName, lookupPropInfo.TargetListItemEntitySetFullName);
			}
			v4Writer.WriteStart(rESTfulODataFeed);
		}
		else
		{
			ODataFeed val = new ODataFeed();
			val.Id = Microsoft.SharePoint.Client.Utility.GetUniqueODataId();
			if (ODataMetadataHelper.IsJsonLight(proxyContext.MetadataLevel))
			{
				JsonLightUtility.LightupJsonLightWriter(query, val, proxyContext, lookupPropInfo.TargetListItemEntityTypeFullName, lookupPropInfo.TargetListItemEntitySetFullName);
			}
			writer.WriteStart(val);
		}
		SPFieldLookupValueCollection sPFieldLookupValueCollection = null;
		if (GetFieldValue(lookupField.InternalName) is IEnumerable enumerable)
		{
			sPFieldLookupValueCollection = new SPFieldLookupValueCollection();
			foreach (SPFieldLookupValue item in enumerable)
			{
				sPFieldLookupValueCollection.Add(item);
			}
		}
		if (sPFieldLookupValueCollection != null && sPFieldLookupValueCollection.Count > 0)
		{
			Dictionary<string, SPFieldLookupValue>[] array = new Dictionary<string, SPFieldLookupValue>[sPFieldLookupValueCollection.Count];
			foreach (SPListItemEntityScalarPropertyInfo item2 in targetItemPropInfos)
			{
				_ = item2.PropertyInfo.Name;
				SPFieldLookupValueCollection sPFieldLookupValueCollection2;
				if (item2.PropertyInfo.Name == "Id" || item2.PropertyInfo.Name == "ID")
				{
					sPFieldLookupValueCollection2 = sPFieldLookupValueCollection;
				}
				else
				{
					string text = this[item2.FieldRefName] as string;
					if (string.IsNullOrEmpty(text))
					{
						ULS.SendTraceTag(1622736u, ULSCat.msoulscat_WSS_RESTfulListData, ULSTraceLevel.High, "The field value for {0} is empty string.", item2.FieldRefName);
						throw new SPException(SPResource.GetString(CultureInfo.CurrentUICulture, "REST_InconsistentProjectedFieldValue", item2.FieldRefName));
					}
					sPFieldLookupValueCollection2 = new SPFieldLookupValueCollection(text);
					if (sPFieldLookupValueCollection2.Count != sPFieldLookupValueCollection.Count)
					{
						ULS.SendTraceTag(1622737u, ULSCat.msoulscat_WSS_RESTfulListData, ULSTraceLevel.High, "The field value for {0} is {1}. It does not have {2} entries.", item2.FieldRefName, text, sPFieldLookupValueCollection.Count);
						throw new SPException(SPResource.GetString(CultureInfo.CurrentUICulture, "REST_InconsistentProjectedFieldValue", item2.FieldRefName));
					}
				}
				for (int i = 0; i < sPFieldLookupValueCollection.Count; i++)
				{
					if (array[i] == null)
					{
						array[i] = new Dictionary<string, SPFieldLookupValue>();
					}
					array[i][item2.PropertyInfo.Name] = sPFieldLookupValueCollection2[i];
				}
			}
			for (int j = 0; j < array.Length; j++)
			{
				List<RESTfulODataProperty> list = new List<RESTfulODataProperty>();
				foreach (SPListItemEntityScalarPropertyInfo item3 in targetItemPropInfos)
				{
					string name = item3.PropertyInfo.Name;
					object value = ((!(item3.PropertyInfo.Name == "Id") && !(item3.PropertyInfo.Name == "ID")) ? GetLookupTargetFieldODataValueFromLookupValue(array[j][item3.PropertyInfo.Name].LookupValue, item3) : ((object)array[j][item3.PropertyInfo.Name].LookupId));
					list.Add(new RESTfulODataProperty
					{
						Name = name,
						Value = value
					});
				}
				if (v4Writer != null)
				{
					RESTfulODataEntry rESTfulODataEntry = new RESTfulODataEntry();
					if (ODataMetadataHelper.IsJsonLight(proxyContext.MetadataLevel))
					{
						Microsoft.SharePoint.Client.Utility.LightupJsonLightWriter(proxyContext, rESTfulODataEntry, lookupPropInfo.TargetListItemEntityTypeFullName, lookupPropInfo.TargetListItemEntityTypeFullName, lookupPropInfo.TargetListItemEntitySetFullName);
					}
					rESTfulODataEntry.EditLink = null;
					rESTfulODataEntry.Id = new Uri(Microsoft.SharePoint.Client.Utility.GetUniqueODataId(), UriKind.Relative);
					rESTfulODataEntry.TypeName = lookupPropInfo.TargetListItemEntityTypeFullName;
					rESTfulODataEntry.Properties = list;
					v4Writer.WriteStart(rESTfulODataEntry);
					v4Writer.WriteEnd();
					continue;
				}
				ODataEntry val2 = new ODataEntry();
				if (ODataMetadataHelper.IsJsonLight(proxyContext.MetadataLevel))
				{
					JsonLightUtility.LightupJsonLightWriter((ODataItem)(object)val2, proxyContext, lookupPropInfo.TargetListItemEntityTypeFullName, lookupPropInfo.TargetListItemEntityTypeFullName, lookupPropInfo.TargetListItemEntitySetFullName);
				}
				val2.EditLink = null;
				val2.Id = Microsoft.SharePoint.Client.Utility.GetUniqueODataId();
				val2.TypeName = lookupPropInfo.TargetListItemEntityTypeFullName;
				if (ODataMetadataHelper.ShouldAddTypeNameAnnotation(proxyContext.MetadataLevel))
				{
					SerializationTypeNameAnnotation val3 = new SerializationTypeNameAnnotation();
					val3.TypeName = lookupPropInfo.TargetListItemEntityTypeFullName;
					((ODataAnnotatable)val2).SetAnnotation<SerializationTypeNameAnnotation>(val3);
				}
				val2.Properties = list.Select((RESTfulODataProperty p) => ODataConvert.ToODataProperty(p, proxyContext));
				writer.WriteStart(val2);
				writer.WriteEnd();
			}
		}
		if (v4Writer != null)
		{
			v4Writer.WriteEnd();
		}
		else
		{
			writer.WriteEnd();
		}
	}

	private IEnumerable<RESTfulODataProperty> GetScalarFieldPropertiesUsingEntitySetQuery(RESTfulQuery query, ProxyContext proxyContext, int vid = 0)
	{
		List<RESTfulODataProperty> list = new List<RESTfulODataProperty>();
		foreach (SPListItemEntityScalarPropertyInfo scalarPropInfo in m_Items.EntitySetQuery.CamlQueryBuilder.ScalarPropInfos)
		{
			if (ODataUtility.IsScalarProperty(scalarPropInfo.PropertyInfo) && query.ShouldSelectProperty(scalarPropInfo.PropertyInfo.Name, scalarPropInfo.PropertyInfo.ExcludeFromDefaultRetrieval))
			{
				RESTfulODataProperty rESTfulODataProperty = new RESTfulODataProperty();
				rESTfulODataProperty.Name = scalarPropInfo.PropertyInfo.Name;
				object obj = null;
				obj = ((!SPListItemEntityMetadata.IsUserFieldStringIdPropertyKillSwitchActivated()) ? GetFieldValueAsNonLookup(scalarPropInfo.FieldRefName, scalarPropInfo, vid) : GetFieldValueAsNonLookup(scalarPropInfo.FieldRefName, m_Items.ListEntityMetadata, vid));
				rESTfulODataProperty.Value = obj;
				list.Add(rESTfulODataProperty);
			}
		}
		return list;
	}

	private IEnumerable<RESTfulODataProperty> GetScalarFieldPropertiesUsingListEntityMetadata(RESTfulQuery query, ProxyContext proxyContext, int vid = 0)
	{
		List<RESTfulODataProperty> list = new List<RESTfulODataProperty>();
		foreach (SPListItemEntityScalarPropertyInfo scalarFieldPropInfo in m_Items.ListEntityMetadata.ScalarFieldPropInfos)
		{
			if (ODataUtility.IsScalarProperty(scalarFieldPropInfo.PropertyInfo) && query.ShouldSelectProperty(scalarFieldPropInfo.PropertyInfo.Name, scalarFieldPropInfo.PropertyInfo.ExcludeFromDefaultRetrieval))
			{
				RESTfulODataProperty rESTfulODataProperty = new RESTfulODataProperty();
				rESTfulODataProperty.Name = scalarFieldPropInfo.PropertyInfo.Name;
				object obj = null;
				obj = ((!SPListItemEntityMetadata.IsUserFieldStringIdPropertyKillSwitchActivated()) ? GetFieldValueAsNonLookup(scalarFieldPropInfo.FieldRefName, scalarFieldPropInfo, vid) : GetFieldValueAsNonLookup(scalarFieldPropInfo.FieldRefName, m_Items.ListEntityMetadata, vid));
				rESTfulODataProperty.Value = obj;
				list.Add(rESTfulODataProperty);
			}
		}
		return list;
	}

	internal object GetFieldValueAsNonLookup(string fieldName, SPListItemEntityMetadata metadata, int vid = 0)
	{
		SPListItemEntityScalarPropertyInfo scalarFieldPropInfo = metadata.GetScalarFieldPropInfo(fieldName);
		return GetFieldValueAsNonLookup(fieldName, scalarFieldPropInfo, vid);
	}

	internal object GetFieldValueAsNonLookup(string fieldName, SPListItemEntityScalarPropertyInfo propInfo, int vid = 0)
	{
		SPField fieldByInternalName = Fields.GetFieldByInternalName(fieldName);
		object obj = GetFieldValueAsNonLookupPrivate(fieldName, fieldByInternalName, vid);
		if (obj == null)
		{
			if (propInfo.PropertyInfo != null && propInfo.PropertyInfo.PropertyODataType == ODataType.MultiValue && (DarkDeploymentUtility.IsFeatureEnabled(ExpFeatureId.CsomRestMultiValueNullToEmptyArray, null, null) || SPClientServiceHost.ClientExpectsMultiValueNullToEmptyArray()))
			{
				Type elementType = ExpressionUtility.GetElementType(propInfo.PropertyInfo.PropertyType);
				obj = Array.CreateInstance(elementType, 0);
			}
			return obj;
		}
		if (propInfo.PropertyInfo != null && propInfo.PropertyInfo.PropertyType != null && propInfo.PropertyInfo.PropertyType != obj.GetType())
		{
			if (obj is string text)
			{
				if (text.Length == 0)
				{
					obj = null;
				}
				else
				{
					try
					{
						obj = Convert.ChangeType(text, propInfo.PropertyInfo.PropertyType, CultureInfo.InvariantCulture);
					}
					catch (FormatException ex)
					{
						ULS.SendTraceTag(2216096u, ULSCat.msoulscat_WSS_RESTfulListData, ULSTraceLevel.High, "The field value for field {0} of type {1} cannot be serialized. Value={2}, Exception={3}", fieldName, fieldByInternalName.TypeAsString, obj.ToString(), ex.ToString());
						throw;
					}
					catch (OverflowException ex2)
					{
						ULS.SendTraceTag(2216097u, ULSCat.msoulscat_WSS_RESTfulListData, ULSTraceLevel.High, "The field value for field {0} of type {1} cannot be serialized. Value={2}, Exception={3}", fieldName, fieldByInternalName.TypeAsString, obj.ToString(), ex2.ToString());
						throw;
					}
					catch (ArgumentException ex3)
					{
						ULS.SendTraceTag(2216098u, ULSCat.msoulscat_WSS_RESTfulListData, ULSTraceLevel.High, "The field value for field {0} of type {1} cannot be serialized. Value={2}, Exception={3}", fieldName, fieldByInternalName.TypeAsString, obj.ToString(), ex3.ToString());
						throw;
					}
				}
			}
			else if (propInfo.PropertyInfo.PropertyType == typeof(string))
			{
				obj = Convert.ToString(obj, CultureInfo.InvariantCulture);
			}
			else
			{
				if (SPListItemEntityMetadata.IsUserFieldStringIdPropertyKillSwitchActivated() || !(propInfo.PropertyInfo.PropertyType == typeof(string[])))
				{
					ULS.SendTraceTag(2216099u, ULSCat.msoulscat_WSS_RESTfulListData, ULSTraceLevel.High, "The field value for field {0} of type {1} cannot be serialized. The value is {2}", fieldName, fieldByInternalName.TypeAsString, obj.ToString());
					throw new SPException(SPResource.GetString("REST_CannotSerializeFieldValue", fieldName, fieldByInternalName.TypeAsString));
				}
				if (obj is Array { Length: >0 } array)
				{
					string[] array2 = new string[array.Length];
					for (int i = 0; i < array.Length; i++)
					{
						array2[i] = Convert.ToString(array.GetValue(i), CultureInfo.InvariantCulture);
					}
					obj = array2;
				}
			}
		}
		return obj;
	}

	private object GetFieldValueAsNonLookupPrivate(string fieldName, SPField field, int vid = 0)
	{
		object obj = null;
		obj = ((vid != 0) ? Versions.GetVersionFromID(vid)[fieldName] : GetValue(fieldName, bThrowException: false));
		if (obj == null || obj == DBNull.Value)
		{
			return null;
		}
		if (obj is SPContentTypeId)
		{
			return obj.ToString();
		}
		if (obj is string text)
		{
			try
			{
				if (field.Type == SPFieldType.Guid)
				{
					obj = new Guid(text);
				}
				else if (field.Type != SPFieldType.Text && field.Type != SPFieldType.Note && !IsLookupToDocsField(field.InternalName))
				{
					object fieldValue = field.GetFieldValue(text);
					obj = fieldValue;
				}
			}
			catch (ArgumentException)
			{
			}
			catch (FormatException)
			{
			}
			catch (SPException)
			{
			}
		}
		object result = obj;
		if (obj is DateTime)
		{
			if (ListItems.QueryInternal != null && ListItems.QueryInternal.DatesInUtc)
			{
				return DateTime.SpecifyKind((DateTime)obj, DateTimeKind.Utc);
			}
			return obj;
		}
		SPFieldType type = field.Type;
		if (type == SPFieldType.Calculated)
		{
			return GetCalculatedFieldValue_Rest(obj);
		}
		if (obj is SPFieldMultiChoiceValue multiChoiceValue)
		{
			return MultiChoiceValueToStringArray(multiChoiceValue);
		}
		if (obj is SPFieldRatingScaleValue ratingScaleValue)
		{
			return RatingScaleValueToRatingScaleQuestionAnswers(ratingScaleValue);
		}
		if (obj is SPFieldLookupValue sPFieldLookupValue)
		{
			return sPFieldLookupValue.LookupId;
		}
		if (obj is SPFieldLookupValueCollection sPFieldLookupValueCollection)
		{
			int[] array = new int[sPFieldLookupValueCollection.Count];
			for (int i = 0; i < sPFieldLookupValueCollection.Count; i++)
			{
				array[i] = sPFieldLookupValueCollection[i].LookupId;
			}
			return array;
		}
		if (obj is SPFieldUserValueCollection sPFieldUserValueCollection)
		{
			int[] array2 = new int[sPFieldUserValueCollection.Count];
			for (int j = 0; j < sPFieldUserValueCollection.Count; j++)
			{
				array2[j] = sPFieldUserValueCollection[j].LookupId;
			}
			return array2;
		}
		return result;
	}

	private string GetCalculatedFieldValue_Rest(object value)
	{
		if (value == null)
		{
			return null;
		}
		string text = Convert.ToString(value, CultureInfo.InvariantCulture);
		int num = SPUtility.StsBinaryCompareIndexOf(text, ";#");
		string result = text;
		if (num > 0)
		{
			string text2 = text.Substring(0, num).ToUpperInvariant();
			if (text2 != "ERROR")
			{
				result = text.Substring(num + 2);
			}
		}
		return result;
	}
}
