using System;
using System.Collections.Generic;
using System.Globalization;
using System.Threading;
using Microsoft.Office.Access.Services.BackgroundTasks;
using Microsoft.Office.Access.Services.DataServer.Operations;
using Microsoft.Office.Access.Services.Host;
using Microsoft.Office.Access.Services.OM;
using Microsoft.Office.Access.Services.WebService;
using Microsoft.Office.Server.Diagnostics;

namespace Microsoft.Office.Access.Services.DataServer;

internal sealed class SessionManager : IEvictableItemCollection
{
	internal delegate void ProcessSessionDelegate(Session session);

	internal sealed class OngoingRequestInfo
	{
		private SessionId m_sessionId;

		private CommandResult m_commandResult;

		private Exception m_exception;

		private TimeStamp m_timeStamp = new TimeStamp(stamp: true);

		private UserOperation m_originalUserOperation;

		internal SessionId SessionId
		{
			get
			{
				return m_sessionId;
			}
			set
			{
				m_sessionId = value;
			}
		}

		internal CommandResult CommandResult
		{
			get
			{
				return m_commandResult;
			}
			set
			{
				m_commandResult = value;
			}
		}

		internal Exception Exception
		{
			get
			{
				return m_exception;
			}
			set
			{
				m_exception = value;
			}
		}

		internal TimeStamp TimeStamp => m_timeStamp;

		internal UserOperation OriginalUserOperation => m_originalUserOperation;

		internal OngoingRequestInfo(UserOperation originalUserOperation)
		{
			m_originalUserOperation = originalUserOperation;
		}

		public override string ToString()
		{
			return string.Format(CultureInfo.InvariantCulture, "UserOp={0}, TimeStamp={1}, CommandResult={2}, Exception={3}", m_originalUserOperation, m_timeStamp, (m_commandResult != null) ? m_commandResult.ToString() : "null", (m_exception != null) ? m_exception.ToString() : "null");
		}
	}

	private sealed class RecycledSessionInfo
	{
		internal sealed class ReverseComparer : IComparer<RecycledSessionInfo>
		{
			public int Compare(RecycledSessionInfo x, RecycledSessionInfo y)
			{
				if (x.Session.IsResponsive && !y.Session.IsResponsive)
				{
					return 1;
				}
				if (!x.Session.IsResponsive && y.Session.IsResponsive)
				{
					return -1;
				}
				if (x.m_lastAccessedAge > y.m_lastAccessedAge)
				{
					return -1;
				}
				if (x.m_lastAccessedAge < y.m_lastAccessedAge)
				{
					return 1;
				}
				return 0;
			}
		}

		private static readonly ReverseComparer s_recycledSessionInfoReverseComparer = new ReverseComparer();

		private TimeSpan m_lastAccessedAge;

		private Session m_session;

		internal static IComparer<RecycledSessionInfo> RecycledSessionInfoReversesComparer => s_recycledSessionInfoReverseComparer;

		internal Session Session => m_session;

		internal RecycledSessionInfo(TimeSpan lastAccessedAge, Session session)
		{
			m_lastAccessedAge = lastAccessedAge;
			m_session = session;
		}
	}

	private const int MaxPermissionVerificationThreadCount = 10;

	private const int UsageUpdateIntervalMinutes = 1;

	private static readonly char[] WorkbookUrlTrimChars = new char[1] { '/' };

	private Dictionary<SessionId, SessionSite> m_sessionSites = new Dictionary<SessionId, SessionSite>();

	private EcsReaderWriterLock m_sessionSitesReaderWriterLock = new EcsReaderWriterLock();

	private Dictionary<UserPrincipal, uint> m_sessionsPerUser = new Dictionary<UserPrincipal, uint>();

	private Dictionary<string, uint> m_anonymousUsersPerSite = new Dictionary<string, uint>();

	private LockInfo m_sessionsPerUserLock = new LockInfo();

	private ExcelServerApp m_app;

	private int m_sessionKey;

	private TimeStamp m_lastIncomingRequestTimeStamp = new TimeStamp();

	private Dictionary<string, OngoingRequestInfo> m_ongoingRequestsInformation = new Dictionary<string, OngoingRequestInfo>();

	private LockInfo m_ongoingRequestsInformationLock = new LockInfo();

	private LocalThreadPool m_permissionVerificationThreadPool = new LocalThreadPool(10, "EditPermissionVerificationThreadPool");

	private LocalThreadPool m_autoSaveThreadPool = new LocalThreadPool(10, "AutoSaveThreadPool");

	internal ExcelServerApp ExcelApp => m_app;

	internal TimeStamp LastIncomingRequestTimeStamp => m_lastIncomingRequestTimeStamp;

	internal int SessionCount
	{
		get
		{
			using (new AutoReaderWriterLock(m_sessionSitesReaderWriterLock, AutoReaderWriterLock.LockState.Reader))
			{
				return m_sessionSites.Count;
			}
		}
	}

	internal LocalThreadPool PermissionVerificationThreadPool => m_permissionVerificationThreadPool;

	internal LocalThreadPool AutoSaveThreadPool => m_autoSaveThreadPool;

	private static TimeSpan SessionTimeoutPollInterval => TimeSpan.FromMilliseconds(5000.0);

	private static TimeSpan AutoSavePollInterval => TimeSpan.FromMilliseconds(5000.0);

	internal SessionManager(ExcelServerApp app)
	{
		m_app = app;
		PerfCounter.Set(PerfCounter.PerfCounterId.EsEcsActiveSessions, 0L);
	}

