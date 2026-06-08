using System;
using Microsoft.Office.Project.Server.Base;
using Microsoft.Office.Project.Server.Diagnostics;
using Microsoft.Office.Project.Server.Library;
using Microsoft.Office.Project.Server.Library.Slapi;

namespace Microsoft.Office.Project.Server.BusinessLayer;

internal class LicenseSecurity
{
	private static string[] LicensedEntities => new string[2] { "Project", "ProjectTeam" };

	public bool CheckLicense(IPJContext context, string methodName)
	{
		string[] licensedEntities = LicensedEntities;
		foreach (string text in licensedEntities)
		{
			if (IsUserLicensedForEntity(context, text))
			{
				LogUserIsLicensedForEntity(context, methodName);
				ProjectLicenseCheckLog logEvent = new ProjectLicenseCheckLog(methodName, text, SiteId(context));
				PSUtility.WriteSLAPILogNoThrowForUnitTests(logEvent);
				return true;
			}
		}
		if (IsCallingIdentityATrustedAccount(context))
		{
			LogIsTrustedAccount(context, methodName);
			return true;
		}
		if (GetCompatibilityLevel(context) < 15)
		{
			LogIsLegacySite(context, methodName);
			return true;
		}
		LogCheckFailed(context, methodName);
		return false;
	}

	protected virtual bool IsUserLicensedForEntity(IPJContext context, string licensableEntity)
	{
		return context.Site.WebApplication.IsUserLicensedForEntity(licensableEntity);
	}

	protected virtual bool IsCallingIdentityATrustedAccount(IPJContext context)
	{
		IPlatformContext platformContext = context as IPlatformContext;
		if (platformContext != null)
		{
			return PJSecurity.IsCallingIdentityATrustedAccount(platformContext.SharedApplication);
		}
		if (context != null)
		{
			return PJSecurity.IsCallingIdentityATrustedAccount(PlatformContextUtility.GetSharedApplication(context.Site));
		}
		throw new ArgumentException("context not of a supported type");
	}

	protected virtual int GetCompatibilityLevel(IPJContext context)
	{
		return context.Site.CompatibilityLevel;
	}

	private void LogUserIsLicensedForEntity(IPJContext context, string methodName)
	{
		IPlatformContext platformContext = context as IPlatformContext;
		if (platformContext != null)
		{
			platformContext.Error.SendTraceTag(4797061u, ULSCat.msoulscat_PS_ProjectSecurity, ULSTraceLevel.Verbose, "License check for BusinessObject method {0} passed - user {1} (resuid={2}) was licensed", methodName, platformContext.ResId, platformContext.ResId);
			return;
		}
		if (context != null)
		{
			if (!KillSwitch.RemoveUserNameLoggingKillSwitch_IsActivated)
			{
				ULS.SendTraceTag(4797062u, ULSCat.msoulscat_PS_ProjectSecurity, ULSTraceLevel.Verbose, "License check for WFE passed - user {0} was licensed", context.UserGuid);
			}
			else
			{
				ULS.SendTraceTag(35997056u, ULSCat.msoulscat_PS_ProjectSecurity, ULSTraceLevel.Verbose, "License check for WFE passed - user {0} (resuid={1}) was licensed", PIIUtility.FormatForPIIScrub(context.UserName), context.UserGuid);
			}
			return;
		}
		throw new ArgumentException("context not of a supported type");
	}

	private void LogIsTrustedAccount(IPJContext context, string methodName)
	{
		IPlatformContext platformContext = context as IPlatformContext;
		if (platformContext != null)
		{
			platformContext.Error.SendTraceTag(4797063u, ULSCat.msoulscat_PS_ProjectSecurity, ULSTraceLevel.Verbose, "License check for BusinessObject method {0} passed - user {1} is a trusted account", methodName, platformContext.ResId);
			return;
		}
		if (context != null)
		{
			ULS.SendTraceTag(4797064u, ULSCat.msoulscat_PS_ProjectSecurity, ULSTraceLevel.Verbose, "License check for WFE passed - user {0} is a trusted account", context.UserGuid);
			return;
		}
		throw new ArgumentException("context not of a supported type");
	}

	private void LogIsLegacySite(IPJContext context, string methodName)
	{
		IPlatformContext platformContext = context as IPlatformContext;
		if (platformContext != null)
		{
			platformContext.Error.SendTraceTag(4797065u, ULSCat.msoulscat_PS_ProjectSecurity, ULSTraceLevel.Medium, "Skipping license check for BusinessObject method {0} due to SPSite.CompatibilityLevel", methodName);
			return;
		}
		if (context != null)
		{
			ULS.SendTraceTag(4797066u, ULSCat.msoulscat_PS_ProjectSecurity, ULSTraceLevel.Medium, "Skipping license check due to SPSite.CompatibilityLevel");
			return;
		}
		throw new ArgumentException("context not of a supported type");
	}

	private void LogCheckFailed(IPJContext context, string methodName)
	{
		IPlatformContext platformContext = context as IPlatformContext;
		if (platformContext != null)
		{
			platformContext.Error.AddGeneralErrorTag(4797069u, ULSCat.msoulscat_PS_ProjectSecurity, "License", PSErrorID.GeneralNotLicensed, methodName, platformContext.ResId);
			return;
		}
		if (context != null)
		{
			if (!KillSwitch.RemoveUserNameLoggingKillSwitch_IsActivated)
			{
				ULS.SendTraceTag(4797070u, ULSCat.msoulscat_PS_ProjectSecurity, ULSTraceLevel.Medium, "License check for WFE failed - user {0}", context.UserGuid);
			}
			else
			{
				ULS.SendTraceTag(35997057u, ULSCat.msoulscat_PS_ProjectSecurity, ULSTraceLevel.Medium, "License check for WFE failed - user {0} (resuid={1}) ", PIIUtility.FormatForPIIScrub(context.UserName), context.UserGuid);
			}
			return;
		}
		throw new ArgumentException("context not of a supported type");
	}

	protected virtual Guid SiteId(IPJContext context)
	{
		return context.Site.ID;
	}
}
