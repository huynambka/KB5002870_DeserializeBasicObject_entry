using System;
using System.Collections.Generic;
using System.Globalization;
using System.Security.Principal;
using System.Threading;
using Microsoft.Office.Access.Services.DataServer.Operations;
using Microsoft.Office.Access.Services.Host;
using Microsoft.Office.Access.Services.OM;
using Microsoft.Office.Server.Diagnostics;

namespace Microsoft.Office.Access.Services.DataServer;

internal sealed class SessionSite
{
	internal delegate void CollaborationInfoPropertySetter(CollaborationInfo collaborationInfo);

	private delegate void SyncCollaborationUserOperation();

	internal sealed class CollaborationInfo : MandatoryDisposeObject
	{
		private UserPrincipal m_user = UserPrincipal.CurrentPrincipal;

		private TimeStamp m_lastPing = new TimeStamp(stamp: true);

		private IntPtr m_pivotFilterInfo;

		private uint m_autoFiltercalendarType;

		private CultureInfo m_originalDataCulture = (CultureInfo)ExcelServerRegionalSettings.Current.DataCulture.Clone();

		private bool m_disposed;

		private SessionSite m_sessionSite;

		private TimeStamp m_lastPermissionVerification = new TimeStamp(stamp: true);

		private bool m_verifyingPermissions;

		private bool m_lostEditPermissions;

		private Guid m_requestSiteId;

		private int m_requestCount;

		private bool m_clonedInstance;

		private bool m_isApiUser;

		internal UserPrincipal User
		{
			get
			{
				return m_user;
			}
			set
			{
				m_user = value;
			}
		}

		internal TimeStamp LastPing => m_lastPing;

		internal TimeStamp LastPermissionVerification => m_lastPermissionVerification;

		internal IntPtr PivotFilterInfo
		{
			get
			{
				return m_pivotFilterInfo;
			}
			set
			{
				m_pivotFilterInfo = value;
			}
		}

		internal uint AutoFilterCalendarType
		{
			get
			{
				return m_autoFiltercalendarType;
			}
			set
			{
				m_autoFiltercalendarType = value;
			}
		}

		internal CultureInfo OriginalDataCulture
		{
			get
			{
				return m_originalDataCulture;
			}
			set
			{
				m_originalDataCulture = value;
			}
		}

		internal bool VerifyingPermissions
		{
			get
			{
				return m_verifyingPermissions;
			}
			set
			{
				m_verifyingPermissions = value;
			}
		}

		internal Guid RequestSiteId => m_requestSiteId;

		internal bool InRequest => m_requestCount > 0;

		internal bool IsApiUser
		{
			get
			{
				return m_isApiUser;
			}
			set
			{
				m_isApiUser = value;
			}
		}

		internal bool LostEditPermissions
		{
			get
			{
				bool result = m_lastPermissionVerification.HasExpired(7200);
				if (!m_lostEditPermissions)
				{
					return result;
				}
				return true;
			}
			set
			{
				m_lostEditPermissions = value;
			}
		}

		internal CollaborationInfo(SessionSite sessionSite, Guid requestSiteId, bool isApiUser)
		{
			m_sessionSite = sessionSite;
			m_requestSiteId = requestSiteId;
			m_isApiUser = isApiUser;
		}

		internal CollaborationInfo Clone()
		{
			CollaborationInfo collaborationInfo = new CollaborationInfo(m_sessionSite, m_requestSiteId, m_isApiUser);
			collaborationInfo.m_clonedInstance = true;
			collaborationInfo.m_user = m_user.Clone();
			collaborationInfo.m_lastPing = m_lastPing;
			collaborationInfo.m_lastPermissionVerification = m_lastPermissionVerification;
			collaborationInfo.m_pivotFilterInfo = m_pivotFilterInfo;
			collaborationInfo.m_originalDataCulture = (CultureInfo)m_originalDataCulture.Clone();
			return collaborationInfo;
		}

		internal void IncrementRequestCount()
		{
			Interlocked.Increment(ref m_requestCount);
		}

		internal void DecrementRequestCount()
		{
			Interlocked.Decrement(ref m_requestCount);
		}

		protected override void Dispose(bool disposing)
		{
			base.Dispose(disposing);
			if (m_disposed)
			{
				return;
			}
			if (disposing)
			{
				if (!m_clonedInstance)
				{
					m_sessionSite.ExcelApp.SessionManager.DecrementSessionsPerUser(m_user, m_sessionSite.SubscriberId);
					Session session = m_sessionSite.Session;
					if (session != null && session.IsResponsive)
					{
						_ = m_pivotFilterInfo != IntPtr.Zero;
					}
				}
				HelperMethods.SafeDispose(ref m_user);
			}
			m_disposed = true;
		}
	}

	internal const int MaxPollingTimeInSeconds = 60;

	internal const int ShortCollaborationUsersLockTimeout = 100;

	private static int[] s_pollingTimes = new int[6] { 60, 120, 135, 150, 180, 2147483647 };

	private Session m_session;

	private EvictableItem.Wrapper<Session> m_viewSessionHolder;

	private TimeStamp m_ownershipRefreshTimestamp = new TimeStamp();

	private TimeStamp m_ownershipRefreshFailureTimestamp = new TimeStamp();

	private TimeStamp m_lastPing = new TimeStamp();

	private SessionId m_sessionId;

	private ITrustedLocation m_trustedLocation;

	private string m_subscriberId;

	private OperationQueue m_operationQueue = new OperationQueue();

	private int m_stateId;

	private TimeStamp m_lastStateChangeTimestamp = new TimeStamp(stamp: true);

	private TimeStamp m_lastCollaborationChangeTimestamp = new TimeStamp(stamp: true);

	private ExcelServerApp m_app;

	private Dictionary<string, CollaborationInfo> m_collaborationUsers = new Dictionary<string, CollaborationInfo>();

	private LockInfo m_collaborationUsersLock = new LockInfo();

	private bool m_releasingOwnership;

