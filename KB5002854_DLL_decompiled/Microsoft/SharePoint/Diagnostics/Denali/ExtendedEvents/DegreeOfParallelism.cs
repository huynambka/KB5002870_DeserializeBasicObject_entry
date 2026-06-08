using System;
using System.Globalization;

namespace Microsoft.SharePoint.Diagnostics.Denali.ExtendedEvents;

internal sealed class DegreeOfParallelism : SqlDenaliExtendedEvent
{
	public uint Dop { get; set; }

	public SqlserverDopStatementType StatementType { get; set; }

	public uint WorkspaceMemoryGrantKb { get; set; }

	public override string EventName => "sqlserver.degree_of_parallelism";

	public override void SetData(int id, string value)
	{
		switch (id)
		{
		case 0:
			Dop = Convert.ToUInt32(value, CultureInfo.InvariantCulture);
			break;
		case 1:
			StatementType = (SqlserverDopStatementType)Convert.ToInt32(value, CultureInfo.InvariantCulture);
			break;
		case 2:
			WorkspaceMemoryGrantKb = Convert.ToUInt32(value, CultureInfo.InvariantCulture);
			break;
		}
	}
}
