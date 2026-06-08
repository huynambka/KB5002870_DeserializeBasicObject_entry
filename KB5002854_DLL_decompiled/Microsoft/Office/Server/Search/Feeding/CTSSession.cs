using System;
using System.Collections.Generic;
using System.ServiceModel;
using Microsoft.Ceres.ContentEngine.Services.SubmissionService;
using Microsoft.Office.Server.Diagnostics;

namespace Microsoft.Office.Server.Search.Feeding;

internal class CTSSession
{
	public enum ReturnValues
	{
		Success,
		WcfCallFailed,
		UnsupportedOperation,
		NotInitialized,
		TimeOut,
		Error
	}

	private CSSConnectionWrapper m_CSSConnection;

	private FeedingSessionSettings m_wcfSettings;

	private FeedingSession m_session;

	private string m_CSSNode;

	private Dictionary<string, int> m_operationsMap = new Dictionary<string, int>();

	private DateTime m_lastCallbackTime = DateTime.Now;

	private DateTime m_lastSubmitTime = DateTime.Now;

	private long m_outstandingDocumentsSizeInBytes;

	private long m_maxOutstandingDocumentsSizeInBytes;

	private bool m_bConnectionLost;

	public Guid Id => m_session.SessionId;

	public DateTime LastCallbackTime
	{
		get
		{
			return m_lastCallbackTime;
		}
		set
		{
			m_lastCallbackTime = value;
		}
	}

	public DateTime LastSubmitTime
	{
		get
		{
			return m_lastSubmitTime;
		}
		set
		{
			m_lastSubmitTime = value;
		}
	}

	public long OutstandingDocumentsSizeInBytes
	{
		get
		{
			return m_outstandingDocumentsSizeInBytes;
		}
		set
		{
			m_outstandingDocumentsSizeInBytes = value;
		}
	}

	public long MaxOutstandingDocumentsSizeInBytes
	{
		get
		{
			return m_maxOutstandingDocumentsSizeInBytes;
		}
		set
		{
			m_maxOutstandingDocumentsSizeInBytes = value;
		}
	}

	public bool ConnectionLost
	{
		get
		{
			return m_bConnectionLost;
		}
		set
		{
			m_bConnectionLost = value;
		}
	}

	public ReturnValues Init(CSSConnectionWrapper CSSConnection, FeedingSessionSettings wcfSettings, string CSSNode, long maxOutstandingDocumentsSizeInBytes)
	{
		m_CSSConnection = CSSConnection;
		m_wcfSettings = wcfSettings;
		m_CSSNode = CSSNode;
		if (!CheckInit("CTSSession::Init"))
		{
			return ReturnValues.NotInitialized;
		}
		try
		{
			m_session = m_CSSConnection.Service.CreateSession(m_wcfSettings);
		}
		catch (CommunicationException ex)
		{
			ULS.SendTraceTag(1447498u, ULSCat.msoulscat_SEARCH_ContentPI, ULSTraceLevel.High, "CTSSession::Init: m_CSSConnection.Service.CreateSession threw exception (System.ServiceModel.CommunicationException), message = {0}, CSSNode = {1}, Flow = {2}", CSSFeedersManager.GetExceptionMessage(ex), m_CSSNode, m_wcfSettings.Flow);
			m_bConnectionLost = true;
			return ReturnValues.WcfCallFailed;
		}
		catch (TimeoutException)
		{
			return ReturnValues.Error;
		}
		catch (Exception ex3)
		{
			ULS.SendTraceTag(1447499u, ULSCat.msoulscat_SEARCH_ContentPI, ULSTraceLevel.High, "CTSSession::Init: m_CSSConnection.Service.CreateSession threw exception (unexpected), message = {0}, CSSNode = {1}, Flow = {2}", CSSFeedersManager.GetExceptionMessage(ex3), m_CSSNode, m_wcfSettings.Flow);
			return ReturnValues.Error;
		}
		if (m_session == null)
		{
			ULS.SendTraceTag(1447500u, ULSCat.msoulscat_SEARCH_ContentPI, ULSTraceLevel.High, "CTSSession::Init: this.m_CSSConnection.Service.CreateSession succeeded but m_sessions == null, CSSNode = {0}, Flow = {1}", m_CSSNode, m_wcfSettings.Flow);
			return ReturnValues.Error;
		}
		m_maxOutstandingDocumentsSizeInBytes = maxOutstandingDocumentsSizeInBytes;
		if (m_session.SupportedOperations == null)
		{
			ULS.SendTraceTag(1447501u, ULSCat.msoulscat_SEARCH_ContentPI, ULSTraceLevel.High, "CTSSession::Init: m_session.SupportedOperations == null");
			return ReturnValues.Error;
		}
		if (m_session.SupportedOperations.Count == 0)
		{
			ULS.SendTraceTag(1447502u, ULSCat.msoulscat_SEARCH_ContentPI, ULSTraceLevel.High, "CTSSession::Init: m_session.SupportedOperations.Count == 0");
			return ReturnValues.Error;
		}
		foreach (OperationInfo supportedOperation in m_session.SupportedOperations)
		{
			m_operationsMap.Add(supportedOperation.Name.ToUpperInvariant(), supportedOperation.OperationId);
		}
		return ReturnValues.Success;
	}

