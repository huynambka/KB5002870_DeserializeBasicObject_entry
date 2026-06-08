using System;
using System.Data;
using Microsoft.Office.Project.Server.BusinessLayer;
using Microsoft.Office.Project.Server.Library;
using Microsoft.Office.Project.Server.Schema;

namespace Microsoft.Office.Project.Server.Webservice;

[WebServiceClass("Resource")]
public interface IResource
{
	[PSIWebMethod("Returns resource and user data", "CustomPermissions", IsReadOnlySafeMethod = true)]
	ResourceDataSet ReadResources(string xmlFilter, bool autoCheckOut);

	[PSIWebMethod("ReadResourceAvailabilityForGrid", "ViewResourceAvailability", IsReadOnlySafeMethod = true)]
	DataSet ReadResourceAvailabilityForGrid(Guid[] resUIDs, DateTime startDate, DateTime endDate, short timeScale, bool includeProposedBookings);

	[PSIWebMethod("ReadResourceAssignments", "CustomPermissions", IsReadOnlySafeMethod = true)]
	ResourceAssignmentDataSet ReadResourceAssignments(string filter);

	[PSIWebMethod("Converts RES_IDs to RES_UIDs", "LogOn", IsReadOnlySafeMethod = true)]
	Guid[] GetResourceUids(int[] resIDs);

	[InProcessInvocationRequiresSerialization]
	[PSIWebMethod("Allows creation of new resources/users.", true, new string[] { "NewResource", "ManageUsersAndGroups" })]
	ResourceDataSet CreateResources(ResourceDataSet rds, bool validateOnly, bool autoCheckIn);

	[InProcessInvocationRequiresSerialization]
	[PSIWebMethod("Allows updating and deleting existing resources/users, as well as creation of new ones.", "CustomPermissions")]
	ResourceDataSet UpdateResources(ResourceDataSet rds, bool validateOnly, bool autoCheckIn);

	[PSIWebMethod("Allows deleting existing resources/users", "CleanupProjectServerDatabase")]
	void DeleteResources(Guid[] arrayRes, string deletionComment);

	[PSIWebMethod("Checks Resources Out", "CustomPermissions")]
	void CheckOutResources(Guid[] array);

	[PSIWebMethod("Checks in specified resources", "CustomPermissions")]
	void CheckInResources(Guid[] array, bool force);

	[PSIWebMethod("Returns the RES_UID and RES_NAME of all users that are active or inactive.", "CustomPermissions", IsReadOnlySafeMethod = true)]
	ResourceDataSet ReadUserList(ResourceActiveFilter filter);

	[PSIWebMethod("Returns guids and names for all resources within given Department that a user has permission on", "LogOn", IsReadOnlySafeMethod = true)]
	ResourceDataSet ReadResourceListByDepartment(Guid? departmentUid);

	[PSIWebMethod("Get guid of logged on user", "LogOn", IsReadOnlySafeMethod = true)]
	Guid GetCurrentUserUid();

	[PSIWebMethod("Returns the specified Resource's User Authorization data.", "ManageUsersAndGroups", IsReadOnlySafeMethod = true)]
	ResourceAuthorizationDataSet ReadResourceAuthorization(Guid resourceUid);

	[PSIWebMethod("Returns all Resource information for the specified resource.  The returned tables are: Resources and ResourceCustomFields", "CustomPermissions", IsReadOnlySafeMethod = true)]
	ResourceDataSet ReadResource(Guid resourceUid);

	[InProcessInvocationRequiresSerialization]
	[PSIWebMethod("Sets multiple users' information with the data in the DataSet", "ManageUsersAndGroups")]
	void SetResourceAuthorization(ResourceAuthorizationDataSet users);

	[PSIWebMethod("Activates the list of resources passed in.", "ManageUsersAndGroups")]
	void ActivateResources(Guid[] resourceGuids, bool validateOnly);

	[PSIWebMethod("Deactivates the list of users passed in.", "ManageUsersAndGroups")]
	void DeactivateResources(Guid[] resourceGuids, bool validateOnly);

	[PSIWebMethod("ReadResourceAvailability", "ViewResourceAvailability", IsReadOnlySafeMethod = true)]
	DataSet ReadResourceAvailability(Guid[] resUIDs, DateTime startDate, DateTime endDate, short timeScale, bool includeProposedBookings);

	[BusinessObjectName("UserDelegation", "ReadDelegation")]
	[PSIWebMethod("ReadDelegation", true, new string[] { "ManageMyDelegations", "ManageMyResourceDelegations" }, IsReadOnlySafeMethod = true)]
	UserDelegationDataSet ReadDelegation(Guid delegationUid);

	[BusinessObjectName("UserDelegation", "ReadDelegations")]
	[PSIWebMethod("ReadDelegations", "CustomPermissions", IsReadOnlySafeMethod = true)]
	UserDelegationDataSet ReadDelegations(UserDelegationConsts.DelegationFilter filter, Guid resUid);

	[BusinessObjectName("UserDelegation", "DeleteDelegations")]
	[PSIWebMethod("DeleteDelegations", true, new string[] { "ManageMyDelegations", "ManageMyResourceDelegations" })]
	void DeleteDelegations(Guid[] delegationsUids);

	[BusinessObjectName("UserDelegation", "UpdateDelegations")]
	[InProcessInvocationRequiresSerialization]
	[PSIWebMethod("UpdateDelegations", true, new string[] { "ManageMyDelegations", "ManageMyResourceDelegations" })]
	void UpdateDelegations(UserDelegationDataSet ds);

	[BusinessObjectName("UserDelegation", "CreateDelegations")]
	[InProcessInvocationRequiresSerialization]
	[PSIWebMethod("CreateDelegations", true, new string[] { "ManageMyDelegations", "ManageMyResourceDelegations" })]
	void CreateDelegations(UserDelegationDataSet ds);
}
