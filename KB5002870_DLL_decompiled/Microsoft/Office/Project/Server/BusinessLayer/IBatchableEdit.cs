namespace Microsoft.Office.Project.Server.BusinessLayer;

internal interface IBatchableEdit
{
	void BeginEdit();

	void EndEdit();
}
