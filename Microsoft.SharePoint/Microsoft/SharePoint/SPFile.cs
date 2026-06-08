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

namespace Microsoft.SharePoint
{
	// Token: 0x0200143E RID: 5182
	[ClientCallableType(Name = "File", ServerTypeId = "{df28be1e-74b5-4b21-b73a-2bbac0a23d8a}", FactoryType = typeof(SPObjectFactory), ObjectUrlPathPropertyName = "Microsoft.SharePoint.SPObjectUrlPath.GetUrlPath", DeleteMethodClientName = "DeleteObject", ReadStreamMethodClientName = "OpenBinaryStream", WriteStreamMethodClientName = "SaveBinaryStream", ObjectIdentityPropertyName = "CanonicalId", SampleUrl = "{apiroot}/web/folders/getbyurl({folderrelativeurl})/files/getbyurl({filerelativeurl})")]
	[SubsetCallableExcludeInterface(SubsetCallableExcludeMemberType.InternalInterface, ExcludeInterface = typeof(ISPShareableByLinkObject))]
	[SubsetCallableExcludeInterface(SubsetCallableExcludeMemberType.InternalInterface, ExcludeInterface = typeof(ISPFileSyncObject))]
	[SubsetCallableType]
	[SubsetCallableExcludeInterface(SubsetCallableExcludeMemberType.InternalInterface, ExcludeInterface = typeof(ISPShareableObject))]
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
	public class SPFile : ISPShareableByLinkObject, ISPShareableObject, ISPFileSyncObject
	{
		// Token: 0x0600CFED RID: 53229 RVA: 0x0052B3DC File Offset: 0x005295DC
		internal SPFile(SPFileCollection files, int index)
		{
			this.m_Files = files;
			this.m_Index = index;
			this.m_strWebRelativeUrl = SPResourcePath.FromDecodedUrl((string)this.m_Files.Folder.m_Files[0, index]);
			this.m_strUncanoicalWebRelativeUrl = null;
			this.m_Web = this.m_Files.Web;
			this.m_uniqueId = Guid.Empty;
			this.m_iLevel = null;
		}

		// Token: 0x0600CFEE RID: 53230 RVA: 0x0052B58D File Offset: 0x0052978D
		[PoundPercentUnsafe(Message = "Use SPFile(SPWeb web, SPResourcePath path) instead", ID = "6a1a4e12-6624-4a0d-ad8c-0c5af07ce213")]
		internal SPFile(SPWeb web, string strUrl)
			: this(web, strUrl, 0)
		{
		}

		// Token: 0x0600CFEF RID: 53231 RVA: 0x0052B598 File Offset: 0x00529798
		internal SPFile(SPWeb web, SPResourcePath path)
			: this(web, path, 0)
		{
		}

		// Token: 0x0600CFF0 RID: 53232 RVA: 0x0052B5A4 File Offset: 0x005297A4
		[PoundPercentUnsafe(Message = "Use SPFile(SPWeb web, SPResourcePath path, byte iLevel) instead", ID = "0c03b6ec-32b8-46a2-bf8e-a8bd0ea52283")]
		internal SPFile(SPWeb web, string strUrl, byte iLevel)
		{
			this.m_Files = null;
			this.m_Index = -1;
			this.m_strUncanoicalWebRelativeUrl = strUrl;
			string text = Microsoft.SharePoint.WebPartPages.Utility.CanonicalizeFullOrRelativeUrl(strUrl, false);
			this.m_strWebRelativeUrl = SPResourcePath.FromDecodedUrl(text);
			this.m_Web = web;
			this.m_uniqueId = Guid.Empty;
			if (iLevel == 0)
			{
				this.m_iLevel = null;
				return;
			}
			this.m_iLevel = new SPFileLevel?((SPFileLevel)iLevel);
		}

		// Token: 0x0600CFF1 RID: 53233 RVA: 0x0052B748 File Offset: 0x00529948
		internal SPFile(SPWeb web, SPResourcePath path, byte iLevel)
		{
			this.m_Files = null;
			this.m_Index = -1;
			this.m_strWebRelativeUrl = path;
			this.m_strUncanoicalWebRelativeUrl = null;
			this.m_Web = web;
			this.m_uniqueId = Guid.Empty;
			if (iLevel == 0)
			{
				this.m_iLevel = null;
				return;
			}
			this.m_iLevel = new SPFileLevel?((SPFileLevel)iLevel);
		}

		// Token: 0x0600CFF2 RID: 53234 RVA: 0x0052B8E0 File Offset: 0x00529AE0
		internal SPFile(SPWeb web, Guid uniqueId)
		{
			this.m_Files = null;
			this.m_Index = -1;
			this.m_strWebRelativeUrl = null;
			this.m_strUncanoicalWebRelativeUrl = null;
			this.m_Web = web;
			this.m_uniqueId = uniqueId;
			this.m_iLevel = null;
		}

		// Token: 0x17003F2C RID: 16172
		// (get) Token: 0x0600CFF3 RID: 53235 RVA: 0x0052BA64 File Offset: 0x00529C64
		internal SPVirusCheckStatus VirusStatus
		{
			get
			{
				if (!SPFile.KillDownloadaspxOptimizations)
				{
					if (this.m_virusStatus == null)
					{
						object obj = this.Properties["vti_virusstatus"];
						SPVirusCheckStatus spvirusCheckStatus = SPVirusCheckStatus.Clean;
						if (obj != null)
						{
							spvirusCheckStatus = (SPVirusCheckStatus)global::System.Convert.ToByte((int)obj);
						}
						this.m_virusStatus = new SPVirusCheckStatus?(spvirusCheckStatus);
					}
					return this.m_virusStatus.Value;
				}
				object obj2 = this.Properties["vti_virusstatus"];
				if (obj2 == null)
				{
					return SPVirusCheckStatus.Clean;
				}
				return (SPVirusCheckStatus)global::System.Convert.ToByte((int)obj2);
			}
		}

		// Token: 0x17003F2D RID: 16173
		// (get) Token: 0x0600CFF4 RID: 53236 RVA: 0x0052BAE0 File Offset: 0x00529CE0
		internal int VirusVendorId
		{
			get
			{
				if (!SPFile.KillDownloadaspxOptimizations)
				{
					if (this.m_virusVendorId == null)
					{
						object obj = this.Properties["vti_virusvendorid"];
						int num = 0;
						if (obj != null)
						{
							num = (int)obj;
						}
						this.m_virusVendorId = new int?(num);
					}
					return this.m_virusVendorId.Value;
				}
				object obj2 = this.Properties["vti_virusvendorid"];
				if (obj2 == null)
				{
					return 0;
				}
				return (int)obj2;
			}
		}

		// Token: 0x17003F2E RID: 16174
		// (get) Token: 0x0600CFF5 RID: 53237 RVA: 0x0052BB54 File Offset: 0x00529D54
		// (set) Token: 0x0600CFF6 RID: 53238 RVA: 0x0052BBC4 File Offset: 0x00529DC4
		internal int PrincipalCount
		{
			get
			{
				if (this.m_cNonLimitedPrincipals == null)
				{
					object obj = this.Properties["vti_principalcount"];
					if (obj != null && obj.GetType() == typeof(int))
					{
						this.m_cNonLimitedPrincipals = new int?((int)obj);
					}
				}
				if (this.m_cNonLimitedPrincipals != null)
				{
					return this.m_cNonLimitedPrincipals.Value;
				}
				return -1;
			}
			set
			{
				if (this.m_cNonLimitedPrincipals == null)
				{
					this.m_cNonLimitedPrincipals = new int?(value);
				}
			}
		}

		// Token: 0x17003F2F RID: 16175
		// (get) Token: 0x0600CFF7 RID: 53239 RVA: 0x0052BBDF File Offset: 0x00529DDF
		internal string VirusInfo
		{
			get
			{
				return this.Properties["vti_virusinfo"] as string;
			}
		}

		// Token: 0x17003F30 RID: 16176
		// (get) Token: 0x0600CFF8 RID: 53240 RVA: 0x0052BBF8 File Offset: 0x00529DF8
		internal byte[] VirusInfoEx
		{
			get
			{
				string text = (string)this.Properties["vti_virusinfoex"];
				if (text == null || text.Length == 0)
				{
					return null;
				}
				return SPUtility.HexStringToByteArray(text);
			}
		}

		// Token: 0x17003F31 RID: 16177
		// (get) Token: 0x0600CFF9 RID: 53241 RVA: 0x0052BC30 File Offset: 0x00529E30
		private string VirusDetails
		{
			get
			{
				if (SPFile.KillDownloadaspxOptimizations)
				{
					object obj = this.Properties["vti_virusstatus"];
					object obj2 = this.Properties["vti_virusvendorid"];
					string text = "NotScanned";
					int num = 0;
					if (obj != null && obj2 != null)
					{
						text = ((SPVirusCheckStatus)global::System.Convert.ToByte((int)obj)).ToString();
						num = (int)obj2;
					}
					return string.Format("{0};{1}", text, num);
				}
				string text2 = "NotScanned";
				int virusVendorId = this.VirusVendorId;
				if (virusVendorId != 0)
				{
					text2 = this.VirusStatus.ToString();
				}
				return string.Format("{0};{1}", text2, virusVendorId);
			}
		}

		// Token: 0x17003F32 RID: 16178
		// (get) Token: 0x0600CFFA RID: 53242 RVA: 0x0052BCDB File Offset: 0x00529EDB
		internal Guid NewDocId
		{
			get
			{
				return this.m_idForNewDoc;
			}
		}

		// Token: 0x17003F33 RID: 16179
		// (get) Token: 0x0600CFFB RID: 53243 RVA: 0x0052BCE3 File Offset: 0x00529EE3
		internal SPFileFragmentManager FileFragmentManager
		{
			get
			{
				if (this.m_fragMgr == null)
				{
					this.m_fragMgr = new SPFileFragmentManager(this);
				}
				return this.m_fragMgr;
			}
		}

		// Token: 0x17003F34 RID: 16180
		// (get) Token: 0x0600CFFC RID: 53244 RVA: 0x0052BCFF File Offset: 0x00529EFF
		internal SPTemporaryStreamFactory FileStreamFactory
		{
			get
			{
				if (this.m_stmFactory == null)
				{
					this.m_stmFactory = new SPTemporaryStreamFactory();
				}
				return this.m_stmFactory;
			}
		}

		// Token: 0x17003F35 RID: 16181
		// (get) Token: 0x0600CFFD RID: 53245 RVA: 0x0052BD1C File Offset: 0x00529F1C
		[SubsetCallableExcludeMember(SubsetCallableExcludeMemberType.PerSpec)]
		public SPBasePermissions EffectiveRawPermissions
		{
			get
			{
				if (this.m_basePerms == SPBasePermissions.EmptyMask)
				{
					this.PropertiesCore(true);
				}
				if (this.m_basePerms == SPBasePermissions.EmptyMask)
				{
					Guid guid;
					ulong num;
					bool flag;
					StorePath storePath;
					this.Web.Request.GetSecurityInfo(SPResourcePath.ToStorePath(this.Web.Path), SPResourcePath.ToStorePath(this.Path), out guid, out num, out flag, out storePath);
					this.m_basePerms = (SPBasePermissions)num;
				}
				return this.m_basePerms | SPSecurity.PermissionsAdded.Permissions;
			}
		}

		// Token: 0x17003F36 RID: 16182
		// (get) Token: 0x0600CFFE RID: 53246 RVA: 0x0052BD90 File Offset: 0x00529F90
		[SubsetCallableExcludeMember(SubsetCallableExcludeMemberType.PerSpec)]
		public SPAuditMaskType EffectiveAuditMask
		{
			get
			{
				if (this.m_auditMask == null)
				{
					uint num = 0U;
					SPResourcePath spresourcePath;
					SPResourcePath spresourcePath2;
					this.GetDirNameLeafName(out spresourcePath, out spresourcePath2);
					this.Web.Request.ReadAuditFlags(SPResourcePath.ToStorePath(this.Web.Path), this.Web.Site.ID, SPResourcePath.ToStorePath(spresourcePath), SPResourcePath.ToStorePath(spresourcePath2), 1, true, out num);
					this.m_auditMask = new SPAuditMaskType?((SPAuditMaskType)num);
				}
				return this.m_auditMask.Value;
			}
		}

		// Token: 0x17003F37 RID: 16183
		// (get) Token: 0x0600CFFF RID: 53247 RVA: 0x0052BE10 File Offset: 0x0052A010
		internal Guid ScopeId
		{
			get
			{
				if (this.m_ScopeId == Guid.Empty)
				{
					ulong num;
					bool flag;
					StorePath storePath;
					this.Web.Request.GetSecurityInfo(SPResourcePath.ToStorePath(this.Web.Path), SPResourcePath.ToStorePath(this.Path), out this.m_ScopeId, out num, out flag, out storePath);
				}
				return this.m_ScopeId;
			}
		}

		// Token: 0x17003F38 RID: 16184
		// (get) Token: 0x0600D000 RID: 53248 RVA: 0x0052BE6C File Offset: 0x0052A06C
		[ClientCallable]
		public bool Exists
		{
			get
			{
				if (this.m_exists == null)
				{
					try
					{
						Hashtable hashtable = this.PropertiesCore(false);
						if (hashtable == null)
						{
							return false;
						}
						this.m_exists = new bool?(true);
					}
					catch
					{
						return false;
					}
				}
				return this.m_exists.Value;
			}
		}

		// Token: 0x0600D001 RID: 53249 RVA: 0x0052BEC8 File Offset: 0x0052A0C8
		[SuppressPoundPercentUnsafeRef(new string[] { "4bfb69d4-33a9-4a8d-881d-2fdbffbb0634" })]
		internal bool CheckExists()
		{
			bool flag = false;
			try
			{
				string url = this.Url;
				Guid uniqueId = this.UniqueId;
				flag = url != null && uniqueId != Guid.Empty;
			}
			catch (Exception)
			{
				flag = false;
			}
			return flag;
		}

		// Token: 0x0600D002 RID: 53250 RVA: 0x0052BF10 File Offset: 0x0052A110
		[SuppressPoundPercentUnsafeRef(new string[] { "4bfb69d4-33a9-4a8d-881d-2fdbffbb0634" })]
		internal void SendTrace(ULSCat cat, ULSTraceLevel trace)
		{
			try
			{
				ULS.SendTraceTag(1718105194U, cat, trace, "File: Url={0}, DocId={1}, Size={2}, ETag={3}, ContentTag={4}, ContentTagIsDirty={5}", new object[] { this.Url, this.UniqueId, this.Length, this.ETag, this.ContentTag, this.ContentTagIsDirty });
				ULS.SendTraceTag(1718105195U, cat, trace, "File Lock: LockType={0}, LockId={1}, LockedByUser={2}, CheckOutType={3}", new object[]
				{
					this.LockType,
					this.LockId,
					this.Properties["vti_sourcecontrolcheckedoutby"],
					this.CheckOutType
				});
			}
			catch
			{
			}
		}

		// Token: 0x0600D003 RID: 53251 RVA: 0x0052BFE4 File Offset: 0x0052A1E4
		internal Hashtable PropertiesCore(bool throwException)
		{
			if (this.m_htProperties == null)
			{
				SPBasePermissions spbasePermissions = SPBasePermissions.EmptyMask;
				if (this.m_Files == null)
				{
					this.m_PropertyArray = this.Web.GetFileOrFolderProperties(this.Path, ListDocsFlags.ListDocsFlags_Files, throwException, out spbasePermissions);
				}
				else
				{
					this.m_PropertyArray = this.m_Files.Folder.m_Files[1, this.m_Index];
					if (this.m_PropertyArray == this.m_Files.Folder.m_Files)
					{
						this.m_PropertyArray = this.Web.GetFileOrFolderProperties(this.Path, ListDocsFlags.ListDocsFlags_Files, throwException, out spbasePermissions);
						if (this.m_PropertyArray != null)
						{
							this.m_Files.Folder.m_Files[1, this.m_Index] = this.m_PropertyArray;
						}
					}
					else if (this.m_Files.Folder.m_Files[2, this.m_Index] != null)
					{
						spbasePermissions = (SPBasePermissions)this.m_Files.Folder.m_Files[2, this.m_Index];
					}
				}
				if (this.m_PropertyArray != null)
				{
					this.m_htProperties = SPUtility.HashtableFromArray(this.m_PropertyArray);
					this.m_iLevel = new SPFileLevel?((SPFileLevel)((int)this.m_htProperties["vti_level"]));
				}
				if (this.m_htProperties != null)
				{
					this.InitializeStaticProperties(this.m_htProperties, spbasePermissions);
				}
			}
			return this.m_htProperties;
		}

		// Token: 0x17003F39 RID: 16185
		// (get) Token: 0x0600D004 RID: 53252 RVA: 0x0052C13F File Offset: 0x0052A33F
		internal bool PropertiesInitialized
		{
			get
			{
				return this.m_htProperties != null;
			}
		}

		// Token: 0x17003F3A RID: 16186
		// (get) Token: 0x0600D005 RID: 53253 RVA: 0x0052C14D File Offset: 0x0052A34D
		// (set) Token: 0x0600D006 RID: 53254 RVA: 0x0052C155 File Offset: 0x0052A355
		internal bool SkipIrmChecks { get; set; }

		// Token: 0x17003F3B RID: 16187
		// (get) Token: 0x0600D007 RID: 53255 RVA: 0x0052C15E File Offset: 0x0052A35E
		public Hashtable Properties
		{
			get
			{
				return this.PropertiesCore(true);
			}
		}

		// Token: 0x17003F3C RID: 16188
		// (get) Token: 0x0600D008 RID: 53256 RVA: 0x0052C167 File Offset: 0x0052A367
		[ClientCallableProperty(Name = "Properties")]
		[ClientCallableConstraint(Type = ClientCallableConstraintType.NotNull)]
		internal SPPropertyValues Properties_Client
		{
			get
			{
				this.ThrowIfNullProperties();
				if (this.m_allProps == null)
				{
					this.m_allProps = new SPFilePropertyValues(this);
				}
				return this.m_allProps;
			}
		}

		// Token: 0x0600D009 RID: 53257 RVA: 0x0052C189 File Offset: 0x0052A389
		public void AddProperty(object key, object value)
		{
			this.Properties.Add(key, value);
		}

		// Token: 0x0600D00A RID: 53258 RVA: 0x0052C198 File Offset: 0x0052A398
		public void DeleteProperty(object key)
		{
			this.Properties.Remove(key);
		}

		// Token: 0x0600D00B RID: 53259 RVA: 0x0052C1A6 File Offset: 0x0052A3A6
		public void SetProperty(object key, object value)
		{
			this.Properties[key] = value;
		}

		// Token: 0x0600D00C RID: 53260 RVA: 0x0052C1B5 File Offset: 0x0052A3B5
		public object GetProperty(object key)
		{
			return this.Properties[key];
		}

		// Token: 0x0600D00D RID: 53261 RVA: 0x0052C1C3 File Offset: 0x0052A3C3
		internal void InitializeProperties(object metainfo, SPBasePermissions permMask)
		{
			this.m_PropertyArray = metainfo;
			this.m_htProperties = SPUtility.HashtableFromArray(this.m_PropertyArray);
			this.InitializeStaticProperties(this.m_htProperties, permMask);
		}

		// Token: 0x0600D00E RID: 53262 RVA: 0x0052C1EC File Offset: 0x0052A3EC
		private void InitializeStaticProperties(Hashtable props, SPBasePermissions permMask)
		{
			this.m_uniqueId = new Guid(props["vti_replid"].ToString().Substring(4));
			this.m_docVersion = new int?((int)props["vti_docstoreversion"]);
			this.m_contentTag = (string)props["vti_contenttag"];
			this.m_contentVersionIsDirty = new bool?(!((string)props["vti_contentversionisdirty"] == "false"));
			this.m_basePerms = permMask;
			this.m_nextBSN = new long?(long.Parse((string)props["vti_nextbsn"], CultureInfo.InvariantCulture));
			if (props.ContainsKey("vti_nextbsnallocated"))
			{
				this.m_nextBSNAllocated = new long?(long.Parse((string)props["vti_nextbsnallocated"], CultureInfo.InvariantCulture));
			}
			else
			{
				this.m_nextBSNAllocated = null;
			}
			this.m_metadataNextBSN = new long?(long.Parse((string)props["vti_metadatanextbsn"], CultureInfo.InvariantCulture));
			if (this.Web.Site.ContentDatabase.SupportsBSNAllocatorsTable)
			{
				if (props.ContainsKey("vti_previewnextbsn"))
				{
					this.m_previewNextBSN = new long?(long.Parse((string)props["vti_previewnextbsn"], CultureInfo.InvariantCulture));
				}
				else
				{
					this.m_previewNextBSN = null;
				}
				if (props.ContainsKey("vti_docviznextbsn"))
				{
					this.m_docvizNextBSN = new long?(long.Parse((string)props["vti_docviznextbsn"], CultureInfo.InvariantCulture));
				}
				else
				{
					this.m_docvizNextBSN = null;
				}
			}
			else
			{
				this.m_previewNextBSN = this.m_metadataNextBSN;
				this.m_docvizNextBSN = this.m_metadataNextBSN;
			}
			if (this.Web.Site.ContentDatabase.SupportsPreviewAlloc)
			{
				if (props.ContainsKey("vti_previewnextbsnalloc"))
				{
					this.m_previewNextBSNAlloc = new long?(long.Parse((string)props["vti_previewnextbsnalloc"], CultureInfo.InvariantCulture));
				}
				else
				{
					this.m_previewNextBSNAlloc = null;
				}
			}
			else
			{
				this.m_previewNextBSNAlloc = this.m_previewNextBSN;
			}
			if (this.Web.Site.ContentDatabase.SupportsCoauthPartition)
			{
				if (props.ContainsKey("vti_durablestreammetadatanextbsn"))
				{
					this.m_durableStreamMetadataNextBSN = new long?(long.Parse((string)props["vti_durablestreammetadatanextbsn"], CultureInfo.InvariantCulture));
				}
				else
				{
					this.m_durableStreamMetadataNextBSN = this.m_metadataNextBSN;
				}
				if (props.ContainsKey("vti_coauthmetadatanextbsn"))
				{
					this.m_coauthMetadataNextBSN = new long?(long.Parse((string)props["vti_coauthmetadatanextbsn"], CultureInfo.InvariantCulture));
				}
				else
				{
					this.m_coauthMetadataNextBSN = this.m_metadataNextBSN;
				}
			}
			else
			{
				this.m_durableStreamMetadataNextBSN = this.m_metadataNextBSN;
				this.m_coauthMetadataNextBSN = this.m_metadataNextBSN;
			}
			this.m_sourceSchema = new SPFileStreamSchema?((SPFileStreamSchema)global::System.Convert.ToByte(props["vti_streamschema"], CultureInfo.InvariantCulture));
		}

		// Token: 0x0600D00F RID: 53263 RVA: 0x0052C4F4 File Offset: 0x0052A6F4
		private void DirtyStaticProperties()
		{
			this.m_basePerms = SPBasePermissions.EmptyMask;
			this.m_docVersion = null;
			this.m_contentTag = null;
			this.m_contentVersionIsDirty = null;
			this.m_nextBSN = null;
			this.m_nextBSNAllocated = null;
			this.m_metadataNextBSN = null;
			this.m_previewNextBSN = null;
			this.m_previewNextBSNAlloc = null;
			this.m_docvizNextBSN = null;
			this.m_durableStreamMetadataNextBSN = null;
			this.m_coauthMetadataNextBSN = null;
			this.m_sourceSchema = null;
			this.m_parentId = null;
			this.m_contentVer = null;
			this.m_modifiedByUser = null;
			this.m_exists = null;
			this.m_length = null;
			this.m_etag = null;
			this.m_virusStatus = null;
			this.m_virusVendorId = null;
		}

		// Token: 0x0600D010 RID: 53264 RVA: 0x0052C5EC File Offset: 0x0052A7EC
		internal void UpdateStaticProps(long newNextBSN, byte partition)
		{
			if (partition == PartitionDefinition.Content.SqlId)
			{
				this.m_nextBSN = new long?(newNextBSN);
				this.m_nextBSNAllocated = new long?(newNextBSN);
				return;
			}
			if (partition == PartitionDefinition.ContentAlloc.SqlId)
			{
				this.m_nextBSNAllocated = new long?(newNextBSN);
				return;
			}
			if (partition == PartitionDefinition.Preview.SqlId)
			{
				if (this.Web.Site.ContentDatabase.SupportsBSNAllocatorsTable)
				{
					this.m_previewNextBSN = new long?(newNextBSN);
					return;
				}
				this.m_metadataNextBSN = new long?(newNextBSN);
				return;
			}
			else if (partition == PartitionDefinition.PreviewAlloc.SqlId)
			{
				if (this.Web.Site.ContentDatabase.SupportsPreviewAlloc)
				{
					this.m_previewNextBSNAlloc = new long?(newNextBSN);
					return;
				}
				this.m_previewNextBSN = new long?(newNextBSN);
				return;
			}
			else if (partition == PartitionDefinition.DocVizPreview.SqlId)
			{
				if (this.Web.Site.ContentDatabase.SupportsBSNAllocatorsTable)
				{
					this.m_docvizNextBSN = new long?(newNextBSN);
					return;
				}
				this.m_metadataNextBSN = new long?(newNextBSN);
				return;
			}
			else if (partition == PartitionDefinition.DurableStreamMetadata.SqlId)
			{
				if (this.Web.Site.ContentDatabase.SupportsCoauthPartition)
				{
					this.m_durableStreamMetadataNextBSN = new long?(newNextBSN);
					return;
				}
				this.m_metadataNextBSN = new long?(newNextBSN);
				return;
			}
			else
			{
				if (partition != PartitionDefinition.CoauthSignallingData.SqlId)
				{
					this.m_metadataNextBSN = new long?(newNextBSN);
					return;
				}
				if (this.Web.Site.ContentDatabase.SupportsCoauthPartition)
				{
					this.m_coauthMetadataNextBSN = new long?(newNextBSN);
					return;
				}
				this.m_metadataNextBSN = new long?(newNextBSN);
				return;
			}
		}

		// Token: 0x17003F3D RID: 16189
		// (get) Token: 0x0600D011 RID: 53265 RVA: 0x0052C77B File Offset: 0x0052A97B
		[SuppressPoundPercentUnsafeRef(new string[] { "4bfb69d4-33a9-4a8d-881d-2fdbffbb0634" })]
		public SPLinkCollection ForwardLinks
		{
			get
			{
				if (this.m_lcp == null)
				{
					this.m_lcp = new SPLinkCollectionPair(this.Web, this.Url);
				}
				return this.m_lcp.ForwardLinks;
			}
		}

		// Token: 0x17003F3E RID: 16190
		// (get) Token: 0x0600D012 RID: 53266 RVA: 0x0052C7A7 File Offset: 0x0052A9A7
		[SuppressPoundPercentUnsafeRef(new string[] { "4bfb69d4-33a9-4a8d-881d-2fdbffbb0634" })]
		public SPLinkCollection BackwardLinks
		{
			get
			{
				if (this.m_lcp == null)
				{
					this.m_lcp = new SPLinkCollectionPair(this.Web, this.Url);
				}
				return this.m_lcp.BackwardLinks;
			}
		}

		// Token: 0x17003F3F RID: 16191
		// (get) Token: 0x0600D013 RID: 53267 RVA: 0x0052C7D3 File Offset: 0x0052A9D3
		[ClientCallable]
		public string Title
		{
			[ClientCallableExceptionConstraint(FixedId = "filenotfound", Condition = "File cannot be found.", ErrorType = typeof(FileNotFoundException))]
			get
			{
				return (string)this.Properties["vti_title"];
			}
		}

		// Token: 0x17003F40 RID: 16192
		// (get) Token: 0x0600D014 RID: 53268 RVA: 0x0052C7EC File Offset: 0x0052A9EC
		[ClientCallable]
		public long Length
		{
			[ClientCallableExceptionConstraint(FixedId = "filenotfound", Condition = "File cannot be found.", ErrorType = typeof(FileNotFoundException))]
			[ClientCallableExceptionConstraint(FixedId = "accessdenied", Condition = "Lack of permissions to perform the operation.", ErrorType = typeof(UnauthorizedAccessException))]
			get
			{
				if (SPFile.KillDownloadaspxOptimizations)
				{
					return global::System.Convert.ToInt64(this.Properties["vti_filesize"]);
				}
				if (this.m_length == null)
				{
					this.m_length = new long?(global::System.Convert.ToInt64(this.Properties["vti_filesize"]));
				}
				return this.m_length.Value;
			}
		}

		// Token: 0x17003F41 RID: 16193
		// (get) Token: 0x0600D015 RID: 53269 RVA: 0x0052C850 File Offset: 0x0052AA50
		public long TotalLength
		{
			get
			{
				SPResourcePath serverRelativeUrlFromUrl = this.Web.GetServerRelativeUrlFromUrl(this.Path, true, false);
				SPResourcePath spresourcePath;
				SPResourcePath spresourcePath2;
				Microsoft.SharePoint.WebPartPages.Utility.SplitUrl(serverRelativeUrlFromUrl, out spresourcePath, out spresourcePath2);
				long num;
				long num2;
				this.Web.Request.GetSizeOfWebPartsOnPage(this.Web.Url, SPResourcePath.ToDecodedUrl(spresourcePath), SPResourcePath.ToDecodedUrl(spresourcePath2), out num, out num2);
				return this.Length + num + num2;
			}
		}

		// Token: 0x17003F42 RID: 16194
		// (get) Token: 0x0600D016 RID: 53270 RVA: 0x0052C8B4 File Offset: 0x0052AAB4
		[SubsetCallableExcludeMember(SubsetCallableExcludeMemberType.UnsupportedSPType)]
		public SPUserStorageCollection LengthByUser
		{
			get
			{
				SPLimitedWebPartManager splimitedWebPartManager = null;
				try
				{
					splimitedWebPartManager = this.GetLimitedWebPartManager(PersonalizationScope.Shared);
				}
				catch
				{
				}
				if (splimitedWebPartManager != null)
				{
					return splimitedWebPartManager.WebPartManager.LengthByUser;
				}
				return null;
			}
		}

		// Token: 0x17003F43 RID: 16195
		// (get) Token: 0x0600D017 RID: 53271 RVA: 0x0052C8F0 File Offset: 0x0052AAF0
		[ClientCallable]
		public SPUser Author
		{
			[ClientCallableExceptionConstraint(FixedId = "filenotfound", Condition = "File cannot be found.", ErrorType = typeof(FileNotFoundException))]
			get
			{
				string text = (string)this.Properties["vti_author"];
				SPUser spuser = null;
				if (text == null || text == string.Empty)
				{
					spuser = null;
				}
				else
				{
					try
					{
						spuser = this.Web.SiteUsers[text];
					}
					catch (SPException ex)
					{
						if (SPClaimEncodingManager.IsEncodedClaimUser(text))
						{
							throw;
						}
						ULS.SendTraceTag(22110615U, ULSCat.msoulscat_WSS_Files, ULSTraceLevel.High, "SPFile.Author failed to look up user: '{0}' with Exception: '{1}'. Trying the claim user.", new object[] { text, ex.Message });
						spuser = this.GetUserFallback(text);
						if (spuser == null)
						{
							throw;
						}
						ULS.SendTraceTag(22110616U, ULSCat.msoulscat_WSS_Files, ULSTraceLevel.High, "Get author was successful with fallback.");
					}
				}
				return spuser;
			}
		}

		// Token: 0x17003F44 RID: 16196
		// (get) Token: 0x0600D018 RID: 53272 RVA: 0x0052C9AC File Offset: 0x0052ABAC
		[ClientCallable]
		public SPUser ModifiedBy
		{
			[ClientCallableExceptionConstraint(FixedId = "FileNotFound", ErrorType = typeof(FileNotFoundException), Condition = "File cannot be found.")]
			get
			{
				if (this.m_modifiedByUser == null)
				{
					string text = (string)this.Properties["vti_modifiedby"];
					if (string.IsNullOrEmpty(text))
					{
						this.m_modifiedByUser = null;
					}
					else
					{
						try
						{
							this.m_modifiedByUser = this.Web.SiteUsers[text];
						}
						catch (SPException ex)
						{
							if (SPClaimEncodingManager.IsEncodedClaimUser(text))
							{
								throw;
							}
							ULS.SendTraceTag(2160411U, ULSCat.msoulscat_WSS_Files, ULSTraceLevel.High, "SPFile.ModifiedBy failed to look up the user:'{0}' with Exception:'{1}. Trying the claims user.", new object[] { text, ex.Message });
							this.m_modifiedByUser = this.GetUserFallback(text);
							if (this.m_modifiedByUser == null)
							{
								throw;
							}
							ULS.SendTraceTag(2160412U, ULSCat.msoulscat_WSS_Files, ULSTraceLevel.High, "GetModifiedByFallback was succesful in getting the user.");
						}
					}
				}
				return this.m_modifiedByUser;
			}
		}

		// Token: 0x0600D019 RID: 53273 RVA: 0x0052CA80 File Offset: 0x0052AC80
		internal SPUser GetUserFallback(string userName)
		{
			string text = null;
			SPClaimProviderManager local = SPClaimProviderManager.Local;
			SPClaim spclaim = null;
			SPUser spuser = null;
			if (null != local)
			{
				spclaim = local.ConvertIdentifierToClaim(userName, SPIdentifierTypes.WindowsSamAccountName);
			}
			else
			{
				ULS.SendTraceTag(2160413U, ULSCat.msoulscat_WSS_Files, ULSTraceLevel.High, "Failed to get the claim manager");
			}
			if (spclaim != null)
			{
				text = spclaim.ToEncodedString();
			}
			else
			{
				ULS.SendTraceTag(2160414U, ULSCat.msoulscat_WSS_Files, ULSTraceLevel.High, "Failed to convert identifier {0} to claims.", new object[] { userName });
			}
			if (text != null)
			{
				ULS.SendTraceTag(2160415U, ULSCat.msoulscat_WSS_Files, ULSTraceLevel.High, "Looking up the claims user: {0}", new object[] { text });
				spuser = this.Web.SiteUsers[text];
			}
			else
			{
				ULS.SendTraceTag(2160416U, ULSCat.msoulscat_WSS_Files, ULSTraceLevel.High, "Failed to get the encoded string from the claims object.");
			}
			return spuser;
		}

		// Token: 0x17003F45 RID: 16197
		// (get) Token: 0x0600D01A RID: 53274 RVA: 0x0052CB47 File Offset: 0x0052AD47
		[ClientCallable]
		public DateTime TimeCreated
		{
			[ClientCallableExceptionConstraint(FixedId = "FileNotFound", ErrorType = typeof(FileNotFoundException), Condition = "File cannot be found.")]
			get
			{
				return DateTime.SpecifyKind((DateTime)this.Properties["vti_timecreated"], DateTimeKind.Utc);
			}
		}

		// Token: 0x17003F46 RID: 16198
		// (get) Token: 0x0600D01B RID: 53275 RVA: 0x0052CB64 File Offset: 0x0052AD64
		internal DateTime TimeLastWritten
		{
			get
			{
				return DateTime.SpecifyKind((DateTime)this.Properties["vti_timelastwritten"], DateTimeKind.Utc);
			}
		}

		// Token: 0x17003F47 RID: 16199
		// (get) Token: 0x0600D01C RID: 53276 RVA: 0x0052CB81 File Offset: 0x0052AD81
		[ClientCallable]
		public DateTime TimeLastModified
		{
			[ClientCallableExceptionConstraint(FixedId = "FileNotFound", ErrorType = typeof(FileNotFoundException), Condition = "File cannot be found.")]
			get
			{
				return DateTime.SpecifyKind((DateTime)this.Properties["vti_timelastmodified"], DateTimeKind.Utc);
			}
		}

