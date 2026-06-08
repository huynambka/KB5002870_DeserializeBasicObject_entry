using System;
using System.Collections;
using System.Collections.Generic;
using System.Collections.Specialized;
using System.Data;
using System.Data.SqlClient;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Security;
using System.Security.Permissions;
using System.Text;
using System.Text.RegularExpressions;
using System.Web;
using System.Web.UI.WebControls.WebParts;
using System.Xml;
using Cobalt;
using Cobalt.Base.IO;
using Cobalt.StreamStorage;
using Microsoft.Office.Audit.Schema.SLAPI.SharePoint;
using Microsoft.SharePoint.Activities;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Administration.Claims;
using Microsoft.SharePoint.ApplicationRuntime;
using Microsoft.SharePoint.ApplicationServices;
using Microsoft.SharePoint.Client;
using Microsoft.SharePoint.CoordinatedStreamBuffer;
using Microsoft.SharePoint.Deployment;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.DocumentPreview;
using Microsoft.SharePoint.FileStore;
using Microsoft.SharePoint.FileSync;
using Microsoft.SharePoint.Flighting;
using Microsoft.SharePoint.Flighting.Runtime;
using Microsoft.SharePoint.GlobalEnums;
using Microsoft.SharePoint.Internal;
using Microsoft.SharePoint.Library;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Sharing;
using Microsoft.SharePoint.Utilities;
using Microsoft.SharePoint.WebPartPages;
using Microsoft.SharePoint.Win32;
using Newtonsoft.Json.Linq;

namespace Microsoft.SharePoint;

