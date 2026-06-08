using Microsoft.SharePoint.Client;

namespace Microsoft.SharePoint.Utilities.WebTemplateExtensions;

[ClientCallableType(Name = "SiteScriptActionResult", ServerTypeId = "{fc273c76-9a34-4ad6-bffe-cf349c49ac9d}", ClientLibraryTargets = ClientLibraryTargets.RESTful, ValueObject = true, IsBeta = true)]
internal class SiteScriptActionResult
{
	[ClientCallable]
	internal string Title { get; set; }

	[ClientCallable]
	internal string OutcomeText { get; set; }

	[ClientCallable]
	internal SiteScriptActionOutcome Outcome { get; set; }

	internal SiteScriptActionResult()
	{
	}

	internal SiteScriptActionResult(string title, string outcomeText, SiteScriptActionOutcome outcome)
	{
		Title = title;
		OutcomeText = outcomeText;
		Outcome = outcome;
	}
}
