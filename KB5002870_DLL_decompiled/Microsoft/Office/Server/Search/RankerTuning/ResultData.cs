namespace Microsoft.Office.Server.Search.RankerTuning;

internal class ResultData
{
	internal long DocID;

	internal long QueryID;

	internal double Score;

	internal string Url;

	internal int LabelID;

	internal ResultData(long qid, long did, double score, string url, int labelID)
	{
		QueryID = qid;
		DocID = did;
		Score = score;
		Url = url;
		LabelID = labelID;
	}
}
