using System;
using System.Globalization;

namespace Microsoft.Office.Project.Server.Events;

[Serializable]
public class ReportingPostUserViewChangedEventArgs : PostEventArgs
{
	private string m_userViewName;

	private bool m_viewWasTruncated;

	public string UserViewName => m_userViewName;

	public bool ViewWasTruncated => m_viewWasTruncated;

	protected ReportingPostUserViewChangedEventArgs()
	{
	}

	public ReportingPostUserViewChangedEventArgs(string userViewName, bool viewWasTruncated)
	{
		m_userViewName = userViewName;
		m_viewWasTruncated = viewWasTruncated;
	}

	public override string ToString()
	{
		return string.Format(CultureInfo.InvariantCulture, "User View Name: '{0}'. Truncated = {1}.", new object[2] { m_userViewName, m_viewWasTruncated });
	}
}
