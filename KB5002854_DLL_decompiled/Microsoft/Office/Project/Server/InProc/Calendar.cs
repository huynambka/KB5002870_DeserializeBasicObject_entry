using System;
using System.Globalization;
using System.Security.Principal;
using System.Threading;
using Microsoft.Office.Project.Server.Base;
using Microsoft.Office.Project.Server.BusinessLayer;
using Microsoft.Office.Project.Server.Diagnostics;
using Microsoft.Office.Project.Server.Library;
using Microsoft.Office.Project.Server.Schema;
using Microsoft.SharePoint;

namespace Microsoft.Office.Project.Server.InProc;

public class Calendar : BusinessObjectWrapperBase, IDisposable
{
	public Calendar(string siteUrl)
		: base(siteUrl)
	{
	}

	public Calendar(string siteUrl, IIdentity explicitIdentity)
		: base(siteUrl, explicitIdentity)
	{
	}

	public Calendar(IPSContextInfoInternal contextInfo)
		: base(contextInfo)
	{
	}

	public void Dispose()
	{
		Dispose(bDisposing: true);
		GC.SuppressFinalize(this);
	}

	public virtual void CheckOutCalendars(Guid[] array)
	{
		IPlatformContext platformContext = null;
		Microsoft.Office.Project.Server.BusinessLayer.Calendar calendar = null;
		CultureInfo cultureInfo = null;
		CultureInfo cultureInfo2 = null;
		try
		{
			platformContext = base.Context;
			if (!Thread.CurrentThread.CurrentCulture.Equals(CultureInfo.InvariantCulture))
			{
				cultureInfo = Thread.CurrentThread.CurrentCulture;
				Thread.CurrentThread.CurrentCulture = CultureInfo.InvariantCulture;
			}
			if (platformContext != null)
			{
				CultureInfo cultureInfo3 = new CultureInfo(platformContext.LCID);
				if (!Thread.CurrentThread.CurrentUICulture.Equals(cultureInfo3))
				{
					cultureInfo2 = Thread.CurrentThread.CurrentUICulture;
					Thread.CurrentThread.CurrentUICulture = cultureInfo3;
				}
			}
			if (platformContext != null && BusinessObjectWrapperBase.CheckPermissions(platformContext, "CheckOutCalendars", false, true, PSSecurityGlobalPermission.ManageEnterpriseCalendars))
			{
				calendar = new Microsoft.Office.Project.Server.BusinessLayer.Calendar(platformContext);
				calendar.CheckOutCalendars(array);
			}
		}
		catch (Exception exception)
		{
			if (platformContext != null)
			{
				platformContext.Error.HandleTopLevelException(ULSCat.msoulscat_PS_ProjectServerGeneral, exception, "Microsoft.Office.Project.Server.BusinessLayer.Calendar.CheckOutCalendars");
				return;
			}
			throw;
		}
		finally
		{
			if (cultureInfo != null)
			{
				Thread.CurrentThread.CurrentCulture = cultureInfo;
			}
			if (cultureInfo2 != null)
			{
				Thread.CurrentThread.CurrentUICulture = cultureInfo2;
			}
			if (platformContext != null && platformContext.Error.HasErrors)
			{
				Exception ex = BusinessObjectWrapperBase.CreateInProcException(platformContext);
				throw ex;
			}
		}
	}

	public virtual void ElevatedCheckOutCalendars(Guid[] array)
	{
		//IL_001b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0025: Expected O, but got Unknown
		SPSecurity.RunWithElevatedPrivileges((CodeToRunElevated)delegate
		{
			CheckOutCalendars(array);
		});
	}

	public virtual void CheckInCalendars(Guid[] array, bool force)
	{
		IPlatformContext platformContext = null;
		Microsoft.Office.Project.Server.BusinessLayer.Calendar calendar = null;
		CultureInfo cultureInfo = null;
		CultureInfo cultureInfo2 = null;
		try
		{
			platformContext = base.Context;
			if (!Thread.CurrentThread.CurrentCulture.Equals(CultureInfo.InvariantCulture))
			{
				cultureInfo = Thread.CurrentThread.CurrentCulture;
				Thread.CurrentThread.CurrentCulture = CultureInfo.InvariantCulture;
			}
			if (platformContext != null)
			{
				CultureInfo cultureInfo3 = new CultureInfo(platformContext.LCID);
				if (!Thread.CurrentThread.CurrentUICulture.Equals(cultureInfo3))
				{
					cultureInfo2 = Thread.CurrentThread.CurrentUICulture;
					Thread.CurrentThread.CurrentUICulture = cultureInfo3;
				}
			}
			if (platformContext != null)
			{
				calendar = new Microsoft.Office.Project.Server.BusinessLayer.Calendar(platformContext);
				calendar.CheckInCalendars(array, force);
			}
		}
		catch (Exception exception)
		{
			if (platformContext != null)
			{
				platformContext.Error.HandleTopLevelException(ULSCat.msoulscat_PS_ProjectServerGeneral, exception, "Microsoft.Office.Project.Server.BusinessLayer.Calendar.CheckInCalendars");
				return;
			}
			throw;
		}
		finally
		{
			if (cultureInfo != null)
			{
				Thread.CurrentThread.CurrentCulture = cultureInfo;
			}
			if (cultureInfo2 != null)
			{
				Thread.CurrentThread.CurrentUICulture = cultureInfo2;
			}
			if (platformContext != null && platformContext.Error.HasErrors)
			{
				Exception ex = BusinessObjectWrapperBase.CreateInProcException(platformContext);
				throw ex;
			}
		}
	}

