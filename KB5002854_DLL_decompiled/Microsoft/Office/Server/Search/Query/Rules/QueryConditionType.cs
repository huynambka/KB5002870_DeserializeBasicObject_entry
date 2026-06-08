namespace Microsoft.Office.Server.Search.Query.Rules;

internal enum QueryConditionType : byte
{
	Keyword,
	PeopleName,
	CommonQuery,
	CommonlyClickedProperty,
	RegularExpression,
	TaxonomyDictionary
}
