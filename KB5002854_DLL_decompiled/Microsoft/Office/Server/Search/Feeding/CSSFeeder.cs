using System;
using System.Collections.Generic;
using System.Globalization;
using System.ServiceModel;
using System.ServiceModel.Description;
using System.ServiceModel.Security;
using System.Threading;
using System.Xml;
using Microsoft.Ceres.ContentEngine.Services.SubmissionService;
using Microsoft.Office.Server.Diagnostics;

namespace Microsoft.Office.Server.Search.Feeding;

internal class CSSFeeder
{
	internal enum MetricsIndex
	{
		CTS_TIME = 6,
		INDEX_TIME
	}

	internal enum PerfValues
	{
		SubmitBatchInMS,
		PollCallbacksInMS,
		BatchCount,
		BatchSizeInBytes,
		CallbackInMS,
		FailedSubmitBatchInMS,
		SuccessfulSubmitBatchInMS,
		TotalNumberPerfValues
	}

	private ReaderWriterLockSlim m_rwlCurrentBatch = new ReaderWriterLockSlim(LockRecursionPolicy.SupportsRecursion);

	private List<CTSDocument> m_currentBatch;

	private long m_currentBatchSizeInBytes;

	private ReaderWriterLockSlim m_rwlFeedingGroupIDtoSubmittedDocuments = new ReaderWriterLockSlim(LockRecursionPolicy.SupportsRecursion);

	private Dictionary<long, CTSDocument> m_FeedingGroupIDtoSubmittedDocuments = new Dictionary<long, CTSDocument>();

	private bool m_EverSubmittedItem;

	private ReaderWriterLockSlim m_rwlSession = new ReaderWriterLockSlim(LockRecursionPolicy.SupportsRecursion);

	private CTSSession m_session;

	private CSSFeedersManager m_manager;

	private int m_CSSIndex = -1;

	private List<int>[] m_lastN_Values;

	private int N = 20;

	private long[] m_all_Values;

	private int[] all_Values_Counters;

	private double SizeCoefficient = 0.9;

	private int m_maxNumberCreateSessionAttempts = 10;

	private int m_numberCreateSessionAttempts;

	private int m_numberTimeoutExceptions;

	private DateTime m_lastPingReportTime = DateTime.UtcNow;

	private int m_PingReportInterval = 120;

	private int m_numberConnectToCSSAttempts = 10;

	private int m_minReconnectTime = 1000;

	private int m_reconnectTimeoutIncrease = 1000;

	private int m_maxReconnectTime = 60000;

	private Random rand = new Random();

	private Message failedSubmitMessage;

	private uint failedSubmitCode;

	private Message failedSubmitMessage_Terminate;

	private Message failedInCTSMessage;

	private uint failedInCTS;

	private Message failedUnknownCallbackTypeMessage;

	private uint failedUnknownCallbackType;

	private Thread thread;

	private int m_idleCounter;

	private CSSConnectionWrapper m_CSSConnection;

	private ReaderWriterLockSlim m_rwlCSSConnection;

	private FeedingSessionSettings m_wcfSettings;

	private int m_feedersGroupType;

	private ManualResetEvent terminateEvent;

	public int IdleCounter => m_idleCounter;

	internal int NumberSubmittedDocs => m_FeedingGroupIDtoSubmittedDocuments.Count;

	internal bool EverSubmittedItem => m_EverSubmittedItem;

	internal int NumberTimeoutExceptions => m_numberTimeoutExceptions;

	public CSSFeeder(CSSFeedersManager manager, FeedingSessionSettings wcfSettings, int feedersGroupType)
	{
		//IL_009d: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a3: Expected O, but got Unknown
		//IL_00c7: Unknown result type (might be due to invalid IL or missing references)
		//IL_00cd: Expected O, but got Unknown
		//IL_00e6: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ec: Expected O, but got Unknown
		//IL_0110: Unknown result type (might be due to invalid IL or missing references)
		//IL_0117: Expected O, but got Unknown
		Message val = new Message();
		val.MessageText = "CSSFeeder generated callback: Failed to submit document";
		val.MessageType = (MessageType)2;
		failedSubmitMessage = val;
		failedSubmitCode = 2147749324u;
		Message val2 = new Message();
		val2.MessageText = "CSSFeeder generated callback: The document has failed because the submitted thread has been terminated";
		val2.MessageType = (MessageType)2;
		failedSubmitMessage_Terminate = val2;
		Message val3 = new Message();
		val3.MessageText = "CSSFeeder generated callback: The system has not received callback for the document";
		val3.MessageType = (MessageType)2;
		failedInCTSMessage = val3;
		failedInCTS = 2147749325u;
		Message val4 = new Message();
		val4.MessageText = "CSSFeeder generated callback: The received callback for the document has unknown type";
		val4.MessageType = (MessageType)2;
		failedUnknownCallbackTypeMessage = val4;
		failedUnknownCallbackType = 2147749323u;
		m_rwlCSSConnection = new ReaderWriterLockSlim(LockRecursionPolicy.SupportsRecursion);
		m_feedersGroupType = -1;
		terminateEvent = new ManualResetEvent(initialState: false);
		base._002Ector();
		m_manager = manager;
		m_wcfSettings = wcfSettings;
		m_feedersGroupType = feedersGroupType;
		m_lastN_Values = new List<int>[7];
		for (int i = 0; i < 7; i++)
		{
			m_lastN_Values[i] = new List<int>();
		}
		m_all_Values = new long[7];
		all_Values_Counters = new int[7];
		thread = new Thread(Run);
		if (thread == null)
		{
			throw new OutOfMemoryException();
		}
		thread.Start();
	}

	internal void SendCallback(string docID, bool success, bool transient, Message message, uint errorID = 2147749323u, string hostName = "", string nodeName = "")
	{
		List<Message> list = new List<Message>();
		list.Add(message);
		SendCallback(docID, success, transient, (IList<Message>)list, errorID, hostName, nodeName);
	}

	internal void SendCallback(string docID, bool success, bool transient, IList<Message> messages, uint errorID = 2147749323u, string hostName = "", string nodeName = "")
	{
		DocumentCallback callback = new DocumentCallback(docID, success, transient, messages, errorID, hostName, nodeName);
		m_manager.CallbackReceived(callback, m_feedersGroupType);
	}

	private void FailDocuments(List<CTSDocument> batch, Message message)
	{
		foreach (CTSDocument item in batch)
		{
			SendCallback(item.DocID, success: false, transient: true, message, CSSFeedersManager.CONTENTPI_E_RETRY);
		}
	}

