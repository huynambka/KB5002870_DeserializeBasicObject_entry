using System;
using Microsoft.Office.Project.Server.Library;

namespace Microsoft.Office.Project.Server.BusinessLayer.QueueMsg;

[Serializable]
internal class ReportOlapDatabaseSettingsSyncMessageEx2 : ReportingBaseMessage
{
	private Guid m_olapDatabaseUid;

	private bool m_IsInactiveTasksEnabled;

	private Guid m_CorrelationID;

	public bool IsInactiveTasksEnabled => m_IsInactiveTasksEnabled;

	public Guid OlapDatabaseUid => m_olapDatabaseUid;

	public Guid CorrelationID => m_CorrelationID;

	public ReportOlapDatabaseSettingsSyncMessageEx2(Guid olapDatabaseUid, bool IsInactiveTasksEnabled, bool isPartOfRefresh)
		: base(MessageAreaType.Epm, Guid.Empty, isPartOfRefresh)
	{
		m_olapDatabaseUid = olapDatabaseUid;
		m_IsInactiveTasksEnabled = IsInactiveTasksEnabled;
		m_CorrelationID = PSUtility.NewSequentialUid();
	}

	public override string ToString()
	{
		return string.Concat("OlapSettings for database='", OlapDatabaseUid, "'");
	}
}
