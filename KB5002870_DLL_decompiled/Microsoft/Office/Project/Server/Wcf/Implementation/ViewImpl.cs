using System;
using System.ServiceModel;
using System.Web.Services;
using Microsoft.Office.Project.Server.Base;
using Microsoft.Office.Project.Server.BusinessLayer;
using Microsoft.Office.Project.Server.Interfaces;
using Microsoft.Office.Project.Server.Library;
using Microsoft.Office.Project.Server.Schema;

namespace Microsoft.Office.Project.Server.Wcf.Implementation;

[ServiceBehavior(Name = "View")]
[WebService(Namespace = "http://schemas.microsoft.com/office/project/server/webservices/View/", Name = "View", Description = "Contains the View web service for Microsoft Project Server.")]
[WebServiceBinding(ConformsTo = WsiProfiles.BasicProfile1_1)]
internal class ViewImpl : BusinessObjectWrapperBase, IView
{
	internal ViewImpl(IPlatformContext context, BusinessObjectMethodInvocation.ConvertContextErrorsIntoExceptionDelegate errorConversionDelegate)
		: base(context, "View", errorConversionDelegate)
	{
	}

	internal ViewImpl(Func<IPlatformContext> contextFactory, BusinessObjectMethodInvocation.ConvertContextErrorsIntoExceptionDelegate errorConversionDelegate)
		: base(contextFactory, "View", errorConversionDelegate)
	{
	}

	[OperationBehavior]
	[WebMethod]
	public int CopyViewReports(Guid view_uid, string view_new_name)
	{
		int retval = 0;
		base.Invoker.InvokeBusinessObjectMethod("CopyViewReports", new Action[5]
		{
			delegate
			{
				base.Invoker.CheckLicense();
			},
			delegate
			{
				base.Invoker.EnsureNotInReadOnlyMode();
			},
			delegate
			{
				base.Invoker.EnsureNotHttpGetRequest();
			},
			delegate
			{
				base.Invoker.CheckPermissions(false, true, PSSecurityGlobalPermission.ManageViews);
			},
			delegate
			{
				View view = new View(base.Context);
				retval = view.CopyViewReports(view_uid, view_new_name);
			}
		});
		return retval;
	}

	[OperationBehavior]
	[WebMethod]
	public int DeleteViewReports(Guid view_uid)
	{
		int retval = 0;
		base.Invoker.InvokeBusinessObjectMethod("DeleteViewReports", new Action[5]
		{
			delegate
			{
				base.Invoker.CheckLicense();
			},
			delegate
			{
				base.Invoker.EnsureNotInReadOnlyMode();
			},
			delegate
			{
				base.Invoker.EnsureNotHttpGetRequest();
			},
			delegate
			{
				base.Invoker.CheckPermissions(false, true, PSSecurityGlobalPermission.ManageViews);
			},
			delegate
			{
				View view = new View(base.Context);
				retval = view.DeleteViewReports(view_uid);
			}
		});
		return retval;
	}

	[OperationBehavior]
	[WebMethod]
	public ViewFieldsDataSet ReadWorkFields()
	{
		ViewFieldsDataSet retval = null;
		base.Invoker.InvokeBusinessObjectMethod("ReadWorkFields", new Action[3]
		{
			delegate
			{
				base.Invoker.CheckLicense();
			},
			delegate
			{
				base.Invoker.CheckPermissions(false, true, PSSecurityGlobalPermission.ManageViews);
			},
			delegate
			{
				View view = new View(base.Context);
				retval = view.ReadWorkFields();
			}
		});
		return retval;
	}

	[OperationBehavior]
	[WebMethod]
	public ViewFieldsDataSet ReadTimeSheetFields()
	{
		ViewFieldsDataSet retval = null;
		base.Invoker.InvokeBusinessObjectMethod("ReadTimeSheetFields", new Action[3]
		{
			delegate
			{
				base.Invoker.CheckLicense();
			},
			delegate
			{
				base.Invoker.CheckPermissions(false, true, PSSecurityGlobalPermission.ManageViews);
			},
			delegate
			{
				View view = new View(base.Context);
				retval = view.ReadTimeSheetFields();
			}
		});
		return retval;
	}

	[OperationBehavior]
	[WebMethod]
	public ViewFieldsDataSet ReadProjectFields(Guid table_uid)
	{
		ViewFieldsDataSet retval = null;
		base.Invoker.InvokeBusinessObjectMethod("ReadProjectFields", new Action[3]
		{
			delegate
			{
				base.Invoker.CheckLicense();
			},
			delegate
			{
				base.Invoker.CheckPermissions(false, true, PSSecurityGlobalPermission.ManageViews);
			},
			delegate
			{
				View view = new View(base.Context);
				retval = view.ReadProjectFields(table_uid);
			}
		});
		return retval;
	}

