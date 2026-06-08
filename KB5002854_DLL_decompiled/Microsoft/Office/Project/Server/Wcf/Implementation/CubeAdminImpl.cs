using System;
using System.ServiceModel;
using System.Web.Services;
using Microsoft.Office.Project.Server.Base;
using Microsoft.Office.Project.Server.BusinessLayer;
using Microsoft.Office.Project.Server.Interfaces;
using Microsoft.Office.Project.Server.Library;
using Microsoft.Office.Project.Server.Schema;

namespace Microsoft.Office.Project.Server.Wcf.Implementation;

[ServiceBehavior(Name = "CubeAdmin")]
[WebService(Namespace = "http://schemas.microsoft.com/office/project/server/webservices/CubeAdmin/", Name = "CubeAdmin", Description = "Contains the CubeAdmin web service for Microsoft Project Server.")]
[WebServiceBinding(ConformsTo = WsiProfiles.BasicProfile1_1)]
internal class CubeAdminImpl : BusinessObjectWrapperBase, ICubeAdmin
{
	internal CubeAdminImpl(IPlatformContext context, BusinessObjectMethodInvocation.ConvertContextErrorsIntoExceptionDelegate errorConversionDelegate)
		: base(context, "CubeAdmin", errorConversionDelegate)
	{
	}

	internal CubeAdminImpl(Func<IPlatformContext> contextFactory, BusinessObjectMethodInvocation.ConvertContextErrorsIntoExceptionDelegate errorConversionDelegate)
		: base(contextFactory, "CubeAdmin", errorConversionDelegate)
	{
	}

