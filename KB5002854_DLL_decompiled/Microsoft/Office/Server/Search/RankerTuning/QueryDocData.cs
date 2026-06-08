using System.Collections.Generic;

namespace Microsoft.Office.Server.Search.RankerTuning;

internal class QueryDocData
{
	protected JudgedDocument mJudgedDocument;

	private int mUrlHash;

	protected Dictionary<int, int> mFieldLengths;

	protected double[] mExtFeatureVector;

	private string mUniqueContentIdentifier;

	private int mUniqueContentHash;

	internal int DocID => mJudgedDocument.DocId;

	internal string Url => mJudgedDocument.Url;

	internal int UrlHash => mUrlHash;

	internal Dictionary<int, int> FieldLengths
	{
		get
		{
			return mFieldLengths;
		}
		set
		{
			mFieldLengths = value;
		}
	}

	internal double[] ExtFeatureVector
	{
		get
		{
			return mExtFeatureVector;
		}
		set
		{
			mExtFeatureVector = value;
		}
	}

	internal string UniqueContentIdentifier
	{
		get
		{
			return mUniqueContentIdentifier;
		}
		set
		{
			mUniqueContentHash = value.GetHashCode();
			if (value.Length > 4000)
			{
				value = value.Substring(0, 4000);
			}
			mUniqueContentIdentifier = value;
		}
	}

	internal int UniqueContentHash => mUniqueContentHash;

	internal QueryDocData(JudgedDocument jDoc)
	{
		mJudgedDocument = jDoc;
		mUrlHash = jDoc.Url.GetHashCode();
		mFieldLengths = new Dictionary<int, int>();
	}

	internal QueryDocData(QueryDataRaw q, QueryDocData d)
	{
		mJudgedDocument = d.mJudgedDocument;
		mFieldLengths = d.FieldLengths;
		mExtFeatureVector = d.ExtFeatureVector;
	}

	internal void AddFieldLength(short fieldID, int len)
	{
		mFieldLengths.Add(fieldID, len);
	}

	internal virtual void RemoveField(short fid)
	{
		mFieldLengths.Remove(fid);
	}

	internal void OK(Fields cfs, bool posnsInZeroLengthField, bool extentPositionData, bool posnsPastFieldLength)
	{
		foreach (int value in mFieldLengths.Values)
		{
			if (value == 0)
			{
				throw new CoffinInconsistentDataException($"ERROR: we have zero-length field");
			}
		}
	}

	public override string ToString()
	{
		return $"{mJudgedDocument.DocId}:{mJudgedDocument.Url}";
	}
}
