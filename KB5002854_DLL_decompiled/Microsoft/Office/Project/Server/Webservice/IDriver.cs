using System;
using Microsoft.Office.Project.Server.BusinessLayer;
using Microsoft.Office.Project.Server.Schema;

namespace Microsoft.Office.Project.Server.Webservice;

[WebServiceClass("Driver")]
public interface IDriver
{
	[InProcessInvocationRequiresSerialization]
	[PSIWebMethod("CreateDriver", "ManageDrivers")]
	void CreateDriver(DriverDataSet dsDriver);

	[AuditInfo(/*Could not decode attribute arguments.*/)]
	[PSIWebMethod("ReadDriverList", true, new string[] { "ManageDrivers", "ManagePrioritizations" }, IsReadOnlySafeMethod = true)]
	DriverDataSet ReadDriverList();

	[AuditInfo(/*Could not decode attribute arguments.*/)]
	[PSIWebMethod("ReadDriver", true, new string[] { "ManageDrivers", "ManagePrioritizations" }, IsReadOnlySafeMethod = true)]
	DriverDataSet ReadDriver(Guid driverUid);

	[PSIWebMethod("DeleteDrivers", "ManageDrivers")]
	void DeleteDrivers(Guid[] driverUids);

	[InProcessInvocationRequiresSerialization]
	[PSIWebMethod("UpdateDriver", "ManageDrivers")]
	DriverDataSet UpdateDriver(DriverDataSet dsDriver);

	[AuditInfo(/*Could not decode attribute arguments.*/)]
	[PSIWebMethod("ReadPrioritization", true, new string[] { "ManagePrioritizations", "ManagePortfolioAnalyses" }, IsReadOnlySafeMethod = true)]
	DriverPrioritizationDataSet ReadPrioritization(Guid prioritizationUid);

	[InProcessInvocationRequiresSerialization]
	[PSIWebMethod("CreatePrioritization", "ManagePrioritizations")]
	DriverPrioritizationDataSet CreatePrioritization(DriverPrioritizationDataSet driverPrioritizationDataSet);

	[PSIWebMethod("DeletePrioritizations", "ManagePrioritizations")]
	void DeletePrioritizations(Guid[] prioritizationUids);

	[InProcessInvocationRequiresSerialization]
	[PSIWebMethod("UpdatePrioritization", "ManagePrioritizations")]
	DriverPrioritizationDataSet UpdatePrioritization(DriverPrioritizationDataSet driverPrioritizationDataSet);

	[AuditInfo(/*Could not decode attribute arguments.*/)]
	[PSIWebMethod("ReadPrioritizationList", true, new string[] { "ManagePrioritizations", "ManagePortfolioAnalyses" }, IsReadOnlySafeMethod = true)]
	DriverPrioritizationDataSet ReadPrioritizationList();
}
