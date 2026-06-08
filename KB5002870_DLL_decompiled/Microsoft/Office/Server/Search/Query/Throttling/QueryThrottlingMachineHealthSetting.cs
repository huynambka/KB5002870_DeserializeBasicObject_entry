namespace Microsoft.Office.Server.Search.Query.Throttling;

internal class QueryThrottlingMachineHealthSetting : QueryThrottlingSetting
{
	internal int ThresholdValue { get; private set; }

	internal QueryThrottlingMachineHealthSetting(ThrottlingGateType gateType, int thresholdValue)
		: base(gateType)
	{
		ThresholdValue = thresholdValue;
	}

	public override void Accept(QueryThrottlingSettingRuleVisitor visitor)
	{
		visitor.Visit(this);
	}

	public override string PrintSetting()
	{
		return $"Setting for \"{base.GateType.ToString()}\": Threshold={ThresholdValue}";
	}
}
