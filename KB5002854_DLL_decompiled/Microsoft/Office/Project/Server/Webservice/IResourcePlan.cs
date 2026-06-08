using System;
using Microsoft.Office.Project.Server.BusinessLayer;
using Microsoft.Office.Project.Server.Library;
using Microsoft.Office.Project.Server.Schema;

namespace Microsoft.Office.Project.Server.Webservice;

[WebServiceClass("ResourcePlan")]
public interface IResourcePlan
{
	[PSIWebMethod("Checks out specified resource plans", "CustomPermissions")]
	void CheckOutResourcePlans(Guid[] projectUids);

	[PSIWebMethod("Checks in specified resource plans", "CustomPermissions")]
	void QueueCheckInResourcePlans(Guid[] projectUids, bool force, Guid[] jobUids);

	[InProcessInvocationRequiresSerialization]
	[PSIWebMethod("Allows creation of new resource plans", "CustomPermissions")]
	void QueueCreateResourcePlan(Guid projectUid, ResourcePlanDataSet rpds, bool timephasedFTE, bool autoCheckIn, Guid jobUid);

	[PSIWebMethod("Reads resource plan data", "CustomPermissions", IsReadOnlySafeMethod = true)]
	ResourcePlanDataSet ReadResourcePlan(string filter, Guid projectUid, DateTime startDate, DateTime endDate, short timeScale, bool timephasedFTE, bool autoCheckOut);

	[InProcessInvocationRequiresSerialization]
	[PSIWebMethod("Allows update and deletion of existing resource plans, as well as creation of new ones", "CustomPermissions")]
	void QueueUpdateResourcePlan(Guid projectUid, ResourcePlanDataSet rpds, bool timephasedFTE, bool autoCheckIn, Guid jobUid);

	[PSIWebMethod("Allows deletion of existing resource plans", "CustomPermissions")]
	void QueueDeleteResourcePlan(Guid[] projectUids, Guid[] jobUids);

	[PSIWebMethod("Allows publishing of existing resource plans", "CustomPermissions")]
	void QueuePublishResourcePlan(Guid projectUid, Guid jobUid);

	[PSIWebMethod("ResourcePlanExists", "CustomPermissions", IsReadOnlySafeMethod = true)]
	Microsoft.Office.Project.Server.Library.ResourcePlan.ResPlanStatus ReadResourcePlanStatus(Guid projectUid);
}
