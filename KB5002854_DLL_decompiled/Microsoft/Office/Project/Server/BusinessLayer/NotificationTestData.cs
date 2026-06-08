namespace Microsoft.Office.Project.Server.BusinessLayer;

internal class NotificationTestData
{
	private int m_emailLanguageId;

	private int m_emailMode;

	private bool m_isInDumpMode;

	private bool m_isSettingQTMode;

	internal int EmailLanguageId => m_emailLanguageId;

	internal int EmailMode => m_emailMode;

	internal bool IsInDumpMode => m_isInDumpMode;

	internal bool IsSettingQTMode => m_isSettingQTMode;

	internal NotificationTestData(int emailLanguageId, int emailMode, bool isInDumpMode, bool isSettingQTMode)
	{
		m_emailLanguageId = emailLanguageId;
		m_emailMode = emailMode;
		m_isInDumpMode = isInDumpMode;
		m_isSettingQTMode = isSettingQTMode;
	}
}
