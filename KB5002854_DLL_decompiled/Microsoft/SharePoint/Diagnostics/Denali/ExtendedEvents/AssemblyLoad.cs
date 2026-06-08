using System;
using System.Globalization;

namespace Microsoft.SharePoint.Diagnostics.Denali.ExtendedEvents;

internal sealed class AssemblyLoad : SqlDenaliExtendedEvent
{
	public uint AssemblyId { get; set; }

	public bool Success { get; set; }

	public int Hresult { get; set; }

	public string AssemblyName { get; set; }

	public override string EventName => "sqlserver.assembly_load";

	public override void SetData(int id, string value)
	{
		switch (id)
		{
		case 0:
			AssemblyId = Convert.ToUInt32(value, CultureInfo.InvariantCulture);
			break;
		case 1:
			Success = Convert.ToBoolean(value, CultureInfo.InvariantCulture);
			break;
		case 2:
			Hresult = Convert.ToInt32(value, CultureInfo.InvariantCulture);
			break;
		case 3:
			AssemblyName = value;
			break;
		}
	}
}
