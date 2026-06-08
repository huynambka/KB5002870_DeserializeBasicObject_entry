using System;
using System.Collections.Generic;
using System.ComponentModel;
using Microsoft.SharePoint.Flighting;
using Microsoft.SharePoint.Flighting.Runtime;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.Activities;

internal sealed class SPActivityQuery
{
	private const int MaxLimitFolder = 12;

	private Dictionary<Guid, int> m_docVersions = new Dictionary<Guid, int>();

	private int m_userId;

	private SPActivityAccessor.SPActivityTypeSQLInternal m_activityTypeMaskSQLInternal;

	private SPActivityAccessor.SPActivityTypeSQLExternal m_activityTypeMaskSQLExternal;

	private SPActivityAccessor.SPActivityObjectTypeSQL m_objectTypeMaskSQL;

	private int m_fetchLimit = 1000;

	private string m_pathLike;

	private bool m_bRecursiveAll;

	private DateTime m_activityTimeStart = SPActivityAccessor.InvalidActivityTime;

	private DateTime m_activityTimeEnd = SPActivityAccessor.InvalidActivityTime;

	private bool m_bIsAscending;

	private bool m_forFileExtendedActivities;

	private ActivityToken m_token;

	internal ActivityToken Token
	{
		get
		{
			return m_token;
		}
		set
		{
			m_token = value;
		}
	}

	internal Dictionary<Guid, int> DocVersions
	{
		get
		{
			return m_docVersions;
		}
		set
		{
			m_docVersions = value;
		}
	}

	internal int UserId
	{
		get
		{
			return m_userId;
		}
		set
		{
			m_userId = value;
		}
	}

	internal SPActivityAccessor.SPActivityObjectTypeSQL ObjectTypeMaskSQL
	{
		get
		{
			return m_objectTypeMaskSQL;
		}
		set
		{
			m_objectTypeMaskSQL = value;
		}
	}

	internal SPActivityAccessor.SPActivityTypeSQLInternal ActivityTypeMaskSQLInternal
	{
		get
		{
			return m_activityTypeMaskSQLInternal;
		}
		set
		{
			m_activityTypeMaskSQLInternal = value;
		}
	}

	internal SPActivityAccessor.SPActivityTypeSQLExternal ActivityTypeMaskSQLExternal
	{
		get
		{
			return m_activityTypeMaskSQLExternal;
		}
		set
		{
			m_activityTypeMaskSQLExternal = value;
		}
	}

	internal long ActivityIdStart
	{
		get
		{
			if (SPContext.Current != null && VariantConfiguration.IsExpFeatureToggleEnabled(SPContext.Current, ExpFeatureId.GetActivitiesFilterSupport))
			{
				long result = SPActivityAccessor.InvalidActivityId;
				if (Token != null && (long)Token.ActivityIdStart != SPActivityAccessor.InvalidActivityId && m_bIsAscending)
				{
					result = (long)Token.ActivityIdStart;
				}
				return result;
			}
			if (Token == null)
			{
				return SPActivityAccessor.InvalidActivityId;
			}
			return (long)Token.ActivityIdStart;
		}
	}

	internal long ActivityIdEnd
	{
		get
		{
			long result = SPActivityAccessor.InvalidActivityId;
			if (Token != null && (long)Token.ActivityIdStart != SPActivityAccessor.InvalidActivityId && !m_bIsAscending)
			{
				result = (long)Token.ActivityIdStart;
			}
			return result;
		}
	}

	internal DateTime ActivityTimeStart
	{
		get
		{
			if (SPContext.Current != null && VariantConfiguration.IsExpFeatureToggleEnabled(SPContext.Current, ExpFeatureId.GetActivitiesFilterSupport))
			{
				DateTime invalidActivityTime = SPActivityAccessor.InvalidActivityTime;
				if (Token != null && Token.ActivityTimeStart != SPActivityAccessor.InvalidActivityTime && m_bIsAscending)
				{
					return Token.ActivityTimeStart;
				}
				return m_activityTimeStart;
			}
			if (Token == null)
			{
				return SPActivityAccessor.InvalidActivityTime;
			}
			return Token.ActivityTimeStart;
		}
		set
		{
			m_activityTimeStart = value;
		}
	}

	internal DateTime ActivityTimeEnd
	{
		get
		{
			DateTime invalidActivityTime = SPActivityAccessor.InvalidActivityTime;
			if (Token != null && Token.ActivityTimeStart != SPActivityAccessor.InvalidActivityTime && !m_bIsAscending)
			{
				return Token.ActivityTimeStart;
			}
			return m_activityTimeEnd;
		}
		set
		{
			m_activityTimeEnd = value;
		}
	}