		// Token: 0x17003F48 RID: 16200
		// (get) Token: 0x0600D01D RID: 53277 RVA: 0x0052CBA0 File Offset: 0x0052ADA0
		[ClientCallable]
		public SPCustomizedPageStatus CustomizedPageStatus
		{
			get
			{
				string setupPath = this.SetupPath;
				if (string.IsNullOrEmpty(setupPath))
				{
					return SPCustomizedPageStatus.None;
				}
				bool flag = false;
				try
				{
					object obj = this.Properties["vti_hasdefaultcontent"];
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

		// Token: 0x17003F49 RID: 16201
		// (get) Token: 0x0600D01E RID: 53278 RVA: 0x0052CBFC File Offset: 0x0052ADFC
		internal string SetupPath
		{
			get
			{
				object obj = this.Properties["vti_setuppath"];
				return obj as string;
			}
		}

		// Token: 0x17003F4A RID: 16202
		// (get) Token: 0x0600D01F RID: 53279 RVA: 0x0052CC20 File Offset: 0x0052AE20
		[ClientCallable]
		public string ETag
		{
			[ClientCallableExceptionConstraint(FixedId = "filenotfound", Condition = "File cannot be found.", ErrorType = typeof(FileNotFoundException))]
			get
			{
				if (SPFile.KillDownloadaspxOptimizations)
				{
					return (string)this.Properties["vti_etag"];
				}
				if (this.m_etag == null)
				{
					this.m_etag = (string)this.Properties["vti_etag"];
				}
				return this.m_etag;
			}
		}

		// Token: 0x17003F4B RID: 16203
		// (get) Token: 0x0600D020 RID: 53280 RVA: 0x0052CC74 File Offset: 0x0052AE74
		public SPFile.SPLockType LockType
		{
			get
			{
				object obj = this.Properties["vti_sourcecontrollocktype"];
				if (obj != null && this.Properties.ContainsKey("vti_sourcecontrollockexpiresvalue") && this.Properties.ContainsKey("vti_sourcecontroltimecheckedout") && this.Properties.ContainsKey("vti_sourcecontrolcheckedoutby"))
				{
					return (SPFile.SPLockType)((int)obj);
				}
				return SPFile.SPLockType.None;
			}
		}

		// Token: 0x17003F4C RID: 16204
		// (get) Token: 0x0600D021 RID: 53281 RVA: 0x0052CCD4 File Offset: 0x0052AED4
		public string LockId
		{
			get
			{
				object obj = this.Properties["vti_sourcecontrollockid"];
				return (string)obj;
			}
		}

		// Token: 0x17003F4D RID: 16205
		// (get) Token: 0x0600D022 RID: 53282 RVA: 0x0052CCF8 File Offset: 0x0052AEF8
		public DateTime LockedDate
		{
			get
			{
				object obj = this.Properties["vti_sourcecontroltimecheckedout"];
				if (this.LockType == SPFile.SPLockType.None || obj == null)
				{
					throw SPFileLockException.MakeGenericException(this, SPFileLockExceptionType.NoLockExists);
				}
				return (DateTime)obj;
			}
		}

		// Token: 0x17003F4E RID: 16206
		// (get) Token: 0x0600D023 RID: 53283 RVA: 0x0052CD30 File Offset: 0x0052AF30
		public DateTime LockExpires
		{
			get
			{
				object obj = this.Properties["vti_sourcecontrollockexpiresvalue"];
				if (this.LockType == SPFile.SPLockType.None || obj == null)
				{
					throw SPFileLockException.MakeGenericException(this, SPFileLockExceptionType.NoLockExists);
				}
				return (DateTime)obj;
			}
		}

		// Token: 0x17003F4F RID: 16207
		// (get) Token: 0x0600D024 RID: 53284 RVA: 0x0052CD68 File Offset: 0x0052AF68
		[ClientCallable]
		[ClientCallableConstraint(Type = ClientCallableConstraintType.Custom, Value = "MUST return null if there is no lock.", FixedId = "1")]
		public SPUser LockedByUser
		{
			[ClientCallableExceptionConstraint(FixedId = "filenotfound", Condition = "File cannot be found.", ErrorType = typeof(FileNotFoundException))]
			get
			{
				object obj = this.Properties["vti_sourcecontrolcheckedoutby"];
				if (this.LockType == SPFile.SPLockType.None || obj == null)
				{
					return null;
				}
				return this.Web.SiteUsers[(string)obj];
			}
		}

		// Token: 0x17003F50 RID: 16208
		// (get) Token: 0x0600D025 RID: 53285 RVA: 0x0052CDAA File Offset: 0x0052AFAA
		[Obsolete("SPFile.CheckOutStatus is obsolete. Use SPFile.CheckOutType instead.")]
		public SPFile.SPCheckOutStatus CheckOutStatus
		{
			get
			{
				if (this.CheckOutType == SPFile.SPCheckOutType.Online)
				{
					return SPFile.SPCheckOutStatus.LongTerm;
				}
				if (this.CheckOutType == SPFile.SPCheckOutType.Offline)
				{
					return SPFile.SPCheckOutStatus.LongTermOffline;
				}
				if (this.LockType != SPFile.SPLockType.None)
				{
					return SPFile.SPCheckOutStatus.ShortTerm;
				}
				return SPFile.SPCheckOutStatus.None;
			}
		}

		// Token: 0x17003F51 RID: 16209
		// (get) Token: 0x0600D026 RID: 53286 RVA: 0x0052CDD0 File Offset: 0x0052AFD0
		[ClientCallable]
		public SPFile.SPCheckOutType CheckOutType
		{
			get
			{
				object obj = this.Properties["vti_sourcecontrolcheckouttolocal"];
				if (obj == null || !this.Properties.ContainsKey("vti_sourcecontroltimecheckedout") || !this.Properties.ContainsKey("vti_sourcecontrolcheckedoutby"))
				{
					return SPFile.SPCheckOutType.None;
				}
				if ((string)obj == "true")
				{
					return SPFile.SPCheckOutType.Offline;
				}
				return SPFile.SPCheckOutType.Online;
			}
		}

		// Token: 0x17003F52 RID: 16210
		// (get) Token: 0x0600D027 RID: 53287 RVA: 0x0052CE2C File Offset: 0x0052B02C
		public DateTime CheckedOutDate
		{
			get
			{
				object obj = this.Properties["vti_sourcecontroltimecheckedout"];
				if (this.CheckOutType == SPFile.SPCheckOutType.None || obj == null)
				{
					throw SPFileCheckOutException.MakeGenericException(this, SPFileCheckOutExceptionType.NoCheckOutExists);
				}
				return (DateTime)obj;
			}
		}

		// Token: 0x17003F53 RID: 16211
		// (get) Token: 0x0600D028 RID: 53288 RVA: 0x0052CE64 File Offset: 0x0052B064
		[Obsolete("SPFile.CheckOutExpires is obsolete. Use SPFile.LockExpires instead.")]
		public DateTime CheckOutExpires
		{
			get
			{
				object obj = this.Properties["vti_sourcecontrollockexpiresvalue"];
				if (this.CheckOutType == SPFile.SPCheckOutType.None || obj == null)
				{
					throw SPFileCheckOutException.MakeGenericException(this, SPFileCheckOutExceptionType.NoCheckOutExists);
				}
				return (DateTime)obj;
			}
		}

		// Token: 0x17003F54 RID: 16212
		// (get) Token: 0x0600D029 RID: 53289 RVA: 0x0052CE9C File Offset: 0x0052B09C
		[Obsolete("SPFile.CheckedOutBy is obsolete.  Use SPFile.LockedByUser or SPFile.CheckedOutByUser instead.")]
		public SPUser CheckedOutBy
		{
			get
			{
				object obj = this.Properties["vti_sourcecontrolcheckedoutby"];
				if (obj == null)
				{
					return null;
				}
				return this.Web.SiteUsers[(string)obj];
			}
		}

		// Token: 0x17003F55 RID: 16213
		// (get) Token: 0x0600D02A RID: 53290 RVA: 0x0052CED8 File Offset: 0x0052B0D8
		[ClientCallable]
		public SPUser CheckedOutByUser
		{
			get
			{
				object obj = this.Properties["vti_sourcecontrolcheckedoutby"];
				if (this.CheckOutType == SPFile.SPCheckOutType.None || obj == null)
				{
					return null;
				}
				return this.Web.SiteUsers[(string)obj];
			}
		}

		// Token: 0x17003F56 RID: 16214
		// (get) Token: 0x0600D02B RID: 53291 RVA: 0x0052CF1C File Offset: 0x0052B11C
		[ClientCallableConstraint(Type = ClientCallableConstraintType.MaxLength, Value = 1023)]
		[ClientCallable]
		public string CheckInComment
		{
			get
			{
				string text = (string)this.Properties["vti_sourcecontrolcheckincomment"];
				if (text == null)
				{
					text = "";
				}
				return text;
			}
		}

		// Token: 0x17003F57 RID: 16215
		// (get) Token: 0x0600D02C RID: 53292 RVA: 0x0052CF49 File Offset: 0x0052B149
		internal string LockedByUserIdentity
		{
			get
			{
				if (this.Web.Site.WebApplication.UseClaimsAuthentication)
				{
					return this.LockedByUser.Name.ToString();
				}
				return this.LockedByUser.LoginName.ToString();
			}
		}

		// Token: 0x17003F58 RID: 16216
		// (get) Token: 0x0600D02D RID: 53293 RVA: 0x0052CF83 File Offset: 0x0052B183
		internal string CheckedOutByUserIdentity
		{
			get
			{
				if (this.Web.Site.WebApplication.UseClaimsAuthentication)
				{
					return this.CheckedOutByUser.Name.ToString();
				}
				return this.CheckedOutByUser.LoginName.ToString();
			}
		}

		// Token: 0x17003F59 RID: 16217
		// (get) Token: 0x0600D02E RID: 53294 RVA: 0x0052CFBD File Offset: 0x0052B1BD
		public string Generator
		{
			get
			{
				return (string)this.Properties["vti_generator"];
			}
		}

		// Token: 0x17003F5A RID: 16218
		// (get) Token: 0x0600D02F RID: 53295 RVA: 0x0052CFD4 File Offset: 0x0052B1D4
		public string CharSetName
		{
			get
			{
				return (string)this.Properties["vti_charset"];
			}
		}

		// Token: 0x17003F5B RID: 16219
		// (get) Token: 0x0600D030 RID: 53296 RVA: 0x0052CFEB File Offset: 0x0052B1EB
		public string ProgID
		{
			get
			{
				return (string)this.Properties["vti_progid"];
			}
		}

		// Token: 0x17003F5C RID: 16220
		// (get) Token: 0x0600D031 RID: 53297 RVA: 0x0052D002 File Offset: 0x0052B202
		[ClientCallable]
		public int UIVersion
		{
			[ClientCallableExceptionConstraint(FixedId = "FileNotFound", ErrorType = typeof(FileNotFoundException), Condition = "File cannot be found.")]
			get
			{
				return SPFileVersionCollection.VersionIdFromObject(this.Properties);
			}
		}

		// Token: 0x17003F5D RID: 16221
		// (get) Token: 0x0600D032 RID: 53298 RVA: 0x0052D00F File Offset: 0x0052B20F
		[ClientCallable]
		public int MajorVersion
		{
			[ClientCallableExceptionConstraint(FixedId = "FileNotFound", ErrorType = typeof(FileNotFoundException), Condition = "File cannot be found.")]
			get
			{
				return this.UIVersion / SPFile.MAX_MINORVERSION;
			}
		}

		// Token: 0x17003F5E RID: 16222
		// (get) Token: 0x0600D033 RID: 53299 RVA: 0x0052D01D File Offset: 0x0052B21D
		[ClientCallable]
		public int MinorVersion
		{
			[ClientCallableExceptionConstraint(FixedId = "FileNotFound", ErrorType = typeof(FileNotFoundException), Condition = "File cannot be found.")]
			get
			{
				return this.UIVersion % SPFile.MAX_MINORVERSION;
			}
		}

		// Token: 0x17003F5F RID: 16223
		// (get) Token: 0x0600D034 RID: 53300 RVA: 0x0052D02C File Offset: 0x0052B22C
		[ClientCallable]
		[ClientCallableConstraint(Type = ClientCallableConstraintType.NotNull)]
		public string UIVersionLabel
		{
			[ClientCallableExceptionConstraint(FixedId = "FileNotFound", ErrorType = typeof(FileNotFoundException), Condition = "File cannot be found.")]
			get
			{
				return this.MajorVersion.ToString() + '.' + this.MinorVersion.ToString();
			}
		}

		// Token: 0x17003F60 RID: 16224
		// (get) Token: 0x0600D035 RID: 53301 RVA: 0x0052D061 File Offset: 0x0052B261
		[ClientCallable]
		internal SPFileVersionEventCollection VersionEvents
		{
			get
			{
				if (this.m_versionEvents == null)
				{
					this.m_versionEvents = new SPFileVersionEventCollection(this);
				}
				return this.m_versionEvents;
			}
		}

		// Token: 0x17003F61 RID: 16225
		// (get) Token: 0x0600D036 RID: 53302 RVA: 0x0052D07D File Offset: 0x0052B27D
		internal SPFileCollection Files
		{
			get
			{
				this.EnsureParentFileCollection();
				return this.m_Files;
			}
		}

		// Token: 0x17003F62 RID: 16226
		// (get) Token: 0x0600D037 RID: 53303 RVA: 0x0052D08B File Offset: 0x0052B28B
		internal SPFolder CachedParentFolder
		{
			get
			{
				if (this.m_parentFolder == null)
				{
					this.m_parentFolder = this.ParentFolder;
				}
				return this.m_parentFolder;
			}
		}

		// Token: 0x17003F63 RID: 16227
		// (get) Token: 0x0600D038 RID: 53304 RVA: 0x0052D0A8 File Offset: 0x0052B2A8
		public SPFolder ParentFolder
		{
			get
			{
				if (this.m_Files != null)
				{
					return this.m_Files.Folder;
				}
				int num = SPResourcePath.GetDecodedUrlOrDefault(this.Path).LastIndexOf('/');
				if (-1 == num)
				{
					return this.Web.RootFolder;
				}
				SPResourcePath spresourcePath = SPResourcePath.FromDecodedUrl(SPResourcePath.GetDecodedUrlOrDefault(this.Path).Substring(0, num));
				return this.Web.GetFolder(spresourcePath);
			}
		}

		// Token: 0x17003F64 RID: 16228
		// (get) Token: 0x0600D039 RID: 53305 RVA: 0x0052D110 File Offset: 0x0052B310
		[PoundPercentUnsafe(Message = "Use Path instead", ID = "4bfb69d4-33a9-4a8d-881d-2fdbffbb0634", AlternateNotImplemented = false)]
		public string Url
		{
			get
			{
				if (this.m_strUncanoicalWebRelativeUrl != null)
				{
					return this.m_strUncanoicalWebRelativeUrl;
				}
				return SPResourcePath.GetDecodedUrlOrDefault(this.Path);
			}
		}

		// Token: 0x17003F65 RID: 16229
		// (get) Token: 0x0600D03A RID: 53306 RVA: 0x0052D12C File Offset: 0x0052B32C
		public SPResourcePath Path
		{
			get
			{
				this.EnsureWebRelativeUrl();
				return this.m_strWebRelativeUrl;
			}
		}

		// Token: 0x17003F66 RID: 16230
		// (get) Token: 0x0600D03B RID: 53307 RVA: 0x0052D13A File Offset: 0x0052B33A
		internal SPResourcePath FullPath
		{
			get
			{
				return SPUrlUtility.CombineUrl(this.Web.Path, this.Path);
			}
		}

		// Token: 0x17003F67 RID: 16231
		// (get) Token: 0x0600D03C RID: 53308 RVA: 0x0052D154 File Offset: 0x0052B354
		// (set) Token: 0x0600D03D RID: 53309 RVA: 0x0052D1B1 File Offset: 0x0052B3B1
		[ClientCallable]
		public Guid UniqueId
		{
			get
			{
				if (this.m_uniqueId == Guid.Empty)
				{
					if (this.m_htProperties != null)
					{
						string text = this.m_htProperties["vti_replid"].ToString().Substring(4);
						this.m_uniqueId = new Guid(text);
					}
					else
					{
						this.EnsureUniqueId();
					}
				}
				return this.m_uniqueId;
			}
			internal set
			{
				if (this.m_uniqueId == Guid.Empty)
				{
					this.m_uniqueId = value;
				}
			}
		}

		// Token: 0x17003F68 RID: 16232
		// (get) Token: 0x0600D03E RID: 53310 RVA: 0x0052D1CC File Offset: 0x0052B3CC
		internal Guid UniqueIdOrNew
		{
			get
			{
				if (!this.Exists)
				{
					return this.NewDocId;
				}
				return this.UniqueId;
			}
		}

		// Token: 0x17003F69 RID: 16233
		// (get) Token: 0x0600D03F RID: 53311 RVA: 0x0052D1E3 File Offset: 0x0052B3E3
		internal Guid ParentId
		{
			get
			{
				if (this.m_parentId == null)
				{
					this.m_parentId = new Guid?(new Guid((string)this.Properties["vti_parentid"]));
				}
				return this.m_parentId.Value;
			}
		}

		// Token: 0x17003F6A RID: 16234
		// (get) Token: 0x0600D040 RID: 53312 RVA: 0x0052D222 File Offset: 0x0052B422
		[PoundPercentUnsafe(ID = "a1293b94-8865-4d4d-98a6-11b20bf9f52c", Message = "Use LinkingUri instead")]
		[ClientCallableConstraint(Type = ClientCallableConstraintType.NotNull)]
		[ClientCallable]
		public string LinkingUrl
		{
			get
			{
				return this.GetLinkingUrlInternal(false);
			}
		}

		// Token: 0x17003F6B RID: 16235
		// (get) Token: 0x0600D041 RID: 53313 RVA: 0x0052D22C File Offset: 0x0052B42C
		[ClientCallable]
		[ClientCallableConstraint(Type = ClientCallableConstraintType.NotNull)]
		public Uri LinkingUri
		{
			get
			{
				string linkingUrlInternal = this.GetLinkingUrlInternal(true);
				if (string.IsNullOrEmpty(linkingUrlInternal))
				{
					return null;
				}
				return new Uri(linkingUrlInternal);
			}
		}

		// Token: 0x0600D042 RID: 53314 RVA: 0x0052D254 File Offset: 0x0052B454
		private string GetLinkingUrlInternal(bool encode)
		{
			string text = (encode ? SPUtility.GetServerFileRedirectForLinking2(this.Web, this.Web.GetServerRelativeUrlFromUrl(this.Path, true, false), this.ProgID, this.ProgID, this.UniqueId, false, null) : SPUtility.GetServerFileRedirectForLinking2(this.Web, this.Web.GetServerRelativeUrlFromUrl(this.Url), this.ProgID, this.ProgID, this.UniqueId, false));
			if (SPRequestModule.IsCsomRestRequest(HttpContext.Current))
			{
				string text2 = global::System.IO.Path.GetExtension(this.Name);
				if (text2 == null)
				{
					text2 = string.Empty;
				}
				if (text == null)
				{
					ULS.SendTraceTag(5834566U, ULSCat.msoulscat_WSS_Files, ULSTraceLevel.Medium, "LinkingUrl CSOM request for non-redirecting file type: {0}", new object[] { text2 });
				}
				else
				{
					ULS.SendTraceTag(5834567U, ULSCat.msoulscat_WSS_Files, ULSTraceLevel.Medium, "LinkingUrl CSOM request for redirecting file type: {0} Redirect: {1}", new object[] { text2, text });
				}
			}
			if (text == null)
			{
				return string.Empty;
			}
			return text;
		}

		// Token: 0x17003F6C RID: 16236
		// (get) Token: 0x0600D043 RID: 53315 RVA: 0x0052D34C File Offset: 0x0052B54C
		[ClientCallable]
		[ClientCallableConstraint(Type = ClientCallableConstraintType.NotNull)]
		[ClientCallableConstraint(Type = ClientCallableConstraintType.ServerRelativeUrl)]
		[PoundPercentUnsafe(Message = "Use ServerRelativePath instead", ID = "a1ff5589-a86b-4def-a230-952b687944bd", AlternateNotImplemented = false)]
		public string ServerRelativeUrl
		{
			get
			{
				if (this.Web.ServerRelativeUrl == "/")
				{
					return this.Web.ServerRelativeUrl + this.Url;
				}
				return this.Web.ServerRelativeUrl + "/" + this.Url;
			}
		}

		// Token: 0x17003F6D RID: 16237
		// (get) Token: 0x0600D044 RID: 53316 RVA: 0x0052D3A4 File Offset: 0x0052B5A4
		[ClientCallableProperty(IsBeta = true, ExcludeFromDefaultRetrieve = true)]
		public SPResourcePath ServerRelativePath
		{
			get
			{
				if (this.Web.ServerRelativeUrl == "/")
				{
					return SPResourcePath.Concat(this.Web.ServerRelativePath, this.Path);
				}
				return SPResourcePath.Concat(this.Web.ServerRelativePath, SPResourcePath.DirectorySeparator, this.Path);
			}
		}

		// Token: 0x17003F6E RID: 16238
		// (get) Token: 0x0600D045 RID: 53317 RVA: 0x0052D3FA File Offset: 0x0052B5FA
		[PoundPercentUnsafe(ID = "84b03d49-433e-4675-8c81-45bd5395adc9", AlternateNotImplemented = true)]
		internal string FullUrl
		{
			get
			{
				return this.Web.Url + '/' + this.Url;
			}
		}

		// Token: 0x17003F6F RID: 16239
		// (get) Token: 0x0600D046 RID: 53318 RVA: 0x0052D419 File Offset: 0x0052B619
		internal string CanonicalId
		{
			get
			{
				return SPObjectFactory.GetFileCanonicalId(this);
			}
		}

		// Token: 0x17003F70 RID: 16240
		// (get) Token: 0x0600D047 RID: 53319 RVA: 0x0052D421 File Offset: 0x0052B621
		[PoundPercentUnsafe(ID = "fb551de2-6edc-4f36-a180-137ebc8cb031", AlternateNotImplemented = true)]
		public string IconUrl
		{
			get
			{
				if (this.m_strIconUrl == null)
				{
					this.GetIconUrl();
				}
				return this.m_strIconUrl;
			}
		}

		// Token: 0x17003F71 RID: 16241
		// (get) Token: 0x0600D048 RID: 53320 RVA: 0x0052D437 File Offset: 0x0052B637
		[ClientCallableConstraint(Type = ClientCallableConstraintType.NotNull)]
		[ClientCallable]
		[ClientCallableConstraint(Type = ClientCallableConstraintType.MaxLength, Value = 260)]
		public string Name
		{
			[ClientCallableExceptionConstraint(FixedId = "filenotfound", Condition = "File cannot be found.", ErrorType = typeof(FileNotFoundException))]
			get
			{
				return global::System.IO.Path.GetFileName(SPResourcePath.ToDecodedUrl(this.Path));
			}
		}

		// Token: 0x17003F72 RID: 16242
		// (get) Token: 0x0600D049 RID: 53321 RVA: 0x0052D44C File Offset: 0x0052B64C
		internal int DocVersion
		{
			get
			{
				if (this.m_docVersion == null)
				{
					object obj = this.Properties["vti_docstoreversion"];
					if (obj != null)
					{
						this.m_docVersion = new int?((int)obj);
					}
					else
					{
						this.m_docVersion = new int?(-1);
					}
				}
				return this.m_docVersion.Value;
			}
		}

		// Token: 0x17003F73 RID: 16243
		// (get) Token: 0x0600D04A RID: 53322 RVA: 0x0052D4A4 File Offset: 0x0052B6A4
		internal int MetaInfoVersion
		{
			get
			{
				object obj = this.Properties["vti_metainfoversion"];
				if (obj != null)
				{
					return (int)obj;
				}
				return -1;
			}
		}

		// Token: 0x17003F74 RID: 16244
		// (get) Token: 0x0600D04B RID: 53323 RVA: 0x0052D4D0 File Offset: 0x0052B6D0
		internal int InternalVersion
		{
			get
			{
				object obj = this.Properties["vti_internalversion"];
				if (obj != null)
				{
					return (int)obj;
				}
				return -1;
			}
		}

		// Token: 0x17003F75 RID: 16245
		// (get) Token: 0x0600D04C RID: 53324 RVA: 0x0052D4FC File Offset: 0x0052B6FC
		internal long NextBSN
		{
			get
			{
				if (this.m_nextBSN == null)
				{
					this.m_nextBSN = new long?(long.Parse((string)this.Properties["vti_nextbsn"], CultureInfo.InvariantCulture));
				}
				return this.m_nextBSN.Value;
			}
		}

		// Token: 0x17003F76 RID: 16246
		// (get) Token: 0x0600D04D RID: 53325 RVA: 0x0052D54C File Offset: 0x0052B74C
		internal long NextBSNAllocated
		{
			get
			{
				if (this.m_nextBSNAllocated == null && this.Properties.ContainsKey("vti_nextbsnallocated"))
				{
					this.m_nextBSNAllocated = new long?(long.Parse((string)this.Properties["vti_nextbsnallocated"], CultureInfo.InvariantCulture));
				}
				if (this.m_nextBSNAllocated != null)
				{
					return this.m_nextBSNAllocated.Value;
				}
				return this.NextBSN;
			}
		}

		// Token: 0x17003F77 RID: 16247
		// (get) Token: 0x0600D04E RID: 53326 RVA: 0x0052D5C1 File Offset: 0x0052B7C1
		[SubsetCallableExcludeMember(SubsetCallableExcludeMemberType.PerSpec)]
		internal SPFileStreamSchema StreamSchema
		{
			get
			{
				if (this.m_sourceSchema == null)
				{
					this.m_sourceSchema = new SPFileStreamSchema?((SPFileStreamSchema)global::System.Convert.ToByte(this.Properties["vti_streamschema"], CultureInfo.InvariantCulture));
				}
				return this.m_sourceSchema.Value;
			}
		}

		// Token: 0x17003F78 RID: 16248
		// (get) Token: 0x0600D04F RID: 53327 RVA: 0x0052D600 File Offset: 0x0052B800
		[SubsetCallableExcludeMember(SubsetCallableExcludeMemberType.DebugOnly)]
		internal SPFileBITSStreamInfo LastBITSCommit
		{
			get
			{
				string text = (string)this.Properties["vti_lastbitscommit"];
				if (string.IsNullOrEmpty(text))
				{
					ULS.SendTraceTag(9188448U, ULSCat.msoulscat_WSS_Files, ULSTraceLevel.Unexpected, "MKEY_LastBITSCommit property is null or empty");
					return null;
				}
				SPFileBITSStreamInfo spfileBITSStreamInfo = SPFileBITSStreamInfo.FromString(text);
				if (spfileBITSStreamInfo == null)
				{
					ULS.SendTraceTag(9188449U, ULSCat.msoulscat_WSS_Files, ULSTraceLevel.Unexpected, "SPFileBITSStreamInfo object is null");
				}
				return spfileBITSStreamInfo;
			}
		}

		// Token: 0x17003F79 RID: 16249
		// (get) Token: 0x0600D050 RID: 53328 RVA: 0x0052D664 File Offset: 0x0052B864
		internal byte[] XorHash
		{
			get
			{
				return SPFile.GetHashFromStreamHash((string)this.Properties["vti_streamhash"]);
			}
		}

		// Token: 0x17003F7A RID: 16250
		// (get) Token: 0x0600D051 RID: 53329 RVA: 0x0052D680 File Offset: 0x0052B880
		[ClientCallable]
		internal string ContentTag
		{
			get
			{
				if (this.m_contentTag == null)
				{
					this.m_contentTag = (string)this.Properties["vti_contenttag"];
				}
				return this.m_contentTag;
			}
		}

		// Token: 0x0600D052 RID: 53330 RVA: 0x0052D6AC File Offset: 0x0052B8AC
		internal string GetBSNTagForPartition(byte partition)
		{
			if (PartitionDefinition.Get(partition) == null)
			{
				throw SPUtility.GetStandardArgumentException("partition");
			}
			long num;
			if (partition == PartitionDefinition.Content.SqlId)
			{
				num = this.NextBSN;
			}
			else if (partition == PartitionDefinition.ContentAlloc.SqlId)
			{
				num = this.NextBSNAllocated;
			}
			else if (partition == PartitionDefinition.Preview.SqlId && this.Web.Site.ContentDatabase.SupportsBSNAllocatorsTable)
			{
				num = this.PreviewNextBSN;
			}
			else if (partition == PartitionDefinition.DocVizPreview.SqlId && this.Web.Site.ContentDatabase.SupportsBSNAllocatorsTable)
			{
				num = this.DocVizNextBSN;
			}
			else if (partition == PartitionDefinition.DurableStreamMetadata.SqlId && this.Web.Site.ContentDatabase.SupportsCoauthPartition)
			{
				num = this.DurableStreamMetadataNextBSN;
			}
			else if (partition == PartitionDefinition.CoauthSignallingData.SqlId && this.Web.Site.ContentDatabase.SupportsCoauthPartition)
			{
				num = this.CoauthMetadataNextBSN;
			}
			else
			{
				num = this.MetadataNextBSN;
			}
			return SPFile.GenerateBSNTag(this.UniqueId, num, this.TimeLastWritten.Ticks, this.ContentTagIsDirty);
		}

		// Token: 0x17003F7B RID: 16251
		// (get) Token: 0x0600D053 RID: 53331 RVA: 0x0052D7DC File Offset: 0x0052B9DC
		internal int ContentVersion
		{
			get
			{
				if (this.m_contentVer == null)
				{
					object obj = this.Properties["vti_contentversion"];
					if (obj != null)
					{
						this.m_contentVer = new int?((int)obj);
					}
					else
					{
						this.m_contentVer = new int?(-1);
					}
				}
				return this.m_contentVer.Value;
			}
		}

		// Token: 0x17003F7C RID: 16252
		// (get) Token: 0x0600D054 RID: 53332 RVA: 0x0052D834 File Offset: 0x0052BA34
		internal bool ContentTagIsDirty
		{
			get
			{
				if (this.m_contentVersionIsDirty == null)
				{
					object obj = this.Properties["vti_contentversionisdirty"];
					if (obj != null)
					{
						this.m_contentVersionIsDirty = new bool?(!((string)obj == "false"));
					}
				}
				return this.m_contentVersionIsDirty.Value;
			}
		}

		// Token: 0x17003F7D RID: 16253
		// (get) Token: 0x0600D055 RID: 53333 RVA: 0x0052D890 File Offset: 0x0052BA90
		internal ulong BlobSequenceNumber
		{
			get
			{
				if (this.m_bsn == 0UL)
				{
					string text = (string)this.Properties["vti_bsn"];
					if (!string.IsNullOrEmpty(text))
					{
						this.m_bsn = ulong.Parse(text, CultureInfo.InvariantCulture);
					}
				}
				return this.m_bsn;
			}
		}

		// Token: 0x17003F7E RID: 16254
		// (get) Token: 0x0600D056 RID: 53334 RVA: 0x0052D8DC File Offset: 0x0052BADC
		public bool RequiresCheckout
		{
			get
			{
				SPDocumentLibrary documentLibrary = this.DocumentLibrary;
				return documentLibrary != null && documentLibrary.ForceCheckout;
			}
		}

		// Token: 0x17003F7F RID: 16255
		// (get) Token: 0x0600D057 RID: 53335 RVA: 0x0052D8FC File Offset: 0x0052BAFC
		public SPDocumentLibrary DocumentLibrary
		{
			get
			{
				if (this.m_doclib == null)
				{
					Guid documentLibraryId = this.DocumentLibraryId;
					if (documentLibraryId == Guid.Empty)
					{
						this.m_doclib = null;
					}
					else
					{
						this.m_doclib = this.Web.Lists.GetListById(documentLibraryId, false) as SPDocumentLibrary;
					}
				}
				return this.m_doclib;
			}
		}

		// Token: 0x17003F80 RID: 16256
		// (get) Token: 0x0600D058 RID: 53336 RVA: 0x0052D951 File Offset: 0x0052BB51
		[ClientCallableConstraint(Type = ClientCallableConstraintType.NotNull)]
		[ClientCallable]
		public SPFileVersionCollection Versions
		{
			get
			{
				if (this.m_FileVersions == null)
				{
					this.m_FileVersions = new SPFileVersionCollection(this.Web, this);
				}
				return this.m_FileVersions;
			}
		}

		// Token: 0x0600D059 RID: 53337 RVA: 0x0052D973 File Offset: 0x0052BB73
		internal SPFileVersionCollection GetVersionsForLevel(SPFileLevel lvl)
		{
			return new SPFileVersionCollection(this.Web, this, lvl);
		}

		// Token: 0x17003F81 RID: 16257
		// (get) Token: 0x0600D05A RID: 53338 RVA: 0x0052D984 File Offset: 0x0052BB84
		[SuppressPoundPercentUnsafeRef(new string[] { "a1ff5589-a86b-4def-a230-952b687944bd", "048e464b-691f-4f51-9b05-809ce40d6a7f" })]
		public SPListItem Item
		{
			get
			{
				if (this.m_Item == null)
				{
					if (this.m_Files == null)
					{
						this.m_Item = this.Web.GetItem(this.ServerRelativePath, true, false, false, new string[0]);
					}
					else
					{
						this.m_Item = this.m_Files.Folder.GetItem(this.ServerRelativePath, new string[0]);
					}
				}
				return this.m_Item;
			}
		}

		// Token: 0x0600D05B RID: 53339 RVA: 0x0052D9EB File Offset: 0x0052BBEB
		internal void InitializeItem(SPListItem item)
		{
			if (this.m_Item == null && item != null)
			{
				this.m_Item = item;
			}
		}

		// Token: 0x0600D05C RID: 53340 RVA: 0x0052DA00 File Offset: 0x0052BC00
		public SPListItem GetListItem(params string[] fields)
		{
			if (fields == null)
			{
				throw SPUtility.GetStandardArgumentNullException("fields");
			}
			if (this.m_Item == null)
			{
				if (this.m_Files == null)
				{
					this.m_Item = this.Web.GetItem(this.ServerRelativePath, true, false, false, fields);
				}
				else
				{
					this.m_Item = this.m_Files.Folder.GetItem(this.ServerRelativePath, fields);
				}
			}
			return this.m_Item;
		}

		// Token: 0x17003F82 RID: 16258
		// (get) Token: 0x0600D05D RID: 53341 RVA: 0x0052DA6C File Offset: 0x0052BC6C
		[ClientCallable]
		public SPListItem ListItemAllFields
		{
			get
			{
				if (this.m_Item == null)
				{
					if (this.m_Files == null)
					{
						this.m_Item = this.Web.GetItem(this.ServerRelativePath, true, false, false, new string[0]);
					}
					else
					{
						this.m_Item = this.m_Files.Folder.GetItem(this.ServerRelativePath, new string[0]);
					}
				}
				return this.m_Item;
			}
		}

		// Token: 0x17003F83 RID: 16259
		// (get) Token: 0x0600D05E RID: 53342 RVA: 0x0052DAD3 File Offset: 0x0052BCD3
		public bool InDocumentLibrary
		{
			get
			{
				return Guid.Empty != this.DocumentLibraryId;
			}
		}

		// Token: 0x17003F84 RID: 16260
		// (get) Token: 0x0600D05F RID: 53343 RVA: 0x0052DAE8 File Offset: 0x0052BCE8
		[ClientCallableProperty(Name = "ListId", ExcludeFromDefaultRetrieve = true)]
		internal Guid DocumentLibraryId
		{
			get
			{
				if (this.m_docLibGuid == Guid.Empty)
				{
					if (this.m_htProperties != null)
					{
						string text = (string)this.m_htProperties["vti_listid"];
						if (!string.IsNullOrEmpty(text))
						{
							Guid.TryParse(text, out this.m_docLibGuid);
						}
					}
					if (this.m_docLibGuid == Guid.Empty)
					{
						if (this.m_Files != null)
						{
							this.m_docLibGuid = this.m_Files.DocumentLibraryId;
						}
						else
						{
							string containingList = this.Web.Request.GetContainingList(this.Web.Url, SPResourcePath.ToStorePath(this.Path), true, true);
							if (!string.IsNullOrEmpty(containingList))
							{
								this.m_docLibGuid = new Guid(containingList);
							}
						}
					}
				}
				return this.m_docLibGuid;
			}
		}

		// Token: 0x17003F85 RID: 16261
		// (get) Token: 0x0600D060 RID: 53344 RVA: 0x0052DBAD File Offset: 0x0052BDAD
		[ClientCallableProperty(ExcludeFromDefaultRetrieve = true)]
		internal Guid WebId
		{
			get
			{
				return this.Web.ID;
			}
		}

		// Token: 0x17003F86 RID: 16262
		// (get) Token: 0x0600D061 RID: 53345 RVA: 0x0052DBBA File Offset: 0x0052BDBA
		[ClientCallableProperty(ExcludeFromDefaultRetrieve = true)]
		internal Guid SiteId
		{
			get
			{
				return this.Web.Site.ID;
			}
		}

		// Token: 0x0600D062 RID: 53346 RVA: 0x0052DBCC File Offset: 0x0052BDCC
		internal SPList GetContainingList()
		{
			SPList splist = null;
			string containingList = this.Web.Request.GetContainingList(this.Web.Url, SPResourcePath.ToStorePath(this.Path), true, this.InDocumentLibrary);
			if (!string.IsNullOrEmpty(containingList))
			{
				splist = this.Web.Lists[new Guid(containingList)];
			}
			return splist;
		}

		// Token: 0x17003F87 RID: 16263
		// (get) Token: 0x0600D063 RID: 53347 RVA: 0x0052DC29 File Offset: 0x0052BE29
		[ClientCallable]
		public SPFileLevel Level
		{
			[ClientCallableExceptionConstraint(FixedId = "filenotfound", Condition = "File cannot be found.", ErrorType = typeof(FileNotFoundException))]
			get
			{
				if (this.m_iLevel == null)
				{
					this.m_iLevel = new SPFileLevel?((SPFileLevel)((int)this.Properties["vti_level"]));
				}
				return this.m_iLevel.Value;
			}
		}

		// Token: 0x17003F88 RID: 16264
		// (get) Token: 0x0600D064 RID: 53348 RVA: 0x0052DC64 File Offset: 0x0052BE64
		internal SPFileLevel? LevelOrNullIfNotExist
		{
			get
			{
				if (!this.Exists)
				{
					return null;
				}
				return new SPFileLevel?(this.Level);
			}
		}

		// Token: 0x17003F89 RID: 16265
		// (get) Token: 0x0600D065 RID: 53349 RVA: 0x0052DC8E File Offset: 0x0052BE8E
		[SubsetCallableIncludeObsoleteMember]
		[Obsolete("This member is obsolete.", false)]
		public bool IsConvertedFile
		{
			get
			{
				return !string.IsNullOrEmpty(this.SourceLeafName);
			}
		}

		// Token: 0x17003F8A RID: 16266
		// (get) Token: 0x0600D066 RID: 53350 RVA: 0x0052DCA0 File Offset: 0x0052BEA0
		[SubsetCallableIncludeObsoleteMember]
		[Obsolete("This member is obsolete.", false)]
		public string SourceLeafName
		{
			get
			{
				if (!this.m_bTriedToGetParentLeafName)
				{
					this.m_bTriedToGetParentLeafName = true;
					if (this.Properties["vti_dtparentleafname"] != null)
					{
						this.m_strParentLeafName = (string)this.Properties["vti_dtparentleafname"];
					}
				}
				return this.m_strParentLeafName;
			}
		}

		// Token: 0x17003F8B RID: 16267
		// (get) Token: 0x0600D067 RID: 53351 RVA: 0x0052DCF0 File Offset: 0x0052BEF0
		[Obsolete("This member is obsolete.", false)]
		[SubsetCallableIncludeObsoleteMember]
		public int SourceUIVersion
		{
			get
			{
				if (this.m_TransformParentUIVersion == -2)
				{
					if (this.Properties["vti_dtparentversion"] != null)
					{
						this.m_TransformParentUIVersion = (int)this.Properties["vti_dtparentversion"];
					}
					else
					{
						this.m_TransformParentUIVersion = -1;
					}
				}
				return this.m_TransformParentUIVersion;
			}
		}

		// Token: 0x17003F8C RID: 16268
		// (get) Token: 0x0600D068 RID: 53352 RVA: 0x0052DD44 File Offset: 0x0052BF44
		[SubsetCallableIncludeObsoleteMember]
		[Obsolete("This member is obsolete.", false)]
		public Guid GeneratingConverterId
		{
			get
			{
				if (!this.m_bTriedToGetGeneratingTransformerId)
				{
					this.m_bTriedToGetGeneratingTransformerId = true;
					if (this.Properties["vti_dttransformerid"] != null)
					{
						this.m_GeneratingTransformerId = new Guid(this.Properties["vti_dttransformerid"].ToString());
					}
				}
				return this.m_GeneratingTransformerId;
			}
		}

		// Token: 0x17003F8D RID: 16269
		// (get) Token: 0x0600D069 RID: 53353 RVA: 0x0052DD98 File Offset: 0x0052BF98
		[SubsetCallableIncludeObsoleteMember]
		[Obsolete("This member is obsolete.", false)]
		public SPFile SourceFile
		{
			get
			{
				if (!this.m_bTriedToGetTransformParent)
				{
					this.m_bTriedToGetTransformParent = true;
					if (this.IsConvertedFile)
					{
						try
						{
							this.m_TransformParent = this.Files[this.SourceLeafName];
						}
						catch (ArgumentException)
						{
							this.m_TransformParent = null;
						}
						if (this.m_TransformParent != null && this.m_TransformParent.UIVersion != this.SourceUIVersion)
						{
							this.m_TransformParent = null;
						}
					}
				}
				return this.m_TransformParent;
			}
		}

		// Token: 0x17003F8E RID: 16270
		// (get) Token: 0x0600D06A RID: 53354 RVA: 0x0052DE18 File Offset: 0x0052C018
		public SPWeb Web
		{
			get
			{
				return this.m_Web;
			}
		}

		// Token: 0x17003F8F RID: 16271
		// (get) Token: 0x0600D06B RID: 53355 RVA: 0x0052DE20 File Offset: 0x0052C020
		private Guid WebIdForAuditing
		{
			get
			{
				return this.m_webIdForAuditing;
			}
		}

		// Token: 0x17003F90 RID: 16272
		// (get) Token: 0x0600D06C RID: 53356 RVA: 0x0052DE28 File Offset: 0x0052C028
		public bool ServerRedirected
		{
			get
			{
				return this.ServerRedirectedUrl != null;
			}
		}

		// Token: 0x17003F91 RID: 16273
		// (get) Token: 0x0600D06D RID: 53357 RVA: 0x0052DE36 File Offset: 0x0052C036
		[SuppressPoundPercentUnsafeRef(new string[] { "4bfb69d4-33a9-4a8d-881d-2fdbffbb0634" })]
		internal string ServerRedirectedUrl
		{
			get
			{
				return SPUtility.MapToServerFileRedirect(this.Web, this.Web.GetServerRelativeUrlFromUrl(this.Path, true, false), this.ProgID, new Guid?(this.UniqueId), false, -1);
			}
		}

		// Token: 0x0600D06E RID: 53358 RVA: 0x0052DE6C File Offset: 0x0052C06C
		[SubsetCallableExcludeMember(SubsetCallableExcludeMemberType.UnsupportedSPType)]
		[ClientCallableMethod(OperationType = OperationType.Read)]
		public string GetWOPIFrameUrl(SPWOPIFrameAction action)
		{
			if (!this.InDocumentLibrary)
			{
				return string.Empty;
			}
			switch (action)
			{
			case SPWOPIFrameAction.View:
				return SPWOPIHost.GetFrameUrl(this, SPWOPIAction.View);
			case SPWOPIFrameAction.Edit:
				return SPWOPIHost.GetFrameUrl(this, SPWOPIAction.Edit);
			case SPWOPIFrameAction.MobileView:
				return SPWOPIHost.GetFrameUrl(this, SPWOPIAction.MobileView);
			case SPWOPIFrameAction.InteractivePreview:
				return SPWOPIHost.GetFrameUrl(this, SPWOPIAction.InteractivePreview);
			default:
				return string.Empty;
			}
		}

		// Token: 0x17003F92 RID: 16274
		// (get) Token: 0x0600D06F RID: 53359 RVA: 0x0052DEC7 File Offset: 0x0052C0C7
		public bool IsIRMed
		{
			get
			{
				return this.EffectiveInformationRightsManagementSettings != null;
			}
		}

		// Token: 0x17003F93 RID: 16275
		// (get) Token: 0x0600D070 RID: 53360 RVA: 0x0052DED8 File Offset: 0x0052C0D8
		// (set) Token: 0x0600D071 RID: 53361 RVA: 0x0052DF44 File Offset: 0x0052C144
		[ClientCallable(IsBeta = true)]
		public bool IrmEnabled
		{
			get
			{
				Guid guid = Guid.Empty;
				if (this.Web.Site.SiteSubscription != null)
				{
					guid = this.Web.Site.SiteSubscription.Id.Id;
				}
				if (!SPInformationRightsManagementFileSettings.IsFlightingEnabledForUser(guid))
				{
					return false;
				}
				object property = this.GetProperty("vti_irm_IrmEnabled");
				return property != null && property is int && (int)property == 2;
			}
			set
			{
				Guid guid = Guid.Empty;
				if (this.Web.Site.SiteSubscription != null)
				{
					guid = this.Web.Site.SiteSubscription.Id.Id;
				}
				if (!SPInformationRightsManagementFileSettings.IsFlightingEnabledForUser(guid))
				{
					throw new NotImplementedException();
				}
				if (this.GetContainingList() == null)
				{
					throw new NotSupportedException();
				}
				this.SetProperty("vti_irm_IrmEnabled", value ? 2 : 0);
				this.SetProperty("vti_irm_IrmCopyFromLicense", 0);
			}
		}

		// Token: 0x17003F94 RID: 16276
		// (get) Token: 0x0600D072 RID: 53362 RVA: 0x0052DFC8 File Offset: 0x0052C1C8
		internal bool IrmEnabledByPolicy
		{
			get
			{
				Guid guid = Guid.Empty;
				if (this.Web.Site.SiteSubscription != null)
				{
					guid = this.Web.Site.SiteSubscription.Id.Id;
				}
				if (!SPInformationRightsManagementFileSettings.IsFlightingEnabledForPolicy(guid))
				{
					return false;
				}
				object property = this.GetProperty("vti_irm_dlp_IrmEnabled");
				return property != null && property is int && (int)property == 2;
			}
		}

		// Token: 0x17003F95 RID: 16277
		// (get) Token: 0x0600D073 RID: 53363 RVA: 0x0052E034 File Offset: 0x0052C234
		[ClientCallable(IsBeta = true)]
		[SubsetCallableExcludeMember(SubsetCallableExcludeMemberType.PerSpec)]
		public SPInformationRightsManagementFileSettings InformationRightsManagementSettings
		{
			get
			{
				return new SPInformationRightsManagementFileSettings(this, false);
			}
		}

		// Token: 0x17003F96 RID: 16278
		// (get) Token: 0x0600D074 RID: 53364 RVA: 0x0052E040 File Offset: 0x0052C240
		[ClientCallable(IsBeta = true)]
		[SubsetCallableExcludeMember(SubsetCallableExcludeMemberType.PerSpec)]
		public SPEffectiveInformationRightsManagementSettings EffectiveInformationRightsManagementSettings
		{
			get
			{
				if (this.Web.Request.FIrmProtectorFor(SPResourcePath.ToStorePath(this.ServerRelativePath)) && SPIrmSettingsHelper.IsSiteSubscriptionIrmEnabled(this.Web.Site))
				{
					if (this.IrmEnabledByPolicy)
					{
						return new SPEffectiveInformationRightsManagementSettings(this, true);
					}
					SPList containingList = this.GetContainingList();
					if (containingList != null && containingList.IrmEnabled)
					{
						return new SPEffectiveInformationRightsManagementSettings(containingList);
					}
					if (this.IrmEnabled)
					{
						return new SPEffectiveInformationRightsManagementSettings(this, false);
					}
				}
				return null;
			}
		}

		// Token: 0x17003F97 RID: 16279
		// (get) Token: 0x0600D075 RID: 53365 RVA: 0x0052E0B8 File Offset: 0x0052C2B8
		internal bool StreamInLine
		{
			get
			{
				bool flag = false;
				Guid id = this.Web.Site.ID;
				Guid uniqueId = this.UniqueId;
				SqlSession sqlSession = this.Web.Site.SqlSession;
				int num = 1;
				int num2 = 1;
				int num3 = 0;
				int num4 = 62914560;
				try
				{
					using (SPSqlCommand spsqlCommand = SPStoredProceduresContent.proc_GetDocStreamsForABS(new Guid?(id), new Guid?(uniqueId), new int?(num3), new int?(num4), new int?(num), new int?(num2), new Guid?(uniqueId), new byte?(0), new long?(0L)))
					{
						using (new SPSecurityOnOperationScope(SPSecurity.SPOperationCode.ReadOnlyOpenPermissionCheck, new SPNoCheckSecurableObject()))
						{
							using (SqlDataReader sqlDataReader = sqlSession.ExecuteReader(spsqlCommand, CommandBehavior.SequentialAccess))
							{
								while (sqlDataReader.Read())
								{
									flag = true;
								}
							}
						}
						if (spsqlCommand.ReturnValue != 0)
						{
							throw SPException.FromWin32(spsqlCommand.ReturnValue);
						}
					}
				}
				catch (SqlException ex)
				{
					ULS.SendTraceTag(4846422U, ULSCat.msoulscat_WSS_Database, ULSTraceLevel.High, "Failed to get the stream out from Site {0} with exception: {1}", new object[]
					{
						id.ToString(),
						ex.ToString()
					});
				}
				return flag;
			}
		}

		// Token: 0x17003F98 RID: 16280
		// (get) Token: 0x0600D076 RID: 53366 RVA: 0x0052E228 File Offset: 0x0052C428
		[SubsetCallableExcludeMember(SubsetCallableExcludeMemberType.PerSpec)]
		public bool IsSharedAccessRequested
		{
			get
			{
				return CobaltUtils.IsFileCoauthoring(this);
			}
		}

		// Token: 0x17003F99 RID: 16281
		// (get) Token: 0x0600D077 RID: 53367 RVA: 0x0052E230 File Offset: 0x0052C430
		public SPEventReceiverDefinitionCollection EventReceivers
		{
			get
			{
				return new SPEventReceiverDefinitionCollection(this);
			}
		}

		// Token: 0x0600D078 RID: 53368 RVA: 0x0052E245 File Offset: 0x0052C445
		internal static byte[] GetHashFromStreamHash(string hexStr)
		{
			if (string.IsNullOrWhiteSpace(hexStr))
			{
				return null;
			}
			return SPFile.GetHashFromStreamHash(SPUtility.HexStringToByteArray(hexStr));
		}

		// Token: 0x0600D079 RID: 53369 RVA: 0x0052E25C File Offset: 0x0052C45C
		internal static byte[] GetHashFromStreamHash(byte[] bytes)
		{
			if (bytes == null)
			{
				ULS.SendTraceTag(9240971U, ULSCat.msoulscat_WSS_Files, ULSTraceLevel.Monitorable, "SPFile.GetHashFromStreamHash: bytes is null.");
				return null;
			}
			int i = 0;
			while (i < bytes.Length)
			{
				switch (bytes[i])
				{
				case 0:
					i += 21;
					break;
				case 1:
					i += 21;
					break;
				case 2:
				{
					if (i + 20 + 1 > bytes.Length)
					{
						throw new InvalidOperationException();
					}
					byte[] array = new byte[20];
					Array.ConstrainedCopy(bytes, i + 1, array, 0, 20);
					return array;
				}
				default:
					return null;
				}
			}
			ULS.SendTraceTag(6410509U, ULSCat.msoulscat_WSS_Files, ULSTraceLevel.Monitorable, "SPFile.GetHashFromStreamHash failed to get hash.");
			return null;
		}

		// Token: 0x0600D07A RID: 53370 RVA: 0x0052E2F8 File Offset: 0x0052C4F8
		[ClientCallableMethod(ClientLibraryTargets = ClientLibraryTargets.RESTful)]
		internal void UpdateVirusInfo(SPVirusCheckStatus virusStatus, string virusMessage, string etagToCheck)
		{
			int num;
			SPFile.ValidateCaller(out num);
			this.UpdateVirusInfoInternal(virusStatus, num, virusMessage, etagToCheck);
		}

		// Token: 0x0600D07B RID: 53371 RVA: 0x0052E318 File Offset: 0x0052C518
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
			Guid guid = Guid.NewGuid();
			int num;
			ETagFlags etagFlags;
			this.Web.Request.ParseETag(etagToCheck, out num, out guid, out etagFlags);
			if (!this.Web.DoesUserHavePermissions(SPBasePermissions.ManageWeb))
			{
				ULS.SendTraceTag(22824010U, ULSCat.msoulscat_WSS_Files, ULSTraceLevel.Medium, "UpdateVirusInfo: Current user does not have ManageWeb permissions.");
				throw new UnauthorizedAccessException("Current user does not have ManageWeb permissions.");
			}
			this.UpdateVirusInfoCore(virusStatus, virusMessage, -1, num, null);
		}

		// Token: 0x0600D07C RID: 53372 RVA: 0x0052E3C8 File Offset: 0x0052C5C8
		private static void ValidateCaller(out int virusVendorId)
		{
			virusVendorId = -1;
			if (SPAppRequestContext.Current == null && !SPApplicationRequestHelper.IsOAuthRequest(HttpContext.Current))
			{
				ULS.SendTraceTag(22824011U, ULSCat.msoulscat_WSS_Files, ULSTraceLevel.Medium, "UpdateVirusInfo: SPAppRequestContext.Current is null");
				throw new UnauthorizedAccessException("SPAppRequestContext.Current is null.");
			}
			if (!SPUtility.IsAppWithFullControl())
			{
				ULS.SendTraceTag(22824012U, ULSCat.msoulscat_WSS_Files, ULSTraceLevel.Medium, "UpdateVirusInfo: Current AppContext does not have FullControl privileges");
				throw new UnauthorizedAccessException("Current AppContext does not have FullControl privileges.");
			}
			if (!string.Equals(SPAppRequestContext.Current.ClientId, "00000007-0000-0ff1-ce00-000000000000", StringComparison.OrdinalIgnoreCase))
			{
				ULS.SendTraceTag(22824013U, ULSCat.msoulscat_WSS_Files, ULSTraceLevel.Medium, "UpdateVirusInfo: Current AppContext is not part of allowed callers.");
				throw new UnauthorizedAccessException("Current AppContext is not part of allowed callers.");
			}
		}

		// Token: 0x0600D07D RID: 53373 RVA: 0x0052E46C File Offset: 0x0052C66C
		[SuppressPoundPercentUnsafeRef(new string[] { "4bfb69d4-33a9-4a8d-881d-2fdbffbb0634" })]
		internal void UpdateVirusInfoCore(SPVirusCheckStatus status, string message, int vendorId, int etagToCheck, byte[] virusInfoEx)
		{
			try
			{
				if (!SPKillSwitch.IsActivated(SPFile.UpdateVirusInfoUseNativeCodeKillSwitch, "7/20/2017", "SNAP_UpdateVirusInfoUseNativeCode"))
				{
					this.Web.Request.UpdateVirusInfo(SPResourcePath.ToStorePath(this.Web.Path), this.UniqueId, (byte)this.Level, (uint)etagToCheck, this.NextBSN, (byte)status, message, (uint)vendorId, (uint)this.UIVersion, this.DocumentLibraryId, SPResourcePath.ToStorePath(this.ServerRelativePath), ref virusInfoEx);
				}
				else
				{
					long nextBSN = this.NextBSN;
					ULS.SendTraceTag(2428935U, ULSCat.msoulscat_WSS_Files, (SPAntivirusSettings.HResultFromStatus(status) != 0) ? ULSTraceLevel.Medium : ULSTraceLevel.Verbose, "Virus status for UpdateVirusInfo({0}): {1}", new object[] { this.Url, status });
					using (SPSqlCommand spsqlCommand = SPStoredProceduresContent.proc_UpdateVirusInfo(new Guid?(this.Web.Site.ID), new Guid?(this.UniqueId), new byte?((byte)this.Level), new int?(etagToCheck), new long?(nextBSN), new long?(1L), new byte?((byte)this.StreamSchema), new int?(vendorId), new byte?((byte)status), message, virusInfoEx, new bool?(false), new int?((int)this.Length)))
					{
						this.Web.Site.SqlSession.ExecuteNonQuery(spsqlCommand);
						if (spsqlCommand.ReturnValue != 0)
						{
							throw SPException.FromWin32(spsqlCommand.ReturnValue);
						}
					}
				}
			}
			catch (Exception ex)
			{
				throw this.MakeException(ex);
			}
			finally
			{
				this.DirtyThisFileObject();
			}
		}

		// Token: 0x0600D07E RID: 53374 RVA: 0x0052E634 File Offset: 0x0052C834
		[SubsetCallableExcludeMember(SubsetCallableExcludeMemberType.InternalInterface)]
		void ISPFileSyncObject.Update(string matchingETag, Guid originatorId, bool updateNoVersion, bool useIncomingCreatedTime, out string newETag)
		{
			this.UpdateInternalCore(false, false, true, useIncomingCreatedTime, matchingETag, null, out newETag, originatorId, true, updateNoVersion);
		}

		// Token: 0x0600D07F RID: 53375 RVA: 0x0052E657 File Offset: 0x0052C857
		[ClientCallable]
		public void Update()
		{
			this.UpdateInternal(false, false, null);
		}

		// Token: 0x0600D080 RID: 53376 RVA: 0x0052E664 File Offset: 0x0052C864
		internal void Update(SPFileUpdateInformation parameters)
		{
			string text = null;
			this.UpdateInternalCore(parameters.MigrationSemantics, parameters.SystemUpdate, parameters.UseIncomingLastModifiedTime, parameters.UseIncomingCreatedTime, parameters.MatchingETag, parameters.CheckLockId, out text, parameters.OriginatorId, parameters.IncrementItemVersion, parameters.UpdateNoVersion);
		}

		// Token: 0x0600D081 RID: 53377 RVA: 0x0052E6B4 File Offset: 0x0052C8B4
		internal void UpdateInternal(bool migrationSemantics, bool reGhost = false, string checkLockId = null)
		{
			string text = null;
			this.UpdateInternalCore(migrationSemantics, reGhost, false, false, null, checkLockId, out text, default(Guid), true, false);
		}

		// Token: 0x0600D082 RID: 53378 RVA: 0x0052E6DC File Offset: 0x0052C8DC
		[SubsetCallableExcludeMember(SubsetCallableExcludeMemberType.DebugOnly)]
		internal void SystemUpdate(string eTag, bool incrementItemVersion)
		{
			string text;
			this.UpdateInternalCore(true, true, false, false, eTag, null, out text, default(Guid), incrementItemVersion, false);
		}

		// Token: 0x0600D083 RID: 53379 RVA: 0x0052E704 File Offset: 0x0052C904
		[SubsetCallableExcludeMember(SubsetCallableExcludeMemberType.DebugOnly)]
		internal void UpdateInternalCore(bool migrationSemantics, bool systemUpdate, bool useIncomingLastModifiedTime, bool useIncomingCreatedTime, string matchingETag, string checkLockId, out string newETag, Guid originatorId = default(Guid), bool incrementItemVersion = true, bool updateNoVersion = false)
		{
			newETag = null;
			if (this.m_htProperties != null)
			{
				try
				{
					SPUtility.UpdateArrayFromHashtable(ref this.m_PropertyArray, this.m_htProperties);
				}
				catch (Exception ex)
				{
					this.DirtyThisFileObject();
					throw this.MakeException(ex);
				}
				this.UpdateSpecificProperties(this.m_PropertyArray, migrationSemantics, systemUpdate, useIncomingLastModifiedTime, useIncomingCreatedTime, matchingETag, checkLockId, out newETag, originatorId, incrementItemVersion, updateNoVersion);
			}
		}

		// Token: 0x0600D084 RID: 53380 RVA: 0x0052E76C File Offset: 0x0052C96C
		[SubsetCallableExcludeMember(SubsetCallableExcludeMemberType.DebugOnly)]
		internal void UpdateSpecificProperties(object propertyArray, bool migrationSemantics, bool systemUpdate, bool useIncomingLastModifiedTime, bool useIncomingCreatedTime, string matchingETag, string checkLockId, out string newETag, Guid originatorId, bool incrementItemVersion, bool updateNoVersion)
		{
			byte b = 0;
			try
			{
				this.Web.Request.UpdateFileOrFolderProperties(SPResourcePath.ToStorePath(this.Web.Path), SPResourcePath.ToStorePath(this.Path), checkLockId, propertyArray, migrationSemantics, systemUpdate, useIncomingLastModifiedTime, useIncomingCreatedTime, incrementItemVersion, matchingETag, ref originatorId, updateNoVersion, out newETag, out b);
			}
			catch (Exception ex)
			{
				newETag = null;
				throw this.MakeException(ex);
			}
			finally
			{
				if (b == 0)
				{
					this.m_iLevel = null;
				}
				else
				{
					this.m_iLevel = new SPFileLevel?((SPFileLevel)b);
				}
				this.DirtyThisFileObject();
			}
		}

		// Token: 0x0600D085 RID: 53381 RVA: 0x0052E80C File Offset: 0x0052CA0C
		[SuppressPoundPercentUnsafeRef(new string[] { "4bfb69d4-33a9-4a8d-881d-2fdbffbb0634" })]
		private void EnsureParentFileCollection()
		{
			if (this.m_Files != null)
			{
				return;
			}
			this.m_Files = this.ParentFolder.Files;
			this.m_Index = this.m_Files[this.Url].m_Index;
		}

		// Token: 0x0600D086 RID: 53382 RVA: 0x0052E844 File Offset: 0x0052CA44
		[SuppressPoundPercentUnsafeRef(new string[] { "4bfb69d4-33a9-4a8d-881d-2fdbffbb0634" })]
		[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
		public override string ToString()
		{
			return this.Url;
		}

		// Token: 0x0600D087 RID: 53383 RVA: 0x0052E84C File Offset: 0x0052CA4C
		public void MoveTo(string newUrl)
		{
			string text = Microsoft.SharePoint.WebPartPages.Utility.CanonicalizeFullOrRelativeUrl(newUrl, true);
			SPResourcePath spresourcePath = SPResourcePath.FromDecodedUrlUnsafe(text, false);
			string text2;
			this.MoveCopyInternal(spresourcePath, (MoveUrlFlags)0, true, null, Guid.Empty, out text2, false);
		}

		// Token: 0x0600D088 RID: 53384 RVA: 0x0052E87C File Offset: 0x0052CA7C
		public void MoveTo(string newUrl, bool bOverWrite)
		{
			string text = Microsoft.SharePoint.WebPartPages.Utility.CanonicalizeFullOrRelativeUrl(newUrl, true);
			SPResourcePath spresourcePath = SPResourcePath.FromDecodedUrl(text);
			string text2;
			this.MoveCopyInternal(spresourcePath, bOverWrite ? MoveUrlFlags.Overwrite : ((MoveUrlFlags)0), true, null, Guid.Empty, out text2, false);
		}

		// Token: 0x0600D089 RID: 53385 RVA: 0x0052E8B0 File Offset: 0x0052CAB0
		[ClientCallableExceptionConstraint(FixedId = "5", ErrorType = typeof(SPFileLockException), ErrorCode = -2147018894, Condition = "There is a shared lock on the file")]
		[ClientCallable]
		[ClientCallableExceptionConstraint(FixedId = "4", ErrorType = typeof(SPFileLockException), ErrorCode = -2147018887, Condition = "There is an exclusive lock on the file")]
		[PoundPercentUnsafe(Message = "Use MoveTo(SPResourcePath newPath, SPMoveOperations moveOperations) instead", ID = "d54bd1b4-b68e-47b9-a9ff-970e1b1ef70b")]
		[ClientCallableExceptionConstraint(FixedId = "7", ErrorType = typeof(SPFileLockException), ErrorCode = -2147024729, Condition = "The file is not locked")]
		public void MoveTo([ClientCallableConstraint(FixedId = "11", Type = ClientCallableConstraintType.RelativeOrAbsoluteUrl)] [ClientCallableConstraint(FixedId = "10", Type = ClientCallableConstraintType.NotNull)] string newUrl, [ClientCallableConstraint(FixedId = "12", Type = ClientCallableConstraintType.Custom, Value = "MUST be MoveOperations.Overwrite OR MoveOperations.AllowBrokenThickets")] SPMoveOperations flags)
		{
			this.ValidateMoveOperationFlags(flags, SPMoveOperations.Overwrite | SPMoveOperations.AllowBrokenThickets);
			string text = Microsoft.SharePoint.WebPartPages.Utility.CanonicalizeFullOrRelativeUrl(newUrl, true);
			SPResourcePath spresourcePath = SPResourcePath.FromDecodedUrl(text);
			this.MoveTo(spresourcePath, flags);
		}

		// Token: 0x0600D08A RID: 53386 RVA: 0x0052E8E0 File Offset: 0x0052CAE0
		[ClientCallable(Name = "MoveToUsingPath", IsBeta = true)]
		[ClientCallableExceptionConstraint(FixedId = "5", ErrorType = typeof(SPFileLockException), ErrorCode = -2147018894, Condition = "There is a shared lock on the file")]
		[ClientCallableExceptionConstraint(FixedId = "7", ErrorType = typeof(SPFileLockException), ErrorCode = -2147024729, Condition = "The file is not locked")]
		[ClientCallableExceptionConstraint(FixedId = "4", ErrorType = typeof(SPFileLockException), ErrorCode = -2147018887, Condition = "There is an exclusive lock on the file")]
		public void MoveTo([ClientCallableParameter(RESTfulParameterSource = RESTfulParameterSource.Path)] [ClientCallableConstraint(FixedId = "10", Type = ClientCallableConstraintType.NotNull)] SPResourcePath newPath, [ClientCallableConstraint(FixedId = "12", Type = ClientCallableConstraintType.Custom, Value = "MUST be MoveOperations.Overwrite OR MoveOperations.AllowBrokenThickets")] SPMoveOperations moveOperations)
		{
			this.ValidateMoveOperationFlags(moveOperations, SPMoveOperations.Overwrite | SPMoveOperations.AllowBrokenThickets);
			string text;
			this.MoveCopyInternal(newPath, (MoveUrlFlags)moveOperations, true, null, Guid.Empty, out text, false);
		}

		// Token: 0x0600D08B RID: 53387 RVA: 0x0052E908 File Offset: 0x0052CB08
		[PoundPercentUnsafe(Message = "Use MoveTo(SPResourcePath newPath, SPMoveOperations moveOperations, bool requireWebFilePermission) instead", ID = "4c3648da-4319-42cb-86d4-113f1b75977a")]
		[SubsetCallableExcludeMember(SubsetCallableExcludeMemberType.PerSpec)]
		public void MoveTo(string newUrl, SPMoveOperations flags, bool requireWebFilePermission)
		{
			this.ValidateMoveOperationFlags(flags, SPMoveOperations.Overwrite | SPMoveOperations.AllowBrokenThickets | SPMoveOperations.BypassApprovePermission);
			string text = Microsoft.SharePoint.WebPartPages.Utility.CanonicalizeFullOrRelativeUrl(newUrl, true);
			SPResourcePath spresourcePath = SPResourcePath.FromDecodedUrl(text);
			this.MoveTo(spresourcePath, flags, requireWebFilePermission);
		}

		// Token: 0x0600D08C RID: 53388 RVA: 0x0052E938 File Offset: 0x0052CB38
		[SubsetCallableExcludeMember(SubsetCallableExcludeMemberType.PerSpec)]
		public void MoveTo(SPResourcePath newPath, SPMoveOperations moveOperations, bool requireWebFilePermission)
		{
			this.ValidateMoveOperationFlags(moveOperations, SPMoveOperations.Overwrite | SPMoveOperations.AllowBrokenThickets | SPMoveOperations.BypassApprovePermission);
			string text;
			this.MoveCopyInternal(newPath, (MoveUrlFlags)moveOperations, requireWebFilePermission, null, Guid.Empty, out text, false);
		}

		// Token: 0x0600D08D RID: 53389 RVA: 0x0052E960 File Offset: 0x0052CB60
		[SubsetCallableExcludeMember(SubsetCallableExcludeMemberType.InternalInterface)]
		void ISPFileSyncObject.MoveTo(SPResourcePath newUrl, string etagMatch, Guid originatorId, out string newETag, SPList list)
		{
			this.MoveCopyInternal(newUrl, (MoveUrlFlags)0, true, etagMatch, originatorId, out newETag, SyncPolicySettings.CanUploadFilesWithNoExecuteFlag(list));
		}

		// Token: 0x0600D08E RID: 53390 RVA: 0x0052E978 File Offset: 0x0052CB78
		public void CopyTo(string strNewUrl)
		{
			string text = Microsoft.SharePoint.WebPartPages.Utility.CanonicalizeFullOrRelativeUrl(strNewUrl, true);
			SPResourcePath spresourcePath = SPResourcePath.FromDecodedUrl(text);
			string text2;
			this.MoveCopyInternal(spresourcePath, MoveUrlFlags.IsCopy, true, null, Guid.Empty, out text2, false);
		}

		// Token: 0x0600D08F RID: 53391 RVA: 0x0052E9A8 File Offset: 0x0052CBA8
		[ClientCallableExceptionConstraint(FixedId = "5", ErrorType = typeof(SPFileLockException), ErrorCode = -2147018894, Condition = "There is a shared lock on the file")]
		[ClientCallableExceptionConstraint(FixedId = "4", ErrorType = typeof(SPFileLockException), ErrorCode = -2147018887, Condition = "There is an exclusive lock on the file")]
		[ClientCallable]
		[ClientCallableExceptionConstraint(FixedId = "7", ErrorType = typeof(SPFileLockException), ErrorCode = -2147024729, Condition = "The file is not locked")]
		[PoundPercentUnsafe(Message = "Use CopyTo(SPResourcePath newPath, bool overwrite) instead", ID = "ac949bbf-52e2-429f-94eb-7994b9e99789")]
		public void CopyTo([ClientCallableConstraint(Type = ClientCallableConstraintType.RelativeOrAbsoluteUrl)] [ClientCallableConstraint(Type = ClientCallableConstraintType.NotNull)] string strNewUrl, bool bOverWrite)
		{
			string text = Microsoft.SharePoint.WebPartPages.Utility.CanonicalizeFullOrRelativeUrl(strNewUrl, true);
			SPResourcePath spresourcePath = SPResourcePath.FromDecodedUrl(text);
			this.CopyTo(spresourcePath, bOverWrite);
		}

		// Token: 0x0600D090 RID: 53392 RVA: 0x0052E9CC File Offset: 0x0052CBCC
		[ClientCallableExceptionConstraint(FixedId = "4", ErrorType = typeof(SPFileLockException), ErrorCode = -2147018887, Condition = "There is an exclusive lock on the file")]
		[ClientCallableExceptionConstraint(FixedId = "7", ErrorType = typeof(SPFileLockException), ErrorCode = -2147024729, Condition = "The file is not locked")]
		[ClientCallableExceptionConstraint(FixedId = "5", ErrorType = typeof(SPFileLockException), ErrorCode = -2147018894, Condition = "There is a shared lock on the file")]
		[ClientCallable(Name = "CopyToUsingPath", IsBeta = true)]
		public void CopyTo([ClientCallableParameter(RESTfulParameterSource = RESTfulParameterSource.Path)] [ClientCallableConstraint(Type = ClientCallableConstraintType.NotNull)] SPResourcePath newPath, bool bOverWrite)
		{
			string text;
			this.MoveCopyInternal(newPath, MoveUrlFlags.IsCopy | (bOverWrite ? MoveUrlFlags.Overwrite : ((MoveUrlFlags)0)), true, null, Guid.Empty, out text, false);
		}

		// Token: 0x0600D091 RID: 53393 RVA: 0x0052E9F4 File Offset: 0x0052CBF4
		public void CopyTo(SPResourcePath newPath, SPCopyOperations copyOperations)
		{
			SPCopyOperations spcopyOperations = SPCopyOperations.Overwrite | SPCopyOperations.IncludeVersions;
			string text;
			this.MoveCopyInternal(newPath, (MoveUrlFlags)((SPCopyOperations)2 | (copyOperations & spcopyOperations)), true, null, Guid.Empty, out text, false);
		}

		// Token: 0x0600D092 RID: 53394 RVA: 0x0052EA20 File Offset: 0x0052CC20
		internal void CopyToFormsDir(string strNewUrl, bool keepNewerDestination)
		{
			MoveUrlFlags moveUrlFlags = (MoveUrlFlags)7;
			if (keepNewerDestination)
			{
				moveUrlFlags |= MoveUrlFlags.OverwriteIfNewer;
			}
			if (this.Web != null && this.Web.CurrentUser != null && this.Web.CurrentUser.ID == 1073741823)
			{
				moveUrlFlags |= MoveUrlFlags.NoRecycleOnOverwrite;
			}
			string text = Microsoft.SharePoint.WebPartPages.Utility.CanonicalizeFullOrRelativeUrl(strNewUrl, true);
			SPResourcePath spresourcePath = SPResourcePath.FromDecodedUrl(text);
			string text2;
			this.MoveCopyInternal(spresourcePath, moveUrlFlags, true, null, Guid.Empty, out text2, false);
		}

		// Token: 0x0600D093 RID: 53395 RVA: 0x0052EA8C File Offset: 0x0052CC8C
		internal void CopyTo(SPResourcePath newUrl, string etagMatch, Guid originatorId, out string newETag, SPList list)
		{
			this.MoveCopyInternal(newUrl, MoveUrlFlags.IsCopy, true, etagMatch, originatorId, out newETag, SyncPolicySettings.CanUploadFilesWithNoExecuteFlag(list));
		}

		// Token: 0x0600D094 RID: 53396 RVA: 0x0052EAA4 File Offset: 0x0052CCA4
		[SuppressPoundPercentUnsafeRef(new string[] { "4bfb69d4-33a9-4a8d-881d-2fdbffbb0634", "84b03d49-433e-4675-8c81-45bd5395adc9" })]
		internal void MoveCopyInternal(SPResourcePath newUrl, MoveUrlFlags grf, bool requireWebFilePermission, string etagMatch, Guid originatorId, out string newETag, bool allowNoExecuteWebFileUpdate)
		{
			SPResourcePath webRelativeUrlFromUrl = this.Web.GetWebRelativeUrlFromUrl(newUrl, true, false);
			bool flag = (grf & MoveUrlFlags.IsCopy) != (MoveUrlFlags)0;
			bool flag2 = (grf & MoveUrlFlags.BypassApprovePermission) != (MoveUrlFlags)0;
			newETag = null;
			grf &= (MoveUrlFlags)(-65);
			if (requireWebFilePermission)
			{
				grf |= MoveUrlFlags.RequireWebFilePermission;
			}
			if (!flag && flag2)
			{
				SPListItem splistItem = ((this.m_Item == null) ? this.Web.GetItem(this.Path, true, false, false, new string[] { "_Level" }) : this.Item);
				if (splistItem != null && !splistItem.HasPublishedVersion)
				{
					grf |= MoveUrlFlags.BypassApprovePermission;
				}
			}
			try
			{
				using (SPAuditLog.SuppressActivityLoggingScope.CreateTargetedSuppression(this.FullUrl))
				{
					this.Web.Request.MoveUrl(this.Web.Url, SPResourcePath.ToStorePath(this.Path), SPResourcePath.ToStorePath(webRelativeUrlFromUrl), grf, etagMatch, ref originatorId, out newETag, allowNoExecuteWebFileUpdate);
				}
				if (flag)
				{
					SPFile.WriteFileActivityLog(this, SharePointAuditOperation.FileCopied, SPResourcePath.GetDecodedUrlOrDefault(webRelativeUrlFromUrl), null, null, default(Guid), default(Guid), false, null, null, 0L);
				}
				else
				{
					bool flag3;
					bool flag4;
					SPFile.CompareUrlPath(SPResourcePath.GetDecodedUrlOrDefault(this.m_strWebRelativeUrl), SPResourcePath.GetDecodedUrlOrDefault(webRelativeUrlFromUrl), out flag3, out flag4);
					if (!flag3)
					{
						SPFile.WriteFileActivityLog(this, SharePointAuditOperation.FileMoved, SPResourcePath.GetDecodedUrlOrDefault(webRelativeUrlFromUrl), null, null, default(Guid), default(Guid), false, null, null, 0L);
					}
					if (!flag4)
					{
						SPFile.WriteFileActivityLog(this, SharePointAuditOperation.FileRenamed, SPResourcePath.GetDecodedUrlOrDefault(webRelativeUrlFromUrl), null, null, default(Guid), default(Guid), false, null, null, 0L);
					}
					this.m_strWebRelativeUrl = webRelativeUrlFromUrl;
					this.m_strUncanoicalWebRelativeUrl = null;
					this.m_uniqueId = Guid.Empty;
				}
			}
			catch (Exception ex)
			{
				SPException ex2 = ex as SPException;
				if (ex2 == null || ex2.ErrorCode != -2130575257 || (grf & MoveUrlFlags.OverwriteIfNewer) == (MoveUrlFlags)0)
				{
					throw this.MakeException(ex);
				}
			}
			finally
			{
				this.m_iLevel = null;
				if (!flag)
				{
					this.DirtyFileCollection();
				}
				else
				{
					this.DirtyThisFileObject();
				}
			}
		}

		// Token: 0x0600D095 RID: 53397 RVA: 0x0052ECE4 File Offset: 0x0052CEE4
		private void ValidateMoveOperationFlags(SPMoveOperations flags, SPMoveOperations allowedFlags)
		{
			if (flags != (flags & allowedFlags))
			{
				ULS.SendTraceTag(943221626U, ULSCat.msoulscat_WSS_Files, ULSTraceLevel.Verbose, "Unknown flag passed to SPFile.MoveTo. {0}", new object[] { SPUtility.StackTraceString(1) });
				throw SPUtility.GetStandardArgumentException("flags");
			}
		}

		// Token: 0x0600D096 RID: 53398 RVA: 0x0052ED29 File Offset: 0x0052CF29
		public OfficialFileResult SendToOfficialFile(out string additionalInformation)
		{
			additionalInformation = null;
			return this.SendToOfficialFile((string)this.Item[SPBuiltInFieldId.ContentType], out additionalInformation);
		}

		// Token: 0x0600D097 RID: 53399 RVA: 0x0052ED4A File Offset: 0x0052CF4A
		public OfficialFileResult SendToOfficialFile(string recordSeries, out string additionalInformation)
		{
			return this.SendToOfficialFile(recordSeries, null, null, string.Empty, SPOfficialFileSubmissionMode.Manual, out additionalInformation);
		}

		// Token: 0x0600D098 RID: 53400 RVA: 0x0052ED5C File Offset: 0x0052CF5C
		[SubsetCallableExcludeMember(SubsetCallableExcludeMemberType.UnsupportedSPType)]
		public OfficialFileResult SendToOfficialFile(string recordSeries, SPOfficialFileHost targetHost, string submitterEmail, SPOfficialFileSubmissionMode submissionMode, out string additionalInformation)
		{
			OfficialFileResult officialFileResult;
			using (new SPMonitoredScope("Official File Sender", uint.MaxValue, new ISPScopedPerformanceMonitor[]
			{
				new SPSqlQueryCounter(100)
			}))
			{
				officialFileResult = this.SendToOfficialFile(recordSeries, targetHost, null, submitterEmail, submissionMode, out additionalInformation);
			}
			return officialFileResult;
		}

		// Token: 0x0600D099 RID: 53401 RVA: 0x0052EDB4 File Offset: 0x0052CFB4
		[SubsetCallableExcludeMember(SubsetCallableExcludeMemberType.UnsupportedSPType)]
		public OfficialFileResult SendToOfficialFile(string recordSeries, SPOfficialFileHost targetHost, RecordsRepositoryProperty[] rgofp, string submitterEmail, SPOfficialFileSubmissionMode submissionMode, out string additionalInformation)
		{
			string text = (string.IsNullOrEmpty(recordSeries) ? ((string)this.Item[SPBuiltInFieldId.ContentType]) : recordSeries);
			return OfficialFile.SubmitFile(this, text, rgofp, out additionalInformation, targetHost, submitterEmail, submissionMode);
		}

		// Token: 0x0600D09A RID: 53402 RVA: 0x0052EDF4 File Offset: 0x0052CFF4
		[SubsetCallableExcludeMember(SubsetCallableExcludeMemberType.UnsupportedSPType)]
		public static OfficialFileResult SendToOfficialFile(SPWeb web, Uri objectUrl, byte[] rgbFile, RecordsRepositoryProperty[] rgofp, string recordSeries, Uri destinationUrl, string submitterEmail, SPOfficialFileSubmissionMode submissionMode, SPFile.CustomFileSubmissionPostProcessing customProcessor, out string additionalInformation)
		{
			if (destinationUrl == null)
			{
				throw SPUtility.GetStandardArgumentNullException("destinationUrl");
			}
			return OfficialFile.SubmitFile(web, objectUrl, rgbFile, rgofp, recordSeries, out additionalInformation, new SPOfficialFileHost(false)
			{
				OfficialFileUrl = destinationUrl,
				Action = SPOfficialFileAction.Copy
			}, submitterEmail, customProcessor);
		}

		// Token: 0x0600D09B RID: 53403 RVA: 0x0052EE40 File Offset: 0x0052D040
		[SuppressPoundPercentUnsafeRef(new string[] { "4bfb69d4-33a9-4a8d-881d-2fdbffbb0634" })]
		public void ReplaceLink(string oldUrl, string newUrl)
		{
			try
			{
				this.Web.Request.PatchUrl(this.Web.Url, this.Url, oldUrl, newUrl, 0);
			}
			catch (Exception ex)
			{
				throw this.MakeException(ex);
			}
			finally
			{
				this.DirtyThisFileObject();
			}
		}

		// Token: 0x0600D09C RID: 53404 RVA: 0x0052EEA4 File Offset: 0x0052D0A4
		public byte[] OpenBinary()
		{
			return this.OpenBinary(SPOpenBinaryOptions.None);
		}

		// Token: 0x0600D09D RID: 53405 RVA: 0x0052EEB0 File Offset: 0x0052D0B0
		[SubsetCallableExcludeMember(SubsetCallableExcludeMemberType.UnsupportedSPType)]
		public byte[] OpenBinary(SPOpenBinaryOptions openOptions)
		{
			if (this.m_FileBuffer == null)
			{
				string text;
				string text2;
				using (Stream fileStream = this.GetFileStream((OpenBinaryFlags)openOptions, null, out text, out text2))
				{
					this.m_FileBuffer = new byte[fileStream.Length];
					int num = this.m_FileBuffer.Length;
					int num2 = 0;
					int num3;
					do
					{
						num3 = fileStream.Read(this.m_FileBuffer, num2, Math.Min(num, this.m_FileBuffer.Length - num2));
						num2 += num3;
					}
					while (num3 > 0 && num2 < this.m_FileBuffer.Length);
				}
			}
			return this.m_FileBuffer;
		}

		// Token: 0x0600D09E RID: 53406 RVA: 0x0052EF4C File Offset: 0x0052D14C
		public bool CanOpenFile(bool checkCanGetFileSource)
		{
			string text;
			return this.CanOpenFile(checkCanGetFileSource, out text);
		}

		// Token: 0x0600D09F RID: 53407 RVA: 0x0052EF64 File Offset: 0x0052D164
		public bool CanOpenFile(bool checkCanGetFileSource, out string eTag)
		{
			eTag = null;
			bool flag = false;
			OpenBinaryFlags openBinaryFlags = OpenBinaryFlags.OpenBinaryFlags_CheckPermissionOnly;
			if (!checkCanGetFileSource)
			{
				openBinaryFlags |= OpenBinaryFlags.OpenBinaryFlags_CheckHttpGetPermission;
			}
			using (new SPSecurity.SuppressAccessDeniedRedirectInScope())
			{
				try
				{
					string text;
					string text2;
					using (this.GetFileStream(openBinaryFlags, null, out text, out text2))
					{
						flag = true;
					}
					eTag = text;
				}
				catch (UnauthorizedAccessException)
				{
					flag = false;
				}
			}
			return flag;
		}

		// Token: 0x0600D0A0 RID: 53408 RVA: 0x0052EFE8 File Offset: 0x0052D1E8
		[SubsetCallableExcludeMember(SubsetCallableExcludeMemberType.MarshalByRefObject)]
		[ClientCallableMethod(OperationType = OperationType.Read, ClientLibraryTargets = ClientLibraryTargets.DotNetFramework | ClientLibraryTargets.Silverlight | ClientLibraryTargets.RESTful)]
		public Stream OpenBinaryStream()
		{
			return this.OpenBinaryStream(SPOpenBinaryOptions.None);
		}

		// Token: 0x0600D0A1 RID: 53409 RVA: 0x0052EFF4 File Offset: 0x0052D1F4
		[SubsetCallableExcludeMember(SubsetCallableExcludeMemberType.UnsupportedSPType)]
		public Stream OpenBinaryStream(SPOpenBinaryOptions openOptions)
		{
			string text;
			return this.OpenBinaryStream(openOptions, null, out text);
		}

		// Token: 0x0600D0A2 RID: 53410 RVA: 0x0052F00B File Offset: 0x0052D20B
		[ClientCallableMethod(OperationType = OperationType.Read, ClientLibraryTargets = ClientLibraryTargets.RESTful)]
		[SubsetCallableExcludeMember(SubsetCallableExcludeMemberType.UnsupportedSPType)]
		internal Stream OpenBinaryStreamWithOptions(SPOpenBinaryOptions openOptions)
		{
			return this.OpenBinaryStream(openOptions);
		}

		// Token: 0x0600D0A3 RID: 53411 RVA: 0x0052F014 File Offset: 0x0052D214
		[SubsetCallableExcludeMember(SubsetCallableExcludeMemberType.UnsupportedSPType)]
		public Stream OpenBinaryStream(SPOpenBinaryOptions openOptions, string etagNotMatch, out string etagNew)
		{
			string text;
			return this.OpenBinaryStream(openOptions, etagNotMatch, out etagNew, out text);
		}

		// Token: 0x0600D0A4 RID: 53412 RVA: 0x0052F02C File Offset: 0x0052D22C
		[SubsetCallableExcludeMember(SubsetCallableExcludeMemberType.MarshalByRefObject)]
		[SuppressPoundPercentUnsafeRef(new string[] { "84b03d49-433e-4675-8c81-45bd5395adc9" })]
		public Stream OpenBinaryStream(SPOpenBinaryOptions openOptions, string etagNotMatch, out string etagNew, out string contentTagNew)
		{
			OpenBinaryFlags openBinaryFlags = (OpenBinaryFlags)openOptions;
			bool flag = false;
			HttpRequest httpRequest = ((HttpContext.Current != null) ? HttpContext.Current.Request : null);
			if (httpRequest != null)
			{
				flag = SPUtility.IsScannerRequest(httpRequest);
				if (SPUtility.IsDownloadForAVScan(httpRequest))
				{
					openBinaryFlags |= OpenBinaryFlags.OpenBinaryFlags_ScannerDownload;
				}
			}
			Stream stream;
			using (SPMonitoredScopeFactory.Create(0U, ULSCat.msoulscat_WSS_Files, ULSTraceLevel.Verbose, "SPFile.OpenBinaryStream"))
			{
				using (SPAuditLog.SuppressActivityLoggingScope.CreateTargetedSuppression(this.FullUrl))
				{
					if (SPFile.KillDownloadaspxOptimizations)
					{
						stream = this.GetFileStream(openBinaryFlags, etagNotMatch, out etagNew, out contentTagNew);
					}
					else
					{
						SPVirusCheckStatus spvirusCheckStatus;
						int num;
						string text;
						SPFileInfo spfileInfo;
						Guid guid;
						stream = SPFile.GetFileStream(this.Web, this.Path, (SPFileLevel)0, openBinaryFlags, etagNotMatch, null, null, true, out spvirusCheckStatus, out num, out text, out etagNew, out contentTagNew, out spfileInfo, out guid, out this.m_webIdForAuditing);
						this.m_virusStatus = new SPVirusCheckStatus?(spvirusCheckStatus);
						this.m_virusVendorId = new int?(num);
						this.m_length = new long?(spfileInfo.oldStreamLen);
						this.m_etag = this.BuildETag(spfileInfo.docId, spfileInfo.etagVersion);
						this.m_contentTag = contentTagNew;
						this.m_exists = new bool?(spfileInfo.fileExists != 0);
						this.m_uniqueId = spfileInfo.docId;
						this.m_docLibGuid = guid;
					}
				}
				if (!flag)
				{
					SPFile.WriteFileActivityLog(this, SharePointAuditOperation.FileAccessed, null, null, null, default(Guid), default(Guid), false, 0L);
				}
			}
			return stream;
		}

		// Token: 0x0600D0A5 RID: 53413 RVA: 0x0052F1C4 File Offset: 0x0052D3C4
		[SuppressPoundPercentUnsafeRef(new string[] { "84b03d49-433e-4675-8c81-45bd5395adc9" })]
		[SubsetCallableExcludeMember(SubsetCallableExcludeMemberType.MarshalByRefObject)]
		internal void OpenBinaryStream(SPOpenBinaryOptions openOptions, string etagNotMatch, Microsoft.SharePoint.CoordinatedStreamBuffer.ISPFileStreamManager spMgr, out string etagNew, out string contentTagNew)
		{
			using (SPAuditLog.SuppressActivityLoggingScope.CreateTargetedSuppression(this.FullUrl))
			{
				OpenBinaryFlags openBinaryFlags = (OpenBinaryFlags)(openOptions & (SPOpenBinaryOptions)(-8193));
				if (this.SkipIrmChecks)
				{
					openBinaryFlags |= OpenBinaryFlags.OpenBinaryFlags_UnprotectedForSave;
				}
				SPFileInfo spfileInfo;
				SPFile.GetFileStream(this.Web, this.Path, (SPFileLevel)0, openBinaryFlags, etagNotMatch, spMgr, out etagNew, out contentTagNew, out spfileInfo, out this.m_webIdForAuditing);
			}
			SPFile.WriteFileActivityLog(this, SharePointAuditOperation.FileAccessed, null, null, null, default(Guid), default(Guid), false, 0L);
		}

		// Token: 0x0600D0A6 RID: 53414 RVA: 0x0052F258 File Offset: 0x0052D458
		[SubsetCallableExcludeMember(SubsetCallableExcludeMemberType.MarshalByRefObject)]
		[SuppressPoundPercentUnsafeRef(new string[] { "84b03d49-433e-4675-8c81-45bd5395adc9" })]
		public Stream OpenBinaryStream(SPOpenBinaryOptions openOptions, string etagNotMatch, SPFileRightsManagementSettings fileRightsManagementSettings, out string etagNew, out string contentTagNew)
		{
			Stream stream = null;
			using (SPAuditLog.SuppressActivityLoggingScope.CreateTargetedSuppression(this.FullUrl))
			{
				SPFileInfo spfileInfo;
				stream = SPFile.GetFileStream(this.Web, this.Path, (SPFileLevel)0, (OpenBinaryFlags)openOptions, etagNotMatch, null, fileRightsManagementSettings, out etagNew, out contentTagNew, out spfileInfo, out this.m_webIdForAuditing);
			}
			SPFile.WriteFileActivityLog(this, SharePointAuditOperation.FileAccessed, null, null, null, default(Guid), default(Guid), false, 0L);
			return stream;
		}

		// Token: 0x0600D0A7 RID: 53415 RVA: 0x0052F2D4 File Offset: 0x0052D4D4
		[SuppressPoundPercentUnsafeRef(new string[] { "84b03d49-433e-4675-8c81-45bd5395adc9" })]
		internal Stream OpenBinaryStream(SPFileOpenBinaryParameters param)
		{
			if (param == null)
			{
				throw new ArgumentNullException("param");
			}
			Stream fileStream;
			using (SPMonitoredScopeFactory.Create(0U, ULSCat.msoulscat_WSS_Files, ULSTraceLevel.Verbose, "SPFile.OpenBinaryStream"))
			{
				using (SPAuditLog.SuppressActivityLoggingScope.CreateTargetedSuppression(this.FullUrl))
				{
					SPVirusCheckStatus spvirusCheckStatus;
					int num;
					string text;
					string text2;
					string text3;
					SPFileInfo spfileInfo;
					Guid guid;
					fileStream = SPFile.GetFileStream(this.Web, this.Path, (SPFileLevel)0, param.OpenOptions, param.ETagNotMatch, null, param.RightsManagementSettings, param.ThrowOnVirusFound, out spvirusCheckStatus, out num, out text, out text2, out text3, out spfileInfo, out guid, out this.m_webIdForAuditing);
					param.VirusCheckStatus = spvirusCheckStatus;
					param.VirusCheckMessage = text;
					param.ETagNew = text2;
					param.ContentTagNew = text3;
					param.FileInfo = spfileInfo;
					if (!SPFile.KillDownloadaspxOptimizations)
					{
						this.m_virusStatus = new SPVirusCheckStatus?(spvirusCheckStatus);
						this.m_virusVendorId = new int?(num);
						this.m_length = new long?(spfileInfo.oldStreamLen);
						this.m_etag = this.BuildETag(spfileInfo.docId, spfileInfo.etagVersion);
						this.m_contentTag = text3;
						this.m_exists = new bool?(spfileInfo.fileExists != 0);
						this.m_uniqueId = spfileInfo.docId;
						this.m_docLibGuid = guid;
					}
				}
				SPFile.WriteFileActivityLog(this, SharePointAuditOperation.FileAccessed, null, null, null, default(Guid), default(Guid), false, 0L);
			}
			return fileStream;
		}

		// Token: 0x0600D0A8 RID: 53416 RVA: 0x0052F46C File Offset: 0x0052D66C
		private string BuildETag(Guid docId, int version)
		{
			string text;
			this.Web.Request.BuildETag(version, docId, ETagFlags.fetNone, out text);
			return text;
		}

		// Token: 0x0600D0A9 RID: 53417 RVA: 0x0052F490 File Offset: 0x0052D690
		public void SaveBinary(byte[] file)
		{
			using (Stream stream = new MemoryStream(file))
			{
				string text;
				this.SaveBinary(stream, false, false, null, null, null, out text);
			}
		}

		// Token: 0x0600D0AA RID: 53418 RVA: 0x0052F4D0 File Offset: 0x0052D6D0
		[SubsetCallableExcludeMember(SubsetCallableExcludeMemberType.MarshalByRefObject)]
		[ClientCallableMethod(Name = "SaveBinaryStream", ClientLibraryTargets = ClientLibraryTargets.RESTful)]
		public void SaveBinary(Stream file)
		{
			string text;
			this.SaveBinary(file, false, false, null, null, null, out text);
		}

		// Token: 0x0600D0AB RID: 53419 RVA: 0x0052F4EC File Offset: 0x0052D6EC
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
					SPFileFragmentManager fileFragmentManager = this.FileFragmentManager;
					for (int i = 0; i < count; i++)
					{
						parameters.FragmentPartitionsToDelete[i] = fileFragmentManager.GetFileFragmentPartition(parameters.CellStoragePartitionsToDelete[i]);
					}
				}
				else
				{
					parameters.FragmentPartitionsToDelete = new SPFileFragmentPartition[1];
					parameters.FragmentPartitionsToDelete[0] = new SPFileFragmentPartition(new byte[] { byte.MaxValue });
				}
			}
			string text = null;
			if (parameters.PartitionsToDelete != null)
			{
				text = string.Empty;
				foreach (string text2 in parameters.PartitionsToDelete)
				{
					if (text.Length != 0)
					{
						text += ",";
					}
					text += PartitionDefinition.Get(text2).SqlId.ToString(CultureInfo.InvariantCulture);
				}
			}
			SPVirusCheckStatus spvirusCheckStatus;
			string text3;
			string text4;
			bool flag;
			SPFileInfo spfileInfo;
			this.SaveBinaryInternal(file, parameters.FileSizeToSave, parameters.FileStreamManager, parameters.IsBackgroundSave, parameters.CheckInComment, parameters.CheckRequiredFields, parameters.AutoCheckoutOnInvalidData, parameters.IsMigrate, parameters.IsPublish, parameters.CreateVersion, parameters.LockIdMatch, parameters.ModifiedBy, parameters.TimeCreated, parameters.TimeLastModified, parameters.Properties, parameters.FragmentPartitionToCheck, parameters.FragmentIdToCheck, parameters.FragmentPartitionsToDelete, text, parameters.FileFormatMetaInfo, parameters.ETagMatch, parameters.SyncUpdate, parameters.NewLockType, parameters.NewLockId, parameters.NewLockTimeout, parameters.RefreshLock, parameters.RequireWebFilePermissions, parameters.FailIfRequiredCheckout, parameters.ValidateRequiredFields, parameters.NewDocId, parameters.BypassMaximumFileSizeCheck, parameters.BypassSiteQuotaCheck, parameters.BypassVirusScan, parameters.NewVirusStatus, parameters.NewVirusVendorId, parameters.NewVirusInfo, parameters.NewVirusInfoEx, parameters.UseTimeLastModified, parameters.UseTimeCreated, parameters.PersistBITSStreamInfo, parameters.BITSSessionId, parameters.OriginatorId, parameters.MultiAuthEditActivityUserIds, out spvirusCheckStatus, out text3, out text4, out flag, out spfileInfo);
			parameters.OutVirusCheckStatus = spvirusCheckStatus;
			parameters.OutVirusCheckMessage = text3;
			parameters.OutETagNew = text4;
			parameters.OutIgnoredRequiredProperties = flag;
			parameters.OutNextBSN = spfileInfo.nextBSN;
			parameters.OutBITSStreamInfo = (string.IsNullOrEmpty(spfileInfo.strBITSInfo) ? null : SPFileBITSStreamInfo.FromString(spfileInfo.strBITSInfo));
			if (parameters.ThrowOnVirusFound)
			{
				int num = SPAntivirusSettings.HResultFromStatus(spvirusCheckStatus);
				if (num != 0)
				{
					throw new SPException(SPResource.GetString("FileScanErrorWithInfo", new object[] { text3 }), num);
				}
			}
		}