	public virtual void ElevatedCheckInCalendars(Guid[] array, bool force)
	{
		//IL_0022: Unknown result type (might be due to invalid IL or missing references)
		//IL_002c: Expected O, but got Unknown
		SPSecurity.RunWithElevatedPrivileges((CodeToRunElevated)delegate
		{
			CheckInCalendars(array, force);
		});
	}

	public virtual void CreateCalendars(CalendarDataSet calendarDataSet, bool validateOnly, bool autoCheckIn)
	{
		IPlatformContext platformContext = null;
		Microsoft.Office.Project.Server.BusinessLayer.Calendar calendar = null;
		CultureInfo cultureInfo = null;
		CultureInfo cultureInfo2 = null;
		try
		{
			platformContext = base.Context;
			if (!Thread.CurrentThread.CurrentCulture.Equals(CultureInfo.InvariantCulture))
			{
				cultureInfo = Thread.CurrentThread.CurrentCulture;
				Thread.CurrentThread.CurrentCulture = CultureInfo.InvariantCulture;
			}
			if (platformContext != null)
			{
				CultureInfo cultureInfo3 = new CultureInfo(platformContext.LCID);
				if (!Thread.CurrentThread.CurrentUICulture.Equals(cultureInfo3))
				{
					cultureInfo2 = Thread.CurrentThread.CurrentUICulture;
					Thread.CurrentThread.CurrentUICulture = cultureInfo3;
				}
			}
			if (platformContext != null && BusinessObjectWrapperBase.CheckPermissions(platformContext, "CreateCalendars", false, true, PSSecurityGlobalPermission.ManageEnterpriseCalendars))
			{
				calendar = new Microsoft.Office.Project.Server.BusinessLayer.Calendar(platformContext);
				calendar.CreateCalendars(calendarDataSet, validateOnly, autoCheckIn);
			}
		}
		catch (Exception exception)
		{
			if (platformContext != null)
			{
				platformContext.Error.HandleTopLevelException(ULSCat.msoulscat_PS_ProjectServerGeneral, exception, "Microsoft.Office.Project.Server.BusinessLayer.Calendar.CreateCalendars");
				return;
			}
			throw;
		}
		finally
		{
			if (cultureInfo != null)
			{
				Thread.CurrentThread.CurrentCulture = cultureInfo;
			}
			if (cultureInfo2 != null)
			{
				Thread.CurrentThread.CurrentUICulture = cultureInfo2;
			}
			if (platformContext != null && platformContext.Error.HasErrors)
			{
				Exception ex = BusinessObjectWrapperBase.CreateInProcException(platformContext);
				throw ex;
			}
		}
	}

	public virtual void ElevatedCreateCalendars(CalendarDataSet calendarDataSet, bool validateOnly, bool autoCheckIn)
	{
		//IL_0029: Unknown result type (might be due to invalid IL or missing references)
		//IL_0033: Expected O, but got Unknown
		SPSecurity.RunWithElevatedPrivileges((CodeToRunElevated)delegate
		{
			CreateCalendars(calendarDataSet, validateOnly, autoCheckIn);
		});
	}