	public bool SyncRemoveItem(EvictableItem item)
	{
		Session session = (Session)item;
		SessionId sessionId = session.SessionId;
		ULS.SendTraceTag(78799u, UlsInformation.CalculationServer, ULSTraceLevel.Medium, "SessionManager.SyncRemoveItem: Called. SessionId={0}", sessionId);
		using (AutoReaderWriterLock autoReaderWriterLock = new AutoReaderWriterLock(m_sessionSitesReaderWriterLock))
		{
			autoReaderWriterLock.AcquireWriterLock(540000);
			if (session.UsageCount > 0)
			{
				ULS.SendTraceTag(78801u, UlsInformation.CalculationServer, ULSTraceLevel.Medium, "SessionManager.SyncRemoveItem: Session is used again. Not removing it from the collection. SessionId={0}", sessionId);
				return false;
			}
			SessionSite site = session.Site;
			site.ClearSession();
			bool flag = false;
			SessionSite value = null;
			if (m_sessionSites.TryGetValue(sessionId, out value))
			{
				flag = object.ReferenceEquals(site, value);
			}
			if (flag)
			{
				ULS.SendTraceTag(78804u, UlsInformation.CalculationServer, ULSTraceLevel.Verbose, "SessionManager.SyncRemoveItem: Found session site in collection. SessionId={0}", sessionId);
				if (!site.IsEditMode || !session.IsResponsive || site.ReleasedOwnership)
				{
					UnsafeRemoveSessionSite(sessionId);
					ULS.SendTraceTag(78805u, UlsInformation.CalculationServer, ULSTraceLevel.Verbose, "SessionManager.SyncRemoveItem: Removed a session site from the collection. SessionId={0}", sessionId);
				}
			}
		}
		return true;
	}

	public void SyncAddStaleChild(EvictableItem item)
	{
	}

	public void SyncRemoveStaleChild(EvictableItem item)
	{
	}

	internal static void EndRequest(Request request)
	{
		request.Session.EndRequest(request);
	}

	internal static Uri NormalizeWorkbookUri(Uri url)
	{
		Uri uri = AccessServerSettings.Host.CanonicalizeWorkbookUri(url);
		string originalString = uri.OriginalString;
		string uriString = originalString.TrimEnd(WorkbookUrlTrimChars);
		return new Uri(uriString);
	}

	internal static void QueueReleaseEditSessionOwnershipOperation(SessionSite sessionSite, bool allowAutoSave, bool allowSync)
	{
		ReleaseEditSessionOwnershipOperation releaseEditSessionOwnershipOperation = new ReleaseEditSessionOwnershipOperation();
		releaseEditSessionOwnershipOperation.SessionSite = sessionSite;
		releaseEditSessionOwnershipOperation.AllowAutoSave = allowAutoSave;
		QueueOperationFlags queueOperationFlags = QueueOperationFlags.AutoDispose;
		if (!allowSync)
		{
			queueOperationFlags |= QueueOperationFlags.ForceAsync;
		}
		sessionSite.OperationQueue.QueueOperationAsync(null, null, releaseEditSessionOwnershipOperation, queueOperationFlags);
	}

	internal static void ThrowInvalidSessionException(SessionId sessionId)
	{
		ULS.SendTraceTag(2371992u, UlsInformation.CalculationServer, ULSTraceLevel.Medium, "SessionManager.ThrowInvalidSessionException: SessionId - {0}, User - {1}", sessionId, UserPrincipal.CurrentIdentityNameForTrace);
		if (sessionId.EditMode)
		{
			throw new SessionException(AccessServerMessageId.InternalError);
		}
		if (sessionId.UnnamedWorkbook)
		{
			throw new SessionException(AccessServerMessageId.NewWorkbookSessionTimeout);
		}
		throw new SessionException(AccessServerMessageId.InternalError);
	}