	public ReturnValues RefreshSession(CSSConnectionWrapper CSSConnection)
	{
		m_CSSConnection = CSSConnection;
		if (!CheckInit("CTSSession::RefreshSession"))
		{
			return ReturnValues.NotInitialized;
		}
		FeedingSession val = null;
		try
		{
			val = m_CSSConnection.Service.RefreshSession(Id);
		}
		catch (Exception ex)
		{
			ULS.SendTraceTag(1447503u, ULSCat.msoulscat_SEARCH_ContentPI, ULSTraceLevel.High, "CTSSession::RefreshSession: m_CSSConnection.Service.RefreshSession threw exception (unexpected), message = {0}, CSSNode = {1}, Flow = {2}", CSSFeedersManager.GetExceptionMessage(ex), m_CSSNode, m_wcfSettings.Flow);
			return ReturnValues.Error;
		}
		if (val == null)
		{
			ULS.SendTraceTag(1447504u, ULSCat.msoulscat_SEARCH_ContentPI, ULSTraceLevel.High, "CTSSession::RefreshSession: the session {0} has been abandoned", Id);
			return ReturnValues.Error;
		}
		m_bConnectionLost = false;
		m_session = val;
		return ReturnValues.Success;
	}

	public ReturnValues SubmitBatch(List<FeedingDocument> documents, out SubmitResult submitResult)
	{
		//IL_002a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0030: Expected O, but got Unknown
		submitResult = null;
		if (!CheckInit("CTSSession::SubmitBatch"))
		{
			return ReturnValues.NotInitialized;
		}
		List<FeedingGroup> list = new List<FeedingGroup>();
		foreach (FeedingDocument document in documents)
		{
			FeedingGroup val = new FeedingGroup();
			val.Documents = new List<FeedingDocument>();
			val.Documents.Add(document);
			list.Add(val);
		}
		try
		{
			submitResult = m_CSSConnection.Service.SubmitContent(m_session.SessionId, (IList<FeedingGroup>)list, true, true);
		}
		catch (CommunicationException ex)
		{
			ULS.SendTraceTag(1447505u, ULSCat.msoulscat_SEARCH_ContentPI, ULSTraceLevel.High, "CTSSession::SubmitBatch: m_CSSConnection.Service.SubmitContent threw exception (System.ServiceModel.CommunicationException), message = {0}, CSSNode = {1}, Flow = {2}", CSSFeedersManager.GetExceptionMessage(ex), m_CSSNode, m_wcfSettings.Flow);
			m_bConnectionLost = true;
			return ReturnValues.WcfCallFailed;
		}
		catch (TimeoutException ex2)
		{
			ULS.SendTraceTag(2372054u, ULSCat.msoulscat_SEARCH_ContentPI, ULSTraceLevel.High, "CTSSession::SubmitBatch: m_CSSConnection.Service.SubmitContent threw TimeoutException, message = {0}, CSSNode = {1}, Flow = {2}", CSSFeedersManager.GetExceptionMessage(ex2), m_CSSNode, m_wcfSettings.Flow);
			return ReturnValues.TimeOut;
		}
		catch (Exception ex3)
		{
			ULS.SendTraceTag(1447506u, ULSCat.msoulscat_SEARCH_ContentPI, ULSTraceLevel.High, "CTSSession::SubmitBatch: m_CSSConnection.Service.SubmitContent threw exception (unexpected), message = {0}, CSSNode = {1}, Flow = {2}", CSSFeedersManager.GetExceptionMessage(ex3), m_CSSNode, m_wcfSettings.Flow);
			return ReturnValues.Error;
		}
		return ReturnValues.Success;
	}

