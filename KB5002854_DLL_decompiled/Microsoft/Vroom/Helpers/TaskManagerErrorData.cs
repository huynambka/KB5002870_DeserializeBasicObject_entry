using System.Text;

namespace Microsoft.Vroom.Helpers;

internal class TaskManagerErrorData
{
	private readonly object m_LockObject = new object();

	private readonly StringBuilder m_ErrorInfo;

	private string m_ErrorCode;

	private bool m_IsExpectedError;

	internal string ErrorCode
	{
		get
		{
			lock (m_LockObject)
			{
				return m_ErrorCode;
			}
		}
		set
		{
			lock (m_LockObject)
			{
				m_ErrorCode = value;
			}
		}
	}

	internal bool IsExpectedError
	{
		get
		{
			lock (m_LockObject)
			{
				return m_IsExpectedError;
			}
		}
		set
		{
			lock (m_LockObject)
			{
				m_IsExpectedError = value;
			}
		}
	}

	internal TaskManagerErrorData()
	{
		m_ErrorInfo = new StringBuilder();
	}

	internal void AppendToErrorInfo(string input)
	{
		lock (m_LockObject)
		{
			m_ErrorInfo.Append(input);
		}
	}

	internal string GetErrorInfo()
	{
		lock (m_LockObject)
		{
			return m_ErrorInfo.ToString();
		}
	}
}
