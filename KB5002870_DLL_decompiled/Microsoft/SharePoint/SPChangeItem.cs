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

namespace Microsoft.SharePoint;

[ClientCallableType(Name = "ChangeItem", ServerTypeId = "{3e4716ac-a622-4d48-bc14-3fecabd52e21}")]
[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
[SubsetCallableType]
public sealed class SPChangeItem : SPChange
{
	[Flags]
	private enum SPChangeItemRenameFlags
	{
		None = 0,
		ScopeChange = 1
	}

	[Flags]
	private enum SPChangeFolderFlags
	{
		None = 0,
		DeepChange = 1
	}

	internal class SPChangeChildInfo
	{
		public SPFileSystemObjectType DocsType { get; set; }

		public Guid ParentDocId { get; set; }

		public Guid DocId { get; set; }

		public int? ETagVersion { get; set; }

		public string ProgId { get; set; }

		public SPChangeItem ParentChange { get; set; }

		internal string InternalLeafName { get; set; }

		internal long InternalSize { get; set; }

		internal byte[] InternalHash { get; set; }

		public string ETag
		{
			get
			{
				switch (DocsType)
				{
				case SPFileSystemObjectType.File:
					return SPFile.BuildETag(DocId, ETagVersion.Value, (ETagFlags)0);
				case SPFileSystemObjectType.Folder:
					if (ETagVersion.HasValue)
					{
						return SPFolder.BuildETag(DocId, ETagVersion.Value);
					}
					return null;
				default:
					throw new NotSupportedException();
				}
			}
		}

		public Guid OriginatorId => ParentChange.OriginatorId;
	}

	private enum GetChangeExColumns
	{
		ParentId,
		DocId,
		DocsType,
		ETagVersion,
		ProgId,
		LeafName,
		Size,
		Hash
	}

	[SubsetCallableExcludeMember(SubsetCallableExcludeMemberType.DebugOnly)]
	internal string ETag
	{
		get
		{
			switch (DocsType)
			{
			case SPFileSystemObjectType.File:
				if (ETagVersion.HasValue)
				{
					return SPFile.BuildETag(UniqueId, ETagVersion.Value, (ETagFlags)0);
				}
				return null;
			case SPFileSystemObjectType.Folder:
				if (ETagVersion.HasValue)
				{
					return SPFolder.BuildETag(UniqueId, ETagVersion.Value);
				}
				return null;
			default:
				return null;
			}
		}
	}

	[SubsetCallableExcludeMember(SubsetCallableExcludeMemberType.DebugOnly)]
	internal SPFileSystemObjectType DocsType
	{
		get
		{
			object obj = m_row[17];
			if (obj is DBNull)
			{
				return SPFileSystemObjectType.Invalid;
			}
			return (SPFileSystemObjectType)(byte)obj;
		}
	}

	[SubsetCallableExcludeMember(SubsetCallableExcludeMemberType.DebugOnly)]
	internal Guid? ParentDocId
	{
		get
		{
			object obj = m_row[16];
			if (obj is DBNull)
			{
				return null;
			}
			return (Guid?)obj;
		}
	}

	[SubsetCallableExcludeMember(SubsetCallableExcludeMemberType.DebugOnly)]
	internal int? ETagVersion
	{
		get
		{
			object obj = m_row[14];
			if (obj is DBNull)
			{
				return null;
			}
			return (int?)obj;
		}
	}

	[SubsetCallableExcludeMember(SubsetCallableExcludeMemberType.DebugOnly)]
	internal string ProgId
	{
		get
		{
			if ((long)m_row.Length <= 20L || base.ChangeType == SPChangeType.Activity)
			{
				return string.Empty;
			}
			object obj = m_row[20];
			if (obj is DBNull)
			{
				return string.Empty;
			}
			return (string)obj;
		}
	}

	[ClientCallable]
	public Guid WebId
	{
		[ClientCallableExceptionConstraint(FixedId = "a", ErrorType = typeof(NotSupportedException), Condition = "Thrown if the WebId in the SPChangeCollection's ChangeFields is null.")]
		get
		{
			return base.InternalWebId;
		}
	}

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

	[ClientCallable]
	public string EditorEmailHint
	{
		get
		{
			if (!base.Changes.RequireSecurityTrim)
			{
				return null;
			}
			uint num = 23u;
			if (m_row.Length > num)
			{
				object obj = m_row[num];
				if (!(obj is DBNull))
				{
					return obj.ToString();
				}
			}
			string editor = Editor;
			if (!string.IsNullOrEmpty(editor))
			{
				SPList list = base.Changes.List;
				if (list == null)
				{
					list = base.List;
				}
				if (list != null)
				{
					if (list.ParentWeb.SiteUserInfoList.ItemCount > SPWeb.UserInfoListLargeLimit)
					{
						ULS.SendTraceTag(9286110u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "UserInfo list is too large to fetch shared with user info at Web {0}, site {1}", list.ParentWeb.ID, list.ParentWeb.Site.ID);
						return null;
					}
					SPUser firstUserByTitle = list.ParentWeb.SiteUsers.GetFirstUserByTitle(editor);
					if (firstUserByTitle != null)
					{
						return firstUserByTitle.Email;
					}
				}
			}
			return null;
		}
	}

	[ClientCallableProperty(ExcludeFromDefaultRetrieve = true, IsBeta = true)]
	public string EditorLoginName
	{
		get
		{
			if (!base.Changes.RequireSecurityTrim)
			{
				return string.Empty;
			}
			uint num = 24u;
			if (m_row.Length > num)
			{
				object obj = m_row[num];
				if (!(obj is DBNull))
				{
					return obj.ToString();
				}
			}
			return string.Empty;
		}
	}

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
			SharedWithUserCollection sharedWithUserCollection = listItem.FetchSharedWithArray(base.Time, bSharedByUser: true);
			if (sharedWithUserCollection != null && sharedWithUserCollection.Count == 1)
			{
				return sharedWithUserCollection[0];
			}
			return null;
		}
	}

	[ClientCallableProperty(SetProperty = false)]
	internal SharedWithUserCollection SharedWithUsers
	{
		get
		{
			if (!base.Changes.RequireSecurityTrim || base.ChangeType != SPChangeType.AssignmentAdd)
			{
				return null;
			}
			return base.Changes.ListItem?.FetchSharedWithArray(base.Time, bSharedByUser: false);
		}
	}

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

	[ClientCallable]
	public Guid ListId
	{
		[ClientCallableExceptionConstraint(FixedId = "a", ErrorType = typeof(NotSupportedException), Condition = "Thrown if the ListId in the SPChangeCollection's ChangeFields is null.")]
		get
		{
			return base.InternalListId;
		}
	}

	public Guid UniqueId => base.InternalUniqueId;

	[ClientCallable(Name = "UniqueId")]
	internal Guid UniqueId_Client
	{
		get
		{
			Guid result = Guid.Empty;
			try
			{
				result = base.InternalUniqueId;
			}
			catch (Exception ex)
			{
				ULS.SendTraceTag(25178768u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "Exception retrieving UniqueId {0}", ex);
			}
			return result;
		}
	}

	public Guid BeforeListId
	{
		get
		{
			SPChangeCollection.SPChangeTypeSQL sPChangeTypeSQL = (SPChangeCollection.SPChangeTypeSQL)((int)m_row[11] & -4096);
			object obj = ((sPChangeTypeSQL != SPChangeCollection.SPChangeTypeSQL.MoveInto) ? m_row[4] : m_row[7]);
			if (obj is DBNull)
			{
				throw new NotSupportedException();
			}
			return (Guid)obj;
		}
	}

	internal Guid BeforeParentId
	{
		get
		{
			SPChangeCollection.SPChangeTypeSQL sPChangeTypeSQL = (SPChangeCollection.SPChangeTypeSQL)((int)m_row[11] & -4096);
			if (sPChangeTypeSQL != SPChangeCollection.SPChangeTypeSQL.Rename)
			{
				throw new NotSupportedException();
			}
			object obj = m_row[7];
			if (obj is DBNull)
			{
				return Guid.Empty;
			}
			return (Guid)obj;
		}
	}

	public Guid AfterListId
	{
		get
		{
			SPChangeCollection.SPChangeTypeSQL sPChangeTypeSQL = (SPChangeCollection.SPChangeTypeSQL)((int)m_row[11] & -4096);
			object obj = ((sPChangeTypeSQL != SPChangeCollection.SPChangeTypeSQL.MoveAway) ? m_row[4] : m_row[7]);
			if (obj is DBNull)
			{
				throw new NotSupportedException();
			}
			return (Guid)obj;
		}
	}

	[ClientCallable(Name = "ItemId")]
	public int Id
	{
		[ClientCallableExceptionConstraint(FixedId = "a", ErrorType = typeof(NotSupportedException), Condition = "Thrown if the ItemId in the SPChangeCollection's ChangeFields is null.")]
		get
		{
			object obj = m_row[5];
			if (obj is DBNull)
			{
				throw new NotSupportedException();
			}
			return (int)obj;
		}
	}

	public int BeforeId
	{
		get
		{
			SPChangeCollection.SPChangeTypeSQL sPChangeTypeSQL = (SPChangeCollection.SPChangeTypeSQL)((int)m_row[11] & -4096);
			object obj = ((sPChangeTypeSQL != SPChangeCollection.SPChangeTypeSQL.MoveInto) ? m_row[5] : m_row[8]);
			if (obj is DBNull)
			{
				throw new NotSupportedException();
			}
			return (int)obj;
		}
	}

	public int AfterId
	{
		get
		{
			SPChangeCollection.SPChangeTypeSQL sPChangeTypeSQL = (SPChangeCollection.SPChangeTypeSQL)((int)m_row[11] & -4096);
			object obj = ((sPChangeTypeSQL != SPChangeCollection.SPChangeTypeSQL.MoveAway) ? m_row[5] : m_row[8]);
			if (obj is DBNull)
			{
				throw new NotSupportedException();
			}
			return (int)obj;
		}
	}

	[ClientCallableProperty(ExcludeFromDefaultRetrieve = true, IsBeta = true)]
	internal SPChangeActivityType ActivityType
	{
		get
		{
			if (base.ChangeType != SPChangeType.Activity || !base.Changes.RequireSecurityTrim)
			{
				return SPChangeActivityType.NoActivity;
			}
			object obj = m_row[8];
			if (obj is DBNull)
			{
				return SPChangeActivityType.NoActivity;
			}
			return (SPChangeActivityType)(int)m_row[8];
		}
	}

	[ClientCallableProperty(ExcludeFromDefaultRetrieve = true, IsBeta = true)]
	internal string Hashtag
	{
		get
		{
			if (!base.Changes.RequireSecurityTrim || !ActivityType.Equals(SPChangeActivityType.Hashtag))
			{
				return string.Empty;
			}
			object obj = m_row[20];
			if (obj is DBNull)
			{
				return string.Empty;
			}
			return (string)m_row[20];
		}
	}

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

	[ClientCallableProperty(ExcludeFromDefaultRetrieve = true, IsBeta = true)]
	public string Title
	{
		get
		{
			if (!base.Changes.RequireSecurityTrim || base.Changes.Web == null)
			{
				return string.Empty;
			}
			return base.Changes.GetListItemTitle(UniqueId);
		}
	}

	[ClientCallableProperty(ExcludeFromDefaultRetrieve = true, IsBeta = true)]
	public SPContentTypeId ContentTypeId
	{
		get
		{
			if (!base.Changes.RequireSecurityTrim || base.Changes.Web == null)
			{
				return SPContentTypeId.Empty;
			}
			return base.Changes.GetListItemContentTypeId(UniqueId);
		}
	}

	[ClientCallableProperty(ExcludeFromDefaultRetrieve = true, IsBeta = true)]
	public string FileType
	{
		get
		{
			if (!base.Changes.RequireSecurityTrim || base.Changes.Web == null)
			{
				return string.Empty;
			}
			return base.Changes.GetListItemFileType(UniqueId);
		}
	}

	[ClientCallableProperty(ExcludeFromDefaultRetrieve = true, IsBeta = true)]
	public SPFileSystemObjectType FileSystemObjectType
	{
		get
		{
			if (!base.Changes.RequireSecurityTrim || base.Changes.Web == null)
			{
				return SPFileSystemObjectType.Invalid;
			}
			return base.Changes.GetFileSystemObjectType(UniqueId);
		}
	}

	[ClientCallableProperty(ExcludeFromDefaultRetrieve = true, IsBeta = true)]
	internal bool Hidden
	{
		get
		{
			if (!base.Changes.RequireSecurityTrim || base.Changes.Web == null)
			{
				return false;
			}
			if (base.List != null)
			{
				return base.List.Hidden;
			}
			return false;
		}
	}

	internal bool? ScopeChange
	{
		get
		{
			if (base.ChangeType == SPChangeType.Rename && DocsType == SPFileSystemObjectType.Folder)
			{
				if (!base.InternalInt0.HasValue)
				{
					return null;
				}
				return (base.InternalInt0.Value & 1) != 0;
			}
			throw new NotSupportedException();
		}
	}

	internal bool DeepChange
	{
		get
		{
			if (base.ChangeType == SPChangeType.SystemUpdate && DocsType == SPFileSystemObjectType.Folder)
			{
				if (!base.InternalInt2.HasValue)
				{
					return false;
				}
				return (base.InternalInt2.Value & 1) != 0;
			}
			return false;
		}
	}

	internal SPChangeItem(SPChangeCollection changes, ArrayList rows, int rowIndex)
		: base(changes, rows, rowIndex)
	{
	}

	[SubsetCallableExcludeMember(SubsetCallableExcludeMemberType.DebugOnly)]
	internal List<SPChangeChildInfo> GetDeletedChildren(SPSite site, bool includeExtendedProperties)
	{
		List<SPChangeChildInfo> list = new List<SPChangeChildInfo>();
		if (site.ContentDatabase.SchemaVersion >= new Version("16.0.5.0"))
		{
			if (base.ChangeType != SPChangeType.Delete && base.ChangeType != SPChangeType.MoveAway)
			{
				throw new InvalidOperationException();
			}
			if (DocsType != SPFileSystemObjectType.Folder)
			{
				throw new InvalidOperationException();
			}
			using SPSqlCommand sPSqlCommand = SPStoredProceduresContent.proc_GetChangeExInfo(base.SiteId, base.ChangeNumber, includeExtendedProperties);
			bool supportsExtendedPropertiesForDeletedItems = site.ContentDatabase.SupportsExtendedPropertiesForDeletedItems;
			if (!supportsExtendedPropertiesForDeletedItems && sPSqlCommand.Parameters.Contains("@IncludeExtendedProperties"))
			{
				sPSqlCommand.Parameters.RemoveAt("@IncludeExtendedProperties");
			}
			using SqlDataReader sqlDataReader = site.SqlSession.ExecuteReader(sPSqlCommand);
			while (sqlDataReader.Read())
			{
				SPChangeChildInfo sPChangeChildInfo = new SPChangeChildInfo();
				sPChangeChildInfo.ParentDocId = sqlDataReader.GetGuid(0);
				sPChangeChildInfo.DocId = sqlDataReader.GetGuid(1);
				sPChangeChildInfo.DocsType = (SPFileSystemObjectType)sqlDataReader.GetByte(2);
				sPChangeChildInfo.ETagVersion = (sqlDataReader.IsDBNull(3) ? ((int?)null) : new int?(sqlDataReader.GetInt32(3)));
				sPChangeChildInfo.ProgId = ((sqlDataReader.FieldCount > 4 && !sqlDataReader.IsDBNull(4)) ? sqlDataReader.GetString(4) : string.Empty);
				sPChangeChildInfo.ParentChange = this;
				SPChangeChildInfo sPChangeChildInfo2 = sPChangeChildInfo;
				if (supportsExtendedPropertiesForDeletedItems && includeExtendedProperties)
				{
					sPChangeChildInfo2.InternalLeafName = ((!sqlDataReader.IsDBNull(5)) ? sqlDataReader.GetString(5) : string.Empty);
					sPChangeChildInfo2.InternalSize = ((!sqlDataReader.IsDBNull(6)) ? sqlDataReader.GetInt64(6) : 0);
					if (!sqlDataReader.IsDBNull(7))
					{
						long bytes = sqlDataReader.GetBytes(7, 0L, null, 0, 0);
						byte[] array = new byte[bytes];
						sqlDataReader.GetBytes(7, 0L, array, 0, (int)bytes);
						sPChangeChildInfo2.InternalHash = SPFile.GetHashFromStreamHash(array);
					}
				}
				list.Add(sPChangeChildInfo2);
			}
		}
		return list;
	}
}