	private bool m_releasedOwnership;

	private Dictionary<Type, object> m_opaqueAttachedObjects = new Dictionary<Type, object>();

	private LockInfo m_opaqueAttachedObjectsLock = new LockInfo();

	private Uri m_workbookUrl;

	private string m_appPrincipalIdentifier;

	private CollaborationInfo m_principalCollaborationInfo;

	private UserPrincipal m_principalUser;

	private string m_dataCultureName;

	private string m_timeZone;

	private bool m_openItemPermission;

	private bool m_hasPermissionsToSaveFile;

	private bool m_requiresCheckOut;

	private string m_clientWorkbookUri;

	private string m_privacyUri;

	private string m_termsUri;

	private bool m_hasUnsupportedFeatures;

	private bool m_stateChangedSinceLastRecalc;

	private bool m_needsWarnOnManualDataRefresh = true;

	private int m_numericId = -1;

	private TimeStamp m_openWorkbookTimestamp = new TimeStamp();

	private bool m_loadWorkbookOnDemand;

	private bool m_workbookLoadedOnDemand;

	private bool m_ewrOwnedSession;

	private Session.RecurringOperationStatus m_refreshOwnershipStatus;

	private bool m_refreshOwnershipOffline;

	private bool m_refreshingOwnership;

	private bool? m_isUndoEnabled;

	private ManualResetEvent m_releasedOwnershipEvent = new ManualResetEvent(initialState: false);

	private CollaborationState m_collaborationState = new CollaborationState();

	internal Session Session => m_session;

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

	internal OperationQueue OperationQueue => m_operationQueue;

	internal bool EwrOwnedSession => m_ewrOwnedSession;

	internal ITrustedLocation TrustedLocation => m_trustedLocation;

	internal TimeStamp LastStateChangeTimestamp => m_lastStateChangeTimestamp;

	internal bool HasMultipleCollaborationUsers
	{
		get
		{
			int collaborationUserCount = GetCollaborationUserCount();
			return collaborationUserCount > 1;
		}
	}

	internal string SubscriberId => m_subscriberId;

	internal Uri WorkbookUrl => m_workbookUrl;

	internal string AppPrincipalIdentifier => m_appPrincipalIdentifier;

	internal string DataCultureName
	{
		get
		{
			return m_dataCultureName;
		}
		set
		{
			m_dataCultureName = value;
		}
	}

	internal string TimeZone
	{
		get
		{
			return m_timeZone;
		}
		set
		{
			m_timeZone = value;
		}
	}

	internal bool OpenItemPermission
	{
		get
		{
			return m_openItemPermission;
		}
		set
		{
			m_openItemPermission = value;
		}
	}

	internal bool HasPermissionsToSaveFile
	{
		get
		{
			return m_hasPermissionsToSaveFile;
		}
		set
		{
			m_hasPermissionsToSaveFile = value;
		}
	}

	internal bool RequiresCheckOut
	{
		get
		{
			return m_requiresCheckOut;
		}
		set
		{
			m_requiresCheckOut = value;
		}
	}

	internal string ClientWorkbookUri
	{
		get
		{
			return m_clientWorkbookUri;
		}
		set
		{
			m_clientWorkbookUri = value;
		}
	}

	internal string PrivacyUri
	{
		get
		{
			return m_privacyUri;
		}
		set
		{
			m_privacyUri = value;
		}
	}

	internal string TermsUri
	{
		get
		{
			return m_termsUri;
		}
		set
		{
			m_termsUri = value;
		}
	}

	internal bool HasUnsupportedFeatures
	{
		get
		{
			return m_hasUnsupportedFeatures;
		}
		set
		{
			m_hasUnsupportedFeatures = value;
		}
	}

	internal bool StateChangedSinceLastRecalc
	{
		get
		{
			return m_stateChangedSinceLastRecalc;
		}
		set
		{
			m_stateChangedSinceLastRecalc = value;
		}
	}

	internal bool NeedsWarnOnManualDataRefresh
	{
		get
		{
			return m_needsWarnOnManualDataRefresh;
		}
		set
		{
			m_needsWarnOnManualDataRefresh = value;
		}
	}

	internal int NumericId
	{
		get
		{
			return m_numericId;
		}
		set
		{
			m_numericId = value;
		}
	}

	internal TimeStamp OpenWorkbookTimestamp => m_openWorkbookTimestamp;

	internal bool LoadWorkbookOnDemand
	{
		get
		{
			return m_loadWorkbookOnDemand;
		}
		set
		{
			m_loadWorkbookOnDemand = value;
		}
	}

	internal bool WorkbookLoadedOnDemand
	{
		get
		{
			return m_workbookLoadedOnDemand;
		}
		set
		{
			m_workbookLoadedOnDemand = value;
		}
	}

	internal int StateId
	{
		get
		{
			return m_stateId;
		}
		set
		{
			m_stateId = value;
		}
	}

	internal bool ReleasingOwnership => m_releasingOwnership;

	internal bool ReleasedOwnership => m_releasedOwnership;

	internal ExcelServerApp ExcelApp => m_app;

	internal bool RefreshOwnershipOffline => m_refreshOwnershipOffline;

	internal bool IsViewOnlyMode
	{
		get
		{
			if (!SessionId.EditMode && !SessionId.UnnamedWorkbook && !OpenItemPermission)
			{
				return !HasPermissionsToSaveFile;
			}
			return false;
		}
	}

	internal bool IsScratchPadMode
	{
		get
		{
			if (!SessionId.EditMode && !SessionId.UnnamedWorkbook)
			{
				return !IsViewOnlyMode;
			}
			return false;
		}
	}

	internal bool IsNewWorkbookMode
	{
		get
		{
			if (!SessionId.EditMode)
			{
				return SessionId.UnnamedWorkbook;
			}
			return false;
		}
	}

	internal bool IsEditMode => SessionId.EditMode;

	internal bool IsUndoEnabled => m_isUndoEnabled.Value;

