using System;
using System.Collections;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Security.Permissions;
using Microsoft.SharePoint.Client;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Library;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint
{
	// Token: 0x020012C6 RID: 4806
	[SubsetCallableType]
	[ClientCallableType(Name = "ChangeItem", ServerTypeId = "{3e4716ac-a622-4d48-bc14-3fecabd52e21}")]
	[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	public sealed class SPChangeItem : SPChange
	{
		// Token: 0x0600BE07 RID: 48647 RVA: 0x004CFDBD File Offset: 0x004CDFBD
		internal SPChangeItem(SPChangeCollection changes, ArrayList rows, int rowIndex)
			: base(changes, rows, rowIndex)
		{
		}

		// Token: 0x0600BE08 RID: 48648 RVA: 0x004CFDC8 File Offset: 0x004CDFC8
		[SubsetCallableExcludeMember(SubsetCallableExcludeMemberType.DebugOnly)]
		internal List<SPChangeItem.SPChangeChildInfo> GetDeletedChildren(SPSite site, bool includeExtendedProperties)
		{
			List<SPChangeItem.SPChangeChildInfo> list = new List<SPChangeItem.SPChangeChildInfo>();
			if (site.ContentDatabase.SchemaVersion >= new Version("16.0.5.0"))
			{
				if (base.ChangeType != SPChangeType.Delete && base.ChangeType != SPChangeType.MoveAway)
				{
					throw new InvalidOperationException();
				}
				if (this.DocsType != SPFileSystemObjectType.Folder)
				{
					throw new InvalidOperationException();
				}
				using (SPSqlCommand spsqlCommand = SPStoredProceduresContent.proc_GetChangeExInfo(new Guid?(base.SiteId), new long?(base.ChangeNumber), new bool?(includeExtendedProperties)))
				{
					bool supportsExtendedPropertiesForDeletedItems = site.ContentDatabase.SupportsExtendedPropertiesForDeletedItems;
					if (!supportsExtendedPropertiesForDeletedItems && spsqlCommand.Parameters.Contains("@IncludeExtendedProperties"))
					{
						spsqlCommand.Parameters.RemoveAt("@IncludeExtendedProperties");
					}
					using (SqlDataReader sqlDataReader = site.SqlSession.ExecuteReader(spsqlCommand))
					{
						while (sqlDataReader.Read())
						{
							SPChangeItem.SPChangeChildInfo spchangeChildInfo = new SPChangeItem.SPChangeChildInfo
							{
								ParentDocId = sqlDataReader.GetGuid(0),
								DocId = sqlDataReader.GetGuid(1),
								DocsType = (SPFileSystemObjectType)sqlDataReader.GetByte(2),
								ETagVersion = (sqlDataReader.IsDBNull(3) ? null : new int?(sqlDataReader.GetInt32(3))),
								ProgId = ((sqlDataReader.FieldCount > 4 && !sqlDataReader.IsDBNull(4)) ? sqlDataReader.GetString(4) : string.Empty),
								ParentChange = this
							};
							if (supportsExtendedPropertiesForDeletedItems && includeExtendedProperties)
							{
								spchangeChildInfo.InternalLeafName = ((!sqlDataReader.IsDBNull(5)) ? sqlDataReader.GetString(5) : string.Empty);
								spchangeChildInfo.InternalSize = ((!sqlDataReader.IsDBNull(6)) ? sqlDataReader.GetInt64(6) : 0L);
								if (!sqlDataReader.IsDBNull(7))
								{
									long bytes = sqlDataReader.GetBytes(7, 0L, null, 0, 0);
									byte[] array = new byte[bytes];
									sqlDataReader.GetBytes(7, 0L, array, 0, (int)bytes);
									spchangeChildInfo.InternalHash = SPFile.GetHashFromStreamHash(array);
								}
							}
							list.Add(spchangeChildInfo);
						}
					}
				}
			}
			return list;
		}

		// Token: 0x170038C7 RID: 14535
		// (get) Token: 0x0600BE09 RID: 48649 RVA: 0x004CFFF8 File Offset: 0x004CE1F8
		[SubsetCallableExcludeMember(SubsetCallableExcludeMemberType.DebugOnly)]
		internal string ETag
		{
			get
			{
				switch (this.DocsType)
				{
				case SPFileSystemObjectType.File:
					if (this.ETagVersion != null)
					{
						return SPFile.BuildETag(this.UniqueId, this.ETagVersion.Value, ETagFlags.fetNone);
					}
					return null;
				case SPFileSystemObjectType.Folder:
					if (this.ETagVersion != null)
					{
						return SPFolder.BuildETag(this.UniqueId, this.ETagVersion.Value);
					}
					return null;
				default:
					return null;
				}
			}
		}

		// Token: 0x170038C8 RID: 14536
		// (get) Token: 0x0600BE0A RID: 48650 RVA: 0x004D0078 File Offset: 0x004CE278
		[SubsetCallableExcludeMember(SubsetCallableExcludeMemberType.DebugOnly)]
		internal SPFileSystemObjectType DocsType
		{
			get
			{
				object obj = this.m_row[(int)((UIntPtr)17)];
				if (obj is DBNull)
				{
					return SPFileSystemObjectType.Invalid;
				}
				return (SPFileSystemObjectType)((byte)obj);
			}
		}

		// Token: 0x170038C9 RID: 14537
		// (get) Token: 0x0600BE0B RID: 48651 RVA: 0x004D00A0 File Offset: 0x004CE2A0
		[SubsetCallableExcludeMember(SubsetCallableExcludeMemberType.DebugOnly)]
		internal Guid? ParentDocId
		{
			get
			{
				object obj = this.m_row[(int)((UIntPtr)16)];
				if (obj is DBNull)
				{
					return null;
				}
				return (Guid?)obj;
			}
		}

		// Token: 0x170038CA RID: 14538
		// (get) Token: 0x0600BE0C RID: 48652 RVA: 0x004D00D0 File Offset: 0x004CE2D0
		[SubsetCallableExcludeMember(SubsetCallableExcludeMemberType.DebugOnly)]
		internal int? ETagVersion
		{
			get
			{
				object obj = this.m_row[(int)((UIntPtr)14)];
				if (obj is DBNull)
				{
					return null;
				}
				return (int?)obj;
			}
		}

		// Token: 0x170038CB RID: 14539
		// (get) Token: 0x0600BE0D RID: 48653 RVA: 0x004D0100 File Offset: 0x004CE300
		[SubsetCallableExcludeMember(SubsetCallableExcludeMemberType.DebugOnly)]
		internal string ProgId
		{
			get
			{
				if ((long)this.m_row.Length <= 20L || base.ChangeType == SPChangeType.Activity)
				{
					return string.Empty;
				}
				object obj = this.m_row[(int)((UIntPtr)20)];
				if (obj is DBNull)
				{
					return string.Empty;
				}
				return (string)obj;
			}
		}

		// Token: 0x170038CC RID: 14540
		// (get) Token: 0x0600BE0E RID: 48654 RVA: 0x004D014A File Offset: 0x004CE34A
		[ClientCallable]
		public Guid WebId
		{
			[ClientCallableExceptionConstraint(FixedId = "a", ErrorType = typeof(NotSupportedException), Condition = "Thrown if the WebId in the SPChangeCollection's ChangeFields is null.")]
			get
			{
				return base.InternalWebId;
			}
		}

		// Token: 0x170038CD RID: 14541
		// (get) Token: 0x0600BE0F RID: 48655 RVA: 0x004D0152 File Offset: 0x004CE352
		[ClientCallable]
		public string Editor
		{
			get
			{
				if (base.Changes.RequireSecurityTrim)
				{
					return base.ModifiedBy;
				}
				return string.Empty;
			}
		}

		// Token: 0x170038CE RID: 14542
		// (get) Token: 0x0600BE10 RID: 48656 RVA: 0x004D0170 File Offset: 0x004CE370
		[ClientCallable]
		public string EditorEmailHint
		{
			get
			{
				if (!base.Changes.RequireSecurityTrim)
				{
					return null;
				}
				uint num = 23U;
				if ((long)this.m_row.Length > (long)((ulong)num))
				{
					object obj = this.m_row[(int)((UIntPtr)num)];
					if (!(obj is DBNull))
					{
						return obj.ToString();
					}
				}
				string editor = this.Editor;
				if (!string.IsNullOrEmpty(editor))
				{
					SPList splist = base.Changes.List;
					if (splist == null)
					{
						splist = base.List;
					}
					if (splist != null)
					{
						if (splist.ParentWeb.SiteUserInfoList.ItemCount > SPWeb.UserInfoListLargeLimit)
						{
							ULS.SendTraceTag(9286110U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "UserInfo list is too large to fetch shared with user info at Web {0}, site {1}", new object[]
							{
								splist.ParentWeb.ID,
								splist.ParentWeb.Site.ID
							});
							return null;
						}
						SPUser firstUserByTitle = splist.ParentWeb.SiteUsers.GetFirstUserByTitle(editor);
						if (firstUserByTitle != null)
						{
							return firstUserByTitle.Email;
						}
					}
				}
				return null;
			}
		}

		// Token: 0x170038CF RID: 14543
		// (get) Token: 0x0600BE11 RID: 48657 RVA: 0x004D026C File Offset: 0x004CE46C
		[ClientCallableProperty(ExcludeFromDefaultRetrieve = true, IsBeta = true)]
		public string EditorLoginName
		{
			get
			{
				if (!base.Changes.RequireSecurityTrim)
				{
					return string.Empty;
				}
				uint num = 24U;
				if ((long)this.m_row.Length > (long)((ulong)num))
				{
					object obj = this.m_row[(int)((UIntPtr)num)];
					if (!(obj is DBNull))
					{
						return obj.ToString();
					}
				}
				return string.Empty;
			}
		}

		// Token: 0x170038D0 RID: 14544
		// (get) Token: 0x0600BE12 RID: 48658 RVA: 0x004D02BA File Offset: 0x004CE4BA
		[ClientCallableProperty(ExcludeFromDefaultRetrieve = true, IsBeta = true)]
		public string ListTitle
		{
			get
			{
				if (!base.Changes.RequireSecurityTrim || base.Changes.Web == null)
				{
					return string.Empty;
				}
				if (base.List != null)
				{
					return base.List.Title;
				}
				return string.Empty;
			}
		}

		// Token: 0x170038D1 RID: 14545
		// (get) Token: 0x0600BE13 RID: 48659 RVA: 0x004D02F8 File Offset: 0x004CE4F8
		[ClientCallableProperty(SetProperty = false)]
		internal SharedWithUser SharedByUser
		{
			get
			{
				if (!base.Changes.RequireSecurityTrim || base.ChangeType != SPChangeType.AssignmentAdd)
				{
					return null;
				}
				SPListItem listItem = base.Changes.ListItem;
				if (listItem == null)
				{
					return null;
				}
				SharedWithUserCollection sharedWithUserCollection = listItem.FetchSharedWithArray(base.Time, true);
				if (sharedWithUserCollection != null && sharedWithUserCollection.Count == 1)
				{
					return sharedWithUserCollection[0];
				}
				return null;
			}
		}

		// Token: 0x170038D2 RID: 14546
		// (get) Token: 0x0600BE14 RID: 48660 RVA: 0x004D0354 File Offset: 0x004CE554
		[ClientCallableProperty(SetProperty = false)]
		internal SharedWithUserCollection SharedWithUsers
		{
			get
			{
				if (!base.Changes.RequireSecurityTrim || base.ChangeType != SPChangeType.AssignmentAdd)
				{
					return null;
				}
				SPListItem listItem = base.Changes.ListItem;
				if (listItem == null)
				{
					return null;
				}
				return listItem.FetchSharedWithArray(base.Time, false);
			}
		}

		// Token: 0x170038D3 RID: 14547
		// (get) Token: 0x0600BE15 RID: 48661 RVA: 0x004D0398 File Offset: 0x004CE598
		[ClientCallable]
		public string ServerRelativeUrl
		{
			get
			{
				if (base.Changes.RequireSecurityTrim)
				{
					return "/" + base.InternalUrl;
				}
				return string.Empty;
			}
		}

		// Token: 0x170038D4 RID: 14548
		// (get) Token: 0x0600BE16 RID: 48662 RVA: 0x004D03BD File Offset: 0x004CE5BD
		[ClientCallable]
		public Guid ListId
		{
			[ClientCallableExceptionConstraint(FixedId = "a", ErrorType = typeof(NotSupportedException), Condition = "Thrown if the ListId in the SPChangeCollection's ChangeFields is null.")]
			get
			{
				return base.InternalListId;
			}
		}

		// Token: 0x170038D5 RID: 14549
		// (get) Token: 0x0600BE17 RID: 48663 RVA: 0x004D03C5 File Offset: 0x004CE5C5
		public Guid UniqueId
		{
			get
			{
				return base.InternalUniqueId;
			}
		}

		// Token: 0x170038D6 RID: 14550
		// (get) Token: 0x0600BE18 RID: 48664 RVA: 0x004D03D0 File Offset: 0x004CE5D0
		[ClientCallable(Name = "UniqueId")]
		internal Guid UniqueId_Client
		{
			get
			{
				Guid guid = Guid.Empty;
				try
				{
					guid = base.InternalUniqueId;
				}
				catch (Exception ex)
				{
					ULS.SendTraceTag(25178768U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "Exception retrieving UniqueId {0}", new object[] { ex });
				}
				return guid;
			}
		}

		// Token: 0x170038D7 RID: 14551
		// (get) Token: 0x0600BE19 RID: 48665 RVA: 0x004D0424 File Offset: 0x004CE624
		public Guid BeforeListId
		{
			get
			{
				SPChangeCollection.SPChangeTypeSQL spchangeTypeSQL = (SPChangeCollection.SPChangeTypeSQL)((int)this.m_row[(int)((UIntPtr)11)] & -4096);
				object obj;
				if (spchangeTypeSQL == SPChangeCollection.SPChangeTypeSQL.MoveInto)
				{
					obj = this.m_row[(int)((UIntPtr)7)];
				}
				else
				{
					obj = this.m_row[(int)((UIntPtr)4)];
				}
				if (obj is DBNull)
				{
					throw new NotSupportedException();
				}
				return (Guid)obj;
			}
		}

		// Token: 0x170038D8 RID: 14552
		// (get) Token: 0x0600BE1A RID: 48666 RVA: 0x004D047C File Offset: 0x004CE67C
		internal Guid BeforeParentId
		{
			get
			{
				SPChangeCollection.SPChangeTypeSQL spchangeTypeSQL = (SPChangeCollection.SPChangeTypeSQL)((int)this.m_row[(int)((UIntPtr)11)] & -4096);
				if (spchangeTypeSQL != SPChangeCollection.SPChangeTypeSQL.Rename)
				{
					throw new NotSupportedException();
				}
				object obj = this.m_row[(int)((UIntPtr)7)];
				if (obj is DBNull)
				{
					return Guid.Empty;
				}
				return (Guid)obj;
			}
		}

		// Token: 0x170038D9 RID: 14553
		// (get) Token: 0x0600BE1B RID: 48667 RVA: 0x004D04CC File Offset: 0x004CE6CC
		public Guid AfterListId
		{
			get
			{
				SPChangeCollection.SPChangeTypeSQL spchangeTypeSQL = (SPChangeCollection.SPChangeTypeSQL)((int)this.m_row[(int)((UIntPtr)11)] & -4096);
				object obj;
				if (spchangeTypeSQL == SPChangeCollection.SPChangeTypeSQL.MoveAway)
				{
					obj = this.m_row[(int)((UIntPtr)7)];
				}
				else
				{
					obj = this.m_row[(int)((UIntPtr)4)];
				}
				if (obj is DBNull)
				{
					throw new NotSupportedException();
				}
				return (Guid)obj;
			}
		}

		// Token: 0x170038DA RID: 14554
		// (get) Token: 0x0600BE1C RID: 48668 RVA: 0x004D0524 File Offset: 0x004CE724
		[ClientCallable(Name = "ItemId")]
		public int Id
		{
			[ClientCallableExceptionConstraint(FixedId = "a", ErrorType = typeof(NotSupportedException), Condition = "Thrown if the ItemId in the SPChangeCollection's ChangeFields is null.")]
			get
			{
				object obj = this.m_row[(int)((UIntPtr)5)];
				if (obj is DBNull)
				{
					throw new NotSupportedException();
				}
				return (int)obj;
			}
		}

		// Token: 0x170038DB RID: 14555
		// (get) Token: 0x0600BE1D RID: 48669 RVA: 0x004D0550 File Offset: 0x004CE750
		public int BeforeId
		{
			get
			{
				SPChangeCollection.SPChangeTypeSQL spchangeTypeSQL = (SPChangeCollection.SPChangeTypeSQL)((int)this.m_row[(int)((UIntPtr)11)] & -4096);
				object obj;
				if (spchangeTypeSQL == SPChangeCollection.SPChangeTypeSQL.MoveInto)
				{
					obj = this.m_row[(int)((UIntPtr)8)];
				}
				else
				{
					obj = this.m_row[(int)((UIntPtr)5)];
				}
				if (obj is DBNull)
				{
					throw new NotSupportedException();
				}
				return (int)obj;
			}
		}

		// Token: 0x170038DC RID: 14556
		// (get) Token: 0x0600BE1E RID: 48670 RVA: 0x004D05A8 File Offset: 0x004CE7A8
		public int AfterId
		{
			get
			{
				SPChangeCollection.SPChangeTypeSQL spchangeTypeSQL = (SPChangeCollection.SPChangeTypeSQL)((int)this.m_row[(int)((UIntPtr)11)] & -4096);
				object obj;
				if (spchangeTypeSQL == SPChangeCollection.SPChangeTypeSQL.MoveAway)
				{
					obj = this.m_row[(int)((UIntPtr)8)];
				}
				else
				{
					obj = this.m_row[(int)((UIntPtr)5)];
				}
				if (obj is DBNull)
				{
					throw new NotSupportedException();
				}
				return (int)obj;
			}
		}

		// Token: 0x170038DD RID: 14557
		// (get) Token: 0x0600BE1F RID: 48671 RVA: 0x004D0600 File Offset: 0x004CE800
		[ClientCallableProperty(ExcludeFromDefaultRetrieve = true, IsBeta = true)]
		internal SPChangeActivityType ActivityType
		{
			get
			{
				if (base.ChangeType != SPChangeType.Activity || !base.Changes.RequireSecurityTrim)
				{
					return SPChangeActivityType.NoActivity;
				}
				object obj = this.m_row[(int)((UIntPtr)8)];
				if (obj is DBNull)
				{
					return SPChangeActivityType.NoActivity;
				}
				return (SPChangeActivityType)((int)this.m_row[(int)((UIntPtr)8)]);
			}
		}

		// Token: 0x170038DE RID: 14558
		// (get) Token: 0x0600BE20 RID: 48672 RVA: 0x004D0648 File Offset: 0x004CE848
		[ClientCallableProperty(ExcludeFromDefaultRetrieve = true, IsBeta = true)]
		internal string Hashtag
		{
			get
			{
				if (!base.Changes.RequireSecurityTrim || !this.ActivityType.Equals(SPChangeActivityType.Hashtag))
				{
					return string.Empty;
				}
				object obj = this.m_row[(int)((UIntPtr)20)];
				if (obj is DBNull)
				{
					return string.Empty;
				}
				return (string)this.m_row[(int)((UIntPtr)20)];
			}
		}

		// Token: 0x170038DF RID: 14559
		// (get) Token: 0x0600BE21 RID: 48673 RVA: 0x004D06A8 File Offset: 0x004CE8A8
		[ClientCallableProperty(ExcludeFromDefaultRetrieve = true, IsBeta = true)]
		public SPListTemplateType ListTemplate
		{
			get
			{
				if (!base.Changes.RequireSecurityTrim || base.Changes.Web == null)
				{
					return SPListTemplateType.NoListTemplate;
				}
				if (base.List != null)
				{
					return base.List.BaseTemplate;
				}
				return SPListTemplateType.NoListTemplate;
			}
		}

		// Token: 0x170038E0 RID: 14560
		// (get) Token: 0x0600BE22 RID: 48674 RVA: 0x004D06DB File Offset: 0x004CE8DB
		[ClientCallableProperty(ExcludeFromDefaultRetrieve = true, IsBeta = true)]
		public string Title
		{
			get
			{
				if (!base.Changes.RequireSecurityTrim || base.Changes.Web == null)
				{
					return string.Empty;
				}
				return base.Changes.GetListItemTitle(this.UniqueId);
			}
		}

		// Token: 0x170038E1 RID: 14561
		// (get) Token: 0x0600BE23 RID: 48675 RVA: 0x004D070E File Offset: 0x004CE90E
		[ClientCallableProperty(ExcludeFromDefaultRetrieve = true, IsBeta = true)]
		public SPContentTypeId ContentTypeId
		{
			get
			{
				if (!base.Changes.RequireSecurityTrim || base.Changes.Web == null)
				{
					return SPContentTypeId.Empty;
				}
				return base.Changes.GetListItemContentTypeId(this.UniqueId);
			}
		}

		// Token: 0x170038E2 RID: 14562
		// (get) Token: 0x0600BE24 RID: 48676 RVA: 0x004D0741 File Offset: 0x004CE941
		[ClientCallableProperty(ExcludeFromDefaultRetrieve = true, IsBeta = true)]
		public string FileType
		{
			get
			{
				if (!base.Changes.RequireSecurityTrim || base.Changes.Web == null)
				{
					return string.Empty;
				}
				return base.Changes.GetListItemFileType(this.UniqueId);
			}
		}

		// Token: 0x170038E3 RID: 14563
		// (get) Token: 0x0600BE25 RID: 48677 RVA: 0x004D0774 File Offset: 0x004CE974
		[ClientCallableProperty(ExcludeFromDefaultRetrieve = true, IsBeta = true)]
		public SPFileSystemObjectType FileSystemObjectType
		{
			get
			{
				if (!base.Changes.RequireSecurityTrim || base.Changes.Web == null)
				{
					return SPFileSystemObjectType.Invalid;
				}
				return base.Changes.GetFileSystemObjectType(this.UniqueId);
			}
		}

		// Token: 0x170038E4 RID: 14564
		// (get) Token: 0x0600BE26 RID: 48678 RVA: 0x004D07A3 File Offset: 0x004CE9A3
		[ClientCallableProperty(ExcludeFromDefaultRetrieve = true, IsBeta = true)]
		internal bool Hidden
		{
			get
			{
				return base.Changes.RequireSecurityTrim && base.Changes.Web != null && base.List != null && base.List.Hidden;
			}
		}

		// Token: 0x170038E5 RID: 14565
		// (get) Token: 0x0600BE27 RID: 48679 RVA: 0x004D07D8 File Offset: 0x004CE9D8
		internal bool? ScopeChange
		{
			get
			{
				if (base.ChangeType != SPChangeType.Rename || this.DocsType != SPFileSystemObjectType.Folder)
				{
					throw new NotSupportedException();
				}
				if (base.InternalInt0 == null)
				{
					return null;
				}
				return new bool?((base.InternalInt0.Value & 1) != 0);
			}
		}

		// Token: 0x170038E6 RID: 14566
		// (get) Token: 0x0600BE28 RID: 48680 RVA: 0x004D0834 File Offset: 0x004CEA34
		internal bool DeepChange
		{
			get
			{
				return base.ChangeType == SPChangeType.SystemUpdate && this.DocsType == SPFileSystemObjectType.Folder && base.InternalInt2 != null && (base.InternalInt2.Value & 1) != 0;
			}
		}

		// Token: 0x020012C7 RID: 4807
		[Flags]
		private enum SPChangeItemRenameFlags
		{
			// Token: 0x04006FF3 RID: 28659
			None = 0,
			// Token: 0x04006FF4 RID: 28660
			ScopeChange = 1
		}

		// Token: 0x020012C8 RID: 4808
		[Flags]
		private enum SPChangeFolderFlags
		{
			// Token: 0x04006FF6 RID: 28662
			None = 0,
			// Token: 0x04006FF7 RID: 28663
			DeepChange = 1
		}

		// Token: 0x020012C9 RID: 4809
		internal class SPChangeChildInfo
		{
			// Token: 0x170038E7 RID: 14567
			// (get) Token: 0x0600BE29 RID: 48681 RVA: 0x004D087E File Offset: 0x004CEA7E
			// (set) Token: 0x0600BE2A RID: 48682 RVA: 0x004D0886 File Offset: 0x004CEA86
			public SPFileSystemObjectType DocsType { get; set; }

			// Token: 0x170038E8 RID: 14568
			// (get) Token: 0x0600BE2B RID: 48683 RVA: 0x004D088F File Offset: 0x004CEA8F
			// (set) Token: 0x0600BE2C RID: 48684 RVA: 0x004D0897 File Offset: 0x004CEA97
			public Guid ParentDocId { get; set; }

			// Token: 0x170038E9 RID: 14569
			// (get) Token: 0x0600BE2D RID: 48685 RVA: 0x004D08A0 File Offset: 0x004CEAA0
			// (set) Token: 0x0600BE2E RID: 48686 RVA: 0x004D08A8 File Offset: 0x004CEAA8
			public Guid DocId { get; set; }

			// Token: 0x170038EA RID: 14570
			// (get) Token: 0x0600BE2F RID: 48687 RVA: 0x004D08B1 File Offset: 0x004CEAB1
			// (set) Token: 0x0600BE30 RID: 48688 RVA: 0x004D08B9 File Offset: 0x004CEAB9
			public int? ETagVersion { get; set; }

			// Token: 0x170038EB RID: 14571
			// (get) Token: 0x0600BE31 RID: 48689 RVA: 0x004D08C2 File Offset: 0x004CEAC2
			// (set) Token: 0x0600BE32 RID: 48690 RVA: 0x004D08CA File Offset: 0x004CEACA
			public string ProgId { get; set; }

			// Token: 0x170038EC RID: 14572
			// (get) Token: 0x0600BE33 RID: 48691 RVA: 0x004D08D3 File Offset: 0x004CEAD3
			// (set) Token: 0x0600BE34 RID: 48692 RVA: 0x004D08DB File Offset: 0x004CEADB
			public SPChangeItem ParentChange { get; set; }

			// Token: 0x170038ED RID: 14573
			// (get) Token: 0x0600BE35 RID: 48693 RVA: 0x004D08E4 File Offset: 0x004CEAE4
			// (set) Token: 0x0600BE36 RID: 48694 RVA: 0x004D08EC File Offset: 0x004CEAEC
			internal string InternalLeafName { get; set; }

			// Token: 0x170038EE RID: 14574
			// (get) Token: 0x0600BE37 RID: 48695 RVA: 0x004D08F5 File Offset: 0x004CEAF5
			// (set) Token: 0x0600BE38 RID: 48696 RVA: 0x004D08FD File Offset: 0x004CEAFD
			internal long InternalSize { get; set; }

			// Token: 0x170038EF RID: 14575
			// (get) Token: 0x0600BE39 RID: 48697 RVA: 0x004D0906 File Offset: 0x004CEB06
			// (set) Token: 0x0600BE3A RID: 48698 RVA: 0x004D090E File Offset: 0x004CEB0E
			internal byte[] InternalHash { get; set; }

			// Token: 0x170038F0 RID: 14576
			// (get) Token: 0x0600BE3B RID: 48699 RVA: 0x004D0918 File Offset: 0x004CEB18
			public string ETag
			{
				get
				{
					switch (this.DocsType)
					{
					case SPFileSystemObjectType.File:
						return SPFile.BuildETag(this.DocId, this.ETagVersion.Value, ETagFlags.fetNone);
					case SPFileSystemObjectType.Folder:
						if (this.ETagVersion != null)
						{
							return SPFolder.BuildETag(this.DocId, this.ETagVersion.Value);
						}
						return null;
					default:
						throw new NotSupportedException();
					}
				}
			}

			// Token: 0x170038F1 RID: 14577
			// (get) Token: 0x0600BE3C RID: 48700 RVA: 0x004D0988 File Offset: 0x004CEB88
			public Guid OriginatorId
			{
				get
				{
					return this.ParentChange.OriginatorId;
				}
			}
		}

		// Token: 0x020012CA RID: 4810
		private enum GetChangeExColumns
		{
			// Token: 0x04007002 RID: 28674
			ParentId,
			// Token: 0x04007003 RID: 28675
			DocId,
			// Token: 0x04007004 RID: 28676
			DocsType,
			// Token: 0x04007005 RID: 28677
			ETagVersion,
			// Token: 0x04007006 RID: 28678
			ProgId,
			// Token: 0x04007007 RID: 28679
			LeafName,
			// Token: 0x04007008 RID: 28680
			Size,
			// Token: 0x04007009 RID: 28681
			Hash
		}
	}
}
