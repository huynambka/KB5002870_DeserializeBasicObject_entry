using System.Collections.Generic;

namespace Microsoft.Office.Server.Search.RankerTuning;

internal class QueryDocDataWithCounts : QueryDocData
{
	protected Dictionary<int, Dictionary<int, double>> mCounts;

	protected Dictionary<int, CorpusTerm> mDocCounts;

	internal Dictionary<int, Dictionary<int, double>> Counts
	{
		get
		{
			return mCounts;
		}
		set
		{
			mCounts = value;
		}
	}

	internal Dictionary<int, CorpusTerm> DocCounts
	{
		get
		{
			return mDocCounts;
		}
		set
		{
			mDocCounts = value;
		}
	}

	internal QueryDocDataWithCounts(QueryDataRaw q, QueryDocData d)
		: base(q, d)
	{
	}

	internal void CheckFields(QueryDataRaw q, bool verbose)
	{
		CheckFields(q, verbose, -1);
	}

	internal void CheckFields(QueryDataRaw q, bool verbose, short lenientOnFID)
	{
		Dictionary<short, int> dictionary = new Dictionary<short, int>();
		foreach (int key2 in mCounts.Keys)
		{
			foreach (int key3 in mCounts[key2].Keys)
			{
				short key = (short)key3;
				if (!dictionary.ContainsKey(key))
				{
					dictionary.Add(key, (int)mCounts[key2][key]);
				}
				else
				{
					dictionary[key] += (int)mCounts[key2][key];
				}
			}
		}
		foreach (short key4 in dictionary.Keys)
		{
			if (!base.FieldLengths.ContainsKey(key4))
			{
				throw new FieldLengthMissingException("Missing field length");
			}
			if (dictionary[key4] > base.FieldLengths[key4] && (lenientOnFID < 0 || key4 != lenientOnFID || (key4 == lenientOnFID && dictionary[key4] > (int)((double)base.FieldLengths[key4] * 1.4))))
			{
				throw new FieldLengthTooShortException("Field length is shorter than sum of hit counts");
			}
		}
	}
}
