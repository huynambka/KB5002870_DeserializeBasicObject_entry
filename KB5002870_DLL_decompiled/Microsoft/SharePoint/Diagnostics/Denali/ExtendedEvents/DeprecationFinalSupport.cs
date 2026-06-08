using System;
using System.Globalization;

namespace Microsoft.SharePoint.Diagnostics.Denali.ExtendedEvents;

internal sealed class DeprecationFinalSupport : SqlDenaliExtendedEvent
{
	public uint FeatureId { get; set; }

	public string Feature { get; set; }

	public string Message { get; set; }

	public override string EventName => "sqlserver.deprecation_final_support";

	public override void SetData(int id, string value)
	{
		switch (id)
		{
		case 0:
			FeatureId = Convert.ToUInt32(value, CultureInfo.InvariantCulture);
			break;
		case 1:
			Feature = value;
			break;
		case 2:
			Message = value;
			break;
		}
	}
}