	public void Terminate(bool bWipeoutConnector)
	{
		if (bWipeoutConnector)
		{
			ULS.SendTraceTag(4072017u, ULSCat.msoulscat_SEARCH_ContentPI, ULSTraceLevel.High, "CSSFeeder::Terminate called from WipeoutConnector");
		}
		else
		{
			ULS.SendTraceTag(4072018u, ULSCat.msoulscat_SEARCH_ContentPI, ULSTraceLevel.High, "CSSFeeder::Terminate called from Ping (the thread was idle for too long)");
		}
		terminateEvent.Set();
		m_rwlFeedingGroupIDtoSubmittedDocuments.EnterWriteLock();
		try
		{
			foreach (KeyValuePair<long, CTSDocument> feedingGroupIDtoSubmittedDocument in m_FeedingGroupIDtoSubmittedDocuments)
			{
				SendCallback(feedingGroupIDtoSubmittedDocument.Value.DocID, success: false, transient: true, failedSubmitMessage_Terminate, CSSFeedersManager.CONTENTPI_E_RETRY);
			}
			m_manager.IncrementCounter(PCID.MssContentPIItemsSubmitted, m_feedersGroupType, -m_FeedingGroupIDtoSubmittedDocuments.Count);
			m_FeedingGroupIDtoSubmittedDocuments.Clear();
		}
		finally
		{
			m_rwlFeedingGroupIDtoSubmittedDocuments.ExitWriteLock();
		}
		m_rwlFeedingGroupIDtoSubmittedDocuments.Dispose();
		m_rwlCurrentBatch.EnterWriteLock();
		try
		{
			if (m_currentBatch != null)
			{
				FailDocuments(m_currentBatch, failedSubmitMessage_Terminate);
				m_currentBatch = null;
				m_currentBatchSizeInBytes = 0L;
			}
		}
		finally
		{
			m_rwlCurrentBatch.ExitWriteLock();
		}
		m_rwlCurrentBatch.Dispose();
		m_rwlSession.EnterWriteLock();
		try
		{
			if (m_session != null)
			{
				if (m_session.Close() == CTSSession.ReturnValues.Success)
				{
					m_manager.IncrementCounter(PCID.MssContentPICTSSessionClosed, m_feedersGroupType, 1);
				}
				else
				{
					m_manager.IncrementCounter(PCID.MssContentPICTSSessionLost, m_feedersGroupType, 1);
				}
				m_session = null;
			}
		}
		catch (Exception ex)
		{
			ULS.SendTraceTag(4072019u, ULSCat.msoulscat_SEARCH_ContentPI, ULSTraceLevel.High, "CSSFeeder::Terminate exception thrown, session will be leaked, ignored message = {0} ", ex.Message);
		}
		finally
		{
			m_rwlSession.ExitWriteLock();
		}
		m_rwlSession.Dispose();
		CloseCSSConnection();
		m_rwlCSSConnection.Dispose();
		ULS.SendTraceTag(4072020u, ULSCat.msoulscat_SEARCH_ContentPI, ULSTraceLevel.High, "CSSFeeder::Terminate completed");
	}

	public void PrepareShutdown()
	{
		terminateEvent.Set();
	}

	public void ConnectToCSS()
	{
		m_manager.IncrementCounter(PCID.MssContentPICSSReconnects, m_feedersGroupType, 1);
		if (GetWriterLock(m_rwlCSSConnection))
		{
			return;
		}
		m_CSSConnection = null;
		try
		{
			while (m_CSSConnection == null)
			{
				SetCSSIndex();
				string text = string.Empty;
				for (int i = 0; i < m_numberConnectToCSSAttempts; i++)
				{
					if (terminateEvent.WaitOne(0))
					{
						return;
					}
					try
					{
						EndpointAddress remoteAddress = new EndpointAddress(m_manager.CSSNodes[m_CSSIndex], m_manager.ServiceIdentity);
						NetTcpBinding netTcpBinding = new NetTcpBinding(m_manager.SecurityMode);
						netTcpBinding.ReaderQuotas = new XmlDictionaryReaderQuotas
						{
							MaxDepth = 32,
							MaxArrayLength = int.MaxValue,
							MaxStringContentLength = int.MaxValue,
							MaxBytesPerRead = 4096,
							MaxNameTableCharCount = 16384
						};
						netTcpBinding.MaxReceivedMessageSize = 2147483647L;
						netTcpBinding.SendTimeout = new TimeSpan(0, 4, 0);
						netTcpBinding.ReceiveTimeout = new TimeSpan(0, 4, 0);
						NetTcpBinding binding = netTcpBinding;
						m_CSSConnection = new CSSConnectionWrapper(binding, remoteAddress);
						if (m_CSSConnection != null)
						{
							foreach (OperationDescription operation in m_CSSConnection.ChannelFactory.Endpoint.Contract.Operations)
							{
								DataContractSerializerOperationBehavior dataContractSerializerOperationBehavior = operation.Behaviors.Find<DataContractSerializerOperationBehavior>();
								if (dataContractSerializerOperationBehavior != null)
								{
									dataContractSerializerOperationBehavior.MaxItemsInObjectGraph = int.MaxValue;
								}
							}
							m_CSSConnection.Open();
						}
					}
					catch (Exception ex)
					{
						text += CSSFeedersManager.GetExceptionMessage(ex);
						CloseCSSConnection();
						if (ex is SecurityNegotiationException)
						{
							ULS.SendTraceTag(4072021u, ULSCat.msoulscat_SEARCH_ContentPI, ULSTraceLevel.High, "CSSFeeder::ConnectToCSS: failed to connecto using Kerberos, switching to NTLM ");
							m_manager.ResetServiceIdentityToDefault();
						}
					}
					if (m_CSSConnection != null)
					{
						break;
					}
					terminateEvent.WaitOne((m_minReconnectTime + m_reconnectTimeoutIncrease * i < m_maxReconnectTime) ? (m_minReconnectTime + m_reconnectTimeoutIncrease * i) : m_maxReconnectTime);
				}
				if (m_CSSConnection != null)
				{
					if (m_CSSConnection.Service != null && m_CSSConnection.State != CommunicationState.Faulted && m_CSSConnection.State != CommunicationState.Closing && m_CSSConnection.State != CommunicationState.Closed)
					{
						if (m_manager.GetNumberOfCSSFeedersPerFlow(m_feedersGroupType) == -1)
						{
							try
							{
								ContentSubmissionMetadata metadata = m_CSSConnection.Service.GetMetadata();
								m_manager.SetNumberOfCSSFeedersPerFlow(m_feedersGroupType, (int)(m_manager.GetNumberOfCSSFeedersPerFlowPerCPU(m_feedersGroupType) * (double)metadata.NumberOfProcessors));
							}
							catch (Exception ex2)
							{
								ULS.SendTraceTag(4072022u, ULSCat.msoulscat_SEARCH_ContentPI, ULSTraceLevel.High, "CSSFeeder::ConnectToCSS: exception has been caught when obtaining metadata: index {0}, exception : {1}", m_CSSIndex, CSSFeedersManager.GetExceptionMessage(ex2));
								m_CSSConnection = null;
							}
						}
						if (m_CSSConnection != null)
						{
							break;
						}
					}
					else
					{
						m_CSSConnection = null;
					}
				}
				ULS.SendTraceTag(4072023u, ULSCat.msoulscat_SEARCH_ContentPI, ULSTraceLevel.High, "CSSFeeder::ConnectToCSS: unable to connect to {0} message {1}", m_manager.CSSNodes[m_CSSIndex], text);
				Thread.Sleep(1000);
			}
		}
		catch (Exception ex3)
		{
			ULS.SendTraceTag(4072024u, ULSCat.msoulscat_SEARCH_ContentPI, ULSTraceLevel.High, "CSSFeeder::ConnectToCSS: exception has been caught when connecting to css: index {0}, exception : {1}", m_CSSIndex, CSSFeedersManager.GetExceptionMessage(ex3));
			return;
		}
		finally
		{
			m_rwlCSSConnection.ExitWriteLock();
		}
		ULS.SendTraceTag(4072025u, ULSCat.msoulscat_SEARCH_ContentPI, ULSTraceLevel.High, "CSSFeeder::ConnectToCSS: successfully connected to {0}", m_manager.CSSNodes[m_CSSIndex]);
	}

