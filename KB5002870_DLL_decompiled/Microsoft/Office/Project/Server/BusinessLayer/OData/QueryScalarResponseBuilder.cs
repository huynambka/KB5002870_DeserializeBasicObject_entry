using Microsoft.Office.Project.Server.DataAccessLayer;
using Microsoft.Office.Project.Server.Diagnostics;

namespace Microsoft.Office.Project.Server.BusinessLayer.OData;

internal class QueryScalarResponseBuilder : IQueryResponseBuilder
{
	private IODataContext context;

	private OdataSqlCommand sqlCommand;

	protected QueryScalarResponseBuilder(IODataContext context, OdataSqlCommand sqlCommand)
	{
		this.context = context;
		this.sqlCommand = sqlCommand;
	}

	public static IQueryResponseBuilder GetInstance(IODataContext context, OdataSqlCommand selectCommand)
	{
		return new QueryScalarResponseBuilder(context, selectCommand);
	}

	public object Execute()
	{
		using IProjectServerDataReader projectServerDataReader = context.GetCollectionData(sqlCommand);
		if (!projectServerDataReader.Read())
		{
			context.Error.SendTraceTag(307787u, ULSCat.msoulscat_PS_OData, ULSTraceLevel.Verbose, "Reader for scalar request returned no rows");
		}
		return projectServerDataReader[0];
	}
}
