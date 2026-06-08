using System;
using System.Globalization;

namespace Microsoft.SharePoint.Diagnostics;

internal sealed class FailedHresult : SqlExtendedEvent
{
	public int Hresult { get; set; }

	public override string EventName => "sqlserver.failed_hresult";

	public override void SetData(int id, string value)
	{
		if (id == 0)
		{
			Hresult = Convert.ToInt32(value, CultureInfo.InvariantCulture);
		}
	}
}
