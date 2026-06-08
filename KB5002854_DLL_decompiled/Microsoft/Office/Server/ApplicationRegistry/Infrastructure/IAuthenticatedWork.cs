namespace Microsoft.Office.Server.ApplicationRegistry.Infrastructure;

internal interface IAuthenticatedWork
{
	object Execute(object[] args);
}
