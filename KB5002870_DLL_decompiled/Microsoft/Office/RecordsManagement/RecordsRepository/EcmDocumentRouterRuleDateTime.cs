using System;
using System.Globalization;

namespace Microsoft.Office.RecordsManagement.RecordsRepository;

internal class EcmDocumentRouterRuleDateTime : EcmDocumentRouterRuleComparableType
{
	internal override SupportedOperators SupportedOperators => (SupportedOperators)67;

	public override bool? IsEqual(object columnValue, object specifiedValue)
	{
		DateTime? comparableDateTime = GetComparableDateTime(specifiedValue);
		DateTime? comparableDateTime2 = GetComparableDateTime(columnValue);
		if (!comparableDateTime.HasValue || !comparableDateTime2.HasValue || !comparableDateTime.HasValue || !comparableDateTime2.HasValue)
		{
			return false;
		}
		return comparableDateTime.Value.Date.CompareTo(comparableDateTime2.Value.Date) == 0;
	}

	public override bool? GreaterThan(object columnValue, object specifiedValue)
	{
		DateTime? comparableDateTime = GetComparableDateTime(specifiedValue);
		DateTime? comparableDateTime2 = GetComparableDateTime(columnValue);
		if (!comparableDateTime.HasValue || !comparableDateTime2.HasValue || !comparableDateTime.HasValue || !comparableDateTime2.HasValue)
		{
			return false;
		}
		return comparableDateTime2.Value.CompareTo(comparableDateTime.Value) > 0;
	}

	private static DateTime? GetComparableDateTime(object ruleEvaluatorObject)
	{
		if (ruleEvaluatorObject == null)
		{
			return null;
		}
		if (ruleEvaluatorObject.GetType() == typeof(DateTime))
		{
			return (DateTime)ruleEvaluatorObject;
		}
		string text = ruleEvaluatorObject.ToString();
		if (!string.IsNullOrEmpty(text) && DateTime.TryParse(text, DateTimeFormatInfo.InvariantInfo, DateTimeStyles.AdjustToUniversal | DateTimeStyles.AssumeUniversal, out var result))
		{
			return result;
		}
		return null;
	}
}
