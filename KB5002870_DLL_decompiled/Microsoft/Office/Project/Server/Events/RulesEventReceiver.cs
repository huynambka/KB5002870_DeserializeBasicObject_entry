using System;
using Microsoft.Office.Project.Server.Library;

namespace Microsoft.Office.Project.Server.Events;

public abstract class RulesEventReceiver : IRulesEventReceiverRemote
{
	public virtual void OnCreating(PSContextInfo contextInfo, RulesPreCreateEventArgs e)
	{
	}

	public virtual RulesPreCreateEventArgs OnCreatingRemote(PSContextInfo contextInfo, Guid eventHandlerUid, RulesPreCreateEventArgs e)
	{
		return e;
	}

	public virtual void OnCreated(PSContextInfo contextInfo, RulesPostCreateEventArgs e)
	{
	}

	public virtual void OnCreatedRemote(PSContextInfo contextInfo, Guid eventHandlerUid, RulesPostCreateEventArgs e)
	{
	}

	public virtual void OnDeleting(PSContextInfo contextInfo, RulesPreDeleteEventArgs e)
	{
	}

	public virtual RulesPreDeleteEventArgs OnDeletingRemote(PSContextInfo contextInfo, Guid eventHandlerUid, RulesPreDeleteEventArgs e)
	{
		return e;
	}

	public virtual void OnDeleted(PSContextInfo contextInfo, RulesPostDeleteEventArgs e)
	{
	}

	public virtual void OnDeletedRemote(PSContextInfo contextInfo, Guid eventHandlerUid, RulesPostDeleteEventArgs e)
	{
	}

	public virtual void OnCopying(PSContextInfo contextInfo, RulesPreCopyEventArgs e)
	{
	}

	public virtual RulesPreCopyEventArgs OnCopyingRemote(PSContextInfo contextInfo, Guid eventHandlerUid, RulesPreCopyEventArgs e)
	{
		return e;
	}

	public virtual void OnCopied(PSContextInfo contextInfo, RulesPostCopyEventArgs e)
	{
	}

	public virtual void OnCopiedRemote(PSContextInfo contextInfo, Guid eventHandlerUid, RulesPostCopyEventArgs e)
	{
	}

	public virtual void OnProcessing(PSContextInfo contextInfo, RulesPreProcessEventArgs e)
	{
	}

	public virtual RulesPreProcessEventArgs OnProcessingRemote(PSContextInfo contextInfo, Guid eventHandlerUid, RulesPreProcessEventArgs e)
	{
		return e;
	}

	public virtual void OnProcessed(PSContextInfo contextInfo, RulesPostProcessEventArgs e)
	{
	}

	public virtual void OnProcessedRemote(PSContextInfo contextInfo, Guid eventHandlerUid, RulesPostProcessEventArgs e)
	{
	}
}
