using System.Collections.Generic;

namespace Microsoft.AnalysisServices.BackEnd;

public interface ITranslatableObject
{
	string ObjectType { get; }

	IList<int> ExistingLocales { get; }

	IDictionary<string, IDictionary<int, string>> GetAllTranslations();

	void WriteAllTranslations(IDictionary<string, IDictionary<int, string>> translationFeed, string defaultDescription);

	void UpdateNowOrLater();

	void ReadTranslationsFromModel(ITranslationCollector collector);

	void WriteTranslationsToModel(ITranslationHolder holder);
}
