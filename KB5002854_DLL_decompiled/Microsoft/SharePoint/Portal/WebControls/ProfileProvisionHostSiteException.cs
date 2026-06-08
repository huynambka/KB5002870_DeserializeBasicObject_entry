using System;
using System.Runtime.Serialization;
using System.Security.Permissions;
using System.Threading;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.Portal.WebControls;

[Serializable]
[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public class ProfileProvisionHostSiteException : ProfileProvisionException
{
	private string clientMessage = string.Empty;

	public string ClientMessage => clientMessage;

	public ProfileProvisionHostSiteException()
	{
	}

	public ProfileProvisionHostSiteException(string message)
		: base(message)
	{
		clientMessage = string.Format(Thread.CurrentThread.CurrentUICulture, "{0} {1}", new object[2]
		{
			message,
			StringResourceManager.GetString((LocStringId)15)
		});
	}

	public ProfileProvisionHostSiteException(string message, Exception inner)
		: base(message, inner)
	{
		clientMessage = string.Format(Thread.CurrentThread.CurrentUICulture, "{0} {1}", new object[2]
		{
			message,
			StringResourceManager.GetString((LocStringId)15)
		});
	}

	protected ProfileProvisionHostSiteException(SerializationInfo info, StreamingContext context)
		: base(info, context)
	{
	}

	public ProfileProvisionHostSiteException(string message, string clientMessage)
		: base(message)
	{
		this.clientMessage = clientMessage;
	}

	[SecurityPermission(SecurityAction.Demand, SerializationFormatter = true)]
	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	public override void GetObjectData(SerializationInfo info, StreamingContext context)
	{
		if (info == null)
		{
			throw new ArgumentNullException("info");
		}
		base.GetObjectData(info, context);
		info.AddValue("clientMessage", clientMessage);
	}
}
