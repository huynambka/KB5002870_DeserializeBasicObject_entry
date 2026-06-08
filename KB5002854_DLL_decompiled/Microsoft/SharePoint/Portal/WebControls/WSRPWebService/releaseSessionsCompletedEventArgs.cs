using System;
using System.ComponentModel;
using System.Security.Permissions;
using System.Xml;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.Portal.WebControls.WSRPWebService;

[HostProtection(SecurityAction.LinkDemand, SharedState = true)]
[HostProtection(SecurityAction.LinkDemand, SharedState = true)]
[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
public class releaseSessionsCompletedEventArgs : AsyncCompletedEventArgs
{
	private object[] results;

	public XmlElement[] Result
	{
		get
		{
			RaiseExceptionIfNecessary();
			return (XmlElement[])results[0];
		}
	}

	internal releaseSessionsCompletedEventArgs(object[] results, Exception exception, bool cancelled, object userState)
		: base(exception, cancelled, userState)
	{
		this.results = results;
	}
}
