using System;

namespace Microsoft.Office.Project.Server.Events;

[Serializable]
public class NotificationsPostSendEventArgs : PostEventArgs
{
	private string _xmlBody;

	private string _subjectLine;

	public string xmlBody => _xmlBody;

	public string SubjectLine => _subjectLine;

	protected NotificationsPostSendEventArgs()
	{
	}

	public NotificationsPostSendEventArgs(string xmlBody, string subjLine)
	{
		_xmlBody = xmlBody;
		_subjectLine = subjLine;
	}
}
