using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Diagnostics;
using System.Globalization;
using System.Linq;
using System.Security.Principal;
using System.Text;
using System.Threading;
using Microsoft.Office.Project.Server.Administration;
using Microsoft.Office.Project.Server.BusinessLayer;
using Microsoft.Office.Project.Server.BusinessLayer.QueueMsg;
using Microsoft.Office.Project.Server.DataAccessLayer;
using Microsoft.Office.Project.Server.Diagnostics;
using Microsoft.Office.Project.Server.Errors;
using Microsoft.Office.Project.Server.Exceptions;
using Microsoft.Office.Project.Server.Library;
using Microsoft.Office.Project.Server.Schema;
using Microsoft.SharePoint;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Administration.Claims;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.Office.Project.Server.Base;

internal static class ContextFactory
{
	private sealed class PlatformContext : IPlatformContext, ICustomPropertyBag, IDisposable, IPJContext, ITextConvCultureProvider
	{
		private class InternalDAL : DAL
		{
			public InternalDAL(IPlatformContext context, DatabaseAccessLevel accessLevel)
				: base(context, accessLevel)
			{
			}
		}

		private bool? siteIsInClaimsMode;

		private int _Lcid = -1;

		private PSContextInfoInternal _contextInfo;

		private ISet<string> _encodedClaims;

		private string _entryPoint;

		private IPSError _error;

		private Lazy<DAL> _dal;

		private PsiServiceApplication _psiServiceApp;

		private bool _inQueue;

		private int _sqlCommandTimeout;

		private bool _processIdentityIsPrivileged;

		private bool _initialized;

		private SPSite _spSite;

		private ProjectInstance _projInstance;

		private Dictionary<string, object> _customPropertyBag;

		private Guid _resId;

		private Lazy<SPSite> _requestSite;

		private Lazy<SPWeb> _requestWeb;

		private bool _useSystemAccountForSPSite;

		private bool _disposed;

		private string _disposedMessage;

		public ISecurityAuthorization Security { get; private set; }

		public Guid TrackingId
		{
			get
			{
				ThrowHelper.ThrowIfDisposed(_disposed, "PlatformContext", _disposedMessage);
				return _contextInfo.TrackingGuid;
			}
		}

		public Guid SiteId
		{
			get
			{
				ThrowHelper.ThrowIfDisposed(_disposed, "PlatformContext", _disposedMessage);
				return _contextInfo.SiteGuid;
			}
		}

		public Guid ResId
		{
			[DebuggerStepThrough]
			get
			{
				ThrowHelper.ThrowIfDisposed(_disposed, "PlatformContext", _disposedMessage);
				return _resId;
			}
			set
			{
				ThrowHelper.ThrowIfDisposed(_disposed, "PlatformContext", _disposedMessage);
				AssertProcessIdentityIsPrivileged("ResId setter");
				_resId = value;
			}
		}

		public ISet<string> EncodedClaims
		{
			get
			{
				ThrowHelper.ThrowIfDisposed(_disposed, "PlatformContext", _disposedMessage);
				if (!Security.IsRunningWithElevatedProjectServerPermissions)
				{
					return _encodedClaims;
				}
				return SecurityAuthorization.ElevatedClaims;
			}
		}

		public string UserName
		{
			[DebuggerStepThrough]
			get
			{
				ThrowHelper.ThrowIfDisposed(_disposed, "PlatformContext", _disposedMessage);
				if (IsSiteClaimsModeEnabled())
				{
					return _contextInfo.UserName;
				}
				if (ClaimsHelper.IsEncodedClaim(_contextInfo.UserName))
				{
					return SPClaimProviderManager.Local.ConvertClaimToIdentifier(_contextInfo.UserName);
				}
				return _contextInfo.UserName;
			}
		}

		public Guid UserGuid => _contextInfo.UserGuid;

		public SPUrlZone UrlZone
		{
			[DebuggerStepThrough]
			get
			{
				ThrowHelper.ThrowIfDisposed(_disposed, "PlatformContext", _disposedMessage);
				return (SPUrlZone)_contextInfo.UrlZone;
			}
		}

		public bool InQueue
		{
			[DebuggerStepThrough]
			get
			{
				ThrowHelper.ThrowIfDisposed(_disposed, "PlatformContext", _disposedMessage);
				return _inQueue;
			}
			[DebuggerStepThrough]
			set
			{
				ThrowHelper.ThrowIfDisposed(_disposed, "PlatformContext", _disposedMessage);
				_inQueue = value;
			}
		}

		public string EntryPoint
		{
			[DebuggerStepThrough]
			get
			{
				ThrowHelper.ThrowIfDisposed(_disposed, "PlatformContext", _disposedMessage);
				return _entryPoint;
			}
			[DebuggerStepThrough]
			set
			{
				ThrowHelper.ThrowIfDisposed(_disposed, "PlatformContext", _disposedMessage);
				_entryPoint = value;
			}
		}

		public PSContextInfoInternal ContextInfo
		{
			[DebuggerStepThrough]
			get
			{
				ThrowHelper.ThrowIfDisposed(_disposed, "PlatformContext", _disposedMessage);
				return _contextInfo;
			}
		}

		public IPSError Error
		{
			[DebuggerStepThrough]
			get
			{
				ThrowHelper.ThrowIfDisposed(_disposed, "PlatformContext", _disposedMessage);
				return _error;
			}
			set
			{
				ThrowHelper.ThrowIfDisposed(_disposed, "PlatformContext", _disposedMessage);
				AssertProcessIdentityIsPrivileged("Error setter");
				_error = value;
			}
		}

