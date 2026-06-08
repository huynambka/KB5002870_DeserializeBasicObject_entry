using System;
using System.Diagnostics;
using Microsoft.Office.Server.Search.Internal.Protocols.SiteData;

namespace Microsoft.Office.Server.Search.Internal.Protocols.SharePoint2006;

internal class TimeTracker : IDisposable
{
	private Stopwatch m_stopWatch = new Stopwatch();

	private SiteDataImpl m_SiteDataRef;

	private int m_iTypeOfCall;

	private ObjectType m_objectType;

	public TimeTracker(SiteDataImpl siteDataRef, int iCallType, ObjectType objectType)
	{
		m_objectType = objectType;
		m_SiteDataRef = siteDataRef;
		m_iTypeOfCall = iCallType;
		m_stopWatch.Start();
	}

	public void Dispose()
	{
		switch (m_iTypeOfCall)
		{
		case 1:
			m_SiteDataRef.LogGetContentTime(m_objectType, (int)m_stopWatch.ElapsedMilliseconds);
			break;
		case 2:
			m_SiteDataRef.LogGetChangesTime(m_objectType, (uint)m_stopWatch.ElapsedMilliseconds);
			break;
		case 3:
			m_SiteDataRef.LogHTTPGetTime((uint)m_stopWatch.ElapsedMilliseconds);
			break;
		}
		m_stopWatch = null;
	}
}
