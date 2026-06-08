using System;

namespace Microsoft.Office.Server.Search.Internal.Protocols.SharePoint2006;

internal class DatabaseWithTime
{
	private string m_csContentDatabaseID;

	private DateTime m_dtCreateTime;

	public string ContentDatabaseID => m_csContentDatabaseID;

	public DateTime CreateTime => m_dtCreateTime;

	public DatabaseWithTime(string cssContentDatabaseID)
	{
		m_csContentDatabaseID = cssContentDatabaseID;
		m_dtCreateTime = DateTime.UtcNow;
	}
}
