using System;
using Microsoft.Office.Project.Server.Library;

namespace Microsoft.Office.Project.Server.BusinessLayer;

[Serializable]
internal class NotificationException : Exception
{
	private PSErrorID m_errorId;

	private bool m_abortMessage;

	public PSErrorID ErrorId => m_errorId;

	public bool AbortMessage => m_abortMessage;

	public NotificationException()
	{
		m_errorId = (PSErrorID)(-1);
	}

	public NotificationException(string strMessage)
		: base(strMessage)
	{
		m_errorId = (PSErrorID)(-1);
	}

	public NotificationException(string strMessage, Exception inner)
		: base(strMessage, inner)
	{
		m_errorId = (PSErrorID)(-1);
	}

	public NotificationException(string strMessage, PSErrorID errorId, Exception inner)
		: base(strMessage, inner)
	{
		m_errorId = errorId;
	}

	public NotificationException(string strMessage, PSErrorID errorId, bool abortMessage)
		: base(strMessage)
	{
		m_errorId = errorId;
		m_abortMessage = abortMessage;
	}

	public NotificationException(string strMessage, PSErrorID errorId)
		: base(strMessage)
	{
		m_errorId = errorId;
	}
}