	internal EvictableItem.Wrapper<Session> GetSessionAndMarkUsed(CommandParameter parameter, WebMethodBehaviorAttribute webMethodBehavior, bool editModeOpenWorkbook, Uri openWorkbookUrl, bool unnamedWorkbook, string subscriberId, out SessionId editopenWorkbookSessionId, out string collaborationUserId)
	{
		EvictableItem.Wrapper<Session> dispose = null;
		editopenWorkbookSessionId = null;
		collaborationUserId = null;
		Uri uri = null;
		bool flag = !string.IsNullOrEmpty(parameter.WorkbookId);
		try
		{
			ULS.SendTraceTag(78807u, UlsInformation.CalculationServer, ULSTraceLevel.Verbose, "SessionManager.GetSessionAndMarkUsed: Entering.");
			if (!editModeOpenWorkbook && !flag)
			{
				try
				{
					uri = NormalizeWorkbookUri(openWorkbookUrl);
				}
				catch (OutOfMemoryException)
				{
					throw;
				}
				catch (Exception ex2)
				{
					ULS.SendTraceTag(78811u, UlsInformation.CalculationServer, ULSTraceLevel.Medium, "SessionManager.GetSessionAndMarkUsed: Failed to normalize the workbook url. url={0}, exception={1}", openWorkbookUrl, ex2);
					if (!unnamedWorkbook)
					{
						throw new FileOpenException(AccessServerMessageId.InternalError, openWorkbookUrl, ULSEvent.eventAccSrvFailedToLoadWorkbook_PathNotFound_sss);
					}
					throw new FileOpenException(AccessServerMessageId.InternalError, openWorkbookUrl);
				}
				SessionSite sessionSite = new SessionSite(m_app, uri, parameter.IsProtocolClientId("ms-ewa"), subscriberId, parameter.AppPrincipalIdentifier);
				dispose = CreateSessionAndMarkUsedByCollection(sessionSite);
				dispose.Item.InitializeForView(GetNextSessionKey(), unnamedWorkbook, subscriberId);
				sessionSite.SetViewSession(dispose.Item);
				sessionSite.StartUsingViewSession();
				try
				{
					dispose.Item.SetReady();
					using AutoReaderWriterLock autoReaderWriterLock = new AutoReaderWriterLock(m_sessionSitesReaderWriterLock);
					autoReaderWriterLock.AcquireWriterLock(540000);
					CheckAndUpdateSessionsPerUser(sessionSite);
					SessionId sessionId = dispose.Item.SessionId;
					m_sessionSites.Add(sessionId, sessionSite);
					ULS.SendTraceTag(78812u, UlsInformation.CalculationServer, ULSTraceLevel.Medium, "SessionManager.GetSessionAndMarkUsed: Created Session id={0}, ViewOnly={1}, session site count={2}, application principal={3}", sessionId, sessionSite.IsViewOnlyMode, m_sessionSites.Count, (parameter.AppPrincipalIdentifier == null) ? "none" : parameter.AppPrincipalIdentifier);
				}
				catch
				{
					sessionSite?.StopUsingNonEditSession();
					throw;
				}
			}
			else
			{
				if (editModeOpenWorkbook && flag)
				{
					editModeOpenWorkbook = false;
				}
				SessionId result;
				if (editModeOpenWorkbook)
				{
					uri = NormalizeWorkbookUriForEditMode(openWorkbookUrl);
					result = new EditSessionId(uri.OriginalString);
					result.SubscriberId = subscriberId;
					editopenWorkbookSessionId = result;
					ULS.SendTraceTag(78815u, UlsInformation.CalculationServer, ULSTraceLevel.Medium, "SessionManager.GetSessionAndMarkUsed: Edit mode OpenWorkbook. SessionId={0}, url={1}", result, result.Identifier);
				}
				else if (!SessionId.TryParse(parameter.WorkbookId, out result))
				{
					ULS.SendTraceTag(78816u, UlsInformation.CalculationServer, ULSTraceLevel.High, "SessionManager.GetSessionAndMarkUsed: The session Id '{0}' is corrupt and cannot be trusted.", parameter.WorkbookId);
					throw new UnspecifiedRecoverableException(string.Format(CultureInfo.InvariantCulture, "The session id '{0}' is corrupt and cannot be trusted.", new object[1] { parameter.WorkbookId }));
				}
				EditSessionId editSessionId = null;
				if (result.EditMode)
				{
					editSessionId = (EditSessionId)result;
					if (uri == null)
					{
						uri = NormalizeWorkbookUriForEditMode(new Uri(editSessionId.Identifier));
					}
					string originalString = uri.OriginalString;
					string identifier = editSessionId.Identifier;
					if (!string.Equals(identifier, originalString, StringComparison.Ordinal))
					{
						editSessionId = editSessionId.CreateModifiedEditSessionId(originalString);
						result = editSessionId;
					}
				}
				using AutoReaderWriterLock autoReaderWriterLock2 = new AutoReaderWriterLock(m_sessionSitesReaderWriterLock);
				autoReaderWriterLock2.AcquireReaderLock(540000);
				SessionSite value = null;
				if (!m_sessionSites.TryGetValue(result, out value))
				{
					if (editModeOpenWorkbook)
					{
						autoReaderWriterLock2.UpgradeToWriterLock(540000);
						if (!m_sessionSites.TryGetValue(result, out value))
						{
							dispose = UnsafeCreateAndAddEditSessionAndSite(parameter, uri, editSessionId, openWorkbookUrl, subscriberId);
						}
						autoReaderWriterLock2.DowngradeFromWriterLock();
					}
					else
					{
						ULS.SendTraceTag(78817u, UlsInformation.CalculationServer, ULSTraceLevel.Medium, "SessionManager.GetSessionAndMarkUsed: Session site was not found. SessionId={0}", result);
						ThrowInvalidSessionException(result);
					}
				}
				if (dispose == null)
				{
					if (value.Session == null)
					{
						autoReaderWriterLock2.UpgradeToWriterLock(540000);
						if (value.Session == null)
						{
							dispose = CreateEditSessionAndInitSite(editSessionId, value);
						}
						autoReaderWriterLock2.DowngradeFromWriterLock();
					}
					if (dispose == null)
					{
						ULS.SendTraceTag(78819u, UlsInformation.CalculationServer, ULSTraceLevel.Verbose, "SessionManager.GetSessionAndMarkUsed: Found preexisting session {0} - returning it.", value.Session.SessionId);
						try
						{
							dispose = CreateSessionWrapper(value.Session);
						}
						catch (UnusedItemManager.StalenessException)
						{
							ULS.SendTraceTag(78849u, UlsInformation.CalculationServer, ULSTraceLevel.Medium, "SessionManager.GetSessionAndMarkUsed: Session was found in collection, but it's stale. SessionId={0}", result);
							ThrowInvalidSessionException(value.SessionId);
						}
					}
				}
				autoReaderWriterLock2.ReleaseReaderOrWriterLock();
				ULS.SendTraceTag(78851u, UlsInformation.CalculationServer, ULSTraceLevel.Verbose, "SessionManager.GetSessionAndMarkUsed: Got the SessionWrapper. SessionSites collection is now unlocked. SessionId={0}", dispose.Item.SessionId);
				if (result.EditMode)
				{
					value = dispose.Item.Site;
					try
					{
						if (!editModeOpenWorkbook)
						{
							if (string.IsNullOrEmpty(result.CollaborationUserId))
							{
								ULS.SendTraceTag(78852u, UlsInformation.CalculationServer, ULSTraceLevel.Unexpected, "SessionManager.GetSessionAndMarkUsed: CollabUserId was not sent with the request in Edit mode. This is unexpected. Throwing InvalidOrTimedOut SessionException. SessionId={0}", result);
								throw new SessionException(AccessServerMessageId.InternalError);
							}
							value.VerifyCollaborationUser(result.CollaborationUserId);
						}
					}
					catch (Exception ex4)
					{
						ULS.SendTraceTag(78853u, UlsInformation.CalculationServer, ULSTraceLevel.Medium, "SessionManager.GetSessionAndMarkUsed: Got an exception when tried to update collab user id. Exception={0}", ex4);
						throw;
					}
					collaborationUserId = result.CollaborationUserId;
				}
			}
		}
		catch (Exception ex5)
		{
			ULS.SendTraceTag(78854u, UlsInformation.CalculationServer, ULSTraceLevel.Medium, "SessionManager.GetSessionAndMarkUsed: Got an exception. Exception={0}", ex5);
			if (dispose != null)
			{
				HelperMethods.SafeDispose(ref dispose);
			}
			throw;
		}
		ULS.SendTraceTag(78855u, UlsInformation.CalculationServer, ULSTraceLevel.Verbose, "SessionManager.GetSessionAndMarkUsed: Exiting.");
		return dispose;
	}

