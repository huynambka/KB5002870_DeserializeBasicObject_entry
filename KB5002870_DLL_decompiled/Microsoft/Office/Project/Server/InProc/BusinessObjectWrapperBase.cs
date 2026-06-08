using System;
using System.Linq;
using System.Security.Principal;
using System.Web;
using System.Web.Services.Protocols;
using Microsoft.Office.Project.Server.Base;
using Microsoft.Office.Project.Server.Diagnostics;
using Microsoft.Office.Project.Server.Library;
using Microsoft.SharePoint;
using Microsoft.SharePoint.Administration;

namespace Microsoft.Office.Project.Server.InProc;

public abstract class BusinessObjectWrapperBase
{
	internal IPlatformContext Context { get; private set; }

	protected BusinessObjectWrapperBase(string siteUrl)
	{
		Func<IPlatformContext> createContext = () => ContextFactory.CreatePlatformContextAsFarmAdmin(siteUrl);
		InitializeContext(createContext);
	}

	protected BusinessObjectWrapperBase(string siteUrl, IIdentity identity)
	{
		Func<IPlatformContext> createContext = () => ContextFactory.CreatePlatformContextForIdentity(identity, siteUrl);
		InitializeContext(createContext);
	}

	[CLSCompliant(false)]
	protected BusinessObjectWrapperBase(IPSContextInfoInternal contextInfo)
	{
		Func<IPlatformContext> createContext = () => ContextFactory.CreatePlatformContextForCurrentIdentity(new ContextInfoHeader(contextInfo));
		InitializeContext(createContext);
	}

	private void InitializeContext(Func<IPlatformContext> createContext)
	{
		//IL_0042: Unknown result type (might be due to invalid IL or missing references)
		//IL_0048: Expected O, but got Unknown
		CodeToRunElevated val = null;
		if (HttpContext.Current != null && SPContext.GetContext(HttpContext.Current).Site.WebApplication.IsAdministrationWebApplication)
		{
			if (val == null)
			{
				val = (CodeToRunElevated)delegate
				{
					Context = createContext();
				};
			}
			SPSecurity.RunWithElevatedPrivileges(val);
		}
		if (Context == null)
		{
			Context = createContext();
		}
	}

	internal static bool CheckPermissions(IPlatformContext context, string methodName, bool requiresFarmAdmin, bool requireAllGlobalPermissions, params Guid[] globalPermissions)
	{
		bool flag = false;
		bool flag2 = globalPermissions?.Any() ?? false;
		if (requiresFarmAdmin && SPFarm.Local.CurrentUserIsAdministrator())
		{
			flag = true;
		}
		if (flag2)
		{
			if (requireAllGlobalPermissions)
			{
				if (globalPermissions.All((Guid p) => context.Security.AccessCheckGlobal(p)))
				{
					flag = true;
				}
			}
			else if (context.Security.AccessCheckGlobalAnyOf(globalPermissions))
			{
				flag = true;
			}
		}
		if (flag)
		{
			context.Error.SendTraceTag(1663715u, ULSCat.msoulscat_PS_ProjectSecurity, ULSTraceLevel.Verbose, "Access Granted for user {0} on BusinessObject method {1}.  CheckFarmAdmin={2}, CheckGlobalPerms={3}", context.ResId, methodName, requiresFarmAdmin, flag2);
		}
		else
		{
			context.Error.SendTraceTag(1663744u, ULSCat.msoulscat_PS_ProjectSecurity, ULSTraceLevel.Medium, "Access Denied for user {0} on BusinessObject method {1}.  CheckFarmAdmin={2}, CheckGlobalPerms={3}", context.ResId, methodName, requiresFarmAdmin, flag2);
		}
		return flag;
	}

	internal static Exception CreateInProcException(IPlatformContext errorContext)
	{
		SoapException soapException = errorContext.Error.GetSoapException();
		errorContext.Error.ClearAllErrors();
		throw soapException;
	}

	internal virtual void Dispose(bool bDisposing)
	{
		if (bDisposing)
		{
			Context.Dispose();
			Context = null;
		}
	}
}