		public DAL Dal
		{
			[DebuggerStepThrough]
			get
			{
				ThrowHelper.ThrowIfDisposed(_disposed, "PlatformContext", _disposedMessage);
				return _dal.Value;
			}
		}

		public int LCID
		{
			[DebuggerStepThrough]
			get
			{
				ThrowHelper.ThrowIfDisposed(_disposed, "PlatformContext", _disposedMessage);
				if (_Lcid <= 0)
				{
					_Lcid = ((ContextInfo.LanguageCulture != null) ? ContextInfo.LanguageCulture.LCID : DefaultLCID);
				}
				return _Lcid;
			}
		}

		public int DefaultLCID
		{
			[DebuggerStepThrough]
			get
			{
				ThrowHelper.ThrowIfDisposed(_disposed, "PlatformContext", _disposedMessage);
				ReadOnlyServerSettings readOnlySettings = ServerSettings.GetReadOnlySettings(this);
				if (readOnlySettings == null || !readOnlySettings.HasData())
				{
					throw new ProjectInstanceNotFoundException("Instance data does not exist in the database for siteId " + SiteId);
				}
				return readOnlySettings.GetValue<int>("WADMIN_DEFAULT_LANGUAGE");
			}
		}

		public int SqlCommandTimeout
		{
			get
			{
				ThrowHelper.ThrowIfDisposed(_disposed, "PlatformContext", _disposedMessage);
				return _sqlCommandTimeout;
			}
			set
			{
				ThrowHelper.ThrowIfDisposed(_disposed, "PlatformContext", _disposedMessage);
				if (value < 0)
				{
					throw new ArgumentException("Cannot set negative timeout.");
				}
				switch (value)
				{
				case 0:
					throw new ArgumentException("Cannot set infinite timeout.");
				case 1:
					_sqlCommandTimeout = 30;
					break;
				default:
					_sqlCommandTimeout = value;
					break;
				}
			}
		}

		public PsiServiceApplication SharedApplication
		{
			get
			{
				ThrowHelper.ThrowIfDisposed(_disposed, "PlatformContext", _disposedMessage);
				if ((SPPersistedObject)(object)_psiServiceApp == (SPPersistedObject)null)
				{
					_psiServiceApp = PlatformContextUtility.GetSharedApplication(Site);
				}
				return _psiServiceApp;
			}
		}

		public Guid CorrelationId => _contextInfo.UlsCorrelationUid;

		public SPSite RequestSite
		{
			[DebuggerStepThrough]
			get
			{
				ThrowHelper.ThrowIfDisposed(_disposed, "PlatformContext", _disposedMessage);
				if (ContextInfo.RequestSiteId == Site.ID)
				{
					return Site;
				}
				return _requestSite.Value;
			}
		}

		public SPWeb RequestWeb
		{
			[DebuggerStepThrough]
			get
			{
				ThrowHelper.ThrowIfDisposed(_disposed, "PlatformContext", _disposedMessage);
				if (ContextInfo.RequestWebId == Site.RootWeb.ID)
				{
					return Site.RootWeb;
				}
				return _requestWeb.Value;
			}
		}

		public bool IsReadOnly => GetReadOnlyMode();

		public bool Initialized
		{
			[DebuggerStepThrough]
			get
			{
				ThrowHelper.ThrowIfDisposed(_disposed, "PlatformContext", _disposedMessage);
				return _initialized;
			}
		}

		public SPSite Site
		{
			[DebuggerStepThrough]
			get
			{
				ThrowHelper.ThrowIfDisposed(_disposed, "PlatformContext", _disposedMessage);
				return _spSite;
			}
		}

		public CultureInfo LanguageCulture
		{
			[DebuggerStepThrough]
			get
			{
				ThrowHelper.ThrowIfDisposed(_disposed, "PlatformContext", _disposedMessage);
				return CultureInfo.GetCultureInfo(LCID);
			}
		}

		public CultureInfo LocaleCulture
		{
			[DebuggerStepThrough]
			get
			{
				ThrowHelper.ThrowIfDisposed(_disposed, "PlatformContext", _disposedMessage);
				return ContextInfo.LocaleCulture;
			}
		}

		public Guid PWAWebId
		{
			[DebuggerStepThrough]
			get
			{
				return ContextInfo.PWAWebId;
			}
		}

		public string[] CustomProperties
		{
			get
			{
				ThrowHelper.ThrowIfDisposed(_disposed, "PlatformContext", _disposedMessage);
				int num = 0;
				string[] array = new string[(_customPropertyBag != null) ? _customPropertyBag.Keys.Count : 0];
				if (_customPropertyBag != null)
				{
					foreach (string key in _customPropertyBag.Keys)
					{
						array[num++] = key;
					}
				}
				return array;
			}
		}

		public string PropertyBagToString
		{
			get
			{
				ThrowHelper.ThrowIfDisposed(_disposed, "PlatformContext", _disposedMessage);
				if (_customPropertyBag == null)
				{
					return string.Empty;
				}
				StringBuilder stringBuilder = new StringBuilder();
				foreach (KeyValuePair<string, object> item in _customPropertyBag)
				{
					stringBuilder.AppendFormat("{{{0}}}={1} | ", item.Key, item.Value.ToString());
				}
				return stringBuilder.Remove(stringBuilder.Length - 4, 3).ToString();
			}
		}

