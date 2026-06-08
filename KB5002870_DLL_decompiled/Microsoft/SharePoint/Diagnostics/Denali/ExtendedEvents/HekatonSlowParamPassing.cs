using System;
using System.Globalization;

namespace Microsoft.SharePoint.Diagnostics.Denali.ExtendedEvents;

internal sealed class HekatonSlowParamPassing : SqlDenaliExtendedEvent
{
	public uint DatabaseId { get; set; }

	public uint ObjectId { get; set; }

	public SqlserverHekatonSlowParamPassReason Reason { get; set; }

	public uint ParameterIndex { get; set; }

	public string ParameterName { get; set; }

	public override string EventName => "sqlserver.hekaton_slow_param_passing";

	public override void SetData(int id, string value)
	{
		switch (id)
		{
		case 0:
			DatabaseId = Convert.ToUInt32(value, CultureInfo.InvariantCulture);
			break;
		case 1:
			ObjectId = Convert.ToUInt32(value, CultureInfo.InvariantCulture);
			break;
		case 2:
			Reason = (SqlserverHekatonSlowParamPassReason)Convert.ToInt32(value, CultureInfo.InvariantCulture);
			break;
		case 3:
			ParameterIndex = Convert.ToUInt32(value, CultureInfo.InvariantCulture);
			break;
		case 4:
			ParameterName = value;
			break;
		}
	}
}