	internal SessionSite GetSessionSite(CommandParameter parameter)
	{
		SessionSite value = null;
		try
		{
			if (!SessionId.TryParse(parameter.WorkbookId, out var result))
			{
				ULS.SendTraceTag(78856u, UlsInformation.CalculationServer, ULSTraceLevel.High, "SessionManager.GetSessionSite: The session Id '{0}' is corrupt and cannot be trusted.", parameter.WorkbookId);
				throw new UnspecifiedRecoverableException(string.Format(CultureInfo.InvariantCulture, "The session id '{0}' is corrupt and cannot be trusted.", new object[1] { parameter.WorkbookId }));
			}
			EditSessionId editSessionId = null;
			if (result.EditMode)
			{
				editSessionId = (EditSessionId)result;
				Uri uri = NormalizeWorkbookUriForEditMode(new Uri(editSessionId.Identifier));
				string originalString = uri.OriginalString;
				if (!string.Equals(editSessionId.Identifier, originalString, StringComparison.Ordinal))
				{
					editSessionId = editSessionId.CreateModifiedEditSessionId(originalString);
					result = editSessionId;
				}
			}
			using (AutoReaderWriterLock autoReaderWriterLock = new AutoReaderWriterLock(m_sessionSitesReaderWriterLock))
			{
				autoReaderWriterLock.AcquireReaderLock(540000);
				if (!m_sessionSites.TryGetValue(result, out value))
				{
					throw new SessionException(AccessServerMessageId.InternalError);
				}
			}
			if (result.EditMode)
			{
				value.VerifyCollaborationUser(result.CollaborationUserId);
			}
			return value;
		}
		catch (Exception ex)
		{
			ULS.SendTraceTag(78858u, UlsInformation.CalculationServer, ULSTraceLevel.Medium, "SessionManager.GetSessionSite: Got an exception. Exception={0}", ex);
			throw;
		}
	}

	internal void Init()
	{
		m_app.BackgroundTaskManager.RegisterTask("SessionManager.PerformSessionTimeouts", PerformSessionTimeouts, TaskModel.Dedicated);
		m_app.BackgroundTaskManager.RegisterTask("SessionManager.PerformAutoSave", PerformAutoSave);
		m_app.BackgroundTaskManager.RegisterTask("SessionManager.PerformOngoingRequestDepartures", PerformOngoingRequestDepartures, TaskModel.Dedicated);
		m_app.BackgroundTaskManager.RegisterTask("SessionManager.PerformOngoingRequestsInfoCleanup", PerformOngoingRequestsInfoCleanup);
		m_app.BackgroundTaskManager.RegisterTask("SessionManager.LogResourceUsageOfSessions", LogResourceUsageOfSessions);
	}

	internal void DumpSessions()
	{
		ProcessSessionDelegate operation = delegate(Session session)
		{
			ULS.SendTraceTag(78859u, UlsInformation.CalculationServer, ULSTraceLevel.Verbose, "UsageCount={0}, IsProcessingRequests:{1}, IsReady:{2}, IsResposive:{3}, SessionId:{4}", session.UnsafeUsageCount, session.IsProcessingRequest, session.Ready, session.IsResponsive, session.SessionId);
			session.Site.OperationQueue.Dump();
		};
		ProcessSessions(operation);
	}

	internal void ProcessSessions(ProcessSessionDelegate operation)
	{
		if (operation == null)
		{
			return;
		}
		using AutoReaderWriterLock autoReaderWriterLock = new AutoReaderWriterLock(m_sessionSitesReaderWriterLock);
		autoReaderWriterLock.AcquireReaderLock(540000);
		foreach (KeyValuePair<SessionId, SessionSite> sessionSite in m_sessionSites)
		{
			SessionSite value = sessionSite.Value;
			if (value.Session != null)
			{
				operation(value.Session);
			}
		}
	}

	internal void Close()
	{
		ULS.SendTraceTag(78860u, UlsInformation.CalculationServer, ULSTraceLevel.High, "SessionManager.Close: Disposing all the sessions");
		foreach (KeyValuePair<SessionId, SessionSite> sessionSite in m_sessionSites)
		{
			SessionSite value = sessionSite.Value;
			Session session = value.Session;
			if (session != null)
			{
				if (!session.SessionId.EditMode && session.IsResponsive)
				{
					value.StopUsingNonEditSession();
				}
				value.ClearSession();
				value.Clear();
				session.Dispose();
			}
		}
		m_sessionSites.Clear();
		m_sessionsPerUser.Clear();
		m_anonymousUsersPerSite.Clear();
	}

