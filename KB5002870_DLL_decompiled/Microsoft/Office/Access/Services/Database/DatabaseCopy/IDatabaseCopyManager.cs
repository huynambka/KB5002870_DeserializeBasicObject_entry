namespace Microsoft.Office.Access.Services.Database.DatabaseCopy;

internal interface IDatabaseCopyManager
{
	void Copy(IDatabaseCopyContext databaseCopyContext);

	void WaitForCopyCompleted(IDatabaseCopyContext databaseCopyContext);
}
