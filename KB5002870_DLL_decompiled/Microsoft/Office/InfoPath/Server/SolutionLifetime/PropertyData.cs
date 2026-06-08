using System;
using System.Xml.Serialization;
using Microsoft.Office.Server.UserProfiles;

namespace Microsoft.Office.InfoPath.Server.SolutionLifetime;

[Serializable]
public class PropertyData
{
	private string m_strName;

	private Privacy m_pPrivacy = Privacy.NotSet;

	[XmlArray]
	private ValueData[] m_objValues;

	private bool m_bIsPrivacyChanged;

	private bool m_bIsValueChanged;

	public bool IsPrivacyChanged
	{
		get
		{
			return m_bIsPrivacyChanged;
		}
		set
		{
			m_bIsPrivacyChanged = value;
		}
	}

	public bool IsValueChanged
	{
		get
		{
			return m_bIsValueChanged;
		}
		set
		{
			m_bIsValueChanged = value;
		}
	}

	public string Name
	{
		get
		{
			return m_strName;
		}
		set
		{
			m_strName = value;
		}
	}

	public Privacy Privacy
	{
		get
		{
			return m_pPrivacy;
		}
		set
		{
			m_pPrivacy = value;
		}
	}

	public ValueData[] Values
	{
		get
		{
			return m_objValues;
		}
		set
		{
			m_objValues = value;
		}
	}
}