	internal void SetCSSIndex()
	{
		if (m_CSSIndex != -1)
		{
			m_manager.ReportConnectionToCSS(success: false, m_manager.CSSNodes[m_CSSIndex].ToString());
		}
		if (m_CSSIndex == -1)
		{
			m_CSSIndex = rand.Next(m_manager.CSSNodes.Length);
		}
		else
		{
			m_CSSIndex = ((m_CSSIndex + 1 != m_manager.CSSNodes.Length) ? (m_CSSIndex + 1) : 0);
		}
	}

	internal void CloseCSSConnection()
	{
		if (m_CSSConnection == null)
		{
			return;
		}
		m_rwlCSSConnection.TryEnterWriteLock(-1);
		try
		{
			if (m_CSSConnection != null)
			{
				if (m_CSSConnection.State == CommunicationState.Faulted)
				{
					m_CSSConnection.Abort();
				}
				else
				{
					m_CSSConnection.Close();
				}
				m_CSSConnection = null;
			}
		}
		catch (Exception ex)
		{
			ULS.SendTraceTag(4072026u, ULSCat.msoulscat_SEARCH_ContentPI, ULSTraceLevel.High, "CSSFeeder::CloseCSSConnection: exception was caught : {0}", CSSFeedersManager.GetExceptionMessage(ex));
		}
		finally
		{
			m_rwlCSSConnection.ExitWriteLock();
		}
	}

	public void CheckForProblems()
	{
		bool flag = false;
		CTSDocument cTSDocument = null;
		DateTime utcNow = DateTime.UtcNow;
		if (GetReaderLock(m_rwlSession))
		{
			return;
		}
		Guid id;
		try
		{
			if (m_session == null || m_session.ConnectionLost)
			{
				return;
			}
			id = m_session.Id;
			if (m_session.OutstandingDocumentsSizeInBytes > 0 && (utcNow - m_session.LastCallbackTime).TotalSeconds > (double)m_manager.SessionNotRespondingTimeInSeconds)
			{
				ULS.SendTraceTag(4072027u, ULSCat.msoulscat_SEARCH_ContentPI, ULSTraceLevel.High, "CSSFeeder::CheckForProblems : the session {0} is marked as problem it has not returned callbacks for {1} seconds", m_session.Id, m_manager.SessionNotRespondingTimeInSeconds);
				flag = true;
				m_manager.IncrementCounter(PCID.MssContentPICTSSessionNoCallbacks, m_feedersGroupType, 1);
			}
		}
		finally
		{
			m_rwlSession.ExitReadLock();
		}
		if (!flag)
		{
			if (GetReaderLock(m_rwlFeedingGroupIDtoSubmittedDocuments))
			{
				return;
			}
			try
			{
				foreach (KeyValuePair<long, CTSDocument> feedingGroupIDtoSubmittedDocument in m_FeedingGroupIDtoSubmittedDocuments)
				{
					long num = ((feedingGroupIDtoSubmittedDocument.Value.NumberRetries_DocumentTimedOut == 0) ? m_manager.DocumentLostTimeInSeconds_FirstAttempt : m_manager.DocumentLostTimeInSeconds_SecondAttempt);
					if ((utcNow - feedingGroupIDtoSubmittedDocument.Value.SubmitTime).TotalSeconds > (double)num)
					{
						ULS.SendTraceTag(4072028u, ULSCat.msoulscat_SEARCH_ContentPI, ULSTraceLevel.High, "CSSFeeder::CheckForProblems : the session {0} is marked as problem because document {1} has been submitted {2} seconds ago, CSS : {3}", id, feedingGroupIDtoSubmittedDocument.Value.DocID, (utcNow - feedingGroupIDtoSubmittedDocument.Value.SubmitTime).TotalSeconds, m_manager.CSSNodes[m_CSSIndex]);
						flag = true;
						cTSDocument = feedingGroupIDtoSubmittedDocument.Value;
						m_manager.IncrementCounter(PCID.MssContentPICTSSessionDocumentLost, m_feedersGroupType, 1);
						break;
					}
				}
			}
			catch (Exception ex)
			{
				ULS.SendTraceTag(4072029u, ULSCat.msoulscat_SEARCH_ContentPI, ULSTraceLevel.High, "CSSFeeder::CheckForProblems exception when interating collection of m_FeedingGroupIDtoSubmittedDocuments, ignored message = {0} ", ex.Message);
				return;
			}
			finally
			{
				m_rwlFeedingGroupIDtoSubmittedDocuments.ExitReadLock();
			}
		}
		if (!flag || m_session == null || m_session.ConnectionLost)
		{
			return;
		}
		ULS.SendTraceTag(4072030u, ULSCat.msoulscat_SEARCH_ContentPI, ULSTraceLevel.High, "CSSFeeder::CheckForProblems removing problem session {0} ", m_session.Id);
		if (GetWriterLock(m_rwlSession))
		{
			return;
		}
		try
		{
			if (m_session == null || m_session.ConnectionLost)
			{
				return;
			}
			if (m_session.Close() == CTSSession.ReturnValues.Success)
			{
				m_manager.IncrementCounter(PCID.MssContentPICTSSessionClosed, m_feedersGroupType, 1);
			}
			else
			{
				m_manager.IncrementCounter(PCID.MssContentPICTSSessionLost, m_feedersGroupType, 1);
			}
			m_session = null;
		}
		catch (Exception ex2)
		{
			ULS.SendTraceTag(4072031u, ULSCat.msoulscat_SEARCH_ContentPI, ULSTraceLevel.High, "CSSFeeder::CheckForProblems exception when closing session {0}, ignored message = {1} ", id, ex2.Message);
			return;
		}
		finally
		{
			m_rwlSession.ExitWriteLock();
		}
		if (GetWriterLock(m_rwlFeedingGroupIDtoSubmittedDocuments))
		{
			return;
		}
		try
		{
			foreach (KeyValuePair<long, CTSDocument> feedingGroupIDtoSubmittedDocument2 in m_FeedingGroupIDtoSubmittedDocuments)
			{
				if (cTSDocument == null)
				{
					if (feedingGroupIDtoSubmittedDocument2.Value.NumberRetries_SessionTimedOut < m_manager.NumberOfRetriesTimedOutSession)
					{
						feedingGroupIDtoSubmittedDocument2.Value.NumberRetries_SessionTimedOut++;
						m_manager.IncrementCounter(PCID.MssContentPIRetriesLostDocuments, m_feedersGroupType, 1);
						m_manager.ResubmitDocument(feedingGroupIDtoSubmittedDocument2.Value, m_feedersGroupType, m_wcfSettings.Flow);
					}
					else
					{
						m_manager.IncrementCounter(PCID.MssContentPIDocumentsLost, m_feedersGroupType, 1);
						SendCallback(feedingGroupIDtoSubmittedDocument2.Value.DocID, success: false, transient: true, failedInCTSMessage, failedInCTS);
					}
				}
				else if (feedingGroupIDtoSubmittedDocument2.Value == cTSDocument)
				{
					if (feedingGroupIDtoSubmittedDocument2.Value.NumberRetries_DocumentTimedOut < m_manager.NumberOfRetriesTimedOutDocument)
					{
						feedingGroupIDtoSubmittedDocument2.Value.NumberRetries_DocumentTimedOut++;
						m_manager.IncrementCounter(PCID.MssContentPIRetriesLostDocuments, m_feedersGroupType, 1);
						m_manager.ResubmitDocument(feedingGroupIDtoSubmittedDocument2.Value, m_feedersGroupType, m_wcfSettings.Flow);
					}
					else
					{
						m_manager.IncrementCounter(PCID.MssContentPIDocumentsLost, m_feedersGroupType, 1);
						SendCallback(feedingGroupIDtoSubmittedDocument2.Value.DocID, success: false, transient: true, failedInCTSMessage, failedInCTS);
					}
				}
				else if (feedingGroupIDtoSubmittedDocument2.Value.NumberRetries_SubmittedWithTimedOutDoc < m_manager.NumberOfRetriesSubmittedWithTimedOutDocument)
				{
					feedingGroupIDtoSubmittedDocument2.Value.NumberRetries_SubmittedWithTimedOutDoc++;
					m_manager.IncrementCounter(PCID.MssContentPIRetriesLostDocuments, m_feedersGroupType, 1);
					m_manager.ResubmitDocument(feedingGroupIDtoSubmittedDocument2.Value, m_feedersGroupType, m_wcfSettings.Flow);
				}
				else
				{
					m_manager.IncrementCounter(PCID.MssContentPIDocumentsLost, m_feedersGroupType, 1);
					SendCallback(feedingGroupIDtoSubmittedDocument2.Value.DocID, success: false, transient: true, failedInCTSMessage, CSSFeedersManager.CONTENTPI_E_RETRY);
				}
			}
			m_manager.IncrementCounter(PCID.MssContentPIItemsSubmitted, m_feedersGroupType, -m_FeedingGroupIDtoSubmittedDocuments.Count);
			m_FeedingGroupIDtoSubmittedDocuments.Clear();
		}
		catch (Exception ex3)
		{
			ULS.SendTraceTag(4072032u, ULSCat.msoulscat_SEARCH_ContentPI, ULSTraceLevel.High, "CSSFeeder::CheckForProblems exception when resubmitting documents, ignored message = {0} ", ex3.Message);
		}
		finally
		{
			m_rwlFeedingGroupIDtoSubmittedDocuments.ExitWriteLock();
		}
	}

