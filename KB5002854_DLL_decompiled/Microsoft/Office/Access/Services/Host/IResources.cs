namespace Microsoft.Office.Access.Services.Host;

internal interface IResources
{
	string MicrosoftAjaxJs { get; }

	string JsGrid { get; }

	string RteJs { get; }

	string RteCss { get; }

	string JsGridRes { get; }

	string SpRes { get; }

	string GridScriptUrl { get; }

	string GridResourceUrl { get; }

	string RteScriptUrl { get; }

	string RteCssUrl { get; }

	string ImageClusterUrl { get; }

	string DefaultResourceFile { get; }

	string GetResourceUrl(string resourceName, bool localizable);
}
