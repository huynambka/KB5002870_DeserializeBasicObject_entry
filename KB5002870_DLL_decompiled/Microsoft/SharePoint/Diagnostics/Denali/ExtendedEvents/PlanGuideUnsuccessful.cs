using System;
using System.Globalization;

namespace Microsoft.SharePoint.Diagnostics.Denali.ExtendedEvents;

internal sealed class PlanGuideUnsuccessful : SqlDenaliExtendedEvent
{
	public int ObjectId { get; set; }

	public string PlanGuideName { get; set; }

	public override string EventName => "sqlserver.plan_guide_unsuccessful";

	public override void SetData(int id, string value)
	{
		switch (id)
		{
		case 0:
			ObjectId = Convert.ToInt32(value, CultureInfo.InvariantCulture);
			break;
		case 1:
			PlanGuideName = value;
			break;
		}
	}
}
