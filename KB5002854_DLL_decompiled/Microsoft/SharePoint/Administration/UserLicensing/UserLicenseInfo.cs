using System;

namespace Microsoft.SharePoint.Administration.UserLicensing;

internal class UserLicenseInfo : SPAutoSerializingObject
{
	[Persisted]
	private Guid m_id = Guid.Empty;

	[Persisted]
	private bool m_visible = true;

	public Guid Id
	{
		get
		{
			return m_id;
		}
		set
		{
			m_id = value;
		}
	}

	public bool Visible
	{
		get
		{
			return m_visible;
		}
		set
		{
			m_visible = value;
		}
	}

	public string[] Entities { get; set; }

	public UserLicenseInfo()
	{
	}

	internal UserLicenseInfo(Guid id, bool visible, string[] entities)
	{
		Id = id;
		Visible = visible;
		Entities = entities;
	}
}
