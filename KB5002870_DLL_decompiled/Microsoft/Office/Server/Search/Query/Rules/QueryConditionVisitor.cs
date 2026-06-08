namespace Microsoft.Office.Server.Search.Query.Rules;

public class QueryConditionVisitor : IQueryConditionVisitor
{
	public virtual void Visit(KeywordCondition condition)
	{
	}

	public virtual void Visit(PeopleNameCondition condition)
	{
	}

	public virtual void Visit(CommonQueryCondition condition)
	{
	}

	public virtual void Visit(RegularExpressionCondition condition)
	{
	}

	public virtual void Visit(CommonlyClickedPropertyCondition condition)
	{
	}

	public virtual void Visit(TaxonomyDictionaryCondition condition)
	{
	}
}