	public virtual void DeleteCalendars(Guid[] calendarGuids)
	{
		IPlatformContext platformContext = null;
		Microsoft.Office.Project.Server.BusinessLayer.Calendar calendar = null;
		CultureInfo cultureInfo = null;
		CultureInfo cultureInfo2 = null;
		try
		{
			platformContext = base.Context;
			if (!Thread.CurrentThread.CurrentCulture.Equals(CultureInfo.InvariantCulture))
			{
				cultureInfo = Thread.CurrentThread.CurrentCulture;
				Thread.CurrentThread.CurrentCulture = CultureInfo.InvariantCulture;
			}
			if (platformContext != null)
			{
				CultureInfo cultureInfo3 = new CultureInfo(platformContext.LCID);
				if (!Thread.CurrentThread.CurrentUICulture.Equals(cultureInfo3))
				{
					cultureInfo2 = Thread.CurrentThread.CurrentUICulture;
					Thread.CurrentThread.CurrentUICulture = cultureInfo3;
				}
			}
			if (platformContext != null && BusinessObjectWrapperBase.CheckPermissions(platformContext, "DeleteCalendars", false, true, PSSecurityGlobalPermission.ManageEnterpriseCalendars))
			{
				calendar = new Microsoft.Office.Project.Server.BusinessLayer.Calendar(platformContext);
				calendar.DeleteCalendars(calendarGuids);
			}
		}
		catch (Exception exception)
		{
			if (platformContext != null)
			{
				platformContext.Error.HandleTopLevelException(ULSCat.msoulscat_PS_ProjectServerGeneral, exception, "Microsoft.Office.Project.Server.BusinessLayer.Calendar.DeleteCalendars");
				return;
			}
			throw;
		}
		finally
		{
			if (cultureInfo != null)
			{
				Thread.CurrentThread.CurrentCulture = cultureInfo;
			}
			if (cultureInfo2 != null)
			{
				Thread.CurrentThread.CurrentUICulture = cultureInfo2;
			}
			if (platformContext != null && platformContext.Error.HasErrors)
			{
				Exception ex = BusinessObjectWrapperBase.CreateInProcException(platformContext);
				throw ex;
			}
		}
	}

	public virtual void ElevatedDeleteCalendars(Guid[] calendarGuids)
	{
		//IL_001b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0025: Expected O, but got Unknown
		SPSecurity.RunWithElevatedPrivileges((CodeToRunElevated)delegate
		{
			DeleteCalendars(calendarGuids);
		});
	}

	public virtual CalendarDataSet ListCalendars()
	{
		CalendarDataSet result = null;
		IPlatformContext platformContext = null;
		Microsoft.Office.Project.Server.BusinessLayer.Calendar calendar = null;
		CultureInfo cultureInfo = null;
		CultureInfo cultureInfo2 = null;
		try
		{
			platformContext = base.Context;
			if (!Thread.CurrentThread.CurrentCulture.Equals(CultureInfo.InvariantCulture))
			{
				cultureInfo = Thread.CurrentThread.CurrentCulture;
				Thread.CurrentThread.CurrentCulture = CultureInfo.InvariantCulture;
			}
			if (platformContext != null)
			{
				CultureInfo cultureInfo3 = new CultureInfo(platformContext.LCID);
				if (!Thread.CurrentThread.CurrentUICulture.Equals(cultureInfo3))
				{
					cultureInfo2 = Thread.CurrentThread.CurrentUICulture;
					Thread.CurrentThread.CurrentUICulture = cultureInfo3;
				}
			}
			if (platformContext != null)
			{
				calendar = new Microsoft.Office.Project.Server.BusinessLayer.Calendar(platformContext);
				result = calendar.ListCalendars();
			}
		}
		catch (Exception exception)
		{
			if (platformContext == null)
			{
				throw;
			}
			platformContext.Error.HandleTopLevelException(ULSCat.msoulscat_PS_ProjectServerGeneral, exception, "Microsoft.Office.Project.Server.BusinessLayer.Calendar.ListCalendars");
		}
		finally
		{
			if (cultureInfo != null)
			{
				Thread.CurrentThread.CurrentCulture = cultureInfo;
			}
			if (cultureInfo2 != null)
			{
				Thread.CurrentThread.CurrentUICulture = cultureInfo2;
			}
			if (platformContext != null && platformContext.Error.HasErrors)
			{
				Exception ex = BusinessObjectWrapperBase.CreateInProcException(platformContext);
				throw ex;
			}
		}
		return result;
	}

	public virtual CalendarDataSet ElevatedListCalendars()
	{
		//IL_001b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0025: Expected O, but got Unknown
		CalendarDataSet retval = null;
		SPSecurity.RunWithElevatedPrivileges((CodeToRunElevated)delegate
		{
			retval = ListCalendars();
		});
		return retval;
	}

