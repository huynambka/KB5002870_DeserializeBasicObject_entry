using System.Xml;

namespace Microsoft.Office.Server.Search.Administration;

public abstract class RankingFeature
{
	private string _Name;

	private float _stddev;

	private float _mean;

	private float[] _HiddenNodeWeights;

	public float[] HNWeights => _HiddenNodeWeights;

	public string Name => _Name;

	public RankingFeature(XmlNode xmlRankingFeature)
	{
		_Name = GetFeatureNameFromXmlRankingFeature(xmlRankingFeature);
	}

	public static string GetFeatureNameFromXmlRankingFeature(XmlNode xmlRankingFeature)
	{
		if (xmlRankingFeature.Attributes["name"] == null)
		{
			return null;
		}
		return xmlRankingFeature.Attributes["name"].Value;
	}

	public void SetFeatureValue(XmlNode xmlFeature, XmlNode xmlRankingModel, XmlNode xmlRankingModelFeature)
	{
		if (xmlFeature != null && xmlRankingModel != null && xmlRankingModelFeature != null)
		{
			_HiddenNodeWeights = new float[int.Parse(xmlRankingModel.Attributes["num_hidden_nodes"].Value)];
			char[] separator = new char[1] { ' ' };
			XmlNode xmlNode = xmlFeature.Attributes["hidden_nodes_adds"];
			if (xmlNode != null)
			{
				string[] array = xmlNode.Value.Trim().Split(separator);
				for (int i = 0; i < _HiddenNodeWeights.Length; i++)
				{
					_HiddenNodeWeights[i] = float.Parse(array[i]);
				}
			}
			XmlNode xmlNode2 = xmlRankingModelFeature["normalization"];
			if (xmlNode2 != null)
			{
				_stddev = float.Parse(xmlNode2.Attributes["sdev"].Value);
				_mean = float.Parse(xmlNode2.Attributes["mean"].Value);
			}
			else
			{
				_stddev = 0f;
				_mean = 0f;
			}
		}
		if (_HiddenNodeWeights == null)
		{
			_HiddenNodeWeights = new float[0];
			_stddev = 0f;
			_mean = 0f;
		}
	}
}