	private void Connect()
	{
		if (m_numberCreateSessionAttempts >= m_maxNumberCreateSessionAttempts || m_CSSConnection == null || m_CSSConnection.Service == null || m_CSSConnection.State == CommunicationState.Faulted || m_CSSConnection.State == CommunicationState.Closing || m_CSSConnection.State == CommunicationState.Closed)
		{
			if (m_numberCreateSessionAttempts >= m_maxNumberCreateSessionAttempts)
			{
				ULS.SendTraceTag(4072033u, ULSCat.msoulscat_SEARCH_ContentPI, ULSTraceLevel.High, "CSSFeeder::Connect : the system made {0} attempts to connect to current CSS, switching to next one", m_maxNumberCreateSessionAttempts);
			}
			m_numberCreateSessionAttempts = 0;
			if (m_session != null)
			{
				if (GetWriterLock(m_rwlSession))
				{
					return;
				}
				try
				{
					if (m_session != null)
					{
						m_session.ConnectionLost = true;
					}
				}
				finally
				{
					m_rwlSession.ExitWriteLock();
				}
			}
			ConnectToCSS();
			if (m_CSSConnection == null)
			{
				return;
			}
		}
		if (GetWriterLock(m_rwlSession))
		{
			return;
		}
		if (GetWriterLock(m_rwlFeedingGroupIDtoSubmittedDocuments))
		{
			m_rwlSession.ExitWriteLock();
			return;
		}
		try
		{
			if (m_session != null && m_session.ConnectionLost)
			{
				m_manager.IncrementCounter(PCID.MssContentPICTSSessionRefresh, m_feedersGroupType, 1);
				switch (m_session.RefreshSession(m_CSSConnection))
				{
				case CTSSession.ReturnValues.NotInitialized:
					m_numberCreateSessionAttempts = m_maxNumberCreateSessionAttempts;
					m_session.ConnectionLost = true;
					return;
				default:
					if (m_session.Close() == CTSSession.ReturnValues.Success)
					{
						m_manager.IncrementCounter(PCID.MssContentPICTSSessionClosed, m_feedersGroupType, 1);
					}
					else
					{
						m_manager.IncrementCounter(PCID.MssContentPICTSSessionLost, m_feedersGroupType, 1);
					}
					m_session = null;
					foreach (KeyValuePair<long, CTSDocument> feedingGroupIDtoSubmittedDocument in m_FeedingGroupIDtoSubmittedDocuments)
					{
						if (feedingGroupIDtoSubmittedDocument.Value.NumberRetries_SessionTimedOut < m_manager.NumberOfRetriesTimedOutSession)
						{
							feedingGroupIDtoSubmittedDocument.Value.NumberRetries_SessionTimedOut++;
							m_manager.IncrementCounter(PCID.MssContentPIRetriesLostDocuments, m_feedersGroupType, 1);
							m_manager.ResubmitDocument(feedingGroupIDtoSubmittedDocument.Value, m_feedersGroupType, m_wcfSettings.Flow);
						}
						else
						{
							m_manager.IncrementCounter(PCID.MssContentPIDocumentsLost, m_feedersGroupType, 1);
							SendCallback(feedingGroupIDtoSubmittedDocument.Value.DocID, success: false, transient: true, failedInCTSMessage, failedInCTS);
						}
					}
					m_manager.IncrementCounter(PCID.MssContentPIItemsSubmitted, m_feedersGroupType, -m_FeedingGroupIDtoSubmittedDocuments.Count);
					m_FeedingGroupIDtoSubmittedDocuments.Clear();
					break;
				case CTSSession.ReturnValues.Success:
					break;
				}
			}
			if (m_session == null)
			{
				try
				{
					m_session = new CTSSession();
					if (m_session == null)
					{
						throw new OutOfMemoryException();
					}
					if (m_session.Init(m_CSSConnection, m_wcfSettings, m_manager.CSSNodes[m_CSSIndex].ToString(), m_manager.SizeOfOutstandingDocumentsPerFlowInMegs * 1024 * 1024) != CTSSession.ReturnValues.Success)
					{
						throw new CommunicationException();
					}
					m_manager.IncrementCounter(PCID.MssContentPICTSSessionCreated, m_feedersGroupType, 1);
				}
				catch (Exception)
				{
					m_numberCreateSessionAttempts++;
					m_session = null;
				}
			}
		}
		catch (Exception ex2)
		{
			ULS.SendTraceTag(4072034u, ULSCat.msoulscat_SEARCH_ContentPI, ULSTraceLevel.High, "CSSFeeder::Connect: exception has been caught : {0}", CSSFeedersManager.GetExceptionMessage(ex2));
		}
		finally
		{
			m_rwlSession.ExitWriteLock();
			m_rwlFeedingGroupIDtoSubmittedDocuments.ExitWriteLock();
		}
		if (m_session != null && !m_session.ConnectionLost)
		{
			m_manager.ReportConnectionToCSS(success: true, m_manager.CSSNodes[m_CSSIndex].ToString());
			m_numberCreateSessionAttempts = 0;
		}
	}