	internal bool IsUndoEnabledInitialized => m_isUndoEnabled.HasValue;

	internal CollaborationState CollaborationState => m_collaborationState;

	internal SessionSite(ExcelServerApp app, Uri workbookUrl, bool ewrOwnedSession, string subscriberId, string appPrincipalIdentifier)
	{
		m_app = app;
		m_workbookUrl = workbookUrl;
		m_ewrOwnedSession = ewrOwnedSession;
		m_subscriberId = subscriberId;
		m_appPrincipalIdentifier = appPrincipalIdentifier;
		ULS.SendTraceTag(78992u, UlsInformation.CalculationServer, ULSTraceLevel.Verbose, "SessionSite.SessionSite: New SessionSite. WorkbookUrl={0} SubscriberId={1}", workbookUrl, subscriberId);
	}

	internal void SetUndoEnabled(bool enabled)
	{
		m_isUndoEnabled = enabled;
	}

	internal void SetAttachedObject(Type type, object o)
	{
		using (new ExcelServerLock(m_opaqueAttachedObjectsLock))
		{
			m_opaqueAttachedObjects[type] = o;
		}
	}

	internal bool TryGetAttachedObject(Type type, out object o)
	{
		using (new ExcelServerLock(m_opaqueAttachedObjectsLock))
		{
			return m_opaqueAttachedObjects.TryGetValue(type, out o);
		}
	}

	internal void ClearAttachedObjects()
	{
		using (new ExcelServerLock(m_opaqueAttachedObjectsLock))
		{
			foreach (KeyValuePair<Type, object> opaqueAttachedObject in m_opaqueAttachedObjects)
			{
				if (opaqueAttachedObject.Value is IDisposable disposable)
				{
					disposable.Dispose();
				}
			}
		}
	}

	internal void Clear()
	{
		RemoveMultipleCollaborationUsers(null);
		if (m_sessionId != null && m_sessionId.EditMode)
		{
			IssueReleaseOwnership();
		}
		ClearAttachedObjects();
	}

	internal void SetViewSession(Session session)
	{
		SetSession(session, null);
	}

	internal void SetEditSession(Session session, ITrustedLocation trustedLocation)
	{
		SetSession(session, trustedLocation);
	}

	internal void ClearSession()
	{
		ULS.SendTraceTag(78999u, UlsInformation.CalculationServer, ULSTraceLevel.Verbose, "SessionSite.ClearSession: Called. SessionId={0}", m_sessionId);
		m_session = null;
	}

	internal void StartUsingViewSession()
	{
		m_viewSessionHolder = new EvictableItem.Wrapper<Session>(m_session, useByCollection: true);
	}

	internal void StopUsingNonEditSession()
	{
		HelperMethods.SafeDispose(ref m_viewSessionHolder);
	}

	internal void Ping(string collaborationUserId)
	{
		using (new ExcelServerLock(m_collaborationUsersLock))
		{
			if (!string.IsNullOrEmpty(collaborationUserId))
			{
				if (m_collaborationUsers.TryGetValue(collaborationUserId, out var value))
				{
					PingSingleCollaborationUser(collaborationUserId, value);
				}
				return;
			}
			ULS.SendTraceTag(79003u, UlsInformation.CalculationServer, ULSTraceLevel.Medium, "SessionSite.Ping: Pinging all collaboration users. SessionId={0}", m_sessionId);
			foreach (KeyValuePair<string, CollaborationInfo> collaborationUser in m_collaborationUsers)
			{
				string key = collaborationUser.Key;
				CollaborationInfo value = collaborationUser.Value;
				PingSingleCollaborationUser(key, value);
			}
		}
	}

	internal void CleanStaleCollaborationUsers()
	{
		try
		{
			if ((m_session != null && !m_session.DonePreparing) || m_collaborationUsers.Count == 0)
			{
				return;
			}
			List<string> list = new List<string>();
			using (new ExcelServerLock(m_collaborationUsersLock, 100))
			{
				foreach (KeyValuePair<string, CollaborationInfo> collaborationUser in m_collaborationUsers)
				{
					string key = collaborationUser.Key;
					CollaborationInfo value = collaborationUser.Value;
					if (!value.InRequest && value.LastPing.GetAge() > TimeSpan.FromSeconds(300.0))
					{
						list.Add(key);
					}
				}
			}
			if (list.Count > 0)
			{
				ULS.SendTraceTag(79005u, UlsInformation.CalculationServer, ULSTraceLevel.Medium, "SessionSite.CleanStaleCollaborationUserIds: Removing stale collaboration users. SessionId={0}", m_sessionId);
				RemoveMultipleCollaborationUsers(list.ToArray());
			}
		}
		catch (TimeoutException)
		{
			ULS.SendTraceTag(79006u, UlsInformation.CalculationServer, ULSTraceLevel.Medium, "SessionManager.CleanStaleCollaborationUsers: Caught a timeout exception when trying to take the collab users lock, after waiting on it for 100ms. Going to skip cleaning the stale collab users and try again in a little while. SessionId={0}", m_sessionId);
		}
		catch (Exception ex2)
		{
			if (!(ex2 is OutOfMemoryException))
			{
				ULS.SendTraceTag(79007u, UlsInformation.CalculationServer, ULSTraceLevel.Unexpected, "SessionSite.CleanStaleCollaborationUserIds: Caught an exception: {0}", ex2);
			}
			throw;
		}
	}