	internal bool IsAscending
	{
		get
		{
			return m_bIsAscending;
		}
		set
		{
			m_bIsAscending = value;
		}
	}

	internal string PathLike
	{
		get
		{
			return m_pathLike;
		}
		set
		{
			m_pathLike = value;
		}
	}

	internal bool RecursiveAll
	{
		get
		{
			return m_bRecursiveAll;
		}
		set
		{
			m_bRecursiveAll = value;
		}
	}

	internal bool File
	{
		get
		{
			return m_objectTypeMaskSQL.HasFlag(SPActivityAccessor.SPActivityObjectTypeSQL.File);
		}
		set
		{
			if (value)
			{
				m_objectTypeMaskSQL |= SPActivityAccessor.SPActivityObjectTypeSQL.File;
			}
			else
			{
				m_objectTypeMaskSQL &= ~SPActivityAccessor.SPActivityObjectTypeSQL.File;
			}
		}
	}

	internal bool Item
	{
		get
		{
			return m_objectTypeMaskSQL.HasFlag(SPActivityAccessor.SPActivityObjectTypeSQL.Item);
		}
		set
		{
			if (value)
			{
				m_objectTypeMaskSQL |= SPActivityAccessor.SPActivityObjectTypeSQL.Item;
			}
			else
			{
				m_objectTypeMaskSQL &= ~SPActivityAccessor.SPActivityObjectTypeSQL.Item;
			}
		}
	}

	internal bool Folder
	{
		get
		{
			return m_objectTypeMaskSQL.HasFlag(SPActivityAccessor.SPActivityObjectTypeSQL.Folder);
		}
		set
		{
			if (value)
			{
				m_objectTypeMaskSQL |= SPActivityAccessor.SPActivityObjectTypeSQL.Folder;
			}
			else
			{
				m_objectTypeMaskSQL &= ~SPActivityAccessor.SPActivityObjectTypeSQL.Folder;
			}
		}
	}

	internal bool InternalAdd
	{
		get
		{
			return m_activityTypeMaskSQLInternal.HasFlag(SPActivityAccessor.SPActivityTypeSQLInternal.Add);
		}
		set
		{
			if (value)
			{
				m_activityTypeMaskSQLInternal |= SPActivityAccessor.SPActivityTypeSQLInternal.Add;
			}
			else
			{
				m_activityTypeMaskSQLInternal &= ~SPActivityAccessor.SPActivityTypeSQLInternal.Add;
			}
		}
	}

	internal bool InternalDeleteChildItem
	{
		get
		{
			return m_activityTypeMaskSQLInternal.HasFlag(SPActivityAccessor.SPActivityTypeSQLInternal.DeleteChildItem);
		}
		set
		{
			if (value)
			{
				m_activityTypeMaskSQLInternal |= SPActivityAccessor.SPActivityTypeSQLInternal.DeleteChildItem;
			}
			else
			{
				m_activityTypeMaskSQLInternal &= ~SPActivityAccessor.SPActivityTypeSQLInternal.DeleteChildItem;
			}
		}
	}

	internal bool InternalRename
	{
		get
		{
			return m_activityTypeMaskSQLInternal.HasFlag(SPActivityAccessor.SPActivityTypeSQLInternal.Rename);
		}
		set
		{
			if (value)
			{
				m_activityTypeMaskSQLInternal |= SPActivityAccessor.SPActivityTypeSQLInternal.Rename;
			}
			else
			{
				m_activityTypeMaskSQLInternal &= ~SPActivityAccessor.SPActivityTypeSQLInternal.Rename;
			}
		}
	}

	internal bool InternalEdit
	{
		get
		{
			return m_activityTypeMaskSQLInternal.HasFlag(SPActivityAccessor.SPActivityTypeSQLInternal.Edit);
		}
		set
		{
			if (value)
			{
				m_activityTypeMaskSQLInternal |= SPActivityAccessor.SPActivityTypeSQLInternal.Edit;
			}
			else
			{
				m_activityTypeMaskSQLInternal &= ~SPActivityAccessor.SPActivityTypeSQLInternal.Edit;
			}
		}
	}

	internal bool InternalChangeVersion
	{
		get
		{
			return m_activityTypeMaskSQLInternal.HasFlag(SPActivityAccessor.SPActivityTypeSQLInternal.ChangeVersion);
		}
		set
		{
			if (value)
			{
				m_activityTypeMaskSQLInternal |= SPActivityAccessor.SPActivityTypeSQLInternal.ChangeVersion;
			}
			else
			{
				m_activityTypeMaskSQLInternal &= ~SPActivityAccessor.SPActivityTypeSQLInternal.ChangeVersion;
			}
		}
	}

