namespace Microsoft.Ceres.NlpBase.WordBreaker;

internal struct StemmerId
{
	internal string language;

	internal StemmerType stemmerType;

	public StemmerId(string language, StemmerType stemmerType)
	{
		this = default(StemmerId);
		this.stemmerType = stemmerType;
		this.language = language;
	}
}
