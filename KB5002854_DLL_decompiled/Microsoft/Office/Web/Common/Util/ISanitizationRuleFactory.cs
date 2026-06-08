namespace Microsoft.Office.Web.Common.Util;

public interface ISanitizationRuleFactory
{
	ISanitizationRule GetSanitizationRule(PiiSearcherType type);
}
