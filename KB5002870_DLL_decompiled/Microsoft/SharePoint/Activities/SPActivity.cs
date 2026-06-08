using System;
using System.Collections.Generic;
using System.Linq;

namespace Microsoft.SharePoint.Activities;

internal class SPActivity : ISPActivity
{
	private object[] m_row;

	private bool m_supportsUserInfoFields;

	private bool m_supportsUrl0;

	private bool m_supportsScanLimit;

	internal static readonly Guid EnableFilterInvalidUniqueIdKillSwitchId = new Guid("4A7D84DF-B092-4BE4-B80A-3C01E0D52832");

	internal List<SPActivityUser> Audience = new List<SPActivityUser>();

	internal long Id
	{
		get
		{
			object obj = m_row[0];
			if (obj is DBNull)
			{
				throw new NotSupportedException();
			}
			return (long)obj;
		}
	}

	internal bool SupportsNavigationId { get; set; }

	internal bool SupportsUserInfoFields
	{
		get
		{
			return m_supportsUserInfoFields;
		}
		set
		{
			m_supportsUserInfoFields = value;
		}
	}

	internal bool SupportsUrl0
	{
		get
		{
			return m_supportsUrl0;
		}
		set
		{
			m_supportsUrl0 = value;
		}
	}

	internal bool SupportsScanLimit
	{
		get
		{
			return m_supportsScanLimit;
		}
		set
		{
			m_supportsScanLimit = value;
		}
	}

	internal Guid SiteId
	{
		get
		{
			object obj = m_row[1];
			if (obj is DBNull)
			{
				throw new NotSupportedException();
			}
			return (Guid)obj;
		}
	}

	internal Guid WebId
	{
		get
		{
			object obj = m_row[2];
			if (obj is DBNull)
			{
				throw new NotSupportedException();
			}
			return (Guid)obj;
		}
	}

	internal Guid ListId
	{
		get
		{
			object obj = m_row[3];
			if (obj is DBNull)
			{
				throw new NotSupportedException();
			}
			return (Guid)obj;
		}
	}

	internal int? ItemId
	{
		get
		{
			object obj = m_row[4];
			if (!(obj is DBNull))
			{
				return (int?)obj;
			}
			return null;
		}
	}

	internal Guid UniqueId
	{
		get
		{
			object obj = m_row[5];
			if (obj is DBNull)
			{
				obj = Guid.Empty;
			}
			return (Guid)obj;
		}
	}

	internal SPActivityUser Actor
	{
		get
		{
			SPActivityUser sPActivityUser = new SPActivityUser();
			sPActivityUser.IdType = SPActivityAccessor.SPActivityPeopleIdTypeSQL.UserInfoTable;
			object obj = m_row[24];
			sPActivityUser.EmailInternal = ((obj is DBNull) ? null : (obj as string));
			obj = m_row[25];
			sPActivityUser.TitleInternal = ((obj is DBNull) ? null : (obj as string));
			obj = m_row[26];
			sPActivityUser.LoginNameInternal = ((obj is DBNull) ? null : (obj as string));
			obj = m_row[27];
			sPActivityUser.IsActiveInternal = !(obj is DBNull) && Convert.ToBoolean(obj);
			obj = m_row[28];
			sPActivityUser.IsDeleted = !(obj is DBNull) && Convert.ToBoolean(obj);
			return sPActivityUser;
		}
	}

	public List<SPActivityType> ActivityTypesList
	{
		get
		{
			long num = (long)m_row[8];
			if (num < 0)
			{
				SPActivityAccessor.SPActivityTypeSQLExternal extActivityTypeSQL = (SPActivityAccessor.SPActivityTypeSQLExternal)(num & -1);
				return SPActivityAccessor.GetActivityTypes(extActivityTypeSQL);
			}
			if (num > 0)
			{
				SPActivityAccessor.SPActivityTypeSQLInternal intActivityTypeSQL = (SPActivityAccessor.SPActivityTypeSQLInternal)(num & 0x7FFFFFFFFFFFFFFFL);
				return SPActivityAccessor.GetActivityTypes(intActivityTypeSQL);
			}
			throw new NotSupportedException();
		}
	}

	internal int ObjectType => (int)m_row[9];

	internal DateTime Time => DateTime.SpecifyKind((DateTime)m_row[10], DateTimeKind.Utc);

	internal byte[] Acl
	{
		get
		{
			object obj = m_row[17];
			if (obj is DBNull)
			{
				return null;
			}
			return (byte[])obj;
		}
	}

