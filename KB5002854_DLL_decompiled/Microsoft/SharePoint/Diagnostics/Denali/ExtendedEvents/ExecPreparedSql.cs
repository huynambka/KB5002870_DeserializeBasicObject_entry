using System;
using System.Globalization;

namespace Microsoft.SharePoint.Diagnostics.Denali.ExtendedEvents;

internal sealed class ExecPreparedSql : SqlDenaliExtendedEvent
{
	public int StatementHandle { get; set; }

	public override string EventName => "sqlserver.exec_prepared_sql";

	public override void SetData(int id, string value)
	{
		if (id == 0)
		{
			StatementHandle = Convert.ToInt32(value, CultureInfo.InvariantCulture);
		}
	}
}
