using System.Xml;

namespace Microsoft.Office.Server.Search.Administration;

internal class Dynamic : StaticRank
{
	public Dynamic(XmlNode xmlFeature, XmlNode xmlRankingModel, XmlNode xmlRankingModelFeature)
		: base(xmlFeature, xmlRankingModel, xmlRankingModelFeature)
	{
		foreach (XmlNode childNode in xmlFeature.ChildNodes)
		{
			if (!(childNode.Name == "property_name"))
			{
				continue;
			}
			foreach (XmlNode childNode2 in childNode.ChildNodes)
			{
				if (!(childNode2.Name == "property_value"))
				{
					continue;
				}
				foreach (XmlAttribute attribute in childNode2.Attributes)
				{
					switch (attribute.Name)
					{
					case "raw_value":
						_val = float.Parse(attribute.Value);
						break;
					case "transformed":
						_valT = float.Parse(attribute.Value);
						break;
					case "normalized":
						_valN = float.Parse(attribute.Value);
						break;
					}
				}
			}
		}
	}
}
