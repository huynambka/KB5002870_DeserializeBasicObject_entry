namespace Microsoft.Office.Project.Server.Utility.JsGrid;

internal class JsGridSchedulingCellError
{
	public JsGridSchedulingErrorType ErrorType => JsGridSchedulingErrorType.Cell;

	public object RecordKey { get; set; }

	public string FieldKey { get; set; }

	public string InvalidValue { get; set; }

	public int VersionNumber { get; set; }
}
