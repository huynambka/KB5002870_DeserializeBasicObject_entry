namespace Microsoft.Office.Server.Search.RankerTuning;

internal class CoffinLiteData
{
	protected Corpus mCorpus;

	protected Fields mFields;

	protected Features mExtFeatures;

	internal Corpus Corpus
	{
		get
		{
			return mCorpus;
		}
		set
		{
			mCorpus = value;
		}
	}

	internal Fields Fields => mFields;

	internal Features ExtFeatures
	{
		get
		{
			return mExtFeatures;
		}
		set
		{
			mExtFeatures = value;
		}
	}

	internal CoffinLiteData()
		: this(null, null)
	{
		mFields = new Fields();
		mExtFeatures = new Features();
	}

	internal CoffinLiteData(Features extFts, Fields fields)
	{
		mExtFeatures = extFts;
		mCorpus = new Corpus();
		mFields = fields;
	}

	internal CoffinLiteData(Features extFts, Fields fields, Corpus corpus)
	{
		mExtFeatures = extFts;
		mCorpus = corpus;
		mFields = fields;
	}
}
