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

public class View : BusinessObjectWrapperBase, IDisposable
{
	public View(string siteUrl)
		: base(siteUrl)
	{
	}

	public View(string siteUrl, IIdentity explicitIdentity)
		: base(siteUrl, explicitIdentity)
	{
	}

	public View(IPSContextInfoInternal contextInfo)
		: base(contextInfo)
	{
	}

	public void Dispose()
	{
		Dispose(bDisposing: true);
		GC.SuppressFinalize(this);
	}

	public virtual int CopyViewReports(Guid view_uid, string view_new_name)
	{
		int result = 0;
		IPlatformContext platformContext = null;
		Microsoft.Office.Project.Server.BusinessLayer.View view = null;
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
			if (platformContext != null && BusinessObjectWrapperBase.CheckPermissions(platformContext, "CopyViewReports", false, true, PSSecurityGlobalPermission.ManageViews))
			{
				view = new Microsoft.Office.Project.Server.BusinessLayer.View(platformContext);
				result = view.CopyViewReports(view_uid, view_new_name);
			}
		}
		catch (Exception exception)
		{
			if (platformContext == null)
			{
				throw;
			}
			platformContext.Error.HandleTopLevelException(ULSCat.msoulscat_PS_ProjectServerGeneral, exception, "Microsoft.Office.Project.Server.BusinessLayer.View.CopyViewReports");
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

	public virtual int ElevatedCopyViewReports(Guid view_uid, string view_new_name)
	{
		//IL_0029: Unknown result type (might be due to invalid IL or missing references)
		//IL_0033: Expected O, but got Unknown
		int retval = 0;
		SPSecurity.RunWithElevatedPrivileges((CodeToRunElevated)delegate
		{
			retval = CopyViewReports(view_uid, view_new_name);
		});
		return retval;
	}

	public virtual int DeleteViewReports(Guid view_uid)
	{
		int result = 0;
		IPlatformContext platformContext = null;
		Microsoft.Office.Project.Server.BusinessLayer.View view = null;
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
			if (platformContext != null && BusinessObjectWrapperBase.CheckPermissions(platformContext, "DeleteViewReports", false, true, PSSecurityGlobalPermission.ManageViews))
			{
				view = new Microsoft.Office.Project.Server.BusinessLayer.View(platformContext);
				result = view.DeleteViewReports(view_uid);
			}
		}
		catch (Exception exception)
		{
			if (platformContext == null)
			{
				throw;
			}
			platformContext.Error.HandleTopLevelException(ULSCat.msoulscat_PS_ProjectServerGeneral, exception, "Microsoft.Office.Project.Server.BusinessLayer.View.DeleteViewReports");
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

	public virtual int ElevatedDeleteViewReports(Guid view_uid)
	{
		//IL_0022: Unknown result type (might be due to invalid IL or missing references)
		//IL_002c: Expected O, but got Unknown
		int retval = 0;
		SPSecurity.RunWithElevatedPrivileges((CodeToRunElevated)delegate
		{
			retval = DeleteViewReports(view_uid);
		});
		return retval;
	}

	public virtual ViewFieldsDataSet ReadWorkFields()
	{
		ViewFieldsDataSet result = null;
		IPlatformContext platformContext = null;
		Microsoft.Office.Project.Server.BusinessLayer.View view = null;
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
			if (platformContext != null && BusinessObjectWrapperBase.CheckPermissions(platformContext, "ReadWorkFields", false, true, PSSecurityGlobalPermission.ManageViews))
			{
				view = new Microsoft.Office.Project.Server.BusinessLayer.View(platformContext);
				result = view.ReadWorkFields();
			}
		}
		catch (Exception exception)
		{
			if (platformContext == null)
			{
				throw;
			}
			platformContext.Error.HandleTopLevelException(ULSCat.msoulscat_PS_ProjectServerGeneral, exception, "Microsoft.Office.Project.Server.BusinessLayer.View.ReadWorkFields");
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

	public virtual ViewFieldsDataSet ElevatedReadWorkFields()
	{
		//IL_001b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0025: Expected O, but got Unknown
		ViewFieldsDataSet retval = null;
		SPSecurity.RunWithElevatedPrivileges((CodeToRunElevated)delegate
		{
			retval = ReadWorkFields();
		});
		return retval;
	}

	public virtual ViewFieldsDataSet ReadTimeSheetFields()
	{
		ViewFieldsDataSet result = null;
		IPlatformContext platformContext = null;
		Microsoft.Office.Project.Server.BusinessLayer.View view = null;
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
			if (platformContext != null && BusinessObjectWrapperBase.CheckPermissions(platformContext, "ReadTimeSheetFields", false, true, PSSecurityGlobalPermission.ManageViews))
			{
				view = new Microsoft.Office.Project.Server.BusinessLayer.View(platformContext);
				result = view.ReadTimeSheetFields();
			}
		}
		catch (Exception exception)
		{
			if (platformContext == null)
			{
				throw;
			}
			platformContext.Error.HandleTopLevelException(ULSCat.msoulscat_PS_ProjectServerGeneral, exception, "Microsoft.Office.Project.Server.BusinessLayer.View.ReadTimeSheetFields");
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

	public virtual ViewFieldsDataSet ElevatedReadTimeSheetFields()
	{
		//IL_001b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0025: Expected O, but got Unknown
		ViewFieldsDataSet retval = null;
		SPSecurity.RunWithElevatedPrivileges((CodeToRunElevated)delegate
		{
			retval = ReadTimeSheetFields();
		});
		return retval;
	}

	public virtual ViewFieldsDataSet ReadProjectFields(Guid table_uid)
	{
		ViewFieldsDataSet result = null;
		IPlatformContext platformContext = null;
		Microsoft.Office.Project.Server.BusinessLayer.View view = null;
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
			if (platformContext != null && BusinessObjectWrapperBase.CheckPermissions(platformContext, "ReadProjectFields", false, true, PSSecurityGlobalPermission.ManageViews))
			{
				view = new Microsoft.Office.Project.Server.BusinessLayer.View(platformContext);
				result = view.ReadProjectFields(table_uid);
			}
		}
		catch (Exception exception)
		{
			if (platformContext == null)
			{
				throw;
			}
			platformContext.Error.HandleTopLevelException(ULSCat.msoulscat_PS_ProjectServerGeneral, exception, "Microsoft.Office.Project.Server.BusinessLayer.View.ReadProjectFields");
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

	public virtual ViewFieldsDataSet ElevatedReadProjectFields(Guid table_uid)
	{
		//IL_0022: Unknown result type (might be due to invalid IL or missing references)
		//IL_002c: Expected O, but got Unknown
		ViewFieldsDataSet retval = null;
		SPSecurity.RunWithElevatedPrivileges((CodeToRunElevated)delegate
		{
			retval = ReadProjectFields(table_uid);
		});
		return retval;
	}

	public virtual ViewFieldsDataSet ReadPortfolioFields()
	{
		ViewFieldsDataSet result = null;
		IPlatformContext platformContext = null;
		Microsoft.Office.Project.Server.BusinessLayer.View view = null;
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
			if (platformContext != null && BusinessObjectWrapperBase.CheckPermissions(platformContext, "ReadPortfolioFields", false, true, PSSecurityGlobalPermission.ManageViews))
			{
				view = new Microsoft.Office.Project.Server.BusinessLayer.View(platformContext);
				result = view.ReadPortfolioFields();
			}
		}
		catch (Exception exception)
		{
			if (platformContext == null)
			{
				throw;
			}
			platformContext.Error.HandleTopLevelException(ULSCat.msoulscat_PS_ProjectServerGeneral, exception, "Microsoft.Office.Project.Server.BusinessLayer.View.ReadPortfolioFields");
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

	public virtual ViewFieldsDataSet ElevatedReadPortfolioFields()
	{
		//IL_001b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0025: Expected O, but got Unknown
		ViewFieldsDataSet retval = null;
		SPSecurity.RunWithElevatedPrivileges((CodeToRunElevated)delegate
		{
			retval = ReadPortfolioFields();
		});
		return retval;
	}

	public virtual ViewFieldsDataSet ReadResourceCenterFields()
	{
		ViewFieldsDataSet result = null;
		IPlatformContext platformContext = null;
		Microsoft.Office.Project.Server.BusinessLayer.View view = null;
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
			if (platformContext != null && BusinessObjectWrapperBase.CheckPermissions(platformContext, "ReadResourceCenterFields", false, true, PSSecurityGlobalPermission.ManageViews))
			{
				view = new Microsoft.Office.Project.Server.BusinessLayer.View(platformContext);
				result = view.ReadResourceCenterFields();
			}
		}
		catch (Exception exception)
		{
			if (platformContext == null)
			{
				throw;
			}
			platformContext.Error.HandleTopLevelException(ULSCat.msoulscat_PS_ProjectServerGeneral, exception, "Microsoft.Office.Project.Server.BusinessLayer.View.ReadResourceCenterFields");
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

	public virtual ViewFieldsDataSet ElevatedReadResourceCenterFields()
	{
		//IL_001b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0025: Expected O, but got Unknown
		ViewFieldsDataSet retval = null;
		SPSecurity.RunWithElevatedPrivileges((CodeToRunElevated)delegate
		{
			retval = ReadResourceCenterFields();
		});
		return retval;
	}

	public virtual ViewFieldsDataSet ReadResourceAssignmentFields()
	{
		ViewFieldsDataSet result = null;
		IPlatformContext platformContext = null;
		Microsoft.Office.Project.Server.BusinessLayer.View view = null;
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
			if (platformContext != null && BusinessObjectWrapperBase.CheckPermissions(platformContext, "ReadResourceAssignmentFields", false, true, PSSecurityGlobalPermission.ManageViews))
			{
				view = new Microsoft.Office.Project.Server.BusinessLayer.View(platformContext);
				result = view.ReadResourceAssignmentFields();
			}
		}
		catch (Exception exception)
		{
			if (platformContext == null)
			{
				throw;
			}
			platformContext.Error.HandleTopLevelException(ULSCat.msoulscat_PS_ProjectServerGeneral, exception, "Microsoft.Office.Project.Server.BusinessLayer.View.ReadResourceAssignmentFields");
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

	public virtual ViewFieldsDataSet ElevatedReadResourceAssignmentFields()
	{
		//IL_001b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0025: Expected O, but got Unknown
		ViewFieldsDataSet retval = null;
		SPSecurity.RunWithElevatedPrivileges((CodeToRunElevated)delegate
		{
			retval = ReadResourceAssignmentFields();
		});
		return retval;
	}

	public virtual ViewFieldsDataSet ReadResourcePlanFields()
	{
		ViewFieldsDataSet result = null;
		IPlatformContext platformContext = null;
		Microsoft.Office.Project.Server.BusinessLayer.View view = null;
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
			if (platformContext != null && BusinessObjectWrapperBase.CheckPermissions(platformContext, "ReadResourcePlanFields", false, true, PSSecurityGlobalPermission.ManageViews))
			{
				view = new Microsoft.Office.Project.Server.BusinessLayer.View(platformContext);
				result = view.ReadResourcePlanFields();
			}
		}
		catch (Exception exception)
		{
			if (platformContext == null)
			{
				throw;
			}
			platformContext.Error.HandleTopLevelException(ULSCat.msoulscat_PS_ProjectServerGeneral, exception, "Microsoft.Office.Project.Server.BusinessLayer.View.ReadResourcePlanFields");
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

	public virtual ViewFieldsDataSet ElevatedReadResourcePlanFields()
	{
		//IL_001b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0025: Expected O, but got Unknown
		ViewFieldsDataSet retval = null;
		SPSecurity.RunWithElevatedPrivileges((CodeToRunElevated)delegate
		{
			retval = ReadResourcePlanFields();
		});
		return retval;
	}

	public virtual GanttSchemesDataSet ReadGanttSchemes(int scheme_type)
	{
		GanttSchemesDataSet result = null;
		IPlatformContext platformContext = null;
		Microsoft.Office.Project.Server.BusinessLayer.View view = null;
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
			if (platformContext != null && BusinessObjectWrapperBase.CheckPermissions(platformContext, "ReadGanttSchemes", false, true, PSSecurityGlobalPermission.ManageViews))
			{
				view = new Microsoft.Office.Project.Server.BusinessLayer.View(platformContext);
				result = view.ReadGanttSchemes(scheme_type);
			}
		}
		catch (Exception exception)
		{
			if (platformContext == null)
			{
				throw;
			}
			platformContext.Error.HandleTopLevelException(ULSCat.msoulscat_PS_ProjectServerGeneral, exception, "Microsoft.Office.Project.Server.BusinessLayer.View.ReadGanttSchemes");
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

	public virtual GanttSchemesDataSet ElevatedReadGanttSchemes(int scheme_type)
	{
		//IL_0022: Unknown result type (might be due to invalid IL or missing references)
		//IL_002c: Expected O, but got Unknown
		GanttSchemesDataSet retval = null;
		SPSecurity.RunWithElevatedPrivileges((CodeToRunElevated)delegate
		{
			retval = ReadGanttSchemes(scheme_type);
		});
		return retval;
	}

	public virtual PWAViewReportsDataSet ReadViewSummaries()
	{
		PWAViewReportsDataSet result = null;
		IPlatformContext platformContext = null;
		Microsoft.Office.Project.Server.BusinessLayer.View view = null;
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
			if (platformContext != null && BusinessObjectWrapperBase.CheckPermissions(platformContext, "ReadViewSummaries", false, false, PSSecurityGlobalPermission.ManageSecurity, PSSecurityGlobalPermission.ManageViews))
			{
				view = new Microsoft.Office.Project.Server.BusinessLayer.View(platformContext);
				result = view.ReadViewSummaries();
			}
		}
		catch (Exception exception)
		{
			if (platformContext == null)
			{
				throw;
			}
			platformContext.Error.HandleTopLevelException(ULSCat.msoulscat_PS_ProjectServerGeneral, exception, "Microsoft.Office.Project.Server.BusinessLayer.View.ReadViewSummaries");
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

	public virtual PWAViewReportsDataSet ElevatedReadViewSummaries()
	{
		//IL_001b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0025: Expected O, but got Unknown
		PWAViewReportsDataSet retval = null;
		SPSecurity.RunWithElevatedPrivileges((CodeToRunElevated)delegate
		{
			retval = ReadViewSummaries();
		});
		return retval;
	}

	public virtual PWAViewReportsDataSet ReadView(Guid view_uid)
	{
		PWAViewReportsDataSet result = null;
		IPlatformContext platformContext = null;
		Microsoft.Office.Project.Server.BusinessLayer.View view = null;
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
			if (platformContext != null && BusinessObjectWrapperBase.CheckPermissions(platformContext, "ReadView", false, true, PSSecurityGlobalPermission.LogOn))
			{
				view = new Microsoft.Office.Project.Server.BusinessLayer.View(platformContext);
				result = view.ReadView(view_uid);
			}
		}
		catch (Exception exception)
		{
			if (platformContext == null)
			{
				throw;
			}
			platformContext.Error.HandleTopLevelException(ULSCat.msoulscat_PS_ProjectServerGeneral, exception, "Microsoft.Office.Project.Server.BusinessLayer.View.ReadView");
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

	public virtual PWAViewReportsDataSet ElevatedReadView(Guid view_uid)
	{
		//IL_0022: Unknown result type (might be due to invalid IL or missing references)
		//IL_002c: Expected O, but got Unknown
		PWAViewReportsDataSet retval = null;
		SPSecurity.RunWithElevatedPrivileges((CodeToRunElevated)delegate
		{
			retval = ReadView(view_uid);
		});
		return retval;
	}

	public virtual PWAViewReportsDataSet ReadTimesheetView(Guid ts_uid, Guid view_uid)
	{
		PWAViewReportsDataSet result = null;
		IPlatformContext platformContext = null;
		Microsoft.Office.Project.Server.BusinessLayer.View view = null;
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
			if (platformContext != null && BusinessObjectWrapperBase.CheckPermissions(platformContext, "ReadTimesheetView", false, true, PSSecurityGlobalPermission.LogOn))
			{
				view = new Microsoft.Office.Project.Server.BusinessLayer.View(platformContext);
				result = view.ReadTimesheetView(ts_uid, view_uid);
			}
		}
		catch (Exception exception)
		{
			if (platformContext == null)
			{
				throw;
			}
			platformContext.Error.HandleTopLevelException(ULSCat.msoulscat_PS_ProjectServerGeneral, exception, "Microsoft.Office.Project.Server.BusinessLayer.View.ReadTimesheetView");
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

	public virtual PWAViewReportsDataSet ElevatedReadTimesheetView(Guid ts_uid, Guid view_uid)
	{
		//IL_0029: Unknown result type (might be due to invalid IL or missing references)
		//IL_0033: Expected O, but got Unknown
		PWAViewReportsDataSet retval = null;
		SPSecurity.RunWithElevatedPrivileges((CodeToRunElevated)delegate
		{
			retval = ReadTimesheetView(ts_uid, view_uid);
		});
		return retval;
	}

	public virtual void UpdateView(PWAViewReportsDataSet dsNew)
	{
		IPlatformContext platformContext = null;
		Microsoft.Office.Project.Server.BusinessLayer.View view = null;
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
			if (platformContext != null && BusinessObjectWrapperBase.CheckPermissions(platformContext, "UpdateView", false, true, PSSecurityGlobalPermission.ManageViews))
			{
				view = new Microsoft.Office.Project.Server.BusinessLayer.View(platformContext);
				view.UpdateView(dsNew);
			}
		}
		catch (Exception exception)
		{
			if (platformContext != null)
			{
				platformContext.Error.HandleTopLevelException(ULSCat.msoulscat_PS_ProjectServerGeneral, exception, "Microsoft.Office.Project.Server.BusinessLayer.View.UpdateView");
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

	public virtual void ElevatedUpdateView(PWAViewReportsDataSet dsNew)
	{
		//IL_001b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0025: Expected O, but got Unknown
		SPSecurity.RunWithElevatedPrivileges((CodeToRunElevated)delegate
		{
			UpdateView(dsNew);
		});
	}

	public virtual ViewFieldsDataSet ReadEngagementsFields()
	{
		ViewFieldsDataSet result = null;
		IPlatformContext platformContext = null;
		Microsoft.Office.Project.Server.BusinessLayer.View view = null;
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
			if (platformContext != null && BusinessObjectWrapperBase.CheckPermissions(platformContext, "ReadEngagementsFields", false, true, PSSecurityGlobalPermission.ManageViews))
			{
				view = new Microsoft.Office.Project.Server.BusinessLayer.View(platformContext);
				result = view.ReadEngagementsFields();
			}
		}
		catch (Exception exception)
		{
			if (platformContext == null)
			{
				throw;
			}
			platformContext.Error.HandleTopLevelException(ULSCat.msoulscat_PS_ProjectServerGeneral, exception, "Microsoft.Office.Project.Server.BusinessLayer.View.ReadEngagementsFields");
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

	public virtual ViewFieldsDataSet ElevatedReadEngagementsFields()
	{
		//IL_001b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0025: Expected O, but got Unknown
		ViewFieldsDataSet retval = null;
		SPSecurity.RunWithElevatedPrivileges((CodeToRunElevated)delegate
		{
			retval = ReadEngagementsFields();
		});
		return retval;
	}

	public virtual ViewFieldsDataSet ReadProjectEngagementsFields()
	{
		ViewFieldsDataSet result = null;
		IPlatformContext platformContext = null;
		Microsoft.Office.Project.Server.BusinessLayer.View view = null;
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
			if (platformContext != null && BusinessObjectWrapperBase.CheckPermissions(platformContext, "ReadProjectEngagementsFields", false, true, PSSecurityGlobalPermission.ManageViews))
			{
				view = new Microsoft.Office.Project.Server.BusinessLayer.View(platformContext);
				result = view.ReadProjectEngagementsFields();
			}
		}
		catch (Exception exception)
		{
			if (platformContext == null)
			{
				throw;
			}
			platformContext.Error.HandleTopLevelException(ULSCat.msoulscat_PS_ProjectServerGeneral, exception, "Microsoft.Office.Project.Server.BusinessLayer.View.ReadProjectEngagementsFields");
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

	public virtual ViewFieldsDataSet ElevatedReadProjectEngagementsFields()
	{
		//IL_001b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0025: Expected O, but got Unknown
		ViewFieldsDataSet retval = null;
		SPSecurity.RunWithElevatedPrivileges((CodeToRunElevated)delegate
		{
			retval = ReadProjectEngagementsFields();
		});
		return retval;
	}

	public virtual ViewFieldList ReadEngagementsFields2()
	{
		ViewFieldList result = null;
		IPlatformContext platformContext = null;
		Microsoft.Office.Project.Server.BusinessLayer.View view = null;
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
			if (platformContext != null && BusinessObjectWrapperBase.CheckPermissions(platformContext, "ReadEngagementsFields2", false, true, PSSecurityGlobalPermission.ManageViews))
			{
				view = new Microsoft.Office.Project.Server.BusinessLayer.View(platformContext);
				result = view.ReadEngagementsFields2();
			}
		}
		catch (Exception exception)
		{
			if (platformContext == null)
			{
				throw;
			}
			platformContext.Error.HandleTopLevelException(ULSCat.msoulscat_PS_ProjectServerGeneral, exception, "Microsoft.Office.Project.Server.BusinessLayer.View.ReadEngagementsFields2");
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

	public virtual ViewFieldList ElevatedReadEngagementsFields2()
	{
		//IL_001b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0025: Expected O, but got Unknown
		ViewFieldList retval = null;
		SPSecurity.RunWithElevatedPrivileges((CodeToRunElevated)delegate
		{
			retval = ReadEngagementsFields2();
		});
		return retval;
	}

	public virtual ViewFieldList ReadProjectEngagementsFields2()
	{
		ViewFieldList result = null;
		IPlatformContext platformContext = null;
		Microsoft.Office.Project.Server.BusinessLayer.View view = null;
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
			if (platformContext != null && BusinessObjectWrapperBase.CheckPermissions(platformContext, "ReadProjectEngagementsFields2", false, true, PSSecurityGlobalPermission.ManageViews))
			{
				view = new Microsoft.Office.Project.Server.BusinessLayer.View(platformContext);
				result = view.ReadProjectEngagementsFields2();
			}
		}
		catch (Exception exception)
		{
			if (platformContext == null)
			{
				throw;
			}
			platformContext.Error.HandleTopLevelException(ULSCat.msoulscat_PS_ProjectServerGeneral, exception, "Microsoft.Office.Project.Server.BusinessLayer.View.ReadProjectEngagementsFields2");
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

	public virtual ViewFieldList ElevatedReadProjectEngagementsFields2()
	{
		//IL_001b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0025: Expected O, but got Unknown
		ViewFieldList retval = null;
		SPSecurity.RunWithElevatedPrivileges((CodeToRunElevated)delegate
		{
			retval = ReadProjectEngagementsFields2();
		});
		return retval;
	}

	public virtual ViewFieldList ReadWorkFields2()
	{
		ViewFieldList result = null;
		IPlatformContext platformContext = null;
		Microsoft.Office.Project.Server.BusinessLayer.View view = null;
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
			if (platformContext != null && BusinessObjectWrapperBase.CheckPermissions(platformContext, "ReadWorkFields2", false, true, PSSecurityGlobalPermission.ManageViews))
			{
				view = new Microsoft.Office.Project.Server.BusinessLayer.View(platformContext);
				result = view.ReadWorkFields2();
			}
		}
		catch (Exception exception)
		{
			if (platformContext == null)
			{
				throw;
			}
			platformContext.Error.HandleTopLevelException(ULSCat.msoulscat_PS_ProjectServerGeneral, exception, "Microsoft.Office.Project.Server.BusinessLayer.View.ReadWorkFields2");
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

	public virtual ViewFieldList ElevatedReadWorkFields2()
	{
		//IL_001b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0025: Expected O, but got Unknown
		ViewFieldList retval = null;
		SPSecurity.RunWithElevatedPrivileges((CodeToRunElevated)delegate
		{
			retval = ReadWorkFields2();
		});
		return retval;
	}

	public virtual ViewFieldList ReadTimeSheetFields2()
	{
		ViewFieldList result = null;
		IPlatformContext platformContext = null;
		Microsoft.Office.Project.Server.BusinessLayer.View view = null;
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
			if (platformContext != null && BusinessObjectWrapperBase.CheckPermissions(platformContext, "ReadTimeSheetFields2", false, true, PSSecurityGlobalPermission.ManageViews))
			{
				view = new Microsoft.Office.Project.Server.BusinessLayer.View(platformContext);
				result = view.ReadTimeSheetFields2();
			}
		}
		catch (Exception exception)
		{
			if (platformContext == null)
			{
				throw;
			}
			platformContext.Error.HandleTopLevelException(ULSCat.msoulscat_PS_ProjectServerGeneral, exception, "Microsoft.Office.Project.Server.BusinessLayer.View.ReadTimeSheetFields2");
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

	public virtual ViewFieldList ElevatedReadTimeSheetFields2()
	{
		//IL_001b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0025: Expected O, but got Unknown
		ViewFieldList retval = null;
		SPSecurity.RunWithElevatedPrivileges((CodeToRunElevated)delegate
		{
			retval = ReadTimeSheetFields2();
		});
		return retval;
	}

	public virtual ViewFieldList ReadProjectFields2(Guid table_uid)
	{
		ViewFieldList result = null;
		IPlatformContext platformContext = null;
		Microsoft.Office.Project.Server.BusinessLayer.View view = null;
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
			if (platformContext != null && BusinessObjectWrapperBase.CheckPermissions(platformContext, "ReadProjectFields2", false, true, PSSecurityGlobalPermission.ManageViews))
			{
				view = new Microsoft.Office.Project.Server.BusinessLayer.View(platformContext);
				result = view.ReadProjectFields2(table_uid);
			}
		}
		catch (Exception exception)
		{
			if (platformContext == null)
			{
				throw;
			}
			platformContext.Error.HandleTopLevelException(ULSCat.msoulscat_PS_ProjectServerGeneral, exception, "Microsoft.Office.Project.Server.BusinessLayer.View.ReadProjectFields2");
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

	public virtual ViewFieldList ElevatedReadProjectFields2(Guid table_uid)
	{
		//IL_0022: Unknown result type (might be due to invalid IL or missing references)
		//IL_002c: Expected O, but got Unknown
		ViewFieldList retval = null;
		SPSecurity.RunWithElevatedPrivileges((CodeToRunElevated)delegate
		{
			retval = ReadProjectFields2(table_uid);
		});
		return retval;
	}

	public virtual ViewFieldList ReadPortfolioFields2()
	{
		ViewFieldList result = null;
		IPlatformContext platformContext = null;
		Microsoft.Office.Project.Server.BusinessLayer.View view = null;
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
			if (platformContext != null && BusinessObjectWrapperBase.CheckPermissions(platformContext, "ReadPortfolioFields2", false, true, PSSecurityGlobalPermission.ManageViews))
			{
				view = new Microsoft.Office.Project.Server.BusinessLayer.View(platformContext);
				result = view.ReadPortfolioFields2();
			}
		}
		catch (Exception exception)
		{
			if (platformContext == null)
			{
				throw;
			}
			platformContext.Error.HandleTopLevelException(ULSCat.msoulscat_PS_ProjectServerGeneral, exception, "Microsoft.Office.Project.Server.BusinessLayer.View.ReadPortfolioFields2");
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

	public virtual ViewFieldList ElevatedReadPortfolioFields2()
	{
		//IL_001b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0025: Expected O, but got Unknown
		ViewFieldList retval = null;
		SPSecurity.RunWithElevatedPrivileges((CodeToRunElevated)delegate
		{
			retval = ReadPortfolioFields2();
		});
		return retval;
	}

	public virtual ViewFieldList ReadResourceCenterFields2()
	{
		ViewFieldList result = null;
		IPlatformContext platformContext = null;
		Microsoft.Office.Project.Server.BusinessLayer.View view = null;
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
			if (platformContext != null && BusinessObjectWrapperBase.CheckPermissions(platformContext, "ReadResourceCenterFields2", false, true, PSSecurityGlobalPermission.ManageViews))
			{
				view = new Microsoft.Office.Project.Server.BusinessLayer.View(platformContext);
				result = view.ReadResourceCenterFields2();
			}
		}
		catch (Exception exception)
		{
			if (platformContext == null)
			{
				throw;
			}
			platformContext.Error.HandleTopLevelException(ULSCat.msoulscat_PS_ProjectServerGeneral, exception, "Microsoft.Office.Project.Server.BusinessLayer.View.ReadResourceCenterFields2");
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

	public virtual ViewFieldList ElevatedReadResourceCenterFields2()
	{
		//IL_001b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0025: Expected O, but got Unknown
		ViewFieldList retval = null;
		SPSecurity.RunWithElevatedPrivileges((CodeToRunElevated)delegate
		{
			retval = ReadResourceCenterFields2();
		});
		return retval;
	}

	public virtual ViewFieldList ReadResourceAssignmentFields2()
	{
		ViewFieldList result = null;
		IPlatformContext platformContext = null;
		Microsoft.Office.Project.Server.BusinessLayer.View view = null;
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
			if (platformContext != null && BusinessObjectWrapperBase.CheckPermissions(platformContext, "ReadResourceAssignmentFields2", false, true, PSSecurityGlobalPermission.ManageViews))
			{
				view = new Microsoft.Office.Project.Server.BusinessLayer.View(platformContext);
				result = view.ReadResourceAssignmentFields2();
			}
		}
		catch (Exception exception)
		{
			if (platformContext == null)
			{
				throw;
			}
			platformContext.Error.HandleTopLevelException(ULSCat.msoulscat_PS_ProjectServerGeneral, exception, "Microsoft.Office.Project.Server.BusinessLayer.View.ReadResourceAssignmentFields2");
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

	public virtual ViewFieldList ElevatedReadResourceAssignmentFields2()
	{
		//IL_001b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0025: Expected O, but got Unknown
		ViewFieldList retval = null;
		SPSecurity.RunWithElevatedPrivileges((CodeToRunElevated)delegate
		{
			retval = ReadResourceAssignmentFields2();
		});
		return retval;
	}

	public virtual ViewFieldList ReadResourcePlanFields2()
	{
		ViewFieldList result = null;
		IPlatformContext platformContext = null;
		Microsoft.Office.Project.Server.BusinessLayer.View view = null;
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
			if (platformContext != null && BusinessObjectWrapperBase.CheckPermissions(platformContext, "ReadResourcePlanFields2", false, true, PSSecurityGlobalPermission.ManageViews))
			{
				view = new Microsoft.Office.Project.Server.BusinessLayer.View(platformContext);
				result = view.ReadResourcePlanFields2();
			}
		}
		catch (Exception exception)
		{
			if (platformContext == null)
			{
				throw;
			}
			platformContext.Error.HandleTopLevelException(ULSCat.msoulscat_PS_ProjectServerGeneral, exception, "Microsoft.Office.Project.Server.BusinessLayer.View.ReadResourcePlanFields2");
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

	public virtual ViewFieldList ElevatedReadResourcePlanFields2()
	{
		//IL_001b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0025: Expected O, but got Unknown
		ViewFieldList retval = null;
		SPSecurity.RunWithElevatedPrivileges((CodeToRunElevated)delegate
		{
			retval = ReadResourcePlanFields2();
		});
		return retval;
	}

	public virtual Guid[] GetViewRequiredFieldUidsForView(int viewTypeNum, TableConstants.TableType tableType, Guid viewUid)
	{
		Guid[] result = null;
		IPlatformContext platformContext = null;
		Microsoft.Office.Project.Server.BusinessLayer.View view = null;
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
			if (platformContext != null && BusinessObjectWrapperBase.CheckPermissions(platformContext, "GetViewRequiredFieldUidsForView", false, true, PSSecurityGlobalPermission.ManageViews))
			{
				view = new Microsoft.Office.Project.Server.BusinessLayer.View(platformContext);
				result = view.GetViewRequiredFieldUidsForView(viewTypeNum, tableType, viewUid);
			}
		}
		catch (Exception exception)
		{
			if (platformContext == null)
			{
				throw;
			}
			platformContext.Error.HandleTopLevelException(ULSCat.msoulscat_PS_ProjectServerGeneral, exception, "Microsoft.Office.Project.Server.BusinessLayer.View.GetViewRequiredFieldUidsForView");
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

	public virtual Guid[] ElevatedGetViewRequiredFieldUidsForView(int viewTypeNum, TableConstants.TableType tableType, Guid viewUid)
	{
		//IL_0030: Unknown result type (might be due to invalid IL or missing references)
		//IL_003a: Expected O, but got Unknown
		Guid[] retval = null;
		SPSecurity.RunWithElevatedPrivileges((CodeToRunElevated)delegate
		{
			retval = GetViewRequiredFieldUidsForView(viewTypeNum, tableType, viewUid);
		});
		return retval;
	}
}
