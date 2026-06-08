using System;
using Microsoft.Office.Web.Common.EnvironmentAdapters;
using Microsoft.Office.Web.Common.Util;

namespace Microsoft.Office.Web.Common.Telemetry;

public static class TelemetryUtils
{
	public static void LogUserInformation(BaseDocument baseDoc)
	{
		if (!Config.GetValue("UserInfoEventSourceEnabled", defaultValue: true))
		{
			return;
		}
		if (baseDoc != null && baseDoc.IsChecked)
		{
			if (Config.GetValue("LogUserInformationMethodDiagnosticLoggingEnabled", defaultValue: false))
			{
				if (string.IsNullOrEmpty(TryGetBaseDocProperty(() => baseDoc.LoggableUserId)))
				{
					Log.TraceTag(36537874u, (LogCategory)913, Log.Level.Info, "LogUserInformation was called, we had a checked basedoc, but LoggableUserId was null or empty");
				}
				else
				{
					Log.TraceTag(36537875u, (LogCategory)913, Log.Level.Info, "LogUserInformation was called, we had a checked basedoc, and LoggableUserId was not null or empty");
				}
			}
			string text = TryGetBaseDocProperty(() => baseDoc.FileSource);
			if (!ConfigSettingsUtil.ListValueContainsEntry("UserInfoLoggingHostDenyList", text))
			{
				UserIdFieldType idField = UserIdFieldType.UserId;
				try
				{
					idField = baseDoc.UserIdField;
				}
				catch (Exception exception)
				{
					Log.TraceTag(25809297u, (LogCategory)385, Log.Level.Verbose, DataMiningLoggingUtils.GetJsonFormattedExceptionInfoForLogging("GettingUserIdFieldForLogUserInformation", exception));
				}
				UserInfoEventSource.LogUserInfo(new UserInfoData
				{
					AllowEarlyFeatures = TryGetBaseDocProperty(() => baseDoc.AllowEarlyFeatures),
					CanonicalUserId = TryGetBaseDocProperty(() => baseDoc.LoggableUserId),
					CanonicalUserIdField = idField.ToString(),
					CanonicalUserIdNamespace = UserIdNamespaceHelper.GetIdNamespace(idField, text).ToString(),
					HostAuthenticationId = new UserIdAndNamespace
					{
						Id = Scrubber.ScrubIdIfNecessary(UserIdNamespaceHelper.GetIdNamespace(UserIdFieldType.HostAuthenticationId, text), TryGetBaseDocProperty(() => baseDoc.HostAuthenticationId)),
						Namespace = UserIdNamespaceHelper.GetIdNamespace(UserIdFieldType.HostAuthenticationId, text).ToString(),
						TenantId = TryGetBaseDocProperty(() => baseDoc.TenantId)
					},
					IsAnonymousUser = TryGetBaseDocProperty(() => baseDoc.IsAnonymousUser),
					IsBusinessUser = TryGetBaseDocProperty(() => baseDoc.LicenseCheckForEditIsEnabled),
					IsEduUser = TryGetBaseDocProperty(() => baseDoc.IsEduUser),
					OwnerId = new UserIdAndNamespace
					{
						Id = TryGetBaseDocProperty(() => baseDoc.LoggableOwnerId),
						Namespace = UserIdNamespaceHelper.GetIdNamespace(UserIdFieldType.OwnerId, text).ToString(),
						TenantId = TryGetBaseDocProperty(() => baseDoc.TenantId)
					},
					Time = DateTime.UtcNow,
					UserId = new UserIdAndNamespace
					{
						Id = Scrubber.ScrubIdIfNecessary(UserIdNamespaceHelper.GetIdNamespace(UserIdFieldType.UserId, text), TryGetBaseDocProperty(() => baseDoc.BestGuessUserId)),
						Namespace = UserIdNamespaceHelper.GetIdNamespace(UserIdFieldType.UserId, text).ToString(),
						TenantId = TryGetBaseDocProperty(() => baseDoc.TenantId)
					},
					WacSessionId = ConfigSettingsUtil.GetSessionIdFromCurrentContextItems()
				});
			}
		}
		else if (Config.GetValue("LogUserInformationMethodDiagnosticLoggingEnabled", defaultValue: false))
		{
			Log.TraceTag(36537876u, (LogCategory)913, Log.Level.Warning, "LogUserInformation was called but we had a {0} basedoc", (baseDoc == null) ? "null" : "non-checked");
		}
	}

	private static T TryGetBaseDocProperty<T>(Func<T> propertyGet)
	{
		try
		{
			return propertyGet();
		}
		catch (Exception exception)
		{
			Log.TraceTag(25809298u, (LogCategory)385, Log.Level.Verbose, DataMiningLoggingUtils.GetJsonFormattedExceptionInfoForLogging("LogUserInformation", exception));
			return default(T);
		}
	}
}