	internal TimeSpan PerformSessionTimeouts()
	{
		List<Session> list = new List<Session>();
		List<SessionId> list2 = new List<SessionId>();
		using (AutoReaderWriterLock autoReaderWriterLock = new AutoReaderWriterLock(m_sessionSitesReaderWriterLock))
		{
			autoReaderWriterLock.AcquireReaderLock(540000);
			foreach (KeyValuePair<SessionId, SessionSite> sessionSite in m_sessionSites)
			{
				SessionId key = sessionSite.Key;
				SessionSite value = sessionSite.Value;
				Session session = value.Session;
				if (!key.EditMode)
				{
					if (session.IsPendingUnresponsiveness)
					{
						if (session.Site.CheckIfCanCloseFromAttachedObjects(broadcastClose: false))
						{
							ULS.SendTraceTag(78862u, UlsInformation.CalculationServer, ULSTraceLevel.Verbose, "SessionManager.PerformSessionTimeouts: Detected session that had pending unresponsiveness set on it. We are now allowed to set it as unresponsive - calling SetUnresponsive. session id={0}", value.SessionId);
							session.SetUnresponsive();
						}
						else
						{
							ULS.SendTraceTag(78863u, UlsInformation.CalculationServer, ULSTraceLevel.VerboseEx, "SessionManager.PerformSessionTimeouts: Detected session that had pending unresponsiveness set on it. We are not yet allowed to close it. session id={0}", value.SessionId);
						}
					}
					if (session.Stale)
					{
						list.Add(session);
					}
					continue;
				}
				bool flag = false;
				try
				{
					if (value.ReleasedOwnership)
					{
						flag = true;
					}
					else
					{
						if (session != null)
						{
							if (!session.IsResponsive)
							{
								if (!value.ReleasingOwnership)
								{
									QueueReleaseEditSessionOwnershipOperation(value, allowAutoSave: false, allowSync: false);
								}
							}
							else
							{
								session.ReleaseUndoUsageCountKeeperIfExpired();
							}
						}
						if (session == null || session.IsResponsive)
						{
							try
							{
								value.CleanStaleCollaborationUsers();
								if (value.GetCollaborationUserCount(100) == 0)
								{
									ULS.SendTraceTag(78864u, UlsInformation.CalculationServer, ULSTraceLevel.Verbose, "SessionManager.PerformSessionTimeouts: Found a session site with no users. SessionId={0}", key);
									if (!value.ReleasingOwnership && (value.Session == null || !value.Session.AutoSaving))
									{
										QueueReleaseEditSessionOwnershipOperation(value, allowAutoSave: true, allowSync: false);
									}
								}
								else
								{
									value.IssueRefreshOwnership();
								}
							}
							catch (TimeoutException ex)
							{
								ULS.SendTraceTag(78865u, UlsInformation.CalculationServer, ULSTraceLevel.Medium, "SessionManager.PerformSessionTimeouts: Caught a timeout exception: {0}", ex);
							}
							catch (OutOfMemoryException)
							{
								ULS.SendTraceTag(78866u, UlsInformation.CalculationServer, ULSTraceLevel.Medium, "SessionManager.PerformSessionTimeouts: Got an OOM while cleaning up collaboration users.");
							}
							catch (Exception ex3)
							{
								ULS.SendTraceTag(78867u, UlsInformation.CalculationServer, ULSTraceLevel.Unexpected, "SessionManager.PerformSessionTimeouts: Caught an exception: {0}", ex3);
							}
						}
					}
				}
				catch (SessionException ex4)
				{
					ULS.SendTraceTag(78868u, UlsInformation.CalculationServer, ULSTraceLevel.Medium, "SessionManager.PerformSessionTimeouts: Caught a session exception: {0}", ex4);
					flag = true;
				}
				if (flag)
				{
					session?.ForceStale();
					list2.Add(key);
				}
			}
			if (list2.Count > 0)
			{
				autoReaderWriterLock.UpgradeToWriterLock(540000);
				foreach (SessionId item in list2)
				{
					if (m_sessionSites.TryGetValue(item, out var _))
					{
						ULS.SendTraceTag(78870u, UlsInformation.CalculationServer, ULSTraceLevel.Medium, "SessionManager.PerformSessionTimeouts: The site has released ownership over the workbook. Removing it from the collection. SessionId={0}", item);
						UnsafeRemoveSessionSite(item);
					}
				}
			}
		}
		foreach (Session item2 in list)
		{
			if (item2 == null)
			{
				continue;
			}
			SessionId sessionId = item2.Site.SessionId;
			if (!item2.IsDisposed)
			{
				if (item2.IsResponsive)
				{
					ULS.SendTraceTag(78872u, UlsInformation.CalculationServer, ULSTraceLevel.Medium, "SessionManager.PerformSessionTimeouts: Found a non-edit session which has timed out. SessionId={0}", sessionId);
					item2.SetUnresponsive();
				}
			}
			else
			{
				ULS.SendTraceTag(78873u, UlsInformation.CalculationServer, ULSTraceLevel.Medium, "SessionManager.PerformSessionTimeouts: Found a Session which has been disposed before it had the chance to timeout. This is expected. SessionId={0}", sessionId);
			}
		}
		return SessionTimeoutPollInterval;
	}