	private bool PickNewBatchToSubmit()
	{
		if (GetWriterLock(m_rwlCurrentBatch))
		{
			return false;
		}
		try
		{
			m_currentBatch = m_manager.GetBatchToSubmit(m_feedersGroupType);
			if (m_currentBatch == null)
			{
				return false;
			}
			m_currentBatchSizeInBytes = 0L;
			for (int i = 0; i < m_currentBatch.Count; i++)
			{
				m_currentBatchSizeInBytes += m_currentBatch[i].SizeInBytes;
			}
		}
		finally
		{
			m_rwlCurrentBatch.ExitWriteLock();
		}
		return true;
	}

	private bool SubmitCurrentBatch()
	{
		//IL_02a0: Unknown result type (might be due to invalid IL or missing references)
		//IL_02a7: Expected O, but got Unknown
		List<FeedingDocument> list = new List<FeedingDocument>();
		SetPerfValue(PerfValues.BatchCount, m_currentBatch.Count);
		SetPerfValue(PerfValues.BatchSizeInBytes, (int)m_currentBatchSizeInBytes);
		m_manager.IncrementCounter(PCID.MssContentPIMetadataBytes, m_feedersGroupType, (int)m_currentBatchSizeInBytes);
		if (GetReaderLock(m_rwlSession))
		{
			return false;
		}
		if (GetReaderLock(m_rwlCurrentBatch))
		{
			m_rwlSession.ExitReadLock();
			return false;
		}
		try
		{
			if (m_currentBatch == null)
			{
				return false;
			}
			if (m_session == null || m_session.ConnectionLost)
			{
				return false;
			}
			foreach (CTSDocument item in m_currentBatch)
			{
				if (m_session.GetOperationId(item.Operation, out var operationId) != CTSSession.ReturnValues.Success)
				{
					ULS.SendTraceTag(4072035u, ULSCat.msoulscat_SEARCH_ContentPI, ULSTraceLevel.High, "CSSFeeder::Run : document {0} has operation {1} not supported by session", item.DocID, item.Operation);
					m_manager.IncrementCounter(PCID.MssContentPIDocumentsFailedInSubmit, m_feedersGroupType, 1);
					SendCallback(item.DocID, success: false, transient: true, failedSubmitMessage, failedSubmitCode);
				}
				else if (item.FeedingDocument == null)
				{
					ULS.SendTraceTag(4072064u, ULSCat.msoulscat_SEARCH_ContentPI, ULSTraceLevel.High, "CSSFeeder::Run : document {0} has FeedingDocument==null", item.DocID);
					m_manager.IncrementCounter(PCID.MssContentPIDocumentsFailedInSubmit, m_feedersGroupType, 1);
					SendCallback(item.DocID, success: false, transient: true, failedSubmitMessage, failedSubmitCode);
				}
				else
				{
					item.FeedingDocument.OperationId = operationId;
					list.Add(item.FeedingDocument);
					ULS.SendTraceTag(4072065u, ULSCat.msoulscat_SEARCH_ContentPI, ULSTraceLevel.Verbose, "CSSFeeder::SubmitCurrentBatch: submitting document doc id {0}; doc size {1}; ", item.DocID, item.SizeInBytes);
					item.AbandonFeedingDocument();
				}
			}
		}
		catch (Exception ex)
		{
			ULS.SendTraceTag(4072066u, ULSCat.msoulscat_SEARCH_ContentPI, ULSTraceLevel.High, "CSSFeeder::SubmitCurrentBatch: exception was caught : {0}", CSSFeedersManager.GetExceptionMessage(ex));
		}
		finally
		{
			m_rwlCurrentBatch.ExitReadLock();
			m_rwlSession.ExitReadLock();
		}
		if (m_manager.SkipSubmit)
		{
			foreach (CTSDocument item2 in m_currentBatch)
			{
				Message val = new Message();
				val.MessageText = "Skipped submitting the item";
				val.MessageType = (MessageType)0;
				Message message = val;
				SendCallback(item2.DocID, success: true, transient: false, message, 0u);
				m_manager.IncrementCounter(PCID.MssContentPIItemsDone, m_feedersGroupType, 1);
			}
			TimeSpan pollTimeout = TimeSpan.FromSeconds(0.0);
			if (m_session.PollCallbacks(pollTimeout, out var _) == CTSSession.ReturnValues.Success)
			{
				ReportPingSession(bSubmit: false);
			}
			m_currentBatch = null;
			return true;
		}
		SubmitResult submitResult = null;
		if (GetReaderLock(m_rwlSession))
		{
			return false;
		}
		DateTime utcNow = DateTime.UtcNow;
		try
		{
			if (m_session == null || m_session.ConnectionLost)
			{
				return false;
			}
			for (int i = 0; i < m_manager.NumberOfSubmitAttempts; i++)
			{
				DateTime utcNow2 = DateTime.UtcNow;
				CTSSession.ReturnValues returnValues = m_session.SubmitBatch(list, out submitResult);
				if (returnValues != CTSSession.ReturnValues.Success || submitResult == null)
				{
					ULS.SendTraceTag(4072067u, ULSCat.msoulscat_SEARCH_ContentPI, ULSTraceLevel.Verbose, "CSSFeeder::Run : SubmitBatch failed");
					if (returnValues == CTSSession.ReturnValues.NotInitialized)
					{
						ULS.SendTraceTag(4072068u, ULSCat.msoulscat_SEARCH_ContentPI, ULSTraceLevel.High, "CSSFeeder::Run : SubmitBatch failed with ReturnValues.NotInitialized");
						break;
					}
					SetPerfValue(PerfValues.FailedSubmitBatchInMS, (int)(DateTime.UtcNow - utcNow2).TotalMilliseconds);
					if (returnValues == CTSSession.ReturnValues.TimeOut)
					{
						m_numberTimeoutExceptions++;
						m_manager.IncrementCounter(PCID.MssContentPITimeoutExceptions, m_feedersGroupType, 1);
					}
					continue;
				}
				SetPerfValue(PerfValues.SuccessfulSubmitBatchInMS, (int)(DateTime.UtcNow - utcNow2).TotalMilliseconds);
				break;
			}
		}
		catch (Exception ex2)
		{
			ULS.SendTraceTag(4072069u, ULSCat.msoulscat_SEARCH_ContentPI, ULSTraceLevel.High, "CSSFeeder::SubmitCurrentBatch: exception was caught : {0}", CSSFeedersManager.GetExceptionMessage(ex2));
		}
		finally
		{
			m_rwlSession.ExitReadLock();
		}
		SetPerfValue(PerfValues.SubmitBatchInMS, (int)(DateTime.UtcNow - utcNow).TotalMilliseconds);
		if (GetWriterLock(m_rwlCurrentBatch))
		{
			return false;
		}
		try
		{
			if (submitResult == null)
			{
				if (m_currentBatch.Count > 1)
				{
					foreach (CTSDocument item3 in m_currentBatch)
					{
						List<CTSDocument> list2 = new List<CTSDocument>();
						list2.Add(item3);
						m_manager.IncrementCounter(PCID.MssContentPIBatchesSingleDocument, m_feedersGroupType, 1);
						m_manager.IncrementCounter(PCID.MssContentPIDocumentsRetriesAfterFailedSubmit, m_feedersGroupType, 1);
						m_manager.SubmitBatch(list2, m_feedersGroupType);
					}
				}
				else if (m_currentBatch[0].NumberSubmitAttempts < m_manager.NumberOfSubmitRetries)
				{
					List<CTSDocument> list3 = new List<CTSDocument>();
					list3.Add(m_currentBatch[0]);
					m_manager.IncrementCounter(PCID.MssContentPIBatchesSingleDocument, m_feedersGroupType, 1);
					m_manager.IncrementCounter(PCID.MssContentPIDocumentsRetriesAfterFailedSubmit, m_feedersGroupType, 1);
					m_manager.SubmitBatch(list3, m_feedersGroupType);
				}
				else
				{
					m_manager.IncrementCounter(PCID.MssContentPIDocumentsFailedInSubmit, m_feedersGroupType, 1);
					SendCallback(m_currentBatch[0].DocID, success: false, transient: true, failedSubmitMessage, failedSubmitCode);
				}
			}
			else
			{
				if (GetReaderLock(m_rwlSession))
				{
					return false;
				}
				if (GetWriterLock(m_rwlFeedingGroupIDtoSubmittedDocuments))
				{
					m_rwlSession.ExitReadLock();
					return false;
				}
				try
				{
					if (m_session == null || m_session.ConnectionLost)
					{
						return false;
					}
					ReportPingSession(bSubmit: true);
					long num = submitResult.FirstFeedingGroupId;
					DateTime utcNow3 = DateTime.UtcNow;
					foreach (CTSDocument item4 in m_currentBatch)
					{
						item4.SubmitTime = utcNow3;
						m_FeedingGroupIDtoSubmittedDocuments.Add(num, item4);
						m_EverSubmittedItem = true;
						m_manager.ReportSubmit();
						num++;
					}
					m_session.MaxOutstandingDocumentsSizeInBytes = m_manager.SizeOfOutstandingDocumentsPerFlowInMegs * 1024 * 1024 * submitResult.NumberOfActiveFlows;
					if (submitResult.NumberOfActiveFlows == 0)
					{
						ULS.SendTraceTag(4072070u, ULSCat.msoulscat_SEARCH_ContentPI, ULSTraceLevel.High, "CSSFeeder::SubmitCurrentBatch: submitResult.NumberOfActiveFlows == 0 for session {0} ", m_session.Id);
					}
					m_manager.IncrementCounter(PCID.MssContentPIItemsSubmitted, m_feedersGroupType, m_currentBatch.Count);
				}
				finally
				{
					m_rwlFeedingGroupIDtoSubmittedDocuments.ExitWriteLock();
					m_rwlSession.ExitReadLock();
				}
			}
			m_currentBatch = null;
		}
		finally
		{
			m_rwlCurrentBatch.ExitWriteLock();
		}
		if (submitResult != null)
		{
			if (GetReaderLock(m_rwlSession))
			{
				return false;
			}
			try
			{
				if (m_session == null || m_session.ConnectionLost)
				{
					return false;
				}
				if (m_session.OutstandingDocumentsSizeInBytes == 0)
				{
					m_session.LastCallbackTime = DateTime.UtcNow;
				}
				m_session.OutstandingDocumentsSizeInBytes += m_currentBatchSizeInBytes;
				m_session.LastSubmitTime = DateTime.UtcNow;
			}
			catch (Exception ex3)
			{
				ULS.SendTraceTag(4072071u, ULSCat.msoulscat_SEARCH_ContentPI, ULSTraceLevel.High, "CSSFeeder::SubmitCurrentBatch: exception was caught when updating statistics: {0} ", ex3.Message);
			}
			finally
			{
				m_rwlSession.ExitReadLock();
			}
			if (submitResult.Callbacks != null)
			{
				ProcessCallbacks(submitResult.Callbacks);
			}
		}
		return true;
	}

