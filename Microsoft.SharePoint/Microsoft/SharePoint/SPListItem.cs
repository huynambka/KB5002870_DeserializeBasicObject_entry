using System;
using System.Collections;
using System.Collections.Generic;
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

namespace Microsoft.SharePoint
{
	// Token: 0x020014FD RID: 5373
	[SubsetCallableType]
	[ClientCallableType(Name = "ListItem", ServerTypeId = "{53CC48C0-1777-47b7-99CA-729390F06602}", FactoryType = typeof(SPObjectFactory), ObjectUrlPathPropertyName = "Microsoft.SharePoint.SPObjectUrlPath.GetUrlPath", ObjectIdentityPropertyName = "CanonicalId", ObjectVersionPropertyName = "OwsHiddenVersion", ExpandoFieldsPropertyName = "FieldNames", GetExpandoFieldValueMethodName = "GetFieldValue_Client", PatchUpdateMethodClientName = "UpdateWithFieldValues", DeleteMethodClientName = "DeleteObject", ETagPropertyName = "OwsHiddenVersion", SampleUrl = "{apiroot}/web/lists({listid})/items({itemid})")]
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
	public class SPListItem : SPItem
	{
		// Token: 0x0600DA69 RID: 55913 RVA: 0x0055B03C File Offset: 0x0055923C
		internal SPListItem(SPListItemCollection items, int iIndex)
		{
			this.m_Items = items;
			this.m_ItemsFallback = null;
			this.m_uiItemsUpdateVersion = items.UpdateVersion;
			this.m_iIndex = iIndex;
			this.m_fsoType = SPFileSystemObjectType.Invalid;
			if (!SPContext.RenderingFromCurrentMetainfo || !SPContext.GettingItemFromCurrentContextItem)
			{
				this.InitItemID();
			}
		}

		// Token: 0x0600DA6A RID: 55914 RVA: 0x0055B0BC File Offset: 0x005592BC
		internal SPListItem(SPListItemCollection items, int iIndex, int ID)
		{
			this.m_Items = items;
			this.m_ItemsFallback = null;
			this.m_uiItemsUpdateVersion = items.UpdateVersion;
			this.m_iIndex = iIndex;
			this.m_fsoType = SPFileSystemObjectType.Invalid;
			this.m_ID = ID;
		}

		// Token: 0x0600DA6B RID: 55915 RVA: 0x0055B130 File Offset: 0x00559330
		[PoundPercentUnsafe(Message = "Use SPListItem(SPListItemCollection items,\r\n                            SPResourcePath folderUrl,\r\n                            SPFileSystemObjectType underlyingObjectType,\r\n                            SPResourcePath leafName) instead", ID = "02291f7e-58ab-44a8-a20f-a11330538eff")]
		internal SPListItem(SPListItemCollection items, string folderUrl, SPFileSystemObjectType underlyingObjectType, string leafName)
		{
			if (underlyingObjectType != SPFileSystemObjectType.File && underlyingObjectType != SPFileSystemObjectType.Folder)
			{
				throw new ArgumentOutOfRangeException("underlyingObjectType");
			}
			if (!string.IsNullOrEmpty(folderUrl))
			{
				folderUrl = Microsoft.SharePoint.WebPartPages.Utility.CanonicalizeFullOrRelativeUrl(folderUrl, false);
			}
			if (!string.IsNullOrEmpty(leafName))
			{
				leafName = Microsoft.SharePoint.WebPartPages.Utility.CanonicalizeFullOrRelativeUrl(leafName, false);
			}
			this.SPListItemConstructorInternal(items, SPResourcePath.FromDecodedUrl(folderUrl), underlyingObjectType, SPResourcePath.FromDecodedUrl(leafName));
		}

		// Token: 0x0600DA6C RID: 55916 RVA: 0x0055B1C0 File Offset: 0x005593C0
		internal SPListItem(SPListItemCollection items, SPResourcePath folderUrl, SPFileSystemObjectType underlyingObjectType, SPResourcePath leafName)
		{
			this.SPListItemConstructorInternal(items, folderUrl, underlyingObjectType, leafName);
		}

		// Token: 0x0600DA6D RID: 55917 RVA: 0x0055B210 File Offset: 0x00559410
		private void SPListItemConstructorInternal(SPListItemCollection items, SPResourcePath folderUrl, SPFileSystemObjectType underlyingObjectType, SPResourcePath leafName)
		{
			if (underlyingObjectType != SPFileSystemObjectType.File && underlyingObjectType != SPFileSystemObjectType.Folder)
			{
				throw new ArgumentOutOfRangeException("underlyingObjectType");
			}
			this.m_Items = items;
			this.m_ItemsFallback = null;
			this.m_uiItemsUpdateVersion = items.UpdateVersion;
			this.m_iIndex = -1;
			this.m_strNewFolderName = folderUrl;
			this.m_fsoType = underlyingObjectType;
			this.m_strNewBaseName = leafName;
			this.m_bNewItem = true;
		}

		// Token: 0x0600DA6E RID: 55918 RVA: 0x0055B270 File Offset: 0x00559470
		internal SPListItem(SPListItemCollection items, object[] entityRow, Dictionary<string, int> columnMap, int iIndex)
		{
			this.m_Items = items;
			this.m_entityRow = entityRow;
			this.m_columnMap = columnMap;
			int num = columnMap["BdcIdentity"];
			this.m_bdcid = (string)entityRow[num];
			this.m_ItemsFallback = null;
			this.m_iIndex = iIndex;
		}

		// Token: 0x0600DA6F RID: 55919 RVA: 0x0055B2F4 File Offset: 0x005594F4
		internal SPListItem(SPListItemCollection items, string bdcid, int iIndex)
		{
			this.m_Items = items;
			this.m_ItemsFallback = null;
			this.m_bdcid = bdcid;
			this.m_iIndex = iIndex;
		}

		// Token: 0x0600DA70 RID: 55920 RVA: 0x0055B354 File Offset: 0x00559554
		internal SPListItem(SPListItemCollection items, IEntityInstance entityInstance, int iIndex)
		{
			this.m_Items = items;
			this.m_ItemsFallback = null;
			IEntity entity = entityInstance.Entity;
			if (entity == null)
			{
				throw new InvalidOperationException("EntityInstance not associated with any Entity");
			}
			SPListDataSource dataSource = items.List.DataSource;
			if (entity.Name != dataSource.EntityName || entity.Namespace != dataSource.EntityNamespace)
			{
				throw new InvalidOperationException("entityInstance does not belong to this list");
			}
			this.InitializeEntityRowAndColumnMapFromEntityInstance(entityInstance);
			if (this.m_columnMap == null || this.m_entityRow == null)
			{
				ULS.SendTraceTag(1071235U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.High, "entityInstance is invalid. ColumnMap and EntityRow is not initializaed");
				throw new InvalidOperationException("entityInstance is invalid.");
			}
			int num = this.m_columnMap["BdcIdentity"];
			this.m_bdcid = this.m_entityRow[num] as string;
			this.m_iIndex = iIndex;
		}

		// Token: 0x1700433B RID: 17211
		// (get) Token: 0x0600DA71 RID: 55921 RVA: 0x0055B45B File Offset: 0x0055965B
		internal override SPSecurableObjectImpl SecurableObjectImpl
		{
			get
			{
				this.InitSecurity();
				return this.m_SecurableObjectImpl;
			}
		}

		// Token: 0x1700433C RID: 17212
		// (get) Token: 0x0600DA72 RID: 55922 RVA: 0x0055B469 File Offset: 0x00559669
		public SPListItemCollection ListItems
		{
			get
			{
				return this.m_Items;
			}
		}

		// Token: 0x1700433D RID: 17213
		// (get) Token: 0x0600DA73 RID: 55923 RVA: 0x0055B471 File Offset: 0x00559671
		[ClientCallable]
		[ClientCallableConstraint(Type = ClientCallableConstraintType.NotNull)]
		public SPList ParentList
		{
			get
			{
				return this.m_Items.List;
			}
		}

		// Token: 0x1700433E RID: 17214
		// (get) Token: 0x0600DA74 RID: 55924 RVA: 0x0055B47E File Offset: 0x0055967E
		public SPCopyDestinationCollection CopyDestinations
		{
			get
			{
				if (this.m_copyDests == null && this.ListItems.List.BaseType == SPBaseType.DocumentLibrary)
				{
					this.m_copyDests = new SPCopyDestinationCollection(this);
				}
				return this.m_copyDests;
			}
		}

		// Token: 0x1700433F RID: 17215
		// (get) Token: 0x0600DA75 RID: 55925 RVA: 0x0055B4AD File Offset: 0x005596AD
		public SPCopyFieldMask CopyFieldMask
		{
			get
			{
				if (this.HasExternalDataSource)
				{
					SPExternalList.ThrowNotSupportedExceptionForProperty("CopyFieldMask", true, base.GetType());
				}
				if (this.m_mskdFlds == null)
				{
					this.m_mskdFlds = new SPCopyFieldMask(this);
				}
				return this.m_mskdFlds;
			}
		}

		// Token: 0x0600DA76 RID: 55926 RVA: 0x0055B4E2 File Offset: 0x005596E2
		[ClientCallable]
		public override void ResetRoleInheritance()
		{
			SPSharingByLinkHelper.RemoveAllLinksIfExists(this, true);
			base.ResetRoleInheritance();
		}

		// Token: 0x0600DA77 RID: 55927 RVA: 0x0055B4F4 File Offset: 0x005596F4
		[ClientCallable]
		public override void BreakRoleInheritance(bool copyRoleAssignments, bool clearSubscopes)
		{
			bool flag = copyRoleAssignments && this.FileSystemObjectType == SPFileSystemObjectType.File;
			this.SecurableObjectImpl.BreakRoleInheritance(copyRoleAssignments, clearSubscopes, flag);
		}

		// Token: 0x17004340 RID: 17216
		// (get) Token: 0x0600DA78 RID: 55928 RVA: 0x0055B51F File Offset: 0x0055971F
		[ClientCallable(Name = "Id")]
		public override int ID
		{
			get
			{
				if (this.m_ID == 0)
				{
					if (SPContext.RenderingFromCurrentMetainfo)
					{
						return this.GetItemID();
					}
					this.InitItemID();
				}
				return this.m_ID;
			}
		}

		// Token: 0x17004341 RID: 17217
		// (get) Token: 0x0600DA79 RID: 55929 RVA: 0x0055B543 File Offset: 0x00559743
		internal string CanonicalId
		{
			get
			{
				return SPObjectFactory.GetListItemCanonicalId(this);
			}
		}

		// Token: 0x17004342 RID: 17218
		// (get) Token: 0x0600DA7A RID: 55930 RVA: 0x0055B54C File Offset: 0x0055974C
		internal string OwsHiddenVersion
		{
			get
			{
				if (this.HasExternalDataSource)
				{
					return null;
				}
				object value = this.GetValue("owshiddenversion", false);
				if (value == null)
				{
					return null;
				}
				if (value is int)
				{
					return ((int)value).ToString(CultureInfo.InvariantCulture);
				}
				if (value is string)
				{
					return (string)value;
				}
				return null;
			}
		}

		// Token: 0x0600DA7B RID: 55931 RVA: 0x0055B5A1 File Offset: 0x005597A1
		private void InitItemID()
		{
			this.m_ID = this.GetItemID();
		}

		// Token: 0x0600DA7C RID: 55932 RVA: 0x0055B5B0 File Offset: 0x005597B0
		private int GetItemID()
		{
			if (this.HasExternalDataSource)
			{
				return 0;
			}
			int num;
			try
			{
				num = Convert.ToInt32(this.GetValue("ID", false), CultureInfo.InvariantCulture);
			}
			catch (ArgumentException)
			{
				num = 0;
			}
			catch (FormatException)
			{
				num = 0;
			}
			return num;
		}

		// Token: 0x17004343 RID: 17219
		// (get) Token: 0x0600DA7D RID: 55933 RVA: 0x0055B608 File Offset: 0x00559808
		public Guid UniqueId
		{
			get
			{
				if (this.HasExternalDataSource)
				{
					return Guid.Empty;
				}
				return (Guid)this["UniqueId"];
			}
		}

		// Token: 0x17004344 RID: 17220
		// (get) Token: 0x0600DA7E RID: 55934 RVA: 0x0055B628 File Offset: 0x00559828
		internal Guid ParentUniqueId
		{
			get
			{
				if (this.HasExternalDataSource)
				{
					return Guid.Empty;
				}
				return Guid.Parse((string)this["ParentUniqueId"]);
			}
		}

		// Token: 0x17004345 RID: 17221
		// (get) Token: 0x0600DA7F RID: 55935 RVA: 0x0055B64D File Offset: 0x0055984D
		internal byte[] XorHash
		{
			get
			{
				return SPFile.GetHashFromStreamHash((string)this["StreamHash"]);
			}
		}

		// Token: 0x17004346 RID: 17222
		// (get) Token: 0x0600DA80 RID: 55936 RVA: 0x0055B664 File Offset: 0x00559864
		[SubsetCallableExcludeMember(SubsetCallableExcludeMemberType.DebugOnly)]
		internal SPFileBITSStreamInfo LastBITSCommit
		{
			get
			{
				string text = (string)this.Properties["vti_lastbitscommit"];
				if (string.IsNullOrEmpty(text))
				{
					return null;
				}
				return SPFileBITSStreamInfo.FromString(text);
			}
		}

		// Token: 0x17004347 RID: 17223
		// (get) Token: 0x0600DA81 RID: 55937 RVA: 0x0055B698 File Offset: 0x00559898
		internal Guid OriginatorId
		{
			get
			{
				string text = null;
				if (this.Web.Site.ContentDatabase.SupportsOriginatorId && !this.HasExternalDataSource)
				{
					text = this["OriginatorId"] as string;
				}
				Guid guid;
				if (!string.IsNullOrEmpty(text) && Guid.TryParse(text, out guid))
				{
					return guid;
				}
				return Guid.Empty;
			}
		}

		// Token: 0x17004348 RID: 17224
		// (get) Token: 0x0600DA82 RID: 55938 RVA: 0x0055B6F0 File Offset: 0x005598F0
		internal byte[] WriteValidationToken
		{
			get
			{
				string text = this.Properties["vti_writevalidationtoken"] as string;
				if (string.IsNullOrEmpty(text))
				{
					return null;
				}
				return Convert.FromBase64String(text);
			}
		}

		// Token: 0x17004349 RID: 17225
		// (get) Token: 0x0600DA83 RID: 55939 RVA: 0x0055B724 File Offset: 0x00559924
		internal int ETagVersion
		{
			get
			{
				int num;
				try
				{
					num = int.Parse((string)this["DocConcurrencyNumber"]);
				}
				catch
				{
					if (this.Web.Site.ContentDatabase.SupportsNewETagComputation)
					{
						throw;
					}
					num = 1;
				}
				return num;
			}
		}

		// Token: 0x1700434A RID: 17226
		// (get) Token: 0x0600DA84 RID: 55940 RVA: 0x0055B778 File Offset: 0x00559978
		internal string ETag
		{
			get
			{
				switch (this.FileSystemObjectType)
				{
				case SPFileSystemObjectType.File:
					return SPFile.BuildETag(this.UniqueId, this.ETagVersion, ETagFlags.fetNone);
				case SPFileSystemObjectType.Folder:
					return SPFolder.BuildETag(this.UniqueId, this.ETagVersion);
				default:
					throw new InvalidOperationException();
				}
			}
		}

		// Token: 0x1700434B RID: 17227
		// (get) Token: 0x0600DA85 RID: 55941 RVA: 0x0055B7C8 File Offset: 0x005599C8
		public bool IsRestricted
		{
			get
			{
				bool flag = false;
				object value = this.GetValue("Restricted", false);
				if (value != null)
				{
					string text = (string)value;
					if (!string.IsNullOrEmpty(text))
					{
						flag = text.Equals("1");
					}
				}
				return flag;
			}
		}

		// Token: 0x1700434C RID: 17228
		// (get) Token: 0x0600DA86 RID: 55942 RVA: 0x0055B803 File Offset: 0x00559A03
		internal int ContentVersion
		{
			get
			{
				return int.Parse((string)this["ContentVersion"], CultureInfo.InvariantCulture);
			}
		}

		// Token: 0x1700434D RID: 17229
		// (get) Token: 0x0600DA87 RID: 55943 RVA: 0x0055B81F File Offset: 0x00559A1F
		public SPComplianceInformation ComplianceInfo
		{
			get
			{
				if (this.m_ComplianceInformation == null)
				{
					this.m_ComplianceInformation = new SPComplianceInformation(this);
				}
				return this.m_ComplianceInformation;
			}
		}

		// Token: 0x1700434E RID: 17230
		// (get) Token: 0x0600DA88 RID: 55944 RVA: 0x0055B83C File Offset: 0x00559A3C
		internal int? ListSchemaVersion
		{
			get
			{
				int? num = null;
				object value = this.GetValue("_ListSchemaVersion", false);
				if (value != null && !string.IsNullOrEmpty((string)value))
				{
					num = new int?(int.Parse((string)value, CultureInfo.InvariantCulture));
				}
				return num;
			}
		}

		// Token: 0x1700434F RID: 17231
		// (get) Token: 0x0600DA89 RID: 55945 RVA: 0x0055B888 File Offset: 0x00559A88
		internal bool IsDirty
		{
			get
			{
				bool flag = false;
				object value = this.GetValue("_Dirty", false);
				if (value != null)
				{
					string text = (string)value;
					if (!string.IsNullOrEmpty(text))
					{
						flag = text.Equals("1");
					}
				}
				return flag;
			}
		}

		// Token: 0x17004350 RID: 17232
		// (get) Token: 0x0600DA8A RID: 55946 RVA: 0x0055B8C4 File Offset: 0x00559AC4
		internal bool IsParsable
		{
			get
			{
				bool flag = false;
				object value = this.GetValue("_Parsable", false);
				if (value != null)
				{
					string text = (string)value;
					if (!string.IsNullOrEmpty(text))
					{
						flag = text.Equals("1");
					}
				}
				return flag;
			}
		}

		// Token: 0x17004351 RID: 17233
		// (get) Token: 0x0600DA8B RID: 55947 RVA: 0x0055B900 File Offset: 0x00559B00
		internal bool IsStubFile
		{
			get
			{
				bool flag = false;
				object value = this.GetValue("_StubFile", false);
				if (value != null)
				{
					string text = (string)value;
					if (!string.IsNullOrEmpty(text))
					{
						flag = text.Equals("1");
					}
				}
				return flag;
			}
		}