		public event Action<IPlatformContext> OnDispose;

		public PlatformContext(ContextInfoHeader contextInfoHeader, DatabaseAccessLevel databaseAccessLevel)
			: this(contextInfoHeader.TrackingGuid, contextInfoHeader.SiteId, contextInfoHeader.UrlZone, contextInfoHeader.LanguageCulture, contextInfoHeader.LocaleCulture, contextInfoHeader.UlsCorrelationUid, databaseAccessLevel, contextInfoHeader.OmitDatasetSchema, useSystemAccountForSPSite: false)
		{
			//IL_000e: Unknown result type (might be due to invalid IL or missing references)
			SetAuthenticationInfo(Thread.CurrentPrincipal.Identity);
		}

		public PlatformContext(ContextInfoHeader contextInfoHeader, ImpersonationHeader impersonationHeader, DatabaseAccessLevel databaseAccessLevel)
			: this(contextInfoHeader.TrackingGuid, contextInfoHeader.SiteId, contextInfoHeader.UrlZone, contextInfoHeader.LanguageCulture, contextInfoHeader.LocaleCulture, contextInfoHeader.UlsCorrelationUid, databaseAccessLevel, omitDatasetSchema: false, useSystemAccountForSPSite: false)
		{
			//IL_000e: Unknown result type (might be due to invalid IL or missing references)
			AuthenticateCallerForImpersonation(impersonationHeader.UserUid);
			string accountNameFromResUid = GetAccountNameFromResUid(impersonationHeader.UserUid, "Impersonation");
			if (impersonationHeader.UserUid == Microsoft.Office.Project.Server.Library.Admin.ProjectServerSystemAccountResUid)
			{
				SetAuthenticationInfo(accountNameFromResUid, SecurityAuthorization.ElevatedClaims, Microsoft.Office.Project.Server.Library.Admin.ProjectServerSystemAccountResUid, string.Empty, Guid.Empty);
			}
			else
			{
				SetAuthenticationInfo(accountNameFromResUid, GetIdentityClaimOnly(accountNameFromResUid), impersonationHeader.UserUid, string.Empty, Guid.Empty);
			}
		}

		public PlatformContext(PSContextInfoQStorage qContextInfo, DatabaseAccessLevel databaseAccessLevel)
			: this(qContextInfo.TrackingGuid, qContextInfo.SiteGuid, (SPUrlZone)qContextInfo.UrlZone, qContextInfo.LanguageCulture, qContextInfo.LocaleCulture, qContextInfo.UlsCorrelationUid, databaseAccessLevel, omitDatasetSchema: false, useSystemAccountForSPSite: true)
		{
			SetAuthenticationInfo(qContextInfo.UserName, qContextInfo.EncodedClaims, qContextInfo.UserGuid, qContextInfo.DelegateName, qContextInfo.DelegateGuid);
		}

		public PlatformContext(ContextInfoWithClaimsHeader contextInfoWithClaimsHeader)
			: this(contextInfoWithClaimsHeader.TrackingGuid, contextInfoWithClaimsHeader.SiteId, contextInfoWithClaimsHeader.UrlZone, contextInfoWithClaimsHeader.LanguageCulture, contextInfoWithClaimsHeader.LocaleCulture, contextInfoWithClaimsHeader.UlsCorrelationUid, DatabaseAccessLevel.ReadWrite, omitDatasetSchema: false, useSystemAccountForSPSite: false)
		{
			//IL_000e: Unknown result type (might be due to invalid IL or missing references)
			SetAuthenticationInfo(contextInfoWithClaimsHeader.UserName, contextInfoWithClaimsHeader.EncodedClaims, contextInfoWithClaimsHeader.UserGuid, contextInfoWithClaimsHeader.DelegateName, contextInfoWithClaimsHeader.DelegateGuid);
		}

		public PlatformContext(Guid siteId, SPUrlZone urlZone, DatabaseAccessLevel databaseAccessLevel)
			: this(Guid.Empty, siteId, urlZone, null, null, Guid.Empty, databaseAccessLevel, omitDatasetSchema: false, useSystemAccountForSPSite: true)
		{
			//IL_0007: Unknown result type (might be due to invalid IL or missing references)
			SetAuthenticationInfo("PROJECTSERVER\\system", SecurityAuthorization.ElevatedClaims, Microsoft.Office.Project.Server.Library.Admin.ProjectServerSystemAccountResUid, string.Empty, Guid.Empty);
		}

		public PlatformContext(IIdentity identity, Guid siteId, SPUrlZone urlZone, DatabaseAccessLevel databaseAccessLevel)
			: this(Guid.Empty, siteId, urlZone, null, null, Guid.Empty, databaseAccessLevel, omitDatasetSchema: false, useSystemAccountForSPSite: false)
		{
			//IL_0007: Unknown result type (might be due to invalid IL or missing references)
			SetAuthenticationInfo(identity);
		}

