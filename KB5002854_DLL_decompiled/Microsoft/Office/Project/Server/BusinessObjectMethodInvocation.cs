using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Globalization;
using System.Linq;
using System.Threading;
using System.Web;
using Cil;
using Microsoft.Office.Project.Server.Base;
using Microsoft.Office.Project.Server.BusinessLayer;
using Microsoft.Office.Project.Server.Diagnostics;
using Microsoft.Office.Project.Server.GlobalEnums;
using Microsoft.Office.Project.Server.Library;
using Microsoft.Office.Project.Server.Schema;
using Microsoft.Office.Project.Server.Utility;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Flighting;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.Office.Project.Server;

internal class BusinessObjectMethodInvocation
{
	public delegate Exception ConvertContextErrorsIntoExceptionDelegate(IPSError error);

	private IPlatformContext _context;

	private ConvertContextErrorsIntoExceptionDelegate _errorConversionDelegate;

	private string _businessObjectName;

	protected string MethodName { private get; set; }

	protected LicenseSecurity LicenseSecurity { private get; set; }

	public BusinessObjectMethodInvocation(IPlatformContext context, string businessObjectName, ConvertContextErrorsIntoExceptionDelegate errorConversionDelegate)
	{
		if (context == null)
		{
			throw new ArgumentNullException("context");
		}
		if (businessObjectName == null)
		{
			throw new ArgumentNullException("businessObjectName");
		}
		if (errorConversionDelegate == null)
		{
			throw new ArgumentNullException("errorConversionDelegate");
		}
		_context = context;
		_businessObjectName = businessObjectName;
		_errorConversionDelegate = errorConversionDelegate;
		LicenseSecurity = new LicenseSecurity();
	}

	public void InvokeBusinessObjectMethod(string methodName, IEnumerable<Action> actions)
	{
		//IL_002f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0036: Expected O, but got Unknown
		Stopwatch stopwatch = Stopwatch.StartNew();
		bool exceptionThrown = false;
		MethodName = _businessObjectName + "." + methodName;
		SPMonitoredScope val = new SPMonitoredScope("Invoking business object method " + MethodName);
		try
		{
			_context.Error.ClearAllErrors();
			CultureInfo currentCulture = Thread.CurrentThread.CurrentCulture;
			try
			{
				Thread.CurrentThread.CurrentCulture = CultureInfo.InvariantCulture;
				foreach (Action action in actions)
				{
					action();
					if (_context.Error.HasErrors)
					{
						break;
					}
				}
			}
			catch (Exception exception)
			{
				_context.Error.HandleTopLevelException(ULSCat.msoulscat_PS_ProjectServerGeneral, exception, MethodName);
				exceptionThrown = true;
			}
			finally
			{
				Thread.CurrentThread.CurrentCulture = currentCulture;
				stopwatch.Stop();
				LogBusinessObjectInvocationLatency(methodName, (int)stopwatch.ElapsedMilliseconds, exceptionThrown);
				if (_context.Error.HasErrors)
				{
					throw _errorConversionDelegate(_context.Error);
				}
				_context.ResetRequestState();
			}
		}
		finally
		{
			((IDisposable)val)?.Dispose();
		}
	}

	private void LogBusinessObjectInvocationLatency(string methodName, int latencyMs, bool exceptionThrown)
	{
		//IL_0004: Unknown result type (might be due to invalid IL or missing references)
		//IL_001e: Unknown result type (might be due to invalid IL or missing references)
		//IL_001a: Unknown result type (might be due to invalid IL or missing references)
		//IL_002b: Unknown result type (might be due to invalid IL or missing references)
		QosErrorType errorType = (exceptionThrown ? ((QosErrorType)2) : ((!_context.Error.HasErrors) ? ((QosErrorType)0) : ((QosErrorType)1)));
		string errorCode = null;
		GenevaLogger.LogGenevaEvent(_context, SPFeatureId.Project_Service, methodName, latencyMs, errorType, errorCode);
	}

	public void EnsureNotInVisibilityMode(Guid projUid)
	{
		if (IsProjectInVisibilityMode(projUid))
		{
			_context.Error.AddGeneralErrorTag(8262159u, ULSCat.msoulscat_PS_ProjectServerGeneral, string.Format(CultureInfo.InvariantCulture, "Cannot invoke BusinessObject method {0} because project is in visibility mode.", new object[1] { MethodName }), PSErrorID.ProjectCannotUpdateDueToVisibilityMode);
		}
	}