		// Token: 0x0600D0AC RID: 53420 RVA: 0x0052F7A8 File Offset: 0x0052D9A8
		public void SaveBinary(byte[] file, bool checkRequiredFields)
		{
			using (Stream stream = new MemoryStream(file))
			{
				string text;
				this.SaveBinary(stream, checkRequiredFields, false, null, null, null, out text);
			}
		}

		// Token: 0x0600D0AD RID: 53421 RVA: 0x0052F7E8 File Offset: 0x0052D9E8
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
			string etag = parameters.ETag;
			Stream stream;
			if (parameters.ContentStream != null)
			{
				stream = parameters.ContentStream;
			}
			else
			{
				stream = new MemoryStream(parameters.Content);
			}
			using (stream)
			{
				string text;
				this.SaveBinary(stream, checkRequiredFields, false, etag, null, null, out text);
			}
			if (parameters.FieldValues != null && parameters.FieldValues.Count > 0)
			{
				SPListItem listItemAllFields = this.ListItemAllFields;
				foreach (string text2 in parameters.FieldValues.Keys)
				{
					object obj = parameters.FieldValues[text2];
					listItemAllFields[text2] = obj;
				}
				listItemAllFields.UpdateOverwriteVersion();
			}
		}

		// Token: 0x0600D0AE RID: 53422 RVA: 0x0052F8FC File Offset: 0x0052DAFC
		[SubsetCallableExcludeMember(SubsetCallableExcludeMemberType.MarshalByRefObject)]
		public void SaveBinary(Stream file, bool checkRequiredFields)
		{
			string text;
			this.SaveBinary(file, checkRequiredFields, false, null, null, null, out text);
		}

