namespace Microsoft.Office.Server.Search.Query.Rules;

public interface IQueryConditionVisitor
{
	void Visit(KeywordCondition condition);

	void Visit(PeopleNameCondition condition);

	void Visit(CommonQueryCondition condition);

	void Visit(RegularExpressionCondition condition);

	void Visit(CommonlyClickedPropertyCondition condition);

	void Visit(TaxonomyDictionaryCondition condition);
}
