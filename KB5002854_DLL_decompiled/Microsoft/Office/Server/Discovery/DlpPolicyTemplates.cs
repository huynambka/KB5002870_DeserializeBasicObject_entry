using System.Collections.Generic;
using System.Xml.Serialization;

namespace Microsoft.Office.Server.Discovery;

public class DlpPolicyTemplates
{
	[XmlElement("DlpPolicyTemplate")]
	public List<DlpPolicyTemplate> m_DlpPolicyTemplate;
}
