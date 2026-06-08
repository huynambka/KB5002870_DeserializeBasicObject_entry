using System.Collections;

namespace Microsoft.Office.Project.Server.BusinessLayer.ReportingLayer;

internal class WssSyncError
{
	private Hashtable m_errorStateList;

	private bool m_fHasFormatErrors;

	internal bool HasFormatErrors
	{
		get
		{
			return m_fHasFormatErrors;
		}
		set
		{
			m_fHasFormatErrors = value;
		}
	}

	internal WssSyncError()
	{
		m_errorStateList = new Hashtable();
	}

	internal void ResetErrorLevel(int spListType)
	{
		m_errorStateList[spListType] = WssSyncErrorState.Success;
	}

	internal void SetRetryableLevel(int spListType)
	{
		if (m_errorStateList.ContainsKey(spListType))
		{
			WssSyncErrorState wssSyncErrorState = (WssSyncErrorState)m_errorStateList[spListType];
			if (wssSyncErrorState == WssSyncErrorState.FatalError)
			{
				return;
			}
		}
		m_errorStateList[spListType] = WssSyncErrorState.RetryableError;
	}

	internal void SetFatalLevel(int spListType)
	{
		m_errorStateList[spListType] = WssSyncErrorState.RetryableError;
	}

	internal WssSyncErrorState GetFinalErrorState()
	{
		if (m_errorStateList.ContainsValue(WssSyncErrorState.RetryableError))
		{
			return WssSyncErrorState.RetryableError;
		}
		if (m_errorStateList.ContainsValue(WssSyncErrorState.FatalError))
		{
			return WssSyncErrorState.FatalError;
		}
		return WssSyncErrorState.Success;
	}
}
