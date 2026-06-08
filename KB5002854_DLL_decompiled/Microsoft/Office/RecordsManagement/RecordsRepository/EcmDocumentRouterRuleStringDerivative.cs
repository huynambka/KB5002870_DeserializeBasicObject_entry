using System.Globalization;

namespace Microsoft.Office.RecordsManagement.RecordsRepository;

internal class EcmDocumentRouterRuleStringDerivative : EcmDocumentRouterRuleComparableType
{
	internal override SupportedOperators SupportedOperators => (SupportedOperators)65;

	private static string CorrectValue(object s)
	{
		if (s != null)
		{
			return s.ToString().ToLower(CultureInfo.CurrentCulture);
		}
		return string.Empty;
	}

	public override bool? IsEqual(object columnValue, object specifiedValue)
	{
		return AreEqualStrings(columnValue, specifiedValue);
	}

	internal static bool AreEqualStrings(object a, object b)
	{
		return CorrectValue(a) == CorrectValue(b);
	}
}
