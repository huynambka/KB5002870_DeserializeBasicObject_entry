using Microsoft.Office.Server.Search.Administration;

namespace Microsoft.Search.Administration.CommandLine;

internal class CrawlRuleParameter : Parameter
{
	internal CrawlRuleParameter()
		: base("rulepath", new Field(null, required: true), new CrawlRuleValidator())
	{
	}

	internal void SetSearchApplication(SearchServiceApplication searchApp)
	{
		((CrawlRuleValidator)base.Validator).SetSearchApplication(searchApp);
	}
}
