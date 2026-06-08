namespace Microsoft.Office.Web.Common.Util;

public class SanitizationRuleFactory : ISanitizationRuleFactory
{
	private readonly IPiiSearcherFactory _piiSearcherFactory;

	private readonly IPiiSanitizerFactory _piiSanitizerFactory;

	public static ISanitizationRuleFactory Instance { get; } = new SanitizationRuleFactory(PiiSearcherFactory.Instance, PiiSanitizerFactory.Instance);

	public SanitizationRuleFactory(IPiiSearcherFactory piiSearcherFactory, IPiiSanitizerFactory piiSanitizerFactory)
	{
		_piiSearcherFactory = piiSearcherFactory;
		_piiSanitizerFactory = piiSanitizerFactory;
	}

	public ISanitizationRule GetSanitizationRule(PiiSearcherType type)
	{
		return new SanitizationRule(type, _piiSearcherFactory.GetPiiSeacher(type).GetMatches, _piiSanitizerFactory.GetPiiSanitizer(type));
	}
}
