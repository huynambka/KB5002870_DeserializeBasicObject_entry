using System;
using System.Security.Permissions;
using Microsoft.Office.Project.Server.Base;
using Microsoft.Office.Project.Server.Interfaces;
using Microsoft.Office.Project.Server.Library;
using Microsoft.Office.Project.Server.Schema;
using Microsoft.Office.Project.Server.Wcf.Implementation;
using Microsoft.SharePoint.Security;

namespace Microsoft.Office.Project.Server.WebServiceProxy;

[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
public sealed class CubeAdmin : WcfWorkflowProxyBase<ICubeAdmin>
{
	private IPlatformContext _context;

	private ICubeAdmin Impl => new CubeAdminImpl(_context, FaultExceptionFactory.ConvertContextErrorsIntoFaultException);

	public Guid QueueCBSRequest(CBSRequestMessage settingcbsMsg)
	{
		return Impl.QueueCBSRequest(settingcbsMsg);
	}

	public CubeFieldSettingDataSet ReadCubeFieldSettings()
	{
		return Impl.ReadCubeFieldSettings();
	}

	public void UpdateCubeCalculatedMemberDefintion(CubeCalculatedMemberDataSet calculatedMembersDataset)
	{
		Impl.UpdateCubeCalculatedMemberDefintion(calculatedMembersDataset);
	}

	public void UpdateCubeFieldSettingForDimension(Guid[] Dim_Project_PropUID_Add, Guid[] Dim_Project_PropUID_Del, Guid[] Dim_Resource_PropUID_Add, Guid[] Dim_Resource_PropUID_Del, Guid[] Dim_Task_PropUID_Add, Guid[] Dim_Task_PropUID_Del, Guid[] Dim_Assignment_PropUID_Add, Guid[] Dim_Assignment_PropUID_Del)
	{
		Impl.UpdateCubeFieldSettingForDimension(Dim_Project_PropUID_Add, Dim_Project_PropUID_Del, Dim_Resource_PropUID_Add, Dim_Resource_PropUID_Del, Dim_Task_PropUID_Add, Dim_Task_PropUID_Del, Dim_Assignment_PropUID_Add, Dim_Assignment_PropUID_Del);
	}

	public void UpdateCubeFieldSettingForMeasure(Guid[] Measure_Project_PropUID_Add, Guid[] Measure_Project_PropUID_Del, Guid[] Measure_Resource_PropUID_Add, Guid[] Measure_Resource_PropUID_Del, Guid[] Measure_Task_PropUID_Add, Guid[] Measure_Task_PropUID_Del, Guid[] Measure_Assignment_PropUID_Add, Guid[] Measure_Assignment_PropUID_Del)
	{
		Impl.UpdateCubeFieldSettingForMeasure(Measure_Project_PropUID_Add, Measure_Project_PropUID_Del, Measure_Resource_PropUID_Add, Measure_Resource_PropUID_Del, Measure_Task_PropUID_Add, Measure_Task_PropUID_Del, Measure_Assignment_PropUID_Add, Measure_Assignment_PropUID_Del);
	}

	public CubeCalculatedMemberDataSet ReadCalculatedMemberDefinitions()
	{
		return Impl.ReadCalculatedMemberDefinitions();
	}

	public void UpdateOlapDatabaseSettings(Guid olapDatabaseGuidCube, CubeSettingsDataSet cubeSettings)
	{
		Impl.UpdateOlapDatabaseSettings(olapDatabaseGuidCube, cubeSettings);
	}

	public void CreateOlapDatabase(Guid olapDatabaseGuidCube, CubeSettingsDataSet cubeSettings)
	{
		Impl.CreateOlapDatabase(olapDatabaseGuidCube, cubeSettings);
	}

	public CubeSettingsDataSet ReadOlapDatabaseSetting(Guid olapDatabaseGuid)
	{
		return Impl.ReadOlapDatabaseSetting(olapDatabaseGuid);
	}

	public CubeSettingsDataSet ReadOlapDatabaseSettingList()
	{
		return Impl.ReadOlapDatabaseSettingList();
	}

	public void DeleteOlapDatabaseSetting(Guid olapDatabaseGuid)
	{
		Impl.DeleteOlapDatabaseSetting(olapDatabaseGuid);
	}

	public Guid GetDefaultOlapDatabase()
	{
		return Impl.GetDefaultOlapDatabase();
	}

	public void SetDefaultOlapDatabase(Guid olapDatabaseGuid)
	{
		Impl.SetDefaultOlapDatabase(olapDatabaseGuid);
	}

	public void SetOlapDatabaseEnabled(Guid olapDatabaseGuid, bool isEnabled)
	{
		Impl.SetOlapDatabaseEnabled(olapDatabaseGuid, isEnabled);
	}

	public Guid BuildOlapDatabase(Guid olapDatabaseGuid)
	{
		return Impl.BuildOlapDatabase(olapDatabaseGuid);
	}

	public void UpdateCubeCalculatedMemberDefinition(CubeCalculatedMemberDataSet calculatedMembersDataset)
	{
		Impl.UpdateCubeCalculatedMemberDefinition(calculatedMembersDataset);
	}

	internal CubeAdmin(IPlatformContext context)
	{
		_context = context;
	}
}