	internal Guid? DeliveryId
	{
		get
		{
			object obj = m_row[2];
			if (obj is DBNull)
			{
				return null;
			}
			return (Guid?)obj;
		}
	}

	internal DateTime? ExternalTime
	{
		get
		{
			object obj = m_row[18];
			if (obj is DBNull)
			{
				return null;
			}
			return DateTime.SpecifyKind((DateTime)obj, DateTimeKind.Utc);
		}
	}

	internal SPActivityToken ParentToken
	{
		get
		{
			object obj = m_row[22];
			if (obj is DBNull)
			{
				throw new NotSupportedException();
			}
			DateTime time = DateTime.SpecifyKind((DateTime)obj, DateTimeKind.Utc);
			object obj2 = m_row[23];
			if (obj2 is DBNull)
			{
				throw new NotSupportedException();
			}
			return new SPActivityToken(time, (long)obj2);
		}
	}

	internal byte[] ActivityProperties
	{
		get
		{
			object obj = m_row[12];
			if (obj is DBNull)
			{
				return null;
			}
			return (byte[])obj;
		}
	}

	internal int? Int0
	{
		get
		{
			object obj = m_row[13];
			if (!(obj is DBNull))
			{
				return (int?)obj;
			}
			return null;
		}
	}

	internal string Text0
	{
		get
		{
			object obj = m_row[14];
			if (obj is DBNull)
			{
				throw new NotSupportedException();
			}
			return obj as string;
		}
	}

	internal string ContentText0
	{
		get
		{
			object obj = m_row[15];
			if (obj is DBNull)
			{
				throw new NotSupportedException();
			}
			return obj as string;
		}
	}

	internal byte[] ContentBin0
	{
		get
		{
			object obj = m_row[16];
			if (obj is DBNull)
			{
				return null;
			}
			return (byte[])obj;
		}
	}

	internal int AppId
	{
		get
		{
			object obj = m_row[20];
			if (obj is DBNull)
			{
				throw new NotSupportedException();
			}
			return (int)obj;
		}
	}

	internal string People
	{
		get
		{
			object obj = m_row[21];
			if (obj is DBNull)
			{
				return null;
			}
			return obj as string;
		}
	}

	internal string NavigationId
	{
		get
		{
			if (SupportsNavigationId)
			{
				object obj = m_row[29];
				if (obj is DBNull)
				{
					return null;
				}
				return obj as string;
			}
			return null;
		}
	}

	internal string ItemFullUrl
	{
		get
		{
			object obj = m_row[11];
			if (obj is DBNull)
			{
				return null;
			}
			return obj as string;
		}
	}

	internal string Url0
	{
		get
		{
			if (m_supportsUrl0)
			{
				object obj = m_row[30];
				if (obj is DBNull)
				{
					return null;
				}
				return obj as string;
			}
			return null;
		}
	}

	internal string ClientContentId
	{
		get
		{
			object obj = m_row[19];
			if (obj is DBNull)
			{
				return null;
			}
			return obj as string;
		}
	}

	internal SPActivityToken Token => new SPActivityToken(this);

	internal int UIVersionVal
	{
		get
		{
			object obj = m_row[6];
			if (obj is DBNull)
			{
				return SPActivityAccessor.InvalidUIVersion;
			}
			return (int)obj;
		}
	}

	private bool IsExternal
	{
		get
		{
			long num = (long)m_row[8];
			return num < 0;
		}
	}

	public string ActivityId => Token.ToString();

	public IEnumerable<SPActivityType> ActivityTypes => ActivityTypesList;

	public DateTime RecordedTime => Time;

	public DateTime? ObservedTime
	{
		get
		{
			if (IsExternal)
			{
				return ExternalTime;
			}
			return null;
		}
	}

	public bool IsCoalesced
	{
		get
		{
			object obj = m_row[18];
			if (!IsExternal)
			{
				return !(obj is DBNull);
			}
			return false;
		}
	}

	public DateTime? LastRecordedTime
	{
		get
		{
			if (!IsExternal)
			{
				return ExternalTime;
			}
			return null;
		}
	}

	public int? UIVersion
	{
		get
		{
			int uIVersionVal = UIVersionVal;
			if (uIVersionVal != SPActivityAccessor.InvalidUIVersion)
			{
				return uIVersionVal;
			}
			return null;
		}
	}

