using System;

namespace Microsoft.Office.RecordsManagement.RecordsRepository;

internal class EcmDocumentRouterRuleString : EcmDocumentRouterRuleStringDerivative
{
	internal override SupportedOperators SupportedOperators => (SupportedOperators)95;

	private static string CorrectValue(object s)
	{
		if (s != null)
		{
			return s.ToString().ToUpperInvariant();
		}
		return string.Empty;
	}

	public override bool? GreaterThan(object columnValue, object specifiedValue)
	{
		return string.Compare(CorrectValue(columnValue), CorrectValue(specifiedValue), StringComparison.Ordinal) > 0;
	}

	public override bool? BeginsWith(object columnValue, object specifiedValue)
	{
		return CorrectValue(columnValue).StartsWith(CorrectValue(specifiedValue), StringComparison.Ordinal);
	}

	public override bool? EndsWith(object columnValue, object specifiedValue)
	{
		return CorrectValue(columnValue).EndsWith(CorrectValue(specifiedValue), StringComparison.Ordinal);
	}

	public override bool? Contains(object columnValue, object specifiedValue)
	{
		return CorrectValue(columnValue).Contains(CorrectValue(specifiedValue));
	}
}
