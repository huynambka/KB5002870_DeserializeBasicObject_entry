using System.Xml;

namespace Microsoft.Office.Server.Search.Administration;

internal class SocialDistance : RankingFeature
{
	private int _val;

	public int Value => _val;

	public SocialDistance(XmlNode xmlFeature)
		: base(xmlFeature)
	{
		_val = int.Parse(xmlFeature.Attributes["Val"].Value);
	}
}