	public virtual CalendarDataSet ReadCalendars(string filter, bool autoCheckOut)
	{
		CalendarDataSet result = null;
		IPlatformContext platformContext = null;
		Microsoft.Office.Project.Server.BusinessLayer.Calendar calendar = null;
		CultureInfo cultureInfo = null;
		CultureInfo cultureInfo2 = null;
		try
		{
			platformContext = base.Context;
			if (!Thread.CurrentThread.CurrentCulture.Equals(CultureInfo.InvariantCulture))
			{
				cultureInfo = Thread.CurrentThread.CurrentCulture;
				Thread.CurrentThread.CurrentCulture = CultureInfo.InvariantCulture;
			}
			if (platformContext != null)
			{
				CultureInfo cultureInfo3 = new CultureInfo(platformContext.LCID);
				if (!Thread.CurrentThread.CurrentUICulture.Equals(cultureInfo3))
				{
					cultureInfo2 = Thread.CurrentThread.CurrentUICulture;
					Thread.CurrentThread.CurrentUICulture = cultureInfo3;
				}
			}
			if (platformContext != null && BusinessObjectWrapperBase.CheckPermissions(platformContext, "ReadCalendars", false, true, PSSecurityGlobalPermission.ManageEnterpriseCalendars))
			{
				calendar = new Microsoft.Office.Project.Server.BusinessLayer.Calendar(platformContext);
				result = calendar.ReadCalendars(filter, autoCheckOut);
			}
		}
		catch (Exception exception)
		{
			if (platformContext == null)
			{
				throw;
			}
			platformContext.Error.HandleTopLevelException(ULSCat.msoulscat_PS_ProjectServerGeneral, exception, "Microsoft.Office.Project.Server.BusinessLayer.Calendar.ReadCalendars");
		}
		finally
		{
			if (cultureInfo != null)
			{
				Thread.CurrentThread.CurrentCulture = cultureInfo;
			}
			if (cultureInfo2 != null)
			{
				Thread.CurrentThread.CurrentUICulture = cultureInfo2;
			}
			if (platformContext != null && platformContext.Error.HasErrors)
			{
				Exception ex = BusinessObjectWrapperBase.CreateInProcException(platformContext);
				throw ex;
			}
		}
		return result;
	}

	public virtual CalendarDataSet ElevatedReadCalendars(string filter, bool autoCheckOut)
	{
		//IL_0029: Unknown result type (might be due to invalid IL or missing references)
		//IL_0033: Expected O, but got Unknown
		CalendarDataSet retval = null;
		SPSecurity.RunWithElevatedPrivileges((CodeToRunElevated)delegate
		{
			retval = ReadCalendars(filter, autoCheckOut);
		});
		return retval;
	}

	public virtual void UpdateCalendars(CalendarDataSet calendarDataSet, bool validateOnly, bool autoCheckIn)
	{
		IPlatformContext platformContext = null;
		Microsoft.Office.Project.Server.BusinessLayer.Calendar calendar = null;
		CultureInfo cultureInfo = null;
		CultureInfo cultureInfo2 = null;
		try
		{
			platformContext = base.Context;
			if (!Thread.CurrentThread.CurrentCulture.Equals(CultureInfo.InvariantCulture))
			{
				cultureInfo = Thread.CurrentThread.CurrentCulture;
				Thread.CurrentThread.CurrentCulture = CultureInfo.InvariantCulture;
			}
			if (platformContext != null)
			{
				CultureInfo cultureInfo3 = new CultureInfo(platformContext.LCID);
				if (!Thread.CurrentThread.CurrentUICulture.Equals(cultureInfo3))
				{
					cultureInfo2 = Thread.CurrentThread.CurrentUICulture;
					Thread.CurrentThread.CurrentUICulture = cultureInfo3;
				}
			}
			if (platformContext != null && BusinessObjectWrapperBase.CheckPermissions(platformContext, "UpdateCalendars", false, true, PSSecurityGlobalPermission.ManageEnterpriseCalendars))
			{
				calendar = new Microsoft.Office.Project.Server.BusinessLayer.Calendar(platformContext);
				calendar.UpdateCalendars(calendarDataSet, validateOnly, autoCheckIn);
			}
		}
		catch (Exception exception)
		{
			if (platformContext != null)
			{
				platformContext.Error.HandleTopLevelException(ULSCat.msoulscat_PS_ProjectServerGeneral, exception, "Microsoft.Office.Project.Server.BusinessLayer.Calendar.UpdateCalendars");
				return;
			}
			throw;
		}
		finally
		{
			if (cultureInfo != null)
			{
				Thread.CurrentThread.CurrentCulture = cultureInfo;
			}
			if (cultureInfo2 != null)
			{
				Thread.CurrentThread.CurrentUICulture = cultureInfo2;
			}
			if (platformContext != null && platformContext.Error.HasErrors)
			{
				Exception ex = BusinessObjectWrapperBase.CreateInProcException(platformContext);
				throw ex;
			}
		}
	}

	public virtual void ElevatedUpdateCalendars(CalendarDataSet calendarDataSet, bool validateOnly, bool autoCheckIn)
	{
		//IL_0029: Unknown result type (might be due to invalid IL or missing references)
		//IL_0033: Expected O, but got Unknown
		SPSecurity.RunWithElevatedPrivileges((CodeToRunElevated)delegate
		{
			UpdateCalendars(calendarDataSet, validateOnly, autoCheckIn);
		});
	}
}
