namespace Microsoft.Office.Server.Search.Query.Throttling;

internal interface IQueryThrottlingSetting
{
	ThrottlingGateType GateType { get; }

	void Accept(QueryThrottlingSettingRuleVisitor visitor);

	string PrintSetting();
}
