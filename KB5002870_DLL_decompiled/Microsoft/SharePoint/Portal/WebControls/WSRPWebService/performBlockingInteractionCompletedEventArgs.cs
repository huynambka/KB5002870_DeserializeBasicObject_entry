using System;
using System.ComponentModel;
using System.Security.Permissions;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.Portal.WebControls.WSRPWebService;

[HostProtection(SecurityAction.LinkDemand, SharedState = true)]
[HostProtection(SecurityAction.LinkDemand, SharedState = true)]
[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
public class performBlockingInteractionCompletedEventArgs : AsyncCompletedEventArgs
{
	private object[] results;

	public BlockingInteractionResponse Result
	{
		get
		{
			RaiseExceptionIfNecessary();
			return (BlockingInteractionResponse)results[0];
		}
	}

	internal performBlockingInteractionCompletedEventArgs(object[] results, Exception exception, bool cancelled, object userState)
		: base(exception, cancelled, userState)
	{
		this.results = results;
	}
}
