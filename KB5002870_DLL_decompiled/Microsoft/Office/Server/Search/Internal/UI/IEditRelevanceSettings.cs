using System.Web.UI.WebControls;
using Microsoft.SharePoint.Portal.WebControls;

namespace Microsoft.Office.Server.Search.Internal.UI;

internal interface IEditRelevanceSettings
{
	Literal PageTitle { get; }

	Literal PageHeader { get; }

	InputFormTextBox Level1Pages { get; }

	InputFormCustomValidator Level1PagesError { get; }

	InputFormTextBox Level2Pages { get; }

	InputFormCustomValidator Level2PagesError { get; }

	InputFormTextBox Level3Pages { get; }

	InputFormCustomValidator Level3PagesError { get; }

	InputFormTextBox DemotedSites { get; }

	InputFormCustomValidator DemotedSitesError { get; }

	InputFormCheckBox RefreshNow { get; }

	InputFormCustomValidator RefreshNowError { get; }

	InputFormLabel AnalyticsStatus { get; }
}
