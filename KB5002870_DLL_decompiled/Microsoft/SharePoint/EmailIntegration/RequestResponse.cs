using System;
using System.Security.Permissions;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.EmailIntegration;

[Serializable]
[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public sealed class RequestResponse
{
	private int RequestID;

	private string CommentText;

	private RequestStatus Status;

	private string _Alias;

	public int JobID
	{
		get
		{
			return RequestID;
		}
		set
		{
			RequestID = value;
		}
	}

	public string Comment
	{
		get
		{
			return CommentText;
		}
		set
		{
			CommentText = value;
		}
	}

	public RequestStatus JobStatus
	{
		get
		{
			return Status;
		}
		set
		{
			Status = value;
		}
	}

	public string Alias
	{
		get
		{
			return _Alias;
		}
		set
		{
			_Alias = value;
		}
	}

	public RequestResponse()
	{
		JobID = 0;
		Comment = null;
		JobStatus = RequestStatus.InternalError;
		_Alias = string.Empty;
	}

	public RequestResponse(int Id, string ModComment, RequestStatus CurrentStatus, string Alias)
	{
		JobID = Id;
		Comment = ModComment;
		JobStatus = CurrentStatus;
		_Alias = Alias;
	}
}