	[OperationBehavior]
	[WebMethod]
	public Guid QueueCBSRequest(CBSRequestMessage settingcbsMsg)
	{
		Guid retval = default(Guid);
		base.Invoker.InvokeBusinessObjectMethod("QueueCBSRequest", new Action[5]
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
				base.Invoker.CheckPermissions(true, true);
			},
			delegate
			{
				CubeAdmin cubeAdmin = new CubeAdmin(base.Context);
				retval = cubeAdmin.QueueCBSRequest(settingcbsMsg);
			}
		});
		return retval;
	}

	[OperationBehavior]
	[WebMethod]
	public CubeFieldSettingDataSet ReadCubeFieldSettings()
	{
		CubeFieldSettingDataSet retval = null;
		base.Invoker.InvokeBusinessObjectMethod("ReadCubeFieldSettings", new Action[3]
		{
			delegate
			{
				base.Invoker.CheckLicense();
			},
			delegate
			{
				base.Invoker.CheckPermissions(true, true);
			},
			delegate
			{
				CubeAdmin cubeAdmin = new CubeAdmin(base.Context);
				retval = cubeAdmin.ReadCubeFieldSettings();
			}
		});
		return retval;
	}

	[OperationBehavior]
	[WebMethod]
	public void UpdateCubeCalculatedMemberDefintion(CubeCalculatedMemberDataSet calculatedMembersDataset)
	{
		base.Invoker.InvokeBusinessObjectMethod("UpdateCubeCalculatedMemberDefintion", new Action[5]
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
				base.Invoker.CheckPermissions(true, true);
			},
			delegate
			{
				CubeAdmin cubeAdmin = new CubeAdmin(base.Context);
				cubeAdmin.UpdateCubeCalculatedMemberDefintion(calculatedMembersDataset);
			}
		});
	}

	[OperationBehavior]
	[WebMethod]
	public void UpdateCubeFieldSettingForDimension(Guid[] Dim_Project_PropUID_Add, Guid[] Dim_Project_PropUID_Del, Guid[] Dim_Resource_PropUID_Add, Guid[] Dim_Resource_PropUID_Del, Guid[] Dim_Task_PropUID_Add, Guid[] Dim_Task_PropUID_Del, Guid[] Dim_Assignment_PropUID_Add, Guid[] Dim_Assignment_PropUID_Del)
	{
		base.Invoker.InvokeBusinessObjectMethod("UpdateCubeFieldSettingForDimension", new Action[5]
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
				base.Invoker.CheckPermissions(true, true);
			},
			delegate
			{
				CubeAdmin cubeAdmin = new CubeAdmin(base.Context);
				cubeAdmin.UpdateCubeFieldSettingForDimension(Dim_Project_PropUID_Add, Dim_Project_PropUID_Del, Dim_Resource_PropUID_Add, Dim_Resource_PropUID_Del, Dim_Task_PropUID_Add, Dim_Task_PropUID_Del, Dim_Assignment_PropUID_Add, Dim_Assignment_PropUID_Del);
			}
		});
	}

	[OperationBehavior]
	[WebMethod]
	public void UpdateCubeFieldSettingForMeasure(Guid[] Measure_Project_PropUID_Add, Guid[] Measure_Project_PropUID_Del, Guid[] Measure_Resource_PropUID_Add, Guid[] Measure_Resource_PropUID_Del, Guid[] Measure_Task_PropUID_Add, Guid[] Measure_Task_PropUID_Del, Guid[] Measure_Assignment_PropUID_Add, Guid[] Measure_Assignment_PropUID_Del)
	{
		base.Invoker.InvokeBusinessObjectMethod("UpdateCubeFieldSettingForMeasure", new Action[5]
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
				base.Invoker.CheckPermissions(true, true);
			},
			delegate
			{
				CubeAdmin cubeAdmin = new CubeAdmin(base.Context);
				cubeAdmin.UpdateCubeFieldSettingForMeasure(Measure_Project_PropUID_Add, Measure_Project_PropUID_Del, Measure_Resource_PropUID_Add, Measure_Resource_PropUID_Del, Measure_Task_PropUID_Add, Measure_Task_PropUID_Del, Measure_Assignment_PropUID_Add, Measure_Assignment_PropUID_Del);
			}
		});
	}

	[OperationBehavior]
	[WebMethod]
	public CubeCalculatedMemberDataSet ReadCalculatedMemberDefinitions()
	{
		CubeCalculatedMemberDataSet retval = null;
		base.Invoker.InvokeBusinessObjectMethod("ReadCalculatedMemberDefinitions", new Action[3]
		{
			delegate
			{
				base.Invoker.CheckLicense();
			},
			delegate
			{
				base.Invoker.CheckPermissions(true, true);
			},
			delegate
			{
				CubeAdmin cubeAdmin = new CubeAdmin(base.Context);
				retval = cubeAdmin.ReadCalculatedMemberDefinitions();
			}
		});
		return retval;
	}

	[OperationBehavior]
	[WebMethod]
	public void UpdateOlapDatabaseSettings(Guid olapDatabaseGuidCube, CubeSettingsDataSet cubeSettings)
	{
		base.Invoker.InvokeBusinessObjectMethod("UpdateOlapDatabaseSettings", new Action[5]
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
				base.Invoker.CheckPermissions(true, true);
			},
			delegate
			{
				CubeAdmin cubeAdmin = new CubeAdmin(base.Context);
				cubeAdmin.UpdateOlapDatabaseSettings(olapDatabaseGuidCube, cubeSettings);
			}
		});
	}

	[OperationBehavior]
	[WebMethod]
	public void CreateOlapDatabase(Guid olapDatabaseGuidCube, CubeSettingsDataSet cubeSettings)
	{
		base.Invoker.InvokeBusinessObjectMethod("CreateOlapDatabase", new Action[5]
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
				base.Invoker.CheckPermissions(true, true);
			},
			delegate
			{
				CubeAdmin cubeAdmin = new CubeAdmin(base.Context);
				cubeAdmin.CreateOlapDatabase(olapDatabaseGuidCube, cubeSettings);
			}
		});
	}

	[OperationBehavior]
	[WebMethod]
	public CubeSettingsDataSet ReadOlapDatabaseSetting(Guid olapDatabaseGuid)
	{
		CubeSettingsDataSet retval = null;
		base.Invoker.InvokeBusinessObjectMethod("ReadOlapDatabaseSetting", new Action[3]
		{
			delegate
			{
				base.Invoker.CheckLicense();
			},
			delegate
			{
				base.Invoker.CheckPermissions(false, true, PSSecurityGlobalPermission.ManageCubeBuildingService);
			},
			delegate
			{
				CubeAdmin cubeAdmin = new CubeAdmin(base.Context);
				retval = cubeAdmin.ReadOlapDatabaseSetting(olapDatabaseGuid);
			}
		});
		return retval;
	}

	[OperationBehavior]
	[WebMethod]
	public CubeSettingsDataSet ReadOlapDatabaseSettingList()
	{
		CubeSettingsDataSet retval = null;
		base.Invoker.InvokeBusinessObjectMethod("ReadOlapDatabaseSettingList", new Action[3]
		{
			delegate
			{
				base.Invoker.CheckLicense();
			},
			delegate
			{
				base.Invoker.CheckPermissions(false, true, PSSecurityGlobalPermission.ManageCubeBuildingService);
			},
			delegate
			{
				CubeAdmin cubeAdmin = new CubeAdmin(base.Context);
				retval = cubeAdmin.ReadOlapDatabaseSettingList();
			}
		});
		return retval;
	}

	[OperationBehavior]
	[WebMethod]
	public void DeleteOlapDatabaseSetting(Guid olapDatabaseGuid)
	{
		base.Invoker.InvokeBusinessObjectMethod("DeleteOlapDatabaseSetting", new Action[5]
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
				base.Invoker.CheckPermissions(true, true);
			},
			delegate
			{
				CubeAdmin cubeAdmin = new CubeAdmin(base.Context);
				cubeAdmin.DeleteOlapDatabaseSetting(olapDatabaseGuid);
			}
		});
	}

	[OperationBehavior]
	[WebMethod]
	public Guid GetDefaultOlapDatabase()
	{
		Guid retval = default(Guid);
		base.Invoker.InvokeBusinessObjectMethod("GetDefaultOlapDatabase", new Action[3]
		{
			delegate
			{
				base.Invoker.CheckLicense();
			},
			delegate
			{
				base.Invoker.CheckPermissions(true, true);
			},
			delegate
			{
				CubeAdmin cubeAdmin = new CubeAdmin(base.Context);
				retval = cubeAdmin.GetDefaultOlapDatabase();
			}
		});
		return retval;
	}

	[OperationBehavior]
	[WebMethod]
	public void SetDefaultOlapDatabase(Guid olapDatabaseGuid)
	{
		base.Invoker.InvokeBusinessObjectMethod("SetDefaultOlapDatabase", new Action[5]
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
				base.Invoker.CheckPermissions(true, true);
			},
			delegate
			{
				CubeAdmin cubeAdmin = new CubeAdmin(base.Context);
				cubeAdmin.SetDefaultOlapDatabase(olapDatabaseGuid);
			}
		});
	}

	[OperationBehavior]
	[WebMethod]
	public void SetOlapDatabaseEnabled(Guid olapDatabaseGuid, bool isEnabled)
	{
		base.Invoker.InvokeBusinessObjectMethod("SetOlapDatabaseEnabled", new Action[5]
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
				base.Invoker.CheckPermissions(true, true);
			},
			delegate
			{
				CubeAdmin cubeAdmin = new CubeAdmin(base.Context);
				cubeAdmin.SetOlapDatabaseEnabled(olapDatabaseGuid, isEnabled);
			}
		});
	}

	[OperationBehavior]
	[WebMethod]
	public Guid BuildOlapDatabase(Guid olapDatabaseGuid)
	{
		Guid retval = default(Guid);
		base.Invoker.InvokeBusinessObjectMethod("BuildOlapDatabase", new Action[5]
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
				base.Invoker.CheckPermissions(true, true);
			},
			delegate
			{
				CubeAdmin cubeAdmin = new CubeAdmin(base.Context);
				retval = cubeAdmin.BuildOlapDatabase(olapDatabaseGuid);
			}
		});
		return retval;
	}

	[OperationBehavior]
	[WebMethod]
	public void UpdateCubeCalculatedMemberDefinition(CubeCalculatedMemberDataSet calculatedMembersDataset)
	{
		base.Invoker.InvokeBusinessObjectMethod("UpdateCubeCalculatedMemberDefinition", new Action[5]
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
				base.Invoker.CheckPermissions(true, true);
			},
			delegate
			{
				CubeAdmin cubeAdmin = new CubeAdmin(base.Context);
				cubeAdmin.UpdateCubeCalculatedMemberDefinition(calculatedMembersDataset);
			}
		});
	}
}
