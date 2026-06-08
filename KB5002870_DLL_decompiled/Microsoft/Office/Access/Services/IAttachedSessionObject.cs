namespace Microsoft.Office.Access.Services;

internal interface IAttachedSessionObject
{
	bool CanClose();

	void SetClosePending();

	long ComputeUsedMemory();
}