	private void Run()
	{
		try
		{
			while (!terminateEvent.WaitOne(0))
			{
				if (m_session == null || m_session.ConnectionLost)
				{
					ULS.SendTraceTag(4072072u, ULSCat.msoulscat_SEARCH_ContentPI, ULSTraceLevel.High, "CSSFeeder::Run: session is not recreated or lost connection - reconnecting");
					Connect();
					if (m_session == null || m_session.ConnectionLost)
					{
						continue;
					}
				}
				bool flag = true;
				if (m_currentBatch == null)
				{
					PickNewBatchToSubmit();
				}
				if (m_currentBatch != null)
				{
					flag = false;
					if (GetReaderLock(m_rwlSession))
					{
						continue;
					}
					if (m_session == null || m_session.ConnectionLost)
					{
						m_rwlSession.ExitReadLock();
						continue;
					}
					bool flag2 = (double)(m_session.OutstandingDocumentsSizeInBytes + m_currentBatchSizeInBytes) < (double)m_session.MaxOutstandingDocumentsSizeInBytes * SizeCoefficient || m_session.OutstandingDocumentsSizeInBytes == 0;
					m_rwlSession.ExitReadLock();
					if (flag2)
					{
						SubmitCurrentBatch();
					}
					else
					{
						ULS.SendTraceTag(4072073u, ULSCat.msoulscat_SEARCH_ContentPI, ULSTraceLevel.VerboseEx, "CSSFeeder::Run : session has queue limit reached");
						terminateEvent.WaitOne(500);
					}
				}
				else
				{
					terminateEvent.WaitOne(3000);
				}
				if (GetReaderLock(m_rwlFeedingGroupIDtoSubmittedDocuments))
				{
					continue;
				}
				int count = m_FeedingGroupIDtoSubmittedDocuments.Count;
				m_rwlFeedingGroupIDtoSubmittedDocuments.ExitReadLock();
				if (count > 0 || flag)
				{
					if (count > 0)
					{
						flag = false;
					}
					if (GetReaderLock(m_rwlSession))
					{
						continue;
					}
					try
					{
						if (m_session != null && !m_session.ConnectionLost)
						{
							DateTime utcNow = DateTime.UtcNow;
							TimeSpan pollTimeout = TimeSpan.FromSeconds(0.0);
							if (m_session.PollCallbacks(pollTimeout, out var callbacks) == CTSSession.ReturnValues.Success)
							{
								SetPerfValue(PerfValues.PollCallbacksInMS, (int)(DateTime.UtcNow - utcNow).TotalMilliseconds);
								ReportPingSession(bSubmit: false);
								ProcessCallbacks(callbacks);
								goto IL_0242;
							}
						}
					}
					catch (Exception ex)
					{
						ULS.SendTraceTag(4072074u, ULSCat.msoulscat_SEARCH_ContentPI, ULSTraceLevel.High, "CSSFeeder::Run: exception was caught while polling for callbacks: {0}", CSSFeedersManager.GetExceptionMessage(ex));
						goto IL_0242;
					}
					finally
					{
						m_rwlSession.ExitReadLock();
					}
					continue;
				}
				goto IL_0242;
				IL_0242:
				if (flag)
				{
					m_idleCounter++;
					terminateEvent.WaitOne(100);
				}
				else
				{
					m_idleCounter = 0;
				}
			}
		}
		catch (Exception ex2)
		{
			ULS.SendTraceTag(4072075u, ULSCat.msoulscat_SEARCH_ContentPI, ULSTraceLevel.High, string.Format(CultureInfo.InvariantCulture, "CSSFeeder::Run throw unexpected exception, message = {0}", new object[1] { ex2.Message }));
			m_idleCounter = 2147483646;
		}
	}

