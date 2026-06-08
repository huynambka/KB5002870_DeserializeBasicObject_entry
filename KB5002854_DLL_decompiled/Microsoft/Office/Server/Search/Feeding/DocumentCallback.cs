using System;
using System.Collections.Generic;
using Microsoft.Ceres.ContentEngine.Services.SubmissionService;

namespace Microsoft.Office.Server.Search.Feeding;

internal class DocumentCallback : EventArgs
{
	public bool Success { get; private set; }

	public string DocumentID { get; private set; }

	public bool IsTransientError { get; private set; }

	public uint ErrorID { get; private set; }

	public string HostName { get; private set; }

	public string NodeName { get; private set; }

	public IList<Message> Messages { get; private set; }

	internal DocumentCallback(string docID, bool success, bool transient, Message message, uint errorID, string hostName, string nodeName)
	{
		Success = success;
		DocumentID = docID;
		IsTransientError = transient;
		Messages = new List<Message> { message };
		ErrorID = errorID;
		HostName = hostName;
		NodeName = nodeName;
	}

	internal DocumentCallback(string docID, bool success, bool transient, IList<Message> messages, uint errorID, string hostName, string nodeName)
	{
		Success = success;
		DocumentID = docID;
		IsTransientError = transient;
		Messages = messages;
		ErrorID = errorID;
		HostName = hostName;
		NodeName = nodeName;
	}
}
