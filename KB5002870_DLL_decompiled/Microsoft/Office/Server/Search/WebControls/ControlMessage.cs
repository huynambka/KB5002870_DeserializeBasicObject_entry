using System;
using System.ServiceModel;
using Microsoft.Office.Server.Diagnostics;
using Microsoft.SharePoint.Client;

namespace Microsoft.Office.Server.Search.WebControls;

[ClientCallableType(Name = "ControlMessage", ServerTypeId = "{D3DFEF63-4D44-497D-B936-047135645AD7}", ValueObject = true, ClientLibraryTargets = ClientLibraryTargets.NonRESTful)]
[Serializable]
public class ControlMessage
{
	[ClientCallableProperty]
	public string serverTypeId => "{D3DFEF63-4D44-497D-B936-047135645AD7}";

	[ClientCallableProperty(SetProperty = false)]
	public string header { get; set; }

	[ClientCallableProperty(SetProperty = false)]
	public MessageLevel level { get; set; }

	[ClientCallableProperty(SetProperty = false)]
	public int code { get; set; }

	[ClientCallableProperty(SetProperty = false)]
	public string type { get; set; }

	[ClientCallableProperty(SetProperty = false)]
	public string messageDetails { get; set; }

	[ClientCallableProperty(SetProperty = false)]
	public string messageDetailsForViewers { get; set; }

	[ClientCallableProperty(SetProperty = false)]
	public string stackTrace { get; set; }

	[ClientCallableProperty(SetProperty = false)]
	public string correlationID { get; set; }

	[ClientCallableProperty(SetProperty = false)]
	public bool showInEditModeOnly { get; set; }

	[ClientCallableProperty(SetProperty = false)]
	public bool showForViewerUsers { get; set; }

	[ClientCallableProperty(SetProperty = false)]
	public bool encodeDetails { get; set; }

	internal ControlMessage()
	{
	}

	public ControlMessage(string header, MessageLevel level, int code, string type, string messageDetails, string messageDetailsForViewers, string stackTrace, string correlationID, bool showInEditModeOnly, bool showForViewerUsers, bool encodeDetails)
	{
		this.header = header;
		this.level = level;
		this.code = code;
		this.type = type;
		this.messageDetails = messageDetails;
		this.messageDetailsForViewers = messageDetailsForViewers;
		this.stackTrace = stackTrace;
		this.correlationID = correlationID;
		this.showInEditModeOnly = showInEditModeOnly;
		this.showForViewerUsers = showForViewerUsers;
		this.encodeDetails = encodeDetails;
	}

	public static ControlMessage GetFromException(Exception e)
	{
		if (e == null)
		{
			return null;
		}
		if (e is FaultException<ExceptionDetail> { Detail: not null } ex)
		{
			return new ControlMessage(null, MessageLevel.Error, -1, ex.Detail.Type, ex.Detail.Message, "", ex.Detail.StackTrace, ULS.CorrelationGetVisibleID().ToString(), showInEditModeOnly: false, showForViewerUsers: true, encodeDetails: true);
		}
		if (e is AggregateException { InnerException: not null } ex2 && !(ex2.InnerException is AggregateException))
		{
			return GetFromException(ex2.InnerException);
		}
		return new ControlMessage(null, MessageLevel.Error, -1, e.GetType().ToString(), e.Message, "", e.StackTrace, ULS.CorrelationGetVisibleID().ToString(), showInEditModeOnly: false, showForViewerUsers: true, encodeDetails: true);
	}
}