	internal void CloseWorkbook(string collaborationUserId, bool cancelRequest, bool forceSync)
	{
		ULS.SendTraceTag(79008u, UlsInformation.CalculationServer, ULSTraceLevel.Medium, "SessionSite.CloseWorkbook: Called. SessionId: {0}, CollabUserId={1}", SessionId, collaborationUserId);
		string text = SessionId.ToString();
		if (SessionId.EditMode)
		{
			ULS.SendTraceTag(79010u, UlsInformation.CalculationServer, ULSTraceLevel.Medium, "SessionSite.CloseWorkbook: Removing a collab user. CollabUserId: {0} SessionId: {1}", collaborationUserId, SessionId);
			RemoveCollaborationUser(collaborationUserId);
			int count = m_collaborationUsers.Count;
			if (count == 0)
			{
				ULS.SendTraceTag(79011u, UlsInformation.CalculationServer, ULSTraceLevel.Medium, "SessionSite.CloseWorkbook: There are no more users on this session. Issuing a ReleaseEditSessionOwnershipOperation. SessionId={0}", SessionId);
				if (!forceSync)
				{
					forceSync = DebugManager.IsBehaviorOverridden(DebugManager.BehaviorChange.ForceSyncCloseWorkbook);
				}
				SessionManager.QueueReleaseEditSessionOwnershipOperation(this, allowAutoSave: true, forceSync);
				if (forceSync)
				{
					ULS.SendTraceTag(79040u, UlsInformation.CalculationServer, ULSTraceLevel.Medium, "SessionSite.CloseWorkbook: ForceSync was specified, and there are no more users. Going to wait on the ReleasedOwnership event.");
					TimeStamp timeStamp = new TimeStamp(stamp: true);
					if (!m_releasedOwnershipEvent.WaitOne(TimeSpan.FromSeconds(300.0), exitContext: false))
					{
						ULS.SendTraceTag(79041u, UlsInformation.CalculationServer, ULSTraceLevel.Medium, "SessionSite.CloseWorkbook: Timed out while waiting on the ReleasedOwnership event.");
						return;
					}
					ULS.SendTraceTag(79042u, UlsInformation.CalculationServer, ULSTraceLevel.Medium, "SessionSite.CloseWorkbook: Waiting on the ReleasedOwnership event took {0} milliseconds.", timeStamp.GetAge().Milliseconds);
				}
			}
			else
			{
				ULS.SendTraceTag(79043u, UlsInformation.CalculationServer, ULSTraceLevel.Medium, "SessionSite.CloseWorkbook: There are still {0} users on this session. Keeping it open. SessionId={1}", count, SessionId);
			}
		}
		else if (m_session != null)
		{
			if (cancelRequest)
			{
				Session.Cancel();
			}
			ULS.SendTraceTag(79044u, UlsInformation.CalculationServer, ULSTraceLevel.Verbose, "SessionSite.CloseWorkbook: Checking to see if we need to call SetUnresponsive or SetUnresponsivePending on session.");
			if (CheckIfCanCloseFromAttachedObjects(broadcastClose: true))
			{
				m_session.SetUnresponsive();
			}
			else
			{
				m_session.SetUnresponsivePending();
			}
			ULS.SendTraceTag(2213120u, UlsInformation.CalculationServer, ULSTraceLevel.Verbose, "Session closed workbook {0}.%n[Session: {1}%nUser: {2}]", m_workbookUrl.ToString(), text.ToString(), UserPrincipal.CurrentIdentityNameForTrace);
		}
	}

	internal int GetSecondsBeforeNextPoll()
	{
		if (!HasMultipleCollaborationUsers)
		{
			return 20;
		}
		for (int i = 0; i < s_pollingTimes.Length; i++)
		{
			int num = s_pollingTimes[i];
			int num2 = (int)Math.Min(LastStateChangeTimestamp.GetAge().TotalSeconds, m_lastCollaborationChangeTimestamp.GetAge().TotalSeconds);
			num2 = (int)Math.Min(num2, 2147483647.0);
			if (num2 < num)
			{
				return (int)Math.Pow(2.0, i + 1);
			}
		}
		return 60;
	}

	internal UserPrincipal GetPrincipalUserClone(out Guid principalRequestSiteId)
	{
		return GetPrincipalUserClone(needPrincipalRequestSiteId: true, out principalRequestSiteId);
	}

	internal UserPrincipal GetPrincipalUserClone(bool needPrincipalRequestSiteId, out Guid principalRequestSiteId)
	{
		UserPrincipal result = null;
		using (new ExcelServerLock(m_collaborationUsersLock))
		{
			if (needPrincipalRequestSiteId)
			{
				principalRequestSiteId = m_principalCollaborationInfo.RequestSiteId;
			}
			else
			{
				principalRequestSiteId = Guid.Empty;
			}
			if (m_principalUser != null)
			{
				return result = m_principalUser.Clone();
			}
			return result;
		}
	}

