using System.Collections.Generic;

namespace Microsoft.Office.Server.Search.RankerTuning;

internal abstract class QueryData
{
	protected CoffinLiteData mCoffinData;

	protected TuningQuery mQType;

	protected Dictionary<int, TuningJudgementLabels> mJudgementsByDocID;

	protected bool mOK;

	internal CoffinLiteData CoffinData
	{
		get
		{
			return mCoffinData;
		}
		set
		{
			mCoffinData = value;
		}
	}

	internal TuningQuery QType
	{
		get
		{
			return mQType;
		}
		set
		{
			mQType = value;
		}
	}

	internal Dictionary<int, TuningJudgementLabels> JudgementsByDocID
	{
		get
		{
			return mJudgementsByDocID;
		}
		set
		{
			mJudgementsByDocID = value;
		}
	}

	internal bool OK
	{
		get
		{
			return mOK;
		}
		set
		{
			mOK = value;
		}
	}

	internal QueryData(CoffinLiteData coffinData, TuningQuery tq)
	{
		mCoffinData = coffinData;
		mQType = tq;
		mJudgementsByDocID = new Dictionary<int, TuningJudgementLabels>();
		foreach (JudgedDocument document in tq.Documents)
		{
			mJudgementsByDocID.Add(document.DocId, document.LabelId);
		}
		mOK = true;
	}

	internal QueryData(QueryData qd)
		: this(qd.CoffinData, qd.QType)
	{
		mJudgementsByDocID = qd.JudgementsByDocID;
	}

	public override string ToString()
	{
		return mQType.ToString();
	}
}
