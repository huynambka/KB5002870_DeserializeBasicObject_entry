using Microsoft.Office.Server.Diagnostics;

namespace Microsoft.Office.RecordsManagement.RecordsRepository;

internal class EcmDocumentRouterRuleBool : EcmDocumentRouterRuleComparableType
{
	internal override SupportedOperators SupportedOperators => SupportedOperators.IsEqual;

	public override bool? IsEqual(object columnValue, object specifiedValue)
	{
		bool? comparableBooleanValue = GetComparableBooleanValue(specifiedValue);
		bool? comparableBooleanValue2 = GetComparableBooleanValue(columnValue);
		if (!comparableBooleanValue.HasValue || !comparableBooleanValue2.HasValue || !comparableBooleanValue.HasValue || !comparableBooleanValue2.HasValue)
		{
			ULS.SendTraceTag(1668967993u, ULSCat.msoulscat_DLC_Routing, ULSTraceLevel.Unexpected, "Routing Engine: Boolean Equal comparator got null input values");
			return false;
		}
		return comparableBooleanValue.Value == comparableBooleanValue2.Value;
	}

	private static bool? GetComparableBooleanValue(object ruleEvalValue)
	{
		if (ruleEvalValue == null)
		{
			return null;
		}
		if (ruleEvalValue.GetType() == typeof(bool))
		{
			return (bool)ruleEvalValue;
		}
		string value = ruleEvalValue.ToString();
		if (!string.IsNullOrEmpty(value) && bool.TryParse(value, out var result))
		{
			return result;
		}
		return null;
	}
}
