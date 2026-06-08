using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Globalization;
using System.Runtime.InteropServices;
using System.Security;
using System.Security.Permissions;
using Microsoft.Office.Server.Diagnostics;
using Microsoft.Office.Server.Internal.Resources;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Security;

namespace Microsoft.Office.Server.Administration;

[Guid("C05D1E49-E6F0-4cc7-BF55-F2523FEC3ADF")]
[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
public sealed class SessionStateService : SPService
{
	public enum QuiesceMode
	{
		Normal,
		Quiescing,
		Quiesced
	}

	internal const uint DefaultSessionTimeoutMinutes = 60u;

	internal const uint DefaultQuiescingTimeoutMinutes = 60u;

	internal const int MaxSessionTimeout = 525600;

	private const string ModificationOwner = "SessionState";

	private const string SessionStateXmlFragmentFormat = "<sessionState mode=\"SQLServer\" timeout=\"{0}\" allowCustomSqlDatabase=\"true\" sqlConnectionString=\"{1}\" />";

	internal const string Iso8601_DateTimeFormat = "yyyy-MM-ddTHH:mm:ss";

	[Obsolete]
	[Persisted]
	internal bool m_SessionStateEnabled;

	[Persisted]
	private uint m_timeout = 60u;

	[Persisted]
	private bool _quiescing;

	[Persisted]
	private string _quiesceEndTimeUtc;

	private SessionStateServiceUpdateAction _updateAction;

	public bool SessionStateEnabled
	{
		get
		{
			if (_updateAction != null)
			{
				return _updateAction.IsEnableAction == true;
			}
			return (SPPersistedObject)(object)Application != (SPPersistedObject)null;
		}
		set
		{
			ThrowIfNonFarmAdministrator();
			if (value != SessionStateEnabled)
			{
				if (_updateAction == null)
				{
					_updateAction = new SessionStateServiceUpdateAction();
				}
				_updateAction.IsEnableAction = value;
			}
		}
	}

	public string CatalogName
	{
		get
		{
			if (!((SPPersistedObject)(object)Application == (SPPersistedObject)null))
			{
				return new SqlConnectionStringBuilder(((SPDatabase)Application.Database).DatabaseConnectionString).InitialCatalog;
			}
			return string.Empty;
		}
	}

	public string ServerName
	{
		get
		{
			if (!((SPPersistedObject)(object)Application == (SPPersistedObject)null))
			{
				return new SqlConnectionStringBuilder(((SPDatabase)Application.Database).DatabaseConnectionString).DataSource;
			}
			return string.Empty;
		}
	}

	public string DatabaseId
	{
		get
		{
			if (!((SPPersistedObject)(object)Application == (SPPersistedObject)null))
			{
				return ((SPPersistedObject)Application.Database).Id.ToString();
			}
			return string.Empty;
		}
	}

	public TimeSpan Timeout
	{
		get
		{
			return new TimeSpan(0, checked((int)m_timeout), 0);
		}
		set
		{
			ThrowIfNonFarmAdministrator();
			uint num = checked((uint)value.TotalMinutes);
			if (num != 0 && num < 525600)
			{
				m_timeout = num;
				return;
			}
			ULS.SendTraceTag(1651276082u, ULSCat.msoulscat_sessionstateservice, ULSTraceLevel.Verbose, "SessionStateService Timeout of {0} minutes must be between 0 and {1}.", value.TotalMinutes, 525600);
			throw new ArgumentOutOfRangeException("value");
		}
	}

	public SessionStateServiceApplication Application => ((SPPersistedObject)this).GetChild<SessionStateServiceApplication>(string.Empty);

	public override string TypeName => StringResourceManager.GetString("SessionStateServiceInstanceTypeName");

	public override string Description => StringResourceManager.GetString("SessionStateServiceDescription");

	public QuiesceMode QuiesceState
	{
		get
		{
			if (!_quiescing)
			{
				return QuiesceMode.Normal;
			}
			int num = QuiesceEndTimeUtc.CompareTo(DateTime.Now.ToUniversalTime());
			if (num > 0)
			{
				return QuiesceMode.Quiescing;
			}
			return QuiesceMode.Quiesced;
		}
	}

	private DateTime QuiesceEndTimeUtc
	{
		get
		{
			if (!DateTime.TryParseExact(_quiesceEndTimeUtc, "yyyy-MM-ddTHH:mm:ss", CultureInfo.InvariantCulture, DateTimeStyles.None, out var result))
			{
				return DateTime.MaxValue;
			}
			return result;
		}
		set
		{
			ThrowIfNonFarmAdministrator();
			if (value.Kind != DateTimeKind.Utc)
			{
				value = value.ToUniversalTime();
			}
			_quiesceEndTimeUtc = value.ToString("yyyy-MM-ddTHH:mm:ss", CultureInfo.InvariantCulture);
		}
	}

	public static SessionStateService GetService(SPFarm farm)
	{
		SessionStateService sessionStateService = TryGetService(farm);
		if ((SPPersistedObject)(object)sessionStateService == (SPPersistedObject)null)
		{
			throw new UnsupportedFeatureException(StringResourceManager.GetString("SessionStateServiceNotFound"));
		}
		return sessionStateService;
	}

	public static SessionStateService TryGetService(SPFarm farm)
	{
		if ((SPPersistedObject)(object)farm == (SPPersistedObject)null)
		{
			return null;
		}
		return ((SPPersistedObjectCollection<SPService>)(object)farm.Services).GetValue<SessionStateService>(string.Empty);
	}

	public void Quiesce(TimeSpan maxDuration)
	{
		ThrowIfNonFarmAdministrator();
		if (QuiesceState != QuiesceMode.Normal)
		{
			ULS.SendTraceTag(1651276083u, ULSCat.msoulscat_sessionstateservice, ULSTraceLevel.Verbose, "SessionStateService.Quiesce ({0}): Quiescing already enabled.", ((SPPersistedObject)this).Name);
			throw new InvalidOperationException(StringResourceManager.GetString("QuiescingErrorServiceAlreadyQuiescing"));
		}
		double totalMinutes = maxDuration.TotalMinutes;
		if (totalMinutes < 0.0)
		{
			ULS.SendTraceTag(1651276084u, ULSCat.msoulscat_sessionstateservice, ULSTraceLevel.Verbose, "SessionStateService.Quiesce ({0}): Cannot quiesce for {1} minutes.", ((SPPersistedObject)this).Name, totalMinutes);
			throw new ArgumentException(StringResourceManager.GetString("InvalidQuiesceFarmDurationError"), "maxDuration");
		}
		QuiesceEndTimeUtc = DateTime.Now.ToUniversalTime().AddMinutes(totalMinutes);
		_quiescing = true;
	}

	public void Unquiesce()
	{
		ThrowIfNonFarmAdministrator();
		if (QuiesceState == QuiesceMode.Normal)
		{
			ULS.SendTraceTag(1651276085u, ULSCat.msoulscat_sessionstateservice, ULSTraceLevel.Verbose, "SessionStateService.Unquiesce ({0}): Quiescing not enabled.", ((SPPersistedObject)this).Name);
			throw new InvalidOperationException(StringResourceManager.GetString("QuiescingErrorServiceNotQuiescing"));
		}
		QuiesceEndTimeUtc = DateTime.MaxValue;
		_quiescing = false;
	}

	public DateTime QuiesceEndTime()
	{
		if (QuiesceState == QuiesceMode.Normal)
		{
			ULS.SendTraceTag(1651276086u, ULSCat.msoulscat_sessionstateservice, ULSTraceLevel.Verbose, "SessionStateService.QuiesceEndTime ({0}): Quiescing not enabled.", ((SPPersistedObject)this).Name);
			throw new InvalidOperationException(StringResourceManager.GetString("QuiescingErrorServiceNotQuiescing"));
		}
		return QuiesceEndTimeUtc;
	}

	public SessionStateService()
	{
	}

	public SessionStateService(string serviceName, SPFarm farm)
		: base(serviceName, farm)
	{
		ULS.SendTraceTag(1633956205u, ULSCat.msoulscat_sessionstateservice, ULSTraceLevel.Medium, "SessionStateService({0}, {1}) called.", serviceName, ((SPPersistedObject)(object)farm == (SPPersistedObject)null) ? "<null>" : ((SPPersistedObject)farm).Id.ToString());
	}

	private void ThrowIfNonFarmAdministrator()
	{
		if (!((SPPersistedObject)this).Farm.CurrentUserIsAdministrator())
		{
			ULS.SendTraceTag(1651276087u, ULSCat.msoulscat_sessionstateservice, ULSTraceLevel.Verbose, "SessionStateService.ThrowIfNonFarmAdministrator ({0}): Attempting to access farm admin restricted mode.", ((SPPersistedObject)this).Name);
			throw new SecurityException();
		}
	}

	public override void Update()
	{
		//IL_019e: Expected O, but got Unknown
		ULS.SendTraceTag(1633956206u, ULSCat.msoulscat_sessionstateservice, ULSTraceLevel.Medium, "SessionStateService: Update() called");
		ThrowIfNonFarmAdministrator();
		((SPPersistedObject)this).Update();
		if (_updateAction != null)
		{
			try
			{
				SessionStateServiceApplication sessionStateServiceApplication = Application;
				if (!_updateAction.IsEnableAction.HasValue)
				{
					if ((SPPersistedObject)(object)sessionStateServiceApplication != (SPPersistedObject)null && (SPPersistedObject)(object)sessionStateServiceApplication.Database != (SPPersistedObject)null && _updateAction.DatabaseParameters != null)
					{
						ULS.SendTraceTag(1651980133u, ULSCat.msoulscat_sessionstateservice, ULSTraceLevel.Medium, "SessionStateService: Update() updating database credentials.");
						((SPDatabase)sessionStateServiceApplication.Database).Username = _updateAction.DatabaseParameters.Username;
						((SPDatabase)sessionStateServiceApplication.Database).Password = _updateAction.DatabaseParameters.Password;
						((SPPersistedObject)sessionStateServiceApplication.Database).Update();
						RefreshWebConfigModificationsInternal(SPWebService.ContentService, shouldHaveModifications: true);
					}
					else
					{
						ULS.SendTraceTag(1714774894u, ULSCat.msoulscat_sessionstateservice, ULSTraceLevel.Medium, "SessionStateService: Update() could not update credentials because they were null or there was not a valid SessionStateServiceApplication.");
					}
				}
				else if (_updateAction.IsEnableAction == true)
				{
					ULS.SendTraceTag(1651276088u, ULSCat.msoulscat_sessionstateservice, ULSTraceLevel.Medium, "SessionStateService: Update() provisioning");
					try
					{
						sessionStateServiceApplication = EnsureApplication(string.Empty, null);
						if (_updateAction.DatabaseParameters != null)
						{
							sessionStateServiceApplication.Provision(_updateAction.DatabaseParameters);
						}
						else
						{
							((SPPersistedObject)sessionStateServiceApplication).Provision();
						}
					}
					catch (Exception)
					{
						ULS.SendTraceTag(1667708520u, ULSCat.msoulscat_sessionstateservice, ULSTraceLevel.High, "SessionStateService: Update() failed to provision the Session State Service; reverting to disabled.");
						EnsureRemoveApplication(sessionStateServiceApplication);
						sessionStateServiceApplication = null;
						throw;
					}
				}
				else
				{
					ULS.SendTraceTag(1651276089u, ULSCat.msoulscat_sessionstateservice, ULSTraceLevel.Medium, "SessionStateService: Update() unprovisioning");
					EnsureRemoveApplication(sessionStateServiceApplication);
				}
			}
			catch (SPConcurrencyException ex2)
			{
				SPConcurrencyException ex3 = ex2;
				ULS.SendTraceTag(1633956207u, ULSCat.msoulscat_sessionstateservice, ULSTraceLevel.Medium, "Concurency exception happened during update of SessionStateService. Message={0}", ((object)ex3).ToString());
				throw;
			}
			finally
			{
				_updateAction = null;
			}
		}
		else
		{
			RefreshWebConfigModificationsInternal(SPWebService.ContentService, SessionStateEnabled);
		}
		ULS.SendTraceTag(1633956208u, ULSCat.msoulscat_sessionstateservice, ULSTraceLevel.Medium, "SessionStateService: Update() finished");
	}

	private SessionStateServiceApplication EnsureApplication(string name, SPServiceProvisioningContext provisioningContext)
	{
		ThrowIfNonFarmAdministrator();
		if (name == null)
		{
			ULS.SendTraceTag(1651276336u, ULSCat.msoulscat_sessionstateservice, ULSTraceLevel.Medium, "SessionStateService.EnsureApplication name not specified.");
			throw new ArgumentNullException("name");
		}
		ULS.SendTraceTag(1633956209u, ULSCat.msoulscat_sessionstateservice, ULSTraceLevel.High, "SessionStateService.EnsureApplication({0}, {1}) called.", name, (provisioningContext == null) ? "<null>" : ((object)provisioningContext).ToString());
		SessionStateServiceApplication sessionStateServiceApplication = ((SPPersistedObject)this).GetChild<SessionStateServiceApplication>(name);
		if ((SPPersistedObject)(object)sessionStateServiceApplication == (SPPersistedObject)null)
		{
			sessionStateServiceApplication = new SessionStateServiceApplication(name, this);
			((SPPersistedObject)sessionStateServiceApplication).Update();
			ULS.SendTraceTag(1633956210u, ULSCat.msoulscat_sessionstateservice, ULSTraceLevel.High, "SessionStateServiceApplication \"{0}\" ({1}) created on the farm.", ((SPPersistedObject)sessionStateServiceApplication).Name, ((SPPersistedObject)sessionStateServiceApplication).Id.ToString());
		}
		else
		{
			ULS.SendTraceTag(1633956211u, ULSCat.msoulscat_sessionstateservice, ULSTraceLevel.High, "SessionStateServiceApplication \"{0}\" ({1}) already exists on the farm.", ((SPPersistedObject)sessionStateServiceApplication).Name, ((SPPersistedObject)sessionStateServiceApplication).Id.ToString());
		}
		return sessionStateServiceApplication;
	}

	private static void EnsureRemoveApplication(SessionStateServiceApplication app)
	{
		if (!((SPPersistedObject)(object)app == (SPPersistedObject)null))
		{
			((SPServiceApplication)app).Unprovision(true);
			((SPPersistedObject)app).Delete();
		}
	}

	public void SetDatabaseParameters(SPDatabaseParameters dbparams)
	{
		if (_updateAction == null)
		{
			_updateAction = new SessionStateServiceUpdateAction();
		}
		_updateAction.DatabaseParameters = dbparams;
	}

	internal static void RefreshWebConfigModificationsInternal(SPWebService service, bool shouldHaveModifications)
	{
		ULS.SendTraceTag(1633956214u, ULSCat.msoulscat_sessionstateservice, ULSTraceLevel.Medium, "SessionStateService.RefreshWebConfigModificationsInternal([{0},{1}], {2}) called)", ((SPPersistedObject)service).Name, ((SPPersistedObject)service).Id.ToString(), shouldHaveModifications);
		bool flag = false;
		flag = ((!shouldHaveModifications) ? RemoveWebConfigModifications(service) : EnsureWebConfigModifications(service));
		if (flag)
		{
			ULS.SendTraceTag(1633956215u, ULSCat.msoulscat_sessionstateservice, ULSTraceLevel.Medium, "SessionStateService.RefreshWebConfigModificationsInternal() is calling Update() on the default web service...");
			((SPPersistedObject)service).Update();
			ULS.SendTraceTag(1633956216u, ULSCat.msoulscat_sessionstateservice, ULSTraceLevel.High, "SessionStateService.RefreshWebConfigModificationsInternal() is calling ApplyWebConfigModifications()");
			try
			{
				service.ApplyWebConfigModifications();
			}
			catch (InvalidOperationException ex)
			{
				ULS.SendTraceTag(1651276337u, ULSCat.msoulscat_sessionstateservice, ULSTraceLevel.Medium, "SessionStateService.RefreshWebConfigModificationsInternal() exception thrown: {0}", ex.Message);
				if (ex.InnerException == null || !(ex.InnerException is SPDuplicateObjectException))
				{
					throw;
				}
				ULS.SendTraceTag(1633956217u, ULSCat.msoulscat_sessionstateservice, ULSTraceLevel.Medium, "SessionStateService.RefreshWebConfigModificationsInternal() caught a SPDuplicateObjectException.");
			}
		}
		ULS.SendTraceTag(1633956218u, ULSCat.msoulscat_sessionstateservice, ULSTraceLevel.Medium, "SessionStateService.RefreshWebConfigModificationsInternal() completed (changesMade={0})", flag);
	}

	private static bool RemoveWebConfigModifications(SPWebService webSvc)
	{
		if ((SPPersistedObject)(object)webSvc == (SPPersistedObject)null)
		{
			ULS.SendTraceTag(1651276338u, ULSCat.msoulscat_sessionstateservice, ULSTraceLevel.Medium, "SessionStateService.RemoveWebConfigModifications web service not specified.");
			throw new ArgumentNullException("webSvc");
		}
		ULS.SendTraceTag(1633956400u, ULSCat.msoulscat_sessionstateservice, ULSTraceLevel.Medium, "SessionStateService: RemoveWebConfigModifications(svc:{0}) called.", ((SPPersistedObject)webSvc).Name);
		bool result = false;
		IList<SPWebConfigModification> webConfigModifications = webSvc.WebConfigModifications;
		checked
		{
			for (int num = webConfigModifications.Count - 1; num >= 0; num--)
			{
				if (webConfigModifications[num].Owner == "SessionState")
				{
					ULS.SendTraceTag(1633956401u, ULSCat.msoulscat_sessionstateservice, ULSTraceLevel.Medium, "SessionStateService: RemoveWebConfigModifications() removed {0}\\{1} ({2})", webConfigModifications[num].Path, webConfigModifications[num].Name, webConfigModifications[num].Value);
					webConfigModifications.RemoveAt(num);
					result = true;
				}
			}
			ULS.SendTraceTag(1633956402u, ULSCat.msoulscat_sessionstateservice, ULSTraceLevel.Medium, "SessionStateService: RemoveWebConfigModifications(svc:{0}) exited (changesMade={1})", ((SPPersistedObject)webSvc).Name, result.ToString());
			return result;
		}
	}

	private static bool EnsureWebConfigModifications(SPWebService webSvc)
	{
		if ((SPPersistedObject)(object)webSvc == (SPPersistedObject)null)
		{
			ULS.SendTraceTag(1651276339u, ULSCat.msoulscat_sessionstateservice, ULSTraceLevel.Medium, "SessionStateService.EnsureWebConfigModifications web service not specified.");
			throw new ArgumentNullException("webSvc");
		}
		ULS.SendTraceTag(1633956403u, ULSCat.msoulscat_sessionstateservice, ULSTraceLevel.Medium, "SessionStateService: EnsureWebConfigModifications(svc:{0}) called", ((SPPersistedObject)webSvc).Name);
		bool result = false;
		SPWebConfigModification httpModulesModification = GetHttpModulesModification();
		if (TryMatchModification(httpModulesModification, webSvc.WebConfigModifications, valueMustMatch: true) == null)
		{
			ULS.SendTraceTag(1651276340u, ULSCat.msoulscat_sessionstateservice, ULSTraceLevel.Medium, "SessionStateService: Adding HttpModules to web.config");
			webSvc.WebConfigModifications.Add(httpModulesModification);
			result = true;
		}
		httpModulesModification = GetSessionModuleModification();
		if (TryMatchModification(httpModulesModification, webSvc.WebConfigModifications, valueMustMatch: true) == null)
		{
			ULS.SendTraceTag(1651276341u, ULSCat.msoulscat_sessionstateservice, ULSTraceLevel.Medium, "SessionStateService: Adding SessionModule to web.config");
			webSvc.WebConfigModifications.Add(httpModulesModification);
			result = true;
		}
		httpModulesModification = GetSessionStateModification();
		SPWebConfigModification val = TryMatchModification(httpModulesModification, webSvc.WebConfigModifications, valueMustMatch: false);
		if (val != null && val.Value != httpModulesModification.Value)
		{
			ULS.SendTraceTag(1651276342u, ULSCat.msoulscat_sessionstateservice, ULSTraceLevel.Medium, "SessionStateService: Removing SessionState to web.config ({0} != {1})", val.Value, httpModulesModification.Value);
			webSvc.WebConfigModifications.Remove(val);
			val = null;
		}
		if (val == null)
		{
			ULS.SendTraceTag(1651276343u, ULSCat.msoulscat_sessionstateservice, ULSTraceLevel.Medium, "SessionStateService: Adding SessionState to web.config");
			webSvc.WebConfigModifications.Add(httpModulesModification);
			result = true;
		}
		ULS.SendTraceTag(1633956404u, ULSCat.msoulscat_sessionstateservice, ULSTraceLevel.Medium, "SessionStateService: EnsureWebConfigModifications(svc:{0}) exiting (changesMade={1})", ((SPPersistedObject)webSvc).Name, result.ToString());
		return result;
	}

	private static SPWebConfigModification TryMatchModification(SPWebConfigModification modification, IList<SPWebConfigModification> modifications, bool valueMustMatch)
	{
		//IL_0048: Unknown result type (might be due to invalid IL or missing references)
		//IL_004e: Unknown result type (might be due to invalid IL or missing references)
		foreach (SPWebConfigModification modification2 in modifications)
		{
			if (modification2.Owner == modification.Owner && (modification2.Value == modification.Value || !valueMustMatch) && modification2.Sequence == modification.Sequence && modification2.Type == modification.Type)
			{
				return modification2;
			}
		}
		return null;
	}

	private static SPWebConfigModification GetSessionStateModification()
	{
		//IL_0052: Unknown result type (might be due to invalid IL or missing references)
		//IL_0058: Expected O, but got Unknown
		SessionStateService service = GetService(SPFarm.Local);
		uint num = service.m_timeout;
		if (num < 1 || num > 525600)
		{
			ULS.SendTraceTag(1651276344u, ULSCat.msoulscat_sessionstateservice, ULSTraceLevel.Verbose, "SessionStateService: GetSessionStateModification {0} minutes out of range", num);
			num = 60u;
		}
		SPWebConfigModification val = new SPWebConfigModification("sessionState", "configuration/system.web");
		val.Owner = "SessionState";
		val.Sequence = 500u;
		val.Type = (SPWebConfigModificationType)0;
		val.Value = string.Format(CultureInfo.InvariantCulture, "<sessionState mode=\"SQLServer\" timeout=\"{0}\" allowCustomSqlDatabase=\"true\" sqlConnectionString=\"{1}\" />", new object[2]
		{
			num.ToString(CultureInfo.InvariantCulture),
			((SPDatabase)service.Application.Database).DatabaseConnectionString
		});
		return val;
	}

	private static SPWebConfigModification GetSessionModuleModification()
	{
		//IL_000a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0010: Expected O, but got Unknown
		SPWebConfigModification val = new SPWebConfigModification("add[@name='Session']", "configuration/system.webServer/modules");
		val.Owner = "SessionState";
		val.Sequence = 200u;
		val.Type = (SPWebConfigModificationType)0;
		val.Value = "<add name=\"Session\" type=\"System.Web.SessionState.SessionStateModule\" />";
		return val;
	}

	private static SPWebConfigModification GetHttpModulesModification()
	{
		//IL_000a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0010: Expected O, but got Unknown
		SPWebConfigModification val = new SPWebConfigModification("modules", "configuration/system.webServer");
		val.Owner = "SessionState";
		val.Sequence = 1000u;
		val.Type = (SPWebConfigModificationType)2;
		return val;
	}
}