	public void EnsureNotInVisibilityMode(ProjectDataSet ds)
	{
		if (IsProjectInVisibilityMode(ds))
		{
			_context.Error.AddGeneralErrorTag(8262160u, ULSCat.msoulscat_PS_ProjectServerGeneral, string.Format(CultureInfo.InvariantCulture, "Cannot invoke BusinessObject method {0} because project is in visibility mode.", new object[1] { MethodName }), PSErrorID.ProjectCannotUpdateDueToVisibilityMode);
		}
	}

	public void EnsureNotInReadOnlyMode()
	{
		if (_context != null && _context.IsReadOnly)
		{
			_context.Error.AddGeneralErrorTag(8262161u, ULSCat.msoulscat_PS_ProjectServerGeneral, string.Format(CultureInfo.InvariantCulture, "Cannot invoke BusinessObject method {0} because project server instance is in Read-Only mode", new object[1] { MethodName }), PSErrorID.GeneralDalDatabaseIsReadOnly);
		}
		_context.EnsureDatabaseConnectionNotStale();
	}

	public void EnsureNotHttpGetRequest()
	{
		if (HttpContext.Current != null && HttpContext.Current.Request != null && HttpContext.Current.Request.HttpMethod == "GET")
		{
			if (Flighting.IsFlightEnabled(_context, ExpFeatureId.ProjectServer_CanaryCheckForPSI))
			{
				_context.Error.AddGeneralErrorTag(19931584u, ULSCat.msoulscat_PS_ProjectSecurity, string.Format(CultureInfo.InvariantCulture, "Cannot invoke BusinessObject method {0} because we are trying to invoke a non-read-only safe method through HTTP Get", new object[1] { MethodName }), PSErrorID.SecurityCannotInvokeNonReadOnlyMethodThroughGet);
			}
			else
			{
				_context.Error.SendTraceTag(18494238u, ULSCat.msoulscat_PS_ProjectSecurity, ULSTraceLevel.High, string.Format(CultureInfo.InvariantCulture, "A non read-only safe method {0} invoked through HTTP Get. SiteId: {1}", new object[2] { MethodName, _context.SiteId }));
			}
		}
	}

	public void EnsureNotDelegating()
	{
		if (_context.ContextInfo.DelegateGuid != Guid.Empty)
		{
			_context.Error.AddGeneralErrorTag(8262162u, ULSCat.msoulscat_PS_ProjectServerGeneral, string.Format(CultureInfo.InvariantCulture, "Cannot call BusinessObject method {0} while a delegation is active for the calling user.", new object[1] { MethodName }), PSErrorID.GeneralDelegationActiveForCurrentUser);
		}
	}

	public void CheckPermissions(bool requiresFarmAdmin, bool requireAllGlobalPermissions, params Guid[] globalPermissions)
	{
		bool flag = false;
		bool flag2 = globalPermissions?.Any() ?? false;
		if (requiresFarmAdmin && SPFarm.Local.CurrentUserIsAdministrator(true))
		{
			flag = true;
		}
		if (flag2)
		{
			if (requireAllGlobalPermissions)
			{
				if (globalPermissions.All((Guid p) => _context.Security.AccessCheckGlobal(p)))
				{
					flag = true;
				}
			}
			else if (_context.Security.AccessCheckGlobalAnyOf(globalPermissions))
			{
				flag = true;
			}
		}
		if (flag)
		{
			_context.Error.SendTraceTag(8262163u, ULSCat.msoulscat_PS_ProjectSecurity, ULSTraceLevel.Verbose, "Access Granted for user {0} on BusinessObject method {1}.  CheckFarmAdmin={2}, CheckGlobalPerms={3}", _context.ResId, MethodName, requiresFarmAdmin, flag2);
		}
		else
		{
			_context.Error.SendTraceTag(8262164u, ULSCat.msoulscat_PS_ProjectSecurity, ULSTraceLevel.Medium, "Access Denied for user {0} on BusinessObject method {1}.  CheckFarmAdmin={2}, CheckGlobalPerms={3}", _context.ResId, MethodName, requiresFarmAdmin, flag2);
			_context.Error.AddGeneralErrorTag(8262165u, ULSCat.msoulscat_PS_ProjectServerGeneral, "Access Denied on BusinessObject method " + MethodName, PSErrorID.GeneralSecurityAccessDenied);
		}
	}

	public void CheckLicense()
	{
		LicenseSecurity.CheckLicense(_context, MethodName);
	}

	private bool IsProjectInVisibilityMode(Guid projUid)
	{
		return Microsoft.Office.Project.Server.BusinessLayer.Project.IsProjectInVisibilityMode(_context, projUid);
	}

	private bool IsProjectInVisibilityMode(ProjectDataSet ds)
	{
		if (ds != null && ds.Project != null && ds.Project.Count > 0)
		{
			return IsProjectInVisibilityMode(ds.Project[0].PROJ_UID);
		}
		return false;
	}
}
