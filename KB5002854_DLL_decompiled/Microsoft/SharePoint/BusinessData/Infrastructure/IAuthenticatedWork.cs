namespace Microsoft.SharePoint.BusinessData.Infrastructure;

internal interface IAuthenticatedWork
{
	object Execute(object[] args);
}
