using System.Globalization;

namespace Microsoft.Office.RecordsManagement.RecordsRepository;

internal class EcmDocumentRouterRuleInteger : EcmDocumentRouterRuleComparableType
{
	internal override SupportedOperators SupportedOperators => (SupportedOperators)67;

	public override bool? IsEqual(object columnValue, object specifiedValue)
	{
		return columnValue != null && specifiedValue != null && !string.IsNullOrEmpty(columnValue.ToString()) && !string.IsNullOrEmpty(specifiedValue.ToString()) && double.Parse(columnValue.ToString(), CultureInfo.InvariantCulture) == double.Parse(specifiedValue.ToString(), CultureInfo.InvariantCulture);
	}

	public override bool? GreaterThan(object columnValue, object specifiedValue)
	{
		return columnValue != null && specifiedValue != null && !string.IsNullOrEmpty(columnValue.ToString()) && !string.IsNullOrEmpty(specifiedValue.ToString()) && double.Parse(columnValue.ToString(), CultureInfo.InvariantCulture) > double.Parse(specifiedValue.ToString(), CultureInfo.InvariantCulture);
	}
}
