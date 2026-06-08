using System.Collections.Generic;
using System.Drawing;
using System.Web.UI.WebControls;

namespace Microsoft.Office.Visio.Server.WebControls;

internal interface IVwaControl
{
	string DiagramPath { get; set; }

	string FileGuid { get; set; }

	bool AlwaysRaster { get; set; }

	int AutoRefreshInterval { get; set; }

	bool FitViewToShapes { get; set; }

	int DefaultPageShown { get; set; }

	bool ShowRefresh { get; set; }

	bool ShowOpenInVisio { get; set; }

	bool ShowPageNavigation { get; set; }

	bool ShowZoomControl { get; set; }

	bool ShowShapeInfoButton { get; set; }

	bool ShowBackground { get; set; }

	bool DisableZoom { get; set; }

	bool DisablePan { get; set; }

	bool DisableHyperlink { get; set; }

	bool DisableSelection { get; set; }

	bool OverrideViewSettings { get; set; }

	string ViewSettings { get; set; }

	string ListPath { get; set; }

	ContentDirection Direction { get; set; }

	int RequestedPageIndex { get; set; }

	string RequestedPageName { get; set; }

	string[] ShapesToHighlight { get; set; }

	string HighlightColor { get; set; }

	List<string> FilteredIdsForHighlight { get; set; }

	int Zoom { get; set; }

	Point Pan { get; set; }

	string ShapeToPan { get; set; }

	string ShapeToSelect { get; set; }

	string SelectedShapeDataFieldId { get; set; }

	string[] ShapeDataNames { get; set; }

	string DiagramStateFieldId { get; set; }

	string ShapeInfoPaneState { get; set; }

	string HyperlinkPanePosition { get; set; }

	bool DoesUserHaveLicense { get; set; }

	bool ServiceEnabled { get; set; }
}
