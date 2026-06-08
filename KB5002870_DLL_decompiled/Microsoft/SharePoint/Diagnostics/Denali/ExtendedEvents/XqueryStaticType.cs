using System;
using System.Globalization;

namespace Microsoft.SharePoint.Diagnostics.Denali.ExtendedEvents;

internal sealed class XqueryStaticType : SqlDenaliExtendedEvent
{
	public int LineNumber { get; set; }

	public string InferredType { get; set; }

	public string OledbMethod { get; set; }

	public override string EventName => "sqlserver.xquery_static_type";

	public override void SetData(int id, string value)
	{
		switch (id)
		{
		case 0:
			LineNumber = Convert.ToInt32(value, CultureInfo.InvariantCulture);
			break;
		case 1:
			InferredType = value;
			break;
		case 2:
			OledbMethod = value;
			break;
		}
	}
}