		// Token: 0x0600D0AF RID: 53423 RVA: 0x0052F918 File Offset: 0x0052DB18
		[SubsetCallableExcludeMember(SubsetCallableExcludeMemberType.MarshalByRefObject)]
		public void SaveBinary(Stream file, bool checkRequiredFields, bool createVersion, string etagMatch, string lockIdMatch, Stream fileFormatMetaInfo, out string etagNew)
		{
			this.SaveBinary(file, checkRequiredFields, createVersion, etagMatch, lockIdMatch, fileFormatMetaInfo, true, out etagNew);
		}

		// Token: 0x0600D0B0 RID: 53424 RVA: 0x0052F938 File Offset: 0x0052DB38
		[SubsetCallableExcludeMember(SubsetCallableExcludeMemberType.PerSpec)]
		public void SaveBinary(Stream file, bool checkRequiredFields, bool createVersion, string etagMatch, string lockIdMatch, Stream fileFormatMetaInfo, bool requireWebFilePermissions, out string etagNew)
		{
			SPFileSaveBinaryParameters spfileSaveBinaryParameters = new SPFileSaveBinaryParameters();
			spfileSaveBinaryParameters.CheckRequiredFields = checkRequiredFields;
			spfileSaveBinaryParameters.AutoCheckoutOnInvalidData = false;
			spfileSaveBinaryParameters.CreateVersion = createVersion;
			spfileSaveBinaryParameters.LockIdMatch = lockIdMatch;
			spfileSaveBinaryParameters.FileFormatMetaInfo = fileFormatMetaInfo;
			spfileSaveBinaryParameters.ETagMatch = etagMatch;
			spfileSaveBinaryParameters.RequireWebFilePermissions = requireWebFilePermissions;
			spfileSaveBinaryParameters.ValidateRequiredFields = false;
			spfileSaveBinaryParameters.ThrowOnVirusFound = true;
			this.SaveBinary(file, spfileSaveBinaryParameters);
			etagNew = spfileSaveBinaryParameters.OutETagNew;
		}

		// Token: 0x0600D0B1 RID: 53425 RVA: 0x0052F9A0 File Offset: 0x0052DBA0
		private void SaveBinaryInternal(Stream file, long fileSizeToSave, Microsoft.SharePoint.CoordinatedStreamBuffer.ISPFileStreamManager spmgr, bool isBackgroundSave, string checkInComment, bool checkRequiredFields, bool autoCheckoutOnInvalidData, bool bIsMigrate, bool bIsPublish, bool bForceCreateVersion, string lockIdMatch, SPUser modifiedBy, DateTime timeCreated, DateTime timeLastModified, object varProperties, SPFileFragmentPartition partitionToCheck, SPFileFragmentId fragmentIdToCheck, SPFileFragmentPartition[] fragPartitionsToDelete, string csvPartsToDelete, Stream formatMetadata, string etagToMatch, bool bSyncUpdate, SPFile.SPLockType lockType, string lockId, TimeSpan lockTimeout, bool refreshLock, bool requireWebFilePermissions, bool failIfRequiredCheckout, bool validateReqFields, Guid newDocId, bool bypassMaxFileCheck, bool bypassQuotaCheck, bool bypassVirusScan, SPVirusCheckStatus newVirusStatus, int newVirusVendorId, string newVirusInfo, byte[] newVirusInfoEx, bool bUseTimeLastModified, bool bUseTimeCreated, bool persistBITSInfo, Guid BITSSessionId, Guid originatorId, string multiAuthEditActivityUserIds, out SPVirusCheckStatus virusCheckStatus, out string virusCheckMessage, out string etagReturn, out bool ignoredRequiredProps, out SPFileInfo fileProps)
		{
			SPFileStream spfileStream = null;
			SPFileStream spfileStream2 = null;
			etagReturn = null;
			byte b = 0;
			int num = -1;
			ignoredRequiredProps = false;
			if (file == null && spmgr == null)
			{
				throw SPUtility.GetStandardArgumentNullException("file");
			}
			if (checkInComment == null)
			{
				checkInComment = string.Empty;
			}
			long num2 = 1L;
			if (bIsMigrate)
			{
				num2 |= 8L;
				if (bIsPublish)
				{
					num2 |= 16L;
				}
			}
			else
			{
				if (checkRequiredFields)
				{
					num2 |= 2097152L;
				}
				if (autoCheckoutOnInvalidData)
				{
					num2 |= 268435456L;
				}
			}
			if (bForceCreateVersion)
			{
				num2 |= 4096L;
			}
			if (bSyncUpdate)
			{
				num2 |= 536870912L;
			}
			long num3 = (long)((ulong)int.MinValue);
			if (!requireWebFilePermissions)
			{
				num2 |= num3;
			}
			if (failIfRequiredCheckout)
			{
				num2 |= 4L;
			}
			if (bUseTimeLastModified)
			{
				num2 |= 32L;
			}
			if (bUseTimeCreated)
			{
				num2 |= 64L;
				ULS.SendTraceTag(18494559U, ULSCat.msoulscat_WSS_Files, ULSTraceLevel.Verbose, "Use timeCreated on Lcoal File: SiteId={0}, DocId={1}, TimeCreated={2}, TimeLastModifed={3}.", new object[]
				{
					this.SiteId.ToString(),
					this.NewDocId.ToString(),
					timeCreated.ToString(),
					timeLastModified.ToString()
				});
			}
			if (isBackgroundSave)
			{
				num2 |= 4294967296L;
			}
			if (bypassMaxFileCheck)
			{
				num2 |= 8589934592L;
			}
			if (bypassQuotaCheck)
			{
				num2 |= 17179869184L;
			}
			if (bypassVirusScan)
			{
				num2 |= 34359738368L;
			}
			if (persistBITSInfo)
			{
				num2 |= 137438953472L;
			}
			try
			{
				Microsoft.SharePoint.CoordinatedStreamBuffer.ILockBytes lockBytes = null;
				long num4 = -1L;
				if (file != null)
				{
					if (SPFile.CloneStreamIfNeeded(this.Web, file, fileSizeToSave, out spfileStream))
					{
						lockBytes = spfileStream.LockBytes;
						num4 = spfileStream.Length;
					}
					else
					{
						Bytes bytes = new BytesFromStream(file);
						lockBytes = new LockBytesFromBytes(bytes);
						num4 = bytes.Length;
					}
				}
				if (formatMetadata == null)
				{
					spfileStream2 = null;
				}
				else
				{
					spfileStream2 = SPFile.CloneUnknownStreamToSPFileStream(this.Web, formatMetadata);
				}
				if (this.PropertiesInitialized)
				{
					this.SendTrace(ULSCat.msoulscat_WSS_Files, ULSTraceLevel.Medium);
				}
				SPFileSaveParams spfileSaveParams = default(SPFileSaveParams);
				spfileSaveParams.PutFileOpt = num2;
				spfileSaveParams.bstrCreatedBy = null;
				spfileSaveParams.bstrModifiedBy = ((modifiedBy == null) ? null : modifiedBy.LoginName);
				spfileSaveParams.iCreatedByID = 0;
				spfileSaveParams.iModifiedByID = ((modifiedBy == null) ? 0 : modifiedBy.ID);
				spfileSaveParams.varTimeCreated = ((timeCreated == DateTime.MinValue) ? null : ((ulong)timeCreated.Ticks));
				spfileSaveParams.varTimeLastModified = ((timeLastModified == DateTime.MinValue) ? null : ((ulong)timeLastModified.Ticks));
				spfileSaveParams.varProperties = varProperties;
				spfileSaveParams.bstrCheckinComment = checkInComment;
				spfileSaveParams.bstrLockIdMatch = lockIdMatch;
				spfileSaveParams.bstrEtagToMatch = etagToMatch;
				spfileSaveParams.lockType = (int)lockType;
				spfileSaveParams.lockId = lockId;
				spfileSaveParams.minutes = (int)lockTimeout.TotalMinutes;
				spfileSaveParams.fRefreshLock = (refreshLock ? 1 : 0);
				spfileSaveParams.bValidateReqFields = (validateReqFields ? 1 : 0);
				spfileSaveParams.gNewDocId = newDocId;
				spfileSaveParams.PartitionsToDelete = csvPartsToDelete;
				spfileSaveParams.PartitionIdToCheck = ((partitionToCheck == null) ? byte.MaxValue : partitionToCheck.privateToByte());
				spfileSaveParams.FileFragmentPartitionsToDelete = ((fragPartitionsToDelete == null) ? null : SPFileFragmentPartition.ArrayToString(fragPartitionsToDelete));
				spfileSaveParams.FileFragmentIdToCheck = ((fragmentIdToCheck == null) ? (-1L) : fragmentIdToCheck.privateToInt64());
				spfileSaveParams.virusStatus = (byte)newVirusStatus;
				spfileSaveParams.VirusVendorId = newVirusVendorId;
				spfileSaveParams.VirusInfo = newVirusInfo;
				spfileSaveParams.VirusInfoEx = newVirusInfoEx;
				spfileSaveParams.BITSSessionId = BITSSessionId;
				spfileSaveParams.OriginatorId = originatorId;
				spfileSaveParams.MultiAuthEditActivityUserIds = multiAuthEditActivityUserIds;
				spfileSaveParams.isUploading = ((!SPFarm.CheckFlag(ServerDebugFlags.FixUploadingPemRequireError) && SPFile.finshUploadAPIReg.IsMatch(this.Web.DefaultUrl) && this.Length == 0L && this.DocVersion <= 1) ? 1 : 0);
				uint num5;
				int num6;
				this.Web.Request.PutFile(this.Web.Url, SPResourcePath.ToStorePath(this.Path), (file != null) ? lockBytes : null, (file != null) ? num4 : ((ISPFileStreamWriter)spmgr).GetOutputLength(), spmgr, (spfileStream2 == null) ? null : spfileStream2.LockBytes, spfileSaveParams, out fileProps, out num5, out virusCheckMessage, out etagReturn, out b, out num6, out num);
				ignoredRequiredProps = num6 != 0;
				virusCheckStatus = (SPVirusCheckStatus)num5;
			}
			catch (Exception ex)
			{
				throw this.MakeException(ex);
			}
			finally
			{
				if (spfileStream != null)
				{
					spfileStream.Close();
				}
				if (spfileStream2 != null)
				{
					spfileStream2.Close();
				}
				if (b == 0)
				{
					this.m_iLevel = null;
				}
				else
				{
					this.m_iLevel = new SPFileLevel?((SPFileLevel)b);
				}
				this.DirtyThisFileObject();
			}
		}

		// Token: 0x0600D0B2 RID: 53426 RVA: 0x0052FE68 File Offset: 0x0052E068
		internal void Dirty()
		{
			this.DirtyThisFileObject();
		}

		// Token: 0x0600D0B3 RID: 53427 RVA: 0x0052FE70 File Offset: 0x0052E070
		private void DirtyFileCollection()
		{
			try
			{
				if (this.m_Files != null)
				{
					this.m_Files.SetParentFolderAsDirty();
					this.m_Files = null;
					this.m_Index = -1;
				}
			}
			finally
			{
				this.DirtyThisFileObject();
			}
		}

		// Token: 0x0600D0B4 RID: 53428 RVA: 0x0052FEB8 File Offset: 0x0052E0B8
		private void DirtyThisFileObject()
		{
			this.DirtyThisFileObject(false);
		}

		// Token: 0x0600D0B5 RID: 53429 RVA: 0x0052FEC4 File Offset: 0x0052E0C4
		private void DirtyThisFileObject(bool forLocking)
		{
			if (this.m_Files != null)
			{
				this.m_Files.Folder.m_Files[1, this.m_Index] = this.m_Files.Folder.m_Files;
			}
			if (this.m_FileVersions != null)
			{
				this.m_FileVersions.Dirty();
			}
			this.m_PropertyArray = null;
			this.m_htProperties = null;
			this.m_Item = null;
			if (!forLocking)
			{
				this.DirtyStaticProperties();
			}
			this.m_strIconUrl = null;
			this.m_FileBuffer = null;
			this.m_doclib = null;
			this.m_docLibGuid = Guid.Empty;
			this.m_auditMask = null;
			if (this.m_lcp != null)
			{
				this.m_lcp.Dirty();
			}
			if (this.m_FileVersions != null)
			{
				this.m_FileVersions.Dirty();
			}
		}

		// Token: 0x0600D0B6 RID: 53430 RVA: 0x0052FF88 File Offset: 0x0052E188
		internal Stream GetFileStream(OpenBinaryFlags openOptions, string etagNotMatch, out string etagNew, out string contentTagNew)
		{
			SPFileInfo spfileInfo;
			return SPFile.GetFileStream(this.Web, this.Path, (SPFileLevel)0, openOptions, etagNotMatch, null, null, out etagNew, out contentTagNew, out spfileInfo, out this.m_webIdForAuditing);
		}

		// Token: 0x0600D0B7 RID: 53431 RVA: 0x0052FFB8 File Offset: 0x0052E1B8
		[SubsetCallableExcludeMember(SubsetCallableExcludeMemberType.DebugOnly)]
		internal void GenerateAndGetHash(out byte[] xorHash, out string etagNew, out string contentTagNew, out long streamLength, bool force = false)
		{
			bool flag = !SPKillSwitch.IsActivated(SPFile.SuppressHashFileAccessedKillSwitchId, "06/27/2017", "MISSIX_SuppressHashFileAccessedKillSwitch");
			OpenBinaryFlags openBinaryFlags = (OpenBinaryFlags)258;
			if (!SPFarm.CheckFlag(ServerDebugFlags.DisableRecalculateHash))
			{
				openBinaryFlags |= OpenBinaryFlags.OpenBinaryFlags_RecalculateHash;
			}
			else
			{
				ULS.SendTraceTag(6410510U, ULSCat.msoulscat_WSS_Files, ULSTraceLevel.Medium, "ServerDebugFlags.DisableRecalculateHash is on");
			}
			if (force)
			{
				openBinaryFlags |= OpenBinaryFlags.OpenBinaryFlags_ForceRecalculateHash;
			}
			if (!SPKillSwitch.IsActivated(SPFile.UpgradeToShreddedCobaltOnHashAccessKillSwitch, "8/24/2017", "SNAP_CobaltShreddedStoreUpgrade"))
			{
				bool flag2;
				if (CobaltUpgradeToShreddedStore.IsFileSchemaCurrent(this, out flag2) || flag2)
				{
					if (this.StreamSchema.GetCobaltFileSchema() != CobaltFilePartition.Schema.ShreddedCobalt)
					{
						this.Dirty();
					}
				}
				else if (!CobaltUtils.IsOneNoteFileType(this.Name))
				{
					CobaltUpgradeToShreddedStore.Upgrade(this);
				}
			}
			using (flag ? SPAuditLog.SuppressActivityLoggingScope.CreateTargetedSuppression(this.FullUrl) : null)
			{
				SPFileInfo spfileInfo;
				using (Stream fileStream = SPFile.GetFileStream(this.Web, this.Path, (SPFileLevel)0, openBinaryFlags, null, null, null, out etagNew, out contentTagNew, out spfileInfo, out this.m_webIdForAuditing))
				{
					streamLength = fileStream.Length;
				}
				xorHash = SPFile.GetHashFromStreamHash(spfileInfo.hexStrStreamHash);
			}
		}

		// Token: 0x0600D0B8 RID: 53432 RVA: 0x005300EC File Offset: 0x0052E2EC
		internal static Stream GetFileStream(SPWeb web, SPResourcePath fileUrl, SPFileLevel level, OpenBinaryFlags openOptions, string etagNotMatch, out string etagNew, out string contentTagNew)
		{
			SPVirusCheckStatus spvirusCheckStatus;
			int num;
			string text;
			SPFileInfo spfileInfo;
			Guid guid;
			Guid guid2;
			return SPFile.GetFileStream(web, fileUrl, level, openOptions, etagNotMatch, null, null, true, out spvirusCheckStatus, out num, out text, out etagNew, out contentTagNew, out spfileInfo, out guid, out guid2);
		}

		// Token: 0x0600D0B9 RID: 53433 RVA: 0x00530118 File Offset: 0x0052E318
		internal static Stream GetFileStream(SPWeb web, SPResourcePath fileUrl, SPFileLevel level, OpenBinaryFlags openOptions, string etagNotMatch, Microsoft.SharePoint.CoordinatedStreamBuffer.ISPFileStreamManager spMgr, out string etagNew, out string contentTagNew, out SPFileInfo fileprops, out Guid webIdForAuditing)
		{
			return SPFile.GetFileStream(web, fileUrl, level, openOptions, etagNotMatch, spMgr, null, out etagNew, out contentTagNew, out fileprops, out webIdForAuditing);
		}

		// Token: 0x0600D0BA RID: 53434 RVA: 0x0053013C File Offset: 0x0052E33C
		internal static Stream GetFileStream(SPWeb web, SPResourcePath fileUrl, SPFileLevel level, OpenBinaryFlags openOptions, string etagNotMatch, Microsoft.SharePoint.CoordinatedStreamBuffer.ISPFileStreamManager spMgr, SPFileRightsManagementSettings rightsManagementSettings, out string etagNew, out string contentTagNew, out SPFileInfo fileprops, out Guid webIdForAuditing)
		{
			SPVirusCheckStatus spvirusCheckStatus;
			int num;
			string text;
			Guid guid;
			return SPFile.GetFileStream(web, fileUrl, level, openOptions, etagNotMatch, spMgr, rightsManagementSettings, true, out spvirusCheckStatus, out num, out text, out etagNew, out contentTagNew, out fileprops, out guid, out webIdForAuditing);
		}

