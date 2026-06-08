using System;
using System.ServiceModel;
using System.Web.Services;
using Microsoft.Office.Project.Server.Base;
using Microsoft.Office.Project.Server.BusinessLayer;
using Microsoft.Office.Project.Server.Interfaces;
using Microsoft.Office.Project.Server.Library;
using Microsoft.Office.Project.Server.Schema;

namespace Microsoft.Office.Project.Server.Wcf.Implementation;

[ServiceBehavior(Name = "LookupTable")]
[WebService(Namespace = "http://schemas.microsoft.com/office/project/server/webservices/LookupTable/", Name = "LookupTable", Description = "Contains the LookupTable web service for Microsoft Project Server.")]
[WebServiceBinding(ConformsTo = WsiProfiles.BasicProfile1_1)]
internal class LookupTableImpl : BusinessObjectWrapperBase, ILookupTable
{
	internal LookupTableImpl(IPlatformContext context, BusinessObjectMethodInvocation.ConvertContextErrorsIntoExceptionDelegate errorConversionDelegate)
		: base(context, "LookupTable", errorConversionDelegate)
	{
	}

	internal LookupTableImpl(Func<IPlatformContext> contextFactory, BusinessObjectMethodInvocation.ConvertContextErrorsIntoExceptionDelegate errorConversionDelegate)
		: base(contextFactory, "LookupTable", errorConversionDelegate)
	{
	}

