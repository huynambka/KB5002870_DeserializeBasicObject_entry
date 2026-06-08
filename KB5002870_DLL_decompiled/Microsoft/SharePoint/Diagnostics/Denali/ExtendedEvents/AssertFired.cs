using System;
using System.Globalization;

namespace Microsoft.SharePoint.Diagnostics.Denali.ExtendedEvents;

internal sealed class AssertFired : SqlDenaliExtendedEvent
{
	public SqlosAssertType AssertType { get; set; }

	public uint LineNumber { get; set; }

	public string Expression { get; set; }

	public string FilePath { get; set; }

	public string Description { get; set; }

	public override string EventName => "sqlos.assert_fired";

	public override void SetData(int id, string value)
	{
		switch (id)
		{
		case 0:
			AssertType = (SqlosAssertType)Convert.ToInt32(value, CultureInfo.InvariantCulture);
			break;
		case 1:
			LineNumber = Convert.ToUInt32(value, CultureInfo.InvariantCulture);
			break;
		case 2:
			Expression = value;
			break;
		case 3:
			FilePath = value;
			break;
		case 4:
			Description = value;
			break;
		}
	}
}
