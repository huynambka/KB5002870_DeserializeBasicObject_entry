using System.Web;
using System.Web.UI.HtmlControls;
using System.Web.UI.WebControls;
using Microsoft.Office.Server.Search.Administration;

namespace Microsoft.Office.Server.Search.Internal.UI;

internal interface IQuerySuggestionImport
{
	HtmlInputFile ImportFile { get; }

	CustomValidator QuerySuggestionImportFileValidator { get; }

	Literal PageHeader { get; }

	Literal PageTitle { get; }

	Literal ImportFileLabel { get; }

	HttpRequest Request { get; }

	Button BtnOk { get; }

	Button BtnCancel { get; }

	string PageLevelParam { get; }

	SearchObjectLevel PageLevel { get; }

	string FormatPageUrl(string url);
}