	internal void VerifyCollaborationUser(string collaborationUserId)
	{
		CollaborationInfo collaborationInfo = null;
		CollaborationInfo lastCollaborationInfo = null;
		UserPrincipal principal = null;
		UserPrincipal lastPrincipal = null;
		try
		{
			SyncCollaborationUserOperation operation = delegate
			{
				if (!m_collaborationUsers.TryGetValue(collaborationUserId, out collaborationInfo))
				{
					ULS.SendTraceTag(79046u, UlsInformation.CalculationServer, ULSTraceLevel.Medium, "SessionSite.VerifyCollaborationUser: Couldn't find the collaboration user in the collection. Throwing InvalidEditSession. SessionId={0}, CollabUser={1}", m_sessionId, collaborationUserId);
					throw new SessionException(AccessServerMessageId.InternalError);
				}
				VerifyCredentialsMatch(collaborationInfo.User);
				if (collaborationInfo.LostEditPermissions)
				{
					ULS.SendTraceTag(79047u, UlsInformation.CalculationServer, ULSTraceLevel.Medium, "SessionSite.VerifyCollaborationUser: Found a collab info which is marked as lost edit permissions. Removing it. CollabId={0} User={1}", collaborationUserId, UserPrincipal.CurrentIdentityNameForTrace);
					RemoveCollaborationUser(collaborationUserId);
					throw new FileOpenException(AccessServerMessageId.InternalError, m_workbookUrl);
				}
				if (m_principalCollaborationInfo == null || m_principalUser == null || m_principalUser.RequiresRefresh || m_principalCollaborationInfo.LostEditPermissions)
				{
					ULS.SendTraceTag(79048u, UlsInformation.CalculationServer, ULSTraceLevel.Verbose, "SessionSite.VerifyCollaborationUser: Need to update the principal user of the session.");
					lastCollaborationInfo = m_principalCollaborationInfo;
					lastPrincipal = m_principalUser;
					m_principalCollaborationInfo = collaborationInfo;
					principal = UserPrincipal.CurrentPrincipal.Clone();
					m_principalUser = principal;
					ULS.SendTraceTag(79049u, UlsInformation.CalculationServer, ULSTraceLevel.Medium, "SessionSite.VerifyCollaborationUser: Successfully updated the principal user of the session. New principal user:{0}", m_principalUser.Identity.Name);
				}
				if (!collaborationInfo.VerifyingPermissions && collaborationInfo.LastPermissionVerification.HasExpired(180))
				{
					collaborationInfo.VerifyingPermissions = true;
					m_app.SessionManager.PermissionVerificationThreadPool.Queue(VerifyEditPermissionsJob, collaborationInfo, null);
				}
			};
			ExecuteSyncCollaborationUserOperation(operation);
		}
		catch
		{
			if (lastCollaborationInfo != null)
			{
				Interlocked.CompareExchange(ref m_principalCollaborationInfo, lastCollaborationInfo, collaborationInfo);
				lastCollaborationInfo = null;
			}
			if (lastPrincipal != null)
			{
				Interlocked.CompareExchange(ref m_principalUser, lastPrincipal, principal);
				lastPrincipal = null;
			}
			HelperMethods.SafeDispose(ref principal);
			throw;
		}
		finally
		{
			HelperMethods.SafeDispose(ref lastPrincipal);
		}
	}

	internal int GetCollaborationUserCount()
	{
		return GetCollaborationUserCount(540000);
	}

	internal int GetCollaborationUserCount(int timeoutInMilliseconds)
	{
		using (new ExcelServerLock(m_collaborationUsersLock, timeoutInMilliseconds))
		{
			return m_collaborationUsers.Count;
		}
	}

	internal void RemoveCollaborationUser(string collaborationUserId)
	{
		RemoveMultipleCollaborationUsers(new string[1] { collaborationUserId });
	}

	internal void RemoveMultipleCollaborationUsers(string[] collaborationUserIds)
	{
		CollaborationInfo value = null;
		List<CollaborationInfo> list = new List<CollaborationInfo>();
		try
		{
			using (new ExcelServerLock(m_collaborationUsersLock))
			{
				if (collaborationUserIds != null)
				{
					foreach (string text in collaborationUserIds)
					{
						if (m_collaborationUsers.TryGetValue(text, out value))
						{
							string name = value.User.Identity.Name;
							ULS.SendTraceTag(79051u, UlsInformation.CalculationServer, ULSTraceLevel.Medium, "SessionSite.RemoveMultipleCollaborationUsers: Removing CollabUserId={0}, User={1} SessionId={2}", text, name, m_sessionId);
							m_collaborationUsers.Remove(text);
							RemoveFromUserList(value.User);
							m_lastCollaborationChangeTimestamp.Stamp();
							if (object.Equals(value, m_principalCollaborationInfo))
							{
								Interlocked.CompareExchange(ref m_principalCollaborationInfo, null, value);
							}
							ULSEvent.eventAccSrvUserExitedEditSession_ss.Send(m_sessionId.ToString(), name);
							list.Add(value);
						}
					}
				}
				else
				{
					ULS.SendTraceTag(79052u, UlsInformation.CalculationServer, ULSTraceLevel.Medium, "SessionSite.RemoveMultipleCollaborationUsers: Removing all CollabUserIds. SessionId={0}", m_sessionId);
					foreach (KeyValuePair<string, CollaborationInfo> collaborationUser in m_collaborationUsers)
					{
						CollaborationInfo value2 = collaborationUser.Value;
						list.Add(value2);
					}
					m_collaborationUsers.Clear();
				}
			}
			foreach (CollaborationInfo item in list)
			{
				CollaborationInfo dispose = item;
				HelperMethods.SafeDispose(ref dispose);
			}
		}
		catch (Exception ex)
		{
			if (!(ex is OutOfMemoryException))
			{
				ULS.SendTraceTag(79053u, UlsInformation.CalculationServer, ULSTraceLevel.Unexpected, "SessionSite.RemoveMultipleCollaborationUsers: Caught exception: {0}", ex);
			}
			throw;
		}
	}

	internal IIdentity[] GetCollaborationUsersArray()
	{
		Dictionary<IIdentity, object> users = new Dictionary<IIdentity, object>();
		List<IIdentity> usersToReturn = new List<IIdentity>();
		SyncCollaborationUserOperation operation = delegate
		{
			foreach (KeyValuePair<string, CollaborationInfo> collaborationUser in m_collaborationUsers)
			{
				CollaborationInfo value = collaborationUser.Value;
				IIdentity identity = value.User.Identity;
				if (!users.ContainsKey(identity))
				{
					users.Add(identity, null);
					usersToReturn.Add(identity);
				}
			}
		};
		ExecuteSyncCollaborationUserOperation(operation);
		return usersToReturn.ToArray();
	}

	internal CollaborationInfo GetCollaborationInfoCopy(string collaborationUserId)
	{
		CollaborationInfo collaborationInfoCopy = null;
		SyncCollaborationUserOperation operation = delegate
		{
			if (m_collaborationUsers.TryGetValue(collaborationUserId, out var value))
			{
				collaborationInfoCopy = value.Clone();
				return;
			}
			throw new InvalidOperationException("Expecting to find the collaboration info");
		};
		ExecuteSyncCollaborationUserOperation(operation);
		return collaborationInfoCopy;
	}

