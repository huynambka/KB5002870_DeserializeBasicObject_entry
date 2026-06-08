using System;
using System.Globalization;

namespace Microsoft.SharePoint.Diagnostics.Denali.ExtendedEvents;

internal sealed class MemoryUtilizationEffectCallbackExecuted : SqlDenaliExtendedEvent
{
	public SqlosEventOpcode Opcode { get; set; }

	public ulong WorkingSet { get; set; }

	public ulong Commited { get; set; }

	public uint Utilization { get; set; }

	public SqlosEffectType Effect { get; set; }

	public uint EffectDuration { get; set; }

	public byte EffectState { get; set; }

	public bool EffectReversedIndicator { get; set; }

	public override string EventName => "sqlos.memory_utilization_effect_callback_executed";

	public override void SetData(int id, string value)
	{
		switch (id)
		{
		case 0:
			Opcode = (SqlosEventOpcode)Convert.ToInt32(value, CultureInfo.InvariantCulture);
			break;
		case 1:
			WorkingSet = Convert.ToUInt64(value, CultureInfo.InvariantCulture);
			break;
		case 2:
			Commited = Convert.ToUInt64(value, CultureInfo.InvariantCulture);
			break;
		case 3:
			Utilization = Convert.ToUInt32(value, CultureInfo.InvariantCulture);
			break;
		case 4:
			Effect = (SqlosEffectType)Convert.ToInt32(value, CultureInfo.InvariantCulture);
			break;
		case 5:
			EffectDuration = Convert.ToUInt32(value, CultureInfo.InvariantCulture);
			break;
		case 6:
			EffectState = Convert.ToByte(value, CultureInfo.InvariantCulture);
			break;
		case 7:
			EffectReversedIndicator = Convert.ToBoolean(value, CultureInfo.InvariantCulture);
			break;
		}
	}
}