	internal TimeSpan PerformAutoSave()
	{
		ProcessSessionDelegate operation = delegate(Session session)
		{
			bool ignoreAutoSaveExpiry = ExcelServerApp.Instance.AutoSaveClosesSession;
			if (session.ShouldAvoidAutoSaveExpedition)
			{
				ignoreAutoSaveExpiry = false;
			}
			else if (session.ShouldExpediteNextAutoSaveDueToClosing)
			{
				ignoreAutoSaveExpiry = true;
				session.ShouldExpediteNextAutoSaveDueToClosing = false;
			}
			if (session.NeedsAutoSaving(ignoreAutoSaveExpiry))
			{
				session.PreAutoSave();
			}
		};
		ProcessSessions(operation);
		return AutoSavePollInterval;
	}

	internal void CheckAndUpdateSessionsPerUser(SessionSite sessionSite)
	{
		UserPrincipal currentPrincipal = UserPrincipal.CurrentPrincipal;
		uint sessionsPerUser = GetSessionsPerUser(currentPrincipal, sessionSite.SubscriberId);
		int num = (currentPrincipal.Identity.IsAuthenticated ? ApplicationHost.SessionHost.Settings.MaxSessionsPerUser : AccessServerSettings.EcsSettings.MaxSiteCollectionAnonymousSessions);
		if (num != -1 && sessionsPerUser >= (uint)num)
		{
			if (!TryRecycleSession(currentPrincipal))
			{
				if (!sessionSite.IsEditMode)
				{
					sessionSite.Session.SetUnresponsive();
				}
				ULS.SendTraceTag(78876u, UlsInformation.CalculationServer, ULSTraceLevel.Medium, "SessionManager.CheckAndUpdateSessionsPerUser: Throwing MaxSessionsPerUserExceeded SessionException. User={0} Count={1}", StringUtilities.ToScrubString(currentPrincipal.Name), sessionsPerUser);
				throw new SessionException(AccessServerMessageId.MaxSessionsPerUserExceeded);
			}
			ULS.SendTraceTag(78875u, UlsInformation.CalculationServer, ULSTraceLevel.Verbose, "SessionManager.CheckAndUpdateSessionsPeruser: Was able to recycle a session to allow this new one to continue. Not throwing.");
		}
		IncrementSessionsPerUser(currentPrincipal, sessionSite.SubscriberId);
		sessionSite.Session.MarkIncrementedSessionsPerUser();
		ULS.SendTraceTag(78877u, UlsInformation.CalculationServer, ULSTraceLevel.Verbose, "SessionManager.CheckAndUpdateSessionsPerUser: User {0} has {1} sessions", StringUtilities.ToScrubString(currentPrincipal.Name), GetSessionsPerUser(currentPrincipal, sessionSite.SubscriberId));
	}

	internal void DecrementSessionsPerUser(UserPrincipal user, string quotaGroupID)
	{
		using (new ExcelServerLock(m_sessionsPerUserLock))
		{
			if (user.Identity.IsAuthenticated)
			{
				m_sessionsPerUser[user]--;
				ULS.SendTraceTag(78879u, UlsInformation.CalculationServer, ULSTraceLevel.Verbose, "SessionManager.DecrementSessionsPerUser: User={0} SessionCount={1}", StringUtilities.ToScrubString(user.Name), m_sessionsPerUser[user]);
				if (m_sessionsPerUser[user] == 0)
				{
					m_sessionsPerUser.Remove(user);
				}
				ULS.SendTraceTag(78880u, UlsInformation.CalculationServer, ULSTraceLevel.Verbose, "SessionManager.DecrementSessionsPerUser: There are {0} active users", m_sessionsPerUser.Count);
			}
			else
			{
				m_anonymousUsersPerSite[quotaGroupID]--;
				ULS.SendTraceTag(78882u, UlsInformation.CalculationServer, ULSTraceLevel.Verbose, "SessionManager.DecrementSessionsPerUser: Site={0} SessionCount={1}", quotaGroupID, m_anonymousUsersPerSite[quotaGroupID]);
				if (m_anonymousUsersPerSite[quotaGroupID] == 0)
				{
					m_anonymousUsersPerSite.Remove(quotaGroupID);
				}
			}
		}
	}

	internal TimeSpan PerformOngoingRequestDepartures()
	{
		List<OperationSite> operationSitesToDepart = new List<OperationSite>();
		OperationQueue.OperateOnOperationSiteHandler collectOperationSitesToDepart = delegate(OperationSite operationSite)
		{
			if (operationSite.ShouldBeDepartedFrom)
			{
				operationSitesToDepart.Add(operationSite);
			}
		};
		ProcessSessionDelegate operation = delegate(Session session)
		{
			if (session.Ready && session.IsResponsive)
			{
				session.Site.OperationQueue.OperateOnAllSites(collectOperationSitesToDepart);
			}
		};
		ProcessSessions(operation);
		return TimeSpan.FromMilliseconds(1000.0);
	}

	internal void AddOngoingRequestInfo(string requestId, OngoingRequestInfo ongoingRequestInfo)
	{
		using (new ExcelServerLock(m_ongoingRequestsInformationLock))
		{
			m_ongoingRequestsInformation.Add(requestId, ongoingRequestInfo);
		}
		ULS.SendTraceTag(78883u, UlsInformation.CalculationServer, ULSTraceLevel.Verbose, "SessionManager.AddOngoingRequestInfo: Adding an OngoingRequestInfo. RequestId={0}. Info={1}", requestId, ongoingRequestInfo);
	}

	internal bool TryGetOngoingRequestInfo(string requestId, out OngoingRequestInfo ongoingRequestInfo)
	{
		using (new ExcelServerLock(m_ongoingRequestsInformationLock))
		{
			return m_ongoingRequestsInformation.TryGetValue(requestId, out ongoingRequestInfo);
		}
	}

