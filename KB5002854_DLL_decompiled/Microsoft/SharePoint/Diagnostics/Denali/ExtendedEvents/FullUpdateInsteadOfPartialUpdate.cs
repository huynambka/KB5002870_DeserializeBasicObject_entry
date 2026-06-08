using System;
using System.Globalization;

namespace Microsoft.SharePoint.Diagnostics.Denali.ExtendedEvents;

internal sealed class FullUpdateInsteadOfPartialUpdate : SqlDenaliExtendedEvent
{
	public bool CompileTime { get; set; }

	public override string EventName => "sqlserver.full_update_instead_of_partial_update";

	public override void SetData(int id, string value)
	{
		if (id == 0)
		{
			CompileTime = Convert.ToBoolean(value, CultureInfo.InvariantCulture);
		}
	}
}