	internal void SetCollaborationInfoProperty(string collaborationUserId, CollaborationInfoPropertySetter setter)
	{
		CollaborationInfo collaborationInfo = null;
		SyncCollaborationUserOperation operation = delegate
		{
			if (m_collaborationUsers.TryGetValue(collaborationUserId, out collaborationInfo))
			{
				setter(collaborationInfo);
				return;
			}
			throw new InvalidOperationException("Expecting to find the collaboration info");
		};
		ExecuteSyncCollaborationUserOperation(operation);
	}

	internal void ReportLossOfOwnership()
	{
		try
		{
			ULS.SendTraceTag(79057u, UlsInformation.CalculationServer, ULSTraceLevel.High, "SessionSite.ReportLossOfOwnership: Unexpected loss of ownership was detected. SessionId={0}", m_sessionId);
		}
		catch (Exception ex)
		{
			try
			{
				ULS.SendTraceTag(79058u, UlsInformation.CalculationServer, ULSTraceLevel.High, "SessionSite.ReportLossOfOwnership: Caught an exception: {0}", ex);
			}
			catch
			{
			}
		}
		MarkReleasedOwnership();
	}

	internal void IssueRefreshOwnership()
	{
		if ((!m_refreshingOwnership && m_refreshOwnershipStatus == Session.RecurringOperationStatus.Normal) ? m_ownershipRefreshTimestamp.HasExpired(900) : m_ownershipRefreshFailureTimestamp.HasExpired(60))
		{
			m_refreshingOwnership = true;
			ULS.SendTraceTag(79060u, UlsInformation.CalculationServer, ULSTraceLevel.Medium, "SessionSite.IssueRefreshOwnership: Issueing an ownership refresh job. SessionId={0}", m_sessionId);
			ExcelServerThreadPool.QueueUserWorkItem(RefreshOwnershipJob);
		}
	}

	internal void IssueReleaseOwnership()
	{
		InternalIssueReleaseOwnership(async: true);
	}

	internal void ReleaseOwnership()
	{
		InternalIssueReleaseOwnership(async: false);
	}

	internal void CheckFilePermissionsForEditMode(Guid requestSiteId)
	{
		UserPrincipal currentPrincipal = UserPrincipal.CurrentPrincipal;
		ULS.SendTraceTag(79061u, UlsInformation.CalculationServer, ULSTraceLevel.Verbose, "SessionSite.CheckFilePermissionsForEditMode: called for {0}", currentPrincipal.Name);
		using SharePointFileLoader sharePointFileLoader = new SharePointFileLoader();
		sharePointFileLoader.Init(m_workbookUrl, requestSiteId);
		if (!sharePointFileLoader.HasPermissionsToSaveFile)
		{
			throw new FileOpenException(AccessServerMessageId.InternalError, m_workbookUrl);
		}
		if (sharePointFileLoader.MustBeCheckedOutBeforeEditing)
		{
			throw new FileOpenException(AccessServerMessageId.InternalError, m_workbookUrl);
		}
		if (sharePointFileLoader.CheckedOutToLocalDrafts)
		{
			throw new FileOpenException(AccessServerMessageId.InternalError, m_workbookUrl);
		}
	}

	internal void ReportLossOfEditPermissions(UserPrincipal principalUser)
	{
		SyncCollaborationUserOperation operation = delegate
		{
			foreach (KeyValuePair<string, CollaborationInfo> collaborationUser in m_collaborationUsers)
			{
				string key = collaborationUser.Key;
				CollaborationInfo value = collaborationUser.Value;
				if (value.User.Equals(principalUser))
				{
					ULS.SendTraceTag(79062u, UlsInformation.CalculationServer, ULSTraceLevel.Medium, "SessionSite.ReportLossOfEditPermissions: Marking a collab user which lost its edit permissions. User={0}, CollabId={1}", principalUser.Identity.Name, key);
					value.LostEditPermissions = true;
				}
			}
		};
		ExecuteSyncCollaborationUserOperation(operation);
	}

	internal void VerifyCredentialsMatch(UserPrincipal sessionPrincipal)
	{
		UserPrincipal currentPrincipal = UserPrincipal.CurrentPrincipal;
		if (!sessionPrincipal.Equals(currentPrincipal))
		{
			if (ApplicationHost.SessionHost.IsFeatureEnabled(ExcelServerFeature.LiveIdReAuthentication) && !currentPrincipal.Identity.IsAuthenticated)
			{
				throw new SessionException(AccessServerMessageId.InternalError);
			}
			ULSEvent.eventAccSrvUnauthorizedAttemptToAccessSession_ssss.Send(currentPrincipal.Identity.Name, sessionPrincipal.Name, SessionId.ToString(), currentPrincipal.Identity.Name);
			ULS.SendTraceTag(79063u, UlsInformation.CalculationServer, ULSTraceLevel.Medium, "SessionSite.VerifyCredentialsMatch: match failure. SessionId={0}, User={1}", SessionId, sessionPrincipal.Name);
			SessionManager.ThrowInvalidSessionException(SessionId);
		}
	}

	internal void IncrementCollaborationUserRequestCount(string collaborationUserId)
	{
		IncrementDecrementCollaborationUserRequestCount(collaborationUserId, increment: true);
	}

	internal void DecrementCollaborationUserRequestCount(string collaborationUserId)
	{
		IncrementDecrementCollaborationUserRequestCount(collaborationUserId, increment: false);
	}

	internal long CalculateInternalMemorySize()
	{
		long num = 0L;
		using (new ExcelServerLock(m_opaqueAttachedObjectsLock))
		{
			foreach (KeyValuePair<Type, object> opaqueAttachedObject in m_opaqueAttachedObjects)
			{
				if (opaqueAttachedObject.Value is IAttachedSessionObject attachedSessionObject)
				{
					num += attachedSessionObject.ComputeUsedMemory();
				}
			}
			return num;
		}
	}

	internal static PresenceUserInfo[] UserListAsArray()
	{
		return new PresenceUserInfo[0];
	}