	internal TimeSpan PerformOngoingRequestsInfoCleanup()
	{
		List<string> list = new List<string>();
		using (new ExcelServerLock(m_ongoingRequestsInformationLock))
		{
			foreach (KeyValuePair<string, OngoingRequestInfo> item in m_ongoingRequestsInformation)
			{
				string key = item.Key;
				OngoingRequestInfo value = item.Value;
				if (value.TimeStamp.HasExpired(60))
				{
					list.Add(key);
				}
			}
			foreach (string item2 in list)
			{
				ULS.SendTraceTag(78912u, UlsInformation.CalculationServer, ULSTraceLevel.Medium, "SessionManager.PerformOngoingRequestsInfoCleanup: Removing an expired ongoing request information. RequestId={0}", item2);
				m_ongoingRequestsInformation.Remove(item2);
			}
		}
		return TimeSpan.FromMilliseconds(20000.0);
	}

	private static Uri NormalizeWorkbookUriForEditMode(Uri openWorkbookUrl)
	{
		Uri uri = null;
		try
		{
			return NormalizeWorkbookUri(openWorkbookUrl);
		}
		catch (OutOfMemoryException)
		{
			throw;
		}
		catch (Exception ex2)
		{
			ULS.SendTraceTag(78913u, UlsInformation.CalculationServer, ULSTraceLevel.Medium, "SessionManager.NormalizeWorkbookUriForEditMode: Failed to normalize the workbook url. url={0}, exception={1}", openWorkbookUrl.OriginalString, ex2);
			throw new FileOpenException(AccessServerMessageId.InternalError, openWorkbookUrl.OriginalString, ULSEvent.eventAccSrvFailedToLoadWorkbook_PathNotFound_sss);
		}
	}

	private static EvictableItem.Wrapper<Session> CreateSessionWrapper(Session session)
	{
		EvictableItem.Wrapper<Session> wrapper = null;
		try
		{
			wrapper = new EvictableItem.Wrapper<Session>(session, useByCollection: true);
		}
		catch (Exception ex)
		{
			ULS.SendTraceTag(78914u, UlsInformation.CalculationServer, ULSTraceLevel.Medium, "SessionManager.CreateSessionWrapper: Got an exception when tried to create a session wrapper. Exception={0}", ex);
			throw;
		}
		wrapper.Item.UpdateReference();
		return wrapper;
	}

	private void IncrementSessionsPerUser(UserPrincipal user, string quotaGroupID)
	{
		using (new ExcelServerLock(m_sessionsPerUserLock))
		{
			if (user.Identity.IsAuthenticated)
			{
				if (!m_sessionsPerUser.ContainsKey(user))
				{
					m_sessionsPerUser.Add(user, 1u);
				}
				else
				{
					m_sessionsPerUser[user]++;
				}
				ULS.SendTraceTag(78926u, UlsInformation.CalculationServer, ULSTraceLevel.Verbose, "SessionManager.IncrementSessionsPerUser: User={0} SessionCount={1}", StringUtilities.ToScrubString(user.Name), m_sessionsPerUser[user]);
				ULS.SendTraceTag(78927u, UlsInformation.CalculationServer, ULSTraceLevel.Medium, "SessionManager.IncrementSessionsPerUser: There are {0} active users", m_sessionsPerUser.Count);
			}
			else
			{
				if (!m_anonymousUsersPerSite.ContainsKey(quotaGroupID))
				{
					m_anonymousUsersPerSite.Add(quotaGroupID, 1u);
				}
				else
				{
					m_anonymousUsersPerSite[quotaGroupID]++;
				}
				ULS.SendTraceTag(78928u, UlsInformation.CalculationServer, ULSTraceLevel.Verbose, "SessionManager.IncrementSessionsPerUser: Site={0} SessionCount={1}", quotaGroupID, m_anonymousUsersPerSite[quotaGroupID]);
			}
		}
	}

	private bool TryRecycleSession(UserPrincipal user)
	{
		if (!user.Identity.IsAuthenticated)
		{
			return false;
		}
		bool result = false;
		List<RecycledSessionInfo> candidates = new List<RecycledSessionInfo>();
		ULS.SendTraceTag(78929u, UlsInformation.CalculationServer, ULSTraceLevel.Verbose, "SessionManager.TryRecycleSession: Trying to find if we have any sessions to recycle.");
		ProcessSessions(delegate(Session session2)
		{
			if (session2.IsRecyclable && session2.User.Equals(user))
			{
				RecycledSessionInfo item = new RecycledSessionInfo(session2.LastAccessedAge, session2);
				candidates.Add(item);
			}
		});
		ULS.SendTraceTag(78930u, UlsInformation.CalculationServer, ULSTraceLevel.Verbose, "SessionManager.TryRecycleSession: Recycling candidate list contains {0} items in it.", candidates.Count);
		candidates.Sort(RecycledSessionInfo.RecycledSessionInfoReversesComparer);
		for (int num = 0; num < candidates.Count; num++)
		{
			Session session = candidates[num].Session;
			if (session.IsRecyclable)
			{
				ULS.SendTraceTag(78931u, UlsInformation.CalculationServer, ULSTraceLevel.Verbose, "SessionManager.TryRecycleSession: Recycling session '{0}'. Actual age is: {1}", session.SessionId, session.LastAccessedAge);
				session.SetUnresponsive();
				result = true;
				break;
			}
			ULS.SendTraceTag(78932u, UlsInformation.CalculationServer, ULSTraceLevel.Verbose, "SessionManager.TryRecycleSession: Tried recycling session '{0}'. but it became unrecyclable during the process. Moving to the next one, if it exists.", session.SessionId);
		}
		return result;
	}

