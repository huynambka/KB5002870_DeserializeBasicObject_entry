using System;
using System.ComponentModel;
using System.Security.Permissions;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.Portal.WebControls.WSRPWebService;

[HostProtection(SecurityAction.LinkDemand, SharedState = true)]
[HostProtection(SecurityAction.LinkDemand, SharedState = true)]
[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
public class registerCompletedEventArgs : AsyncCompletedEventArgs
{
	private object[] results;

	public RegistrationContext Result
	{
		get
		{
			RaiseExceptionIfNecessary();
			return (RegistrationContext)results[0];
		}
	}

	internal registerCompletedEventArgs(object[] results, Exception exception, bool cancelled, object userState)
		: base(exception, cancelled, userState)
	{
		this.results = results;
	}
}
