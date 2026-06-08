using System;
using Microsoft.Office.Project.Server.BusinessLayer;
using Microsoft.Office.Project.Server.Library;
using Microsoft.Office.Project.Server.Schema;

namespace Microsoft.Office.Project.Server.Webservice;

[WebServiceClass("CubeAdmin")]
public interface ICubeAdmin
{
	[InProcessInvocationRequiresSerialization]
	[PSIWebMethod("Place in the project server queue a CBS request")]
	[RequiresFarmAdmin]
	Guid QueueCBSRequest(CBSRequestMessage settingcbsMsg);

	[PSIWebMethod("Read The OLAP settings of the fields that can appear in the OLAP cubess", IsReadOnlySafeMethod = true)]
	[RequiresFarmAdmin]
	CubeFieldSettingDataSet ReadCubeFieldSettings();

	[InProcessInvocationRequiresSerialization]
	[PSIWebMethod("Updates the definition of calculated members in OLAP cubes")]
	[RequiresFarmAdmin]
	void UpdateCubeCalculatedMemberDefintion(CubeCalculatedMemberDataSet calculatedMembersDataset);

	[PSIWebMethod("Updates the settings for fields that will be used as a keys in dimensions")]
	[RequiresFarmAdmin]
	void UpdateCubeFieldSettingForDimension(Guid[] Dim_Project_PropUID_Add, Guid[] Dim_Project_PropUID_Del, Guid[] Dim_Resource_PropUID_Add, Guid[] Dim_Resource_PropUID_Del, Guid[] Dim_Task_PropUID_Add, Guid[] Dim_Task_PropUID_Del, Guid[] Dim_Assignment_PropUID_Add, Guid[] Dim_Assignment_PropUID_Del);

	[PSIWebMethod("Updates the settings for fields that will be used as cube measures")]
	[RequiresFarmAdmin]
	void UpdateCubeFieldSettingForMeasure(Guid[] Measure_Project_PropUID_Add, Guid[] Measure_Project_PropUID_Del, Guid[] Measure_Resource_PropUID_Add, Guid[] Measure_Resource_PropUID_Del, Guid[] Measure_Task_PropUID_Add, Guid[] Measure_Task_PropUID_Del, Guid[] Measure_Assignment_PropUID_Add, Guid[] Measure_Assignment_PropUID_Del);

	[PSIWebMethod("Read the definition of the calculated members", IsReadOnlySafeMethod = true)]
	[RequiresFarmAdmin]
	CubeCalculatedMemberDataSet ReadCalculatedMemberDefinitions();

	[InProcessInvocationRequiresSerialization]
	[PSIWebMethod("Updates a current Olap database settings")]
	[RequiresFarmAdmin]
	void UpdateOlapDatabaseSettings(Guid olapDatabaseGuidCube, CubeSettingsDataSet cubeSettings);

	[InProcessInvocationRequiresSerialization]
	[PSIWebMethod("Creates a new Olap database settings")]
	[RequiresFarmAdmin]
	void CreateOlapDatabase(Guid olapDatabaseGuidCube, CubeSettingsDataSet cubeSettings);

	[PSIWebMethod("Read the typed dataset Settings of a cube database", false, new string[] { "ManageCubeBuildingService" }, IsReadOnlySafeMethod = true)]
	CubeSettingsDataSet ReadOlapDatabaseSetting(Guid olapDatabaseGuid);

	[PSIWebMethod("Read the typed dataset Settings of all cube databases", false, new string[] { "ManageCubeBuildingService" }, IsReadOnlySafeMethod = true)]
	CubeSettingsDataSet ReadOlapDatabaseSettingList();

	[PSIWebMethod("Deletes a cube database from the list")]
	[RequiresFarmAdmin]
	void DeleteOlapDatabaseSetting(Guid olapDatabaseGuid);

	[PSIWebMethod("Get the default (p12) cube database", IsReadOnlySafeMethod = true)]
	[RequiresFarmAdmin]
	Guid GetDefaultOlapDatabase();

	[PSIWebMethod("Set Default (P12) a cube database")]
	[RequiresFarmAdmin]
	void SetDefaultOlapDatabase(Guid olapDatabaseGuid);

	[PSIWebMethod("Set enabled a cube database")]
	[RequiresFarmAdmin]
	void SetOlapDatabaseEnabled(Guid olapDatabaseGuid, bool isEnabled);

	[PSIWebMethod("Used to build an OlapDatabase using its Guid and not preparing the whole cbsmessage values")]
	[RequiresFarmAdmin]
	Guid BuildOlapDatabase(Guid olapDatabaseGuid);

	[InProcessInvocationRequiresSerialization]
	[PSIWebMethod("Updates the definition of calculated members in OLAP cubes")]
	[RequiresFarmAdmin]
	void UpdateCubeCalculatedMemberDefinition(CubeCalculatedMemberDataSet calculatedMembersDataset);
}
