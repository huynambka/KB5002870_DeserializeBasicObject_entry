using System.Security.Permissions;
using Microsoft.SharePoint.Security;

namespace Microsoft.Office.Server.UserProfiles;

[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public class PropertyData
{
	private string m_strName;

	private Privacy m_pPrivacy = Privacy.NotSet;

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
