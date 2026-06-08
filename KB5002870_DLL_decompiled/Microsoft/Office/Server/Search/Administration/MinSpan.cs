using System.Xml;

namespace Microsoft.Office.Server.Search.Administration;

internal class MinSpan : RankingFeature
{
	private float _fValue;

	private float _fTransformed;

	private float _fNormalized;

	private int _iBestMinSpan;

	private int _iBestSpanCount;

	private int _iBestDiffTerms;

	private int _iRarestTermCount;

	private string _type;

	private Pid _pid;

	public float Value => _fValue;

	public float Transformed => _fTransformed;

	public float Normalized => _fNormalized;

	public int BestMinSpan => _iBestMinSpan;

	public int BestSpanCount => _iBestSpanCount;

	public int BestDiffTerms => _iBestDiffTerms;

	public int RarestTermCount => _iRarestTermCount;

	public string Type => _type;

	public Pid Property => _pid;

	public MinSpan(XmlNode xmlFeature, XmlNode xmlRankingModel, XmlNode xmlRankingModelFeature)
		: base(xmlFeature)
	{
		SetFeatureValue(xmlFeature, xmlRankingModel, xmlRankingModelFeature);
		if (xmlFeature.Attributes["raw_value"] != null)
		{
			_fValue = float.Parse(xmlFeature.Attributes["raw_value"].Value);
		}
		else
		{
			_fValue = 0f;
		}
		if (xmlFeature.Attributes["transformed"] != null)
		{
			_fTransformed = float.Parse(xmlFeature.Attributes["transformed"].Value);
		}
		else
		{
			_fTransformed = 0f;
		}
		if (xmlFeature.Attributes["normalized"] != null)
		{
			_fNormalized = float.Parse(xmlFeature.Attributes["normalized"].Value);
		}
		else
		{
			_fNormalized = 0f;
		}
		if (xmlFeature.Attributes["best_min_span"] != null)
		{
			_iBestMinSpan = int.Parse(xmlFeature.Attributes["best_min_span"].Value);
		}
		else
		{
			_iBestMinSpan = 0;
		}
		if (xmlFeature.Attributes["best_span_count"] != null)
		{
			_iBestSpanCount = int.Parse(xmlFeature.Attributes["best_span_count"].Value);
		}
		else
		{
			_iBestSpanCount = 0;
		}
		if (xmlFeature.Attributes["best_diff_terms_count"] != null)
		{
			_iBestDiffTerms = int.Parse(xmlFeature.Attributes["best_diff_terms_count"].Value);
		}
		else
		{
			_iBestDiffTerms = 1;
		}
		if (xmlFeature.Attributes["min_term_count"] != null)
		{
			_iRarestTermCount = int.Parse(xmlFeature.Attributes["min_term_count"].Value);
		}
		else
		{
			_iRarestTermCount = 1;
		}
		_type = xmlFeature.Attributes["proximity_type"].Value;
		_pid = new Pid(int.Parse(xmlRankingModelFeature.Attributes["pid"].Value));
	}
}
