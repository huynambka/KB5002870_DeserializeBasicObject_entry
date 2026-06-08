using System;

namespace Microsoft.SharePoint.UserCode;

[Serializable]
internal class SPUserCodeExtendTimeOut
{
	private Guid m_executionId;

	private bool m_shouldExtendTimeOut;

	private object m_synchronizer = new object();

	internal Guid ExecutionId => m_executionId;

	internal bool ShouldExtendTimeOut
	{
		get
		{
			lock (m_synchronizer)
			{
				return m_shouldExtendTimeOut;
			}
		}
		set
		{
			lock (m_synchronizer)
			{
				m_shouldExtendTimeOut = value;
			}
		}
	}

	internal SPUserCodeExtendTimeOut(Guid executionId)
	{
		m_executionId = executionId;
		m_shouldExtendTimeOut = false;
	}
}
