using System;
using Microsoft.Ceres.Common.Utils.Net;

namespace Microsoft.Office.Server.Search.RankerTuning;

[Serializable]
public sealed class JudgedDocument
{
	public int DocId;

	public string Url;

	public TuningJudgementLabels LabelId;

	public int QueryId;

	public static bool NormalizeUrl;

	internal bool IsJudged
	{
		get
		{
			if (LabelId != TuningJudgementLabels.Bad && LabelId != TuningJudgementLabels.Fair && LabelId != TuningJudgementLabels.Good)
			{
				return LabelId == TuningJudgementLabels.Excellent;
			}
			return true;
		}
	}

	public JudgedDocument()
	{
		DocId = int.MinValue;
		LabelId = TuningJudgementLabels.Unjudged;
		QueryId = int.MinValue;
		Url = string.Empty;
	}

	public JudgedDocument(int DId, string url, TuningJudgementLabels LId, int QId)
	{
		if (NormalizeUrl)
		{
			try
			{
				Url = UrlNormalizationUtils.NormalizeUrl(url);
			}
			catch (UriFormatException)
			{
				Url = url;
			}
		}
		else
		{
			Url = url;
		}
		DocId = DId;
		LabelId = LId;
		QueryId = QId;
	}

	internal static string LabelIdToString(TuningJudgementLabels labelId)
	{
		return labelId switch
		{
			TuningJudgementLabels.Unjudged => "Unjudged", 
			TuningJudgementLabels.BrokenLink => "BrokenLink", 
			TuningJudgementLabels.Bad => "Bad", 
			TuningJudgementLabels.Fair => "Fair", 
			TuningJudgementLabels.Good => "Good", 
			TuningJudgementLabels.Excellent => "Excellent", 
			_ => throw new Exception($"Unknown TuningJudgementLabel: {labelId}"), 
		};
	}

	internal static TuningJudgementLabels StringToLabelId(string labelStr)
	{
		return labelStr.ToLowerInvariant() switch
		{
			"unjudged" => TuningJudgementLabels.Unjudged, 
			"brokenlink" => TuningJudgementLabels.BrokenLink, 
			"bad" => TuningJudgementLabels.Bad, 
			"fair" => TuningJudgementLabels.Fair, 
			"good" => TuningJudgementLabels.Good, 
			"excellent" => TuningJudgementLabels.Excellent, 
			_ => throw new Exception($"Unknown TuningJudgementLabel: {labelStr}"), 
		};
	}
}
