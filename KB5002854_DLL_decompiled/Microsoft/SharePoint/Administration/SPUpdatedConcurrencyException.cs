using System.Security.Permissions;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.Administration;

[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public sealed class SPUpdatedConcurrencyException : SPConcurrencyException
{
	internal string TraceMessage;

	internal SPUpdatedConcurrencyException()
		: base(SPResource.GetString("UpdatedConcurrencyException"))
	{
	}

	internal SPUpdatedConcurrencyException(SPPersistedObject obj, LastUpdateInfo previousUpdate, LastUpdateInfo currentUpdate)
		: base(SPResource.GetString("UpdatedObjectConcurrencyException", obj.ToString(), previousUpdate.User, previousUpdate.Process, previousUpdate.Machine))
	{
		TraceMessage = SPResource.GetString("UpdatedObjectConcurrencyExceptionTraceMessage", obj.ToString(), previousUpdate.ToString(), currentUpdate.ToString(), "\n");
	}
}
