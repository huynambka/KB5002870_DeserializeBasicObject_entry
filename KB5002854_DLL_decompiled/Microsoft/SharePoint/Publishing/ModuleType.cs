namespace Microsoft.SharePoint.Publishing;

internal enum ModuleType
{
	ecmtWordBreaker = 0,
	ecmtStemmer = 1,
	ecmtLanguageData = 256,
	ecmtLanguageGrammars = 257,
	ecmtLanguageModels = 258,
	ecmtLanguageLexicons = 259,
	ecmtEnginePlugin = 260,
	ecmtSpeller = 512,
	ecmtGrammarChecker = 513,
	ecmtHyphenator = 514,
	ecmtThesaurus = 515,
	ecmtBilingualThesaurus = 516
}
