using System;
using System.Collections;
using System.Security.Permissions;
using Microsoft.SharePoint.Security;

namespace Microsoft.Office.Server.UserProfiles;

[Serializable]
[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public class SLProfileData
{
	private int m_type;

	private Hashtable m_properties;

	private string m_profileId;

	private string m_parent;

	private int m_parentType;

	private string[] m_siblings;

	private string[] m_children;

	private string[] m_ancestors;

	public int Type
	{
		get
		{
			return m_type;
		}
		set
		{
			m_type = value;
		}
	}

	public string ProfileId
	{
		get
		{
			return m_profileId;
		}
		set
		{
			m_profileId = value;
		}
	}

	public string[][] Properties
	{
		get
		{
			string[][] array = new string[m_properties.Count][];
			int num = 0;
			foreach (string key in m_properties.Keys)
			{
				array[num] = new string[2]
				{
					key,
					(string)m_properties[key]
				};
				num = checked(num + 1);
			}
			return array;
		}
		set
		{
			Hashtable hashtable = new Hashtable(value.Length);
			foreach (string[] array in value)
			{
				string key = array[0];
				_ = array[1];
				hashtable[key] = value;
			}
			m_properties = hashtable;
		}
	}

	public string Parent
	{
		get
		{
			return m_parent;
		}
		set
		{
			m_parent = value;
		}
	}

	public int ParentType
	{
		get
		{
			return m_parentType;
		}
		set
		{
			m_parentType = value;
		}
	}

	public string[] Siblings
	{
		get
		{
			return m_siblings;
		}
		set
		{
			m_siblings = value;
		}
	}

	public string[] Children
	{
		get
		{
			return m_children;
		}
		set
		{
			m_children = value;
		}
	}

	public string[] Ancestors
	{
		get
		{
			return m_ancestors;
		}
		set
		{
			m_ancestors = value;
		}
	}

	public SLProfileData()
	{
		m_properties = new Hashtable();
	}

	internal void AddProperty(string name, string value)
	{
		m_properties.Add(name, value);
	}

	internal void AddProperty(string name, ProfileBase profile, string propName)
	{
		if (profile.GetProfileValueCollection(propName) != null)
		{
			AddProperty(name, (string)profile.GetProfileValueCollection(propName).Value);
		}
	}
}