	private void ProcessCallbacks(IList<Callback> callbacks)
	{
		//IL_0291: Unknown result type (might be due to invalid IL or missing references)
		//IL_0297: Invalid comparison between Unknown and I4
		//IL_0235: Unknown result type (might be due to invalid IL or missing references)
		//IL_023b: Invalid comparison between Unknown and I4
		//IL_052b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0531: Invalid comparison between Unknown and I4
		//IL_0302: Unknown result type (might be due to invalid IL or missing references)
		//IL_0308: Invalid comparison between Unknown and I4
		//IL_030c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0312: Invalid comparison between Unknown and I4
		if (GetReaderLock(m_rwlSession))
		{
			return;
		}
		if (GetWriterLock(m_rwlFeedingGroupIDtoSubmittedDocuments))
		{
			m_rwlSession.ExitReadLock();
			return;
		}
		try
		{
			if (m_session == null || m_session.ConnectionLost)
			{
				return;
			}
			DateTime utcNow = DateTime.UtcNow;
			int num = 0;
			foreach (Callback callback in callbacks)
			{
				CTSDocument cTSDocument = null;
				try
				{
					cTSDocument = m_FeedingGroupIDtoSubmittedDocuments[callback.FeedingGroupId];
					m_FeedingGroupIDtoSubmittedDocuments.Remove(callback.FeedingGroupId);
					num++;
				}
				catch (KeyNotFoundException)
				{
					ULS.SendTraceTag(4072076u, ULSCat.msoulscat_SEARCH_ContentPI, ULSTraceLevel.High, string.Format(CultureInfo.InvariantCulture, "CSSFeeder::Run : receiving duplicate callbacks for feedingGroupId = {0}", new object[1] { callback.FeedingGroupId }));
					continue;
				}
				SetPerfValue(PerfValues.CallbackInMS, (int)(utcNow - cTSDocument.SubmitTime).TotalMilliseconds);
				m_manager.ReportCallback();
				m_session.LastCallbackTime = utcNow;
				m_session.OutstandingDocumentsSizeInBytes -= cTSDocument.SizeInBytes;
				if (callback.CallbackTypeId != 0 && callback.CallbackTypeId != 1)
				{
					ULS.SendTraceTag(4072077u, ULSCat.msoulscat_SEARCH_ContentPI, ULSTraceLevel.High, "CSSFeeder::Run : received unsupported callback type callbackid = {0} for document {1}", callback.CallbackTypeId, cTSDocument.DocID);
					SendCallback(cTSDocument.DocID, success: false, transient: false, failedUnknownCallbackTypeMessage, failedUnknownCallbackType);
				}
				bool flag = callback.CallbackTypeId == 0;
				if (!flag && (IsInfiniteRetryError(callback.ErrorId) || IsRetryError(callback.ErrorId)))
				{
					if (cTSDocument.NumberRetries_InfiniteRetryError < m_manager.NumberOfRetriesInPluginInfiniteRetryErrors)
					{
						m_manager.ResubmitDocument(cTSDocument, m_feedersGroupType, m_wcfSettings.Flow);
						m_manager.IncrementCounter(PCID.MssContentPIDocumentsRetriesAfterTransientError, m_feedersGroupType, 1);
						cTSDocument.NumberRetries_InfiniteRetryError++;
					}
					else
					{
						uint errorID = CssErrorIdMap.MapCallback(callback);
						SendCallback(cTSDocument.DocID, callback.CallbackTypeId == 0, (int)callback.TransienceLevel == 1, callback.Messages, errorID, callback.HostName, callback.NodeName);
						m_manager.IncrementCounter(PCID.MssContentPIItemsDone, m_feedersGroupType, 1);
						m_manager.IncrementCounter(PCID.MssContentPIDocumentsFailedCallback, m_feedersGroupType, 1);
					}
					continue;
				}
				if (!flag && (int)callback.TransienceLevel == 1 && cTSDocument.NumberRetries_Transient < m_manager.NumberOfRetriesTransientErrors)
				{
					cTSDocument.NumberRetries_Transient++;
					m_manager.IncrementCounter(PCID.MssContentPIDocumentsRetriesAfterTransientError, m_feedersGroupType, 1);
					string text = string.Empty;
					if (callback.Messages != null)
					{
						foreach (Message message in callback.Messages)
						{
							if ((int)message.MessageType == 1 || (int)message.MessageType == 2)
							{
								text = text + message.MessageText + "; ";
							}
						}
					}
					string text2 = string.Format(CultureInfo.InvariantCulture, "CSSFeeder::ProcessCallbacks: Document {0} failed with transient error. Error messages: {1}", new object[2] { cTSDocument.DocID, text });
					if (!string.IsNullOrEmpty(callback.HostName))
					{
						text2 = text2 + "  hostName = " + callback.HostName;
					}
					if (!string.IsNullOrEmpty(callback.NodeName))
					{
						text2 = text2 + "  nodeName = " + callback.NodeName;
					}
					ULS.SendTraceTag(4072078u, ULSCat.msoulscat_SEARCH_ContentPI, ULSTraceLevel.High, text2);
					m_manager.ResubmitDocument(cTSDocument, m_feedersGroupType, m_wcfSettings.Flow);
					continue;
				}
				if (!flag)
				{
					m_manager.IncrementCounter(PCID.MssContentPIDocumentsFailedCallback, m_feedersGroupType, 1);
				}
				uint errorID2 = CssErrorIdMap.MapCallback(callback);
				if (callback.CallbackTypeId == 0)
				{
					TimeStampManager flowTimings = callback.FlowTimings;
					if (!string.IsNullOrEmpty(m_manager.ComponentName) && flowTimings != null)
					{
						int num2 = 0;
						int num3 = (int)(flowTimings.EndTime - flowTimings.StartTime).TotalMilliseconds;
						if (flowTimings.SubTimings.ContainsKey("Indexing/MarsWriter"))
						{
							num2 = (int)(flowTimings.SubTimings["Indexing/MarsWriter"].EndTime - flowTimings.SubTimings["Indexing/MarsWriter"].StartTime).TotalMilliseconds;
						}
						int num4 = num3 - num2;
						if (num4 < 0)
						{
							ULS.SendTraceTag(4072079u, ULSCat.msoulscat_SEARCH_ContentPI, ULSTraceLevel.High, "CSSFeeder::ProcessCallbacks: Unexpected instrumentation values. Total Time = " + num3 + ", Indexing/MarsWriter = " + num2);
						}
						else
						{
							ULSEvent.eventCrawlMonitoring.Send(cTSDocument.CorrelationId, 6, num4, 7, num2, 0, 0, 0, 0);
						}
					}
				}
				SendCallback(cTSDocument.DocID, callback.CallbackTypeId == 0, (int)callback.TransienceLevel == 1, callback.Messages, errorID2, callback.HostName, callback.NodeName);
				m_manager.IncrementCounter(PCID.MssContentPIItemsDone, m_feedersGroupType, 1);
			}
			m_manager.IncrementCounter(PCID.MssContentPIItemsSubmitted, m_feedersGroupType, -num);
		}
		catch (Exception ex2)
		{
			ULS.SendTraceTag(4072080u, ULSCat.msoulscat_SEARCH_ContentPI, ULSTraceLevel.High, "CSSFeeder::ProcessCallbacks: exception was caught : {0}", CSSFeedersManager.GetExceptionMessage(ex2));
		}
		finally
		{
			m_rwlFeedingGroupIDtoSubmittedDocuments.ExitWriteLock();
			m_rwlSession.ExitReadLock();
		}
	}

