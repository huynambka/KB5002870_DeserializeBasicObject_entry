using System;
using Microsoft.Office.Project.Server.Library;

namespace Microsoft.Office.Project.Server.Events;

public abstract class WssInteropEventReceiver : IWssInteropEventReceiverRemote
{
	public virtual void OnWssWorkspaceCreating(PSContextInfo contextInfo, WssWorkspaceCreatingEventArgs e)
	{
	}

	public virtual WssWorkspaceCreatingEventArgs OnWssWorkspaceCreatingRemote(PSContextInfo contextInfo, Guid eventHandlerUid, WssWorkspaceCreatingEventArgs e)
	{
		return e;
	}

	public virtual void OnWssWorkspaceCreated(PSContextInfo contextInfo, WssWorkspaceCreatedEventArgs e)
	{
	}

	public virtual void OnWssWorkspaceCreatedRemote(PSContextInfo contextInfo, Guid eventHandlerUid, WssWorkspaceCreatedEventArgs e)
	{
	}
}
