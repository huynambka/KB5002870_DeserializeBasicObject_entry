using System;
using System.Management.Automation;
using Microsoft.Office.Server.Search.Administration;
using Microsoft.SharePoint.PowerShell;

namespace Microsoft.Office.Server.Search.Cmdlet;

[Cmdlet("New", "SPEnterpriseSearchCrawlMapping", SupportsShouldProcess = true)]
internal sealed class NewSearchCrawlMapping : SPNewCmdletBase<CrawlMapping>
{
	private SearchServiceApplication searchApp;

	[Parameter(Mandatory = true, Position = 0)]
	public string Url { get; set; }

	[Parameter(Mandatory = true, ValueFromPipeline = true)]
	public SearchServiceApplicationPipeBind SearchApplication { get; set; }

	[Alias(new string[] { "t" })]
	[Parameter(Mandatory = true)]
	public string Target { get; set; }

	protected override void InternalValidate()
	{
		searchApp = ((SPCmdletPipeBind<SearchServiceApplication>)SearchApplication).Read();
	}

	protected override CrawlMapping CreateDataObject()
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		//IL_000c: Expected O, but got Unknown
		Content val = new Content(searchApp);
		return val.CrawlMappings.Create(new Uri(Url), new Uri(Target));
	}
}