		private PlatformContext(Guid trackingId, Guid siteId, SPUrlZone urlZone, CultureInfo languageCulture, CultureInfo localeCulture, Guid ulsCorrelationUid, DatabaseAccessLevel databaseAccessLevel, bool omitDatasetSchema, bool useSystemAccountForSPSite)
		{
			//IL_0033: Unknown result type (might be due to invalid IL or missing references)
			//IL_003a: Expected O, but got Unknown
			//IL_0088: Unknown result type (might be due to invalid IL or missing references)
			//IL_008e: Expected I4, but got Unknown
			//IL_00ad: Unknown result type (might be due to invalid IL or missing references)
			PlatformContext platformContext = this;
			SPMonitoredScope val = new SPMonitoredScope("PlatformContext main ctor");
			try
			{
				_initialized = false;
				if (trackingId == Guid.Empty)
				{
					trackingId = PSUtility.NewSequentialUid();
				}
				if (ulsCorrelationUid == Guid.Empty)
				{
					ulsCorrelationUid = ULS.CorrelationGetVisibleID();
				}
				_useSystemAccountForSPSite = useSystemAccountForSPSite;
				_contextInfo = new PSContextInfoInternal
				{
					IsWindowsUser = true,
					SiteGuid = siteId,
					UrlZone = (int)urlZone,
					TrackingGuid = trackingId,
					UlsCorrelationUid = ulsCorrelationUid,
					OmitDatasetSchema = omitDatasetSchema
				};
				_spSite = GetSPSiteForPlatformContext(siteId, urlZone, useSystemAccountForSPSite, verifyNotStale: false);
				_projInstance = null;
				try
				{
					_dal = new Lazy<DAL>(delegate
					{
						InternalDAL internalDAL = null;
						try
						{
							internalDAL = new InternalDAL(platformContext, databaseAccessLevel);
						}
						catch (Exception ex2)
						{
							internalDAL = null;
							ULS.SendTraceTag(7197643u, ULSCat.msoulscat_PS_ProjectServerGeneral, ULSTraceLevel.High, "Got exception while creating InternalDAL, will retry after refreshing SPSite/SPContentDatabase. Exception:{0}", ex2);
						}
						if (internalDAL == null)
						{
							platformContext.EnsureDatabaseConnectionNotStale();
							internalDAL = new InternalDAL(platformContext, databaseAccessLevel);
						}
						return internalDAL;
					});
					_requestSite = new Lazy<SPSite>(() => new SPSite(ContextInfo.RequestSiteId));
					_requestWeb = new Lazy<SPWeb>(() => _requestSite.Value.OpenWeb(ContextInfo.RequestWebId));
					InitCachedContextProperties();
					if ((SPPersistedObject)(object)SharedApplication == (SPPersistedObject)null)
					{
						throw new ProjectInstanceNotFoundException();
					}
					_processIdentityIsPrivileged = PJSecurity.IsProcessIdentityATrustedAccount(SharedApplication);
					PSError.CreatePSErrorInPlatformContext(this);
					_inQueue = false;
					int culture = languageCulture?.LCID ?? DefaultLCID;
					_contextInfo.LanguageCulture = CultureInfo.GetCultureInfo(culture);
				}
				catch (Exception ex)
				{
					string text = string.Format(CultureInfo.InvariantCulture, "Cannot create a Platform Context object. Exception was \"{0}\"", new object[1] { ex.GetMessageForULS() });
					ULS.SendTraceTag(1111058u, ULSCat.msoulscat_PS_ProjectServerGeneral, ULSTraceLevel.High, text);
					FailInitialize(text, ex);
				}
				_contextInfo.LocaleCulture = localeCulture ?? _contextInfo.LanguageCulture;
				_customPropertyBag = null;
				AssertProcessIdentityIsPrivileged("PreInitialize");
			}
			finally
			{
				((IDisposable)val)?.Dispose();
			}
		}

		private static SPSite GetSPSiteForPlatformContext(Guid siteId, SPUrlZone urlZone, bool useSystemAccountForSPSite, bool verifyNotStale)
		{
			//IL_0022: Unknown result type (might be due to invalid IL or missing references)
			//IL_0029: Expected O, but got Unknown
			//IL_000f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0015: Unknown result type (might be due to invalid IL or missing references)
			//IL_001b: Expected O, but got Unknown
			//IL_0007: Unknown result type (might be due to invalid IL or missing references)
			//IL_0008: Unknown result type (might be due to invalid IL or missing references)
			//IL_000e: Expected O, but got Unknown
			//IL_003a: Unknown result type (might be due to invalid IL or missing references)
			//IL_0040: Unknown result type (might be due to invalid IL or missing references)
			//IL_0031: Unknown result type (might be due to invalid IL or missing references)
			//IL_0032: Unknown result type (might be due to invalid IL or missing references)
			//IL_00e6: Unknown result type (might be due to invalid IL or missing references)
			//IL_0046: Expected O, but got Unknown
			if (!verifyNotStale)
			{
				if (useSystemAccountForSPSite)
				{
					return new SPSite(siteId, urlZone, SPUserToken.SystemAccount);
				}
				return new SPSite(siteId, urlZone);
			}
			SPSite val = null;
			SPMonitoredScope val2 = new SPMonitoredScope("GetSPSiteForPlatformContext");
			try
			{
				for (int i = 0; i < 3; i++)
				{
					val = (useSystemAccountForSPSite ? new SPSite(siteId, urlZone, SPUserToken.SystemAccount) : new SPSite(siteId, urlZone));
					if (!val.ContentDatabase.IsSiteScheduledForDeletion(siteId))
					{
						break;
					}
					string output = string.Format(CultureInfo.InvariantCulture, "GetSPSiteForPlatformContext: Stale site detected with site id: {0}. Invalidating cache and trying again.", new object[1] { siteId });
					ULS.SendTraceTag(5843163u, ULSCat.msoulscat_PS_ProjectServerGeneral, ULSTraceLevel.Medium, output);
					SPSite.InvalidateCacheEntry(new Uri(val.Url), siteId);
					val.Dispose();
					val = null;
				}
				if (val == null)
				{
					string text = string.Format(CultureInfo.InvariantCulture, "GetSPSiteForPlatformContext: Unable to find non-stale site with site id: {0}.", new object[1] { siteId });
					ULS.SendTraceTag(5843164u, ULSCat.msoulscat_PS_ProjectServerGeneral, ULSTraceLevel.High, text);
					throw new SPException(text);
				}
				return val;
			}
			finally
			{
				((IDisposable)val2)?.Dispose();
			}
		}

