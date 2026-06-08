using System;

namespace Microsoft.Office.Server.Search.Query;

[Serializable]
internal enum ContainsBehavior
{
	Exact = 0,
	Prefix = 1,
	UseStemmer = 2,
	UseThesaurus = 4,
	UsePhonetic = 8,
	UseNicknames = 16,
	Stemming = 2,
	Thesaurus = 4,
	ThesaurusWithStemming = 6,
	Like = 4096
}