	[OperationBehavior]
	[WebMethod]
	public ViewFieldsDataSet ReadPortfolioFields()
	{
		ViewFieldsDataSet retval = null;
		base.Invoker.InvokeBusinessObjectMethod("ReadPortfolioFields", new Action[3]
		{
			delegate
			{
				base.Invoker.CheckLicense();
			},
			delegate
			{
				base.Invoker.CheckPermissions(false, true, PSSecurityGlobalPermission.ManageViews);
			},
			delegate
			{
				View view = new View(base.Context);
				retval = view.ReadPortfolioFields();
			}
		});
		return retval;
	}

	[OperationBehavior]
	[WebMethod]
	public ViewFieldsDataSet ReadResourceCenterFields()
	{
		ViewFieldsDataSet retval = null;
		base.Invoker.InvokeBusinessObjectMethod("ReadResourceCenterFields", new Action[3]
		{
			delegate
			{
				base.Invoker.CheckLicense();
			},
			delegate
			{
				base.Invoker.CheckPermissions(false, true, PSSecurityGlobalPermission.ManageViews);
			},
			delegate
			{
				View view = new View(base.Context);
				retval = view.ReadResourceCenterFields();
			}
		});
		return retval;
	}

	[OperationBehavior]
	[WebMethod]
	public ViewFieldsDataSet ReadResourceAssignmentFields()
	{
		ViewFieldsDataSet retval = null;
		base.Invoker.InvokeBusinessObjectMethod("ReadResourceAssignmentFields", new Action[3]
		{
			delegate
			{
				base.Invoker.CheckLicense();
			},
			delegate
			{
				base.Invoker.CheckPermissions(false, true, PSSecurityGlobalPermission.ManageViews);
			},
			delegate
			{
				View view = new View(base.Context);
				retval = view.ReadResourceAssignmentFields();
			}
		});
		return retval;
	}

	[OperationBehavior]
	[WebMethod]
	public ViewFieldsDataSet ReadResourcePlanFields()
	{
		ViewFieldsDataSet retval = null;
		base.Invoker.InvokeBusinessObjectMethod("ReadResourcePlanFields", new Action[3]
		{
			delegate
			{
				base.Invoker.CheckLicense();
			},
			delegate
			{
				base.Invoker.CheckPermissions(false, true, PSSecurityGlobalPermission.ManageViews);
			},
			delegate
			{
				View view = new View(base.Context);
				retval = view.ReadResourcePlanFields();
			}
		});
		return retval;
	}

	[OperationBehavior]
	[WebMethod]
	public GanttSchemesDataSet ReadGanttSchemes(int scheme_type)
	{
		GanttSchemesDataSet retval = null;
		base.Invoker.InvokeBusinessObjectMethod("ReadGanttSchemes", new Action[3]
		{
			delegate
			{
				base.Invoker.CheckLicense();
			},
			delegate
			{
				base.Invoker.CheckPermissions(false, true, PSSecurityGlobalPermission.ManageViews);
			},
			delegate
			{
				View view = new View(base.Context);
				retval = view.ReadGanttSchemes(scheme_type);
			}
		});
		return retval;
	}

	[OperationBehavior]
	[WebMethod]
	public PWAViewReportsDataSet ReadViewSummaries()
	{
		PWAViewReportsDataSet retval = null;
		base.Invoker.InvokeBusinessObjectMethod("ReadViewSummaries", new Action[3]
		{
			delegate
			{
				base.Invoker.CheckLicense();
			},
			delegate
			{
				base.Invoker.CheckPermissions(false, false, PSSecurityGlobalPermission.ManageSecurity, PSSecurityGlobalPermission.ManageViews);
			},
			delegate
			{
				View view = new View(base.Context);
				retval = view.ReadViewSummaries();
			}
		});
		return retval;
	}

	[OperationBehavior]
	[WebMethod]
	public PWAViewReportsDataSet ReadView(Guid view_uid)
	{
		PWAViewReportsDataSet retval = null;
		base.Invoker.InvokeBusinessObjectMethod("ReadView", new Action[3]
		{
			delegate
			{
				base.Invoker.CheckLicense();
			},
			delegate
			{
				base.Invoker.CheckPermissions(false, true, PSSecurityGlobalPermission.LogOn);
			},
			delegate
			{
				View view = new View(base.Context);
				retval = view.ReadView(view_uid);
			}
		});
		return retval;
	}