	[OperationBehavior]
	[WebMethod]
	public void CheckOutLookupTables(Guid[] array)
	{
		base.Invoker.InvokeBusinessObjectMethod("CheckOutLookupTables", new Action[5]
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
				base.Invoker.CheckPermissions(false, true, PSSecurityGlobalPermission.ManageEnterpriseCustomFields);
			},
			delegate
			{
				LookupTable lookupTable = new LookupTable(base.Context);
				lookupTable.CheckOutLookupTables(array);
			}
		});
	}

	[OperationBehavior]
	[WebMethod]
	public void CheckInLookupTables(Guid[] array, bool force)
	{
		base.Invoker.InvokeBusinessObjectMethod("CheckInLookupTables", new Action[4]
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
				LookupTable lookupTable = new LookupTable(base.Context);
				lookupTable.CheckInLookupTables(array, force);
			}
		});
	}

	[OperationBehavior]
	[WebMethod]
	public LookupTableMultiLangDataSet ReadLookupTablesMultiLang(string xmlFilter, bool autoCheckOut)
	{
		LookupTableMultiLangDataSet retval = null;
		base.Invoker.InvokeBusinessObjectMethod("ReadLookupTablesMultiLang", new Action[3]
		{
			delegate
			{
				base.Invoker.CheckLicense();
			},
			delegate
			{
				base.Invoker.CheckPermissions(false, false, PSSecurityGlobalPermission.LogOnToProjectServerFromProjectProfessional, PSSecurityGlobalPermission.ManageEnterpriseCustomFields, PSSecurityGlobalPermission.ManagePortfolioAnalyses);
			},
			delegate
			{
				LookupTable lookupTable = new LookupTable(base.Context);
				retval = lookupTable.ReadLookupTablesMultiLang(xmlFilter, autoCheckOut);
			}
		});
		return retval;
	}

	[OperationBehavior]
	[WebMethod]
	public void CreateLookupTablesMultiLang(LookupTableMultiLangDataSet ltds, bool validateOnly, bool autoCheckIn)
	{
		base.Invoker.InvokeBusinessObjectMethod("CreateLookupTablesMultiLang", new Action[5]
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
				base.Invoker.CheckPermissions(false, true, PSSecurityGlobalPermission.ManageEnterpriseCustomFields);
			},
			delegate
			{
				LookupTable lookupTable = new LookupTable(base.Context);
				lookupTable.CreateLookupTablesMultiLang(ltds, validateOnly, autoCheckIn);
			}
		});
	}

	[OperationBehavior]
	[WebMethod]
	public void DeleteLookupTables(Guid[] ltGuids)
	{
		base.Invoker.InvokeBusinessObjectMethod("DeleteLookupTables", new Action[5]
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
				base.Invoker.CheckPermissions(false, true, PSSecurityGlobalPermission.ManageEnterpriseCustomFields);
			},
			delegate
			{
				LookupTable lookupTable = new LookupTable(base.Context);
				lookupTable.DeleteLookupTables(ltGuids);
			}
		});
	}

	[OperationBehavior]
	[WebMethod]
	public void UpdateLookupTablesMultiLang(LookupTableMultiLangDataSet ltds, bool validateOnly, bool autoCheckIn)
	{
		base.Invoker.InvokeBusinessObjectMethod("UpdateLookupTablesMultiLang", new Action[5]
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
				base.Invoker.CheckPermissions(false, true, PSSecurityGlobalPermission.ManageEnterpriseCustomFields);
			},
			delegate
			{
				LookupTable lookupTable = new LookupTable(base.Context);
				lookupTable.UpdateLookupTablesMultiLang(ltds, validateOnly, autoCheckIn);
			}
		});
	}

	[OperationBehavior]
	[WebMethod]
	public LookupTableDataSet ReadLookupTables(string xmlFilter, bool autoCheckOut, int language)
	{
		LookupTableDataSet retval = null;
		base.Invoker.InvokeBusinessObjectMethod("ReadLookupTables", new Action[3]
		{
			delegate
			{
				base.Invoker.CheckLicense();
			},
			delegate
			{
				base.Invoker.CheckPermissions(false, false, PSSecurityGlobalPermission.LogOnToProjectServerFromProjectProfessional, PSSecurityGlobalPermission.ManageEnterpriseCustomFields, PSSecurityGlobalPermission.ManagePortfolioAnalyses);
			},
			delegate
			{
				LookupTable lookupTable = new LookupTable(base.Context);
				retval = lookupTable.ReadLookupTables(xmlFilter, autoCheckOut, language);
			}
		});
		return retval;
	}

	[OperationBehavior]
	[WebMethod]
	public LookupTableDataSet ReadLookupTablesByUids(Guid[] ltUidList, bool autoCheckOut, int language)
	{
		LookupTableDataSet retval = null;
		base.Invoker.InvokeBusinessObjectMethod("ReadLookupTablesByUids", new Action[3]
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
				LookupTable lookupTable = new LookupTable(base.Context);
				retval = lookupTable.ReadLookupTablesByUids(ltUidList, autoCheckOut, language);
			}
		});
		return retval;
	}

	[OperationBehavior]
	[WebMethod]
	public LookupTableMultiLangDataSet ReadLookupTablesMultiLangByUids(Guid[] ltUidList, bool autoCheckOut)
	{
		LookupTableMultiLangDataSet retval = null;
		base.Invoker.InvokeBusinessObjectMethod("ReadLookupTablesMultiLangByUids", new Action[3]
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
				LookupTable lookupTable = new LookupTable(base.Context);
				retval = lookupTable.ReadLookupTablesMultiLangByUids(ltUidList, autoCheckOut);
			}
		});
		return retval;
	}

	[OperationBehavior]
	[WebMethod]
	public void CreateLookupTables(LookupTableDataSet ltds, bool validateOnly, bool autoCheckIn)
	{
		base.Invoker.InvokeBusinessObjectMethod("CreateLookupTables", new Action[5]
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
				base.Invoker.CheckPermissions(false, true, PSSecurityGlobalPermission.ManageEnterpriseCustomFields);
			},
			delegate
			{
				LookupTable lookupTable = new LookupTable(base.Context);
				lookupTable.CreateLookupTables(ltds, validateOnly, autoCheckIn);
			}
		});
	}

	[OperationBehavior]
	[WebMethod]
	public void UpdateLookupTables(LookupTableDataSet ltds, bool validateOnly, bool autoCheckIn, int language)
	{
		base.Invoker.InvokeBusinessObjectMethod("UpdateLookupTables", new Action[5]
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
				base.Invoker.CheckPermissions(false, true, PSSecurityGlobalPermission.ManageEnterpriseCustomFields);
			},
			delegate
			{
				LookupTable lookupTable = new LookupTable(base.Context);
				lookupTable.UpdateLookupTables(ltds, validateOnly, autoCheckIn, language);
			}
		});
	}
}