	public string UIVersionLabel
	{
		get
		{
			int uIVersionVal = UIVersionVal;
			if (uIVersionVal != SPActivityAccessor.InvalidUIVersion)
			{
				return SPListItemVersion.VersionLabelFromId(uIVersionVal);
			}
			return null;
		}
	}

	public ISPActivityUser ActorUser => Actor;

	public bool IsInDoc => ClientContentId != null;

	public string InDocContentId => ClientContentId;

	public string InDocNavigationId => NavigationId;

	internal bool ScanLimitReached
	{
		get
		{
			if (SupportsScanLimit)
			{
				return (bool)m_row[32];
			}
			return false;
		}
	}

	internal bool WhereClause
	{
		get
		{
			if (SupportsScanLimit)
			{
				return (bool)m_row[33];
			}
			return true;
		}
	}

	internal SPActivity(object[] row)
	{
		m_row = row;
	}

	public OutputProperties GetOutputProperties(SPActivityType type)
	{
		return delegate(string key)
		{
			switch (type)
			{
			case SPActivityType.Rename:
				if (key.Equals("RenameOldName"))
				{
					return Text0;
				}
				break;
			case SPActivityType.AddComment:
				switch (key)
				{
				case "IsReply":
					return Int0 == 1;
				case "CommentAuthor":
					return Audience.Find((SPActivityUser x) => x.PeopleType == SPActivityAccessor.SPActivityPeopleTypeSQL.CommentAuthor);
				case "CommentParticipants":
					return Audience.Where((SPActivityUser x) => x.PeopleType == SPActivityAccessor.SPActivityPeopleTypeSQL.CommentParticipant);
				}
				break;
			case SPActivityType.AddAtMention:
				if (key.Equals("MentionMentionees"))
				{
					return Audience.Where((SPActivityUser x) => x.PeopleType == SPActivityAccessor.SPActivityPeopleTypeSQL.Mentionee);
				}
				break;
			case SPActivityType.DeleteChildItem:
				if (key.Equals("DeleteName"))
				{
					return Text0;
				}
				break;
			case SPActivityType.MoveAwayChild:
				if (key.Equals("MoveAwayChildTo"))
				{
					string url = Url0;
					if (url == null)
					{
						return (object)null;
					}
					return SPResourcePath.FromDecodedUrl(Url0);
				}
				break;
			case SPActivityType.MoveInto:
				if (key.Equals("MoveIntoFrom"))
				{
					string url2 = Url0;
					if (url2 == null)
					{
						return (object)null;
					}
					return SPResourcePath.FromDecodedUrl(Url0);
				}
				break;
			case SPActivityType.Share:
				if (key.Equals("ShareType"))
				{
					SharingActivityType? sharingActivityType = null;
					if (Int0.HasValue)
					{
						sharingActivityType = (SharingActivityType)Int0.Value;
					}
					return sharingActivityType;
				}
				if (key.Equals("ShareSharedWith"))
				{
					return Audience.Where((SPActivityUser x) => x.PeopleType == SPActivityAccessor.SPActivityPeopleTypeSQL.SharedWithPeople);
				}
				break;
			}
			return (object)null;
		};
	}

	internal static string InsertActivity(SPFile spFile, SPActivityClient activityClient)
	{
		SPActivityAccessor sPActivityAccessor = new SPActivityAccessor(spFile);
		return sPActivityAccessor.AddActivity(activityClient);
	}

	internal static string InsertActivity(SPListItem spListItem, SPActivityClient activityClient)
	{
		SPActivityAccessor sPActivityAccessor = new SPActivityAccessor(spListItem);
		return sPActivityAccessor.AddActivity(activityClient);
	}

	internal static ActivityCreationAttributes InsertActivityReturnAttributes(SPFile spFile, SPActivityClient activityClient)
	{
		SPActivityAccessor sPActivityAccessor = new SPActivityAccessor(spFile);
		return sPActivityAccessor.AddActivityReturnAttributes(activityClient);
	}

	internal static ActivityCreationAttributes InsertActivityReturnAttributes(SPListItem spListItem, SPActivityClient activityClient)
	{
		SPActivityAccessor sPActivityAccessor = new SPActivityAccessor(spListItem);
		return sPActivityAccessor.AddActivityReturnAttributes(activityClient);
	}

	internal static string InsertActivity(SPFolder spFolder, SPActivityClient activityClient)
	{
		SPActivityAccessor sPActivityAccessor = new SPActivityAccessor(spFolder);
		return sPActivityAccessor.AddActivity(activityClient);
	}
}
