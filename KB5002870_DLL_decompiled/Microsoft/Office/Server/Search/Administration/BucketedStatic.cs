using System.Xml;

namespace Microsoft.Office.Server.Search.Administration;

internal class BucketedStatic : RankingFeature
{
	private Pid _pid;

	private int _val;

	private float _valT;

	public Pid Property => _pid;

	public int Val => _val;

	public float ValT => _valT;

	public BucketedStatic(XmlNode xmlFeature, XmlNode xmlRankingModel, XmlNode xmlRankingModelFeature)
		: base(xmlFeature)
	{
		SetFeatureValue(xmlFeature, xmlRankingModel, xmlRankingModelFeature);
		_pid = new Pid(int.Parse(xmlRankingModelFeature.Attributes["pid"].Value));
		_val = int.Parse(xmlFeature.Attributes["raw_value"].Value);
		_valT = float.Parse(xmlFeature.Attributes["raw_value_transformed"].InnerText);
	}
}