	internal bool AddComment
	{
		get
		{
			return m_activityTypeMaskSQLExternal.HasFlag(SPActivityAccessor.SPActivityTypeSQLExternal.AddComment);
		}
		set
		{
			if (value)
			{
				m_activityTypeMaskSQLExternal |= SPActivityAccessor.SPActivityTypeSQLExternal.AddComment;
			}
			else
			{
				m_activityTypeMaskSQLExternal &= ~SPActivityAccessor.SPActivityTypeSQLExternal.AddComment;
			}
		}
	}

	internal bool AddAtMention
	{
		get
		{
			return m_activityTypeMaskSQLExternal.HasFlag(SPActivityAccessor.SPActivityTypeSQLExternal.AddAtMention);
		}
		set
		{
			if (value)
			{
				m_activityTypeMaskSQLExternal |= SPActivityAccessor.SPActivityTypeSQLExternal.AddAtMention;
			}
			else
			{
				m_activityTypeMaskSQLExternal &= ~SPActivityAccessor.SPActivityTypeSQLExternal.AddAtMention;
			}
		}
	}

	[DefaultValue(1000)]
	internal int FetchLimit
	{
		get
		{
			if (SPContext.Current != null && VariantConfiguration.IsExpFeatureToggleEnabled(SPContext.Current, ExpFeatureId.LimitFolderActivities) && IsFolderQuery)
			{
				return Math.Min(m_fetchLimit, 12);
			}
			return m_fetchLimit;
		}
		set
		{
			if (value < 0 || value > 2000)
			{
				throw SPUtility.GetStandardArgumentException("FetchLimit");
			}
			if (value == 0)
			{
				m_fetchLimit = 1000;
			}
			else
			{
				m_fetchLimit = value;
			}
		}
	}

	internal bool IsFolderQuery => PathLike != null;

	internal bool RequireSecurityTrim { get; set; }

	internal bool ByPassTrimming { get; set; }

	internal bool ForFileExtendedActivities => m_forFileExtendedActivities;

	internal SPActivityQuery()
		: this(AllObjectTypes: false, AllActivityTypes: false)
	{
		m_token = null;
		m_bIsAscending = false;
	}

	internal SPActivityQuery(int userId, SPActivityToken token)
		: this(AllObjectTypes: false, AllActivityTypes: false)
	{
		m_userId = userId;
		m_token = token;
	}

	internal SPActivityQuery(Guid docId, int userId, SPActivityToken token)
		: this(AllObjectTypes: false, AllActivityTypes: false)
	{
		m_docVersions.Add(docId, SPActivityAccessor.DefaultVersion);
		m_userId = userId;
		m_token = token;
	}

	internal SPActivityQuery(List<Guid> docIds, int userId, SPActivityToken token)
		: this(AllObjectTypes: false, AllActivityTypes: false)
	{
		foreach (Guid docId in docIds)
		{
			m_docVersions.Add(docId, SPActivityAccessor.DefaultVersion);
		}
		m_userId = userId;
		m_token = token;
	}

	internal SPActivityQuery(Dictionary<Guid, int> docVersions, int userId, SPActivityToken token)
		: this(AllObjectTypes: false, AllActivityTypes: false)
	{
		m_docVersions = docVersions;
		m_userId = userId;
		m_token = token;
	}

	internal SPActivityQuery(bool AllObjectTypes, bool AllActivityTypes)
	{
		if (AllObjectTypes)
		{
			m_objectTypeMaskSQL = SPActivityAccessor.SPActivityObjectTypeSQL.All;
		}
		else
		{
			m_objectTypeMaskSQL = SPActivityAccessor.SPActivityObjectTypeSQL.None;
		}
		if (AllActivityTypes)
		{
			m_activityTypeMaskSQLExternal = SPActivityAccessor.SPActivityTypeSQLExternal.All;
			m_activityTypeMaskSQLInternal = SPActivityAccessor.SPActivityTypeSQLInternal.All;
		}
		else
		{
			m_activityTypeMaskSQLExternal = SPActivityAccessor.SPActivityTypeSQLExternal.None;
			m_activityTypeMaskSQLInternal = SPActivityAccessor.SPActivityTypeSQLInternal.None;
		}
		m_token = null;
	}

	internal static SPActivityQuery GetFileExtendedActivityQuery(List<Guid> docIds, int userId)
	{
		if (docIds.Count > 50)
		{
			throw SPUtility.GetStandardArgumentException("FileExtendedActivitiesDocIds");
		}
		SPActivityQuery sPActivityQuery = new SPActivityQuery(docIds, userId, null);
		sPActivityQuery.m_forFileExtendedActivities = true;
		return sPActivityQuery;
	}
}
