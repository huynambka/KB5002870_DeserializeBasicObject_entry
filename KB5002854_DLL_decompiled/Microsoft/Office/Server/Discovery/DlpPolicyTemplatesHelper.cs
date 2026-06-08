using System.Collections.Generic;
using System.IO;
using System.Reflection;
using System.Xml.Serialization;

namespace Microsoft.Office.Server.Discovery;

public class DlpPolicyTemplatesHelper
{
	private static DlpPolicyTemplates dlpPolicyTemplates;

	public static List<DlpPolicyTemplate> PolicyTemplates
	{
		get
		{
			if (dlpPolicyTemplates == null)
			{
				Initialize();
			}
			return dlpPolicyTemplates.m_DlpPolicyTemplate;
		}
	}

	private static void Initialize()
	{
		XmlSerializer xmlSerializer = new XmlSerializer(typeof(DlpPolicyTemplates));
		using Stream stream = Assembly.GetExecutingAssembly().GetManifestResourceStream("DlpPolicyTemplatesLite.xml");
		dlpPolicyTemplates = (DlpPolicyTemplates)xmlSerializer.Deserialize(stream);
	}
}
