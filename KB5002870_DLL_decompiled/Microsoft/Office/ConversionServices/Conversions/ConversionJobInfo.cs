using System;

namespace Microsoft.Office.ConversionServices.Conversions;

public abstract class ConversionJobInfo
{
	private Ucid m_ucid;

	private DateTime m_createTime;

	private DateTime? m_cancelTime;

	private bool m_submitted;

	private string m_name;

	internal Guid JobId => (Guid)m_ucid;

	internal DateTime SubmittedTime => m_createTime;

	internal bool Canceled => m_cancelTime.HasValue;

	internal DateTime CancelTime => m_cancelTime ?? DateTime.MaxValue;

	internal bool PartiallySubmitted => !m_submitted;

	internal string Name => m_name;

	internal ConversionJobInfo(Ucid ucid, DateTime createTime, DateTime? cancelTime, bool submitted, string name)
	{
		m_ucid = ucid;
		m_createTime = createTime;
		m_cancelTime = cancelTime;
		m_submitted = submitted;
		m_name = name;
	}
}
