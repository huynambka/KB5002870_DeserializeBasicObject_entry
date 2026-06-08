using System;
using Microsoft.Office.Access.Services.OM;
using Microsoft.Office.Access.Services.WebService;

namespace Microsoft.Office.Access.Services.DataServer.RequestHandler;

internal class ApplicationContext : IApplicationContext, IDisposable
{
	private readonly ContextScope contextScope;

	private readonly MonitoredScopeToLogResponseData monitoredScope;

	private readonly AutoThreadCulture culture;

	private readonly RequestCache requestCache;

	private readonly bool catchAccessDenied;

	public ApplicationContext(CommandParameter parameter, WebMethodType type)
	{
		contextScope = new ContextScope(parameter.RequestContext);
		monitoredScope = new MonitoredScopeToLogResponseData(AccessServicesSubsystem.ADS, type);
		culture = new AutoThreadCulture();
		requestCache = new RequestCache();
		ULSUtilities.LogWebMethodName(type.ToString());
		SetHostProperties(parameter.AppPrincipalIdentifier, out catchAccessDenied);
		ValidateServicesEnabled();
	}

	private static void SetHostProperties(string appPrincipalIdentifier, out bool originalCatchAccessDeniedValue)
	{
		originalCatchAccessDeniedValue = SetCatchAccessDeniedSetting(newValue: false);
		if (appPrincipalIdentifier != null)
		{
			ApplicationHost.SetAppPrincipalIdentifier(appPrincipalIdentifier);
		}
	}

	private static bool SetCatchAccessDeniedSetting(bool newValue)
	{
		bool catchAccessDeniedException = ApplicationHost.CatchAccessDeniedException;
		ApplicationHost.CatchAccessDeniedException = newValue;
		return catchAccessDeniedException;
	}

	public void Dispose()
	{
		contextScope.Dispose();
		monitoredScope.Dispose();
		culture.Dispose();
		requestCache.Dispose();
		SetCatchAccessDeniedSetting(catchAccessDenied);
	}

	private static void ValidateServicesEnabled()
	{
		if (!ApplicationHost.IsAccessServicesEnabled(ContextScope.Current.Application.Url.AbsoluteUri))
		{
			throw new ApplicationDesignException(AccessServerMessageId.AccessServicesDisabled);
		}
	}

	public void LogCustomerAction(string customerAction)
	{
		monitoredScope.UsageData.Operation = customerAction;
	}

	public void LogError(Exception exception)
	{
		monitoredScope.SetErrorDetails(exception);
	}

	public void ValidatePrivileges(UserPrivileges requiredPrivileges)
	{
		if (!ContextScope.Current.User.HasPrivileges(ContextScope.Current.Application, requiredPrivileges))
		{
			throw new UnauthorizedAccessException();
		}
	}

	public void LogUsageNote(string title, string note)
	{
		monitoredScope.AppendNote(title, note);
	}
}