[ClientCallableType(Name = "File", ServerTypeId = "{df28be1e-74b5-4b21-b73a-2bbac0a23d8a}", FactoryType = typeof(SPObjectFactory), ObjectUrlPathPropertyName = "Microsoft.SharePoint.SPObjectUrlPath.GetUrlPath", DeleteMethodClientName = "DeleteObject", ReadStreamMethodClientName = "OpenBinaryStream", WriteStreamMethodClientName = "SaveBinaryStream", ObjectIdentityPropertyName = "CanonicalId", SampleUrl = "{apiroot}/web/folders/getbyurl({folderrelativeurl})/files/getbyurl({filerelativeurl})")]
[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
[SubsetCallableExcludeInterface(SubsetCallableExcludeMemberType.InternalInterface, ExcludeInterface = typeof(ISPFileSyncObject))]
[SubsetCallableExcludeInterface(SubsetCallableExcludeMemberType.InternalInterface, ExcludeInterface = typeof(ISPShareableByLinkObject))]
[SubsetCallableExcludeInterface(SubsetCallableExcludeMemberType.InternalInterface, ExcludeInterface = typeof(ISPShareableObject))]
[SubsetCallableType]
public class SPFile : ISPShareableByLinkObject, ISPShareableObject, ISPFileSyncObject
{
	[ClientCallableType(Name = "CheckOutType", ServerTypeId = "5a1b05ac-9a61-4594-939d-9650cc8abc6c")]
	[SubsetCallableType]
	public enum SPCheckOutType
	{
		Online,
		Offline,
		None
	}

	[SubsetCallableType]
	public enum SPLockType
	{
		Exclusive,
		Shared,
		None
	}

	public delegate void CustomFileSubmissionPostProcessing(XmlDocument submissionResult);

	[Obsolete("SPFile.SPCheckOutStatus is obsolete. Use SPFile.SPCheckOutType instead.")]
	public enum SPCheckOutStatus
	{
		None,
		ShortTerm,
		LongTerm,
		LongTermOffline
	}

	internal class SPFileWorkItemHost : ISPWorkItemHost
	{
		private SPFile currentFile;

		private Guid currentWorkItemType = Guid.Empty;

		private SPFileWorkItemHost()
		{
		}

		internal SPFileWorkItemHost(SPFile file, Guid workItemType)
		{
			if (file != null)
			{
				currentFile = file;
				currentWorkItemType = workItemType;
				return;
			}
			throw SPUtility.GetStandardArgumentNullException("file");
		}

		public void GetWorkItems(SPWorkItemCollection workItems, out uint pdwColCount, out uint pdwRowCount, out object pvarWorkItems)
		{
			pdwColCount = 0u;
			pdwRowCount = 0u;
			pvarWorkItems = null;
			SPList parentList = currentFile.Item.ParentList;
			SPWeb parentWeb = parentList.ParentWeb;
			SPRequest request = parentWeb.Request;
			SPSecurity.SetListInHttpContext(HttpContext.Current, parentList.InternalName);
			Guid pParentId = parentList.ID;
			Guid pBatchId = currentFile.UniqueId;
			request.GetWorkItemsAsSafeArray(parentWeb.Url, ref pParentId, ref currentWorkItemType, ref pBatchId, out pdwColCount, out pdwRowCount, out pvarWorkItems);
		}

		void ISPWorkItemHost.GetWorkItemsForUser(SPWorkItemCollection workItems, int userId, out uint dwColCount, out uint dwRowCount, out object varWorkItems)
		{
			throw new NotImplementedException();
		}

		void ISPWorkItemHost.GetWorkItemsWithPayload(SPWorkItemCollection workItems, int userId, Guid subType, string textPayload, out uint dwColCount, out uint dwRowCount, out object varWorkItems)
		{
			throw new NotImplementedException();
		}

		void ISPWorkItemHost.GetWorkItemsWithPayload(SPWorkItemCollection workItems, int userId, Guid subType, string textPayload, bool getFutureWorkItems, out uint dwColCount, out uint dwRowCount, out object varWorkItems)
		{
			throw new NotImplementedException();
		}
	}

	private enum StorageManagementPersonalizationColumns
	{
		UserId,
		LoginName,
		Size
	}

	[ClientCallableType(IsBeta = true)]
	internal enum ListPageRenderType
	{
		Undefined = 0,
		MultipeWePart = 1,
		JSLinkCustomization = 2,
		XslLinkCustomization = 3,
		NoSPList = 4,
		HasBusinessDataField = 5,
		HasTaskOutcomeField = 6,
		HasPublishingfield = 7,
		HasGeolocationField = 8,
		HasCustomActionWithCode = 9,
		HasMetadataNavFeature = 10,
		SpecialViewType = 11,
		ListTypeNoSupportForModernMode = 12,
		AnonymousUser = 13,
		ListSettingOff = 14,
		SiteSettingOff = 15,
		WebSettingOff = 16,
		TenantSettingOff = 17,
		CustomizedForm = 18,
		DocLibNewForm = 19,
		UnsupportedFieldTypeInForm = 20,
		InvalidFieldTypeInForm = 21,
		InvalidControModeInForm = 22,
		CustomizedPage = 23,
		ListTemplateNotSupported = 24,
		WikiPage = 25,
		DropOffLibrary = 26,
		IsUnghosted = 27,
		Modern = 100
	}

	private const int V_VENDORID_ATP = -1;

	internal const byte SPFileLevelUnused = 0;

	internal const SPFileLevel SPFileLevelMin = SPFileLevel.Published;

	private SPFileCollection m_Files;

	private SPResourcePath m_strWebRelativeUrl;

	private string m_strUncanoicalWebRelativeUrl;

	private string m_strIconUrl;

	private byte[] m_FileBuffer;

	private SPWeb m_Web;

	private SPFileVersionCollection m_FileVersions;

	private Guid m_uniqueId;

	private SPBasePermissions m_basePerms;

	private SPAuditMaskType? m_auditMask = null;

	internal int m_Index;

	private object m_PropertyArray;

	private Hashtable m_htProperties;

	private SPFilePropertyValues m_allProps;

	internal static readonly int MAX_MINORVERSION = 512;

	internal static readonly int MaxDirName = 256;

	internal static readonly int MaxLeafName = 128;

	internal static Guid ApprovalWorkItemType = new Guid("BCB9459B-83A8-4564-B1D3-E9E198478F4E");

	internal static Guid UnpublishWorkItemType = new Guid("A04D7106-70C3-4ac4-9D2A-45692032EC62");

	private static Regex finshUploadAPIReg = new Regex("\\/GetFileByServerRelativePath.*\\/FinishUpload");

	internal static readonly Guid checkRequiredFieldsKillSwitch = new Guid("19ad9e15-761b-4445-8577-1db1d07f3945");

	private SPListItem m_Item;

	private SPFile m_TransformParent;

	private bool m_bTriedToGetTransformParent;

	private string m_strParentLeafName = string.Empty;

	private bool m_bTriedToGetParentLeafName;

	private int m_TransformParentUIVersion = -2;

	private Guid m_GeneratingTransformerId = Guid.Empty;

	private bool m_bTriedToGetGeneratingTransformerId;

	private SPLinkCollectionPair m_lcp;

	private SPFileLevel? m_iLevel = null;

	private SPDocumentLibrary m_doclib;

	private Guid m_docLibGuid = Guid.Empty;

	private int? m_docVersion = null;

	private long? m_nextBSN = null;

	private long? m_nextBSNAllocated = null;

	private long? m_metadataNextBSN = null;

	private long? m_previewNextBSN = null;

	private long? m_previewNextBSNAlloc = null;

	private long? m_docvizNextBSN = null;

	private long? m_durableStreamMetadataNextBSN = null;

	private long? m_coauthMetadataNextBSN = null;

	private SPFileStreamSchema? m_sourceSchema = null;

	private string m_contentTag;

	private bool? m_contentVersionIsDirty = null;

	private SPTemporaryStreamFactory m_stmFactory;

	private SPFileFragmentManager m_fragMgr;

	private Guid m_idForNewDoc = Guid.NewGuid();

	private Guid? m_parentId = null;

	private int? m_contentVer = null;

	private SPUser m_modifiedByUser;

	private bool? m_exists = null;

	private SPFileVersionEventCollection m_versionEvents;

	private Guid m_webIdForAuditing = Guid.Empty;

	private SPHostFile _hostFile;

	private long? m_length = null;

	private string m_etag;

	private int? m_virusVendorId = null;

	private SPVirusCheckStatus? m_virusStatus = null;

	private int? m_cNonLimitedPrincipals = null;

	private static readonly Guid s_PreFetchSSRLogging = new Guid("528772c6-62f5-482b-abcc-44d1c271fc79");

	private static readonly Guid s_SupportDocWOPIKillSwitch = new Guid("E543BA78-7785-433E-8F27-8303E0B14546");

	private Guid m_ScopeId = Guid.Empty;

	private SPFolder m_parentFolder;

	private ulong m_bsn;

	private static Guid UpdateVirusInfoUseNativeCodeKillSwitch = new Guid("0C0C053C-7C2E-4B88-AF63-4A81002A0082");

	private static Guid SuppressHashFileAccessedKillSwitchId = new Guid("DEBB7BD4-4ACB-43FD-AF99-34C0AE8CD454");

	private static readonly Guid UpgradeToShreddedCobaltOnHashAccessKillSwitch = new Guid("42331877-7d9d-4c0a-944a-b0427c39929a");

	private static readonly Guid StreamsInstrumentationScope = new Guid("{4FD5754F-1535-4CBD-8619-808C1D035569}");

	private static Guid KillDownloadaspxOptimizationsId = new Guid("7770f913-0c1c-477a-b299-c27b71551346");

	internal SPVirusCheckStatus VirusStatus
	{
		get
		{
			if (KillDownloadaspxOptimizations)
			{
				object obj = Properties["vti_virusstatus"];
				if (obj == null)
				{
					return SPVirusCheckStatus.Clean;
				}
				return (SPVirusCheckStatus)System.Convert.ToByte((int)obj);
			}
			if (!m_virusStatus.HasValue)
			{
				object obj2 = Properties["vti_virusstatus"];
				SPVirusCheckStatus value = SPVirusCheckStatus.Clean;
				if (obj2 != null)
				{
					value = (SPVirusCheckStatus)System.Convert.ToByte((int)obj2);
				}
				m_virusStatus = value;
			}
			return m_virusStatus.Value;
		}
	}

	internal int VirusVendorId
	{
		get
		{
			if (KillDownloadaspxOptimizations)
			{
				object obj = Properties["vti_virusvendorid"];
				if (obj == null)
				{
					return 0;
				}
				return (int)obj;
			}
			if (!m_virusVendorId.HasValue)
			{
				object obj2 = Properties["vti_virusvendorid"];
				int value = 0;
				if (obj2 != null)
				{
					value = (int)obj2;
				}
				m_virusVendorId = value;
			}
			return m_virusVendorId.Value;
		}
	}

	internal int PrincipalCount
	{
		get
		{
			if (!m_cNonLimitedPrincipals.HasValue)
			{
				object obj = Properties["vti_principalcount"];
				if (obj != null && obj.GetType() == typeof(int))
				{
					m_cNonLimitedPrincipals = (int)obj;
				}
			}
			if (m_cNonLimitedPrincipals.HasValue)
			{
				return m_cNonLimitedPrincipals.Value;
			}
			return -1;
		}
		set
		{
			if (!m_cNonLimitedPrincipals.HasValue)
			{
				m_cNonLimitedPrincipals = value;
			}
		}
	}

	internal string VirusInfo => Properties["vti_virusinfo"] as string;

	internal byte[] VirusInfoEx
	{
		get
		{
			string text = (string)Properties["vti_virusinfoex"];
			if (text == null || text.Length == 0)
			{
				return null;
			}
			return SPUtility.HexStringToByteArray(text);
		}
	}

	private string VirusDetails
	{
		get
		{
			if (KillDownloadaspxOptimizations)
			{
				object obj = Properties["vti_virusstatus"];
				object obj2 = Properties["vti_virusvendorid"];
				string arg = "NotScanned";
				int num = 0;
				if (obj != null && obj2 != null)
				{
					arg = ((SPVirusCheckStatus)System.Convert.ToByte((int)obj)).ToString();
					num = (int)obj2;
				}
				return $"{arg};{num}";
			}
			string arg2 = "NotScanned";
			int virusVendorId = VirusVendorId;
			if (virusVendorId != 0)
			{
				arg2 = VirusStatus.ToString();
			}
			return $"{arg2};{virusVendorId}";
		}
	}

	internal Guid NewDocId => m_idForNewDoc;

	internal SPFileFragmentManager FileFragmentManager
	{
		get
		{
			if (m_fragMgr == null)
			{
				m_fragMgr = new SPFileFragmentManager(this);
			}
			return m_fragMgr;
		}
	}

	internal SPTemporaryStreamFactory FileStreamFactory
	{
		get
		{
			if (m_stmFactory == null)
			{
				m_stmFactory = new SPTemporaryStreamFactory();
			}
			return m_stmFactory;
		}
	}

	[SubsetCallableExcludeMember(SubsetCallableExcludeMemberType.PerSpec)]
	public SPBasePermissions EffectiveRawPermissions
	{
		get
		{
			//IL_0032: Unknown result type (might be due to invalid IL or missing references)
			//IL_003d: Unknown result type (might be due to invalid IL or missing references)
			if (m_basePerms == SPBasePermissions.EmptyMask)
			{
				PropertiesCore(throwException: true);
			}
			if (m_basePerms == SPBasePermissions.EmptyMask)
			{
				Web.Request.GetSecurityInfo(SPResourcePath.ToStorePath(Web.Path), SPResourcePath.ToStorePath(Path), out var _, out var pEffectivePermMask, out var _, out var _);
				m_basePerms = (SPBasePermissions)pEffectivePermMask;
			}
			return m_basePerms | SPSecurity.PermissionsAdded.Permissions;
		}
	}

	[SubsetCallableExcludeMember(SubsetCallableExcludeMemberType.PerSpec)]
	public SPAuditMaskType EffectiveAuditMask
	{
		get
		{
			//IL_002f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0045: Unknown result type (might be due to invalid IL or missing references)
			//IL_004b: Unknown result type (might be due to invalid IL or missing references)
			if (!m_auditMask.HasValue)
			{
				uint pAuditFlags = 0u;
				GetDirNameLeafName(out var dirName, out var leafName);
				Web.Request.ReadAuditFlags(SPResourcePath.ToStorePath(Web.Path), Web.Site.ID, SPResourcePath.ToStorePath(dirName), SPResourcePath.ToStorePath(leafName), 1, bEffectiveAuditMask: true, out pAuditFlags);
				m_auditMask = (SPAuditMaskType)pAuditFlags;
			}
			return m_auditMask.Value;
		}
	}

	internal Guid ScopeId
	{
		get
		{
			//IL_0028: Unknown result type (might be due to invalid IL or missing references)
			//IL_0033: Unknown result type (might be due to invalid IL or missing references)
			if (m_ScopeId == Guid.Empty)
			{
				Web.Request.GetSecurityInfo(SPResourcePath.ToStorePath(Web.Path), SPResourcePath.ToStorePath(Path), out m_ScopeId, out var _, out var _, out var _);
			}
			return m_ScopeId;
		}
	}

	[ClientCallable]
	public bool Exists
	{
		get
		{
			if (!m_exists.HasValue)
			{
				try
				{
					Hashtable hashtable = PropertiesCore(throwException: false);
					if (hashtable == null)
					{
						return false;
					}
					m_exists = true;
				}
				catch
				{
					return false;
				}
			}
			return m_exists.Value;
		}
	}

	internal bool PropertiesInitialized => m_htProperties != null;

	internal bool SkipIrmChecks { get; set; }

	public Hashtable Properties => PropertiesCore(throwException: true);

	[ClientCallableConstraint(Type = ClientCallableConstraintType.NotNull)]
	[ClientCallableProperty(Name = "Properties")]
	internal SPPropertyValues Properties_Client
	{
		get
		{
			ThrowIfNullProperties();
			if (m_allProps == null)
			{
				m_allProps = new SPFilePropertyValues(this);
			}
			return m_allProps;
		}
	}

	[SuppressPoundPercentUnsafeRef(new string[] { "4bfb69d4-33a9-4a8d-881d-2fdbffbb0634" })]
	public SPLinkCollection ForwardLinks
	{
		get
		{
			if (m_lcp == null)
			{
				m_lcp = new SPLinkCollectionPair(Web, Url);
			}
			return m_lcp.ForwardLinks;
		}
	}

	[SuppressPoundPercentUnsafeRef(new string[] { "4bfb69d4-33a9-4a8d-881d-2fdbffbb0634" })]
	public SPLinkCollection BackwardLinks
	{
		get
		{
			if (m_lcp == null)
			{
				m_lcp = new SPLinkCollectionPair(Web, Url);
			}
			return m_lcp.BackwardLinks;
		}
	}

	[ClientCallable]
	public string Title
	{
		[ClientCallableExceptionConstraint(FixedId = "filenotfound", Condition = "File cannot be found.", ErrorType = typeof(FileNotFoundException))]
		get
		{
			return (string)Properties["vti_title"];
		}
	}

	[ClientCallable]
	public long Length
	{
		[ClientCallableExceptionConstraint(FixedId = "accessdenied", Condition = "Lack of permissions to perform the operation.", ErrorType = typeof(UnauthorizedAccessException))]
		[ClientCallableExceptionConstraint(FixedId = "filenotfound", Condition = "File cannot be found.", ErrorType = typeof(FileNotFoundException))]
		get
		{
			if (KillDownloadaspxOptimizations)
			{
				return System.Convert.ToInt64(Properties["vti_filesize"]);
			}
			if (!m_length.HasValue)
			{
				m_length = System.Convert.ToInt64(Properties["vti_filesize"]);
			}
			return m_length.Value;
		}
	}

	public long TotalLength
	{
		get
		{
			SPResourcePath serverRelativeUrlFromUrl = Web.GetServerRelativeUrlFromUrl(Path, includeQueryString: true, canonicalizeUrl: false);
			Microsoft.SharePoint.WebPartPages.Utility.SplitUrl(serverRelativeUrlFromUrl, out var dirName, out var leafName);
			Web.Request.GetSizeOfWebPartsOnPage(Web.Url, SPResourcePath.ToDecodedUrl(dirName), SPResourcePath.ToDecodedUrl(leafName), out var dSizeOfParts, out var dSizeOfFragments);
			return Length + dSizeOfParts + dSizeOfFragments;
		}
	}

	[SubsetCallableExcludeMember(SubsetCallableExcludeMemberType.UnsupportedSPType)]
	public SPUserStorageCollection LengthByUser
	{
		get
		{
			SPLimitedWebPartManager sPLimitedWebPartManager = null;
			try
			{
				sPLimitedWebPartManager = GetLimitedWebPartManager(PersonalizationScope.Shared);
			}
			catch
			{
			}
			return sPLimitedWebPartManager?.WebPartManager.LengthByUser;
		}
	}

	[ClientCallable]
	public SPUser Author
	{
		[ClientCallableExceptionConstraint(FixedId = "filenotfound", Condition = "File cannot be found.", ErrorType = typeof(FileNotFoundException))]
		get
		{
			string text = (string)Properties["vti_author"];
			SPUser sPUser = null;
			if (text == null || text == string.Empty)
			{
				sPUser = null;
			}
			else
			{
				try
				{
					sPUser = Web.SiteUsers[text];
				}
				catch (SPException ex)
				{
					if (SPClaimEncodingManager.IsEncodedClaimUser(text))
					{
						throw;
					}
					ULS.SendTraceTag(22110615u, ULSCat.msoulscat_WSS_Files, ULSTraceLevel.High, "SPFile.Author failed to look up user: '{0}' with Exception: '{1}'. Trying the claim user.", text, ex.Message);
					sPUser = GetUserFallback(text);
					if (sPUser == null)
					{
						throw;
					}
					ULS.SendTraceTag(22110616u, ULSCat.msoulscat_WSS_Files, ULSTraceLevel.High, "Get author was successful with fallback.");
				}
			}
			return sPUser;
		}
	}

	[ClientCallable]
	public SPUser ModifiedBy
	{
		[ClientCallableExceptionConstraint(FixedId = "FileNotFound", ErrorType = typeof(FileNotFoundException), Condition = "File cannot be found.")]
		get
		{
			if (m_modifiedByUser == null)
			{
				string text = (string)Properties["vti_modifiedby"];
				if (string.IsNullOrEmpty(text))
				{
					m_modifiedByUser = null;
				}
				else
				{
					try
					{
						m_modifiedByUser = Web.SiteUsers[text];
					}
					catch (SPException ex)
					{
						if (SPClaimEncodingManager.IsEncodedClaimUser(text))
						{
							throw;
						}
						ULS.SendTraceTag(2160411u, ULSCat.msoulscat_WSS_Files, ULSTraceLevel.High, "SPFile.ModifiedBy failed to look up the user:'{0}' with Exception:'{1}. Trying the claims user.", text, ex.Message);
						m_modifiedByUser = GetUserFallback(text);
						if (m_modifiedByUser == null)
						{
							throw;
						}
						ULS.SendTraceTag(2160412u, ULSCat.msoulscat_WSS_Files, ULSTraceLevel.High, "GetModifiedByFallback was succesful in getting the user.");
					}
				}
			}
			return m_modifiedByUser;
		}
	}

	[ClientCallable]
	public DateTime TimeCreated
	{
		[ClientCallableExceptionConstraint(FixedId = "FileNotFound", ErrorType = typeof(FileNotFoundException), Condition = "File cannot be found.")]
		get
		{
			return DateTime.SpecifyKind((DateTime)Properties["vti_timecreated"], DateTimeKind.Utc);
		}
	}

	internal DateTime TimeLastWritten => DateTime.SpecifyKind((DateTime)Properties["vti_timelastwritten"], DateTimeKind.Utc);

	[ClientCallable]
	public DateTime TimeLastModified
	{
		[ClientCallableExceptionConstraint(FixedId = "FileNotFound", ErrorType = typeof(FileNotFoundException), Condition = "File cannot be found.")]
		get
		{
			return DateTime.SpecifyKind((DateTime)Properties["vti_timelastmodified"], DateTimeKind.Utc);
		}
	}

	[ClientCallable]
	public SPCustomizedPageStatus CustomizedPageStatus
	{
		get
		{
			string setupPath = SetupPath;
			if (string.IsNullOrEmpty(setupPath))
			{
				return SPCustomizedPageStatus.None;
			}
			bool flag = false;
			try
			{
				object obj = Properties["vti_hasdefaultcontent"];
				if (obj != null)
				{
					flag = bool.Parse((string)obj);
				}
			}
			catch (FormatException)
			{
			}
			if (!flag)
			{
				return SPCustomizedPageStatus.Customized;
			}
			return SPCustomizedPageStatus.Uncustomized;
		}
	}

	internal string SetupPath
	{
		get
		{
			object obj = Properties["vti_setuppath"];
			return obj as string;
		}
	}

	[ClientCallable]
	public string ETag
	{
		[ClientCallableExceptionConstraint(FixedId = "filenotfound", Condition = "File cannot be found.", ErrorType = typeof(FileNotFoundException))]
		get
		{
			if (KillDownloadaspxOptimizations)
			{
				return (string)Properties["vti_etag"];
			}
			if (m_etag == null)
			{
				m_etag = (string)Properties["vti_etag"];
			}
			return m_etag;
		}
	}

	public SPLockType LockType
	{
		get
		{
			object obj = Properties["vti_sourcecontrollocktype"];
			if (obj != null && Properties.ContainsKey("vti_sourcecontrollockexpiresvalue") && Properties.ContainsKey("vti_sourcecontroltimecheckedout") && Properties.ContainsKey("vti_sourcecontrolcheckedoutby"))
			{
				return (SPLockType)(int)obj;
			}
			return SPLockType.None;
		}
	}

	public string LockId
	{
		get
		{
			object obj = Properties["vti_sourcecontrollockid"];
			return (string)obj;
		}
	}

	public DateTime LockedDate
	{
		get
		{
			object obj = Properties["vti_sourcecontroltimecheckedout"];
			if (LockType == SPLockType.None || obj == null)
			{
				throw SPFileLockException.MakeGenericException(this, SPFileLockExceptionType.NoLockExists);
			}
			return (DateTime)obj;
		}
	}

	public DateTime LockExpires
	{
		get
		{
			object obj = Properties["vti_sourcecontrollockexpiresvalue"];
			if (LockType == SPLockType.None || obj == null)
			{
				throw SPFileLockException.MakeGenericException(this, SPFileLockExceptionType.NoLockExists);
			}
			return (DateTime)obj;
		}
	}

	[ClientCallableConstraint(Type = ClientCallableConstraintType.Custom, Value = "MUST return null if there is no lock.", FixedId = "1")]
	[ClientCallable]
	public SPUser LockedByUser
	{
		[ClientCallableExceptionConstraint(FixedId = "filenotfound", Condition = "File cannot be found.", ErrorType = typeof(FileNotFoundException))]
		get
		{
			object obj = Properties["vti_sourcecontrolcheckedoutby"];
			if (LockType == SPLockType.None || obj == null)
			{
				return null;
			}
			return Web.SiteUsers[(string)obj];
		}
	}

	[Obsolete("SPFile.CheckOutStatus is obsolete. Use SPFile.CheckOutType instead.")]
	public SPCheckOutStatus CheckOutStatus
	{
		get
		{
			if (CheckOutType == SPCheckOutType.Online)
			{
				return SPCheckOutStatus.LongTerm;
			}
			if (CheckOutType == SPCheckOutType.Offline)
			{
				return SPCheckOutStatus.LongTermOffline;
			}
			if (LockType != SPLockType.None)
			{
				return SPCheckOutStatus.ShortTerm;
			}
			return SPCheckOutStatus.None;
		}
	}

	[ClientCallable]
	public SPCheckOutType CheckOutType
	{
		get
		{
			object obj = Properties["vti_sourcecontrolcheckouttolocal"];
			if (obj != null && Properties.ContainsKey("vti_sourcecontroltimecheckedout") && Properties.ContainsKey("vti_sourcecontrolcheckedoutby"))
			{
				if ((string)obj == "true")
				{
					return SPCheckOutType.Offline;
				}
				return SPCheckOutType.Online;
			}
			return SPCheckOutType.None;
		}
	}

	public DateTime CheckedOutDate
	{
		get
		{
			object obj = Properties["vti_sourcecontroltimecheckedout"];
			if (CheckOutType == SPCheckOutType.None || obj == null)
			{
				throw SPFileCheckOutException.MakeGenericException(this, SPFileCheckOutExceptionType.NoCheckOutExists);
			}
			return (DateTime)obj;
		}
	}

	[Obsolete("SPFile.CheckOutExpires is obsolete. Use SPFile.LockExpires instead.")]
	public DateTime CheckOutExpires
	{
		get
		{
			object obj = Properties["vti_sourcecontrollockexpiresvalue"];
			if (CheckOutType == SPCheckOutType.None || obj == null)
			{
				throw SPFileCheckOutException.MakeGenericException(this, SPFileCheckOutExceptionType.NoCheckOutExists);
			}
			return (DateTime)obj;
		}
	}

	[Obsolete("SPFile.CheckedOutBy is obsolete.  Use SPFile.LockedByUser or SPFile.CheckedOutByUser instead.")]
	public SPUser CheckedOutBy
	{
		get
		{
			object obj = Properties["vti_sourcecontrolcheckedoutby"];
			if (obj == null)
			{
				return null;
			}
			return Web.SiteUsers[(string)obj];
		}
	}

	[ClientCallable]
	public SPUser CheckedOutByUser
	{
		get
		{
			object obj = Properties["vti_sourcecontrolcheckedoutby"];
			if (CheckOutType == SPCheckOutType.None || obj == null)
			{
				return null;
			}
			return Web.SiteUsers[(string)obj];
		}
	}

	[ClientCallableConstraint(Type = ClientCallableConstraintType.MaxLength, Value = 1023)]
	[ClientCallable]
	public string CheckInComment
	{
		get
		{
			string text = (string)Properties["vti_sourcecontrolcheckincomment"];
			if (text == null)
			{
				text = "";
			}
			return text;
		}
	}

	internal string LockedByUserIdentity
	{
		get
		{
			if (Web.Site.WebApplication.UseClaimsAuthentication)
			{
				return LockedByUser.Name.ToString();
			}
			return LockedByUser.LoginName.ToString();
		}
	}

	internal string CheckedOutByUserIdentity
	{
		get
		{
			if (Web.Site.WebApplication.UseClaimsAuthentication)
			{
				return CheckedOutByUser.Name.ToString();
			}
			return CheckedOutByUser.LoginName.ToString();
		}
	}

	public string Generator => (string)Properties["vti_generator"];

	public string CharSetName => (string)Properties["vti_charset"];

	public string ProgID => (string)Properties["vti_progid"];

	[ClientCallable]
	public int UIVersion
	{
		[ClientCallableExceptionConstraint(FixedId = "FileNotFound", ErrorType = typeof(FileNotFoundException), Condition = "File cannot be found.")]
		get
		{
			return SPFileVersionCollection.VersionIdFromObject(Properties);
		}
	}

	[ClientCallable]
	public int MajorVersion
	{
		[ClientCallableExceptionConstraint(FixedId = "FileNotFound", ErrorType = typeof(FileNotFoundException), Condition = "File cannot be found.")]
		get
		{
			return UIVersion / MAX_MINORVERSION;
		}
	}

	[ClientCallable]
	public int MinorVersion
	{
		[ClientCallableExceptionConstraint(FixedId = "FileNotFound", ErrorType = typeof(FileNotFoundException), Condition = "File cannot be found.")]
		get
		{
			return UIVersion % MAX_MINORVERSION;
		}
	}

	[ClientCallableConstraint(Type = ClientCallableConstraintType.NotNull)]
	[ClientCallable]
	public string UIVersionLabel
	{
		[ClientCallableExceptionConstraint(FixedId = "FileNotFound", ErrorType = typeof(FileNotFoundException), Condition = "File cannot be found.")]
		get
		{
			return MajorVersion.ToString() + '.' + MinorVersion.ToString();
		}
	}

	[ClientCallable]
	internal SPFileVersionEventCollection VersionEvents
	{
		get
		{
			if (m_versionEvents == null)
			{
				m_versionEvents = new SPFileVersionEventCollection(this);
			}
			return m_versionEvents;
		}
	}

	internal SPFileCollection Files
	{
		get
		{
			EnsureParentFileCollection();
			return m_Files;
		}
	}

	internal SPFolder CachedParentFolder
	{
		get
		{
			if (m_parentFolder == null)
			{
				m_parentFolder = ParentFolder;
			}
			return m_parentFolder;
		}
	}

	public SPFolder ParentFolder
	{
		get
		{
			if (m_Files == null)
			{
				int num = SPResourcePath.GetDecodedUrlOrDefault(Path).LastIndexOf('/');
				if (-1 == num)
				{
					return Web.RootFolder;
				}
				SPResourcePath path = SPResourcePath.FromDecodedUrl(SPResourcePath.GetDecodedUrlOrDefault(Path).Substring(0, num));
				return Web.GetFolder(path);
			}
			return m_Files.Folder;
		}
	}

	[PoundPercentUnsafe(Message = "Use Path instead", ID = "4bfb69d4-33a9-4a8d-881d-2fdbffbb0634", AlternateNotImplemented = false)]
	public string Url
	{
		get
		{
			if (m_strUncanoicalWebRelativeUrl != null)
			{
				return m_strUncanoicalWebRelativeUrl;
			}
			return SPResourcePath.GetDecodedUrlOrDefault(Path);
		}
	}

	public SPResourcePath Path
	{
		get
		{
			EnsureWebRelativeUrl();
			return m_strWebRelativeUrl;
		}
	}

	internal SPResourcePath FullPath => SPUrlUtility.CombineUrl(Web.Path, Path);

	[ClientCallable]
	public Guid UniqueId
	{
		get
		{
			if (m_uniqueId == Guid.Empty)
			{
				if (m_htProperties != null)
				{
					string g = m_htProperties["vti_replid"].ToString().Substring(4);
					m_uniqueId = new Guid(g);
				}
				else
				{
					EnsureUniqueId();
				}
			}
			return m_uniqueId;
		}
		internal set
		{
			if (m_uniqueId == Guid.Empty)
			{
				m_uniqueId = value;
			}
		}
	}

	internal Guid UniqueIdOrNew
	{
		get
		{
			if (!Exists)
			{
				return NewDocId;
			}
			return UniqueId;
		}
	}

	internal Guid ParentId
	{
		get
		{
			if (!m_parentId.HasValue)
			{
				m_parentId = new Guid((string)Properties["vti_parentid"]);
			}
			return m_parentId.Value;
		}
	}

	[ClientCallableConstraint(Type = ClientCallableConstraintType.NotNull)]
	[ClientCallable]
	[PoundPercentUnsafe(ID = "a1293b94-8865-4d4d-98a6-11b20bf9f52c", Message = "Use LinkingUri instead")]
	public string LinkingUrl => GetLinkingUrlInternal(encode: false);

	[ClientCallableConstraint(Type = ClientCallableConstraintType.NotNull)]
	[ClientCallable]
	public Uri LinkingUri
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

	[ClientCallableConstraint(Type = ClientCallableConstraintType.NotNull)]
	[ClientCallableConstraint(Type = ClientCallableConstraintType.ServerRelativeUrl)]
	[ClientCallable]
	[PoundPercentUnsafe(Message = "Use ServerRelativePath instead", ID = "a1ff5589-a86b-4def-a230-952b687944bd", AlternateNotImplemented = false)]
	public string ServerRelativeUrl
	{
		get
		{
			if (Web.ServerRelativeUrl == "/")
			{
				return Web.ServerRelativeUrl + Url;
			}
			return Web.ServerRelativeUrl + "/" + Url;
		}
	}

	[ClientCallableProperty(IsBeta = true, ExcludeFromDefaultRetrieve = true)]
	public SPResourcePath ServerRelativePath
	{
		get
		{
			if (Web.ServerRelativeUrl == "/")
			{
				return SPResourcePath.Concat(Web.ServerRelativePath, Path);
			}
			return SPResourcePath.Concat(Web.ServerRelativePath, SPResourcePath.DirectorySeparator, Path);
		}
	}

	[PoundPercentUnsafe(ID = "84b03d49-433e-4675-8c81-45bd5395adc9", AlternateNotImplemented = true)]
	internal string FullUrl => Web.Url + '/' + Url;

	internal string CanonicalId => SPObjectFactory.GetFileCanonicalId(this);

	[PoundPercentUnsafe(ID = "fb551de2-6edc-4f36-a180-137ebc8cb031", AlternateNotImplemented = true)]
	public string IconUrl
	{
		get
		{
			if (m_strIconUrl == null)
			{
				GetIconUrl();
			}
			return m_strIconUrl;
		}
	}

	[ClientCallableConstraint(Type = ClientCallableConstraintType.MaxLength, Value = 260)]
	[ClientCallableConstraint(Type = ClientCallableConstraintType.NotNull)]
	[ClientCallable]
	public string Name
	{
		[ClientCallableExceptionConstraint(FixedId = "filenotfound", Condition = "File cannot be found.", ErrorType = typeof(FileNotFoundException))]
		get
		{
			return System.IO.Path.GetFileName(SPResourcePath.ToDecodedUrl(Path));
		}
	}

	internal int DocVersion
	{
		get
		{
			if (!m_docVersion.HasValue)
			{
				object obj = Properties["vti_docstoreversion"];
				if (obj != null)
				{
					m_docVersion = (int)obj;
				}
				else
				{
					m_docVersion = -1;
				}
			}
			return m_docVersion.Value;
		}
	}

	internal int MetaInfoVersion
	{
		get
		{
			object obj = Properties["vti_metainfoversion"];
			if (obj != null)
			{
				return (int)obj;
			}
			return -1;
		}
	}

	internal int InternalVersion
	{
		get
		{
			object obj = Properties["vti_internalversion"];
			if (obj != null)
			{
				return (int)obj;
			}
			return -1;
		}
	}

	internal long NextBSN
	{
		get
		{
			if (!m_nextBSN.HasValue)
			{
				m_nextBSN = long.Parse((string)Properties["vti_nextbsn"], CultureInfo.InvariantCulture);
			}
			return m_nextBSN.Value;
		}
	}

	internal long NextBSNAllocated
	{
		get
		{
			if (!m_nextBSNAllocated.HasValue && Properties.ContainsKey("vti_nextbsnallocated"))
			{
				m_nextBSNAllocated = long.Parse((string)Properties["vti_nextbsnallocated"], CultureInfo.InvariantCulture);
			}
			if (m_nextBSNAllocated.HasValue)
			{
				return m_nextBSNAllocated.Value;
			}
			return NextBSN;
		}
	}

	[SubsetCallableExcludeMember(SubsetCallableExcludeMemberType.PerSpec)]
	internal SPFileStreamSchema StreamSchema
	{
		get
		{
			if (!m_sourceSchema.HasValue)
			{
				m_sourceSchema = (SPFileStreamSchema)System.Convert.ToByte(Properties["vti_streamschema"], CultureInfo.InvariantCulture);
			}
			return m_sourceSchema.Value;
		}
	}

	[SubsetCallableExcludeMember(SubsetCallableExcludeMemberType.DebugOnly)]
	internal SPFileBITSStreamInfo LastBITSCommit
	{
		get
		{
			string text = (string)Properties["vti_lastbitscommit"];
			if (string.IsNullOrEmpty(text))
			{
				ULS.SendTraceTag(9188448u, ULSCat.msoulscat_WSS_Files, ULSTraceLevel.Unexpected, "MKEY_LastBITSCommit property is null or empty");
				return null;
			}
			SPFileBITSStreamInfo sPFileBITSStreamInfo = SPFileBITSStreamInfo.FromString(text);
			if (sPFileBITSStreamInfo == null)
			{
				ULS.SendTraceTag(9188449u, ULSCat.msoulscat_WSS_Files, ULSTraceLevel.Unexpected, "SPFileBITSStreamInfo object is null");
			}
			return sPFileBITSStreamInfo;
		}
	}

	internal byte[] XorHash => GetHashFromStreamHash((string)Properties["vti_streamhash"]);

	[ClientCallable]
	internal string ContentTag
	{
		get
		{
			if (m_contentTag == null)
			{
				m_contentTag = (string)Properties["vti_contenttag"];
			}
			return m_contentTag;
		}
	}

	internal int ContentVersion
	{
		get
		{
			if (!m_contentVer.HasValue)
			{
				object obj = Properties["vti_contentversion"];
				if (obj != null)
				{
					m_contentVer = (int)obj;
				}
				else
				{
					m_contentVer = -1;
				}
			}
			return m_contentVer.Value;
		}
	}

	internal bool ContentTagIsDirty
	{
		get
		{
			if (!m_contentVersionIsDirty.HasValue)
			{
				object obj = Properties["vti_contentversionisdirty"];
				if (obj != null)
				{
					m_contentVersionIsDirty = !((string)obj == "false");
				}
			}
			return m_contentVersionIsDirty.Value;
		}
	}

	internal ulong BlobSequenceNumber
	{
		get
		{
			if (m_bsn == 0)
			{
				string text = (string)Properties["vti_bsn"];
				if (!string.IsNullOrEmpty(text))
				{
					m_bsn = ulong.Parse(text, CultureInfo.InvariantCulture);
				}
			}
			return m_bsn;
		}
	}

	public bool RequiresCheckout => DocumentLibrary?.ForceCheckout ?? false;

	public SPDocumentLibrary DocumentLibrary
	{
		get
		{
			if (m_doclib == null)
			{
				Guid documentLibraryId = DocumentLibraryId;
				if (documentLibraryId == Guid.Empty)
				{
					m_doclib = null;
				}
				else
				{
					m_doclib = Web.Lists.GetListById(documentLibraryId, bThrowException: false) as SPDocumentLibrary;
				}
			}
			return m_doclib;
		}
	}

	[ClientCallableConstraint(Type = ClientCallableConstraintType.NotNull)]
	[ClientCallable]
	public SPFileVersionCollection Versions
	{
		get
		{
			if (m_FileVersions == null)
			{
				m_FileVersions = new SPFileVersionCollection(Web, this);
			}
			return m_FileVersions;
		}
	}

	[SuppressPoundPercentUnsafeRef(new string[] { "a1ff5589-a86b-4def-a230-952b687944bd", "048e464b-691f-4f51-9b05-809ce40d6a7f" })]
	public SPListItem Item
	{
		get
		{
			if (m_Item == null)
			{
				if (m_Files == null)
				{
					m_Item = Web.GetItem(ServerRelativePath, true, false, false);
				}
				else
				{
					m_Item = m_Files.Folder.GetItem(ServerRelativePath);
				}
			}
			return m_Item;
		}
	}

	[ClientCallable]
	public SPListItem ListItemAllFields
	{
		get
		{
			if (m_Item == null)
			{
				if (m_Files == null)
				{
					m_Item = Web.GetItem(ServerRelativePath, true, false, false);
				}
				else
				{
					m_Item = m_Files.Folder.GetItem(ServerRelativePath);
				}
			}
			return m_Item;
		}
	}

	public bool InDocumentLibrary => Guid.Empty != DocumentLibraryId;

	[ClientCallableProperty(Name = "ListId", ExcludeFromDefaultRetrieve = true)]
	internal Guid DocumentLibraryId
	{
		get
		{
			//IL_0091: Unknown result type (might be due to invalid IL or missing references)
			if (m_docLibGuid == Guid.Empty)
			{
				if (m_htProperties != null)
				{
					string text = (string)m_htProperties["vti_listid"];
					if (!string.IsNullOrEmpty(text))
					{
						Guid.TryParse(text, out m_docLibGuid);
					}
				}
				if (m_docLibGuid == Guid.Empty)
				{
					if (m_Files != null)
					{
						m_docLibGuid = m_Files.DocumentLibraryId;
					}
					else
					{
						string containingList = Web.Request.GetContainingList(Web.Url, SPResourcePath.ToStorePath(Path), bFile: true, bIsDocLib: true);
						if (!string.IsNullOrEmpty(containingList))
						{
							m_docLibGuid = new Guid(containingList);
						}
					}
				}
			}
			return m_docLibGuid;
		}
	}

	[ClientCallableProperty(ExcludeFromDefaultRetrieve = true)]
	internal Guid WebId => Web.ID;

	[ClientCallableProperty(ExcludeFromDefaultRetrieve = true)]
	internal Guid SiteId => Web.Site.ID;

	[ClientCallable]
	public SPFileLevel Level
	{
		[ClientCallableExceptionConstraint(FixedId = "filenotfound", Condition = "File cannot be found.", ErrorType = typeof(FileNotFoundException))]
		get
		{
			if (!m_iLevel.HasValue)
			{
				m_iLevel = (SPFileLevel)(int)Properties["vti_level"];
			}
			return m_iLevel.Value;
		}
	}

	internal SPFileLevel? LevelOrNullIfNotExist
	{
		get
		{
			if (!Exists)
			{
				return null;
			}
			return Level;
		}
	}

	[Obsolete("This member is obsolete.", false)]
	[SubsetCallableIncludeObsoleteMember]
	public bool IsConvertedFile => !string.IsNullOrEmpty(SourceLeafName);

	[Obsolete("This member is obsolete.", false)]
	[SubsetCallableIncludeObsoleteMember]
	public string SourceLeafName
	{
		get
		{
			if (!m_bTriedToGetParentLeafName)
			{
				m_bTriedToGetParentLeafName = true;
				if (Properties["vti_dtparentleafname"] != null)
				{
					m_strParentLeafName = (string)Properties["vti_dtparentleafname"];
				}
			}
			return m_strParentLeafName;
		}
	}

	[Obsolete("This member is obsolete.", false)]
	[SubsetCallableIncludeObsoleteMember]
	public int SourceUIVersion
	{
		get
		{
			if (m_TransformParentUIVersion == -2)
			{
				if (Properties["vti_dtparentversion"] != null)
				{
					m_TransformParentUIVersion = (int)Properties["vti_dtparentversion"];
				}
				else
				{
					m_TransformParentUIVersion = -1;
				}
			}
			return m_TransformParentUIVersion;
		}
	}

	[Obsolete("This member is obsolete.", false)]
	[SubsetCallableIncludeObsoleteMember]
	public Guid GeneratingConverterId
	{
		get
		{
			if (!m_bTriedToGetGeneratingTransformerId)
			{
				m_bTriedToGetGeneratingTransformerId = true;
				if (Properties["vti_dttransformerid"] != null)
				{
					m_GeneratingTransformerId = new Guid(Properties["vti_dttransformerid"].ToString());
				}
			}
			return m_GeneratingTransformerId;
		}
	}

	[Obsolete("This member is obsolete.", false)]
	[SubsetCallableIncludeObsoleteMember]
	public SPFile SourceFile
	{
		get
		{
			if (!m_bTriedToGetTransformParent)
			{
				m_bTriedToGetTransformParent = true;
				if (IsConvertedFile)
				{
					try
					{
						m_TransformParent = Files[SourceLeafName];
					}
					catch (ArgumentException)
					{
						m_TransformParent = null;
					}
					if (m_TransformParent != null && m_TransformParent.UIVersion != SourceUIVersion)
					{
						m_TransformParent = null;
					}
				}
			}
			return m_TransformParent;
		}
	}

	public SPWeb Web => m_Web;

	private Guid WebIdForAuditing => m_webIdForAuditing;

	public bool ServerRedirected => ServerRedirectedUrl != null;

	[SuppressPoundPercentUnsafeRef(new string[] { "4bfb69d4-33a9-4a8d-881d-2fdbffbb0634" })]
	internal string ServerRedirectedUrl => SPUtility.MapToServerFileRedirect(Web, Web.GetServerRelativeUrlFromUrl(Path, includeQueryString: true, canonicalizeUrl: false), ProgID, UniqueId, bForHtmlRender: false, -1);

	public bool IsIRMed => EffectiveInformationRightsManagementSettings != null;

	[ClientCallable(IsBeta = true)]
	public bool IrmEnabled
	{
		get
		{
			Guid tenantId = Guid.Empty;
			if (Web.Site.SiteSubscription != null)
			{
				tenantId = Web.Site.SiteSubscription.Id.Id;
			}
			if (!SPInformationRightsManagementFileSettings.IsFlightingEnabledForUser(tenantId))
			{
				return false;
			}
			object property = GetProperty("vti_irm_IrmEnabled");
			if (property == null || !(property is int))
			{
				return false;
			}
			return (int)property == 2;
		}
		set
		{
			Guid tenantId = Guid.Empty;
			if (Web.Site.SiteSubscription != null)
			{
				tenantId = Web.Site.SiteSubscription.Id.Id;
			}
			if (!SPInformationRightsManagementFileSettings.IsFlightingEnabledForUser(tenantId))
			{
				throw new NotImplementedException();
			}
			if (GetContainingList() == null)
			{
				throw new NotSupportedException();
			}
			SetProperty("vti_irm_IrmEnabled", value ? 2 : 0);
			SetProperty("vti_irm_IrmCopyFromLicense", 0);
		}
	}

	internal bool IrmEnabledByPolicy
	{
		get
		{
			Guid tenantId = Guid.Empty;
			if (Web.Site.SiteSubscription != null)
			{
				tenantId = Web.Site.SiteSubscription.Id.Id;
			}
			if (!SPInformationRightsManagementFileSettings.IsFlightingEnabledForPolicy(tenantId))
			{
				return false;
			}
			object property = GetProperty("vti_irm_dlp_IrmEnabled");
			if (property == null || !(property is int))
			{
				return false;
			}
			return (int)property == 2;
		}
	}

	[ClientCallable(IsBeta = true)]
	[SubsetCallableExcludeMember(SubsetCallableExcludeMemberType.PerSpec)]
	public SPInformationRightsManagementFileSettings InformationRightsManagementSettings => new SPInformationRightsManagementFileSettings(this);

	[ClientCallable(IsBeta = true)]
	[SubsetCallableExcludeMember(SubsetCallableExcludeMemberType.PerSpec)]
	public SPEffectiveInformationRightsManagementSettings EffectiveInformationRightsManagementSettings
	{
		get
		{
			//IL_0011: Unknown result type (might be due to invalid IL or missing references)
			if (Web.Request.FIrmProtectorFor(SPResourcePath.ToStorePath(ServerRelativePath)) && SPIrmSettingsHelper.IsSiteSubscriptionIrmEnabled(Web.Site))
			{
				if (IrmEnabledByPolicy)
				{
					return new SPEffectiveInformationRightsManagementSettings(this, getDlpSettings: true);
				}
				SPList containingList = GetContainingList();
				if (containingList != null && containingList.IrmEnabled)
				{
					return new SPEffectiveInformationRightsManagementSettings(containingList);
				}
				if (IrmEnabled)
				{
					return new SPEffectiveInformationRightsManagementSettings(this);
				}
			}
			return null;
		}
	}

	internal bool StreamInLine
	{
		get
		{
			bool result = false;
			Guid iD = Web.Site.ID;
			Guid uniqueId = UniqueId;
			SqlSession sqlSession = Web.Site.SqlSession;
			int value = 1;
			int value2 = 1;
			int value3 = 0;
			int value4 = 62914560;
			try
			{
				using SPSqlCommand sPSqlCommand = SPStoredProceduresContent.proc_GetDocStreamsForABS(iD, uniqueId, value3, value4, value, value2, uniqueId, 0, 0L);
				using (new SPSecurityOnOperationScope(SPSecurity.SPOperationCode.ReadOnlyOpenPermissionCheck, new SPNoCheckSecurableObject()))
				{
					using SqlDataReader sqlDataReader = sqlSession.ExecuteReader(sPSqlCommand, CommandBehavior.SequentialAccess);
					while (sqlDataReader.Read())
					{
						result = true;
					}
				}
				if (sPSqlCommand.ReturnValue != 0)
				{
					throw SPException.FromWin32(sPSqlCommand.ReturnValue);
				}
			}
			catch (SqlException ex)
			{
				ULS.SendTraceTag(4846422u, ULSCat.msoulscat_WSS_Database, ULSTraceLevel.High, "Failed to get the stream out from Site {0} with exception: {1}", iD.ToString(), ex.ToString());
			}
			return result;
		}
	}

	[SubsetCallableExcludeMember(SubsetCallableExcludeMemberType.PerSpec)]
	public bool IsSharedAccessRequested => CobaltUtils.IsFileCoauthoring(this);

	public SPEventReceiverDefinitionCollection EventReceivers => new SPEventReceiverDefinitionCollection(this);

	bool ISPShareableByLinkObject.IsContainer
	{
		[SubsetCallableExcludeMember(SubsetCallableExcludeMemberType.UnsupportedSPType)]
		get
		{
			return false;
		}
	}

	SPSecurableObject ISPShareableObject.Securable
	{
		[SubsetCallableExcludeMember(SubsetCallableExcludeMemberType.UnsupportedSPType)]
		get
		{
			return Item;
		}
	}

	internal long MetadataNextBSN
	{
		get
		{
			if (!m_metadataNextBSN.HasValue)
			{
				m_metadataNextBSN = long.Parse((string)Properties["vti_metadatanextbsn"], CultureInfo.InvariantCulture);
			}
			return m_metadataNextBSN.Value;
		}
	}

	internal long PreviewNextBSN
	{
		get
		{
			if (Web.Site.ContentDatabase.SupportsBSNAllocatorsTable)
			{
				if (!m_previewNextBSN.HasValue)
				{
					m_previewNextBSN = long.Parse((string)Properties["vti_previewnextbsn"], CultureInfo.InvariantCulture);
				}
				return m_previewNextBSN.Value;
			}
			return MetadataNextBSN;
		}
	}

	internal long PreviewNextBSNAlloc
	{
		get
		{
			if (Web.Site.ContentDatabase.SupportsPreviewAlloc)
			{
				if (!m_previewNextBSNAlloc.HasValue)
				{
					m_previewNextBSNAlloc = long.Parse((string)Properties["vti_previewnextbsnalloc"], CultureInfo.InvariantCulture);
				}
				return m_previewNextBSNAlloc.Value;
			}
			return PreviewNextBSN;
		}
	}

	internal long DocVizNextBSN
	{
		get
		{
			if (Web.Site.ContentDatabase.SupportsBSNAllocatorsTable)
			{
				if (!m_docvizNextBSN.HasValue)
				{
					m_docvizNextBSN = long.Parse((string)Properties["vti_docviznextbsn"], CultureInfo.InvariantCulture);
				}
				return m_docvizNextBSN.Value;
			}
			return MetadataNextBSN;
		}
	}

	internal long DurableStreamMetadataNextBSN
	{
		get
		{
			if (Web.Site.ContentDatabase.SupportsCoauthPartition)
			{
				if (!m_durableStreamMetadataNextBSN.HasValue)
				{
					m_durableStreamMetadataNextBSN = long.Parse((string)Properties["vti_durablestreammetadatanextbsn"], CultureInfo.InvariantCulture);
				}
				return m_durableStreamMetadataNextBSN.Value;
			}
			return MetadataNextBSN;
		}
	}

	internal long CoauthMetadataNextBSN
	{
		get
		{
			if (Web.Site.ContentDatabase.SupportsCoauthPartition)
			{
				if (!m_coauthMetadataNextBSN.HasValue)
				{
					m_coauthMetadataNextBSN = long.Parse((string)Properties["vti_coauthmetadatanextbsn"], CultureInfo.InvariantCulture);
				}
				return m_coauthMetadataNextBSN.Value;
			}
			return MetadataNextBSN;
		}
	}

	[ClientCallableProperty(ExcludeFromDefaultRetrieve = true, IsBeta = true)]
	internal ListPageRenderType PageRenderType
	{
		get
		{
			SPList containingList = GetContainingList();
			if (containingList == null)
			{
				return ListPageRenderType.Undefined;
			}
			SPLimitedWebPartManager sPLimitedWebPartManager = null;
			try
			{
				sPLimitedWebPartManager = GetLimitedWebPartManager(PersonalizationScope.Shared);
			}
			catch (Exception ex)
			{
				ULS.SendTraceTag(21233991u, ULSCat.msoulscat_WSS_Files, ULSTraceLevel.Medium, "PageRenderType fails to fine WebPartmanager for Exception: {0}. Only certain aspx page types can have WebPartManager.", ex.Message);
				return ListPageRenderType.Undefined;
			}
			try
			{
				SPLimitedWebPartCollection sPLimitedWebPartCollection = sPLimitedWebPartManager?.WebParts;
				if (sPLimitedWebPartCollection == null || sPLimitedWebPartCollection.Count != 1)
				{
					return ListPageRenderType.MultipeWePart;
				}
				XsltListViewWebPart xsltListViewWebPart = ((sPLimitedWebPartCollection == null || sPLimitedWebPartCollection.Count == 0) ? null : (sPLimitedWebPartCollection[0] as XsltListViewWebPart));
				if (xsltListViewWebPart != null)
				{
					if (containingList.ListExperienceOptions == SPListExperience.NewExperience)
					{
						return ListPageRenderType.Modern;
					}
					xsltListViewWebPart.RegsterFieldJSLink();
					if (xsltListViewWebPart.ShouldRenderNewExperience(out var _, out var _, out var renderType, containingList))
					{
						return ListPageRenderType.Modern;
					}
					return renderType;
				}
				if (sPLimitedWebPartCollection[0] is ListFormWebPart listFormWebPart)
				{
					if (SPContext.Current != null && SPContext.Current.FormContext != null)
					{
						SPContext.Current.FormContext.SetFormMode(listFormWebPart.ControlMode);
					}
					if (listFormWebPart.ShouldRenderNewExperience(out var _, out var _, out var renderType2, bLogging: false))
					{
						return ListPageRenderType.Modern;
					}
					return renderType2;
				}
				return ListPageRenderType.CustomizedPage;
			}
			finally
			{
				if (!SPKillSwitch.IsActivated(SPList.s_PageRenderTypeCacheKillSwitch, "12/28/2017", "PageRenderTypeCacheKillSwitch"))
				{
					sPLimitedWebPartManager?.Dispose();
				}
			}
		}
	}

	internal static bool ShouldEnableIrmUpload => true;

	[ClientCallableProperty(Name = "ClientActivities", ClientLibraryTargets = ClientLibraryTargets.RESTful, IsBeta = true, ExcludeFromDefaultRetrieve = true)]
	[SubsetCallableExcludeMember(SubsetCallableExcludeMemberType.PerSpec)]
	internal Stream ClientActivities
	{
		get
		{
			if ((SPContext.Current != null && !VariantConfiguration.IsExpFeatureToggleEnabled(SPContext.Current, ExpFeatureId.EnableFileGetClientActivities)) || !VariantConfiguration.IsExpFeatureToggleEnabled(SPContext.Current, ExpFeatureId.EnableClientActivitiesStorage))
			{
				return null;
			}
			Dictionary<string, object> properties = new Dictionary<string, object>();
			using SPReliabilityMonitor sPReliabilityMonitor = new SPReliabilityMonitor("SPListItem.ClientActivities", TaggingUtilities.ReserveTag(35727008u), TaggingUtilities.ReserveTag(35727009u), TaggingUtilities.ReserveTag(35727010u), SPLogType.Engagement, properties);
			try
			{
				SPListItem item = Item;
				item.CheckPermissions(SPBasePermissions.OpenItems);
				DateTime startTime = ClientActivityAccessor.InvalidActivityTime;
				DateTime endTime = ClientActivityAccessor.InvalidActivityTime;
				bool bIsAscending = false;
				bool bShowHidden = false;
				string skipToken = null;
				int fetchLimit = 0;
				ActivityRestUtils.GetQueryParams(RESTfulOperationContext.Current, out startTime, out endTime, out fetchLimit, out bIsAscending, out bShowHidden, out skipToken, 250, isClientActivities: true);
				ClientActivityToken token = (ClientActivityToken.IsValid(ref skipToken, isUrlSafe: true) ? new ClientActivityToken(skipToken) : new ClientActivityToken());
				JObject clientActivities = SPActivityController.GetClientActivities(this, startTime, endTime, fetchLimit, bIsAscending, token);
				sPReliabilityMonitor.Success(properties);
				if (RESTfulOperationContext.Current != null)
				{
					RESTfulOperationContext.Current.ResponseStreamContentType = "application/json; charset=utf-8";
				}
				MemoryStream memoryStream = new MemoryStream();
				ActivityUtils.SerializeToStream(clientActivities, memoryStream);
				return memoryStream;
			}
			catch (UnauthorizedAccessException ex)
			{
				sPReliabilityMonitor.ExpectedFailure(TaggingUtilities.ReserveTag(35727011u), ex);
				throw;
			}
			catch (Exception ex2)
			{
				ULS.SendTraceTag(35727040u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.High, "SPFile.ClientActivities: Exception while getting SPFile ClientActivities. Exception: [{0}]", ex2);
				sPReliabilityMonitor.UnexpectedFailure(ex2);
				throw;
			}
		}
	}

	[ClientCallableProperty(Name = "ActivityCapabilities", ClientLibraryTargets = ClientLibraryTargets.RESTful, IsBeta = true, ExcludeFromDefaultRetrieve = true)]
	internal SPActivityCapabilities ActivityCapabilities => CalculateActivityCapabilities();

	private static bool KillDownloadaspxOptimizations => SPKillSwitch.IsActivated(KillDownloadaspxOptimizationsId, "1/4/2018", "SNAP_KillDownloadaspxPropsFetchOptimizations");

	internal SPFile(SPFileCollection files, int index)
	{
		m_Files = files;
		m_Index = index;
		m_strWebRelativeUrl = SPResourcePath.FromDecodedUrl((string)m_Files.Folder.m_Files[0, index]);
		m_strUncanoicalWebRelativeUrl = null;
		m_Web = m_Files.Web;
		m_uniqueId = Guid.Empty;
		m_iLevel = null;
	}

	[PoundPercentUnsafe(Message = "Use SPFile(SPWeb web, SPResourcePath path) instead", ID = "6a1a4e12-6624-4a0d-ad8c-0c5af07ce213")]
	internal SPFile(SPWeb web, string strUrl)
		: this(web, strUrl, 0)
	{
	}

	internal SPFile(SPWeb web, SPResourcePath path)
		: this(web, path, 0)
	{
	}

	[PoundPercentUnsafe(Message = "Use SPFile(SPWeb web, SPResourcePath path, byte iLevel) instead", ID = "0c03b6ec-32b8-46a2-bf8e-a8bd0ea52283")]
	internal SPFile(SPWeb web, string strUrl, byte iLevel)
	{
		m_Files = null;
		m_Index = -1;
		m_strUncanoicalWebRelativeUrl = strUrl;
		string path = Microsoft.SharePoint.WebPartPages.Utility.CanonicalizeFullOrRelativeUrl(strUrl, includeQueryString: false);
		m_strWebRelativeUrl = SPResourcePath.FromDecodedUrl(path);
		m_Web = web;
		m_uniqueId = Guid.Empty;
		if (iLevel == 0)
		{
			m_iLevel = null;
		}
		else
		{
			m_iLevel = (SPFileLevel)iLevel;
		}
	}

	internal SPFile(SPWeb web, SPResourcePath path, byte iLevel)
	{
		m_Files = null;
		m_Index = -1;
		m_strWebRelativeUrl = path;
		m_strUncanoicalWebRelativeUrl = null;
		m_Web = web;
		m_uniqueId = Guid.Empty;
		if (iLevel == 0)
		{
			m_iLevel = null;
		}
		else
		{
			m_iLevel = (SPFileLevel)iLevel;
		}
	}

	internal SPFile(SPWeb web, Guid uniqueId)
	{
		m_Files = null;
		m_Index = -1;
		m_strWebRelativeUrl = null;
		m_strUncanoicalWebRelativeUrl = null;
		m_Web = web;
		m_uniqueId = uniqueId;
		m_iLevel = null;
	}

	[SuppressPoundPercentUnsafeRef(new string[] { "4bfb69d4-33a9-4a8d-881d-2fdbffbb0634" })]
	internal bool CheckExists()
	{
		bool flag = false;
		try
		{
			string url = Url;
			Guid uniqueId = UniqueId;
			return url != null && uniqueId != Guid.Empty;
		}
		catch (Exception)
		{
			return false;
		}
	}

	[SuppressPoundPercentUnsafeRef(new string[] { "4bfb69d4-33a9-4a8d-881d-2fdbffbb0634" })]
	internal void SendTrace(ULSCat cat, ULSTraceLevel trace)
	{
		try
		{
			ULS.SendTraceTag(1718105194u, cat, trace, "File: Url={0}, DocId={1}, Size={2}, ETag={3}, ContentTag={4}, ContentTagIsDirty={5}", Url, UniqueId, Length, ETag, ContentTag, ContentTagIsDirty);
			ULS.SendTraceTag(1718105195u, cat, trace, "File Lock: LockType={0}, LockId={1}, LockedByUser={2}, CheckOutType={3}", LockType, LockId, Properties["vti_sourcecontrolcheckedoutby"], CheckOutType);
		}
		catch
		{
		}
	}

	internal Hashtable PropertiesCore(bool throwException)
	{
		if (m_htProperties == null)
		{
			SPBasePermissions permMask = SPBasePermissions.EmptyMask;
			if (m_Files == null)
			{
				m_PropertyArray = Web.GetFileOrFolderProperties(Path, (ListDocsFlags)16, throwException, out permMask);
			}
			else
			{
				m_PropertyArray = m_Files.Folder.m_Files[1, m_Index];
				if (m_PropertyArray == m_Files.Folder.m_Files)
				{
					m_PropertyArray = Web.GetFileOrFolderProperties(Path, (ListDocsFlags)16, throwException, out permMask);
					if (m_PropertyArray != null)
					{
						m_Files.Folder.m_Files[1, m_Index] = m_PropertyArray;
					}
				}
				else if (m_Files.Folder.m_Files[2, m_Index] != null)
				{
					permMask = (SPBasePermissions)m_Files.Folder.m_Files[2, m_Index];
				}
			}
			if (m_PropertyArray != null)
			{
				m_htProperties = SPUtility.HashtableFromArray(m_PropertyArray);
				m_iLevel = (SPFileLevel)(int)m_htProperties["vti_level"];
			}
			if (m_htProperties != null)
			{
				InitializeStaticProperties(m_htProperties, permMask);
			}
		}
		return m_htProperties;
	}

	public void AddProperty(object key, object value)
	{
		Properties.Add(key, value);
	}

	public void DeleteProperty(object key)
	{
		Properties.Remove(key);
	}

	public void SetProperty(object key, object value)
	{
		Properties[key] = value;
	}

	public object GetProperty(object key)
	{
		return Properties[key];
	}

	internal void InitializeProperties(object metainfo, SPBasePermissions permMask)
	{
		m_PropertyArray = metainfo;
		m_htProperties = SPUtility.HashtableFromArray(m_PropertyArray);
		InitializeStaticProperties(m_htProperties, permMask);
	}

	private void InitializeStaticProperties(Hashtable props, SPBasePermissions permMask)
	{
		m_uniqueId = new Guid(props["vti_replid"].ToString().Substring(4));
		m_docVersion = (int)props["vti_docstoreversion"];
		m_contentTag = (string)props["vti_contenttag"];
		m_contentVersionIsDirty = !((string)props["vti_contentversionisdirty"] == "false");
		m_basePerms = permMask;
		m_nextBSN = long.Parse((string)props["vti_nextbsn"], CultureInfo.InvariantCulture);
		if (props.ContainsKey("vti_nextbsnallocated"))
		{
			m_nextBSNAllocated = long.Parse((string)props["vti_nextbsnallocated"], CultureInfo.InvariantCulture);
		}
		else
		{
			m_nextBSNAllocated = null;
		}
		m_metadataNextBSN = long.Parse((string)props["vti_metadatanextbsn"], CultureInfo.InvariantCulture);
		if (Web.Site.ContentDatabase.SupportsBSNAllocatorsTable)
		{
			if (props.ContainsKey("vti_previewnextbsn"))
			{
				m_previewNextBSN = long.Parse((string)props["vti_previewnextbsn"], CultureInfo.InvariantCulture);
			}
			else
			{
				m_previewNextBSN = null;
			}
			if (props.ContainsKey("vti_docviznextbsn"))
			{
				m_docvizNextBSN = long.Parse((string)props["vti_docviznextbsn"], CultureInfo.InvariantCulture);
			}
			else
			{
				m_docvizNextBSN = null;
			}
		}
		else
		{
			m_previewNextBSN = m_metadataNextBSN;
			m_docvizNextBSN = m_metadataNextBSN;
		}
		if (Web.Site.ContentDatabase.SupportsPreviewAlloc)
		{
			if (props.ContainsKey("vti_previewnextbsnalloc"))
			{
				m_previewNextBSNAlloc = long.Parse((string)props["vti_previewnextbsnalloc"], CultureInfo.InvariantCulture);
			}
			else
			{
				m_previewNextBSNAlloc = null;
			}
		}
		else
		{
			m_previewNextBSNAlloc = m_previewNextBSN;
		}
		if (Web.Site.ContentDatabase.SupportsCoauthPartition)
		{
			if (props.ContainsKey("vti_durablestreammetadatanextbsn"))
			{
				m_durableStreamMetadataNextBSN = long.Parse((string)props["vti_durablestreammetadatanextbsn"], CultureInfo.InvariantCulture);
			}
			else
			{
				m_durableStreamMetadataNextBSN = m_metadataNextBSN;
			}
			if (props.ContainsKey("vti_coauthmetadatanextbsn"))
			{
				m_coauthMetadataNextBSN = long.Parse((string)props["vti_coauthmetadatanextbsn"], CultureInfo.InvariantCulture);
			}
			else
			{
				m_coauthMetadataNextBSN = m_metadataNextBSN;
			}
		}
		else
		{
			m_durableStreamMetadataNextBSN = m_metadataNextBSN;
			m_coauthMetadataNextBSN = m_metadataNextBSN;
		}
		m_sourceSchema = (SPFileStreamSchema)System.Convert.ToByte(props["vti_streamschema"], CultureInfo.InvariantCulture);
	}

	private void DirtyStaticProperties()
	{
		m_basePerms = SPBasePermissions.EmptyMask;
		m_docVersion = null;
		m_contentTag = null;
		m_contentVersionIsDirty = null;
		m_nextBSN = null;
		m_nextBSNAllocated = null;
		m_metadataNextBSN = null;
		m_previewNextBSN = null;
		m_previewNextBSNAlloc = null;
		m_docvizNextBSN = null;
		m_durableStreamMetadataNextBSN = null;
		m_coauthMetadataNextBSN = null;
		m_sourceSchema = null;
		m_parentId = null;
		m_contentVer = null;
		m_modifiedByUser = null;
		m_exists = null;
		m_length = null;
		m_etag = null;
		m_virusStatus = null;
		m_virusVendorId = null;
	}

	internal void UpdateStaticProps(long newNextBSN, byte partition)
	{
		if (partition == PartitionDefinition.Content.SqlId)
		{
			m_nextBSN = newNextBSN;
			m_nextBSNAllocated = newNextBSN;
		}
		else if (partition == PartitionDefinition.ContentAlloc.SqlId)
		{
			m_nextBSNAllocated = newNextBSN;
		}
		else if (partition == PartitionDefinition.Preview.SqlId)
		{
			if (Web.Site.ContentDatabase.SupportsBSNAllocatorsTable)
			{
				m_previewNextBSN = newNextBSN;
			}
			else
			{
				m_metadataNextBSN = newNextBSN;
			}
		}
		else if (partition == PartitionDefinition.PreviewAlloc.SqlId)
		{
			if (Web.Site.ContentDatabase.SupportsPreviewAlloc)
			{
				m_previewNextBSNAlloc = newNextBSN;
			}
			else
			{
				m_previewNextBSN = newNextBSN;
			}
		}
		else if (partition == PartitionDefinition.DocVizPreview.SqlId)
		{
			if (Web.Site.ContentDatabase.SupportsBSNAllocatorsTable)
			{
				m_docvizNextBSN = newNextBSN;
			}
			else
			{
				m_metadataNextBSN = newNextBSN;
			}
		}
		else if (partition == PartitionDefinition.DurableStreamMetadata.SqlId)
		{
			if (Web.Site.ContentDatabase.SupportsCoauthPartition)
			{
				m_durableStreamMetadataNextBSN = newNextBSN;
			}
			else
			{
				m_metadataNextBSN = newNextBSN;
			}
		}
		else if (partition == PartitionDefinition.CoauthSignallingData.SqlId)
		{
			if (Web.Site.ContentDatabase.SupportsCoauthPartition)
			{
				m_coauthMetadataNextBSN = newNextBSN;
			}
			else
			{
				m_metadataNextBSN = newNextBSN;
			}
		}
		else
		{
			m_metadataNextBSN = newNextBSN;
		}
	}

	internal SPUser GetUserFallback(string userName)
	{
		string text = null;
		SPClaimProviderManager local = SPClaimProviderManager.Local;
		SPClaim sPClaim = null;
		SPUser result = null;
		if (null != local)
		{
			sPClaim = local.ConvertIdentifierToClaim(userName, SPIdentifierTypes.WindowsSamAccountName);
		}
		else
		{
			ULS.SendTraceTag(2160413u, ULSCat.msoulscat_WSS_Files, ULSTraceLevel.High, "Failed to get the claim manager");
		}
		if (sPClaim != null)
		{
			text = sPClaim.ToEncodedString();
		}
		else
		{
			ULS.SendTraceTag(2160414u, ULSCat.msoulscat_WSS_Files, ULSTraceLevel.High, "Failed to convert identifier {0} to claims.", userName);
		}
		if (text != null)
		{
			ULS.SendTraceTag(2160415u, ULSCat.msoulscat_WSS_Files, ULSTraceLevel.High, "Looking up the claims user: {0}", text);
			result = Web.SiteUsers[text];
		}
		else
		{
			ULS.SendTraceTag(2160416u, ULSCat.msoulscat_WSS_Files, ULSTraceLevel.High, "Failed to get the encoded string from the claims object.");
		}
		return result;
	}

	private string GetLinkingUrlInternal(bool encode)
	{
		string text = (encode ? SPUtility.GetServerFileRedirectForLinking2(Web, Web.GetServerRelativeUrlFromUrl(Path, includeQueryString: true, canonicalizeUrl: false), ProgID, ProgID, UniqueId, bForHtmlRender: false) : SPUtility.GetServerFileRedirectForLinking2(Web, Web.GetServerRelativeUrlFromUrl(Url), ProgID, ProgID, UniqueId, bForHtmlRender: false));
		if (SPRequestModule.IsCsomRestRequest(HttpContext.Current))
		{
			string text2 = System.IO.Path.GetExtension(Name);
			if (text2 == null)
			{
				text2 = string.Empty;
			}
			if (text == null)
			{
				ULS.SendTraceTag(5834566u, ULSCat.msoulscat_WSS_Files, ULSTraceLevel.Medium, "LinkingUrl CSOM request for non-redirecting file type: {0}", text2);
			}
			else
			{
				ULS.SendTraceTag(5834567u, ULSCat.msoulscat_WSS_Files, ULSTraceLevel.Medium, "LinkingUrl CSOM request for redirecting file type: {0} Redirect: {1}", text2, text);
			}
		}
		if (text == null)
		{
			return string.Empty;
		}
		return text;
	}

	internal string GetBSNTagForPartition(byte partition)
	{
		if (PartitionDefinition.Get(partition) == null)
		{
			throw SPUtility.GetStandardArgumentException("partition");
		}
		return GenerateBSNTag(nextBSN: (partition == PartitionDefinition.Content.SqlId) ? NextBSN : ((partition == PartitionDefinition.ContentAlloc.SqlId) ? NextBSNAllocated : ((partition == PartitionDefinition.Preview.SqlId && Web.Site.ContentDatabase.SupportsBSNAllocatorsTable) ? PreviewNextBSN : ((partition == PartitionDefinition.DocVizPreview.SqlId && Web.Site.ContentDatabase.SupportsBSNAllocatorsTable) ? DocVizNextBSN : ((partition == PartitionDefinition.DurableStreamMetadata.SqlId && Web.Site.ContentDatabase.SupportsCoauthPartition) ? DurableStreamMetadataNextBSN : ((partition != PartitionDefinition.CoauthSignallingData.SqlId || !Web.Site.ContentDatabase.SupportsCoauthPartition) ? MetadataNextBSN : CoauthMetadataNextBSN))))), docId: UniqueId, timeLastWrittenTicks: TimeLastWritten.Ticks, isDirty: ContentTagIsDirty);
	}

	internal SPFileVersionCollection GetVersionsForLevel(SPFileLevel lvl)
	{
		return new SPFileVersionCollection(Web, this, lvl);
	}

	internal void InitializeItem(SPListItem item)
	{
		if (m_Item == null && item != null)
		{
			m_Item = item;
		}
	}

	public SPListItem GetListItem(params string[] fields)
	{
		if (fields == null)
		{
			throw SPUtility.GetStandardArgumentNullException("fields");
		}
		if (m_Item == null)
		{
			if (m_Files == null)
			{
				m_Item = Web.GetItem(ServerRelativePath, bFile: true, cacheRowsetAndId: false, bDatesInUtc: false, fields);
			}
			else
			{
				m_Item = m_Files.Folder.GetItem(ServerRelativePath, fields);
			}
		}
		return m_Item;
	}

	internal SPList GetContainingList()
	{
		//IL_001e: Unknown result type (might be due to invalid IL or missing references)
		SPList result = null;
		string containingList = Web.Request.GetContainingList(Web.Url, SPResourcePath.ToStorePath(Path), bFile: true, InDocumentLibrary);
		if (!string.IsNullOrEmpty(containingList))
		{
			result = Web.Lists[new Guid(containingList)];
		}
		return result;
	}

	[ClientCallableMethod(OperationType = OperationType.Read)]
	[SubsetCallableExcludeMember(SubsetCallableExcludeMemberType.UnsupportedSPType)]
	public string GetWOPIFrameUrl(SPWOPIFrameAction action)
	{
		if (!InDocumentLibrary)
		{
			return string.Empty;
		}
		return action switch
		{
			SPWOPIFrameAction.View => SPWOPIHost.GetFrameUrl(this, SPWOPIAction.View), 
			SPWOPIFrameAction.Edit => SPWOPIHost.GetFrameUrl(this, SPWOPIAction.Edit), 
			SPWOPIFrameAction.MobileView => SPWOPIHost.GetFrameUrl(this, SPWOPIAction.MobileView), 
			SPWOPIFrameAction.InteractivePreview => SPWOPIHost.GetFrameUrl(this, SPWOPIAction.InteractivePreview), 
			_ => string.Empty, 
		};
	}

	internal static byte[] GetHashFromStreamHash(string hexStr)
	{
		if (string.IsNullOrWhiteSpace(hexStr))
		{
			return null;
		}
		return GetHashFromStreamHash(SPUtility.HexStringToByteArray(hexStr));
	}

	internal static byte[] GetHashFromStreamHash(byte[] bytes)
	{
		if (bytes == null)
		{
			ULS.SendTraceTag(9240971u, ULSCat.msoulscat_WSS_Files, ULSTraceLevel.Monitorable, "SPFile.GetHashFromStreamHash: bytes is null.");
			return null;
		}
		int num = 0;
		while (num < bytes.Length)
		{
			switch (bytes[num])
			{
			case 0:
				num += 21;
				break;
			case 1:
				num += 21;
				break;
			case 2:
			{
				if (num + 20 + 1 > bytes.Length)
				{
					throw new InvalidOperationException();
				}
				byte[] array = new byte[20];
				Array.ConstrainedCopy(bytes, num + 1, array, 0, 20);
				return array;
			}
			default:
				return null;
			}
		}
		ULS.SendTraceTag(6410509u, ULSCat.msoulscat_WSS_Files, ULSTraceLevel.Monitorable, "SPFile.GetHashFromStreamHash failed to get hash.");
		return null;
	}

	[ClientCallableMethod(ClientLibraryTargets = ClientLibraryTargets.RESTful)]
	internal void UpdateVirusInfo(SPVirusCheckStatus virusStatus, string virusMessage, string etagToCheck)
	{
		ValidateCaller(out var virusVendorId);
		UpdateVirusInfoInternal(virusStatus, virusVendorId, virusMessage, etagToCheck);
	}

	internal void UpdateVirusInfoInternal(SPVirusCheckStatus virusStatus, int virusVendorId, string virusMessage, string etagToCheck)
	{
		if (string.IsNullOrEmpty(etagToCheck))
		{
			throw SPUtility.GetStandardArgumentNullException("etagToCheck");
		}
		if (virusStatus != SPVirusCheckStatus.Clean && virusStatus != SPVirusCheckStatus.Infected)
		{
			throw SPUtility.GetStandardArgumentException("virusStatus");
		}
		if (!string.IsNullOrEmpty(virusMessage) && virusMessage.Length > 255)
		{
			throw new ArgumentOutOfRangeException("virusMessage");
		}
		Guid pgDocid = Guid.NewGuid();
		Web.Request.ParseETag(etagToCheck, out var plVersion, out pgDocid, out var _);
		if (!Web.DoesUserHavePermissions(SPBasePermissions.ManageWeb))
		{
			ULS.SendTraceTag(22824010u, ULSCat.msoulscat_WSS_Files, ULSTraceLevel.Medium, "UpdateVirusInfo: Current user does not have ManageWeb permissions.");
			throw new UnauthorizedAccessException("Current user does not have ManageWeb permissions.");
		}
		UpdateVirusInfoCore(virusStatus, virusMessage, -1, plVersion, null);
	}

	private static void ValidateCaller(out int virusVendorId)
	{
		virusVendorId = -1;
		if (SPAppRequestContext.Current == null && !SPApplicationRequestHelper.IsOAuthRequest(HttpContext.Current))
		{
			ULS.SendTraceTag(22824011u, ULSCat.msoulscat_WSS_Files, ULSTraceLevel.Medium, "UpdateVirusInfo: SPAppRequestContext.Current is null");
			throw new UnauthorizedAccessException("SPAppRequestContext.Current is null.");
		}
		if (!SPUtility.IsAppWithFullControl())
		{
			ULS.SendTraceTag(22824012u, ULSCat.msoulscat_WSS_Files, ULSTraceLevel.Medium, "UpdateVirusInfo: Current AppContext does not have FullControl privileges");
			throw new UnauthorizedAccessException("Current AppContext does not have FullControl privileges.");
		}
		if (!string.Equals(SPAppRequestContext.Current.ClientId, "00000007-0000-0ff1-ce00-000000000000", StringComparison.OrdinalIgnoreCase))
		{
			ULS.SendTraceTag(22824013u, ULSCat.msoulscat_WSS_Files, ULSTraceLevel.Medium, "UpdateVirusInfo: Current AppContext is not part of allowed callers.");
			throw new UnauthorizedAccessException("Current AppContext is not part of allowed callers.");
		}
	}

	[SuppressPoundPercentUnsafeRef(new string[] { "4bfb69d4-33a9-4a8d-881d-2fdbffbb0634" })]
	internal void UpdateVirusInfoCore(SPVirusCheckStatus status, string message, int vendorId, int etagToCheck, byte[] virusInfoEx)
	{
		//IL_002c: Unknown result type (might be due to invalid IL or missing references)
		//IL_005a: Unknown result type (might be due to invalid IL or missing references)
		try
		{
			if (!SPKillSwitch.IsActivated(UpdateVirusInfoUseNativeCodeKillSwitch, "7/20/2017", "SNAP_UpdateVirusInfoUseNativeCode"))
			{
				Web.Request.UpdateVirusInfo(SPResourcePath.ToStorePath(Web.Path), UniqueId, (byte)Level, (uint)etagToCheck, NextBSN, (byte)status, message, (uint)vendorId, (uint)UIVersion, DocumentLibraryId, SPResourcePath.ToStorePath(ServerRelativePath), ref virusInfoEx);
				return;
			}
			long nextBSN = NextBSN;
			ULS.SendTraceTag(2428935u, ULSCat.msoulscat_WSS_Files, (SPAntivirusSettings.HResultFromStatus(status) != 0) ? ULSTraceLevel.Medium : ULSTraceLevel.Verbose, "Virus status for UpdateVirusInfo({0}): {1}", Url, status);
			using SPSqlCommand sPSqlCommand = SPStoredProceduresContent.proc_UpdateVirusInfo(Web.Site.ID, UniqueId, (byte)Level, etagToCheck, nextBSN, 1L, (byte)StreamSchema, vendorId, (byte)status, message, virusInfoEx, false, (int)Length);
			Web.Site.SqlSession.ExecuteNonQuery(sPSqlCommand);
			if (sPSqlCommand.ReturnValue != 0)
			{
				throw SPException.FromWin32(sPSqlCommand.ReturnValue);
			}
		}
		catch (Exception ex)
		{
			throw MakeException(ex);
		}
		finally
		{
			DirtyThisFileObject();
		}
	}

	[SubsetCallableExcludeMember(SubsetCallableExcludeMemberType.InternalInterface)]
	void ISPFileSyncObject.Update(string matchingETag, Guid originatorId, bool updateNoVersion, bool useIncomingCreatedTime, out string newETag)
	{
		bool updateNoVersion2 = updateNoVersion;
		UpdateInternalCore(migrationSemantics: false, systemUpdate: false, useIncomingLastModifiedTime: true, useIncomingCreatedTime, matchingETag, null, out newETag, originatorId, incrementItemVersion: true, updateNoVersion2);
	}

	[ClientCallable]
	public void Update()
	{
		UpdateInternal(migrationSemantics: false);
	}

	internal void Update(SPFileUpdateInformation parameters)
	{
		string newETag = null;
		UpdateInternalCore(parameters.MigrationSemantics, parameters.SystemUpdate, parameters.UseIncomingLastModifiedTime, parameters.UseIncomingCreatedTime, parameters.MatchingETag, parameters.CheckLockId, out newETag, parameters.OriginatorId, parameters.IncrementItemVersion, parameters.UpdateNoVersion);
	}

	internal void UpdateInternal(bool migrationSemantics, bool reGhost = false, string checkLockId = null)
	{
		string newETag = null;
		UpdateInternalCore(migrationSemantics, reGhost, useIncomingLastModifiedTime: false, useIncomingCreatedTime: false, null, checkLockId, out newETag);
	}

	[SubsetCallableExcludeMember(SubsetCallableExcludeMemberType.DebugOnly)]
	internal void SystemUpdate(string eTag, bool incrementItemVersion)
	{
		UpdateInternalCore(migrationSemantics: true, systemUpdate: true, useIncomingLastModifiedTime: false, useIncomingCreatedTime: false, eTag, null, out var _, default(Guid), incrementItemVersion);
	}

	[SubsetCallableExcludeMember(SubsetCallableExcludeMemberType.DebugOnly)]
	internal void UpdateInternalCore(bool migrationSemantics, bool systemUpdate, bool useIncomingLastModifiedTime, bool useIncomingCreatedTime, string matchingETag, string checkLockId, out string newETag, Guid originatorId = default(Guid), bool incrementItemVersion = true, bool updateNoVersion = false)
	{
		newETag = null;
		if (m_htProperties != null)
		{
			try
			{
				SPUtility.UpdateArrayFromHashtable(ref m_PropertyArray, m_htProperties);
			}
			catch (Exception ex)
			{
				DirtyThisFileObject();
				throw MakeException(ex);
			}
			UpdateSpecificProperties(m_PropertyArray, migrationSemantics, systemUpdate, useIncomingLastModifiedTime, useIncomingCreatedTime, matchingETag, checkLockId, out newETag, originatorId, incrementItemVersion, updateNoVersion);
		}
	}

	[SubsetCallableExcludeMember(SubsetCallableExcludeMemberType.DebugOnly)]
	internal void UpdateSpecificProperties(object propertyArray, bool migrationSemantics, bool systemUpdate, bool useIncomingLastModifiedTime, bool useIncomingCreatedTime, string matchingETag, string checkLockId, out string newETag, Guid originatorId, bool incrementItemVersion, bool updateNoVersion)
	{
		//IL_0018: Unknown result type (might be due to invalid IL or missing references)
		//IL_0023: Unknown result type (might be due to invalid IL or missing references)
		byte piLevel = 0;
		try
		{
			Web.Request.UpdateFileOrFolderProperties(SPResourcePath.ToStorePath(Web.Path), SPResourcePath.ToStorePath(Path), checkLockId, propertyArray, migrationSemantics, systemUpdate, useIncomingLastModifiedTime, useIncomingCreatedTime, incrementItemVersion, matchingETag, ref originatorId, updateNoVersion, out newETag, out piLevel);
		}
		catch (Exception ex)
		{
			newETag = null;
			throw MakeException(ex);
		}
		finally
		{
			if (piLevel == 0)
			{
				m_iLevel = null;
			}
			else
			{
				m_iLevel = (SPFileLevel)piLevel;
			}
			DirtyThisFileObject();
		}
	}

	[SuppressPoundPercentUnsafeRef(new string[] { "4bfb69d4-33a9-4a8d-881d-2fdbffbb0634" })]
	private void EnsureParentFileCollection()
	{
		if (m_Files == null)
		{
			m_Files = ParentFolder.Files;
			m_Index = m_Files[Url].m_Index;
		}
	}

	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	[SuppressPoundPercentUnsafeRef(new string[] { "4bfb69d4-33a9-4a8d-881d-2fdbffbb0634" })]
	public override string ToString()
	{
		return Url;
	}

	public void MoveTo(string newUrl)
	{
		string path = Microsoft.SharePoint.WebPartPages.Utility.CanonicalizeFullOrRelativeUrl(newUrl, includeQueryString: true);
		SPResourcePath newUrl2 = SPResourcePath.FromDecodedUrlUnsafe(path);
		MoveCopyInternal(newUrl2, (MoveUrlFlags)0, requireWebFilePermission: true, null, Guid.Empty, out var _, allowNoExecuteWebFileUpdate: false);
	}

	public void MoveTo(string newUrl, bool bOverWrite)
	{
		string path = Microsoft.SharePoint.WebPartPages.Utility.CanonicalizeFullOrRelativeUrl(newUrl, includeQueryString: true);
		SPResourcePath newUrl2 = SPResourcePath.FromDecodedUrl(path);
		MoveCopyInternal(newUrl2, (MoveUrlFlags)(bOverWrite ? 1 : 0), requireWebFilePermission: true, null, Guid.Empty, out var _, allowNoExecuteWebFileUpdate: false);
	}

	[ClientCallableExceptionConstraint(FixedId = "4", ErrorType = typeof(SPFileLockException), ErrorCode = -2147018887, Condition = "There is an exclusive lock on the file")]
	[ClientCallableExceptionConstraint(FixedId = "5", ErrorType = typeof(SPFileLockException), ErrorCode = -2147018894, Condition = "There is a shared lock on the file")]
	[ClientCallableExceptionConstraint(FixedId = "7", ErrorType = typeof(SPFileLockException), ErrorCode = -2147024729, Condition = "The file is not locked")]
	[ClientCallable]
	[PoundPercentUnsafe(Message = "Use MoveTo(SPResourcePath newPath, SPMoveOperations moveOperations) instead", ID = "d54bd1b4-b68e-47b9-a9ff-970e1b1ef70b")]
	public void MoveTo([ClientCallableConstraint(FixedId = "10", Type = ClientCallableConstraintType.NotNull)][ClientCallableConstraint(FixedId = "11", Type = ClientCallableConstraintType.RelativeOrAbsoluteUrl)] string newUrl, [ClientCallableConstraint(FixedId = "12", Type = ClientCallableConstraintType.Custom, Value = "MUST be MoveOperations.Overwrite OR MoveOperations.AllowBrokenThickets")] SPMoveOperations flags)
	{
		ValidateMoveOperationFlags(flags, SPMoveOperations.Overwrite | SPMoveOperations.AllowBrokenThickets);
		string path = Microsoft.SharePoint.WebPartPages.Utility.CanonicalizeFullOrRelativeUrl(newUrl, includeQueryString: true);
		SPResourcePath newPath = SPResourcePath.FromDecodedUrl(path);
		MoveTo(newPath, flags);
	}

	[ClientCallable(Name = "MoveToUsingPath", IsBeta = true)]
	[ClientCallableExceptionConstraint(FixedId = "4", ErrorType = typeof(SPFileLockException), ErrorCode = -2147018887, Condition = "There is an exclusive lock on the file")]
	[ClientCallableExceptionConstraint(FixedId = "5", ErrorType = typeof(SPFileLockException), ErrorCode = -2147018894, Condition = "There is a shared lock on the file")]
	[ClientCallableExceptionConstraint(FixedId = "7", ErrorType = typeof(SPFileLockException), ErrorCode = -2147024729, Condition = "The file is not locked")]
	public void MoveTo([ClientCallableConstraint(FixedId = "10", Type = ClientCallableConstraintType.NotNull)][ClientCallableParameter(RESTfulParameterSource = RESTfulParameterSource.Path)] SPResourcePath newPath, [ClientCallableConstraint(FixedId = "12", Type = ClientCallableConstraintType.Custom, Value = "MUST be MoveOperations.Overwrite OR MoveOperations.AllowBrokenThickets")] SPMoveOperations moveOperations)
	{
		ValidateMoveOperationFlags(moveOperations, SPMoveOperations.Overwrite | SPMoveOperations.AllowBrokenThickets);
		MoveCopyInternal(newPath, (MoveUrlFlags)moveOperations, requireWebFilePermission: true, null, Guid.Empty, out var _, allowNoExecuteWebFileUpdate: false);
	}

	[PoundPercentUnsafe(Message = "Use MoveTo(SPResourcePath newPath, SPMoveOperations moveOperations, bool requireWebFilePermission) instead", ID = "4c3648da-4319-42cb-86d4-113f1b75977a")]
	[SubsetCallableExcludeMember(SubsetCallableExcludeMemberType.PerSpec)]
	public void MoveTo(string newUrl, SPMoveOperations flags, bool requireWebFilePermission)
	{
		ValidateMoveOperationFlags(flags, SPMoveOperations.Overwrite | SPMoveOperations.AllowBrokenThickets | SPMoveOperations.BypassApprovePermission);
		string path = Microsoft.SharePoint.WebPartPages.Utility.CanonicalizeFullOrRelativeUrl(newUrl, includeQueryString: true);
		SPResourcePath newPath = SPResourcePath.FromDecodedUrl(path);
		MoveTo(newPath, flags, requireWebFilePermission);
	}

	[SubsetCallableExcludeMember(SubsetCallableExcludeMemberType.PerSpec)]
	public void MoveTo(SPResourcePath newPath, SPMoveOperations moveOperations, bool requireWebFilePermission)
	{
		ValidateMoveOperationFlags(moveOperations, SPMoveOperations.Overwrite | SPMoveOperations.AllowBrokenThickets | SPMoveOperations.BypassApprovePermission);
		MoveCopyInternal(newPath, (MoveUrlFlags)moveOperations, requireWebFilePermission, null, Guid.Empty, out var _, allowNoExecuteWebFileUpdate: false);
	}

	[SubsetCallableExcludeMember(SubsetCallableExcludeMemberType.InternalInterface)]
	void ISPFileSyncObject.MoveTo(SPResourcePath newUrl, string etagMatch, Guid originatorId, out string newETag, SPList list)
	{
		MoveCopyInternal(newUrl, (MoveUrlFlags)0, requireWebFilePermission: true, etagMatch, originatorId, out newETag, SyncPolicySettings.CanUploadFilesWithNoExecuteFlag(list));
	}

	public void CopyTo(string strNewUrl)
	{
		string path = Microsoft.SharePoint.WebPartPages.Utility.CanonicalizeFullOrRelativeUrl(strNewUrl, includeQueryString: true);
		SPResourcePath newUrl = SPResourcePath.FromDecodedUrl(path);
		MoveCopyInternal(newUrl, (MoveUrlFlags)2, requireWebFilePermission: true, null, Guid.Empty, out var _, allowNoExecuteWebFileUpdate: false);
	}

	[ClientCallableExceptionConstraint(FixedId = "4", ErrorType = typeof(SPFileLockException), ErrorCode = -2147018887, Condition = "There is an exclusive lock on the file")]
	[ClientCallableExceptionConstraint(FixedId = "5", ErrorType = typeof(SPFileLockException), ErrorCode = -2147018894, Condition = "There is a shared lock on the file")]
	[ClientCallableExceptionConstraint(FixedId = "7", ErrorType = typeof(SPFileLockException), ErrorCode = -2147024729, Condition = "The file is not locked")]
	[ClientCallable]
	[PoundPercentUnsafe(Message = "Use CopyTo(SPResourcePath newPath, bool overwrite) instead", ID = "ac949bbf-52e2-429f-94eb-7994b9e99789")]
	public void CopyTo([ClientCallableConstraint(Type = ClientCallableConstraintType.NotNull)][ClientCallableConstraint(Type = ClientCallableConstraintType.RelativeOrAbsoluteUrl)] string strNewUrl, bool bOverWrite)
	{
		string path = Microsoft.SharePoint.WebPartPages.Utility.CanonicalizeFullOrRelativeUrl(strNewUrl, includeQueryString: true);
		SPResourcePath newPath = SPResourcePath.FromDecodedUrl(path);
		CopyTo(newPath, bOverWrite);
	}

	[ClientCallable(Name = "CopyToUsingPath", IsBeta = true)]
	[ClientCallableExceptionConstraint(FixedId = "4", ErrorType = typeof(SPFileLockException), ErrorCode = -2147018887, Condition = "There is an exclusive lock on the file")]
	[ClientCallableExceptionConstraint(FixedId = "5", ErrorType = typeof(SPFileLockException), ErrorCode = -2147018894, Condition = "There is a shared lock on the file")]
	[ClientCallableExceptionConstraint(FixedId = "7", ErrorType = typeof(SPFileLockException), ErrorCode = -2147024729, Condition = "The file is not locked")]
	public void CopyTo([ClientCallableConstraint(Type = ClientCallableConstraintType.NotNull)][ClientCallableParameter(RESTfulParameterSource = RESTfulParameterSource.Path)] SPResourcePath newPath, bool bOverWrite)
	{
		MoveCopyInternal(newPath, (MoveUrlFlags)(2 | (bOverWrite ? 1 : 0)), requireWebFilePermission: true, null, Guid.Empty, out var _, allowNoExecuteWebFileUpdate: false);
	}

	public void CopyTo(SPResourcePath newPath, SPCopyOperations copyOperations)
	{
		SPCopyOperations sPCopyOperations = SPCopyOperations.Overwrite | SPCopyOperations.IncludeVersions;
		MoveCopyInternal(newPath, (MoveUrlFlags)((SPCopyOperations)2 | (copyOperations & sPCopyOperations)), requireWebFilePermission: true, null, Guid.Empty, out var _, allowNoExecuteWebFileUpdate: false);
	}

	internal void CopyToFormsDir(string strNewUrl, bool keepNewerDestination)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		//IL_0009: Unknown result type (might be due to invalid IL or missing references)
		//IL_004f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0036: Unknown result type (might be due to invalid IL or missing references)
		//IL_003c: Unknown result type (might be due to invalid IL or missing references)
		//IL_003d: Unknown result type (might be due to invalid IL or missing references)
		MoveUrlFlags val = (MoveUrlFlags)7;
		if (keepNewerDestination)
		{
			val = (MoveUrlFlags)(val | 0x20);
		}
		if (Web != null && Web.CurrentUser != null && Web.CurrentUser.ID == 1073741823)
		{
			val = (MoveUrlFlags)(val | 0x200);
		}
		string path = Microsoft.SharePoint.WebPartPages.Utility.CanonicalizeFullOrRelativeUrl(strNewUrl, includeQueryString: true);
		SPResourcePath newUrl = SPResourcePath.FromDecodedUrl(path);
		MoveCopyInternal(newUrl, val, requireWebFilePermission: true, null, Guid.Empty, out var _, allowNoExecuteWebFileUpdate: false);
	}

	internal void CopyTo(SPResourcePath newUrl, string etagMatch, Guid originatorId, out string newETag, SPList list)
	{
		MoveCopyInternal(newUrl, (MoveUrlFlags)2, requireWebFilePermission: true, etagMatch, originatorId, out newETag, SyncPolicySettings.CanUploadFilesWithNoExecuteFlag(list));
	}

	[SuppressPoundPercentUnsafeRef(new string[] { "4bfb69d4-33a9-4a8d-881d-2fdbffbb0634", "84b03d49-433e-4675-8c81-45bd5395adc9" })]
	internal void MoveCopyInternal(SPResourcePath newUrl, MoveUrlFlags grf, bool requireWebFilePermission, string etagMatch, Guid originatorId, out string newETag, bool allowNoExecuteWebFileUpdate)
	{
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0011: Unknown result type (might be due to invalid IL or missing references)
		//IL_0013: Invalid comparison between Unknown and I4
		//IL_0019: Unknown result type (might be due to invalid IL or missing references)
		//IL_001c: Unknown result type (might be due to invalid IL or missing references)
		//IL_001e: Invalid comparison between Unknown and I4
		//IL_0028: Unknown result type (might be due to invalid IL or missing references)
		//IL_002b: Unknown result type (might be due to invalid IL or missing references)
		//IL_002c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		//IL_0034: Unknown result type (might be due to invalid IL or missing references)
		//IL_0035: Unknown result type (might be due to invalid IL or missing references)
		//IL_01b5: Unknown result type (might be due to invalid IL or missing references)
		//IL_01b8: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b1: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b7: Unknown result type (might be due to invalid IL or missing references)
		//IL_00bc: Unknown result type (might be due to invalid IL or missing references)
		//IL_0082: Unknown result type (might be due to invalid IL or missing references)
		//IL_0085: Unknown result type (might be due to invalid IL or missing references)
		//IL_0086: Unknown result type (might be due to invalid IL or missing references)
		SPResourcePath webRelativeUrlFromUrl = Web.GetWebRelativeUrlFromUrl(newUrl, includeQueryString: true, canonicalizeUrl: false);
		bool flag = (grf & 2) != 0;
		bool flag2 = (grf & 0x40) != 0;
		newETag = null;
		grf = (MoveUrlFlags)(grf & -65);
		if (requireWebFilePermission)
		{
			grf = (MoveUrlFlags)(grf | 0x10);
		}
		if (!flag && flag2)
		{
			SPListItem sPListItem = null;
			sPListItem = ((m_Item == null) ? Web.GetItem(Path, true, false, false, "_Level") : Item);
			if (sPListItem != null && !sPListItem.HasPublishedVersion)
			{
				grf = (MoveUrlFlags)(grf | 0x40);
			}
		}
		try
		{
			using (SPAuditLog.SuppressActivityLoggingScope.CreateTargetedSuppression(FullUrl))
			{
				Web.Request.MoveUrl(Web.Url, SPResourcePath.ToStorePath(Path), SPResourcePath.ToStorePath(webRelativeUrlFromUrl), grf, etagMatch, ref originatorId, out newETag, allowNoExecuteWebFileUpdate);
			}
			if (flag)
			{
				WriteFileActivityLog(this, SharePointAuditOperation.FileCopied, SPResourcePath.GetDecodedUrlOrDefault(webRelativeUrlFromUrl), null, null, default(Guid), default(Guid), includeVirusDetails: false, null, null, 0L);
				return;
			}
			CompareUrlPath(SPResourcePath.GetDecodedUrlOrDefault(m_strWebRelativeUrl), SPResourcePath.GetDecodedUrlOrDefault(webRelativeUrlFromUrl), out var sameFolder, out var sameFileName);
			if (!sameFolder)
			{
				WriteFileActivityLog(this, SharePointAuditOperation.FileMoved, SPResourcePath.GetDecodedUrlOrDefault(webRelativeUrlFromUrl), null, null, default(Guid), default(Guid), includeVirusDetails: false, null, null, 0L);
			}
			if (!sameFileName)
			{
				WriteFileActivityLog(this, SharePointAuditOperation.FileRenamed, SPResourcePath.GetDecodedUrlOrDefault(webRelativeUrlFromUrl), null, null, default(Guid), default(Guid), includeVirusDetails: false, null, null, 0L);
			}
			m_strWebRelativeUrl = webRelativeUrlFromUrl;
			m_strUncanoicalWebRelativeUrl = null;
			m_uniqueId = Guid.Empty;
		}
		catch (Exception ex)
		{
			if (!(ex is SPException { ErrorCode: -2130575257 }) || (grf & 0x20) == 0)
			{
				throw MakeException(ex);
			}
		}
		finally
		{
			m_iLevel = null;
			if (!flag)
			{
				DirtyFileCollection();
			}
			else
			{
				DirtyThisFileObject();
			}
		}
	}

	private void ValidateMoveOperationFlags(SPMoveOperations flags, SPMoveOperations allowedFlags)
	{
		if (flags != (flags & allowedFlags))
		{
			ULS.SendTraceTag(943221626u, ULSCat.msoulscat_WSS_Files, ULSTraceLevel.Verbose, "Unknown flag passed to SPFile.MoveTo. {0}", SPUtility.StackTraceString(1));
			throw SPUtility.GetStandardArgumentException("flags");
		}
	}

	public OfficialFileResult SendToOfficialFile(out string additionalInformation)
	{
		additionalInformation = null;
		return SendToOfficialFile((string)Item[SPBuiltInFieldId.ContentType], out additionalInformation);
	}

	public OfficialFileResult SendToOfficialFile(string recordSeries, out string additionalInformation)
	{
		return SendToOfficialFile(recordSeries, null, null, string.Empty, SPOfficialFileSubmissionMode.Manual, out additionalInformation);
	}

	[SubsetCallableExcludeMember(SubsetCallableExcludeMemberType.UnsupportedSPType)]
	public OfficialFileResult SendToOfficialFile(string recordSeries, SPOfficialFileHost targetHost, string submitterEmail, SPOfficialFileSubmissionMode submissionMode, out string additionalInformation)
	{
		using (new SPMonitoredScope("Official File Sender", uint.MaxValue, new SPSqlQueryCounter(100)))
		{
			return SendToOfficialFile(recordSeries, targetHost, null, submitterEmail, submissionMode, out additionalInformation);
		}
	}

	[SubsetCallableExcludeMember(SubsetCallableExcludeMemberType.UnsupportedSPType)]
	public OfficialFileResult SendToOfficialFile(string recordSeries, SPOfficialFileHost targetHost, RecordsRepositoryProperty[] rgofp, string submitterEmail, SPOfficialFileSubmissionMode submissionMode, out string additionalInformation)
	{
		string strRecordSeries = (string.IsNullOrEmpty(recordSeries) ? ((string)Item[SPBuiltInFieldId.ContentType]) : recordSeries);
		return OfficialFile.SubmitFile(this, strRecordSeries, rgofp, out additionalInformation, targetHost, submitterEmail, submissionMode);
	}

	[SubsetCallableExcludeMember(SubsetCallableExcludeMemberType.UnsupportedSPType)]
	public static OfficialFileResult SendToOfficialFile(SPWeb web, Uri objectUrl, byte[] rgbFile, RecordsRepositoryProperty[] rgofp, string recordSeries, Uri destinationUrl, string submitterEmail, SPOfficialFileSubmissionMode submissionMode, CustomFileSubmissionPostProcessing customProcessor, out string additionalInformation)
	{
		if (destinationUrl == null)
		{
			throw SPUtility.GetStandardArgumentNullException("destinationUrl");
		}
		SPOfficialFileHost sPOfficialFileHost = new SPOfficialFileHost(bCreateUniqueId: false);
		sPOfficialFileHost.OfficialFileUrl = destinationUrl;
		sPOfficialFileHost.Action = SPOfficialFileAction.Copy;
		return OfficialFile.SubmitFile(web, objectUrl, rgbFile, rgofp, recordSeries, out additionalInformation, sPOfficialFileHost, submitterEmail, customProcessor);
	}

	[SuppressPoundPercentUnsafeRef(new string[] { "4bfb69d4-33a9-4a8d-881d-2fdbffbb0634" })]
	public void ReplaceLink(string oldUrl, string newUrl)
	{
		try
		{
			Web.Request.PatchUrl(Web.Url, Url, oldUrl, newUrl, 0);
		}
		catch (Exception ex)
		{
			throw MakeException(ex);
		}
		finally
		{
			DirtyThisFileObject();
		}
	}

	public byte[] OpenBinary()
	{
		return OpenBinary(SPOpenBinaryOptions.None);
	}

	[SubsetCallableExcludeMember(SubsetCallableExcludeMemberType.UnsupportedSPType)]
	public byte[] OpenBinary(SPOpenBinaryOptions openOptions)
	{
		if (m_FileBuffer == null)
		{
			string etagNew;
			string contentTagNew;
			using Stream stream = GetFileStream((OpenBinaryFlags)openOptions, null, out etagNew, out contentTagNew);
			m_FileBuffer = new byte[stream.Length];
			int val = m_FileBuffer.Length;
			int num = 0;
			int num2;
			do
			{
				num2 = stream.Read(m_FileBuffer, num, Math.Min(val, m_FileBuffer.Length - num));
				num += num2;
			}
			while (num2 > 0 && num < m_FileBuffer.Length);
		}
		return m_FileBuffer;
	}

	public bool CanOpenFile(bool checkCanGetFileSource)
	{
		string eTag;
		return CanOpenFile(checkCanGetFileSource, out eTag);
	}

	public bool CanOpenFile(bool checkCanGetFileSource, out string eTag)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		//IL_000a: Unknown result type (might be due to invalid IL or missing references)
		//IL_000d: Unknown result type (might be due to invalid IL or missing references)
		//IL_000e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		eTag = null;
		bool result = false;
		OpenBinaryFlags val = (OpenBinaryFlags)8;
		if (!checkCanGetFileSource)
		{
			val = (OpenBinaryFlags)(val | 0x10);
		}
		using (new SPSecurity.SuppressAccessDeniedRedirectInScope())
		{
			try
			{
				string etagNew;
				string contentTagNew;
				using (GetFileStream(val, null, out etagNew, out contentTagNew))
				{
					result = true;
				}
				eTag = etagNew;
			}
			catch (UnauthorizedAccessException)
			{
				result = false;
			}
		}
		return result;
	}

	[ClientCallableMethod(OperationType = OperationType.Read, ClientLibraryTargets = (ClientLibraryTargets.DotNetFramework | ClientLibraryTargets.Silverlight | ClientLibraryTargets.RESTful))]
	[SubsetCallableExcludeMember(SubsetCallableExcludeMemberType.MarshalByRefObject)]
	public Stream OpenBinaryStream()
	{
		return OpenBinaryStream(SPOpenBinaryOptions.None);
	}

	[SubsetCallableExcludeMember(SubsetCallableExcludeMemberType.UnsupportedSPType)]
	public Stream OpenBinaryStream(SPOpenBinaryOptions openOptions)
	{
		string etagNew;
		return OpenBinaryStream(openOptions, null, out etagNew);
	}

	[ClientCallableMethod(OperationType = OperationType.Read, ClientLibraryTargets = ClientLibraryTargets.RESTful)]
	[SubsetCallableExcludeMember(SubsetCallableExcludeMemberType.UnsupportedSPType)]
	internal Stream OpenBinaryStreamWithOptions(SPOpenBinaryOptions openOptions)
	{
		return OpenBinaryStream(openOptions);
	}

	[SubsetCallableExcludeMember(SubsetCallableExcludeMemberType.UnsupportedSPType)]
	public Stream OpenBinaryStream(SPOpenBinaryOptions openOptions, string etagNotMatch, out string etagNew)
	{
		string contentTagNew;
		return OpenBinaryStream(openOptions, etagNotMatch, out etagNew, out contentTagNew);
	}

	[SubsetCallableExcludeMember(SubsetCallableExcludeMemberType.MarshalByRefObject)]
	[SuppressPoundPercentUnsafeRef(new string[] { "84b03d49-433e-4675-8c81-45bd5395adc9" })]
	public Stream OpenBinaryStream(SPOpenBinaryOptions openOptions, string etagNotMatch, out string etagNew, out string contentTagNew)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_002b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		//IL_0032: Unknown result type (might be due to invalid IL or missing references)
		//IL_0079: Unknown result type (might be due to invalid IL or missing references)
		//IL_005c: Unknown result type (might be due to invalid IL or missing references)
		OpenBinaryFlags val = (OpenBinaryFlags)openOptions;
		bool flag = false;
		HttpRequest httpRequest = ((HttpContext.Current != null) ? HttpContext.Current.Request : null);
		if (httpRequest != null)
		{
			flag = SPUtility.IsScannerRequest(httpRequest);
			if (SPUtility.IsDownloadForAVScan(httpRequest))
			{
				val = (OpenBinaryFlags)(val | 0x4000);
			}
		}
		Stream fileStream;
		using (SPMonitoredScopeFactory.Create(0u, ULSCat.msoulscat_WSS_Files, ULSTraceLevel.Verbose, "SPFile.OpenBinaryStream"))
		{
			using (SPAuditLog.SuppressActivityLoggingScope.CreateTargetedSuppression(FullUrl))
			{
				if (KillDownloadaspxOptimizations)
				{
					fileStream = GetFileStream(val, etagNotMatch, out etagNew, out contentTagNew);
				}
				else
				{
					fileStream = GetFileStream(Web, Path, (SPFileLevel)0, val, etagNotMatch, null, null, throwOnVirusFound: true, out var virusCheckStatus, out var virusVendorId, out var _, out etagNew, out contentTagNew, out var fileprops, out var doclibId, out m_webIdForAuditing);
					m_virusStatus = virusCheckStatus;
					m_virusVendorId = virusVendorId;
					m_length = fileprops.oldStreamLen;
					m_etag = BuildETag(fileprops.docId, fileprops.etagVersion);
					m_contentTag = contentTagNew;
					m_exists = fileprops.fileExists != 0;
					m_uniqueId = fileprops.docId;
					m_docLibGuid = doclibId;
				}
			}
			if (!flag)
			{
				WriteFileActivityLog(this, SharePointAuditOperation.FileAccessed, null, null, null, default(Guid), default(Guid), includeVirusDetails: false, 0L);
			}
		}
		return fileStream;
	}

	[SubsetCallableExcludeMember(SubsetCallableExcludeMemberType.MarshalByRefObject)]
	[SuppressPoundPercentUnsafeRef(new string[] { "84b03d49-433e-4675-8c81-45bd5395adc9" })]
	internal void OpenBinaryStream(SPOpenBinaryOptions openOptions, string etagNotMatch, ISPFileStreamManager spMgr, out string etagNew, out string contentTagNew)
	{
		//IL_000d: Unknown result type (might be due to invalid IL or missing references)
		//IL_000e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0014: Unknown result type (might be due to invalid IL or missing references)
		//IL_0015: Unknown result type (might be due to invalid IL or missing references)
		//IL_0033: Unknown result type (might be due to invalid IL or missing references)
		//IL_001e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0024: Unknown result type (might be due to invalid IL or missing references)
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		using (SPAuditLog.SuppressActivityLoggingScope.CreateTargetedSuppression(FullUrl))
		{
			OpenBinaryFlags val = (OpenBinaryFlags)openOptions;
			val = (OpenBinaryFlags)(val & -8193);
			if (SkipIrmChecks)
			{
				val = (OpenBinaryFlags)(val | 0x2000);
			}
			GetFileStream(Web, Path, (SPFileLevel)0, val, etagNotMatch, spMgr, out etagNew, out contentTagNew, out var _, out m_webIdForAuditing);
		}
		WriteFileActivityLog(this, SharePointAuditOperation.FileAccessed, null, null, null, default(Guid), default(Guid), includeVirusDetails: false, 0L);
	}

	[SubsetCallableExcludeMember(SubsetCallableExcludeMemberType.MarshalByRefObject)]
	[SuppressPoundPercentUnsafeRef(new string[] { "84b03d49-433e-4675-8c81-45bd5395adc9" })]
	public Stream OpenBinaryStream(SPOpenBinaryOptions openOptions, string etagNotMatch, SPFileRightsManagementSettings fileRightsManagementSettings, out string etagNew, out string contentTagNew)
	{
		Stream result = null;
		using (SPAuditLog.SuppressActivityLoggingScope.CreateTargetedSuppression(FullUrl))
		{
			result = GetFileStream(Web, Path, (SPFileLevel)0, (OpenBinaryFlags)openOptions, etagNotMatch, null, fileRightsManagementSettings, out etagNew, out contentTagNew, out var _, out m_webIdForAuditing);
		}
		WriteFileActivityLog(this, SharePointAuditOperation.FileAccessed, null, null, null, default(Guid), default(Guid), includeVirusDetails: false, 0L);
		return result;
	}

	[SuppressPoundPercentUnsafeRef(new string[] { "84b03d49-433e-4675-8c81-45bd5395adc9" })]
	internal Stream OpenBinaryStream(SPFileOpenBinaryParameters param)
	{
		//IL_003d: Unknown result type (might be due to invalid IL or missing references)
		//IL_008d: Unknown result type (might be due to invalid IL or missing references)
		if (param == null)
		{
			throw new ArgumentNullException("param");
		}
		using (SPMonitoredScopeFactory.Create(0u, ULSCat.msoulscat_WSS_Files, ULSTraceLevel.Verbose, "SPFile.OpenBinaryStream"))
		{
			Stream fileStream;
			using (SPAuditLog.SuppressActivityLoggingScope.CreateTargetedSuppression(FullUrl))
			{
				fileStream = GetFileStream(Web, Path, (SPFileLevel)0, param.OpenOptions, param.ETagNotMatch, null, param.RightsManagementSettings, param.ThrowOnVirusFound, out var virusCheckStatus, out var virusVendorId, out var virusCheckMessage, out var etagNew, out var contentTagNew, out var fileprops, out var doclibId, out m_webIdForAuditing);
				param.VirusCheckStatus = virusCheckStatus;
				param.VirusCheckMessage = virusCheckMessage;
				param.ETagNew = etagNew;
				param.ContentTagNew = contentTagNew;
				param.FileInfo = fileprops;
				if (!KillDownloadaspxOptimizations)
				{
					m_virusStatus = virusCheckStatus;
					m_virusVendorId = virusVendorId;
					m_length = fileprops.oldStreamLen;
					m_etag = BuildETag(fileprops.docId, fileprops.etagVersion);
					m_contentTag = contentTagNew;
					m_exists = fileprops.fileExists != 0;
					m_uniqueId = fileprops.docId;
					m_docLibGuid = doclibId;
				}
			}
			WriteFileActivityLog(this, SharePointAuditOperation.FileAccessed, null, null, null, default(Guid), default(Guid), includeVirusDetails: false, 0L);
			return fileStream;
		}
	}

	private string BuildETag(Guid docId, int version)
	{
		Web.Request.BuildETag(version, docId, (ETagFlags)0, out var pbstrEtag);
		return pbstrEtag;
	}

	public void SaveBinary(byte[] file)
	{
		using Stream file2 = new MemoryStream(file);
		SaveBinary(file2, checkRequiredFields: false, createVersion: false, null, null, null, out var _);
	}

	[ClientCallableMethod(Name = "SaveBinaryStream", ClientLibraryTargets = ClientLibraryTargets.RESTful)]
	[SubsetCallableExcludeMember(SubsetCallableExcludeMemberType.MarshalByRefObject)]
	public void SaveBinary(Stream file)
	{
		SaveBinary(file, checkRequiredFields: false, createVersion: false, null, null, null, out var _);
	}

	[SubsetCallableExcludeMember(SubsetCallableExcludeMemberType.PerSpec)]
	public void SaveBinary(Stream file, SPFileSaveBinaryParameters parameters)
	{
		if (parameters == null)
		{
			parameters = new SPFileSaveBinaryParameters();
		}
		if (parameters.CellStoragePartitionsToDelete != null)
		{
			int count = parameters.CellStoragePartitionsToDelete.Count;
			if (count > 0)
			{
				parameters.FragmentPartitionsToDelete = new SPFileFragmentPartition[count];
				SPFileFragmentManager fileFragmentManager = FileFragmentManager;
				for (int i = 0; i < count; i++)
				{
					parameters.FragmentPartitionsToDelete[i] = fileFragmentManager.GetFileFragmentPartition(parameters.CellStoragePartitionsToDelete[i]);
				}
			}
			else
			{
				parameters.FragmentPartitionsToDelete = new SPFileFragmentPartition[1];
				parameters.FragmentPartitionsToDelete[0] = new SPFileFragmentPartition(new byte[1] { 255 });
			}
		}
		string text = null;
		if (parameters.PartitionsToDelete != null)
		{
			text = string.Empty;
			foreach (string item in parameters.PartitionsToDelete)
			{
				if (text.Length != 0)
				{
					text += ",";
				}
				text += PartitionDefinition.Get(item).SqlId.ToString(CultureInfo.InvariantCulture);
			}
		}
		SaveBinaryInternal(file, parameters.FileSizeToSave, parameters.FileStreamManager, parameters.IsBackgroundSave, parameters.CheckInComment, parameters.CheckRequiredFields, parameters.AutoCheckoutOnInvalidData, parameters.IsMigrate, parameters.IsPublish, parameters.CreateVersion, parameters.LockIdMatch, parameters.ModifiedBy, parameters.TimeCreated, parameters.TimeLastModified, parameters.Properties, parameters.FragmentPartitionToCheck, parameters.FragmentIdToCheck, parameters.FragmentPartitionsToDelete, text, parameters.FileFormatMetaInfo, parameters.ETagMatch, parameters.SyncUpdate, parameters.NewLockType, parameters.NewLockId, parameters.NewLockTimeout, parameters.RefreshLock, parameters.RequireWebFilePermissions, parameters.FailIfRequiredCheckout, parameters.ValidateRequiredFields, parameters.NewDocId, parameters.BypassMaximumFileSizeCheck, parameters.BypassSiteQuotaCheck, parameters.BypassVirusScan, parameters.NewVirusStatus, parameters.NewVirusVendorId, parameters.NewVirusInfo, parameters.NewVirusInfoEx, parameters.UseTimeLastModified, parameters.UseTimeCreated, parameters.PersistBITSStreamInfo, parameters.BITSSessionId, parameters.OriginatorId, parameters.MultiAuthEditActivityUserIds, out var virusCheckStatus, out var virusCheckMessage, out var etagReturn, out var ignoredRequiredProps, out var fileProps);
		parameters.OutVirusCheckStatus = virusCheckStatus;
		parameters.OutVirusCheckMessage = virusCheckMessage;
		parameters.OutETagNew = etagReturn;
		parameters.OutIgnoredRequiredProperties = ignoredRequiredProps;
		parameters.OutNextBSN = fileProps.nextBSN;
		parameters.OutBITSStreamInfo = (string.IsNullOrEmpty(fileProps.strBITSInfo) ? null : SPFileBITSStreamInfo.FromString(fileProps.strBITSInfo));
		if (parameters.ThrowOnVirusFound)
		{
			int num = SPAntivirusSettings.HResultFromStatus(virusCheckStatus);
			if (num != 0)
			{
				throw new SPException(SPResource.GetString("FileScanErrorWithInfo", virusCheckMessage), num);
			}
		}
	}

	public void SaveBinary(byte[] file, bool checkRequiredFields)
	{
		using Stream file2 = new MemoryStream(file);
		SaveBinary(file2, checkRequiredFields, createVersion: false, null, null, null, out var _);
	}

	[ClientCallableExceptionConstraint(FixedId = "5", ErrorType = typeof(SPFileLockException), ErrorCode = -2147018894, Condition = "There is a shared lock on the file")]
	[ClientCallableMethod(ClientLibraryTargets = ClientLibraryTargets.NonRESTful, ResourceUsageHints = ResourceUsageHints.LongOperation)]
	internal void SaveBinary([ClientCallableConstraint(Type = ClientCallableConstraintType.NotNull)] SPFileSaveBinaryInformation parameters)
	{
		if (parameters == null)
		{
			throw new ArgumentNullException("parameters");
		}
		if (parameters.Content == null && parameters.ContentStream == null)
		{
			throw new ArgumentException("Either paramegers.Content or parameters.ContentStream cannot be null.");
		}
		bool checkRequiredFields = parameters.CheckRequiredFields;
		string eTag = parameters.ETag;
		Stream stream = ((parameters.ContentStream == null) ? new MemoryStream(parameters.Content) : parameters.ContentStream);
		using (stream)
		{
			SaveBinary(stream, checkRequiredFields, createVersion: false, eTag, null, null, out var _);
		}
		if (parameters.FieldValues == null || parameters.FieldValues.Count <= 0)
		{
			return;
		}
		SPListItem listItemAllFields = ListItemAllFields;
		foreach (string key in parameters.FieldValues.Keys)
		{
			object value = parameters.FieldValues[key];
			listItemAllFields[key] = value;
		}
		listItemAllFields.UpdateOverwriteVersion();
	}

	[SubsetCallableExcludeMember(SubsetCallableExcludeMemberType.MarshalByRefObject)]
	public void SaveBinary(Stream file, bool checkRequiredFields)
	{
		SaveBinary(file, checkRequiredFields, createVersion: false, null, null, null, out var _);
	}

	[SubsetCallableExcludeMember(SubsetCallableExcludeMemberType.MarshalByRefObject)]
	public void SaveBinary(Stream file, bool checkRequiredFields, bool createVersion, string etagMatch, string lockIdMatch, Stream fileFormatMetaInfo, out string etagNew)
	{
		SaveBinary(file, checkRequiredFields, createVersion, etagMatch, lockIdMatch, fileFormatMetaInfo, requireWebFilePermissions: true, out etagNew);
	}

	[SubsetCallableExcludeMember(SubsetCallableExcludeMemberType.PerSpec)]
	public void SaveBinary(Stream file, bool checkRequiredFields, bool createVersion, string etagMatch, string lockIdMatch, Stream fileFormatMetaInfo, bool requireWebFilePermissions, out string etagNew)
	{
		SPFileSaveBinaryParameters sPFileSaveBinaryParameters = new SPFileSaveBinaryParameters();
		sPFileSaveBinaryParameters.CheckRequiredFields = checkRequiredFields;
		sPFileSaveBinaryParameters.AutoCheckoutOnInvalidData = false;
		sPFileSaveBinaryParameters.CreateVersion = createVersion;
		sPFileSaveBinaryParameters.LockIdMatch = lockIdMatch;
		sPFileSaveBinaryParameters.FileFormatMetaInfo = fileFormatMetaInfo;
		sPFileSaveBinaryParameters.ETagMatch = etagMatch;
		sPFileSaveBinaryParameters.RequireWebFilePermissions = requireWebFilePermissions;
		sPFileSaveBinaryParameters.ValidateRequiredFields = false;
		sPFileSaveBinaryParameters.ThrowOnVirusFound = true;
		SaveBinary(file, sPFileSaveBinaryParameters);
		etagNew = sPFileSaveBinaryParameters.OutETagNew;
	}

	private void SaveBinaryInternal(Stream file, long fileSizeToSave, ISPFileStreamManager spmgr, bool isBackgroundSave, string checkInComment, bool checkRequiredFields, bool autoCheckoutOnInvalidData, bool bIsMigrate, bool bIsPublish, bool bForceCreateVersion, string lockIdMatch, SPUser modifiedBy, DateTime timeCreated, DateTime timeLastModified, object varProperties, SPFileFragmentPartition partitionToCheck, SPFileFragmentId fragmentIdToCheck, SPFileFragmentPartition[] fragPartitionsToDelete, string csvPartsToDelete, Stream formatMetadata, string etagToMatch, bool bSyncUpdate, SPLockType lockType, string lockId, TimeSpan lockTimeout, bool refreshLock, bool requireWebFilePermissions, bool failIfRequiredCheckout, bool validateReqFields, Guid newDocId, bool bypassMaxFileCheck, bool bypassQuotaCheck, bool bypassVirusScan, SPVirusCheckStatus newVirusStatus, int newVirusVendorId, string newVirusInfo, byte[] newVirusInfoEx, bool bUseTimeLastModified, bool bUseTimeCreated, bool persistBITSInfo, Guid BITSSessionId, Guid originatorId, string multiAuthEditActivityUserIds, out SPVirusCheckStatus virusCheckStatus, out string virusCheckMessage, out string etagReturn, out bool ignoredRequiredProps, out SPFileInfo fileProps)
	{
		//IL_01fe: Unknown result type (might be due to invalid IL or missing references)
		//IL_03f0: Unknown result type (might be due to invalid IL or missing references)
		//IL_041c: Unknown result type (might be due to invalid IL or missing references)
		SPFileStream outStream = null;
		SPFileStream sPFileStream = null;
		etagReturn = null;
		byte piLevel = 0;
		int pcNonLimitedPrincipals = -1;
		ignoredRequiredProps = false;
		if (file == null && spmgr == null)
		{
			throw SPUtility.GetStandardArgumentNullException("file");
		}
		if (checkInComment == null)
		{
			checkInComment = string.Empty;
		}
		long num = 1L;
		if (bIsMigrate)
		{
			num |= 8;
			if (bIsPublish)
			{
				num |= 0x10;
			}
		}
		else
		{
			if (checkRequiredFields)
			{
				num |= 0x200000;
			}
			if (autoCheckoutOnInvalidData)
			{
				num |= 0x10000000;
			}
		}
		if (bForceCreateVersion)
		{
			num |= 0x1000;
		}
		if (bSyncUpdate)
		{
			num |= 0x20000000;
		}
		long num2 = 2147483648L;
		if (!requireWebFilePermissions)
		{
			num |= num2;
		}
		if (failIfRequiredCheckout)
		{
			num |= 4;
		}
		if (bUseTimeLastModified)
		{
			num |= 0x20;
		}
		if (bUseTimeCreated)
		{
			num |= 0x40;
			ULS.SendTraceTag(18494559u, ULSCat.msoulscat_WSS_Files, ULSTraceLevel.Verbose, "Use timeCreated on Lcoal File: SiteId={0}, DocId={1}, TimeCreated={2}, TimeLastModifed={3}.", SiteId.ToString(), NewDocId.ToString(), timeCreated.ToString(), timeLastModified.ToString());
		}
		if (isBackgroundSave)
		{
			num |= 0x100000000L;
		}
		if (bypassMaxFileCheck)
		{
			num |= 0x200000000L;
		}
		if (bypassQuotaCheck)
		{
			num |= 0x400000000L;
		}
		if (bypassVirusScan)
		{
			num |= 0x800000000L;
		}
		if (persistBITSInfo)
		{
			num |= 0x2000000000L;
		}
		try
		{
			ILockBytes lockBytes = null;
			long num3 = -1L;
			if (file != null)
			{
				if (CloneStreamIfNeeded(Web, file, fileSizeToSave, out outStream))
				{
					lockBytes = outStream.LockBytes;
					num3 = outStream.Length;
				}
				else
				{
					Bytes bytes = new BytesFromStream(file);
					lockBytes = new LockBytesFromBytes(bytes);
					num3 = bytes.Length;
				}
			}
			sPFileStream = ((formatMetadata != null) ? CloneUnknownStreamToSPFileStream(Web, formatMetadata) : null);
			if (PropertiesInitialized)
			{
				SendTrace(ULSCat.msoulscat_WSS_Files, ULSTraceLevel.Medium);
			}
			SPFileSaveParams sfsp = new SPFileSaveParams
			{
				PutFileOpt = num,
				bstrCreatedBy = null,
				bstrModifiedBy = modifiedBy?.LoginName,
				iCreatedByID = 0,
				iModifiedByID = (modifiedBy?.ID ?? 0),
				varTimeCreated = ((timeCreated == DateTime.MinValue) ? null : ((object)(ulong)timeCreated.Ticks)),
				varTimeLastModified = ((timeLastModified == DateTime.MinValue) ? null : ((object)(ulong)timeLastModified.Ticks)),
				varProperties = varProperties,
				bstrCheckinComment = checkInComment,
				bstrLockIdMatch = lockIdMatch,
				bstrEtagToMatch = etagToMatch,
				lockType = (int)lockType,
				lockId = lockId,
				minutes = (int)lockTimeout.TotalMinutes,
				fRefreshLock = (refreshLock ? 1 : 0),
				bValidateReqFields = (validateReqFields ? 1 : 0),
				gNewDocId = newDocId,
				PartitionsToDelete = csvPartsToDelete,
				PartitionIdToCheck = ((partitionToCheck == null) ? byte.MaxValue : partitionToCheck.privateToByte()),
				FileFragmentPartitionsToDelete = ((fragPartitionsToDelete == null) ? null : SPFileFragmentPartition.ArrayToString(fragPartitionsToDelete)),
				FileFragmentIdToCheck = ((fragmentIdToCheck == null) ? (-1) : fragmentIdToCheck.privateToInt64()),
				virusStatus = (byte)newVirusStatus,
				VirusVendorId = newVirusVendorId,
				VirusInfo = newVirusInfo,
				VirusInfoEx = newVirusInfoEx,
				BITSSessionId = BITSSessionId,
				OriginatorId = originatorId,
				MultiAuthEditActivityUserIds = multiAuthEditActivityUserIds,
				isUploading = ((!SPFarm.CheckFlag((ServerDebugFlags)53114) && finshUploadAPIReg.IsMatch(Web.DefaultUrl) && Length == 0 && DocVersion <= 1) ? 1 : 0)
			};
			Web.Request.PutFile(Web.Url, SPResourcePath.ToStorePath(Path), (file != null) ? lockBytes : null, (file != null) ? num3 : ((ISPFileStreamWriter)spmgr).GetOutputLength(), spmgr, sPFileStream?.LockBytes, sfsp, out fileProps, out var pdwVirusCheckStatus, out virusCheckMessage, out etagReturn, out piLevel, out var pbIgnoredReqProps, out pcNonLimitedPrincipals);
			ignoredRequiredProps = ((pbIgnoredReqProps != 0) ? true : false);
			virusCheckStatus = (SPVirusCheckStatus)pdwVirusCheckStatus;
		}
		catch (Exception ex)
		{
			throw MakeException(ex);
		}
		finally
		{
			outStream?.Close();
			sPFileStream?.Close();
			if (piLevel == 0)
			{
				m_iLevel = null;
			}
			else
			{
				m_iLevel = (SPFileLevel)piLevel;
			}
			DirtyThisFileObject();
		}
	}

	internal void Dirty()
	{
		DirtyThisFileObject();
	}

	private void DirtyFileCollection()
	{
		try
		{
			if (m_Files != null)
			{
				m_Files.SetParentFolderAsDirty();
				m_Files = null;
				m_Index = -1;
			}
		}
		finally
		{
			DirtyThisFileObject();
		}
	}

	private void DirtyThisFileObject()
	{
		DirtyThisFileObject(forLocking: false);
	}

	private void DirtyThisFileObject(bool forLocking)
	{
		if (m_Files != null)
		{
			m_Files.Folder.m_Files[1, m_Index] = m_Files.Folder.m_Files;
		}
		if (m_FileVersions != null)
		{
			m_FileVersions.Dirty();
		}
		m_PropertyArray = null;
		m_htProperties = null;
		m_Item = null;
		if (!forLocking)
		{
			DirtyStaticProperties();
		}
		m_strIconUrl = null;
		m_FileBuffer = null;
		m_doclib = null;
		m_docLibGuid = Guid.Empty;
		m_auditMask = null;
		if (m_lcp != null)
		{
			m_lcp.Dirty();
		}
		if (m_FileVersions != null)
		{
			m_FileVersions.Dirty();
		}
	}

	internal Stream GetFileStream(OpenBinaryFlags openOptions, string etagNotMatch, out string etagNew, out string contentTagNew)
	{
		//IL_000d: Unknown result type (might be due to invalid IL or missing references)
		SPFileInfo fileprops;
		return GetFileStream(Web, Path, (SPFileLevel)0, openOptions, etagNotMatch, null, null, out etagNew, out contentTagNew, out fileprops, out m_webIdForAuditing);
	}

	[SubsetCallableExcludeMember(SubsetCallableExcludeMemberType.DebugOnly)]
	internal void GenerateAndGetHash(out byte[] xorHash, out string etagNew, out string contentTagNew, out long streamLength, bool force = false)
	{
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0027: Unknown result type (might be due to invalid IL or missing references)
		//IL_002d: Unknown result type (might be due to invalid IL or missing references)
		//IL_002e: Unknown result type (might be due to invalid IL or missing references)
		//IL_004b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0051: Unknown result type (might be due to invalid IL or missing references)
		//IL_0052: Unknown result type (might be due to invalid IL or missing references)
		//IL_00bf: Unknown result type (might be due to invalid IL or missing references)
		bool flag = !SPKillSwitch.IsActivated(SuppressHashFileAccessedKillSwitchId, "06/27/2017", "MISSIX_SuppressHashFileAccessedKillSwitch");
		OpenBinaryFlags val = (OpenBinaryFlags)258;
		if (!SPFarm.CheckFlag((ServerDebugFlags)19))
		{
			val = (OpenBinaryFlags)(val | 0x800);
		}
		else
		{
			ULS.SendTraceTag(6410510u, ULSCat.msoulscat_WSS_Files, ULSTraceLevel.Medium, "ServerDebugFlags.DisableRecalculateHash is on");
		}
		if (force)
		{
			val = (OpenBinaryFlags)(val | 0x1000);
		}
		if (!SPKillSwitch.IsActivated(UpgradeToShreddedCobaltOnHashAccessKillSwitch, "8/24/2017", "SNAP_CobaltShreddedStoreUpgrade"))
		{
			if (CobaltUpgradeToShreddedStore.IsFileSchemaCurrent(this, out var isVirtual) || isVirtual)
			{
				if (StreamSchema.GetCobaltFileSchema() != CobaltFilePartition.Schema.ShreddedCobalt)
				{
					Dirty();
				}
			}
			else if (!CobaltUtils.IsOneNoteFileType(Name))
			{
				CobaltUpgradeToShreddedStore.Upgrade(this);
			}
		}
		using (flag ? SPAuditLog.SuppressActivityLoggingScope.CreateTargetedSuppression(FullUrl) : null)
		{
			SPFileInfo fileprops;
			using (Stream stream = GetFileStream(Web, Path, (SPFileLevel)0, val, null, null, null, out etagNew, out contentTagNew, out fileprops, out m_webIdForAuditing))
			{
				streamLength = stream.Length;
			}
			xorHash = GetHashFromStreamHash(fileprops.hexStrStreamHash);
		}
	}

	internal static Stream GetFileStream(SPWeb web, SPResourcePath fileUrl, SPFileLevel level, OpenBinaryFlags openOptions, string etagNotMatch, out string etagNew, out string contentTagNew)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		SPVirusCheckStatus virusCheckStatus;
		int virusVendorId;
		string virusCheckMessage;
		SPFileInfo fileprops;
		Guid doclibId;
		Guid webIdForAuditing;
		return GetFileStream(web, fileUrl, level, openOptions, etagNotMatch, null, null, throwOnVirusFound: true, out virusCheckStatus, out virusVendorId, out virusCheckMessage, out etagNew, out contentTagNew, out fileprops, out doclibId, out webIdForAuditing);
	}

	internal static Stream GetFileStream(SPWeb web, SPResourcePath fileUrl, SPFileLevel level, OpenBinaryFlags openOptions, string etagNotMatch, ISPFileStreamManager spMgr, out string etagNew, out string contentTagNew, out SPFileInfo fileprops, out Guid webIdForAuditing)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		return GetFileStream(web, fileUrl, level, openOptions, etagNotMatch, spMgr, null, out etagNew, out contentTagNew, out fileprops, out webIdForAuditing);
	}

	internal static Stream GetFileStream(SPWeb web, SPResourcePath fileUrl, SPFileLevel level, OpenBinaryFlags openOptions, string etagNotMatch, ISPFileStreamManager spMgr, SPFileRightsManagementSettings rightsManagementSettings, out string etagNew, out string contentTagNew, out SPFileInfo fileprops, out Guid webIdForAuditing)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		SPVirusCheckStatus virusCheckStatus;
		int virusVendorId;
		string virusCheckMessage;
		Guid doclibId;
		return GetFileStream(web, fileUrl, level, openOptions, etagNotMatch, spMgr, rightsManagementSettings, throwOnVirusFound: true, out virusCheckStatus, out virusVendorId, out virusCheckMessage, out etagNew, out contentTagNew, out fileprops, out doclibId, out webIdForAuditing);
	}

	internal static Stream GetFileStream(SPWeb web, SPResourcePath fileUrl, SPFileLevel level, OpenBinaryFlags openOptions, string etagNotMatch, ISPFileStreamManager spMgr, SPFileRightsManagementSettings rightsManagementSettings, bool throwOnVirusFound, out SPVirusCheckStatus virusCheckStatus, out int virusVendorId, out string virusCheckMessage, out string etagNew, out string contentTagNew, out SPFileInfo fileprops, out Guid doclibId, out Guid webIdForAuditing)
	{
		//IL_0024: Unknown result type (might be due to invalid IL or missing references)
		//IL_0040: Unknown result type (might be due to invalid IL or missing references)
		//IL_0054: Unknown result type (might be due to invalid IL or missing references)
		//IL_005a: Unknown result type (might be due to invalid IL or missing references)
		//IL_004c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0051: Unknown result type (might be due to invalid IL or missing references)
		//IL_007c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0089: Unknown result type (might be due to invalid IL or missing references)
		//IL_008f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0066: Unknown result type (might be due to invalid IL or missing references)
		//IL_006c: Unknown result type (might be due to invalid IL or missing references)
		//IL_006d: Unknown result type (might be due to invalid IL or missing references)
		ULS.SendTraceTag(1718105196u, ULSCat.msoulscat_WSS_Files, ULSTraceLevel.VerboseEx, "SPFile.GetFileStream: Fetching stream for file {0}. OpenOptions={1}, ETagNotMatch={2}", fileUrl, openOptions, etagNotMatch);
		Stream result = null;
		try
		{
			uint pdwVirusCheckStatus = 0u;
			bool bHonorCustomIrm = false;
			IrmProtectionParams fileIrmSettings = default(IrmProtectionParams);
			if (rightsManagementSettings != null)
			{
				fileIrmSettings = rightsManagementSettings.ConvertToUnmanaged();
				bHonorCustomIrm = true;
			}
			if ((openOptions & 0x800) != 0 && SPFarm.CheckFlag((ServerDebugFlags)19))
			{
				openOptions = (OpenBinaryFlags)(openOptions & -2049);
			}
			object fileAsStream = web.Request.GetFileAsStream(web.Url, SPResourcePath.ToStorePath(fileUrl), level != (SPFileLevel)0, (byte)level, openOptions, etagNotMatch, spMgr, bHonorCustomIrm, fileIrmSettings, out pdwVirusCheckStatus, out virusVendorId, out virusCheckMessage, out etagNew, out contentTagNew, out fileprops, out webIdForAuditing, out doclibId);
			virusCheckStatus = (SPVirusCheckStatus)pdwVirusCheckStatus;
			ULS.SendTraceTag(1718105197u, ULSCat.msoulscat_WSS_Files, ULSTraceLevel.Verbose, "SPFile.GetFileStream: Fetched stream for file {0}. ETagReturn={1}, ContentTagNew={2}", fileUrl, etagNew, contentTagNew);
			if (throwOnVirusFound)
			{
				int num = SPAntivirusSettings.HResultFromStatusForNative(virusCheckStatus);
				if (num != 0)
				{
					throw new SPException(SPResource.GetString("FileScanErrorWithInfo", virusCheckMessage), num);
				}
			}
			if (fileAsStream != null)
			{
				bool flag = SPKillSwitch.IsActivated(StreamsInstrumentationScope, "1/22/2018", "StreamsInstrumentationScope");
				InstrumentationScope instrumentationScope = null;
				if (fileAsStream is CobaltStream cobaltStream && !flag)
				{
					using (CallContext.Ensure())
					{
						SPInstrumentationScope.SetTargetFile(cobaltStream.ConciseFileStateInfo, SPSupplementalInstrumentation.GetCurrentUserAgent());
						instrumentationScope = InstrumentationScope.Current;
					}
				}
				result = ((!flag) ? ((Stream)new StreamWithInstrumentationScope(SPFileStream.CreateFromObj(fileAsStream, web, readOnly: false), instrumentationScope)) : ((Stream)SPFileStream.CreateFromObj(fileAsStream, web, readOnly: false)));
			}
		}
		catch (Exception ex)
		{
			ULS.SendTraceTag(6035412u, ULSCat.msoulscat_WSS_Files, ULSTraceLevel.Medium, "Exception : {0}", ex.ToString());
			ULS.PerfmonIncrement(PCID.SPFileOpenBinaryStreamFail, 1L);
			throw;
		}
		ULS.PerfmonIncrement(PCID.SPFileOpenBinaryStreamSuccess, 1L);
		return result;
	}

	[SubsetCallableExcludeMember(SubsetCallableExcludeMemberType.DebugOnly)]
	internal static Stream GetAnyFileStream(Guid siteId, string fileUrl, Guid docId, byte level, int histVersion, OpenBinaryFlags openOptions, bool throwOnVirusFound, out SPVirusCheckStatus virusStatus, out string virusMessage)
	{
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		object obj = null;
		uint pdwVirusCheckStatus;
		using (SPRequest sPRequest = SPFarm.Request)
		{
			obj = sPRequest.GetAnyFileStream(fileUrl, siteId, docId, level, (uint)histVersion, openOptions, out pdwVirusCheckStatus, out virusMessage);
		}
		virusStatus = (SPVirusCheckStatus)pdwVirusCheckStatus;
		if (throwOnVirusFound)
		{
			int num = SPAntivirusSettings.HResultFromStatusForNative(virusStatus);
			if (num != 0)
			{
				throw new SPException(SPResource.GetString("FileScanErrorWithInfo", virusMessage), num);
			}
		}
		if (obj is CobaltStream cobaltStream)
		{
			return cobaltStream.GetStream();
		}
		return null;
	}

	internal static bool CloneStreamIfNeeded(SPWeb web, Stream inputStream, long bytesToSave, out SPFileStream outStream)
	{
		if (inputStream.CanSeek && bytesToSave == -1)
		{
			inputStream.Seek(0L, SeekOrigin.Begin);
			outStream = null;
			return false;
		}
		if (SPUtility.StreamCanStat(inputStream, out var length, out var position) && bytesToSave == -1)
		{
			outStream = CloneStreamToSPFileStream(web, inputStream, length - position);
			return true;
		}
		outStream = CloneStreamToSPFileStream(web, inputStream, bytesToSave);
		return true;
	}

	internal static SPFileStream CloneUnknownStreamToSPFileStream(SPWeb web, Stream inputStream)
	{
		if (inputStream.CanSeek)
		{
			inputStream.Seek(0L, SeekOrigin.Begin);
			return CloneStreamToSPFileStream(web, inputStream, inputStream.Length);
		}
		if (SPUtility.StreamCanStat(inputStream, out var length, out var position))
		{
			return CloneStreamToSPFileStream(web, inputStream, length - position);
		}
		return CloneStreamToSPFileStream(web, inputStream, -1L);
	}

	internal static SPFileStream CloneStreamToSPFileStream(SPWeb web, Stream stream, long bytesToCopy)
	{
		int num = 64320;
		int num2 = (int)bytesToCopy;
		byte[] buffer = new byte[num];
		int num3 = 0;
		SPFileStream sPFileStream = null;
		if (bytesToCopy > (long)web.Site.WebApplication.GetMaxFileSizeForExtensionInBytes(null))
		{
			uint errorCode = 24u;
			int errorCode2 = (int)SPWin32ErrorHelper.HresultFromWin32(errorCode);
			string strMessage = SPResource.GetString("FileTooLargeException");
			throw new SPException(strMessage, errorCode2);
		}
		if (bytesToCopy >= 0)
		{
			if (bytesToCopy < num)
			{
				num = (int)bytesToCopy;
			}
			sPFileStream = new SPFileStream(web, num2);
			int num4;
			do
			{
				num4 = stream.Read(buffer, 0, num);
				sPFileStream.Write(buffer, 0, num4);
				num3 += num4;
			}
			while (num3 < num2 && num4 > 0);
			if (num3 != num2)
			{
				throw new ArgumentOutOfRangeException("bytesToCopy");
			}
			sPFileStream.Seek(0L, SeekOrigin.Begin);
			sPFileStream.Flush();
			return sPFileStream;
		}
		throw new IOException();
	}

	public void DeleteCellStoragePartition(string partitionId)
	{
		if (partitionId == null)
		{
			throw SPUtility.GetStandardArgumentNullException("partitionId");
		}
		SPFileFragmentManager fileFragmentManager = FileFragmentManager;
		fileFragmentManager.DeleteAllFragments(fileFragmentManager.GetFileFragmentPartition(partitionId));
	}

	private Guid DeleteCore(DeleteOp deleteOp, string etagMatch, Guid originatorId, bool ignoreCompliancePolicy)
	{
		//IL_001c: Unknown result type (might be due to invalid IL or missing references)
		try
		{
			Web.Request.DeleteUrl(Web.Url, SPResourcePath.ToStorePath(Path), (DeleteFlags)(ignoreCompliancePolicy ? 8 : 0), etagMatch, (uint)deleteOp, ref originatorId, out var pgDeleteTransactionId);
			return pgDeleteTransactionId;
		}
		catch (Exception ex)
		{
			throw MakeException(ex);
		}
		finally
		{
			m_iLevel = null;
			DirtyFileCollection();
		}
	}

	[ClientCallableExceptionConstraint(FixedId = "3", ErrorType = typeof(SPFileLockException), ErrorCode = -2147018887, Condition = "There is an exclusive lock on the file")]
	[ClientCallableExceptionConstraint(FixedId = "4", ErrorType = typeof(SPFileLockException), ErrorCode = -2147018894, Condition = "There is a shared lock on the file")]
	[ClientCallableExceptionConstraint(FixedId = "5", Condition = "File cannot be found.", ErrorType = typeof(FileNotFoundException))]
	[ClientCallableMethod(Name = "DeleteObject", RemoveThisObjectFromParentCollection = true)]
	public void Delete()
	{
		DeleteCore(DeleteOp.Delete, null, Guid.Empty, ignoreCompliancePolicy: false);
	}

	[SuppressPoundPercentUnsafeRef(new string[] { "4bfb69d4-33a9-4a8d-881d-2fdbffbb0634" })]
	internal void DeleteByRetention()
	{
		if (!Web.CurrentUser.UserToken.IsSystemAccount)
		{
			ULS.SendTraceTag(18425746u, ULSCat.msoulscat_WSS_Files, ULSTraceLevel.Unexpected, "Delete with ignoreCompliancePolicy for file {0} by nonadmin user", Url);
			throw new UnauthorizedAccessException(SPResource.GetString("NeedToBeSiteAdmin"));
		}
		ULS.SendTraceTag(18425747u, ULSCat.msoulscat_WSS_Files, ULSTraceLevel.Medium, "Delete with ignoreCompliancePolicy for file {0} by admin user", Url);
		DeleteCore(DeleteOp.Delete, null, Guid.Empty, ignoreCompliancePolicy: true);
	}

	internal void Delete(string etagMatch)
	{
		DeleteCore(DeleteOp.Delete, etagMatch, Guid.Empty, ignoreCompliancePolicy: false);
	}

	[ClientCallableExceptionConstraint(FixedId = "3", ErrorType = typeof(SPFileLockException), ErrorCode = -2147018887, Condition = "There is an exclusive lock on the file")]
	[ClientCallableExceptionConstraint(FixedId = "4", ErrorType = typeof(SPFileLockException), ErrorCode = -2147018894, Condition = "There is a shared lock on the file")]
	[ClientCallableExceptionConstraint(FixedId = "filenotfound", Condition = "File cannot be found.", ErrorType = typeof(FileNotFoundException))]
	[ClientCallableMethod(RemoveThisObjectFromParentCollection = true)]
	public Guid Recycle()
	{
		return DeleteCore(DeleteOp.Recycle, null, Guid.Empty, ignoreCompliancePolicy: false);
	}

	[ClientCallableExceptionConstraint(FixedId = "3", ErrorType = typeof(SPFileLockException), ErrorCode = -2147018887, Condition = "There is an exclusive lock on the file")]
	[ClientCallableExceptionConstraint(FixedId = "4", ErrorType = typeof(SPFileLockException), ErrorCode = -2147018894, Condition = "There is a shared lock on the file")]
	[ClientCallableExceptionConstraint(FixedId = "filenotfound", Condition = "File cannot be found.", ErrorType = typeof(FileNotFoundException))]
	[ClientCallableMethod(RemoveThisObjectFromParentCollection = true, Name = "RecycleWithETag", IsBeta = true)]
	public Guid Recycle([ClientCallableConstraint(Type = ClientCallableConstraintType.NotEmpty)][ClientCallableConstraint(Type = ClientCallableConstraintType.NotNull)] string etagMatch)
	{
		return DeleteCore(DeleteOp.Recycle, etagMatch, Guid.Empty, ignoreCompliancePolicy: false);
	}

	[SuppressPoundPercentUnsafeRef(new string[] { "4bfb69d4-33a9-4a8d-881d-2fdbffbb0634" })]
	internal Guid RecyclebyRetention()
	{
		return RecyclebyRetention(null);
	}

	[SuppressPoundPercentUnsafeRef(new string[] { "4bfb69d4-33a9-4a8d-881d-2fdbffbb0634" })]
	internal Guid RecyclebyRetention(string etagMatch)
	{
		if ((SPKillSwitch.IsActivated(new Guid("ee398898-9a38-4853-9c54-e47c69c0f569"), "01/16/2018", "SkipAdminCheckForDelete") || !SPImportContext.Current.IsRunning) && !Web.CurrentUser.UserToken.IsSystemAccount)
		{
			ULS.SendTraceTag(18425748u, ULSCat.msoulscat_WSS_Files, ULSTraceLevel.Unexpected, "Recycle with ignoreCompliancePolicy for file {0} by non-admin user", Url);
			throw new UnauthorizedAccessException(SPResource.GetString("NeedToBeSiteAdmin"));
		}
		ULS.SendTraceTag(18425749u, ULSCat.msoulscat_WSS_Files, ULSTraceLevel.Medium, "Recycle with ignoreCompliancePolicy for file {0} by admin user", Url);
		return DeleteCore(DeleteOp.Recycle, etagMatch, Guid.Empty, ignoreCompliancePolicy: true);
	}

	internal void TryRecycle(string etagMatch, Guid originatorId)
	{
		DeleteCore(DeleteOp.TryRecycle, etagMatch, originatorId, ignoreCompliancePolicy: false);
	}

	public void RevertContentStream()
	{
		SQM.DpIncrementOne(SQMDP.DATAID_REGHOSTPAGE);
		RevertContentStreamInternal();
	}

	[SuppressPoundPercentUnsafeRef(new string[] { "4bfb69d4-33a9-4a8d-881d-2fdbffbb0634" })]
	internal void RevertContentStreamInternal()
	{
		//IL_0116: Unknown result type (might be due to invalid IL or missing references)
		//IL_0121: Unknown result type (might be due to invalid IL or missing references)
		if (CustomizedPageStatus == SPCustomizedPageStatus.None)
		{
			throw new SPException(SPResource.GetString("FileRevertCustomizedPageNone"));
		}
		if (CustomizedPageStatus == SPCustomizedPageStatus.Uncustomized)
		{
			return;
		}
		string genericSetupPathWithFallback = SPUtility.GetGenericSetupPathWithFallback(System.IO.Path.Combine("Template", SetupPath));
		new FileIOPermission(FileIOPermissionAccess.Read, genericSetupPathWithFallback).Assert();
		try
		{
			if (!File.Exists(genericSetupPathWithFallback))
			{
				ULS.SendTraceTag(2466701u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.High, "Error reverting the content stream of the file at {0}. The file specified in the setup path for this file could not be found. The setup path is {1}.", Url, genericSetupPathWithFallback);
				throw new FileNotFoundException(SPResource.GetString(CultureInfo.CurrentUICulture, "FileRevertSetupPathNotFound"));
			}
		}
		finally
		{
			CodeAccessPermission.RevertAssert();
		}
		Hashtable properties = Properties;
		byte piLevel = 0;
		try
		{
			bool bCheckedOut = CheckOutType != SPCheckOutType.None && LockType != SPLockType.None;
			Web.Request.RevertContentStreams(Web.Url, Url, bCheckedOut);
			if (properties != null)
			{
				object o = null;
				SPUtility.UpdateArrayFromHashtable(ref o, properties);
				string pbNewETag = null;
				Guid pgOriginatorId = Guid.Empty;
				Web.Request.UpdateFileOrFolderProperties(SPResourcePath.ToStorePath(Web.Path), SPResourcePath.ToStorePath(Path), null, o, fMigrationSemantics: false, fSystemUpdate: true, fUseIncomingLastModifiedTime: false, fUseIncomingCreatedTime: false, fIncrementItemVersion: true, null, ref pgOriginatorId, fUpdateNoVersion: false, out pbNewETag, out piLevel);
			}
		}
		catch (Exception ex)
		{
			throw MakeException(ex);
		}
		finally
		{
			if (piLevel == 0)
			{
				m_iLevel = null;
			}
			else
			{
				m_iLevel = (SPFileLevel)piLevel;
			}
			DirtyThisFileObject();
		}
	}

	[SuppressPoundPercentUnsafeRef(new string[] { "4bfb69d4-33a9-4a8d-881d-2fdbffbb0634" })]
	public void ConvertLock(SPLockType fromType, SPLockType toType, string fromLockId, string toLockId, TimeSpan newTimeout)
	{
		if (fromType == SPLockType.None || toType == SPLockType.None)
		{
			throw SPFileLockException.MakeGenericException(this, SPFileLockExceptionType.BadLockArguments);
		}
		try
		{
			Web.Request.ConvertFileLock(Web.Url, Url, (int)fromType, (int)toType, fromLockId, toLockId, (int)newTimeout.TotalMinutes);
		}
		catch (Exception ex)
		{
			throw MakeException(ex);
		}
		finally
		{
			DirtyThisFileObject(forLocking: true);
		}
	}

	[SuppressPoundPercentUnsafeRef(new string[] { "4bfb69d4-33a9-4a8d-881d-2fdbffbb0634" })]
	public void Lock(SPLockType lockType, string lockId, TimeSpan timeout)
	{
		if (lockType == SPLockType.None)
		{
			throw SPFileLockException.MakeGenericException(this, SPFileLockExceptionType.BadLockArguments);
		}
		try
		{
			Web.Request.GetFileLock(Web.Url, Url, (int)lockType, lockId, (int)timeout.TotalMinutes);
		}
		catch (Exception ex)
		{
			throw MakeException(ex);
		}
		finally
		{
			DirtyThisFileObject(forLocking: true);
		}
	}

	[SuppressPoundPercentUnsafeRef(new string[] { "4bfb69d4-33a9-4a8d-881d-2fdbffbb0634" })]
	public void RefreshLock(string lockId, TimeSpan timeout)
	{
		try
		{
			Web.Request.RefreshFileLock(Web.Url, Url, lockId, (int)timeout.TotalMinutes);
		}
		catch (Exception ex)
		{
			throw MakeException(ex);
		}
		finally
		{
			DirtyThisFileObject(forLocking: true);
		}
	}

	[SuppressPoundPercentUnsafeRef(new string[] { "4bfb69d4-33a9-4a8d-881d-2fdbffbb0634" })]
	public void ReleaseLock(string lockId)
	{
		try
		{
			Web.Request.ReleaseFileLock(Web.Url, Url, lockId);
		}
		catch (Exception ex)
		{
			throw MakeException(ex);
		}
		finally
		{
			DirtyThisFileObject(forLocking: true);
		}
	}

	public void CreateSharedAccessRequest()
	{
		CoauthTransitionTable.Current?.AddDocIdToTransitionTable(UniqueId);
	}

	[SubsetCallableExcludeMember(SubsetCallableExcludeMemberType.PerSpec)]
	public void RemoveSharedAccessRequest()
	{
		CoauthTransitionTable.Current?.RemoveDocIdFromTransitionTable(UniqueId);
	}

	internal void TriggerCoalesceAndUpgrade()
	{
		RequestBatch requestBatch = new RequestBatch();
		QueryChangesRequest queryChangesRequest = requestBatch.QueryChanges();
		queryChangesRequest.Input = new QueryChangesRequest.InputType
		{
			TheFilter = new FilterNot(new FilterAll())
		};
		object context;
		Atom bytes = requestBatch.SerializeInputToProtocol(ProtocolVersion.FssHttpB, out context);
		using (Stream inputStream = new StreamFromBytes(bytes))
		{
			Stream stream = SPUtility.ExecuteCobaltRequest(inputStream, this);
			requestBatch.DeserializeOutputFromProtocol(Atom.CreateFromStream(stream), context);
		}
		requestBatch.ThrowIfAnyError();
	}

	private Stream MakeSeekableStream(Stream inputStream)
	{
		if (inputStream.CanSeek)
		{
			return new SPWrapperStream(inputStream, ownStream: false);
		}
		Stream stream = null;
		try
		{
			long length = inputStream.Length;
			stream = SPUtility.CreateCoordinatedStreamBuffer(length);
			inputStream.CopyTo(stream, 60000);
			if (stream.Length != length)
			{
				stream.Dispose();
				ULS.SendTraceTag(7157205u, ULSCat.msoulscat_WSS_Files, ULSTraceLevel.High, "SPFile - MakeSeekableStream - Failed to read all advertised bytes from caller [read: {0}, expected: {1}]", stream.Length, length);
				return null;
			}
			stream.Seek(0L, SeekOrigin.Begin);
			return stream;
		}
		catch (Exception ex)
		{
			stream?.Dispose();
			ULS.SendTraceTag(7157206u, ULSCat.msoulscat_WSS_Files, ULSTraceLevel.Unexpected, "SPFile - MakeSeekableStream throw exception [exception {0}]", ex);
			if (SPUtility.FIsFatalException(ex))
			{
				throw;
			}
			return null;
		}
	}

	[ClientCallable]
	[SubsetCallableExcludeMember(SubsetCallableExcludeMemberType.MarshalByRefObject)]
	public Stream ExecuteCobaltRequest(Stream inputStream)
	{
		Stream result = null;
		if (inputStream == null)
		{
			throw SPUtility.GetStandardArgumentNullException("inputStream");
		}
		using (Stream stream = MakeSeekableStream(inputStream))
		{
			if (stream != null)
			{
				result = SPUtility.ExecuteCobaltRequest(stream, this);
			}
		}
		return result;
	}

	[ClientCallableExceptionConstraint(FixedId = "1", ErrorType = typeof(SPFileCheckOutException), ErrorCode = -2130575306, Condition = "The file is already checked out for editing.")]
	[ClientCallableExceptionConstraint(FixedId = "2", ErrorType = typeof(UnauthorizedAccessException), Condition = "Insufficient permissions to perform operation")]
	[ClientCallable]
	public void CheckOut()
	{
		CheckOut(SPCheckOutType.Online, null);
	}

	public void CheckOut(bool checkOutToLocal, string lastModifiedDate)
	{
		SPCheckOutType checkOutType = CheckOutType;
		if (checkOutType == SPCheckOutType.None)
		{
			CheckOut(checkOutToLocal ? SPCheckOutType.Offline : SPCheckOutType.Online, lastModifiedDate);
		}
		else
		{
			ConvertCheckOut(checkOutType, checkOutToLocal ? SPCheckOutType.Offline : SPCheckOutType.Online, lastModifiedDate);
		}
	}

	[SuppressPoundPercentUnsafeRef(new string[] { "4bfb69d4-33a9-4a8d-881d-2fdbffbb0634", "84b03d49-433e-4675-8c81-45bd5395adc9" })]
	public void CheckOut(SPCheckOutType checkOutType, string lastModifiedDate)
	{
		if (checkOutType == SPCheckOutType.None)
		{
			throw SPFileCheckOutException.MakeGenericException(this, SPFileCheckOutExceptionType.BadCheckOutArguments);
		}
		try
		{
			using (SPAuditLog.SuppressActivityLoggingScope.CreateTargetedSuppression(FullUrl))
			{
				Web.Request.CheckOutFile(Web.Url, Url, (int)checkOutType, lastModifiedDate);
				m_iLevel = SPFileLevel.Checkout;
			}
			WriteFileActivityLog(this, SharePointAuditOperation.FileCheckedOut, null, null, null, default(Guid), default(Guid), includeVirusDetails: false, 0L);
		}
		catch (Exception ex)
		{
			throw MakeException(ex);
		}
		finally
		{
			DirtyThisFileObject();
		}
	}

	[SuppressPoundPercentUnsafeRef(new string[] { "4bfb69d4-33a9-4a8d-881d-2fdbffbb0634" })]
	internal void ConvertCheckOut(SPCheckOutType fromType, SPCheckOutType toType, string lastModifiedDate)
	{
		if (fromType == SPCheckOutType.None || toType == SPCheckOutType.None)
		{
			throw SPFileCheckOutException.MakeGenericException(this, SPFileCheckOutExceptionType.BadCheckOutArguments);
		}
		try
		{
			Web.Request.ConvertCheckout(Web.Url, Url, (int)fromType, (int)toType, lastModifiedDate);
		}
		catch (Exception ex)
		{
			throw MakeException(ex);
		}
		finally
		{
			DirtyThisFileObject();
		}
	}

	[ClientCallable]
	[SuppressPoundPercentUnsafeRef(new string[] { "4bfb69d4-33a9-4a8d-881d-2fdbffbb0634", "84b03d49-433e-4675-8c81-45bd5395adc9" })]
	public void UndoCheckOut()
	{
		try
		{
			using (SPAuditLog.SuppressActivityLoggingScope.CreateTargetedSuppression(FullUrl))
			{
				Web.Request.UncheckOutFile(Web.Url, Url);
			}
			WriteFileActivityLog(this, SharePointAuditOperation.FileCheckOutDiscarded, null, null, null, default(Guid), default(Guid), includeVirusDetails: false, 0L);
		}
		catch (Exception ex)
		{
			throw MakeException(ex);
		}
		finally
		{
			m_iLevel = null;
			DirtyThisFileObject();
		}
	}

	public void CheckIn(string comment, SPCheckinType checkInType)
	{
		CheckIn(comment, checkInType, bIsMigrate: false, 0);
	}

	public void CheckIn(string comment)
	{
		CheckIn(comment, SPCheckinType.MinorCheckIn);
	}

	[ClientCallableMethod(Name = "CheckIn")]
	internal void CheckIn_Client([ClientCallableConstraint(Type = ClientCallableConstraintType.MaxLength, Value = 1023)] string comment, SPCheckinType checkInType)
	{
		if (InDocumentLibrary && Item.MissingRequiredFields)
		{
			throw new SPException(SPResource.GetString("CheckInWithMissingFields"));
		}
		CheckIn(comment, checkInType, bIsMigrate: false, 0);
	}

	[SuppressPoundPercentUnsafeRef(new string[] { "4bfb69d4-33a9-4a8d-881d-2fdbffbb0634", "84b03d49-433e-4675-8c81-45bd5395adc9" })]
	internal void CheckIn(string comment, SPCheckinType checkInType, bool bIsMigrate, int modifiedById)
	{
		if (checkInType > SPCheckinType.OverwriteCheckIn || checkInType < SPCheckinType.MinorCheckIn)
		{
			throw new SPException(SPResource.GetString("CheckinTypeError"));
		}
		SP2DSafeArrayWriter sP2DSafeArrayWriter = new SP2DSafeArrayWriter();
		SP2DSafeArrayWriter sP2DSafeArrayWriter2 = new SP2DSafeArrayWriter();
		try
		{
			using (SPAuditLog.SuppressActivityLoggingScope.CreateTargetedSuppression(FullUrl))
			{
				Web.Request.CheckInFile(Web.Url, Url, (int)checkInType, comment, bIsMigrate, modifiedById, (ISP2DSafeArrayWriter)(object)sP2DSafeArrayWriter, (ISP2DSafeArrayWriter)(object)sP2DSafeArrayWriter2);
			}
			WriteFileActivityLog(this, SharePointAuditOperation.FileCheckedIn, null, null, null, default(Guid), default(Guid), includeVirusDetails: false, 0L);
		}
		catch (Exception ex)
		{
			throw MakeException(ex, sP2DSafeArrayWriter, sP2DSafeArrayWriter2);
		}
		finally
		{
			if (m_FileVersions != null)
			{
				m_FileVersions.Dirty();
			}
			m_iLevel = null;
			DirtyThisFileObject();
		}
	}

	[ClientCallableExceptionConstraint(FixedId = "1", ErrorType = typeof(SPException), Condition = "You can only publish, unpublish documents in a minor version enabled list. You cannot perform this action on a checked out document. You can only Unpublish a major version or approved document. Or Cancel publish for a pending document.")]
	[ClientCallableExceptionConstraint(FixedId = "6", ErrorType = typeof(SPFileLockException), ErrorCode = -2147018887, Condition = "There is an exclusive lock on the file")]
	[ClientCallableExceptionConstraint(FixedId = "7", ErrorType = typeof(SPFileLockException), ErrorCode = -2147018894, Condition = "There is a shared lock on the file")]
	[ClientCallableExceptionConstraint(FixedId = "9", ErrorType = typeof(SPFileLockException), ErrorCode = -2147024729, Condition = "The file is not locked")]
	[ClientCallable]
	public void Publish([ClientCallableConstraint(Type = ClientCallableConstraintType.MaxLength, Value = 1023)] string comment)
	{
		PublishOrUnPublish(comment, fPublish: true);
	}

	[ClientCallableExceptionConstraint(FixedId = "6", ErrorType = typeof(SPFileLockException), ErrorCode = -2147018887, Condition = "There is an exclusive lock on the file")]
	[ClientCallableExceptionConstraint(FixedId = "7", ErrorType = typeof(SPFileLockException), ErrorCode = -2147018894, Condition = "There is a shared lock on the file")]
	[ClientCallableExceptionConstraint(FixedId = "9", ErrorType = typeof(SPFileLockException), ErrorCode = -2147024729, Condition = "The file is not locked")]
	[ClientCallable]
	public void UnPublish([ClientCallableConstraint(Type = ClientCallableConstraintType.MaxLength, Value = 1023)] string comment)
	{
		PublishOrUnPublish(comment, fPublish: false);
	}

	[SuppressPoundPercentUnsafeRef(new string[] { "4bfb69d4-33a9-4a8d-881d-2fdbffbb0634" })]
	public void TakeOffline()
	{
		try
		{
			Web.Request.TakePublishFileOffline(Web.Url, Url);
		}
		catch (Exception ex)
		{
			throw MakeException(ex);
		}
		finally
		{
			m_iLevel = null;
			DirtyThisFileObject();
		}
	}

	[ClientCallable]
	public void Approve(string comment)
	{
		ApproveOrDeny(comment, fApprove: true);
	}

	[ClientCallable]
	public void Deny(string comment)
	{
		ApproveOrDeny(comment, fApprove: false);
	}

	public void ScheduleStart(DateTime startDate)
	{
		ScheduleStart(startDate, setModerationStatus: true, string.Empty);
	}

	public void ScheduleStart(DateTime startDate, string approvalComment)
	{
		ScheduleStart(startDate, setModerationStatus: true, approvalComment);
	}

	public void ScheduleStart(DateTime startDate, bool setModerationStatus)
	{
		ScheduleStart(startDate, setModerationStatus, string.Empty);
	}

	public void ScheduleStart(DateTime startDate, bool setModerationStatus, string approvalComment)
	{
		SPListItem item = Item;
		if (item == null || !item.ParentList.EnableMinorVersions)
		{
			throw new SPException(SPResource.GetString("ScheduleRequiresMinorVersionsEnabledError"));
		}
		if (!item.ParentList.EnableModeration)
		{
			throw new SPException(SPResource.GetString("ScheduleRequiresModerationEnabledError"));
		}
		item.CheckPermissions(SPBasePermissions.ApproveItems);
		SPUser currentUser = Web.CurrentUser;
		SPModerationInformation moderationInformation = item.ModerationInformation;
		if (moderationInformation.Status == SPModerationStatusType.Approved)
		{
			throw new SPException(SPResource.GetString("SchedulingApprovedItemError"));
		}
		AddFileWorkItem(ApprovalWorkItemType, startDate, currentUser, GetTextPayLoadForApprovalComment(approvalComment));
		if (setModerationStatus)
		{
			moderationInformation.Status = SPModerationStatusType.Scheduled;
			item.Update();
			m_iLevel = null;
			DirtyThisFileObject();
		}
	}

	private static string GetTextPayLoadForApprovalComment(string approvalComment)
	{
		XmlDocument xmlDocument = new XmlDocument();
		XmlNode xmlNode = xmlDocument.CreateElement("root");
		xmlDocument.AppendChild(xmlNode);
		XmlNode xmlNode2 = xmlDocument.CreateElement("comment");
		XmlAttribute xmlAttribute = xmlDocument.CreateAttribute("value");
		xmlAttribute.Value = approvalComment;
		xmlNode2.Attributes.SetNamedItem(xmlAttribute);
		xmlNode.AppendChild(xmlNode2);
		return xmlNode.OuterXml;
	}

	public void ScheduleEnd(DateTime endDate)
	{
		SPListItem item = Item;
		if (item == null || !item.ParentList.EnableMinorVersions)
		{
			throw new SPException(SPResource.GetString("ScheduleRequiresMinorVersionsEnabledError"));
		}
		if (!item.ParentList.EnableModeration)
		{
			throw new SPException(SPResource.GetString("ScheduleRequiresModerationEnabledError"));
		}
		item.CheckPermissions(SPBasePermissions.ApproveItems);
		if (endDate != DateTime.MaxValue)
		{
			SPUser currentUser = Web.CurrentUser;
			AddFileWorkItem(UnpublishWorkItemType, endDate, currentUser, string.Empty);
			return;
		}
		if (item.DoesUserHavePermissions(SPBasePermissions.ManageWeb))
		{
			RemoveExistingWorkItems(UnpublishWorkItemType);
			return;
		}
		Guid siteId = Item.Web.Site.ID;
		Guid webId = Item.Web.ID;
		Guid itemId = Item.UniqueId;
		SPSecurity.RunWithElevatedPrivileges(delegate
		{
			using SPSite sPSite = new SPSite(siteId);
			using SPWeb sPWeb = sPSite.OpenWeb(webId);
			SPFile file = sPWeb.GetFile(itemId);
			file.RemoveExistingWorkItems(UnpublishWorkItemType);
		});
	}

	private Guid AddFileWorkItem(Guid workItemType, DateTime jobDate, SPUser jobUser, string textPayLoad)
	{
		SPWorkItemCollection workItems = null;
		Guid workItemID = Guid.NewGuid();
		SPSecurity.RunWithElevatedPrivileges(delegate
		{
			using SPSite sPSite = new SPSite(Item.Web.Site.ID);
			using SPWeb sPWeb = sPSite.OpenWeb(Item.Web.ID);
			SPFile file = sPWeb.GetFile(Item.UniqueId);
			try
			{
				file.RemoveExistingWorkItems(workItemType);
				workItems = file.GetWorkItems(workItemType);
			}
			catch (SPException)
			{
				throw new SPException(SPResource.GetString("SchedulingNotEnabledError"));
			}
			bool allowUnsafeUpdates = sPWeb.AllowUnsafeUpdates;
			sPWeb.AllowUnsafeUpdates = true;
			workItems.Add(jobDate, workItemID, Guid.Empty, Item.ID, UniqueId, UniqueId, rememberWebId: true, jobUser.ID, null, textPayLoad, inProgress: false);
			sPWeb.AllowUnsafeUpdates = allowUnsafeUpdates;
		});
		return workItemID;
	}

	private SPWorkItemCollection GetWorkItems(Guid workItemType)
	{
		SPList parentList = Item.ParentList;
		SPFileWorkItemHost host = new SPFileWorkItemHost(this, workItemType);
		return new SPWorkItemCollection(host, Web, parentList, workItemType, parentList.ID);
	}

	private void RemoveExistingWorkItems(Guid workItemType)
	{
		SPWorkItemCollection sPWorkItemCollection = null;
		sPWorkItemCollection = GetWorkItems(workItemType);
		if (sPWorkItemCollection.Count > 0)
		{
			for (int num = sPWorkItemCollection.Count - 1; num >= 0; num--)
			{
				sPWorkItemCollection[num].Delete();
			}
		}
	}

	[SuppressPoundPercentUnsafeRef(new string[] { "4bfb69d4-33a9-4a8d-881d-2fdbffbb0634" })]
	private void PublishOrUnPublish(string comment, bool fPublish)
	{
		SPListItem item = Item;
		SPModerationInformation sPModerationInformation = null;
		if (item == null || !item.ParentList.EnableMinorVersions)
		{
			throw new SPException(SPResource.GetString("PublishError"));
		}
		if (CheckOutType == SPCheckOutType.Online)
		{
			throw new SPException(SPResource.GetString("ChangeStateCheckoutError"));
		}
		sPModerationInformation = item.ModerationInformation;
		if (!fPublish && ((sPModerationInformation != null && (sPModerationInformation.Status == SPModerationStatusType.Draft || sPModerationInformation.Status == SPModerationStatusType.Denied)) || (sPModerationInformation == null && MinorVersion != 0)))
		{
			throw new SPException(SPResource.GetString("UnPublishError"));
		}
		try
		{
			Web.Request.PublishFile(Web.Url, Url, comment, fPublish);
		}
		catch (Exception ex)
		{
			throw MakeException(ex);
		}
		finally
		{
			m_iLevel = null;
			DirtyThisFileObject();
		}
	}

	private void ApproveOrDeny(string comment, bool fApprove)
	{
		SPListItem item = Item;
		SPModerationInformation sPModerationInformation = null;
		_ = Web.Request;
		_ = Web.Url;
		if (item != null)
		{
			sPModerationInformation = item.ModerationInformation;
		}
		if (item == null || sPModerationInformation == null)
		{
			throw new SPException(SPResource.GetString("ApproveError"));
		}
		if ((fApprove && sPModerationInformation.Status == SPModerationStatusType.Approved) || (!fApprove && sPModerationInformation.Status == SPModerationStatusType.Denied))
		{
			return;
		}
		if (fApprove)
		{
			sPModerationInformation.Status = SPModerationStatusType.Approved;
		}
		else
		{
			sPModerationInformation.Status = SPModerationStatusType.Denied;
		}
		sPModerationInformation.Comment = comment;
		try
		{
			Item.Update();
		}
		catch (Exception ex)
		{
			throw MakeException(ex);
		}
		finally
		{
			m_iLevel = null;
			DirtyThisFileObject();
		}
	}

	[SuppressPoundPercentUnsafeRef(new string[] { "a1ff5589-a86b-4def-a230-952b687944bd" })]
	private void GetIconUrl()
	{
		string empty = string.Empty;
		try
		{
			empty = ProgID;
		}
		catch (Exception)
		{
			empty = string.Empty;
		}
		m_strIconUrl = SPUtility.MapToIcon(Web, ServerRelativeUrl, (empty != null) ? empty : string.Empty);
	}

	internal static string BuildETag(Guid docId, int docVersion, ETagFlags flags)
	{
		//IL_0010: Unknown result type (might be due to invalid IL or missing references)
		string pbstrEtag = null;
		using SPRequestAny sPRequestAny = SPFarm.RequestAny;
		sPRequestAny.Request.BuildETag(docVersion, docId, flags, out pbstrEtag);
		return pbstrEtag;
	}

	internal static bool CompareETags(string etag1, string etag2, out bool equal)
	{
		return CompareETags(etag1, etag2, strict: false, out equal);
	}

	internal static bool CompareETags(string etag1, string etag2, bool strict, out bool equal)
	{
		if (strict)
		{
			equal = StringComparer.Ordinal.Equals(etag1, etag2);
			return true;
		}
		equal = false;
		try
		{
			Guid pgDocid = Guid.NewGuid();
			Guid pgDocid2 = Guid.NewGuid();
			int plVersion;
			int plVersion2;
			using (SPRequestAny sPRequestAny = SPFarm.RequestAny)
			{
				sPRequestAny.Request.ParseETag(etag1, out plVersion, out pgDocid, out var _);
				sPRequestAny.Request.ParseETag(etag2, out plVersion2, out pgDocid2, out var _);
			}
			equal = plVersion == plVersion2 && pgDocid == pgDocid2;
		}
		catch
		{
			return false;
		}
		return true;
	}

	internal static string GenerateBSNTag(Guid docId, long nextBSN, long timeLastWrittenTicks, bool isDirty)
	{
		return string.Format(CultureInfo.InvariantCulture, "{0},{1},{2},{3}", nextBSN, timeLastWrittenTicks, docId, isDirty ? Guid.NewGuid() : Guid.Empty);
	}

	internal static bool CompareBSNTags(byte partition, string clientBSNTag, string serverBSNTag, out bool incrementallyDifferent)
	{
		ULS.SendTraceTag(22344034u, ULSCat.msoulscat_WSS_Files, ULSTraceLevel.Medium, "Comparing client and server BSN tags: client[{0}], server[{1}].", clientBSNTag, serverBSNTag);
		if (string.Equals(clientBSNTag, serverBSNTag, StringComparison.Ordinal))
		{
			incrementallyDifferent = false;
			return true;
		}
		string[] array = clientBSNTag.Split(',');
		string[] array2 = serverBSNTag.Split(',');
		try
		{
			Guid guid = Guid.Parse(array[2]);
			Guid guid2 = Guid.Parse(array2[2]);
			if (guid != guid2)
			{
				incrementallyDifferent = false;
				return false;
			}
			long num = long.Parse(array[1], CultureInfo.InvariantCulture);
			long num2 = long.Parse(array2[1], CultureInfo.InvariantCulture);
			long num3 = long.Parse(array[0], CultureInfo.InvariantCulture);
			long num4 = long.Parse(array2[0], CultureInfo.InvariantCulture);
			if (num3 > num4)
			{
				incrementallyDifferent = false;
				return false;
			}
			if (num3 < num4)
			{
				if (new DateTime(num) > new DateTime(num2))
				{
					if (partition == PartitionDefinition.Content.SqlId)
					{
						incrementallyDifferent = false;
						return false;
					}
					incrementallyDifferent = true;
					return false;
				}
				incrementallyDifferent = true;
				return false;
			}
			if (num == num2)
			{
				Guid guid3 = Guid.Parse(array[3]);
				Guid guid4 = Guid.Parse(array2[3]);
				if (guid3 != guid4)
				{
					incrementallyDifferent = true;
					return false;
				}
				incrementallyDifferent = true;
				return true;
			}
			if (partition == PartitionDefinition.Content.SqlId)
			{
				incrementallyDifferent = false;
				return false;
			}
			incrementallyDifferent = true;
			return false;
		}
		catch
		{
			incrementallyDifferent = true;
			return false;
		}
	}

	internal string GetNextContentTag(Guid newDocId, string currentContentTag)
	{
		try
		{
			int plContentVersion;
			int plDocVersion;
			Guid pgDocid;
			if (currentContentTag == null)
			{
				plContentVersion = 0;
				plDocVersion = 0;
				pgDocid = newDocId;
			}
			else
			{
				Web.Request.ParseCTag(currentContentTag, out plDocVersion, out plContentVersion, out pgDocid);
			}
			if (Exists)
			{
				pgDocid = UniqueId;
				if (plDocVersion <= 0)
				{
					plDocVersion = DocVersion;
				}
			}
			Web.Request.BuildCTag(plDocVersion + 1, plContentVersion + 1, pgDocid, out var pbstrCTag);
			return pbstrCTag;
		}
		catch (Exception ex)
		{
			ULS.SendTraceTag(1735274867u, ULSCat.msoulscat_WSS_Files, ULSTraceLevel.Medium, "Could not generate next ContentTag from {0}. {1}.", currentContentTag, ex);
			throw;
		}
	}

	internal static bool CompareContentTags(string contentTag1, string contentTag2, bool strictMatch, out int match)
	{
		match = -2;
		int plDocVersion;
		int plContentVersion;
		Guid pgDocid;
		int plDocVersion2;
		int plContentVersion2;
		Guid pgDocid2;
		try
		{
			using SPRequestAny sPRequestAny = SPFarm.RequestAny;
			sPRequestAny.Request.ParseCTag(contentTag1, out plDocVersion, out plContentVersion, out pgDocid);
			sPRequestAny.Request.ParseCTag(contentTag2, out plDocVersion2, out plContentVersion2, out pgDocid2);
		}
		catch (Exception ex)
		{
			ULS.SendTraceTag(1735274868u, ULSCat.msoulscat_WSS_Files, ULSTraceLevel.Medium, "Could not compare ContentTags with strict match={0}, {1} == {2}. {3}.", strictMatch, contentTag1, contentTag2, ex);
			return false;
		}
		if (pgDocid == Guid.Empty || pgDocid2 == Guid.Empty || pgDocid != pgDocid2)
		{
			match = -2;
		}
		else if (strictMatch)
		{
			if (plContentVersion == plContentVersion2 && plDocVersion == plDocVersion2)
			{
				match = 0;
			}
			else if (plContentVersion == plContentVersion2)
			{
				if (plDocVersion < plDocVersion2)
				{
					match = -1;
				}
				else
				{
					match = 1;
				}
			}
			else if (plDocVersion == plDocVersion2)
			{
				if (plContentVersion < plContentVersion2)
				{
					match = -1;
				}
				else
				{
					match = 1;
				}
			}
			else if (plContentVersion < plContentVersion2)
			{
				match = -1;
			}
			else
			{
				match = 1;
			}
		}
		else if (plContentVersion == plContentVersion2)
		{
			match = 0;
		}
		else if (plContentVersion < plContentVersion2)
		{
			match = -1;
		}
		else
		{
			match = 1;
		}
		return true;
	}

	[ClientCallableMethod(OperationType = OperationType.Read)]
	internal static int GetContentVerFromTag(string contentTag)
	{
		int plContentVersion = 0;
		int plDocVersion = 0;
		try
		{
			using SPRequestAny sPRequestAny = SPFarm.RequestAny;
			sPRequestAny.Request.ParseCTag(contentTag, out plDocVersion, out plContentVersion, out var _);
		}
		catch (Exception ex)
		{
			ULS.SendTraceTag(1735274869u, ULSCat.msoulscat_WSS_Files, ULSTraceLevel.Medium, "Could not get ContentVersion from ContentTag {0}. {1}", contentTag, ex);
			plContentVersion = 0;
		}
		return plContentVersion;
	}

	[SubsetCallableExcludeMember(SubsetCallableExcludeMemberType.MarshalByRefObject)]
	public void SaveFileFormatMetaInfoStream(Stream data, int dataOffset, int dataLength, bool failIfExists, string etagMatch)
	{
		SaveFFM(data, dataOffset, dataLength, failIfExists, etagMatch, null);
	}

	[SuppressPoundPercentUnsafeRef(new string[] { "4bfb69d4-33a9-4a8d-881d-2fdbffbb0634" })]
	internal void SaveFFM(Stream data, int dataOffset, int dataLength, bool failIfExists, string etagMatch, string contentTagMatch)
	{
		Guid pgDocid = Guid.Empty;
		int plVersion = -1;
		try
		{
			SPFileLevel level = Level;
			if (etagMatch != null)
			{
				using (SPRequestAny sPRequestAny = SPFarm.RequestAny)
				{
					sPRequestAny.Request.ParseETag(etagMatch, out plVersion, out pgDocid, out var _);
				}
				if (pgDocid != UniqueId)
				{
					throw SPUtility.GetStandardArgumentException("etagMatch");
				}
			}
			else
			{
				pgDocid = UniqueId;
			}
			byte[] array = new byte[dataLength];
			if (data != null)
			{
				if (dataLength != data.Read(array, dataOffset, dataLength))
				{
					throw new IOException();
				}
				if (dataLength > 64320)
				{
					ULS.SendTraceTag(1681419112u, ULSCat.msoulscat_WSS_Files, ULSTraceLevel.Medium, "Saving FFM with size {0} for file {1}.", dataLength, Url);
				}
			}
			else if (dataLength != 0)
			{
				throw SPUtility.GetStandardArgumentException("dataLength");
			}
			using SPSqlCommand sPSqlCommand = SPStoredProceduresContent.proc_SaveFileFormatMetaInfo(Web.Site.ID, pgDocid, (byte)level, (etagMatch == null) ? ((int?)null) : new int?(plVersion), (contentTagMatch == null) ? ((int?)null) : new int?(GetContentVerFromTag(contentTagMatch)), (data == null) ? null : array, dataLength, failIfExists);
			Web.Site.SqlSession.ExecuteNonQuery(sPSqlCommand);
			SPFileFragmentManager.HandleSqlResult(sPSqlCommand.ReturnValue);
		}
		catch (Exception ex)
		{
			throw MakeException(ex);
		}
	}

	[SubsetCallableExcludeMember(SubsetCallableExcludeMemberType.MarshalByRefObject)]
	public Stream OpenFileFormatMetaInfoStream(string etagMatch)
	{
		bool ffmConsistent;
		return OpenFFM(etagMatch, null, out ffmConsistent);
	}

	internal Stream OpenFFM(string etagMatch, string contentTagMatch, out bool ffmConsistent)
	{
		Stream stream = null;
		Guid pgDocid = Guid.Empty;
		int plVersion = -1;
		ffmConsistent = false;
		try
		{
			SPFileLevel level = Level;
			if (etagMatch != null)
			{
				using (SPRequestAny sPRequestAny = SPFarm.RequestAny)
				{
					sPRequestAny.Request.ParseETag(etagMatch, out plVersion, out pgDocid, out var _);
				}
				if (pgDocid != UniqueId)
				{
					throw SPUtility.GetStandardArgumentException("etagMatch");
				}
			}
			else
			{
				pgDocid = UniqueId;
			}
			using SPSqlCommand sPSqlCommand = SPStoredProceduresContent.proc_FetchFileFormatMetaInfo(Web.Site.ID, pgDocid, (byte)level, (etagMatch == null) ? ((int?)null) : new int?(plVersion), (contentTagMatch == null) ? ((int?)null) : new int?(GetContentVerFromTag(contentTagMatch)));
			using (SqlDataReader sqlDataReader = Web.Site.SqlSession.ExecuteReader(sPSqlCommand, CommandBehavior.SequentialAccess))
			{
				if (sqlDataReader.Read())
				{
					if (sqlDataReader.IsDBNull(0))
					{
						stream = null;
					}
					else
					{
						stream = FileStreamFactory.CreateStream(sqlDataReader, 0);
						FileStreamFactory.DiscardBuffer();
					}
					ffmConsistent = sqlDataReader.GetSqlBoolean(1).IsTrue;
				}
			}
			SPFileFragmentManager.HandleSqlResult(sPSqlCommand.ReturnValue);
			return stream;
		}
		catch (Exception ex)
		{
			stream?.Close();
			throw MakeException(ex);
		}
	}

	[SubsetCallableExcludeMember(SubsetCallableExcludeMemberType.UnsupportedSPType)]
	public void DeleteAllPersonalizations(int userId)
	{
		SPLimitedWebPartManager sPLimitedWebPartManager = null;
		try
		{
			sPLimitedWebPartManager = Web.GetLimitedWebPartManager(ServerRelativePath, PersonalizationScope.Shared);
		}
		catch
		{
		}
		sPLimitedWebPartManager?.WebPartManager.ResetAllPersonalizationState(userId);
	}

	[SubsetCallableExcludeMember(SubsetCallableExcludeMemberType.UnsupportedSPType)]
	public void DeleteAllPersonalizationsAllUsers()
	{
		SPLimitedWebPartManager sPLimitedWebPartManager = null;
		try
		{
			sPLimitedWebPartManager = Web.GetLimitedWebPartManager(ServerRelativePath, PersonalizationScope.Shared);
		}
		catch
		{
		}
		sPLimitedWebPartManager?.WebPartManager.ResetAllPersonalizationState();
	}

	[ClientCallableExceptionConstraint(FixedId = "4", ErrorType = typeof(FileNotFoundException), Condition = "New instance of initialstate webpartmanager must exist")]
	[ClientCallableExceptionConstraint(FixedId = "5", ErrorType = typeof(SPException), Condition = "1)Url extension is null\\n2)Url extension is empty\n3)Url extension is not aspx\n4)Url extension is not master or ascx and url extension is not allowmasterpage")]
	[ClientCallableMethod(CacheReturnValue = true, OperationType = OperationType.Read, ClientMethodEndCodeSnippet = "CheckScope({0});")]
	[SubsetCallableExcludeMember(SubsetCallableExcludeMemberType.UnsupportedSPType)]
	[SuppressPoundPercentUnsafeRef(new string[] { "4bfb69d4-33a9-4a8d-881d-2fdbffbb0634" })]
	public SPLimitedWebPartManager GetLimitedWebPartManager(PersonalizationScope scope)
	{
		if (PersonalizationScope.Shared != scope && scope != PersonalizationScope.User)
		{
			throw new ArgumentOutOfRangeException("scope");
		}
		SPResourcePath path = SPUrlUtility.CombineUrl(Web.Path, Path);
		Uri pageUrl = SPResourcePath.ToUri(path);
		return Web.GetLimitedWebPartManagerInternal(pageUrl, (PersonalizationScope.Shared != scope) ? PageView.Personal : PageView.Shared, forRender: false, includeHidden: true);
	}

	[Obsolete("Use SPFile.GetLimitedWebPartManager instead.")]
	public SPWebPartCollection GetWebPartCollection(Storage storage)
	{
		if (ULS.ShouldTrace(ULSCat.msoulscat_WSS_Files, ULSTraceLevel.Verbose))
		{
			ULS.SendTraceTag(926246505u, ULSCat.msoulscat_WSS_Files, ULSTraceLevel.Verbose, "{0}", string.Format(CultureInfo.InvariantCulture, "Obsolete API SPFile.GetWebPartCollection is being called by {0}.\nUse of this API should be eliminated over time to ensure a smooth upgrade to future versions of Microsoft SharePoint Foundation that no longer support this API.", new object[1] { SPUtility.StackTraceString(1) }));
		}
		SPWebPartCollection sPWebPartCollection = null;
		if (Storage.Personal != storage && Storage.Shared != storage)
		{
			throw new ArgumentException(WebPartPageResource.GetString("InvalidStorage"));
		}
		try
		{
			SPLimitedWebPartManager limitedWebPartManager = GetLimitedWebPartManager((Storage.Shared == storage) ? PersonalizationScope.Shared : PersonalizationScope.User);
			return limitedWebPartManager.WebPartManager.SPWebParts;
		}
		catch (FileNotFoundException)
		{
			return null;
		}
	}

	[SuppressPoundPercentUnsafeRef(new string[] { "4bfb69d4-33a9-4a8d-881d-2fdbffbb0634" })]
	public byte[] GetHtmlTranslateCacheItem(string strTranslatedName, int jobType)
	{
		string pbstrReqName = "";
		return (byte[])Web.Request.GetHtmlTrCacheItemIfValid(Web.Url + "/" + Url, strTranslatedName, jobType, out pbstrReqName);
	}

	[SuppressPoundPercentUnsafeRef(new string[] { "4bfb69d4-33a9-4a8d-881d-2fdbffbb0634" })]
	public void SetHtmlTranslateCacheItem(string strTranslatedName, int jobType, bool fMainThicketFile, byte[] rgbFileContents)
	{
		Web.Request.SetHtmlTrCacheItem(Web.Url + "/" + Url, strTranslatedName, jobType, fMainThicketFile, rgbFileContents);
	}

	[SuppressPoundPercentUnsafeRef(new string[] { "4bfb69d4-33a9-4a8d-881d-2fdbffbb0634" })]
	public string GetHtmlTranslateCacheNameFromStsName(int jobType)
	{
		string pbstrReqName = "";
		Web.Request.GetHtmlTrCacheItemIfValid(Web.Url + "/" + Url, null, jobType, out pbstrReqName);
		return pbstrReqName;
	}

	[Obsolete("This member is obsolete - use the specialized Office services for converting documents", false)]
	[SubsetCallableIncludeObsoleteMember]
	public SPFileConversionState GetConversionState(Guid ConverterId, Guid workItemId)
	{
		SPWebApplication webApplication = Web.Site.WebApplication;
		if (!webApplication.DocumentConversionsEnabled)
		{
			return SPFileConversionState.NotAvailable;
		}
		SPDocumentConverter converter = webApplication.DocumentConverters.GetConverter(ConverterId);
		if (converter == null || !converter.SupportsFile(Name))
		{
			return SPFileConversionState.NotAvailable;
		}
		if (GetConvertedFile(ConverterId) != null)
		{
			return SPFileConversionState.Completed;
		}
		SPWorkItemCollection sPWorkItemCollection = null;
		if (workItemId != Guid.Empty)
		{
			sPWorkItemCollection = new SPWorkItemCollection(Web.Site, Web, Item.ParentList, SPWssDocConversionsWIJD.DocConversionsWIType, Guid.Empty);
			SPWorkItem sPWorkItem = sPWorkItemCollection[workItemId];
			try
			{
				if ((sPWorkItem.InternalState & SPWorkItemStatus.Completed) == 0)
				{
					return SPFileConversionState.Pending;
				}
			}
			catch (ArgumentNullException)
			{
			}
		}
		sPWorkItemCollection = new SPWorkItemCollection(Web.Site, Web, Item.ParentList, SPWssDocConversionsWIJD.DocConversionsWIType, Item.ParentList.ID);
		sPWorkItemCollection.DefaultBatchId = UniqueId;
		sPWorkItemCollection.GetAllWorkItems = true;
		foreach (SPWorkItem item in sPWorkItemCollection)
		{
			ExecutingTransformRequest executingTransformRequest = new ExecutingTransformRequest();
			if (executingTransformRequest.FInit(SPDTUtils.DecodeProperties(item.BinaryPayload)) && executingTransformRequest.ConverterId == ConverterId)
			{
				return SPFileConversionState.Pending;
			}
		}
		return SPFileConversionState.Available;
	}

	[Obsolete("This member is obsolete - use the specialized Office services instead", false)]
	[SubsetCallableExcludeMember(SubsetCallableExcludeMemberType.PerSpec)]
	public SPFileConversionResult Convert(Guid ConverterId, string newFileName, string configInfo, string handlerAssembly, string handlerClass, byte priority, string peopleToAlert, bool sendACopy, bool synchronous, out Guid workItemId)
	{
		//IL_008f: Unknown result type (might be due to invalid IL or missing references)
		workItemId = Guid.Empty;
		switch (GetConversionState(ConverterId, Guid.Empty))
		{
		case SPFileConversionState.Pending:
			return SPFileConversionResult.Pending;
		case SPFileConversionState.Completed:
			return SPFileConversionResult.AlreadyCompleted;
		case SPFileConversionState.NotAvailable:
			return SPFileConversionResult.NotAvailable;
		default:
		{
			SPWebApplication webApplication = Web.Site.WebApplication;
			SPDocumentConverter converter = webApplication.DocumentConverters.GetConverter(ConverterId);
			if (IsIRMed)
			{
				if (!Web.Request.FIrmProtectorFor(SPResourcePath.ToStorePath(SPResourcePath.FromDecodedUrl(newFileName + "." + converter.ConvertTo))))
				{
					return SPFileConversionResult.Blocked;
				}
				sendACopy = false;
			}
			ExecutingTransformRequest etr = new ExecutingTransformRequest();
			if (etr.FInit(ConverterId, newFileName, configInfo, peopleToAlert, Web.CurrentUser.LoginName, Web.Site.Url, handlerAssembly, handlerClass, sendACopy, Web.Site.ID, Web.ID, UniqueId))
			{
				if (synchronous)
				{
					SPDocumentTransformDriver sPDocumentTransformDriver = new SPDocumentTransformDriver();
					SPFileConversionResult result = sPDocumentTransformDriver.Transform(webApplication, etr);
					sPDocumentTransformDriver.Dispose();
					return result;
				}
				Guid workItemIdT = Guid.Empty;
				SPSecurity.RunWithElevatedPrivileges(delegate
				{
					SPSite sPSite = null;
					try
					{
						sPSite = new SPSite(etr.SiteUrl);
						workItemIdT = sPSite.AddWorkItem(Guid.NewGuid(), DateTime.UtcNow, SPWssDocConversionsWIJD.DocConversionsWIType, Web.ID, Item.ParentList.ID, Item.ID, fSetWebId: true, Guid.Empty, UniqueId, Web.CurrentUser.ID, etr.ToByteArray(), null, Guid.Empty);
					}
					finally
					{
						sPSite?.Dispose();
					}
				});
				workItemId = workItemIdT;
				if (workItemId != Guid.Empty)
				{
					ULS.PerfmonIncrement(PCID.DocConvQueue_Count, 1L);
					return SPFileConversionResult.Success;
				}
			}
			return SPFileConversionResult.Failure;
		}
		}
	}

	[Obsolete("This member is obsolete.", false)]
	[SubsetCallableIncludeObsoleteMember]
	public SPFile GetConvertedFile(Guid ConverterId)
	{
		foreach (SPFile file in Files)
		{
			if (file.GeneratingConverterId == ConverterId && file.SourceLeafName == Name && file.SourceUIVersion == UIVersion)
			{
				return file;
			}
		}
		return null;
	}

	private void GetDirNameLeafName(out SPResourcePath dirName, out SPResourcePath leafName)
	{
		bool includeQueryString = true;
		SPResourcePath fullOrRelativeUri = SPUtility.ServerRelativeUrlForStore(Web.GetServerRelativeUrlFromUrl(Path, includeQueryString, canonicalizeUrl: false));
		Microsoft.SharePoint.WebPartPages.Utility.SplitUrl(fullOrRelativeUri, out dirName, out leafName);
	}

	private void EnsureUniqueId()
	{
		if (m_uniqueId != Guid.Empty)
		{
			return;
		}
		GetDirNameLeafName(out var dirName, out var leafName);
		SqlParameter DocId;
		using (SPSqlCommand sPSqlCommand = SPStoredProceduresContent.proc_GetDocIdUrl(Web.Site.ID, SPResourcePath.GetDecodedUrlOrDefault(dirName), SPResourcePath.GetDecodedUrlOrDefault(leafName), out DocId))
		{
			Web.Site.SqlSession.ExecuteNonQuery(sPSqlCommand);
			if (sPSqlCommand.ReturnValue == 0 && !(DocId.Value is DBNull))
			{
				m_uniqueId = (Guid)DocId.Value;
			}
		}
		if (!(m_uniqueId == Guid.Empty))
		{
			return;
		}
		throw new FileNotFoundException();
	}

	private void EnsureWebRelativeUrl()
	{
		//IL_0048: Unknown result type (might be due to invalid IL or missing references)
		//IL_0057: Unknown result type (might be due to invalid IL or missing references)
		//IL_005c: Unknown result type (might be due to invalid IL or missing references)
		if (m_strWebRelativeUrl != null)
		{
			return;
		}
		if (!SPFarm.CheckFlag((ServerDebugFlags)2026) && Web.Site.ContentDatabase.SupportsGetSecureUrlForDocId)
		{
			Guid pguidListId;
			int plItemId;
			StorePath pathByUniqueId = Web.Request.GetPathByUniqueId(SPResourcePath.ToStorePath(Web.Path), ref m_uniqueId, out pguidListId, out plItemId);
			if (pathByUniqueId.strPath != null)
			{
				m_strWebRelativeUrl = Web.GetWebRelativeUrlFromUrl(SPResourcePath.Concat(SPResourcePath.DirectorySeparator, SPResourcePath.FromDecodedUrl(pathByUniqueId.strPath)), includeQueryString: true, canonicalizeUrl: false);
			}
			return;
		}
		using (new SPSecurityOnOperationScope(SPSecurity.SPOperationCode.ReadOnlyOpenPermissionCheck, Web))
		{
			using SPSqlCommand sPSqlCommand = SPStoredProceduresContent.proc_GetUrlDocId(Web.Site.ID, Web.ID, m_uniqueId);
			using SqlDataReader sqlDataReader = Web.Site.SqlSession.ExecuteReader(sPSqlCommand);
			if (sqlDataReader.Read())
			{
				string text = sqlDataReader.GetString(0);
				SPResourcePath path = SPResourcePath.FromDecodedUrl(text);
				string path2 = sqlDataReader.GetString(1);
				SPResourcePath sPResourcePath = SPResourcePath.FromDecodedUrl(path2);
				if (text.Length == 0)
				{
					m_strWebRelativeUrl = Web.GetWebRelativeUrlFromUrl(SPResourcePath.Concat(SPResourcePath.DirectorySeparator, sPResourcePath), includeQueryString: true, canonicalizeUrl: false);
				}
				else
				{
					m_strWebRelativeUrl = Web.GetWebRelativeUrlFromUrl(SPResourcePath.Concat(SPResourcePath.DirectorySeparator, path, SPResourcePath.DirectorySeparator, sPResourcePath), includeQueryString: true, canonicalizeUrl: false);
				}
			}
		}
		if (!(m_strWebRelativeUrl == null))
		{
			return;
		}
		throw new FileNotFoundException();
	}

	[Obsolete("SPFile.StorageManagementWebPartPageInformation is expensive; avoid using it.")]
	[SubsetCallableExcludeMember(SubsetCallableExcludeMemberType.PerSpec)]
	public static DataTable StorageManagementWebPartPageInformation(SPSite spSite, Guid DocumentGuid, SPSite.StorageManagementSortedOn soVar, SPSite.StorageManagementSortOrder sordVar, uint nMaxResults)
	{
		DataTable dataTable = null;
		uint num = 0u;
		if (sordVar == SPSite.StorageManagementSortOrder.Increasing)
		{
			num |= 0x10;
		}
		if (soVar == SPSite.StorageManagementSortedOn.Size)
		{
			num |= 2;
			if (spSite == null)
			{
				throw SPUtility.GetStandardArgumentNullException("spSite");
			}
			spSite.RootWeb.Request.GetWebPartPagePersonalizations(spSite.RootWeb.Url, DocumentGuid, num, nMaxResults, out var pvarUsers);
			object[,] objRawData = (object[,])pvarUsers;
			StorageManagementPersonalizationColumns storageManagementPersonalizationColumns = StorageManagementPersonalizationColumns.UserId;
			if (objRawData != null)
			{
				SPUtility.LoadDataTable(storageManagementPersonalizationColumns.GetType(), ref objRawData, out dataTable);
			}
			else
			{
				dataTable = new DataTable();
			}
			return dataTable;
		}
		throw SPUtility.GetStandardArgumentException("soVar");
	}

	internal Exception MakeException(Exception ex, SP2DSafeArrayWriter listRestrictInsertCallback, SP2DSafeArrayWriter listUniqueFieldCallback)
	{
		ULS.SendTraceTag(963473518u, ULSCat.msoulscat_WSS_Files, ULSTraceLevel.High, "File exception: {0}", ex);
		if (ex is SPException { ErrorCode: var errorCode } ex2)
		{
			switch (errorCode)
			{
			case -2130575306:
			{
				SPCheckOutType sPCheckOutType;
				try
				{
					sPCheckOutType = CheckOutType;
				}
				catch (Exception)
				{
					sPCheckOutType = SPCheckOutType.Online;
				}
				return new SPFileCheckOutException(this, ex2.Message, ex2.ErrorCode, (sPCheckOutType == SPCheckOutType.Online) ? SPFileCheckOutExceptionType.OnlineCheckOutExists : SPFileCheckOutExceptionType.OfflineCheckOutExists);
			}
			case -2147024738:
				return new SPFileCheckOutException(this, ex2.Message, ex2.ErrorCode, SPFileCheckOutExceptionType.NoCheckOutExists);
			case -2147018887:
				return new SPFileLockException(this, SPFileLockException.GetFileLockString(this, SPFileLockExceptionType.ExclusiveLockExists), ex2.ErrorCode, SPFileLockExceptionType.ExclusiveLockExists);
			case -2147018894:
				return new SPFileLockException(this, SPFileLockException.GetFileLockString(this, SPFileLockExceptionType.SharedLockExists), ex2.ErrorCode, SPFileLockExceptionType.SharedLockExists);
			case -2147023436:
				return new SPFileLockException(this, ex2.Message, ex2.ErrorCode, SPFileLockExceptionType.BadLockArguments);
			case -2147024729:
				return new SPFileLockException(this, ex2.Message, ex2.ErrorCode, SPFileLockExceptionType.NoLockExists);
			case -2130575169:
			{
				SPDuplicateValuesFoundException.SPUniqueFieldsInformation sPUniqueFieldsInformation = null;
				if (listUniqueFieldCallback != null)
				{
					sPUniqueFieldsInformation = SPDuplicateValuesFoundException.SPUniqueFieldsInformation.DeserializeFromSafeArray(ParentFolder.ParentList, listUniqueFieldCallback.DataArray);
				}
				else
				{
					sPUniqueFieldsInformation = new SPDuplicateValuesFoundException.SPUniqueFieldsInformation();
					sPUniqueFieldsInformation.ErrorMessage = SPResource.GetString("HasDuplicatesExceptionGenericErrorMessage");
				}
				return new SPDuplicateValuesFoundException(ex2.ErrorCode, sPUniqueFieldsInformation);
			}
			case -2130575159:
			{
				SPInvalidLookupValuesException.SPInvalidLookupFieldsInformation sPInvalidLookupFieldsInformation = null;
				if (listRestrictInsertCallback != null)
				{
					sPInvalidLookupFieldsInformation = SPInvalidLookupValuesException.SPInvalidLookupFieldsInformation.DeserializeFromSafeArray(ParentFolder.ParentList, listRestrictInsertCallback.DataArray);
				}
				else
				{
					sPInvalidLookupFieldsInformation = new SPInvalidLookupValuesException.SPInvalidLookupFieldsInformation();
					sPInvalidLookupFieldsInformation.ErrorMessage = SPResource.GetString("HasInvalidLookupValuesExceptionGenericErrorMessage");
				}
				return new SPInvalidLookupValuesException(ex2.ErrorCode, sPInvalidLookupFieldsInformation);
			}
			}
		}
		return ex;
	}

	internal Exception MakeException(Exception ex)
	{
		return MakeException(ex, null, null);
	}

	internal bool FCoauthTransitionsDisabled()
	{
		SPWebApplication webApplication = Web.Site.WebApplication;
		bool result = false;
		if (Web.Site.WebApplication.Properties.ContainsKey("DisableCoauthTransitions"))
		{
			try
			{
				result = System.Convert.ToBoolean(webApplication.Properties["DisableCoauthTransitions"], CultureInfo.InvariantCulture);
			}
			catch (InvalidCastException)
			{
			}
			catch (FormatException)
			{
			}
			catch (ArgumentException)
			{
			}
		}
		return result;
	}

	[SubsetCallableExcludeMember(SubsetCallableExcludeMemberType.UnsupportedSPType)]
	SharingLinkInfo ISPShareableByLinkObject.ShareByLink(SPShareSettings settings)
	{
		return SPShareByLinkImplementation.ShareByLink(this, settings);
	}

	[SubsetCallableExcludeMember(SubsetCallableExcludeMemberType.UnsupportedSPType)]
	string ISPShareableByLinkObject.ShareByLink(bool bReadWrite, SPShareByLinkHelper.SharingType type, DateTime? expiration, out SharingLinkInfo sharingLinkInfo)
	{
		return SPShareByLinkImplementation.ShareByLink(this, bReadWrite, type, expiration, out sharingLinkInfo);
	}

	[ClientCallableMethod(OperationType = OperationType.Read)]
	public string GetPreAuthorizedAccessUrl(int expirationHours)
	{
		return SPShareByLinkImplementation.GetPreAuthorizedAccessUrl(this, new TimeSpan(expirationHours, 0, 0));
	}

	[SubsetCallableExcludeMember(SubsetCallableExcludeMemberType.UnsupportedSPType)]
	void ISPShareableByLinkObject.UnshareLink(SharingLinkKind kind, Guid? shareId, SPShareByLinkHelper.ShareByLinkOptions options)
	{
		SPShareByLinkImplementation.UnshareLink(this, kind, shareId, options);
	}

	[SubsetCallableExcludeMember(SubsetCallableExcludeMemberType.UnsupportedSPType)]
	void ISPShareableByLinkObject.UnshareLink(bool bReadWrite, SPShareByLinkHelper.SharingType type, SPShareByLinkHelper.ShareByLinkOptions options)
	{
		SPShareByLinkImplementation.UnshareLink(this, bReadWrite, type, options);
	}

	[SubsetCallableExcludeMember(SubsetCallableExcludeMemberType.UnsupportedSPType)]
	string ISPShareableByLinkObject.GetSharingLink(bool bReadWrite, SPShareByLinkHelper.SharingType type, SPRoleAssignmentCollection roleAssignments, out SharingLinkInfo sharingLinkInfo)
	{
		return SPShareByLinkImplementation.GetSharingLink(this, bReadWrite, type, roleAssignments, out sharingLinkInfo);
	}

	[SubsetCallableExcludeMember(SubsetCallableExcludeMemberType.UnsupportedSPType)]
	SharingLinkInfo ISPShareableByLinkObject.GetSharingLink(SharingLinkKind kind, Guid? shareId, SPRoleAssignmentCollection roleAssignments)
	{
		return SPShareByLinkImplementation.GetSharingLink(this, kind, shareId, roleAssignments);
	}

	[SubsetCallableExcludeMember(SubsetCallableExcludeMemberType.UnsupportedSPType)]
	bool ISPShareableByLinkObject.CanManageSharingLink(bool bReadWrite)
	{
		bool flag = SPShareByLinkImplementation.CanManageSharingLink(this, bReadWrite, SPShareByLinkHelper.SharingType.Default);
		if (flag && IsCheckedOutAndNeverCheckInBefore())
		{
			return false;
		}
		return flag;
	}

	[SubsetCallableExcludeMember(SubsetCallableExcludeMemberType.UnsupportedSPType)]
	bool ISPShareableByLinkObject.CanManageSharingLink(bool bReadWrite, SPShareByLinkHelper.SharingType type)
	{
		bool flag = SPShareByLinkImplementation.CanManageSharingLink(this, bReadWrite, type);
		if (flag && IsCheckedOutAndNeverCheckInBefore())
		{
			return false;
		}
		return flag;
	}

	[SubsetCallableExcludeMember(SubsetCallableExcludeMemberType.UnsupportedSPType)]
	bool ISPShareableByLinkObject.CanManageSharingLink(bool allowEditing, bool allowAnonymousAccess, bool allowExternalUserAccess, bool peopleSharingLink)
	{
		ShareByLinkFailureReason failureReason;
		bool flag = SPShareByLinkImplementation.CanManageSharingLink(this, allowEditing, allowAnonymousAccess, allowExternalUserAccess, peopleSharingLink, out failureReason);
		if (flag && IsCheckedOutAndNeverCheckInBefore())
		{
			return false;
		}
		return flag;
	}

	[SubsetCallableExcludeMember(SubsetCallableExcludeMemberType.UnsupportedSPType)]
	bool ISPShareableByLinkObject.CanGetSharingLink(bool bReadWrite)
	{
		return SPShareByLinkImplementation.CanGetSharingLink(this, bReadWrite, SPShareByLinkHelper.SharingType.Default);
	}

	[SubsetCallableExcludeMember(SubsetCallableExcludeMemberType.UnsupportedSPType)]
	bool ISPShareableByLinkObject.CanGetSharingLink(bool bReadWrite, SPShareByLinkHelper.SharingType type)
	{
		return SPShareByLinkImplementation.CanGetSharingLink(this, bReadWrite, type);
	}

	[SubsetCallableExcludeMember(SubsetCallableExcludeMemberType.UnsupportedSPType)]
	bool ISPShareableByLinkObject.CanGetSharingLink(bool allowEditing, bool allowAnonymousAccess, bool allowExternalUserAccess, bool peopleSharingLink)
	{
		ShareByLinkFailureReason failureReason;
		return SPShareByLinkImplementation.CanGetSharingLink(this, allowEditing, allowAnonymousAccess, allowExternalUserAccess, peopleSharingLink, out failureReason);
	}

	[ClientCallableMethod(OperationType = OperationType.Read)]
	[PoundPercentUnsafe("Use GetImagePreviewUri instead", "2006b4eb-b236-46ef-9192-73109eb623d8")]
	internal string GetImagePreviewUrl(int width, int height, string clientType)
	{
		StringBuilder stringBuilder = new StringBuilder(SPUtility.DetermineLayoutsUrl(Web, HttpContext.Current, includeLCID: false, doNotInitWeb: true));
		stringBuilder.Append("getpreview.ashx");
		stringBuilder.AppendFormat("?path={0}", ServerRelativeUrl);
		stringBuilder.AppendFormat("&resolution={0}", PreviewStreamConstants.GetBestResolution(width, height));
		if (!string.IsNullOrEmpty(clientType))
		{
			stringBuilder.AppendFormat("&clienttype={0}", clientType);
		}
		return stringBuilder.ToString();
	}

	[ClientCallableMethod(OperationType = OperationType.Read)]
	internal Uri GetImagePreviewUri(int width, int height, string clientType)
	{
		string uri = SPUtility.DetermineLayoutsUrl(Web, HttpContext.Current, includeLCID: false, doNotInitWeb: true) + "getpreview.ashx";
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.AppendFormat("path={0}", SPHttpUtility.UrlPathEncodeEx(ServerRelativePath));
		stringBuilder.AppendFormat("&resolution={0}", PreviewStreamConstants.GetBestResolution(width, height));
		if (!string.IsNullOrEmpty(clientType))
		{
			stringBuilder.AppendFormat("&clienttype={0}", clientType);
		}
		UriBuilder uriBuilder = new UriBuilder(uri);
		uriBuilder.Query = stringBuilder.ToString();
		return uriBuilder.Uri;
	}

	private bool IsCheckedOutAndNeverCheckInBefore()
	{
		if (CheckOutType != SPCheckOutType.None)
		{
			return DocVersion == 1;
		}
		return false;
	}

	[SubsetCallableExcludeMember(SubsetCallableExcludeMemberType.DebugOnly)]
	[SuppressPoundPercentUnsafeRef(new string[] { "4bfb69d4-33a9-4a8d-881d-2fdbffbb0634" })]
	internal void UndirtyStream(SPFileStreamManager spfm)
	{
		try
		{
			Web.Request.UndirtyFile(Web.Url, Url, spfm, (byte)Level);
		}
		catch (Exception ex)
		{
			throw MakeException(ex);
		}
		finally
		{
			Dirty();
		}
	}

	[SubsetCallableExcludeMember(SubsetCallableExcludeMemberType.PerSpec)]
	public string GetWOPILegacySupportUrl(SPWOPIFrameAction action)
	{
		return SPWOPIHost.GetWOPIRestrictedTargetUrl(this, action);
	}

	[SubsetCallableExcludeMember(SubsetCallableExcludeMemberType.PerSpec)]
	public Stream OpenAlternateStream(string streamType)
	{
		SPFileAlternateStreamStore sPFileAlternateStreamStore = SPFileAlternateStreamStore.Create(this);
		return sPFileAlternateStreamStore.OpenAlternateStream(streamType, 0u, forceGetStream: false, throwOnWriteStreamFails: false);
	}

	[SubsetCallableExcludeMember(SubsetCallableExcludeMemberType.DebugOnly)]
	internal Stream GetStream(string streamPath)
	{
		StreamPath streamPath2 = ((streamPath != null) ? new StreamPath(streamPath) : StreamPath.Content);
		if (streamPath2.IsUnder(StreamPath.Content))
		{
			return OpenBinaryStream();
		}
		return SPBITSSession.GetStream(this, null, streamPath2, retryTransientFailures: true);
	}

	[SubsetCallableExcludeMember(SubsetCallableExcludeMemberType.DebugOnly)]
	internal void SetStream(string streamPath, Stream streamData, SPFileSaveBinaryParameters saveBinaryParams)
	{
		StreamPath streamPath2 = ((streamPath != null) ? new StreamPath(streamPath) : StreamPath.Content);
		SPBITSSession.SetStream(this, null, streamPath2, streamData, saveBinaryParams, retryTransientFailures: true);
	}

	[SubsetCallableExcludeMember(SubsetCallableExcludeMemberType.DebugOnly)]
	internal void SetStream(string streamPath, Stream streamData, SPFileSaveBinaryParameters saveBinaryParams, SPStreamAccessHints streamAccessHints)
	{
		StreamPath streamPath2 = ((streamPath != null) ? new StreamPath(streamPath) : StreamPath.Content);
		StreamAccessHints streamAccessHints2 = streamAccessHints?.ToCobaltStreamAccessHints();
		SPBITSSession.SetStream(this, null, streamPath2, streamData, saveBinaryParams, retryTransientFailures: true, isDiffGram: false, streamAccessHints2);
	}

	[SubsetCallableExcludeMember(SubsetCallableExcludeMemberType.DebugOnly)]
	internal CobaltStorage GetCobaltStorage()
	{
		if (SPBITSSession.IsParallelFileUploadEnabled)
		{
			if (_hostFile == null)
			{
				_hostFile = new SPHostFile(this);
			}
			return new CobaltStorageOnHostFile(_hostFile);
		}
		SPHostFile hostFile = new SPHostFile(this);
		return new CobaltStorageOnHostFile(hostFile);
	}

	internal void WaitForPendingUpdatesToFinish()
	{
		if (_hostFile != null)
		{
			_hostFile.WaitForPendingUpdatesToFinish();
		}
	}

	[SubsetCallableExcludeMember(SubsetCallableExcludeMemberType.DebugOnly)]
	internal Stream GetStream(SPFileLevel? levelOverride, string scope, Guid streamIdGuid, uint streamIdInt)
	{
		SPUnifiedAppsSSRFetchQosEvent sPUnifiedAppsSSRFetchQosEvent = null;
		if (SPUnifiedAppsDistributedCacheUtils.ShouldLookupCacheSSRForUnifiedApps(streamIdGuid))
		{
			Stream stream = null;
			stream = SPUnifiedAppsDistributedCacheUtils.GetSSRForUnifiedAppsFromCache(this, streamIdGuid);
			sPUnifiedAppsSSRFetchQosEvent = new SPUnifiedAppsSSRFetchQosEvent(SPFeatureId.UnifiedApp_SPUnifiedAppsWACfetchSSRStatus);
			sPUnifiedAppsSSRFetchQosEvent.UlsPrefetchCorrelationId = SPUnifiedAppsDistributedCacheUtils.GetPrefetchAndCacheSSRCorrelationId();
			sPUnifiedAppsSSRFetchQosEvent.DocId = UniqueId.ToString();
			sPUnifiedAppsSSRFetchQosEvent.DocExt = System.IO.Path.GetExtension(Name);
			sPUnifiedAppsSSRFetchQosEvent.DocLevel = Level.ToString();
			_ = TimeCreated;
			sPUnifiedAppsSSRFetchQosEvent.DocCreatedTimeUTC = TimeCreated.ToString("o", CultureInfo.InvariantCulture);
			_ = TimeLastModified;
			sPUnifiedAppsSSRFetchQosEvent.DocLastModifiedTimeUTC = TimeLastModified.ToString("o", CultureInfo.InvariantCulture);
			if (stream != null)
			{
				SPUnifiedAppsDistributedCacheUtils.AddWopiDiagnosticsData("SSRCacheHitStatus", "SSRFoundInCache");
				uint tagID = TaggingUtilities.ReserveTag(24417059u);
				ULS.SendTraceTag(tagID, ULSCat.msoulscat_WSS_Files, ULSTraceLevel.Medium, "Stream is present in cache. (prefetchAndCacheSSRCorrelationId = {0}), (DocCreatedTime = {1}), (DocLastModified = {2}), (DocLevel = {3}) (DocId = {4}), (DocExtn = {5})", SPUnifiedAppsDistributedCacheUtils.GetPrefetchAndCacheSSRCorrelationId(), TimeCreated, TimeLastModified, Level, UniqueId, System.IO.Path.GetExtension(Name));
				sPUnifiedAppsSSRFetchQosEvent.StreamSizeInBytes = stream.Length;
				sPUnifiedAppsSSRFetchQosEvent.Status = "WACfetchSSRFoundInCache";
				SPLogger.LogEvent(sPUnifiedAppsSSRFetchQosEvent, SPLogLevel.Information, "GetStream", "d:\\dbs\\el\\zlt\\dev\\sts\\stsom\\Core\\spfile.cs", 12318);
				return stream;
			}
			Stream stream2 = SPBITSSession.GetStream(this, levelOverride, new StreamPath(scope + new ExtendedGuid(streamIdGuid, streamIdInt).ToString()), retryTransientFailures: true);
			if (stream2 != null && stream2.Length > 0)
			{
				SPUnifiedAppsDistributedCacheUtils.AddWopiDiagnosticsData("SSRCacheHitStatus", "SSRFoundInStoreButNotInCache");
				uint tagID2 = TaggingUtilities.ReserveTag(24417088u);
				ULS.SendTraceTag(tagID2, ULSCat.msoulscat_WSS_Files, ULSTraceLevel.Medium, "Stream is missing from cache, but present in store, stream length in bytes {0}, (prefetchAndCacheSSRCorrelationId = {1}), (DocCreatedTime = {2}), (DocLastModified = {3}), (DocLevel = {4}) (DocId = {5}), (DocExtn = {6})", stream2.Length, SPUnifiedAppsDistributedCacheUtils.GetPrefetchAndCacheSSRCorrelationId(), TimeCreated, TimeLastModified, Level, UniqueId, System.IO.Path.GetExtension(Name));
				sPUnifiedAppsSSRFetchQosEvent.StreamSizeInBytes = stream2.Length;
				sPUnifiedAppsSSRFetchQosEvent.Status = "WACfetchSSRFoundInStore";
			}
			else
			{
				SPUnifiedAppsDistributedCacheUtils.AddWopiDiagnosticsData("SSRCacheHitStatus", "SSRNotFoundInStoreAndCache");
				uint tagID3 = TaggingUtilities.ReserveTag(24417089u);
				ULS.SendTraceTag(tagID3, ULSCat.msoulscat_WSS_Files, ULSTraceLevel.Medium, "Stream is missing from both cache and store!(prefetchAndCacheSSRCorrelationId = {0}), (DocCreatedTime = {1}), (DocLastModified = {2}), (DocLevel = {3}), (DocId = {4}), (DocExtn = {5})", SPUnifiedAppsDistributedCacheUtils.GetPrefetchAndCacheSSRCorrelationId(), TimeCreated, TimeLastModified, Level, UniqueId, System.IO.Path.GetExtension(Name));
				sPUnifiedAppsSSRFetchQosEvent.Status = "WACfetchSSRNotFound";
			}
			SPLogger.LogEvent(sPUnifiedAppsSSRFetchQosEvent, SPLogLevel.Information, "GetStream", "d:\\dbs\\el\\zlt\\dev\\sts\\stsom\\Core\\spfile.cs", 12366);
			return stream2;
		}
		return SPBITSSession.GetStream(this, levelOverride, new StreamPath(scope + new ExtendedGuid(streamIdGuid, streamIdInt).ToString()), retryTransientFailures: true);
	}

	[SubsetCallableExcludeMember(SubsetCallableExcludeMemberType.DebugOnly)]
	internal void SetStream(SPFileLevel? levelOverride, string scope, Guid streamIdGuid, uint streamIdInt, Stream streamData, SPFileSaveBinaryParameters saveBinaryParams)
	{
		StreamAccessHints streamAccessHints = null;
		bool flag = false;
		flag = ((!SPUnifiedAppsDistributedCacheUtils.MakePrefetchCapableForAllDocTypes) ? SPConstants.StreamIdGuidForWordSSR.Equals(streamIdGuid) : SPUnifiedAppsDistributedCacheUtils.IsPrefetchSupportedStreamGuid(streamIdGuid));
		streamAccessHints = ((!flag) ? new StreamAccessHints(StreamUpdateMode.Never, StreamReadMode.Sequential) : new StreamAccessHints(StreamUpdateMode.Never, StreamReadMode.Sequential, 0u));
		StreamPath streamPath = new StreamPath(scope + new ExtendedGuid(streamIdGuid, streamIdInt).ToString());
		StreamAccessHints streamAccessHints2 = streamAccessHints;
		SPBITSSession.SetStream(this, levelOverride, streamPath, streamData, saveBinaryParams, retryTransientFailures: true, isDiffGram: false, streamAccessHints2);
	}

	[SubsetCallableExcludeMember(SubsetCallableExcludeMemberType.DebugOnly)]
	internal void SetStream(SPFileLevel? levelOverride, string scope, Guid streamIdGuid, uint streamIdInt, Stream streamData, SPFileSaveBinaryParameters saveBinaryParams, SPStreamAccessHints streamAccessHints)
	{
		StreamPath streamPath = new StreamPath(scope + new ExtendedGuid(streamIdGuid, streamIdInt).ToString());
		StreamAccessHints streamAccessHints2 = streamAccessHints?.ToCobaltStreamAccessHints();
		SPBITSSession.SetStream(this, levelOverride, streamPath, streamData, saveBinaryParams, retryTransientFailures: true, isDiffGram: false, streamAccessHints2);
	}

	[SubsetCallableExcludeMember(SubsetCallableExcludeMemberType.DebugOnly)]
	internal void RemoveStreams(SPFileLevel? levelOverride, string scope)
	{
		SPBITSSession.RemoveStreams(this, levelOverride, scope, retryTransientFailures: true);
	}

	[SubsetCallableExcludeMember(SubsetCallableExcludeMemberType.DebugOnly)]
	internal void SetStreams(SPFileLevel? levelOverride, string scope, IEnumerable<Tuple<Guid, uint, Stream>> streamsToSet, SPFileSaveBinaryParameters saveBinaryParams)
	{
		SPBITSSession.SetStreams(this, levelOverride, streamsToSet.Select((Tuple<Guid, uint, Stream> tuple) => new Tuple<StreamPath, Stream, bool, StreamAccessHints>(new StreamPath(scope + new ExtendedGuid(tuple.Item1, tuple.Item2).ToString()), tuple.Item3, item3: false, null)).ToList(), saveBinaryParams, retryTransientFailures: true);
	}

	[SubsetCallableExcludeMember(SubsetCallableExcludeMemberType.DebugOnly)]
	internal void SetStreams(SPFileLevel? levelOverride, string scope, IEnumerable<Tuple<Guid, uint, Stream, SPStreamAccessHints>> streamsToSet, SPFileSaveBinaryParameters saveBinaryParams)
	{
		SPBITSSession.SetStreams(this, levelOverride, streamsToSet.Select((Tuple<Guid, uint, Stream, SPStreamAccessHints> tuple) => new Tuple<StreamPath, Stream, bool, StreamAccessHints>(new StreamPath(scope + new ExtendedGuid(tuple.Item1, tuple.Item2).ToString()), tuple.Item3, item3: false, (tuple.Item4 != null) ? tuple.Item4.ToCobaltStreamAccessHints() : null)).ToList(), saveBinaryParams, retryTransientFailures: true);
	}

	[SubsetCallableExcludeMember(SubsetCallableExcludeMemberType.DebugOnly)]
	internal IList<Tuple<Guid, uint>> EnumerateStreams(SPFileLevel? levelOverride, string scope)
	{
		if (scope.Equals("preview/"))
		{
			scope = "/preview/";
		}
		return (from locator in SPBITSSession.EnumerateStreams(this, levelOverride, scope, retryTransientFailures: true)
			select new Tuple<Guid, uint>(locator.StreamId.AsExtendedGuid.Guid, locator.StreamId.AsExtendedGuid.Integer)).ToArray();
	}

	[ClientCallableMethod(ResourceUsageHints = ResourceUsageHints.LongOperation)]
	internal long StartUpload(Guid uploadId, Stream stream)
	{
		if (RequiresCheckout)
		{
			SPUser currentUser = Web.CurrentUser;
			SPUser checkedOutByUser = CheckedOutByUser;
			if (checkedOutByUser == null || checkedOutByUser.ID != currentUser.ID)
			{
				CheckOut();
				ULS.SendTraceTag(5825670u, ULSCat.msoulscat_WSS_Files, ULSTraceLevel.Medium, "CheckOut file for chunk file upload. uploadId: {0}", uploadId);
			}
		}
		SkipIrmChecks = ShouldEnableIrmUpload;
		SPBITSSession.Create(this, uploadId);
		LargeFileUploadCallEvent largeFileUploadCallEvent = new LargeFileUploadCallEvent("StartUpload", uploadId, 0L, 0L);
		long result = 0L;
		if (stream != null)
		{
			largeFileUploadCallEvent.Length = stream.Length;
			result = SPBITSSession.AddFragment(this, uploadId, 0L, stream.Length, stream);
		}
		largeFileUploadCallEvent.WriteLog();
		return result;
	}

	[ClientCallableMethod(ResourceUsageHints = ResourceUsageHints.LongOperation)]
	[SubsetCallableExcludeMember(SubsetCallableExcludeMemberType.DebugOnly)]
	public SPFile StartUploadFile(Guid uploadId, Stream stream)
	{
		StartUpload(uploadId, stream);
		return this;
	}

	[ClientCallableMethod(ResourceUsageHints = ResourceUsageHints.LongOperation)]
	internal long ContinueUpload(Guid uploadId, long fileOffset, Stream stream)
	{
		return ContinueUploadEx(uploadId, fileOffset, stream, 0uL);
	}

	internal long ContinueUploadEx(Guid uploadId, long fileOffset, Stream stream, ulong expectedFinalFileLength)
	{
		if (stream == null)
		{
			throw new ArgumentNullException("stream");
		}
		SkipIrmChecks = ShouldEnableIrmUpload;
		LargeFileUploadCallEvent largeFileUploadCallEvent = new LargeFileUploadCallEvent("ContinueUpload", uploadId, fileOffset, stream.Length);
		largeFileUploadCallEvent.WriteLog();
		return SPBITSSession.AddFragment(this, uploadId, fileOffset, stream.Length, stream, (expectedFinalFileLength != 0) ? new ulong?(expectedFinalFileLength) : ((ulong?)null));
	}

	[ClientCallableMethod(ResourceUsageHints = ResourceUsageHints.LongOperation)]
	internal SPFile FinishUpload(Guid uploadId, long fileOffset, Stream stream)
	{
		if (stream == null)
		{
			throw new ArgumentNullException("stream");
		}
		SkipIrmChecks = ShouldEnableIrmUpload;
		string text = uploadId.ToString();
		LargeFileUploadCallEvent largeFileUploadCallEvent = new LargeFileUploadCallEvent("FinishUpload", uploadId, fileOffset, stream.Length);
		largeFileUploadCallEvent.WriteLog();
		try
		{
			Hashtable hashtable = new Hashtable();
			hashtable["vti_lastbitssessionid"] = text;
			long value = fileOffset + stream.Length;
			SPBITSSession.AddFragment(this, uploadId, fileOffset, stream.Length, stream, (ulong)value);
			object o = null;
			SPUtility.UpdateArrayFromHashtable(ref o, hashtable);
			SPFileSaveBinaryParameters sPFileSaveBinaryParameters = new SPFileSaveBinaryParameters();
			sPFileSaveBinaryParameters.ETagMatch = ETag;
			sPFileSaveBinaryParameters.Properties = o;
			sPFileSaveBinaryParameters.LockIdMatch = text;
			sPFileSaveBinaryParameters.BITSSessionId = uploadId;
			sPFileSaveBinaryParameters.PersistBITSStreamInfo = true;
			SPFileSaveBinaryParameters sPFileSaveBinaryParameters2 = sPFileSaveBinaryParameters;
			if (!SPKillSwitch.IsActivated(checkRequiredFieldsKillSwitch, "10/30/2017", "set the check required fields parameter correctly based on doc library and upload state") && CheckOutType == SPCheckOutType.None)
			{
				sPFileSaveBinaryParameters2.CheckRequiredFields = false;
			}
			SPBITSSession.CloseAndCommit(this, uploadId, value, sPFileSaveBinaryParameters2);
			return this;
		}
		catch (SPException)
		{
			SPFileBITSStreamInfo lastBITSCommit = LastBITSCommit;
			if (lastBITSCommit != null)
			{
				if (lastBITSCommit.BITSSessionID == uploadId)
				{
					ULS.SendTraceTag(9188450u, ULSCat.msoulscat_WSS_Files, ULSTraceLevel.Medium, "SPFile::FinishUpload stmInfo.BITSSessionID matches uploadId {0}. Return success.", uploadId);
					return this;
				}
				ULS.SendTraceTag(9188451u, ULSCat.msoulscat_WSS_Files, ULSTraceLevel.High, "SPFile::FinishUpload stmInfo.BITSSessionID {0} does not match uploadId {1}", lastBITSCommit.BITSSessionID, uploadId);
			}
			throw;
		}
	}

	[ClientCallableMethod]
	internal void CancelUpload(Guid uploadId)
	{
		SkipIrmChecks = ShouldEnableIrmUpload;
		LargeFileUploadCallEvent largeFileUploadCallEvent = new LargeFileUploadCallEvent("CancelUpload", uploadId, 0L, 0L);
		largeFileUploadCallEvent.WriteLog();
		SPBITSSession.Cancel(this, uploadId);
	}

	[ClientCallableMethod(OperationType = OperationType.Read)]
	internal SPBITSSession.UploadStatus GetUploadStatus(Guid uploadId)
	{
		SkipIrmChecks = ShouldEnableIrmUpload;
		LargeFileUploadCallEvent largeFileUploadCallEvent = new LargeFileUploadCallEvent("GetUploadStatus", uploadId, 0L, 0L);
		largeFileUploadCallEvent.WriteLog();
		return SPBITSSession.GetStatus(this, uploadId);
	}

	internal void VirusScan()
	{
		SPFileSlim doc = new SPFileSlim(Web.Site.ContentDatabase.Name, SiteId, UniqueId, ServerRelativeUrl, Level, 0);
		SPAntivirusScanningChangeJob.Process(doc, "On-DemandVirusScan");
		DirtyThisFileObject();
	}

	internal static void WriteSyncAuditLog(SPFile spFile, SharePointAuditOperation fileActivity, Guid machineId, Guid domainGuid, long bytesCommitted = 0L)
	{
		WriteFileActivityLog(spFile, fileActivity, null, null, null, machineId, domainGuid, includeVirusDetails: false, null, null, bytesCommitted);
	}

	internal static void WriteFileActivityLogWithLabel(SPFile spFile, SharePointAuditOperation fileActivity, SPResourcePath relativePath, string sourceLabel, string dstLabel)
	{
		WriteFileActivityLog(spFile, fileActivity, SPResourcePath.GetDecodedUrlOrDefault(relativePath), null, null, default(Guid), default(Guid), includeVirusDetails: false, sourceLabel, dstLabel, 0L);
	}

	internal static void WriteFileActivityLog(SPFile spFile, SharePointAuditOperation fileActivity, SPResourcePath relativePath, string userSharedWith = null, string sharingType = null, Guid machineId = default(Guid), Guid domainGuid = default(Guid), bool includeVirusDetails = false, long bytesCommitted = 0L)
	{
		WriteFileActivityLog(spFile, fileActivity, SPResourcePath.GetDecodedUrlOrDefault(relativePath), userSharedWith, sharingType, machineId, domainGuid, includeVirusDetails, null, null, bytesCommitted);
	}

	[SuppressPoundPercentUnsafeRef(new string[] { "4bfb69d4-33a9-4a8d-881d-2fdbffbb0634", "84b03d49-433e-4675-8c81-45bd5395adc9" })]
	internal static void WriteFileActivityLog(SPFile spFile, SharePointAuditOperation fileActivity, string dstUrl, string userSharedWith = null, string sharingType = null, Guid machineId = default(Guid), Guid domainGuid = default(Guid), bool includeVirusDetails = false, string sourceLabel = null, string dstLabel = null, long bytesCommitted = 0L)
	{
		if (spFile == null)
		{
			return;
		}
		try
		{
			if (!SPAuditLog.ShouldSuppressActivityLoggingForObject(spFile.FullUrl, fileActivity))
			{
				if ((fileActivity == SharePointAuditOperation.FileAccessed || fileActivity == SharePointAuditOperation.FileDownloaded || fileActivity == SharePointAuditOperation.FileSyncDownloadedFull || fileActivity == SharePointAuditOperation.FileSyncDownloadedPartial) && !spFile.Exists)
				{
					ULS.SendTraceTag(19212416u, ULSCat.msoulscat_WSS_UnifiedAudit, ULSTraceLevel.Medium, "Skipping audit of a requested read for a file that doesn't exist or for which the user lacks access.");
				}
				else if ((fileActivity == SharePointAuditOperation.FileCheckOutDiscarded || fileActivity == SharePointAuditOperation.FileCopied || fileActivity == SharePointAuditOperation.FileDeleted || fileActivity == SharePointAuditOperation.FileMoved || fileActivity == SharePointAuditOperation.FileRenamed) && !spFile.CheckExists())
				{
					ULS.SendTraceTag(19212417u, ULSCat.msoulscat_WSS_UnifiedAudit, ULSTraceLevel.Medium, "Skipping audit of a requested non-create write for a file that doesn't exist or for which the user lacks access, i.e. this op didn't happen.");
				}
				else
				{
					WriteFileActivityLog(spFile.Web, spFile.CheckExists() ? spFile.UniqueId : spFile.NewDocId, spFile.DocumentLibraryId, spFile.Name, SPFileSystemObjectType.File, dstUrl, (spFile.ParentFolder != null) ? spFile.ParentFolder.Url : string.Empty, (spFile.Web != null) ? spFile.Web.WebTemplateId : 0, (spFile.Web != null && spFile.Web.CurrentUser != null) ? spFile.Web.CurrentUser.LoginName : null, userSharedWith, sharingType, fileActivity, machineId, domainGuid, spFile.WebIdForAuditing, includeVirusDetails ? spFile.VirusDetails : null, sourceLabel, dstLabel, bytesCommitted);
				}
			}
		}
		catch (Exception ex)
		{
			ULS.SendTraceTag(6575319u, ULSCat.msoulscat_WSS_Files, ULSTraceLevel.Medium, "WriteFileActivityLog failed with exception: {0}", ex.Message);
		}
	}

	[SuppressPoundPercentUnsafeRef(new string[] { "c107c912-d595-4308-8b62-c898a2a31345" })]
	internal static void WriteFolderActivityLog(SPListItem item, SharePointAuditOperation fileActivity, string userSharedWith, string sharingType)
	{
		if (item != null && item.Folder != null)
		{
			WriteFileActivityLog(item.Web, item.Folder.UniqueId, item.Folder.ParentListId, item.Folder.Name, SPFileSystemObjectType.Folder, null, (item.Folder.ParentFolder != null) ? item.Folder.ParentFolder.Url : string.Empty, (item.Web != null) ? item.Web.WebTemplateId : 0, (item.Web != null && item.Web.CurrentUser != null) ? item.Web.CurrentUser.LoginName : null, userSharedWith, sharingType, fileActivity, default(Guid), default(Guid), default(Guid), null, null, null, 0L);
		}
	}

	[SuppressPoundPercentUnsafeRef(new string[] { "c107c912-d595-4308-8b62-c898a2a31345" })]
	internal static void WriteFolderActivityLog(SPFolder folder, SharePointAuditOperation fileActivity, string userSharedWith, string sharingType)
	{
		if (folder != null)
		{
			WriteFileActivityLog(folder.ParentWeb, folder.UniqueId, folder.ParentListId, folder.Name, SPFileSystemObjectType.Folder, null, (folder.ParentFolder != null) ? folder.ParentFolder.Url : string.Empty, (folder.ParentWeb != null) ? folder.ParentWeb.WebTemplateId : 0, (folder.ParentWeb != null && folder.ParentWeb.CurrentUser != null) ? folder.ParentWeb.CurrentUser.LoginName : null, userSharedWith, sharingType, fileActivity, default(Guid), default(Guid), default(Guid), null, null, null, 0L);
		}
	}

	internal static void WriteItemSharingActivityLog(SPListItem item, SharePointAuditOperation fileActivity, string userSharedWith, string sharingType)
	{
		if (item != null)
		{
			if (item.FileSystemObjectType == SPFileSystemObjectType.File)
			{
				WriteFileActivityLog(item.File, fileActivity, null, userSharedWith, sharingType, default(Guid), default(Guid), includeVirusDetails: false, 0L);
			}
			else if (item.FileSystemObjectType == SPFileSystemObjectType.Folder)
			{
				WriteFolderActivityLog(item, fileActivity, userSharedWith, sharingType);
			}
		}
	}

	internal static void WriteFileActivityLog(SPWeb spWeb, Guid documentId, Guid listId, string fileName, SPFileSystemObjectType objectType, string dstFileUrl, string parentFolderName, int webTemplateId, string userLoginName, string userSharedWith, string sharingType, SharePointAuditOperation fileActivity, Guid machineId = default(Guid), Guid domainGuid = default(Guid), Guid webIdForAuditing = default(Guid), string virusDetails = null, string sourceLabel = null, string dstLabel = null, long bytesCommitted = 0L)
	{
		LogAuditFileActivityRecord(fileName, objectType, dstFileUrl, fileActivity, userLoginName, userSharedWith, sharingType, documentId, listId, webTemplateId, spWeb, parentFolderName, machineId, domainGuid, webIdForAuditing, virusDetails, sourceLabel, dstLabel, bytesCommitted);
	}

	internal static bool ShouldAddItemActivityLog(SPListItem item)
	{
		if (item != null)
		{
			if (item.FileSystemObjectType != SPFileSystemObjectType.File)
			{
				return item.FileSystemObjectType == SPFileSystemObjectType.Folder;
			}
			return true;
		}
		return false;
	}

	internal static SPFileUrlType GetFileUrlType(string fileUrl)
	{
		if (string.IsNullOrWhiteSpace(fileUrl))
		{
			return SPFileUrlType.Invalid;
		}
		NameValueCollection paramsFromUrlString = SPUtility.GetParamsFromUrlString(fileUrl);
		if (paramsFromUrlString != null && paramsFromUrlString.Count != 0)
		{
			string text = paramsFromUrlString["d"];
			if (!string.IsNullOrEmpty(text) && text.StartsWith("w", StringComparison.OrdinalIgnoreCase))
			{
				return SPFileUrlType.Linking2;
			}
			string text2 = paramsFromUrlString["Web"];
			if (!string.IsNullOrEmpty(text2) && text2.Equals("1"))
			{
				return SPFileUrlType.Linking;
			}
			if (fileUrl.IndexOf("/guestaccess.aspx?", StringComparison.OrdinalIgnoreCase) != -1)
			{
				return SPFileUrlType.Guest;
			}
			if (fileUrl.IndexOf("/WopiFrame.aspx?", StringComparison.OrdinalIgnoreCase) != -1)
			{
				return SPFileUrlType.WOPIFrame;
			}
			if (fileUrl.IndexOf("/download.aspx?", StringComparison.OrdinalIgnoreCase) != -1)
			{
				return SPFileUrlType.Download;
			}
			if (!SPKillSwitch.IsActivated(s_SupportDocWOPIKillSwitch, "08/31/2017", "Support doc.aspx URL") && fileUrl.IndexOf("/Doc.aspx", StringComparison.OrdinalIgnoreCase) != -1)
			{
				return SPFileUrlType.UnifiedApp;
			}
		}
		return SPFileUrlType.Canonical;
	}

	private static string GetIPAddress(HttpContext context)
	{
		if (context == null || context.Request == null)
		{
			return string.Empty;
		}
		string text = context.Request.Headers["X-FD-ClientIp"];
		if (string.IsNullOrEmpty(text))
		{
			text = context.Request.Headers["X-Forwarded-For"];
		}
		if (string.IsNullOrEmpty(text))
		{
			text = context.Request.ServerVariables["REMOTE_ADDR"];
		}
		if (text == null)
		{
			text = string.Empty;
		}
		return text;
	}

	private void ThrowIfNullProperties()
	{
		if (Properties == null)
		{
			throw new FileNotFoundException(SPResource.GetString(CultureInfo.CurrentUICulture, "FileNotFound"));
		}
	}

	private static void CompareUrlPath(string pathA, string pathB, out bool sameFolder, out bool sameFileName)
	{
		sameFolder = false;
		sameFileName = false;
		if (pathA != null && pathB != null)
		{
			int num = pathA.LastIndexOf('/');
			int num2 = pathB.LastIndexOf('/');
			if (num != num2)
			{
				sameFolder = false;
			}
			else if (num <= 0)
			{
				sameFolder = true;
			}
			else
			{
				sameFolder = string.Compare(pathA, 0, pathB, 0, num, StringComparison.OrdinalIgnoreCase) == 0;
			}
			int num3 = pathA.Length - num - 1;
			int num4 = pathB.Length - num2 - 1;
			if (num3 != num4)
			{
				sameFileName = false;
			}
			else
			{
				sameFileName = string.Compare(pathA, num + 1, pathB, num2 + 1, num3, StringComparison.OrdinalIgnoreCase) == 0;
			}
		}
	}

	private static void LogAuditFileActivityRecord(string srcFile, SPFileSystemObjectType objectType, string dstRelUrl, SharePointAuditOperation fileActivity, string userLoginName, string userSharedWith, string sharingType, Guid documentId, Guid listId, int webTemplateId, SPWeb spWeb, string parentFolderName, Guid machineId = default(Guid), Guid domainGuid = default(Guid), Guid webIdForAuditing = default(Guid), string virusDetails = null, string sourceLabel = null, string desLabel = null, long bytesCommitted = 0L)
	{
		if (!SPAuditLog.Enabled)
		{
			return;
		}
		if (spWeb == null)
		{
			ULS.SendTraceTag(17400149u, ULSCat.msoulscat_WSS_UnifiedAudit, ULSTraceLevel.Unexpected, "LogAuditFileActivityRecord: spWeb is null, skipping audit.");
			return;
		}
		try
		{
			SharePointFileOperationAuditRecord sharePointFileOperationAuditRecord = new SharePointFileOperationAuditRecord();
			sharePointFileOperationAuditRecord.Operation = fileActivity.FastToString();
			sharePointFileOperationAuditRecord.SetUserProperties(spWeb);
			sharePointFileOperationAuditRecord.SetOrganizationId(spWeb);
			sharePointFileOperationAuditRecord.SetObjectInfoFromManagedPath(spWeb, parentFolderName, srcFile, dstRelUrl);
			sharePointFileOperationAuditRecord.ItemType = objectType.ToString();
			if (!string.IsNullOrEmpty(userSharedWith))
			{
				sharePointFileOperationAuditRecord.UserSharedWith = sharePointFileOperationAuditRecord.ConvertSpLoginToUserId(userSharedWith);
			}
			sharePointFileOperationAuditRecord.SharingType = sharingType;
			if (domainGuid != Guid.Empty)
			{
				sharePointFileOperationAuditRecord.MachineDomainInfo = domainGuid.ToString();
			}
			if (machineId != Guid.Empty)
			{
				sharePointFileOperationAuditRecord.MachineId = machineId.ToString();
			}
			Dictionary<string, KeyValuePair<bool, string>> dictionary = new Dictionary<string, KeyValuePair<bool, string>>();
			dictionary.Add(SPAuditLog.FileOperationPropertyKeys[0], new KeyValuePair<bool, string>(key: false, documentId.ToString()));
			if (documentId != Guid.Empty)
			{
				sharePointFileOperationAuditRecord.ListItemUniqueId = documentId;
			}
			if (listId != Guid.Empty)
			{
				sharePointFileOperationAuditRecord.ListId = listId;
			}
			Guid guid = spWeb?.Site.ID ?? Guid.Empty;
			Guid guid2 = ((webIdForAuditing != Guid.Empty) ? webIdForAuditing : (spWeb?.ID ?? Guid.Empty));
			if (guid2 != Guid.Empty)
			{
				sharePointFileOperationAuditRecord.WebId = guid2;
			}
			if (!string.IsNullOrWhiteSpace(sourceLabel))
			{
				sharePointFileOperationAuditRecord.SourceLabel = sourceLabel;
			}
			if (!string.IsNullOrWhiteSpace(desLabel))
			{
				sharePointFileOperationAuditRecord.DestinationLabel = desLabel;
			}
			if (!string.IsNullOrWhiteSpace(desLabel))
			{
				sharePointFileOperationAuditRecord.DestinationLabel = desLabel;
			}
			if (bytesCommitted > 0)
			{
				sharePointFileOperationAuditRecord.FileSyncBytesCommitted = bytesCommitted.ToString();
			}
			dictionary.Add(SPAuditLog.FileOperationPropertyKeys[1], new KeyValuePair<bool, string>(key: false, guid.ToString()));
			dictionary.Add(SPAuditLog.FileOperationPropertyKeys[2], new KeyValuePair<bool, string>(key: false, webTemplateId.ToString()));
			dictionary.Add(SPAuditLog.FileOperationPropertyKeys[3], new KeyValuePair<bool, string>(key: true, parentFolderName));
			dictionary.Add(SPAuditLog.FileOperationPropertyKeys[4], new KeyValuePair<bool, string>(key: false, sharePointFileOperationAuditRecord.ItemType));
			dictionary.Add(SPAuditLog.FileOperationPropertyKeys[5], new KeyValuePair<bool, string>(key: false, guid2.ToString()));
			if (virusDetails != null)
			{
				dictionary.Add("AVDetails", new KeyValuePair<bool, string>(key: false, virusDetails));
			}
			if (spWeb != null && spWeb.Site != null)
			{
				dictionary.Add(SPAuditLog.FileOperationPropertyKeys[6], new KeyValuePair<bool, string>(key: false, spWeb.Site.ContentDatabaseId.ToString()));
			}
			if (spWeb != null && spWeb.Url != null && !SPKillSwitch.IsActivated(SPAuditLog.WebUrlInAuditRecordKillSwitch, "2017/10/17", "WebUrlInAuditRecordKillSwitch"))
			{
				Uri uri = new Uri(spWeb.Url.EndsWith("/") ? spWeb.Url : (spWeb.Url + "/"));
				dictionary.Add(SPAuditLog.FileOperationPropertyKeys[7], new KeyValuePair<bool, string>(key: true, uri.ToString()));
			}
			SPAuditLog.WriteAudit(sharePointFileOperationAuditRecord, dictionary);
		}
		catch (Exception ex)
		{
			ULS.SendTraceTag(8185872u, ULSCat.msoulscat_WSS_UnifiedAudit, ULSTraceLevel.Unexpected, "Exception in SPFile.LogAuditFileActivityRecord() Error message: {0}", ex);
		}
	}

	[ClientCallableMethod(ClientLibraryTargets = ClientLibraryTargets.RESTful, IsBeta = true)]
	[SubsetCallableExcludeMember(SubsetCallableExcludeMemberType.PerSpec)]
	internal IEnumerable<SPActivityResponse> AddActivities(IEnumerable<SPActivityRequest> activities)
	{
		using SPReliabilityMonitor sPReliabilityMonitor = new SPReliabilityMonitor("SPFile.AddActivitiesAPI", TaggingUtilities.ReserveTag(22595616u), TaggingUtilities.ReserveTag(22595617u), TaggingUtilities.ReserveTag(22595618u));
		try
		{
			CheckActivityFeatureEnabled();
			CheckPermissionToPostActivity();
		}
		catch (Exception)
		{
			sPReliabilityMonitor.ExpectedFailure(TaggingUtilities.ReserveTag(22595619u), "AddActivities disabled or do not have permission");
			throw;
		}
		IEnumerable<SPActivityResponse> result = SPActivityController.ProcessActivities(activities, Item);
		sPReliabilityMonitor.Success();
		return result;
	}

	[ClientCallableMethod(ClientLibraryTargets = ClientLibraryTargets.RESTful, IsBeta = true)]
	[SubsetCallableExcludeMember(SubsetCallableExcludeMemberType.PerSpec)]
	internal IEnumerable<SPActivityResponse> AddClientActivities(Stream activitiesStream)
	{
		if (SPContext.Current != null && !VariantConfiguration.IsExpFeatureToggleEnabled(SPContext.Current, ExpFeatureId.EnableFileAddClientActivities))
		{
			return null;
		}
		using SPReliabilityMonitor sPReliabilityMonitor = new SPReliabilityMonitor("SPFile.AddClientActivitiesAPI", TaggingUtilities.ReserveTag(35727003u), TaggingUtilities.ReserveTag(35727004u), TaggingUtilities.ReserveTag(35727005u));
		try
		{
			if (!CanCommitClientActivities())
			{
				throw new SPExperimentalFeatureException();
			}
			CheckPermissionToPostActivity();
		}
		catch (Exception)
		{
			sPReliabilityMonitor.ExpectedFailure(TaggingUtilities.ReserveTag(35727006u), "AddClientActivities disabled or do not have permission");
			throw;
		}
		JObject val = null;
		try
		{
			val = ActivityUtils.DeserializeFromStream<JObject>(activitiesStream);
			sPReliabilityMonitor.Success();
		}
		catch (Exception ex2)
		{
			sPReliabilityMonitor.ExpectedFailure(TaggingUtilities.ReserveTag(35727007u), "Failed to obtain JSON body due to " + ex2.ToString());
			throw;
		}
		if (val != null && val.Properties().Count() > 0 && val["Activities"] != null && val["Activities"] is JArray)
		{
			IEnumerable<SPActivityResponse> result = SPActivityController.ProcessActivities(val["Activities"], Item);
			sPReliabilityMonitor.Success();
			return result;
		}
		throw new Exception(string.Format(CultureInfo.InvariantCulture, "Invalid activities payload"));
	}

	private SPActivityCapabilities CalculateActivityCapabilities()
	{
		SPActivityCapabilities sPActivityCapabilities = new SPActivityCapabilities();
		sPActivityCapabilities.Enabled = true;
		SPActivityCapabilities sPActivityCapabilities2 = sPActivityCapabilities;
		try
		{
			CheckActivityFeatureEnabled();
			CheckPermissionToPostActivity();
			sPActivityCapabilities2.ClientActivitiesEnabled = CanCommitClientActivities();
		}
		catch (Exception)
		{
			sPActivityCapabilities2.Enabled = false;
			sPActivityCapabilities2.ClientActivitiesEnabled = false;
		}
		if (sPActivityCapabilities2.Enabled)
		{
			SPReliabilityMonitorBase.WriteUsageTag(22905347u, "Check ActivityCapabilities Enabled");
		}
		else
		{
			SPReliabilityMonitorBase.WriteUsageTag(22905348u, "Check ActivityCapabilities Disabled");
		}
		return sPActivityCapabilities2;
	}

	private bool CanCommitClientActivities()
	{
		if (SPContext.Current != null && !VariantConfiguration.IsExpFeatureToggleEnabled(SPContext.Current, ExpFeatureId.EnableFileAddClientActivities))
		{
			return false;
		}
		return true;
	}

	private void CheckPermissionToPostActivity()
	{
		SPListItem item = Item;
		item.CheckPermissions(SPBasePermissions.EditListItems);
	}

	private void CheckActivityFeatureEnabled()
	{
		SPContext current = SPContext.Current;
		if (current == null || !VariantConfiguration.IsExpFeatureToggleEnabled(current, ExpFeatureId.SPActivitiesFile))
		{
			throw new SPExperimentalFeatureException();
		}
	}
}
