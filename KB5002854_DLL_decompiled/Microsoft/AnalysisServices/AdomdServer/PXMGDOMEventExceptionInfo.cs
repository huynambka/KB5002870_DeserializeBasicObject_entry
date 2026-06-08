using System;

namespace Microsoft.AnalysisServices.AdomdServer;

internal sealed class PXMGDOMEventExceptionInfo
{
	private PXMGDOMEventInfo m_mpEventInfo;

	private Exception m_mpException;

	public Exception Exception => m_mpException;

	public PXMGDOMEventInfo EventInfo => m_mpEventInfo;

	public PXMGDOMEventExceptionInfo(PXMGDOMEventInfo in_mpEventInfo, Exception in_mpException)
	{
		m_mpEventInfo = in_mpEventInfo;
		m_mpException = in_mpException;
	}
}
