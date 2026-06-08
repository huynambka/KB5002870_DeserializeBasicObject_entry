using System;

namespace Microsoft.Office.Server.Search.RankerTuning;

[Serializable]
internal class Corpus : NamedID<Guid>
{
	protected long mNumDocs;

	internal long NumDocs
	{
		get
		{
			return mNumDocs;
		}
		set
		{
			mNumDocs = value;
		}
	}

	internal Corpus()
	{
	}

	internal Corpus(string name, Guid id, long numDocs)
		: base(name, id)
	{
		mNumDocs = numDocs;
	}

	public override string ToString()
	{
		return string.Format("{0} N:{1} Crawl:{2}", base.ToString(), mNumDocs);
	}
}
