namespace Microsoft.Office.Server.Search.Administration;

internal sealed class ErrorInfo
{
	public static int DeletedByGathererErrorID = 2;

	public readonly int ID;

	public readonly int HR;

	public readonly int Level;

	public readonly string Message;

	public readonly bool MarkDelete;

	public ErrorInfo(int id, string message, int hr, int level, bool markDelete)
	{
		ID = id;
		HR = hr;
		Level = level;
		Message = message ?? string.Empty;
		MarkDelete = markDelete;
	}
}