	public static bool IsRetryError(int errorID)
	{
		if (errorID == 3011)
		{
			return true;
		}
		return false;
	}

	public static bool IsInfiniteRetryError(int errorID)
	{
		if (errorID == 3101 || errorID == 3105 || errorID == 3130 || errorID == 700002 || errorID == 800000 || errorID == 800009)
		{
			return true;
		}
		return false;
	}

	private bool GetWriterLock(ReaderWriterLockSlim rwlock)
	{
		if (terminateEvent.WaitOne(0))
		{
			return true;
		}
		rwlock.TryEnterWriteLock(-1);
		if (terminateEvent.WaitOne(0))
		{
			rwlock.ExitWriteLock();
			return true;
		}
		return false;
	}

	private bool GetReaderLock(ReaderWriterLockSlim rwlock)
	{
		if (terminateEvent.WaitOne(0))
		{
			return true;
		}
		rwlock.TryEnterReadLock(-1);
		if (terminateEvent.WaitOne(0))
		{
			rwlock.ExitReadLock();
			return true;
		}
		return false;
	}

	internal void DumpSessionsStatistics()
	{
		if (GetReaderLock(m_rwlSession))
		{
			return;
		}
		if (GetReaderLock(m_rwlFeedingGroupIDtoSubmittedDocuments))
		{
			m_rwlSession.ExitReadLock();
			return;
		}
		try
		{
			if (m_session != null && !m_session.ConnectionLost)
			{
				if (m_session.MaxOutstandingDocumentsSizeInBytes > 0)
				{
					ULS.SendTraceTag(4072081u, ULSCat.msoulscat_SEARCH_ContentPI, ULSTraceLevel.Verbose, "CSSFeeder statistics: session : {0};  # items submitted {1}; buffer used {2} %, last callback = {3}; is connection lost = {4}", m_session.Id, m_FeedingGroupIDtoSubmittedDocuments.Count, (int)(100 * m_session.OutstandingDocumentsSizeInBytes / m_session.MaxOutstandingDocumentsSizeInBytes), m_session.LastCallbackTime, m_session.ConnectionLost);
				}
				else
				{
					ULS.SendTraceTag(4072082u, ULSCat.msoulscat_SEARCH_ContentPI, ULSTraceLevel.High, "CSSFeeder statistics: session : {0};  ZERO BUFFER SIZE! # items submitted {1}; last callback = {2}; is connection lost = {3}", m_session.Id, m_FeedingGroupIDtoSubmittedDocuments.Count, m_session.LastCallbackTime, m_session.ConnectionLost);
				}
			}
		}
		catch (Exception ex)
		{
			ULS.SendTraceTag(4072083u, ULSCat.msoulscat_SEARCH_ContentPI, ULSTraceLevel.High, "CSSFeeder::DumpSessionsStatistics: exception was caught : {0} ", ex.Message);
		}
		finally
		{
			m_rwlFeedingGroupIDtoSubmittedDocuments.ExitReadLock();
			m_rwlSession.ExitReadLock();
		}
	}

	internal string ItemStatus(int docID)
	{
		if (GetReaderLock(m_rwlFeedingGroupIDtoSubmittedDocuments))
		{
			return string.Empty;
		}
		try
		{
			foreach (CTSDocument value in m_FeedingGroupIDtoSubmittedDocuments.Values)
			{
				if (value.DocID == CSSFeedersManager.ProtocolPrefix + docID)
				{
					return "Document has been submitted at " + value.SubmitTime.ToString();
				}
			}
		}
		finally
		{
			m_rwlFeedingGroupIDtoSubmittedDocuments.ExitReadLock();
		}
		return string.Empty;
	}

	internal void Ping()
	{
		m_idleCounter = 0;
	}

	internal void ReportPingSession(bool bSubmit)
	{
		if (!((DateTime.UtcNow - m_lastPingReportTime).TotalSeconds < (double)m_PingReportInterval))
		{
			m_lastPingReportTime = DateTime.UtcNow;
			if (bSubmit)
			{
				ULS.SendTraceTag(4072084u, ULSCat.msoulscat_SEARCH_ContentPI, ULSTraceLevel.Medium, "CSSFeeder::ReportPingSession: the session {0} has been pinged by SubmitBatch", m_session.Id);
			}
			else
			{
				ULS.SendTraceTag(4072085u, ULSCat.msoulscat_SEARCH_ContentPI, ULSTraceLevel.Medium, "CSSFeeder::ReportPingSession: the session {0} has been pinged by PollCallbacks", m_session.Id);
			}
		}
	}

	private void SetPerfValue(PerfValues valueID, int value)
	{
		lock (m_lastN_Values[(int)valueID])
		{
			m_lastN_Values[(int)valueID].Add(value);
			if (m_lastN_Values[(int)valueID].Count > N)
			{
				m_lastN_Values[(int)valueID].RemoveAt(0);
			}
			m_all_Values[(int)valueID] += value;
			all_Values_Counters[(int)valueID]++;
		}
	}

	private static int GetAverageValue(List<int> values)
	{
		lock (values)
		{
			if (values.Count > 0)
			{
				int num = 0;
				foreach (int value in values)
				{
					num += value;
				}
				return num / values.Count;
			}
			return 0;
		}
	}

	internal int GetAveragePerfValue_Recent(int valueID)
	{
		return GetAverageValue(m_lastN_Values[valueID]);
	}

	internal int GetAveragePerfValue(int valueID)
	{
		if (all_Values_Counters[valueID] > 0)
		{
			return (int)(m_all_Values[valueID] / all_Values_Counters[valueID]);
		}
		return 0;
	}
}
