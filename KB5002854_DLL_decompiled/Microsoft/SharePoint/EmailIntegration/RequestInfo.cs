using System;
using System.Security.Permissions;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.EmailIntegration;

[Serializable]
[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public sealed class RequestInfo
{
	private string mstrRequestingUserEmail;

	private string mstrJustification;

	private Guid mRequestId;

	public string RequestorEmail
	{
		get
		{
			return mstrRequestingUserEmail;
		}
		set
		{
			mstrRequestingUserEmail = value;
		}
	}

	public string Justification
	{
		get
		{
			return mstrJustification;
		}
		set
		{
			mstrJustification = value;
		}
	}

	public Guid RequestId
	{
		get
		{
			return mRequestId;
		}
		set
		{
			mRequestId = value;
		}
	}

	public RequestInfo()
	{
	}

	public RequestInfo(string RequestorEmail, string BJustification, Guid Id)
	{
		this.RequestorEmail = RequestorEmail;
		Justification = BJustification;
		RequestId = Id;
	}
}
