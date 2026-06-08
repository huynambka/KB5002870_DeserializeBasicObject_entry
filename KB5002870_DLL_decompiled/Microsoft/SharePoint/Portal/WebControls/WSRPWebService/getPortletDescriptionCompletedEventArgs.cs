using System;
using System.ComponentModel;
using System.Security.Permissions;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.Portal.WebControls.WSRPWebService;

[HostProtection(SecurityAction.LinkDemand, SharedState = true)]
[HostProtection(SecurityAction.LinkDemand, SharedState = true)]
[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
public class getPortletDescriptionCompletedEventArgs : AsyncCompletedEventArgs
{
	private object[] results;

	public PortletDescriptionResponse Result
	{
		get
		{
			RaiseExceptionIfNecessary();
			return (PortletDescriptionResponse)results[0];
		}
	}

	internal getPortletDescriptionCompletedEventArgs(object[] results, Exception exception, bool cancelled, object userState)
		: base(exception, cancelled, userState)
	{
		this.results = results;
	}
}