	public ReturnValues PollCallbacks(TimeSpan pollTimeout, out IList<Callback> callbacks)
	{
		callbacks = null;
		if (!CheckInit("CTSSession::PollCallbacks"))
		{
			return ReturnValues.NotInitialized;
		}
		List<Guid> list = new List<Guid>();
		list.Add(m_session.SessionId);
		try
		{
			callbacks = m_CSSConnection.Service.PollCallbacks((IList<Guid>)list, pollTimeout);
		}
		catch (CommunicationException ex)
		{
			ULS.SendTraceTag(1447507u, ULSCat.msoulscat_SEARCH_ContentPI, ULSTraceLevel.High, "CTSSession::PollCallbacks: m_CSSConnection.Service.PollCallbacks threw exception (System.ServiceModel.CommunicationException), message = {0}, CSSNode = {1}, Flow = {2}", CSSFeedersManager.GetExceptionMessage(ex), m_CSSNode, m_wcfSettings.Flow);
			m_bConnectionLost = true;
			return ReturnValues.WcfCallFailed;
		}
		catch (TimeoutException ex2)
		{
			ULS.SendTraceTag(2396679u, ULSCat.msoulscat_SEARCH_ContentPI, ULSTraceLevel.High, "CTSSession::PollCallbacks: m_CSSConnection.Service.SubmitContent threw TimeoutException, message = {0}, CSSNode = {1}, Flow = {2}", CSSFeedersManager.GetExceptionMessage(ex2), m_CSSNode, m_wcfSettings.Flow);
			return ReturnValues.TimeOut;
		}
		catch (Exception ex3)
		{
			ULS.SendTraceTag(1447508u, ULSCat.msoulscat_SEARCH_ContentPI, ULSTraceLevel.High, "CTSSession::PollCallbacks: m_CSSConnection.Service.PollCallbacks threw exception (unexpected), message = {0}, CSSNode = {1}, Flow = {2}", CSSFeedersManager.GetExceptionMessage(ex3), m_CSSNode, m_wcfSettings.Flow);
			return ReturnValues.Error;
		}
		return ReturnValues.Success;
	}

	public ReturnValues GetOperationId(string operation, out int operationId)
	{
		operationId = -1;
		try
		{
			operationId = m_operationsMap[operation.ToUpperInvariant()];
		}
		catch (Exception ex)
		{
			ULS.SendTraceTag(1447509u, ULSCat.msoulscat_SEARCH_ContentPI, ULSTraceLevel.High, "CTSSession::GetOperationId: the operation with the name = {0} is not supported by session, exception caught : {1}", operation, CSSFeedersManager.GetExceptionMessage(ex));
			return ReturnValues.Error;
		}
		return ReturnValues.Success;
	}

	private bool CheckInit(string functionName)
	{
		if (m_CSSConnection == null)
		{
			if (!m_bConnectionLost)
			{
				ULS.SendTraceTag(1447510u, ULSCat.msoulscat_SEARCH_ContentPI, ULSTraceLevel.High, functionName + ": m_CSSConnection == null");
			}
			m_bConnectionLost = true;
			return false;
		}
		if (m_CSSConnection.Service == null)
		{
			if (!m_bConnectionLost)
			{
				ULS.SendTraceTag(1447511u, ULSCat.msoulscat_SEARCH_ContentPI, ULSTraceLevel.High, functionName + ": m_CSSConnection.Service == null");
			}
			m_bConnectionLost = true;
			return false;
		}
		if (m_CSSConnection.State == CommunicationState.Faulted)
		{
			if (!m_bConnectionLost)
			{
				ULS.SendTraceTag(1447512u, ULSCat.msoulscat_SEARCH_ContentPI, ULSTraceLevel.High, functionName + ": connection to CSS has been lost");
			}
			m_bConnectionLost = true;
			return false;
		}
		if (m_CSSConnection.State == CommunicationState.Closing)
		{
			if (!m_bConnectionLost)
			{
				ULS.SendTraceTag(1582024u, ULSCat.msoulscat_SEARCH_ContentPI, ULSTraceLevel.High, functionName + ": connection to CSS has been Aborted");
			}
			m_bConnectionLost = true;
			return false;
		}
		if (m_CSSConnection.State == CommunicationState.Closed)
		{
			if (!m_bConnectionLost)
			{
				ULS.SendTraceTag(1447513u, ULSCat.msoulscat_SEARCH_ContentPI, ULSTraceLevel.High, functionName + ": connection to CSS has been Closed");
			}
			m_bConnectionLost = true;
			return false;
		}
		return true;
	}

	internal ReturnValues Close()
	{
		if (!CheckInit("CTSSession::Close"))
		{
			return ReturnValues.Error;
		}
		try
		{
			m_CSSConnection.Service.CloseSession(Id);
		}
		catch (Exception ex)
		{
			ULS.SendTraceTag(1447514u, ULSCat.msoulscat_SEARCH_ContentPI, ULSTraceLevel.High, "CTSSession::Close : m_CSSConnection.Service.CloseSession(id) threw exception, message = {0}, CSSNode = {1}, Flow = {2}", CSSFeedersManager.GetExceptionMessage(ex), m_CSSNode, m_wcfSettings.Flow);
			return ReturnValues.Error;
		}
		return ReturnValues.Success;
	}
}