		private void SetAuthenticationInfo(string userName, ISet<string> encodedClaims, Guid userId, string delegateName, Guid delegateId)
		{
			PreAuthenticatedAuthenticator authenticator = new PreAuthenticatedAuthenticator(userId, userName, delegateId, delegateName);
			Security = SecurityAuthorizationFactory.GetInstance(this, authenticator);
			CompleteContextInfoPopulation(encodedClaims);
		}

		private void SetAuthenticationInfo(IIdentity identity)
		{
			//IL_0005: Unknown result type (might be due to invalid IL or missing references)
			//IL_000b: Expected O, but got Unknown
			SPMonitoredScope val = new SPMonitoredScope("Authenticate for PlatformContext");
			try
			{
				PlatformContextIdentityAuthenticator platformContextIdentityAuthenticator = new PlatformContextIdentityAuthenticator(identity, Site, Dal);
				Security = SecurityAuthorizationFactory.GetInstance(this, platformContextIdentityAuthenticator);
				ISet<string> encodedClaims = platformContextIdentityAuthenticator.EncodedClaims;
				CompleteContextInfoPopulation(encodedClaims);
			}
			finally
			{
				((IDisposable)val)?.Dispose();
			}
		}

		private void CompleteContextInfoPopulation(ISet<string> encodedClaims)
		{
			IPSAuthentication iPSAuthentication = Security.Authenticate();
			_contextInfo.UserGuid = (_resId = iPSAuthentication.UserUid);
			_contextInfo.UserName = iPSAuthentication.UserAccount;
			_contextInfo.DelegateGuid = iPSAuthentication.DelegateUid;
			_contextInfo.DelegateName = iPSAuthentication.DelegateName;
			_encodedClaims = encodedClaims;
			if (_contextInfo.DelegateGuid != Guid.Empty)
			{
				if (!encodedClaims.SequenceEqual(SecurityAuthorization.ElevatedClaims))
				{
					string accountNameFromResUid = GetAccountNameFromResUid(_contextInfo.DelegateGuid, "Delegation");
					_encodedClaims = GetIdentityClaimOnly(accountNameFromResUid);
				}
				_resId = _contextInfo.DelegateGuid;
			}
			_initialized = true;
		}

		private void AuthenticateCallerForImpersonation(Guid userUid)
		{
			if (!PJSecurity.IsCallingIdentityATrustedAccount(PlatformContextUtility.GetSharedApplication(Site)))
			{
				string text = "Impersonation attempt failed.  The calling identity is not a trusted account.";
				ULS.SendTraceTag(2171038u, ULSCat.msoulscat_PS_ProjectSecurity, ULSTraceLevel.High, text);
				FailInitialize(text);
			}
		}

		private void AssertProcessIdentityIsPrivileged(string assertingMethodName)
		{
			if (!_processIdentityIsPrivileged)
			{
				string text = "The PlatformContext method '" + assertingMethodName + "' was called using a non-privileged process identity.";
				ULS.SendTraceTag(1111059u, ULSCat.msoulscat_PS_ProjectSecurity, ULSTraceLevel.High, text);
				FailInitialize(text);
			}
		}

		private void FailInitialize(string msg, Exception inner = null)
		{
			Dispose();
			if (inner is ProjectInstanceNotFoundException)
			{
				throw inner;
			}
			throw new ApplicationException(msg, inner);
		}

		private static ISet<string> GetIdentityClaimOnly(string account)
		{
			if (string.IsNullOrWhiteSpace(account))
			{
				throw new ArgumentNullException("account");
			}
			string item = ClaimsHelper.ConvertAccountFormat(account);
			HashSet<string> hashSet = new HashSet<string>();
			hashSet.Add(item);
			return hashSet;
		}

		private bool IsSiteClaimsModeEnabled()
		{
			if (!siteIsInClaimsMode.HasValue)
			{
				siteIsInClaimsMode = Site.WebApplication.UseClaimsAuthentication;
			}
			return siteIsInClaimsMode.Value;
		}

		public void SetEntryPoint(string businessObject, string methodName)
		{
			ThrowHelper.ThrowIfDisposed(_disposed, "PlatformContext", _disposedMessage);
			_entryPoint = string.Format(CultureInfo.InvariantCulture, "{0}.{1}", new object[2] { businessObject, methodName });
		}

		public ProjectInstance GetProjectInstance()
		{
			ThrowHelper.ThrowIfDisposed(_disposed, "PlatformContext", _disposedMessage);
			if (_projInstance == null)
			{
				_projInstance = new ProjectInstance(Site, this);
			}
			return _projInstance;
		}