	[OperationBehavior]
	[WebMethod]
	public PWAViewReportsDataSet ReadTimesheetView(Guid ts_uid, Guid view_uid)
	{
		PWAViewReportsDataSet retval = null;
		base.Invoker.InvokeBusinessObjectMethod("ReadTimesheetView", new Action[3]
		{
			delegate
			{
				base.Invoker.CheckLicense();
			},
			delegate
			{
				base.Invoker.CheckPermissions(false, true, PSSecurityGlobalPermission.LogOn);
			},
			delegate
			{
				View view = new View(base.Context);
				retval = view.ReadTimesheetView(ts_uid, view_uid);
			}
		});
		return retval;
	}

	[OperationBehavior]
	[WebMethod]
	public void UpdateView(PWAViewReportsDataSet dsNew)
	{
		base.Invoker.InvokeBusinessObjectMethod("UpdateView", new Action[5]
		{
			delegate
			{
				base.Invoker.CheckLicense();
			},
			delegate
			{
				base.Invoker.EnsureNotInReadOnlyMode();
			},
			delegate
			{
				base.Invoker.EnsureNotHttpGetRequest();
			},
			delegate
			{
				base.Invoker.CheckPermissions(false, true, PSSecurityGlobalPermission.ManageViews);
			},
			delegate
			{
				View view = new View(base.Context);
				view.UpdateView(dsNew);
			}
		});
	}

	[OperationBehavior]
	[WebMethod]
	public ViewFieldsDataSet ReadEngagementsFields()
	{
		ViewFieldsDataSet retval = null;
		base.Invoker.InvokeBusinessObjectMethod("ReadEngagementsFields", new Action[3]
		{
			delegate
			{
				base.Invoker.CheckLicense();
			},
			delegate
			{
				base.Invoker.CheckPermissions(false, true, PSSecurityGlobalPermission.ManageViews);
			},
			delegate
			{
				View view = new View(base.Context);
				retval = view.ReadEngagementsFields();
			}
		});
		return retval;
	}

	[OperationBehavior]
	[WebMethod]
	public ViewFieldsDataSet ReadProjectEngagementsFields()
	{
		ViewFieldsDataSet retval = null;
		base.Invoker.InvokeBusinessObjectMethod("ReadProjectEngagementsFields", new Action[3]
		{
			delegate
			{
				base.Invoker.CheckLicense();
			},
			delegate
			{
				base.Invoker.CheckPermissions(false, true, PSSecurityGlobalPermission.ManageViews);
			},
			delegate
			{
				View view = new View(base.Context);
				retval = view.ReadProjectEngagementsFields();
			}
		});
		return retval;
	}

	[OperationBehavior]
	[WebMethod]
	public ViewFieldList ReadEngagementsFields2()
	{
		ViewFieldList retval = null;
		base.Invoker.InvokeBusinessObjectMethod("ReadEngagementsFields2", new Action[3]
		{
			delegate
			{
				base.Invoker.CheckLicense();
			},
			delegate
			{
				base.Invoker.CheckPermissions(false, true, PSSecurityGlobalPermission.ManageViews);
			},
			delegate
			{
				View view = new View(base.Context);
				retval = view.ReadEngagementsFields2();
			}
		});
		return retval;
	}

	[OperationBehavior]
	[WebMethod]
	public ViewFieldList ReadProjectEngagementsFields2()
	{
		ViewFieldList retval = null;
		base.Invoker.InvokeBusinessObjectMethod("ReadProjectEngagementsFields2", new Action[3]
		{
			delegate
			{
				base.Invoker.CheckLicense();
			},
			delegate
			{
				base.Invoker.CheckPermissions(false, true, PSSecurityGlobalPermission.ManageViews);
			},
			delegate
			{
				View view = new View(base.Context);
				retval = view.ReadProjectEngagementsFields2();
			}
		});
		return retval;
	}

	[OperationBehavior]
	[WebMethod]
	public ViewFieldList ReadWorkFields2()
	{
		ViewFieldList retval = null;
		base.Invoker.InvokeBusinessObjectMethod("ReadWorkFields2", new Action[3]
		{
			delegate
			{
				base.Invoker.CheckLicense();
			},
			delegate
			{
				base.Invoker.CheckPermissions(false, true, PSSecurityGlobalPermission.ManageViews);
			},
			delegate
			{
				View view = new View(base.Context);
				retval = view.ReadWorkFields2();
			}
		});
		return retval;
	}

