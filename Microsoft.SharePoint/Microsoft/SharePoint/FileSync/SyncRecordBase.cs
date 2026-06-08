using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Linq;
using Cobalt;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Internal;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.FileSync
{
	// Token: 0x02003469 RID: 13417
	internal abstract class SyncRecordBase
	{
		// Token: 0x0601F499 RID: 128153 RVA: 0x00AC11FC File Offset: 0x00ABF3FC
		internal DocumentStream ForceHashRecalc(SPFile file, DocumentStream stm, out string outETag)
		{
			return this.ForceHashRecalcInternal(file, null, stm, out outETag);
		}

		// Token: 0x0601F49A RID: 128154 RVA: 0x00AC1208 File Offset: 0x00ABF408
		internal DocumentStream ForceHashRecalcOnETag(SPFile file, string inETag, DocumentStream stm)
		{
			string text;
			return this.ForceHashRecalcInternal(file, inETag, stm, out text);
		}

		// Token: 0x0601F49B RID: 128155 RVA: 0x00AC1250 File Offset: 0x00ABF450
		internal DocumentStream ForceHashRecalcInternal(SPFile file, string inETag, DocumentStream stm, out string outETag)
		{
			string newETag = null;
			string CTagNew = null;
			byte[] xorHash = null;
			long newLen = 0L;
			if (inETag != null && !SyncUtils.CompareETags(inETag, file.ETag, "SyncRecordBase.ForceHashRecalcInternal: Before"))
			{
				throw new SyncException(4001);
			}
			inETag = inETag ?? file.ETag;
			SyncUtils.LogETagExceptionHandler<SPFile>("SyncRecordBase.ForceHashRecalcInternal", inETag, out newETag, ref file, delegate
			{
				file.GenerateAndGetHash(out xorHash, out newETag, out CTagNew, out newLen, true);
			});
			if (inETag != null && !SyncUtils.CompareETags(inETag, newETag, "SyncRecordBase.ForceHashRecalcInternal: After"))
			{
				throw new SyncPreconditionFailedException(4001);
			}
			outETag = newETag;
			DocumentStream documentStream = new DocumentStream(stm.Name, stm.MimeType, stm.PreAuthURL, newLen, xorHash, stm.WriteValidationToken);
			ULS.SendTraceTag(5572608U, ULSCat.msoulscat_WSS_SkySync, ULSTraceLevel.Medium, "SyncRecordBase.ForceHashRecalcInternal: ResourceId=[{0}], ETag=[{1}], HashPresent=[{2}]", new object[]
			{
				SyncUtils.ToString(file.UniqueId),
				outETag,
				xorHash != null
			});
			return documentStream;
		}

		// Token: 0x0601F49C RID: 128156 RVA: 0x00AC13BC File Offset: 0x00ABF5BC
		[SuppressPoundPercentUnsafeRef(new string[] { "db2a2444-c301-4d70-a6df-38e7ac709538" })]
		protected void InitFromList(SPList list, bool initTotalSize)
		{
			if (list == null)
			{
				throw new SyncArgumentNullException("list");
			}
			this.m_list = list;
			if (initTotalSize)
			{
				bool includeStorageMetrics = this.m_list.ParentWeb.IncludeStorageMetrics;
				try
				{
					this.m_list.ParentWeb.IncludeStorageMetrics = true;
					this.TotalSize = this.m_list.RootFolder.StorageMetrics.TotalFileStreamSize.ToString(CultureInfo.InvariantCulture);
				}
				finally
				{
					this.m_list.ParentWeb.IncludeStorageMetrics = includeStorageMetrics;
				}
			}
			this.InternalPath = this.m_list.RootFolderUrl.Trim(new char[] { '/' });
			this.ItemType = SyncItemType.Folder;
			this.m_LazyInitvalues[SyncRecordField.ParentResourceID] = () => this.m_list.ID.ToString("n");
			this.m_LazyInitvalues[SyncRecordField.ResourceID] = () => SyncUtils.ResourceIdFromSPFolder(this.m_list.RootFolder);
			this.Path = "/RootFolder";
			this.RelationshipName = SPResourcePath.FromDecodedUrl("RootFolder");
			this.m_LazyInitvalues[SyncRecordField.ETag] = this.m_LazyInitvalues[SyncRecordField.ResourceID];
			this[SyncRecordField.DateCreated] = list.Created;
			this[SyncRecordField.DateModified] = list.LastItemModifiedDate;
			this.LazyInitializedKey = this.m_LazyInitvalues[SyncRecordField.ResourceID];
			this.LazyInitializedParentKey = this.m_LazyInitvalues[SyncRecordField.ParentResourceID];
			this.Permissions = this.PermissionsFromBasePermissions(this.m_list.EffectiveBasePermissions, SPFileSystemObjectType.Folder);
		}

		// Token: 0x0601F49D RID: 128157 RVA: 0x00AC153C File Offset: 0x00ABF73C
		public bool ContainsField(SyncRecordField field)
		{
			bool flag = this.m_values.ContainsKey(field);
			if (!flag)
			{
				this.InitializeLazyField(field);
				flag = this.m_values.ContainsKey(field);
			}
			return flag;
		}

		// Token: 0x0601F49E RID: 128158 RVA: 0x00AC156E File Offset: 0x00ABF76E
		public void AttachToResult(SyncRecordCollection recordSet)
		{
			this.RecordSet = recordSet;
			this.RecordSet.Add(this);
		}

		// Token: 0x0601F49F RID: 128159 RVA: 0x00AC1583 File Offset: 0x00ABF783
		public void ResetDocumentStreams()
		{
			this.m_defaultStream = null;
		}

		// Token: 0x0601F4A0 RID: 128160 RVA: 0x00AC158C File Offset: 0x00ABF78C
		protected void CopyDataFromBITSStreamInfo(SPFileBITSStreamInfo bitsStreamInfo)
		{
			this.ItemType = SyncItemType.Document;
			this.RelationshipName = bitsStreamInfo.Name;
			this.ParentResourceID = SyncUtils.ResourceIdFromUniqueId(bitsStreamInfo.ParentDocId);
			this.ETag = bitsStreamInfo.FinalETag;
			this.Key = this.ResourceID;
			this.ParentKey = this.ParentResourceID;
			this.Hash = bitsStreamInfo.XorHash;
			this.m_defaultStream = DocumentStream.FromBITS("Binary", bitsStreamInfo);
		}

		// Token: 0x0601F4A1 RID: 128161 RVA: 0x00AC1600 File Offset: 0x00ABF800
		internal bool AreEquivalentForSync(SyncRecordBase compareWith)
		{
			if (compareWith == null)
			{
				throw new ArgumentNullException("compareWith", "compareWith");
			}
			return string.Equals(this.UniqueKey, compareWith.UniqueKey, StringComparison.OrdinalIgnoreCase) && string.Equals(this.ResourceID, compareWith.ResourceID, StringComparison.OrdinalIgnoreCase) && string.Equals(this.ParentResourceID, compareWith.ParentResourceID, StringComparison.OrdinalIgnoreCase) && string.Equals(SPResourcePath.GetDecodedUrlOrDefault(this.RelationshipName), SPResourcePath.GetDecodedUrlOrDefault(compareWith.RelationshipName), StringComparison.OrdinalIgnoreCase) && string.Equals(this.ETag, compareWith.ETag, StringComparison.OrdinalIgnoreCase) && this.IsDeleted == compareWith.IsDeleted && (this.ItemType != SyncItemType.Document || DocumentStream.StreamEquals(this.DefaultStream, compareWith.DefaultStream));
		}

		// Token: 0x0601F4A2 RID: 128162 RVA: 0x00AC16BD File Offset: 0x00ABF8BD
		internal void CopyDataFromListItem(SPListItem item, ISyncView view)
		{
			this.CopyDataFromListItem(item, view, true);
		}

		// Token: 0x0601F4A3 RID: 128163 RVA: 0x00AC16C8 File Offset: 0x00ABF8C8
		[SuppressPoundPercentUnsafeRef(new string[] { "db2a2444-c301-4d70-a6df-38e7ac709538" })]
		internal void CopyDataFromListItem(SPListItem item, ISyncView view, bool recalcHashIfRequired)
		{
			if (item == null)
			{
				throw new ArgumentNullException("item", "item");
			}
			this.InternalPath = ((string)item["FileRef"]).Trim(new char[] { '/' });
			if (view != null && view.ViewFields != null)
			{
				IList<SyncRecordField> list = view.ViewFields.ToList<SyncRecordField>();
				foreach (SyncRecordField syncRecordField in list)
				{
					switch (syncRecordField)
					{
					case SyncRecordField.ItemType:
						this.ItemType = (SyncItemType)item.FileSystemObjectType;
						if (item.FileSystemObjectType == SPFileSystemObjectType.File)
						{
							this.ItemType = SyncItemType.Document;
							continue;
						}
						if (item.FileSystemObjectType == SPFileSystemObjectType.Folder)
						{
							this.ItemType = SyncItemType.Folder;
							continue;
						}
						this.ItemType = SyncItemType.Unknown;
						continue;
					case SyncRecordField.ResourceID:
						this.ResourceID = SyncUtils.ResourceIdFromUniqueId(item.UniqueId);
						continue;
					case SyncRecordField.ParentResourceID:
					{
						Guid parentUniqueId = item.ParentUniqueId;
						this.ParentResourceID = SyncUtils.ResourceIdFromUniqueId(parentUniqueId);
						continue;
					}
					case SyncRecordField.RelationshipName:
						this.RelationshipName = item.LeafName;
						continue;
					case SyncRecordField.DateCreated:
						break;
					case SyncRecordField.DateModified:
						this[syncRecordField] = SyncUtils.GetUTCDateTimeFromListItem(item, "Modified", false);
						continue;
					case SyncRecordField.DateCreatedOnClient:
					case SyncRecordField.DateModifiedOnClient:
						continue;
					case SyncRecordField.ETag:
						this.ETag = item.ETag;
						continue;
					case SyncRecordField.IsDeleted:
						goto IL_06D4;
					case SyncRecordField.ProgId:
						this[syncRecordField] = item.ProgId;
						continue;
					case SyncRecordField.ModifierIdentity:
						this.OriginatorId = item.OriginatorId;
						continue;
					case SyncRecordField.CobaltInformation:
						if (item.Properties.ContainsKey("vti_bitsstubfile") && string.Equals("TRUE", (string)item.Properties["vti_bitsstubfile"], StringComparison.OrdinalIgnoreCase))
						{
							CobaltInformation cobaltInformation = new CobaltInformation(false, true);
							this[SyncRecordField.CobaltInformation] = cobaltInformation;
							continue;
						}
						continue;
					case SyncRecordField.DocumentStream:
						if (item.FileSystemObjectType != SPFileSystemObjectType.File)
						{
							continue;
						}
						this.m_defaultStream = DocumentStream.FromListItem(item);
						if (recalcHashIfRequired)
						{
							this.RecalculateHashIfNullOrForced(item);
							continue;
						}
						continue;
					case SyncRecordField.Path:
					{
						int length = item.ParentList.RootFolderUrl.Length;
						string text = ((string)item["FileRef"]).Trim(new char[] { '/' });
						if (text.Length >= length)
						{
							text = "/RootFolder/" + text.Substring(length);
							this.Path = text;
							continue;
						}
						continue;
					}
					case SyncRecordField.LastBITSCommit:
						if (item.FileSystemObjectType == SPFileSystemObjectType.File)
						{
							this.m_lastBitsCommitStream = item.LastBITSCommit;
							continue;
						}
						continue;
					case SyncRecordField.ID:
						this.InternalID = item.ID;
						continue;
					case SyncRecordField.ItemChildCount:
					{
						string text2 = (string)item["ItemChildCount"];
						this.InternalItemChildCount = Convert.ToInt32(text2, CultureInfo.InvariantCulture);
						continue;
					}
					case SyncRecordField.FolderChildCount:
					{
						string text3 = (string)item["FolderChildCount"];
						this.InternalFolderChildCount = Convert.ToInt32(text3, CultureInfo.InvariantCulture);
						continue;
					}
					case SyncRecordField.TotalSize:
						try
						{
							this.TotalSize = (string)item["SMTotalFileStreamSize"];
							continue;
						}
						catch (ArgumentException)
						{
							continue;
						}
						break;
					case SyncRecordField.Hash:
						if (this.DefaultStream != null)
						{
							this.Hash = this.DefaultStream.XorHash;
							continue;
						}
						continue;
					case SyncRecordField.VersionToken:
						this.VersionToken = SyncRecordBase.VersionTokenFromListItem(item);
						continue;
					case SyncRecordField.Permissions:
						this.Permissions = this.PermissionsFromListItem(item);
						continue;
					case SyncRecordField.CheckedOutFileInfo:
						if (item.FileSystemObjectType == SPFileSystemObjectType.File)
						{
							this.SetCheckedOutStateFromListItem(item);
							continue;
						}
						continue;
					case SyncRecordField.WriteValidationToken:
						if (item.FileSystemObjectType == SPFileSystemObjectType.File)
						{
							this.WriteValidationToken = item.WriteValidationToken;
							continue;
						}
						continue;
					case SyncRecordField.DirtyState:
						this.IsDirty = !this.m_bDocumentCleanedUp && (item.FileSystemObjectType == SPFileSystemObjectType.File && SyncUtils.EnableListSchemaVersionCheck(item.ParentList)) && ((item.ListSchemaVersion != null && item.ListSchemaVersion.Value != item.ParentList.ListSchemaVersion && item.IsParsable) || item.IsDirty);
						continue;
					case SyncRecordField.SharedWithUsers:
						if (item.Properties.ContainsKey("SharedWithUsers") && item.Properties["SharedWithUsers"] != null)
						{
							this.SharedWithUsers = item.Properties["SharedWithUsers"] as string;
							continue;
						}
						continue;
					case SyncRecordField.UnifiedCompliancePolicyUIAction:
						this.UnifiedCompliancePolicyUIAction = item.GetValue("_ip_UnifiedCompliancePolicyUIAction", false) as string;
						continue;
					case SyncRecordField.Author:
						this.Author = item.GetValue("Author", false) as string;
						continue;
					case SyncRecordField.AppAuthor:
						this.AppAuthor = item.GetValue("AppAuthor", false) as string;
						continue;
					case SyncRecordField.DatePictureTaken:
						if (item.Properties.ContainsKey("vti_exif_DatePictureTaken") && item.Properties["vti_exif_DatePictureTaken"] != null)
						{
							this.DatePictureTaken = (item.Properties["vti_exif_DatePictureTaken"] as DateTime?).GetValueOrDefault().ToUniversalTime();
							continue;
						}
						continue;
					case SyncRecordField.IrmState:
						if (item.FileSystemObjectType == SPFileSystemObjectType.File)
						{
							this.SetIrmStateFromListItem(item);
							continue;
						}
						continue;
					case SyncRecordField.VirusStatus:
					{
						string text4 = item["_VirusStatus"] as string;
						SPVirusCheckStatus? spvirusCheckStatus = null;
						if (!string.IsNullOrEmpty(text4))
						{
							spvirusCheckStatus = (SPVirusCheckStatus?)Enum.Parse(typeof(SPVirusCheckStatus), text4);
						}
						this.VirusStatus = spvirusCheckStatus;
						continue;
					}
					case SyncRecordField.SharingLevel:
					{
						if (item.ParentList.BaseTemplate != SPListTemplateType.MySiteDocumentLibrary || this.SyncRequestContext == null || !this.SyncRequestContext.EmitSharingLevel)
						{
							continue;
						}
						string text5 = item.GetValue("PrincipalCount", false) as string;
						if (!string.IsNullOrEmpty(text5) && !text5.Equals("0", StringComparison.InvariantCulture))
						{
							this.SharingLevel = SharingLevel.Shared;
							continue;
						}
						continue;
					}
					case SyncRecordField.SpecialFolderType:
					{
						SpecialFolderType specialFolderType;
						if (SPFileSystemObjectType.Folder == item.FileSystemObjectType && item.ParentList.BaseTemplate == SPListTemplateType.MySiteDocumentLibrary && this.SyncRequestContext != null && this.SyncRequestContext.EmitSpecialFolders && item.ParentList.SpecialFolderInfo.TryGetValue(item.UniqueId, out specialFolderType))
						{
							this.SpecialFolderType = new SpecialFolderType?(specialFolderType);
							continue;
						}
						continue;
					}
					case SyncRecordField.MediaServiceFastMetadata:
						this.MediaServiceFastMetadata = item.GetValue("MediaServiceFastMetadata", false) as string;
						continue;
					default:
						goto IL_06D4;
					}
					this[syncRecordField] = SyncUtils.GetUTCDateTimeFromListItem(item, "Created", false);
					continue;
					IL_06D4:
					ULS.SendTraceTag(4485411U, ULSCat.msoulscat_WSS_SkySync, ULSTraceLevel.Unexpected, "SyncRecord.CopyDataFromListItem: unknown sync record field. field={0}", new object[] { syncRecordField });
				}
				return;
			}
			ULS.SendTraceTag(6690307U, ULSCat.msoulscat_WSS_SkySync, ULSTraceLevel.High, "SyncRecord.CopyDateFromListItem: view or view.Fields is null");
			if (view == null)
			{
				throw new ArgumentNullException("view", "view");
			}
			throw new ArgumentNullException("view.ViewFields", "view.ViewFields");
		}

		// Token: 0x0601F4A4 RID: 128164 RVA: 0x00AC1E24 File Offset: 0x00AC0024
		private void SetIrmStateFromListItem(SPListItem item)
		{
			if (!item.EffectiveIndividualIrmEnabled)
			{
				return;
			}
			DocumentIrmState documentIrmState = new DocumentIrmState();
			documentIrmState.Enabled = true;
			if (item.DocumentAccessExpireEnabled)
			{
				documentIrmState.DocumentAccessExpireDays = item.DocumentAccessExpireDays;
			}
			int? num2;
			int? num = (num2 = item.Properties["vti_IrmPolicySettingsVersion"] as int?);
			if (num2 != null)
			{
				documentIrmState.PolicyState = num.Value;
			}
			this.IrmState = documentIrmState;
		}

		// Token: 0x0601F4A5 RID: 128165 RVA: 0x00AC1E98 File Offset: 0x00AC0098
		private void RecalculateHashIfNullOrForced(SPListItem item)
		{
			if (this.m_defaultStream.XorHash == null || this.ForceRecalculateHash)
			{
				if (this.ForceRecalculateHash)
				{
					ULS.SendTraceTag(18093062U, ULSCat.msoulscat_WSS_SkySync, ULSTraceLevel.Medium, "Recalculating hash due to X-ForceRecalculateHash header");
				}
				string text;
				this.m_defaultStream = this.ForceHashRecalc(item.File, this.m_defaultStream, out text);
				this.ETag = text;
				this.m_bDocumentCleanedUp = true;
			}
		}

		// Token: 0x0601F4A6 RID: 128166 RVA: 0x00AC1F00 File Offset: 0x00AC0100
		internal static VersionToken VersionTokenFromListItem(SPListItem item)
		{
			VersionToken versionToken = null;
			try
			{
				if (!SPKillSwitch.IsActivated(SyncRecordBase.s_guidDisableBSNVersionToken, "11/30/2016", "SNAP_DisableBSNVersionToken") && item.ParentList != null && !SPUtility.IsMySiteDocumentLibrary(item.ParentList.BaseTemplate) && item.FileSystemObjectType == SPFileSystemObjectType.File)
				{
					object value = item.GetValue("BSN", false);
					if (value != null)
					{
						ulong num = Convert.ToUInt64(value);
						versionToken = new BsnVersionToken(num);
					}
				}
			}
			catch
			{
				ULS.SendTraceTag(20812037U, ULSCat.msoulscat_WSS_SkySync, ULSTraceLevel.Medium, "SyncRecord.VersionTokenFromListItem: unable to retrieve BSN from list item.");
			}
			if (versionToken == null)
			{
				try
				{
					int num2 = (int)item["_UIVersion"];
					uint num3 = (uint)(num2 / SPListItem.MAX_MINORVERSION);
					uint num4 = (uint)(num2 % SPListItem.MAX_MINORVERSION);
					versionToken = new MajorMinorVersionToken(num3, num4);
				}
				catch
				{
					ULS.SendTraceTag(8759490U, ULSCat.msoulscat_WSS_SkySync, ULSTraceLevel.High, "SyncRecord.VersionTokenFromListItem: unable to retrieve UIVersion from list item.");
				}
			}
			return versionToken;
		}

		// Token: 0x0601F4A7 RID: 128167 RVA: 0x00AC1FF0 File Offset: 0x00AC01F0
		protected Permissions PermissionsFromBasePermissions(SPBasePermissions perms, SPFileSystemObjectType type)
		{
			Permissions permissions = Permissions.None;
			if (perms.HasFlag(SPBasePermissions.OpenItems))
			{
				permissions |= Permissions.Read;
			}
			if (perms.HasFlag(SPBasePermissions.EditListItems))
			{
				permissions |= Permissions.Edit;
			}
			if (perms.HasFlag(SPBasePermissions.AddListItems) && type == SPFileSystemObjectType.Folder)
			{
				permissions |= Permissions.Add;
			}
			if (perms.HasFlag(SPBasePermissions.DeleteListItems))
			{
				permissions |= Permissions.Delete;
			}
			if (perms.HasFlag(SPBasePermissions.ViewListItems))
			{
				permissions |= Permissions.View;
			}
			return permissions;
		}

		// Token: 0x0601F4A8 RID: 128168 RVA: 0x00AC2080 File Offset: 0x00AC0280
		protected Permissions PermissionsFromListItem(SPListItem item)
		{
			Permissions permissions = this.PermissionsFromBasePermissions(item.EffectiveBasePermissions, item.FileSystemObjectType);
			if (item.FileSystemObjectType == SPFileSystemObjectType.File && !permissions.HasFlag(Permissions.Read) && permissions.HasFlag(Permissions.View) && !item.ServerRedirected && (!item.EffectiveBasePermissions.HasFlag(SPBasePermissions.ViewItemsRequiresOpen) || item.EffectiveBasePermissions.HasFlag(SPBasePermissions.OpenItems)))
			{
				permissions |= Permissions.Read;
			}
			SPBasePermissions effectiveBasePermissions = item.EffectiveBasePermissions;
			if (!effectiveBasePermissions.HasFlag(SPBasePermissions.AddAndCustomizePages) && !SyncPolicySettings.CanUploadFilesWithNoExecuteFlag(item.ParentList))
			{
				SPFileExtensionsCollection internalWebFileExtensions = item.ParentList.ParentWeb.Site.WebApplication.InternalWebFileExtensions;
				string text = string.Empty;
				try
				{
					text = global::System.IO.Path.GetExtension(item.Name);
				}
				catch
				{
					ULS.SendTraceTag(18748288U, ULSCat.msoulscat_WSS_SkySync, ULSTraceLevel.High, "File name contains invalid chars. List item Id: {0}", new object[] { item.UniqueId.ToString() });
				}
				if (internalWebFileExtensions.ContainExtension(text))
				{
					permissions &= ~Permissions.Read;
					permissions &= ~Permissions.Edit;
				}
			}
			return permissions;
		}

		// Token: 0x0601F4A9 RID: 128169 RVA: 0x00AC21D4 File Offset: 0x00AC03D4
		private void SetCheckedOutStateFromListItem(SPListItem item)
		{
			if (SPContext.Current == null || SPContext.Current.Web == null || SPContext.Current.Web.CurrentUser == null)
			{
				return;
			}
			this.CheckedOutFileInfo = new CheckedOutFileInfo();
			string text = item["CheckedOutUserId"] as string;
			if (!string.IsNullOrEmpty(text))
			{
				SPFieldLookupValue spfieldLookupValue = new SPFieldLookupValue(text);
				if (!string.IsNullOrEmpty(spfieldLookupValue.LookupValue))
				{
					int id = SPContext.Current.Web.CurrentUser.ID;
					this.CheckedOutFileInfo.CheckedOutState = ((spfieldLookupValue.LookupValue == id.ToString(CultureInfo.InvariantCulture)) ? CheckedOutState.Self : CheckedOutState.Other);
					string text2 = item["CheckedOutTitle"] as string;
					if (!string.IsNullOrEmpty(text2))
					{
						spfieldLookupValue = new SPFieldLookupValue(text2);
						this.CheckedOutFileInfo.CheckedOutByUser = spfieldLookupValue.LookupValue;
					}
				}
			}
		}

		// Token: 0x1700A151 RID: 41297
		public object this[SyncRecordField field]
		{
			get
			{
				if (!this.ContainsField(field))
				{
					this.InitializeLazyField(field);
					if (!this.ContainsField(field))
					{
						return null;
					}
				}
				return this.m_values[field];
			}
			set
			{
				this.m_values[field] = value;
			}
		}

		// Token: 0x1700A152 RID: 41298
		// (get) Token: 0x0601F4AC RID: 128172 RVA: 0x00AC22E7 File Offset: 0x00AC04E7
		// (set) Token: 0x0601F4AD RID: 128173 RVA: 0x00AC22EF File Offset: 0x00AC04EF
		public SyncRecordCollection RecordSet { get; protected set; }

		// Token: 0x1700A153 RID: 41299
		// (get) Token: 0x0601F4AE RID: 128174 RVA: 0x00AC22F8 File Offset: 0x00AC04F8
		// (set) Token: 0x0601F4AF RID: 128175 RVA: 0x00AC2326 File Offset: 0x00AC0526
		internal string Key
		{
			get
			{
				if (this.m_Key == null && this.m_LazyInitializedKey != null)
				{
					this.m_Key = this.m_LazyInitializedKey() as string;
				}
				return this.m_Key;
			}
			set
			{
				this.m_Key = value;
			}
		}

		// Token: 0x1700A154 RID: 41300
		// (set) Token: 0x0601F4B0 RID: 128176 RVA: 0x00AC232F File Offset: 0x00AC052F
		protected Func<object> LazyInitializedKey
		{
			set
			{
				this.m_LazyInitializedKey = value;
			}
		}

		// Token: 0x1700A155 RID: 41301
		// (get) Token: 0x0601F4B1 RID: 128177 RVA: 0x00AC2338 File Offset: 0x00AC0538
		// (set) Token: 0x0601F4B2 RID: 128178 RVA: 0x00AC2366 File Offset: 0x00AC0566
		internal string ParentKey
		{
			get
			{
				if (this.m_ParentKey == null && this.m_LazyInitializedParentKey != null)
				{
					this.m_ParentKey = this.m_LazyInitializedParentKey() as string;
				}
				return this.m_ParentKey;
			}
			set
			{
				this.m_ParentKey = value;
			}
		}

		// Token: 0x1700A156 RID: 41302
		// (set) Token: 0x0601F4B3 RID: 128179 RVA: 0x00AC236F File Offset: 0x00AC056F
		protected Func<object> LazyInitializedParentKey
		{
			set
			{
				this.m_LazyInitializedParentKey = value;
			}
		}

		// Token: 0x1700A157 RID: 41303
		// (get) Token: 0x0601F4B4 RID: 128180 RVA: 0x00AC2378 File Offset: 0x00AC0578
		// (set) Token: 0x0601F4B5 RID: 128181 RVA: 0x00AC2380 File Offset: 0x00AC0580
		internal string InternalPath { get; set; }

		// Token: 0x1700A158 RID: 41304
		// (get) Token: 0x0601F4B6 RID: 128182 RVA: 0x00AC238C File Offset: 0x00AC058C
		public IEnumerable<SyncRecordBase> Items
		{
			get
			{
				if (SyncItemType.Folder != this.ItemType)
				{
					ULS.SendTraceTag(4485404U, ULSCat.msoulscat_WSS_SkySync, ULSTraceLevel.High, "SyncRecordBase.Items: Do not access SyncRecordBase.Items when type is not Folder. ItemType:{0}", new object[] { this.ItemType });
					throw new SyncInvalidOperationException("Cannot access SyncRecordBase.Items on a non-Folder");
				}
				if (this.RecordSet == null)
				{
					throw new SyncInvalidOperationException("Cannot access SyncRecordBase.Items when record is not part of a RecordSet. SyncRecordBase.Items: Do not access SyncRecordBase.Items when record is not part of a RecordSet.  Use SyncRecordBase.AttachToResult to assemble a results set.");
				}
				return this.RecordSet.GetChildren(this.Key);
			}
		}

		// Token: 0x0601F4B7 RID: 128183 RVA: 0x00AC23FD File Offset: 0x00AC05FD
		private void InitializeLazyField(SyncRecordField field)
		{
			if (this.m_LazyInitvalues.ContainsKey(field))
			{
				this[field] = this.m_LazyInitvalues[field]();
			}
		}

		// Token: 0x1700A159 RID: 41305
		// (get) Token: 0x0601F4B8 RID: 128184 RVA: 0x00AC2425 File Offset: 0x00AC0625
		// (set) Token: 0x0601F4B9 RID: 128185 RVA: 0x00AC2440 File Offset: 0x00AC0640
		public int InternalID
		{
			get
			{
				if (this.ContainsField(SyncRecordField.ID))
				{
					return (int)this[SyncRecordField.ID];
				}
				return -1;
			}
			set
			{
				this[SyncRecordField.ID] = value;
			}
		}

		// Token: 0x1700A15A RID: 41306
		// (get) Token: 0x0601F4BA RID: 128186 RVA: 0x00AC2450 File Offset: 0x00AC0650
		// (set) Token: 0x0601F4BB RID: 128187 RVA: 0x00AC246B File Offset: 0x00AC066B
		public int InternalItemChildCount
		{
			get
			{
				if (this.ContainsField(SyncRecordField.ItemChildCount))
				{
					return (int)this[SyncRecordField.ItemChildCount];
				}
				return -1;
			}
			set
			{
				this[SyncRecordField.ItemChildCount] = value;
			}
		}

		// Token: 0x1700A15B RID: 41307
		// (get) Token: 0x0601F4BC RID: 128188 RVA: 0x00AC247B File Offset: 0x00AC067B
		// (set) Token: 0x0601F4BD RID: 128189 RVA: 0x00AC2496 File Offset: 0x00AC0696
		public int InternalFolderChildCount
		{
			get
			{
				if (this.ContainsField(SyncRecordField.FolderChildCount))
				{
					return (int)this[SyncRecordField.FolderChildCount];
				}
				return -1;
			}
			set
			{
				this[SyncRecordField.FolderChildCount] = value;
			}
		}

		// Token: 0x1700A15C RID: 41308
		// (get) Token: 0x0601F4BE RID: 128190 RVA: 0x00AC24A6 File Offset: 0x00AC06A6
		// (set) Token: 0x0601F4BF RID: 128191 RVA: 0x00AC24BF File Offset: 0x00AC06BF
		public SyncItemType ItemType
		{
			get
			{
				if (this.ContainsField(SyncRecordField.ItemType))
				{
					return (SyncItemType)this[SyncRecordField.ItemType];
				}
				return SyncItemType.Unknown;
			}
			set
			{
				this[SyncRecordField.ItemType] = value;
			}
		}

		// Token: 0x1700A15D RID: 41309
		// (get) Token: 0x0601F4C0 RID: 128192 RVA: 0x00AC24CE File Offset: 0x00AC06CE
		// (set) Token: 0x0601F4C1 RID: 128193 RVA: 0x00AC24E7 File Offset: 0x00AC06E7
		public string ResourceID
		{
			get
			{
				if (this.ContainsField(SyncRecordField.ResourceID))
				{
					return (string)this[SyncRecordField.ResourceID];
				}
				return null;
			}
			set
			{
				this[SyncRecordField.ResourceID] = value;
			}
		}

		// Token: 0x1700A15E RID: 41310
		// (get) Token: 0x0601F4C2 RID: 128194 RVA: 0x00AC24F1 File Offset: 0x00AC06F1
		// (set) Token: 0x0601F4C3 RID: 128195 RVA: 0x00AC250A File Offset: 0x00AC070A
		public string ParentResourceID
		{
			get
			{
				if (this.ContainsField(SyncRecordField.ParentResourceID))
				{
					return (string)this[SyncRecordField.ParentResourceID];
				}
				return null;
			}
			set
			{
				this[SyncRecordField.ParentResourceID] = value;
			}
		}

		// Token: 0x1700A15F RID: 41311
		// (get) Token: 0x0601F4C4 RID: 128196 RVA: 0x00AC2514 File Offset: 0x00AC0714
		// (set) Token: 0x0601F4C5 RID: 128197 RVA: 0x00AC252D File Offset: 0x00AC072D
		public string ETag
		{
			get
			{
				if (this.ContainsField(SyncRecordField.ETag))
				{
					return (string)this[SyncRecordField.ETag];
				}
				return null;
			}
			set
			{
				this[SyncRecordField.ETag] = value;
			}
		}

		// Token: 0x1700A160 RID: 41312
		// (get) Token: 0x0601F4C6 RID: 128198 RVA: 0x00AC2537 File Offset: 0x00AC0737
		// (set) Token: 0x0601F4C7 RID: 128199 RVA: 0x00AC2552 File Offset: 0x00AC0752
		public string TotalSize
		{
			get
			{
				if (this.ContainsField(SyncRecordField.TotalSize))
				{
					return (string)this[SyncRecordField.TotalSize];
				}
				return null;
			}
			set
			{
				this[SyncRecordField.TotalSize] = value;
			}
		}

		// Token: 0x1700A161 RID: 41313
		// (get) Token: 0x0601F4C8 RID: 128200 RVA: 0x00AC255D File Offset: 0x00AC075D
		// (set) Token: 0x0601F4C9 RID: 128201 RVA: 0x00AC2576 File Offset: 0x00AC0776
		public SPResourcePath RelationshipName
		{
			get
			{
				if (this.ContainsField(SyncRecordField.RelationshipName))
				{
					return (SPResourcePath)this[SyncRecordField.RelationshipName];
				}
				return null;
			}
			set
			{
				this[SyncRecordField.RelationshipName] = value;
			}
		}

		// Token: 0x1700A162 RID: 41314
		// (get) Token: 0x0601F4CA RID: 128202 RVA: 0x00AC2580 File Offset: 0x00AC0780
		// (set) Token: 0x0601F4CB RID: 128203 RVA: 0x00AC259B File Offset: 0x00AC079B
		public string Path
		{
			get
			{
				if (this.ContainsField(SyncRecordField.Path))
				{
					return (string)this[SyncRecordField.Path];
				}
				return null;
			}
			set
			{
				this[SyncRecordField.Path] = value;
			}
		}

		// Token: 0x1700A163 RID: 41315
		// (get) Token: 0x0601F4CC RID: 128204 RVA: 0x00AC25A6 File Offset: 0x00AC07A6
		// (set) Token: 0x0601F4CD RID: 128205 RVA: 0x00AC25C1 File Offset: 0x00AC07C1
		internal string Author
		{
			get
			{
				if (this.ContainsField(SyncRecordField.Author))
				{
					return (string)this[SyncRecordField.Author];
				}
				return null;
			}
			set
			{
				this[SyncRecordField.Author] = value;
			}
		}

		// Token: 0x1700A164 RID: 41316
		// (get) Token: 0x0601F4CE RID: 128206 RVA: 0x00AC25CC File Offset: 0x00AC07CC
		// (set) Token: 0x0601F4CF RID: 128207 RVA: 0x00AC25E7 File Offset: 0x00AC07E7
		internal string AppAuthor
		{
			get
			{
				if (this.ContainsField(SyncRecordField.AppAuthor))
				{
					return (string)this[SyncRecordField.AppAuthor];
				}
				return null;
			}
			set
			{
				this[SyncRecordField.AppAuthor] = value;
			}
		}

		// Token: 0x1700A165 RID: 41317
		// (get) Token: 0x0601F4D0 RID: 128208 RVA: 0x00AC25F2 File Offset: 0x00AC07F2
		// (set) Token: 0x0601F4D1 RID: 128209 RVA: 0x00AC2611 File Offset: 0x00AC0811
		internal DateTime DatePictureTaken
		{
			get
			{
				if (this.ContainsField(SyncRecordField.DatePictureTaken))
				{
					return (DateTime)this[SyncRecordField.DatePictureTaken];
				}
				return DateTime.MinValue;
			}
			set
			{
				this[SyncRecordField.DatePictureTaken] = value;
			}
		}

		// Token: 0x1700A166 RID: 41318
		// (get) Token: 0x0601F4D2 RID: 128210 RVA: 0x00AC2621 File Offset: 0x00AC0821
		// (set) Token: 0x0601F4D3 RID: 128211 RVA: 0x00AC263C File Offset: 0x00AC083C
		internal string UnifiedCompliancePolicyUIAction
		{
			get
			{
				if (this.ContainsField(SyncRecordField.UnifiedCompliancePolicyUIAction))
				{
					return (string)this[SyncRecordField.UnifiedCompliancePolicyUIAction];
				}
				return null;
			}
			set
			{
				this[SyncRecordField.UnifiedCompliancePolicyUIAction] = value;
			}
		}

		// Token: 0x1700A167 RID: 41319
		// (get) Token: 0x0601F4D4 RID: 128212 RVA: 0x00AC2647 File Offset: 0x00AC0847
		// (set) Token: 0x0601F4D5 RID: 128213 RVA: 0x00AC2662 File Offset: 0x00AC0862
		internal string SharedWithUsers
		{
			get
			{
				if (this.ContainsField(SyncRecordField.SharedWithUsers))
				{
					return (string)this[SyncRecordField.SharedWithUsers];
				}
				return null;
			}
			set
			{
				this[SyncRecordField.SharedWithUsers] = value;
			}
		}

		// Token: 0x1700A168 RID: 41320
		// (get) Token: 0x0601F4D6 RID: 128214 RVA: 0x00AC266D File Offset: 0x00AC086D
		// (set) Token: 0x0601F4D7 RID: 128215 RVA: 0x00AC2688 File Offset: 0x00AC0888
		public bool IsDeleted
		{
			get
			{
				return this.ContainsField(SyncRecordField.IsDeleted) && (bool)this[SyncRecordField.IsDeleted];
			}
			set
			{
				if (value)
				{
					this[SyncRecordField.IsDeleted] = value;
					return;
				}
				this.m_values.Remove(SyncRecordField.IsDeleted);
			}
		}

		// Token: 0x1700A169 RID: 41321
		// (get) Token: 0x0601F4D8 RID: 128216 RVA: 0x00AC26AC File Offset: 0x00AC08AC
		public string UniqueKey
		{
			get
			{
				if (!string.IsNullOrEmpty(this.ResourceID))
				{
					return this.ResourceID;
				}
				return string.Format(CultureInfo.CurrentCulture, "{0}/{1}", new object[] { this.ParentResourceID, this.RelationshipName });
			}
		}

		// Token: 0x1700A16A RID: 41322
		// (get) Token: 0x0601F4D9 RID: 128217 RVA: 0x00AC27D4 File Offset: 0x00AC09D4
		public IEnumerable<DocumentStream> DocumentStreams
		{
			get
			{
				if (this.m_defaultStream != null)
				{
					yield return this.m_defaultStream;
				}
				yield break;
			}
		}

		// Token: 0x1700A16B RID: 41323
		// (get) Token: 0x0601F4DA RID: 128218 RVA: 0x00AC27F1 File Offset: 0x00AC09F1
		// (set) Token: 0x0601F4DB RID: 128219 RVA: 0x00AC27F9 File Offset: 0x00AC09F9
		public DocumentStream DefaultStream
		{
			get
			{
				return this.m_defaultStream;
			}
			set
			{
				this.m_defaultStream = value;
			}
		}

		// Token: 0x1700A16C RID: 41324
		// (get) Token: 0x0601F4DC RID: 128220 RVA: 0x00AC2802 File Offset: 0x00AC0A02
		// (set) Token: 0x0601F4DD RID: 128221 RVA: 0x00AC280A File Offset: 0x00AC0A0A
		public SPFileBITSStreamInfo LastBITSCommitStreamInfo
		{
			get
			{
				return this.m_lastBitsCommitStream;
			}
			set
			{
				this.m_lastBitsCommitStream = value;
			}
		}

		// Token: 0x1700A16D RID: 41325
		// (get) Token: 0x0601F4DE RID: 128222 RVA: 0x00AC2814 File Offset: 0x00AC0A14
		// (set) Token: 0x0601F4DF RID: 128223 RVA: 0x00AC284D File Offset: 0x00AC0A4D
		public Guid OriginatorId
		{
			get
			{
				if (!this.IsDirty && this.ContainsField(SyncRecordField.ModifierIdentity))
				{
					object obj = this[SyncRecordField.ModifierIdentity];
					return SyncUtils.OriginatorIdFromModifierIdentity((KeyValuePair<string, string>?)obj);
				}
				return Guid.Empty;
			}
			set
			{
				this[SyncRecordField.ModifierIdentity] = SyncUtils.ModifierIdentityFromOriginatorId(value);
			}
		}

		// Token: 0x1700A16E RID: 41326
		// (get) Token: 0x0601F4E0 RID: 128224 RVA: 0x00AC2862 File Offset: 0x00AC0A62
		// (set) Token: 0x0601F4E1 RID: 128225 RVA: 0x00AC2885 File Offset: 0x00AC0A85
		public byte[] Hash
		{
			get
			{
				if (!this.IsDirty && this.ContainsField(SyncRecordField.Hash))
				{
					return (byte[])this[SyncRecordField.Hash];
				}
				return null;
			}
			set
			{
				this[SyncRecordField.Hash] = value;
			}
		}

		// Token: 0x1700A16F RID: 41327
		// (get) Token: 0x0601F4E2 RID: 128226 RVA: 0x00AC2890 File Offset: 0x00AC0A90
		// (set) Token: 0x0601F4E3 RID: 128227 RVA: 0x00AC28B3 File Offset: 0x00AC0AB3
		public VersionToken VersionToken
		{
			get
			{
				if (!this.IsDirty && this.ContainsField(SyncRecordField.VersionToken))
				{
					return (VersionToken)this[SyncRecordField.VersionToken];
				}
				return null;
			}
			set
			{
				this[SyncRecordField.VersionToken] = value;
			}
		}

		// Token: 0x1700A170 RID: 41328
		// (get) Token: 0x0601F4E4 RID: 128228 RVA: 0x00AC28BE File Offset: 0x00AC0ABE
		// (set) Token: 0x0601F4E5 RID: 128229 RVA: 0x00AC28D9 File Offset: 0x00AC0AD9
		public Permissions Permissions
		{
			get
			{
				if (this.ContainsField(SyncRecordField.Permissions))
				{
					return (Permissions)this[SyncRecordField.Permissions];
				}
				return Permissions.None;
			}
			set
			{
				this[SyncRecordField.Permissions] = value;
			}
		}

		// Token: 0x1700A171 RID: 41329
		// (get) Token: 0x0601F4E6 RID: 128230 RVA: 0x00AC28E9 File Offset: 0x00AC0AE9
		// (set) Token: 0x0601F4E7 RID: 128231 RVA: 0x00AC2904 File Offset: 0x00AC0B04
		public CheckedOutFileInfo CheckedOutFileInfo
		{
			get
			{
				if (this.ContainsField(SyncRecordField.CheckedOutFileInfo))
				{
					return (CheckedOutFileInfo)this[SyncRecordField.CheckedOutFileInfo];
				}
				return null;
			}
			set
			{
				this[SyncRecordField.CheckedOutFileInfo] = value;
			}
		}

		// Token: 0x1700A172 RID: 41330
		// (get) Token: 0x0601F4E8 RID: 128232 RVA: 0x00AC290F File Offset: 0x00AC0B0F
		// (set) Token: 0x0601F4E9 RID: 128233 RVA: 0x00AC292A File Offset: 0x00AC0B2A
		public byte[] WriteValidationToken
		{
			get
			{
				if (this.ContainsField(SyncRecordField.WriteValidationToken))
				{
					return (byte[])this[SyncRecordField.WriteValidationToken];
				}
				return null;
			}
			set
			{
				this[SyncRecordField.WriteValidationToken] = value;
			}
		}

		// Token: 0x1700A173 RID: 41331
		// (get) Token: 0x0601F4EA RID: 128234 RVA: 0x00AC2935 File Offset: 0x00AC0B35
		// (set) Token: 0x0601F4EB RID: 128235 RVA: 0x00AC2950 File Offset: 0x00AC0B50
		public bool IsDirty
		{
			get
			{
				return this.ContainsField(SyncRecordField.DirtyState) && (bool)this[SyncRecordField.DirtyState];
			}
			set
			{
				this[SyncRecordField.DirtyState] = value;
			}
		}

		// Token: 0x1700A174 RID: 41332
		// (get) Token: 0x0601F4EC RID: 128236 RVA: 0x00AC2960 File Offset: 0x00AC0B60
		// (set) Token: 0x0601F4ED RID: 128237 RVA: 0x00AC297B File Offset: 0x00AC0B7B
		public DocumentIrmState IrmState
		{
			get
			{
				if (this.ContainsField(SyncRecordField.IrmState))
				{
					return (DocumentIrmState)this[SyncRecordField.IrmState];
				}
				return null;
			}
			set
			{
				this[SyncRecordField.IrmState] = value;
			}
		}

		// Token: 0x1700A175 RID: 41333
		// (get) Token: 0x0601F4EE RID: 128238 RVA: 0x00AC2988 File Offset: 0x00AC0B88
		// (set) Token: 0x0601F4EF RID: 128239 RVA: 0x00AC29B6 File Offset: 0x00AC0BB6
		public SPVirusCheckStatus? VirusStatus
		{
			get
			{
				if (this.ContainsField(SyncRecordField.VirusStatus))
				{
					return (SPVirusCheckStatus?)this[SyncRecordField.VirusStatus];
				}
				return null;
			}
			set
			{
				this[SyncRecordField.VirusStatus] = value;
			}
		}

		// Token: 0x1700A176 RID: 41334
		// (get) Token: 0x0601F4F0 RID: 128240 RVA: 0x00AC29C6 File Offset: 0x00AC0BC6
		// (set) Token: 0x0601F4F1 RID: 128241 RVA: 0x00AC29E1 File Offset: 0x00AC0BE1
		public SharingLevel SharingLevel
		{
			get
			{
				if (this.ContainsField(SyncRecordField.SharingLevel))
				{
					return (SharingLevel)this[SyncRecordField.SharingLevel];
				}
				return SharingLevel.None;
			}
			set
			{
				this[SyncRecordField.SharingLevel] = value;
			}
		}

		// Token: 0x1700A177 RID: 41335
		// (get) Token: 0x0601F4F2 RID: 128242 RVA: 0x00AC29F4 File Offset: 0x00AC0BF4
		// (set) Token: 0x0601F4F3 RID: 128243 RVA: 0x00AC2A27 File Offset: 0x00AC0C27
		public SpecialFolderType? SpecialFolderType
		{
			get
			{
				if (this.ContainsField(SyncRecordField.SpecialFolderType))
				{
					return new SpecialFolderType?((SpecialFolderType)this[SyncRecordField.SpecialFolderType]);
				}
				return null;
			}
			set
			{
				this[SyncRecordField.SpecialFolderType] = value;
			}
		}

		// Token: 0x1700A178 RID: 41336
		// (get) Token: 0x0601F4F4 RID: 128244 RVA: 0x00AC2A37 File Offset: 0x00AC0C37
		// (set) Token: 0x0601F4F5 RID: 128245 RVA: 0x00AC2A52 File Offset: 0x00AC0C52
		public string MediaServiceFastMetadata
		{
			get
			{
				if (this.ContainsField(SyncRecordField.MediaServiceFastMetadata))
				{
					return (string)this[SyncRecordField.MediaServiceFastMetadata];
				}
				return null;
			}
			set
			{
				this[SyncRecordField.MediaServiceFastMetadata] = value;
			}
		}

		// Token: 0x1700A179 RID: 41337
		// (get) Token: 0x0601F4F6 RID: 128246 RVA: 0x00AC2A5D File Offset: 0x00AC0C5D
		// (set) Token: 0x0601F4F7 RID: 128247 RVA: 0x00AC2A65 File Offset: 0x00AC0C65
		protected bool ForceRecalculateHash { get; set; }

		// Token: 0x1700A17A RID: 41338
		// (get) Token: 0x0601F4F8 RID: 128248 RVA: 0x00AC2A6E File Offset: 0x00AC0C6E
		// (set) Token: 0x0601F4F9 RID: 128249 RVA: 0x00AC2A76 File Offset: 0x00AC0C76
		protected SyncRequestContext SyncRequestContext { get; set; }

		// Token: 0x04019BDC RID: 105436
		protected Dictionary<SyncRecordField, object> m_values = new Dictionary<SyncRecordField, object>();

		// Token: 0x04019BDD RID: 105437
		protected Dictionary<SyncRecordField, Func<object>> m_LazyInitvalues = new Dictionary<SyncRecordField, Func<object>>();

		// Token: 0x04019BDE RID: 105438
		protected DocumentStream m_defaultStream;

		// Token: 0x04019BDF RID: 105439
		protected SPFileBITSStreamInfo m_lastBitsCommitStream;

		// Token: 0x04019BE0 RID: 105440
		protected SPList m_list;

		// Token: 0x04019BE1 RID: 105441
		protected bool m_bDocumentCleanedUp;

		// Token: 0x04019BE2 RID: 105442
		private static Guid s_guidDisableBSNVersionToken = new Guid("e65e6d8f-c86c-435c-b131-cef0076a94d4");

		// Token: 0x04019BE3 RID: 105443
		private string m_Key;

		// Token: 0x04019BE4 RID: 105444
		private Func<object> m_LazyInitializedKey;

		// Token: 0x04019BE5 RID: 105445
		private string m_ParentKey;

		// Token: 0x04019BE6 RID: 105446
		private Func<object> m_LazyInitializedParentKey;
	}
}