		private void Dispose(bool disposing)
		{
			if (_disposed)
			{
				return;
			}
			if (disposing)
			{
				if (_dal.IsValueCreated)
				{
					_dal.Value.Dispose();
					_dal = null;
				}
				if (_spSite != null)
				{
					_spSite.Dispose();
					_spSite = null;
					_projInstance = null;
				}
				if (_requestWeb.IsValueCreated)
				{
					_requestWeb.Value.Dispose();
					_requestWeb = null;
				}
				if (_requestSite.IsValueCreated)
				{
					_requestSite.Value.Dispose();
					_requestSite = null;
				}
			}
			_disposed = true;
			_disposedMessage = string.Format(CultureInfo.InvariantCulture, "dispose stacktrace = {0}, managed thread id = {1}", new object[2]
			{
				new StackTrace(),
				Thread.CurrentThread.ManagedThreadId
			});
		}

		public void Dispose()
		{
			try
			{
				if (this.OnDispose != null)
				{
					this.OnDispose(this);
				}
			}
			finally
			{
				Dispose(disposing: true);
				GC.SuppressFinalize(this);
			}
		}

		public void ResetRequestState()
		{
			if (_dal.IsValueCreated)
			{
				_dal.Value.ClearAllCachedData();
			}
		}

		private void InitCachedContextProperties()
		{
			_sqlCommandTimeout = 30;
			CachedContextProperties cachedProperties = CachedContextProperties.GetCachedProperties(Site.ID, _dal);
			_sqlCommandTimeout = cachedProperties.SqlCommandTimeout;
		}

		public void SetCustomProperty(string propertyName, object propertyValue)
		{
			ThrowHelper.ThrowIfDisposed(_disposed, "PlatformContext", _disposedMessage);
			string text = propertyName.Trim().ToUpper(CultureInfo.InvariantCulture);
			if (_customPropertyBag != null)
			{
				if (_customPropertyBag.ContainsKey(text))
				{
					throw new ArgumentException(string.Format(CultureInfo.InvariantCulture, "A property with the name [{0}] already exist. You need to delete it before setting the new value", new object[1] { text }));
				}
				if (propertyValue == null)
				{
					ClearCustomProperty(text);
					return;
				}
			}
			else if (propertyValue != null)
			{
				_customPropertyBag = new Dictionary<string, object>();
			}
			if (propertyValue != null)
			{
				_customPropertyBag.Add(text, propertyValue);
			}
		}

		public void ClearCustomProperty(string propertyName)
		{
			ThrowHelper.ThrowIfDisposed(_disposed, "PlatformContext", _disposedMessage);
			if (_customPropertyBag != null)
			{
				string key = propertyName.Trim().ToUpper(CultureInfo.InvariantCulture);
				if (_customPropertyBag.ContainsKey(key))
				{
					_customPropertyBag.Remove(key);
				}
			}
		}

		public void ClearAllCustomProperties()
		{
			ThrowHelper.ThrowIfDisposed(_disposed, "PlatformContext", _disposedMessage);
			if (_customPropertyBag != null)
			{
				_customPropertyBag.Clear();
				_customPropertyBag = null;
			}
		}

		public object GetCustomPropertyValue(string propertyName)
		{
			ThrowHelper.ThrowIfDisposed(_disposed, "PlatformContext", _disposedMessage);
			string key = propertyName.Trim().ToUpper(CultureInfo.InvariantCulture);
			if (_customPropertyBag != null && _customPropertyBag.ContainsKey(key))
			{
				return _customPropertyBag[key];
			}
			return null;
		}

		private string GetAccountNameFromResUid(Guid userUid, string loggingContext)
		{
			if (userUid == Microsoft.Office.Project.Server.Library.Admin.ProjectServerSystemAccountResUid)
			{
				return "PROJECTSERVER\\system";
			}
			try
			{
				ResourceDataSet resourceDataSet = Dal.Resource.ReadValidationDataByUidList(new HashSet<Guid> { userUid });
				if (resourceDataSet.Resources.Count == 0)
				{
					string text = loggingContext + " attempt failed because of an unrecognized RES_UID " + userUid;
					ULS.SendTraceTag(2171039u, ULSCat.msoulscat_PS_ProjectSecurity, ULSTraceLevel.High, text);
					FailInitialize(text);
				}
				return resourceDataSet.Resources[0].Field<string>("WRES_CLAIMS_ACCOUNT");
			}
			catch (SqlException ex)
			{
				string text2 = string.Format(CultureInfo.InvariantCulture, "{0}. failed name from RES_UID = {1}. Exception was \"{2}\"", new object[3]
				{
					loggingContext,
					userUid,
					ex.GetMessageForULS()
				});
				ULS.SendTraceTag(3003593u, ULSCat.msoulscat_PS_ProjectServerGeneral, ULSTraceLevel.High, text2);
				FailInitialize(text2);
				return null;
			}
		}

		public void EnsureDatabaseConnectionNotStale()
		{
			ULS.SendTraceTag(5843165u, ULSCat.msoulscat_PS_ProjectServerGeneral, ULSTraceLevel.Verbose, "Checking if the context SPSite object has a connection to a stale Content Database");
			bool flag = false;
			try
			{
				if ((SPPersistedObject)(object)_spSite.ContentDatabase != (SPPersistedObject)null)
				{
					flag = _spSite.ContentDatabase.IsSiteScheduledForDeletion(_spSite.ID);
				}
				else
				{
					ULS.SendTraceTag(7197644u, ULSCat.msoulscat_PS_ProjectServerGeneral, ULSTraceLevel.Medium, "The context SPSite object has a null content database. Refreshing connection.");
					flag = true;
				}
			}
			catch (SqlException ex)
			{
				ULS.SendTraceTag(6554199u, ULSCat.msoulscat_PS_ProjectServerGeneral, ULSTraceLevel.High, "Exception while running IsSiteScheduledForDeletion(), Site:{0}, Database:{1}, Exception:{2}", _spSite.ID, ((SPPersistedObject)_spSite.ContentDatabase).DisplayName, ex);
				if (!ex.PossiblyDueToStaleConnectionString())
				{
					throw;
				}
				flag = true;
			}
			if (flag)
			{
				ULS.SendTraceTag(5843166u, ULSCat.msoulscat_PS_ProjectServerGeneral, ULSTraceLevel.Medium, "The context SPSite object has a stale Content Database connection. Refreshing connection.");
				RefreshSiteAndDBCache();
			}
		}