		// Token: 0x0600D0BB RID: 53435 RVA: 0x0053016C File Offset: 0x0052E36C
		internal static Stream GetFileStream(SPWeb web, SPResourcePath fileUrl, SPFileLevel level, OpenBinaryFlags openOptions, string etagNotMatch, Microsoft.SharePoint.CoordinatedStreamBuffer.ISPFileStreamManager spMgr, SPFileRightsManagementSettings rightsManagementSettings, bool throwOnVirusFound, out SPVirusCheckStatus virusCheckStatus, out int virusVendorId, out string virusCheckMessage, out string etagNew, out string contentTagNew, out SPFileInfo fileprops, out Guid doclibId, out Guid webIdForAuditing)
		{
			ULS.SendTraceTag(1718105196U, ULSCat.msoulscat_WSS_Files, ULSTraceLevel.VerboseEx, "SPFile.GetFileStream: Fetching stream for file {0}. OpenOptions={1}, ETagNotMatch={2}", new object[] { fileUrl, openOptions, etagNotMatch });
			Stream stream = null;
			try
			{
				uint num = 0U;
				bool flag = false;
				IrmProtectionParams irmProtectionParams = default(IrmProtectionParams);
				if (rightsManagementSettings != null)
				{
					irmProtectionParams = rightsManagementSettings.ConvertToUnmanaged();
					flag = true;
				}
				if ((openOptions & OpenBinaryFlags.OpenBinaryFlags_RecalculateHash) != OpenBinaryFlags.OpenBinaryFlags_None && SPFarm.CheckFlag(ServerDebugFlags.DisableRecalculateHash))
				{
					openOptions &= (OpenBinaryFlags)(-2049);
				}
				object fileAsStream = web.Request.GetFileAsStream(web.Url, SPResourcePath.ToStorePath(fileUrl), level != (SPFileLevel)0, (byte)level, openOptions, etagNotMatch, spMgr, flag, irmProtectionParams, out num, out virusVendorId, out virusCheckMessage, out etagNew, out contentTagNew, out fileprops, out webIdForAuditing, out doclibId);
				virusCheckStatus = (SPVirusCheckStatus)num;
				ULS.SendTraceTag(1718105197U, ULSCat.msoulscat_WSS_Files, ULSTraceLevel.Verbose, "SPFile.GetFileStream: Fetched stream for file {0}. ETagReturn={1}, ContentTagNew={2}", new object[] { fileUrl, etagNew, contentTagNew });
				if (throwOnVirusFound)
				{
					int num2 = SPAntivirusSettings.HResultFromStatusForNative(virusCheckStatus);
					if (num2 != 0)
					{
						throw new SPException(SPResource.GetString("FileScanErrorWithInfo", new object[] { virusCheckMessage }), num2);
					}
				}
				if (fileAsStream != null)
				{
					bool flag2 = SPKillSwitch.IsActivated(SPFile.StreamsInstrumentationScope, "1/22/2018", "StreamsInstrumentationScope");
					InstrumentationScope instrumentationScope = null;
					CobaltStream cobaltStream = fileAsStream as CobaltStream;
					if (cobaltStream != null && !flag2)
					{
						using (CallContext.Ensure())
						{
							SPInstrumentationScope.SetTargetFile(cobaltStream.ConciseFileStateInfo, SPSupplementalInstrumentation.GetCurrentUserAgent());
							instrumentationScope = InstrumentationScope.Current;
						}
					}
					if (flag2)
					{
						stream = SPFileStream.CreateFromObj(fileAsStream, web, false);
					}
					else
					{
						stream = new StreamWithInstrumentationScope(SPFileStream.CreateFromObj(fileAsStream, web, false), instrumentationScope);
					}
				}
			}
			catch (Exception ex)
			{
				ULS.SendTraceTag(6035412U, ULSCat.msoulscat_WSS_Files, ULSTraceLevel.Medium, "Exception : {0}", new object[] { ex.ToString() });
				ULS.PerfmonIncrement(PCID.SPFileOpenBinaryStreamFail, 1L);
				throw;
			}
			ULS.PerfmonIncrement(PCID.SPFileOpenBinaryStreamSuccess, 1L);
			return stream;
		}

		// Token: 0x0600D0BC RID: 53436 RVA: 0x0053038C File Offset: 0x0052E58C
		[SubsetCallableExcludeMember(SubsetCallableExcludeMemberType.DebugOnly)]
		internal static Stream GetAnyFileStream(Guid siteId, string fileUrl, Guid docId, byte level, int histVersion, OpenBinaryFlags openOptions, bool throwOnVirusFound, out SPVirusCheckStatus virusStatus, out string virusMessage)
		{
			object obj = null;
			uint num;
			using (SPRequest request = SPFarm.Request)
			{
				obj = request.GetAnyFileStream(fileUrl, siteId, docId, level, (uint)histVersion, openOptions, out num, out virusMessage);
			}
			virusStatus = (SPVirusCheckStatus)num;
			if (throwOnVirusFound)
			{
				int num2 = SPAntivirusSettings.HResultFromStatusForNative(virusStatus);
				if (num2 != 0)
				{
					throw new SPException(SPResource.GetString("FileScanErrorWithInfo", new object[] { virusMessage }), num2);
				}
			}
			CobaltStream cobaltStream = obj as CobaltStream;
			if (cobaltStream != null)
			{
				return cobaltStream.GetStream();
			}
			return null;
		}

		// Token: 0x0600D0BD RID: 53437 RVA: 0x0053041C File Offset: 0x0052E61C
		internal static bool CloneStreamIfNeeded(SPWeb web, Stream inputStream, long bytesToSave, out SPFileStream outStream)
		{
			if (inputStream.CanSeek && bytesToSave == -1L)
			{
				inputStream.Seek(0L, SeekOrigin.Begin);
				outStream = null;
				return false;
			}
			long num;
			long num2;
			if (SPUtility.StreamCanStat(inputStream, out num, out num2) && bytesToSave == -1L)
			{
				outStream = SPFile.CloneStreamToSPFileStream(web, inputStream, num - num2);
				return true;
			}
			outStream = SPFile.CloneStreamToSPFileStream(web, inputStream, bytesToSave);
			return true;
		}

		// Token: 0x0600D0BE RID: 53438 RVA: 0x00530470 File Offset: 0x0052E670
		internal static SPFileStream CloneUnknownStreamToSPFileStream(SPWeb web, Stream inputStream)
		{
			if (inputStream.CanSeek)
			{
				inputStream.Seek(0L, SeekOrigin.Begin);
				return SPFile.CloneStreamToSPFileStream(web, inputStream, inputStream.Length);
			}
			long num;
			long num2;
			if (SPUtility.StreamCanStat(inputStream, out num, out num2))
			{
				return SPFile.CloneStreamToSPFileStream(web, inputStream, num - num2);
			}
			return SPFile.CloneStreamToSPFileStream(web, inputStream, -1L);
		}

		// Token: 0x0600D0BF RID: 53439 RVA: 0x005304C0 File Offset: 0x0052E6C0
		internal static SPFileStream CloneStreamToSPFileStream(SPWeb web, Stream stream, long bytesToCopy)
		{
			int num = 64320;
			int num2 = (int)bytesToCopy;
			byte[] array = new byte[num];
			int num3 = 0;
			if (bytesToCopy > (long)web.Site.WebApplication.GetMaxFileSizeForExtensionInBytes(null))
			{
				uint num4 = 24U;
				int num5 = (int)SPWin32ErrorHelper.HresultFromWin32(num4);
				string @string = SPResource.GetString("FileTooLargeException", new object[0]);
				throw new SPException(@string, num5);
			}
			if (bytesToCopy < 0L)
			{
				throw new IOException();
			}
			if (bytesToCopy < (long)num)
			{
				num = (int)bytesToCopy;
			}
			SPFileStream spfileStream = new SPFileStream(web, num2);
			int num6;
			do
			{
				num6 = stream.Read(array, 0, num);
				spfileStream.Write(array, 0, num6);
				num3 += num6;
			}
			while (num3 < num2 && num6 > 0);
			if (num3 != num2)
			{
				throw new ArgumentOutOfRangeException("bytesToCopy");
			}
			spfileStream.Seek(0L, SeekOrigin.Begin);
			spfileStream.Flush();
			return spfileStream;
		}

		// Token: 0x0600D0C0 RID: 53440 RVA: 0x00530584 File Offset: 0x0052E784
		public void DeleteCellStoragePartition(string partitionId)
		{
			if (partitionId == null)
			{
				throw SPUtility.GetStandardArgumentNullException("partitionId");
			}
			SPFileFragmentManager fileFragmentManager = this.FileFragmentManager;
			fileFragmentManager.DeleteAllFragments(fileFragmentManager.GetFileFragmentPartition(partitionId));
		}

		// Token: 0x0600D0C1 RID: 53441 RVA: 0x005305B4 File Offset: 0x0052E7B4
		private Guid DeleteCore(DeleteOp deleteOp, string etagMatch, Guid originatorId, bool ignoreCompliancePolicy)
		{
			Guid guid;
			try
			{
				this.Web.Request.DeleteUrl(this.Web.Url, SPResourcePath.ToStorePath(this.Path), ignoreCompliancePolicy ? DeleteFlags.DelFlag_IgnoreCompliancePolicy : DeleteFlags.DelFlag_None, etagMatch, (uint)deleteOp, ref originatorId, out guid);
			}
			catch (Exception ex)
			{
				throw this.MakeException(ex);
			}
			finally
			{
				this.m_iLevel = null;
				this.DirtyFileCollection();
			}
			return guid;
		}

		// Token: 0x0600D0C2 RID: 53442 RVA: 0x00530634 File Offset: 0x0052E834
		[ClientCallableExceptionConstraint(FixedId = "4", ErrorType = typeof(SPFileLockException), ErrorCode = -2147018894, Condition = "There is a shared lock on the file")]
		[ClientCallableMethod(Name = "DeleteObject", RemoveThisObjectFromParentCollection = true)]
		[ClientCallableExceptionConstraint(FixedId = "5", Condition = "File cannot be found.", ErrorType = typeof(FileNotFoundException))]
		[ClientCallableExceptionConstraint(FixedId = "3", ErrorType = typeof(SPFileLockException), ErrorCode = -2147018887, Condition = "There is an exclusive lock on the file")]
		public void Delete()
		{
			this.DeleteCore(DeleteOp.Delete, null, Guid.Empty, false);
		}

		// Token: 0x0600D0C3 RID: 53443 RVA: 0x00530648 File Offset: 0x0052E848
		[SuppressPoundPercentUnsafeRef(new string[] { "4bfb69d4-33a9-4a8d-881d-2fdbffbb0634" })]
		internal void DeleteByRetention()
		{
			if (!this.Web.CurrentUser.UserToken.IsSystemAccount)
			{
				ULS.SendTraceTag(18425746U, ULSCat.msoulscat_WSS_Files, ULSTraceLevel.Unexpected, "Delete with ignoreCompliancePolicy for file {0} by nonadmin user", new object[] { this.Url });
				throw new UnauthorizedAccessException(SPResource.GetString("NeedToBeSiteAdmin", new object[0]));
			}
			ULS.SendTraceTag(18425747U, ULSCat.msoulscat_WSS_Files, ULSTraceLevel.Medium, "Delete with ignoreCompliancePolicy for file {0} by admin user", new object[] { this.Url });
			this.DeleteCore(DeleteOp.Delete, null, Guid.Empty, true);
		}

		// Token: 0x0600D0C4 RID: 53444 RVA: 0x005306DF File Offset: 0x0052E8DF
		internal void Delete(string etagMatch)
		{
			this.DeleteCore(DeleteOp.Delete, etagMatch, Guid.Empty, false);
		}

		// Token: 0x0600D0C5 RID: 53445 RVA: 0x005306F0 File Offset: 0x0052E8F0
		[ClientCallableExceptionConstraint(FixedId = "filenotfound", Condition = "File cannot be found.", ErrorType = typeof(FileNotFoundException))]
		[ClientCallableExceptionConstraint(FixedId = "3", ErrorType = typeof(SPFileLockException), ErrorCode = -2147018887, Condition = "There is an exclusive lock on the file")]
		[ClientCallableMethod(RemoveThisObjectFromParentCollection = true)]
		[ClientCallableExceptionConstraint(FixedId = "4", ErrorType = typeof(SPFileLockException), ErrorCode = -2147018894, Condition = "There is a shared lock on the file")]
		public Guid Recycle()
		{
			return this.DeleteCore(DeleteOp.Recycle, null, Guid.Empty, false);
		}

		// Token: 0x0600D0C6 RID: 53446 RVA: 0x00530700 File Offset: 0x0052E900
		[ClientCallableExceptionConstraint(FixedId = "3", ErrorType = typeof(SPFileLockException), ErrorCode = -2147018887, Condition = "There is an exclusive lock on the file")]
		[ClientCallableExceptionConstraint(FixedId = "4", ErrorType = typeof(SPFileLockException), ErrorCode = -2147018894, Condition = "There is a shared lock on the file")]
		[ClientCallableMethod(RemoveThisObjectFromParentCollection = true, Name = "RecycleWithETag", IsBeta = true)]
		[ClientCallableExceptionConstraint(FixedId = "filenotfound", Condition = "File cannot be found.", ErrorType = typeof(FileNotFoundException))]
		public Guid Recycle([ClientCallableConstraint(Type = ClientCallableConstraintType.NotEmpty)] [ClientCallableConstraint(Type = ClientCallableConstraintType.NotNull)] string etagMatch)
		{
			return this.DeleteCore(DeleteOp.Recycle, etagMatch, Guid.Empty, false);
		}

		// Token: 0x0600D0C7 RID: 53447 RVA: 0x00530710 File Offset: 0x0052E910
		[SuppressPoundPercentUnsafeRef(new string[] { "4bfb69d4-33a9-4a8d-881d-2fdbffbb0634" })]
		internal Guid RecyclebyRetention()
		{
			return this.RecyclebyRetention(null);
		}

		// Token: 0x0600D0C8 RID: 53448 RVA: 0x0053071C File Offset: 0x0052E91C
		[SuppressPoundPercentUnsafeRef(new string[] { "4bfb69d4-33a9-4a8d-881d-2fdbffbb0634" })]
		internal Guid RecyclebyRetention(string etagMatch)
		{
			if ((SPKillSwitch.IsActivated(new Guid("ee398898-9a38-4853-9c54-e47c69c0f569"), "01/16/2018", "SkipAdminCheckForDelete") || !SPImportContext.Current.IsRunning) && !this.Web.CurrentUser.UserToken.IsSystemAccount)
			{
				ULS.SendTraceTag(18425748U, ULSCat.msoulscat_WSS_Files, ULSTraceLevel.Unexpected, "Recycle with ignoreCompliancePolicy for file {0} by non-admin user", new object[] { this.Url });
				throw new UnauthorizedAccessException(SPResource.GetString("NeedToBeSiteAdmin", new object[0]));
			}
			ULS.SendTraceTag(18425749U, ULSCat.msoulscat_WSS_Files, ULSTraceLevel.Medium, "Recycle with ignoreCompliancePolicy for file {0} by admin user", new object[] { this.Url });
			return this.DeleteCore(DeleteOp.Recycle, etagMatch, Guid.Empty, true);
		}

		// Token: 0x0600D0C9 RID: 53449 RVA: 0x005307D9 File Offset: 0x0052E9D9
		internal void TryRecycle(string etagMatch, Guid originatorId)
		{
			this.DeleteCore(DeleteOp.TryRecycle, etagMatch, originatorId, false);
		}

		// Token: 0x0600D0CA RID: 53450 RVA: 0x005307E6 File Offset: 0x0052E9E6
		public void RevertContentStream()
		{
			SQM.DpIncrementOne(SQMDP.DATAID_REGHOSTPAGE);
			this.RevertContentStreamInternal();
		}

		// Token: 0x0600D0CB RID: 53451 RVA: 0x005307F8 File Offset: 0x0052E9F8
		[SuppressPoundPercentUnsafeRef(new string[] { "4bfb69d4-33a9-4a8d-881d-2fdbffbb0634" })]
		internal void RevertContentStreamInternal()
		{
			if (this.CustomizedPageStatus == SPCustomizedPageStatus.None)
			{
				throw new SPException(SPResource.GetString("FileRevertCustomizedPageNone", new object[0]));
			}
			if (this.CustomizedPageStatus == SPCustomizedPageStatus.Uncustomized)
			{
				return;
			}
			string genericSetupPathWithFallback = SPUtility.GetGenericSetupPathWithFallback(global::System.IO.Path.Combine("Template", this.SetupPath));
			new FileIOPermission(FileIOPermissionAccess.Read, genericSetupPathWithFallback).Assert();
			try
			{
				if (!global::System.IO.File.Exists(genericSetupPathWithFallback))
				{
					ULS.SendTraceTag(2466701U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.High, "Error reverting the content stream of the file at {0}. The file specified in the setup path for this file could not be found. The setup path is {1}.", new object[] { this.Url, genericSetupPathWithFallback });
					throw new FileNotFoundException(SPResource.GetString(CultureInfo.CurrentUICulture, "FileRevertSetupPathNotFound", new object[0]));
				}
			}
			finally
			{
				CodeAccessPermission.RevertAssert();
			}
			Hashtable properties = this.Properties;
			byte b = 0;
			try
			{
				bool flag = this.CheckOutType != SPFile.SPCheckOutType.None && this.LockType != SPFile.SPLockType.None;
				this.Web.Request.RevertContentStreams(this.Web.Url, this.Url, flag);
				if (properties != null)
				{
					object obj = null;
					SPUtility.UpdateArrayFromHashtable(ref obj, properties);
					string text = null;
					Guid empty = Guid.Empty;
					this.Web.Request.UpdateFileOrFolderProperties(SPResourcePath.ToStorePath(this.Web.Path), SPResourcePath.ToStorePath(this.Path), null, obj, false, true, false, false, true, null, ref empty, false, out text, out b);
				}
			}
			catch (Exception ex)
			{
				throw this.MakeException(ex);
			}
			finally
			{
				if (b == 0)
				{
					this.m_iLevel = null;
				}
				else
				{
					this.m_iLevel = new SPFileLevel?((SPFileLevel)b);
				}
				this.DirtyThisFileObject();
			}
		}

		// Token: 0x0600D0CC RID: 53452 RVA: 0x0053099C File Offset: 0x0052EB9C
		[SuppressPoundPercentUnsafeRef(new string[] { "4bfb69d4-33a9-4a8d-881d-2fdbffbb0634" })]
		public void ConvertLock(SPFile.SPLockType fromType, SPFile.SPLockType toType, string fromLockId, string toLockId, TimeSpan newTimeout)
		{
			if (fromType == SPFile.SPLockType.None || toType == SPFile.SPLockType.None)
			{
				throw SPFileLockException.MakeGenericException(this, SPFileLockExceptionType.BadLockArguments);
			}
			try
			{
				this.Web.Request.ConvertFileLock(this.Web.Url, this.Url, (int)fromType, (int)toType, fromLockId, toLockId, (int)newTimeout.TotalMinutes);
			}
			catch (Exception ex)
			{
				throw this.MakeException(ex);
			}
			finally
			{
				this.DirtyThisFileObject(true);
			}
		}

		// Token: 0x0600D0CD RID: 53453 RVA: 0x00530A18 File Offset: 0x0052EC18
		[SuppressPoundPercentUnsafeRef(new string[] { "4bfb69d4-33a9-4a8d-881d-2fdbffbb0634" })]
		public void Lock(SPFile.SPLockType lockType, string lockId, TimeSpan timeout)
		{
			if (lockType == SPFile.SPLockType.None)
			{
				throw SPFileLockException.MakeGenericException(this, SPFileLockExceptionType.BadLockArguments);
			}
			try
			{
				this.Web.Request.GetFileLock(this.Web.Url, this.Url, (int)lockType, lockId, (int)timeout.TotalMinutes);
			}
			catch (Exception ex)
			{
				throw this.MakeException(ex);
			}
			finally
			{
				this.DirtyThisFileObject(true);
			}
		}

		// Token: 0x0600D0CE RID: 53454 RVA: 0x00530A90 File Offset: 0x0052EC90
		[SuppressPoundPercentUnsafeRef(new string[] { "4bfb69d4-33a9-4a8d-881d-2fdbffbb0634" })]
		public void RefreshLock(string lockId, TimeSpan timeout)
		{
			try
			{
				this.Web.Request.RefreshFileLock(this.Web.Url, this.Url, lockId, (int)timeout.TotalMinutes);
			}
			catch (Exception ex)
			{
				throw this.MakeException(ex);
			}
			finally
			{
				this.DirtyThisFileObject(true);
			}
		}

		// Token: 0x0600D0CF RID: 53455 RVA: 0x00530AF8 File Offset: 0x0052ECF8
		[SuppressPoundPercentUnsafeRef(new string[] { "4bfb69d4-33a9-4a8d-881d-2fdbffbb0634" })]
		public void ReleaseLock(string lockId)
		{
			try
			{
				this.Web.Request.ReleaseFileLock(this.Web.Url, this.Url, lockId);
			}
			catch (Exception ex)
			{
				throw this.MakeException(ex);
			}
			finally
			{
				this.DirtyThisFileObject(true);
			}
		}

		// Token: 0x0600D0D0 RID: 53456 RVA: 0x00530B58 File Offset: 0x0052ED58
		public void CreateSharedAccessRequest()
		{
			CoauthTransitionTable coauthTransitionTable = CoauthTransitionTable.Current;
			if (coauthTransitionTable != null)
			{
				coauthTransitionTable.AddDocIdToTransitionTable(this.UniqueId);
			}
		}

		// Token: 0x0600D0D1 RID: 53457 RVA: 0x00530B7C File Offset: 0x0052ED7C
		[SubsetCallableExcludeMember(SubsetCallableExcludeMemberType.PerSpec)]
		public void RemoveSharedAccessRequest()
		{
			CoauthTransitionTable coauthTransitionTable = CoauthTransitionTable.Current;
			if (coauthTransitionTable != null)
			{
				coauthTransitionTable.RemoveDocIdFromTransitionTable(this.UniqueId);
			}
		}

		// Token: 0x0600D0D2 RID: 53458 RVA: 0x00530BA0 File Offset: 0x0052EDA0
		internal void TriggerCoalesceAndUpgrade()
		{
			RequestBatch requestBatch = new RequestBatch();
			QueryChangesRequest queryChangesRequest = requestBatch.QueryChanges();
			queryChangesRequest.Input = new QueryChangesRequest.InputType
			{
				TheFilter = new FilterNot(new FilterAll(Filter.UnsupportedBehavior.Fail), Filter.UnsupportedBehavior.Fail)
			};
			object obj;
			Atom atom = requestBatch.SerializeInputToProtocol(ProtocolVersion.FssHttpB, out obj);
			using (Stream stream = new StreamFromBytes(atom, default(PositiveInt), false))
			{
				Stream stream2 = SPUtility.ExecuteCobaltRequest(stream, this, null);
				requestBatch.DeserializeOutputFromProtocol(Atom.CreateFromStream(stream2), obj, false);
			}
			requestBatch.ThrowIfAnyError();
		}

		// Token: 0x0600D0D3 RID: 53459 RVA: 0x00530C38 File Offset: 0x0052EE38
		private Stream MakeSeekableStream(Stream inputStream)
		{
			if (inputStream.CanSeek)
			{
				return new SPWrapperStream(inputStream, false);
			}
			Stream stream = null;
			Stream stream2;
			try
			{
				long length = inputStream.Length;
				stream = SPUtility.CreateCoordinatedStreamBuffer(length);
				inputStream.CopyTo(stream, 60000);
				if (stream.Length != length)
				{
					stream.Dispose();
					ULS.SendTraceTag(7157205U, ULSCat.msoulscat_WSS_Files, ULSTraceLevel.High, "SPFile - MakeSeekableStream - Failed to read all advertised bytes from caller [read: {0}, expected: {1}]", new object[] { stream.Length, length });
					stream2 = null;
				}
				else
				{
					stream.Seek(0L, SeekOrigin.Begin);
					stream2 = stream;
				}
			}
			catch (Exception ex)
			{
				if (stream != null)
				{
					stream.Dispose();
				}
				ULS.SendTraceTag(7157206U, ULSCat.msoulscat_WSS_Files, ULSTraceLevel.Unexpected, "SPFile - MakeSeekableStream throw exception [exception {0}]", new object[] { ex });
				if (SPUtility.FIsFatalException(ex))
				{
					throw;
				}
				stream2 = null;
			}
			return stream2;
		}

		// Token: 0x0600D0D4 RID: 53460 RVA: 0x00530D1C File Offset: 0x0052EF1C
		[ClientCallable]
		[SubsetCallableExcludeMember(SubsetCallableExcludeMemberType.MarshalByRefObject)]
		public Stream ExecuteCobaltRequest(Stream inputStream)
		{
			Stream stream = null;
			if (inputStream == null)
			{
				throw SPUtility.GetStandardArgumentNullException("inputStream");
			}
			using (Stream stream2 = this.MakeSeekableStream(inputStream))
			{
				if (stream2 != null)
				{
					stream = SPUtility.ExecuteCobaltRequest(stream2, this, null);
				}
			}
			return stream;
		}

		// Token: 0x0600D0D5 RID: 53461 RVA: 0x00530D6C File Offset: 0x0052EF6C
		[ClientCallableExceptionConstraint(FixedId = "1", ErrorType = typeof(SPFileCheckOutException), ErrorCode = -2130575306, Condition = "The file is already checked out for editing.")]
		[ClientCallable]
		[ClientCallableExceptionConstraint(FixedId = "2", ErrorType = typeof(UnauthorizedAccessException), Condition = "Insufficient permissions to perform operation")]
		public void CheckOut()
		{
			this.CheckOut(SPFile.SPCheckOutType.Online, null);
		}

		// Token: 0x0600D0D6 RID: 53462 RVA: 0x00530D78 File Offset: 0x0052EF78
		public void CheckOut(bool checkOutToLocal, string lastModifiedDate)
		{
			SPFile.SPCheckOutType checkOutType = this.CheckOutType;
			if (checkOutType == SPFile.SPCheckOutType.None)
			{
				this.CheckOut(checkOutToLocal ? SPFile.SPCheckOutType.Offline : SPFile.SPCheckOutType.Online, lastModifiedDate);
				return;
			}
			this.ConvertCheckOut(checkOutType, checkOutToLocal ? SPFile.SPCheckOutType.Offline : SPFile.SPCheckOutType.Online, lastModifiedDate);
		}

		// Token: 0x0600D0D7 RID: 53463 RVA: 0x00530DB0 File Offset: 0x0052EFB0
		[SuppressPoundPercentUnsafeRef(new string[] { "4bfb69d4-33a9-4a8d-881d-2fdbffbb0634", "84b03d49-433e-4675-8c81-45bd5395adc9" })]
		public void CheckOut(SPFile.SPCheckOutType checkOutType, string lastModifiedDate)
		{
			if (checkOutType == SPFile.SPCheckOutType.None)
			{
				throw SPFileCheckOutException.MakeGenericException(this, SPFileCheckOutExceptionType.BadCheckOutArguments);
			}
			try
			{
				using (SPAuditLog.SuppressActivityLoggingScope.CreateTargetedSuppression(this.FullUrl))
				{
					this.Web.Request.CheckOutFile(this.Web.Url, this.Url, (int)checkOutType, lastModifiedDate);
					this.m_iLevel = new SPFileLevel?(SPFileLevel.Checkout);
				}
				SPFile.WriteFileActivityLog(this, SharePointAuditOperation.FileCheckedOut, null, null, null, default(Guid), default(Guid), false, 0L);
			}
			catch (Exception ex)
			{
				throw this.MakeException(ex);
			}
			finally
			{
				this.DirtyThisFileObject();
			}
		}

		// Token: 0x0600D0D8 RID: 53464 RVA: 0x00530E70 File Offset: 0x0052F070
		[SuppressPoundPercentUnsafeRef(new string[] { "4bfb69d4-33a9-4a8d-881d-2fdbffbb0634" })]
		internal void ConvertCheckOut(SPFile.SPCheckOutType fromType, SPFile.SPCheckOutType toType, string lastModifiedDate)
		{
			if (fromType == SPFile.SPCheckOutType.None || toType == SPFile.SPCheckOutType.None)
			{
				throw SPFileCheckOutException.MakeGenericException(this, SPFileCheckOutExceptionType.BadCheckOutArguments);
			}
			try
			{
				this.Web.Request.ConvertCheckout(this.Web.Url, this.Url, (int)fromType, (int)toType, lastModifiedDate);
			}
			catch (Exception ex)
			{
				throw this.MakeException(ex);
			}
			finally
			{
				this.DirtyThisFileObject();
			}
		}

		// Token: 0x0600D0D9 RID: 53465 RVA: 0x00530EE4 File Offset: 0x0052F0E4
		[SuppressPoundPercentUnsafeRef(new string[] { "4bfb69d4-33a9-4a8d-881d-2fdbffbb0634", "84b03d49-433e-4675-8c81-45bd5395adc9" })]
		[ClientCallable]
		public void UndoCheckOut()
		{
			try
			{
				using (SPAuditLog.SuppressActivityLoggingScope.CreateTargetedSuppression(this.FullUrl))
				{
					this.Web.Request.UncheckOutFile(this.Web.Url, this.Url);
				}
				SPFile.WriteFileActivityLog(this, SharePointAuditOperation.FileCheckOutDiscarded, null, null, null, default(Guid), default(Guid), false, 0L);
			}
			catch (Exception ex)
			{
				throw this.MakeException(ex);
			}
			finally
			{
				this.m_iLevel = null;
				this.DirtyThisFileObject();
			}
		}

		// Token: 0x0600D0DA RID: 53466 RVA: 0x00530F94 File Offset: 0x0052F194
		public void CheckIn(string comment, SPCheckinType checkInType)
		{
			this.CheckIn(comment, checkInType, false, 0);
		}

		// Token: 0x0600D0DB RID: 53467 RVA: 0x00530FA0 File Offset: 0x0052F1A0
		public void CheckIn(string comment)
		{
			this.CheckIn(comment, SPCheckinType.MinorCheckIn);
		}

		// Token: 0x0600D0DC RID: 53468 RVA: 0x00530FAA File Offset: 0x0052F1AA
		[ClientCallableMethod(Name = "CheckIn")]
		internal void CheckIn_Client([ClientCallableConstraint(Type = ClientCallableConstraintType.MaxLength, Value = 1023)] string comment, SPCheckinType checkInType)
		{
			if (this.InDocumentLibrary && this.Item.MissingRequiredFields)
			{
				throw new SPException(SPResource.GetString("CheckInWithMissingFields", new object[0]));
			}
			this.CheckIn(comment, checkInType, false, 0);
		}

		// Token: 0x0600D0DD RID: 53469 RVA: 0x00530FE4 File Offset: 0x0052F1E4
		[SuppressPoundPercentUnsafeRef(new string[] { "4bfb69d4-33a9-4a8d-881d-2fdbffbb0634", "84b03d49-433e-4675-8c81-45bd5395adc9" })]
		internal void CheckIn(string comment, SPCheckinType checkInType, bool bIsMigrate, int modifiedById)
		{
			if (checkInType > SPCheckinType.OverwriteCheckIn || checkInType < SPCheckinType.MinorCheckIn)
			{
				throw new SPException(SPResource.GetString("CheckinTypeError", new object[0]));
			}
			SP2DSafeArrayWriter sp2DSafeArrayWriter = new SP2DSafeArrayWriter();
			SP2DSafeArrayWriter sp2DSafeArrayWriter2 = new SP2DSafeArrayWriter();
			try
			{
				using (SPAuditLog.SuppressActivityLoggingScope.CreateTargetedSuppression(this.FullUrl))
				{
					this.Web.Request.CheckInFile(this.Web.Url, this.Url, (int)checkInType, comment, bIsMigrate, modifiedById, sp2DSafeArrayWriter, sp2DSafeArrayWriter2);
				}
				SPFile.WriteFileActivityLog(this, SharePointAuditOperation.FileCheckedIn, null, null, null, default(Guid), default(Guid), false, 0L);
			}
			catch (Exception ex)
			{
				throw this.MakeException(ex, sp2DSafeArrayWriter, sp2DSafeArrayWriter2);
			}
			finally
			{
				if (this.m_FileVersions != null)
				{
					this.m_FileVersions.Dirty();
				}
				this.m_iLevel = null;
				this.DirtyThisFileObject();
			}
		}

		// Token: 0x0600D0DE RID: 53470 RVA: 0x005310DC File Offset: 0x0052F2DC
		[ClientCallableExceptionConstraint(FixedId = "7", ErrorType = typeof(SPFileLockException), ErrorCode = -2147018894, Condition = "There is a shared lock on the file")]
		[ClientCallableExceptionConstraint(FixedId = "9", ErrorType = typeof(SPFileLockException), ErrorCode = -2147024729, Condition = "The file is not locked")]
		[ClientCallableExceptionConstraint(FixedId = "6", ErrorType = typeof(SPFileLockException), ErrorCode = -2147018887, Condition = "There is an exclusive lock on the file")]
		[ClientCallable]
		[ClientCallableExceptionConstraint(FixedId = "1", ErrorType = typeof(SPException), Condition = "You can only publish, unpublish documents in a minor version enabled list. You cannot perform this action on a checked out document. You can only Unpublish a major version or approved document. Or Cancel publish for a pending document.")]
		public void Publish([ClientCallableConstraint(Type = ClientCallableConstraintType.MaxLength, Value = 1023)] string comment)
		{
			this.PublishOrUnPublish(comment, true);
		}

		// Token: 0x0600D0DF RID: 53471 RVA: 0x005310E6 File Offset: 0x0052F2E6
		[ClientCallableExceptionConstraint(FixedId = "9", ErrorType = typeof(SPFileLockException), ErrorCode = -2147024729, Condition = "The file is not locked")]
		[ClientCallableExceptionConstraint(FixedId = "6", ErrorType = typeof(SPFileLockException), ErrorCode = -2147018887, Condition = "There is an exclusive lock on the file")]
		[ClientCallableExceptionConstraint(FixedId = "7", ErrorType = typeof(SPFileLockException), ErrorCode = -2147018894, Condition = "There is a shared lock on the file")]
		[ClientCallable]
		public void UnPublish([ClientCallableConstraint(Type = ClientCallableConstraintType.MaxLength, Value = 1023)] string comment)
		{
			this.PublishOrUnPublish(comment, false);
		}

		// Token: 0x0600D0E0 RID: 53472 RVA: 0x005310F0 File Offset: 0x0052F2F0
		[SuppressPoundPercentUnsafeRef(new string[] { "4bfb69d4-33a9-4a8d-881d-2fdbffbb0634" })]
		public void TakeOffline()
		{
			try
			{
				this.Web.Request.TakePublishFileOffline(this.Web.Url, this.Url);
			}
			catch (Exception ex)
			{
				throw this.MakeException(ex);
			}
			finally
			{
				this.m_iLevel = null;
				this.DirtyThisFileObject();
			}
		}

		// Token: 0x0600D0E1 RID: 53473 RVA: 0x0053115C File Offset: 0x0052F35C
		[ClientCallable]
		public void Approve(string comment)
		{
			this.ApproveOrDeny(comment, true);
		}

		// Token: 0x0600D0E2 RID: 53474 RVA: 0x00531166 File Offset: 0x0052F366
		[ClientCallable]
		public void Deny(string comment)
		{
			this.ApproveOrDeny(comment, false);
		}

		// Token: 0x0600D0E3 RID: 53475 RVA: 0x00531170 File Offset: 0x0052F370
		public void ScheduleStart(DateTime startDate)
		{
			this.ScheduleStart(startDate, true, string.Empty);
		}

		// Token: 0x0600D0E4 RID: 53476 RVA: 0x0053117F File Offset: 0x0052F37F
		public void ScheduleStart(DateTime startDate, string approvalComment)
		{
			this.ScheduleStart(startDate, true, approvalComment);
		}

		// Token: 0x0600D0E5 RID: 53477 RVA: 0x0053118A File Offset: 0x0052F38A
		public void ScheduleStart(DateTime startDate, bool setModerationStatus)
		{
			this.ScheduleStart(startDate, setModerationStatus, string.Empty);
		}

		// Token: 0x0600D0E6 RID: 53478 RVA: 0x0053119C File Offset: 0x0052F39C
		public void ScheduleStart(DateTime startDate, bool setModerationStatus, string approvalComment)
		{
			SPListItem item = this.Item;
			if (item == null || !item.ParentList.EnableMinorVersions)
			{
				throw new SPException(SPResource.GetString("ScheduleRequiresMinorVersionsEnabledError", new object[0]));
			}
			if (!item.ParentList.EnableModeration)
			{
				throw new SPException(SPResource.GetString("ScheduleRequiresModerationEnabledError", new object[0]));
			}
			item.CheckPermissions(SPBasePermissions.ApproveItems);
			SPUser currentUser = this.Web.CurrentUser;
			SPModerationInformation moderationInformation = item.ModerationInformation;
			if (moderationInformation.Status == SPModerationStatusType.Approved)
			{
				throw new SPException(SPResource.GetString("SchedulingApprovedItemError", new object[0]));
			}
			this.AddFileWorkItem(SPFile.ApprovalWorkItemType, startDate, currentUser, SPFile.GetTextPayLoadForApprovalComment(approvalComment));
			if (setModerationStatus)
			{
				moderationInformation.Status = SPModerationStatusType.Scheduled;
				item.Update();
				this.m_iLevel = null;
				this.DirtyThisFileObject();
			}
		}

		// Token: 0x0600D0E7 RID: 53479 RVA: 0x0053126C File Offset: 0x0052F46C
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

		// Token: 0x0600D0E8 RID: 53480 RVA: 0x0053134C File Offset: 0x0052F54C
		public void ScheduleEnd(DateTime endDate)
		{
			SPListItem item = this.Item;
			if (item == null || !item.ParentList.EnableMinorVersions)
			{
				throw new SPException(SPResource.GetString("ScheduleRequiresMinorVersionsEnabledError", new object[0]));
			}
			if (!item.ParentList.EnableModeration)
			{
				throw new SPException(SPResource.GetString("ScheduleRequiresModerationEnabledError", new object[0]));
			}
			item.CheckPermissions(SPBasePermissions.ApproveItems);
			if (endDate != DateTime.MaxValue)
			{
				SPUser currentUser = this.Web.CurrentUser;
				this.AddFileWorkItem(SPFile.UnpublishWorkItemType, endDate, currentUser, string.Empty);
				return;
			}
			if (item.DoesUserHavePermissions(SPBasePermissions.ManageWeb))
			{
				this.RemoveExistingWorkItems(SPFile.UnpublishWorkItemType);
				return;
			}
			Guid siteId = this.Item.Web.Site.ID;
			Guid webId = this.Item.Web.ID;
			Guid itemId = this.Item.UniqueId;
			SPSecurity.RunWithElevatedPrivileges(delegate
			{
				using (SPSite spsite = new SPSite(siteId))
				{
					using (SPWeb spweb = spsite.OpenWeb(webId))
					{
						SPFile file = spweb.GetFile(itemId);
						file.RemoveExistingWorkItems(SPFile.UnpublishWorkItemType);
					}
				}
			});
		}

		// Token: 0x0600D0E9 RID: 53481 RVA: 0x005315A0 File Offset: 0x0052F7A0
		private Guid AddFileWorkItem(Guid workItemType, DateTime jobDate, SPUser jobUser, string textPayLoad)
		{
			SPWorkItemCollection workItems = null;
			Guid workItemID = Guid.NewGuid();
			SPSecurity.RunWithElevatedPrivileges(delegate
			{
				using (SPSite spsite = new SPSite(this.Item.Web.Site.ID))
				{
					using (SPWeb spweb = spsite.OpenWeb(this.Item.Web.ID))
					{
						SPFile file = spweb.GetFile(this.Item.UniqueId);
						try
						{
							file.RemoveExistingWorkItems(workItemType);
							workItems = file.GetWorkItems(workItemType);
						}
						catch (SPException)
						{
							throw new SPException(SPResource.GetString("SchedulingNotEnabledError", new object[0]));
						}
						bool allowUnsafeUpdates = spweb.AllowUnsafeUpdates;
						spweb.AllowUnsafeUpdates = true;
						workItems.Add(jobDate, workItemID, Guid.Empty, this.Item.ID, this.UniqueId, this.UniqueId, true, jobUser.ID, null, textPayLoad, false);
						spweb.AllowUnsafeUpdates = allowUnsafeUpdates;
					}
				}
			});
			return workItemID;
		}

