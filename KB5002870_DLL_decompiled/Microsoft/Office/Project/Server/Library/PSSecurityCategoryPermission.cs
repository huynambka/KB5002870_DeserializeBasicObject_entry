using System;
using System.Runtime.InteropServices;

namespace Microsoft.Office.Project.Server.Library;

[StructLayout(LayoutKind.Sequential, Size = 1)]
public struct PSSecurityCategoryPermission
{
	public static readonly Guid FeatureProject = PSSecurityFeature.Project;

	[ProjectCategorySecurityAction("PSLS_PERMNAME_AcceptTaskUpdateRequests")]
	public static readonly Guid AcceptTaskUpdateRequests = new Guid("000059AD-D121-40BB-B53B-010BFCCF4A31");

	[ProjectCategorySecurityAction("PSLS_PERMNAME_BuildTeamOnProject")]
	public static readonly Guid BuildTeamOnProject = new Guid("6DADFABB-38C8-45E5-86E1-E5156C78C15F");

	[ProjectCategorySecurityAction("PSLS_PERMNAME_CreateNewTaskorAssignment")]
	public static readonly Guid CreateNewTaskOrAssignment = new Guid("55F2E232-6A18-4582-B0FA-67490C7C6CE3");

	[ProjectCategorySecurityAction("PSLS_PERMNAME_DeleteProject")]
	public static readonly Guid DeleteProject = new Guid("20AE8245-4F6C-48D5-8697-7677A7BC2BAF");

	[ProjectCategorySecurityAction("PSLS_PERMNAME_EditProjectCustomFields", IsProjectCategoryPerm = true)]
	public static readonly Guid EditProjectProperties = new Guid("0000C768-6D95-4C77-B7DB-5D7CDAFC1BEA");

	[ProjectCategorySecurityAction("PSLS_PERMNAME_ManageBasicProjectSecurity")]
	public static readonly Guid ManageBasicProjectSecurity = new Guid("0CD6D751-660B-4725-815D-8B07086D8060");

	[ProjectCategorySecurityAction("PSLS_PERMNAME_OpenProject", IsProjectCategoryPerm = true)]
	public static readonly Guid OpenProject = new Guid("3DEE3FA0-1956-4B98-84BD-2259D5B8829C");

	[ProjectCategorySecurityAction("PSLS_PERMNAME_PublishProject", IsProjectCategoryPerm = true)]
	public static readonly Guid PublishProject = new Guid("0000C2B9-3F2B-48A4-B54F-A247CBBFF5BA");

	[ProjectCategorySecurityAction("PSLS_PERMNAME_SaveProject", IsProjectCategoryPerm = true)]
	public static readonly Guid SaveProject = new Guid("BF93A026-DEAC-4949-BE19-C513701139FF");

	[ProjectCategorySecurityAction("PSLS_PERMNAME_SaveProtectedBaseline")]
	public static readonly Guid SaveProtectedBaseline = new Guid("0000E06C-4342-43FC-87AB-53383C8EA92D");

	[ProjectCategorySecurityAction("PSLS_PERMNAME_SeeProjectsinProjectCenter", IsProjectCategoryPerm = true)]
	public static readonly Guid ViewProjectSummaryInProjectCenter = new Guid("A120A079-75BC-4F0F-B376-3FB0AE9AC940");

	[ProjectCategorySecurityAction("PSLS_PERMNAME_SeeProjectsinProjectViews", IsProjectCategoryPerm = true)]
	public static readonly Guid ViewProjectDetailsInProjectCenter = new Guid("E98573C8-7EA6-41AB-8EA4-FF8DA9730D0A");

	[ProjectCategorySecurityAction("PSLS_PERMNAME_ViewRisksIssuesandDocuments", IsProjectCategoryPerm = true)]
	public static readonly Guid ViewProjectWorkspace = new Guid("4B524550-2512-4D25-92B1-A4C888C66106");

	[ProjectCategorySecurityAction("PSLS_PERMNAME_ManageResourcePlan")]
	public static readonly Guid ManageResourcePlan = new Guid("0000EB84-6109-4D44-B87B-A292115E0C21");

	[ProjectCategorySecurityAction("PSLS_PERMNAME_CreateDeliverableAndLegacyItemLinks")]
	public static readonly Guid CreateObjectLinks = new Guid("FC09440E-A295-4b95-A329-8B7A44FECDBE");

	public static readonly Guid FeatureResource = PSSecurityFeature.Resource;

	[ResourceCategorySecurityAction("PSLS_PERMNAME_AdjustActuals")]
	public static readonly Guid AdjustTimesheet = new Guid("9535689C-6EE9-4390-B673-455463DB5916");

	[ResourceCategorySecurityAction("PSLS_PERMNAME_ApproveTimesheetsforResources")]
	public static readonly Guid ApproveTimesheets = new Guid("E821E5B6-F6EB-4501-9D55-0A7EED6954F8");

	[ResourceCategorySecurityAction("PSLS_PERMNAME_AssignResource")]
	public static readonly Guid AssignResource = new Guid("86ECF764-145F-4AD4-BF81-1A8FB9A05D5F");

	[ResourceCategorySecurityAction("PSLS_PERMNAME_EditEnterpriseResourceData")]
	public static readonly Guid EditEnterpriseResourceData = new Guid("56E73363-3A63-48F5-9D7C-2FEEF7EEB812");

	[ResourceCategorySecurityAction("PSLS_PERMNAME_SeeResourceAssignmentsinAssignmentViews")]
	public static readonly Guid ViewResourceAssignmentsInAssignmentViews = new Guid("90AF543B-A82A-4678-BB65-4FF068F8DC0C");

	[ResourceCategorySecurityAction("PSLS_PERMNAME_SeeEnterpriseResourceData")]
	public static readonly Guid ViewEnterpriseResourceData = new Guid("46942809-6EA1-4485-B181-F185808CBA80");

	[ResourceCategorySecurityAction("PSLS_PERMNAME_ManageResourceDelegations")]
	public static readonly Guid ManageResourceDelegations = new Guid("74D25C93-3514-4f1d-A47A-290A28A446F6");

	[ResourceCategorySecurityAction("PSLS_PERMNAME_ManageResourceRequests")]
	public static readonly Guid ManageResourceRequests = new Guid("00CC2F25-1B1E-4B2A-A7D8-15BF2ED1B706");

	[Obsolete("The CreateSurrogateTimesheet category permission has been deprecated. See the Microsoft Project 2013 SDK for more information.")]
	public static readonly Guid CreateSurrogateTimesheet = new Guid("317968D9-A7A4-4A60-94F4-DC0888396D16");
}