		public void RefreshSiteAndDBCache()
		{
			ULS.SendTraceTag(6554200u, ULSCat.msoulscat_PS_ProjectServerGeneral, ULSTraceLevel.Medium, "Refreshing SPSite/SPContentDatabase cache for SiteId:{0}, DBName:{1}", _spSite.ID, ((SPPersistedObject)(object)_spSite.ContentDatabase != (SPPersistedObject)null) ? ((SPPersistedObject)_spSite.ContentDatabase).DisplayName : string.Empty);
			SPSite spSite = _spSite;
			try
			{
				if ((SPPersistedObject)(object)spSite.ContentDatabase != (SPPersistedObject)null)
				{
					((SPPersistedObject)spSite.ContentDatabase).Uncache();
				}
				SPSite.InvalidateCacheEntry(new Uri(spSite.Url), spSite.ID);
				_spSite = GetSPSiteForPlatformContext(_contextInfo.SiteGuid, (SPUrlZone)_contextInfo.UrlZone, _useSystemAccountForSPSite, verifyNotStale: true);
				_projInstance = null;
			}
			catch (Exception ex)
			{
				ULS.SendTraceTag(6554201u, ULSCat.msoulscat_PS_ProjectServerGeneral, ULSTraceLevel.Monitorable, "Exception while refreshing SPSite/SPContentDatabase cache for SiteId:{0}, DBName:{1}, Exception:{2}", _spSite.ID, ((SPPersistedObject)_spSite.ContentDatabase).DisplayName, ex);
				throw;
			}
			finally
			{
				if (!object.ReferenceEquals(_spSite, spSite))
				{
					spSite.Dispose();
				}
			}
			ULS.SendTraceTag(6554202u, ULSCat.msoulscat_PS_ProjectServerGeneral, ULSTraceLevel.Medium, "Refreshed SPSite/SPContentDatabase cache for SiteId:{0}, DBName:{1}", _spSite.ID, ((SPPersistedObject)_spSite.ContentDatabase).DisplayName);
		}

		private bool GetReadOnlyMode()
		{
			return ProjectServerStorageState.GetReadOnlyMode(SiteId, () => ServerSettings.GetReadOnlySettings(this), GetSiteMaintenanceMode);
		}

		private bool GetSiteMaintenanceMode()
		{
			if (_spSite != null && _spSite.MaintenanceMode)
			{
				return true;
			}
			return false;
		}
	}

	private const string ProjectServerSystemAccount = "PROJECTSERVER\\system";

	public static IPlatformContext CreatePlatformContextAsFarmAdmin(Guid siteId, SPUrlZone siteZone = (SPUrlZone)0)
	{
		//IL_001c: Unknown result type (might be due to invalid IL or missing references)
		ULS.SendTraceTag(1930382u, ULSCat.msoulscat_PS_ProjectSecurity, ULSTraceLevel.Verbose, "CreatePlatformContextAsFarmAdmin");
		AssertCurrentUserIsFarmAdmin();
		return new PlatformContext(siteId, siteZone, DatabaseAccessLevel.Admin);
	}

