using System;
using System.Globalization;

namespace Microsoft.SharePoint.Diagnostics.Denali.ExtendedEvents;

internal sealed class SqlStatementStarting : SqlDenaliExtendedEvent
{
	public SqlserverStatementStartingState State { get; set; }

	public int LineNumber { get; set; }

	public int Offset { get; set; }

	public int OffsetEnd { get; set; }

	public string Statement { get; set; }

	public override string EventName => "sqlserver.sql_statement_starting";

	public override void SetData(int id, string value)
	{
		switch (id)
		{
		case 0:
			State = (SqlserverStatementStartingState)Convert.ToInt32(value, CultureInfo.InvariantCulture);
			break;
		case 1:
			LineNumber = Convert.ToInt32(value, CultureInfo.InvariantCulture);
			break;
		case 2:
			Offset = Convert.ToInt32(value, CultureInfo.InvariantCulture);
			break;
		case 3:
			OffsetEnd = Convert.ToInt32(value, CultureInfo.InvariantCulture);
			break;
		case 4:
			Statement = value;
			break;
		}
	}
}