	internal bool CheckIfCanCloseFromAttachedObjects(bool broadcastClose)
	{
		bool flag = true;
		using (new ExcelServerLock(m_opaqueAttachedObjectsLock))
		{
			foreach (KeyValuePair<Type, object> opaqueAttachedObject in m_opaqueAttachedObjects)
			{
				if (opaqueAttachedObject.Value is IAttachedSessionObject attachedSessionObject)
				{
					flag &= attachedSessionObject.CanClose();
					if (broadcastClose)
					{
						ULS.SendTraceTag(79064u, UlsInformation.CalculationServer, ULSTraceLevel.Verbose, "SessionSite.CheckIfcanCloseFromAttachedObjects: Broadcasting that we are setting session to ClosePending state.");
						attachedSessionObject.SetClosePending();
					}
					else if (!flag)
					{
						break;
					}
				}
			}
		}
		return flag;
	}

	private void IncrementDecrementCollaborationUserRequestCount(string collaborationUserId, bool increment)
	{
		SyncCollaborationUserOperation operation = delegate
		{
			if (m_collaborationUsers.TryGetValue(collaborationUserId, out var value))
			{
				if (increment)
				{
					value.IncrementRequestCount();
				}
				else
				{
					value.DecrementRequestCount();
				}
				return;
			}
			throw new InvalidOperationException("Expecting to find the collaboration info");
		};
		ExecuteSyncCollaborationUserOperation(operation);
	}

	private void VerifyEditPermissionsJob(object arg)
	{
		CollaborationInfo collaborationInfo = (CollaborationInfo)arg;
		try
		{
			ULS.SendTraceTag(79066u, UlsInformation.CalculationServer, ULSTraceLevel.Verbose, "SessionSite.VerifyEditPermissionsJob: Going to verify edit permissions. User={0}", UserPrincipal.CurrentIdentityNameForTrace);
			using (SharePointFileLoader sharePointFileLoader = new SharePointFileLoader())
			{
				bool flag = false;
				try
				{
					sharePointFileLoader.Init(m_workbookUrl, collaborationInfo.RequestSiteId);
				}
				catch (FileOpenException)
				{
					throw;
				}
				if (!sharePointFileLoader.HasPermissionsToSaveFile)
				{
					flag = true;
				}
				if (flag)
				{
					ULS.SendTraceTag(79067u, UlsInformation.CalculationServer, ULSTraceLevel.Medium, "SessionSite.VerifyEditPermissionsJob: User has lost edit permissions on the workbook file. Marking the collab info to be removed on the next request. User={0}", UserPrincipal.CurrentIdentityNameForTrace);
					collaborationInfo.LostEditPermissions = true;
				}
				else
				{
					collaborationInfo.LastPermissionVerification.Stamp();
				}
			}
			ULS.SendTraceTag(79068u, UlsInformation.CalculationServer, ULSTraceLevel.Verbose, "SessionSite.VerifyEditPermissionsJob: User still has edit permissions on the workbook file. User={0}", UserPrincipal.CurrentIdentityNameForTrace);
		}
		catch (OutOfMemoryException)
		{
			throw;
		}
		catch (Exception ex3)
		{
			ULS.SendTraceTag(79069u, UlsInformation.CalculationServer, ULSTraceLevel.High, "SessionSite.VerifyEditPermissionsJob: Caught an exception: {0}", ex3);
			if (ExceptionHelper.IsUnrecoverable(ex3))
			{
				throw;
			}
		}
		finally
		{
			collaborationInfo.VerifyingPermissions = false;
		}
	}

	private void InternalIssueReleaseOwnership(bool async)
	{
		bool releaseOwnership = false;
		SyncCollaborationUserOperation operation = delegate
		{
			if (m_collaborationUsers.Count == 0)
			{
				releaseOwnership = true;
				m_releasingOwnership = true;
			}
		};
		if (m_releasingOwnership || m_releasedOwnership)
		{
			ULS.SendTraceTag(79071u, UlsInformation.CalculationServer, ULSTraceLevel.Medium, "SessionSite.IssueReleaseOwnership: Already released/releasing ownership. SessionId={0}, ReleasingOwnership={1} ReleasedOwnership={2}", m_sessionId, m_releasingOwnership, m_releasedOwnership);
			return;
		}
		if (m_session != null && !m_session.IsResponsive)
		{
			releaseOwnership = true;
			m_releasingOwnership = true;
		}
		else
		{
			ExecuteSyncCollaborationUserOperation(operation, overrideReleasingOwnershipAbort: false);
		}
		if (!releaseOwnership)
		{
			ULS.SendTraceTag(79072u, UlsInformation.CalculationServer, ULSTraceLevel.Medium, "SessionSite.InternalIssueReleaseOwnership: Found collaboration users. Not releasing ownership. SessionId={0}", m_sessionId);
		}
		else if (async)
		{
			ExcelServerThreadPool.QueueUserWorkItem(ReleaseOwnershipJob);
		}
		else
		{
			ReleaseOwnershipJob(null);
		}
	}

