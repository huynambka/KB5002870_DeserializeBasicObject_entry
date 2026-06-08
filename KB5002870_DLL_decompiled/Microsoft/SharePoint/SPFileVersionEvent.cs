using System;
using System.Globalization;
using Microsoft.SharePoint.Client;

namespace Microsoft.SharePoint;

[ClientCallableType(Name = "FileVersionEvent", ServerTypeId = "{478A36FE-CD3D-4F97-99DA-D373D2C2E6E4}")]
[SubsetCallableType]
internal class SPFileVersionEvent
{
	private SPFile m_file;

	private int m_id;

	private int m_versionId;

	private SPFileVersionEventType m_type;

	private SPUser m_user;

	private int m_userId;

	private DateTime m_time;

	public int ID => m_id;

	public SPFile File => m_file;

	public int VersionId => m_versionId;

	[ClientCallable(Name = "EventType")]
	public SPFileVersionEventType Type => m_type;

	[ClientCallable]
	public DateTime Time => m_time;

	public SPUser User
	{
		get
		{
			if (m_user == null && m_userId > 0)
			{
				m_user = File.Web.SiteUsers.GetByIDNoThrow(m_userId);
			}
			return m_user;
		}
	}

	[ClientCallable]
	internal string Editor
	{
		get
		{
			if (User != null)
			{
				return User.Name;
			}
			return string.Empty;
		}
	}

	[ClientCallable]
	internal string EditorEmail
	{
		get
		{
			if (User != null)
			{
				return User.Email;
			}
			return string.Empty;
		}
	}

	[ClientCallableProperty(SetProperty = false)]
	internal SharedWithUser SharedByUser
	{
		get
		{
			if (Type != SPFileVersionEventType.Share)
			{
				return null;
			}
			SPListItem item = File.Item;
			SharedWithUserCollection sharedWithUserCollection = item.FetchSharedWithArray(Time, bSharedByUser: true);
			if (sharedWithUserCollection.Count == 1)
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
			if (Type != SPFileVersionEventType.Share)
			{
				return null;
			}
			SPListItem item = File.Item;
			return item.FetchSharedWithArray(Time, bSharedByUser: false);
		}
	}

	internal int UserId => m_userId;

	public SPFileVersionEvent(int id, SPFile file, int verisonId, SPFileVersionEventType type, int userId, DateTime time)
	{
		m_id = id;
		m_file = file;
		m_versionId = verisonId;
		m_type = type;
		m_userId = userId;
		m_time = time.ToUniversalTime();
	}

	public override string ToString()
	{
		return string.Format(CultureInfo.InvariantCulture, "[SPFileVersionEvent ID = {0}, Type={1}]", new object[2] { ID, Type });
	}
}