		// Token: 0x0600D0EA RID: 53482 RVA: 0x00531600 File Offset: 0x0052F800
		private SPWorkItemCollection GetWorkItems(Guid workItemType)
		{
			SPList parentList = this.Item.ParentList;
			SPFile.SPFileWorkItemHost spfileWorkItemHost = new SPFile.SPFileWorkItemHost(this, workItemType);
			return new SPWorkItemCollection(spfileWorkItemHost, this.Web, parentList, workItemType, parentList.ID);
		}

		// Token: 0x0600D0EB RID: 53483 RVA: 0x00531638 File Offset: 0x0052F838
		private void RemoveExistingWorkItems(Guid workItemType)
		{
			SPWorkItemCollection workItems = this.GetWorkItems(workItemType);
			if (workItems.Count > 0)
			{
				for (int i = workItems.Count - 1; i >= 0; i--)
				{
					workItems[i].Delete();
				}
			}
		}

		// Token: 0x0600D0EC RID: 53484 RVA: 0x00531678 File Offset: 0x0052F878
		[SuppressPoundPercentUnsafeRef(new string[] { "4bfb69d4-33a9-4a8d-881d-2fdbffbb0634" })]
		private void PublishOrUnPublish(string comment, bool fPublish)
		{
			SPListItem item = this.Item;
			if (item == null || !item.ParentList.EnableMinorVersions)
			{
				throw new SPException(SPResource.GetString("PublishError", new object[0]));
			}
			if (this.CheckOutType == SPFile.SPCheckOutType.Online)
			{
				throw new SPException(SPResource.GetString("ChangeStateCheckoutError", new object[0]));
			}
			SPModerationInformation moderationInformation = item.ModerationInformation;
			if (!fPublish && ((moderationInformation != null && (moderationInformation.Status == SPModerationStatusType.Draft || moderationInformation.Status == SPModerationStatusType.Denied)) || (moderationInformation == null && this.MinorVersion != 0)))
			{
				throw new SPException(SPResource.GetString("UnPublishError", new object[0]));
			}
			try
			{
				this.Web.Request.PublishFile(this.Web.Url, this.Url, comment, fPublish);
			}
			catch (Exception ex)
			{
				throw this.MakeException(ex);
			}
			finally
			{
				this.m_iLevel = null;
				this.DirtyThisFileObject();
			}
		}

		// Token: 0x0600D0ED RID: 53485 RVA: 0x00531774 File Offset: 0x0052F974
		private void ApproveOrDeny(string comment, bool fApprove)
		{
			SPListItem item = this.Item;
			SPModerationInformation spmoderationInformation = null;
			SPRequest request = this.Web.Request;
			string url = this.Web.Url;
			if (item != null)
			{
				spmoderationInformation = item.ModerationInformation;
			}
			if (item == null || spmoderationInformation == null)
			{
				throw new SPException(SPResource.GetString("ApproveError", new object[0]));
			}
			if ((fApprove && spmoderationInformation.Status == SPModerationStatusType.Approved) || (!fApprove && spmoderationInformation.Status == SPModerationStatusType.Denied))
			{
				return;
			}
			if (fApprove)
			{
				spmoderationInformation.Status = SPModerationStatusType.Approved;
			}
			else
			{
				spmoderationInformation.Status = SPModerationStatusType.Denied;
			}
			spmoderationInformation.Comment = comment;
			try
			{
				this.Item.Update();
			}
			catch (Exception ex)
			{
				throw this.MakeException(ex);
			}
			finally
			{
				this.m_iLevel = null;
				this.DirtyThisFileObject();
			}
		}

		// Token: 0x0600D0EE RID: 53486 RVA: 0x00531844 File Offset: 0x0052FA44
		[SuppressPoundPercentUnsafeRef(new string[] { "a1ff5589-a86b-4def-a230-952b687944bd" })]
		private void GetIconUrl()
		{
			string text = string.Empty;
			try
			{
				text = this.ProgID;
			}
			catch (Exception)
			{
				text = string.Empty;
			}
			this.m_strIconUrl = SPUtility.MapToIcon(this.Web, this.ServerRelativeUrl, (text != null) ? text : string.Empty);
		}

		// Token: 0x0600D0EF RID: 53487 RVA: 0x0053189C File Offset: 0x0052FA9C
		internal static string BuildETag(Guid docId, int docVersion, ETagFlags flags)
		{
			string text = null;
			string text2;
			using (SPRequestAny requestAny = SPFarm.RequestAny)
			{
				requestAny.Request.BuildETag(docVersion, docId, flags, out text);
				text2 = text;
			}
			return text2;
		}

		// Token: 0x0600D0F0 RID: 53488 RVA: 0x005318E0 File Offset: 0x0052FAE0
		internal static bool CompareETags(string etag1, string etag2, out bool equal)
		{
			return SPFile.CompareETags(etag1, etag2, false, out equal);
		}