	private uint GetSessionsPerUser(UserPrincipal user, string quotaGroupID)
	{
		bool flag;
		uint value;
		using (new ExcelServerLock(m_sessionsPerUserLock))
		{
			flag = ((!user.Identity.IsAuthenticated) ? m_anonymousUsersPerSite.TryGetValue(quotaGroupID, out value) : m_sessionsPerUser.TryGetValue(user, out value));
		}
		if (!flag)
		{
			return 0u;
		}
		return value;
	}

	private EvictableItem.Wrapper<Session> UnsafeCreateAndAddEditSessionAndSite(CommandParameter parameter, Uri workbookUrl, EditSessionId sessionId, Uri nonNormalizedOpenWorkbookUrl, string subscriberId)
	{
		ITrustedLocation trustedLocation = ApplicationHost.SessionHost.GetTrustedLocation(nonNormalizedOpenWorkbookUrl);
		if (trustedLocation == null)
		{
			ULS.SendTraceTag(78933u, UlsInformation.CalculationServer, ULSTraceLevel.Medium, "SessionManager.UnsafeCreateAndAddEditSessionAndSite: Failed to find a trusted location for the non normalized OpenWorkbook URL. url={0}", nonNormalizedOpenWorkbookUrl);
			throw new FileOpenException(AccessServerMessageId.InternalError, nonNormalizedOpenWorkbookUrl, ULSEvent.eventAccSrvFailedToLoadWorkbook_LocationNotTrusted_sss);
		}
		SessionSite sessionSite = new SessionSite(m_app, workbookUrl, parameter.IsProtocolClientId("ms-ewa"), subscriberId, parameter.AppPrincipalIdentifier);
		EvictableItem.Wrapper<Session> dispose = CreateEditSessionAndInitSite(sessionId, trustedLocation, sessionSite, loadWorkbookOnDemand: false);
		try
		{
			m_sessionSites.Add(sessionId, sessionSite);
			ULS.SendTraceTag(78934u, UlsInformation.CalculationServer, ULSTraceLevel.Medium, "SessionManager.UnsafeCreateAndAddEditSessionAndSite: Created Session id={0}, session site count={1}", sessionId, m_sessionSites.Count);
			return dispose;
		}
		catch (Exception ex)
		{
			ULS.SendTraceTag(78935u, UlsInformation.CalculationServer, ULSTraceLevel.Medium, "SessionManager.UnsafeCreateAndAddEditSessionAndSite: Caught an exception: {0}", ex);
			HelperMethods.SafeDispose(ref dispose);
			throw;
		}
	}

	private EvictableItem.Wrapper<Session> CreateEditSessionAndInitSite(EditSessionId sessionId, SessionSite sessionSite)
	{
		return CreateEditSessionAndInitSite(sessionId, null, sessionSite, loadWorkbookOnDemand: true);
	}

	private EvictableItem.Wrapper<Session> CreateEditSessionAndInitSite(EditSessionId sessionId, ITrustedLocation trustedLocation, SessionSite sessionSite, bool loadWorkbookOnDemand)
	{
		EvictableItem.Wrapper<Session> dispose = CreateSessionAndMarkUsedByCollection(sessionSite);
		try
		{
			dispose.Item.InitializeForEdit(sessionId, -1);
			sessionSite.SetEditSession(dispose.Item, (trustedLocation == null) ? sessionSite.TrustedLocation : trustedLocation);
			sessionSite.LoadWorkbookOnDemand = loadWorkbookOnDemand;
			dispose.Item.SetReady();
			return dispose;
		}
		catch (Exception ex)
		{
			ULS.SendTraceTag(78936u, UlsInformation.CalculationServer, ULSTraceLevel.Medium, "SessionManager.CreateEditSessionAndInitSite: Caught an exception: {0}", ex);
			HelperMethods.SafeDispose(ref dispose);
			throw;
		}
	}

	private EvictableItem.Wrapper<Session> CreateSessionAndMarkUsedByCollection(SessionSite sessionSite)
	{
		if (ExcelServerApp.Instance.InOrderlyShutdown)
		{
			ULS.SendTraceTag(78937u, UlsInformation.CalculationServer, ULSTraceLevel.Medium, "SessionManager.CreateSessionAndMarkUsedByCollection: A request came in asking for a new session to be created while in orderly shutdown. Failing the request.");
			throw new SessionException(AccessServerMessageId.RetryError);
		}
		Session dispose = new Session(ExcelApp, sessionSite, ExcelApp.UnusedMemoryItemManager, sessionSite.SubscriberId);
		dispose.Collection = this;
		try
		{
			return CreateSessionWrapper(dispose);
		}
		catch (Exception ex)
		{
			HelperMethods.SafeDispose(ref dispose);
			_ = ex is UnusedItemManager.StalenessException;
			throw;
		}
	}

	private int GetNextSessionKey()
	{
		return Interlocked.Increment(ref m_sessionKey);
	}

	private void UnsafeRemoveSessionSite(SessionId sessionId)
	{
		SessionSite value = null;
		if (m_sessionSites.TryGetValue(sessionId, out value))
		{
			value.Clear();
			m_sessionSites.Remove(sessionId);
			ULS.SendTraceTag(78939u, UlsInformation.CalculationServer, ULSTraceLevel.Verbose, "SessionManager.UnsafeRemoveSessionSite: Removed a SessionSite. SessionId={0}. session site count={1}", value.SessionId, m_sessionSites.Count);
		}
	}

	private TimeSpan LogResourceUsageOfSessions()
	{
		ProcessSessionDelegate operation = delegate(Session session)
		{
			if (session.Ready && session.IsResponsive)
			{
				session.LogResourceUsage();
			}
		};
		ProcessSessions(operation);
		return TimeSpan.FromMinutes(1.0);
	}
}