	[OperationBehavior]
	[WebMethod]
	public ViewFieldList ReadTimeSheetFields2()
	{
		ViewFieldList retval = null;
		base.Invoker.InvokeBusinessObjectMethod("ReadTimeSheetFields2", new Action[3]
		{
			delegate
			{
				base.Invoker.CheckLicense();
			},
			delegate
			{
				base.Invoker.CheckPermissions(false, true, PSSecurityGlobalPermission.ManageViews);
			},
			delegate
			{
				View view = new View(base.Context);
				retval = view.ReadTimeSheetFields2();
			}
		});
		return retval;
	}

	[OperationBehavior]
	[WebMethod]
	public ViewFieldList ReadProjectFields2(Guid table_uid)
	{
		ViewFieldList retval = null;
		base.Invoker.InvokeBusinessObjectMethod("ReadProjectFields2", new Action[3]
		{
			delegate
			{
				base.Invoker.CheckLicense();
			},
			delegate
			{
				base.Invoker.CheckPermissions(false, true, PSSecurityGlobalPermission.ManageViews);
			},
			delegate
			{
				View view = new View(base.Context);
				retval = view.ReadProjectFields2(table_uid);
			}
		});
		return retval;
	}

	[OperationBehavior]
	[WebMethod]
	public ViewFieldList ReadPortfolioFields2()
	{
		ViewFieldList retval = null;
		base.Invoker.InvokeBusinessObjectMethod("ReadPortfolioFields2", new Action[3]
		{
			delegate
			{
				base.Invoker.CheckLicense();
			},
			delegate
			{
				base.Invoker.CheckPermissions(false, true, PSSecurityGlobalPermission.ManageViews);
			},
			delegate
			{
				View view = new View(base.Context);
				retval = view.ReadPortfolioFields2();
			}
		});
		return retval;
	}

	[OperationBehavior]
	[WebMethod]
	public ViewFieldList ReadResourceCenterFields2()
	{
		ViewFieldList retval = null;
		base.Invoker.InvokeBusinessObjectMethod("ReadResourceCenterFields2", new Action[3]
		{
			delegate
			{
				base.Invoker.CheckLicense();
			},
			delegate
			{
				base.Invoker.CheckPermissions(false, true, PSSecurityGlobalPermission.ManageViews);
			},
			delegate
			{
				View view = new View(base.Context);
				retval = view.ReadResourceCenterFields2();
			}
		});
		return retval;
	}

	[OperationBehavior]
	[WebMethod]
	public ViewFieldList ReadResourceAssignmentFields2()
	{
		ViewFieldList retval = null;
		base.Invoker.InvokeBusinessObjectMethod("ReadResourceAssignmentFields2", new Action[3]
		{
			delegate
			{
				base.Invoker.CheckLicense();
			},
			delegate
			{
				base.Invoker.CheckPermissions(false, true, PSSecurityGlobalPermission.ManageViews);
			},
			delegate
			{
				View view = new View(base.Context);
				retval = view.ReadResourceAssignmentFields2();
			}
		});
		return retval;
	}

	[OperationBehavior]
	[WebMethod]
	public ViewFieldList ReadResourcePlanFields2()
	{
		ViewFieldList retval = null;
		base.Invoker.InvokeBusinessObjectMethod("ReadResourcePlanFields2", new Action[3]
		{
			delegate
			{
				base.Invoker.CheckLicense();
			},
			delegate
			{
				base.Invoker.CheckPermissions(false, true, PSSecurityGlobalPermission.ManageViews);
			},
			delegate
			{
				View view = new View(base.Context);
				retval = view.ReadResourcePlanFields2();
			}
		});
		return retval;
	}

	[OperationBehavior]
	[WebMethod]
	public Guid[] GetViewRequiredFieldUidsForView(int viewTypeNum, TableConstants.TableType tableType, Guid viewUid)
	{
		Guid[] retval = null;
		base.Invoker.InvokeBusinessObjectMethod("GetViewRequiredFieldUidsForView", new Action[3]
		{
			delegate
			{
				base.Invoker.CheckLicense();
			},
			delegate
			{
				base.Invoker.CheckPermissions(false, true, PSSecurityGlobalPermission.ManageViews);
			},
			delegate
			{
				View view = new View(base.Context);
				retval = view.GetViewRequiredFieldUidsForView(viewTypeNum, tableType, viewUid);
			}
		});
		return retval;
	}
}
