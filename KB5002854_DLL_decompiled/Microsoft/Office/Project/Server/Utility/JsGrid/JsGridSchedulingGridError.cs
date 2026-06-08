namespace Microsoft.Office.Project.Server.Utility.JsGrid;

internal class JsGridSchedulingGridError
{
	public JsGridSchedulingErrorType ErrorType => JsGridSchedulingErrorType.Grid;

	public string ErrorHeading { get; set; }

	public string ErrorMsg { get; set; }
}
