using System;
using System.Runtime.Serialization;
using System.ServiceModel;

namespace Microsoft.Office.Project.Server.Interfaces;

[DataContract(Namespace = "http://Microsoft.Office.Project.Interfaces/")]
public class ServerFault
{
	private string message = string.Empty;

	private string stackTrace = string.Empty;

	private string targetSite;

	private string source = string.Empty;

	[DataMember]
	public string TargetSite
	{
		get
		{
			return targetSite;
		}
		set
		{
			targetSite = value;
		}
	}

	[DataMember]
	public string Source
	{
		get
		{
			return source;
		}
		set
		{
			source = value;
		}
	}

	[DataMember]
	public string Message
	{
		get
		{
			return message;
		}
		set
		{
			message = value;
		}
	}

	[DataMember]
	public string StackTrace
	{
		get
		{
			return stackTrace;
		}
		set
		{
			stackTrace = value;
		}
	}

	[DataMember]
	public string Actor { get; set; }

	[DataMember]
	public int LastError { get; set; }

	public ServerFault()
	{
	}

	public ServerFault(Exception serverSideException)
	{
		if (serverSideException != null)
		{
			message = serverSideException.Message;
			stackTrace = serverSideException.StackTrace;
			if (null != serverSideException.TargetSite)
			{
				targetSite = serverSideException.TargetSite.ToString();
			}
			source = serverSideException.Source;
			OperationContext current = OperationContext.Current;
			if (current != null)
			{
				Actor = current.RequestContext.RequestMessage.Headers.Action;
			}
		}
	}
}
