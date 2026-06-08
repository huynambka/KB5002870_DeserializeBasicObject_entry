using System;
using System.Collections.Generic;
using Microsoft.Office.Access.Services.Database;
using Microsoft.Office.Access.Services.OM;
using Microsoft.Office.Access.Services.Proxy;
using Microsoft.Office.Server.Diagnostics;

namespace Microsoft.Office.Access.Services.MossHost;

internal class HostPropertiesProvider : IHostPropertiesProvider
{
	public bool IsAppLocked()
	{
		bool flag = true;
		if (TryGetHostProperties(out var hostProperties) && hostProperties.TryGetValue(HostProperty.IsLocked.ToString(), out var value))
		{
			flag = string.Equals(value, bool.TrueString, StringComparison.OrdinalIgnoreCase);
		}
		ULS.SendTraceTag(6856983u, ULSCat.msoulscat_ACCSRV_UI, ULSTraceLevel.Medium, "HostPropertiesProvider.IsAppLocked: Result='{0}'", flag);
		return flag;
	}

	public bool UserHasPrivileges(UserPrivileges privileges)
	{
		return ContextScope.Current.User.HasPrivileges(ContextScope.Current.Application, privileges);
	}

	public bool UserIsAuthenticated()
	{
		return ContextScope.Current.User.IsAuthenticated;
	}

	internal static bool TryGetHostProperties(out IDictionary<string, string> hostProperties)
	{
		ULS.SendTraceTag(3772621u, ULSCat.msoulscat_ACCSRV_UI, ULSTraceLevel.Medium, "HostPropertiesProvider.TryGetHostProperties: Start.");
		try
		{
			AccessServerSession accessServerSession = AccessServerSession.CreateOrOpenExistingSession();
			accessServerSession.GetHostProperties(out hostProperties);
			ULS.SendTraceTag(3772622u, ULSCat.msoulscat_ACCSRV_UI, ULSTraceLevel.Medium, "HostPropertiesProvider.TryGetHostProperties: End.");
			return true;
		}
		catch (Exception ex)
		{
			ULS.SendTraceTag(4212758u, ULSCat.msoulscat_ACCSRV_UI, ULSTraceLevel.Medium, "HostPropertiesProvider.TryGetHostProperties: Failed to get host properties. Exception:{{{0}}}", ex);
			hostProperties = new Dictionary<string, string>();
			return false;
		}
	}
}
