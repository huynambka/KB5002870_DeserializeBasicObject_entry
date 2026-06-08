namespace Microsoft.Office.Access.Server;

internal interface IAttachedSessionObject
{
	bool CanClose();

	void SetClosePending();
}
