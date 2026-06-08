using System;
using System.Security;
using System.Security.Permissions;
using Microsoft.Office.InfoPath.Server.Resources;
using Microsoft.Office.InfoPath.Server.SolutionLifetime;
using Microsoft.Office.InfoPath.Server.Util;

namespace Microsoft.Office.InfoPath.Server.DocumentLifetime;

internal sealed class OMSecurityContext
{
	internal static void ExecuteOMCall(Document document, SecurityLevel methodSecurityLevel, OMCall d)
	{
		ExecuteOMCall(document, methodSecurityLevel, OMExceptionManager.DefaultExceptionFilter, d);
	}

	internal static void ExecuteOMCall(Solution solution, SecurityLevel methodSecurityLevel, OMCall d)
	{
		ExecuteOMCall(solution, methodSecurityLevel, OMExceptionManager.DefaultExceptionFilter, d);
	}

	internal static void ExecuteOMCall(Document document, SecurityLevel methodSecurityLevel, ExceptionFilter exceptionFilter, OMCall d)
	{
		if (document == null)
		{
			throw new ArgumentNullException(InfoPathResourceManager.GetString(InfoPathResourceManager.Ids.OMNullArgument));
		}
		using (new GlobalStorageContext(document.HostInformation.FormID))
		{
			ExecuteOMCall(document.Solution, methodSecurityLevel, exceptionFilter, d);
		}
	}

	internal static void ExecuteOMCall(Solution solution, SecurityLevel methodSecurityLevel, ExceptionFilter exceptionFilter, OMCall d)
	{
		if (methodSecurityLevel == SecurityLevel.Domain)
		{
			if (!PartialTrustExecutorHelper.IsPartialTrustAppDomain)
			{
				SecurityZone zone = (solution.SecurityManager.FullTrustLevelConfig ? SecurityZone.Intranet : SecurityZone.MyComputer);
				PermissionSet permissionSet = new PermissionSet(PermissionState.None);
				permissionSet.AddPermission(new ZoneIdentityPermission(zone));
				string urlEvidence = solution.BusinessLogicLoader.UrlEvidence;
				if (!solution.SecurityManager.FullTrustLevelConfig)
				{
					permissionSet.AddPermission(new UrlIdentityPermission(urlEvidence));
				}
				permissionSet.Demand();
			}
		}
		else
		{
			new NamedPermissionSet("FullTrust").Demand();
		}
		new NamedPermissionSet("FullTrust").Assert();
		try
		{
			OMExceptionManager.ExecuteOMCallWithExceptions(d, exceptionFilter);
		}
		finally
		{
			CodeAccessPermission.RevertAssert();
		}
	}

	internal static void ExecuteOMCall(Solution solution, SecurityLevel methodSecurityLevel, CodeAccessPermission permissionsToAssert, OMCall d)
	{
		switch (methodSecurityLevel)
		{
		case SecurityLevel.Domain:
			if (!PartialTrustExecutorHelper.IsPartialTrustAppDomain)
			{
				SecurityZone zone = (solution.SecurityManager.FullTrustLevelConfig ? SecurityZone.Intranet : SecurityZone.MyComputer);
				PermissionSet permissionSet = new PermissionSet(PermissionState.None);
				permissionSet.AddPermission(new ZoneIdentityPermission(zone));
				string urlEvidence = solution.BusinessLogicLoader.UrlEvidence;
				if (!solution.SecurityManager.FullTrustLevelConfig)
				{
					permissionSet.AddPermission(new UrlIdentityPermission(urlEvidence));
				}
				permissionSet.Demand();
			}
			break;
		case SecurityLevel.FullTrust:
			new NamedPermissionSet("FullTrust").Demand();
			break;
		}
		permissionsToAssert.Assert();
		try
		{
			OMExceptionManager.ExecuteOMCallWithExceptions(d, OMExceptionManager.DefaultExceptionFilter);
		}
		finally
		{
			CodeAccessPermission.RevertAssert();
		}
	}
}
