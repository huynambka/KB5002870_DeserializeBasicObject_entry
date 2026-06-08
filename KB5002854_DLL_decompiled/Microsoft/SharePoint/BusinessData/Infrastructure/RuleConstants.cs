namespace Microsoft.SharePoint.BusinessData.Infrastructure;

internal static class RuleConstants
{
	internal const string TypeConversionElement = "ConvertType";

	internal const string StringNormalizeElement = "NormalizeString";

	internal const string DateTimeNormalizeElement = "NormalizeDateTime";

	internal const string StringIfThenElement = "ConditionalReplace";

	internal const string StringRegexElement = "RegularExpression";

	internal const char TypeConversionCode = 'T';

	internal const char StringNormalizeCode = 'S';

	internal const char DateTimeNormalizeCode = 'D';

	internal const char StringIfThenCode = 'I';

	internal const char StringRegexCode = 'R';
}
