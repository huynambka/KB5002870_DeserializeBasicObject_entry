namespace Microsoft.Office.Project.Server.BusinessLayer.OData;

internal class QueryResponseBuilderFactory
{
	private IODataContext context;

	protected QueryResponseBuilderFactory(IODataContext context)
	{
		this.context = context;
	}

	public static QueryResponseBuilderFactory GetInstance(IODataContext context)
	{
		return new QueryResponseBuilderFactory(context);
	}

	public IQueryResponseBuilder GetResultsBuilderInstance(ICommandBuilder command, IResultItemBuilder itemBuilder)
	{
		if (command.IsCountRequest)
		{
			return QueryScalarResponseBuilder.GetInstance(context, command.GetBuiltSqlCommand());
		}
		return QueryCollectionResponseBuilder.GetInstance(context, command.GetBuiltSqlCommand(), itemBuilder);
	}
}
