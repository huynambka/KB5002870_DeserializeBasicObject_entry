namespace Microsoft.Office.Project.Server.Schema;

public abstract class FieldTracker
{
	public abstract bool CheckForField(string tableName, string columnName);
}
