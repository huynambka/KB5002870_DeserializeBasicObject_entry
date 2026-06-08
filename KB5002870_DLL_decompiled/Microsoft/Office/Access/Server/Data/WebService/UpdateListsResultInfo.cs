using System.Xml.Serialization;

namespace Microsoft.Office.Access.Server.Data.WebService;

public class UpdateListsResultInfo
{
	private string m_macroInstanceTokenString;

	private Update[] m_updates;

	[XmlElement("mit", IsNullable = true)]
	public string MacroInstanceTokenString
	{
		get
		{
			return m_macroInstanceTokenString;
		}
		set
		{
			m_macroInstanceTokenString = value;
		}
	}

	[XmlElement("Update")]
	public Update[] Updates
	{
		get
		{
			return m_updates;
		}
		set
		{
			m_updates = value;
		}
	}

	internal UpdateListsResultInfo()
	{
	}

	internal UpdateListsResultInfo(Update[] updates, string macroInstanceTokenString)
	{
		m_updates = updates;
		m_macroInstanceTokenString = macroInstanceTokenString;
	}
}
