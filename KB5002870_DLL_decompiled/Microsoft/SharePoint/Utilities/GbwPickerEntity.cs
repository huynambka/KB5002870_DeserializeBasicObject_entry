using System;
using Microsoft.SharePoint.WebControls;

namespace Microsoft.SharePoint.Utilities;

internal class GbwPickerEntity : PickerEntity
{
	private SPWeb m_web;

	private int m_id = -1;

	public int Id
	{
		get
		{
			if (base.EntityData.ContainsKey(KeyId))
			{
				return (int)base.EntityData[KeyId];
			}
			return -1;
		}
		set
		{
			base.EntityData[KeyId] = value;
		}
	}

	public GbwPickerEntityTypes Type
	{
		get
		{
			if (base.EntityData.ContainsKey(KeyType))
			{
				return (GbwPickerEntityTypes)base.EntityData[KeyType];
			}
			return GbwPickerEntityTypes.Invalid;
		}
		set
		{
			base.EntityData[KeyType] = value;
		}
	}

	public string KeyId => "__EG_ID__";

	public string KeyType => "__EG_Type__";

	private SPListItem Item
	{
		get
		{
			if (m_web == null || m_id < 1)
			{
				return null;
			}
			SPList siteUserInfoList = m_web.SiteUserInfoList;
			return siteUserInfoList.GetItemById(m_id);
		}
	}

	public GbwPickerEntity()
	{
		base.IsResolved = false;
	}

	public GbwPickerEntity(SPWeb web, int ID)
	{
		m_web = web;
		m_id = ID;
		SPUser user = GetUser(web, ID);
		if (user != null)
		{
			base.Description = user.Notes;
			base.DisplayText = ((Item["JobTitle"] == null) ? user.Name : (user.Name + " " + (string)Item["JobTitle"]));
			base.IsResolved = true;
			base.Key = user.LoginName;
			Id = user.ID;
			Type = GbwPickerEntityTypes.SPUser;
			return;
		}
		throw new ArgumentException();
	}

	public GbwPickerEntity(string text, string desc, int ID, string key, GbwPickerEntityTypes type, bool resolved)
	{
		base.Description = desc;
		base.DisplayText = text;
		base.IsResolved = resolved;
		base.Key = key;
		Id = ID;
		Type = type;
	}

	protected SPUser GetUser(SPWeb web, int ID)
	{
		SPUser result = null;
		try
		{
			if (web == null)
			{
				throw new ArgumentNullException();
			}
			SPUserCollection siteUsers = web.SiteUsers;
			result = siteUsers.GetByID(ID);
		}
		catch (SPException)
		{
		}
		return result;
	}
}
