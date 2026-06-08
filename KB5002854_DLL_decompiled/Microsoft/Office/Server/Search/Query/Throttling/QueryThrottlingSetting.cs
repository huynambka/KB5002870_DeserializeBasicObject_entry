namespace Microsoft.Office.Server.Search.Query.Throttling;

internal abstract class QueryThrottlingSetting : IQueryThrottlingSetting
{
	public ThrottlingGateType GateType { get; private set; }

	internal QueryThrottlingSetting(ThrottlingGateType gateType)
	{
		GateType = gateType;
	}

	public abstract void Accept(QueryThrottlingSettingRuleVisitor visitor);

	public abstract string PrintSetting();
}
