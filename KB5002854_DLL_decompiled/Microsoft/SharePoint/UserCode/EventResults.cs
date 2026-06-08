using System;
using System.Collections;

namespace Microsoft.SharePoint.UserCode;

[Serializable]
internal class EventResults
{
	private SPEventReceiverStatus status;

	private Hashtable changedProperties;

	private string errorMessage;

	private string redirectUrl;

	public SPEventReceiverStatus Status
	{
		get
		{
			return status;
		}
		set
		{
			status = value;
		}
	}

	public Hashtable ChangedProperties
	{
		get
		{
			return changedProperties;
		}
		set
		{
			changedProperties = value;
		}
	}

	public string ErrorMessage
	{
		get
		{
			return errorMessage;
		}
		set
		{
			errorMessage = value;
		}
	}

	public string RedirectUrl
	{
		get
		{
			return redirectUrl;
		}
		set
		{
			redirectUrl = value;
		}
	}

	public EventResults(SPEventReceiverStatus status)
		: this(status, null)
	{
	}

	public EventResults(SPEventReceiverStatus status, Hashtable changedProperties)
	{
		this.status = status;
		this.changedProperties = changedProperties;
	}
}
