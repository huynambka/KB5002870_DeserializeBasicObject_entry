using System.Web.UI.WebControls;
using Microsoft.SharePoint.WebControls;

namespace Microsoft.Office.Server.Search.Internal.UI;

internal interface IQuerySuggestionsSettings
{
	InputFormCheckBox CheckBoxQuerySuggest { get; }

	DropDownList Language { get; }

	HyperLink ImportAlwaysSuggestPhrases { get; }

	HyperLink ExportAlwaysSuggestPhrases { get; }

	HyperLink ImportBlockListPhrases { get; }

	HyperLink ExportBlockListPhrases { get; }

	Button BtnSave { get; }

	Button BtnCancel { get; }

	string PageLevelParam { get; }

	string FormatPageUrl(string urlPath, string urlParameters);
}
