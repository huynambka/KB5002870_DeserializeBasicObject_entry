using System.Web.UI.WebControls;

namespace Microsoft.SharePoint.WebPartPages;

internal interface IChromeSettings
{
	string TitleUrl { get; }

	string TitleIconImageUrl { get; }

	string HelpUrl { get; }

	Unit Width { get; }

	Unit Height { get; }
}