	public static IPlatformContext CreatePlatformContextAsFarmAdmin(string siteUrl)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Expected O, but got Unknown
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0014: Unknown result type (might be due to invalid IL or missing references)
		//IL_0022: Unknown result type (might be due to invalid IL or missing references)
		SPSite val = new SPSite(siteUrl);
		Guid iD;
		SPUrlZone zone;
		try
		{
			iD = val.ID;
			zone = val.Zone;
		}
		finally
		{
			((IDisposable)val)?.Dispose();
		}
		return CreatePlatformContextAsFarmAdmin(iD, zone);
	}

	public static IPlatformContext CreatePlatformContextAsSystemAccount(Guid siteId, SPUrlZone urlZone)
	{
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		ULS.SendTraceTag(1930383u, ULSCat.msoulscat_PS_ProjectSecurity, ULSTraceLevel.Verbose, "CreatePlatformContextAsSystemAccount");
		return new PlatformContext(siteId, urlZone, DatabaseAccessLevel.ReadWrite);
	}

	public static IPlatformContext CreatePlatformContextAsSystemAccount(string siteUrl)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Expected O, but got Unknown
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0014: Unknown result type (might be due to invalid IL or missing references)
		//IL_0022: Unknown result type (might be due to invalid IL or missing references)
		SPSite val = new SPSite(siteUrl);
		Guid iD;
		SPUrlZone zone;
		try
		{
			iD = val.ID;
			zone = val.Zone;
		}
		finally
		{
			((IDisposable)val)?.Dispose();
		}
		return CreatePlatformContextAsSystemAccount(iD, zone);
	}

	public static IPlatformContext CreatePlatformContextForCurrentIdentity(ContextInfoHeader info)
	{
		IIdentity identity = Thread.CurrentPrincipal.Identity;
		ULS.SendTraceTag(1930384u, ULSCat.msoulscat_PS_ProjectSecurity, ULSTraceLevel.Verbose, "CreatePlatformContextForCurrentIdentity; currentIdentity.Name=" + PIIUtility.FormatForPIIScrub(identity.Name));
		return new PlatformContext(info, DatabaseAccessLevel.ReadWrite);
	}

	[Obsolete("This method does not support claims authorization, and must only be used for legacy features")]
	public static IPlatformContext CreatePlatformContextForImpersonation(ContextInfoHeader contextInfoHeader, ImpersonationHeader impersonationHeader)
	{
		ULS.SendTraceTag(1930385u, ULSCat.msoulscat_PS_ProjectSecurity, ULSTraceLevel.Verbose, "CreatePlatformContextForImpersonation; userUid=" + impersonationHeader.UserUid);
		return new PlatformContext(contextInfoHeader, impersonationHeader, DatabaseAccessLevel.ReadWrite);
	}

	public static IPlatformContext CreatePlatformContextForQueueMessages(PSContextInfoQStorage info, bool needsReportingSchemaAccess)
	{
		ULS.SendTraceTag(1930386u, ULSCat.msoulscat_PS_ProjectSecurity, ULSTraceLevel.Verbose, "CreatePlatformContextForQueueMessages; UserName=" + PIIUtility.FormatForPIIScrub(info.UserName) + ", UserGuid=" + info.UserGuid);
		PlatformContext platformContext = new PlatformContext(info, needsReportingSchemaAccess ? DatabaseAccessLevel.ReportingSchemaChange : DatabaseAccessLevel.ReadWrite);
		platformContext.InQueue = true;
		return platformContext;
	}

	public static IPlatformContext CreatePlatformContextFromHeader(ContextInfoWithClaimsHeader contextInfoWithClaimsHeader)
	{
		ULS.SendTraceTag(2446110u, ULSCat.msoulscat_PS_ProjectSecurity, ULSTraceLevel.Verbose, "CreatePlatformContextFromHeader: UserName=" + PIIUtility.FormatForPIIScrub(contextInfoWithClaimsHeader.UserName) + ", UserGuid=" + contextInfoWithClaimsHeader.UserGuid);
		return new PlatformContext(contextInfoWithClaimsHeader);
	}

	public static IPlatformContext CreatePlatformContextForQueue(Guid siteId, SPUrlZone urlZone)
	{
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		ULS.SendTraceTag(1980174u, ULSCat.msoulscat_PS_ProjectSecurity, ULSTraceLevel.Verbose, "CreatePlatformContextForQueue");
		PlatformContext platformContext = new PlatformContext(siteId, urlZone, DatabaseAccessLevel.ReadWrite);
		platformContext.InQueue = true;
		return platformContext;
	}

	public static IPlatformContext CreatePlatformContextForPCS(Guid siteId, SPUrlZone urlZone)
	{
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		ULS.SendTraceTag(2446111u, ULSCat.msoulscat_PS_ProjectSecurity, ULSTraceLevel.Verbose, "CreatePlatformContextForPCS");
		return new PlatformContext(siteId, urlZone, DatabaseAccessLevel.ReadWrite);
	}

	public static IPlatformContext CreatePlatformContextForIdentity(IIdentity identity, Guid siteId, SPUrlZone siteZone = (SPUrlZone)0)
	{
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		identity = identity ?? Thread.CurrentPrincipal.Identity;
		ULS.SendTraceTag(6381698u, ULSCat.msoulscat_PS_ProjectSecurity, ULSTraceLevel.Verbose, "CreatePlatformContextForIdentity; identity.Name=" + PIIUtility.FormatForPIIScrub(identity.Name));
		return new PlatformContext(identity, siteId, siteZone, DatabaseAccessLevel.ReadWrite);
	}

	public static IPlatformContext CreatePlatformContextForIdentity(IIdentity identity, string siteUrl)
	{
		//IL_0038: Unknown result type (might be due to invalid IL or missing references)
		//IL_003e: Expected O, but got Unknown
		//IL_0046: Unknown result type (might be due to invalid IL or missing references)
		//IL_004b: Unknown result type (might be due to invalid IL or missing references)
		//IL_005a: Unknown result type (might be due to invalid IL or missing references)
		identity = identity ?? Thread.CurrentPrincipal.Identity;
		ULS.SendTraceTag(1930387u, ULSCat.msoulscat_PS_ProjectSecurity, ULSTraceLevel.Verbose, "CreatePlatformContextForIdentity; identity.Name=" + PIIUtility.FormatForPIIScrub(identity.Name));
		SPSite val = new SPSite(siteUrl);
		Guid iD;
		SPUrlZone zone;
		try
		{
			iD = val.ID;
			zone = val.Zone;
		}
		finally
		{
			((IDisposable)val)?.Dispose();
		}
		return new PlatformContext(identity, iD, zone, DatabaseAccessLevel.ReadWrite);
	}

	private static void AssertCurrentUserIsFarmAdmin()
	{
		if (!SPFarm.Local.CurrentUserIsAdministrator())
		{
			throw new ProjectServerUnauthorizedAccessException("The current user [" + Thread.CurrentPrincipal.Identity.Name + "] is not a farm administrator.");
		}
	}
}
