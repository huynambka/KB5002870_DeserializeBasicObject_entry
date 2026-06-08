using System;
using System.Globalization;

namespace Microsoft.SharePoint.Diagnostics.Denali.ExtendedEvents;

internal sealed class DatabaseUncontainedUsage : SqlDenaliExtendedEvent
{
	public int MajorId { get; set; }

	public int StatementLineNumber { get; set; }

	public int StatementOffsetBegin { get; set; }

	public string DatabaseName { get; set; }

	public string StatementType { get; set; }

	public string StatementInfo { get; set; }

	public string FeatureName { get; set; }

	public string FeatureTypeName { get; set; }

	public override string EventName => "sqlserver.database_uncontained_usage";

	public override void SetData(int id, string value)
	{
		switch (id)
		{
		case 0:
			MajorId = Convert.ToInt32(value, CultureInfo.InvariantCulture);
			break;
		case 1:
			StatementLineNumber = Convert.ToInt32(value, CultureInfo.InvariantCulture);
			break;
		case 2:
			StatementOffsetBegin = Convert.ToInt32(value, CultureInfo.InvariantCulture);
			break;
		case 3:
			DatabaseName = value;
			break;
		case 4:
			StatementType = value;
			break;
		case 5:
			StatementInfo = value;
			break;
		case 6:
			FeatureName = value;
			break;
		case 7:
			FeatureTypeName = value;
			break;
		}
	}
}
