namespace Microsoft.Office.Access.Services.Database;

internal interface ILockable
{
	void Lock();

	void Unlock();
}
