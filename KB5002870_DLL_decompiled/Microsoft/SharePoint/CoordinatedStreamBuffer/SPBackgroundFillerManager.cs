using System;
using System.Diagnostics;
using System.Threading;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.CoordinatedStreamBuffer;

internal class SPBackgroundFillerManager
{
	private SemaphoreSlim m_sema;

	private long m_refCount;

	private object m_lockObj = new object();

	private int m_semaCount;

	public static SPBackgroundFillerManager Current => SPThreadContext.Get<SPBackgroundFillerManager>();

	public SPBackgroundFillerManager()
	{
		SPWebService contentService = SPWebService.ContentService;
		if (contentService != null && contentService.MaximumFileFillersPerOperation > 0)
		{
			m_semaCount = contentService.MaximumFileFillersPerOperation;
		}
		else
		{
			m_semaCount = -1;
		}
	}

	public void AddRef()
	{
		lock (m_lockObj)
		{
			if (m_refCount++ == 0)
			{
				if (m_semaCount != -1)
				{
					m_sema = new SemaphoreSlim(m_semaCount, m_semaCount);
				}
				else
				{
					m_sema = null;
				}
			}
		}
	}

	public void Release()
	{
		lock (m_lockObj)
		{
			if (--m_refCount == 0 && m_sema != null)
			{
				if (m_sema.CurrentCount != m_semaCount)
				{
					ULS.SendTraceTag(6051352u, ULSCat.msoulscat_WSS_Files, ULSTraceLevel.High, "Current background filler manager count {0} does not match expected.", m_sema.CurrentCount);
				}
				m_sema.Dispose();
				m_sema = null;
			}
		}
	}

	public void Increment()
	{
		if (m_sema != null && !m_sema.Wait(500))
		{
			ULS.SendTraceTag(5646048u, ULSCat.msoulscat_WSS_Files, ULSTraceLevel.High, "Could not wait 500ms on background filler manager.");
			if (!m_sema.Wait(50000))
			{
				ULS.SendTraceTag(5646049u, ULSCat.msoulscat_WSS_Files, ULSTraceLevel.High, "Could not wait an extra 50000ms on background filler manager. {0}", new StackTrace());
				throw new TimeoutException("Timeout Occurred waiting for free threads on background filler");
			}
		}
	}

	public void Decrement()
	{
		if (m_sema != null)
		{
			try
			{
				m_sema.Release();
			}
			catch (Exception ex)
			{
				ULS.SendTraceTag(5646050u, ULSCat.msoulscat_WSS_Files, ULSTraceLevel.High, "Could not release on background filler manager. {0}", ex);
				throw;
			}
		}
	}
}