	private void RefreshOwnershipJob(object param)
	{
		try
		{
			ULS.SendTraceTag(79074u, UlsInformation.CalculationServer, ULSTraceLevel.Medium, "SessionSite.RefreshOwnershipJob: Refreshing ownership. SessionId={0}", m_sessionId);
			if (m_releasedOwnership)
			{
				ULS.SendTraceTag(79075u, UlsInformation.CalculationServer, ULSTraceLevel.Medium, "SessionSite.RefreshOwnershipJob: Ownership is released already. Not refreshing. SessionId={0}", m_sessionId);
				return;
			}
			bool flag = true;
			try
			{
				SessionOwnershipManager.RefreshOwnership((EditSessionId)m_sessionId, m_app.EcsId, m_principalUser.Identity, out var _);
			}
			catch (Exception ex)
			{
				flag = false;
				m_ownershipRefreshFailureTimestamp.Stamp();
				m_refreshOwnershipStatus++;
				ULS.SendTraceTag(79104u, UlsInformation.CalculationServer, ULSTraceLevel.Medium, "SessionSite.RefreshOwnershipJob: Failed to refresh ownership. SessionId={0}, RefreshOwnershipStatus={1}, Exception={2}", m_sessionId, m_refreshOwnershipStatus, ex);
				if (ex is SessionOwnershipException { Type: SessionOwnershipException.ExceptionType.NoOwner })
				{
					ReportLossOfOwnership();
				}
			}
			if (flag)
			{
				m_ownershipRefreshTimestamp.Stamp();
				m_refreshOwnershipStatus = Session.RecurringOperationStatus.Normal;
				m_refreshOwnershipOffline = false;
				return;
			}
			switch (m_refreshOwnershipStatus)
			{
			case Session.RecurringOperationStatus.FailedOnce:
				ULSEvent.eventAccSrvWorkbookRefreshLockFailed_s.Send(m_workbookUrl.ToString());
				break;
			case Session.RecurringOperationStatus.FailedTwiceInARow:
			case Session.RecurringOperationStatus.FailedThreeTimesInARow:
				m_refreshOwnershipOffline = true;
				break;
			case Session.RecurringOperationStatus.FailedFourTimesInARow:
				ReportLossOfOwnership();
				break;
			}
		}
		finally
		{
			m_refreshingOwnership = false;
		}
	}

	private void ReleaseOwnershipJob(object param)
	{
		ULS.SendTraceTag(79108u, UlsInformation.CalculationServer, ULSTraceLevel.Medium, "SessionSite.ReleaseOwnershipJob: Releasing ownership. SessionId={0}", m_sessionId);
		try
		{
			if (m_principalUser == null)
			{
				ULS.SendTraceTag(79109u, UlsInformation.CalculationServer, ULSTraceLevel.Medium, "SessionSite.ReleaseOwnershipJob: Principal user is not set. Can't release ownership. Marking ownership as released internally. SessionId={0}", m_sessionId);
			}
			else
			{
				SessionOwnershipManager.ReleaseOwnership((EditSessionId)m_sessionId, m_app.EcsId, m_principalUser.Identity);
			}
		}
		catch (Exception ex)
		{
			ULS.SendTraceTag(79110u, UlsInformation.CalculationServer, ULSTraceLevel.Medium, "SessionSite.ReleaseSessionOwnershipJob: Got an exception when calling SessionSite.ReleaseOwnership. SessionId={0}, Exception={1}", m_sessionId, ex);
		}
		finally
		{
			MarkReleasedOwnership();
			HelperMethods.SafeDispose(ref m_principalUser);
			if (m_session != null)
			{
				m_session.ReleaseAllSessionUsageCountKeepers();
			}
		}
	}

	private void MarkReleasedOwnership()
	{
		try
		{
			m_releasedOwnership = true;
			m_releasedOwnershipEvent.Set();
		}
		catch (Exception ex)
		{
			try
			{
				ULS.SendTraceTag(79111u, UlsInformation.CalculationServer, ULSTraceLevel.High, "SessionSite.MarkReleasedOwnership: Caught an exception: {0}", ex);
			}
			catch
			{
			}
		}
	}

	private void PingSingleCollaborationUser(string collaborationUserId, CollaborationInfo collaborationInfo)
	{
		collaborationInfo.LastPing.Stamp();
		m_lastPing.Stamp();
		ULS.SendTraceTag(79112u, UlsInformation.CalculationServer, ULSTraceLevel.Verbose, "SessionSite.Ping: Pinging session site. CollabUserId={0} SessionId={1}", collaborationUserId, m_sessionId);
	}

	private void SetSession(Session session, ITrustedLocation trustedLocation)
	{
		m_session = session;
		m_sessionId = session.SessionId;
		m_operationQueue.SetSessionId(m_sessionId);
		if (m_sessionId.EditMode)
		{
			m_trustedLocation = trustedLocation;
		}
		ULS.SendTraceTag(79116u, UlsInformation.CalculationServer, ULSTraceLevel.Medium, "SessionSite.SetSession: Setting the session for the session site. WorkbookUrl={0} SessionId={1}", m_workbookUrl, m_sessionId);
	}

	private void ExecuteSyncCollaborationUserOperation(SyncCollaborationUserOperation operation, bool overrideReleasingOwnershipAbort)
	{
		using (new ExcelServerLock(m_collaborationUsersLock))
		{
			if (!overrideReleasingOwnershipAbort && (m_releasingOwnership || m_releasedOwnership))
			{
				ULS.SendTraceTag(79117u, UlsInformation.CalculationServer, ULSTraceLevel.Medium, "SessionSite.ExecuteSyncCollaborationUserOperation: The collaboration users collection cannot be accessed when the ownership is not established. Throwing EditModeCannotAcquireLockUnknownReason. Ownership={0}", m_releasedOwnership ? "Released" : "Releasing");
				throw new SessionException(AccessServerMessageId.InternalError);
			}
			operation();
		}
	}

	private void ExecuteSyncCollaborationUserOperation(SyncCollaborationUserOperation operation)
	{
		ExecuteSyncCollaborationUserOperation(operation, overrideReleasingOwnershipAbort: false);
	}

	private void RemoveFromUserList(UserPrincipal userPrincipalToRemove)
	{
		PresenceUserInfo presenceUserInfo = null;
		bool flag = false;
		bool flag2 = false;
		try
		{
			presenceUserInfo.NumberOfTimesInSession--;
			flag = true;
			m_collaborationState.UserListVersion++;
			flag2 = true;
		}
		catch (Exception ex)
		{
			if (!(ex is OutOfMemoryException))
			{
				ULS.SendTraceTag(79119u, UlsInformation.CalculationServer, ULSTraceLevel.Unexpected, "SessionSite.RemoveFromUserList: When removing Presence user {0}, caught exception: {1}", userPrincipalToRemove.Name, ex);
			}
			if (flag)
			{
				presenceUserInfo.NumberOfTimesInSession++;
			}
			if (flag2)
			{
				m_collaborationState.UserListVersion--;
			}
			throw;
		}
	}
}
