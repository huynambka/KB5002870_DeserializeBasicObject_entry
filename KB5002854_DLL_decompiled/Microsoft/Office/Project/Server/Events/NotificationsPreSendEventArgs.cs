using System;

namespace Microsoft.Office.Project.Server.Events;

[Serializable]
public class NotificationsPreSendEventArgs : PreEventArgs
{
	private string _xmlBody;

	private string _subjectLine;

	public string xmlBody => _xmlBody;

	public string SubjectLine => _subjectLine;

	protected NotificationsPreSendEventArgs()
	{
	}

	public NotificationsPreSendEventArgs(string xmlBody, string subjLine)
	{
		_xmlBody = xmlBody;
		_subjectLine = subjLine;
	}
}
