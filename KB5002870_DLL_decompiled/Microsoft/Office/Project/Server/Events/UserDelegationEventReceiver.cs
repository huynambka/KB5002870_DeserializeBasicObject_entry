using Microsoft.Office.Project.Server.Library;

namespace Microsoft.Office.Project.Server.Events;

public abstract class UserDelegationEventReceiver
{
	public virtual void OnCreating(PSContextInfo contextInfo, UserDelegationCreatePreEventArgs e)
	{
	}

	public virtual void OnCreated(PSContextInfo contextInfo, UserDelegationCreatePostEventArgs e)
	{
	}

	public virtual void OnDeleting(PSContextInfo contextInfo, UserDelegationDeletePreEventArgs e)
	{
	}

	public virtual void OnDeleted(PSContextInfo contextInfo, UserDelegationDeletePostEventArgs e)
	{
	}

	public virtual void OnActivating(PSContextInfo contextInfo, UserDelegationActivatePreEventArgs e)
	{
	}

	public virtual void OnActivated(PSContextInfo contextInfo, UserDelegationActivatePostEventArgs e)
	{
	}

	public virtual void OnChanging(PSContextInfo contextInfo, UserDelegationUpdatePreEventArgs e)
	{
	}

	public virtual void OnChanged(PSContextInfo contextInfo, UserDelegationUpdatePostEventArgs e)
	{
	}

	public virtual void OnDeactivating(PSContextInfo contextInfo, UserDelegationDeactivatePreEventArgs e)
	{
	}

	public virtual void OnDeactivated(PSContextInfo contextInfo, UserDelegationDeactivatePostEventArgs e)
	{
	}
}
