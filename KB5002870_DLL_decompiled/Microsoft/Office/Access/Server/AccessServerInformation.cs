using System.Globalization;
using System.Xml.Serialization;

namespace Microsoft.Office.Access.Server;

[XmlRoot(ElementName = "AccessServerInformation", Namespace = "http://schemas.microsoft.com/office/Access/Server/WebServices/AccessServer/")]
[XmlType(TypeName = "AccessServerInformationType", Namespace = "http://schemas.microsoft.com/office/Access/Server/WebServices/AccessServer/")]
public class AccessServerInformation
{
	private AccessServicesVersion m_minimumAccessServicesVersion;

	private AccessServicesVersion m_maximumAccessServicesVersion;

	private AccessServicesVersion m_siteVersion;

	public AccessServicesVersion MinimumAccessServicesVersion
	{
		get
		{
			return m_minimumAccessServicesVersion;
		}
		set
		{
			m_minimumAccessServicesVersion = value;
		}
	}

	public AccessServicesVersion MaximumAccessServicesVersion
	{
		get
		{
			return m_maximumAccessServicesVersion;
		}
		set
		{
			m_maximumAccessServicesVersion = value;
		}
	}

	public AccessServicesVersion SiteVersion
	{
		get
		{
			return m_siteVersion;
		}
		set
		{
			m_siteVersion = value;
		}
	}

	public override string ToString()
	{
		return string.Format(CultureInfo.InvariantCulture, "{0} - {1}", new object[2] { m_minimumAccessServicesVersion, m_maximumAccessServicesVersion });
	}
}