		// Token: 0x0600D0F1 RID: 53489 RVA: 0x005318EC File Offset: 0x0052FAEC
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
				Guid guid = Guid.NewGuid();
				Guid guid2 = Guid.NewGuid();
				int num;
				int num2;
				using (SPRequestAny requestAny = SPFarm.RequestAny)
				{
					ETagFlags etagFlags;
					requestAny.Request.ParseETag(etag1, out num, out guid, out etagFlags);
					ETagFlags etagFlags2;
					requestAny.Request.ParseETag(etag2, out num2, out guid2, out etagFlags2);
				}
				equal = num == num2 && guid == guid2;
			}
			catch
			{
				return false;
			}
			return true;
		}

		// Token: 0x0600D0F2 RID: 53490 RVA: 0x00531990 File Offset: 0x0052FB90
		internal static string GenerateBSNTag(Guid docId, long nextBSN, long timeLastWrittenTicks, bool isDirty)
		{
			return string.Format(CultureInfo.InvariantCulture, "{0},{1},{2},{3}", new object[]
			{
				nextBSN,
				timeLastWrittenTicks,
				docId,
				isDirty ? Guid.NewGuid() : Guid.Empty
			});
		}

		// Token: 0x0600D0F3 RID: 53491 RVA: 0x005319E8 File Offset: 0x0052FBE8
		internal static bool CompareBSNTags(byte partition, string clientBSNTag, string serverBSNTag, out bool incrementallyDifferent)
		{
			ULS.SendTraceTag(22344034U, ULSCat.msoulscat_WSS_Files, ULSTraceLevel.Medium, "Comparing client and server BSN tags: client[{0}], server[{1}].", new object[] { clientBSNTag, serverBSNTag });
			if (string.Equals(clientBSNTag, serverBSNTag, StringComparison.Ordinal))
			{
				incrementallyDifferent = false;
				return true;
			}
			string[] array = clientBSNTag.Split(new char[] { ',' });
			string[] array2 = serverBSNTag.Split(new char[] { ',' });
			bool flag;
			try
			{
				Guid guid = Guid.Parse(array[2]);
				Guid guid2 = Guid.Parse(array2[2]);
				if (guid != guid2)
				{
					incrementallyDifferent = false;
					flag = false;
				}
				else
				{
					long num = long.Parse(array[1], CultureInfo.InvariantCulture);
					long num2 = long.Parse(array2[1], CultureInfo.InvariantCulture);
					long num3 = long.Parse(array[0], CultureInfo.InvariantCulture);
					long num4 = long.Parse(array2[0], CultureInfo.InvariantCulture);
					if (num3 > num4)
					{
						incrementallyDifferent = false;
						flag = false;
					}
					else if (num3 < num4)
					{
						if (new DateTime(num) > new DateTime(num2))
						{
							if (partition == PartitionDefinition.Content.SqlId)
							{
								incrementallyDifferent = false;
								flag = false;
							}
							else
							{
								incrementallyDifferent = true;
								flag = false;
							}
						}
						else
						{
							incrementallyDifferent = true;
							flag = false;
						}
					}
					else if (num == num2)
					{
						Guid guid3 = Guid.Parse(array[3]);
						Guid guid4 = Guid.Parse(array2[3]);
						if (guid3 != guid4)
						{
							incrementallyDifferent = true;
							flag = false;
						}
						else
						{
							incrementallyDifferent = true;
							flag = true;
						}
					}
					else if (partition == PartitionDefinition.Content.SqlId)
					{
						incrementallyDifferent = false;
						flag = false;
					}
					else
					{
						incrementallyDifferent = true;
						flag = false;
					}
				}
			}
			catch
			{
				incrementallyDifferent = true;
				flag = false;
			}
			return flag;
		}

		// Token: 0x0600D0F4 RID: 53492 RVA: 0x00531B88 File Offset: 0x0052FD88
		internal string GetNextContentTag(Guid newDocId, string currentContentTag)
		{
			string text;
			try
			{
				int num;
				int num2;
				Guid guid;
				if (currentContentTag == null)
				{
					num = 0;
					num2 = 0;
					guid = newDocId;
				}
				else
				{
					this.Web.Request.ParseCTag(currentContentTag, out num2, out num, out guid);
				}
				if (this.Exists)
				{
					guid = this.UniqueId;
					if (num2 <= 0)
					{
						num2 = this.DocVersion;
					}
				}
				this.Web.Request.BuildCTag(num2 + 1, num + 1, guid, out text);
			}
			catch (Exception ex)
			{
				ULS.SendTraceTag(1735274867U, ULSCat.msoulscat_WSS_Files, ULSTraceLevel.Medium, "Could not generate next ContentTag from {0}. {1}.", new object[] { currentContentTag, ex });
				throw;
			}
			return text;
		}

		// Token: 0x0600D0F5 RID: 53493 RVA: 0x00531C2C File Offset: 0x0052FE2C
		internal static bool CompareContentTags(string contentTag1, string contentTag2, bool strictMatch, out int match)
		{
			match = -2;
			int num;
			int num2;
			Guid guid;
			int num3;
			int num4;
			Guid guid2;
			try
			{
				using (SPRequestAny requestAny = SPFarm.RequestAny)
				{
					requestAny.Request.ParseCTag(contentTag1, out num, out num2, out guid);
					requestAny.Request.ParseCTag(contentTag2, out num3, out num4, out guid2);
				}
			}
			catch (Exception ex)
			{
				ULS.SendTraceTag(1735274868U, ULSCat.msoulscat_WSS_Files, ULSTraceLevel.Medium, "Could not compare ContentTags with strict match={0}, {1} == {2}. {3}.", new object[] { strictMatch, contentTag1, contentTag2, ex });
				return false;
			}
			if (guid == Guid.Empty || guid2 == Guid.Empty || guid != guid2)
			{
				match = -2;
			}
			else if (strictMatch)
			{
				if (num2 == num4 && num == num3)
				{
					match = 0;
				}
				else if (num2 == num4)
				{
					if (num < num3)
					{
						match = -1;
					}
					else
					{
						match = 1;
					}
				}
				else if (num == num3)
				{
					if (num2 < num4)
					{
						match = -1;
					}
					else
					{
						match = 1;
					}
				}
				else if (num2 < num4)
				{
					match = -1;
				}
				else
				{
					match = 1;
				}
			}
			else if (num2 == num4)
			{
				match = 0;
			}
			else if (num2 < num4)
			{
				match = -1;
			}
			else
			{
				match = 1;
			}
			return true;
		}

		// Token: 0x0600D0F6 RID: 53494 RVA: 0x00531D64 File Offset: 0x0052FF64
		[ClientCallableMethod(OperationType = OperationType.Read)]
		internal static int GetContentVerFromTag(string contentTag)
		{
			int num = 0;
			int num2 = 0;
			try
			{
				using (SPRequestAny requestAny = SPFarm.RequestAny)
				{
					Guid guid;
					requestAny.Request.ParseCTag(contentTag, out num2, out num, out guid);
				}
			}
			catch (Exception ex)
			{
				ULS.SendTraceTag(1735274869U, ULSCat.msoulscat_WSS_Files, ULSTraceLevel.Medium, "Could not get ContentVersion from ContentTag {0}. {1}", new object[] { contentTag, ex });
				num = 0;
			}
			return num;
		}

		// Token: 0x0600D0F7 RID: 53495 RVA: 0x00531DEC File Offset: 0x0052FFEC
		[SubsetCallableExcludeMember(SubsetCallableExcludeMemberType.MarshalByRefObject)]
		public void SaveFileFormatMetaInfoStream(Stream data, int dataOffset, int dataLength, bool failIfExists, string etagMatch)
		{
			this.SaveFFM(data, dataOffset, dataLength, failIfExists, etagMatch, null);
		}

		// Token: 0x0600D0F8 RID: 53496 RVA: 0x00531DFC File Offset: 0x0052FFFC
		[SuppressPoundPercentUnsafeRef(new string[] { "4bfb69d4-33a9-4a8d-881d-2fdbffbb0634" })]
		internal void SaveFFM(Stream data, int dataOffset, int dataLength, bool failIfExists, string etagMatch, string contentTagMatch)
		{
			Guid guid = Guid.Empty;
			int num = -1;
			try
			{
				SPFileLevel level = this.Level;
				if (etagMatch != null)
				{
					using (SPRequestAny requestAny = SPFarm.RequestAny)
					{
						ETagFlags etagFlags;
						requestAny.Request.ParseETag(etagMatch, out num, out guid, out etagFlags);
					}
					if (guid != this.UniqueId)
					{
						throw SPUtility.GetStandardArgumentException("etagMatch");
					}
				}
				else
				{
					guid = this.UniqueId;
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
						ULS.SendTraceTag(1681419112U, ULSCat.msoulscat_WSS_Files, ULSTraceLevel.Medium, "Saving FFM with size {0} for file {1}.", new object[] { dataLength, this.Url });
					}
				}
				else if (dataLength != 0)
				{
					throw SPUtility.GetStandardArgumentException("dataLength");
				}
				using (SPSqlCommand spsqlCommand = SPStoredProceduresContent.proc_SaveFileFormatMetaInfo(new Guid?(this.Web.Site.ID), new Guid?(guid), new byte?((byte)level), (etagMatch == null) ? null : new int?(num), (contentTagMatch == null) ? null : new int?(SPFile.GetContentVerFromTag(contentTagMatch)), (data == null) ? null : array, new int?(dataLength), new bool?(failIfExists)))
				{
					this.Web.Site.SqlSession.ExecuteNonQuery(spsqlCommand);
					SPFileFragmentManager.HandleSqlResult(spsqlCommand.ReturnValue);
				}
			}
			catch (Exception ex)
			{
				throw this.MakeException(ex);
			}
		}

		// Token: 0x0600D0F9 RID: 53497 RVA: 0x00531FD0 File Offset: 0x005301D0
		[SubsetCallableExcludeMember(SubsetCallableExcludeMemberType.MarshalByRefObject)]
		public Stream OpenFileFormatMetaInfoStream(string etagMatch)
		{
			bool flag;
			return this.OpenFFM(etagMatch, null, out flag);
		}

		// Token: 0x0600D0FA RID: 53498 RVA: 0x00531FE8 File Offset: 0x005301E8
		internal Stream OpenFFM(string etagMatch, string contentTagMatch, out bool ffmConsistent)
		{
			Stream stream = null;
			Guid guid = Guid.Empty;
			int num = -1;
			ffmConsistent = false;
			try
			{
				SPFileLevel level = this.Level;
				if (etagMatch != null)
				{
					using (SPRequestAny requestAny = SPFarm.RequestAny)
					{
						ETagFlags etagFlags;
						requestAny.Request.ParseETag(etagMatch, out num, out guid, out etagFlags);
					}
					if (guid != this.UniqueId)
					{
						throw SPUtility.GetStandardArgumentException("etagMatch");
					}
				}
				else
				{
					guid = this.UniqueId;
				}
				using (SPSqlCommand spsqlCommand = SPStoredProceduresContent.proc_FetchFileFormatMetaInfo(new Guid?(this.Web.Site.ID), new Guid?(guid), new byte?((byte)level), (etagMatch == null) ? null : new int?(num), (contentTagMatch == null) ? null : new int?(SPFile.GetContentVerFromTag(contentTagMatch))))
				{
					using (SqlDataReader sqlDataReader = this.Web.Site.SqlSession.ExecuteReader(spsqlCommand, CommandBehavior.SequentialAccess))
					{
						if (sqlDataReader.Read())
						{
							if (sqlDataReader.IsDBNull(0))
							{
								stream = null;
							}
							else
							{
								stream = this.FileStreamFactory.CreateStream(sqlDataReader, 0);
								this.FileStreamFactory.DiscardBuffer();
							}
							ffmConsistent = sqlDataReader.GetSqlBoolean(1).IsTrue;
						}
					}
					SPFileFragmentManager.HandleSqlResult(spsqlCommand.ReturnValue);
				}
			}
			catch (Exception ex)
			{
				if (stream != null)
				{
					stream.Close();
				}
				throw this.MakeException(ex);
			}
			return stream;
		}

		// Token: 0x0600D0FB RID: 53499 RVA: 0x005321B4 File Offset: 0x005303B4
		[SubsetCallableExcludeMember(SubsetCallableExcludeMemberType.UnsupportedSPType)]
		public void DeleteAllPersonalizations(int userId)
		{
			SPLimitedWebPartManager splimitedWebPartManager = null;
			try
			{
				splimitedWebPartManager = this.Web.GetLimitedWebPartManager(this.ServerRelativePath, PersonalizationScope.Shared);
			}
			catch
			{
			}
			if (splimitedWebPartManager != null)
			{
				splimitedWebPartManager.WebPartManager.ResetAllPersonalizationState(userId);
			}
		}

		// Token: 0x0600D0FC RID: 53500 RVA: 0x005321FC File Offset: 0x005303FC
		[SubsetCallableExcludeMember(SubsetCallableExcludeMemberType.UnsupportedSPType)]
		public void DeleteAllPersonalizationsAllUsers()
		{
			SPLimitedWebPartManager splimitedWebPartManager = null;
			try
			{
				splimitedWebPartManager = this.Web.GetLimitedWebPartManager(this.ServerRelativePath, PersonalizationScope.Shared);
			}
			catch
			{
			}
			if (splimitedWebPartManager != null)
			{
				splimitedWebPartManager.WebPartManager.ResetAllPersonalizationState();
			}
		}

		// Token: 0x0600D0FD RID: 53501 RVA: 0x00532244 File Offset: 0x00530444
		[SuppressPoundPercentUnsafeRef(new string[] { "4bfb69d4-33a9-4a8d-881d-2fdbffbb0634" })]
		[ClientCallableExceptionConstraint(FixedId = "4", ErrorType = typeof(FileNotFoundException), Condition = "New instance of initialstate webpartmanager must exist")]
		[SubsetCallableExcludeMember(SubsetCallableExcludeMemberType.UnsupportedSPType)]
		[ClientCallableMethod(CacheReturnValue = true, OperationType = OperationType.Read, ClientMethodEndCodeSnippet = "CheckScope({0});")]
		[ClientCallableExceptionConstraint(FixedId = "5", ErrorType = typeof(SPException), Condition = "1)Url extension is null\\n2)Url extension is empty\n3)Url extension is not aspx\n4)Url extension is not master or ascx and url extension is not allowmasterpage")]
		public SPLimitedWebPartManager GetLimitedWebPartManager(PersonalizationScope scope)
		{
			if (PersonalizationScope.Shared != scope && scope != PersonalizationScope.User)
			{
				throw new ArgumentOutOfRangeException("scope");
			}
			SPResourcePath spresourcePath = SPUrlUtility.CombineUrl(this.Web.Path, this.Path);
			Uri uri = SPResourcePath.ToUri(spresourcePath);
			return this.Web.GetLimitedWebPartManagerInternal(uri, (PersonalizationScope.Shared == scope) ? PageView.Shared : PageView.Personal, false, true);
		}

		// Token: 0x0600D0FE RID: 53502 RVA: 0x0053229C File Offset: 0x0053049C
		[Obsolete("Use SPFile.GetLimitedWebPartManager instead.")]
		public SPWebPartCollection GetWebPartCollection(Storage storage)
		{
			if (ULS.ShouldTrace(ULSCat.msoulscat_WSS_Files, ULSTraceLevel.Verbose))
			{
				ULS.SendTraceTag(926246505U, ULSCat.msoulscat_WSS_Files, ULSTraceLevel.Verbose, "{0}", new object[] { string.Format(CultureInfo.InvariantCulture, "Obsolete API SPFile.GetWebPartCollection is being called by {0}.\nUse of this API should be eliminated over time to ensure a smooth upgrade to future versions of Microsoft SharePoint Foundation that no longer support this API.", new object[] { SPUtility.StackTraceString(1) }) });
			}
			SPWebPartCollection spwebPartCollection = null;
			if (Storage.Personal != storage && Storage.Shared != storage)
			{
				throw new ArgumentException(WebPartPageResource.GetString("InvalidStorage"));
			}
			try
			{
				SPLimitedWebPartManager limitedWebPartManager = this.GetLimitedWebPartManager((Storage.Shared == storage) ? PersonalizationScope.Shared : PersonalizationScope.User);
				spwebPartCollection = limitedWebPartManager.WebPartManager.SPWebParts;
			}
			catch (FileNotFoundException)
			{
				spwebPartCollection = null;
			}
			return spwebPartCollection;
		}

		// Token: 0x0600D0FF RID: 53503 RVA: 0x00532348 File Offset: 0x00530548
		[SuppressPoundPercentUnsafeRef(new string[] { "4bfb69d4-33a9-4a8d-881d-2fdbffbb0634" })]
		public byte[] GetHtmlTranslateCacheItem(string strTranslatedName, int jobType)
		{
			string text = "";
			return (byte[])this.Web.Request.GetHtmlTrCacheItemIfValid(this.Web.Url + "/" + this.Url, strTranslatedName, jobType, out text);
		}

		// Token: 0x0600D100 RID: 53504 RVA: 0x0053238F File Offset: 0x0053058F
		[SuppressPoundPercentUnsafeRef(new string[] { "4bfb69d4-33a9-4a8d-881d-2fdbffbb0634" })]
		public void SetHtmlTranslateCacheItem(string strTranslatedName, int jobType, bool fMainThicketFile, byte[] rgbFileContents)
		{
			this.Web.Request.SetHtmlTrCacheItem(this.Web.Url + "/" + this.Url, strTranslatedName, jobType, fMainThicketFile, rgbFileContents);
		}

		// Token: 0x0600D101 RID: 53505 RVA: 0x005323C4 File Offset: 0x005305C4
		[SuppressPoundPercentUnsafeRef(new string[] { "4bfb69d4-33a9-4a8d-881d-2fdbffbb0634" })]
		public string GetHtmlTranslateCacheNameFromStsName(int jobType)
		{
			string text = "";
			this.Web.Request.GetHtmlTrCacheItemIfValid(this.Web.Url + "/" + this.Url, null, jobType, out text);
			return text;
		}

		// Token: 0x0600D102 RID: 53506 RVA: 0x00532408 File Offset: 0x00530608
		[Obsolete("This member is obsolete - use the specialized Office services for converting documents", false)]
		[SubsetCallableIncludeObsoleteMember]
		public SPFileConversionState GetConversionState(Guid ConverterId, Guid workItemId)
		{
			SPWebApplication webApplication = this.Web.Site.WebApplication;
			if (!webApplication.DocumentConversionsEnabled)
			{
				return SPFileConversionState.NotAvailable;
			}
			SPDocumentConverter converter = webApplication.DocumentConverters.GetConverter(ConverterId);
			if (converter == null || !converter.SupportsFile(this.Name))
			{
				return SPFileConversionState.NotAvailable;
			}
			if (this.GetConvertedFile(ConverterId) != null)
			{
				return SPFileConversionState.Completed;
			}
			if (workItemId != Guid.Empty)
			{
				SPWorkItemCollection spworkItemCollection = new SPWorkItemCollection(this.Web.Site, this.Web, this.Item.ParentList, SPWssDocConversionsWIJD.DocConversionsWIType, Guid.Empty);
				SPWorkItem spworkItem = spworkItemCollection[workItemId];
				try
				{
					if ((spworkItem.InternalState & SPWorkItemStatus.Completed) == SPWorkItemStatus.None)
					{
						return SPFileConversionState.Pending;
					}
				}
				catch (ArgumentNullException)
				{
				}
			}
			foreach (object obj in new SPWorkItemCollection(this.Web.Site, this.Web, this.Item.ParentList, SPWssDocConversionsWIJD.DocConversionsWIType, this.Item.ParentList.ID)
			{
				DefaultBatchId = this.UniqueId,
				GetAllWorkItems = true
			})
			{
				SPWorkItem spworkItem2 = (SPWorkItem)obj;
				ExecutingTransformRequest executingTransformRequest = new ExecutingTransformRequest();
				if (executingTransformRequest.FInit(SPDTUtils.DecodeProperties(spworkItem2.BinaryPayload)) && executingTransformRequest.ConverterId == ConverterId)
				{
					return SPFileConversionState.Pending;
				}
			}
			return SPFileConversionState.Available;
		}

		// Token: 0x0600D103 RID: 53507 RVA: 0x00532688 File Offset: 0x00530888
		[Obsolete("This member is obsolete - use the specialized Office services instead", false)]
		[SubsetCallableExcludeMember(SubsetCallableExcludeMemberType.PerSpec)]
		public SPFileConversionResult Convert(Guid ConverterId, string newFileName, string configInfo, string handlerAssembly, string handlerClass, byte priority, string peopleToAlert, bool sendACopy, bool synchronous, out Guid workItemId)
		{
			workItemId = Guid.Empty;
			switch (this.GetConversionState(ConverterId, Guid.Empty))
			{
			case SPFileConversionState.NotAvailable:
				return SPFileConversionResult.NotAvailable;
			case SPFileConversionState.Pending:
				return SPFileConversionResult.Pending;
			case SPFileConversionState.Completed:
				return SPFileConversionResult.AlreadyCompleted;
			}
			SPWebApplication webApplication = this.Web.Site.WebApplication;
			SPDocumentConverter converter = webApplication.DocumentConverters.GetConverter(ConverterId);
			if (this.IsIRMed)
			{
				if (!this.Web.Request.FIrmProtectorFor(SPResourcePath.ToStorePath(SPResourcePath.FromDecodedUrl(newFileName + "." + converter.ConvertTo))))
				{
					return SPFileConversionResult.Blocked;
				}
				sendACopy = false;
			}
			ExecutingTransformRequest etr = new ExecutingTransformRequest();
			if (etr.FInit(ConverterId, newFileName, configInfo, peopleToAlert, this.Web.CurrentUser.LoginName, this.Web.Site.Url, handlerAssembly, handlerClass, sendACopy, this.Web.Site.ID, this.Web.ID, this.UniqueId))
			{
				if (synchronous)
				{
					SPDocumentTransformDriver spdocumentTransformDriver = new SPDocumentTransformDriver();
					SPFileConversionResult spfileConversionResult = spdocumentTransformDriver.Transform(webApplication, etr);
					spdocumentTransformDriver.Dispose();
					return spfileConversionResult;
				}
				Guid workItemIdT = Guid.Empty;
				SPSecurity.RunWithElevatedPrivileges(delegate
				{
					SPSite spsite = null;
					try
					{
						spsite = new SPSite(etr.SiteUrl);
						workItemIdT = spsite.AddWorkItem(Guid.NewGuid(), DateTime.UtcNow, SPWssDocConversionsWIJD.DocConversionsWIType, this.Web.ID, this.Item.ParentList.ID, this.Item.ID, true, Guid.Empty, this.UniqueId, this.Web.CurrentUser.ID, etr.ToByteArray(), null, Guid.Empty);
					}
					finally
					{
						if (spsite != null)
						{
							spsite.Dispose();
						}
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

		// Token: 0x0600D104 RID: 53508 RVA: 0x0053281C File Offset: 0x00530A1C
		[SubsetCallableIncludeObsoleteMember]
		[Obsolete("This member is obsolete.", false)]
		public SPFile GetConvertedFile(Guid ConverterId)
		{
			foreach (object obj in this.Files)
			{
				SPFile spfile = (SPFile)obj;
				if (spfile.GeneratingConverterId == ConverterId && spfile.SourceLeafName == this.Name && spfile.SourceUIVersion == this.UIVersion)
				{
					return spfile;
				}
			}
			return null;
		}

		// Token: 0x0600D105 RID: 53509 RVA: 0x005328A4 File Offset: 0x00530AA4
		private void GetDirNameLeafName(out SPResourcePath dirName, out SPResourcePath leafName)
		{
			bool flag = true;
			SPResourcePath spresourcePath = SPUtility.ServerRelativeUrlForStore(this.Web.GetServerRelativeUrlFromUrl(this.Path, flag, false));
			Microsoft.SharePoint.WebPartPages.Utility.SplitUrl(spresourcePath, out dirName, out leafName);
		}

		// Token: 0x0600D106 RID: 53510 RVA: 0x005328D4 File Offset: 0x00530AD4
		private void EnsureUniqueId()
		{
			if (this.m_uniqueId != Guid.Empty)
			{
				return;
			}
			SPResourcePath spresourcePath;
			SPResourcePath spresourcePath2;
			this.GetDirNameLeafName(out spresourcePath, out spresourcePath2);
			SqlParameter sqlParameter;
			using (SPSqlCommand spsqlCommand = SPStoredProceduresContent.proc_GetDocIdUrl(new Guid?(this.Web.Site.ID), SPResourcePath.GetDecodedUrlOrDefault(spresourcePath), SPResourcePath.GetDecodedUrlOrDefault(spresourcePath2), out sqlParameter))
			{
				this.Web.Site.SqlSession.ExecuteNonQuery(spsqlCommand);
				if (spsqlCommand.ReturnValue == 0 && !(sqlParameter.Value is DBNull))
				{
					this.m_uniqueId = (Guid)sqlParameter.Value;
				}
			}
			if (this.m_uniqueId == Guid.Empty)
			{
				throw new FileNotFoundException();
			}
		}

		// Token: 0x0600D107 RID: 53511 RVA: 0x005329A0 File Offset: 0x00530BA0
		private void EnsureWebRelativeUrl()
		{
			if (this.m_strWebRelativeUrl != null)
			{
				return;
			}
			if (!SPFarm.CheckFlag(ServerDebugFlags.DisableSecureDocIdFix) && this.Web.Site.ContentDatabase.SupportsGetSecureUrlForDocId)
			{
				Guid guid;
				int num;
				StorePath pathByUniqueId = this.Web.Request.GetPathByUniqueId(SPResourcePath.ToStorePath(this.Web.Path), ref this.m_uniqueId, out guid, out num);
				if (pathByUniqueId.strPath != null)
				{
					this.m_strWebRelativeUrl = this.Web.GetWebRelativeUrlFromUrl(SPResourcePath.Concat(SPResourcePath.DirectorySeparator, SPResourcePath.FromDecodedUrl(pathByUniqueId.strPath)), true, false);
					return;
				}
			}
			else
			{
				using (new SPSecurityOnOperationScope(SPSecurity.SPOperationCode.ReadOnlyOpenPermissionCheck, this.Web))
				{
					using (SPSqlCommand spsqlCommand = SPStoredProceduresContent.proc_GetUrlDocId(new Guid?(this.Web.Site.ID), new Guid?(this.Web.ID), new Guid?(this.m_uniqueId)))
					{
						using (SqlDataReader sqlDataReader = this.Web.Site.SqlSession.ExecuteReader(spsqlCommand))
						{
							if (sqlDataReader.Read())
							{
								string @string = sqlDataReader.GetString(0);
								SPResourcePath spresourcePath = SPResourcePath.FromDecodedUrl(@string);
								string string2 = sqlDataReader.GetString(1);
								SPResourcePath spresourcePath2 = SPResourcePath.FromDecodedUrl(string2);
								if (@string.Length == 0)
								{
									this.m_strWebRelativeUrl = this.Web.GetWebRelativeUrlFromUrl(SPResourcePath.Concat(SPResourcePath.DirectorySeparator, spresourcePath2), true, false);
								}
								else
								{
									this.m_strWebRelativeUrl = this.Web.GetWebRelativeUrlFromUrl(SPResourcePath.Concat(SPResourcePath.DirectorySeparator, spresourcePath, SPResourcePath.DirectorySeparator, spresourcePath2), true, false);
								}
							}
						}
					}
				}
				if (this.m_strWebRelativeUrl == null)
				{
					throw new FileNotFoundException();
				}
			}
		}

		// Token: 0x0600D108 RID: 53512 RVA: 0x00532B88 File Offset: 0x00530D88
		[Obsolete("SPFile.StorageManagementWebPartPageInformation is expensive; avoid using it.")]
		[SubsetCallableExcludeMember(SubsetCallableExcludeMemberType.PerSpec)]
		public static DataTable StorageManagementWebPartPageInformation(SPSite spSite, Guid DocumentGuid, SPSite.StorageManagementSortedOn soVar, SPSite.StorageManagementSortOrder sordVar, uint nMaxResults)
		{
			DataTable dataTable = null;
			uint num = 0U;
			if (sordVar == SPSite.StorageManagementSortOrder.Increasing)
			{
				num |= 16U;
			}
			if (soVar != SPSite.StorageManagementSortedOn.Size)
			{
				throw SPUtility.GetStandardArgumentException("soVar");
			}
			num |= 2U;
			if (spSite == null)
			{
				throw SPUtility.GetStandardArgumentNullException("spSite");
			}
			object obj;
			spSite.RootWeb.Request.GetWebPartPagePersonalizations(spSite.RootWeb.Url, DocumentGuid, num, nMaxResults, out obj);
			object[,] array = (object[,])obj;
			SPFile.StorageManagementPersonalizationColumns storageManagementPersonalizationColumns = SPFile.StorageManagementPersonalizationColumns.UserId;
			if (array != null)
			{
				SPUtility.LoadDataTable(storageManagementPersonalizationColumns.GetType(), ref array, out dataTable);
			}
			else
			{
				dataTable = new DataTable();
			}
			return dataTable;
		}

		// Token: 0x0600D109 RID: 53513 RVA: 0x00532C14 File Offset: 0x00530E14
		internal Exception MakeException(Exception ex, SP2DSafeArrayWriter listRestrictInsertCallback, SP2DSafeArrayWriter listUniqueFieldCallback)
		{
			ULS.SendTraceTag(963473518U, ULSCat.msoulscat_WSS_Files, ULSTraceLevel.High, "File exception: {0}", new object[] { ex });
			SPException ex2 = ex as SPException;
			if (ex2 != null)
			{
				int errorCode = ex2.ErrorCode;
				if (errorCode <= -2147018894)
				{
					if (errorCode <= -2147024729)
					{
						if (errorCode == -2147024738)
						{
							return new SPFileCheckOutException(this, ex2.Message, ex2.ErrorCode, SPFileCheckOutExceptionType.NoCheckOutExists);
						}
						if (errorCode == -2147024729)
						{
							return new SPFileLockException(this, ex2.Message, ex2.ErrorCode, SPFileLockExceptionType.NoLockExists);
						}
					}
					else
					{
						if (errorCode == -2147023436)
						{
							return new SPFileLockException(this, ex2.Message, ex2.ErrorCode, SPFileLockExceptionType.BadLockArguments);
						}
						if (errorCode == -2147018894)
						{
							return new SPFileLockException(this, SPFileLockException.GetFileLockString(this, SPFileLockExceptionType.SharedLockExists), ex2.ErrorCode, SPFileLockExceptionType.SharedLockExists);
						}
					}
				}
				else if (errorCode <= -2130575306)
				{
					if (errorCode == -2147018887)
					{
						return new SPFileLockException(this, SPFileLockException.GetFileLockString(this, SPFileLockExceptionType.ExclusiveLockExists), ex2.ErrorCode, SPFileLockExceptionType.ExclusiveLockExists);
					}
					if (errorCode == -2130575306)
					{
						SPFile.SPCheckOutType spcheckOutType;
						try
						{
							spcheckOutType = this.CheckOutType;
						}
						catch (Exception)
						{
							spcheckOutType = SPFile.SPCheckOutType.Online;
						}
						return new SPFileCheckOutException(this, ex2.Message, ex2.ErrorCode, (spcheckOutType == SPFile.SPCheckOutType.Online) ? SPFileCheckOutExceptionType.OnlineCheckOutExists : SPFileCheckOutExceptionType.OfflineCheckOutExists);
					}
				}
				else
				{
					if (errorCode == -2130575169)
					{
						SPDuplicateValuesFoundException.SPUniqueFieldsInformation spuniqueFieldsInformation;
						if (listUniqueFieldCallback != null)
						{
							spuniqueFieldsInformation = SPDuplicateValuesFoundException.SPUniqueFieldsInformation.DeserializeFromSafeArray(this.ParentFolder.ParentList, listUniqueFieldCallback.DataArray);
						}
						else
						{
							spuniqueFieldsInformation = new SPDuplicateValuesFoundException.SPUniqueFieldsInformation();
							spuniqueFieldsInformation.ErrorMessage = SPResource.GetString("HasDuplicatesExceptionGenericErrorMessage", new object[0]);
						}
						return new SPDuplicateValuesFoundException(ex2.ErrorCode, spuniqueFieldsInformation);
					}
					if (errorCode == -2130575159)
					{
						SPInvalidLookupValuesException.SPInvalidLookupFieldsInformation spinvalidLookupFieldsInformation;
						if (listRestrictInsertCallback != null)
						{
							spinvalidLookupFieldsInformation = SPInvalidLookupValuesException.SPInvalidLookupFieldsInformation.DeserializeFromSafeArray(this.ParentFolder.ParentList, listRestrictInsertCallback.DataArray);
						}
						else
						{
							spinvalidLookupFieldsInformation = new SPInvalidLookupValuesException.SPInvalidLookupFieldsInformation();
							spinvalidLookupFieldsInformation.ErrorMessage = SPResource.GetString("HasInvalidLookupValuesExceptionGenericErrorMessage", new object[0]);
						}
						return new SPInvalidLookupValuesException(ex2.ErrorCode, spinvalidLookupFieldsInformation);
					}
				}
			}
			return ex;
		}

		// Token: 0x0600D10A RID: 53514 RVA: 0x00532E14 File Offset: 0x00531014
		internal Exception MakeException(Exception ex)
		{
			return this.MakeException(ex, null, null);
		}

		// Token: 0x0600D10B RID: 53515 RVA: 0x00532E20 File Offset: 0x00531020
		internal bool FCoauthTransitionsDisabled()
		{
			SPWebApplication webApplication = this.Web.Site.WebApplication;
			bool flag = false;
			if (this.Web.Site.WebApplication.Properties.ContainsKey("DisableCoauthTransitions"))
			{
				try
				{
					flag = global::System.Convert.ToBoolean(webApplication.Properties["DisableCoauthTransitions"], CultureInfo.InvariantCulture);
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
			return flag;
		}

		// Token: 0x0600D10C RID: 53516 RVA: 0x00532EB0 File Offset: 0x005310B0
		[SubsetCallableExcludeMember(SubsetCallableExcludeMemberType.UnsupportedSPType)]
		SharingLinkInfo ISPShareableByLinkObject.ShareByLink(SPShareSettings settings)
		{
			return SPShareByLinkImplementation.ShareByLink(this, settings);
		}

		// Token: 0x0600D10D RID: 53517 RVA: 0x00532EB9 File Offset: 0x005310B9
		[SubsetCallableExcludeMember(SubsetCallableExcludeMemberType.UnsupportedSPType)]
		string ISPShareableByLinkObject.ShareByLink(bool bReadWrite, SPShareByLinkHelper.SharingType type, DateTime? expiration, out SharingLinkInfo sharingLinkInfo)
		{
			return SPShareByLinkImplementation.ShareByLink(this, bReadWrite, type, expiration, out sharingLinkInfo);
		}

		// Token: 0x0600D10E RID: 53518 RVA: 0x00532EC6 File Offset: 0x005310C6
		[ClientCallableMethod(OperationType = OperationType.Read)]
		public string GetPreAuthorizedAccessUrl(int expirationHours)
		{
			return SPShareByLinkImplementation.GetPreAuthorizedAccessUrl(this, new TimeSpan(expirationHours, 0, 0));
		}

		// Token: 0x0600D10F RID: 53519 RVA: 0x00532ED6 File Offset: 0x005310D6
		[SubsetCallableExcludeMember(SubsetCallableExcludeMemberType.UnsupportedSPType)]
		void ISPShareableByLinkObject.UnshareLink(SharingLinkKind kind, Guid? shareId, SPShareByLinkHelper.ShareByLinkOptions options)
		{
			SPShareByLinkImplementation.UnshareLink(this, kind, shareId, options);
		}

		// Token: 0x0600D110 RID: 53520 RVA: 0x00532EE1 File Offset: 0x005310E1
		[SubsetCallableExcludeMember(SubsetCallableExcludeMemberType.UnsupportedSPType)]
		void ISPShareableByLinkObject.UnshareLink(bool bReadWrite, SPShareByLinkHelper.SharingType type, SPShareByLinkHelper.ShareByLinkOptions options)
		{
			SPShareByLinkImplementation.UnshareLink(this, bReadWrite, type, options);
		}

		// Token: 0x0600D111 RID: 53521 RVA: 0x00532EEC File Offset: 0x005310EC
		[SubsetCallableExcludeMember(SubsetCallableExcludeMemberType.UnsupportedSPType)]
		string ISPShareableByLinkObject.GetSharingLink(bool bReadWrite, SPShareByLinkHelper.SharingType type, SPRoleAssignmentCollection roleAssignments, out SharingLinkInfo sharingLinkInfo)
		{
			return SPShareByLinkImplementation.GetSharingLink(this, bReadWrite, type, roleAssignments, out sharingLinkInfo);
		}

		// Token: 0x0600D112 RID: 53522 RVA: 0x00532EF9 File Offset: 0x005310F9
		[SubsetCallableExcludeMember(SubsetCallableExcludeMemberType.UnsupportedSPType)]
		SharingLinkInfo ISPShareableByLinkObject.GetSharingLink(SharingLinkKind kind, Guid? shareId, SPRoleAssignmentCollection roleAssignments)
		{
			return SPShareByLinkImplementation.GetSharingLink(this, kind, shareId, roleAssignments);
		}

		// Token: 0x0600D113 RID: 53523 RVA: 0x00532F04 File Offset: 0x00531104
		[SubsetCallableExcludeMember(SubsetCallableExcludeMemberType.UnsupportedSPType)]
		bool ISPShareableByLinkObject.CanManageSharingLink(bool bReadWrite)
		{
			bool flag = SPShareByLinkImplementation.CanManageSharingLink(this, bReadWrite, SPShareByLinkHelper.SharingType.Default);
			return (!flag || !this.IsCheckedOutAndNeverCheckInBefore()) && flag;
		}

		// Token: 0x0600D114 RID: 53524 RVA: 0x00532F28 File Offset: 0x00531128
		[SubsetCallableExcludeMember(SubsetCallableExcludeMemberType.UnsupportedSPType)]
		bool ISPShareableByLinkObject.CanManageSharingLink(bool bReadWrite, SPShareByLinkHelper.SharingType type)
		{
			bool flag = SPShareByLinkImplementation.CanManageSharingLink(this, bReadWrite, type);
			return (!flag || !this.IsCheckedOutAndNeverCheckInBefore()) && flag;
		}

		// Token: 0x0600D115 RID: 53525 RVA: 0x00532F4C File Offset: 0x0053114C
		[SubsetCallableExcludeMember(SubsetCallableExcludeMemberType.UnsupportedSPType)]
		bool ISPShareableByLinkObject.CanManageSharingLink(bool allowEditing, bool allowAnonymousAccess, bool allowExternalUserAccess, bool peopleSharingLink)
		{
			ShareByLinkFailureReason shareByLinkFailureReason;
			bool flag = SPShareByLinkImplementation.CanManageSharingLink(this, allowEditing, allowAnonymousAccess, allowExternalUserAccess, peopleSharingLink, out shareByLinkFailureReason);
			return (!flag || !this.IsCheckedOutAndNeverCheckInBefore()) && flag;
		}

		// Token: 0x0600D116 RID: 53526 RVA: 0x00532F75 File Offset: 0x00531175
		[SubsetCallableExcludeMember(SubsetCallableExcludeMemberType.UnsupportedSPType)]
		bool ISPShareableByLinkObject.CanGetSharingLink(bool bReadWrite)
		{
			return SPShareByLinkImplementation.CanGetSharingLink(this, bReadWrite, SPShareByLinkHelper.SharingType.Default);
		}

		// Token: 0x0600D117 RID: 53527 RVA: 0x00532F7F File Offset: 0x0053117F
		[SubsetCallableExcludeMember(SubsetCallableExcludeMemberType.UnsupportedSPType)]
		bool ISPShareableByLinkObject.CanGetSharingLink(bool bReadWrite, SPShareByLinkHelper.SharingType type)
		{
			return SPShareByLinkImplementation.CanGetSharingLink(this, bReadWrite, type);
		}

		// Token: 0x0600D118 RID: 53528 RVA: 0x00532F8C File Offset: 0x0053118C
		[SubsetCallableExcludeMember(SubsetCallableExcludeMemberType.UnsupportedSPType)]
		bool ISPShareableByLinkObject.CanGetSharingLink(bool allowEditing, bool allowAnonymousAccess, bool allowExternalUserAccess, bool peopleSharingLink)
		{
			ShareByLinkFailureReason shareByLinkFailureReason;
			return SPShareByLinkImplementation.CanGetSharingLink(this, allowEditing, allowAnonymousAccess, allowExternalUserAccess, peopleSharingLink, out shareByLinkFailureReason);
		}

		// Token: 0x0600D119 RID: 53529 RVA: 0x00532FA8 File Offset: 0x005311A8
		[PoundPercentUnsafe("Use GetImagePreviewUri instead", "2006b4eb-b236-46ef-9192-73109eb623d8")]
		[ClientCallableMethod(OperationType = OperationType.Read)]
		internal string GetImagePreviewUrl(int width, int height, string clientType)
		{
			StringBuilder stringBuilder = new StringBuilder(SPUtility.DetermineLayoutsUrl(this.Web, HttpContext.Current, false, true));
			stringBuilder.Append("getpreview.ashx");
			stringBuilder.AppendFormat("?path={0}", this.ServerRelativeUrl);
			stringBuilder.AppendFormat("&resolution={0}", PreviewStreamConstants.GetBestResolution(width, height));
			if (!string.IsNullOrEmpty(clientType))
			{
				stringBuilder.AppendFormat("&clienttype={0}", clientType);
			}
			return stringBuilder.ToString();
		}

		// Token: 0x0600D11A RID: 53530 RVA: 0x00533020 File Offset: 0x00531220
		[ClientCallableMethod(OperationType = OperationType.Read)]
		internal Uri GetImagePreviewUri(int width, int height, string clientType)
		{
			string text = SPUtility.DetermineLayoutsUrl(this.Web, HttpContext.Current, false, true) + "getpreview.ashx";
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.AppendFormat("path={0}", SPHttpUtility.UrlPathEncodeEx(this.ServerRelativePath));
			stringBuilder.AppendFormat("&resolution={0}", PreviewStreamConstants.GetBestResolution(width, height));
			if (!string.IsNullOrEmpty(clientType))
			{
				stringBuilder.AppendFormat("&clienttype={0}", clientType);
			}
			return new UriBuilder(text)
			{
				Query = stringBuilder.ToString()
			}.Uri;
		}

		// Token: 0x0600D11B RID: 53531 RVA: 0x005330AD File Offset: 0x005312AD
		private bool IsCheckedOutAndNeverCheckInBefore()
		{
			return this.CheckOutType != SPFile.SPCheckOutType.None && this.DocVersion == 1;
		}

		// Token: 0x17003F9A RID: 16282
		// (get) Token: 0x0600D11C RID: 53532 RVA: 0x005330C3 File Offset: 0x005312C3
		bool ISPShareableByLinkObject.IsContainer
		{
			[SubsetCallableExcludeMember(SubsetCallableExcludeMemberType.UnsupportedSPType)]
			get
			{
				return false;
			}
		}

		// Token: 0x17003F9B RID: 16283
		// (get) Token: 0x0600D11D RID: 53533 RVA: 0x005330C6 File Offset: 0x005312C6
		SPSecurableObject ISPShareableObject.Securable
		{
			[SubsetCallableExcludeMember(SubsetCallableExcludeMemberType.UnsupportedSPType)]
			get
			{
				return this.Item;
			}
		}

		// Token: 0x17003F9C RID: 16284
		// (get) Token: 0x0600D11E RID: 53534 RVA: 0x005330D0 File Offset: 0x005312D0
		internal long MetadataNextBSN
		{
			get
			{
				if (this.m_metadataNextBSN == null)
				{
					this.m_metadataNextBSN = new long?(long.Parse((string)this.Properties["vti_metadatanextbsn"], CultureInfo.InvariantCulture));
				}
				return this.m_metadataNextBSN.Value;
			}
		}

		// Token: 0x17003F9D RID: 16285
		// (get) Token: 0x0600D11F RID: 53535 RVA: 0x00533120 File Offset: 0x00531320
		internal long PreviewNextBSN
		{
			get
			{
				if (this.Web.Site.ContentDatabase.SupportsBSNAllocatorsTable)
				{
					if (this.m_previewNextBSN == null)
					{
						this.m_previewNextBSN = new long?(long.Parse((string)this.Properties["vti_previewnextbsn"], CultureInfo.InvariantCulture));
					}
					return this.m_previewNextBSN.Value;
				}
				return this.MetadataNextBSN;
			}
		}

		// Token: 0x17003F9E RID: 16286
		// (get) Token: 0x0600D120 RID: 53536 RVA: 0x00533190 File Offset: 0x00531390
		internal long PreviewNextBSNAlloc
		{
			get
			{
				if (this.Web.Site.ContentDatabase.SupportsPreviewAlloc)
				{
					if (this.m_previewNextBSNAlloc == null)
					{
						this.m_previewNextBSNAlloc = new long?(long.Parse((string)this.Properties["vti_previewnextbsnalloc"], CultureInfo.InvariantCulture));
					}
					return this.m_previewNextBSNAlloc.Value;
				}
				return this.PreviewNextBSN;
			}
		}

		// Token: 0x17003F9F RID: 16287
		// (get) Token: 0x0600D121 RID: 53537 RVA: 0x00533200 File Offset: 0x00531400
		internal long DocVizNextBSN
		{
			get
			{
				if (this.Web.Site.ContentDatabase.SupportsBSNAllocatorsTable)
				{
					if (this.m_docvizNextBSN == null)
					{
						this.m_docvizNextBSN = new long?(long.Parse((string)this.Properties["vti_docviznextbsn"], CultureInfo.InvariantCulture));
					}
					return this.m_docvizNextBSN.Value;
				}
				return this.MetadataNextBSN;
			}
		}

		// Token: 0x17003FA0 RID: 16288
		// (get) Token: 0x0600D122 RID: 53538 RVA: 0x00533270 File Offset: 0x00531470
		internal long DurableStreamMetadataNextBSN
		{
			get
			{
				if (this.Web.Site.ContentDatabase.SupportsCoauthPartition)
				{
					if (this.m_durableStreamMetadataNextBSN == null)
					{
						this.m_durableStreamMetadataNextBSN = new long?(long.Parse((string)this.Properties["vti_durablestreammetadatanextbsn"], CultureInfo.InvariantCulture));
					}
					return this.m_durableStreamMetadataNextBSN.Value;
				}
				return this.MetadataNextBSN;
			}
		}

		// Token: 0x17003FA1 RID: 16289
		// (get) Token: 0x0600D123 RID: 53539 RVA: 0x005332E0 File Offset: 0x005314E0
		internal long CoauthMetadataNextBSN
		{
			get
			{
				if (this.Web.Site.ContentDatabase.SupportsCoauthPartition)
				{
					if (this.m_coauthMetadataNextBSN == null)
					{
						this.m_coauthMetadataNextBSN = new long?(long.Parse((string)this.Properties["vti_coauthmetadatanextbsn"], CultureInfo.InvariantCulture));
					}
					return this.m_coauthMetadataNextBSN.Value;
				}
				return this.MetadataNextBSN;
			}
		}

		// Token: 0x0600D124 RID: 53540 RVA: 0x00533350 File Offset: 0x00531550
		[SuppressPoundPercentUnsafeRef(new string[] { "4bfb69d4-33a9-4a8d-881d-2fdbffbb0634" })]
		[SubsetCallableExcludeMember(SubsetCallableExcludeMemberType.DebugOnly)]
		internal void UndirtyStream(SPFileStreamManager spfm)
		{
			try
			{
				this.Web.Request.UndirtyFile(this.Web.Url, this.Url, spfm, (byte)this.Level);
			}
			catch (Exception ex)
			{
				throw this.MakeException(ex);
			}
			finally
			{
				this.Dirty();
			}
		}

		// Token: 0x0600D125 RID: 53541 RVA: 0x005333B8 File Offset: 0x005315B8
		[SubsetCallableExcludeMember(SubsetCallableExcludeMemberType.PerSpec)]
		public string GetWOPILegacySupportUrl(SPWOPIFrameAction action)
		{
			return SPWOPIHost.GetWOPIRestrictedTargetUrl(this, action);
		}

		// Token: 0x17003FA2 RID: 16290
		// (get) Token: 0x0600D126 RID: 53542 RVA: 0x005333C4 File Offset: 0x005315C4
		[ClientCallableProperty(ExcludeFromDefaultRetrieve = true, IsBeta = true)]
		internal SPFile.ListPageRenderType PageRenderType
		{
			get
			{
				SPList containingList = this.GetContainingList();
				if (containingList == null)
				{
					return SPFile.ListPageRenderType.Undefined;
				}
				SPLimitedWebPartManager splimitedWebPartManager = null;
				try
				{
					splimitedWebPartManager = this.GetLimitedWebPartManager(PersonalizationScope.Shared);
				}
				catch (Exception ex)
				{
					ULS.SendTraceTag(21233991U, ULSCat.msoulscat_WSS_Files, ULSTraceLevel.Medium, "PageRenderType fails to fine WebPartmanager for Exception: {0}. Only certain aspx page types can have WebPartManager.", new object[] { ex.Message });
					return SPFile.ListPageRenderType.Undefined;
				}
				SPFile.ListPageRenderType listPageRenderType;
				try
				{
					SPLimitedWebPartCollection splimitedWebPartCollection = ((splimitedWebPartManager != null) ? splimitedWebPartManager.WebParts : null);
					if (splimitedWebPartCollection == null || splimitedWebPartCollection.Count != 1)
					{
						listPageRenderType = SPFile.ListPageRenderType.MultipeWePart;
					}
					else
					{
						XsltListViewWebPart xsltListViewWebPart = ((splimitedWebPartCollection == null || splimitedWebPartCollection.Count == 0) ? null : (splimitedWebPartCollection[0] as XsltListViewWebPart));
						if (xsltListViewWebPart != null)
						{
							if (containingList.ListExperienceOptions == SPListExperience.NewExperience)
							{
								listPageRenderType = SPFile.ListPageRenderType.Modern;
							}
							else
							{
								xsltListViewWebPart.RegsterFieldJSLink();
								string text;
								string text2;
								SPFile.ListPageRenderType listPageRenderType2;
								bool flag = xsltListViewWebPart.ShouldRenderNewExperience(out text, out text2, out listPageRenderType2, containingList);
								if (flag)
								{
									listPageRenderType = SPFile.ListPageRenderType.Modern;
								}
								else
								{
									listPageRenderType = listPageRenderType2;
								}
							}
						}
						else
						{
							ListFormWebPart listFormWebPart = splimitedWebPartCollection[0] as ListFormWebPart;
							if (listFormWebPart != null)
							{
								if (SPContext.Current != null && SPContext.Current.FormContext != null)
								{
									SPContext.Current.FormContext.SetFormMode(listFormWebPart.ControlMode);
								}
								string text3;
								string text4;
								SPFile.ListPageRenderType listPageRenderType3;
								bool flag2 = listFormWebPart.ShouldRenderNewExperience(out text3, out text4, out listPageRenderType3, false);
								if (flag2)
								{
									listPageRenderType = SPFile.ListPageRenderType.Modern;
								}
								else
								{
									listPageRenderType = listPageRenderType3;
								}
							}
							else
							{
								listPageRenderType = SPFile.ListPageRenderType.CustomizedPage;
							}
						}
					}
				}
				finally
				{
					if (!SPKillSwitch.IsActivated(SPList.s_PageRenderTypeCacheKillSwitch, "12/28/2017", "PageRenderTypeCacheKillSwitch") && splimitedWebPartManager != null)
					{
						splimitedWebPartManager.Dispose();
					}
				}
				return listPageRenderType;
			}
		}

		// Token: 0x0600D127 RID: 53543 RVA: 0x0053353C File Offset: 0x0053173C
		[SubsetCallableExcludeMember(SubsetCallableExcludeMemberType.PerSpec)]
		public Stream OpenAlternateStream(string streamType)
		{
			SPFileAlternateStreamStore spfileAlternateStreamStore = SPFileAlternateStreamStore.Create(this);
			return spfileAlternateStreamStore.OpenAlternateStream(streamType, 0U, false, false);
		}

		// Token: 0x0600D128 RID: 53544 RVA: 0x0053355C File Offset: 0x0053175C
		[SubsetCallableExcludeMember(SubsetCallableExcludeMemberType.DebugOnly)]
		internal Stream GetStream(string streamPath)
		{
			StreamPath streamPath2 = ((streamPath != null) ? new StreamPath(streamPath) : StreamPath.Content);
			if (streamPath2.IsUnder(StreamPath.Content))
			{
				return this.OpenBinaryStream();
			}
			return SPBITSSession.GetStream(this, null, streamPath2, true);
		}

		// Token: 0x0600D129 RID: 53545 RVA: 0x005335A0 File Offset: 0x005317A0
		[SubsetCallableExcludeMember(SubsetCallableExcludeMemberType.DebugOnly)]
		internal void SetStream(string streamPath, Stream streamData, SPFileSaveBinaryParameters saveBinaryParams)
		{
			StreamPath streamPath2 = ((streamPath != null) ? new StreamPath(streamPath) : StreamPath.Content);
			SPBITSSession.SetStream(this, null, streamPath2, streamData, saveBinaryParams, true, false, null, null);
		}

		// Token: 0x0600D12A RID: 53546 RVA: 0x005335D4 File Offset: 0x005317D4
		[SubsetCallableExcludeMember(SubsetCallableExcludeMemberType.DebugOnly)]
		internal void SetStream(string streamPath, Stream streamData, SPFileSaveBinaryParameters saveBinaryParams, SPStreamAccessHints streamAccessHints)
		{
			StreamPath streamPath2 = ((streamPath != null) ? new StreamPath(streamPath) : StreamPath.Content);
			SPFileLevel? spfileLevel = null;
			StreamPath streamPath3 = streamPath2;
			StreamAccessHints streamAccessHints2 = ((streamAccessHints != null) ? streamAccessHints.ToCobaltStreamAccessHints() : null);
			SPBITSSession.SetStream(this, spfileLevel, streamPath3, streamData, saveBinaryParams, true, false, streamAccessHints2, null);
		}

		// Token: 0x0600D12B RID: 53547 RVA: 0x00533618 File Offset: 0x00531818
		[SubsetCallableExcludeMember(SubsetCallableExcludeMemberType.DebugOnly)]
		internal CobaltStorage GetCobaltStorage()
		{
			if (SPBITSSession.IsParallelFileUploadEnabled)
			{
				if (this._hostFile == null)
				{
					this._hostFile = new SPHostFile(this);
				}
				return new CobaltStorageOnHostFile(this._hostFile);
			}
			SPHostFile sphostFile = new SPHostFile(this);
			return new CobaltStorageOnHostFile(sphostFile);
		}

		// Token: 0x0600D12C RID: 53548 RVA: 0x0053365D File Offset: 0x0053185D
		internal void WaitForPendingUpdatesToFinish()
		{
			if (this._hostFile != null)
			{
				this._hostFile.WaitForPendingUpdatesToFinish();
			}
		}

		// Token: 0x0600D12D RID: 53549 RVA: 0x00533674 File Offset: 0x00531874
		[SubsetCallableExcludeMember(SubsetCallableExcludeMemberType.DebugOnly)]
		internal Stream GetStream(SPFileLevel? levelOverride, string scope, Guid streamIdGuid, uint streamIdInt)
		{
			bool flag = SPUnifiedAppsDistributedCacheUtils.ShouldLookupCacheSSRForUnifiedApps(streamIdGuid);
			if (!flag)
			{
				return SPBITSSession.GetStream(this, levelOverride, new StreamPath(scope + new ExtendedGuid(streamIdGuid, streamIdInt).ToString()), true);
			}
			Stream ssrforUnifiedAppsFromCache = SPUnifiedAppsDistributedCacheUtils.GetSSRForUnifiedAppsFromCache(this, streamIdGuid);
			SPUnifiedAppsSSRFetchQosEvent spunifiedAppsSSRFetchQosEvent = new SPUnifiedAppsSSRFetchQosEvent(SPFeatureId.UnifiedApp_SPUnifiedAppsWACfetchSSRStatus);
			spunifiedAppsSSRFetchQosEvent.UlsPrefetchCorrelationId = SPUnifiedAppsDistributedCacheUtils.GetPrefetchAndCacheSSRCorrelationId();
			spunifiedAppsSSRFetchQosEvent.DocId = this.UniqueId.ToString();
			spunifiedAppsSSRFetchQosEvent.DocExt = global::System.IO.Path.GetExtension(this.Name);
			spunifiedAppsSSRFetchQosEvent.DocLevel = this.Level.ToString();
			DateTime timeCreated = this.TimeCreated;
			spunifiedAppsSSRFetchQosEvent.DocCreatedTimeUTC = this.TimeCreated.ToString("o", CultureInfo.InvariantCulture);
			DateTime timeLastModified = this.TimeLastModified;
			spunifiedAppsSSRFetchQosEvent.DocLastModifiedTimeUTC = this.TimeLastModified.ToString("o", CultureInfo.InvariantCulture);
			if (ssrforUnifiedAppsFromCache != null)
			{
				SPUnifiedAppsDistributedCacheUtils.AddWopiDiagnosticsData("SSRCacheHitStatus", "SSRFoundInCache");
				uint num = TaggingUtilities.ReserveTag(24417059U);
				ULS.SendTraceTag(num, ULSCat.msoulscat_WSS_Files, ULSTraceLevel.Medium, "Stream is present in cache. (prefetchAndCacheSSRCorrelationId = {0}), (DocCreatedTime = {1}), (DocLastModified = {2}), (DocLevel = {3}) (DocId = {4}), (DocExtn = {5})", new object[]
				{
					SPUnifiedAppsDistributedCacheUtils.GetPrefetchAndCacheSSRCorrelationId(),
					this.TimeCreated,
					this.TimeLastModified,
					this.Level,
					this.UniqueId,
					global::System.IO.Path.GetExtension(this.Name)
				});
				spunifiedAppsSSRFetchQosEvent.StreamSizeInBytes = ssrforUnifiedAppsFromCache.Length;
				spunifiedAppsSSRFetchQosEvent.Status = "WACfetchSSRFoundInCache";
				SPLogger.LogEvent(spunifiedAppsSSRFetchQosEvent, SPLogLevel.Information, "GetStream", "d:\\dbs\\el\\zlt\\dev\\sts\\stsom\\Core\\spfile.cs", 12318);
				return ssrforUnifiedAppsFromCache;
			}
			Stream stream = SPBITSSession.GetStream(this, levelOverride, new StreamPath(scope + new ExtendedGuid(streamIdGuid, streamIdInt).ToString()), true);
			if (stream != null && stream.Length > 0L)
			{
				SPUnifiedAppsDistributedCacheUtils.AddWopiDiagnosticsData("SSRCacheHitStatus", "SSRFoundInStoreButNotInCache");
				uint num2 = TaggingUtilities.ReserveTag(24417088U);
				ULS.SendTraceTag(num2, ULSCat.msoulscat_WSS_Files, ULSTraceLevel.Medium, "Stream is missing from cache, but present in store, stream length in bytes {0}, (prefetchAndCacheSSRCorrelationId = {1}), (DocCreatedTime = {2}), (DocLastModified = {3}), (DocLevel = {4}) (DocId = {5}), (DocExtn = {6})", new object[]
				{
					stream.Length,
					SPUnifiedAppsDistributedCacheUtils.GetPrefetchAndCacheSSRCorrelationId(),
					this.TimeCreated,
					this.TimeLastModified,
					this.Level,
					this.UniqueId,
					global::System.IO.Path.GetExtension(this.Name)
				});
				spunifiedAppsSSRFetchQosEvent.StreamSizeInBytes = stream.Length;
				spunifiedAppsSSRFetchQosEvent.Status = "WACfetchSSRFoundInStore";
			}
			else
			{
				SPUnifiedAppsDistributedCacheUtils.AddWopiDiagnosticsData("SSRCacheHitStatus", "SSRNotFoundInStoreAndCache");
				uint num3 = TaggingUtilities.ReserveTag(24417089U);
				ULS.SendTraceTag(num3, ULSCat.msoulscat_WSS_Files, ULSTraceLevel.Medium, "Stream is missing from both cache and store!(prefetchAndCacheSSRCorrelationId = {0}), (DocCreatedTime = {1}), (DocLastModified = {2}), (DocLevel = {3}), (DocId = {4}), (DocExtn = {5})", new object[]
				{
					SPUnifiedAppsDistributedCacheUtils.GetPrefetchAndCacheSSRCorrelationId(),
					this.TimeCreated,
					this.TimeLastModified,
					this.Level,
					this.UniqueId,
					global::System.IO.Path.GetExtension(this.Name)
				});
				spunifiedAppsSSRFetchQosEvent.Status = "WACfetchSSRNotFound";
			}
			SPLogger.LogEvent(spunifiedAppsSSRFetchQosEvent, SPLogLevel.Information, "GetStream", "d:\\dbs\\el\\zlt\\dev\\sts\\stsom\\Core\\spfile.cs", 12366);
			return stream;
		}

		// Token: 0x0600D12E RID: 53550 RVA: 0x005339D4 File Offset: 0x00531BD4
		[SubsetCallableExcludeMember(SubsetCallableExcludeMemberType.DebugOnly)]
		internal void SetStream(SPFileLevel? levelOverride, string scope, Guid streamIdGuid, uint streamIdInt, Stream streamData, SPFileSaveBinaryParameters saveBinaryParams)
		{
			bool flag;
			if (SPUnifiedAppsDistributedCacheUtils.MakePrefetchCapableForAllDocTypes)
			{
				flag = SPUnifiedAppsDistributedCacheUtils.IsPrefetchSupportedStreamGuid(streamIdGuid);
			}
			else
			{
				flag = SPConstants.StreamIdGuidForWordSSR.Equals(streamIdGuid);
			}
			StreamAccessHints streamAccessHints;
			if (flag)
			{
				streamAccessHints = new StreamAccessHints(StreamUpdateMode.Never, StreamReadMode.Sequential, 0U, default(Range));
			}
			else
			{
				streamAccessHints = new StreamAccessHints(StreamUpdateMode.Never, StreamReadMode.Sequential, uint.MaxValue, default(Range));
			}
			StreamPath streamPath = new StreamPath(scope + new ExtendedGuid(streamIdGuid, streamIdInt).ToString());
			StreamAccessHints streamAccessHints2 = streamAccessHints;
			SPBITSSession.SetStream(this, levelOverride, streamPath, streamData, saveBinaryParams, true, false, streamAccessHints2, null);
		}

		// Token: 0x0600D12F RID: 53551 RVA: 0x00533A64 File Offset: 0x00531C64
		[SubsetCallableExcludeMember(SubsetCallableExcludeMemberType.DebugOnly)]
		internal void SetStream(SPFileLevel? levelOverride, string scope, Guid streamIdGuid, uint streamIdInt, Stream streamData, SPFileSaveBinaryParameters saveBinaryParams, SPStreamAccessHints streamAccessHints)
		{
			StreamPath streamPath = new StreamPath(scope + new ExtendedGuid(streamIdGuid, streamIdInt).ToString());
			StreamAccessHints streamAccessHints2 = ((streamAccessHints != null) ? streamAccessHints.ToCobaltStreamAccessHints() : null);
			SPBITSSession.SetStream(this, levelOverride, streamPath, streamData, saveBinaryParams, true, false, streamAccessHints2, null);
		}

		// Token: 0x0600D130 RID: 53552 RVA: 0x00533AB0 File Offset: 0x00531CB0
		[SubsetCallableExcludeMember(SubsetCallableExcludeMemberType.DebugOnly)]
		internal void RemoveStreams(SPFileLevel? levelOverride, string scope)
		{
			SPBITSSession.RemoveStreams(this, levelOverride, scope, true);
		}

		// Token: 0x0600D131 RID: 53553 RVA: 0x00533B10 File Offset: 0x00531D10
		[SubsetCallableExcludeMember(SubsetCallableExcludeMemberType.DebugOnly)]
		internal void SetStreams(SPFileLevel? levelOverride, string scope, IEnumerable<Tuple<Guid, uint, Stream>> streamsToSet, SPFileSaveBinaryParameters saveBinaryParams)
		{
			SPBITSSession.SetStreams(this, levelOverride, streamsToSet.Select<Tuple<Guid, uint, Stream>, Tuple<StreamPath, Stream, bool, StreamAccessHints>>((Tuple<Guid, uint, Stream> tuple) => new Tuple<StreamPath, Stream, bool, StreamAccessHints>(new StreamPath(scope + new ExtendedGuid(tuple.Item1, tuple.Item2).ToString()), tuple.Item3, false, null)).ToList<Tuple<StreamPath, Stream, bool, StreamAccessHints>>(), saveBinaryParams, true);
		}

		// Token: 0x0600D132 RID: 53554 RVA: 0x00533BB4 File Offset: 0x00531DB4
		[SubsetCallableExcludeMember(SubsetCallableExcludeMemberType.DebugOnly)]
		internal void SetStreams(SPFileLevel? levelOverride, string scope, IEnumerable<Tuple<Guid, uint, Stream, SPStreamAccessHints>> streamsToSet, SPFileSaveBinaryParameters saveBinaryParams)
		{
			SPBITSSession.SetStreams(this, levelOverride, streamsToSet.Select<Tuple<Guid, uint, Stream, SPStreamAccessHints>, Tuple<StreamPath, Stream, bool, StreamAccessHints>>((Tuple<Guid, uint, Stream, SPStreamAccessHints> tuple) => new Tuple<StreamPath, Stream, bool, StreamAccessHints>(new StreamPath(scope + new ExtendedGuid(tuple.Item1, tuple.Item2).ToString()), tuple.Item3, false, (tuple.Item4 != null) ? tuple.Item4.ToCobaltStreamAccessHints() : null)).ToList<Tuple<StreamPath, Stream, bool, StreamAccessHints>>(), saveBinaryParams, true);
		}

		// Token: 0x0600D133 RID: 53555 RVA: 0x00533C34 File Offset: 0x00531E34
		[SubsetCallableExcludeMember(SubsetCallableExcludeMemberType.DebugOnly)]
		internal IList<Tuple<Guid, uint>> EnumerateStreams(SPFileLevel? levelOverride, string scope)
		{
			if (scope.Equals("preview/"))
			{
				scope = "/preview/";
			}
			return (from locator in SPBITSSession.EnumerateStreams(this, levelOverride, scope, true)
				select new Tuple<Guid, uint>(locator.StreamId.AsExtendedGuid.Guid, locator.StreamId.AsExtendedGuid.Integer)).ToArray<Tuple<Guid, uint>>();
		}

		// Token: 0x0600D134 RID: 53556 RVA: 0x00533C88 File Offset: 0x00531E88
		[ClientCallableMethod(ResourceUsageHints = ResourceUsageHints.LongOperation)]
		internal long StartUpload(Guid uploadId, Stream stream)
		{
			if (this.RequiresCheckout)
			{
				SPUser currentUser = this.Web.CurrentUser;
				SPUser checkedOutByUser = this.CheckedOutByUser;
				if (checkedOutByUser == null || checkedOutByUser.ID != currentUser.ID)
				{
					this.CheckOut();
					ULS.SendTraceTag(5825670U, ULSCat.msoulscat_WSS_Files, ULSTraceLevel.Medium, "CheckOut file for chunk file upload. uploadId: {0}", new object[] { uploadId });
				}
			}
			this.SkipIrmChecks = SPFile.ShouldEnableIrmUpload;
			SPBITSSession.Create(this, uploadId, false);
			LargeFileUploadCallEvent largeFileUploadCallEvent = new LargeFileUploadCallEvent("StartUpload", uploadId, 0L, 0L);
			long num = 0L;
			if (stream != null)
			{
				largeFileUploadCallEvent.Length = stream.Length;
				num = SPBITSSession.AddFragment(this, uploadId, 0L, stream.Length, stream, null, false, false);
			}
			largeFileUploadCallEvent.WriteLog();
			return num;
		}

		// Token: 0x0600D135 RID: 53557 RVA: 0x00533D4B File Offset: 0x00531F4B
		[ClientCallableMethod(ResourceUsageHints = ResourceUsageHints.LongOperation)]
		[SubsetCallableExcludeMember(SubsetCallableExcludeMemberType.DebugOnly)]
		public SPFile StartUploadFile(Guid uploadId, Stream stream)
		{
			this.StartUpload(uploadId, stream);
			return this;
		}

		// Token: 0x0600D136 RID: 53558 RVA: 0x00533D57 File Offset: 0x00531F57
		[ClientCallableMethod(ResourceUsageHints = ResourceUsageHints.LongOperation)]
		internal long ContinueUpload(Guid uploadId, long fileOffset, Stream stream)
		{
			return this.ContinueUploadEx(uploadId, fileOffset, stream, 0UL);
		}

		// Token: 0x0600D137 RID: 53559 RVA: 0x00533D64 File Offset: 0x00531F64
		internal long ContinueUploadEx(Guid uploadId, long fileOffset, Stream stream, ulong expectedFinalFileLength)
		{
			if (stream == null)
			{
				throw new ArgumentNullException("stream");
			}
			this.SkipIrmChecks = SPFile.ShouldEnableIrmUpload;
			LargeFileUploadCallEvent largeFileUploadCallEvent = new LargeFileUploadCallEvent("ContinueUpload", uploadId, fileOffset, stream.Length);
			largeFileUploadCallEvent.WriteLog();
			return SPBITSSession.AddFragment(this, uploadId, fileOffset, stream.Length, stream, (expectedFinalFileLength != 0UL) ? new ulong?(expectedFinalFileLength) : null, false, false);
		}

		// Token: 0x0600D138 RID: 53560 RVA: 0x00533DCC File Offset: 0x00531FCC
		[ClientCallableMethod(ResourceUsageHints = ResourceUsageHints.LongOperation)]
		internal SPFile FinishUpload(Guid uploadId, long fileOffset, Stream stream)
		{
			if (stream == null)
			{
				throw new ArgumentNullException("stream");
			}
			this.SkipIrmChecks = SPFile.ShouldEnableIrmUpload;
			string text = uploadId.ToString();
			LargeFileUploadCallEvent largeFileUploadCallEvent = new LargeFileUploadCallEvent("FinishUpload", uploadId, fileOffset, stream.Length);
			largeFileUploadCallEvent.WriteLog();
			try
			{
				Hashtable hashtable = new Hashtable();
				hashtable["vti_lastbitssessionid"] = text;
				long num = fileOffset + stream.Length;
				SPBITSSession.AddFragment(this, uploadId, fileOffset, stream.Length, stream, new ulong?((ulong)num), false, false);
				object obj = null;
				SPUtility.UpdateArrayFromHashtable(ref obj, hashtable);
				SPFileSaveBinaryParameters spfileSaveBinaryParameters = new SPFileSaveBinaryParameters
				{
					ETagMatch = this.ETag,
					Properties = obj,
					LockIdMatch = text,
					BITSSessionId = uploadId,
					PersistBITSStreamInfo = true
				};
				if (!SPKillSwitch.IsActivated(SPFile.checkRequiredFieldsKillSwitch, "10/30/2017", "set the check required fields parameter correctly based on doc library and upload state") && this.CheckOutType == SPFile.SPCheckOutType.None)
				{
					spfileSaveBinaryParameters.CheckRequiredFields = false;
				}
				SPBITSSession.CloseAndCommit(this, uploadId, new long?(num), spfileSaveBinaryParameters, null, false);
			}
			catch (SPException)
			{
				SPFileBITSStreamInfo lastBITSCommit = this.LastBITSCommit;
				if (lastBITSCommit != null)
				{
					if (lastBITSCommit.BITSSessionID == uploadId)
					{
						ULS.SendTraceTag(9188450U, ULSCat.msoulscat_WSS_Files, ULSTraceLevel.Medium, "SPFile::FinishUpload stmInfo.BITSSessionID matches uploadId {0}. Return success.", new object[] { uploadId });
						return this;
					}
					ULS.SendTraceTag(9188451U, ULSCat.msoulscat_WSS_Files, ULSTraceLevel.High, "SPFile::FinishUpload stmInfo.BITSSessionID {0} does not match uploadId {1}", new object[] { lastBITSCommit.BITSSessionID, uploadId });
				}
				throw;
			}
			return this;
		}

		// Token: 0x0600D139 RID: 53561 RVA: 0x00533F68 File Offset: 0x00532168
		[ClientCallableMethod]
		internal void CancelUpload(Guid uploadId)
		{
			this.SkipIrmChecks = SPFile.ShouldEnableIrmUpload;
			LargeFileUploadCallEvent largeFileUploadCallEvent = new LargeFileUploadCallEvent("CancelUpload", uploadId, 0L, 0L);
			largeFileUploadCallEvent.WriteLog();
			SPBITSSession.Cancel(this, uploadId, false);
		}

		// Token: 0x0600D13A RID: 53562 RVA: 0x00533FA0 File Offset: 0x005321A0
		[ClientCallableMethod(OperationType = OperationType.Read)]
		internal SPBITSSession.UploadStatus GetUploadStatus(Guid uploadId)
		{
			this.SkipIrmChecks = SPFile.ShouldEnableIrmUpload;
			LargeFileUploadCallEvent largeFileUploadCallEvent = new LargeFileUploadCallEvent("GetUploadStatus", uploadId, 0L, 0L);
			largeFileUploadCallEvent.WriteLog();
			return SPBITSSession.GetStatus(this, uploadId, false);
		}

		// Token: 0x0600D13B RID: 53563 RVA: 0x00533FD8 File Offset: 0x005321D8
		internal void VirusScan()
		{
			SPFileSlim spfileSlim = new SPFileSlim(this.Web.Site.ContentDatabase.Name, this.SiteId, this.UniqueId, this.ServerRelativeUrl, this.Level, 0);
			SPAntivirusScanningChangeJob.Process(spfileSlim, "On-DemandVirusScan");
			this.DirtyThisFileObject();
		}

		// Token: 0x0600D13C RID: 53564 RVA: 0x0053402C File Offset: 0x0053222C
		internal static void WriteSyncAuditLog(SPFile spFile, SharePointAuditOperation fileActivity, Guid machineId, Guid domainGuid, long bytesCommitted = 0L)
		{
			SPFile.WriteFileActivityLog(spFile, fileActivity, null, null, null, machineId, domainGuid, false, null, null, bytesCommitted);
		}

		// Token: 0x0600D13D RID: 53565 RVA: 0x0053404C File Offset: 0x0053224C
		internal static void WriteFileActivityLogWithLabel(SPFile spFile, SharePointAuditOperation fileActivity, SPResourcePath relativePath, string sourceLabel, string dstLabel)
		{
			SPFile.WriteFileActivityLog(spFile, fileActivity, SPResourcePath.GetDecodedUrlOrDefault(relativePath), null, null, default(Guid), default(Guid), false, sourceLabel, dstLabel, 0L);
		}

		// Token: 0x0600D13E RID: 53566 RVA: 0x00534080 File Offset: 0x00532280
		internal static void WriteFileActivityLog(SPFile spFile, SharePointAuditOperation fileActivity, SPResourcePath relativePath, string userSharedWith = null, string sharingType = null, Guid machineId = default(Guid), Guid domainGuid = default(Guid), bool includeVirusDetails = false, long bytesCommitted = 0L)
		{
			SPFile.WriteFileActivityLog(spFile, fileActivity, SPResourcePath.GetDecodedUrlOrDefault(relativePath), userSharedWith, sharingType, machineId, domainGuid, includeVirusDetails, null, null, bytesCommitted);
		}

		// Token: 0x0600D13F RID: 53567 RVA: 0x005340A8 File Offset: 0x005322A8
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
						ULS.SendTraceTag(19212416U, ULSCat.msoulscat_WSS_UnifiedAudit, ULSTraceLevel.Medium, "Skipping audit of a requested read for a file that doesn't exist or for which the user lacks access.");
					}
					else if ((fileActivity == SharePointAuditOperation.FileCheckOutDiscarded || fileActivity == SharePointAuditOperation.FileCopied || fileActivity == SharePointAuditOperation.FileDeleted || fileActivity == SharePointAuditOperation.FileMoved || fileActivity == SharePointAuditOperation.FileRenamed) && !spFile.CheckExists())
					{
						ULS.SendTraceTag(19212417U, ULSCat.msoulscat_WSS_UnifiedAudit, ULSTraceLevel.Medium, "Skipping audit of a requested non-create write for a file that doesn't exist or for which the user lacks access, i.e. this op didn't happen.");
					}
					else
					{
						SPFile.WriteFileActivityLog(spFile.Web, spFile.CheckExists() ? spFile.UniqueId : spFile.NewDocId, spFile.DocumentLibraryId, spFile.Name, SPFileSystemObjectType.File, dstUrl, (spFile.ParentFolder != null) ? spFile.ParentFolder.Url : string.Empty, (spFile.Web != null) ? spFile.Web.WebTemplateId : 0, (spFile.Web != null && spFile.Web.CurrentUser != null) ? spFile.Web.CurrentUser.LoginName : null, userSharedWith, sharingType, fileActivity, machineId, domainGuid, spFile.WebIdForAuditing, includeVirusDetails ? spFile.VirusDetails : null, sourceLabel, dstLabel, bytesCommitted);
					}
				}
			}
			catch (Exception ex)
			{
				ULS.SendTraceTag(6575319U, ULSCat.msoulscat_WSS_Files, ULSTraceLevel.Medium, "WriteFileActivityLog failed with exception: {0}", new object[] { ex.Message });
			}
		}

		// Token: 0x0600D140 RID: 53568 RVA: 0x00534230 File Offset: 0x00532430
		[SuppressPoundPercentUnsafeRef(new string[] { "c107c912-d595-4308-8b62-c898a2a31345" })]
		internal static void WriteFolderActivityLog(SPListItem item, SharePointAuditOperation fileActivity, string userSharedWith, string sharingType)
		{
			if (item == null || item.Folder == null)
			{
				return;
			}
			SPFile.WriteFileActivityLog(item.Web, item.Folder.UniqueId, item.Folder.ParentListId, item.Folder.Name, SPFileSystemObjectType.Folder, null, (item.Folder.ParentFolder != null) ? item.Folder.ParentFolder.Url : string.Empty, (item.Web != null) ? item.Web.WebTemplateId : 0, (item.Web != null && item.Web.CurrentUser != null) ? item.Web.CurrentUser.LoginName : null, userSharedWith, sharingType, fileActivity, default(Guid), default(Guid), default(Guid), null, null, null, 0L);
		}

		// Token: 0x0600D141 RID: 53569 RVA: 0x005342FC File Offset: 0x005324FC
		[SuppressPoundPercentUnsafeRef(new string[] { "c107c912-d595-4308-8b62-c898a2a31345" })]
		internal static void WriteFolderActivityLog(SPFolder folder, SharePointAuditOperation fileActivity, string userSharedWith, string sharingType)
		{
			if (folder == null)
			{
				return;
			}
			SPFile.WriteFileActivityLog(folder.ParentWeb, folder.UniqueId, folder.ParentListId, folder.Name, SPFileSystemObjectType.Folder, null, (folder.ParentFolder != null) ? folder.ParentFolder.Url : string.Empty, (folder.ParentWeb != null) ? folder.ParentWeb.WebTemplateId : 0, (folder.ParentWeb != null && folder.ParentWeb.CurrentUser != null) ? folder.ParentWeb.CurrentUser.LoginName : null, userSharedWith, sharingType, fileActivity, default(Guid), default(Guid), default(Guid), null, null, null, 0L);
		}

		// Token: 0x0600D142 RID: 53570 RVA: 0x005343A8 File Offset: 0x005325A8
		internal static void WriteItemSharingActivityLog(SPListItem item, SharePointAuditOperation fileActivity, string userSharedWith, string sharingType)
		{
			if (item == null)
			{
				return;
			}
			if (item.FileSystemObjectType == SPFileSystemObjectType.File)
			{
				SPFile.WriteFileActivityLog(item.File, fileActivity, null, userSharedWith, sharingType, default(Guid), default(Guid), false, 0L);
				return;
			}
			if (item.FileSystemObjectType == SPFileSystemObjectType.Folder)
			{
				SPFile.WriteFolderActivityLog(item, fileActivity, userSharedWith, sharingType);
			}
		}

		// Token: 0x0600D143 RID: 53571 RVA: 0x005343F8 File Offset: 0x005325F8
		internal static void WriteFileActivityLog(SPWeb spWeb, Guid documentId, Guid listId, string fileName, SPFileSystemObjectType objectType, string dstFileUrl, string parentFolderName, int webTemplateId, string userLoginName, string userSharedWith, string sharingType, SharePointAuditOperation fileActivity, Guid machineId = default(Guid), Guid domainGuid = default(Guid), Guid webIdForAuditing = default(Guid), string virusDetails = null, string sourceLabel = null, string dstLabel = null, long bytesCommitted = 0L)
		{
			SPFile.LogAuditFileActivityRecord(fileName, objectType, dstFileUrl, fileActivity, userLoginName, userSharedWith, sharingType, documentId, listId, webTemplateId, spWeb, parentFolderName, machineId, domainGuid, webIdForAuditing, virusDetails, sourceLabel, dstLabel, bytesCommitted);
		}

		// Token: 0x0600D144 RID: 53572 RVA: 0x0053442C File Offset: 0x0053262C
		internal static bool ShouldAddItemActivityLog(SPListItem item)
		{
			return item != null && (item.FileSystemObjectType == SPFileSystemObjectType.File || item.FileSystemObjectType == SPFileSystemObjectType.Folder);
		}

		// Token: 0x17003FA3 RID: 16291
		// (get) Token: 0x0600D145 RID: 53573 RVA: 0x00534446 File Offset: 0x00532646
		internal static bool ShouldEnableIrmUpload
		{
			get
			{
				return true;
			}
		}

		// Token: 0x0600D146 RID: 53574 RVA: 0x0053444C File Offset: 0x0053264C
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
				if (!SPKillSwitch.IsActivated(SPFile.s_SupportDocWOPIKillSwitch, "08/31/2017", "Support doc.aspx URL") && fileUrl.IndexOf("/Doc.aspx", StringComparison.OrdinalIgnoreCase) != -1)
				{
					return SPFileUrlType.UnifiedApp;
				}
			}
			return SPFileUrlType.Canonical;
		}

		// Token: 0x0600D147 RID: 53575 RVA: 0x00534520 File Offset: 0x00532720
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

		// Token: 0x0600D148 RID: 53576 RVA: 0x0053459A File Offset: 0x0053279A
		private void ThrowIfNullProperties()
		{
			if (this.Properties == null)
			{
				throw new FileNotFoundException(SPResource.GetString(CultureInfo.CurrentUICulture, "FileNotFound", new object[0]));
			}
		}

		// Token: 0x0600D149 RID: 53577 RVA: 0x005345C0 File Offset: 0x005327C0
		private static void CompareUrlPath(string pathA, string pathB, out bool sameFolder, out bool sameFileName)
		{
			sameFolder = false;
			sameFileName = false;
			if (pathA == null || pathB == null)
			{
				return;
			}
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
				return;
			}
			sameFileName = string.Compare(pathA, num + 1, pathB, num2 + 1, num3, StringComparison.OrdinalIgnoreCase) == 0;
		}

		// Token: 0x0600D14A RID: 53578 RVA: 0x00534640 File Offset: 0x00532840
		private static void LogAuditFileActivityRecord(string srcFile, SPFileSystemObjectType objectType, string dstRelUrl, SharePointAuditOperation fileActivity, string userLoginName, string userSharedWith, string sharingType, Guid documentId, Guid listId, int webTemplateId, SPWeb spWeb, string parentFolderName, Guid machineId = default(Guid), Guid domainGuid = default(Guid), Guid webIdForAuditing = default(Guid), string virusDetails = null, string sourceLabel = null, string desLabel = null, long bytesCommitted = 0L)
		{
			if (SPAuditLog.Enabled)
			{
				if (spWeb == null)
				{
					ULS.SendTraceTag(17400149U, ULSCat.msoulscat_WSS_UnifiedAudit, ULSTraceLevel.Unexpected, "LogAuditFileActivityRecord: spWeb is null, skipping audit.");
					return;
				}
				try
				{
					SharePointFileOperationAuditRecord sharePointFileOperationAuditRecord = new SharePointFileOperationAuditRecord();
					sharePointFileOperationAuditRecord.Operation = fileActivity.FastToString();
					sharePointFileOperationAuditRecord.SetUserProperties(spWeb, false);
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
					dictionary.Add(SPAuditLog.FileOperationPropertyKeys[0], new KeyValuePair<bool, string>(false, documentId.ToString()));
					if (documentId != Guid.Empty)
					{
						sharePointFileOperationAuditRecord.ListItemUniqueId = new Guid?(documentId);
					}
					if (listId != Guid.Empty)
					{
						sharePointFileOperationAuditRecord.ListId = new Guid?(listId);
					}
					Guid guid = ((spWeb != null) ? spWeb.Site.ID : Guid.Empty);
					Guid guid2 = ((webIdForAuditing != Guid.Empty) ? webIdForAuditing : ((spWeb != null) ? spWeb.ID : Guid.Empty));
					if (guid2 != Guid.Empty)
					{
						sharePointFileOperationAuditRecord.WebId = new Guid?(guid2);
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
					if (bytesCommitted > 0L)
					{
						sharePointFileOperationAuditRecord.FileSyncBytesCommitted = bytesCommitted.ToString();
					}
					dictionary.Add(SPAuditLog.FileOperationPropertyKeys[1], new KeyValuePair<bool, string>(false, guid.ToString()));
					dictionary.Add(SPAuditLog.FileOperationPropertyKeys[2], new KeyValuePair<bool, string>(false, webTemplateId.ToString()));
					dictionary.Add(SPAuditLog.FileOperationPropertyKeys[3], new KeyValuePair<bool, string>(true, parentFolderName));
					dictionary.Add(SPAuditLog.FileOperationPropertyKeys[4], new KeyValuePair<bool, string>(false, sharePointFileOperationAuditRecord.ItemType));
					dictionary.Add(SPAuditLog.FileOperationPropertyKeys[5], new KeyValuePair<bool, string>(false, guid2.ToString()));
					if (virusDetails != null)
					{
						dictionary.Add("AVDetails", new KeyValuePair<bool, string>(false, virusDetails));
					}
					if (spWeb != null && spWeb.Site != null)
					{
						dictionary.Add(SPAuditLog.FileOperationPropertyKeys[6], new KeyValuePair<bool, string>(false, spWeb.Site.ContentDatabaseId.ToString()));
					}
					if (spWeb != null && spWeb.Url != null && !SPKillSwitch.IsActivated(SPAuditLog.WebUrlInAuditRecordKillSwitch, "2017/10/17", "WebUrlInAuditRecordKillSwitch"))
					{
						Uri uri = new Uri(spWeb.Url.EndsWith("/") ? spWeb.Url : (spWeb.Url + "/"));
						dictionary.Add(SPAuditLog.FileOperationPropertyKeys[7], new KeyValuePair<bool, string>(true, uri.ToString()));
					}
					SPAuditLog.WriteAudit(sharePointFileOperationAuditRecord, dictionary);
				}
				catch (Exception ex)
				{
					ULS.SendTraceTag(8185872U, ULSCat.msoulscat_WSS_UnifiedAudit, ULSTraceLevel.Unexpected, "Exception in SPFile.LogAuditFileActivityRecord() Error message: {0}", new object[] { ex });
				}
			}
		}

		// Token: 0x0600D14B RID: 53579 RVA: 0x005349A8 File Offset: 0x00532BA8
		[SubsetCallableExcludeMember(SubsetCallableExcludeMemberType.PerSpec)]
		[ClientCallableMethod(ClientLibraryTargets = ClientLibraryTargets.RESTful, IsBeta = true)]
		internal IEnumerable<SPActivityResponse> AddActivities(IEnumerable<SPActivityRequest> activities)
		{
			IEnumerable<SPActivityResponse> enumerable;
			using (SPReliabilityMonitor spreliabilityMonitor = new SPReliabilityMonitor("SPFile.AddActivitiesAPI", TaggingUtilities.ReserveTag(22595616U), TaggingUtilities.ReserveTag(22595617U), TaggingUtilities.ReserveTag(22595618U), SPLogType.Engagement, null))
			{
				try
				{
					this.CheckActivityFeatureEnabled();
					this.CheckPermissionToPostActivity();
				}
				catch (Exception)
				{
					spreliabilityMonitor.ExpectedFailure(TaggingUtilities.ReserveTag(22595619U), "AddActivities disabled or do not have permission", null);
					throw;
				}
				enumerable = SPActivityController.ProcessActivities(activities, this.Item);
				spreliabilityMonitor.Success(null);
			}
			return enumerable;
		}

		// Token: 0x0600D14C RID: 53580 RVA: 0x00534A44 File Offset: 0x00532C44
		[SubsetCallableExcludeMember(SubsetCallableExcludeMemberType.PerSpec)]
		[ClientCallableMethod(ClientLibraryTargets = ClientLibraryTargets.RESTful, IsBeta = true)]
		internal IEnumerable<SPActivityResponse> AddClientActivities(Stream activitiesStream)
		{
			if (SPContext.Current != null && !VariantConfiguration.IsExpFeatureToggleEnabled(SPContext.Current, ExpFeatureId.EnableFileAddClientActivities))
			{
				return null;
			}
			IEnumerable<SPActivityResponse> enumerable;
			using (SPReliabilityMonitor spreliabilityMonitor = new SPReliabilityMonitor("SPFile.AddClientActivitiesAPI", TaggingUtilities.ReserveTag(35727003U), TaggingUtilities.ReserveTag(35727004U), TaggingUtilities.ReserveTag(35727005U), SPLogType.Engagement, null))
			{
				try
				{
					if (!this.CanCommitClientActivities())
					{
						throw new SPExperimentalFeatureException();
					}
					this.CheckPermissionToPostActivity();
				}
				catch (Exception)
				{
					spreliabilityMonitor.ExpectedFailure(TaggingUtilities.ReserveTag(35727006U), "AddClientActivities disabled or do not have permission", null);
					throw;
				}
				JObject jobject = null;
				try
				{
					jobject = ActivityUtils.DeserializeFromStream<JObject>(activitiesStream);
					spreliabilityMonitor.Success(null);
				}
				catch (Exception ex)
				{
					spreliabilityMonitor.ExpectedFailure(TaggingUtilities.ReserveTag(35727007U), "Failed to obtain JSON body due to " + ex.ToString(), null);
					throw;
				}
				if (jobject == null || jobject.Properties().Count<JProperty>() <= 0 || jobject["Activities"] == null || !(jobject["Activities"] is JArray))
				{
					throw new Exception(string.Format(CultureInfo.InvariantCulture, "Invalid activities payload", new object[0]));
				}
				enumerable = SPActivityController.ProcessActivities(jobject["Activities"], this.Item);
				spreliabilityMonitor.Success(null);
			}
			return enumerable;
		}

		// Token: 0x17003FA4 RID: 16292
		// (get) Token: 0x0600D14D RID: 53581 RVA: 0x00534B9C File Offset: 0x00532D9C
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
				Dictionary<string, object> dictionary = new Dictionary<string, object>();
				Stream stream;
				using (SPReliabilityMonitor spreliabilityMonitor = new SPReliabilityMonitor("SPListItem.ClientActivities", TaggingUtilities.ReserveTag(35727008U), TaggingUtilities.ReserveTag(35727009U), TaggingUtilities.ReserveTag(35727010U), SPLogType.Engagement, dictionary))
				{
					try
					{
						SPListItem item = this.Item;
						item.CheckPermissions(SPBasePermissions.OpenItems);
						DateTime invalidActivityTime = ClientActivityAccessor.InvalidActivityTime;
						DateTime invalidActivityTime2 = ClientActivityAccessor.InvalidActivityTime;
						bool flag = false;
						bool flag2 = false;
						string text = null;
						int num = 0;
						ActivityRestUtils.GetQueryParams(RESTfulOperationContext.Current, out invalidActivityTime, out invalidActivityTime2, out num, out flag, out flag2, out text, 250, true);
						ClientActivityToken clientActivityToken = (ClientActivityToken.IsValid(ref text, true) ? new ClientActivityToken(text) : new ClientActivityToken());
						JObject clientActivities = SPActivityController.GetClientActivities(this, invalidActivityTime, invalidActivityTime2, num, flag, clientActivityToken);
						spreliabilityMonitor.Success(dictionary);
						if (RESTfulOperationContext.Current != null)
						{
							RESTfulOperationContext.Current.ResponseStreamContentType = "application/json; charset=utf-8";
						}
						MemoryStream memoryStream = new MemoryStream();
						ActivityUtils.SerializeToStream(clientActivities, memoryStream);
						stream = memoryStream;
					}
					catch (UnauthorizedAccessException ex)
					{
						spreliabilityMonitor.ExpectedFailure(TaggingUtilities.ReserveTag(35727011U), ex, null);
						throw;
					}
					catch (Exception ex2)
					{
						ULS.SendTraceTag(35727040U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.High, "SPFile.ClientActivities: Exception while getting SPFile ClientActivities. Exception: [{0}]", new object[] { ex2 });
						spreliabilityMonitor.UnexpectedFailure(ex2, null);
						throw;
					}
				}
				return stream;
			}
		}

		// Token: 0x17003FA5 RID: 16293
		// (get) Token: 0x0600D14E RID: 53582 RVA: 0x00534D28 File Offset: 0x00532F28
		[ClientCallableProperty(Name = "ActivityCapabilities", ClientLibraryTargets = ClientLibraryTargets.RESTful, IsBeta = true, ExcludeFromDefaultRetrieve = true)]
		internal SPActivityCapabilities ActivityCapabilities
		{
			get
			{
				return this.CalculateActivityCapabilities();
			}
		}

		// Token: 0x0600D14F RID: 53583 RVA: 0x00534D30 File Offset: 0x00532F30
		private SPActivityCapabilities CalculateActivityCapabilities()
		{
			SPActivityCapabilities spactivityCapabilities = new SPActivityCapabilities
			{
				Enabled = true
			};
			try
			{
				this.CheckActivityFeatureEnabled();
				this.CheckPermissionToPostActivity();
				spactivityCapabilities.ClientActivitiesEnabled = this.CanCommitClientActivities();
			}
			catch (Exception)
			{
				spactivityCapabilities.Enabled = false;
				spactivityCapabilities.ClientActivitiesEnabled = false;
			}
			if (spactivityCapabilities.Enabled)
			{
				SPReliabilityMonitorBase.WriteUsageTag(22905347U, "Check ActivityCapabilities Enabled", null, default(Guid), null, null);
			}
			else
			{
				SPReliabilityMonitorBase.WriteUsageTag(22905348U, "Check ActivityCapabilities Disabled", null, default(Guid), null, null);
			}
			return spactivityCapabilities;
		}

		// Token: 0x0600D150 RID: 53584 RVA: 0x00534DC8 File Offset: 0x00532FC8
		private bool CanCommitClientActivities()
		{
			return SPContext.Current == null || VariantConfiguration.IsExpFeatureToggleEnabled(SPContext.Current, ExpFeatureId.EnableFileAddClientActivities);
		}

		// Token: 0x0600D151 RID: 53585 RVA: 0x00534DE8 File Offset: 0x00532FE8
		private void CheckPermissionToPostActivity()
		{
			SPListItem item = this.Item;
			item.CheckPermissions(SPBasePermissions.EditListItems);
		}

		// Token: 0x0600D152 RID: 53586 RVA: 0x00534E04 File Offset: 0x00533004
		private void CheckActivityFeatureEnabled()
		{
			SPContext spcontext = SPContext.Current;
			if (spcontext == null || !VariantConfiguration.IsExpFeatureToggleEnabled(spcontext, ExpFeatureId.SPActivitiesFile))
			{
				throw new SPExperimentalFeatureException();
			}
		}

		// Token: 0x17003FA6 RID: 16294
		// (get) Token: 0x0600D153 RID: 53587 RVA: 0x00534E2D File Offset: 0x0053302D
		private static bool KillDownloadaspxOptimizations
		{
			get
			{
				return SPKillSwitch.IsActivated(SPFile.KillDownloadaspxOptimizationsId, "1/4/2018", "SNAP_KillDownloadaspxPropsFetchOptimizations");
			}
		}

		// Token: 0x040084F5 RID: 34037
		private const int V_VENDORID_ATP = -1;

		// Token: 0x040084F6 RID: 34038
		internal const byte SPFileLevelUnused = 0;

		// Token: 0x040084F7 RID: 34039
		internal const SPFileLevel SPFileLevelMin = SPFileLevel.Published;

		// Token: 0x040084F8 RID: 34040
		private SPFileCollection m_Files;

		// Token: 0x040084F9 RID: 34041
		private SPResourcePath m_strWebRelativeUrl;

		// Token: 0x040084FA RID: 34042
		private string m_strUncanoicalWebRelativeUrl;

		// Token: 0x040084FB RID: 34043
		private string m_strIconUrl;

		// Token: 0x040084FC RID: 34044
		private byte[] m_FileBuffer;

		// Token: 0x040084FD RID: 34045
		private SPWeb m_Web;

		// Token: 0x040084FE RID: 34046
		private SPFileVersionCollection m_FileVersions;

		// Token: 0x040084FF RID: 34047
		private Guid m_uniqueId;

		// Token: 0x04008500 RID: 34048
		private SPBasePermissions m_basePerms;

		// Token: 0x04008501 RID: 34049
		private SPAuditMaskType? m_auditMask = null;

		// Token: 0x04008502 RID: 34050
		internal int m_Index;

		// Token: 0x04008503 RID: 34051
		private object m_PropertyArray;

		// Token: 0x04008504 RID: 34052
		private Hashtable m_htProperties;

		// Token: 0x04008505 RID: 34053
		private SPFilePropertyValues m_allProps;

		// Token: 0x04008506 RID: 34054
		internal static readonly int MAX_MINORVERSION = 512;

		// Token: 0x04008507 RID: 34055
		internal static readonly int MaxDirName = 256;

		// Token: 0x04008508 RID: 34056
		internal static readonly int MaxLeafName = 128;

		// Token: 0x04008509 RID: 34057
		internal static Guid ApprovalWorkItemType = new Guid("BCB9459B-83A8-4564-B1D3-E9E198478F4E");

		// Token: 0x0400850A RID: 34058
		internal static Guid UnpublishWorkItemType = new Guid("A04D7106-70C3-4ac4-9D2A-45692032EC62");

		// Token: 0x0400850B RID: 34059
		private static Regex finshUploadAPIReg = new Regex("\\/GetFileByServerRelativePath.*\\/FinishUpload");

		// Token: 0x0400850C RID: 34060
		internal static readonly Guid checkRequiredFieldsKillSwitch = new Guid("19ad9e15-761b-4445-8577-1db1d07f3945");

		// Token: 0x0400850D RID: 34061
		private SPListItem m_Item;

		// Token: 0x0400850E RID: 34062
		private SPFile m_TransformParent;

		// Token: 0x0400850F RID: 34063
		private bool m_bTriedToGetTransformParent;

		// Token: 0x04008510 RID: 34064
		private string m_strParentLeafName = string.Empty;

		// Token: 0x04008511 RID: 34065
		private bool m_bTriedToGetParentLeafName;

		// Token: 0x04008512 RID: 34066
		private int m_TransformParentUIVersion = -2;

		// Token: 0x04008513 RID: 34067
		private Guid m_GeneratingTransformerId = Guid.Empty;

		// Token: 0x04008514 RID: 34068
		private bool m_bTriedToGetGeneratingTransformerId;

		// Token: 0x04008515 RID: 34069
		private SPLinkCollectionPair m_lcp;

		// Token: 0x04008516 RID: 34070
		private SPFileLevel? m_iLevel = null;

		// Token: 0x04008517 RID: 34071
		private SPDocumentLibrary m_doclib;

		// Token: 0x04008518 RID: 34072
		private Guid m_docLibGuid = Guid.Empty;

		// Token: 0x04008519 RID: 34073
		private int? m_docVersion = null;

		// Token: 0x0400851A RID: 34074
		private long? m_nextBSN = null;

		// Token: 0x0400851B RID: 34075
		private long? m_nextBSNAllocated = null;

		// Token: 0x0400851C RID: 34076
		private long? m_metadataNextBSN = null;

		// Token: 0x0400851D RID: 34077
		private long? m_previewNextBSN = null;

		// Token: 0x0400851E RID: 34078
		private long? m_previewNextBSNAlloc = null;

		// Token: 0x0400851F RID: 34079
		private long? m_docvizNextBSN = null;

		// Token: 0x04008520 RID: 34080
		private long? m_durableStreamMetadataNextBSN = null;

		// Token: 0x04008521 RID: 34081
		private long? m_coauthMetadataNextBSN = null;

		// Token: 0x04008522 RID: 34082
		private SPFileStreamSchema? m_sourceSchema = null;

		// Token: 0x04008523 RID: 34083
		private string m_contentTag;

		// Token: 0x04008524 RID: 34084
		private bool? m_contentVersionIsDirty = null;

		// Token: 0x04008525 RID: 34085
		private SPTemporaryStreamFactory m_stmFactory;

		// Token: 0x04008526 RID: 34086
		private SPFileFragmentManager m_fragMgr;

		// Token: 0x04008527 RID: 34087
		private Guid m_idForNewDoc = Guid.NewGuid();

		// Token: 0x04008528 RID: 34088
		private Guid? m_parentId = null;

		// Token: 0x04008529 RID: 34089
		private int? m_contentVer = null;

		// Token: 0x0400852A RID: 34090
		private SPUser m_modifiedByUser;

		// Token: 0x0400852B RID: 34091
		private bool? m_exists = null;

		// Token: 0x0400852C RID: 34092
		private SPFileVersionEventCollection m_versionEvents;

		// Token: 0x0400852D RID: 34093
		private Guid m_webIdForAuditing = Guid.Empty;

		// Token: 0x0400852E RID: 34094
		private SPHostFile _hostFile;

		// Token: 0x0400852F RID: 34095
		private long? m_length = null;

		// Token: 0x04008530 RID: 34096
		private string m_etag;

		// Token: 0x04008531 RID: 34097
		private int? m_virusVendorId = null;

		// Token: 0x04008532 RID: 34098
		private SPVirusCheckStatus? m_virusStatus = null;

		// Token: 0x04008533 RID: 34099
		private int? m_cNonLimitedPrincipals = null;

		// Token: 0x04008534 RID: 34100
		private static readonly Guid s_PreFetchSSRLogging = new Guid("528772c6-62f5-482b-abcc-44d1c271fc79");

		// Token: 0x04008535 RID: 34101
		private static readonly Guid s_SupportDocWOPIKillSwitch = new Guid("E543BA78-7785-433E-8F27-8303E0B14546");

		// Token: 0x04008536 RID: 34102
		private Guid m_ScopeId = Guid.Empty;

		// Token: 0x04008537 RID: 34103
		private SPFolder m_parentFolder;

		// Token: 0x04008538 RID: 34104
		private ulong m_bsn;

		// Token: 0x04008539 RID: 34105
		private static Guid UpdateVirusInfoUseNativeCodeKillSwitch = new Guid("0C0C053C-7C2E-4B88-AF63-4A81002A0082");

		// Token: 0x0400853A RID: 34106
		private static Guid SuppressHashFileAccessedKillSwitchId = new Guid("DEBB7BD4-4ACB-43FD-AF99-34C0AE8CD454");

		// Token: 0x0400853B RID: 34107
		private static readonly Guid UpgradeToShreddedCobaltOnHashAccessKillSwitch = new Guid("42331877-7d9d-4c0a-944a-b0427c39929a");

		// Token: 0x0400853C RID: 34108
		private static readonly Guid StreamsInstrumentationScope = new Guid("{4FD5754F-1535-4CBD-8619-808C1D035569}");

		// Token: 0x0400853D RID: 34109
		private static Guid KillDownloadaspxOptimizationsId = new Guid("7770f913-0c1c-477a-b299-c27b71551346");

		// Token: 0x0200143F RID: 5183
		[SubsetCallableType]
		[ClientCallableType(Name = "CheckOutType", ServerTypeId = "5a1b05ac-9a61-4594-939d-9650cc8abc6c")]
		public enum SPCheckOutType
		{
			// Token: 0x04008541 RID: 34113
			Online,
			// Token: 0x04008542 RID: 34114
			Offline,
			// Token: 0x04008543 RID: 34115
			None
		}

		// Token: 0x02001440 RID: 5184
		[SubsetCallableType]
		public enum SPLockType
		{
			// Token: 0x04008545 RID: 34117
			Exclusive,
			// Token: 0x04008546 RID: 34118
			Shared,
			// Token: 0x04008547 RID: 34119
			None
		}

		// Token: 0x02001441 RID: 5185
		// (Invoke) Token: 0x0600D157 RID: 53591
		public delegate void CustomFileSubmissionPostProcessing(XmlDocument submissionResult);

		// Token: 0x02001442 RID: 5186
		[Obsolete("SPFile.SPCheckOutStatus is obsolete. Use SPFile.SPCheckOutType instead.")]
		public enum SPCheckOutStatus
		{
			// Token: 0x04008549 RID: 34121
			None,
			// Token: 0x0400854A RID: 34122
			ShortTerm,
			// Token: 0x0400854B RID: 34123
			LongTerm,
			// Token: 0x0400854C RID: 34124
			LongTermOffline
		}

		// Token: 0x02001443 RID: 5187
		internal class SPFileWorkItemHost : ISPWorkItemHost
		{
			// Token: 0x0600D15A RID: 53594 RVA: 0x00534F14 File Offset: 0x00533114
			private SPFileWorkItemHost()
			{
			}

			// Token: 0x0600D15B RID: 53595 RVA: 0x00534F27 File Offset: 0x00533127
			internal SPFileWorkItemHost(SPFile file, Guid workItemType)
			{
				if (file != null)
				{
					this.currentFile = file;
					this.currentWorkItemType = workItemType;
					return;
				}
				throw SPUtility.GetStandardArgumentNullException("file");
			}

			// Token: 0x0600D15C RID: 53596 RVA: 0x00534F58 File Offset: 0x00533158
			public void GetWorkItems(SPWorkItemCollection workItems, out uint pdwColCount, out uint pdwRowCount, out object pvarWorkItems)
			{
				pdwColCount = 0U;
				pdwRowCount = 0U;
				pvarWorkItems = null;
				SPList parentList = this.currentFile.Item.ParentList;
				SPWeb parentWeb = parentList.ParentWeb;
				SPRequest request = parentWeb.Request;
				SPSecurity.SetListInHttpContext(HttpContext.Current, parentList.InternalName);
				Guid id = parentList.ID;
				Guid uniqueId = this.currentFile.UniqueId;
				request.GetWorkItemsAsSafeArray(parentWeb.Url, ref id, ref this.currentWorkItemType, ref uniqueId, out pdwColCount, out pdwRowCount, out pvarWorkItems);
			}

			// Token: 0x0600D15D RID: 53597 RVA: 0x00534FCC File Offset: 0x005331CC
			void ISPWorkItemHost.GetWorkItemsForUser(SPWorkItemCollection workItems, int userId, out uint dwColCount, out uint dwRowCount, out object varWorkItems)
			{
				throw new NotImplementedException();
			}

			// Token: 0x0600D15E RID: 53598 RVA: 0x00534FD3 File Offset: 0x005331D3
			void ISPWorkItemHost.GetWorkItemsWithPayload(SPWorkItemCollection workItems, int userId, Guid subType, string textPayload, out uint dwColCount, out uint dwRowCount, out object varWorkItems)
			{
				throw new NotImplementedException();
			}

			// Token: 0x0600D15F RID: 53599 RVA: 0x00534FDA File Offset: 0x005331DA
			void ISPWorkItemHost.GetWorkItemsWithPayload(SPWorkItemCollection workItems, int userId, Guid subType, string textPayload, bool getFutureWorkItems, out uint dwColCount, out uint dwRowCount, out object varWorkItems)
			{
				throw new NotImplementedException();
			}

			// Token: 0x0400854D RID: 34125
			private SPFile currentFile;

			// Token: 0x0400854E RID: 34126
			private Guid currentWorkItemType = Guid.Empty;
		}

		// Token: 0x02001444 RID: 5188
		private enum StorageManagementPersonalizationColumns
		{
			// Token: 0x04008550 RID: 34128
			UserId,
			// Token: 0x04008551 RID: 34129
			LoginName,
			// Token: 0x04008552 RID: 34130
			Size
		}

		// Token: 0x02001445 RID: 5189
		[ClientCallableType(IsBeta = true)]
		internal enum ListPageRenderType
		{
			// Token: 0x04008554 RID: 34132
			Undefined,
			// Token: 0x04008555 RID: 34133
			MultipeWePart,
			// Token: 0x04008556 RID: 34134
			JSLinkCustomization,
			// Token: 0x04008557 RID: 34135
			XslLinkCustomization,
			// Token: 0x04008558 RID: 34136
			NoSPList,
			// Token: 0x04008559 RID: 34137
			HasBusinessDataField,
			// Token: 0x0400855A RID: 34138
			HasTaskOutcomeField,
			// Token: 0x0400855B RID: 34139
			HasPublishingfield,
			// Token: 0x0400855C RID: 34140
			HasGeolocationField,
			// Token: 0x0400855D RID: 34141
			HasCustomActionWithCode,
			// Token: 0x0400855E RID: 34142
			HasMetadataNavFeature,
			// Token: 0x0400855F RID: 34143
			SpecialViewType,
			// Token: 0x04008560 RID: 34144
			ListTypeNoSupportForModernMode,
			// Token: 0x04008561 RID: 34145
			AnonymousUser,
			// Token: 0x04008562 RID: 34146
			ListSettingOff,
			// Token: 0x04008563 RID: 34147
			SiteSettingOff,
			// Token: 0x04008564 RID: 34148
			WebSettingOff,
			// Token: 0x04008565 RID: 34149
			TenantSettingOff,
			// Token: 0x04008566 RID: 34150
			CustomizedForm,
			// Token: 0x04008567 RID: 34151
			DocLibNewForm,
			// Token: 0x04008568 RID: 34152
			UnsupportedFieldTypeInForm,
			// Token: 0x04008569 RID: 34153
			InvalidFieldTypeInForm,
			// Token: 0x0400856A RID: 34154
			InvalidControModeInForm,
			// Token: 0x0400856B RID: 34155
			CustomizedPage,
			// Token: 0x0400856C RID: 34156
			ListTemplateNotSupported,
			// Token: 0x0400856D RID: 34157
			WikiPage,
			// Token: 0x0400856E RID: 34158
			DropOffLibrary,
			// Token: 0x0400856F RID: 34159
			IsUnghosted,
			// Token: 0x04008570 RID: 34160
			Modern = 100
		}
	}
}
