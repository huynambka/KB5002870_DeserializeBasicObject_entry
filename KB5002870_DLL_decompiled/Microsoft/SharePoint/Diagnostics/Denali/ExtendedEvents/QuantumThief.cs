using System;
using System.Globalization;

namespace Microsoft.SharePoint.Diagnostics.Denali.ExtendedEvents;

internal sealed class QuantumThief : SqlDenaliExtendedEvent
{
	public string TaskAddress { get; set; }

	public string WorkerAddress { get; set; }

	public ulong QuantumTime { get; set; }

	public long KernelTime { get; set; }

	public long UserTime { get; set; }

	public int IdlePercentage { get; set; }

	public bool IsPaging { get; set; }

	public override string EventName => "sqlos.quantum_thief";

	public override void SetData(int id, string value)
	{
		switch (id)
		{
		case 0:
			TaskAddress = value;
			break;
		case 1:
			WorkerAddress = value;
			break;
		case 2:
			QuantumTime = Convert.ToUInt64(value, CultureInfo.InvariantCulture);
			break;
		case 3:
			KernelTime = Convert.ToInt64(value, CultureInfo.InvariantCulture);
			break;
		case 4:
			UserTime = Convert.ToInt64(value, CultureInfo.InvariantCulture);
			break;
		case 5:
			IdlePercentage = Convert.ToInt32(value, CultureInfo.InvariantCulture);
			break;
		case 6:
			IsPaging = Convert.ToBoolean(value, CultureInfo.InvariantCulture);
			break;
		}
	}
}
