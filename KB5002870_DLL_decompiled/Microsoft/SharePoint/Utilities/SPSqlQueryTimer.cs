using Microsoft.SharePoint.Administration;

namespace Microsoft.SharePoint.Utilities;

internal sealed class SPSqlQueryTimer : SPSqlQueryCounter
{
	public override string Name => SPResourceMeasureConstants.SharePointDatabaseQueryTime;

	public override object Value => base.TotalDuration / 1000;

	public override string ValueFieldName => "SqlQueryTimeMilliseconds";
}