		// Token: 0x17004352 RID: 17234
		// (get) Token: 0x0600DA8C RID: 55948 RVA: 0x0055B93C File Offset: 0x00559B3C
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
				Dictionary<string, object> dictionary = new Dictionary<string, object>();
				SPActivityEntitySet spactivityEntitySet2;
				using (SPReliabilityMonitor spreliabilityMonitor = new SPReliabilityMonitor("SPListItem.Activities", TaggingUtilities.ReserveTag(21500235U), TaggingUtilities.ReserveTag(21500236U), TaggingUtilities.ReserveTag(21500237U), SPLogType.Engagement, dictionary))
				{
					SPActivityEntitySet spactivityEntitySet = null;
					try
					{
						this.CheckPermissions(SPBasePermissions.ViewListItems);
						spactivityEntitySet = new SPActivityEntitySet(this);
						spreliabilityMonitor.Success(dictionary);
					}
					catch (UnauthorizedAccessException ex)
					{
						spreliabilityMonitor.ExpectedFailure(TaggingUtilities.ReserveTag(21500239U), ex, null);
						throw;
					}
					catch (Exception ex2)
					{
						ULS.SendTraceTag(21500240U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.High, "SPListItem.Activities: Exception while getting ListItem Activities. Exception: [{0}]", new object[] { ex2 });
						spreliabilityMonitor.UnexpectedFailure(ex2, null);
						throw;
					}
					spactivityEntitySet2 = spactivityEntitySet;
				}
				return spactivityEntitySet2;
			}
		}

		// Token: 0x0600DA8D RID: 55949 RVA: 0x0055BA30 File Offset: 0x00559C30
		[ClientCallable(RequiredRight = ResourceRight.DefaultExceptAnonymous)]
		public SPChangeCollection GetChanges([ClientCallableConstraint(Type = ClientCallableConstraintType.NotNull)] SPChangeQuery query)
		{
			uint num;
			uint num2;
			uint num3;
			uint num4;
			if (RESTfulOperationContext.Current != null)
			{
				num = TaggingUtilities.ReserveTag(19232929U);
				num2 = TaggingUtilities.ReserveTag(19232930U);
				num3 = TaggingUtilities.ReserveTag(19232931U);
				num4 = TaggingUtilities.ReserveTag(19232960U);
			}
			else
			{
				num = TaggingUtilities.ReserveTag(19232961U);
				num2 = TaggingUtilities.ReserveTag(19232962U);
				num3 = TaggingUtilities.ReserveTag(19232963U);
				num4 = TaggingUtilities.ReserveTag(19232964U);
			}
			SPChangeCollection spchangeCollection2;
			using (SPReliabilityMonitor spreliabilityMonitor = new SPReliabilityMonitor("SPListItemGetChanges", num, num2, num4, SPLogType.Engagement, null))
			{
				try
				{
					if (!this.DoesUserHavePermissions(SPBasePermissions.OpenItems))
					{
						throw new UnauthorizedAccessException();
					}
					query.ItemId = this.ID;
					query.ListItem = this;
					SPChangeCollection spchangeCollection = new SPChangeCollection(this.ParentList, query);
					spchangeCollection.RequireSecurityTrim = true;
					query.ItemId = 0;
					spreliabilityMonitor.Success(null);
					spchangeCollection2 = spchangeCollection;
				}
				catch (UnauthorizedAccessException ex)
				{
					spreliabilityMonitor.ExpectedFailure(num3, ex, null);
					throw;
				}
				catch (Exception ex2)
				{
					spreliabilityMonitor.UnexpectedFailure(ex2, null);
					throw;
				}
			}
			return spchangeCollection2;
		}

		// Token: 0x0600DA8E RID: 55950 RVA: 0x0055BB54 File Offset: 0x00559D54
		public void SetAccessRestriction(bool restrictAccess)
		{
			this.Web.Request.SetListItemAccessRestriction(this.Web.Url, this.m_Items.List.InternalName, Convert.ToInt32(this.ID), restrictAccess);
			this.DirtyItem();
		}

		// Token: 0x0600DA8F RID: 55951 RVA: 0x0055BB94 File Offset: 0x00559D94
		private bool IsMediaTAAppIdentity()
		{
			bool flag = false;
			if (SPAppRequestContext.Current != null)
			{
				string clientId = SPAppRequestContext.Current.ClientId;
				if (!string.IsNullOrWhiteSpace(clientId) && clientId.Equals("944f0bd1-117b-4b1c-af26-804ed95e767e", StringComparison.OrdinalIgnoreCase))
				{
					flag = true;
				}
				else
				{
					ULS.SendTraceTag(24147936U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.High, "The app appId={0} is not allowed to call this API", new object[] { string.IsNullOrWhiteSpace(clientId) ? Guid.Empty.ToString() : clientId });
				}
			}
			else
			{
				ULS.SendTraceTag(24147937U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Unexpected, "No app request is present.");
			}
			return flag;
		}

		// Token: 0x0600DA90 RID: 55952 RVA: 0x0055BC28 File Offset: 0x00559E28
		internal void SetComplianceTagWithMetaInfo(string complianceTag, bool blockDelete, bool blockEdit, DateTime complianceTagWrittenTime, string userEmailAddress)
		{
			if (!this.Web.CurrentUser.IsSiteAdmin)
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
			this.SetComplianceTagWithMetaInfo(complianceTag, num, complianceTagWrittenTime, userEmailAddress);
		}

		// Token: 0x0600DA91 RID: 55953 RVA: 0x0055BC69 File Offset: 0x00559E69
		internal void SetComplianceTag(string complianceTag, int complianceFlags, DateTime complianceTagWrittenTime, string userEmailAddress)
		{
			if (!this.IsMediaTAAppIdentity())
			{
				throw new UnauthorizedAccessException();
			}
			if (complianceTagWrittenTime <= this.ComplianceInfo.ComplianceTagWrittenTime && this.ComplianceInfo.TagPolicyExplicit)
			{
				return;
			}
			this.SetComplianceTagWithMetaInfo(complianceTag, complianceFlags, complianceTagWrittenTime, userEmailAddress);
		}

		// Token: 0x0600DA92 RID: 55954 RVA: 0x0055BCA8 File Offset: 0x00559EA8
		private void SetComplianceTagWithMetaInfo(string complianceTag, int complianceFlags, DateTime complianceTagWrittenTime, string userEmailAddress)
		{
			int num = 0;
			if (!string.IsNullOrWhiteSpace(userEmailAddress))
			{
				SPPrincipalInfo spprincipalInfo = SPUtility.ResolvePrincipal(this.Web, userEmailAddress, SPPrincipalType.All, SPPrincipalSource.All, null, false);
				if (spprincipalInfo == null)
				{
					ULS.SendTraceTag(24147938U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Unexpected, "The email addresss {0} can't be resolved", new object[] { userEmailAddress });
				}
				if (spprincipalInfo != null)
				{
					SPUser spuser = this.Web.EnsureUser(spprincipalInfo.LoginName);
					num = spuser.ID;
				}
			}
			int num2 = 0;
			int num3 = 0;
			if ((complianceFlags & 1) == 1)
			{
				num2 |= 1;
			}
			else
			{
				num3 |= 1;
			}
			if ((complianceFlags & 4) == 4)
			{
				num2 |= 4;
			}
			else
			{
				num3 |= 4;
			}
			this.SetListItemComplianceTag(complianceTag, num2, num3, new DateTime?(complianceTagWrittenTime), num, false);
		}

		// Token: 0x0600DA93 RID: 55955 RVA: 0x0055BD54 File Offset: 0x00559F54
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
			this.SetListItemComplianceTag(complianceTag, num, num2, null, 0, false);
		}

		// Token: 0x0600DA94 RID: 55956 RVA: 0x0055BD98 File Offset: 0x00559F98
		internal void SetComplianceTagWithHold(string complianceTag)
		{
			this.SetListItemComplianceTag(complianceTag, 1, 4, null, 0, false);
		}

		// Token: 0x0600DA95 RID: 55957 RVA: 0x0055BDBC File Offset: 0x00559FBC
		internal void SetComplianceTagWithRecord(string complianceTag)
		{
			this.SetListItemComplianceTag(complianceTag, 5, 0, null, 0, false);
		}

		// Token: 0x0600DA96 RID: 55958 RVA: 0x0055BDE0 File Offset: 0x00559FE0
		internal void SetComplianceTagWithNoHold(string complianceTag)
		{
			this.SetListItemComplianceTag(complianceTag, 0, 5, null, 0, false);
		}

		// Token: 0x0600DA97 RID: 55959 RVA: 0x0055BE04 File Offset: 0x0055A004
		internal void SetListItemComplianceTag(string complianceTag, int complianceFlagsToSet, int complianceFlagsToClear, DateTime? complianceTagWrittenTime = null, int complianceTagUserId = 0, bool bkeepoldcomplianceTag = false)
		{
			if (string.IsNullOrEmpty(complianceTag) && (complianceFlagsToSet & 1) == 1)
			{
				string text = "When complianceTag is NULL, The complianceflags cannot have TagPolicyHold bit.";
				ULS.SendTraceTag(18715273U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.High, text);
				throw new NotSupportedException(text);
			}
			if (!string.IsNullOrEmpty(complianceTag) && !bkeepoldcomplianceTag && ((complianceFlagsToSet & 1) == 1 || (complianceFlagsToClear & 1) == 1))
			{
				complianceFlagsToSet |= 2;
				complianceFlagsToClear &= -3;
				complianceFlagsToClear = complianceFlagsToClear | 8 | 16;
				if (this.FileSystemObjectType == SPFileSystemObjectType.Folder)
				{
					complianceFlagsToSet |= 64;
					complianceFlagsToClear &= -65;
				}
				else
				{
					complianceFlagsToClear |= 64;
					complianceFlagsToSet &= -65;
				}
			}
			else if (string.IsNullOrEmpty(complianceTag) && (complianceFlagsToClear & 1) == 1)
			{
				complianceFlagsToClear = complianceFlagsToClear | 2 | 4 | 64 | 8 | 16;
			}
			this.SetListItemComplianceTagInternal(complianceTag, complianceFlagsToSet, complianceTagUserId, (complianceTagWrittenTime == null) ? DateTime.MinValue : complianceTagWrittenTime.Value, complianceFlagsToClear, bkeepoldcomplianceTag, true);
		}

		// Token: 0x0600DA98 RID: 55960 RVA: 0x0055BED0 File Offset: 0x0055A0D0
		[SuppressPoundPercentUnsafeRef(new string[] { "4bfb69d4-33a9-4a8d-881d-2fdbffbb0634" })]
		internal void SetListItemComplianceTagInternal(string complianceTag, int complianceFlagsToSet, int ComplianceTagUserId, DateTime ComplianceTagWrittenTime, int complianceFlagsToClear, bool bkeepoldcomplianceTag = false, bool bSynctoChildren = false)
		{
			SPFolder spfolder = null;
			spfolder = this.Folder;
			SPFile spfile = null;
			spfile = this.File;
			uint num;
			uint num2;
			uint num3;
			string text;
			if (spfolder != null)
			{
				num = TaggingUtilities.ReserveTag(36741527U);
				num2 = TaggingUtilities.ReserveTag(36741528U);
				num3 = TaggingUtilities.ReserveTag(36741529U);
				text = "SPFolderListItemChangeComplianceTag";
			}
			else if (spfile != null)
			{
				num = TaggingUtilities.ReserveTag(21291277U);
				num2 = TaggingUtilities.ReserveTag(21291278U);
				num3 = TaggingUtilities.ReserveTag(21291279U);
				text = "SPListItemChangeComplianceTag";
			}
			else
			{
				num = TaggingUtilities.ReserveTag(36741530U);
				num2 = TaggingUtilities.ReserveTag(36741531U);
				num3 = TaggingUtilities.ReserveTag(36741532U);
				text = "SPNonFileListItemChangeComplianceTag";
			}
			using (SPReliabilityMonitor spreliabilityMonitor = new SPReliabilityMonitor(text, num, num2, num3, SPLogType.Engagement, null))
			{
				if (complianceFlagsToSet == 0 && complianceFlagsToClear == 0)
				{
					string text2 = " Do not support Calling the Method with no bit in complianceFlagsToSet and  complianceFlagsToClear.";
					ULS.SendTraceTag(18715274U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.High, text2);
					Exception ex = new NotSupportedException(text2);
					spreliabilityMonitor.UnexpectedFailure(ex, null);
					throw ex;
				}
				if (!this.Web.TenantTagPolicyEnabled)
				{
					string text3 = " This tenant does not support label based policy.";
					ULS.SendTraceTag(22349592U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.High, text3);
					Exception ex2 = new NotSupportedException(text3);
					spreliabilityMonitor.UnexpectedFailure(ex2, null);
					throw ex2;
				}
				if (spfile == null && SPKillSwitch.IsActivated(SPListItem.ComplianceTagEveryWhereKillSwitch, "8/31/2017", "ComplianceTagEveryWhereKillSwitch"))
				{
					string text4 = "Sorry, labels can’t be applied to folders, OneNote files, or list items (like tasks or announcements).";
					ULS.SendTraceTag(19181647U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.High, text4);
					Exception ex3 = new NotSupportedException(text4);
					spreliabilityMonitor.ExpectedFailure(TaggingUtilities.ReserveTag(21553501U), ex3, null);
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
				string text5 = null;
				string text6 = complianceTag;
				try
				{
					text5 = (string)this["_ComplianceTag"];
				}
				catch (ArgumentException ex4)
				{
					ULS.SendTraceTag(23349017U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Unexpected, string.Format(CultureInfo.InvariantCulture, "Failed to get the tag value. Site: {0}, Web: {1}, List: {2}, ListItem: {3}. Error: {4}", new object[]
					{
						this.Web.Site.ID,
						this.Web.ID,
						this.ParentList.ID,
						this.ID,
						ex4.ToString()
					}));
					text5 = null;
				}
				if (bkeepoldcomplianceTag)
				{
					text6 = text5;
				}
				if (spfile != null)
				{
					SPFile.WriteFileActivityLogWithLabel(spfile, SharePointAuditOperation.ComplianceSettingChanged, spfile.Path, text5, text6);
					if ((complianceFlagsToSet & 16) == 16)
					{
						SPFile.WriteFileActivityLogWithLabel(spfile, SharePointAuditOperation.ApproveForDelete, spfile.Path, text5, text6);
					}
				}
				else if (spfolder != null)
				{
					SPFile.WriteFileActivityLog(this.Web, this.UniqueId, this.ParentList.ID, this.Name, SPFileSystemObjectType.Folder, null, spfolder.ParentFolder.Url, this.Web.WebTemplateId, this.Web.CurrentUser.LoginName, null, null, SharePointAuditOperation.ComplianceSettingChanged, default(Guid), default(Guid), this.Web.ID, null, text5, text6, 0L);
				}
				else
				{
					SPFile.WriteFileActivityLog(this.Web, this.UniqueId, this.ParentList.ID, this.ID.ToString(CultureInfo.InvariantCulture), this.FileSystemObjectType, null, this.Url, this.Web.WebTemplateId, this.Web.CurrentUser.LoginName, null, null, SharePointAuditOperation.ComplianceSettingChanged, default(Guid), default(Guid), this.Web.ID, null, text5, text6, 0L);
				}
				bool flag = false;
				bool flag2 = false;
				if (VariantConfiguration.IsExpFeatureToggleEnabled(SPContext.Current, ExpFeatureId.IPRecordManager))
				{
					flag2 = true;
					if (this.Web.CurrentUser.UserToken.IsSystemAccount)
					{
						flag = true;
					}
					else if (SPAppRequestContext.Current != null && !string.IsNullOrWhiteSpace(SPAppRequestContext.Current.ClientId) && SPAppRequestContext.Current.ClientId.Equals("00000007-0000-0ff1-ce00-000000000000", StringComparison.OrdinalIgnoreCase))
					{
						flag = true;
					}
					else if (!bkeepoldcomplianceTag && (this.ComplianceInfo.ComplianceFlags & SPListItem.ComplianceFlags.TagPolicyRecord) == SPListItem.ComplianceFlags.TagPolicyRecord)
					{
						string @string = SPResource.GetString("NeedRecordManager", new object[0]);
						ULS.SendTraceTag(34748573U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.High, @string);
						SPException ex5 = new SPException(@string);
						spreliabilityMonitor.ExpectedFailure(TaggingUtilities.ReserveTag(36491528U), ex5, null);
						throw ex5;
					}
				}
				if (this.Web.Site.ContentDatabase.SupportsComplianceTag)
				{
					try
					{
						this.Web.Request.SetListItemComplianceTag(this.Web.Url, this.m_Items.List.InternalName, Convert.ToInt32(this.ID), complianceTag, Convert.ToInt32(complianceFlagsToSet), Convert.ToInt32(ComplianceTagUserId), (ComplianceTagWrittenTime == DateTime.MinValue) ? null : ((ulong)ComplianceTagWrittenTime.Ticks), Convert.ToInt32(complianceFlagsToClear), bkeepoldcomplianceTag, bSynctoChildren, flag, flag2);
						if (this.m_ComplianceInformation != null)
						{
							this.m_ComplianceInformation.Dirty();
						}
						this.DirtyItem();
					}
					catch (Exception ex6)
					{
						ULS.SendTraceTag(22349593U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Unexpected, "SetListItemComplianceTag: Failed for File {0}, exception {1} .", new object[]
						{
							this.Path,
							ex6.ToString()
						});
						SPException ex7 = ex6 as SPException;
						if (ex7 != null && ex7.ErrorCode == -2147023636)
						{
							spreliabilityMonitor.ExpectedFailure(TaggingUtilities.ReserveTag(36491529U), ex6, null);
						}
						else if (ex7 != null && ex7.ErrorCode == -2147024593)
						{
							spreliabilityMonitor.ExpectedFailure(TaggingUtilities.ReserveTag(36491530U), ex6, null);
						}
						else
						{
							spreliabilityMonitor.UnexpectedFailure(ex6, null);
						}
						throw;
					}
				}
				spreliabilityMonitor.Success(null);
			}
		}

		// Token: 0x17004353 RID: 17235
		// (get) Token: 0x0600DA99 RID: 55961 RVA: 0x0055C4D4 File Offset: 0x0055A6D4
		// (set) Token: 0x0600DA9A RID: 55962 RVA: 0x0055C52C File Offset: 0x0055A72C
		[ClientCallableProperty(ExcludeFromDefaultRetrieve = true)]
		public string IconOverlay
		{
			get
			{
				if (this.HasExternalDataSource)
				{
					return null;
				}
				string text = (string)this[SPListItem.g_guidIconOverride];
				string text2 = string.Empty;
				if (!string.IsNullOrEmpty(text))
				{
					string[] array = text.Split("|".ToCharArray(), StringSplitOptions.RemoveEmptyEntries);
					if (array.Length > 0)
					{
						text2 = array[array.Length - 1];
					}
				}
				return text2;
			}
			set
			{
				string text = (string)this["HTML_x0020_File_x0020_Type"];
				string text2 = (string)this["File_x0020_Type"];
				if (this.ParentList.Fields.Contains(SPListItem.g_guidIconOverride))
				{
					string text3 = (string)this[SPListItem.g_guidIconOverride];
					if (!string.IsNullOrEmpty(text3))
					{
						string[] array = text3.Split("|".ToCharArray(), StringSplitOptions.None);
						if (array.Length == 3)
						{
							text = array[0];
							text2 = array[1];
						}
					}
				}
				this.AddIconAndOverlay(text, text2, value);
			}
		}

		// Token: 0x17004354 RID: 17236
		// (get) Token: 0x0600DA9B RID: 55963 RVA: 0x0055C5B4 File Offset: 0x0055A7B4
		internal object[] EntityRow
		{
			get
			{
				if (this.m_entityRow == null)
				{
					this.InitializeEntityRowAndColumnMap();
				}
				return this.m_entityRow;
			}
		}

		// Token: 0x17004355 RID: 17237
		// (get) Token: 0x0600DA9C RID: 55964 RVA: 0x0055C5CA File Offset: 0x0055A7CA
		internal IEntityInstance EntityInstance
		{
			get
			{
				return this.m_entityInstance;
			}
		}

		// Token: 0x17004356 RID: 17238
		// (get) Token: 0x0600DA9D RID: 55965 RVA: 0x0055C5D2 File Offset: 0x0055A7D2
		internal Dictionary<string, int> ColumnMap
		{
			get
			{
				if (this.m_columnMap == null)
				{
					this.InitializeEntityRowAndColumnMap();
				}
				return this.m_columnMap;
			}
		}

		// Token: 0x17004357 RID: 17239
		// (get) Token: 0x0600DA9E RID: 55966 RVA: 0x0055C5E8 File Offset: 0x0055A7E8
		// (set) Token: 0x0600DA9F RID: 55967 RVA: 0x0055C5F0 File Offset: 0x0055A7F0
		internal bool? BdcEntityInstanceInitializationFailed { get; private set; }

		// Token: 0x0600DAA0 RID: 55968 RVA: 0x0055C5FC File Offset: 0x0055A7FC
		private void InitializeEntityRowAndColumnMap()
		{
			if (!string.IsNullOrEmpty(this.m_bdcid))
			{
				SPListDataSource dataSource = this.ParentList.DataSource;
				IEntityInstance entityInstance = null;
				try
				{
					entityInstance = SPExternalList.GetEntityInstanceUsingBdcIdentity(dataSource, this.m_bdcid);
				}
				catch (CannotConnectException)
				{
					this.BdcEntityInstanceInitializationFailed = new bool?(true);
					throw;
				}
				this.InitializeEntityRowAndColumnMapFromEntityInstance(entityInstance);
			}
		}

		// Token: 0x0600DAA1 RID: 55969 RVA: 0x0055C65C File Offset: 0x0055A85C
		private void InitializeEntityRowAndColumnMapFromEntityInstance(IEntityInstance entinst)
		{
			DataTable entityAsFormattedDataTable = entinst.EntityAsFormattedDataTable;
			DataRow dataRow = entityAsFormattedDataTable.Rows[0];
			this.m_entityRow = dataRow.ItemArray;
			this.m_columnMap = new Dictionary<string, int>(entityAsFormattedDataTable.Columns.Count);
			for (int i = 0; i < entityAsFormattedDataTable.Columns.Count; i++)
			{
				string text = SPExternalList.ComputeSPFieldNameFromBdcFieldName(this.ParentList.ParentWeb, entityAsFormattedDataTable.Columns[i].ColumnName);
				this.m_columnMap[text] = i;
			}
			this.m_entityInstance = entinst;
		}

		// Token: 0x0600DAA2 RID: 55970 RVA: 0x0055C6EC File Offset: 0x0055A8EC
		internal void AddIconAndOverlay(string progid, string fileType, string overlayUrl)
		{
			if (this.HasExternalDataSource)
			{
				SPExternalList.ThrowNotSupportedExceptionForProperty("IconOverlay", false, base.GetType());
			}
			string text = (string.IsNullOrEmpty(overlayUrl) ? null : string.Concat(new string[] { progid, "|", fileType, "|", overlayUrl }));
			if (this.EnsureIconOverlayField())
			{
				this[SPListItem.g_guidIconOverride] = text;
			}
		}

		// Token: 0x0600DAA3 RID: 55971 RVA: 0x0055C814 File Offset: 0x0055AA14
		private bool EnsureIconOverlayField()
		{
			SPField fieldById = this.ParentList.Fields.GetFieldById(SPListItem.g_guidIconOverride, false);
			bool canEnsure = true;
			if (fieldById == null)
			{
				canEnsure = this.Web.DoesUserHavePermissions(SPBasePermissions.EditListItems);
				bool flag = this.Web.DoesUserHavePermissions(SPBasePermissions.ManageLists);
				if (canEnsure)
				{
					if (flag)
					{
						canEnsure = SPListItem.AddOverlayField(this.ParentList);
					}
					else
					{
						Guid siteId = this.Web.Site.ID;
						Guid webId = this.Web.ID;
						string listServerRelativeUrl = this.ParentList.RootFolder.ServerRelativeUrl;
						SPSecurity.RunWithElevatedPrivileges(delegate
						{
							using (SPSite spsite = new SPSite(siteId))
							{
								using (SPWeb spweb = spsite.OpenWeb(webId))
								{
									bool allowUnsafeUpdates = spweb.AllowUnsafeUpdates;
									try
									{
										spweb.AllowUnsafeUpdates = true;
										SPList list = spweb.GetList(listServerRelativeUrl);
										canEnsure = SPListItem.AddOverlayField(list);
									}
									finally
									{
										spweb.AllowUnsafeUpdates = allowUnsafeUpdates;
									}
								}
							}
							canEnsure = false;
						});
					}
				}
			}
			return canEnsure;
		}

		// Token: 0x0600DAA4 RID: 55972 RVA: 0x0055C8F0 File Offset: 0x0055AAF0
		private static bool AddOverlayField(SPList parentList)
		{
			bool flag = parentList.Fields.Contains(SPListItem.g_guidIconOverride);
			if (!flag)
			{
				SPWeb parentWeb = parentList.ParentWeb;
				ULS.SendTraceTag(1664251765U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Verbose, "Adding IconOverlay field since list {0} in site {1} does not already have it", new object[] { parentList.Title, parentWeb.Url });
				SPField fieldById = parentWeb.AvailableFields.GetFieldById(SPListItem.g_guidIconOverride, false);
				if (fieldById != null)
				{
					string text = parentList.Fields.Add(fieldById);
					ULS.SendTraceTag(1664251766U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Verbose, "Added IconOverlay field {0} to list {1}", new object[] { text, parentList.Title });
					flag = true;
				}
				else
				{
					ULS.SendTraceTag(1664251768U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Unexpected, "Icon overlay field {0} was not provisioned for site {1}", new object[] { "IconOverlay", parentWeb.Url });
				}
			}
			return flag;
		}

		// Token: 0x17004358 RID: 17240
		// (get) Token: 0x0600DAA5 RID: 55973 RVA: 0x0055C9D8 File Offset: 0x0055ABD8
		private Guid ItemGuid
		{
			get
			{
				if (this.m_ItemGuid == Guid.Empty)
				{
					string text = (string)this.GetValue("GUID", false);
					if (!string.IsNullOrEmpty(text))
					{
						this.m_ItemGuid = new Guid(text);
					}
					else if (this.m_bNewItem)
					{
						this.m_ItemGuid = Guid.NewGuid();
						this["GUID"] = this.m_ItemGuid;
					}
				}
				return this.m_ItemGuid;
			}
		}

		// Token: 0x0600DAA6 RID: 55974 RVA: 0x0055CA50 File Offset: 0x0055AC50
		internal int GetColumnNumber(string groupName, bool bThrowException)
		{
			if (!this.HasExternalDataSource)
			{
				return this.ListItems.GetColumnNumber(groupName, bThrowException);
			}
			if (string.IsNullOrEmpty(this.m_bdcid))
			{
				return this.ListItems.GetColumnNumber(groupName, bThrowException);
			}
			if (this.ColumnMap.ContainsKey(groupName))
			{
				return this.ColumnMap[groupName];
			}
			if (bThrowException)
			{
				throw new ArgumentException();
			}
			return -1;
		}

		// Token: 0x0600DAA7 RID: 55975 RVA: 0x0055CAB4 File Offset: 0x0055ACB4
		internal object GetFieldValue(string fieldName)
		{
			SPField fieldByInternalName = this.Fields.GetFieldByInternalName(fieldName, false);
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
					else if (fieldByInternalName.Type != SPFieldType.Text && fieldByInternalName.Type != SPFieldType.Note && !SPListItem.IsLookupToDocsField(fieldByInternalName.InternalName))
					{
						object fieldValue = fieldByInternalName.GetFieldValue((string)obj);
						obj = fieldValue;
					}
				}
				catch (Exception)
				{
				}
			}
			if (fieldByInternalName.Type == SPFieldType.DateTime && obj is DateTime && this.ListItems.QueryInternal != null && this.ListItems.QueryInternal.DatesInUtc)
			{
				obj = DateTime.SpecifyKind((DateTime)obj, DateTimeKind.Utc);
			}
			return obj;
		}

		// Token: 0x0600DAA8 RID: 55976 RVA: 0x0055CB8C File Offset: 0x0055AD8C
		internal object GetFieldValue_Client(string fieldName)
		{
			SPField fieldByInternalName = this.Fields.GetFieldByInternalName(fieldName);
			object obj = this[fieldName];
			string text = obj as string;
			SPListItemCollection listItems = this.ListItems;
			return SPListItem.FormatFieldValue(fieldByInternalName, ref obj, text, listItems);
		}

		// Token: 0x0600DAA9 RID: 55977 RVA: 0x0055CBC8 File Offset: 0x0055ADC8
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
					else if (field.Type != SPFieldType.Text && field.Type != SPFieldType.Note && !SPListItem.IsLookupToDocsField(field.InternalName))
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
			object obj2 = obj;
			if (obj is DateTime)
			{
				if (listItems.QueryInternal != null && listItems.QueryInternal.DatesInUtc)
				{
					return DateTime.SpecifyKind((DateTime)obj, DateTimeKind.Utc);
				}
				return obj;
			}
			else
			{
				SPFieldType type = field.Type;
				if (type == SPFieldType.Calculated)
				{
					return SPListItem.GetCalculatedFieldValue_Client(obj);
				}
				SPFieldMultiChoiceValue spfieldMultiChoiceValue = obj as SPFieldMultiChoiceValue;
				if (spfieldMultiChoiceValue != null)
				{
					return SPListItem.MultiChoiceValueToStringArray(spfieldMultiChoiceValue);
				}
				SPFieldRatingScaleValue spfieldRatingScaleValue = obj as SPFieldRatingScaleValue;
				if (spfieldRatingScaleValue != null)
				{
					return SPListItem.RatingScaleValueToRatingScaleQuestionAnswers(spfieldRatingScaleValue);
				}
				SPFieldLookupValueCollection spfieldLookupValueCollection = obj as SPFieldLookupValueCollection;
				if (spfieldLookupValueCollection != null)
				{
					return spfieldLookupValueCollection.ToArray();
				}
				SPFieldUserValueCollection spfieldUserValueCollection = obj as SPFieldUserValueCollection;
				if (spfieldUserValueCollection != null)
				{
					return spfieldUserValueCollection.ToArray();
				}
				return obj2;
			}
		}

		// Token: 0x0600DAAA RID: 55978 RVA: 0x0055CD04 File Offset: 0x0055AF04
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
					if (text2 == "INT" || text2 == "I4" || text2 == "I2" || text2 == "UI1")
					{
						obj = Convert.ToInt32(text, CultureInfo.InvariantCulture);
					}
					else if (text2 == "DATETIME")
					{
						obj = Convert.ToDateTime(text, DateTimeFormatInfo.InvariantInfo);
					}
					else if (text2 == "BOOLEAN")
					{
						obj = Convert.ToBoolean(text, CultureInfo.InvariantCulture);
					}
					else if (text2 == "FLOAT")
					{
						obj = Convert.ToDouble(text, CultureInfo.InvariantCulture);
					}
					else if (text2 == "STRING")
					{
						obj = text;
					}
					else if (text2 == "ERROR")
					{
						obj = new SPFieldCalculatedErrorValue
						{
							ErrorMessage = text
						};
					}
					return obj;
				}
				catch (FormatException)
				{
					return obj;
				}
				catch (OverflowException)
				{
					return obj;
				}
			}
			obj = value;
			return obj;
		}

		// Token: 0x0600DAAB RID: 55979 RVA: 0x0055CE54 File Offset: 0x0055B054
		private static string[] MultiChoiceValueToStringArray(SPFieldMultiChoiceValue multiChoiceValue)
		{
			string[] array = new string[multiChoiceValue.Count];
			for (int i = 0; i < multiChoiceValue.Count; i++)
			{
				array[i] = multiChoiceValue[i];
			}
			return array;
		}

		// Token: 0x0600DAAC RID: 55980 RVA: 0x0055CE8C File Offset: 0x0055B08C
		private static SPFieldRatingScaleQuestionAnswer[] RatingScaleValueToRatingScaleQuestionAnswers(SPFieldRatingScaleValue ratingScaleValue)
		{
			SPFieldRatingScaleQuestionAnswer[] array = new SPFieldRatingScaleQuestionAnswer[ratingScaleValue.Count];
			for (int i = 0; i < ratingScaleValue.Count; i++)
			{
				string text = ratingScaleValue[i];
				SPFieldRatingScaleQuestionAnswer spfieldRatingScaleQuestionAnswer;
				if (string.IsNullOrEmpty(text))
				{
					spfieldRatingScaleQuestionAnswer = null;
				}
				else
				{
					spfieldRatingScaleQuestionAnswer = new SPFieldRatingScaleQuestionAnswer();
					int num = text.IndexOf(";#", StringComparison.Ordinal);
					if (num > 0 && num < text.Length - 1)
					{
						spfieldRatingScaleQuestionAnswer.Question = text.Substring(0, num);
						int num2;
						if (int.TryParse(text.Substring(num + ";#".Length), NumberStyles.Integer, CultureInfo.InvariantCulture, out num2))
						{
							spfieldRatingScaleQuestionAnswer.Answer = num2;
						}
					}
					else
					{
						spfieldRatingScaleQuestionAnswer.Question = text;
					}
				}
				array[i] = spfieldRatingScaleQuestionAnswer;
			}
			return array;
		}

		// Token: 0x0600DAAD RID: 55981 RVA: 0x0055CF3C File Offset: 0x0055B13C
		[ClientCallableExceptionConstraint(FixedId = "2", ErrorCode = -2130575155, Condition = "A field is required and the value is null or empty. fieldName is '_CopySource' '_HasCopyDestinations' or 'ID'. fieldName is 'Attachments'. The value is not parsing to the field type. Invalid value for the field", ErrorType = typeof(SPFieldValueException))]
		[ClientCallableMethod(Name = "SetFieldValue", SetExpandoFieldValueIndexer = true)]
		internal void SetFieldValue_Client(string fieldName, object value)
		{
			this.SetFieldValueFromClientCore(fieldName, value, true, false);
		}

		// Token: 0x0600DAAE RID: 55982 RVA: 0x0055CF48 File Offset: 0x0055B148
		private void SetFieldValueFromClientCore(string fieldName, object value, bool csomRestIsCsom, bool enforceDataValidation)
		{
			SPField fieldByInternalName = this.Fields.GetFieldByInternalName(fieldName);
			try
			{
				object obj = value;
				if (value is DateTime)
				{
					DateTime dateTime = (DateTime)value;
					if (this.ListItems.QueryInternal.DatesInUtc)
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
					obj = dateTime;
				}
				else if (value != null)
				{
					SPFieldType type = fieldByInternalName.Type;
					if (type != SPFieldType.Lookup)
					{
						switch (type)
						{
						case SPFieldType.MultiChoice:
						{
							Array array = value as Array;
							if (array != null)
							{
								SPFieldMultiChoiceValue spfieldMultiChoiceValue = new SPFieldMultiChoiceValue();
								for (int i = 0; i < array.Length; i++)
								{
									spfieldMultiChoiceValue.Add(array.GetValue(i) as string);
								}
								obj = spfieldMultiChoiceValue;
							}
							break;
						}
						case SPFieldType.GridChoice:
						{
							Array array2 = value as Array;
							if (array2 != null)
							{
								SPFieldRatingScaleValue spfieldRatingScaleValue = new SPFieldRatingScaleValue();
								for (int j = 0; j < array2.Length; j++)
								{
									SPFieldRatingScaleQuestionAnswer spfieldRatingScaleQuestionAnswer = array2.GetValue(j) as SPFieldRatingScaleQuestionAnswer;
									if (spfieldRatingScaleQuestionAnswer != null)
									{
										spfieldRatingScaleValue.Add(spfieldRatingScaleQuestionAnswer.Question, spfieldRatingScaleQuestionAnswer.Answer);
									}
								}
								obj = spfieldRatingScaleValue;
							}
							break;
						}
						default:
							if (type == SPFieldType.User)
							{
								if (csomRestIsCsom)
								{
									this.m_bCSOMSetField = true;
									Array array3 = value as Array;
									if (array3 != null)
									{
										SPFieldUserValueCollection spfieldUserValueCollection = new SPFieldUserValueCollection();
										for (int k = 0; k < array3.Length; k++)
										{
											spfieldUserValueCollection.Add(array3.GetValue(k) as SPFieldUserValue);
										}
										obj = spfieldUserValueCollection;
									}
								}
								else
								{
									int[] array4 = value as int[];
									if (array4 != null)
									{
										bool flag = DarkDeploymentUtility.IsFeatureEnabled(ExpFeatureId.CsomRestMultiValuedUpdate, null, null);
										SPFieldUserValueCollection spfieldUserValueCollection2 = new SPFieldUserValueCollection();
										for (int l = 0; l < array4.Length; l++)
										{
											spfieldUserValueCollection2.Add(new SPFieldUserValue(this.Web, array4[l], flag ? array4[l].ToString(CultureInfo.InvariantCulture) : string.Empty));
										}
										obj = spfieldUserValueCollection2;
									}
									if (!SPListItemEntityMetadata.IsUserFieldStringIdPropertyKillSwitchActivated())
									{
										string[] array5 = value as string[];
										if (array5 != null)
										{
											SPFieldUserValueCollection spfieldUserValueCollection3 = new SPFieldUserValueCollection();
											for (int m = 0; m < array5.Length; m++)
											{
												spfieldUserValueCollection3.Add(new SPFieldUserValue(this.Web, array5[m]));
											}
											obj = spfieldUserValueCollection3;
										}
									}
								}
							}
							break;
						}
					}
					else if (csomRestIsCsom)
					{
						Array array6 = value as Array;
						if (array6 != null)
						{
							SPFieldLookupValueCollection spfieldLookupValueCollection = new SPFieldLookupValueCollection();
							for (int n = 0; n < array6.Length; n++)
							{
								spfieldLookupValueCollection.Add(array6.GetValue(n) as SPFieldLookupValue);
							}
							obj = spfieldLookupValueCollection;
						}
					}
					else
					{
						int[] array7 = value as int[];
						if (array7 != null)
						{
							bool flag2 = DarkDeploymentUtility.IsFeatureEnabled(ExpFeatureId.CsomRestMultiValuedUpdate, null, null);
							SPFieldLookupValueCollection spfieldLookupValueCollection2 = new SPFieldLookupValueCollection();
							for (int num = 0; num < array7.Length; num++)
							{
								spfieldLookupValueCollection2.Add(new SPFieldLookupValue(array7[num], flag2 ? array7[num].ToString(CultureInfo.InvariantCulture) : string.Empty));
							}
							obj = spfieldLookupValueCollection2;
						}
					}
				}
				if (!csomRestIsCsom && enforceDataValidation)
				{
					this[fieldName] = fieldByInternalName.ValidateAndParseValue(this, fieldByInternalName.GetFieldValueAsText(obj));
				}
				else
				{
					this[fieldName] = obj;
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

		// Token: 0x0600DAAF RID: 55983 RVA: 0x0055D340 File Offset: 0x0055B540
		[ClientCallableMethod(Name = "ParseAndSetFieldValue", SetExpandoFieldValue = true)]
		[ClientCallableExceptionConstraint(FixedId = "2", ErrorCode = -2130575155, Condition = "A field is required and the value is null or empty. fieldName is '_CopySource' '_HasCopyDestinations' or 'ID'. fieldName is 'Attachments'. The value is not parsing to the field type. Invalid value for the field", ErrorType = typeof(SPFieldValueException))]
		internal void ParseAndSetFieldValue_Client(string fieldName, string value)
		{
			SPField fieldByInternalName = this.Fields.GetFieldByInternalName(fieldName);
			try
			{
				fieldByInternalName.ParseAndSetValue(this, value);
			}
			catch (Exception ex)
			{
				throw new SPFieldValueException(this, fieldByInternalName, ex.Message, ex);
			}
		}

		// Token: 0x0600DAB0 RID: 55984 RVA: 0x0055D384 File Offset: 0x0055B584
		[SuppressPoundPercentUnsafeRef(new string[] { "84b03d49-433e-4675-8c81-45bd5395adc9" })]
		[ClientCallableMethod(Name = "ValidateUpdateListItem")]
		[ClientCallableExceptionConstraint(FixedId = "1", Condition = "A column with the specified internal name does not exist.", ErrorType = typeof(ArgumentException))]
		internal List<SPListItemFormUpdateValue> ValidateUpdateListItem_Client([ClientCallableConstraint(Type = ClientCallableConstraintType.NotNull)] List<SPListItemFormUpdateValue> formValues, bool bNewDocumentUpdate, string checkInComment)
		{
			if (formValues == null)
			{
				throw new ArgumentNullException("formValues");
			}
			bool flag = false;
			if (!SPKillSwitch.IsActivated(SPListItem.CloneFormValuesKillSwitchId, "9/06/2017", "Clone form values in ValidateUpdateListItem method"))
			{
				List<SPListItemFormUpdateValue> list = new List<SPListItemFormUpdateValue>();
				foreach (SPListItemFormUpdateValue splistItemFormUpdateValue in formValues)
				{
					SPListItemFormUpdateValue splistItemFormUpdateValue2 = splistItemFormUpdateValue.Clone() as SPListItemFormUpdateValue;
					splistItemFormUpdateValue2.ItemId = this.ID;
					list.Add(splistItemFormUpdateValue2);
				}
				formValues = list;
			}
			foreach (SPListItemFormUpdateValue splistItemFormUpdateValue3 in formValues)
			{
				SPField fieldByInternalName = this.Fields.GetFieldByInternalName(splistItemFormUpdateValue3.FieldName);
				try
				{
					fieldByInternalName.ValidateParseAndSetValue(this, splistItemFormUpdateValue3.FieldValue);
				}
				catch (Exception ex)
				{
					splistItemFormUpdateValue3.ErrorMessage = ex.Message;
					flag = (splistItemFormUpdateValue3.HasException = true);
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
							using (SPAuditLog.SuppressActivityLoggingScope.CreateTargetedSuppression(this.File.FullUrl))
							{
								this.Update();
							}
							this.File.CheckIn(checkInComment);
						}
						else
						{
							this.UpdateOverwriteVersion();
						}
					}
					else
					{
						this.Update();
					}
				}
			}
			catch (SPListDataValidationException ex2)
			{
				if (ex2.ItemFailure != null)
				{
					throw new SPFieldValidationException(ex2.ItemFailure.Message);
				}
				foreach (SPListDataValidationException.SPFailure spfailure in ex2.FieldFailures)
				{
					string name = spfailure.Name;
					foreach (SPListItemFormUpdateValue splistItemFormUpdateValue4 in formValues)
					{
						if (string.Equals(name, splistItemFormUpdateValue4.FieldName, StringComparison.OrdinalIgnoreCase))
						{
							splistItemFormUpdateValue4.HasException = true;
							splistItemFormUpdateValue4.ErrorMessage = spfailure.Message;
						}
					}
				}
			}
			catch (SPDuplicateValuesFoundException ex3)
			{
				foreach (Guid guid in ex3.UniqueFieldsWithDuplicateValues)
				{
					SPField fieldById = this.Fields.GetFieldById(guid, false);
					if (fieldById != null)
					{
						string internalName = fieldById.InternalName;
						foreach (SPListItemFormUpdateValue splistItemFormUpdateValue5 in formValues)
						{
							if (string.Equals(internalName, splistItemFormUpdateValue5.FieldName, StringComparison.OrdinalIgnoreCase))
							{
								splistItemFormUpdateValue5.HasException = true;
								splistItemFormUpdateValue5.ErrorMessage = SPResource.GetString("HasDuplicatesFormErrorMessage", new object[0]);
							}
						}
					}
				}
			}
			return formValues;
		}

		// Token: 0x17004359 RID: 17241
		// (get) Token: 0x0600DAB1 RID: 55985 RVA: 0x0055D6B4 File Offset: 0x0055B8B4
		internal string[] FieldNames
		{
			get
			{
				List<string> list = new List<string>();
				if (this.m_Items.HasExternalDataSource)
				{
					using (IEnumerator enumerator = this.Fields.GetEnumerator())
					{
						while (enumerator.MoveNext())
						{
							object obj = enumerator.Current;
							SPField spfield = (SPField)obj;
							if (spfield.Type != SPFieldType.PageSeparator && spfield.Type != SPFieldType.Computed && (this.m_Items.m_dictColumnsUsed == null || this.m_Items.m_dictColumnsUsed.Count <= 0 || this.m_Items.m_dictColumnsUsed.ContainsKey(spfield.InternalName)))
							{
								list.Add(spfield.InternalName);
							}
						}
						goto IL_0113;
					}
				}
				foreach (string text in this.m_Items.QueryFieldNames)
				{
					SPField fieldByInternalName = this.Fields.GetFieldByInternalName(text);
					if (fieldByInternalName.Type != SPFieldType.PageSeparator && fieldByInternalName.Type != SPFieldType.Computed)
					{
						list.Add(fieldByInternalName.InternalName);
					}
				}
				IL_0113:
				return list.ToArray();
			}
		}

		// Token: 0x0600DAB2 RID: 55986 RVA: 0x0055D7F8 File Offset: 0x0055B9F8
		private void EnsureRecurrenceID()
		{
			if (this.m_recurID == null && !this.m_bRecurIDSet && !this.HasExternalDataSource)
			{
				this.EnsureFieldCollection();
				SPField field = this.m_Fields.GetField("ID");
				SPField fieldByInternalName = this.m_Fields.GetFieldByInternalName("fRecurrence", false);
				object value = this.GetValue(field, -1, true);
				string text = Convert.ToString(value, CultureInfo.InvariantCulture);
				this.m_recurID = text.Replace(";#", ".");
				this.m_isInstanceId = SPUtility.IsInstanceID(this.m_recurID);
				if (!this.m_isInstanceId)
				{
					this.m_isExceptionId = SPUtility.IsExceptionID(this.m_recurID);
					this.m_isDelExceptionId = SPUtility.IsDeletedExceptionID(this.m_recurID);
				}
				if (!this.m_isInstanceId && !this.m_isExceptionId && !this.m_isDelExceptionId && !string.IsNullOrEmpty(this.m_recurID) && fieldByInternalName != null)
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
								this.m_recurID = string.Format(CultureInfo.InvariantCulture, (num2 == 3) ? "{0}.2.{1}" : "{0}.1.{1}", new object[] { this.m_recurID, num });
								if (num2 == 3)
								{
									this.m_isDelExceptionId = true;
								}
								else
								{
									this.m_isExceptionId = true;
								}
							}
						}
					}
					catch
					{
						this.m_recurID = null;
					}
				}
				this.m_bRecurIDSet = true;
			}
		}

		// Token: 0x1700435A RID: 17242
		// (get) Token: 0x0600DAB3 RID: 55987 RVA: 0x0055D9DC File Offset: 0x0055BBDC
		internal bool IsInstanceId
		{
			get
			{
				this.EnsureRecurrenceID();
				return this.m_isInstanceId;
			}
		}

		// Token: 0x1700435B RID: 17243
		// (get) Token: 0x0600DAB4 RID: 55988 RVA: 0x0055D9EA File Offset: 0x0055BBEA
		internal bool IsExceptionId
		{
			get
			{
				this.EnsureRecurrenceID();
				return this.m_isExceptionId;
			}
		}

		// Token: 0x1700435C RID: 17244
		// (get) Token: 0x0600DAB5 RID: 55989 RVA: 0x0055D9F8 File Offset: 0x0055BBF8
		internal bool IsDeletedExceptionId
		{
			get
			{
				this.EnsureRecurrenceID();
				return this.m_isDelExceptionId;
			}
		}

		// Token: 0x1700435D RID: 17245
		// (get) Token: 0x0600DAB6 RID: 55990 RVA: 0x0055DA06 File Offset: 0x0055BC06
		public string RecurrenceID
		{
			get
			{
				this.EnsureRecurrenceID();
				return this.m_recurID;
			}
		}

		// Token: 0x1700435E RID: 17246
		// (get) Token: 0x0600DAB7 RID: 55991 RVA: 0x0055DA14 File Offset: 0x0055BC14
		public SPWeb Web
		{
			get
			{
				return this.m_Items.List.Lists.Web;
			}
		}

		// Token: 0x1700435F RID: 17247
		// (get) Token: 0x0600DAB8 RID: 55992 RVA: 0x0055DA2B File Offset: 0x0055BC2B
		// (set) Token: 0x0600DAB9 RID: 55993 RVA: 0x0055DA39 File Offset: 0x0055BC39
		public override SPFieldCollection Fields
		{
			get
			{
				this.EnsureFieldCollection();
				return this.m_Fields;
			}
			set
			{
				throw new SPException(SPResource.GetString("BadSetFieldCollection", new object[0]));
			}
		}

		// Token: 0x17004360 RID: 17248
		// (get) Token: 0x0600DABA RID: 55994 RVA: 0x0055DA50 File Offset: 0x0055BC50
		public string Xml
		{
			get
			{
				XmlHelperFlags xmlHelperFlags = XmlHelperFlags.AllowRichText;
				string text;
				using (SPChunkedStringBuffer xmlInternal = this.GetXmlInternal(xmlHelperFlags))
				{
					text = ((xmlInternal != null) ? xmlInternal.ToString() : null);
				}
				return text;
			}
		}

		// Token: 0x0600DABB RID: 55995 RVA: 0x0055DA94 File Offset: 0x0055BC94
		internal SPChunkedStringBuffer GetXmlInternal(XmlHelperFlags flags)
		{
			if (-1 == this.m_iIndex || this.HasExternalDataSource)
			{
				return null;
			}
			SPChunkedStringBuffer spchunkedStringBuffer = new SPChunkedStringBuffer();
			flags |= XmlHelperFlags.AddNameSpace | XmlHelperFlags.AddServerRedir;
			this.m_Items.XmlHelper(ref spchunkedStringBuffer, this.m_iIndex, null, flags);
			return spchunkedStringBuffer;
		}

		// Token: 0x0600DABC RID: 55996 RVA: 0x0055DAD5 File Offset: 0x0055BCD5
		internal string GetAttachmentDetails()
		{
			return this.m_Items.GetAttachmentDetails(this.m_iIndex);
		}

		// Token: 0x17004361 RID: 17249
		// (get) Token: 0x0600DABD RID: 55997 RVA: 0x0055DAE8 File Offset: 0x0055BCE8
		public SPModerationInformation ModerationInformation
		{
			get
			{
				if (!this.ParentList.EnableModeration)
				{
					return null;
				}
				return new SPModerationInformation(this);
			}
		}

		// Token: 0x17004362 RID: 17250
		public override object this[int index]
		{
			get
			{
				return this.GetValue(this.m_Items.GetFieldObjectForColumnNumber(index), index, false);
			}
			set
			{
				SPField fieldObjectForColumnNumber = this.m_Items.GetFieldObjectForColumnNumber(index);
				this.SetValue(fieldObjectForColumnNumber.InternalName, value, fieldObjectForColumnNumber, true);
			}
		}

		// Token: 0x0600DAC0 RID: 56000 RVA: 0x0055DB41 File Offset: 0x0055BD41
		[SuppressPoundPercentUnsafeRef(new string[] { "bf217e6e-5f10-48d3-8027-d90262c941c3" })]
		private void EnsureLinkCollectionPair()
		{
			if (this.m_lcp == null)
			{
				this.m_lcp = new SPLinkCollectionPair(this.Web, this.Url);
			}
		}

		// Token: 0x17004363 RID: 17251
		// (get) Token: 0x0600DAC1 RID: 56001 RVA: 0x0055DB62 File Offset: 0x0055BD62
		public SPLinkCollection ForwardLinks
		{
			get
			{
				this.EnsureLinkCollectionPair();
				return this.m_lcp.ForwardLinks;
			}
		}

		// Token: 0x17004364 RID: 17252
		// (get) Token: 0x0600DAC2 RID: 56002 RVA: 0x0055DB75 File Offset: 0x0055BD75
		public SPLinkCollection BackwardLinks
		{
			get
			{
				this.EnsureLinkCollectionPair();
				return this.m_lcp.BackwardLinks;
			}
		}

		// Token: 0x0600DAC3 RID: 56003 RVA: 0x0055DB88 File Offset: 0x0055BD88
		[PoundPercentUnsafe(ID = "97811221-1ea4-4f5e-8e5b-9c456226743b", AlternateNotImplemented = true)]
		public void ReplaceLink(string oldUrl, string newUrl)
		{
			this.Web.Request.PatchUrl(this.Web.Url, this.Url, oldUrl, newUrl, 0);
			this.DirtyItem();
		}

		// Token: 0x0600DAC4 RID: 56004 RVA: 0x0055DBB4 File Offset: 0x0055BDB4
		[PoundPercentUnsafe(ID = "7d867b81-ea00-4c1b-b60b-a0c6eacb2094", AlternateNotImplemented = true)]
		internal void ReplaceLinkPrefix(string oldUrl, string newUrl)
		{
			this.Web.Request.PatchUrl(this.Web.Url, this.Url, oldUrl, newUrl, 1);
			this.DirtyItem();
		}

		// Token: 0x17004365 RID: 17253
		// (get) Token: 0x0600DAC5 RID: 56005 RVA: 0x0055DBE0 File Offset: 0x0055BDE0
		internal bool HasExternalDataSource
		{
			get
			{
				bool flag = false;
				if (this.ParentList != null && this.ParentList.HasExternalDataSource)
				{
					flag = true;
				}
				return flag;
			}
		}

		// Token: 0x17004366 RID: 17254
		public override object this[string fieldName]
		{
			get
			{
				return this.GetValue(fieldName);
			}
			set
			{
				this.SetValue(fieldName, value, !this.HasExternalDataSource);
			}
		}

		// Token: 0x17004367 RID: 17255
		// (get) Token: 0x0600DAC8 RID: 56008 RVA: 0x0055DC23 File Offset: 0x0055BE23
		[ClientCallable(Name = "FieldValuesAsHtml")]
		[ClientCallableConstraint(Type = ClientCallableConstraintType.NotNull)]
		internal SPFieldStringValues FieldValuesAsHtml_Client
		{
			get
			{
				if (this.m_fieldValuesAsHtml == null)
				{
					this.m_fieldValuesAsHtml = new SPFieldStringValues(this, SPFieldValuesType.FieldValueAsHtml);
				}
				return this.m_fieldValuesAsHtml;
			}
		}

		// Token: 0x17004368 RID: 17256
		// (get) Token: 0x0600DAC9 RID: 56009 RVA: 0x0055DC40 File Offset: 0x0055BE40
		[ClientCallableConstraint(Type = ClientCallableConstraintType.NotNull)]
		[ClientCallable(Name = "FieldValuesAsText")]
		internal SPFieldStringValues FieldValuesAsText_Client
		{
			get
			{
				if (this.m_fieldValuesAsText == null)
				{
					this.m_fieldValuesAsText = new SPFieldStringValues(this, SPFieldValuesType.FieldValueAsText);
				}
				return this.m_fieldValuesAsText;
			}
		}

		// Token: 0x17004369 RID: 17257
		// (get) Token: 0x0600DACA RID: 56010 RVA: 0x0055DC5D File Offset: 0x0055BE5D
		[ClientCallable(Name = "FieldValuesForEdit")]
		[ClientCallableConstraint(Type = ClientCallableConstraintType.NotNull)]
		internal SPFieldStringValues FieldValuesForEdit_Client
		{
			get
			{
				if (this.m_fieldValuesForEdit == null)
				{
					this.m_fieldValuesForEdit = new SPFieldStringValues(this, SPFieldValuesType.FieldValueForEdit);
				}
				return this.m_fieldValuesForEdit;
			}
		}

		// Token: 0x0600DACB RID: 56011 RVA: 0x0055DC7C File Offset: 0x0055BE7C
		public string GetFormattedValue(string fieldName)
		{
			SPField field = this.Fields.GetField(fieldName);
			if (field == null)
			{
				return null;
			}
			return field.GetFieldValueAsHtml(this[fieldName]);
		}

		// Token: 0x1700436A RID: 17258
		public object this[Guid fieldId]
		{
			get
			{
				SPField spfield = this.Fields[fieldId];
				if (spfield == null)
				{
					throw new ArgumentException();
				}
				return this.GetValue(spfield, -1, false);
			}
			set
			{
				SPField spfield = this.Fields[fieldId];
				if (spfield == null)
				{
					throw new ArgumentException();
				}
				this.SetValue(null, value, spfield, true);
			}
		}

		// Token: 0x1700436B RID: 17259
		// (get) Token: 0x0600DACE RID: 56014 RVA: 0x0055DD04 File Offset: 0x0055BF04
		public SPAttachmentCollection Attachments
		{
			get
			{
				if (this.m_Attachments != null)
				{
					return this.m_Attachments;
				}
				string text = null;
				object[,] array = null;
				uint num = 0U;
				bool flag = false;
				if (!this.HasExternalDataSource && this.ID != 0)
				{
					object value = this.GetValue("Attachments");
					if (value != null)
					{
						flag = value.ToString() != "0";
					}
					SPSecurity.SetListInHttpContext(HttpContext.Current, this.m_Items.List.InternalName);
					SPWeb web = this.Web;
					object obj;
					web.Request.GetAttachmentsInfo(web.Url, this.m_Items.List.InternalName, Convert.ToInt32(this.ID), flag, out text, out num, out obj);
					if (flag)
					{
						array = (object[,])obj;
					}
				}
				this.m_Attachments = new SPAttachmentCollection(this, SPResourcePath.FromDecodedUrlUnsafe(text, false), num, array);
				return this.m_Attachments;
			}
		}

		// Token: 0x1700436C RID: 17260
		// (get) Token: 0x0600DACF RID: 56015 RVA: 0x0055DDDE File Offset: 0x0055BFDE
		[ClientCallable(Name = "AttachmentFiles")]
		internal SPAttachmentCollection_Client Attachments_Client
		{
			get
			{
				if (this.m_Attachments_Client == null)
				{
					this.m_Attachments_Client = new SPAttachmentCollection_Client(this);
				}
				return this.m_Attachments_Client;
			}
		}

		// Token: 0x1700436D RID: 17261
		// (get) Token: 0x0600DAD0 RID: 56016 RVA: 0x0055DDFC File Offset: 0x0055BFFC
		// (set) Token: 0x0600DAD1 RID: 56017 RVA: 0x0055DEA2 File Offset: 0x0055C0A2
		public string Name
		{
			get
			{
				if (this.m_iIndex == -1 || this.m_strNewBaseName != null)
				{
					return SPResourcePath.GetDecodedUrlOrDefault(this.m_strNewBaseName);
				}
				if (this.ListItems.List.BaseType == SPBaseType.DocumentLibrary || this.FileSystemObjectType == SPFileSystemObjectType.Folder)
				{
					return (string)this.GetValue("FileLeafRef");
				}
				object value = this.GetValue("ContentTypeId", false);
				if (value != null && ((SPContentTypeId)value).IsChildOf(SPBuiltInContentTypeId.Link))
				{
					SPFieldUrlValue spfieldUrlValue = new SPFieldUrlValue((string)this.GetValue("URL", false));
					return spfieldUrlValue.Description;
				}
				return this.Title;
			}
			internal set
			{
				this.m_strNewBaseName = SPResourcePath.FromDecodedUrlUnsafe(value, false);
			}
		}

		// Token: 0x1700436E RID: 17262
		// (get) Token: 0x0600DAD2 RID: 56018 RVA: 0x0055DEB4 File Offset: 0x0055C0B4
		// (set) Token: 0x0600DAD3 RID: 56019 RVA: 0x0055DF1D File Offset: 0x0055C11D
		internal SPResourcePath LeafName
		{
			get
			{
				if (this.m_iIndex == -1 || this.m_strNewBaseName != null)
				{
					return this.m_strNewBaseName;
				}
				if (this.ListItems.List.BaseType == SPBaseType.DocumentLibrary || this.FileSystemObjectType == SPFileSystemObjectType.Folder)
				{
					string text = (string)this.GetValue("FileLeafRef");
					return SPResourcePath.FromDecodedUrl(text);
				}
				throw new InvalidOperationException("LeafName is not applicable");
			}
			set
			{
				this.m_strNewBaseName = value;
			}
		}

		// Token: 0x1700436F RID: 17263
		// (get) Token: 0x0600DAD4 RID: 56020 RVA: 0x0055DF28 File Offset: 0x0055C128
		[ClientCallableProperty(ExcludeFromDefaultRetrieve = true)]
		[ClientCallableConstraint(Type = ClientCallableConstraintType.NotEmpty)]
		[ClientCallableConstraint(Type = ClientCallableConstraintType.NotNull)]
		public string DisplayName
		{
			get
			{
				if (this.HasExternalDataSource)
				{
					return SPResource.GetString("NoTitle", new object[0]);
				}
				if (this.IsNew && !this.IsNewForWorkflow)
				{
					SPContext spcontext = SPContext.Current;
					if (this.ParentList.BaseType == SPBaseType.Survey)
					{
						return SPResource.GetString("ToolBarMenuRespondToSurvey", new object[0]);
					}
					if (spcontext != null && spcontext.FormContext.IsNonDiscussionFolder)
					{
						return SPResource.GetString("ButtonTextNewFolder", new object[0]);
					}
					return SPResource.GetString("NewFormTitleNewItem", new object[0]);
				}
				else
				{
					if ((!this.ParentList.AllowContentTypes && this.ParentList.BaseType == SPBaseType.DocumentLibrary) || (this.ParentList.AllowContentTypes && (this.ContentTypeId.IsNonDiscussionFolder || this.ContentTypeId.IsChildOf(SPBuiltInContentTypeId.Document))))
					{
						string text = (string)this.GetValue("BaseName", false);
						if (!string.IsNullOrEmpty(text))
						{
							return SPHttpUtility.HtmlDecode(text);
						}
					}
					SPField fieldByInternalName = this.Fields.GetFieldByInternalName("Title", false);
					if (fieldByInternalName != null)
					{
						string fieldValueAsText = fieldByInternalName.GetFieldValueAsText(this.GetValue(fieldByInternalName, -1, false));
						if (!string.IsNullOrEmpty(fieldValueAsText))
						{
							return fieldValueAsText;
						}
					}
					if (this.ParentList.AllowContentTypes)
					{
						if (this.ContentTypeId.IsChildOf(SPBuiltInContentTypeId.Link))
						{
							SPFieldUrlValue spfieldUrlValue = new SPFieldUrlValue((string)this.GetValue("URL", false));
							if (!string.IsNullOrEmpty(spfieldUrlValue.Description))
							{
								return spfieldUrlValue.Description;
							}
							if (!string.IsNullOrEmpty(spfieldUrlValue.Url))
							{
								return spfieldUrlValue.Url;
							}
						}
						if (this.ContentTypeId.IsChildOf(SPBuiltInContentTypeId.Message))
						{
							Guid discussionTitleLookup = SPBuiltInFieldId.DiscussionTitleLookup;
							SPField spfield = this.Fields[discussionTitleLookup];
							string fieldValueAsText2 = spfield.GetFieldValueAsText(this.GetValue(spfield, -1, false));
							if (!string.IsNullOrEmpty(fieldValueAsText2))
							{
								return fieldValueAsText2;
							}
						}
					}
					if (this.ParentList.BaseType == SPBaseType.Survey)
					{
						SPContext spcontext2 = SPContext.Current;
						string text2;
						if (spcontext2 != null && spcontext2.FormContext.FormMode == SPControlMode.Edit)
						{
							text2 = SPResource.GetString("ToolBarMenuRespondToSurvey", new object[0]);
						}
						else
						{
							text2 = SPResource.GetString("ViewResponseTitle", new object[] { this.ID.ToString("N0", this.Web.Locale) });
						}
						return text2;
					}
					foreach (object obj in this.Fields)
					{
						SPField spfield2 = (SPField)obj;
						if (spfield2.GetFieldBoolValue("TitleField"))
						{
							string fieldValueAsText3 = spfield2.GetFieldValueAsText(this.GetValue(spfield2, -1, false));
							if (string.IsNullOrEmpty(fieldValueAsText3))
							{
								break;
							}
							if (spfield2 is SPFieldMultiLineText && fieldValueAsText3.Length > 255)
							{
								return fieldValueAsText3.Substring(0, 255);
							}
							return fieldValueAsText3;
						}
					}
					return SPResource.GetString("NoTitle", new object[0]);
				}
			}
		}

		// Token: 0x17004370 RID: 17264
		// (get) Token: 0x0600DAD5 RID: 56021 RVA: 0x0055E23C File Offset: 0x0055C43C
		[ClientCallable]
		public SPFile File
		{
			get
			{
				if (!this.m_fileInit)
				{
					if (this.ListItems.List.BaseType != SPBaseType.DocumentLibrary)
					{
						this.m_file = null;
					}
					else if (this.FileSystemObjectType != SPFileSystemObjectType.File)
					{
						this.m_file = null;
					}
					else
					{
						object value = this.GetValue("FileRef");
						if (value != null)
						{
							this.m_file = this.Web.GetFile(SPResourcePath.FromDecodedUrl(value.ToString()));
						}
					}
					if (this.m_file != null)
					{
						this.m_file.InitializeItem(this);
					}
					this.m_fileInit = true;
				}
				return this.m_file;
			}
		}

		// Token: 0x17004371 RID: 17265
		// (get) Token: 0x0600DAD6 RID: 56022 RVA: 0x0055E2CC File Offset: 0x0055C4CC
		[ClientCallable]
		public SPFolder Folder
		{
			get
			{
				if (!this.m_folderInit)
				{
					if (this.HasExternalDataSource || this.FileSystemObjectType != SPFileSystemObjectType.Folder)
					{
						this.m_folder = null;
					}
					else
					{
						this.m_folder = this.Web.GetFolder(SPResourcePath.FromDecodedUrl(this.GetValue("FileRef").ToString()));
					}
					if (this.m_folder != null)
					{
						this.m_folder.InitializeItem(this);
					}
					this.m_folderInit = true;
				}
				return this.m_folder;
			}
		}

		// Token: 0x17004372 RID: 17266
		// (get) Token: 0x0600DAD7 RID: 56023 RVA: 0x0055E344 File Offset: 0x0055C544
		public Hashtable Properties
		{
			get
			{
				if (this.m_htProperties == null)
				{
					object obj = null;
					if (!this.HasExternalDataSource)
					{
						obj = this.GetValue("MetaInfo");
					}
					string text;
					if (obj == null)
					{
						text = string.Empty;
					}
					else
					{
						text = obj.ToString();
					}
					this.m_PropertyArray = this.m_Items.List.Lists.Web.Request.ParseMetaInfo(text);
					this.m_htProperties = SPUtility.HashtableFromArray(this.m_PropertyArray);
				}
				return this.m_htProperties;
			}
		}

		// Token: 0x17004373 RID: 17267
		// (get) Token: 0x0600DAD8 RID: 56024 RVA: 0x0055E3BE File Offset: 0x0055C5BE
		public bool ServerRedirected
		{
			get
			{
				return this.ServerRedirectedUrl != null;
			}
		}

		// Token: 0x17004374 RID: 17268
		// (get) Token: 0x0600DAD9 RID: 56025 RVA: 0x0055E3CC File Offset: 0x0055C5CC
		[SuppressPoundPercentUnsafeRef(new string[] { "bf217e6e-5f10-48d3-8027-d90262c941c3" })]
		internal string ServerRedirectedUrl
		{
			get
			{
				if (this.ListItems.List.BaseType == SPBaseType.DocumentLibrary)
				{
					string text = (string)this["ProgId"];
					if (!SPMountPointManager.IsFolderMountPoint(this))
					{
						return SPUtility.MapToServerFileRedirect(this.Web, this.Web.GetServerRelativeUrlFromUrl(this.Path, true, false), text, new Guid?(this.UniqueId), false, -1);
					}
					SPMountPointInfo spmountPointInfo;
					if (SPMountPointManager.TryGetMountPointInfo(this, out spmountPointInfo))
					{
						if (spmountPointInfo == null || !(spmountPointInfo.ViewUrl != null))
						{
							return null;
						}
						return spmountPointInfo.ViewUrl.ToString();
					}
				}
				return null;
			}
		}

		// Token: 0x17004375 RID: 17269
		// (get) Token: 0x0600DADA RID: 56026 RVA: 0x0055E45C File Offset: 0x0055C65C
		internal string SharedWithDetails
		{
			get
			{
				if (this.ListItems.List.BaseType == SPBaseType.DocumentLibrary)
				{
					string text = this.GetValue("SharedWithDetails", false) as string;
					if (text != null)
					{
						return text;
					}
				}
				return string.Empty;
			}
		}

		// Token: 0x17004376 RID: 17270
		// (get) Token: 0x0600DADB RID: 56027 RVA: 0x0055E498 File Offset: 0x0055C698
		internal string LastSharedByUser
		{
			get
			{
				if (this.ListItems.List.BaseType == SPBaseType.DocumentLibrary)
				{
					string text = this.GetValue("LastSharedByUser", false) as string;
					if (text != null)
					{
						return text;
					}
				}
				return string.Empty;
			}
		}

		// Token: 0x17004377 RID: 17271
		// (get) Token: 0x0600DADC RID: 56028 RVA: 0x0055E4D4 File Offset: 0x0055C6D4
		internal DateTime LastSharedByTime
		{
			get
			{
				if (this.ListItems.List.BaseType == SPBaseType.DocumentLibrary)
				{
					DateTime? dateTime = new DateTime?((DateTime)this.GetValue("LastSharedByTime", false));
					if (dateTime != null)
					{
						return dateTime.Value;
					}
				}
				return DateTime.MinValue;
			}
		}

		// Token: 0x17004378 RID: 17272
		// (get) Token: 0x0600DADD RID: 56029 RVA: 0x0055E522 File Offset: 0x0055C722
		[PoundPercentUnsafe(Message = "Use property LinkingUri instead", ID = "14f108b4-6a70-42ef-b30e-97111b474133")]
		internal string LinkingUrl
		{
			get
			{
				return this.GetLinkingUrlInternal(false);
			}
		}

		// Token: 0x17004379 RID: 17273
		// (get) Token: 0x0600DADE RID: 56030 RVA: 0x0055E52C File Offset: 0x0055C72C
		internal Uri LinkingUri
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

		// Token: 0x0600DADF RID: 56031 RVA: 0x0055E554 File Offset: 0x0055C754
		[SuppressPoundPercentUnsafeRef(new string[] { "bf217e6e-5f10-48d3-8027-d90262c941c3" })]
		private string GetLinkingUrlInternal(bool encode)
		{
			if (this.ListItems.List.BaseType != SPBaseType.DocumentLibrary)
			{
				return string.Empty;
			}
			string text = (string)this["ProgId"];
			string text2 = (encode ? SPUtility.GetServerFileRedirectForLinking2(this.Web, this.Web.GetServerRelativeUrlFromUrl(this.Path, true, false), text, text, this.UniqueId, false, new DefaultItemOpen?(this.ListItems.List.DefaultItemOpen)) : SPUtility.GetServerFileRedirectForLinking2(this.Web, this.Web.GetServerRelativeUrlFromUrl(this.Url), text, text, this.UniqueId, false));
			if (text2 == null)
			{
				return string.Empty;
			}
			return text2;
		}

		// Token: 0x1700437A RID: 17274
		// (get) Token: 0x0600DAE0 RID: 56032 RVA: 0x0055E600 File Offset: 0x0055C800
		public string ServerRedirectedPreviewUrl
		{
			get
			{
				string text;
				try
				{
					if (this.ListItems.List.BaseType != SPBaseType.DocumentLibrary)
					{
						text = string.Empty;
					}
					else
					{
						SPWOPIAction spwopiaction = SPWOPIAction.ImagePreview;
						if (!SPWOPIHost.IsWOPIEnabled(this.ListItems.List, spwopiaction))
						{
							text = string.Empty;
						}
						else
						{
							text = SPWOPIHost.TryGetFrameUrl(this.Web.Url, SPUrlUtility.CombineUrl(this.Web.ServerRelativeUrl, this.Url), this.UniqueId, this.ProgId, spwopiaction);
						}
					}
				}
				catch (Exception ex)
				{
					if (SPUtility.FIsFatalException(ex))
					{
						throw;
					}
					ULS.SendTraceTag(3549208U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.High, "Exception in ServerRedirectedPreviewUrl: {0}", new object[] { ex });
					text = string.Empty;
				}
				return text;
			}
		}

		// Token: 0x1700437B RID: 17275
		// (get) Token: 0x0600DAE1 RID: 56033 RVA: 0x0055E6C4 File Offset: 0x0055C8C4
		[PoundPercentUnsafe(ID = "d9922168-654f-4b3e-a296-4736a0e7dd75", Message = "Use ServerRedirectedEmbedUri instead")]
		[ClientCallableProperty(Name = "ServerRedirectedEmbedUrl")]
		public string ServerRedirectedEmbedUrl
		{
			get
			{
				string text;
				try
				{
					if (this.ListItems.List.BaseType != SPBaseType.DocumentLibrary)
					{
						text = string.Empty;
					}
					else
					{
						SPWOPIAction spwopiaction = SPWOPIAction.InteractivePreview;
						if (!SPWOPIHost.IsWOPIEnabled(this.ListItems.List, spwopiaction))
						{
							text = string.Empty;
						}
						else
						{
							Uri uri = SPWOPIHost.TryGetFrameUri(this.Web.Url, SPResourcePath.Concat(this.Web.ServerRelativePath, this.Path), this.UniqueId, this.ProgId, SPWOPIAction.InteractivePreview);
							if (uri != null)
							{
								text = uri.ToString();
							}
							else
							{
								text = string.Empty;
							}
						}
					}
				}
				catch (Exception ex)
				{
					if (SPUtility.FIsFatalException(ex))
					{
						throw;
					}
					ULS.SendTraceTag(3549209U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.High, "Exception in ServerRedirectedEmbedUrl: {0}", new object[] { ex });
					text = string.Empty;
				}
				return text;
			}
		}

		// Token: 0x1700437C RID: 17276
		// (get) Token: 0x0600DAE2 RID: 56034 RVA: 0x0055E7A8 File Offset: 0x0055C9A8
		[ClientCallableProperty(Name = "ServerRedirectedEmbedUri")]
		public Uri ServerRedirectedEmbedUri
		{
			get
			{
				string serverRedirectedEmbedUrl = this.ServerRedirectedEmbedUrl;
				if (!string.IsNullOrEmpty(serverRedirectedEmbedUrl))
				{
					return new Uri(serverRedirectedEmbedUrl);
				}
				return null;
			}
		}

		// Token: 0x1700437D RID: 17277
		// (get) Token: 0x0600DAE3 RID: 56035 RVA: 0x0055E7CC File Offset: 0x0055C9CC
		internal Uri DownloadUrl
		{
			get
			{
				if (this.m_downloadUrl == null && this.FileSystemObjectType == SPFileSystemObjectType.File)
				{
					string text = SPUtility.DetermineLayoutsUrl(this.Web, null, false, true);
					this.m_downloadUrl = new UriBuilder(SPUrlUtility.CombineUrl(text, "download.aspx"))
					{
						Query = "UniqueId=" + this.UniqueId.ToString("N", CultureInfo.InvariantCulture)
					}.Uri;
				}
				return this.m_downloadUrl;
			}
		}

		// Token: 0x0600DAE4 RID: 56036 RVA: 0x0055E849 File Offset: 0x0055CA49
		internal string GetPreAuthorizedAccessUrl(int expirationHours)
		{
			return this.GetPreAuthorizedAccessUrl(TimeSpan.FromHours((double)expirationHours));
		}

		// Token: 0x0600DAE5 RID: 56037 RVA: 0x0055E858 File Offset: 0x0055CA58
		internal string GetPreAuthorizedAccessUrl(TimeSpan expireIn)
		{
			if (this.ListItems.List.BaseType != SPBaseType.DocumentLibrary)
			{
				throw new InvalidOperationException();
			}
			if (this.FileSystemObjectType != SPFileSystemObjectType.File)
			{
				throw new InvalidOperationException();
			}
			return SPShareByLinkImplementation.GetPreAuthorizedAccessUrl(this.Web, this, false, this.UniqueId, expireIn);
		}

		// Token: 0x1700437E RID: 17278
		// (get) Token: 0x0600DAE6 RID: 56038 RVA: 0x0055E898 File Offset: 0x0055CA98
		// (set) Token: 0x0600DAE7 RID: 56039 RVA: 0x0055EA0C File Offset: 0x0055CC0C
		[ClientCallableProperty(Name = "GetDlpPolicyTip", SetProperty = false)]
		[SuppressPoundPercentUnsafeRef(new string[] { "bf217e6e-5f10-48d3-8027-d90262c941c3" })]
		internal SPDlpPolicyTip DlpPolicyTip
		{
			get
			{
				SPDlpPolicyTip dlpPolicyTip;
				using (SPReliabilityMonitor spreliabilityMonitor = new SPReliabilityMonitor(string.Format("SpUxGetDlpPolicyTip. CurrentLanguage:{0}, CurrentUILanauage:{1}.", CultureInfo.CurrentCulture.TwoLetterISOLanguageName, CultureInfo.CurrentUICulture.TwoLetterISOLanguageName), TaggingUtilities.ReserveTag(8982871U), TaggingUtilities.ReserveTag(8982872U), TaggingUtilities.ReserveTag(8982873U), SPLogType.Engagement, null))
				{
					try
					{
						if (!VariantConfiguration.IsExpFeatureToggleEnabled(SPContext.Current, ExpFeatureId.IPSiteLevelPolicy))
						{
							throw new NotImplementedException();
						}
						SPListItem.getDlpPolicyTipArgs[0] = SPPolicyTipListItemOperation.GetDLPPolicyTip;
						SPListItem.getDlpPolicyTipArgs[1] = CultureInfo.CurrentUICulture.TwoLetterISOLanguageName;
						this.CallPolicyInformationMethod(SPListItem.getDlpPolicyTipArgs);
						spreliabilityMonitor.Success(null);
						dlpPolicyTip = this.m_DlpPolicyTip;
					}
					catch (NotImplementedException ex)
					{
						spreliabilityMonitor.ExpectedFailure(TaggingUtilities.ReserveTag(8982874U), ex, null);
						throw;
					}
					catch (SPException ex2)
					{
						spreliabilityMonitor.UnexpectedFailure(TaggingUtilities.ReserveTag(8982875U), ex2, null);
						ULSEvent.eventWSS_SpUxGetPolicyTipError.Send(this.Web.Url, this.Url, ex2.Message, ex2.StackTrace);
						throw;
					}
					catch (Exception ex3)
					{
						spreliabilityMonitor.UnexpectedFailure(TaggingUtilities.ReserveTag(8982876U), ex3, null);
						ULSEvent.eventWSS_SpUxGetPolicyTipError.Send(this.Web.Url, this.Url, ex3.Message, ex3.StackTrace);
						throw;
					}
				}
				return dlpPolicyTip;
			}
			set
			{
				this.m_DlpPolicyTip = value;
			}
		}

		// Token: 0x1700437F RID: 17279
		// (get) Token: 0x0600DAE8 RID: 56040 RVA: 0x0055EA15 File Offset: 0x0055CC15
		// (set) Token: 0x0600DAE9 RID: 56041 RVA: 0x0055EA1D File Offset: 0x0055CC1D
		internal SPPolicyTipUserActionResult OverridePolicyTipResult { get; set; }

		// Token: 0x0600DAEA RID: 56042 RVA: 0x0055EA28 File Offset: 0x0055CC28
		[ClientCallableMethod]
		[SuppressPoundPercentUnsafeRef(new string[] { "bf217e6e-5f10-48d3-8027-d90262c941c3" })]
		internal SPPolicyTipUserActionResult OverridePolicyTip(SPPolicyTipUserAction userAction, string justification)
		{
			SPPolicyTipUserActionResult overridePolicyTipResult;
			using (SPReliabilityMonitor spreliabilityMonitor = new SPReliabilityMonitor("SpUxOverrideDlpPolicyTip", TaggingUtilities.ReserveTag(8982877U), TaggingUtilities.ReserveTag(8982878U), TaggingUtilities.ReserveTag(8982879U), SPLogType.Engagement, null))
			{
				try
				{
					if (!VariantConfiguration.IsExpFeatureToggleEnabled(SPContext.Current, ExpFeatureId.IPSiteLevelPolicy))
					{
						throw new NotImplementedException();
					}
					SPListItem.overridePolicyTipArgs[0] = SPPolicyTipListItemOperation.OverridePolicyTip;
					SPListItem.overridePolicyTipArgs[1] = userAction;
					SPListItem.overridePolicyTipArgs[2] = justification;
					this.CallPolicyInformationMethod(SPListItem.overridePolicyTipArgs);
					spreliabilityMonitor.Success(null);
					overridePolicyTipResult = this.OverridePolicyTipResult;
				}
				catch (NotImplementedException ex)
				{
					spreliabilityMonitor.ExpectedFailure(TaggingUtilities.ReserveTag(8982880U), ex, null);
					throw;
				}
				catch (SPException ex2)
				{
					spreliabilityMonitor.UnexpectedFailure(TaggingUtilities.ReserveTag(8982881U), ex2, null);
					ULSEvent.eventWSS_SpUxOverridePolicyTipError.Send(this.Web.Url, this.Url, ex2.Message, ex2.StackTrace);
					throw;
				}
				catch (Exception ex3)
				{
					spreliabilityMonitor.UnexpectedFailure(TaggingUtilities.ReserveTag(8982882U), ex3, null);
					ULSEvent.eventWSS_SpUxOverridePolicyTipError.Send(this.Web.Url, this.Url, ex3.Message, ex3.StackTrace);
					throw;
				}
			}
			return overridePolicyTipResult;
		}

		// Token: 0x17004380 RID: 17280
		// (get) Token: 0x0600DAEB RID: 56043 RVA: 0x0055EB88 File Offset: 0x0055CD88
		// (set) Token: 0x0600DAEC RID: 56044 RVA: 0x0055EBCC File Offset: 0x0055CDCC
		public string ProgId
		{
			get
			{
				if (this.ListItems.List.BaseType != SPBaseType.DocumentLibrary)
				{
					return string.Empty;
				}
				string text = (string)this.GetValue("HTML_x0020_File_x0020_Type", false);
				if (text != null)
				{
					return text;
				}
				return string.Empty;
			}
			set
			{
				if (this.ListItems.List.BaseType != SPBaseType.DocumentLibrary)
				{
					throw new InvalidOperationException(SPResource.GetString("CannotSetProgIdOnItemsInDocumentLibraries", new object[0]));
				}
				if (this.FileSystemObjectType == SPFileSystemObjectType.File)
				{
					throw new InvalidOperationException(SPResource.GetString("CannotSetProgIdOnFiles", new object[0]));
				}
				this.Properties["vti_progid"] = value;
				if (-1 == this.m_iIndex)
				{
					this["HTML_x0020_File_x0020_Type"] = value;
				}
			}
		}

		// Token: 0x17004381 RID: 17281
		// (get) Token: 0x0600DAED RID: 56045 RVA: 0x0055EC46 File Offset: 0x0055CE46
		internal bool IsNew
		{
			get
			{
				return this.m_bNewItem;
			}
		}

		// Token: 0x17004382 RID: 17282
		// (get) Token: 0x0600DAEE RID: 56046 RVA: 0x0055EC4E File Offset: 0x0055CE4E
		// (set) Token: 0x0600DAEF RID: 56047 RVA: 0x0055EC56 File Offset: 0x0055CE56
		internal bool IsNewForWorkflow
		{
			get
			{
				return this.m_bIsNewForWorkflow;
			}
			set
			{
				this.m_bIsNewForWorkflow = value;
			}
		}

		// Token: 0x17004383 RID: 17283
		// (get) Token: 0x0600DAF0 RID: 56048 RVA: 0x0055EC5F File Offset: 0x0055CE5F
		// (set) Token: 0x0600DAF1 RID: 56049 RVA: 0x0055EC80 File Offset: 0x0055CE80
		[SubsetCallableExcludeMember(SubsetCallableExcludeMemberType.UnsupportedSPType)]
		internal bool UnrestrictedUpdate
		{
			get
			{
				if (!this.m_bUnrestrictedUpdate)
				{
					this.m_bUnrestrictedUpdate = this.ParentList.UnrestrictedUpdate;
				}
				return this.m_bUnrestrictedUpdate;
			}
			set
			{
				this.m_bUnrestrictedUpdate = value;
			}
		}

		// Token: 0x17004384 RID: 17284
		// (get) Token: 0x0600DAF2 RID: 56050 RVA: 0x0055EC89 File Offset: 0x0055CE89
		internal int Index
		{
			get
			{
				return this.m_iIndex;
			}
		}

		// Token: 0x17004385 RID: 17285
		// (get) Token: 0x0600DAF3 RID: 56051 RVA: 0x0055EC91 File Offset: 0x0055CE91
		[ClientCallableConstraint(Type = ClientCallableConstraintType.NotNull)]
		[ClientCallable(RequiredRight = ResourceRight.SignInAnonymousUserOrDefault)]
		public SPListItemVersionCollection Versions
		{
			get
			{
				if (this.m_ItemVersions == null)
				{
					this.CheckPermissions(SPBasePermissions.ViewVersions);
					this.m_ItemVersions = new SPListItemVersionCollection(this.Web, this);
				}
				return this.m_ItemVersions;
			}
		}

		// Token: 0x17004386 RID: 17286
		// (get) Token: 0x0600DAF4 RID: 56052 RVA: 0x0055ECBC File Offset: 0x0055CEBC
		public bool HasPublishedVersion
		{
			get
			{
				if (this.m_HasPublishVersionInited)
				{
					return this.m_HasPublishVersion;
				}
				this.m_HasPublishVersion = false;
				if (!this.IsNew)
				{
					if (this.Level == SPFileLevel.Published)
					{
						this.m_HasPublishVersion = true;
					}
					else
					{
						using (new SPSecurityOnOperationScope(SPSecurity.SPOperationCode.ReadOnlyOpenPermissionCheck, this))
						{
							using (SPSqlCommand spsqlCommand = SPStoredProceduresContent.proc_HasCurrentPublishVersion(new Guid?(this.Web.Site.ID), new Guid?(this.ParentList.ID), new int?(this.ID)))
							{
								this.Web.Site.SqlSession.ExecuteNonQuery(spsqlCommand);
								if (spsqlCommand.ReturnValue == 1)
								{
									this.m_HasPublishVersion = true;
								}
							}
						}
					}
				}
				this.m_HasPublishVersionInited = true;
				return this.m_HasPublishVersion;
			}
		}

		// Token: 0x17004387 RID: 17287
		// (get) Token: 0x0600DAF5 RID: 56053 RVA: 0x0055EDAC File Offset: 0x0055CFAC
		// (set) Token: 0x0600DAF6 RID: 56054 RVA: 0x0055EDEA File Offset: 0x0055CFEA
		[ClientCallableConstraint(FixedId = "filetype", Type = ClientCallableConstraintType.Custom, Value = "It MUST be either FileSystemObjectType.File or FileSystemObjectType.Folder")]
		[ClientCallableProperty(SetProperty = false)]
		public SPFileSystemObjectType FileSystemObjectType
		{
			get
			{
				if (this.m_fsoType == SPFileSystemObjectType.Invalid)
				{
					if (this.HasExternalDataSource)
					{
						this.m_fsoType = SPFileSystemObjectType.File;
					}
					else
					{
						this.m_fsoType = (SPFileSystemObjectType)Convert.ToInt32(this.GetValue("FSObjType", false), CultureInfo.InvariantCulture);
					}
				}
				return this.m_fsoType;
			}
			set
			{
				if (this.m_iIndex != -1)
				{
					throw new ArgumentException();
				}
				this.m_fsoType = value;
			}
		}

		// Token: 0x17004388 RID: 17288
		// (get) Token: 0x0600DAF7 RID: 56055 RVA: 0x0055EE04 File Offset: 0x0055D004
		// (set) Token: 0x0600DAF8 RID: 56056 RVA: 0x0055EE58 File Offset: 0x0055D058
		public SPFileSystemObjectType SortType
		{
			get
			{
				if (this.m_fsoSortType == SPFileSystemObjectType.Invalid)
				{
					string text = this.GetValue(SPBuiltInFieldId.SortBehavior, false) as string;
					if (!string.IsNullOrEmpty(text))
					{
						string lookupValue = new SPFieldLookupValue(text).LookupValue;
						this.m_fsoSortType = (SPFileSystemObjectType)Convert.ToInt32(lookupValue, CultureInfo.InvariantCulture);
					}
				}
				return this.m_fsoSortType;
			}
			set
			{
				if (this.m_iIndex != -1)
				{
					throw new InvalidOperationException(SPResource.GetString("CannotSetSortTypeOnAnExistingItem", new object[0]));
				}
				if (value == SPFileSystemObjectType.Folder)
				{
					throw new ArgumentException(SPResource.GetString("CannotSetSortTypeToFolder", new object[0]));
				}
				this.m_fsoSortType = value;
			}
		}

		// Token: 0x17004389 RID: 17289
		// (get) Token: 0x0600DAF9 RID: 56057 RVA: 0x0055EEA8 File Offset: 0x0055D0A8
		[SuppressPoundPercentUnsafeRef(new string[] { "bf217e6e-5f10-48d3-8027-d90262c941c3" })]
		[SubsetCallableExcludeMember(SubsetCallableExcludeMemberType.UnsupportedSPType)]
		public SPAudit Audit
		{
			get
			{
				if (this.HasExternalDataSource)
				{
					SPExternalList.ThrowNotSupportedExceptionForProperty("Audit", true, base.GetType());
				}
				if (this.m_Audit == null)
				{
					this.m_Audit = new SPAudit(this.Web, (this.Web.ServerRelativeUrl == "/") ? ("/" + this.Url) : (this.Web.ServerRelativeUrl + "/" + this.Url), (this.ListItems.List.BaseType == SPBaseType.DocumentLibrary) ? SPAuditItemType.Document : SPAuditItemType.ListItem, this);
				}
				return this.m_Audit;
			}
		}

		// Token: 0x0600DAFA RID: 56058 RVA: 0x0055EF4C File Offset: 0x0055D14C
		[SubsetCallableExcludeMember(SubsetCallableExcludeMemberType.UnsupportedSPType)]
		[ClientCallable]
		public string GetWOPIFrameUrl(SPWOPIFrameAction action)
		{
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

		// Token: 0x1700438A RID: 17290
		// (get) Token: 0x0600DAFB RID: 56059 RVA: 0x0055EF99 File Offset: 0x0055D199
		// (set) Token: 0x0600DAFC RID: 56060 RVA: 0x0055EFA1 File Offset: 0x0055D1A1
		internal bool IsItemFromContext
		{
			get
			{
				return this.m_IsItemFromContext;
			}
			set
			{
				this.m_IsItemFromContext = value;
			}
		}

		// Token: 0x1700438B RID: 17291
		// (get) Token: 0x0600DAFD RID: 56061 RVA: 0x0055EFAC File Offset: 0x0055D1AC
		[SuppressPoundPercentUnsafeRef(new string[] { "fb551de2-6edc-4f36-a180-137ebc8cb031" })]
		public override Dictionary<string, object> ClientFormItemData
		{
			get
			{
				if (this.m_itemData == null)
				{
					this.m_itemData = new Dictionary<string, object>();
					this.m_itemData["Id"] = this.ID;
					this.m_itemData["FsObjType"] = this.FileSystemObjectType;
					this.m_itemData["ExternalListItem"] = this.HasExternalDataSource;
					this.m_itemData["Url"] = this.GetValue("FileRef", false);
					if (this.File != null)
					{
						this.m_itemData["FileSize"] = this.File.Length;
						this.m_itemData["FileIcon"] = this.File.IconUrl;
					}
					if (!this.IsNew)
					{
						this.m_itemData["EffectiveBasePermissionsLow"] = this.EffectiveBasePermissions_Client.Low;
						this.m_itemData["EffectiveBasePermissionsHigh"] = this.EffectiveBasePermissions_Client.High;
					}
				}
				return this.m_itemData;
			}
		}

		// Token: 0x1700438C RID: 17292
		// (get) Token: 0x0600DAFE RID: 56062 RVA: 0x0055F0D0 File Offset: 0x0055D2D0
		internal bool NoExecute
		{
			get
			{
				bool flag = false;
				if (this.FileSystemObjectType == SPFileSystemObjectType.File && this.ParentList.Fields.GetFieldByInternalName("NoExecute", false) != null)
				{
					string text = this.GetValue("NoExecute", false) as string;
					flag = text == "1";
				}
				return flag;
			}
		}

		// Token: 0x0600DAFF RID: 56063 RVA: 0x0055F120 File Offset: 0x0055D320
		[SuppressPoundPercentUnsafeRef(new string[] { "bf217e6e-5f10-48d3-8027-d90262c941c3" })]
		private void InitSecurity()
		{
			if (this.IsNew)
			{
				throw new InvalidOperationException();
			}
			if (this.m_SecurableObjectImpl == null)
			{
				SPWeb web = this.Web;
				StorePath storePath;
				storePath.strPath = SPResourcePath.GetDecodedUrlOrDefault(this.m_strPermUrl);
				Guid guid;
				ulong num;
				bool flag;
				try
				{
					web.Request.GetSecurityInfo(SPResourcePath.ToStorePath(web.Path), SPResourcePath.ToStorePath(this.Path), out guid, out num, out flag, out storePath);
				}
				finally
				{
					this.m_strPermUrl = SPResourcePath.FromDecodedUrl(storePath.strPath);
				}
				this.CalculateEffectivePermMask((SPBasePermissions)num);
				this.m_SecurableObjectImpl = new SPSecurableObjectImpl(web, this, guid, this.Url, flag, SPObjectType.Item, this.ParentList.InternalName);
			}
		}

		// Token: 0x0600DB00 RID: 56064 RVA: 0x0055F1D4 File Offset: 0x0055D3D4
		private void EnsureFieldCollection()
		{
			if (this.m_Fields == null)
			{
				if (this.m_Items.UsesProjectedFields && (this.m_Items.QueryInternal == null || !this.m_Items.QueryInternal.RenderForDataView))
				{
					this.m_Fields = this.m_Items.Fields;
					return;
				}
				this.m_Fields = this.m_Items.List.Fields;
			}
		}

		// Token: 0x0600DB01 RID: 56065 RVA: 0x0055F23D File Offset: 0x0055D43D
		internal object GetValue(string strName)
		{
			return this.GetValue(strName, true, true);
		}

		// Token: 0x0600DB02 RID: 56066 RVA: 0x0055F248 File Offset: 0x0055D448
		internal object GetValue(string strName, bool bThrowException)
		{
			return this.GetValue(strName, bThrowException, bThrowException);
		}

		// Token: 0x0600DB03 RID: 56067 RVA: 0x0055F254 File Offset: 0x0055D454
		private object GetValue(string strName, bool bThrowIfValueMissing, bool bThrowIfFieldMissing)
		{
			object obj = null;
			this.EnsureFieldCollection();
			SPField field = this.m_Fields.GetField(strName, bThrowIfFieldMissing);
			if (field != null)
			{
				obj = this.GetValue(field, -1, false, bThrowIfValueMissing);
			}
			return obj;
		}

		// Token: 0x0600DB04 RID: 56068 RVA: 0x0055F288 File Offset: 0x0055D488
		internal object GetValue(Guid fieldId, bool bThrowException)
		{
			SPField fieldById = this.Fields.GetFieldById(fieldId, bThrowException);
			if (fieldById == null)
			{
				return null;
			}
			return this.GetValue(fieldById, -1, false);
		}

		// Token: 0x0600DB05 RID: 56069 RVA: 0x0055F2B1 File Offset: 0x0055D4B1
		internal object GetValue(SPField fld, int columnNumber, bool bRaw)
		{
			return this.GetValue(fld, columnNumber, bRaw, true);
		}

		// Token: 0x0600DB06 RID: 56070 RVA: 0x0055F2C0 File Offset: 0x0055D4C0
		internal object GetValue(SPField fld, int columnNumber, bool bRaw, bool bThrowException)
		{
			if (!SPContext.RenderingFromCurrentMetainfo || !SPContext.GettingItemFromCurrentContextItem)
			{
				this.EnsureItemIsValid();
			}
			string internalName = fld.InternalName;
			if (SPFieldType.Computed == fld.Type && !fld.HasFieldReferences)
			{
				return string.Empty;
			}
			object obj = null;
			if (this.m_ListDict != null)
			{
				obj = this.m_ListDict[internalName];
			}
			if ((-1 != this.m_iIndex || this.HasExternalDataSource) && obj == null)
			{
				try
				{
					if (this.IsItemFromContext)
					{
						if (SPContext.RenderingFromCurrentMetainfo)
						{
							object obj2;
							if (SPContext.Current.GetValueFromPageData(internalName, out obj2))
							{
								if (bRaw)
								{
									return obj2;
								}
								return SPListItem.ValueFromSafeArrayObject(obj2, fld);
							}
							else
							{
								ULS.SendTraceTag(1651799609U, ULSCat.msoulscat_WSS_Performance, ULSTraceLevel.Verbose, "Performance degradation: unfetched field [{0}] caused extra roundtrip.\r\n", new object[] { internalName });
								this.m_Items.InvalidateFieldMap();
								this.m_Items.SetOnlyListItemsStateAsDirty();
								this.EnsureItemIsValid();
								SPContext.RenderingFromCurrentMetainfo = false;
							}
						}
						else if (this.ShouldRetrieveFromPageData(fld, false))
						{
							object obj3;
							if (SPContext.Current.GetValueFromPageData(internalName, out obj3))
							{
								if (bRaw)
								{
									return obj3;
								}
								return SPListItem.ValueFromSafeArrayObject(obj3, fld);
							}
							else
							{
								ULS.SendTraceTag(1731492452U, ULSCat.msoulscat_WSS_Performance, ULSTraceLevel.High, "Performance degradation: note field [{0}] was not in demoted fields.\r\n", new object[] { internalName });
								this.ListItems.QueryInternal.ViewFields = null;
								this.ListItems.SetListItemsStateAsDirty();
							}
						}
					}
					if (columnNumber >= 0)
					{
						obj = this.m_Items.GetRawValue(columnNumber, this.m_iIndex);
					}
					else if (this.HasExternalDataSource)
					{
						obj = SPExternalList.GetFieldValueForListItem(this, fld, !this.m_Items.QueryInternal.DatesInUtc);
					}
					else
					{
						obj = this.m_Items.GetRawValue(internalName, this.m_iIndex, !this.IsItemFromContext && bThrowException);
						if (obj == null && this.IsItemFromContext && this.m_Items.Fields.HasNameDict && !this.m_Items.Fields.InternalNameDict.ContainsKey(internalName))
						{
							if (this.m_ItemsFallback == null)
							{
								ULS.SendTraceTag(963016761U, ULSCat.msoulscat_WSS_Performance, ULSTraceLevel.Medium, "Performance degradation: unfetched field [{0}] caused extra roundtrip.\r\n{1}", new object[]
								{
									internalName,
									SPUtility.StackTraceString(ULSCat.msoulscat_WSS_Performance, ULSTraceLevel.Medium)
								});
								SPQuery spquery = new SPQuery(this.m_Items.QueryInternal);
								spquery.ViewFields = null;
								this.m_ItemsFallback = this.ParentList.GetItems(spquery);
							}
							obj = this.m_ItemsFallback.GetRawValue(internalName, this.m_iIndex);
						}
					}
				}
				catch (ArgumentException)
				{
					if (SPContext.Current == null || !SPContext.Current.IsDesignTime)
					{
						ULS.SendTraceTag(963016801U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Verbose, "Unable to get value for field [{0}]\r\n{1}", new object[]
						{
							internalName,
							SPUtility.StackTraceString(ULSCat.msoulscat_WSS_General, ULSTraceLevel.Verbose)
						});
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
				else
				{
					if (bRaw)
					{
						return obj;
					}
					return SPListItem.ValueFromSafeArrayObject(obj, fld);
				}
				object obj4;
				return obj4;
			}
			SPFieldType type = fld.Type;
			switch (type)
			{
			case SPFieldType.Invalid:
			case SPFieldType.Integer:
			case SPFieldType.DateTime:
			case SPFieldType.Counter:
			case SPFieldType.Boolean:
			case SPFieldType.Number:
			case SPFieldType.Currency:
				break;
			case SPFieldType.Text:
			case SPFieldType.Note:
			case SPFieldType.Choice:
			case SPFieldType.Lookup:
				goto IL_00EF;
			default:
				switch (type)
				{
				case SPFieldType.Attachments:
				case SPFieldType.Recurrence:
				case SPFieldType.CrossProjectLink:
				case SPFieldType.ContentTypeId:
					break;
				case SPFieldType.User:
				case SPFieldType.ModStat:
				case SPFieldType.Error:
					goto IL_00EF;
				default:
					if (type != SPFieldType.AllDayEvent)
					{
						goto IL_00EF;
					}
					break;
				}
				break;
			}
			object obj5 = SPListItem.ValueFromSafeArrayObject(obj, fld);
			if (obj5 == null && SPContext.Current != null && SPContext.Current.IsDesignTime)
			{
				return fld.PreviewValueTyped;
			}
			return obj5;
			IL_00EF:
			if (obj == null && SPContext.Current != null && SPContext.Current.IsDesignTime)
			{
				return fld.PreviewValueTyped;
			}
			return obj;
		}

		// Token: 0x0600DB07 RID: 56071 RVA: 0x0055F69C File Offset: 0x0055D89C
		internal bool ShouldRetrieveFromPageData(SPField field, bool bIgnoreQuery)
		{
			bool flag = false;
			if (this.ListItems != null && field != null && (this.ListItems.QueryInternal.ViewFields != null || bIgnoreQuery) && field.GetTypeOrBaseTypeIfTypeIsInvalid() == SPFieldType.Note)
			{
				flag = true;
			}
			return flag;
		}

		// Token: 0x0600DB08 RID: 56072 RVA: 0x0055F6D8 File Offset: 0x0055D8D8
		internal static bool IsLookupToDocsField(string strInternalName)
		{
			return strInternalName == "FileRef" || strInternalName == "FileDirRef" || strInternalName == "FileLeafRef" || strInternalName == "ClientId" || strInternalName == "Last_x0020_Modified" || strInternalName == "Created_x0020_Date" || strInternalName == "File_x0020_Size" || strInternalName == "FSObjType" || strInternalName == "UniqueId" || strInternalName == "MetaInfo" || strInternalName == "ProgId" || strInternalName == "ScopeId" || strInternalName == "IsCheckedoutToLocal" || strInternalName == "DocConcurrencyNumber" || strInternalName == "ItemChildCount" || strInternalName == "FolderChildCount" || strInternalName == "_CheckinComment" || strInternalName == "ParentUniqueId" || strInternalName == "StreamHash" || strInternalName == "Restricted" || strInternalName == "OriginatorId" || strInternalName == "NoExecute" || strInternalName == "ContentVersion" || strInternalName == "_ComplianceTag" || strInternalName == "_ComplianceFlags" || strInternalName == "_ComplianceTagUserId" || strInternalName == "_ComplianceTagWrittenTime" || strInternalName == "AccessPolicy" || strInternalName == "_ListSchemaVersion" || strInternalName == "_Dirty" || strInternalName == "_Parsable" || strInternalName == "SMTotalFileStreamSize" || strInternalName == "_VirusStatus" || strInternalName == "_VirusVendorID" || strInternalName == "_VirusInfo" || strInternalName == "_CommentCount" || strInternalName == "_LikeCount" || strInternalName == "_CommentFlags";
		}

		// Token: 0x0600DB09 RID: 56073 RVA: 0x0055F92C File Offset: 0x0055DB2C
		internal static object ValueFromSafeArrayObject(object obj, SPField fld)
		{
			if (obj == DBNull.Value || obj == null)
			{
				return null;
			}
			string text = Convert.ToString(obj, CultureInfo.InvariantCulture);
			SPFieldType type = fld.Type;
			switch (type)
			{
			case SPFieldType.Integer:
			case SPFieldType.Counter:
			{
				int num = SPUtility.StsBinaryCompareIndexOf(text, ";#");
				if (num >= 0)
				{
					text = text.Substring(0, num);
				}
				if (text.IndexOf(".0.") >= 0 || text.IndexOf(".1.") >= 0 || text.IndexOf(".2.") >= 0)
				{
					num = text.IndexOf(".");
					text = text.Substring(0, num);
				}
				if (string.IsNullOrEmpty(text))
				{
					return 0;
				}
				return Convert.ToInt32(text, CultureInfo.InvariantCulture);
			}
			case SPFieldType.Text:
			case SPFieldType.Note:
			case SPFieldType.Choice:
			case SPFieldType.Lookup:
				goto IL_01DA;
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
					return SPUtility.ParseDate(fld.Fields.Web, text, SPDateFormat.DateTime, true);
				}
				goto IL_01AD;
			case SPFieldType.Boolean:
				break;
			case SPFieldType.Number:
			case SPFieldType.Currency:
				return Convert.ToDouble(text, CultureInfo.InvariantCulture);
			default:
				switch (type)
				{
				case SPFieldType.Attachments:
				case SPFieldType.Recurrence:
				case SPFieldType.CrossProjectLink:
					break;
				case SPFieldType.User:
				case SPFieldType.ModStat:
				case SPFieldType.Error:
					goto IL_01DA;
				case SPFieldType.ContentTypeId:
					goto IL_01AD;
				default:
					switch (type)
					{
					case SPFieldType.AllDayEvent:
						break;
					case SPFieldType.WorkflowEventType:
						goto IL_01DA;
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
						goto IL_01DA;
					}
					break;
				}
				break;
			}
			if (text == "TRUE" || text == "True" || text == "-1" || text == "1")
			{
				return true;
			}
			return false;
			IL_01AD:
			if (obj is SPContentTypeId)
			{
				return obj;
			}
			return new SPContentTypeId(text);
			IL_01DA:
			string internalName = fld.InternalName;
			if (SPListItem.IsLookupToDocsField(internalName))
			{
				string text2 = text;
				int num2 = SPUtility.StsBinaryCompareIndexOf(text2, ";#");
				if (num2 <= 0)
				{
					return text2;
				}
				if (internalName == "FileRef" || internalName == "FileDirRef")
				{
					return "/" + text2.Substring(num2 + 2);
				}
				if (internalName == "UniqueId")
				{
					return new Guid(text2.Substring(num2 + 2));
				}
				return text2.Substring(num2 + 2);
			}
			else if (fld.IsLookupStorageMetricsList || fld.IsLookupToDocsToStreams)
			{
				int num3 = SPUtility.StsBinaryCompareIndexOf(text, ";#");
				if (num3 <= 0)
				{
					return text;
				}
				return text.Substring(num3 + 2);
			}
			else
			{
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

		// Token: 0x0600DB0A RID: 56074 RVA: 0x0055FC30 File Offset: 0x0055DE30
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
			else
			{
				if (fld.Type == SPFieldType.Invalid)
				{
					return fld.GetFieldValue(text).ToString();
				}
				if (fld.Type == SPFieldType.Lookup && (fld as SPFieldLookup).AllowMultipleValues)
				{
					SPFieldLookupValueCollection spfieldLookupValueCollection = new SPFieldLookupValueCollection(text);
					return spfieldLookupValueCollection.ToString();
				}
				if (fld.Type == SPFieldType.User && (fld as SPFieldUser).AllowMultipleValues)
				{
					return fld.GetFieldValue(text).ToString();
				}
				return text;
			}
		}

		// Token: 0x0600DB0B RID: 56075 RVA: 0x0055FD28 File Offset: 0x0055DF28
		internal object GetOriginalValue(SPField field)
		{
			object rawValue = this.m_Items.GetRawValue(field.InternalName, this.m_iIndex);
			if (rawValue != DBNull.Value)
			{
				return SPListItem.ValueFromSafeArrayObject(rawValue, field);
			}
			if (SPContext.Current != null && SPContext.Current.IsDesignTime)
			{
				return field.PreviewValueTyped;
			}
			return null;
		}

		// Token: 0x0600DB0C RID: 56076 RVA: 0x0055FD78 File Offset: 0x0055DF78
		internal object GetRawValue(SPField field)
		{
			object rawValue = this.m_Items.GetRawValue(field.InternalName, this.m_iIndex);
			if (rawValue == DBNull.Value)
			{
				return string.Empty;
			}
			return rawValue;
		}

		// Token: 0x0600DB0D RID: 56077 RVA: 0x0055FDAC File Offset: 0x0055DFAC
		internal object GetRawValue(int fieldIndex)
		{
			object rawValue = this.m_Items.GetRawValue(fieldIndex, this.m_iIndex);
			if (rawValue == DBNull.Value)
			{
				return string.Empty;
			}
			return rawValue;
		}

		// Token: 0x0600DB0E RID: 56078 RVA: 0x0055FDDC File Offset: 0x0055DFDC
		internal void DirtyItem()
		{
			this.m_bDirtyItem = true;
			this.m_ItemsFallback = null;
			this.m_ChangedStatus = false;
			this.m_ListDict = null;
			this.m_ExtraSettingsDict = null;
			this.m_Attachments = null;
			this.m_strNewBaseName = null;
			this.m_PropertyArray = null;
			this.m_htProperties = null;
			this.m_file = null;
			this.m_fileInit = false;
			this.m_folder = null;
			this.m_folderInit = false;
			this.m_HasPublishVersion = false;
			this.m_HasPublishVersionInited = false;
			if (this.m_lcp != null)
			{
				this.m_lcp.Dirty();
			}
			this.m_entityRow = null;
			this.m_columnMap = null;
		}

		// Token: 0x1700438D RID: 17293
		// (get) Token: 0x0600DB0F RID: 56079 RVA: 0x0055FE73 File Offset: 0x0055E073
		internal bool IsItemDirty
		{
			get
			{
				return this.m_bDirtyItem;
			}
		}

		// Token: 0x0600DB10 RID: 56080 RVA: 0x0055FE7C File Offset: 0x0055E07C
		private void EnsureItemIsValid()
		{
			if (!this.m_bDirtyItem)
			{
				if (-1 == this.m_iIndex || this.m_ID == 0)
				{
					return;
				}
				if (!this.ListItems.IsDirty)
				{
					if (this.m_uiItemsUpdateVersion == this.ListItems.UpdateVersion)
					{
						return;
					}
					try
					{
						object rawValue = this.ListItems.GetRawValue("ID", this.m_iIndex);
						if (rawValue != null && Convert.ToInt32(rawValue, CultureInfo.InvariantCulture) == this.m_ID)
						{
							this.m_uiItemsUpdateVersion = this.ListItems.UpdateVersion;
							return;
						}
					}
					catch (ArgumentOutOfRangeException)
					{
					}
				}
			}
			bool flag = -1 == this.m_iIndex || !this.m_bDirtyItem || this.ListItems.IsDirty;
			if (this.m_Items.ListVersion < this.ParentList.Version)
			{
				this.m_Items.InvalidateFieldMap();
				this.m_Items.SetOnlyListItemsStateAsDirty();
				this.m_ItemsFallback = null;
			}
			if (flag && !this.HasExternalDataSource)
			{
				this.m_iIndex = this.ListItems.GetItemIndexById(this.m_ID);
				if (this.m_iIndex < 0)
				{
					throw new SPException(SPResource.GetString("ItemGone", new object[] { -2130575338 }));
				}
			}
			else if (!this.HasExternalDataSource)
			{
				SPQuery spquery = new SPQuery(this.m_Items.QueryInternal);
				spquery.SingleItemId = this.m_ID;
				spquery.Query = "<Where><Eq><FieldRef Name=\"ID\"></FieldRef><Value Type=\"Integer\">" + this.m_ID.ToString() + "</Value></Eq></Where>";
				spquery.ListItemCollectionPosition = null;
				if (spquery.ViewFields == null)
				{
					spquery.ViewFields = this.m_Items.ViewFields;
				}
				SPListItem splistItem = this.ParentList.GetItems(spquery)[0];
				this.ListItems.CopyRow(splistItem.ListItems, 0, this.m_iIndex);
			}
			this.m_uiItemsUpdateVersion = this.ListItems.UpdateVersion;
			this.m_bDirtyItem = false;
		}

		// Token: 0x0600DB11 RID: 56081 RVA: 0x00560074 File Offset: 0x0055E274
		internal void SetValue(string strName, object value, bool protectFields)
		{
			this.SetValue(strName, value, null, protectFields);
		}

		// Token: 0x0600DB12 RID: 56082 RVA: 0x00560080 File Offset: 0x0055E280
		internal void SetValue(string strName, object value, SPField field, bool protectFields)
		{
			this.SetValue(strName, value, field, protectFields, false);
		}

		// Token: 0x0600DB13 RID: 56083 RVA: 0x00560090 File Offset: 0x0055E290
		internal void SetValue(string strName, object value, SPField field, bool protectFields, bool skipValidation)
		{
			if (protectFields && (strName == "_CopySource" || strName == "_HasCopyDestinations" || strName == "ID" || strName == "Restricted" || strName == "NoExecute" || strName == "ContentVersion" || strName == "_ListSchemaVersion" || strName == "_Dirty" || strName == "_Parsable" || strName == "_VirusStatus" || strName == "_VirusVendorID" || strName == "_VirusInfo"))
			{
				throw new SPException(SPResource.GetString("UpdatesToThisFieldNotAllowed", new object[0]));
			}
			if (strName == "Attachments")
			{
				throw new SPException(SPResource.GetString("AttachmentFieldUpdatesNotAllowed", new object[0]));
			}
			if (strName == "_ModerationStatus" && !this.m_ChangedStatus)
			{
				this.m_OldModStatus = Convert.ToInt32(this["_ModerationStatus"], CultureInfo.InvariantCulture);
				this.m_ChangedStatus = true;
			}
			if (strName == "BaseName")
			{
				if (this.GetValue("BaseName") != value)
				{
					this.Name = value.ToString();
					return;
				}
			}
			else
			{
				if (strName == "FSObjType")
				{
					this.FileSystemObjectType = (SPFileSystemObjectType)Convert.ToInt32(value, CultureInfo.InvariantCulture);
					return;
				}
				SPField spfield;
				if (field == null)
				{
					this.EnsureFieldCollection();
					spfield = this.m_Fields.GetField(strName);
				}
				else
				{
					spfield = field;
				}
				if (spfield.Id == SPBuiltInFieldId.ContentType || spfield.Id == SPBuiltInFieldId.ContentTypeId)
				{
					this.m_bCtSwitched = true;
				}
				string internalName = spfield.InternalName;
				string text;
				if (value == null)
				{
					text = null;
				}
				else
				{
					SPFieldType type = spfield.Type;
					switch (type)
					{
					case SPFieldType.DateTime:
					{
						DateTime dateTime;
						if (value != null && value is string)
						{
							if (this.m_Items.QueryInternal != null && this.m_Items.QueryInternal.DatesInUtc)
							{
								dateTime = DateTime.Parse(value.ToString(), DateTimeFormatInfo.InvariantInfo, DateTimeStyles.AdjustToUniversal);
							}
							else
							{
								dateTime = DateTime.Parse(value.ToString(), DateTimeFormatInfo.InvariantInfo);
							}
						}
						else
						{
							dateTime = (DateTime)value;
						}
						string text2 = "yyyy-MM-dd'T'HH:mm:ss'Z'";
						if (spfield.HasExternalDataSource)
						{
							if (!this.m_Items.QueryInternal.DatesInUtc)
							{
								SPTimeZone timeZone = SPContext.GetContext(spfield.Fields.Web).RegionalSettings.TimeZone;
								dateTime = timeZone.LocalTimeToUTC(dateTime);
							}
							text2 = "yyyy-MM-dd'T'HH:mm:ss.fff'Z'";
						}
						text = dateTime.ToString(text2, DateTimeFormatInfo.InvariantInfo);
						goto IL_0470;
					}
					case SPFieldType.Counter:
					case SPFieldType.Choice:
					case SPFieldType.Boolean:
						break;
					case SPFieldType.Lookup:
					{
						SPFieldLookup spfieldLookup = spfield as SPFieldLookup;
						if (!spfieldLookup.AllowMultipleValues)
						{
							SPListItem splistItem = value as SPListItem;
							if (splistItem != null)
							{
								value = splistItem.ID.ToString(CultureInfo.InvariantCulture);
							}
						}
						text = value.ToString();
						if (spfieldLookup.AllowMultipleValues)
						{
							goto IL_0470;
						}
						int num = SPUtility.StsBinaryCompareIndexOf(text, ";#");
						if (num >= 0)
						{
							text = text.Substring(0, num);
							goto IL_0470;
						}
						goto IL_0470;
					}
					case SPFieldType.Number:
					case SPFieldType.Currency:
						text = Convert.ToString(value, CultureInfo.InvariantCulture);
						goto IL_0470;
					default:
						switch (type)
						{
						case SPFieldType.File:
						{
							if (this.FileSystemObjectType == SPFileSystemObjectType.Folder)
							{
								this.LeafName = SPResourcePath.FromDecodedUrl(value.ToString());
								return;
							}
							string text3 = value.ToString();
							int num2 = text3.LastIndexOf('.');
							if (num2 > 0)
							{
								this.LeafName = SPResourcePath.FromDecodedUrl(text3.Substring(0, num2));
								return;
							}
							this.LeafName = SPResourcePath.FromDecodedUrl(text3);
							return;
						}
						case SPFieldType.User:
						{
							SPPrincipal spprincipal = value as SPPrincipal;
							if (spprincipal != null)
							{
								if (!spprincipal.ParentWeb.Site.ID.Equals(this.Web.Site.ID))
								{
									throw new ArgumentException();
								}
								value = spprincipal.ID.ToString(CultureInfo.InvariantCulture);
							}
							text = value.ToString();
							int num3 = SPUtility.StsBinaryCompareIndexOf(text, ";#");
							SPFieldUser spfieldUser = (SPFieldUser)spfield;
							if (num3 >= 0 && !spfieldUser.AllowMultipleValues && !SPUtility.StsStartsWith(text, "-1;#"))
							{
								text = text.Substring(0, num3);
								goto IL_0470;
							}
							goto IL_0470;
						}
						}
						break;
					}
					if (value != null && value is string)
					{
						object fieldValue = spfield.GetFieldValue((string)value);
						if (skipValidation)
						{
							text = fieldValue.ToString();
						}
						else
						{
							text = spfield.GetValidatedString(fieldValue);
						}
					}
					else if (skipValidation)
					{
						text = (string)value;
					}
					else
					{
						text = spfield.GetValidatedString(value);
					}
				}
				IL_0470:
				if (this.m_ListDict == null)
				{
					this.m_ListDict = new Hashtable();
				}
				this.m_ListDict[internalName] = text;
			}
		}

		// Token: 0x0600DB14 RID: 56084 RVA: 0x00560530 File Offset: 0x0055E730
		private void SetRequiredInfoForUpdateItem(bool bDocLib, bool bAdd, bool bMigrate)
		{
			SPWeb web = this.Web;
			SPRequest request = web.Request;
			string url = web.Url;
			SPResourcePath path = web.Path;
			if (this.m_strNewBaseName == null)
			{
				if (bDocLib && bAdd)
				{
					throw new SPException(SPResource.GetString("MissingFileRef", new object[0]));
				}
				if (bAdd && this.FileSystemObjectType == SPFileSystemObjectType.Folder && this.Title != null)
				{
					request.SetVar(url, "owsnewfileref", this.Title);
				}
			}
			else
			{
				request.SetStorePathVar(SPResourcePath.ToStorePath(path), "owsnewfileref", SPResourcePath.ToStorePath(this.m_strNewBaseName));
			}
			if (!bAdd)
			{
				SPResourcePath spresourcePath = SPResourcePath.FromDecodedUrl((string)this.GetValue("FileRef"));
				if (spresourcePath == null)
				{
					throw new SPException(SPResource.GetString("MissingFileRef", new object[0]));
				}
				request.SetStorePathVar(SPResourcePath.ToStorePath(path), "owsfileref", SPResourcePath.ToStorePath(spresourcePath));
			}
			if (bDocLib && this.m_Items.List.BaseTemplate == SPListTemplateType.PictureLibrary && this.FileSystemObjectType == SPFileSystemObjectType.File)
			{
				object value = this.GetValue("ImageWidth");
				object value2 = this.GetValue("ImageHeight");
				if (value != null && value2 != null)
				{
					request.SetVar(url, "urn:schemas-microsoft-com:office:office#ImageWidth", value.ToString());
					request.SetVar(url, "urn:schemas-microsoft-com:office:office#ImageHeight", value2.ToString());
				}
			}
			if (this.m_fsoType != SPFileSystemObjectType.Invalid)
			{
				request.SetVar(url, "Type", Convert.ToString((int)this.m_fsoType, CultureInfo.InvariantCulture));
			}
			if (this.m_fsoSortType != SPFileSystemObjectType.Invalid)
			{
				request.SetVar(url, "SortBehavior", Convert.ToString((int)this.m_fsoSortType, CultureInfo.InvariantCulture));
			}
			if (this.ModerationInformation == null || !this.m_ChangedStatus)
			{
				request.SetVar(url, "ChangeApproval", "FALSE");
				return;
			}
			if (bDocLib && !bMigrate && (this.m_ListDict.Count > 2 || (this.m_ListDict.Count == 2 && !this.m_ListDict.ContainsKey("_ModerationComments"))))
			{
				throw new SPException(SPResource.GetString("ChangeStateError", new object[0]));
			}
			if (!bAdd || !bMigrate)
			{
				SPFile file = this.File;
				if (file != null && (file.CheckOutType == SPFile.SPCheckOutType.Online || file.CheckOutType == SPFile.SPCheckOutType.Offline))
				{
					throw new SPException(SPResource.GetString("ChangeStateCheckoutError", new object[0]));
				}
			}
			request.SetVar(url, "ChangeApproval", "TRUE");
		}

		// Token: 0x0600DB15 RID: 56085 RVA: 0x00560788 File Offset: 0x0055E988
		internal void SetIDForMigration(int id)
		{
			this.m_ID = id;
		}

		// Token: 0x0600DB16 RID: 56086 RVA: 0x00560794 File Offset: 0x0055E994
		internal void MigrationAddOrUpdate(bool bAddNew, bool bIsPublish, Guid newGuidOnAdd, bool bNoVersion, bool suppressAfterEvents, bool isCopy)
		{
			Guid guid = Guid.Empty;
			if (bAddNew && newGuidOnAdd != Guid.Empty)
			{
				guid = newGuidOnAdd;
			}
			this.UpdateInternal(isCopy, false, guid, !isCopy, bIsPublish, bNoVersion, false, false, suppressAfterEvents, false, false);
		}

		// Token: 0x0600DB17 RID: 56087 RVA: 0x005607D4 File Offset: 0x0055E9D4
		internal void Checkout()
		{
			this.UpdateInternal(false, true, Guid.Empty, false, false, false, true, false, false, false, false);
		}

		// Token: 0x0600DB18 RID: 56088 RVA: 0x005607F8 File Offset: 0x0055E9F8
		internal void Checkin()
		{
			this.UpdateInternal(false, false, Guid.Empty, false, false, false, false, true, false, false, false);
		}

		// Token: 0x0600DB19 RID: 56089 RVA: 0x0056081C File Offset: 0x0055EA1C
		[ClientCallableMethod(ReturnThisObjectState = true, CheckObjectVersion = true)]
		[ClientCallableExceptionConstraint(FixedId = "9", Condition = "Operation is not supported.", ErrorType = typeof(InvalidOperationException))]
		[ClientCallableExceptionConstraint(FixedId = "saveconflict", ErrorCode = -2130575305, Condition = "Save Conflict. Your changes conflict with those made concurrently by another user. If you want your changes to be applied, click Back in your Web browser, refresh the page, and resubmit your changes.", ErrorType = typeof(SPException))]
		public override void Update()
		{
			this.UpdateInternal(false, false, Guid.Empty, false, false, false, false, false, false, false, false);
		}

		// Token: 0x0600DB1A RID: 56090 RVA: 0x00560840 File Offset: 0x0055EA40
		public void SystemUpdate()
		{
			this.UpdateInternal(true, false, Guid.Empty, false, false, false, false, false, false, false, false);
		}

		// Token: 0x0600DB1B RID: 56091 RVA: 0x00560864 File Offset: 0x0055EA64
		[ClientCallableExceptionConstraint(FixedId = "saveconflict", ErrorCode = -2130575305, Condition = "Save Conflict. Your changes conflict with those made concurrently by another user. If you want your changes to be applied, click Back in your Web browser, refresh the page, and resubmit your changes.", ErrorType = typeof(SPException))]
		[ClientCallableMethod(Name = "SystemUpdate", ReturnThisObjectState = true, CheckObjectVersion = true)]
		[ClientCallableExceptionConstraint(FixedId = "9", Condition = "Operation is not supported.", ErrorType = typeof(InvalidOperationException))]
		internal void SystemUpdate_Client()
		{
			if (!this.DoesUserHavePermissions(SPBasePermissions.ManageLists))
			{
				Guid guid = Guid.Empty;
				Guid guid2 = Guid.Empty;
				if (this.ParentList != null)
				{
					guid = this.ParentList.ParentWeb.Site.ID;
					guid2 = this.ParentList.ID;
				}
				ULS.SendTraceTag(21631381U, ULSCat.msoulscat_WSS_Auth, ULSTraceLevel.Medium, "SystemUpdate_Client: Identity does not have ManageLists. This will result in access denied. SiteId: {0} ListId: {1} ItemId {2}", new object[]
				{
					guid.ToString(),
					guid2.ToString(),
					this.m_ID
				});
			}
			this.CheckPermissions(SPBasePermissions.ManageLists);
			this.SystemUpdate();
		}

		// Token: 0x0600DB1C RID: 56092 RVA: 0x00560918 File Offset: 0x0055EB18
		public void SystemUpdate(bool incrementListItemVersion)
		{
			this.UpdateInternal(true, !incrementListItemVersion, Guid.Empty, false, false, false, false, false, false, false, false);
		}

		// Token: 0x0600DB1D RID: 56093 RVA: 0x00560940 File Offset: 0x0055EB40
		[ClientCallable]
		public void UpdateOverwriteVersion()
		{
			this.UpdateInternal(false, false, Guid.Empty, false, false, true, false, false, false, true, false);
		}

		// Token: 0x0600DB1E RID: 56094 RVA: 0x00560964 File Offset: 0x0055EB64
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
			this.SetFieldValuesFromRequestValues(this.ParentList, RESTfulUpdateOperationContext.Current.RequestValues, false, RESTfulUpdateOperationContext.Current.EnforceDataValidation);
			this.Update();
		}

		// Token: 0x0600DB1F RID: 56095 RVA: 0x005609B8 File Offset: 0x0055EBB8
		internal void SetFieldValuesFromRequestValues(SPList list, NamedClientValueCollection requestValues, bool bCreate, bool bEnforceDataValidation)
		{
			SPListItemEntityMetadata splistItemEntityMetadata = new SPListItemEntityMetadata(list);
			bool flag = false;
			DateTime dateTime = DateTime.MaxValue;
			DateTime dateTime2 = DateTime.MaxValue;
			string text = null;
			string text2 = null;
			string text3 = null;
			foreach (SPListItemEntityScalarPropertyInfo splistItemEntityScalarPropertyInfo in splistItemEntityMetadata.ScalarFieldPropInfos)
			{
				ClientValue clientValue;
				if ((!splistItemEntityScalarPropertyInfo.PropertyInfo.ReadOnly || (bCreate && this.AllowReadonlyFieldValueUpdateInItemCreation(splistItemEntityScalarPropertyInfo.PropertyInfo.OriginalName, list))) && requestValues.TryGetValue(splistItemEntityScalarPropertyInfo.PropertyInfo.Name, out clientValue) && clientValue != null)
				{
					SPField fieldByInternalName = list.Fields.GetFieldByInternalName(splistItemEntityScalarPropertyInfo.PropertyInfo.OriginalName, false);
					if (fieldByInternalName != null)
					{
						if (clientValue.IsNull != null && clientValue.IsNull.Value)
						{
							this.SetFieldValueFromClientCore(fieldByInternalName.InternalName, null, false, bEnforceDataValidation);
						}
						else
						{
							object obj = clientValue.ConvertTo(splistItemEntityScalarPropertyInfo.PropertyInfo.PropertyType);
							this.SetFieldValueFromClientCore(fieldByInternalName.InternalName, obj, false, bEnforceDataValidation);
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
					}
				}
			}
			if (flag)
			{
				if (DateTime.MaxValue != dateTime && !string.IsNullOrEmpty(text))
				{
					if (dateTime.Kind == DateTimeKind.Utc)
					{
						dateTime = SPContext.Current.RegionalSettings.TimeZone.UTCToLocalTime(dateTime);
					}
					DateTime dateTime3 = new DateTime(dateTime.Year, dateTime.Month, dateTime.Day, 0, 0, 0, 0, new GregorianCalendar(), DateTimeKind.Utc);
					this.SetFieldValueFromClientCore(text, dateTime3, false, bEnforceDataValidation);
				}
				if (DateTime.MaxValue != dateTime2 && !string.IsNullOrEmpty(text2))
				{
					if (dateTime2.Kind == DateTimeKind.Utc)
					{
						dateTime2 = SPContext.Current.RegionalSettings.TimeZone.UTCToLocalTime(dateTime2);
					}
					DateTime dateTime4 = new DateTime(dateTime2.Year, dateTime2.Month, dateTime2.Day, 23, 59, 0, 0, new GregorianCalendar(), DateTimeKind.Utc);
					this.SetFieldValueFromClientCore(text2, dateTime4, false, bEnforceDataValidation);
				}
				if (!string.IsNullOrEmpty(text3))
				{
					this.SetFieldValueFromClientCore(text3, 0, false, bEnforceDataValidation);
				}
			}
		}

		// Token: 0x0600DB20 RID: 56096 RVA: 0x00560C88 File Offset: 0x0055EE88
		private bool AllowReadonlyFieldValueUpdateInItemCreation(string fieldName, SPList list)
		{
			if (fieldName == "GUID")
			{
				return true;
			}
			SPField fieldByInternalName = list.Fields.GetFieldByInternalName(fieldName, false);
			return fieldByInternalName != null && fieldByInternalName.HasExternalDataSource;
		}

		// Token: 0x0600DB21 RID: 56097 RVA: 0x00560CC0 File Offset: 0x0055EEC0
		internal void SetExtraInfo(string strName, string strValue, string strNamePrefix)
		{
			if (this.m_ExtraSettingsDict == null)
			{
				this.m_ExtraSettingsDict = new Hashtable();
			}
			this.m_ExtraSettingsDict[strNamePrefix + strName] = strValue;
		}

		// Token: 0x0600DB22 RID: 56098 RVA: 0x00560CE8 File Offset: 0x0055EEE8
		private void SetVarFromDict(SPRequest request, string url, Hashtable dict)
		{
			if (dict != null)
			{
				IDictionaryEnumerator enumerator = dict.GetEnumerator();
				while (enumerator.MoveNext())
				{
					object value = enumerator.Value;
					string text;
					if (value == null)
					{
						text = string.Empty;
					}
					else
					{
						text = value.ToString();
					}
					request.SetVar(url, "urn:schemas-microsoft-com:office:office#" + enumerator.Key.ToString(), text);
				}
			}
		}

		// Token: 0x0600DB23 RID: 56099 RVA: 0x00560D3F File Offset: 0x0055EF3F
		internal void SetAsStandardListItem()
		{
			this.m_listItemType = SPListItem.SPListItemType.Standard;
		}

		// Token: 0x0600DB24 RID: 56100 RVA: 0x00560D48 File Offset: 0x0055EF48
		internal void SetAsDiscussionRoot()
		{
			this.m_listItemType = SPListItem.SPListItemType.DiscussionRoot;
		}

		// Token: 0x0600DB25 RID: 56101 RVA: 0x00560D51 File Offset: 0x0055EF51
		internal void SetAsDiscussionReply()
		{
			this.m_listItemType = SPListItem.SPListItemType.DiscussionReply;
		}

		// Token: 0x0600DB26 RID: 56102 RVA: 0x00560D5C File Offset: 0x0055EF5C
		internal void PrepareItemForUpdate(SPWeb web, bool bMigration, out bool bAdd, ref bool bPublish, ref object objAttachmentNames, ref object objAttachmentContents)
		{
			SPRequest request = web.Request;
			string url = web.Url;
			SPResourcePath path = web.Path;
			bool expandRecurrence = this.m_Items.QueryInternal.ExpandRecurrence;
			if (expandRecurrence)
			{
				if (this.m_ExtraSettingsDict == null && !this.IsExceptionId)
				{
					throw new SPException(SPResource.GetString("CannotUpdateRecurrentItems", new object[0]));
				}
				this.m_iIndex = (this.IsInstanceId ? (-1) : this.m_iIndex);
			}
			request.ClearAllVars(url);
			if (this.m_bCSOMSetField)
			{
				request.SetVar(url, "CSOMSetFieldValue", "TRUE");
				this.m_bCSOMSetField = false;
			}
			this.EnsureFieldCollection();
			this.EnsureItemIsValid();
			bAdd = -1 == this.m_iIndex && this.m_bNewItem;
			if (bAdd && !bMigration && this.m_Items.List.BaseType == SPBaseType.DocumentLibrary && this.m_fsoType == SPFileSystemObjectType.File)
			{
				throw new SPException(SPResource.GetString("DocumentLibrary", new object[0]));
			}
			if (bAdd && bMigration && this.m_fsoType == SPFileSystemObjectType.Folder)
			{
				request.SetVar(url, "IgnoreDeletedFields", "TRUE");
			}
			if (!bAdd && WorkflowTaskUpdateMailUtil.FIsWorkflowTask(this))
			{
				string text = null;
				bool flag = this.m_bWorkflowFinalize || (!(bool)this[SPBuiltInFieldId.Completed] && !SPEventManager.EventFiringDisabled);
				if (flag)
				{
					if (this.m_bWorkflowFinalize)
					{
						text = "1";
					}
					else
					{
						try
						{
							PermissionSet permissionSet = new PermissionSet(PermissionState.Unrestricted);
							permissionSet.Demand();
						}
						catch (SecurityException ex)
						{
							SPWorkflowUtility.TraceChannelException(ex);
							throw new SPException(SPResource.GetString("WorkflowTaskUpdateNotAllowedFromUntrustedCode", new object[0]));
						}
						if (this.ParentList.Fields.Contains(SPBuiltInFieldId.WorkflowListId) && this[SPBuiltInFieldId.WorkflowListId] != null && !web.Site.WorkflowManager.WorkflowHasVisibleParentItem(web, SPUtility.ObjectToGuid(this[SPBuiltInFieldId.WorkflowInstanceID])))
						{
							throw new SPException(SPResource.GetString("WorkflowTaskMissingParentItemError", new object[0]));
						}
						if ((int)this[SPBuiltInFieldId.WorkflowVersion] != 1)
						{
							throw new SPException(SPResource.GetString("WorkflowTaskLocked", new object[0]));
						}
						text = ((int)this[SPBuiltInFieldId._UIVersion]).ToString(CultureInfo.InvariantCulture);
					}
					this.m_bWorkflowFinalize = false;
				}
				string text2 = this.GenerateEmailBody(bAdd);
				if (text2 != null)
				{
					request.SetVar(url, "urn:schemas-microsoft-com:office:office#EmailBody", text2);
				}
				if (flag)
				{
					request.SetVar(url, "urn:schemas-microsoft-com:office:office#WorkflowVersion", text);
				}
			}
			request.SetVar(url, "DatesInGregorian", "TRUE");
			if (this.m_Items.QueryInternal.DatesInUtc)
			{
				request.SetVar(url, "TimesInUTC", "TRUE");
			}
			if ((this.m_strNewFolderName != null || this.m_fsoType == SPFileSystemObjectType.Folder) && this.m_strNewBaseName != null && this.Fields.GetFieldByInternalName("Title", false) != null && this.m_ListDict != null && this.m_ListDict["Title"] == null && (!bMigration || this.m_fsoType != SPFileSystemObjectType.File))
			{
				this.m_ListDict["Title"] = SPResourcePath.GetDecodedUrlOrDefault(this.m_strNewBaseName);
			}
			this.EnsureProgId();
			this.SetVarFromDict(request, url, this.m_ListDict);
			this.SetVarFromDict(request, url, this.m_ExtraSettingsDict);
			if (this.m_strNewFolderName != null)
			{
				request.SetStorePathVar(SPResourcePath.ToStorePath(path), "RootFolder", SPResourcePath.ToStorePath(this.m_strNewFolderName));
			}
			if (this.m_Items.List.BaseType == SPBaseType.DocumentLibrary || this.m_fsoType == SPFileSystemObjectType.Folder || (!bAdd && (!expandRecurrence || !this.IsInstanceId) && (this.m_htProperties != null || (this.m_ListDict != null && this.m_ListDict.ContainsKey("MetaInfo")))))
			{
				this.SetRequiredInfoForUpdateItem(this.m_Items.List.BaseType == SPBaseType.DocumentLibrary, bAdd, bMigration);
			}
			else if (this.ModerationInformation != null && this.m_ChangedStatus)
			{
				request.SetVar(url, "ChangeApproval", "TRUE");
				if (this.ModerationInformation.Status == SPModerationStatusType.Approved && bMigration)
				{
					bPublish = true;
				}
			}
			if (!bAdd && !this.HasExternalDataSource)
			{
				if (!this.m_ChangedStatus)
				{
					this.m_OldModStatus = Convert.ToInt32(this["_ModerationStatus"], CultureInfo.InvariantCulture);
				}
				request.SetVar(url, "owshiddenmodstatus", this.m_OldModStatus.ToString(CultureInfo.InvariantCulture));
				request.SetVar(url, "owsitemlevel", Convert.ToString(this["_Level"], CultureInfo.InvariantCulture));
				SPResourcePath spresourcePath = SPResourcePath.FromDecodedUrl((string)this.GetValue("FileRef"));
				if (!string.IsNullOrEmpty(SPResourcePath.GetDecodedUrlOrDefault(spresourcePath)))
				{
					request.SetStorePathVar(SPResourcePath.ToStorePath(path), "owsfileref", SPResourcePath.ToStorePath(spresourcePath));
				}
			}
			if (SPMeeting.IsMeetingWorkspaceWeb(web))
			{
				web.MeetingInformation.InitInstanceInfo();
			}
			if (this.m_Attachments != null)
			{
				request.SetVar(url, "attachmentsToBeRecycledFromServer", this.Attachments.FilesToBeRecycled);
				request.SetVar(url, "attachmentsToBeDeletedFromServer", this.Attachments.FilesToBeDeleted);
				request.SetVar(url, "attachmentNamesToBeRecycledFromServer", this.Attachments.FileNamesToBeRecycled);
				request.SetVar(url, "attachmentNamesToBeDeletedFromServer", this.Attachments.FileNamesToBeDeleted);
				objAttachmentNames = this.Attachments.FileNamesToBeAdded;
				objAttachmentContents = this.Attachments.FileContentsToBeAdded;
			}
			if ((!expandRecurrence || !this.IsInstanceId) && this.m_htProperties != null)
			{
				SPUtility.UpdateArrayFromHashtable(ref this.m_PropertyArray, this.m_htProperties);
			}
		}

		// Token: 0x0600DB27 RID: 56103 RVA: 0x005612E4 File Offset: 0x0055F4E4
		internal void DirtyListItemAfterUpdate(bool failed, bool bAdd, bool bMigration, int ulID)
		{
			if ((!bAdd || !bMigration) && this.File != null)
			{
				uint num = 0U;
				bool flag = false;
				if (this.m_copyDests != null && this.m_copyDests.IsDirty)
				{
					flag = true;
					num = this.m_copyDests.Update();
				}
				if (this.m_mskdFlds != null && this.m_mskdFlds.IsDirty)
				{
					if (flag)
					{
						this.m_mskdFlds.Update(num);
					}
					else
					{
						this.m_mskdFlds.Update();
					}
				}
			}
			if (failed)
			{
				return;
			}
			if (bAdd || this.m_Items.QueryInternal.ExpandRecurrence)
			{
				this.m_bNewItem = false;
				this.m_ID = ulID;
				bool flag2 = this.ListItems.QueryInternal != null && this.ListItems.QueryInternal.DatesInUtc;
				this.m_Items.SetListItemsStateAsDirty();
				SPFolder spfolder = null;
				if (this.m_strNewFolderName != null)
				{
					SPUtility.RecordFolderCreated();
					spfolder = new SPFolder(this.Web, this.m_strNewFolderName, true, Guid.Empty);
				}
				this.m_Items = new SPListItemCollection(this.m_Items.List, SPQuery.TrivialItemQuery(this.m_ID, spfolder, false));
				this.m_ItemsFallback = null;
				this.m_Items.QueryInternal.DatesInUtc = flag2;
				if (this.m_bCtSwitched)
				{
					this.m_bCtSwitched = false;
				}
			}
			else
			{
				this.Web.Request.ClearAllVars(this.Web.Url);
				if (bMigration && !this.m_bCtSwitched)
				{
					this.SetValue("owshiddenversion", -1, false);
					return;
				}
				if (this.m_bCtSwitched && this.FileSystemObjectType == SPFileSystemObjectType.Folder)
				{
					this.m_Items.InvalidateFieldMap();
					this.m_Items.SetOnlyListItemsStateAsDirty();
					this.m_bCtSwitched = false;
					this.m_ItemsFallback = null;
				}
				this.m_Items.SetListItemStateAsDirty(this.m_iIndex);
			}
			this.DirtyItem();
			if (this.Web.UIVersion < 15 && this.m_listItemType == SPListItem.SPListItemType.DiscussionReply && bAdd)
			{
				DiscussionListHelpers.HandleDiscussionItemAdded(this.Web, this);
			}
		}

		// Token: 0x0600DB28 RID: 56104 RVA: 0x005614D8 File Offset: 0x0055F6D8
		internal void AddOrUpdateItem(bool bAdd, bool bSystem, bool bPreserveItemVersion, bool bNoVersion, bool bMigration, bool bPublish, bool bCheckOut, bool bCheckin, Guid newGuidOnAdd, ref int ulID, ref object objAttachmentNames, ref object objAttachmentContents, bool suppressAfterEvents)
		{
			this.AddOrUpdateItem(bAdd, bSystem, bPreserveItemVersion, bNoVersion, bMigration, bPublish, bCheckOut, bCheckin, newGuidOnAdd, ref ulID, ref objAttachmentNames, ref objAttachmentContents, suppressAfterEvents, null, false, false);
		}

		// Token: 0x0600DB29 RID: 56105 RVA: 0x00561508 File Offset: 0x0055F708
		internal void AddOrUpdateItem(bool bAdd, bool bSystem, bool bPreserveItemVersion, bool bNoVersion, bool bMigration, bool bPublish, bool bCheckOut, bool bCheckin, Guid newGuidOnAdd, ref int ulID, ref object objAttachmentNames, ref object objAttachmentContents, bool suppressAfterEvents, string filename, bool bPreserveItemUIVersion, bool bNoDemote)
		{
			if (!bAdd && this.ParentList != null)
			{
				this.ParentList.LogByTemplate(SPList.ListUsageKind.ItemSet);
			}
			if (!this.HasExternalDataSource)
			{
				SPWeb web = this.Web;
				SPRequest request = web.Request;
				string url = web.Url;
				ulID = Convert.ToInt32(this.ID);
				string text = null;
				Guid guid = Guid.Empty;
				Guid guid2 = Guid.Empty;
				string text2 = null;
				if (bAdd)
				{
					if (newGuidOnAdd != Guid.Empty)
					{
						guid2 = newGuidOnAdd;
					}
					try
					{
						guid = this.ItemGuid;
						if (guid != Guid.Empty)
						{
							text2 = guid.ToString("B").ToUpper(CultureInfo.InvariantCulture);
						}
						goto IL_010F;
					}
					catch
					{
						goto IL_010F;
					}
				}
				this.m_ID = ulID;
				text = this.GetValue("owshiddenversion").ToString();
				IL_010F:
				SPSecurity.SetListInHttpContext(HttpContext.Current, this.m_Items.List.InternalName);
				SPContext spcontext = null;
				try
				{
					spcontext = SPContext.Current;
				}
				catch (InvalidOperationException)
				{
				}
				if (bAdd)
				{
					request.SetVar(url, "EventProperty#" + SPEventManager.FileSystemObjectTypePropertyName, this.m_fsoType.ToString());
				}
				if (spcontext != null && spcontext.ContentTypeSetInQueryString && bAdd)
				{
					if (this.ContentTypeId != SPContentTypeId.Empty)
					{
						request.SetVar(url, "LastUsedContentTypeId", this.ContentTypeId.ToString());
					}
					SPContentType spcontentType = null;
					try
					{
						spcontentType = spcontext.ContentType;
					}
					catch (InvalidOperationException)
					{
					}
					if (spcontentType != null)
					{
						SPContentTypeId id = spcontentType.Id;
						if (id != SPContentTypeId.Empty)
						{
							request.SetVar(url, "urn:schemas-microsoft-com:office:office#ContentTypeId", id.ToString());
						}
					}
				}
				bool flag = request.SetDisableAfterEvents(suppressAfterEvents);
				SP2DSafeArrayWriter sp2DSafeArrayWriter = new SP2DSafeArrayWriter();
				SP2DSafeArrayWriter sp2DSafeArrayWriter2 = new SP2DSafeArrayWriter();
				SP2DSafeArrayWriter sp2DSafeArrayWriter3 = new SP2DSafeArrayWriter();
				try
				{
					using (bSystem ? SPAuditLog.SuppressActivityLoggingScope.CreateGlobalSuppression() : null)
					{
						request.AddOrUpdateItem(url, this.m_Items.List.InternalName, bAdd, bSystem, bPreserveItemVersion, bPreserveItemUIVersion, bNoVersion, bNoDemote, ref ulID, ref text2, guid2, guid2 != Guid.Empty, text, ref objAttachmentNames, ref objAttachmentContents, ref this.m_PropertyArray, bCheckOut, bCheckin, this.UnrestrictedUpdate, bMigration, bPublish, filename, sp2DSafeArrayWriter, sp2DSafeArrayWriter2, sp2DSafeArrayWriter3);
					}
				}
				catch (PathTooLongException ex)
				{
					throw new SPException(ex.Message);
				}
				catch (SPException ex2)
				{
					int errorCode = ex2.ErrorCode;
					if (errorCode <= -2130575282)
					{
						if (errorCode == -2147024872)
						{
							throw new SPException(SPResource.GetString("AttachmentsTooBigError", new object[0]), ex2.ErrorCode);
						}
						if (errorCode != -2147023080 && errorCode != -2130575282)
						{
							goto IL_03E5;
						}
					}
					else if (errorCode <= -2130575159)
					{
						if (errorCode == -2130575169)
						{
							SPDuplicateValuesFoundException.SPUniqueFieldsInformation spuniqueFieldsInformation = SPDuplicateValuesFoundException.SPUniqueFieldsInformation.DeserializeFromSafeArray(this.ParentList, sp2DSafeArrayWriter3.DataArray);
							throw new SPDuplicateValuesFoundException(ex2.ErrorCode, spuniqueFieldsInformation);
						}
						switch (errorCode)
						{
						case -2130575163:
						case -2130575162:
						case -2130575161:
							throw new SPListDataValidationException(this.ParentList, ex2.ErrorCode, sp2DSafeArrayWriter.DataArray);
						case -2130575160:
							goto IL_03E5;
						case -2130575159:
						{
							SPInvalidLookupValuesException.SPInvalidLookupFieldsInformation spinvalidLookupFieldsInformation = SPInvalidLookupValuesException.SPInvalidLookupFieldsInformation.DeserializeFromSafeArray(this.ParentList, sp2DSafeArrayWriter2.DataArray);
							throw new SPInvalidLookupValuesException(ex2.ErrorCode, spinvalidLookupFieldsInformation);
						}
						default:
							goto IL_03E5;
						}
					}
					else if (errorCode != -2130245277 && errorCode != -2130239147)
					{
						goto IL_03E5;
					}
					SPUtility.SetupOverQuotaWorkItem(this.ParentList.ParentWeb);
					ULS.SendTraceTag(5637529U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "SpListItem created over quota work item for web {0}", new object[] { this.ParentList.ParentWeb.ID });
					throw;
					IL_03E5:
					throw;
				}
				finally
				{
					request.SetDisableAfterEvents(flag);
				}
				return;
			}
			SPUtility.ValidateFormDigest();
			if (this.m_ListDict == null)
			{
				ULS.SendTraceTag(1680880241U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Verbose, "The item update dictionary is empty. No Add or Update is necessary.");
				return;
			}
			SPListDataSource dataSource = this.ParentList.DataSource;
			if (bAdd)
			{
				this.m_bdcid = dataSource.InsertItem(this, this.m_ListDict);
				return;
			}
			dataSource.UpdateItem(this, this.m_ListDict);
		}

		// Token: 0x0600DB2A RID: 56106 RVA: 0x005619B4 File Offset: 0x0055FBB4
		internal void UpdateInternal(bool bSystem, bool bPreserveItemVersion, Guid newGuidOnAdd, bool bMigration, bool bPublish, bool bNoVersion, bool bCheckOut, bool bCheckin, bool suppressAfterEvents, bool bPreserveItemUIVersion, bool bNoDemote)
		{
			this.UpdateInternal(bSystem, bPreserveItemVersion, newGuidOnAdd, bMigration, bPublish, bNoVersion, bCheckOut, bCheckin, suppressAfterEvents, null, bPreserveItemUIVersion, bNoDemote);
		}

		// Token: 0x0600DB2B RID: 56107 RVA: 0x005619DC File Offset: 0x0055FBDC
		internal void UpdateInternal(bool bSystem, bool bPreserveItemVersion, Guid newGuidOnAdd, bool bMigration, bool bPublish, bool bNoVersion, bool bCheckOut, bool bCheckin, bool suppressAfterEvents, string filename, bool bPreserveItemUIVersion, bool bNoDemote)
		{
			using (SPReliabilityMonitor spreliabilityMonitor = new SPReliabilityMonitor("ListItemUpdate", TaggingUtilities.ReserveTag(4248667U), TaggingUtilities.ReserveTag(4248668U), TaggingUtilities.ReserveTag(4536074U), PCID.SPListItemUpdateStart, PCID.SPListItemUpdateSuccess, SPLogType.Engagement, null))
			{
				try
				{
					ULS.SendTraceTag(3536712U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "SPListItem.UpdateInternal Start");
					if (this.ParentList != null && this.ParentList.BaseTemplate == SPListTemplateType.DiscussionBoard)
					{
						if (this.m_listItemType == SPListItem.SPListItemType.DiscussionRoot && -1 == this.m_iIndex && this.m_bNewItem)
						{
							this.CreateNewDiscussionRoot(bSystem, bPreserveItemVersion, newGuidOnAdd, bMigration, bPublish, bNoVersion, bCheckOut, bCheckin);
							spreliabilityMonitor.Success(null);
							return;
						}
						if (this.Web.UIVersion < 15)
						{
							DiscussionListHelpers.HandleDiscussionItemUpdated(this);
						}
					}
					if (this.m_bNewItem && this.ContentTypeId.IsChildOf(new SPContentTypeId("0x0120D520")))
					{
						this.SortType = SPFileSystemObjectType.File;
					}
					object obj = null;
					object obj2 = null;
					bool flag;
					this.PrepareItemForUpdate(this.Web, bMigration, out flag, ref bPublish, ref obj, ref obj2);
					bool flag2 = false;
					int num = 0;
					try
					{
						this.AddOrUpdateItem(flag, bSystem, bPreserveItemVersion, bNoVersion, bMigration, bPublish, bCheckOut, bCheckin, newGuidOnAdd, ref num, ref obj, ref obj2, suppressAfterEvents, filename, bPreserveItemUIVersion, bNoDemote);
					}
					catch (SPException)
					{
						flag2 = true;
						throw;
					}
					finally
					{
						this.DirtyListItemAfterUpdate(flag2, flag, bMigration, num);
					}
					spreliabilityMonitor.Success(null);
				}
				catch (Exception ex)
				{
					if (ex is SPException)
					{
						SPException ex2 = ex as SPException;
						if (ex2 is SPListDataValidationException)
						{
							spreliabilityMonitor.ExpectedFailure(TaggingUtilities.ReserveTag(4536065U), ex, null);
						}
						else if (ex2 is SPDuplicateValuesFoundException)
						{
							spreliabilityMonitor.ExpectedFailure(TaggingUtilities.ReserveTag(4536066U), ex, null);
						}
						else if (ex2 is SPInvalidPropertyException)
						{
							spreliabilityMonitor.ExpectedFailure(TaggingUtilities.ReserveTag(4536067U), ex, null);
						}
						else if (!string.IsNullOrWhiteSpace(ex2.Message) && ex2.Message.Equals(SPResource.GetString("DocumentLibrary", new object[0]), StringComparison.CurrentCulture))
						{
							spreliabilityMonitor.ExpectedFailure(TaggingUtilities.ReserveTag(6112517U), ex, null);
						}
						else
						{
							int errorCode = ex2.ErrorCode;
							if (errorCode <= -2130575245)
							{
								if (errorCode <= -2130575305)
								{
									if (errorCode == -2147023080)
									{
										goto IL_03BB;
									}
									switch (errorCode)
									{
									case -2130575339:
										break;
									case -2130575338:
										spreliabilityMonitor.ExpectedFailure(TaggingUtilities.ReserveTag(4536069U), ex, null);
										goto IL_0440;
									case -2130575337:
										goto IL_0440;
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
										spreliabilityMonitor.ExpectedFailure(TaggingUtilities.ReserveTag(4536072U), ex, null);
										goto IL_0440;
									default:
										switch (errorCode)
										{
										case -2130575306:
											spreliabilityMonitor.ExpectedFailure(TaggingUtilities.ReserveTag(7648595U), ex, null);
											goto IL_0440;
										case -2130575305:
											break;
										default:
											goto IL_0440;
										}
										break;
									}
								}
								else if (errorCode <= -2130575276)
								{
									if (errorCode == -2130575282)
									{
										goto IL_03BB;
									}
									if (errorCode != -2130575276)
									{
										goto IL_0440;
									}
									spreliabilityMonitor.ExpectedFailure(TaggingUtilities.ReserveTag(4536070U), ex, null);
									goto IL_0440;
								}
								else
								{
									if (errorCode == -2130575257)
									{
										goto IL_038B;
									}
									if (errorCode != -2130575245)
									{
										goto IL_0440;
									}
									spreliabilityMonitor.ExpectedFailure(TaggingUtilities.ReserveTag(6112518U), ex, null);
									goto IL_0440;
								}
							}
							else if (errorCode <= -2130246326)
							{
								if (errorCode == -2130247151)
								{
									goto IL_038B;
								}
								if (errorCode == -2130247057)
								{
									spreliabilityMonitor.ExpectedFailure(TaggingUtilities.ReserveTag(5615885U), ex, null);
									goto IL_0440;
								}
								if (errorCode != -2130246326)
								{
									goto IL_0440;
								}
							}
							else if (errorCode <= -2130245361)
							{
								if (errorCode == -2130245374)
								{
									goto IL_038B;
								}
								switch (errorCode)
								{
								case -2130245363:
									goto IL_038B;
								case -2130245362:
									goto IL_0440;
								case -2130245361:
									spreliabilityMonitor.ExpectedFailure(TaggingUtilities.ReserveTag(9286111U), ex, null);
									goto IL_0440;
								default:
									goto IL_0440;
								}
							}
							else
							{
								if (errorCode != -2130245277 && errorCode != -2130239147)
								{
									goto IL_0440;
								}
								goto IL_03BB;
							}
							spreliabilityMonitor.ExpectedFailure(TaggingUtilities.ReserveTag(4536068U), ex, null);
							goto IL_0440;
							IL_038B:
							spreliabilityMonitor.ExpectedFailure(TaggingUtilities.ReserveTag(4536071U), ex, null);
							goto IL_0440;
							IL_03BB:
							spreliabilityMonitor.ExpectedFailure(TaggingUtilities.ReserveTag(4845984U), ex, null);
						}
					}
					else if (ex is UnauthorizedAccessException)
					{
						spreliabilityMonitor.ExpectedFailure(TaggingUtilities.ReserveTag(4536073U), ex, null);
					}
					IL_0440:
					spreliabilityMonitor.UnexpectedFailure(ex, null);
					throw;
				}
			}
		}

		// Token: 0x0600DB2C RID: 56108 RVA: 0x00561F30 File Offset: 0x00560130
		private void CreateNewDiscussionRoot(bool bSystem, bool bPreserveItemVersion, Guid newGuidOnAdd, bool bMigration, bool bPublish, bool bNoVersion, bool bCheckOut, bool bCheckin)
		{
			ULS.SendTraceTag(3465311U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Monitorable, "SPListItem.CreateNewDiscussionRoot: begin");
			this.m_listItemType = SPListItem.SPListItemType.Standard;
			if (this.Web.UIVersion < 15)
			{
				DiscussionListHelpers.HandleDiscussionItemAdded(this.Web, this);
			}
			string text = this.Name;
			if (string.IsNullOrEmpty(text))
			{
				text = this.Title;
			}
			if (!string.IsNullOrEmpty(text))
			{
				text = SPUtility.SanitizeFilenameAndTruncate(text, string.Empty, SPGlobal.MAX_LEAFNAME_LENGTH + 1, !SPUtilityInternal.AllowPoundPercentInPathKillSwitchActivated() && this.Web.IsPoundPercentLegalInStorePath);
			}
			if (string.IsNullOrEmpty(text))
			{
				text = SPResource.GetString("NoTitle", new object[0]);
			}
			SPUtility.AddUniqueFile<bool>(text, string.Empty, SPGlobal.MAX_LEAFNAME_LENGTH, !SPUtilityInternal.AllowPoundPercentInPathKillSwitchActivated() && this.Web.IsPoundPercentLegalInStorePath, delegate(string name)
			{
				ULS.SendTraceTag(3465312U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Monitorable, "SPListItem.CreateNewDiscussionRoot: AddUniqueFile Delegate begin");
				this.Name = name;
				this.UpdateInternal(bSystem, bPreserveItemVersion, newGuidOnAdd, bMigration, bPublish, bNoVersion, bCheckOut, bCheckin, false, false, false);
				ULS.SendTraceTag(3465313U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Monitorable, "SPListItem.CreateNewDiscussionRoot: AddUniqueFile Delegate success");
				return true;
			});
			ULS.SendTraceTag(3465314U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Monitorable, "SPListItem.CreateNewDiscussionRoot: success");
		}

		// Token: 0x0600DB2D RID: 56109 RVA: 0x00562066 File Offset: 0x00560266
		internal void DirtyWorkflowsCache()
		{
			if (this.m_workflows != null)
			{
				this.m_workflows.MakeDirty();
			}
		}

		// Token: 0x1700438E RID: 17294
		// (get) Token: 0x0600DB2E RID: 56110 RVA: 0x0056207B File Offset: 0x0056027B
		public SPWorkflowCollection Workflows
		{
			get
			{
				if (this.m_workflows == null)
				{
					this.m_workflows = SPGlobal.WorkflowManager.GetItemWorkflows(this, null);
				}
				return this.m_workflows;
			}
		}

		// Token: 0x1700438F RID: 17295
		// (get) Token: 0x0600DB2F RID: 56111 RVA: 0x0056209D File Offset: 0x0056029D
		public SPWorkflowTaskCollection Tasks
		{
			get
			{
				return SPGlobal.WorkflowManager.GetItemTasks(this, null);
			}
		}

		// Token: 0x17004390 RID: 17296
		// (get) Token: 0x0600DB30 RID: 56112 RVA: 0x005620AB File Offset: 0x005602AB
		internal bool DirtyListWorkflowAssociatons
		{
			get
			{
				return this.ParentList.WorkflowsAssociated && this.ParentList.WorkflowAssociations.IsDirty;
			}
		}

		// Token: 0x17004391 RID: 17297
		// (get) Token: 0x0600DB31 RID: 56113 RVA: 0x005620CC File Offset: 0x005602CC
		internal bool DirtyContentTypeWorkflowAssociatons
		{
			get
			{
				if (this.ParentList.WorkflowsAssociated && this.ContentTypeId.Length > 0)
				{
					SPContentType contentType = this.ContentType;
					return contentType != null && contentType.WorkflowAssociations.IsDirty;
				}
				return false;
			}
		}

		// Token: 0x17004392 RID: 17298
		// (get) Token: 0x0600DB32 RID: 56114 RVA: 0x00562110 File Offset: 0x00560310
		internal bool DirtyWorkflows
		{
			get
			{
				return this.ParentList.WorkflowsAssociated && (this.m_workflows == null || this.m_workflows.IsDirty);
			}
		}

		// Token: 0x0600DB33 RID: 56115 RVA: 0x00562136 File Offset: 0x00560336
		public void EnsureWorkflowInformation()
		{
			this.EnsureWorkflowInformation(true, true);
		}

		// Token: 0x0600DB34 RID: 56116 RVA: 0x00562140 File Offset: 0x00560340
		public void EnsureWorkflowInformation(bool retrieveAssociations, bool retrieveWorkflows)
		{
			SPListItem.GWFDI gwfdi = SPListItem.GWFDI.None;
			if (retrieveAssociations && this.DirtyListWorkflowAssociatons)
			{
				gwfdi |= SPListItem.GWFDI.ListAssoc;
			}
			if (retrieveAssociations && this.DirtyContentTypeWorkflowAssociatons)
			{
				gwfdi |= SPListItem.GWFDI.CTAssoc;
			}
			if (retrieveWorkflows && this.DirtyWorkflows)
			{
				gwfdi |= SPListItem.GWFDI.Workflows;
			}
			if (gwfdi != SPListItem.GWFDI.None)
			{
				uint num = 0U;
				uint num2 = 0U;
				object obj = null;
				uint num3 = 0U;
				uint num4 = 0U;
				object obj2 = null;
				uint num5 = 0U;
				uint num6 = 0U;
				object obj3 = null;
				SPRequest request = this.Web.Request;
				request.GetWorkflowDataForItemAsSafeArrays(this.Web.Url, this.ParentList.InternalName, this.ID, this.ContentTypeId.ToByteArray(), (int)gwfdi, 4095, 0, out num, out num2, out obj, out num3, out num4, out obj2, out num5, out num6, out obj3);
				if ((gwfdi & SPListItem.GWFDI.ListAssoc) != SPListItem.GWFDI.None)
				{
					((SPListWorkflowAssociationCollection)this.ParentList.WorkflowAssociations).InitFromArrData(num, num2, obj);
				}
				if ((gwfdi & SPListItem.GWFDI.CTAssoc) != SPListItem.GWFDI.None)
				{
					((SPContentTypeWorkflowAssociationCollection)this.ContentType.WorkflowAssociations).InitFromArrData(num3, num4, obj2);
				}
				if ((gwfdi & SPListItem.GWFDI.Workflows) != SPListItem.GWFDI.None)
				{
					if (this.m_workflows == null)
					{
						this.m_workflows = new SPWorkflowCollection(this);
					}
					this.m_workflows.InitFromArrData(num5, num6, obj3);
				}
			}
		}

		// Token: 0x0600DB35 RID: 56117 RVA: 0x0056225C File Offset: 0x0056045C
		private Guid DeleteCore(DeleteOp deleteOp, bool ignoreCompliancePolicy = false)
		{
			if (this.m_Items.QueryInternal.ExpandRecurrence)
			{
				throw new SPException(SPResource.GetString("CannotUpdateRecurrentItems", new object[0]));
			}
			Guid guid2;
			using (SPReliabilityMonitor spreliabilityMonitor = new SPReliabilityMonitor("ListItemDelete", TaggingUtilities.ReserveTag(4248670U), TaggingUtilities.ReserveTag(4248671U), TaggingUtilities.ReserveTag(4536078U), SPLogType.Engagement, null))
			{
				try
				{
					if (this.ParentList.BaseType == SPBaseType.DocumentLibrary)
					{
						this.m_Items.SetFileRefForDeleteDocLibItem(this);
					}
					else if (this.Web.UIVersion < 15 && this.ParentList.BaseTemplate == SPListTemplateType.DiscussionBoard)
					{
						DiscussionListHelpers.HandleDiscussionItemDeleted(this.Web, this.ParentList, this);
					}
					SPSecurity.SetListInHttpContext(HttpContext.Current, this.ParentList.InternalName);
					bool isDirty = this.m_Items.IsDirty;
					this.m_Items.SetIsDirty(false);
					if (this.ContentType != null && this.ContentType.Name != null)
					{
						this.Web.Request.SetVar(this.Web.Url, "EventContentTypeName", this.ContentType.Name);
					}
					if (isDirty)
					{
						this.m_Items.SetIsDirty(isDirty);
					}
					Guid guid;
					this.Web.Request.DeleteItem(this.Web.Url, this.ParentList.InternalName, this.ID, (uint)deleteOp, this.UnrestrictedUpdate, ignoreCompliancePolicy, out guid);
					this.m_Items.SetListItemsStateAsDirty();
					this.m_bDirtyItem = true;
					this.m_ItemsFallback = null;
					spreliabilityMonitor.Success(null);
					guid2 = guid;
				}
				catch (Exception ex)
				{
					if (ex is SPException)
					{
						SPException ex2 = ex as SPException;
						int errorCode = ex2.ErrorCode;
						if (errorCode != -2130575338)
						{
							if (errorCode == -2130575306)
							{
								spreliabilityMonitor.ExpectedFailure(TaggingUtilities.ReserveTag(4536075U), ex, null);
							}
						}
						else
						{
							spreliabilityMonitor.ExpectedFailure(TaggingUtilities.ReserveTag(4536076U), ex, null);
						}
					}
					else if (ex is UnauthorizedAccessException)
					{
						spreliabilityMonitor.ExpectedFailure(TaggingUtilities.ReserveTag(4536077U), ex, null);
					}
					spreliabilityMonitor.UnexpectedFailure(ex, null);
					throw;
				}
			}
			return guid2;
		}

		// Token: 0x0600DB36 RID: 56118 RVA: 0x0056249C File Offset: 0x0056069C
		[ClientCallableExceptionConstraint(FixedId = "4", Condition = "Operation is not supported.Cannot find the Entity Instance to delete.", ErrorType = typeof(InvalidOperationException))]
		[ClientCallableMethod(Name = "DeleteObject", RemoveThisObjectFromParentCollection = true)]
		public override void Delete()
		{
			if (this.HasExternalDataSource)
			{
				SPUtility.ValidateFormDigest();
				string text = (string)this.GetValue("BdcIdentity");
				SPListDataSource dataSource = this.ParentList.DataSource;
				dataSource.DeleteItem(text);
				return;
			}
			this.DeleteCore(DeleteOp.Delete, false);
		}

		// Token: 0x0600DB37 RID: 56119 RVA: 0x005624E8 File Offset: 0x005606E8
		internal void DeleteByRetention()
		{
			if (!this.Web.CurrentUser.UserToken.IsSystemAccount)
			{
				ULS.SendTraceTag(24508321U, ULSCat.msoulscat_WSS_Files, ULSTraceLevel.Unexpected, "Delete  with ignoreCompliancePolicy for file {0} by non-admin user", new object[] { this.Url });
				throw new UnauthorizedAccessException(SPResource.GetString("NeedToBeSiteAdmin", new object[0]));
			}
			if (this.HasExternalDataSource)
			{
				SPExternalList.ThrowNotSupportedExceptionForMethod("DeleteByRetention", base.GetType());
			}
			this.DeleteCore(DeleteOp.Delete, true);
		}

		// Token: 0x0600DB38 RID: 56120 RVA: 0x0056256A File Offset: 0x0056076A
		[ClientCallableMethod(RemoveThisObjectFromParentCollection = true)]
		[ClientCallableExceptionConstraint(FixedId = "3", Condition = "Method 'Recycle' is not supported on Microsoft.SharePoint.SPListItem for external lists.", ErrorType = typeof(NotSupportedException))]
		[ClientCallableExceptionConstraint(FixedId = "2", ErrorCode = -2130575338, Condition = "Item does not exist.The page you selected contains an item that does not exist.  It may have been deleted by another user.", ErrorType = typeof(SPException))]
		public Guid Recycle()
		{
			if (this.HasExternalDataSource)
			{
				SPExternalList.ThrowNotSupportedExceptionForMethod("Recycle", base.GetType());
			}
			return this.DeleteCore(DeleteOp.Recycle, false);
		}

		// Token: 0x0600DB39 RID: 56121 RVA: 0x0056258C File Offset: 0x0056078C
		internal Guid RecycleByRetention()
		{
			if (!this.Web.CurrentUser.UserToken.IsSystemAccount)
			{
				ULS.SendTraceTag(24508322U, ULSCat.msoulscat_WSS_Files, ULSTraceLevel.Unexpected, "Recycle  with ignoreCompliancePolicy for file {0} by non-admin user", new object[] { this.Url });
				throw new UnauthorizedAccessException(SPResource.GetString("NeedToBeSiteAdmin", new object[0]));
			}
			if (this.HasExternalDataSource)
			{
				SPExternalList.ThrowNotSupportedExceptionForMethod("RecycleByRetention", base.GetType());
			}
			return this.DeleteCore(DeleteOp.Recycle, true);
		}

		// Token: 0x0600DB3A RID: 56122 RVA: 0x0056260D File Offset: 0x0056080D
		public void CopyFrom(string sourceUrl)
		{
			if (sourceUrl == null || sourceUrl.Length == 0)
			{
				throw new ArgumentException();
			}
			if (this.HasExternalDataSource)
			{
				SPExternalList.ThrowNotSupportedExceptionForMethod("CopyFrom", base.GetType());
			}
			SPCopy.CopyIntoItem(SPResourcePath.FromNonCanonicalUrl(sourceUrl), this);
		}

		// Token: 0x0600DB3B RID: 56123 RVA: 0x00562644 File Offset: 0x00560844
		public void CopyFrom(string sourceUrl, Hashtable properties, byte[] stream)
		{
			if (sourceUrl == null || sourceUrl.Length == 0 || properties == null || stream == null)
			{
				throw new ArgumentException();
			}
			if (this.HasExternalDataSource)
			{
				SPExternalList.ThrowNotSupportedExceptionForMethod("CopyFrom", base.GetType());
			}
			using (Stream stream2 = new MemoryStream(stream))
			{
				SPCopy.CopyIntoItem(sourceUrl, this, properties, stream2, true, SPFileCollectionAddParameters.Empty);
			}
		}

		// Token: 0x0600DB3C RID: 56124 RVA: 0x005626B4 File Offset: 0x005608B4
		public void CopyTo(string destinationUrl)
		{
			if (destinationUrl == null || destinationUrl.Length == 0)
			{
				throw new ArgumentException();
			}
			if (this.HasExternalDataSource)
			{
				SPExternalList.ThrowNotSupportedExceptionForMethod("CopyTo", base.GetType());
			}
			SPCopy.CopyIntoItem(this, SPResourcePath.FromNonCanonicalUrl(destinationUrl));
		}

		// Token: 0x0600DB3D RID: 56125 RVA: 0x005626EB File Offset: 0x005608EB
		public static void Copy(string sourceUrl, string destinationUrl)
		{
			if (sourceUrl == null || sourceUrl.Length == 0 || destinationUrl == null || destinationUrl.Length == 0)
			{
				throw new ArgumentException();
			}
			SPCopy.CopyIntoItem(sourceUrl, destinationUrl);
		}

		// Token: 0x0600DB3E RID: 56126 RVA: 0x00562710 File Offset: 0x00560910
		public static void Copy(string sourceUrl, string destinationUrl, Hashtable properties, byte[] stream)
		{
			if (sourceUrl == null || sourceUrl.Length == 0 || destinationUrl == null || destinationUrl.Length == 0 || properties == null || stream == null)
			{
				throw new ArgumentException();
			}
			using (Stream stream2 = new MemoryStream(stream))
			{
				SPCopy.CopyIntoItem(SPResourcePath.FromNonCanonicalUrl(sourceUrl), SPResourcePath.FromNonCanonicalUrl(destinationUrl), properties, stream2);
			}
		}

		// Token: 0x17004393 RID: 17299
		// (get) Token: 0x0600DB3F RID: 56127 RVA: 0x00562778 File Offset: 0x00560978
		public string CopySource
		{
			get
			{
				if (this.HasExternalDataSource)
				{
					return null;
				}
				return (string)this["_CopySource"];
			}
		}

		// Token: 0x0600DB40 RID: 56128 RVA: 0x00562794 File Offset: 0x00560994
		public void UnlinkFromCopySource()
		{
			try
			{
				this.SetValue("_CopySource", "", false);
			}
			catch (ArgumentException)
			{
			}
		}

		// Token: 0x17004394 RID: 17300
		// (get) Token: 0x0600DB41 RID: 56129 RVA: 0x005627C8 File Offset: 0x005609C8
		[ClientCallableProperty(ExcludeFromDefaultRetrieve = true)]
		public override bool HasUniqueRoleAssignments
		{
			get
			{
				return !this.IsNew && base.HasUniqueRoleAssignments;
			}
		}

		// Token: 0x0600DB42 RID: 56130 RVA: 0x005627DC File Offset: 0x005609DC
		private void CalculateEffectivePermMask(SPBasePermissions permIn)
		{
			SPBasePermissions spbasePermissions = SPBasePermissions.ManageLists | SPBasePermissions.AddAndCustomizePages;
			if ((this.ParentList.Flags & 131072UL) != 0UL && (permIn & spbasePermissions) != spbasePermissions)
			{
				permIn &= SPBasePermissions.ViewListItems | SPBasePermissions.OpenItems | SPBasePermissions.ViewVersions | SPBasePermissions.ViewFormPages | SPBasePermissions.Open | SPBasePermissions.ViewPages | SPBasePermissions.CreateSSCSite | SPBasePermissions.BrowseUserInfo | SPBasePermissions.UseClientIntegration | SPBasePermissions.UseRemoteAPIs | SPBasePermissions.CreateAlerts;
			}
			if (this.ParentList is SPDocumentLibrary && ((SPDocumentLibrary)this.ParentList).IsCatalog)
			{
				if ((permIn & spbasePermissions) != spbasePermissions)
				{
					permIn &= SPBasePermissions.ViewListItems | SPBasePermissions.OpenItems | SPBasePermissions.ViewVersions | SPBasePermissions.ViewFormPages | SPBasePermissions.Open | SPBasePermissions.ViewPages | SPBasePermissions.CreateSSCSite | SPBasePermissions.BrowseUserInfo | SPBasePermissions.UseClientIntegration | SPBasePermissions.UseRemoteAPIs | SPBasePermissions.CreateAlerts | SPBasePermissions.EnumeratePermissions;
				}
			}
			else if (this.ParentList.ID == this.Web.UserInfoListId)
			{
				SPContentTypeId spcontentTypeId = (SPContentTypeId)this.GetValue("ContentTypeId");
				bool flag = SPBuiltInContentTypeId.Person.IsParentOf(spcontentTypeId);
				permIn = (SPBasePermissions)this.Web.Request.GetListItemPerm(this.Web.Url, this.ParentList.InternalName, this.ID, flag);
			}
			bool effectivePermMaskCalculated = this.m_EffectivePermMaskCalculated;
			this.m_EffectivePermMask = permIn;
			this.m_EffectivePermMaskCalculated = true;
		}

		// Token: 0x17004395 RID: 17301
		// (get) Token: 0x0600DB43 RID: 56131 RVA: 0x005628D8 File Offset: 0x00560AD8
		public override SPBasePermissions EffectiveBasePermissions
		{
			get
			{
				if (this.IsNew)
				{
					throw new InvalidOperationException();
				}
				if (!this.m_EffectivePermMaskCalculated)
				{
					SPBasePermissions spbasePermissions = SPBasePermissions.FullMask;
					if (this.ParentList != null && this.ParentList.HasExternalDataSource)
					{
						spbasePermissions = this.ParentList.EffectiveBasePermissions;
					}
					else
					{
						string text = this.GetValue("PermMask", false) as string;
						if (!string.IsNullOrEmpty(text) && text.Length > 2)
						{
							text = text.Remove(0, 2);
							spbasePermissions = (SPBasePermissions)ulong.Parse(text, NumberStyles.HexNumber, CultureInfo.InvariantCulture);
						}
					}
					this.CalculateEffectivePermMask(spbasePermissions);
					this.m_EffectivePermMaskCalculated = true;
				}
				return this.m_EffectivePermMask | SPSecurity.PermissionsAdded.Permissions;
			}
		}

		// Token: 0x17004396 RID: 17302
		// (get) Token: 0x0600DB44 RID: 56132 RVA: 0x00562984 File Offset: 0x00560B84
		public SPBasePermissions EffectiveBasePermissionsForUI
		{
			get
			{
				if (!this.ParentList.ReadOnlyUI)
				{
					return this.EffectiveBasePermissions;
				}
				return this.EffectiveBasePermissions & ~(SPBasePermissions.AddListItems | SPBasePermissions.EditListItems | SPBasePermissions.DeleteListItems | SPBasePermissions.ApproveItems | SPBasePermissions.DeleteVersions | SPBasePermissions.CancelCheckout);
			}
		}

		// Token: 0x17004397 RID: 17303
		// (get) Token: 0x0600DB45 RID: 56133 RVA: 0x005629A7 File Offset: 0x00560BA7
		[ClientCallableConstraint(Type = ClientCallableConstraintType.NotNull)]
		[ClientCallableProperty(Name = "EffectiveBasePermissions", ExcludeFromDefaultRetrieve = true)]
		internal SPBasePermissions_Client EffectiveBasePermissions_Client
		{
			get
			{
				return new SPBasePermissions_Client(this.EffectiveBasePermissions);
			}
		}

		// Token: 0x17004398 RID: 17304
		// (get) Token: 0x0600DB46 RID: 56134 RVA: 0x005629B4 File Offset: 0x00560BB4
		[ClientCallableConstraint(Type = ClientCallableConstraintType.NotNull)]
		[ClientCallableProperty(Name = "EffectiveBasePermissionsForUI", ExcludeFromDefaultRetrieve = true)]
		internal SPBasePermissions_Client EffectiveBasePermissionsForUI_Client
		{
			get
			{
				return new SPBasePermissions_Client(this.EffectiveBasePermissionsForUI);
			}
		}

		// Token: 0x17004399 RID: 17305
		// (get) Token: 0x0600DB47 RID: 56135 RVA: 0x005629C4 File Offset: 0x00560BC4
		public override SPSecurableObject FirstUniqueAncestorSecurableObject
		{
			get
			{
				this.InitSecurity();
				if (this.RoleAssignments.Id == this.ParentList.RoleAssignments.Id)
				{
					return this.ParentList.FirstUniqueAncestorSecurableObject;
				}
				if (this.HasUniqueRoleAssignments)
				{
					return this;
				}
				return this.Web.GetFolder(this.m_strPermUrl).Item;
			}
		}

		// Token: 0x0600DB48 RID: 56136 RVA: 0x00562A25 File Offset: 0x00560C25
		public bool DoesUserHavePermissionsForUI(SPBasePermissions permissionMask)
		{
			return permissionMask == SPBasePermissions.EmptyMask || (this.EffectiveBasePermissionsForUI & permissionMask) == permissionMask;
		}

		// Token: 0x0600DB49 RID: 56137 RVA: 0x00562A39 File Offset: 0x00560C39
		public bool DoesUserHavePermissions(SPUser user, SPBasePermissions permissionMask)
		{
			if (this.IsNew)
			{
				throw new InvalidOperationException();
			}
			return SPUtility.DoesUserHavePermissions(user, permissionMask, this);
		}

		// Token: 0x0600DB4A RID: 56138 RVA: 0x00562A51 File Offset: 0x00560C51
		public override SPBasePermissions GetUserEffectivePermissions(string userName)
		{
			if (this.IsNew)
			{
				throw new InvalidOperationException();
			}
			return SPUtility.GetPermissions(userName, this.ParentList.ParentWeb, this, false);
		}

		// Token: 0x0600DB4B RID: 56139 RVA: 0x00562A74 File Offset: 0x00560C74
		[ClientCallableMethod(Name = "GetUserEffectivePermissions", OperationType = OperationType.Read)]
		internal SPBasePermissions_Client GetUserEffectivePermissions_Client([ClientCallableConstraint(Type = ClientCallableConstraintType.NotNull)] string userName)
		{
			if (string.IsNullOrEmpty(userName))
			{
				throw new ArgumentNullException("userName");
			}
			return new SPBasePermissions_Client(this.GetUserEffectivePermissions(userName));
		}

		// Token: 0x0600DB4C RID: 56140 RVA: 0x00562A95 File Offset: 0x00560C95
		internal override SPBasePermissions GetUserEffectivePermissionsOptimized(SPUser user)
		{
			if (this.IsNew)
			{
				throw new InvalidOperationException();
			}
			return SPUtility.GetPermissionsOptimized(user, this.ParentList.ParentWeb, this);
		}

		// Token: 0x0600DB4D RID: 56141 RVA: 0x00562AB7 File Offset: 0x00560CB7
		public override SPPermissionInfo GetUserEffectivePermissionInfo(string userName)
		{
			if (this.IsNew)
			{
				throw new InvalidOperationException();
			}
			return SPUtility.GetPermissionInfo(userName, this.ParentList.ParentWeb, this);
		}

		// Token: 0x1700439A RID: 17306
		// (get) Token: 0x0600DB4E RID: 56142 RVA: 0x00562AD9 File Offset: 0x00560CD9
		[SubsetCallableExcludeMember(SubsetCallableExcludeMemberType.UnsupportedSPType)]
		public override SPReusableAcl ReusableAcl
		{
			get
			{
				return this.GetReusableAcl(true, false);
			}
		}

		// Token: 0x0600DB4F RID: 56143 RVA: 0x00562AE4 File Offset: 0x00560CE4
		internal override SPReusableAcl GetReusableAcl(bool requirePermissionCheck, bool useCache)
		{
			if (useCache && !requirePermissionCheck)
			{
				if (this.m_acl == null)
				{
					this.m_acl = new SPReusableAcl(this.Web.Request, this.Web.DefaultUrl, this.SecurableObjectImpl.ScopeId, requirePermissionCheck);
				}
				return this.m_acl;
			}
			return new SPReusableAcl(this.Web.Request, this.Web.DefaultUrl, this.SecurableObjectImpl.ScopeId, requirePermissionCheck);
		}

		// Token: 0x1700439B RID: 17307
		// (get) Token: 0x0600DB50 RID: 56144 RVA: 0x00562B5C File Offset: 0x00560D5C
		[ClientCallableProperty(Name = "Client_Title", ExcludeFromDefaultRetrieve = true)]
		public string Title
		{
			get
			{
				object obj = null;
				if (!this.HasExternalDataSource)
				{
					obj = this.GetValue("Title", true, false);
				}
				if (obj == null)
				{
					return string.Empty;
				}
				return (string)obj;
			}
		}

		// Token: 0x1700439C RID: 17308
		// (get) Token: 0x0600DB51 RID: 56145 RVA: 0x00562B90 File Offset: 0x00560D90
		[PoundPercentUnsafe(ID = "bf217e6e-5f10-48d3-8027-d90262c941c3")]
		public string Url
		{
			get
			{
				return SPResourcePath.GetDecodedUrlOrDefault(this.Path);
			}
		}

		// Token: 0x1700439D RID: 17309
		// (get) Token: 0x0600DB52 RID: 56146 RVA: 0x00562BA0 File Offset: 0x00560DA0
		public SPResourcePath Path
		{
			get
			{
				object obj = null;
				if (!this.HasExternalDataSource)
				{
					obj = this.GetValue("FileRef");
				}
				if (obj == null)
				{
					return SPResourcePath.EmptyPath;
				}
				return this.Web.GetWebRelativeUrlFromUrl(SPResourcePath.FromDecodedUrl(obj.ToString()), true, false);
			}
		}

		// Token: 0x1700439E RID: 17310
		// (get) Token: 0x0600DB53 RID: 56147 RVA: 0x00562BE4 File Offset: 0x00560DE4
		public SPFileLevel Level
		{
			get
			{
				if (this.HasExternalDataSource)
				{
					return SPFileLevel.Published;
				}
				int num = (int)this["_Level"];
				return (SPFileLevel)num;
			}
		}

		// Token: 0x1700439F RID: 17311
		// (get) Token: 0x0600DB54 RID: 56148 RVA: 0x00562C10 File Offset: 0x00560E10
		public SPContentTypeId ContentTypeId
		{
			get
			{
				if (!this.ParentList.AllowContentTypes)
				{
					return SPContentTypeId.Empty;
				}
				object obj = null;
				try
				{
					obj = this.GetValue("ContentTypeId");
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
		}

		// Token: 0x170043A0 RID: 17312
		// (get) Token: 0x0600DB55 RID: 56149 RVA: 0x00562C64 File Offset: 0x00560E64
		[ClientCallable]
		public SPContentType ContentType
		{
			get
			{
				return this.ParentList.ContentTypes[this.ContentTypeId];
			}
		}

		// Token: 0x170043A1 RID: 17313
		// (get) Token: 0x0600DB56 RID: 56150 RVA: 0x00562C7C File Offset: 0x00560E7C
		[ClientCallableProperty(IsBeta = true, ExcludeFromDefaultRetrieve = true, ClientLibraryTargets = ClientLibraryTargets.RESTful, Name = "LikedByInformation")]
		internal LikedByInformation LikedByInformation_Client
		{
			get
			{
				if (SPKillSwitch.IsActivated(SPListItem.LikedByClientKSId, "04/17/2018", "LikedByInformation"))
				{
					ULS.SendTraceTag(36844556U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "ListItem.LikedByInformation_Client: Kill switch is active, returning null.");
					return null;
				}
				LikedByInformation likedByInformation;
				using (SPReliabilityMonitor spreliabilityMonitor = new SPReliabilityMonitor("LikedByInformation_Client", TaggingUtilities.ReserveTag(36844557U), TaggingUtilities.ReserveTag(36844558U), TaggingUtilities.ReserveTag(36844559U), SPComponentId.SharePoint, SPFeatureId.SharePoint_SitePage, SPOperationId.SharePoint_SitePage_LikedByInformation, SPLogType.Engagement, null))
				{
					try
					{
						RESTfulQuery restfulQuery = ((RESTfulOperationContext.Current != null) ? RESTfulOperationContext.Current.Query : null);
						SPLikeableListItem splikeableListItem = new SPLikeableListItem(this);
						LikedByQueryResult likedBy = splikeableListItem.GetLikedBy(new LikedByQuery(restfulQuery)
						{
							User = ((this.Web != null) ? this.Web.CurrentUser : null)
						});
						spreliabilityMonitor.Success(null);
						likedByInformation = new LikedByInformation(splikeableListItem, likedBy);
					}
					catch (Exception ex)
					{
						spreliabilityMonitor.UnexpectedFailure(ex, null);
						throw;
					}
				}
				return likedByInformation;
			}
		}

		// Token: 0x170043A2 RID: 17314
		// (get) Token: 0x0600DB57 RID: 56151 RVA: 0x00562D8C File Offset: 0x00560F8C
		internal int CommentFlags
		{
			get
			{
				int num = 0;
				if (this.ParentList.Fields.GetFieldById(SPBuiltInFieldId._CommentFlags, false) != null)
				{
					try
					{
						string text = this.GetValue(SPBuiltInFieldId._CommentFlags, false) as string;
						if (!int.TryParse(text, out num))
						{
							ULS.SendTraceTag(24654276U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "ListItem.CommentFlags: Couldn't parse the comment flags.");
						}
					}
					catch (Exception ex)
					{
						ULS.SendTraceTag(34669848U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.High, "ListItem.CommentFlags: Couldn't parse the count. Exception {0}", new object[] { ex });
					}
				}
				return num;
			}
		}

		// Token: 0x170043A3 RID: 17315
		// (get) Token: 0x0600DB58 RID: 56152 RVA: 0x00562E20 File Offset: 0x00561020
		internal int CommentCount
		{
			get
			{
				int num = 0;
				if (this.ParentList.Fields.GetFieldById(SPBuiltInFieldId._CommentCount, false) != null)
				{
					try
					{
						string text = this.GetValue(SPBuiltInFieldId._CommentCount, false) as string;
						if (!int.TryParse(text, out num))
						{
							ULS.SendTraceTag(24654277U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "ListItem.CommentCount: Couldn't parse the comment count.");
						}
					}
					catch (Exception ex)
					{
						ULS.SendTraceTag(34669849U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.High, "ListItem.CommentCount: Couldn't parse the comment count. Exception {0}", new object[] { ex });
					}
				}
				return num;
			}
		}

		// Token: 0x170043A4 RID: 17316
		// (get) Token: 0x0600DB59 RID: 56153 RVA: 0x00562EB4 File Offset: 0x005610B4
		internal int LikeCount
		{
			get
			{
				int num = 0;
				if (this.ParentList.Fields.GetFieldById(SPBuiltInFieldId._LikeCount, false) != null)
				{
					try
					{
						string text = this.GetValue(SPBuiltInFieldId._LikeCount, false) as string;
						if (!int.TryParse(text, out num))
						{
							ULS.SendTraceTag(24654278U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "ListItem.LikeCount: Couldn't parse the like count.");
						}
					}
					catch (Exception ex)
					{
						ULS.SendTraceTag(34669850U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.High, "ListItem.LikeCount: Couldn't parse the count. Exception {0}", new object[] { ex });
					}
				}
				return num;
			}
		}

		// Token: 0x170043A5 RID: 17317
		// (get) Token: 0x0600DB5A RID: 56154 RVA: 0x00562F48 File Offset: 0x00561148
		[ClientCallableProperty(IsBeta = true, ExcludeFromDefaultRetrieve = true)]
		public bool CommentsDisabled
		{
			get
			{
				if (!this.ParentList.CommentsSupported)
				{
					return true;
				}
				if (this.commentsDisabled == null)
				{
					using (ISPCommentStorage commentStorage = SPCommentStorageFactory.GetCommentStorage(this))
					{
						this.commentsDisabled = new bool?(commentStorage.GetCommentsDisabled(this));
					}
				}
				return this.commentsDisabled.Value;
			}
		}

		// Token: 0x170043A6 RID: 17318
		// (get) Token: 0x0600DB5B RID: 56155 RVA: 0x00562FB4 File Offset: 0x005611B4
		[ClientCallableProperty(IsBeta = true, ExcludeFromDefaultRetrieve = true)]
		internal SPCommentsDisabledScope CommentsDisabledScope
		{
			get
			{
				if (!this.ParentList.CommentsSupported)
				{
					return SPCommentsDisabledScope.Item;
				}
				if (this.commentsDisabledScope == null)
				{
					this.commentsDisabledScope = new SPCommentsDisabledScope?(this.Web.CommentsOnSitePagesDisabledScope);
					if (this.commentsDisabledScope == SPCommentsDisabledScope.None && this.CommentsDisabled)
					{
						this.commentsDisabledScope = new SPCommentsDisabledScope?(SPCommentsDisabledScope.Item);
					}
				}
				return this.commentsDisabledScope.Value;
			}
		}

		// Token: 0x0600DB5C RID: 56156 RVA: 0x00563030 File Offset: 0x00561230
		[ClientCallableMethod(IsBeta = true)]
		public void SetCommentsDisabled(bool value)
		{
			using (SPReliabilityMonitor spreliabilityMonitor = new SPReliabilityMonitor("SPListItem.SetCommentsDisabled", TaggingUtilities.ReserveTag(22904962U), TaggingUtilities.ReserveTag(22904963U), TaggingUtilities.ReserveTag(22904964U), SPLogType.Engagement, null))
			{
				if (!this.ParentList.CommentsSupported)
				{
					spreliabilityMonitor.ExpectedFailure(TaggingUtilities.ReserveTag(22904965U), "Comments not supported in this item", null);
					throw new InvalidOperationException(SPResource.GetString("CannotSetCommentsDisabled", new object[0]));
				}
				if (!this.DoesUserHavePermissions(SPBasePermissions.EditListItems))
				{
					spreliabilityMonitor.ExpectedFailure(TaggingUtilities.ReserveTag(22904966U), "Not enough permissions to disable comments.", null);
					SPGlobal.HandleUnauthorizedAccessException(new UnauthorizedAccessException(), false);
				}
				try
				{
					using (ISPCommentStorage commentStorage = SPCommentStorageFactory.GetCommentStorage(this))
					{
						commentStorage.SetCommentsDisabled(this, value);
						this.commentsDisabled = new bool?(value);
					}
					spreliabilityMonitor.Success(null);
				}
				catch (SPException ex)
				{
					if (ex.ErrorCode == -2130575305)
					{
						spreliabilityMonitor.ExpectedFailure(TaggingUtilities.ReserveTag(23963597U), ex, null);
					}
					else
					{
						spreliabilityMonitor.UnexpectedFailure(TaggingUtilities.ReserveTag(23963598U), ex, null);
					}
					throw;
				}
				catch (Exception ex2)
				{
					spreliabilityMonitor.UnexpectedFailure(ex2, null);
					throw;
				}
			}
		}

		// Token: 0x0600DB5D RID: 56157 RVA: 0x00563180 File Offset: 0x00561380
		internal void SetCommentFlags(int value)
		{
			if (!this.DoesUserHavePermissions(SPBasePermissions.EditListItems))
			{
				SPGlobal.HandleUnauthorizedAccessException(new UnauthorizedAccessException(), false);
			}
			try
			{
				using (SPSqlCommand spsqlCommand = SPStoredProceduresContent.proc_SetCommentFlags(new Guid?(this.Web.Site.ID), new Guid?(this.UniqueId), new int?(value), null))
				{
					this.Web.Site.SqlSession.ExecuteNonQuery(spsqlCommand);
				}
			}
			catch (Exception ex)
			{
				ULS.SendTraceTag(34669851U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.High, "SetCommentFlags: Failed to set the flags. Exception: {0}.", new object[] { ex });
				throw;
			}
		}

		// Token: 0x170043A7 RID: 17319
		// (get) Token: 0x0600DB5E RID: 56158 RVA: 0x00563244 File Offset: 0x00561444
		public bool EffectiveCommentsDisabled
		{
			get
			{
				return this.CommentsDisabled || this.Web.EffectiveCommentsOnSitePagesDisabled;
			}
		}

		// Token: 0x0600DB5F RID: 56159 RVA: 0x0056325C File Offset: 0x0056145C
		private void EnsureProgId()
		{
			try
			{
				if (this.m_iIndex == -1 && this.ParentList.BaseType == SPBaseType.DocumentLibrary && this.ParentList.AllowContentTypes)
				{
					if (!string.IsNullOrEmpty(this.ProgId))
					{
						this.ProgId = this.ProgId;
					}
					else
					{
						SPContentType spcontentType = null;
						try
						{
							string text = (string)this.GetValue(SPBuiltInFieldId.ContentType, false);
							if (!string.IsNullOrEmpty(text))
							{
								spcontentType = this.ParentList.ContentTypes[text];
							}
						}
						catch (ArgumentException)
						{
						}
						if (spcontentType == null)
						{
							try
							{
								spcontentType = this.ContentType;
							}
							catch (ArgumentException)
							{
							}
						}
						if (spcontentType != null && !string.IsNullOrEmpty(spcontentType.ProgId))
						{
							this.ProgId = spcontentType.ProgId;
						}
					}
				}
			}
			catch
			{
			}
		}

		// Token: 0x0600DB60 RID: 56160 RVA: 0x00563338 File Offset: 0x00561538
		internal static bool FieldHasValue(SPField field, object value)
		{
			return field == null || field.HasValue(value);
		}

		// Token: 0x0600DB61 RID: 56161 RVA: 0x00563348 File Offset: 0x00561548
		internal bool FieldHasValue(string internalName, SPField field)
		{
			object obj = null;
			try
			{
				obj = this.GetValue(internalName);
			}
			catch (ArgumentException)
			{
				return false;
			}
			return SPListItem.FieldHasValue(field, obj);
		}

		// Token: 0x170043A8 RID: 17320
		// (get) Token: 0x0600DB62 RID: 56162 RVA: 0x00563380 File Offset: 0x00561580
		public bool MissingRequiredFields
		{
			get
			{
				SPFieldCollection fields = this.ParentList.Fields;
				if (this.ParentList.AllowContentTypes)
				{
					SPContentType contentType = this.ContentType;
					if (contentType == null)
					{
						return false;
					}
					using (IEnumerator enumerator = contentType.FieldLinks.GetEnumerator())
					{
						while (enumerator.MoveNext())
						{
							object obj = enumerator.Current;
							SPFieldLink spfieldLink = (SPFieldLink)obj;
							if (spfieldLink.Required && spfieldLink.Name != "FileLeafRef")
							{
								SPField field = fields.GetField(spfieldLink.Name, false);
								if (field != null && field.CanBeDisplayedInEditForm && !this.FieldHasValue(spfieldLink.Name, field))
								{
									return true;
								}
							}
						}
						return false;
					}
				}
				foreach (object obj2 in fields)
				{
					SPField spfield = (SPField)obj2;
					if (spfield.Required && spfield.CanBeDisplayedInEditForm && !this.FieldHasValue(spfield.InternalName, spfield))
					{
						return true;
					}
				}
				return false;
			}
		}

		// Token: 0x170043A9 RID: 17321
		// (get) Token: 0x0600DB63 RID: 56163 RVA: 0x005634BC File Offset: 0x005616BC
		// (set) Token: 0x0600DB64 RID: 56164 RVA: 0x005634C4 File Offset: 0x005616C4
		internal bool WorkflowFinalize
		{
			get
			{
				return this.m_bWorkflowFinalize;
			}
			set
			{
				this.m_bWorkflowFinalize = value;
			}
		}

		// Token: 0x0600DB65 RID: 56165 RVA: 0x005634D0 File Offset: 0x005616D0
		internal string GenerateEmailBody(bool bAdd)
		{
			string text;
			try
			{
				if (this.m_ListDict == null)
				{
					text = null;
				}
				else
				{
					bool flag = this.m_ListDict.ContainsKey("Completed") && Convert.ToBoolean((string)this.m_ListDict["Completed"], CultureInfo.InvariantCulture);
					object originalValue = this.GetOriginalValue(this.m_Fields[SPBuiltInFieldId.AssignedTo]);
					string text2 = ((bAdd || originalValue == null) ? null : originalValue.ToString());
					object obj = this.m_ListDict["AssignedTo"];
					string text3 = ((obj == null) ? null : this.m_ListDict["AssignedTo"].ToString());
					text = WorkflowTaskUpdateMailUtil.GenerateEmailBodyForTaskUpdate(this, flag, text2, text3);
				}
			}
			catch
			{
				text = null;
			}
			return text;
		}

		// Token: 0x0600DB66 RID: 56166 RVA: 0x005635A0 File Offset: 0x005617A0
		[PoundPercentUnsafe(Message = "Use SetParentFolderForNewListItem(SPResourcePath url) instead", ID = "971c5475-b939-447a-9773-988b3487579f")]
		internal void SetParentFolderForNewListItem(string url)
		{
			if (!this.IsNew)
			{
				throw new InvalidOperationException();
			}
			this.m_strNewFolderName = SPResourcePath.FromDecodedUrl(this.Web.GetServerRelativeUrlFromUrl(url, false, true));
		}

		// Token: 0x0600DB67 RID: 56167 RVA: 0x005635C9 File Offset: 0x005617C9
		internal void SetParentFolderForNewListItem(SPResourcePath url)
		{
			if (!this.IsNew)
			{
				throw new InvalidOperationException();
			}
			this.m_strNewFolderName = this.Web.GetServerRelativeUrlFromUrl(url, true, false);
		}

		// Token: 0x0600DB68 RID: 56168 RVA: 0x005635F0 File Offset: 0x005617F0
		private void CallPolicyInformationMethod(object[] args)
		{
			DelegateControl delegateControl = new DelegateControl();
			delegateControl.ControlId = "PolicyInformationControl";
			try
			{
				ULS.SendTraceTag(6944841U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "SPListItem - Calling policy information delegate control with method: " + args[0]);
				delegateControl.CreateChildControlsInternal();
				delegateControl.CallFormInitForChildren(new KeyValuePair<object, object>(this, args));
			}
			catch (Exception ex)
			{
				ULS.SendTraceTag(6944842U, ULSCat.msoulscat_WSS_WebParts, ULSTraceLevel.High, "Error when creating delegate control '" + delegateControl.ControlId + "' : " + ex.ToString());
				throw;
			}
		}

		// Token: 0x0600DB69 RID: 56169 RVA: 0x00563688 File Offset: 0x00561888
		internal SharedWithUserCollection FetchSharedWithArray(DateTime time, bool bSharedByUser)
		{
			if (this.Web.SiteUserInfoList.ItemCount > SPWeb.UserInfoListLargeLimit)
			{
				ULS.SendTraceTag(9286112U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "UserInfo list is too large to fetch shared with user info at Web {0}, site {1}", new object[]
				{
					this.Web.ID,
					this.Web.Site.ID
				});
				return null;
			}
			string sharedWithDetails = this.SharedWithDetails;
			if (string.IsNullOrEmpty(sharedWithDetails))
			{
				return null;
			}
			SharedWithUserCollection sharedWithUserCollection2;
			try
			{
				JavaScriptSerializer javaScriptSerializer = new JavaScriptSerializer();
				Dictionary<string, SPListItem.SharedWithDetail> dictionary = javaScriptSerializer.Deserialize<Dictionary<string, SPListItem.SharedWithDetail>>(sharedWithDetails);
				List<string> list = new List<string>();
				foreach (KeyValuePair<string, SPListItem.SharedWithDetail> keyValuePair in dictionary)
				{
					if (Math.Abs((time - keyValuePair.Value.dateTime).TotalMilliseconds) < 1000.0)
					{
						if (list.Count == 0 && bSharedByUser)
						{
							list.Add(keyValuePair.Value.LoginName);
							break;
						}
						list.Add(keyValuePair.Key);
					}
				}
				SharedWithUserCollection sharedWithUserCollection = new SharedWithUserCollection();
				foreach (string text in list)
				{
					SPUser spuser = this.ParentList.ParentWeb.SiteUsers.GetByLoginNoThrow(text);
					if (spuser == null)
					{
						spuser = this.ParentList.ParentWeb.SiteUsers.GetByEmailCore(text, true);
					}
					if (spuser != null)
					{
						sharedWithUserCollection.Add(new SharedWithUser
						{
							Email = spuser.Email,
							Name = spuser.Name
						});
					}
					else
					{
						ULS.SendTraceTag(9286113U, ULSCat.msoulscat_WSS_ApplicationAuthentication, ULSTraceLevel.Medium, "Can't resolve User Name for LoginName: {0}", new object[] { text });
					}
				}
				sharedWithUserCollection2 = sharedWithUserCollection;
			}
			catch (Exception ex)
			{
				ULS.SendTraceTag(9286114U, ULSCat.msoulscat_WSS_ApplicationAuthentication, ULSTraceLevel.Medium, "Metadata couldn't be parsed as JSON object. Exception: {0}", new object[] { ex.ToString() });
				sharedWithUserCollection2 = null;
			}
			return sharedWithUserCollection2;
		}

		// Token: 0x0600DB6A RID: 56170 RVA: 0x005638F4 File Offset: 0x00561AF4
		private void ThrowIfNullProperties()
		{
			if (this.Properties == null)
			{
				throw new FileNotFoundException(SPResource.GetString(CultureInfo.CurrentUICulture, "FileNotFound", new object[0]));
			}
		}

		// Token: 0x170043AA RID: 17322
		// (get) Token: 0x0600DB6B RID: 56171 RVA: 0x00563919 File Offset: 0x00561B19
		[ClientCallableConstraint(Type = ClientCallableConstraintType.NotNull)]
		[ClientCallableProperty(Name = "Properties", ExcludeFromDefaultRetrieve = true)]
		internal SPPropertyValues Properties_Client
		{
			get
			{
				this.ThrowIfNullProperties();
				if (this.m_allProps == null)
				{
					this.m_allProps = new SPListItemPropertyValues(this);
				}
				return this.m_allProps;
			}
		}

		// Token: 0x170043AB RID: 17323
		// (get) Token: 0x0600DB6C RID: 56172 RVA: 0x0056393C File Offset: 0x00561B3C
		internal bool IrmEnabled
		{
			get
			{
				if (this.m_irmEnabled == null)
				{
					Guid guid = Guid.Empty;
					if (this.Web.Site.SiteSubscription != null)
					{
						guid = this.Web.Site.SiteSubscription.Id.Id;
					}
					object obj;
					this.m_irmEnabled = new bool?((obj = this.Properties["vti_irm_IrmEnabled"]) != null && obj is int && (int)obj == 2 && SPInformationRightsManagementFileSettings.IsFlightingEnabledForUser(guid));
				}
				return this.m_irmEnabled.Value;
			}
		}

		// Token: 0x170043AC RID: 17324
		// (get) Token: 0x0600DB6D RID: 56173 RVA: 0x005639D0 File Offset: 0x00561BD0
		internal bool IrmEnabledByPolicy
		{
			get
			{
				if (this.m_irmEnabledByPolicy == null)
				{
					Guid guid = Guid.Empty;
					if (this.Web.Site.SiteSubscription != null)
					{
						guid = this.Web.Site.SiteSubscription.Id.Id;
					}
					object obj;
					this.m_irmEnabledByPolicy = new bool?((obj = this.Properties["vti_irm_dlp_IrmEnabled"]) != null && obj is int && (int)obj == 2 && SPInformationRightsManagementFileSettings.IsFlightingEnabledForPolicy(guid));
				}
				return this.m_irmEnabledByPolicy.Value;
			}
		}

		// Token: 0x170043AD RID: 17325
		// (get) Token: 0x0600DB6E RID: 56174 RVA: 0x00563A64 File Offset: 0x00561C64
		internal bool EffectiveIndividualIrmEnabled
		{
			get
			{
				string extension = global::System.IO.Path.GetExtension(this.LeafName.DecodedUrl);
				SPFileExtensionsCollection supportedFileExtensionCollection;
				return !string.IsNullOrEmpty(extension) && (supportedFileExtensionCollection = SPInformationRightsManagementSettingsCommon.GetSupportedFileExtensionCollection()) != null && supportedFileExtensionCollection.ContainExtension(extension) && (this.IrmEnabled || this.IrmEnabledByPolicy) && SPIrmSettingsHelper.IsSiteSubscriptionIrmEnabled(this.ParentList.ParentWeb);
			}
		}

		// Token: 0x170043AE RID: 17326
		// (get) Token: 0x0600DB6F RID: 56175 RVA: 0x00563AC8 File Offset: 0x00561CC8
		internal bool DocumentAccessExpireEnabled
		{
			get
			{
				string text = (this.IrmEnabledByPolicy ? "vti_irm_dlp_IrmOffline" : "vti_irm_IrmOffline");
				object obj = this.Properties[text];
				return obj != null && obj is int && (int)obj == 2;
			}
		}

		// Token: 0x170043AF RID: 17327
		// (get) Token: 0x0600DB70 RID: 56176 RVA: 0x00563B10 File Offset: 0x00561D10
		internal int DocumentAccessExpireDays
		{
			get
			{
				string text = (this.IrmEnabledByPolicy ? "vti_irm_dlp_IrmOfflineDays" : "vti_irm_IrmOfflineDays");
				object obj = this.Properties[text];
				if (obj != null && obj is int)
				{
					return (int)obj;
				}
				return 0;
			}
		}

		// Token: 0x0600DB71 RID: 56177 RVA: 0x00563B68 File Offset: 0x00561D68
		internal bool TryWriteAsOData(ServerStub serverStub, Uri path, ODataWriter writer, RESTfulQuery query, ProxyContext proxyContext)
		{
			ODataEntry odataEntry = new ODataEntry();
			if (ODataMetadataHelper.IsJsonLight(proxyContext.MetadataLevel))
			{
				JsonLightUtility.LightupJsonLightWriter(odataEntry, proxyContext, null, this.ParentList.ListItemEntityTypeFullName, SPListItemEntityMetadata.GetEntitySetFullNameFromListItemEntityTypeName(SPListItemEntityMetadata.GetListItemEntityTypeName(this.ParentList)));
			}
			odataEntry.Id = Microsoft.SharePoint.Client.Utility.GetUniqueODataId();
			if (path == null)
			{
				path = SPObjectUrlPath.GetUrlPath(this);
			}
			odataEntry.EditLink = path;
			odataEntry.TypeName = this.ParentList.ListItemEntityTypeFullName;
			if (ODataMetadataHelper.ShouldAddTypeNameAnnotation(proxyContext.MetadataLevel))
			{
				odataEntry.SetAnnotation<SerializationTypeNameAnnotation>(new SerializationTypeNameAnnotation
				{
					TypeName = this.ParentList.ListItemEntityTypeFullName
				});
			}
			string owsHiddenVersion = this.OwsHiddenVersion;
			if (!string.IsNullOrEmpty(owsHiddenVersion))
			{
				odataEntry.ETag = "\"" + owsHiddenVersion + "\"";
			}
			IEnumerable<RESTfulODataProperty> clientServiceODataScalarProperties = serverStub.GetClientServiceODataScalarProperties(this, query, proxyContext, false);
			IEnumerable<RESTfulODataProperty> enumerable;
			if (this.m_Items.EntitySetQuery == null)
			{
				enumerable = this.GetScalarFieldPropertiesUsingListEntityMetadata(query, proxyContext, 0);
			}
			else
			{
				enumerable = this.GetScalarFieldPropertiesUsingEntitySetQuery(query, proxyContext, 0);
			}
			odataEntry.Properties = from p in clientServiceODataScalarProperties.Concat<RESTfulODataProperty>(enumerable)
				select ODataConvert.ToODataProperty(p, proxyContext);
			writer.WriteStart(odataEntry);
			serverStub.WriteNavigationProperties(this, path, writer, query, proxyContext);
			if (this.m_Items.EntitySetQuery == null)
			{
				this.CheckExpandedLookupField(query);
			}
			else
			{
				this.WriteLookupFields(path, writer, null, proxyContext, query);
			}
			writer.WriteEnd();
			return true;
		}

		// Token: 0x0600DB72 RID: 56178 RVA: 0x00563D00 File Offset: 0x00561F00
		internal bool TryWriteAsOData(ServerStub serverStub, Uri path, RESTfulODataWriter writer, RESTfulQuery query, ProxyContext proxyContext)
		{
			RESTfulODataEntry restfulODataEntry = new RESTfulODataEntry();
			if (ODataMetadataHelper.IsJsonLight(proxyContext.MetadataLevel))
			{
				Microsoft.SharePoint.Client.Utility.LightupJsonLightWriter(proxyContext, restfulODataEntry, null, this.ParentList.ListItemEntityTypeFullName, SPListItemEntityMetadata.GetEntitySetFullNameFromListItemEntityTypeName(SPListItemEntityMetadata.GetListItemEntityTypeName(this.ParentList)));
			}
			restfulODataEntry.Id = new Uri(Microsoft.SharePoint.Client.Utility.GetUniqueODataId(), UriKind.Relative);
			if (path == null)
			{
				path = SPObjectUrlPath.GetUrlPath(this);
			}
			restfulODataEntry.EditLink = path;
			restfulODataEntry.TypeName = this.ParentList.ListItemEntityTypeFullName;
			string owsHiddenVersion = this.OwsHiddenVersion;
			if (!string.IsNullOrEmpty(owsHiddenVersion))
			{
				restfulODataEntry.ETag = "\"" + owsHiddenVersion + "\"";
			}
			IEnumerable<RESTfulODataProperty> clientServiceODataScalarProperties = serverStub.GetClientServiceODataScalarProperties(this, query, proxyContext, false);
			int num = 0;
			if (SPContext.Current != null && SPContext.Current.ListItem != null && SPContext.Current.ListItem.ItemGuid == this.ItemGuid)
			{
				num = SPContext.Current.ItemVersion;
			}
			IEnumerable<RESTfulODataProperty> enumerable;
			if (this.m_Items.EntitySetQuery == null)
			{
				enumerable = this.GetScalarFieldPropertiesUsingListEntityMetadata(query, proxyContext, num);
			}
			else
			{
				enumerable = this.GetScalarFieldPropertiesUsingEntitySetQuery(query, proxyContext, num);
			}
			restfulODataEntry.Properties = clientServiceODataScalarProperties.Concat<RESTfulODataProperty>(enumerable);
			writer.WriteStart(restfulODataEntry);
			serverStub.WriteNavigationProperties(this, path, writer, query, proxyContext);
			if (this.m_Items.EntitySetQuery == null)
			{
				this.CheckExpandedLookupField(query);
			}
			else
			{
				this.WriteLookupFields(path, null, writer, proxyContext, query);
			}
			writer.WriteEnd();
			return true;
		}

		// Token: 0x0600DB73 RID: 56179 RVA: 0x00563E64 File Offset: 0x00562064
		private void CheckExpandedLookupField(RESTfulQuery query)
		{
			if (query.Expand != null)
			{
				foreach (string text in query.Expand.Properties.Keys)
				{
					foreach (SPFieldLookup spfieldLookup in this.m_Items.ListEntityMetadata.NavigationFields)
					{
						if (text == spfieldLookup.InternalName)
						{
							throw SPListItemEntityMetadata.CreateInvalidQueryException(SPResource.GetString("REST_ExpandNotSupported", new object[] { text }));
						}
					}
				}
			}
		}

		// Token: 0x0600DB74 RID: 56180 RVA: 0x00563F34 File Offset: 0x00562134
		private void WriteLookupFields(Uri path, ODataWriter writer, RESTfulODataWriter v4Writer, ProxyContext proxyContext, RESTfulQuery query)
		{
			foreach (SPListItemEntityLookupPropertyInfo splistItemEntityLookupPropertyInfo in this.m_Items.EntitySetQuery.CamlQueryBuilder.LookupPropInfos)
			{
				string fieldName = splistItemEntityLookupPropertyInfo.FieldName;
				SPField fieldByInternalName = this.m_Items.Fields.GetFieldByInternalName(fieldName);
				SPFieldLookup spfieldLookup = fieldByInternalName as SPFieldLookup;
				if (spfieldLookup != null)
				{
					if (v4Writer != null)
					{
						RESTfulODataNavigationLink restfulODataNavigationLink = new RESTfulODataNavigationLink();
						restfulODataNavigationLink.IsCollection = new bool?(spfieldLookup.AllowMultipleValues);
						Uri uri = Microsoft.SharePoint.Client.Utility.AppendRelativeUrl(path, fieldName);
						restfulODataNavigationLink.Name = SPListItemEntityMetadata.GetEntityPropertyName(fieldName);
						restfulODataNavigationLink.Url = uri;
						v4Writer.WriteStart(restfulODataNavigationLink);
						if (this.GetFieldValue(fieldName) != null)
						{
							this.WriteLookupFieldValue(writer, v4Writer, spfieldLookup, splistItemEntityLookupPropertyInfo, proxyContext, query);
						}
						v4Writer.WriteEnd();
					}
					else
					{
						ODataNavigationLink odataNavigationLink = new ODataNavigationLink();
						odataNavigationLink.IsCollection = new bool?(spfieldLookup.AllowMultipleValues);
						Uri uri2 = Microsoft.SharePoint.Client.Utility.AppendRelativeUrl(path, fieldName);
						odataNavigationLink.Name = SPListItemEntityMetadata.GetEntityPropertyName(fieldName);
						odataNavigationLink.Url = uri2;
						if (ODataMetadataHelper.IsJsonLight(proxyContext.MetadataLevel))
						{
							odataNavigationLink.AssociationLinkUrl = null;
						}
						writer.WriteStart(odataNavigationLink);
						if (this.GetFieldValue(fieldName) != null)
						{
							this.WriteLookupFieldValue(writer, v4Writer, spfieldLookup, splistItemEntityLookupPropertyInfo, proxyContext, query);
						}
						writer.WriteEnd();
					}
				}
			}
		}

		// Token: 0x0600DB75 RID: 56181 RVA: 0x0056409C File Offset: 0x0056229C
		private void WriteLookupFieldValue(ODataWriter writer, RESTfulODataWriter v4Writer, SPFieldLookup lookupField, SPListItemEntityLookupPropertyInfo lookupPropInfo, ProxyContext proxyContext, RESTfulQuery query)
		{
			if (lookupField.AllowMultipleValues)
			{
				this.WriteMultiLookupFieldValue(writer, v4Writer, lookupField, lookupPropInfo, proxyContext, query);
				return;
			}
			this.WriteSingleLookupFieldValue(writer, v4Writer, lookupField, lookupPropInfo, proxyContext, query);
		}

		// Token: 0x0600DB76 RID: 56182 RVA: 0x005640DC File Offset: 0x005622DC
		private void WriteSingleLookupFieldValue(ODataWriter writer, RESTfulODataWriter v4Writer, SPFieldLookup lookupField, SPListItemEntityLookupPropertyInfo lookupPropInfo, ProxyContext proxyContext, RESTfulQuery query)
		{
			List<SPListItemEntityScalarPropertyInfo> targetItemPropInfos = lookupPropInfo.TargetItemPropInfos;
			List<RESTfulODataProperty> list = new List<RESTfulODataProperty>();
			foreach (SPListItemEntityScalarPropertyInfo splistItemEntityScalarPropertyInfo in targetItemPropInfos)
			{
				string name = splistItemEntityScalarPropertyInfo.PropertyInfo.Name;
				object obj;
				if (splistItemEntityScalarPropertyInfo.PropertyInfo.Name == "Id" || splistItemEntityScalarPropertyInfo.PropertyInfo.Name == "ID")
				{
					SPFieldLookupValue spfieldLookupValue = (SPFieldLookupValue)this.GetFieldValue(lookupField.InternalName);
					obj = spfieldLookupValue.LookupId;
				}
				else
				{
					string text = this[splistItemEntityScalarPropertyInfo.FieldRefName] as string;
					string text2 = null;
					if (!string.IsNullOrEmpty(text))
					{
						int num = text.IndexOf(";#", StringComparison.Ordinal);
						if (num > 0)
						{
							if (num < text.Length - 2)
							{
								text2 = text.Substring(num + 2);
							}
							else
							{
								text2 = string.Empty;
							}
						}
					}
					obj = this.GetLookupTargetFieldODataValueFromLookupValue(text2, splistItemEntityScalarPropertyInfo);
				}
				list.Add(new RESTfulODataProperty
				{
					Name = name,
					Value = obj
				});
			}
			if (v4Writer != null)
			{
				RESTfulODataEntry restfulODataEntry = new RESTfulODataEntry();
				if (ODataMetadataHelper.IsJsonLight(proxyContext.MetadataLevel))
				{
					Microsoft.SharePoint.Client.Utility.LightupJsonLightWriter(proxyContext, restfulODataEntry, lookupPropInfo.TargetListItemEntityTypeFullName, lookupPropInfo.TargetListItemEntityTypeFullName, lookupPropInfo.TargetListItemEntitySetFullName);
				}
				restfulODataEntry.EditLink = null;
				restfulODataEntry.Id = new Uri(Microsoft.SharePoint.Client.Utility.GetUniqueODataId(), UriKind.Relative);
				restfulODataEntry.TypeName = lookupPropInfo.TargetListItemEntityTypeFullName;
				restfulODataEntry.Properties = list;
				v4Writer.WriteStart(restfulODataEntry);
				v4Writer.WriteEnd();
				return;
			}
			ODataEntry odataEntry = new ODataEntry();
			if (ODataMetadataHelper.IsJsonLight(proxyContext.MetadataLevel))
			{
				JsonLightUtility.LightupJsonLightWriter(odataEntry, proxyContext, lookupPropInfo.TargetListItemEntityTypeFullName, lookupPropInfo.TargetListItemEntityTypeFullName, lookupPropInfo.TargetListItemEntitySetFullName);
			}
			odataEntry.EditLink = null;
			odataEntry.Id = Microsoft.SharePoint.Client.Utility.GetUniqueODataId();
			odataEntry.TypeName = lookupPropInfo.TargetListItemEntityTypeFullName;
			if (ODataMetadataHelper.ShouldAddTypeNameAnnotation(proxyContext.MetadataLevel))
			{
				odataEntry.SetAnnotation<SerializationTypeNameAnnotation>(new SerializationTypeNameAnnotation
				{
					TypeName = lookupPropInfo.TargetListItemEntityTypeFullName
				});
			}
			odataEntry.Properties = list.Select<RESTfulODataProperty, ODataProperty>((RESTfulODataProperty p) => ODataConvert.ToODataProperty(p, proxyContext));
			writer.WriteStart(odataEntry);
			writer.WriteEnd();
		}

		// Token: 0x0600DB77 RID: 56183 RVA: 0x00564368 File Offset: 0x00562568
		private object GetLookupTargetFieldODataValueFromLookupValue(string strValue, SPListItemEntityScalarPropertyInfo targetItemPropInfo)
		{
			Type propertyType = targetItemPropInfo.PropertyInfo.PropertyType;
			object obj;
			if (propertyType == typeof(string))
			{
				obj = strValue;
			}
			else if (propertyType == typeof(int))
			{
				if (string.IsNullOrEmpty(strValue))
				{
					obj = null;
				}
				else
				{
					obj = int.Parse(strValue, NumberStyles.Integer, CultureInfo.InvariantCulture);
				}
			}
			else if (propertyType == typeof(DateTime))
			{
				if (string.IsNullOrEmpty(strValue))
				{
					obj = null;
				}
				else
				{
					DateTime dateTime = SPUtility.CreateSystemDateTimeFromXmlDataDateTimeFormat(strValue);
					if (this.ListItems.QueryInternal.DatesInUtc)
					{
						dateTime = DateTime.SpecifyKind(dateTime, DateTimeKind.Utc);
					}
					obj = dateTime;
				}
			}
			else if (propertyType == typeof(Guid))
			{
				if (string.IsNullOrEmpty(strValue))
				{
					obj = null;
				}
				else
				{
					obj = new Guid(strValue);
				}
			}
			else
			{
				if (!(propertyType == typeof(double)))
				{
					ULS.SendTraceTag(2216095U, ULSCat.msoulscat_WSS_RESTfulListData, ULSTraceLevel.High, "Cannot deseriaize data for the lookup field {0}", new object[] { targetItemPropInfo.FieldRefName });
					throw new SPException(SPResource.GetString("REST_CannotSerializeData", new object[] { propertyType.FullName }));
				}
				if (string.IsNullOrEmpty(strValue))
				{
					obj = null;
				}
				else
				{
					obj = double.Parse(strValue, CultureInfo.InvariantCulture);
				}
			}
			return obj;
		}

		// Token: 0x0600DB78 RID: 56184 RVA: 0x005644E4 File Offset: 0x005626E4
		private void WriteMultiLookupFieldValue(ODataWriter writer, RESTfulODataWriter v4Writer, SPFieldLookup lookupField, SPListItemEntityLookupPropertyInfo lookupPropInfo, ProxyContext proxyContext, RESTfulQuery query)
		{
			List<SPListItemEntityScalarPropertyInfo> targetItemPropInfos = lookupPropInfo.TargetItemPropInfos;
			if (v4Writer != null)
			{
				RESTfulODataFeed restfulODataFeed = new RESTfulODataFeed();
				restfulODataFeed.Id = new Uri(Microsoft.SharePoint.Client.Utility.GetUniqueODataId(), UriKind.Relative);
				if (ODataMetadataHelper.IsJsonLight(proxyContext.MetadataLevel))
				{
					Microsoft.SharePoint.Client.Utility.LightupJsonLightWriter(proxyContext, restfulODataFeed, null, lookupPropInfo.TargetListItemEntityTypeFullName, lookupPropInfo.TargetListItemEntitySetFullName);
				}
				v4Writer.WriteStart(restfulODataFeed);
			}
			else
			{
				ODataFeed odataFeed = new ODataFeed();
				odataFeed.Id = Microsoft.SharePoint.Client.Utility.GetUniqueODataId();
				if (ODataMetadataHelper.IsJsonLight(proxyContext.MetadataLevel))
				{
					JsonLightUtility.LightupJsonLightWriter(query, odataFeed, proxyContext, lookupPropInfo.TargetListItemEntityTypeFullName, lookupPropInfo.TargetListItemEntitySetFullName);
				}
				writer.WriteStart(odataFeed);
			}
			SPFieldLookupValueCollection spfieldLookupValueCollection = null;
			IEnumerable enumerable = this.GetFieldValue(lookupField.InternalName) as IEnumerable;
			if (enumerable != null)
			{
				spfieldLookupValueCollection = new SPFieldLookupValueCollection();
				foreach (object obj in enumerable)
				{
					SPFieldLookupValue spfieldLookupValue = (SPFieldLookupValue)obj;
					spfieldLookupValueCollection.Add(spfieldLookupValue);
				}
			}
			if (spfieldLookupValueCollection != null && spfieldLookupValueCollection.Count > 0)
			{
				Dictionary<string, SPFieldLookupValue>[] array = new Dictionary<string, SPFieldLookupValue>[spfieldLookupValueCollection.Count];
				foreach (SPListItemEntityScalarPropertyInfo splistItemEntityScalarPropertyInfo in targetItemPropInfos)
				{
					string name = splistItemEntityScalarPropertyInfo.PropertyInfo.Name;
					SPFieldLookupValueCollection spfieldLookupValueCollection2;
					if (splistItemEntityScalarPropertyInfo.PropertyInfo.Name == "Id" || splistItemEntityScalarPropertyInfo.PropertyInfo.Name == "ID")
					{
						spfieldLookupValueCollection2 = spfieldLookupValueCollection;
					}
					else
					{
						string text = this[splistItemEntityScalarPropertyInfo.FieldRefName] as string;
						if (string.IsNullOrEmpty(text))
						{
							ULS.SendTraceTag(1622736U, ULSCat.msoulscat_WSS_RESTfulListData, ULSTraceLevel.High, "The field value for {0} is empty string.", new object[] { splistItemEntityScalarPropertyInfo.FieldRefName });
							throw new SPException(SPResource.GetString(CultureInfo.CurrentUICulture, "REST_InconsistentProjectedFieldValue", new object[] { splistItemEntityScalarPropertyInfo.FieldRefName }));
						}
						spfieldLookupValueCollection2 = new SPFieldLookupValueCollection(text);
						if (spfieldLookupValueCollection2.Count != spfieldLookupValueCollection.Count)
						{
							ULS.SendTraceTag(1622737U, ULSCat.msoulscat_WSS_RESTfulListData, ULSTraceLevel.High, "The field value for {0} is {1}. It does not have {2} entries.", new object[] { splistItemEntityScalarPropertyInfo.FieldRefName, text, spfieldLookupValueCollection.Count });
							throw new SPException(SPResource.GetString(CultureInfo.CurrentUICulture, "REST_InconsistentProjectedFieldValue", new object[] { splistItemEntityScalarPropertyInfo.FieldRefName }));
						}
					}
					for (int i = 0; i < spfieldLookupValueCollection.Count; i++)
					{
						if (array[i] == null)
						{
							array[i] = new Dictionary<string, SPFieldLookupValue>();
						}
						array[i][splistItemEntityScalarPropertyInfo.PropertyInfo.Name] = spfieldLookupValueCollection2[i];
					}
				}
				for (int j = 0; j < array.Length; j++)
				{
					List<RESTfulODataProperty> list = new List<RESTfulODataProperty>();
					foreach (SPListItemEntityScalarPropertyInfo splistItemEntityScalarPropertyInfo2 in targetItemPropInfos)
					{
						string name2 = splistItemEntityScalarPropertyInfo2.PropertyInfo.Name;
						object obj2;
						if (splistItemEntityScalarPropertyInfo2.PropertyInfo.Name == "Id" || splistItemEntityScalarPropertyInfo2.PropertyInfo.Name == "ID")
						{
							obj2 = array[j][splistItemEntityScalarPropertyInfo2.PropertyInfo.Name].LookupId;
						}
						else
						{
							obj2 = this.GetLookupTargetFieldODataValueFromLookupValue(array[j][splistItemEntityScalarPropertyInfo2.PropertyInfo.Name].LookupValue, splistItemEntityScalarPropertyInfo2);
						}
						list.Add(new RESTfulODataProperty
						{
							Name = name2,
							Value = obj2
						});
					}
					if (v4Writer != null)
					{
						RESTfulODataEntry restfulODataEntry = new RESTfulODataEntry();
						if (ODataMetadataHelper.IsJsonLight(proxyContext.MetadataLevel))
						{
							Microsoft.SharePoint.Client.Utility.LightupJsonLightWriter(proxyContext, restfulODataEntry, lookupPropInfo.TargetListItemEntityTypeFullName, lookupPropInfo.TargetListItemEntityTypeFullName, lookupPropInfo.TargetListItemEntitySetFullName);
						}
						restfulODataEntry.EditLink = null;
						restfulODataEntry.Id = new Uri(Microsoft.SharePoint.Client.Utility.GetUniqueODataId(), UriKind.Relative);
						restfulODataEntry.TypeName = lookupPropInfo.TargetListItemEntityTypeFullName;
						restfulODataEntry.Properties = list;
						v4Writer.WriteStart(restfulODataEntry);
						v4Writer.WriteEnd();
					}
					else
					{
						ODataEntry odataEntry = new ODataEntry();
						if (ODataMetadataHelper.IsJsonLight(proxyContext.MetadataLevel))
						{
							JsonLightUtility.LightupJsonLightWriter(odataEntry, proxyContext, lookupPropInfo.TargetListItemEntityTypeFullName, lookupPropInfo.TargetListItemEntityTypeFullName, lookupPropInfo.TargetListItemEntitySetFullName);
						}
						odataEntry.EditLink = null;
						odataEntry.Id = Microsoft.SharePoint.Client.Utility.GetUniqueODataId();
						odataEntry.TypeName = lookupPropInfo.TargetListItemEntityTypeFullName;
						if (ODataMetadataHelper.ShouldAddTypeNameAnnotation(proxyContext.MetadataLevel))
						{
							odataEntry.SetAnnotation<SerializationTypeNameAnnotation>(new SerializationTypeNameAnnotation
							{
								TypeName = lookupPropInfo.TargetListItemEntityTypeFullName
							});
						}
						odataEntry.Properties = list.Select<RESTfulODataProperty, ODataProperty>((RESTfulODataProperty p) => ODataConvert.ToODataProperty(p, proxyContext));
						writer.WriteStart(odataEntry);
						writer.WriteEnd();
					}
				}
			}
			if (v4Writer != null)
			{
				v4Writer.WriteEnd();
				return;
			}
			writer.WriteEnd();
		}

		// Token: 0x0600DB79 RID: 56185 RVA: 0x00564A74 File Offset: 0x00562C74
		private IEnumerable<RESTfulODataProperty> GetScalarFieldPropertiesUsingEntitySetQuery(RESTfulQuery query, ProxyContext proxyContext, int vid = 0)
		{
			List<RESTfulODataProperty> list = new List<RESTfulODataProperty>();
			foreach (SPListItemEntityScalarPropertyInfo splistItemEntityScalarPropertyInfo in this.m_Items.EntitySetQuery.CamlQueryBuilder.ScalarPropInfos)
			{
				if (ODataUtility.IsScalarProperty(splistItemEntityScalarPropertyInfo.PropertyInfo) && query.ShouldSelectProperty(splistItemEntityScalarPropertyInfo.PropertyInfo.Name, splistItemEntityScalarPropertyInfo.PropertyInfo.ExcludeFromDefaultRetrieval))
				{
					RESTfulODataProperty restfulODataProperty = new RESTfulODataProperty();
					restfulODataProperty.Name = splistItemEntityScalarPropertyInfo.PropertyInfo.Name;
					object obj;
					if (SPListItemEntityMetadata.IsUserFieldStringIdPropertyKillSwitchActivated())
					{
						obj = this.GetFieldValueAsNonLookup(splistItemEntityScalarPropertyInfo.FieldRefName, this.m_Items.ListEntityMetadata, vid);
					}
					else
					{
						obj = this.GetFieldValueAsNonLookup(splistItemEntityScalarPropertyInfo.FieldRefName, splistItemEntityScalarPropertyInfo, vid);
					}
					restfulODataProperty.Value = obj;
					list.Add(restfulODataProperty);
				}
			}
			return list;
		}

		// Token: 0x0600DB7A RID: 56186 RVA: 0x00564B60 File Offset: 0x00562D60
		private IEnumerable<RESTfulODataProperty> GetScalarFieldPropertiesUsingListEntityMetadata(RESTfulQuery query, ProxyContext proxyContext, int vid = 0)
		{
			List<RESTfulODataProperty> list = new List<RESTfulODataProperty>();
			foreach (SPListItemEntityScalarPropertyInfo splistItemEntityScalarPropertyInfo in this.m_Items.ListEntityMetadata.ScalarFieldPropInfos)
			{
				if (ODataUtility.IsScalarProperty(splistItemEntityScalarPropertyInfo.PropertyInfo) && query.ShouldSelectProperty(splistItemEntityScalarPropertyInfo.PropertyInfo.Name, splistItemEntityScalarPropertyInfo.PropertyInfo.ExcludeFromDefaultRetrieval))
				{
					RESTfulODataProperty restfulODataProperty = new RESTfulODataProperty();
					restfulODataProperty.Name = splistItemEntityScalarPropertyInfo.PropertyInfo.Name;
					object obj;
					if (SPListItemEntityMetadata.IsUserFieldStringIdPropertyKillSwitchActivated())
					{
						obj = this.GetFieldValueAsNonLookup(splistItemEntityScalarPropertyInfo.FieldRefName, this.m_Items.ListEntityMetadata, vid);
					}
					else
					{
						obj = this.GetFieldValueAsNonLookup(splistItemEntityScalarPropertyInfo.FieldRefName, splistItemEntityScalarPropertyInfo, vid);
					}
					restfulODataProperty.Value = obj;
					list.Add(restfulODataProperty);
				}
			}
			return list;
		}

		// Token: 0x0600DB7B RID: 56187 RVA: 0x00564C48 File Offset: 0x00562E48
		internal object GetFieldValueAsNonLookup(string fieldName, SPListItemEntityMetadata metadata, int vid = 0)
		{
			SPListItemEntityScalarPropertyInfo scalarFieldPropInfo = metadata.GetScalarFieldPropInfo(fieldName);
			return this.GetFieldValueAsNonLookup(fieldName, scalarFieldPropInfo, vid);
		}

		// Token: 0x0600DB7C RID: 56188 RVA: 0x00564C68 File Offset: 0x00562E68
		internal object GetFieldValueAsNonLookup(string fieldName, SPListItemEntityScalarPropertyInfo propInfo, int vid = 0)
		{
			SPField fieldByInternalName = this.Fields.GetFieldByInternalName(fieldName);
			object obj = this.GetFieldValueAsNonLookupPrivate(fieldName, fieldByInternalName, vid);
			if (obj == null)
			{
				if (propInfo.PropertyInfo != null && propInfo.PropertyInfo.PropertyODataType == ODataType.MultiValue && (DarkDeploymentUtility.IsFeatureEnabled(ExpFeatureId.CsomRestMultiValueNullToEmptyArray, null, null) || SPClientServiceHost.ClientExpectsMultiValueNullToEmptyArray()))
				{
					Type elementType = Microsoft.SharePoint.Utilities.ExpressionUtility.GetElementType(propInfo.PropertyInfo.PropertyType);
					obj = Array.CreateInstance(elementType, 0);
				}
				return obj;
			}
			if (propInfo.PropertyInfo != null && propInfo.PropertyInfo.PropertyType != null && propInfo.PropertyInfo.PropertyType != obj.GetType())
			{
				string text = obj as string;
				if (text != null)
				{
					if (text.Length == 0)
					{
						return null;
					}
					try
					{
						return Convert.ChangeType(text, propInfo.PropertyInfo.PropertyType, CultureInfo.InvariantCulture);
					}
					catch (FormatException ex)
					{
						ULS.SendTraceTag(2216096U, ULSCat.msoulscat_WSS_RESTfulListData, ULSTraceLevel.High, "The field value for field {0} of type {1} cannot be serialized. Value={2}, Exception={3}", new object[]
						{
							fieldName,
							fieldByInternalName.TypeAsString,
							obj.ToString(),
							ex.ToString()
						});
						throw;
					}
					catch (OverflowException ex2)
					{
						ULS.SendTraceTag(2216097U, ULSCat.msoulscat_WSS_RESTfulListData, ULSTraceLevel.High, "The field value for field {0} of type {1} cannot be serialized. Value={2}, Exception={3}", new object[]
						{
							fieldName,
							fieldByInternalName.TypeAsString,
							obj.ToString(),
							ex2.ToString()
						});
						throw;
					}
					catch (ArgumentException ex3)
					{
						ULS.SendTraceTag(2216098U, ULSCat.msoulscat_WSS_RESTfulListData, ULSTraceLevel.High, "The field value for field {0} of type {1} cannot be serialized. Value={2}, Exception={3}", new object[]
						{
							fieldName,
							fieldByInternalName.TypeAsString,
							obj.ToString(),
							ex3.ToString()
						});
						throw;
					}
				}
				if (propInfo.PropertyInfo.PropertyType == typeof(string))
				{
					obj = Convert.ToString(obj, CultureInfo.InvariantCulture);
				}
				else
				{
					if (SPListItemEntityMetadata.IsUserFieldStringIdPropertyKillSwitchActivated() || !(propInfo.PropertyInfo.PropertyType == typeof(string[])))
					{
						ULS.SendTraceTag(2216099U, ULSCat.msoulscat_WSS_RESTfulListData, ULSTraceLevel.High, "The field value for field {0} of type {1} cannot be serialized. The value is {2}", new object[]
						{
							fieldName,
							fieldByInternalName.TypeAsString,
							obj.ToString()
						});
						throw new SPException(SPResource.GetString("REST_CannotSerializeFieldValue", new object[] { fieldName, fieldByInternalName.TypeAsString }));
					}
					Array array = obj as Array;
					if (array != null && array.Length > 0)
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

		// Token: 0x0600DB7D RID: 56189 RVA: 0x00564F5C File Offset: 0x0056315C
		private object GetFieldValueAsNonLookupPrivate(string fieldName, SPField field, int vid = 0)
		{
			object obj = null;
			if (vid == 0)
			{
				obj = this.GetValue(fieldName, false);
			}
			else
			{
				obj = this.Versions.GetVersionFromID(vid)[fieldName];
			}
			if (obj == null || obj == DBNull.Value)
			{
				return null;
			}
			if (obj is SPContentTypeId)
			{
				return obj.ToString();
			}
			string text = obj as string;
			if (text != null)
			{
				try
				{
					if (field.Type == SPFieldType.Guid)
					{
						obj = new Guid(text);
					}
					else if (field.Type != SPFieldType.Text && field.Type != SPFieldType.Note && !SPListItem.IsLookupToDocsField(field.InternalName))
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
			object obj2 = obj;
			if (obj is DateTime)
			{
				if (this.ListItems.QueryInternal != null && this.ListItems.QueryInternal.DatesInUtc)
				{
					return DateTime.SpecifyKind((DateTime)obj, DateTimeKind.Utc);
				}
				return obj;
			}
			else
			{
				SPFieldType type = field.Type;
				if (type == SPFieldType.Calculated)
				{
					return this.GetCalculatedFieldValue_Rest(obj);
				}
				SPFieldMultiChoiceValue spfieldMultiChoiceValue = obj as SPFieldMultiChoiceValue;
				if (spfieldMultiChoiceValue != null)
				{
					return SPListItem.MultiChoiceValueToStringArray(spfieldMultiChoiceValue);
				}
				SPFieldRatingScaleValue spfieldRatingScaleValue = obj as SPFieldRatingScaleValue;
				if (spfieldRatingScaleValue != null)
				{
					return SPListItem.RatingScaleValueToRatingScaleQuestionAnswers(spfieldRatingScaleValue);
				}
				SPFieldLookupValue spfieldLookupValue = obj as SPFieldLookupValue;
				if (spfieldLookupValue != null)
				{
					return spfieldLookupValue.LookupId;
				}
				SPFieldLookupValueCollection spfieldLookupValueCollection = obj as SPFieldLookupValueCollection;
				if (spfieldLookupValueCollection != null)
				{
					int[] array = new int[spfieldLookupValueCollection.Count];
					for (int i = 0; i < spfieldLookupValueCollection.Count; i++)
					{
						array[i] = spfieldLookupValueCollection[i].LookupId;
					}
					return array;
				}
				SPFieldUserValueCollection spfieldUserValueCollection = obj as SPFieldUserValueCollection;
				if (spfieldUserValueCollection != null)
				{
					int[] array2 = new int[spfieldUserValueCollection.Count];
					for (int j = 0; j < spfieldUserValueCollection.Count; j++)
					{
						array2[j] = spfieldUserValueCollection[j].LookupId;
					}
					return array2;
				}
				return obj2;
			}
		}

		// Token: 0x0600DB7E RID: 56190 RVA: 0x00565160 File Offset: 0x00563360
		private string GetCalculatedFieldValue_Rest(object value)
		{
			if (value == null)
			{
				return null;
			}
			string text = Convert.ToString(value, CultureInfo.InvariantCulture);
			int num = SPUtility.StsBinaryCompareIndexOf(text, ";#");
			string text2 = text;
			if (num > 0)
			{
				string text3 = text.Substring(0, num).ToUpperInvariant();
				if (text3 != "ERROR")
				{
					text2 = text.Substring(num + 2);
				}
			}
			return text2;
		}

		// Token: 0x04008A40 RID: 35392
		internal const string g_LastModifiedByField = "Modified_x0020_By";

		// Token: 0x04008A41 RID: 35393
		internal const string g_LastModifiedDateField = "Last_x0020_Modified";

		// Token: 0x04008A42 RID: 35394
		internal const string g_CreatedByField = "Created_x0020_By";

		// Token: 0x04008A43 RID: 35395
		internal const string g_CreatedDateField = "Created_x0020_Date";

		// Token: 0x04008A44 RID: 35396
		internal const string s_guidIconOverride = "{B77CDBCF-5DCE-4937-85A7-9FC202705C91}";

		// Token: 0x04008A45 RID: 35397
		private const string mediaTAServiceAppId = "944f0bd1-117b-4b1c-af26-804ed95e767e";

		// Token: 0x04008A46 RID: 35398
		private const int E_FILE_OVER_SIZE = -2147024872;

		// Token: 0x04008A47 RID: 35399
		private static Guid g_guidIconOverride = new Guid("{B77CDBCF-5DCE-4937-85A7-9FC202705C91}");

		// Token: 0x04008A48 RID: 35400
		private bool m_IsItemFromContext;

		// Token: 0x04008A49 RID: 35401
		private static readonly Guid CloneFormValuesKillSwitchId = new Guid("3C94E340-D6F1-4C0F-AA0B-7E06EB0974BA");

		// Token: 0x04008A4A RID: 35402
		private static readonly Guid LikedByClientKSId = new Guid("4445F21E-D18B-4A60-8EE4-B3AF01887A73");

		// Token: 0x04008A4B RID: 35403
		private SPListItemCollection m_Items;

		// Token: 0x04008A4C RID: 35404
		private SPListItemCollection m_ItemsFallback;

		// Token: 0x04008A4D RID: 35405
		private int m_iIndex;

		// Token: 0x04008A4E RID: 35406
		private bool m_bNewItem;

		// Token: 0x04008A4F RID: 35407
		private bool m_bCSOMSetField;

		// Token: 0x04008A50 RID: 35408
		private int m_OldModStatus;

		// Token: 0x04008A51 RID: 35409
		private Guid m_ItemGuid = Guid.Empty;

		// Token: 0x04008A52 RID: 35410
		private string m_recurID;

		// Token: 0x04008A53 RID: 35411
		private int m_ID;

		// Token: 0x04008A54 RID: 35412
		private SPResourcePath m_strNewBaseName;

		// Token: 0x04008A55 RID: 35413
		private SPResourcePath m_strNewFolderName;

		// Token: 0x04008A56 RID: 35414
		private SPFileSystemObjectType m_fsoType = SPFileSystemObjectType.Invalid;

		// Token: 0x04008A57 RID: 35415
		private SPFileSystemObjectType m_fsoSortType = SPFileSystemObjectType.Invalid;

		// Token: 0x04008A58 RID: 35416
		private Hashtable m_ListDict;

		// Token: 0x04008A59 RID: 35417
		private Hashtable m_ExtraSettingsDict;

		// Token: 0x04008A5A RID: 35418
		private bool m_bDirtyItem;

		// Token: 0x04008A5B RID: 35419
		private SPAttachmentCollection m_Attachments;

		// Token: 0x04008A5C RID: 35420
		private SPCopyDestinationCollection m_copyDests;

		// Token: 0x04008A5D RID: 35421
		private SPCopyFieldMask m_mskdFlds;

		// Token: 0x04008A5E RID: 35422
		private SPSecurableObjectImpl m_SecurableObjectImpl;

		// Token: 0x04008A5F RID: 35423
		private SPResourcePath m_strPermUrl;

		// Token: 0x04008A60 RID: 35424
		private bool m_ChangedStatus;

		// Token: 0x04008A61 RID: 35425
		private SPReusableAcl m_acl;

		// Token: 0x04008A62 RID: 35426
		internal static readonly int MAX_MINORVERSION = 512;

		// Token: 0x04008A63 RID: 35427
		private object m_PropertyArray;

		// Token: 0x04008A64 RID: 35428
		private Hashtable m_htProperties;

		// Token: 0x04008A65 RID: 35429
		private SPListItemPropertyValues m_allProps;

		// Token: 0x04008A66 RID: 35430
		private SPListItemVersionCollection m_ItemVersions;

		// Token: 0x04008A67 RID: 35431
		private bool m_HasPublishVersion;

		// Token: 0x04008A68 RID: 35432
		private bool m_HasPublishVersionInited;

		// Token: 0x04008A69 RID: 35433
		private SPAudit m_Audit;

		// Token: 0x04008A6A RID: 35434
		private SPLinkCollectionPair m_lcp;

		// Token: 0x04008A6B RID: 35435
		private bool m_bCtSwitched;

		// Token: 0x04008A6C RID: 35436
		private SPListItem.SPListItemType m_listItemType;

		// Token: 0x04008A6D RID: 35437
		private uint m_uiItemsUpdateVersion;

		// Token: 0x04008A6E RID: 35438
		internal string m_bdcid;

		// Token: 0x04008A6F RID: 35439
		private IEntityInstance m_entityInstance;

		// Token: 0x04008A70 RID: 35440
		private object[] m_entityRow;

		// Token: 0x04008A71 RID: 35441
		private Dictionary<string, int> m_columnMap;

		// Token: 0x04008A72 RID: 35442
		private SPFile m_file;

		// Token: 0x04008A73 RID: 35443
		private bool m_fileInit;

		// Token: 0x04008A74 RID: 35444
		private SPFolder m_folder;

		// Token: 0x04008A75 RID: 35445
		private bool m_folderInit;

		// Token: 0x04008A76 RID: 35446
		private bool m_bIsNewForWorkflow;

		// Token: 0x04008A77 RID: 35447
		private bool m_bUnrestrictedUpdate;

		// Token: 0x04008A78 RID: 35448
		private SPDlpPolicyTip m_DlpPolicyTip;

		// Token: 0x04008A79 RID: 35449
		private static readonly object[] getDlpPolicyTipArgs = new object[2];

		// Token: 0x04008A7A RID: 35450
		private static readonly object[] overridePolicyTipArgs = new object[3];

		// Token: 0x04008A7B RID: 35451
		private Uri m_downloadUrl;

		// Token: 0x04008A7C RID: 35452
		private SPComplianceInformation m_ComplianceInformation;

		// Token: 0x04008A7D RID: 35453
		internal static readonly Guid ComplianceTagEveryWhereKillSwitch = new Guid("0A617435-633F-4B97-A66C-2B129AD5B77D");

		// Token: 0x04008A7E RID: 35454
		private bool m_bRecurIDSet;

		// Token: 0x04008A7F RID: 35455
		private bool m_isInstanceId;

		// Token: 0x04008A80 RID: 35456
		private bool m_isExceptionId;

		// Token: 0x04008A81 RID: 35457
		private bool m_isDelExceptionId;

		// Token: 0x04008A82 RID: 35458
		private SPFieldStringValues m_fieldValuesAsHtml;

		// Token: 0x04008A83 RID: 35459
		private SPFieldStringValues m_fieldValuesAsText;

		// Token: 0x04008A84 RID: 35460
		private SPFieldStringValues m_fieldValuesForEdit;

		// Token: 0x04008A85 RID: 35461
		private SPAttachmentCollection_Client m_Attachments_Client;

		// Token: 0x04008A86 RID: 35462
		private Dictionary<string, object> m_itemData;

		// Token: 0x04008A87 RID: 35463
		private SPWorkflowCollection m_workflows;

		// Token: 0x04008A88 RID: 35464
		private bool m_EffectivePermMaskCalculated;

		// Token: 0x04008A89 RID: 35465
		private SPBasePermissions m_EffectivePermMask;

		// Token: 0x04008A8A RID: 35466
		private bool? commentsDisabled = null;

		// Token: 0x04008A8B RID: 35467
		private SPCommentsDisabledScope? commentsDisabledScope = null;

		// Token: 0x04008A8C RID: 35468
		private bool m_bWorkflowFinalize;

		// Token: 0x04008A8D RID: 35469
		private bool? m_irmEnabled;

		// Token: 0x04008A8E RID: 35470
		private bool? m_irmEnabledByPolicy;

		// Token: 0x020014FE RID: 5374
		private enum SPListItemType
		{
			// Token: 0x04008A92 RID: 35474
			Standard,
			// Token: 0x04008A93 RID: 35475
			DiscussionRoot,
			// Token: 0x04008A94 RID: 35476
			DiscussionReply
		}

		// Token: 0x020014FF RID: 5375
		[Flags]
		internal enum ComplianceFlags
		{
			// Token: 0x04008A96 RID: 35478
			TagPolicyNone = 0,
			// Token: 0x04008A97 RID: 35479
			TagPolicyHold = 1,
			// Token: 0x04008A98 RID: 35480
			TagPolicyExplicit = 2,
			// Token: 0x04008A99 RID: 35481
			TagPolicyRecord = 4,
			// Token: 0x04008A9A RID: 35482
			TagPolicyReviewing = 8,
			// Token: 0x04008A9B RID: 35483
			TagPolicyReviewed = 16,
			// Token: 0x04008A9C RID: 35484
			TagPolicyInheritFromFolder = 64
		}

		// Token: 0x02001500 RID: 5376
		[Flags]
		internal enum GWFDI
		{
			// Token: 0x04008A9E RID: 35486
			None = 0,
			// Token: 0x04008A9F RID: 35487
			ListAssoc = 1,
			// Token: 0x04008AA0 RID: 35488
			CTAssoc = 2,
			// Token: 0x04008AA1 RID: 35489
			Workflows = 4,
			// Token: 0x04008AA2 RID: 35490
			WebAssoc = 8,
			// Token: 0x04008AA3 RID: 35491
			All = 15
		}

		// Token: 0x02001501 RID: 5377
		internal class SharedWithDetail
		{
			// Token: 0x04008AA4 RID: 35492
			public DateTime dateTime;

			// Token: 0x04008AA5 RID: 35493
			public string LoginName;
		}
	}
}
