using System;
using Microsoft.Office.Project.Server.BusinessLayer;
using Microsoft.Office.Project.Server.Schema;

namespace Microsoft.Office.Project.Server.Webservice;

[WebServiceClass("CustomFields")]
public interface ICustomFields
{
	[PSIWebMethod("Checks out specified custom fields", "ManageEnterpriseCustomFields")]
	void CheckOutCustomFields(Guid[] array);

	[PSIWebMethod("Checks in specified custom fields", "CustomPermissions")]
	void CheckInCustomFields(Guid[] array, bool force);

	[PSIWebMethod("Returns Custom Field definitions", true, new string[] { "LogOnToProjectServerFromProjectProfessional", "ManageUsersAndGroups", "ViewResourceCenter", "ManageEnterpriseCustomFields", "NewProject" }, IsReadOnlySafeMethod = true)]
	CustomFieldDataSet ReadCustomFields(string xmlFilter, bool autoCheckOut);

	[PSIWebMethod("Returns Custom Field definition for the specified CFs", true, new string[] { "LogOnToProjectServerFromProjectProfessional", "ManageUsersAndGroups", "ViewResourceCenter", "ViewResourcePlan", "ManageEnterpriseCustomFields", "NewProject", "ManagePrioritizations", "ManagePortfolioAnalyses", "ManageCubeBuildingService" }, IsReadOnlySafeMethod = true)]
	CustomFieldDataSet ReadCustomFieldsByMdPropUids(Guid[] md_prop_uids, bool autoCheckOut);

	[PSIWebMethod("Returns Custom Field definitions", true, new string[] { "LogOnToProjectServerFromProjectProfessional", "ManageUsersAndGroups", "ViewResourceCenter", "ManageEnterpriseCustomFields", "NewProject", "ManageWorkflow" }, IsReadOnlySafeMethod = true)]
	CustomFieldDataSet ReadCustomFieldsByEntity(Guid entityUid);

	[InProcessInvocationRequiresSerialization]
	[PSIWebMethod("Creates new custom fields", "ManageEnterpriseCustomFields")]
	void CreateCustomFields(CustomFieldDataSet cfds, bool validateOnly, bool autoCheckIn);

	[InProcessInvocationRequiresSerialization]
	[PSIWebMethod("Can Create or Delete custom fields, as well as make certain modifications to existing custom fields", "ManageEnterpriseCustomFields")]
	void UpdateCustomFields(CustomFieldDataSet cfds, bool validateOnly, bool autoCheckIn);

	[PSIWebMethod("Deletes existing custom fields", "ManageEnterpriseCustomFields")]
	void DeleteCustomFields(Guid[] CustomFieldIDs);

	[InProcessInvocationRequiresSerialization]
	[PSIWebMethod("Creates new custom fields using language dependent formulae", "ManageEnterpriseCustomFields")]
	void CreateCustomFields2(CustomFieldDataSet cfds, bool validateOnly, bool autoCheckIn);

	[InProcessInvocationRequiresSerialization]
	[PSIWebMethod("Can Create or Delete custom fields, as well as make certain modifications to existing custom fields using language dependent formulae", "ManageEnterpriseCustomFields")]
	void UpdateCustomFields2(CustomFieldDataSet cfds, bool validateOnly, bool autoCheckIn);

	[PSIWebMethod("Returns Custom Field definitions with formulae in a language dependent format", true, new string[] { "LogOnToProjectServerFromProjectProfessional", "ManageUsersAndGroups", "ViewResourceCenter", "ManageEnterpriseCustomFields", "NewProject" }, IsReadOnlySafeMethod = true)]
	CustomFieldDataSet ReadCustomFields2(string xmlFilter, bool autoCheckOut);

	[PSIWebMethod("Returns Custom Field definition for the specified CFs in a language dependent format", true, new string[] { "LogOnToProjectServerFromProjectProfessional", "ManageUsersAndGroups", "ViewResourceCenter", "ViewResourcePlan", "ManageEnterpriseCustomFields", "NewProject", "ManagePortfolioAnalyses" }, IsReadOnlySafeMethod = true)]
	CustomFieldDataSet ReadCustomFieldsByMdPropUids2(Guid[] md_prop_uids, bool autoCheckOut);

	[PSIWebMethod("Returns Custom Field definitions with formulae in a language dependent format", true, new string[] { "LogOnToProjectServerFromProjectProfessional", "ManageUsersAndGroups", "ViewResourceCenter", "ManageEnterpriseCustomFields", "NewProject", "ManagePortfolioAnalyses", "ManageWorkflow" }, IsReadOnlySafeMethod = true)]
	CustomFieldDataSet ReadCustomFieldsByEntity2(Guid entityUid);
}
