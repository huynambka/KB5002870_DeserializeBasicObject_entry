using Microsoft.Office.Server.Diagnostics;

namespace Microsoft.Office.Access.Server;

internal class UlsEvents
{
	private static UlsEvents s_singleton = new UlsEvents();

	private ULSEvent m_invalidSession;

	private ULSEvent m_wfeWebException;

	private ULSEvent m_wfeSoapException;

	private ULSEvent m_wfeWebUnableToReachServer;

	private ULSEvent m_wfeInvalidSessionsId;

	private ULSEvent m_wfeServerNotAvailable;

	private ULSEvent m_wfeNoServerInList;

	private ULSEvent m_wfeServerAddedToList;

	private ULSEvent m_wfeServerRemovedFromList;

	internal static UlsEvents Singleton => s_singleton;

	internal ULSEvent InvalidSession
	{
		get
		{
			return m_invalidSession;
		}
		set
		{
			m_invalidSession = value;
		}
	}

	internal ULSEvent WfeWebException
	{
		get
		{
			return m_wfeWebException;
		}
		set
		{
			m_wfeWebException = value;
		}
	}

	internal ULSEvent WfeSoapException
	{
		get
		{
			return m_wfeSoapException;
		}
		set
		{
			m_wfeSoapException = value;
		}
	}

	internal ULSEvent WfeWebUnableToReachServer
	{
		get
		{
			return m_wfeWebUnableToReachServer;
		}
		set
		{
			m_wfeWebUnableToReachServer = value;
		}
	}

	internal ULSEvent WfeInvalidSessionsId
	{
		get
		{
			return m_wfeInvalidSessionsId;
		}
		set
		{
			m_wfeInvalidSessionsId = value;
		}
	}

	internal ULSEvent WfeServerNotAvailable
	{
		get
		{
			return m_wfeServerNotAvailable;
		}
		set
		{
			m_wfeServerNotAvailable = value;
		}
	}

	internal ULSEvent WfeNoServerInList
	{
		get
		{
			return m_wfeNoServerInList;
		}
		set
		{
			m_wfeNoServerInList = value;
		}
	}

	internal ULSEvent WfeServerAddedToList
	{
		get
		{
			return m_wfeServerAddedToList;
		}
		set
		{
			m_wfeServerAddedToList = value;
		}
	}

	internal ULSEvent WfeServerRemovedFromList
	{
		get
		{
			return m_wfeServerRemovedFromList;
		}
		set
		{
			m_wfeServerRemovedFromList = value;
		}
	}

	internal UlsEvents()
	{
		m_invalidSession = ULSEvent.eventAccSrv14AdsInvalidOrTimedOutSession_ss;
		m_wfeWebException = ULSEvent.eventAccSrv14WfeWebException_ssss;
		m_wfeSoapException = ULSEvent.eventAccSrv14WfeSoapException_ssss;
		m_wfeWebUnableToReachServer = ULSEvent.eventAccSrv14WfeUnableToReachAds_ssss;
		m_wfeInvalidSessionsId = ULSEvent.eventAccSrv14WfeInvalidSessionID_s;
		m_wfeServerNotAvailable = ULSEvent.eventAccSrv14WfeAdsNotAvailable_sss;
		m_wfeNoServerInList = ULSEvent.eventAccSrv14WfeNoAdsAvailable_s;
		m_wfeServerAddedToList = ULSEvent.eventAccSrv14WfeAdsAdded_ss;
		m_wfeServerRemovedFromList = ULSEvent.eventAccSrv14WfeAdsRemoved_ss;
	}
}
