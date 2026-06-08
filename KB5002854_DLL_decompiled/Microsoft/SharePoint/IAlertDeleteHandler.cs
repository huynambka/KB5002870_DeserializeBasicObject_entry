namespace Microsoft.SharePoint;

internal interface IAlertDeleteHandler
{
	bool PreDelete(SPAlert alert, SPWeb web);
}
