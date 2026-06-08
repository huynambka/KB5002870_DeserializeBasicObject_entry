using System;
using System.Collections.Generic;

namespace Microsoft.Office.Project.Server.Library;

internal static class ConvStringUtility
{
	private static Dictionary<Guid, string> s_viewFieldsNameTokens = new Dictionary<Guid, string>
	{
		{
			new Guid("31f7871d-10e5-4a51-a13b-e4320b518306"),
			"PSLS_FIELDNAME_Status"
		},
		{
			ViewFieldUid.TPMAccept,
			"PSLS_FIELDNAME_PMAccept"
		},
		{
			new Guid("b079c67e-1fec-495c-a988-7746b446b572"),
			"PSLS_FIELDNAME_Confirmed"
		},
		{
			ViewFieldUid.TaskPredecessors,
			"PSLS_FIELDNAME_Predecessors"
		},
		{
			ViewFieldUid.TaskResourceNames,
			"PSLS_FIELDNAME_ResourceNames"
		},
		{
			ViewFieldUid.TaskStartSlack,
			"PSLS_FIELDNAME_StartSlack"
		},
		{
			ViewFieldUid.TaskSuccessors,
			"PSLS_FIELDNAME_Successors"
		},
		{
			new Guid("9d0b7d19-715d-42a0-aa6a-5ccce0239606"),
			"PSLS_FIELDNAME_TeamStatusPending"
		},
		{
			new Guid("ef92386a-0add-4a12-9be8-3b6be1371811"),
			"PSLS_FIELDNAME_UpdateNeeded"
		},
		{
			new Guid("56ec0f25-31f9-4da2-ab99-e89a8472e03a"),
			"PSLS_FIELDNAME_UniqueIDPredecessors"
		},
		{
			new Guid("8c7ed915-9918-4679-a13d-37699046bb69"),
			"PSLS_FIELDNAME_UniqueIDSuccessors"
		},
		{
			ViewFieldUid.TaskWBSPredecessors,
			"PSLS_FIELDNAME_WBSPredecessors"
		},
		{
			ViewFieldUid.TaskWBSSuccessors,
			"PSLS_FIELDNAME_WBSSuccessors"
		},
		{
			new Guid("5043acb0-55c6-482a-a873-cb44f0231a44"),
			"PSLS_FIELDNAME_DurationElapsed"
		},
		{
			new Guid("c6943dc6-26c9-463e-ae97-6cbf34de9726"),
			"PSLS_FIELDNAME_ResourceNames"
		},
		{
			ViewConstants.Revision,
			"PSLS_FIELDNAME_Revision"
		},
		{
			new Guid("f552478e-d806-4682-b836-31d78012be8a"),
			"PSLS_FIELDNAME_ProjectManager"
		},
		{
			new Guid("2f4fe727-f20b-4352-9d47-9eb05fdd4755"),
			"PSLS_FIELDNAME_LeadName"
		},
		{
			ViewFieldUid.TaskResourceGroup,
			"PSLS_FIELDNAME_ResourceGroup"
		},
		{
			ViewFieldUid.TaskResourcePhonetics,
			"PSLS_FIELDNAME_ResourcePhonetics"
		},
		{
			ViewFieldUid.TaskResponsePending,
			"PSLS_FIELDNAME_ResponsePending"
		},
		{
			new Guid("e8f1f636-1c2a-475c-8902-f76cc95785b8"),
			"PSLS_FIELDNAME_SubprojectFile"
		},
		{
			new Guid("76b42be5-d17a-43fc-8edf-c54d6b928173"),
			"PSLS_FIELDNAME_TaskCalendar"
		},
		{
			new Guid("dcfe06ec-48ee-4fea-8732-fcb2ed674ec6"),
			"PSLS_FIELDNAME_Peak"
		},
		{
			new Guid("eb098cb2-b495-4c5a-a63b-5a7eb99be9fb"),
			"PSLS_FIELDNAME_TaskSummaryName"
		},
		{
			new Guid("53bc80db-1e7a-4aeb-9919-b606d5f07585"),
			"PSLS_FIELDNAME_TeamStatusPending"
		},
		{
			new Guid("582eaf09-5edb-45b1-baff-ce155a50ae66"),
			"PSLS_FIELDNAME_Notes"
		},
		{
			new Guid("78c53f64-84d5-4cdb-aea2-6b45e88d4778"),
			"PSLS_FIELDNAME_Confirmed"
		},
		{
			new Guid("c1327822-dbc0-49a2-81c9-63d7cf2742d2"),
			"PSLS_FIELDNAME_TeamStatusPending"
		},
		{
			new Guid("1c879313-2488-4913-92e1-e11d002186fc"),
			"PSLS_FIELDNAME_UpdateNeeded"
		},
		{
			new Guid("8198f1c4-ab86-4294-acbd-eed01412c800"),
			"PSLS_FIELDNAME_ResponsePending"
		},
		{
			new Guid("81f1c724-7835-4ebd-ace3-7a35464d98d2"),
			"PSLS_FIELDNAME_EnterpriseUniqueID"
		},
		{
			new Guid("e503c32f-830a-4934-9f06-92343464c87f"),
			"PSLS_FIELDNAME_UniqueID"
		},
		{
			new Guid("00bdc0c0-fe7f-469e-82e7-802cd8637a69"),
			"PSLS_FIELDNAME_Project"
		},
		{
			ViewConstants.AssignmentOwner,
			"PSLS_FIELDNAME_AssignmentOwnerName"
		},
		{
			ViewConstants.AssignmentStatusManager,
			"PSLS_FIELDNAME_AssignmentStatusManagerName"
		},
		{
			ViewConstants.AssignmentUnits,
			"PSLS_FIELDNAME_Units"
		},
		{
			new Guid("aa526a53-d0e3-4f70-b925-968e65623fec"),
			"PSLS_FIELDNAME_UpdateNeeded"
		},
		{
			ViewConstants.MyWorkDetailWorkUID,
			"PSLS_FIELDNAME_Work"
		},
		{
			new Guid("8572a4fc-5a0f-4677-9cb3-9f7e69cc8df8"),
			"PSLS_FIELDNAME_WorkContour"
		},
		{
			new Guid("6bcf8621-037b-4382-8cc5-ad9e959ce41e"),
			"PSLS_FIELDNAME_SubmittedOn"
		},
		{
			ViewConstants.AssignmentBookingType,
			"PSLS_FIELDNAME_BookingType"
		},
		{
			ViewConstants.AssignmentActualCost,
			"PSLS_FIELDNAME_ActualCost"
		},
		{
			new Guid("883f0cb7-9084-499d-bfc9-0524cdf6b4e4"),
			"PSLS_FIELDNAME_ActualFinish"
		},
		{
			ViewConstants.AssignmentActualOvertimeCost,
			"PSLS_FIELDNAME_ActualOvertimeCost"
		},
		{
			new Guid("307642d9-b065-42df-a618-203c05fa351e"),
			"PSLS_FIELDNAME_ActualOvertimeWork"
		},
		{
			ViewConstants.MyWorkAssignmentActualStart,
			"PSLS_FIELDNAME_ActualStart"
		},
		{
			ViewConstants.AssignmentActWork,
			"PSLS_FIELDNAME_ActualWork"
		},
		{
			ViewConstants.ACWPAssignment,
			"PSLS_FIELDNAME_ACWP"
		},
		{
			ViewConstants.BCWPAssignment,
			"PSLS_FIELDNAME_BCWP"
		},
		{
			ViewConstants.BCWSAssignment,
			"PSLS_FIELDNAME_BCWS"
		},
		{
			ViewConstants.CostAssignment,
			"PSLS_FIELDNAME_Cost"
		},
		{
			ViewConstants.CostVarianceAssignment,
			"PSLS_FIELDNAME_CostVariance"
		},
		{
			ViewConstants.CVAssignment,
			"PSLS_FIELDNAME_CV"
		},
		{
			new Guid("f2c83380-2fe5-4a7b-9fe2-a07bf1b66ea6"),
			"PSLS_FIELDNAME_CostRateTable"
		},
		{
			new Guid("93290a52-7fd9-4469-a6c6-a4bee6395609"),
			"PSLS_FIELDNAME_CostRateTable"
		},
		{
			ViewConstants.DelayAssignment,
			"PSLS_FIELDNAME_Delay"
		},
		{
			new Guid("64c7217e-a6d9-4429-b3de-ca8a66b3216a"),
			"PSLS_FIELDNAME_Finish"
		},
		{
			ViewConstants.FinishVarianceAssignment,
			"PSLS_FIELDNAME_FinishVariance"
		},
		{
			ViewConstants.HyperlinkAssignment,
			"PSLS_FIELDNAME_Hyperlink"
		},
		{
			ViewConstants.HyperlinkAddressAssignment,
			"PSLS_FIELDNAME_HyperlinkAddress"
		},
		{
			ViewConstants.HyperlinkHRefAssignment,
			"PSLS_FIELDNAME_HyperlinkHref"
		},
		{
			new Guid("c53d555c-3fb0-46ae-b090-790e26358b8b"),
			"PSLS_FIELDNAME_LevelingDelay"
		},
		{
			new Guid("abe5dc62-e670-4475-b05b-7bdaf40e9cda"),
			"PSLS_FIELDNAME_LinkedFields"
		},
		{
			new Guid("78ca6f53-a841-4c72-9151-4ef06ae1d0ef"),
			"PSLS_FIELDNAME_Notes"
		},
		{
			ViewConstants.OverAllocatedAssignment,
			"PSLS_FIELDNAME_Overallocated"
		},
		{
			ViewConstants.OvertimeCostAssignment,
			"PSLS_FIELDNAME_OvertimeCost"
		},
		{
			new Guid("07668bd5-1b57-4841-9edf-0cbbd473086a"),
			"PSLS_FIELDNAME_OvertimeWork"
		},
		{
			new Guid("b2b15065-2415-43fd-9f83-ac7e52c2dcb2"),
			"PSLS_FIELDNAME_RegularWork"
		},
		{
			ViewConstants.RemainingCostAssignment,
			"PSLS_FIELDNAME_RemainingCost"
		},
		{
			ViewConstants.RemainingOvertimeCostAssignment,
			"PSLS_FIELDNAME_RemainingOvertimeCost"
		},
		{
			new Guid("993b8dec-0550-41d7-8a82-9b41c3730449"),
			"PSLS_FIELDNAME_RemainingOvertimeWork"
		},
		{
			ViewConstants.TimeViewRemainingWorkUID,
			"PSLS_FIELDNAME_RemainingWork"
		},
		{
			new Guid("f39791b4-88a3-453f-bc2d-ea7736543cb0"),
			"PSLS_FIELDNAME_ResourceID"
		},
		{
			ViewFieldUid.AssignmentResourceName,
			"PSLS_FIELDNAME_ResourceName"
		},
		{
			new Guid("05d24440-1598-41bb-8099-3f3a75a3ca45"),
			"PSLS_FIELDNAME_ResponsePending"
		},
		{
			new Guid("e7dfa981-bc7f-4794-8916-a44ded42ad5b"),
			"PSLS_FIELDNAME_Start"
		},
		{
			ViewConstants.StartVarianceAssignment,
			"PSLS_FIELDNAME_StartVariance"
		},
		{
			ViewConstants.SVAssignment,
			"PSLS_FIELDNAME_SV"
		},
		{
			ViewConstants.AssignmentTaskId,
			"PSLS_FIELDNAME_TaskID"
		},
		{
			ViewConstants.VACAssignment,
			"PSLS_FIELDNAME_VAC"
		},
		{
			ViewConstants.WorkVarianceAssignment,
			"PSLS_FIELDNAME_WorkVariance"
		},
		{
			ViewFieldUid.TaskNameAssignment,
			"PSLS_FIELDNAME_TaskName"
		},
		{
			new Guid("69dff1ed-190b-4165-92f3-832dd4360f72"),
			"PSLS_FIELDNAME_BudgetWork"
		},
		{
			new Guid("8a0a8013-d93c-4632-bd32-1d67f3c08cd6"),
			"PSLS_FIELDNAME_BudgetCost"
		},
		{
			new Guid("50a79920-fb33-4c5d-bbf4-1fbf77291e53"),
			"PSLS_FIELDNAME_BookingType"
		},
		{
			ViewConstants.Generic,
			"PSLS_FIELDNAME_Generic"
		},
		{
			new Guid("dedf4352-7918-4c83-9ad3-17da88d445cf"),
			"PSLS_FIELDNAME_Group"
		},
		{
			new Guid("a2da2812-2e9c-4209-99a0-bad7a09534c3"),
			"PSLS_FIELDNAME_MaterialLabel"
		},
		{
			new Guid("98eed558-1c27-4a44-a3dd-64c577780d86"),
			"PSLS_FIELDNAME_ResourceType"
		},
		{
			new Guid("99c6b815-5be4-4c62-9388-6df6fa6cac34"),
			"PSLS_FIELDNAME_ResourceType"
		},
		{
			ViewConstants.AssignmentProcessStatus,
			"PSLS_FIELDNAME_ProcessStatus"
		},
		{
			ViewConstants.ResourceEmailAddress,
			"PSLS_FIELDNAME_EmailAddress"
		},
		{
			new Guid("bc33d435-ad0e-44f6-ac95-7f9d38a6540d"),
			"PSLS_FIELDNAME_Finish"
		},
		{
			new Guid("6f0bbe1d-5ba6-491d-b616-c3eb6a03686c"),
			"PSLS_FIELDNAME_Type"
		},
		{
			new Guid("97690613-9f65-4b05-b45d-efeb7f066fca"),
			"PSLS_FIELDNAME_UniqueID"
		},
		{
			new Guid("f1317c4d-f1de-422d-bd41-3443fc701329"),
			"PSLS_FIELDNAME_UniqueID"
		},
		{
			new Guid("1c6f2835-17c5-4e5a-8726-7a41df1cae61"),
			"PSLS_FIELDNAME_Project"
		},
		{
			new Guid("853fe071-5b6f-4219-a4c3-7e30a52c63df"),
			"PSLS_FIELDNAME_ActualCost"
		},
		{
			new Guid("21361a5c-f6da-4a3c-9d2b-6bedf96ada80"),
			"PSLS_FIELDNAME_ActualOvertimeCost"
		},
		{
			new Guid("7aeedf3f-18b2-4d84-b292-89f03860a880"),
			"PSLS_FIELDNAME_ActualOvertimeWork"
		},
		{
			new Guid("22039662-fcc8-4852-91e4-60a069ccd47b"),
			"PSLS_FIELDNAME_ActualWork"
		},
		{
			ViewFieldUid.ResACWP,
			"PSLS_FIELDNAME_ACWP"
		},
		{
			ViewFieldUid.ResBCWP,
			"PSLS_FIELDNAME_BCWP"
		},
		{
			ViewFieldUid.ResBCWS,
			"PSLS_FIELDNAME_BCWS"
		},
		{
			new Guid("b13ee8f7-337c-427c-bbfd-d546047cbd89"),
			"PSLS_FIELDNAME_Cost"
		},
		{
			ViewFieldUid.ResCostVariance,
			"PSLS_FIELDNAME_CostVariance"
		},
		{
			ViewFieldUid.ResCV,
			"PSLS_FIELDNAME_CV"
		},
		{
			new Guid("5375b7dc-fea3-4a21-9cc0-b9360ea615ea"),
			"PSLS_FIELDNAME_LinkedFields"
		},
		{
			new Guid("cff02ab7-85ce-4617-b9a6-adf0eba58c06"),
			"PSLS_FIELDNAME_Objects"
		},
		{
			ViewFieldUid.ResOverallocated,
			"PSLS_FIELDNAME_Overallocated"
		},
		{
			new Guid("c2bb8ea2-007f-47e5-bd3c-0ed2447a719f"),
			"PSLS_FIELDNAME_OvertimeCost"
		},
		{
			new Guid("2f66230c-4e78-4c0f-96b5-41f0410e419f"),
			"PSLS_FIELDNAME_OvertimeWork"
		},
		{
			new Guid("46c53cf0-e8d6-4aa4-9d30-9630c51215b4"),
			"PSLS_FIELDNAME_PctWorkComplete"
		},
		{
			new Guid("710092d9-bbec-42e3-9fbe-d93a3be1ed20"),
			"PSLS_FIELDNAME_Peak"
		},
		{
			new Guid("83a64fa4-ae71-430e-86a2-1c2fc8492705"),
			"PSLS_FIELDNAME_RegularWork"
		},
		{
			ViewFieldUid.ResRemainingCost,
			"PSLS_FIELDNAME_RemainingCost"
		},
		{
			new Guid("57103ffe-f1c2-49b1-82e7-e3244c8d6f12"),
			"PSLS_FIELDNAME_RemainingOvertimeCost"
		},
		{
			new Guid("05c6a2ae-e4ad-4852-a2e7-72979a642978"),
			"PSLS_FIELDNAME_RemainingOvertimeWork"
		},
		{
			new Guid("d9f2c854-36f4-41b5-be40-7caad5d8dd65"),
			"PSLS_FIELDNAME_RemainingWork"
		},
		{
			new Guid("acf3c6fd-22b2-478c-8ea1-c3dc4c4e77d1"),
			"PSLS_FIELDNAME_CheckedOut"
		},
		{
			new Guid("3958ab7e-917d-409f-8899-c3d16cf6f612"),
			"PSLS_FIELDNAME_LastModified"
		},
		{
			ViewConstants.Active,
			"PSLS_FIELDNAME_Active"
		},
		{
			ViewFieldUid.ResSV,
			"PSLS_FIELDNAME_SV"
		},
		{
			ViewFieldUid.ResVAC,
			"PSLS_FIELDNAME_VAC"
		},
		{
			ViewFieldUid.ResWorkVariance,
			"PSLS_FIELDNAME_WorkVariance"
		},
		{
			ViewConstants.AccrueAt,
			"PSLS_FIELDNAME_AccrueAt"
		},
		{
			new Guid("7abc0b8f-5864-4af3-9b23-c23844c67668"),
			"PSLS_FIELDNAME_CanLevel"
		},
		{
			new Guid("1e169a05-fba4-4fe7-8037-a307773a75d2"),
			"PSLS_FIELDNAME_Code"
		},
		{
			ViewConstants.CostCenter,
			"PSLS_FIELDNAME_CostCenter"
		},
		{
			ViewFieldUid.ResBookingType,
			"PSLS_FIELDNAME_BookingType"
		},
		{
			new Guid("93af0a75-faf6-4602-a4d9-59c9eb57cfc7"),
			"PSLS_FIELDNAME_Generic"
		},
		{
			new Guid("d2df555f-75c9-446b-8410-41aea1587384"),
			"PSLS_FIELDNAME_Group"
		},
		{
			ViewFieldUid.ResHyperlink,
			"PSLS_FIELDNAME_Hyperlink"
		},
		{
			ViewFieldUid.ResHyperlinkAddress,
			"PSLS_FIELDNAME_HyperlinkAddress"
		},
		{
			new Guid("901d7db4-0c2a-46c7-a464-05841ba19da1"),
			"PSLS_FIELDNAME_HyperlinkHref"
		},
		{
			new Guid("7f16c39c-7de2-4259-95b5-4503b9e5f4dc"),
			"PSLS_FIELDNAME_Initials"
		},
		{
			new Guid("9003c706-d7b8-4c75-af9e-68214653f926"),
			"PSLS_FIELDNAME_MaterialLabel"
		},
		{
			new Guid("71540659-3299-4cdb-8a78-f6507550e4ad"),
			"PSLS_FIELDNAME_ResourceName"
		},
		{
			new Guid("9667e1b1-bff7-4407-914b-8409861e61fa"),
			"PSLS_FIELDNAME_WindowsUserAccount"
		},
		{
			new Guid("a5ef0409-fe45-48d1-a9a3-7b4ab391a2b1"),
			"PSLS_FIELDNAME_Phonetics"
		},
		{
			new Guid("c196f58b-ea0e-4d98-87be-1c40e4e284d9"),
			"PSLS_FIELDNAME_Start"
		},
		{
			new Guid("823f7416-55a2-4b21-a26a-659161ba7fe5"),
			"PSLS_FIELDNAME_Work"
		},
		{
			ViewConstants.ResourceId,
			"PSLS_FIELDNAME_ID"
		},
		{
			ViewFieldUid.ResourceIsTeam,
			"PSLS_FIELDNAME_IsTeam"
		},
		{
			ViewConstants.MaxUnits,
			"PSLS_FIELDNAME_MaxUnits"
		},
		{
			ViewConstants.CostPerUse,
			"PSLS_FIELDNAME_CostPerUse"
		},
		{
			ViewConstants.StandardRate,
			"PSLS_FIELDNAME_StandardRate"
		},
		{
			ViewConstants.OvertimeRate,
			"PSLS_FIELDNAME_OvertimeRate"
		},
		{
			ViewConstants.EarlistAvailable,
			"PSLS_FIELDNAME_EarlistAvailable"
		},
		{
			ViewConstants.LatestAvailable,
			"PSLS_FIELDNAME_LatestAvailable"
		},
		{
			new Guid("e32caf7a-71ee-4e9b-a961-393a244dd4de"),
			"PSLS_FIELDNAME_ResourceAvailableTo"
		},
		{
			new Guid("f4df579e-ab35-4f14-949f-b21cbcbefef4"),
			"PSLS_FIELDNAME_ResourceAvailableFrom"
		},
		{
			ViewFieldUid.ResourceDefaultAssignmentOwner,
			"PSLS_FIELDNAME_DefaultAssignmentOwner"
		},
		{
			ViewConstants.TimesheetManager,
			"PSLS_FIELDNAME_TimesheetManager"
		},
		{
			new Guid("0458f9f9-8685-4484-b016-700381a36de4"),
			"PSLS_FIELDNAME_Budget"
		},
		{
			new Guid("974876b8-2320-4bde-b00e-b05b24960e68"),
			"PSLS_FIELDNAME_BudgetWork"
		},
		{
			new Guid("9dc2491c-4137-43a4-b995-35479197e55b"),
			"PSLS_FIELDNAME_BudgetCost"
		},
		{
			ViewConstants.BaseCalendar,
			"PSLS_FIELDNAME_BaseCalendar"
		},
		{
			new Guid("203b01cb-b0c9-47e2-9f18-9fde9a04c0a2"),
			"PSLS_FIELDNAME_ExchangeSync_SyncTasks"
		},
		{
			new Guid("b6e2e0a6-a444-4d16-ac1f-54cd9743aba3"),
			"PSLS_FIELDNAME_ExchangeSync_SyncCalOOF"
		},
		{
			ViewConstants.ResourceRequiresEngagements,
			"PSLS_FIELDNAME_ResourceRequiresEngagements"
		},
		{
			ViewConstants.Author,
			"PSLS_FIELDNAME_Author"
		},
		{
			ViewConstants.Company,
			"PSLS_FIELDNAME_Category"
		},
		{
			ViewConstants.Category,
			"PSLS_FIELDNAME_Company"
		},
		{
			ViewConstants.Keywords,
			"PSLS_FIELDNAME_Keywords"
		},
		{
			ViewConstants.Manager,
			"PSLS_FIELDNAME_Manager"
		},
		{
			ViewConstants.Subject,
			"PSLS_FIELDNAME_Subject"
		},
		{
			new Guid("d208755a-fa29-46ee-a6ab-990fb59d6dbe"),
			"PSLS_FIELDNAME_CheckedOut"
		},
		{
			new Guid("f8ff56af-c14e-4e68-9c2a-9a044c3d5a17"),
			"PSLS_FIELDNAME_CheckOutBy"
		},
		{
			new Guid("a8b0dbe7-832b-4aad-804f-05e9e0228278"),
			"PSLS_FIELDNAME_LastModified"
		},
		{
			new Guid("759c6ad4-aaa3-4b50-9522-548229854cd8"),
			"PSLS_FIELDNAME_Owner"
		},
		{
			new Guid("f3974b58-a4a9-402b-b2bc-638344c3d4b7"),
			"PSLS_FIELDNAME_ProjectType"
		},
		{
			new Guid("ef396df9-d26a-4786-8b0d-1bd6e1ae54fa"),
			"PSLS_FIELDNAME_ProjectType"
		},
		{
			new Guid("99995479-ca5d-456f-a0d6-f13668b62dc9"),
			"PSLS_FIELDNAME_LastPublished"
		},
		{
			new Guid("0000862d-e039-45c9-a425-d700703be4fe"),
			"PSLS_FIELDNAME_ProjectTotalDocuments"
		},
		{
			new Guid("0000be25-90d6-4099-9c88-7a3e5cc39f5a"),
			"PSLS_FIELDNAME_ProjectActiveIssues"
		},
		{
			new Guid("0000f4e8-7ef8-4310-93c1-78d1db0dcb37"),
			"PSLS_FIELDNAME_ProjectActiveRisks"
		},
		{
			new Guid("0cbc1bd2-a4f6-4777-84a8-66f20cd4af19"),
			"PSLS_FIELDNAME_EnterpriseProjectID"
		},
		{
			ViewFieldUid.ResourcePlanExists,
			"PSLS_FIELDNAME_ResourcePlanExists"
		},
		{
			new Guid("0000bfd3-64ea-43cc-aa00-e1289615a7a1"),
			"PSLS_FIELDNAME_EnterpriseProjectTypeName"
		},
		{
			new Guid("0000574e-ce35-4550-a53e-ae3be7eb626c"),
			"PSLS_FIELDNAME_WorkflowStageName"
		},
		{
			new Guid("0000dd7f-e625-427f-ba00-8ba66a1f9def"),
			"PSLS_FIELDNAME_WorkflowPhaseName"
		},
		{
			new Guid("00009240-26fc-45b0-949c-7335393009c2"),
			"PSLS_FIELDNAME_OptimizerDecisionDate"
		},
		{
			new Guid("00007aec-d5d0-4c56-9fe7-83b0b5f5d4e7"),
			"PSLS_FIELDNAME_PlannerDecisionDate"
		},
		{
			new Guid("0000dde7-0f34-424f-b894-3280950dc834"),
			"PSLS_FIELDNAME_NewPlannedStartDate"
		},
		{
			new Guid("00004870-afa2-4dac-ae85-e8f26d4b2dad"),
			"PSLS_FIELDNAME_NewPlannedEndDate"
		},
		{
			new Guid("b7af60fb-592a-4656-a324-4beb4330f2a2"),
			"PSLS_FIELDNAME_WorkflowState"
		},
		{
			new Guid("820cfd83-1b1e-42f8-ae7a-52c2df6a350f"),
			"PSLS_FIELDNAME_OptimizerDecision"
		},
		{
			new Guid("7452115a-1cc8-480f-9a08-d3ec6f2f3623"),
			"PSLS_FIELDNAME_PlannerDecision"
		},
		{
			StaticViewFieldsData.FieldUID.WorkflowOwner,
			"PSLS_FIELDNAME_WorkflowOwner"
		},
		{
			StaticViewFieldsData.FieldUID.WorkflowInstanceUid,
			"PSLS_FIELDNAME_WorkflowInstanceUid"
		},
		{
			StaticViewFieldsData.FieldUID.WorkflowCreatedDate,
			"PSLS_FIELDNAME_WorkflowCreatedDate"
		},
		{
			StaticViewFieldsData.FieldUID.WorkflowError,
			"PSLS_FIELDNAME_WorkflowError"
		},
		{
			StaticViewFieldsData.FieldUID.WorkflowErrorResponseCode,
			"PSLS_FIELDNAME_WorkflowErrorResponseCode"
		},
		{
			StaticViewFieldsData.FieldUID.WorkflowSubmittedDate,
			"PSLS_FIELDNAME_WorkflowSubmittedDate"
		},
		{
			new Guid("43f76c58-8747-4ae0-9aa9-c7c841498e0b"),
			"PSLS_FIELDNAME_TaskDurationText"
		},
		{
			new Guid("8fb4cd8f-a62e-431e-8589-3b6f8362d95c"),
			"PSLS_FIELDNAME_TaskFinishText"
		},
		{
			new Guid("20382d7e-34b5-4184-b8fc-f8246cee9ae3"),
			"PSLS_FIELDNAME_TaskStartText"
		},
		{
			ViewFieldUid.TaskMode,
			"PSLS_FIELDNAME_TaskMode"
		},
		{
			new Guid("7f86124a-15d5-43bf-92d1-a2e145e84f77"),
			"PSLS_FIELDNAME_PctWorkComplete"
		},
		{
			new Guid("84f61cc8-19c2-4103-9c05-3d1b8ef599c8"),
			"PSLS_FIELDNAME_EffortDriven"
		},
		{
			new Guid("04c9f178-d0fe-4c09-bc37-d530d479d9a7"),
			"PSLS_FIELDNAME_ExternalTask"
		},
		{
			new Guid("39bbff4f-b576-4e78-a3f2-a1c03f9c9ac9"),
			"PSLS_FIELDNAME_Finish"
		},
		{
			new Guid("185d1f16-10ab-4fe0-a178-983f03f3bcdf"),
			"PSLS_FIELDNAME_FinishSlack"
		},
		{
			new Guid("bbd0d36a-70df-4677-bd4e-76649411afe4"),
			"PSLS_FIELDNAME_IgnoreResourceCalendar"
		},
		{
			new Guid("f6af1d83-5c57-486c-a04e-23700033e99d"),
			"PSLS_FIELDNAME_LevelAssignments"
		},
		{
			new Guid("3261b388-d411-4ec0-8da1-600815a76b6e"),
			"PSLS_FIELDNAME_LevelingCanSplit"
		},
		{
			ViewConstants.MyWorkDetailTaskTaskNameUID,
			"PSLS_FIELDNAME_TaskName"
		},
		{
			new Guid("30070f3a-63e8-4f42-b5b7-ba8bee8c2af9"),
			"PSLS_FIELDNAME_Notes"
		},
		{
			new Guid("34f8ea5e-292f-440d-9d12-604eed56d73b"),
			"PSLS_FIELDNAME_OutlineLevel"
		},
		{
			new Guid("aa1c92b5-f740-4ebe-8184-bc83c25d8f74"),
			"PSLS_FIELDNAME_RemainingWork"
		},
		{
			new Guid("3317c796-5fa1-4231-9212-a4c90a2ce05f"),
			"PSLS_FIELDNAME_Start"
		},
		{
			new Guid("5bf61826-3ffd-421d-bd54-015d269c21cd"),
			"PSLS_FIELDNAME_Summary"
		},
		{
			new Guid("06c2e94e-638d-4409-9ba8-1f268b0fccdc"),
			"PSLS_FIELDNAME_Type"
		},
		{
			new Guid("10344672-9c8f-4a86-8a14-f6bb130ecd5b"),
			"PSLS_FIELDNAME_Work"
		},
		{
			ViewFieldUid.TaskID,
			"PSLS_FIELDNAME_ID"
		},
		{
			ViewFieldUid.TaskUniqueID,
			"PSLS_FIELDNAME_UniqueID"
		},
		{
			ViewFieldUid.TaskProjectName,
			"PSLS_FIELDNAME_ProjectName"
		},
		{
			ViewFieldUid.ProjectIdentifier,
			"PSLS_FIELDNAME_ProjectIdentifier"
		},
		{
			ViewFieldUid.TaskComments,
			"PSLS_FIELDNAME_Comments"
		},
		{
			new Guid("191aa4b6-4aec-463e-86e9-09c8b14a6055"),
			"PSLS_FIELDNAME_ResourceName"
		},
		{
			new Guid("9df41f77-7cd2-4cea-b863-6017e61f79cc"),
			"PSLS_FIELDNAME_Project"
		},
		{
			ViewFieldUid.TaskAssignmentDelay,
			"PSLS_FIELDNAME_AssignmentDelay"
		},
		{
			ViewFieldUid.TaskComplete,
			"PSLS_FIELDNAME_PctComplete"
		},
		{
			new Guid("d03dac97-98dc-44e2-aa4a-0cc60c3ebce4"),
			"PSLS_FIELDNAME_ActualCost"
		},
		{
			ViewFieldUid.TaskActualDuration,
			"PSLS_FIELDNAME_ActualDuration"
		},
		{
			new Guid("624a33f8-214d-4d74-a629-35405ec04be5"),
			"PSLS_FIELDNAME_ActualFinish"
		},
		{
			new Guid("bf3c79ec-b083-4a69-8981-b9b9b797f030"),
			"PSLS_FIELDNAME_ActualOvertimeCost"
		},
		{
			new Guid("2ab534cb-1779-4cd1-9a93-910ef7641d7c"),
			"PSLS_FIELDNAME_ActualOvertimeWork"
		},
		{
			new Guid("cf63befc-d0e7-4e81-be98-d0ad0fa84b0e"),
			"PSLS_FIELDNAME_ActualStart"
		},
		{
			new Guid("1007ee0c-5fc8-4cff-9fb7-ead8e5511dc6"),
			"PSLS_FIELDNAME_ActualWork"
		},
		{
			ViewFieldUid.TaskACWP,
			"PSLS_FIELDNAME_ACWP"
		},
		{
			ViewFieldUid.TaskBCWP,
			"PSLS_FIELDNAME_BCWP"
		},
		{
			ViewFieldUid.TaskBCWS,
			"PSLS_FIELDNAME_BCWS"
		},
		{
			ViewFieldUid.TaskConstraintDate,
			"PSLS_FIELDNAME_ConstraintDate"
		},
		{
			ViewFieldUid.TaskConstraintType,
			"PSLS_FIELDNAME_ConstraintType"
		},
		{
			ViewFieldUid.TaskContact,
			"PSLS_FIELDNAME_Contact"
		},
		{
			new Guid("3732199b-9172-43a5-91b8-eafff9e28f88"),
			"PSLS_FIELDNAME_Cost"
		},
		{
			ViewFieldUid.TaskCostVariance,
			"PSLS_FIELDNAME_CostVariance"
		},
		{
			ViewFieldUid.TaskCreated,
			"PSLS_FIELDNAME_Created"
		},
		{
			ViewFieldUid.TaskCritical,
			"PSLS_FIELDNAME_Critical"
		},
		{
			ViewFieldUid.TaskCV,
			"PSLS_FIELDNAME_CV"
		},
		{
			ViewFieldUid.TaskDeadline,
			"PSLS_FIELDNAME_Deadline"
		},
		{
			ViewFieldUid.TaskDuration,
			"PSLS_FIELDNAME_Duration"
		},
		{
			ViewFieldUid.TaskDurationVariance,
			"PSLS_FIELDNAME_DurationVariance"
		},
		{
			ViewFieldUid.TaskEarlyFinish,
			"PSLS_FIELDNAME_EarlyFinish"
		},
		{
			ViewFieldUid.TaskEarlyStart,
			"PSLS_FIELDNAME_EarlyStart"
		},
		{
			new Guid("1d0f9b1c-1b80-4b5e-9ea0-599dbec566bf"),
			"PSLS_FIELDNAME_Estimated"
		},
		{
			ViewFieldUid.TaskFinishVariance,
			"PSLS_FIELDNAME_FinishVariance"
		},
		{
			ViewFieldUid.TaskFixedCost,
			"PSLS_FIELDNAME_FixedCost"
		},
		{
			ViewFieldUid.TaskFixedCostAccrual,
			"PSLS_FIELDNAME_FixedCostAccrual"
		},
		{
			ViewFieldUid.TaskFreeSlack,
			"PSLS_FIELDNAME_FreeSlack"
		},
		{
			ViewFieldUid.TaskHyperlink,
			"PSLS_FIELDNAME_Hyperlink"
		},
		{
			ViewFieldUid.TaskHyperlinkAddress,
			"PSLS_FIELDNAME_HyperlinkAddress"
		},
		{
			new Guid("f68e79fb-c128-4eac-80d0-75f769240362"),
			"PSLS_FIELDNAME_HyperlinkHref"
		},
		{
			ViewFieldUid.TaskLateFinish,
			"PSLS_FIELDNAME_LateFinish"
		},
		{
			ViewFieldUid.TaskLateStart,
			"PSLS_FIELDNAME_LateStart"
		},
		{
			ViewConstants.TaskLevelingDelay,
			"PSLS_FIELDNAME_LevelingDelay"
		},
		{
			new Guid("53a5d5a5-abfd-4565-bb73-e80279428065"),
			"PSLS_FIELDNAME_LinkedFields"
		},
		{
			ViewFieldUid.TaskMarked,
			"PSLS_FIELDNAME_Marked"
		},
		{
			ViewFieldUid.TaskMilestone,
			"PSLS_FIELDNAME_Milestone"
		},
		{
			ViewFieldUid.TaskOutlineNumber,
			"PSLS_FIELDNAME_OutlineNumber"
		},
		{
			ViewFieldUid.TaskOverallocated,
			"PSLS_FIELDNAME_Overallocated"
		},
		{
			new Guid("3c02607b-e0c9-43bd-bdc9-ccd90666c5db"),
			"PSLS_FIELDNAME_OvertimeCost"
		},
		{
			new Guid("94d6efdc-124e-4ea4-b6f0-bfb53d7d06ec"),
			"PSLS_FIELDNAME_OvertimeWork"
		},
		{
			ViewConstants.TaskPreleveledFinish,
			"PSLS_FIELDNAME_PreleveledFinish"
		},
		{
			ViewConstants.TaskPreleveledStart,
			"PSLS_FIELDNAME_PreleveledStart"
		},
		{
			ViewFieldUid.TaskPriority,
			"PSLS_FIELDNAME_Priority"
		},
		{
			ViewFieldUid.TaskRecurring,
			"PSLS_FIELDNAME_Recurring"
		},
		{
			new Guid("49e0abc9-15ab-4d5e-9061-8d2912ecce32"),
			"PSLS_FIELDNAME_RegularWork"
		},
		{
			ViewFieldUid.TaskRemainingCost,
			"PSLS_FIELDNAME_RemainingCost"
		},
		{
			ViewFieldUid.TaskRemainingDuration,
			"PSLS_FIELDNAME_RemainingDuration"
		},
		{
			new Guid("c2a68630-daab-487c-bb54-a3f4dc655ec2"),
			"PSLS_FIELDNAME_RemainingOvertimeCost"
		},
		{
			new Guid("d1cdd536-827a-4128-b807-4babc1eae276"),
			"PSLS_FIELDNAME_RemainingOvertimeWork"
		},
		{
			new Guid("629ec662-71ad-4d99-aeff-2000b8ef6f9d"),
			"PSLS_FIELDNAME_Resume"
		},
		{
			new Guid("a35e5e0a-3aaf-4cca-bf42-5b337a5e19d7"),
			"PSLS_FIELDNAME_Rollup"
		},
		{
			ViewFieldUid.TaskStartVariance,
			"PSLS_FIELDNAME_StartVariance"
		},
		{
			new Guid("143896c1-1b10-46a4-b43d-bd463af39924"),
			"PSLS_FIELDNAME_Stop"
		},
		{
			new Guid("f035fa92-861b-4ad0-addc-c030bcd62d9e"),
			"PSLS_FIELDNAME_SubprojectReadOnly"
		},
		{
			ViewFieldUid.TaskSV,
			"PSLS_FIELDNAME_SV"
		},
		{
			ViewFieldUid.TaskTotalSlack,
			"PSLS_FIELDNAME_TotalSlack"
		},
		{
			ViewFieldUid.TaskVAC,
			"PSLS_FIELDNAME_VAC"
		},
		{
			ViewFieldUid.TaskWBS,
			"PSLS_FIELDNAME_WBS"
		},
		{
			ViewFieldUid.TaskWorkVariance,
			"PSLS_FIELDNAME_WorkVariance"
		},
		{
			new Guid("c3162764-bea4-4b38-95ec-32b95f9e3c41"),
			"PSLS_FIELDNAME_PctWorkComplete"
		},
		{
			ViewFieldUid.TaskPhysicalPctComplete,
			"PSLS_FIELDNAME_PhysicalPctComplete"
		},
		{
			ViewFieldUid.TaskEarnedValueMethod,
			"PSLS_FIELDNAME_EarnedValueMethod"
		},
		{
			ViewFieldUid.TaskCPI,
			"PSLS_FIELDNAME_CPI"
		},
		{
			ViewFieldUid.TaskCVP,
			"PSLS_FIELDNAME_CVP"
		},
		{
			ViewFieldUid.TaskEAC,
			"PSLS_FIELDNAME_EAC"
		},
		{
			ViewFieldUid.TaskSPI,
			"PSLS_FIELDNAME_SPI"
		},
		{
			ViewFieldUid.TaskSVP,
			"PSLS_FIELDNAME_SVP"
		},
		{
			ViewFieldUid.TaskTCPI,
			"PSLS_FIELDNAME_TCPI"
		},
		{
			new Guid("f0726f87-f7ca-4d04-87a3-37bd73cca23b"),
			"PSLS_FIELDNAME_BudgetWork"
		},
		{
			new Guid("8a48e082-d0e2-42dd-ac3e-36dda5c28123"),
			"PSLS_FIELDNAME_BudgetCost"
		},
		{
			new Guid("3884bf85-09b5-4f6d-a5a2-466deea6cae8"),
			"PSLS_FIELDNAME_TaskIsActive"
		},
		{
			new Guid("632d05b6-dae9-4244-84b5-b4f34162f64a"),
			"PSLS_FIELDNAME_MinutesPerDay"
		},
		{
			ViewFieldUid.ProjectProjectName,
			"PSLS_FIELDNAME_Project"
		},
		{
			new Guid("77d718b8-a1f4-485b-8dec-1da2b01c99de"),
			"PSLS_FIELDNAME_Title"
		},
		{
			new Guid("2f270ac5-923f-4a80-b3a0-b227a185d2be"),
			"PSLS_FIELDNAME_Company"
		},
		{
			new Guid("d0af9962-9096-4e65-bd48-d37b7c87e4df"),
			"PSLS_FIELDNAME_Manager"
		},
		{
			new Guid("7e1ec99f-b0ff-4eed-b32e-b2a91006fcfd"),
			"PSLS_FIELDNAME_ProjectStart"
		},
		{
			new Guid("90d83649-9775-4926-b2a4-26d2fe0b44c0"),
			"PSLS_FIELDNAME_ProjectFinish"
		},
		{
			new Guid("91a25aa0-851b-4d9d-9b6b-ae21d3dc36e2"),
			"PSLS_FIELDNAME_CreationDate"
		},
		{
			new Guid("e2c3227f-fa5e-497e-b6d9-13e6a5173d47"),
			"PSLS_FIELDNAME_LastUpdate"
		},
		{
			new Guid("d87c7ee3-5ea6-4700-8e9d-bd9023caac22"),
			"PSLS_FIELDNAME_Subject"
		},
		{
			new Guid("044feb2a-181c-4a30-ae99-9df65e653d6c"),
			"PSLS_FIELDNAME_Author"
		},
		{
			new Guid("cc34f1bc-2d4e-4528-85cb-ce12f6ef74e6"),
			"PSLS_FIELDNAME_Keywords"
		},
		{
			new Guid("17de3c41-ab00-4a0b-af43-e4d421acd13e"),
			"PSLS_FIELDNAME_ProjectCalendar"
		},
		{
			new Guid("5f46adb9-9afe-4b5b-af67-781363f88112"),
			"PSLS_FIELDNAME_DefaultStartTime"
		},
		{
			new Guid("55c4009b-a03f-4b19-890e-d0ad2b6d020d"),
			"PSLS_FIELDNAME_MinutesPerWeek"
		},
		{
			new Guid("7c3469f2-9f04-4ce4-a8a0-77a676fec50b"),
			"PSLS_FIELDNAME_DefaultFinishTime"
		},
		{
			new Guid("cc163383-56fb-411b-bb39-e0486d17c834"),
			"PSLS_FIELDNAME_StatusDate"
		},
		{
			new Guid("53aa65e5-ff59-4ff8-94c9-0b4305c23b20"),
			"PSLS_FIELDNAME_Category"
		},
		{
			new Guid("d2145bab-f300-4ab8-8c2e-1bd0a0c021f5"),
			"PSLS_FIELDNAME_CurrentDate"
		},
		{
			new Guid("607a6b7a-469c-47b3-9f5e-ffccacaee988"),
			"PSLS_FIELDNAME_Revision"
		},
		{
			new Guid("05248230-68c2-4c81-8d7d-0edc4424157a"),
			"PSLS_FIELDNAME_ResourceCount"
		},
		{
			new Guid("639ec9ff-c514-4e18-bc05-a689cfd4d75f"),
			"PSLS_FIELDNAME_TaskCount"
		},
		{
			new Guid("b4d5dc02-f818-4084-bbf0-9e928e1f38f8"),
			"PSLS_FIELDNAME_Objects"
		},
		{
			new Guid("d6a1461a-6878-423b-945b-e52691eb1fff"),
			"PSLS_FIELDNAME_HideBar"
		},
		{
			new Guid("29358c48-c3fd-422f-b161-257948034ca3"),
			"PSLS_FIELDNAME_NegativeSlack"
		},
		{
			new Guid("9a7ecc7b-8ec4-467f-87fe-d64e8894efdb"),
			"PSLS_FIELDNAME_CompleteThrough"
		},
		{
			new Guid("2e4366b4-7fe5-4826-a4e3-a27e38dae63a"),
			"PSLS_FIELDNAME_Indicators"
		},
		{
			new Guid("5c88166e-3474-4a19-b471-2cc81e69bf40"),
			"PSLS_FIELDNAME_HyperlinkSubAddress"
		},
		{
			new Guid("e6105815-ea78-42a7-b5cd-cc4fc8526204"),
			"PSLS_FIELDNAME_Assignment"
		},
		{
			new Guid("1531acbf-a705-4a68-9613-8121ead9e0b4"),
			"PSLS_FIELDNAME_WorkContour"
		},
		{
			new Guid("29517436-0322-4915-9da7-03eb8f160695"),
			"PSLS_FIELDNAME_AssignmentUnits"
		},
		{
			new Guid("8b014bb8-1dc1-46ae-9ac8-82c7e370bcc1"),
			"PSLS_FIELDNAME_CostRateTable"
		},
		{
			new Guid("2f49c2ab-7965-4c06-81be-0c68c227e968"),
			"PSLS_FIELDNAME_SummaryProgress"
		},
		{
			new Guid("91d50a1f-1804-427d-acb6-b63f168adf79"),
			"PSLS_FIELDNAME_GroupBySummary"
		},
		{
			new Guid("9a6ed7b2-209d-4e59-b908-13b678c8d8d8"),
			"PSLS_FIELDNAME_ResourceType"
		},
		{
			new Guid("32e0c07d-6530-4cfb-a5ba-c1e0d2be352a"),
			"PSLS_FIELDNAME_BaselineFixedCost"
		},
		{
			new Guid("9cb48245-9da8-4bad-9f0d-ae6b3a7ed644"),
			"PSLS_FIELDNAME_Baseline1FixedCost"
		},
		{
			new Guid("708412d2-79de-4661-975a-96c66ac3d403"),
			"PSLS_FIELDNAME_Baseline2FixedCost"
		},
		{
			new Guid("9df05e03-6476-4c2a-a00c-01062821b9f4"),
			"PSLS_FIELDNAME_Baseline3FixedCost"
		},
		{
			new Guid("06b8ebed-27ff-4855-93c1-db08e7291f71"),
			"PSLS_FIELDNAME_Baseline4FixedCost"
		},
		{
			new Guid("21de7afb-8710-4a92-ae6a-1d8e66844ec5"),
			"PSLS_FIELDNAME_Baseline5FixedCost"
		},
		{
			new Guid("9ac9a110-e66d-4f0e-b369-66635116e247"),
			"PSLS_FIELDNAME_CV_"
		},
		{
			new Guid("f16170a4-e124-4793-87b4-9f76e11f677d"),
			"PSLS_FIELDNAME_SV_"
		},
		{
			new Guid("1a300fe7-f4ad-41ac-95f1-96fd7b58f73e"),
			"PSLS_FIELDNAME_Status"
		},
		{
			new Guid("1e835fdd-160a-4cc1-ac9d-a7954f15e0cc"),
			"PSLS_FIELDNAME_Baseline6FixedCost"
		},
		{
			new Guid("bb899984-5ae9-4a38-a123-5163fc643cf9"),
			"PSLS_FIELDNAME_Baseline7FixedCost"
		},
		{
			new Guid("0376f0ee-8fc2-4b96-ac03-e02e2b2e9b46"),
			"PSLS_FIELDNAME_Baseline8FixedCost"
		},
		{
			new Guid("fd9d2d63-e4f6-40a1-88ee-058935589901"),
			"PSLS_FIELDNAME_Baseline9FixedCost"
		},
		{
			new Guid("42955384-81f3-4c79-98ea-7ce9bbdd8569"),
			"PSLS_FIELDNAME_Baseline10FixedCost"
		},
		{
			new Guid("c46440b8-e5ed-41b3-8d7e-37d80c3b909d"),
			"PSLS_FIELDNAME_Request_Demand"
		},
		{
			new Guid("bdd4c8db-8d18-4153-8bdc-baf43bb45fab"),
			"PSLS_FIELDNAME_StatusIndicator"
		},
		{
			ViewConstants.BookingType,
			"PSLS_FIELDNAME_BookingType"
		},
		{
			new Guid("a04d5071-301c-4e05-b0a8-402bb29fbee9"),
			"PSLS_FIELDNAME_ActualWorkProtected"
		},
		{
			new Guid("a1de445c-d7c2-45ea-aa2a-959b0ab20153"),
			"PSLS_FIELDNAME_ActualOvertimeWorkProtected"
		},
		{
			new Guid("e929e246-04cf-4d64-be60-c807347922ad"),
			"PSLS_FIELDNAME_GUID"
		},
		{
			new Guid("38587202-4484-4e07-b162-579ab946752a"),
			"PSLS_FIELDNAME_TaskCalendarGUID"
		},
		{
			new Guid("7ff813db-c04c-4de9-8dbc-69850ba69b09"),
			"PSLS_FIELDNAME_DeliverableGUID"
		},
		{
			new Guid("f391f243-ce67-430a-888e-218c76562efe"),
			"PSLS_FIELDNAME_Locked"
		},
		{
			new Guid("891b5cb2-dedd-40bc-808b-6f202c8027b9"),
			"PSLS_FIELDNAME_DeliverableType"
		},
		{
			new Guid("9071ff1d-e157-40f3-bd9e-c10a47343ff7"),
			"PSLS_FIELDNAME_Publish"
		},
		{
			new Guid("e671638a-8964-45df-9b98-414857c034ee"),
			"PSLS_FIELDNAME_TimesheetLine_StatusManager"
		},
		{
			new Guid("9171495e-b05b-47cc-b60d-f764c1d92d59"),
			"PSLS_FIELDNAME_ErrorMessage"
		},
		{
			new Guid("eacd6d12-ef5a-4e2a-8ea6-b690f810bfa0"),
			"PSLS_FIELDNAME_AssignmentOwnerName"
		},
		{
			new Guid("40001f59-3a6c-44a3-a83b-b8c61af28ef9"),
			"PSLS_FIELDNAME_BaselineFixedCostAccrual"
		},
		{
			new Guid("75caec39-83a6-4442-adf9-41e49323f28b"),
			"PSLS_FIELDNAME_Baseline1FixedCostAccrual"
		},
		{
			new Guid("a24c3531-5846-478f-8b7f-3ccfba84908a"),
			"PSLS_FIELDNAME_Baseline2FixedCostAccrual"
		},
		{
			new Guid("b32ad856-81d7-48b3-93fe-dc9375510157"),
			"PSLS_FIELDNAME_Baseline3FixedCostAccrual"
		},
		{
			new Guid("07abc772-a64c-4392-9e5b-3f83d33e6ba4"),
			"PSLS_FIELDNAME_Baseline4FixedCostAccrual"
		},
		{
			new Guid("14d8b127-ea25-44f1-a54a-0a58b29c2791"),
			"PSLS_FIELDNAME_Baseline5FixedCostAccrual"
		},
		{
			new Guid("039c9a0e-8d8a-4792-a976-0a505d745ecb"),
			"PSLS_FIELDNAME_Baseline6FixedCostAccrual"
		},
		{
			new Guid("52e67fd5-8a6f-4a58-8e9a-d55229ada9b0"),
			"PSLS_FIELDNAME_Baseline7FixedCostAccrual"
		},
		{
			new Guid("74c6f861-3bb3-4861-bca2-690a1925b169"),
			"PSLS_FIELDNAME_Baseline8FixedCostAccrual"
		},
		{
			new Guid("6f8fd4ed-f43d-412c-81d1-cf0b7dd7d011"),
			"PSLS_FIELDNAME_Baseline9FixedCostAccrual"
		},
		{
			new Guid("80f7b82d-a722-43b6-afd8-b4ef90f6b2cf"),
			"PSLS_FIELDNAME_Baseline10FixedCostAccrual"
		},
		{
			new Guid("9525369d-90dc-4e32-a136-c9a31234b938"),
			"PSLS_FIELDNAME_Placeholder"
		},
		{
			new Guid("b764f7a3-57cc-46b5-8050-41e73801669b"),
			"PSLS_FIELDNAME_Warning"
		},
		{
			new Guid("39947ace-f91e-47b6-98de-8b0c0700a132"),
			"PSLS_FIELDNAME_AvailableFrom"
		},
		{
			new Guid("54df41b4-951a-49a0-9148-2b4404fc3290"),
			"PSLS_FIELDNAME_AvailableTo"
		},
		{
			new Guid("8d9db092-62c4-4662-adea-6728c060d35d"),
			"PSLS_FIELDNAME_Indicators"
		},
		{
			new Guid("06e13cac-957a-4377-aca8-a4085228ca27"),
			"PSLS_FIELDNAME_HyperlinkSubAddress"
		},
		{
			new Guid("45b94ac3-823f-4d2f-a1ce-7a391c54c38e"),
			"PSLS_FIELDNAME_Assignment"
		},
		{
			new Guid("39928ec9-3047-432b-a2e4-94540a6255c9"),
			"PSLS_FIELDNAME_TaskSummaryName"
		},
		{
			new Guid("5026b08e-1d9d-4a92-ab7b-5e4a2432512a"),
			"PSLS_FIELDNAME_WorkContour"
		},
		{
			new Guid("45adce5e-6cca-496d-aea9-5f30344e6ac4"),
			"PSLS_FIELDNAME_AssignmentDelay"
		},
		{
			new Guid("68a23edd-385c-4522-bfd5-250151560099"),
			"PSLS_FIELDNAME_AssignmentUnits"
		},
		{
			new Guid("3ce43124-3c10-4496-b9db-e7bf7f27c7b9"),
			"PSLS_FIELDNAME_BaselineStart"
		},
		{
			new Guid("18d14de6-6eeb-4d4c-9927-27914ef76361"),
			"PSLS_FIELDNAME_BaselineFinish"
		},
		{
			new Guid("317bbd49-2162-4e64-bbe7-489391f814f0"),
			"PSLS_FIELDNAME_LevelingDelay"
		},
		{
			new Guid("4f39e9a0-73ac-4236-9249-1558a3e9faa4"),
			"PSLS_FIELDNAME_CostRateTable"
		},
		{
			new Guid("026e4fa9-e9ea-4057-87cd-caf800ad6465"),
			"PSLS_FIELDNAME_ActualStart"
		},
		{
			new Guid("5fa90eda-c0f6-411f-b69d-2e5544e38d2d"),
			"PSLS_FIELDNAME_ActualFinish"
		},
		{
			new Guid("58812ccf-2e16-4143-86eb-6e930e8fad7d"),
			"PSLS_FIELDNAME_Workgroup"
		},
		{
			new Guid("3bbf76a7-2f6d-47b9-a3ef-d2a39c629be3"),
			"PSLS_FIELDNAME_GroupBySummary"
		},
		{
			new Guid("feff035d-3634-4fa8-b493-49992613eee0"),
			"PSLS_FIELDNAME_WBS"
		},
		{
			new Guid("c2b352f0-af00-4809-8c8f-f99dd6e3a5e3"),
			"PSLS_FIELDNAME_Baseline1Start"
		},
		{
			new Guid("53df1de2-1e35-4ea9-8be6-a31779577ce6"),
			"PSLS_FIELDNAME_Baseline1Finish"
		},
		{
			new Guid("4f0d924c-4180-42f3-b82c-4e98664f1d0e"),
			"PSLS_FIELDNAME_Baseline2Start"
		},
		{
			new Guid("cd66f9fd-b1fa-4212-9eab-ecf52422c5d0"),
			"PSLS_FIELDNAME_Baseline2Finish"
		},
		{
			new Guid("f5d8559a-8644-4e0c-ac7c-f56d03c6df10"),
			"PSLS_FIELDNAME_Baseline3Start"
		},
		{
			new Guid("a332fdc0-f4ad-47e9-95ab-0ac2c1e9a940"),
			"PSLS_FIELDNAME_Baseline3Finish"
		},
		{
			new Guid("0b474322-ea4c-4dcf-b359-965d2914ce80"),
			"PSLS_FIELDNAME_Baseline4Start"
		},
		{
			new Guid("530a13a7-b623-4321-a1d8-6b71b1ca0ebf"),
			"PSLS_FIELDNAME_Baseline4Finish"
		},
		{
			new Guid("36b48e91-a03f-49a0-a1ca-65121ca9d5db"),
			"PSLS_FIELDNAME_Baseline5Start"
		},
		{
			new Guid("a2ddb095-8fd7-438f-b948-065f1b8ae4c0"),
			"PSLS_FIELDNAME_Baseline5Finish"
		},
		{
			new Guid("5da2ed00-a36c-43cd-92fb-1b9cea9fe888"),
			"PSLS_FIELDNAME_Baseline6Start"
		},
		{
			new Guid("9ec0d1d5-dcec-4df6-9d3d-5853f297229d"),
			"PSLS_FIELDNAME_Baseline6Finish"
		},
		{
			new Guid("b4baa1ee-b5cd-4587-aa3f-fb7567b802d5"),
			"PSLS_FIELDNAME_Baseline7Start"
		},
		{
			new Guid("9ef3fa1a-c52f-4efc-9420-6979ed05c898"),
			"PSLS_FIELDNAME_Baseline7Finish"
		},
		{
			new Guid("b3d17240-61ff-4fec-9514-d07d315d25f8"),
			"PSLS_FIELDNAME_Baseline8Start"
		},
		{
			new Guid("3edc377e-3912-4c31-af81-c7658e94dcda"),
			"PSLS_FIELDNAME_Baseline8Finish"
		},
		{
			new Guid("1de0b048-fa4a-4b00-861f-ecfdab9f5f0f"),
			"PSLS_FIELDNAME_Baseline9Start"
		},
		{
			new Guid("640a1c86-eeb2-420e-8518-87161da96f77"),
			"PSLS_FIELDNAME_Baseline9Finish"
		},
		{
			new Guid("fc0a33ba-9b9f-4aaf-b92b-28a70338c120"),
			"PSLS_FIELDNAME_Baseline10Start"
		},
		{
			new Guid("4033c61c-64d1-48f3-b6c7-48efab509768"),
			"PSLS_FIELDNAME_Baseline10Finish"
		},
		{
			new Guid("a19a5db8-2794-46cc-b32e-e8942e8b6719"),
			"PSLS_FIELDNAME_TaskOutlineNumber"
		},
		{
			new Guid("321982a6-73e6-4edd-91b4-efbaf0d62eb6"),
			"PSLS_FIELDNAME_EnterpriseBaseCalendar"
		},
		{
			new Guid("eddcccd7-7107-402c-afb1-22a1b6281504"),
			"PSLS_FIELDNAME_Request_Demand"
		},
		{
			new Guid("0d0b7578-f1ab-402a-a37b-ba7eb117f28f"),
			"PSLS_FIELDNAME_Enterprise"
		},
		{
			new Guid("a0eb793f-defc-499e-a1e2-0afce57e7c5a"),
			"PSLS_FIELDNAME_EnterpriseTeamMember"
		},
		{
			new Guid("2463ed95-fc8e-470f-9f6c-4f0f84b2fab5"),
			"PSLS_FIELDNAME_Inactive"
		},
		{
			new Guid("301b9ebd-907f-44e0-b86c-4e0e8aa3e460"),
			"PSLS_FIELDNAME_Created"
		},
		{
			new Guid("0d9eb0ef-f99a-4f74-8d2e-f4da62fc83a8"),
			"PSLS_FIELDNAME_GUID"
		},
		{
			new Guid("587c427a-5371-434c-a10c-f9f88241918c"),
			"PSLS_FIELDNAME_CalendarGUID"
		},
		{
			new Guid("a4650ae2-1684-4e29-bd93-79b50cf2d6d5"),
			"PSLS_FIELDNAME_Summary"
		},
		{
			new Guid("194bf603-b959-4d28-8fa5-9d4371a9cd3d"),
			"PSLS_FIELDNAME_ErrorMessage"
		},
		{
			new Guid("bde8d251-1e67-469f-bd44-54e0c4d5edb8"),
			"PSLS_FIELDNAME_Import"
		},
		{
			new Guid("c1f35a05-5805-4d4c-8b4f-00f5b0221d07"),
			"PSLS_FIELDNAME_AssignmentOwnerName"
		},
		{
			new Guid("49aa3242-7e09-4dd7-87ed-9d7967b4f797"),
			"PSLS_FIELDNAME_CommitmentStart"
		},
		{
			new Guid("70541b58-8864-4e9a-981f-e582de691add"),
			"PSLS_FIELDNAME_CommitmentFinish"
		},
		{
			ViewFieldUid.TaskCommitmentType,
			"PSLS_FIELDNAME_CommitmentType"
		},
		{
			new Guid("4f65f8f7-f58d-4270-805d-ff76d339693a"),
			"PSLS_FIELDNAME_CommitmentName"
		},
		{
			ViewFieldUid.TaskCommitmentGuid,
			"PSLS_FIELDNAME_CommitmentGUID"
		},
		{
			new Guid("9efed604-139f-4282-9fd6-2ea99f2454ad"),
			"PSLS_FIELDNAME_ResourceInitials"
		},
		{
			new Guid("bbbc1863-6ac3-461f-9c2b-48eb9626d09e"),
			"PSLS_FIELDNAME_Confirmed"
		},
		{
			ViewConstants.TaskScheduleStart,
			"PSLS_FIELDNAME_ScheduledStart"
		},
		{
			ViewConstants.TaskScheduleFinish,
			"PSLS_FIELDNAME_ScheduledFinish"
		},
		{
			ViewConstants.TaskScheduleDuration,
			"PSLS_FIELDNAME_ScheduledDuration"
		},
		{
			ViewFieldUid.TaskText1,
			"PSLS_FIELDNAME_Text1"
		},
		{
			ViewFieldUid.TaskStart1,
			"PSLS_FIELDNAME_Start1"
		},
		{
			ViewFieldUid.TaskFinish1,
			"PSLS_FIELDNAME_Finish1"
		},
		{
			ViewFieldUid.TaskText2,
			"PSLS_FIELDNAME_Text2"
		},
		{
			ViewFieldUid.TaskStart2,
			"PSLS_FIELDNAME_Start2"
		},
		{
			ViewFieldUid.TaskFinish2,
			"PSLS_FIELDNAME_Finish2"
		},
		{
			ViewFieldUid.TaskText3,
			"PSLS_FIELDNAME_Text3"
		},
		{
			ViewFieldUid.TaskStart3,
			"PSLS_FIELDNAME_Start3"
		},
		{
			ViewFieldUid.TaskFinish3,
			"PSLS_FIELDNAME_Finish3"
		},
		{
			ViewFieldUid.TaskText4,
			"PSLS_FIELDNAME_Text4"
		},
		{
			ViewFieldUid.TaskStart4,
			"PSLS_FIELDNAME_Start4"
		},
		{
			ViewFieldUid.TaskFinish4,
			"PSLS_FIELDNAME_Finish4"
		},
		{
			ViewFieldUid.TaskText5,
			"PSLS_FIELDNAME_Text5"
		},
		{
			ViewFieldUid.TaskStart5,
			"PSLS_FIELDNAME_Start5"
		},
		{
			ViewFieldUid.TaskFinish5,
			"PSLS_FIELDNAME_Finish5"
		},
		{
			ViewFieldUid.TaskText6,
			"PSLS_FIELDNAME_Text6"
		},
		{
			ViewFieldUid.TaskText7,
			"PSLS_FIELDNAME_Text7"
		},
		{
			ViewFieldUid.TaskText8,
			"PSLS_FIELDNAME_Text8"
		},
		{
			ViewFieldUid.TaskText9,
			"PSLS_FIELDNAME_Text9"
		},
		{
			ViewFieldUid.TaskText10,
			"PSLS_FIELDNAME_Text10"
		},
		{
			ViewFieldUid.TaskFlag1,
			"PSLS_FIELDNAME_Flag1"
		},
		{
			ViewFieldUid.TaskFlag2,
			"PSLS_FIELDNAME_Flag2"
		},
		{
			ViewFieldUid.TaskFlag3,
			"PSLS_FIELDNAME_Flag3"
		},
		{
			ViewFieldUid.TaskFlag4,
			"PSLS_FIELDNAME_Flag4"
		},
		{
			ViewFieldUid.TaskFlag5,
			"PSLS_FIELDNAME_Flag5"
		},
		{
			ViewFieldUid.TaskFlag6,
			"PSLS_FIELDNAME_Flag6"
		},
		{
			ViewFieldUid.TaskFlag7,
			"PSLS_FIELDNAME_Flag7"
		},
		{
			ViewFieldUid.TaskFlag8,
			"PSLS_FIELDNAME_Flag8"
		},
		{
			ViewFieldUid.TaskFlag9,
			"PSLS_FIELDNAME_Flag9"
		},
		{
			ViewFieldUid.TaskFlag10,
			"PSLS_FIELDNAME_Flag10"
		},
		{
			ViewFieldUid.TaskNumber1,
			"PSLS_FIELDNAME_Number1"
		},
		{
			ViewFieldUid.TaskNumber2,
			"PSLS_FIELDNAME_Number2"
		},
		{
			ViewFieldUid.TaskNumber3,
			"PSLS_FIELDNAME_Number3"
		},
		{
			ViewFieldUid.TaskNumber4,
			"PSLS_FIELDNAME_Number4"
		},
		{
			ViewFieldUid.TaskNumber5,
			"PSLS_FIELDNAME_Number5"
		},
		{
			ViewFieldUid.TaskDuration1,
			"PSLS_FIELDNAME_Duration1"
		},
		{
			ViewFieldUid.TaskDuration2,
			"PSLS_FIELDNAME_Duration2"
		},
		{
			ViewFieldUid.TaskDuration3,
			"PSLS_FIELDNAME_Duration3"
		},
		{
			ViewFieldUid.TaskCost1,
			"PSLS_FIELDNAME_Cost1"
		},
		{
			ViewFieldUid.TaskCost2,
			"PSLS_FIELDNAME_Cost2"
		},
		{
			ViewFieldUid.TaskCost3,
			"PSLS_FIELDNAME_Cost3"
		},
		{
			ViewFieldUid.TaskCost4,
			"PSLS_FIELDNAME_Cost4"
		},
		{
			ViewFieldUid.TaskCost5,
			"PSLS_FIELDNAME_Cost5"
		},
		{
			ViewFieldUid.TaskCost6,
			"PSLS_FIELDNAME_Cost6"
		},
		{
			ViewFieldUid.TaskCost7,
			"PSLS_FIELDNAME_Cost7"
		},
		{
			ViewFieldUid.TaskCost8,
			"PSLS_FIELDNAME_Cost8"
		},
		{
			ViewFieldUid.TaskCost9,
			"PSLS_FIELDNAME_Cost9"
		},
		{
			ViewFieldUid.TaskCost10,
			"PSLS_FIELDNAME_Cost10"
		},
		{
			ViewFieldUid.TaskDate1,
			"PSLS_FIELDNAME_Date1"
		},
		{
			ViewFieldUid.TaskDate2,
			"PSLS_FIELDNAME_Date2"
		},
		{
			ViewFieldUid.TaskDate3,
			"PSLS_FIELDNAME_Date3"
		},
		{
			ViewFieldUid.TaskDate4,
			"PSLS_FIELDNAME_Date4"
		},
		{
			ViewFieldUid.TaskDate5,
			"PSLS_FIELDNAME_Date5"
		},
		{
			ViewFieldUid.TaskDate6,
			"PSLS_FIELDNAME_Date6"
		},
		{
			ViewFieldUid.TaskDate7,
			"PSLS_FIELDNAME_Date7"
		},
		{
			ViewFieldUid.TaskDate8,
			"PSLS_FIELDNAME_Date8"
		},
		{
			ViewFieldUid.TaskDate9,
			"PSLS_FIELDNAME_Date9"
		},
		{
			ViewFieldUid.TaskDate10,
			"PSLS_FIELDNAME_Date10"
		},
		{
			ViewFieldUid.TaskDuration4,
			"PSLS_FIELDNAME_Duration4"
		},
		{
			ViewFieldUid.TaskDuration5,
			"PSLS_FIELDNAME_Duration5"
		},
		{
			ViewFieldUid.TaskDuration6,
			"PSLS_FIELDNAME_Duration6"
		},
		{
			ViewFieldUid.TaskDuration7,
			"PSLS_FIELDNAME_Duration7"
		},
		{
			ViewFieldUid.TaskDuration8,
			"PSLS_FIELDNAME_Duration8"
		},
		{
			ViewFieldUid.TaskDuration9,
			"PSLS_FIELDNAME_Duration9"
		},
		{
			ViewFieldUid.TaskDuration10,
			"PSLS_FIELDNAME_Duration10"
		},
		{
			ViewFieldUid.TaskStart6,
			"PSLS_FIELDNAME_Start6"
		},
		{
			ViewFieldUid.TaskFinish6,
			"PSLS_FIELDNAME_Finish6"
		},
		{
			ViewFieldUid.TaskStart7,
			"PSLS_FIELDNAME_Start7"
		},
		{
			ViewFieldUid.TaskFinish7,
			"PSLS_FIELDNAME_Finish7"
		},
		{
			ViewFieldUid.TaskStart8,
			"PSLS_FIELDNAME_Start8"
		},
		{
			ViewFieldUid.TaskFinish8,
			"PSLS_FIELDNAME_Finish8"
		},
		{
			ViewFieldUid.TaskStart9,
			"PSLS_FIELDNAME_Start9"
		},
		{
			ViewFieldUid.TaskFinish9,
			"PSLS_FIELDNAME_Finish9"
		},
		{
			ViewFieldUid.TaskStart10,
			"PSLS_FIELDNAME_Start10"
		},
		{
			ViewFieldUid.TaskFinish10,
			"PSLS_FIELDNAME_Finish10"
		},
		{
			ViewFieldUid.TaskFlag11,
			"PSLS_FIELDNAME_Flag11"
		},
		{
			ViewFieldUid.TaskFlag12,
			"PSLS_FIELDNAME_Flag12"
		},
		{
			ViewFieldUid.TaskFlag13,
			"PSLS_FIELDNAME_Flag13"
		},
		{
			ViewFieldUid.TaskFlag14,
			"PSLS_FIELDNAME_Flag14"
		},
		{
			ViewFieldUid.TaskFlag15,
			"PSLS_FIELDNAME_Flag15"
		},
		{
			ViewFieldUid.TaskFlag16,
			"PSLS_FIELDNAME_Flag16"
		},
		{
			ViewFieldUid.TaskFlag17,
			"PSLS_FIELDNAME_Flag17"
		},
		{
			ViewFieldUid.TaskFlag18,
			"PSLS_FIELDNAME_Flag18"
		},
		{
			ViewFieldUid.TaskFlag19,
			"PSLS_FIELDNAME_Flag19"
		},
		{
			ViewFieldUid.TaskFlag20,
			"PSLS_FIELDNAME_Flag20"
		},
		{
			ViewFieldUid.TaskNumber6,
			"PSLS_FIELDNAME_Number6"
		},
		{
			ViewFieldUid.TaskNumber7,
			"PSLS_FIELDNAME_Number7"
		},
		{
			ViewFieldUid.TaskNumber8,
			"PSLS_FIELDNAME_Number8"
		},
		{
			ViewFieldUid.TaskNumber9,
			"PSLS_FIELDNAME_Number9"
		},
		{
			ViewFieldUid.TaskNumber10,
			"PSLS_FIELDNAME_Number10"
		},
		{
			ViewFieldUid.TaskNumber11,
			"PSLS_FIELDNAME_Number11"
		},
		{
			ViewFieldUid.TaskNumber12,
			"PSLS_FIELDNAME_Number12"
		},
		{
			ViewFieldUid.TaskNumber13,
			"PSLS_FIELDNAME_Number13"
		},
		{
			ViewFieldUid.TaskNumber14,
			"PSLS_FIELDNAME_Number14"
		},
		{
			ViewFieldUid.TaskNumber15,
			"PSLS_FIELDNAME_Number15"
		},
		{
			ViewFieldUid.TaskNumber16,
			"PSLS_FIELDNAME_Number16"
		},
		{
			ViewFieldUid.TaskNumber17,
			"PSLS_FIELDNAME_Number17"
		},
		{
			ViewFieldUid.TaskNumber18,
			"PSLS_FIELDNAME_Number18"
		},
		{
			ViewFieldUid.TaskNumber19,
			"PSLS_FIELDNAME_Number19"
		},
		{
			ViewFieldUid.TaskNumber20,
			"PSLS_FIELDNAME_Number20"
		},
		{
			ViewFieldUid.TaskText11,
			"PSLS_FIELDNAME_Text11"
		},
		{
			ViewFieldUid.TaskText12,
			"PSLS_FIELDNAME_Text12"
		},
		{
			ViewFieldUid.TaskText13,
			"PSLS_FIELDNAME_Text13"
		},
		{
			ViewFieldUid.TaskText14,
			"PSLS_FIELDNAME_Text14"
		},
		{
			ViewFieldUid.TaskText15,
			"PSLS_FIELDNAME_Text15"
		},
		{
			ViewFieldUid.TaskText16,
			"PSLS_FIELDNAME_Text16"
		},
		{
			ViewFieldUid.TaskText17,
			"PSLS_FIELDNAME_Text17"
		},
		{
			ViewFieldUid.TaskText18,
			"PSLS_FIELDNAME_Text18"
		},
		{
			ViewFieldUid.TaskText19,
			"PSLS_FIELDNAME_Text19"
		},
		{
			ViewFieldUid.TaskText20,
			"PSLS_FIELDNAME_Text20"
		},
		{
			ViewFieldUid.TaskText21,
			"PSLS_FIELDNAME_Text21"
		},
		{
			ViewFieldUid.TaskText22,
			"PSLS_FIELDNAME_Text22"
		},
		{
			ViewFieldUid.TaskText23,
			"PSLS_FIELDNAME_Text23"
		},
		{
			ViewFieldUid.TaskText24,
			"PSLS_FIELDNAME_Text24"
		},
		{
			ViewFieldUid.TaskText25,
			"PSLS_FIELDNAME_Text25"
		},
		{
			ViewFieldUid.TaskText26,
			"PSLS_FIELDNAME_Text26"
		},
		{
			ViewFieldUid.TaskText27,
			"PSLS_FIELDNAME_Text27"
		},
		{
			ViewFieldUid.TaskText28,
			"PSLS_FIELDNAME_Text28"
		},
		{
			ViewFieldUid.TaskText29,
			"PSLS_FIELDNAME_Text29"
		},
		{
			ViewFieldUid.TaskText30,
			"PSLS_FIELDNAME_Text30"
		},
		{
			new Guid("000039b7-8bbe-4ceb-82c4-fa8c0b4001a0"),
			"PSLS_FIELDNAME_OutlineCode1"
		},
		{
			new Guid("000039b7-8bbe-4ceb-82c4-fa8c0b4001a2"),
			"PSLS_FIELDNAME_OutlineCode2"
		},
		{
			new Guid("000039b7-8bbe-4ceb-82c4-fa8c0b4001a4"),
			"PSLS_FIELDNAME_OutlineCode3"
		},
		{
			new Guid("000039b7-8bbe-4ceb-82c4-fa8c0b4001a6"),
			"PSLS_FIELDNAME_OutlineCode4"
		},
		{
			new Guid("000039b7-8bbe-4ceb-82c4-fa8c0b4001a8"),
			"PSLS_FIELDNAME_OutlineCode5"
		},
		{
			new Guid("000039b7-8bbe-4ceb-82c4-fa8c0b4001aa"),
			"PSLS_FIELDNAME_OutlineCode6"
		},
		{
			new Guid("000039b7-8bbe-4ceb-82c4-fa8c0b4001ac"),
			"PSLS_FIELDNAME_OutlineCode7"
		},
		{
			new Guid("000039b7-8bbe-4ceb-82c4-fa8c0b4001ae"),
			"PSLS_FIELDNAME_OutlineCode8"
		},
		{
			new Guid("000039b7-8bbe-4ceb-82c4-fa8c0b4001b0"),
			"PSLS_FIELDNAME_OutlineCode9"
		},
		{
			new Guid("000039b7-8bbe-4ceb-82c4-fa8c0b4001b2"),
			"PSLS_FIELDNAME_OutlineCode10"
		},
		{
			new Guid("000039b7-8bbe-4ceb-82c4-fa8c0c400008"),
			"PSLS_FIELDNAME_Text1"
		},
		{
			new Guid("000039b7-8bbe-4ceb-82c4-fa8c0c400009"),
			"PSLS_FIELDNAME_Text2"
		},
		{
			new Guid("000039b7-8bbe-4ceb-82c4-fa8c0c40001e"),
			"PSLS_FIELDNAME_Text3"
		},
		{
			new Guid("000039b7-8bbe-4ceb-82c4-fa8c0c40001f"),
			"PSLS_FIELDNAME_Text4"
		},
		{
			new Guid("000039b7-8bbe-4ceb-82c4-fa8c0c400020"),
			"PSLS_FIELDNAME_Text5"
		},
		{
			new Guid("000039b7-8bbe-4ceb-82c4-fa8c0c400061"),
			"PSLS_FIELDNAME_Text6"
		},
		{
			new Guid("000039b7-8bbe-4ceb-82c4-fa8c0c400062"),
			"PSLS_FIELDNAME_Text7"
		},
		{
			new Guid("000039b7-8bbe-4ceb-82c4-fa8c0c400063"),
			"PSLS_FIELDNAME_Text8"
		},
		{
			new Guid("000039b7-8bbe-4ceb-82c4-fa8c0c400064"),
			"PSLS_FIELDNAME_Text9"
		},
		{
			new Guid("000039b7-8bbe-4ceb-82c4-fa8c0c400065"),
			"PSLS_FIELDNAME_Text10"
		},
		{
			new Guid("000039b7-8bbe-4ceb-82c4-fa8c0c400066"),
			"PSLS_FIELDNAME_Start1"
		},
		{
			new Guid("000039b7-8bbe-4ceb-82c4-fa8c0c400067"),
			"PSLS_FIELDNAME_Start2"
		},
		{
			new Guid("000039b7-8bbe-4ceb-82c4-fa8c0c400068"),
			"PSLS_FIELDNAME_Start3"
		},
		{
			new Guid("000039b7-8bbe-4ceb-82c4-fa8c0c400069"),
			"PSLS_FIELDNAME_Start4"
		},
		{
			new Guid("000039b7-8bbe-4ceb-82c4-fa8c0c40006a"),
			"PSLS_FIELDNAME_Start5"
		},
		{
			new Guid("000039b7-8bbe-4ceb-82c4-fa8c0c40006b"),
			"PSLS_FIELDNAME_Finish1"
		},
		{
			new Guid("000039b7-8bbe-4ceb-82c4-fa8c0c40006c"),
			"PSLS_FIELDNAME_Finish2"
		},
		{
			new Guid("000039b7-8bbe-4ceb-82c4-fa8c0c40006d"),
			"PSLS_FIELDNAME_Finish3"
		},
		{
			new Guid("000039b7-8bbe-4ceb-82c4-fa8c0c40006e"),
			"PSLS_FIELDNAME_Finish4"
		},
		{
			new Guid("000039b7-8bbe-4ceb-82c4-fa8c0c40006f"),
			"PSLS_FIELDNAME_Finish5"
		},
		{
			new Guid("000039b7-8bbe-4ceb-82c4-fa8c0c400070"),
			"PSLS_FIELDNAME_Number1"
		},
		{
			new Guid("000039b7-8bbe-4ceb-82c4-fa8c0c400071"),
			"PSLS_FIELDNAME_Number2"
		},
		{
			new Guid("000039b7-8bbe-4ceb-82c4-fa8c0c400072"),
			"PSLS_FIELDNAME_Number3"
		},
		{
			new Guid("000039b7-8bbe-4ceb-82c4-fa8c0c400073"),
			"PSLS_FIELDNAME_Number4"
		},
		{
			new Guid("000039b7-8bbe-4ceb-82c4-fa8c0c400074"),
			"PSLS_FIELDNAME_Number5"
		},
		{
			new Guid("000039b7-8bbe-4ceb-82c4-fa8c0c400075"),
			"PSLS_FIELDNAME_Duration1"
		},
		{
			new Guid("000039b7-8bbe-4ceb-82c4-fa8c0c400076"),
			"PSLS_FIELDNAME_Duration2"
		},
		{
			new Guid("000039b7-8bbe-4ceb-82c4-fa8c0c400077"),
			"PSLS_FIELDNAME_Duration3"
		},
		{
			new Guid("000039b7-8bbe-4ceb-82c4-fa8c0c40007b"),
			"PSLS_FIELDNAME_Cost1"
		},
		{
			new Guid("000039b7-8bbe-4ceb-82c4-fa8c0c40007c"),
			"PSLS_FIELDNAME_Cost2"
		},
		{
			new Guid("000039b7-8bbe-4ceb-82c4-fa8c0c40007d"),
			"PSLS_FIELDNAME_Cost3"
		},
		{
			new Guid("000039b7-8bbe-4ceb-82c4-fa8c0c40007e"),
			"PSLS_FIELDNAME_Flag10"
		},
		{
			new Guid("000039b7-8bbe-4ceb-82c4-fa8c0c40007f"),
			"PSLS_FIELDNAME_Flag1"
		},
		{
			new Guid("000039b7-8bbe-4ceb-82c4-fa8c0c400080"),
			"PSLS_FIELDNAME_Flag2"
		},
		{
			new Guid("000039b7-8bbe-4ceb-82c4-fa8c0c400081"),
			"PSLS_FIELDNAME_Flag3"
		},
		{
			new Guid("000039b7-8bbe-4ceb-82c4-fa8c0c400082"),
			"PSLS_FIELDNAME_Flag4"
		},
		{
			new Guid("000039b7-8bbe-4ceb-82c4-fa8c0c400083"),
			"PSLS_FIELDNAME_Flag5"
		},
		{
			new Guid("000039b7-8bbe-4ceb-82c4-fa8c0c400084"),
			"PSLS_FIELDNAME_Flag6"
		},
		{
			new Guid("000039b7-8bbe-4ceb-82c4-fa8c0c400085"),
			"PSLS_FIELDNAME_Flag7"
		},
		{
			new Guid("000039b7-8bbe-4ceb-82c4-fa8c0c400086"),
			"PSLS_FIELDNAME_Flag8"
		},
		{
			new Guid("000039b7-8bbe-4ceb-82c4-fa8c0c400087"),
			"PSLS_FIELDNAME_Flag9"
		},
		{
			new Guid("000039b7-8bbe-4ceb-82c4-fa8c0c4000a6"),
			"PSLS_FIELDNAME_Cost4"
		},
		{
			new Guid("000039b7-8bbe-4ceb-82c4-fa8c0c4000a7"),
			"PSLS_FIELDNAME_Cost5"
		},
		{
			new Guid("000039b7-8bbe-4ceb-82c4-fa8c0c4000a8"),
			"PSLS_FIELDNAME_Cost6"
		},
		{
			new Guid("000039b7-8bbe-4ceb-82c4-fa8c0c4000a9"),
			"PSLS_FIELDNAME_Cost7"
		},
		{
			new Guid("000039b7-8bbe-4ceb-82c4-fa8c0c4000aa"),
			"PSLS_FIELDNAME_Cost8"
		},
		{
			new Guid("000039b7-8bbe-4ceb-82c4-fa8c0c4000ab"),
			"PSLS_FIELDNAME_Cost9"
		},
		{
			new Guid("000039b7-8bbe-4ceb-82c4-fa8c0c4000ac"),
			"PSLS_FIELDNAME_Cost10"
		},
		{
			new Guid("000039b7-8bbe-4ceb-82c4-fa8c0c4000ad"),
			"PSLS_FIELDNAME_Date1"
		},
		{
			new Guid("000039b7-8bbe-4ceb-82c4-fa8c0c4000ae"),
			"PSLS_FIELDNAME_Date2"
		},
		{
			new Guid("000039b7-8bbe-4ceb-82c4-fa8c0c4000af"),
			"PSLS_FIELDNAME_Date3"
		},
		{
			new Guid("000039b7-8bbe-4ceb-82c4-fa8c0c4000b0"),
			"PSLS_FIELDNAME_Date4"
		},
		{
			new Guid("000039b7-8bbe-4ceb-82c4-fa8c0c4000b1"),
			"PSLS_FIELDNAME_Date5"
		},
		{
			new Guid("000039b7-8bbe-4ceb-82c4-fa8c0c4000b2"),
			"PSLS_FIELDNAME_Date6"
		},
		{
			new Guid("000039b7-8bbe-4ceb-82c4-fa8c0c4000b3"),
			"PSLS_FIELDNAME_Date7"
		},
		{
			new Guid("000039b7-8bbe-4ceb-82c4-fa8c0c4000b4"),
			"PSLS_FIELDNAME_Date8"
		},
		{
			new Guid("000039b7-8bbe-4ceb-82c4-fa8c0c4000b5"),
			"PSLS_FIELDNAME_Date9"
		},
		{
			new Guid("000039b7-8bbe-4ceb-82c4-fa8c0c4000b6"),
			"PSLS_FIELDNAME_Date10"
		},
		{
			new Guid("000039b7-8bbe-4ceb-82c4-fa8c0c4000b7"),
			"PSLS_FIELDNAME_Duration4"
		},
		{
			new Guid("000039b7-8bbe-4ceb-82c4-fa8c0c4000b8"),
			"PSLS_FIELDNAME_Duration5"
		},
		{
			new Guid("000039b7-8bbe-4ceb-82c4-fa8c0c4000b9"),
			"PSLS_FIELDNAME_Duration6"
		},
		{
			new Guid("000039b7-8bbe-4ceb-82c4-fa8c0c4000ba"),
			"PSLS_FIELDNAME_Duration7"
		},
		{
			new Guid("000039b7-8bbe-4ceb-82c4-fa8c0c4000bb"),
			"PSLS_FIELDNAME_Duration8"
		},
		{
			new Guid("000039b7-8bbe-4ceb-82c4-fa8c0c4000bc"),
			"PSLS_FIELDNAME_Duration9"
		},
		{
			new Guid("000039b7-8bbe-4ceb-82c4-fa8c0c4000bd"),
			"PSLS_FIELDNAME_Duration10"
		},
		{
			new Guid("000039b7-8bbe-4ceb-82c4-fa8c0c4000be"),
			"PSLS_FIELDNAME_Finish6"
		},
		{
			new Guid("000039b7-8bbe-4ceb-82c4-fa8c0c4000bf"),
			"PSLS_FIELDNAME_Finish7"
		},
		{
			new Guid("000039b7-8bbe-4ceb-82c4-fa8c0c4000c0"),
			"PSLS_FIELDNAME_Finish8"
		},
		{
			new Guid("000039b7-8bbe-4ceb-82c4-fa8c0c4000c1"),
			"PSLS_FIELDNAME_Finish9"
		},
		{
			new Guid("000039b7-8bbe-4ceb-82c4-fa8c0c4000c2"),
			"PSLS_FIELDNAME_Finish10"
		},
		{
			new Guid("000039b7-8bbe-4ceb-82c4-fa8c0c4000c3"),
			"PSLS_FIELDNAME_Flag11"
		},
		{
			new Guid("000039b7-8bbe-4ceb-82c4-fa8c0c4000c4"),
			"PSLS_FIELDNAME_Flag12"
		},
		{
			new Guid("000039b7-8bbe-4ceb-82c4-fa8c0c4000c5"),
			"PSLS_FIELDNAME_Flag13"
		},
		{
			new Guid("000039b7-8bbe-4ceb-82c4-fa8c0c4000c6"),
			"PSLS_FIELDNAME_Flag14"
		},
		{
			new Guid("000039b7-8bbe-4ceb-82c4-fa8c0c4000c7"),
			"PSLS_FIELDNAME_Flag15"
		},
		{
			new Guid("000039b7-8bbe-4ceb-82c4-fa8c0c4000c8"),
			"PSLS_FIELDNAME_Flag16"
		},
		{
			new Guid("000039b7-8bbe-4ceb-82c4-fa8c0c4000c9"),
			"PSLS_FIELDNAME_Flag17"
		},
		{
			new Guid("000039b7-8bbe-4ceb-82c4-fa8c0c4000ca"),
			"PSLS_FIELDNAME_Flag18"
		},
		{
			new Guid("000039b7-8bbe-4ceb-82c4-fa8c0c4000cb"),
			"PSLS_FIELDNAME_Flag19"
		},
		{
			new Guid("000039b7-8bbe-4ceb-82c4-fa8c0c4000cc"),
			"PSLS_FIELDNAME_Flag20"
		},
		{
			new Guid("000039b7-8bbe-4ceb-82c4-fa8c0c4000cd"),
			"PSLS_FIELDNAME_Number6"
		},
		{
			new Guid("000039b7-8bbe-4ceb-82c4-fa8c0c4000ce"),
			"PSLS_FIELDNAME_Number7"
		},
		{
			new Guid("000039b7-8bbe-4ceb-82c4-fa8c0c4000cf"),
			"PSLS_FIELDNAME_Number8"
		},
		{
			new Guid("000039b7-8bbe-4ceb-82c4-fa8c0c4000d0"),
			"PSLS_FIELDNAME_Number9"
		},
		{
			new Guid("000039b7-8bbe-4ceb-82c4-fa8c0c4000d1"),
			"PSLS_FIELDNAME_Number10"
		},
		{
			new Guid("000039b7-8bbe-4ceb-82c4-fa8c0c4000d2"),
			"PSLS_FIELDNAME_Number11"
		},
		{
			new Guid("000039b7-8bbe-4ceb-82c4-fa8c0c4000d3"),
			"PSLS_FIELDNAME_Number12"
		},
		{
			new Guid("000039b7-8bbe-4ceb-82c4-fa8c0c4000d4"),
			"PSLS_FIELDNAME_Number13"
		},
		{
			new Guid("000039b7-8bbe-4ceb-82c4-fa8c0c4000d5"),
			"PSLS_FIELDNAME_Number14"
		},
		{
			new Guid("000039b7-8bbe-4ceb-82c4-fa8c0c4000d6"),
			"PSLS_FIELDNAME_Number15"
		},
		{
			new Guid("000039b7-8bbe-4ceb-82c4-fa8c0c4000d7"),
			"PSLS_FIELDNAME_Number16"
		},
		{
			new Guid("000039b7-8bbe-4ceb-82c4-fa8c0c4000d8"),
			"PSLS_FIELDNAME_Number17"
		},
		{
			new Guid("000039b7-8bbe-4ceb-82c4-fa8c0c4000d9"),
			"PSLS_FIELDNAME_Number18"
		},
		{
			new Guid("000039b7-8bbe-4ceb-82c4-fa8c0c4000da"),
			"PSLS_FIELDNAME_Number19"
		},
		{
			new Guid("000039b7-8bbe-4ceb-82c4-fa8c0c4000db"),
			"PSLS_FIELDNAME_Number20"
		},
		{
			new Guid("000039b7-8bbe-4ceb-82c4-fa8c0c4000dc"),
			"PSLS_FIELDNAME_Start6"
		},
		{
			new Guid("000039b7-8bbe-4ceb-82c4-fa8c0c4000dd"),
			"PSLS_FIELDNAME_Start7"
		},
		{
			new Guid("000039b7-8bbe-4ceb-82c4-fa8c0c4000de"),
			"PSLS_FIELDNAME_Start8"
		},
		{
			new Guid("000039b7-8bbe-4ceb-82c4-fa8c0c4000df"),
			"PSLS_FIELDNAME_Start9"
		},
		{
			new Guid("000039b7-8bbe-4ceb-82c4-fa8c0c4000e0"),
			"PSLS_FIELDNAME_Start10"
		},
		{
			new Guid("000039b7-8bbe-4ceb-82c4-fa8c0c4000e1"),
			"PSLS_FIELDNAME_Text11"
		},
		{
			new Guid("000039b7-8bbe-4ceb-82c4-fa8c0c4000e2"),
			"PSLS_FIELDNAME_Text12"
		},
		{
			new Guid("000039b7-8bbe-4ceb-82c4-fa8c0c4000e3"),
			"PSLS_FIELDNAME_Text13"
		},
		{
			new Guid("000039b7-8bbe-4ceb-82c4-fa8c0c4000e4"),
			"PSLS_FIELDNAME_Text14"
		},
		{
			new Guid("000039b7-8bbe-4ceb-82c4-fa8c0c4000e5"),
			"PSLS_FIELDNAME_Text15"
		},
		{
			new Guid("000039b7-8bbe-4ceb-82c4-fa8c0c4000e6"),
			"PSLS_FIELDNAME_Text16"
		},
		{
			new Guid("000039b7-8bbe-4ceb-82c4-fa8c0c4000e7"),
			"PSLS_FIELDNAME_Text17"
		},
		{
			new Guid("000039b7-8bbe-4ceb-82c4-fa8c0c4000e8"),
			"PSLS_FIELDNAME_Text18"
		},
		{
			new Guid("000039b7-8bbe-4ceb-82c4-fa8c0c4000e9"),
			"PSLS_FIELDNAME_Text19"
		},
		{
			new Guid("000039b7-8bbe-4ceb-82c4-fa8c0c4000ea"),
			"PSLS_FIELDNAME_Text20"
		},
		{
			new Guid("000039b7-8bbe-4ceb-82c4-fa8c0c4000eb"),
			"PSLS_FIELDNAME_Text21"
		},
		{
			new Guid("000039b7-8bbe-4ceb-82c4-fa8c0c4000ec"),
			"PSLS_FIELDNAME_Text22"
		},
		{
			new Guid("000039b7-8bbe-4ceb-82c4-fa8c0c4000ed"),
			"PSLS_FIELDNAME_Text23"
		},
		{
			new Guid("000039b7-8bbe-4ceb-82c4-fa8c0c4000ee"),
			"PSLS_FIELDNAME_Text24"
		},
		{
			new Guid("000039b7-8bbe-4ceb-82c4-fa8c0c4000ef"),
			"PSLS_FIELDNAME_Text25"
		},
		{
			new Guid("000039b7-8bbe-4ceb-82c4-fa8c0c4000f0"),
			"PSLS_FIELDNAME_Text26"
		},
		{
			new Guid("000039b7-8bbe-4ceb-82c4-fa8c0c4000f1"),
			"PSLS_FIELDNAME_Text27"
		},
		{
			new Guid("000039b7-8bbe-4ceb-82c4-fa8c0c4000f2"),
			"PSLS_FIELDNAME_Text28"
		},
		{
			new Guid("000039b7-8bbe-4ceb-82c4-fa8c0c4000f3"),
			"PSLS_FIELDNAME_Text29"
		},
		{
			new Guid("000039b7-8bbe-4ceb-82c4-fa8c0c4000f4"),
			"PSLS_FIELDNAME_Text30"
		},
		{
			new Guid("000039b7-8bbe-4ceb-82c4-fa8c0c400116"),
			"PSLS_FIELDNAME_OutlineCode1"
		},
		{
			new Guid("000039b7-8bbe-4ceb-82c4-fa8c0c400118"),
			"PSLS_FIELDNAME_OutlineCode2"
		},
		{
			new Guid("000039b7-8bbe-4ceb-82c4-fa8c0c40011a"),
			"PSLS_FIELDNAME_OutlineCode3"
		},
		{
			new Guid("000039b7-8bbe-4ceb-82c4-fa8c0c40011c"),
			"PSLS_FIELDNAME_OutlineCode4"
		},
		{
			new Guid("000039b7-8bbe-4ceb-82c4-fa8c0c40011e"),
			"PSLS_FIELDNAME_OutlineCode5"
		},
		{
			new Guid("000039b7-8bbe-4ceb-82c4-fa8c0c400120"),
			"PSLS_FIELDNAME_OutlineCode6"
		},
		{
			new Guid("000039b7-8bbe-4ceb-82c4-fa8c0c400122"),
			"PSLS_FIELDNAME_OutlineCode7"
		},
		{
			new Guid("000039b7-8bbe-4ceb-82c4-fa8c0c400124"),
			"PSLS_FIELDNAME_OutlineCode8"
		},
		{
			new Guid("000039b7-8bbe-4ceb-82c4-fa8c0c400126"),
			"PSLS_FIELDNAME_OutlineCode9"
		},
		{
			new Guid("000039b7-8bbe-4ceb-82c4-fa8c0c400128"),
			"PSLS_FIELDNAME_OutlineCode10"
		},
		{
			new Guid("000039b7-8bbe-4ceb-82c4-fa8c0f400058"),
			"PSLS_FIELDNAME_Text1"
		},
		{
			new Guid("000039b7-8bbe-4ceb-82c4-fa8c0f400059"),
			"PSLS_FIELDNAME_Text2"
		},
		{
			new Guid("000039b7-8bbe-4ceb-82c4-fa8c0f40005a"),
			"PSLS_FIELDNAME_Text3"
		},
		{
			new Guid("000039b7-8bbe-4ceb-82c4-fa8c0f40005b"),
			"PSLS_FIELDNAME_Text4"
		},
		{
			new Guid("000039b7-8bbe-4ceb-82c4-fa8c0f40005c"),
			"PSLS_FIELDNAME_Text5"
		},
		{
			new Guid("000039b7-8bbe-4ceb-82c4-fa8c0f40005d"),
			"PSLS_FIELDNAME_Text6"
		},
		{
			new Guid("000039b7-8bbe-4ceb-82c4-fa8c0f40005e"),
			"PSLS_FIELDNAME_Text7"
		},
		{
			new Guid("000039b7-8bbe-4ceb-82c4-fa8c0f40005f"),
			"PSLS_FIELDNAME_Text8"
		},
		{
			new Guid("000039b7-8bbe-4ceb-82c4-fa8c0f400060"),
			"PSLS_FIELDNAME_Text9"
		},
		{
			new Guid("000039b7-8bbe-4ceb-82c4-fa8c0f400061"),
			"PSLS_FIELDNAME_Text10"
		},
		{
			new Guid("000039b7-8bbe-4ceb-82c4-fa8c0f400062"),
			"PSLS_FIELDNAME_Start1"
		},
		{
			new Guid("000039b7-8bbe-4ceb-82c4-fa8c0f400063"),
			"PSLS_FIELDNAME_Start2"
		},
		{
			new Guid("000039b7-8bbe-4ceb-82c4-fa8c0f400064"),
			"PSLS_FIELDNAME_Start3"
		},
		{
			new Guid("000039b7-8bbe-4ceb-82c4-fa8c0f400065"),
			"PSLS_FIELDNAME_Start4"
		},
		{
			new Guid("000039b7-8bbe-4ceb-82c4-fa8c0f400066"),
			"PSLS_FIELDNAME_Start5"
		},
		{
			new Guid("000039b7-8bbe-4ceb-82c4-fa8c0f400067"),
			"PSLS_FIELDNAME_Finish1"
		},
		{
			new Guid("000039b7-8bbe-4ceb-82c4-fa8c0f400068"),
			"PSLS_FIELDNAME_Finish2"
		},
		{
			new Guid("000039b7-8bbe-4ceb-82c4-fa8c0f400069"),
			"PSLS_FIELDNAME_Finish3"
		},
		{
			new Guid("000039b7-8bbe-4ceb-82c4-fa8c0f40006a"),
			"PSLS_FIELDNAME_Finish4"
		},
		{
			new Guid("000039b7-8bbe-4ceb-82c4-fa8c0f40006b"),
			"PSLS_FIELDNAME_Finish5"
		},
		{
			new Guid("000039b7-8bbe-4ceb-82c4-fa8c0f40006c"),
			"PSLS_FIELDNAME_Number1"
		},
		{
			new Guid("000039b7-8bbe-4ceb-82c4-fa8c0f40006d"),
			"PSLS_FIELDNAME_Number2"
		},
		{
			new Guid("000039b7-8bbe-4ceb-82c4-fa8c0f40006e"),
			"PSLS_FIELDNAME_Number3"
		},
		{
			new Guid("000039b7-8bbe-4ceb-82c4-fa8c0f40006f"),
			"PSLS_FIELDNAME_Number4"
		},
		{
			new Guid("000039b7-8bbe-4ceb-82c4-fa8c0f400070"),
			"PSLS_FIELDNAME_Number5"
		},
		{
			new Guid("000039b7-8bbe-4ceb-82c4-fa8c0f400071"),
			"PSLS_FIELDNAME_Duration1"
		},
		{
			new Guid("000039b7-8bbe-4ceb-82c4-fa8c0f400072"),
			"PSLS_FIELDNAME_Duration2"
		},
		{
			new Guid("000039b7-8bbe-4ceb-82c4-fa8c0f400073"),
			"PSLS_FIELDNAME_Duration3"
		},
		{
			new Guid("000039b7-8bbe-4ceb-82c4-fa8c0f400077"),
			"PSLS_FIELDNAME_Cost1"
		},
		{
			new Guid("000039b7-8bbe-4ceb-82c4-fa8c0f400078"),
			"PSLS_FIELDNAME_Cost2"
		},
		{
			new Guid("000039b7-8bbe-4ceb-82c4-fa8c0f400079"),
			"PSLS_FIELDNAME_Cost3"
		},
		{
			new Guid("000039b7-8bbe-4ceb-82c4-fa8c0f40007a"),
			"PSLS_FIELDNAME_Flag10"
		},
		{
			new Guid("000039b7-8bbe-4ceb-82c4-fa8c0f40007b"),
			"PSLS_FIELDNAME_Flag1"
		},
		{
			new Guid("000039b7-8bbe-4ceb-82c4-fa8c0f40007c"),
			"PSLS_FIELDNAME_Flag2"
		},
		{
			new Guid("000039b7-8bbe-4ceb-82c4-fa8c0f40007d"),
			"PSLS_FIELDNAME_Flag3"
		},
		{
			new Guid("000039b7-8bbe-4ceb-82c4-fa8c0f40007e"),
			"PSLS_FIELDNAME_Flag4"
		},
		{
			new Guid("000039b7-8bbe-4ceb-82c4-fa8c0f40007f"),
			"PSLS_FIELDNAME_Flag5"
		},
		{
			new Guid("000039b7-8bbe-4ceb-82c4-fa8c0f400080"),
			"PSLS_FIELDNAME_Flag6"
		},
		{
			new Guid("000039b7-8bbe-4ceb-82c4-fa8c0f400081"),
			"PSLS_FIELDNAME_Flag7"
		},
		{
			new Guid("000039b7-8bbe-4ceb-82c4-fa8c0f400082"),
			"PSLS_FIELDNAME_Flag8"
		},
		{
			new Guid("000039b7-8bbe-4ceb-82c4-fa8c0f400083"),
			"PSLS_FIELDNAME_Flag9"
		},
		{
			new Guid("000039b7-8bbe-4ceb-82c4-fa8c0f40009f"),
			"PSLS_FIELDNAME_Cost4"
		},
		{
			new Guid("000039b7-8bbe-4ceb-82c4-fa8c0f4000a0"),
			"PSLS_FIELDNAME_Cost5"
		},
		{
			new Guid("000039b7-8bbe-4ceb-82c4-fa8c0f4000a1"),
			"PSLS_FIELDNAME_Cost6"
		},
		{
			new Guid("000039b7-8bbe-4ceb-82c4-fa8c0f4000a2"),
			"PSLS_FIELDNAME_Cost7"
		},
		{
			new Guid("000039b7-8bbe-4ceb-82c4-fa8c0f4000a3"),
			"PSLS_FIELDNAME_Cost8"
		},
		{
			new Guid("000039b7-8bbe-4ceb-82c4-fa8c0f4000a4"),
			"PSLS_FIELDNAME_Cost9"
		},
		{
			new Guid("000039b7-8bbe-4ceb-82c4-fa8c0f4000a5"),
			"PSLS_FIELDNAME_Cost10"
		},
		{
			new Guid("000039b7-8bbe-4ceb-82c4-fa8c0f4000a6"),
			"PSLS_FIELDNAME_Date1"
		},
		{
			new Guid("000039b7-8bbe-4ceb-82c4-fa8c0f4000a7"),
			"PSLS_FIELDNAME_Date2"
		},
		{
			new Guid("000039b7-8bbe-4ceb-82c4-fa8c0f4000a8"),
			"PSLS_FIELDNAME_Date3"
		},
		{
			new Guid("000039b7-8bbe-4ceb-82c4-fa8c0f4000a9"),
			"PSLS_FIELDNAME_Date4"
		},
		{
			new Guid("000039b7-8bbe-4ceb-82c4-fa8c0f4000aa"),
			"PSLS_FIELDNAME_Date5"
		},
		{
			new Guid("000039b7-8bbe-4ceb-82c4-fa8c0f4000ab"),
			"PSLS_FIELDNAME_Date6"
		},
		{
			new Guid("000039b7-8bbe-4ceb-82c4-fa8c0f4000ac"),
			"PSLS_FIELDNAME_Date7"
		},
		{
			new Guid("000039b7-8bbe-4ceb-82c4-fa8c0f4000ad"),
			"PSLS_FIELDNAME_Date8"
		},
		{
			new Guid("000039b7-8bbe-4ceb-82c4-fa8c0f4000ae"),
			"PSLS_FIELDNAME_Date9"
		},
		{
			new Guid("000039b7-8bbe-4ceb-82c4-fa8c0f4000af"),
			"PSLS_FIELDNAME_Date10"
		},
		{
			new Guid("000039b7-8bbe-4ceb-82c4-fa8c0f4000b0"),
			"PSLS_FIELDNAME_Duration4"
		},
		{
			new Guid("000039b7-8bbe-4ceb-82c4-fa8c0f4000b1"),
			"PSLS_FIELDNAME_Duration5"
		},
		{
			new Guid("000039b7-8bbe-4ceb-82c4-fa8c0f4000b2"),
			"PSLS_FIELDNAME_Duration6"
		},
		{
			new Guid("000039b7-8bbe-4ceb-82c4-fa8c0f4000b3"),
			"PSLS_FIELDNAME_Duration7"
		},
		{
			new Guid("000039b7-8bbe-4ceb-82c4-fa8c0f4000b4"),
			"PSLS_FIELDNAME_Duration8"
		},
		{
			new Guid("000039b7-8bbe-4ceb-82c4-fa8c0f4000b5"),
			"PSLS_FIELDNAME_Duration9"
		},
		{
			new Guid("000039b7-8bbe-4ceb-82c4-fa8c0f4000b6"),
			"PSLS_FIELDNAME_Duration10"
		},
		{
			new Guid("000039b7-8bbe-4ceb-82c4-fa8c0f4000b7"),
			"PSLS_FIELDNAME_Finish6"
		},
		{
			new Guid("000039b7-8bbe-4ceb-82c4-fa8c0f4000b8"),
			"PSLS_FIELDNAME_Finish7"
		},
		{
			new Guid("000039b7-8bbe-4ceb-82c4-fa8c0f4000b9"),
			"PSLS_FIELDNAME_Finish8"
		},
		{
			new Guid("000039b7-8bbe-4ceb-82c4-fa8c0f4000ba"),
			"PSLS_FIELDNAME_Finish9"
		},
		{
			new Guid("000039b7-8bbe-4ceb-82c4-fa8c0f4000bb"),
			"PSLS_FIELDNAME_Finish10"
		},
		{
			new Guid("000039b7-8bbe-4ceb-82c4-fa8c0f4000bc"),
			"PSLS_FIELDNAME_Flag11"
		},
		{
			new Guid("000039b7-8bbe-4ceb-82c4-fa8c0f4000bd"),
			"PSLS_FIELDNAME_Flag12"
		},
		{
			new Guid("000039b7-8bbe-4ceb-82c4-fa8c0f4000be"),
			"PSLS_FIELDNAME_Flag13"
		},
		{
			new Guid("000039b7-8bbe-4ceb-82c4-fa8c0f4000bf"),
			"PSLS_FIELDNAME_Flag14"
		},
		{
			new Guid("000039b7-8bbe-4ceb-82c4-fa8c0f4000c0"),
			"PSLS_FIELDNAME_Flag15"
		},
		{
			new Guid("000039b7-8bbe-4ceb-82c4-fa8c0f4000c1"),
			"PSLS_FIELDNAME_Flag16"
		},
		{
			new Guid("000039b7-8bbe-4ceb-82c4-fa8c0f4000c2"),
			"PSLS_FIELDNAME_Flag17"
		},
		{
			new Guid("000039b7-8bbe-4ceb-82c4-fa8c0f4000c3"),
			"PSLS_FIELDNAME_Flag18"
		},
		{
			new Guid("000039b7-8bbe-4ceb-82c4-fa8c0f4000c4"),
			"PSLS_FIELDNAME_Flag19"
		},
		{
			new Guid("000039b7-8bbe-4ceb-82c4-fa8c0f4000c5"),
			"PSLS_FIELDNAME_Flag20"
		},
		{
			new Guid("000039b7-8bbe-4ceb-82c4-fa8c0f4000c6"),
			"PSLS_FIELDNAME_Number6"
		},
		{
			new Guid("000039b7-8bbe-4ceb-82c4-fa8c0f4000c7"),
			"PSLS_FIELDNAME_Number7"
		},
		{
			new Guid("000039b7-8bbe-4ceb-82c4-fa8c0f4000c8"),
			"PSLS_FIELDNAME_Number8"
		},
		{
			new Guid("000039b7-8bbe-4ceb-82c4-fa8c0f4000c9"),
			"PSLS_FIELDNAME_Number9"
		},
		{
			new Guid("000039b7-8bbe-4ceb-82c4-fa8c0f4000ca"),
			"PSLS_FIELDNAME_Number10"
		},
		{
			new Guid("000039b7-8bbe-4ceb-82c4-fa8c0f4000cb"),
			"PSLS_FIELDNAME_Number11"
		},
		{
			new Guid("000039b7-8bbe-4ceb-82c4-fa8c0f4000cc"),
			"PSLS_FIELDNAME_Number12"
		},
		{
			new Guid("000039b7-8bbe-4ceb-82c4-fa8c0f4000cd"),
			"PSLS_FIELDNAME_Number13"
		},
		{
			new Guid("000039b7-8bbe-4ceb-82c4-fa8c0f4000ce"),
			"PSLS_FIELDNAME_Number14"
		},
		{
			new Guid("000039b7-8bbe-4ceb-82c4-fa8c0f4000cf"),
			"PSLS_FIELDNAME_Number15"
		},
		{
			new Guid("000039b7-8bbe-4ceb-82c4-fa8c0f4000d0"),
			"PSLS_FIELDNAME_Number16"
		},
		{
			new Guid("000039b7-8bbe-4ceb-82c4-fa8c0f4000d1"),
			"PSLS_FIELDNAME_Number17"
		},
		{
			new Guid("000039b7-8bbe-4ceb-82c4-fa8c0f4000d2"),
			"PSLS_FIELDNAME_Number18"
		},
		{
			new Guid("000039b7-8bbe-4ceb-82c4-fa8c0f4000d3"),
			"PSLS_FIELDNAME_Number19"
		},
		{
			new Guid("000039b7-8bbe-4ceb-82c4-fa8c0f4000d4"),
			"PSLS_FIELDNAME_Number20"
		},
		{
			new Guid("000039b7-8bbe-4ceb-82c4-fa8c0f4000d5"),
			"PSLS_FIELDNAME_Start6"
		},
		{
			new Guid("000039b7-8bbe-4ceb-82c4-fa8c0f4000d6"),
			"PSLS_FIELDNAME_Start7"
		},
		{
			new Guid("000039b7-8bbe-4ceb-82c4-fa8c0f4000d7"),
			"PSLS_FIELDNAME_Start8"
		},
		{
			new Guid("000039b7-8bbe-4ceb-82c4-fa8c0f4000d8"),
			"PSLS_FIELDNAME_Start9"
		},
		{
			new Guid("000039b7-8bbe-4ceb-82c4-fa8c0f4000d9"),
			"PSLS_FIELDNAME_Start10"
		},
		{
			new Guid("000039b7-8bbe-4ceb-82c4-fa8c0f4000da"),
			"PSLS_FIELDNAME_Text11"
		},
		{
			new Guid("000039b7-8bbe-4ceb-82c4-fa8c0f4000db"),
			"PSLS_FIELDNAME_Text12"
		},
		{
			new Guid("000039b7-8bbe-4ceb-82c4-fa8c0f4000dc"),
			"PSLS_FIELDNAME_Text13"
		},
		{
			new Guid("000039b7-8bbe-4ceb-82c4-fa8c0f4000dd"),
			"PSLS_FIELDNAME_Text14"
		},
		{
			new Guid("000039b7-8bbe-4ceb-82c4-fa8c0f4000de"),
			"PSLS_FIELDNAME_Text15"
		},
		{
			new Guid("000039b7-8bbe-4ceb-82c4-fa8c0f4000df"),
			"PSLS_FIELDNAME_Text16"
		},
		{
			new Guid("000039b7-8bbe-4ceb-82c4-fa8c0f4000e0"),
			"PSLS_FIELDNAME_Text17"
		},
		{
			new Guid("000039b7-8bbe-4ceb-82c4-fa8c0f4000e1"),
			"PSLS_FIELDNAME_Text18"
		},
		{
			new Guid("000039b7-8bbe-4ceb-82c4-fa8c0f4000e2"),
			"PSLS_FIELDNAME_Text19"
		},
		{
			new Guid("000039b7-8bbe-4ceb-82c4-fa8c0f4000e3"),
			"PSLS_FIELDNAME_Text20"
		},
		{
			new Guid("000039b7-8bbe-4ceb-82c4-fa8c0f4000e4"),
			"PSLS_FIELDNAME_Text21"
		},
		{
			new Guid("000039b7-8bbe-4ceb-82c4-fa8c0f4000e5"),
			"PSLS_FIELDNAME_Text22"
		},
		{
			new Guid("000039b7-8bbe-4ceb-82c4-fa8c0f4000e6"),
			"PSLS_FIELDNAME_Text23"
		},
		{
			new Guid("000039b7-8bbe-4ceb-82c4-fa8c0f4000e7"),
			"PSLS_FIELDNAME_Text24"
		},
		{
			new Guid("000039b7-8bbe-4ceb-82c4-fa8c0f4000e8"),
			"PSLS_FIELDNAME_Text25"
		},
		{
			new Guid("000039b7-8bbe-4ceb-82c4-fa8c0f4000e9"),
			"PSLS_FIELDNAME_Text26"
		},
		{
			new Guid("000039b7-8bbe-4ceb-82c4-fa8c0f4000ea"),
			"PSLS_FIELDNAME_Text27"
		},
		{
			new Guid("000039b7-8bbe-4ceb-82c4-fa8c0f4000eb"),
			"PSLS_FIELDNAME_Text28"
		},
		{
			new Guid("000039b7-8bbe-4ceb-82c4-fa8c0f4000ec"),
			"PSLS_FIELDNAME_Text29"
		},
		{
			new Guid("000039b7-8bbe-4ceb-82c4-fa8c0f4000ed"),
			"PSLS_FIELDNAME_Text30"
		},
		{
			new Guid("000039b7-8bbe-4ceb-82c4-fa8c0f40401e"),
			"PSLS_FIELDNAME_Cost1Task"
		},
		{
			new Guid("000039b7-8bbe-4ceb-82c4-fa8c0f40401f"),
			"PSLS_FIELDNAME_Cost2Task"
		},
		{
			new Guid("000039b7-8bbe-4ceb-82c4-fa8c0f404020"),
			"PSLS_FIELDNAME_Cost3Task"
		},
		{
			new Guid("000039b7-8bbe-4ceb-82c4-fa8c0f404021"),
			"PSLS_FIELDNAME_Cost4Task"
		},
		{
			new Guid("000039b7-8bbe-4ceb-82c4-fa8c0f404022"),
			"PSLS_FIELDNAME_Cost5Task"
		},
		{
			new Guid("000039b7-8bbe-4ceb-82c4-fa8c0f404023"),
			"PSLS_FIELDNAME_Cost6Task"
		},
		{
			new Guid("000039b7-8bbe-4ceb-82c4-fa8c0f404024"),
			"PSLS_FIELDNAME_Cost7Task"
		},
		{
			new Guid("000039b7-8bbe-4ceb-82c4-fa8c0f404025"),
			"PSLS_FIELDNAME_Cost8Task"
		},
		{
			new Guid("000039b7-8bbe-4ceb-82c4-fa8c0f404026"),
			"PSLS_FIELDNAME_Cost9Task"
		},
		{
			new Guid("000039b7-8bbe-4ceb-82c4-fa8c0f404027"),
			"PSLS_FIELDNAME_Cost10Task"
		},
		{
			new Guid("000039b7-8bbe-4ceb-82c4-fa8c0f404000"),
			"PSLS_FIELDNAME_Date1Task"
		},
		{
			new Guid("000039b7-8bbe-4ceb-82c4-fa8c0f404001"),
			"PSLS_FIELDNAME_Date2Task"
		},
		{
			new Guid("000039b7-8bbe-4ceb-82c4-fa8c0f404002"),
			"PSLS_FIELDNAME_Date3Task"
		},
		{
			new Guid("000039b7-8bbe-4ceb-82c4-fa8c0f404003"),
			"PSLS_FIELDNAME_Date4Task"
		},
		{
			new Guid("000039b7-8bbe-4ceb-82c4-fa8c0f404004"),
			"PSLS_FIELDNAME_Date5Task"
		},
		{
			new Guid("000039b7-8bbe-4ceb-82c4-fa8c0f404005"),
			"PSLS_FIELDNAME_Date6Task"
		},
		{
			new Guid("000039b7-8bbe-4ceb-82c4-fa8c0f404006"),
			"PSLS_FIELDNAME_Date7Task"
		},
		{
			new Guid("000039b7-8bbe-4ceb-82c4-fa8c0f404007"),
			"PSLS_FIELDNAME_Date8Task"
		},
		{
			new Guid("000039b7-8bbe-4ceb-82c4-fa8c0f404008"),
			"PSLS_FIELDNAME_Date9Task"
		},
		{
			new Guid("000039b7-8bbe-4ceb-82c4-fa8c0f404009"),
			"PSLS_FIELDNAME_Date10Task"
		},
		{
			new Guid("000039b7-8bbe-4ceb-82c4-fa8c0f404028"),
			"PSLS_FIELDNAME_Duration1Task"
		},
		{
			new Guid("000039b7-8bbe-4ceb-82c4-fa8c0f404029"),
			"PSLS_FIELDNAME_Duration2Task"
		},
		{
			new Guid("000039b7-8bbe-4ceb-82c4-fa8c0f40402a"),
			"PSLS_FIELDNAME_Duration3Task"
		},
		{
			new Guid("000039b7-8bbe-4ceb-82c4-fa8c0f40402b"),
			"PSLS_FIELDNAME_Duration4Task"
		},
		{
			new Guid("000039b7-8bbe-4ceb-82c4-fa8c0f40402c"),
			"PSLS_FIELDNAME_Duration5Task"
		},
		{
			new Guid("000039b7-8bbe-4ceb-82c4-fa8c0f40402d"),
			"PSLS_FIELDNAME_Duration6Task"
		},
		{
			new Guid("000039b7-8bbe-4ceb-82c4-fa8c0f40402e"),
			"PSLS_FIELDNAME_Duration7Task"
		},
		{
			new Guid("000039b7-8bbe-4ceb-82c4-fa8c0f40402f"),
			"PSLS_FIELDNAME_Duration8Task"
		},
		{
			new Guid("000039b7-8bbe-4ceb-82c4-fa8c0f404030"),
			"PSLS_FIELDNAME_Duration9Task"
		},
		{
			new Guid("000039b7-8bbe-4ceb-82c4-fa8c0f404031"),
			"PSLS_FIELDNAME_Duration10Task"
		},
		{
			new Guid("000039b7-8bbe-4ceb-82c4-fa8c0f404032"),
			"PSLS_FIELDNAME_Finish1Task"
		},
		{
			new Guid("000039b7-8bbe-4ceb-82c4-fa8c0f404033"),
			"PSLS_FIELDNAME_Finish2Task"
		},
		{
			new Guid("000039b7-8bbe-4ceb-82c4-fa8c0f404034"),
			"PSLS_FIELDNAME_Finish3Task"
		},
		{
			new Guid("000039b7-8bbe-4ceb-82c4-fa8c0f404035"),
			"PSLS_FIELDNAME_Finish4Task"
		},
		{
			new Guid("000039b7-8bbe-4ceb-82c4-fa8c0f404036"),
			"PSLS_FIELDNAME_Finish5Task"
		},
		{
			new Guid("000039b7-8bbe-4ceb-82c4-fa8c0f404037"),
			"PSLS_FIELDNAME_Finish6Task"
		},
		{
			new Guid("000039b7-8bbe-4ceb-82c4-fa8c0f404038"),
			"PSLS_FIELDNAME_Finish7Task"
		},
		{
			new Guid("000039b7-8bbe-4ceb-82c4-fa8c0f404039"),
			"PSLS_FIELDNAME_Finish8Task"
		},
		{
			new Guid("000039b7-8bbe-4ceb-82c4-fa8c0f40403a"),
			"PSLS_FIELDNAME_Finish9Task"
		},
		{
			new Guid("000039b7-8bbe-4ceb-82c4-fa8c0f40403b"),
			"PSLS_FIELDNAME_Finish10Task"
		},
		{
			new Guid("000039b7-8bbe-4ceb-82c4-fa8c0f40400a"),
			"PSLS_FIELDNAME_Flag1Task"
		},
		{
			new Guid("000039b7-8bbe-4ceb-82c4-fa8c0f40400b"),
			"PSLS_FIELDNAME_Flag2Task"
		},
		{
			new Guid("000039b7-8bbe-4ceb-82c4-fa8c0f40400c"),
			"PSLS_FIELDNAME_Flag3Task"
		},
		{
			new Guid("000039b7-8bbe-4ceb-82c4-fa8c0f40400d"),
			"PSLS_FIELDNAME_Flag4Task"
		},
		{
			new Guid("000039b7-8bbe-4ceb-82c4-fa8c0f40400e"),
			"PSLS_FIELDNAME_Flag5Task"
		},
		{
			new Guid("000039b7-8bbe-4ceb-82c4-fa8c0f40400f"),
			"PSLS_FIELDNAME_Flag6Task"
		},
		{
			new Guid("000039b7-8bbe-4ceb-82c4-fa8c0f404010"),
			"PSLS_FIELDNAME_Flag7Task"
		},
		{
			new Guid("000039b7-8bbe-4ceb-82c4-fa8c0f404011"),
			"PSLS_FIELDNAME_Flag8Task"
		},
		{
			new Guid("000039b7-8bbe-4ceb-82c4-fa8c0f404012"),
			"PSLS_FIELDNAME_Flag9Task"
		},
		{
			new Guid("000039b7-8bbe-4ceb-82c4-fa8c0f404013"),
			"PSLS_FIELDNAME_Flag10Task"
		},
		{
			new Guid("000039b7-8bbe-4ceb-82c4-fa8c0f404014"),
			"PSLS_FIELDNAME_Flag11Task"
		},
		{
			new Guid("000039b7-8bbe-4ceb-82c4-fa8c0f404015"),
			"PSLS_FIELDNAME_Flag12Task"
		},
		{
			new Guid("000039b7-8bbe-4ceb-82c4-fa8c0f404016"),
			"PSLS_FIELDNAME_Flag13Task"
		},
		{
			new Guid("000039b7-8bbe-4ceb-82c4-fa8c0f404017"),
			"PSLS_FIELDNAME_Flag14Task"
		},
		{
			new Guid("000039b7-8bbe-4ceb-82c4-fa8c0f404018"),
			"PSLS_FIELDNAME_Flag15Task"
		},
		{
			new Guid("000039b7-8bbe-4ceb-82c4-fa8c0f404019"),
			"PSLS_FIELDNAME_Flag16Task"
		},
		{
			new Guid("000039b7-8bbe-4ceb-82c4-fa8c0f40401a"),
			"PSLS_FIELDNAME_Flag17Task"
		},
		{
			new Guid("000039b7-8bbe-4ceb-82c4-fa8c0f40401b"),
			"PSLS_FIELDNAME_Flag18Task"
		},
		{
			new Guid("000039b7-8bbe-4ceb-82c4-fa8c0f40401c"),
			"PSLS_FIELDNAME_Flag19Task"
		},
		{
			new Guid("000039b7-8bbe-4ceb-82c4-fa8c0f40401d"),
			"PSLS_FIELDNAME_Flag20Task"
		},
		{
			new Guid("000039b7-8bbe-4ceb-82c4-fa8c0f40403c"),
			"PSLS_FIELDNAME_Number1Task"
		},
		{
			new Guid("000039b7-8bbe-4ceb-82c4-fa8c0f40403d"),
			"PSLS_FIELDNAME_Number2Task"
		},
		{
			new Guid("000039b7-8bbe-4ceb-82c4-fa8c0f40403e"),
			"PSLS_FIELDNAME_Number3Task"
		},
		{
			new Guid("000039b7-8bbe-4ceb-82c4-fa8c0f40403f"),
			"PSLS_FIELDNAME_Number4Task"
		},
		{
			new Guid("000039b7-8bbe-4ceb-82c4-fa8c0f404040"),
			"PSLS_FIELDNAME_Number5Task"
		},
		{
			new Guid("000039b7-8bbe-4ceb-82c4-fa8c0f404041"),
			"PSLS_FIELDNAME_Number6Task"
		},
		{
			new Guid("000039b7-8bbe-4ceb-82c4-fa8c0f404042"),
			"PSLS_FIELDNAME_Number7Task"
		},
		{
			new Guid("000039b7-8bbe-4ceb-82c4-fa8c0f404043"),
			"PSLS_FIELDNAME_Number8Task"
		},
		{
			new Guid("000039b7-8bbe-4ceb-82c4-fa8c0f404044"),
			"PSLS_FIELDNAME_Number9Task"
		},
		{
			new Guid("000039b7-8bbe-4ceb-82c4-fa8c0f404045"),
			"PSLS_FIELDNAME_Number10Task"
		},
		{
			new Guid("000039b7-8bbe-4ceb-82c4-fa8c0f404046"),
			"PSLS_FIELDNAME_Number11Task"
		},
		{
			new Guid("000039b7-8bbe-4ceb-82c4-fa8c0f404047"),
			"PSLS_FIELDNAME_Number12Task"
		},
		{
			new Guid("000039b7-8bbe-4ceb-82c4-fa8c0f404048"),
			"PSLS_FIELDNAME_Number13Task"
		},
		{
			new Guid("000039b7-8bbe-4ceb-82c4-fa8c0f404049"),
			"PSLS_FIELDNAME_Number14Task"
		},
		{
			new Guid("000039b7-8bbe-4ceb-82c4-fa8c0f40404a"),
			"PSLS_FIELDNAME_Number15Task"
		},
		{
			new Guid("000039b7-8bbe-4ceb-82c4-fa8c0f40404b"),
			"PSLS_FIELDNAME_Number16Task"
		},
		{
			new Guid("000039b7-8bbe-4ceb-82c4-fa8c0f40404c"),
			"PSLS_FIELDNAME_Number17Task"
		},
		{
			new Guid("000039b7-8bbe-4ceb-82c4-fa8c0f40404d"),
			"PSLS_FIELDNAME_Number18Task"
		},
		{
			new Guid("000039b7-8bbe-4ceb-82c4-fa8c0f40404e"),
			"PSLS_FIELDNAME_Number19Task"
		},
		{
			new Guid("000039b7-8bbe-4ceb-82c4-fa8c0f40404f"),
			"PSLS_FIELDNAME_Number20Task"
		},
		{
			new Guid("000039b7-8bbe-4ceb-82c4-fa8c0f40405a"),
			"PSLS_FIELDNAME_Start1Task"
		},
		{
			new Guid("000039b7-8bbe-4ceb-82c4-fa8c0f40405b"),
			"PSLS_FIELDNAME_Start2Task"
		},
		{
			new Guid("000039b7-8bbe-4ceb-82c4-fa8c0f40405c"),
			"PSLS_FIELDNAME_Start3Task"
		},
		{
			new Guid("000039b7-8bbe-4ceb-82c4-fa8c0f40405d"),
			"PSLS_FIELDNAME_Start4Task"
		},
		{
			new Guid("000039b7-8bbe-4ceb-82c4-fa8c0f40405e"),
			"PSLS_FIELDNAME_Start5Task"
		},
		{
			new Guid("000039b7-8bbe-4ceb-82c4-fa8c0f40405f"),
			"PSLS_FIELDNAME_Start6Task"
		},
		{
			new Guid("000039b7-8bbe-4ceb-82c4-fa8c0f404060"),
			"PSLS_FIELDNAME_Start7Task"
		},
		{
			new Guid("000039b7-8bbe-4ceb-82c4-fa8c0f404061"),
			"PSLS_FIELDNAME_Start8Task"
		},
		{
			new Guid("000039b7-8bbe-4ceb-82c4-fa8c0f404062"),
			"PSLS_FIELDNAME_Start9Task"
		},
		{
			new Guid("000039b7-8bbe-4ceb-82c4-fa8c0f404063"),
			"PSLS_FIELDNAME_Start10Task"
		},
		{
			new Guid("000039b7-8bbe-4ceb-82c4-fa8c0f404064"),
			"PSLS_FIELDNAME_Text1Task"
		},
		{
			new Guid("000039b7-8bbe-4ceb-82c4-fa8c0f404065"),
			"PSLS_FIELDNAME_Text2Task"
		},
		{
			new Guid("000039b7-8bbe-4ceb-82c4-fa8c0f404066"),
			"PSLS_FIELDNAME_Text3Task"
		},
		{
			new Guid("000039b7-8bbe-4ceb-82c4-fa8c0f404067"),
			"PSLS_FIELDNAME_Text4Task"
		},
		{
			new Guid("000039b7-8bbe-4ceb-82c4-fa8c0f404068"),
			"PSLS_FIELDNAME_Text5Task"
		},
		{
			new Guid("000039b7-8bbe-4ceb-82c4-fa8c0f404069"),
			"PSLS_FIELDNAME_Text6Task"
		},
		{
			new Guid("000039b7-8bbe-4ceb-82c4-fa8c0f40406a"),
			"PSLS_FIELDNAME_Text7Task"
		},
		{
			new Guid("000039b7-8bbe-4ceb-82c4-fa8c0f40406b"),
			"PSLS_FIELDNAME_Text8Task"
		},
		{
			new Guid("000039b7-8bbe-4ceb-82c4-fa8c0f40406c"),
			"PSLS_FIELDNAME_Text9Task"
		},
		{
			new Guid("000039b7-8bbe-4ceb-82c4-fa8c0f40406d"),
			"PSLS_FIELDNAME_Text10Task"
		},
		{
			new Guid("000039b7-8bbe-4ceb-82c4-fa8c0f40406e"),
			"PSLS_FIELDNAME_Text11Task"
		},
		{
			new Guid("000039b7-8bbe-4ceb-82c4-fa8c0f40406f"),
			"PSLS_FIELDNAME_Text12Task"
		},
		{
			new Guid("000039b7-8bbe-4ceb-82c4-fa8c0f404070"),
			"PSLS_FIELDNAME_Text13Task"
		},
		{
			new Guid("000039b7-8bbe-4ceb-82c4-fa8c0f404071"),
			"PSLS_FIELDNAME_Text14Task"
		},
		{
			new Guid("000039b7-8bbe-4ceb-82c4-fa8c0f404072"),
			"PSLS_FIELDNAME_Text15Task"
		},
		{
			new Guid("000039b7-8bbe-4ceb-82c4-fa8c0f404073"),
			"PSLS_FIELDNAME_Text16Task"
		},
		{
			new Guid("000039b7-8bbe-4ceb-82c4-fa8c0f404074"),
			"PSLS_FIELDNAME_Text17Task"
		},
		{
			new Guid("000039b7-8bbe-4ceb-82c4-fa8c0f404075"),
			"PSLS_FIELDNAME_Text18Task"
		},
		{
			new Guid("000039b7-8bbe-4ceb-82c4-fa8c0f404076"),
			"PSLS_FIELDNAME_Text19Task"
		},
		{
			new Guid("000039b7-8bbe-4ceb-82c4-fa8c0f404077"),
			"PSLS_FIELDNAME_Text20Task"
		},
		{
			new Guid("000039b7-8bbe-4ceb-82c4-fa8c0f404078"),
			"PSLS_FIELDNAME_Text21Task"
		},
		{
			new Guid("000039b7-8bbe-4ceb-82c4-fa8c0f404079"),
			"PSLS_FIELDNAME_Text22Task"
		},
		{
			new Guid("000039b7-8bbe-4ceb-82c4-fa8c0f40407a"),
			"PSLS_FIELDNAME_Text23Task"
		},
		{
			new Guid("000039b7-8bbe-4ceb-82c4-fa8c0f40407b"),
			"PSLS_FIELDNAME_Text24Task"
		},
		{
			new Guid("000039b7-8bbe-4ceb-82c4-fa8c0f40407c"),
			"PSLS_FIELDNAME_Text25Task"
		},
		{
			new Guid("000039b7-8bbe-4ceb-82c4-fa8c0f40407d"),
			"PSLS_FIELDNAME_Text26Task"
		},
		{
			new Guid("000039b7-8bbe-4ceb-82c4-fa8c0f40407e"),
			"PSLS_FIELDNAME_Text27Task"
		},
		{
			new Guid("000039b7-8bbe-4ceb-82c4-fa8c0f40407f"),
			"PSLS_FIELDNAME_Text28Task"
		},
		{
			new Guid("000039b7-8bbe-4ceb-82c4-fa8c0f404080"),
			"PSLS_FIELDNAME_Text29Task"
		},
		{
			new Guid("000039b7-8bbe-4ceb-82c4-fa8c0f404081"),
			"PSLS_FIELDNAME_Text30Task"
		},
		{
			new Guid("000039b7-8bbe-4ceb-82c4-fa8c0f404050"),
			"PSLS_FIELDNAME_OutlineCode1"
		},
		{
			new Guid("000039b7-8bbe-4ceb-82c4-fa8c0f404051"),
			"PSLS_FIELDNAME_OutlineCode2"
		},
		{
			new Guid("000039b7-8bbe-4ceb-82c4-fa8c0f404052"),
			"PSLS_FIELDNAME_OutlineCode3"
		},
		{
			new Guid("000039b7-8bbe-4ceb-82c4-fa8c0f404053"),
			"PSLS_FIELDNAME_OutlineCode4"
		},
		{
			new Guid("000039b7-8bbe-4ceb-82c4-fa8c0f404054"),
			"PSLS_FIELDNAME_OutlineCode5"
		},
		{
			new Guid("000039b7-8bbe-4ceb-82c4-fa8c0f404055"),
			"PSLS_FIELDNAME_OutlineCode6"
		},
		{
			new Guid("000039b7-8bbe-4ceb-82c4-fa8c0f404056"),
			"PSLS_FIELDNAME_OutlineCode7"
		},
		{
			new Guid("000039b7-8bbe-4ceb-82c4-fa8c0f404057"),
			"PSLS_FIELDNAME_OutlineCode8"
		},
		{
			new Guid("000039b7-8bbe-4ceb-82c4-fa8c0f404058"),
			"PSLS_FIELDNAME_OutlineCode9"
		},
		{
			new Guid("000039b7-8bbe-4ceb-82c4-fa8c0f404059"),
			"PSLS_FIELDNAME_OutlineCode10"
		},
		{
			ViewFieldUid.TaskBaselineCost,
			"PSLS_FIELDNAME_BaselineCost"
		},
		{
			new Guid("de2b6479-77a1-43ad-b9dc-b0961226cfc0"),
			"PSLS_FIELDNAME_Baseline1Cost"
		},
		{
			new Guid("767e073b-6e89-45a3-9431-9890d6d0ea18"),
			"PSLS_FIELDNAME_Baseline2Cost"
		},
		{
			new Guid("531bd105-1dab-4604-9e61-2b7d25aa22ce"),
			"PSLS_FIELDNAME_Baseline3Cost"
		},
		{
			new Guid("17207fe6-d21f-45ab-a891-6ffe649f08a1"),
			"PSLS_FIELDNAME_Baseline4Cost"
		},
		{
			new Guid("7937b272-2f9c-439c-a96e-f47041d72c88"),
			"PSLS_FIELDNAME_Baseline5Cost"
		},
		{
			new Guid("e233a891-e583-4f5b-86fc-a1cc5487fa7f"),
			"PSLS_FIELDNAME_Baseline6Cost"
		},
		{
			new Guid("8bad1231-6260-4308-8680-cbbfe1c6283e"),
			"PSLS_FIELDNAME_Baseline7Cost"
		},
		{
			new Guid("91c9c819-a70b-42a1-8d57-5253bff967bb"),
			"PSLS_FIELDNAME_Baseline8Cost"
		},
		{
			new Guid("39ac5139-23dc-411d-85dd-cf0cf39a824c"),
			"PSLS_FIELDNAME_Baseline9Cost"
		},
		{
			new Guid("7454c651-11ca-4aed-b442-ddadf125e4c5"),
			"PSLS_FIELDNAME_Baseline10Cost"
		},
		{
			new Guid("153c0904-2de9-4e27-8d5b-91a30201c3f5"),
			"PSLS_FIELDNAME_BaselineBudgetWork"
		},
		{
			new Guid("90778761-3708-4b10-bedf-56483be69866"),
			"PSLS_FIELDNAME_Baseline1BudgetWork"
		},
		{
			new Guid("49dc16cf-8b08-4f8a-afe7-c999c5846fa2"),
			"PSLS_FIELDNAME_Baseline2BudgetWork"
		},
		{
			new Guid("8f6927c7-8338-40e3-87c7-3c093339b1bd"),
			"PSLS_FIELDNAME_Baseline3BudgetWork"
		},
		{
			new Guid("fd39b0b4-d8fe-40a3-82b2-f03b5f920cec"),
			"PSLS_FIELDNAME_Baseline4BudgetWork"
		},
		{
			new Guid("c8ccf46d-164a-4dcc-8f89-8b4938df7fb8"),
			"PSLS_FIELDNAME_Baseline5BudgetWork"
		},
		{
			new Guid("0589ae1f-a5ec-4e6b-91cb-0603dcfc892a"),
			"PSLS_FIELDNAME_Baseline6BudgetWork"
		},
		{
			new Guid("70efd7dc-b8bf-44c2-8229-cdfa986c2772"),
			"PSLS_FIELDNAME_Baseline7BudgetWork"
		},
		{
			new Guid("47426d13-ac12-4193-ba6a-8e205bd4f241"),
			"PSLS_FIELDNAME_Baseline8BudgetWork"
		},
		{
			new Guid("9254ba71-d6ad-4696-843b-641f82a55b36"),
			"PSLS_FIELDNAME_Baseline9BudgetWork"
		},
		{
			new Guid("47dab6f2-5883-4a95-b2a8-71ef19a488eb"),
			"PSLS_FIELDNAME_Baseline10BudgetWork"
		},
		{
			new Guid("3df3c6fb-f2bb-4b7c-b691-af8fb1d71cf3"),
			"PSLS_FIELDNAME_BaselineBudgetCost"
		},
		{
			new Guid("177c6064-d127-4eb9-bd3b-7ce9729a106e"),
			"PSLS_FIELDNAME_Baseline1BudgetCost"
		},
		{
			new Guid("b8d46988-c068-40a2-8cec-3093ac0d573e"),
			"PSLS_FIELDNAME_Baseline2BudgetCost"
		},
		{
			new Guid("7648d261-d001-435c-8580-b7a623264bd2"),
			"PSLS_FIELDNAME_Baseline3BudgetCost"
		},
		{
			new Guid("613742c5-ccad-4fc5-8314-e8afac4fe4c2"),
			"PSLS_FIELDNAME_Baseline4BudgetCost"
		},
		{
			new Guid("b11e51fa-7de1-40ed-a076-72c99f9d9e52"),
			"PSLS_FIELDNAME_Baseline5BudgetCost"
		},
		{
			new Guid("48bb2f2a-0d94-4a9c-b76c-38ec92242d28"),
			"PSLS_FIELDNAME_Baseline6BudgetCost"
		},
		{
			new Guid("2eac7e5d-d815-4870-8713-a70cbf1645de"),
			"PSLS_FIELDNAME_Baseline7BudgetCost"
		},
		{
			new Guid("98ab8277-1354-4923-94b3-7d35f58a4c15"),
			"PSLS_FIELDNAME_Baseline8BudgetCost"
		},
		{
			new Guid("14aa0b8b-e771-46b0-aef2-148718f2f9f9"),
			"PSLS_FIELDNAME_Baseline9BudgetCost"
		},
		{
			new Guid("7111ddc6-5381-4988-bbce-370c35eb57dd"),
			"PSLS_FIELDNAME_Baseline10BudgetCost"
		},
		{
			ViewFieldUid.TaskBaselineDuration,
			"PSLS_FIELDNAME_BaselineDuration"
		},
		{
			new Guid("4375fa85-3e1b-435e-90ad-c5e1765c23bf"),
			"PSLS_FIELDNAME_Baseline1Duration"
		},
		{
			new Guid("5227381c-2c63-433e-a159-e8a597914a70"),
			"PSLS_FIELDNAME_Baseline2Duration"
		},
		{
			new Guid("c9822afa-3849-45df-ba4b-239a5a4603ef"),
			"PSLS_FIELDNAME_Baseline3Duration"
		},
		{
			new Guid("37e57b85-fccf-427e-95d0-0e357b4da2f5"),
			"PSLS_FIELDNAME_Baseline4Duration"
		},
		{
			new Guid("0b02c853-770b-4773-9375-2b17bcb846e5"),
			"PSLS_FIELDNAME_Baseline5Duration"
		},
		{
			new Guid("fe9ad6eb-d74f-48a8-9d8b-9f5ad595b72d"),
			"PSLS_FIELDNAME_Baseline6Duration"
		},
		{
			new Guid("61b93939-2699-4c7a-a9ee-480d24856cb3"),
			"PSLS_FIELDNAME_Baseline7Duration"
		},
		{
			new Guid("2baf182b-1c89-43de-9cf7-5d2cc153f6d3"),
			"PSLS_FIELDNAME_Baseline8Duration"
		},
		{
			new Guid("057849d4-0ec0-4f55-9283-dacfc2cdd0b0"),
			"PSLS_FIELDNAME_Baseline9Duration"
		},
		{
			new Guid("105b4362-906b-47d5-8ac2-40290e1ff92a"),
			"PSLS_FIELDNAME_Baseline10Duration"
		},
		{
			new Guid("5b50fdee-5cd7-482d-9b56-beec3bd3259c"),
			"PSLS_FIELDNAME_BaselineEstimatedDuration"
		},
		{
			new Guid("40ad908b-c690-4826-ae68-ef10efae1d67"),
			"PSLS_FIELDNAME_Baseline1EstimatedDuration"
		},
		{
			new Guid("9fe24295-8476-4538-a7f1-3ebb3476dfb6"),
			"PSLS_FIELDNAME_Baseline2EstimatedDuration"
		},
		{
			new Guid("d8b30f14-0304-42ee-a276-c5ea4a36fb0e"),
			"PSLS_FIELDNAME_Baseline3EstimatedDuration"
		},
		{
			new Guid("146e7eef-28a7-4b5a-8a1e-46fa6c4feb27"),
			"PSLS_FIELDNAME_Baseline4EstimatedDuration"
		},
		{
			new Guid("98fc1a65-218b-43d5-a351-498e3783f307"),
			"PSLS_FIELDNAME_Baseline5EstimatedDuration"
		},
		{
			new Guid("a99b7e06-ba82-4706-8842-caa672456412"),
			"PSLS_FIELDNAME_Baseline6EstimatedDuration"
		},
		{
			new Guid("2e85eb51-5086-4bfb-88c4-491a7a1f1e17"),
			"PSLS_FIELDNAME_Baseline7EstimatedDuration"
		},
		{
			new Guid("6bb89577-78e9-4f8f-b86d-ce1dee44c802"),
			"PSLS_FIELDNAME_Baseline8EstimatedDuration"
		},
		{
			new Guid("f5d36542-f144-4295-8939-ff58f09fa026"),
			"PSLS_FIELDNAME_Baseline9EstimatedDuration"
		},
		{
			new Guid("be12f7ac-5684-4897-bd68-40f7b5b2c501"),
			"PSLS_FIELDNAME_Baseline10EstimatedDuration"
		},
		{
			new Guid("fabdbbf0-22bb-47e4-9e5a-6095879920c8"),
			"PSLS_FIELDNAME_BaselineDurationEstimated"
		},
		{
			new Guid("22bc04c5-fcab-46a6-a899-14cbd36978c8"),
			"PSLS_FIELDNAME_Baseline1DurationEstimated"
		},
		{
			new Guid("101f62d2-04dd-4a02-ade1-88d5db99a73c"),
			"PSLS_FIELDNAME_Baseline2DurationEstimated"
		},
		{
			new Guid("81d3c6be-0a35-4a03-af77-b39f426e1522"),
			"PSLS_FIELDNAME_Baseline3DurationEstimated"
		},
		{
			new Guid("fc001118-48ed-43f0-b7d0-a48369a4b278"),
			"PSLS_FIELDNAME_Baseline4DurationEstimated"
		},
		{
			new Guid("e6a6fcde-ff8d-4bac-9690-89ec70e06d21"),
			"PSLS_FIELDNAME_Baseline5DurationEstimated"
		},
		{
			new Guid("34383e57-aa0e-480c-8db2-aeba14156d2a"),
			"PSLS_FIELDNAME_Baseline6DurationEstimated"
		},
		{
			new Guid("68c6ca65-57cb-4ff2-95d0-07b54047cf30"),
			"PSLS_FIELDNAME_Baseline7DurationEstimated"
		},
		{
			new Guid("02c3f098-d138-440e-88bb-2ad3ffa2f5c3"),
			"PSLS_FIELDNAME_Baseline8DurationEstimated"
		},
		{
			new Guid("869391ec-1d5a-4b50-8cbc-8078db374bc2"),
			"PSLS_FIELDNAME_Baseline9DurationEstimated"
		},
		{
			new Guid("71b9f1c4-5a4f-473b-b96d-5cd2d260ab19"),
			"PSLS_FIELDNAME_Baseline10DurationEstimated"
		},
		{
			ViewFieldUid.TaskBaselineFinish,
			"PSLS_FIELDNAME_BaselineFinish"
		},
		{
			new Guid("4162d287-3b2c-49fd-a63e-692172b790f0"),
			"PSLS_FIELDNAME_Baseline1Finish"
		},
		{
			new Guid("a8601e59-89b8-4279-8dd5-fe98d1606a1e"),
			"PSLS_FIELDNAME_Baseline2Finish"
		},
		{
			new Guid("d73daa4b-6ad7-41c0-94c1-9faf349da809"),
			"PSLS_FIELDNAME_Baseline3Finish"
		},
		{
			new Guid("e2013802-efec-4459-b516-7f1328cc511e"),
			"PSLS_FIELDNAME_Baseline4Finish"
		},
		{
			new Guid("f3fbfb01-70d4-46bc-835a-c60146377b24"),
			"PSLS_FIELDNAME_Baseline5Finish"
		},
		{
			new Guid("fce06a50-2f98-4d00-a6b3-79c4b98157f5"),
			"PSLS_FIELDNAME_Baseline6Finish"
		},
		{
			new Guid("9805f8d6-1ace-49ad-8760-5a6555fe7916"),
			"PSLS_FIELDNAME_Baseline7Finish"
		},
		{
			new Guid("5714c64e-65db-4b10-b1bd-833c8482c038"),
			"PSLS_FIELDNAME_Baseline8Finish"
		},
		{
			new Guid("85237523-1719-4245-9671-91edd89ee07d"),
			"PSLS_FIELDNAME_Baseline9Finish"
		},
		{
			new Guid("d466db42-c6a5-4c1c-b2f1-c4f594e9f246"),
			"PSLS_FIELDNAME_Baseline10Finish"
		},
		{
			ViewFieldUid.TaskBaselineStart,
			"PSLS_FIELDNAME_BaselineStart"
		},
		{
			new Guid("c8424756-0f3e-4143-a6b2-af4abc084af5"),
			"PSLS_FIELDNAME_Baseline1Start"
		},
		{
			new Guid("e3c4e56f-2d87-4cb5-a2b1-0092c036cdc9"),
			"PSLS_FIELDNAME_Baseline2Start"
		},
		{
			new Guid("808c67bd-183b-458b-861b-76326b4bac4e"),
			"PSLS_FIELDNAME_Baseline3Start"
		},
		{
			new Guid("134b737e-77d5-4978-a307-0216fdee15b5"),
			"PSLS_FIELDNAME_Baseline4Start"
		},
		{
			new Guid("72d5639a-c754-4568-85d4-94a7475059d6"),
			"PSLS_FIELDNAME_Baseline5Start"
		},
		{
			new Guid("6dd6b030-76d8-4596-b392-c32b9a375cb8"),
			"PSLS_FIELDNAME_Baseline6Start"
		},
		{
			new Guid("6e352fad-d35d-4e0d-92ac-a8ed121bc790"),
			"PSLS_FIELDNAME_Baseline7Start"
		},
		{
			new Guid("a18e87c7-bc69-4491-83fc-1847546c1b55"),
			"PSLS_FIELDNAME_Baseline8Start"
		},
		{
			new Guid("1286d8bf-5e5b-4e5a-9e25-8583401ceeb4"),
			"PSLS_FIELDNAME_Baseline9Start"
		},
		{
			new Guid("e3628018-8a0f-4060-8316-e6bdee32172f"),
			"PSLS_FIELDNAME_Baseline10Start"
		},
		{
			new Guid("480f7d85-6ed7-457a-a752-1afb22143ab2"),
			"PSLS_FIELDNAME_BaselineEstimatedFinish"
		},
		{
			new Guid("65626ed4-13a7-44e6-875c-27d526dc66ab"),
			"PSLS_FIELDNAME_Baseline1EstimatedFinish"
		},
		{
			new Guid("2d7021c2-aeb0-4614-9fd6-f998bf538bb6"),
			"PSLS_FIELDNAME_Baseline2EstimatedFinish"
		},
		{
			new Guid("c0d2737e-e8e5-4a71-aa37-3a32fa7e35cf"),
			"PSLS_FIELDNAME_Baseline3EstimatedFinish"
		},
		{
			new Guid("d6c71f34-06e6-4bbe-8dda-2dd5c1a2d00c"),
			"PSLS_FIELDNAME_Baseline4EstimatedFinish"
		},
		{
			new Guid("c3d9706a-8c36-4276-a7bd-6ae27ca4adec"),
			"PSLS_FIELDNAME_Baseline5EstimatedFinish"
		},
		{
			new Guid("b7f8c1ff-b53d-46fd-b010-ffc714e136cd"),
			"PSLS_FIELDNAME_Baseline6EstimatedFinish"
		},
		{
			new Guid("844cc703-2db9-412c-b2dd-6306a7dc92e2"),
			"PSLS_FIELDNAME_Baseline7EstimatedFinish"
		},
		{
			new Guid("28fba305-f99f-4651-8620-9293c42fa474"),
			"PSLS_FIELDNAME_Baseline8EstimatedFinish"
		},
		{
			new Guid("f1881f74-4a01-4335-a316-e4767f81f817"),
			"PSLS_FIELDNAME_Baseline9EstimatedFinish"
		},
		{
			new Guid("ccd61a14-d723-4eea-8ebe-166ba91ca0d3"),
			"PSLS_FIELDNAME_Baseline10EstimatedFinish"
		},
		{
			new Guid("74838dc3-1cfd-4e37-82f0-86c8fe50b9d4"),
			"PSLS_FIELDNAME_BaselineEstimatedStart"
		},
		{
			new Guid("b9b33f26-9a00-4821-8035-2c640e63663c"),
			"PSLS_FIELDNAME_Baseline1EstimatedStart"
		},
		{
			new Guid("864df14a-edef-4f4d-8770-fc4d103a534c"),
			"PSLS_FIELDNAME_Baseline2EstimatedStart"
		},
		{
			new Guid("7fac3ed5-f7af-4ac8-bdf4-342d36bcb741"),
			"PSLS_FIELDNAME_Baseline3EstimatedStart"
		},
		{
			new Guid("8b2e7569-7b4a-41ab-8a8d-9f1e5f791e13"),
			"PSLS_FIELDNAME_Baseline4EstimatedStart"
		},
		{
			new Guid("192ea064-0e5e-4161-95a3-8740d4e079b4"),
			"PSLS_FIELDNAME_Baseline5EstimatedStart"
		},
		{
			new Guid("e6aa20b0-dc18-4dbc-b70c-a605917989ea"),
			"PSLS_FIELDNAME_Baseline6EstimatedStart"
		},
		{
			new Guid("2ceb6f5f-e7bd-4fab-ac09-a9c65f95608b"),
			"PSLS_FIELDNAME_Baseline7EstimatedStart"
		},
		{
			new Guid("395bba93-8695-4df9-b5c9-5350fd40d70d"),
			"PSLS_FIELDNAME_Baseline8EstimatedStart"
		},
		{
			new Guid("f52c305f-66dc-4761-b0d6-3dd4bbbbe7d9"),
			"PSLS_FIELDNAME_Baseline9EstimatedStart"
		},
		{
			new Guid("62a80dcf-71e4-4edd-85c2-020e522ddc23"),
			"PSLS_FIELDNAME_Baseline10EstimatedStart"
		},
		{
			ViewFieldUid.TaskBaselineDeliverableFinish,
			"PSLS_FIELDNAME_BaselineCommitmentFinish"
		},
		{
			new Guid("1e0e6597-ca5d-4530-aebd-16afff372d82"),
			"PSLS_FIELDNAME_Baseline1CommitmentFinish"
		},
		{
			new Guid("365ba1a9-b49a-4abd-8968-39f77023c722"),
			"PSLS_FIELDNAME_Baseline2CommitmentFinish"
		},
		{
			new Guid("dc57c0c0-395d-483a-b4c1-1a1edc7a755d"),
			"PSLS_FIELDNAME_Baseline3CommitmentFinish"
		},
		{
			new Guid("1f66b165-335e-4535-86ec-48d693458dc9"),
			"PSLS_FIELDNAME_Baseline4CommitmentFinish"
		},
		{
			new Guid("4ad7c6da-edd6-4f25-bf0a-64917d45c58f"),
			"PSLS_FIELDNAME_Baseline5CommitmentFinish"
		},
		{
			new Guid("6a0f108f-76fd-43a1-b7aa-68d95b34b369"),
			"PSLS_FIELDNAME_Baseline6CommitmentFinish"
		},
		{
			new Guid("d35aa71a-4d27-4e57-a18a-a236406f64ae"),
			"PSLS_FIELDNAME_Baseline7CommitmentFinish"
		},
		{
			new Guid("c26bd5a6-2813-40da-ba3f-e36f03a7cffc"),
			"PSLS_FIELDNAME_Baseline8CommitmentFinish"
		},
		{
			new Guid("c0653f0d-114d-4c72-aa43-d5f04b1bbd1e"),
			"PSLS_FIELDNAME_Baseline9CommitmentFinish"
		},
		{
			new Guid("2ad6bee6-af04-44c4-9732-cf32d71daee0"),
			"PSLS_FIELDNAME_Baseline10CommitmentFinish"
		},
		{
			ViewFieldUid.TaskBaselineDeliverableStart,
			"PSLS_FIELDNAME_BaselineCommitmentStart"
		},
		{
			new Guid("06f36123-22de-4286-94dd-eeb6513d8c07"),
			"PSLS_FIELDNAME_Baseline1CommitmentStart"
		},
		{
			new Guid("2b2e3b34-4193-4a1e-b675-9d89bcbdd208"),
			"PSLS_FIELDNAME_Baseline2CommitmentStart"
		},
		{
			new Guid("2eeb55ef-4aeb-4bf9-a532-e7e5cc0e2aa5"),
			"PSLS_FIELDNAME_Baseline3CommitmentStart"
		},
		{
			new Guid("a2e83579-e344-4297-81d1-17142dc0cc14"),
			"PSLS_FIELDNAME_Baseline4CommitmentStart"
		},
		{
			new Guid("819c7694-8e10-4d14-9e4a-4943b779a783"),
			"PSLS_FIELDNAME_Baseline5CommitmentStart"
		},
		{
			new Guid("3b1eabca-6b10-4d96-bbc3-9ea12100b9d6"),
			"PSLS_FIELDNAME_Baseline6CommitmentStart"
		},
		{
			new Guid("37205b93-ecdd-4621-a6da-348f47830f6c"),
			"PSLS_FIELDNAME_Baseline7CommitmentStart"
		},
		{
			new Guid("7afd6cde-0455-4877-890b-7cf91355ea0c"),
			"PSLS_FIELDNAME_Baseline8CommitmentStart"
		},
		{
			new Guid("02f46df5-020c-4fb2-8b8b-28c5ed1c10d0"),
			"PSLS_FIELDNAME_Baseline9CommitmentStart"
		},
		{
			new Guid("a292a726-061e-459d-978e-fd9aaadfc967"),
			"PSLS_FIELDNAME_Baseline10CommitmentStart"
		},
		{
			ViewFieldUid.TaskBaselineWork,
			"PSLS_FIELDNAME_BaselineWork"
		},
		{
			new Guid("7152813d-6bbf-45d9-a254-aec18dd51699"),
			"PSLS_FIELDNAME_Baseline1Work"
		},
		{
			new Guid("78cdeec8-8e3d-483d-99ac-96d3b61e4bb5"),
			"PSLS_FIELDNAME_Baseline2Work"
		},
		{
			new Guid("6bc2fbb6-5af8-45c6-8962-9b881bfa76c4"),
			"PSLS_FIELDNAME_Baseline3Work"
		},
		{
			new Guid("4d56f9e2-fbfc-4f8b-a252-01979fcf3989"),
			"PSLS_FIELDNAME_Baseline4Work"
		},
		{
			new Guid("5a181ac9-f480-4342-9abf-9e459a01bb26"),
			"PSLS_FIELDNAME_Baseline5Work"
		},
		{
			new Guid("ede7c06e-f5bc-4a90-acee-923bc2c851ad"),
			"PSLS_FIELDNAME_Baseline6Work"
		},
		{
			new Guid("19d3ea54-f7fb-4991-ab34-59e4d0e334e6"),
			"PSLS_FIELDNAME_Baseline7Work"
		},
		{
			new Guid("7b89a8b0-5f17-4635-a40c-67108744a607"),
			"PSLS_FIELDNAME_Baseline8Work"
		},
		{
			new Guid("567c668d-d638-49c0-b977-8c61144bad72"),
			"PSLS_FIELDNAME_Baseline9Work"
		},
		{
			new Guid("b606cf7b-93ce-454b-8bab-cd0b0c2d4f01"),
			"PSLS_FIELDNAME_Baseline10Work"
		},
		{
			new Guid("d8feec81-e0fc-4285-bd6d-e7e483aa472b"),
			"PSLS_FIELDNAME_BaselineBudgetWork"
		},
		{
			new Guid("a65c9f87-6fdc-4c9b-a0ed-d5dc7378e0b1"),
			"PSLS_FIELDNAME_Baseline1BudgetWork"
		},
		{
			new Guid("6fa75f32-a8bb-4ef5-8109-46008f466360"),
			"PSLS_FIELDNAME_Baseline2BudgetWork"
		},
		{
			new Guid("85b8503c-36db-4cce-85f9-4a3e721b8899"),
			"PSLS_FIELDNAME_Baseline3BudgetWork"
		},
		{
			new Guid("9b1c0f1a-a9fd-4dbb-a920-e5f704cedf6c"),
			"PSLS_FIELDNAME_Baseline4BudgetWork"
		},
		{
			new Guid("bded1d31-37a6-438c-b194-6262ea51d00a"),
			"PSLS_FIELDNAME_Baseline5BudgetWork"
		},
		{
			new Guid("12d99af6-a9b3-41c9-891d-b11c3c55f992"),
			"PSLS_FIELDNAME_Baseline6BudgetWork"
		},
		{
			new Guid("54b663eb-21e9-4e24-a254-088dcb79b6a8"),
			"PSLS_FIELDNAME_Baseline7BudgetWork"
		},
		{
			new Guid("ce4a8bec-52e9-41ab-bfb0-ed2552e1e0f2"),
			"PSLS_FIELDNAME_Baseline8BudgetWork"
		},
		{
			new Guid("6289e119-d96a-47f3-9837-d29c2df149f8"),
			"PSLS_FIELDNAME_Baseline9BudgetWork"
		},
		{
			new Guid("71be7943-b99d-4eef-9fa1-ede6dd59b04a"),
			"PSLS_FIELDNAME_Baseline10BudgetWork"
		},
		{
			new Guid("468fa259-899f-4254-a0a8-3caca106a7d6"),
			"PSLS_FIELDNAME_BaselineBudgetCost"
		},
		{
			new Guid("8869392a-fd71-435b-a540-428e7c8c9120"),
			"PSLS_FIELDNAME_Baseline1BudgetCost"
		},
		{
			new Guid("005b37c3-fe3f-49f2-96c3-167c94af3a4e"),
			"PSLS_FIELDNAME_Baseline2BudgetCost"
		},
		{
			new Guid("ce589284-f6a5-4c2e-b35f-61e712e9a7fc"),
			"PSLS_FIELDNAME_Baseline3BudgetCost"
		},
		{
			new Guid("4c33e4df-e91d-4001-8122-5390c783f013"),
			"PSLS_FIELDNAME_Baseline4BudgetCost"
		},
		{
			new Guid("ff37bfc9-ad49-4818-83d1-38308b0732c4"),
			"PSLS_FIELDNAME_Baseline5BudgetCost"
		},
		{
			new Guid("aada355a-cb15-4805-a78e-730217c01fd4"),
			"PSLS_FIELDNAME_Baseline6BudgetCost"
		},
		{
			new Guid("e1acfbfc-fa7b-427f-8dfd-df4e80140c76"),
			"PSLS_FIELDNAME_Baseline7BudgetCost"
		},
		{
			new Guid("65ae626e-e757-4acf-8a7d-9817be60d1c7"),
			"PSLS_FIELDNAME_Baseline8BudgetCost"
		},
		{
			new Guid("3ae56415-c20e-42cd-836a-0dd6aee0b48d"),
			"PSLS_FIELDNAME_Baseline9BudgetCost"
		},
		{
			new Guid("cb08a50e-57fa-44b4-999c-325795974a21"),
			"PSLS_FIELDNAME_Baseline10BudgetCost"
		},
		{
			ViewFieldUid.BaselineFinish,
			"PSLS_FIELDNAME_BaselineFinish"
		},
		{
			ViewFieldUid.Baseline1Finish,
			"PSLS_FIELDNAME_Baseline1Finish"
		},
		{
			ViewFieldUid.Baseline2Finish,
			"PSLS_FIELDNAME_Baseline2Finish"
		},
		{
			ViewFieldUid.Baseline3Finish,
			"PSLS_FIELDNAME_Baseline3Finish"
		},
		{
			ViewFieldUid.Baseline4Finish,
			"PSLS_FIELDNAME_Baseline4Finish"
		},
		{
			ViewFieldUid.Baseline5Finish,
			"PSLS_FIELDNAME_Baseline5Finish"
		},
		{
			ViewFieldUid.Baseline6Finish,
			"PSLS_FIELDNAME_Baseline6Finish"
		},
		{
			ViewFieldUid.Baseline7Finish,
			"PSLS_FIELDNAME_Baseline7Finish"
		},
		{
			ViewFieldUid.Baseline8Finish,
			"PSLS_FIELDNAME_Baseline8Finish"
		},
		{
			ViewFieldUid.Baseline9Finish,
			"PSLS_FIELDNAME_Baseline9Finish"
		},
		{
			ViewFieldUid.Baseline10Finish,
			"PSLS_FIELDNAME_Baseline10Finish"
		},
		{
			ViewFieldUid.BaselineWork,
			"PSLS_FIELDNAME_BaselineWork"
		},
		{
			ViewFieldUid.Baseline1Work,
			"PSLS_FIELDNAME_Baseline1Work"
		},
		{
			ViewFieldUid.Baseline2Work,
			"PSLS_FIELDNAME_Baseline2Work"
		},
		{
			ViewFieldUid.Baseline3Work,
			"PSLS_FIELDNAME_Baseline3Work"
		},
		{
			ViewFieldUid.Baseline4Work,
			"PSLS_FIELDNAME_Baseline4Work"
		},
		{
			ViewFieldUid.Baseline5Work,
			"PSLS_FIELDNAME_Baseline5Work"
		},
		{
			ViewFieldUid.Baseline6Work,
			"PSLS_FIELDNAME_Baseline6Work"
		},
		{
			ViewFieldUid.Baseline7Work,
			"PSLS_FIELDNAME_Baseline7Work"
		},
		{
			ViewFieldUid.Baseline8Work,
			"PSLS_FIELDNAME_Baseline8Work"
		},
		{
			ViewFieldUid.Baseline9Work,
			"PSLS_FIELDNAME_Baseline9Work"
		},
		{
			ViewFieldUid.Baseline10Work,
			"PSLS_FIELDNAME_Baseline10Work"
		},
		{
			ViewFieldUid.BaselineCost,
			"PSLS_FIELDNAME_BaselineCost"
		},
		{
			ViewFieldUid.Baseline1Cost,
			"PSLS_FIELDNAME_Baseline1Cost"
		},
		{
			ViewFieldUid.Baseline2Cost,
			"PSLS_FIELDNAME_Baseline2Cost"
		},
		{
			ViewFieldUid.Baseline3Cost,
			"PSLS_FIELDNAME_Baseline3Cost"
		},
		{
			ViewFieldUid.Baseline4Cost,
			"PSLS_FIELDNAME_Baseline4Cost"
		},
		{
			ViewFieldUid.Baseline5Cost,
			"PSLS_FIELDNAME_Baseline5Cost"
		},
		{
			ViewFieldUid.Baseline6Cost,
			"PSLS_FIELDNAME_Baseline6Cost"
		},
		{
			ViewFieldUid.Baseline7Cost,
			"PSLS_FIELDNAME_Baseline7Cost"
		},
		{
			ViewFieldUid.Baseline8Cost,
			"PSLS_FIELDNAME_Baseline8Cost"
		},
		{
			ViewFieldUid.Baseline9Cost,
			"PSLS_FIELDNAME_Baseline9Cost"
		},
		{
			ViewFieldUid.Baseline10Cost,
			"PSLS_FIELDNAME_Baseline10Cost"
		},
		{
			ViewFieldUid.BaselineStart,
			"PSLS_FIELDNAME_BaselineStart"
		},
		{
			ViewFieldUid.Baseline1Start,
			"PSLS_FIELDNAME_Baseline1Start"
		},
		{
			ViewFieldUid.Baseline2Start,
			"PSLS_FIELDNAME_Baseline2Start"
		},
		{
			ViewFieldUid.Baseline3Start,
			"PSLS_FIELDNAME_Baseline3Start"
		},
		{
			ViewFieldUid.Baseline4Start,
			"PSLS_FIELDNAME_Baseline4Start"
		},
		{
			ViewFieldUid.Baseline5Start,
			"PSLS_FIELDNAME_Baseline5Start"
		},
		{
			ViewFieldUid.Baseline6Start,
			"PSLS_FIELDNAME_Baseline6Start"
		},
		{
			ViewFieldUid.Baseline7Start,
			"PSLS_FIELDNAME_Baseline7Start"
		},
		{
			ViewFieldUid.Baseline8Start,
			"PSLS_FIELDNAME_Baseline8Start"
		},
		{
			ViewFieldUid.Baseline9Start,
			"PSLS_FIELDNAME_Baseline9Start"
		},
		{
			ViewFieldUid.Baseline10Start,
			"PSLS_FIELDNAME_Baseline10Start"
		},
		{
			new Guid("dc95d962-0e09-4812-b778-52ac802f395d"),
			"PSLS_FIELDNAME_BaselineCost"
		},
		{
			new Guid("7aa74c40-c8c3-4037-974b-276712b34292"),
			"PSLS_FIELDNAME_Baseline1Cost"
		},
		{
			new Guid("10b92c1d-a60e-4a0e-b14c-79b1b4be04c8"),
			"PSLS_FIELDNAME_Baseline2Cost"
		},
		{
			new Guid("d7d93c1f-ccc2-4382-b9b4-ffedde1aad2d"),
			"PSLS_FIELDNAME_Baseline3Cost"
		},
		{
			new Guid("fa12324b-91dd-4b75-981b-31ac36229dbb"),
			"PSLS_FIELDNAME_Baseline4Cost"
		},
		{
			new Guid("7246dcbb-3c7e-44ff-a162-eacdcaea3da1"),
			"PSLS_FIELDNAME_Baseline5Cost"
		},
		{
			new Guid("d9b6c845-897f-46ed-a47e-e5c611d73e54"),
			"PSLS_FIELDNAME_Baseline6Cost"
		},
		{
			new Guid("929c27ac-beea-49c8-a4e0-52d008f24b3c"),
			"PSLS_FIELDNAME_Baseline7Cost"
		},
		{
			new Guid("f2b0d067-5800-480e-8652-1a0cf6a4d0a9"),
			"PSLS_FIELDNAME_Baseline8Cost"
		},
		{
			new Guid("fdbfe591-29cb-4f37-b78f-1187a70fc174"),
			"PSLS_FIELDNAME_Baseline9Cost"
		},
		{
			new Guid("f8bbdf96-d96e-442f-be3e-8e034c968048"),
			"PSLS_FIELDNAME_Baseline10Cost"
		},
		{
			new Guid("8d76a84c-62e2-43b6-a962-0de46780ba72"),
			"PSLS_FIELDNAME_BaselineWork"
		},
		{
			new Guid("2bddd74b-f89e-4111-bdc2-e80d99c6e9c1"),
			"PSLS_FIELDNAME_Baseline1Work"
		},
		{
			new Guid("e2f905cb-b972-4e81-b76b-6ecf12488586"),
			"PSLS_FIELDNAME_Baseline2Work"
		},
		{
			new Guid("4b7e15b4-3099-4ace-b368-321ee296a2a4"),
			"PSLS_FIELDNAME_Baseline3Work"
		},
		{
			new Guid("c0039a16-6b9c-43c1-86f7-261194a11be9"),
			"PSLS_FIELDNAME_Baseline4Work"
		},
		{
			new Guid("1fd41ce9-14da-4ac8-852b-c5ae6b9e3b06"),
			"PSLS_FIELDNAME_Baseline5Work"
		},
		{
			new Guid("15335b38-3e8d-416d-98b6-d61ed64fd9f7"),
			"PSLS_FIELDNAME_Baseline6Work"
		},
		{
			new Guid("0e3e22f1-687e-4955-bdfc-6611632eafc9"),
			"PSLS_FIELDNAME_Baseline7Work"
		},
		{
			new Guid("9e85db65-78ae-4804-9e8b-6eb9e1463977"),
			"PSLS_FIELDNAME_Baseline8Work"
		},
		{
			new Guid("da91ecf9-7580-4e4d-8e66-2e23f280043d"),
			"PSLS_FIELDNAME_Baseline9Work"
		},
		{
			new Guid("6a7b4158-2037-406f-8e26-88406133906b"),
			"PSLS_FIELDNAME_Baseline10Work"
		},
		{
			new Guid("1d38cf5f-5b7a-40d7-a41d-bdb6fa45db17"),
			"PSLS_FIELDNAME_BaselineBudgetWork"
		},
		{
			new Guid("e4004e50-0ce7-4387-906b-761f90995466"),
			"PSLS_FIELDNAME_Baseline1BudgetWork"
		},
		{
			new Guid("5efb6e77-eb8e-4c7e-86be-989ba48fdef2"),
			"PSLS_FIELDNAME_Baseline2BudgetWork"
		},
		{
			new Guid("673e4daa-d7a1-4577-8dcb-2846e26f9555"),
			"PSLS_FIELDNAME_Baseline3BudgetWork"
		},
		{
			new Guid("f68df9c0-5774-4922-b8b5-f654a8de2203"),
			"PSLS_FIELDNAME_Baseline4BudgetWork"
		},
		{
			new Guid("e0d45bf6-3734-4c62-8d1e-829f1ed8c5b0"),
			"PSLS_FIELDNAME_Baseline5BudgetWork"
		},
		{
			new Guid("7dcbba96-f328-4ff7-ae67-4ec211c4d22e"),
			"PSLS_FIELDNAME_Baseline6BudgetWork"
		},
		{
			new Guid("79fa0c25-5c4e-4646-a2a3-b23c172e2663"),
			"PSLS_FIELDNAME_Baseline7BudgetWork"
		},
		{
			new Guid("fd56f574-f21b-4998-9739-56e5410370fc"),
			"PSLS_FIELDNAME_Baseline8BudgetWork"
		},
		{
			new Guid("fb8c0e67-7f78-48f9-9651-82d7fa65b889"),
			"PSLS_FIELDNAME_Baseline9BudgetWork"
		},
		{
			new Guid("2e8b6ab1-ace8-46c9-8859-8ab9d533613d"),
			"PSLS_FIELDNAME_Baseline10BudgetWork"
		},
		{
			new Guid("3001c182-1dbc-4aa4-b684-c095fdb6bf8c"),
			"PSLS_FIELDNAME_BaselineBudgetCost"
		},
		{
			new Guid("16fe8af0-5ac1-467a-9758-42dc78f2ea71"),
			"PSLS_FIELDNAME_Baseline1BudgetCost"
		},
		{
			new Guid("d6831a1a-0d05-4960-8f13-b985ecb6a133"),
			"PSLS_FIELDNAME_Baseline2BudgetCost"
		},
		{
			new Guid("f3d15598-d023-485b-85f6-12f1a9cd1423"),
			"PSLS_FIELDNAME_Baseline3BudgetCost"
		},
		{
			new Guid("eb109bd7-7aa9-49c3-be4d-7629052ae710"),
			"PSLS_FIELDNAME_Baseline4BudgetCost"
		},
		{
			new Guid("48a61e10-2078-44f8-98b1-849554cb73b5"),
			"PSLS_FIELDNAME_Baseline5BudgetCost"
		},
		{
			new Guid("96d9a2ed-537b-495e-8323-a1b6ad7711d2"),
			"PSLS_FIELDNAME_Baseline6BudgetCost"
		},
		{
			new Guid("89794c5d-2eaa-4577-ae98-38cb6a0bd006"),
			"PSLS_FIELDNAME_Baseline7BudgetCost"
		},
		{
			new Guid("d8a5c6e9-e9d3-4b73-8060-0eecc98f37bf"),
			"PSLS_FIELDNAME_Baseline8BudgetCost"
		},
		{
			new Guid("84969c8a-4c36-45d1-be23-8b10204e9484"),
			"PSLS_FIELDNAME_Baseline9BudgetCost"
		},
		{
			new Guid("c631e13e-4c9b-488e-88b4-df651f61f2a1"),
			"PSLS_FIELDNAME_Baseline10BudgetCost"
		},
		{
			ViewFieldUid.DurationEstimated1,
			"PSLS_FIELDNAME_Duration1Estimated"
		},
		{
			ViewFieldUid.DurationEstimated10,
			"PSLS_FIELDNAME_Duration10Estimated"
		},
		{
			ViewFieldUid.DurationEstimated2,
			"PSLS_FIELDNAME_Duration2Estimated"
		},
		{
			ViewFieldUid.DurationEstimated3,
			"PSLS_FIELDNAME_Duration3Estimated"
		},
		{
			ViewFieldUid.DurationEstimated4,
			"PSLS_FIELDNAME_Duration4Estimated"
		},
		{
			ViewFieldUid.DurationEstimated5,
			"PSLS_FIELDNAME_Duration5Estimated"
		},
		{
			ViewFieldUid.DurationEstimated6,
			"PSLS_FIELDNAME_Duration6Estimated"
		},
		{
			ViewFieldUid.DurationEstimated7,
			"PSLS_FIELDNAME_Duration7Estimated"
		},
		{
			ViewFieldUid.DurationEstimated8,
			"PSLS_FIELDNAME_Duration8Estimated"
		},
		{
			ViewFieldUid.DurationEstimated9,
			"PSLS_FIELDNAME_Duration9Estimated"
		},
		{
			ViewConstants.TimeViewProjectNameUID,
			"PSLS_FIELDNAME_TimesheetLine_ProjectName"
		},
		{
			ViewConstants.TimeViewTaskNameUID,
			"PSLS_FIELDNAME_TimesheetLine_TaskName"
		},
		{
			ViewConstants.TimeViewCommentUID,
			"PSLS_FIELDNAME_TimesheetLine_Comment"
		},
		{
			ViewConstants.TimeViewClassNameUID,
			"PSLS_FIELDNAME_TimesheetLine_ClassName"
		},
		{
			ViewFieldUid.ProcessStatus,
			"PSLS_FIELDNAME_TimesheetLine_Status"
		},
		{
			ViewFieldUid.LineStatusManager,
			"PSLS_FIELDNAME_TimesheetLine_StatusManager"
		},
		{
			ViewConstants.TimeViewTaskHierarchyUID,
			"PSLS_FIELDNAME_TimesheetLine_TaskHierarchy"
		},
		{
			ViewConstants.MyWorkTaskHierarchyUID,
			"PSLS_FIELDNAME_TimesheetLine_TaskHierarchy"
		},
		{
			new Guid("32d03b8d-839a-4d05-86d7-b7bbe8afe74a"),
			"PSLS_FIELDNAME_EnterpriseTaskCost1"
		},
		{
			new Guid("a3387364-8319-4d7a-8bff-e8acd3b988d0"),
			"PSLS_FIELDNAME_EnterpriseTaskCost2"
		},
		{
			new Guid("df59a991-4302-492c-bdce-5b41023a4967"),
			"PSLS_FIELDNAME_EnterpriseTaskCost3"
		},
		{
			new Guid("c1621ef7-d9c6-4f28-9216-9ac0b1bc35f4"),
			"PSLS_FIELDNAME_EnterpriseTaskCost4"
		},
		{
			new Guid("ef4093ca-6c32-4a29-b1e4-c5056f85785d"),
			"PSLS_FIELDNAME_EnterpriseTaskCost5"
		},
		{
			new Guid("10b51f37-a127-43bf-8c94-256e7b3096ce"),
			"PSLS_FIELDNAME_EnterpriseTaskCost6"
		},
		{
			new Guid("a7d25518-bf10-462b-adee-6aa9ea5c2c04"),
			"PSLS_FIELDNAME_EnterpriseTaskCost7"
		},
		{
			new Guid("60c2c9c4-4f81-464b-b73c-69531e24dcc4"),
			"PSLS_FIELDNAME_EnterpriseTaskCost8"
		},
		{
			new Guid("af269e70-2b65-43bc-a1d5-946b461c290a"),
			"PSLS_FIELDNAME_EnterpriseTaskCost9"
		},
		{
			new Guid("a05831ba-94a5-4439-9dfe-0005dbd5aa49"),
			"PSLS_FIELDNAME_EnterpriseTaskCost10"
		},
		{
			new Guid("c9d6ed19-6442-45e3-84a6-155cb41d3ee8"),
			"PSLS_FIELDNAME_EnterpriseTaskDate1"
		},
		{
			new Guid("2540bcb2-ccb7-4224-8ce4-e00fd22436d1"),
			"PSLS_FIELDNAME_EnterpriseTaskDate2"
		},
		{
			new Guid("a46363a6-ee12-4af3-9636-03081b29c2b0"),
			"PSLS_FIELDNAME_EnterpriseTaskDate3"
		},
		{
			new Guid("30e24e30-18cd-45ac-9bc9-187b222f4e83"),
			"PSLS_FIELDNAME_EnterpriseTaskDate4"
		},
		{
			new Guid("ce052246-0ad9-441f-a5d7-d2d14569ce35"),
			"PSLS_FIELDNAME_EnterpriseTaskDate5"
		},
		{
			new Guid("d25b27ef-8cb8-4218-9237-a150cffdb563"),
			"PSLS_FIELDNAME_EnterpriseTaskDate6"
		},
		{
			new Guid("4eb4af7d-3884-4430-bfb7-782b1e4e6727"),
			"PSLS_FIELDNAME_EnterpriseTaskDate7"
		},
		{
			new Guid("5d56fb48-86ff-4509-8926-f530ef315755"),
			"PSLS_FIELDNAME_EnterpriseTaskDate8"
		},
		{
			new Guid("6350dc3f-a952-494d-8f12-96a4d45b7e4e"),
			"PSLS_FIELDNAME_EnterpriseTaskDate9"
		},
		{
			new Guid("8097dd8b-bb24-4543-8071-c4ca03f4f065"),
			"PSLS_FIELDNAME_EnterpriseTaskDate10"
		},
		{
			new Guid("e14996e1-0f4d-4862-b913-e187f77386c6"),
			"PSLS_FIELDNAME_EnterpriseTaskDate11"
		},
		{
			new Guid("8af7339b-9c0c-4258-9e79-d6ed24e8d479"),
			"PSLS_FIELDNAME_EnterpriseTaskDate12"
		},
		{
			new Guid("25052eb3-6e01-4274-9a1a-9d26145640eb"),
			"PSLS_FIELDNAME_EnterpriseTaskDate13"
		},
		{
			new Guid("8c3eae43-fae4-4e82-b8f4-22f26a82729b"),
			"PSLS_FIELDNAME_EnterpriseTaskDate14"
		},
		{
			new Guid("552d8ff9-eb4a-41d0-8e91-ee1cfa15b29d"),
			"PSLS_FIELDNAME_EnterpriseTaskDate15"
		},
		{
			new Guid("7ae8897d-0d51-40a5-add0-805d75e82cb3"),
			"PSLS_FIELDNAME_EnterpriseTaskDate16"
		},
		{
			new Guid("a2788ccb-d3da-4a86-abc7-a5478083b2eb"),
			"PSLS_FIELDNAME_EnterpriseTaskDate17"
		},
		{
			new Guid("68359c41-7516-44db-8a7c-1a4e240c466f"),
			"PSLS_FIELDNAME_EnterpriseTaskDate18"
		},
		{
			new Guid("5f4f5c92-fd5a-42f2-abf8-6f3c111efc5c"),
			"PSLS_FIELDNAME_EnterpriseTaskDate19"
		},
		{
			new Guid("269d1cdd-f6f1-413b-859a-b81efe1a3bab"),
			"PSLS_FIELDNAME_EnterpriseTaskDate20"
		},
		{
			new Guid("c192c92a-4cab-427d-9787-91642f3d20f0"),
			"PSLS_FIELDNAME_EnterpriseTaskDate21"
		},
		{
			new Guid("a553cbfa-60e4-40ce-aef5-a3ed65f45d02"),
			"PSLS_FIELDNAME_EnterpriseTaskDate22"
		},
		{
			new Guid("04c44bb6-4296-4a37-acea-23691f74eb2c"),
			"PSLS_FIELDNAME_EnterpriseTaskDate23"
		},
		{
			new Guid("e1686371-68d6-45d3-a60e-a746ea82e363"),
			"PSLS_FIELDNAME_EnterpriseTaskDate24"
		},
		{
			new Guid("998e1194-f5e8-4329-b7ca-e438ae21038f"),
			"PSLS_FIELDNAME_EnterpriseTaskDate25"
		},
		{
			new Guid("f203418c-fa60-4f9c-b866-9dec14eb8b01"),
			"PSLS_FIELDNAME_EnterpriseTaskDate26"
		},
		{
			new Guid("82b08cf2-89cb-4f51-b454-8b6700799c06"),
			"PSLS_FIELDNAME_EnterpriseTaskDate27"
		},
		{
			new Guid("7e4ec893-a6c0-4e19-a5d3-ce6ad2b39b7c"),
			"PSLS_FIELDNAME_EnterpriseTaskDate28"
		},
		{
			new Guid("1a810fb8-f509-42ba-8393-454d6b9cccf0"),
			"PSLS_FIELDNAME_EnterpriseTaskDate29"
		},
		{
			new Guid("ad0efdc1-90e0-41c6-a6ae-d0087e7cbc6f"),
			"PSLS_FIELDNAME_EnterpriseTaskDate30"
		},
		{
			new Guid("d994869b-db34-4f83-8113-3258f4a698a7"),
			"PSLS_FIELDNAME_EnterpriseTaskDuration1"
		},
		{
			new Guid("c90c78df-2df9-4f2b-99fc-5deabd74efff"),
			"PSLS_FIELDNAME_EnterpriseTaskDuration2"
		},
		{
			new Guid("99ce55aa-5e77-4333-bd09-f87bcd310add"),
			"PSLS_FIELDNAME_EnterpriseTaskDuration3"
		},
		{
			new Guid("70cbb335-1e7e-4ead-a797-8560e26a4919"),
			"PSLS_FIELDNAME_EnterpriseTaskDuration4"
		},
		{
			new Guid("d84e07c7-c5b0-458d-8664-a2b93f23f381"),
			"PSLS_FIELDNAME_EnterpriseTaskDuration5"
		},
		{
			new Guid("82f7379b-0021-4874-af14-05c85a026b54"),
			"PSLS_FIELDNAME_EnterpriseTaskDuration6"
		},
		{
			new Guid("779f3c27-d91d-4658-93e8-7e2edc5459fd"),
			"PSLS_FIELDNAME_EnterpriseTaskDuration7"
		},
		{
			new Guid("08648900-2292-457c-9f2a-376d837fa857"),
			"PSLS_FIELDNAME_EnterpriseTaskDuration8"
		},
		{
			new Guid("e4e51f3f-232c-4e3a-8d8f-3d2c1abd74b8"),
			"PSLS_FIELDNAME_EnterpriseTaskDuration9"
		},
		{
			new Guid("ce2d2bfd-526c-4628-8f50-a05564529c15"),
			"PSLS_FIELDNAME_EnterpriseTaskDuration10"
		},
		{
			new Guid("985e42cd-0b85-4c7c-8e24-8b51a2b30c2d"),
			"PSLS_FIELDNAME_EnterpriseTaskFlag1"
		},
		{
			new Guid("ea7ea1e8-da55-473c-ac4e-12b2b5e93cab"),
			"PSLS_FIELDNAME_EnterpriseTaskFlag2"
		},
		{
			new Guid("5639084d-27f9-4365-846c-14822924a5d0"),
			"PSLS_FIELDNAME_EnterpriseTaskFlag3"
		},
		{
			new Guid("fea48022-6b89-4ff0-b8c0-db212929dd1b"),
			"PSLS_FIELDNAME_EnterpriseTaskFlag4"
		},
		{
			new Guid("c439d0c0-7fb3-4ec5-9322-394e112b85be"),
			"PSLS_FIELDNAME_EnterpriseTaskFlag5"
		},
		{
			new Guid("954660a6-7a8b-4cc3-a3fc-1b0fe6deaad3"),
			"PSLS_FIELDNAME_EnterpriseTaskFlag6"
		},
		{
			new Guid("4105ba6a-922c-41ab-9f38-1093e98b693c"),
			"PSLS_FIELDNAME_EnterpriseTaskFlag7"
		},
		{
			new Guid("4c73c1f7-700b-41cd-8867-4b83fb2de085"),
			"PSLS_FIELDNAME_EnterpriseTaskFlag8"
		},
		{
			new Guid("7560d1f9-8e18-4e8a-bea8-f78acfeee04e"),
			"PSLS_FIELDNAME_EnterpriseTaskFlag9"
		},
		{
			new Guid("491919d7-ad7e-453f-8318-4760e51ea729"),
			"PSLS_FIELDNAME_EnterpriseTaskFlag10"
		},
		{
			new Guid("2ef35c95-33d6-4f53-94d4-f0b644ce7663"),
			"PSLS_FIELDNAME_EnterpriseTaskFlag11"
		},
		{
			new Guid("9a977ce7-03d2-4006-859f-0e8a92378640"),
			"PSLS_FIELDNAME_EnterpriseTaskFlag12"
		},
		{
			new Guid("b5423dbf-b1ca-43bc-be7f-f790c26dfc94"),
			"PSLS_FIELDNAME_EnterpriseTaskFlag13"
		},
		{
			new Guid("8b9bf1cb-34cc-470d-818a-057f84fc4c73"),
			"PSLS_FIELDNAME_EnterpriseTaskFlag14"
		},
		{
			new Guid("d38d1b7e-4670-4b62-81c6-f2f439ee6a6a"),
			"PSLS_FIELDNAME_EnterpriseTaskFlag15"
		},
		{
			new Guid("45332f99-cc4e-4c9c-8331-de237e8fdb89"),
			"PSLS_FIELDNAME_EnterpriseTaskFlag16"
		},
		{
			new Guid("b90004de-189d-4a6f-8ba4-6ef0d853d28d"),
			"PSLS_FIELDNAME_EnterpriseTaskFlag17"
		},
		{
			new Guid("e5006d2a-21a2-4be9-8f56-d6f86c81bf47"),
			"PSLS_FIELDNAME_EnterpriseTaskFlag18"
		},
		{
			new Guid("7dcc32ed-c157-405b-8232-3f42f08c3437"),
			"PSLS_FIELDNAME_EnterpriseTaskFlag19"
		},
		{
			new Guid("3998892c-7d01-486d-83fe-468636219d78"),
			"PSLS_FIELDNAME_EnterpriseTaskFlag20"
		},
		{
			new Guid("12b16dc8-f281-4aaf-ae0e-2c883aba427a"),
			"PSLS_FIELDNAME_EnterpriseTaskNumber1"
		},
		{
			new Guid("a3c42dd9-82df-4ec8-8571-4b741130746c"),
			"PSLS_FIELDNAME_EnterpriseTaskNumber2"
		},
		{
			new Guid("1ce97a34-d8b2-47c0-8a7c-ec630155ebd7"),
			"PSLS_FIELDNAME_EnterpriseTaskNumber3"
		},
		{
			new Guid("caae5f6e-f273-4b95-bca3-630a424148ec"),
			"PSLS_FIELDNAME_EnterpriseTaskNumber4"
		},
		{
			new Guid("0af11d36-b071-4a32-b4fd-4ea15ecbb77b"),
			"PSLS_FIELDNAME_EnterpriseTaskNumber5"
		},
		{
			new Guid("0b908d00-b2b5-4341-95cc-ea368aebbcf0"),
			"PSLS_FIELDNAME_EnterpriseTaskNumber6"
		},
		{
			new Guid("31054495-bee3-4f7e-ac4c-189baf2f918f"),
			"PSLS_FIELDNAME_EnterpriseTaskNumber7"
		},
		{
			new Guid("681400df-a46d-4a23-928b-00dc4a5b47c9"),
			"PSLS_FIELDNAME_EnterpriseTaskNumber8"
		},
		{
			new Guid("7b258b74-0a20-4882-aaa1-cbdf4d76747c"),
			"PSLS_FIELDNAME_EnterpriseTaskNumber9"
		},
		{
			new Guid("ef7e0066-d0ee-42f3-9838-02acd788e21c"),
			"PSLS_FIELDNAME_EnterpriseTaskNumber10"
		},
		{
			new Guid("34d36cdb-76db-4771-9464-02baaa719c76"),
			"PSLS_FIELDNAME_EnterpriseTaskNumber11"
		},
		{
			new Guid("c2f8696b-9bd7-498c-bfc5-3d6a1cf7afe9"),
			"PSLS_FIELDNAME_EnterpriseTaskNumber12"
		},
		{
			new Guid("8e5e5124-3443-41d5-be80-ca2cdb7e9ffd"),
			"PSLS_FIELDNAME_EnterpriseTaskNumber13"
		},
		{
			new Guid("9b9f602b-a0a4-40fc-8472-5f872b6803cb"),
			"PSLS_FIELDNAME_EnterpriseTaskNumber14"
		},
		{
			new Guid("42f4f6c2-ed69-48d7-a968-75328770a2fa"),
			"PSLS_FIELDNAME_EnterpriseTaskNumber15"
		},
		{
			new Guid("046408c9-d6d0-4ea2-aa50-ba0848a450e5"),
			"PSLS_FIELDNAME_EnterpriseTaskNumber16"
		},
		{
			new Guid("09dfdd42-5912-4b77-b602-963615c6f8cb"),
			"PSLS_FIELDNAME_EnterpriseTaskNumber17"
		},
		{
			new Guid("5907e99b-6121-414d-adca-54e904ec7a02"),
			"PSLS_FIELDNAME_EnterpriseTaskNumber18"
		},
		{
			new Guid("46e36153-bb11-48ef-ac13-04596ee91a4d"),
			"PSLS_FIELDNAME_EnterpriseTaskNumber19"
		},
		{
			new Guid("524a80bf-42f1-4128-bd31-983cfa50893c"),
			"PSLS_FIELDNAME_EnterpriseTaskNumber20"
		},
		{
			new Guid("fbe46bcf-cd9c-4b36-b492-efeb6f19ae26"),
			"PSLS_FIELDNAME_EnterpriseTaskNumber21"
		},
		{
			new Guid("9ab1defa-8e8f-4561-b443-65a22f02197f"),
			"PSLS_FIELDNAME_EnterpriseTaskNumber22"
		},
		{
			new Guid("cae967c1-2a2e-48e0-9a8a-d23162951f01"),
			"PSLS_FIELDNAME_EnterpriseTaskNumber23"
		},
		{
			new Guid("996cd5c3-fabf-41a7-abae-84cc99aef02f"),
			"PSLS_FIELDNAME_EnterpriseTaskNumber24"
		},
		{
			new Guid("113e2545-1b0b-43f8-9fb0-741975509d1d"),
			"PSLS_FIELDNAME_EnterpriseTaskNumber25"
		},
		{
			new Guid("ec84cb3c-4d0e-4dc4-92e4-09c2b7dbac45"),
			"PSLS_FIELDNAME_EnterpriseTaskNumber26"
		},
		{
			new Guid("5c221828-f5cf-4b46-bfab-de0e14241a2a"),
			"PSLS_FIELDNAME_EnterpriseTaskNumber27"
		},
		{
			new Guid("3128a17a-fccc-46bd-9af7-aab0ca74fcf7"),
			"PSLS_FIELDNAME_EnterpriseTaskNumber28"
		},
		{
			new Guid("52f41e8b-cdbf-44c7-bc97-80e3d2e3fc55"),
			"PSLS_FIELDNAME_EnterpriseTaskNumber29"
		},
		{
			new Guid("37cf0ed6-2e94-4c6a-b6cd-e670435dc04d"),
			"PSLS_FIELDNAME_EnterpriseTaskNumber30"
		},
		{
			new Guid("25f4e391-650b-41cf-ab2e-1eb675640b49"),
			"PSLS_FIELDNAME_EnterpriseTaskNumber31"
		},
		{
			new Guid("fee7aba8-f494-4586-8bc5-a342955e9be1"),
			"PSLS_FIELDNAME_EnterpriseTaskNumber32"
		},
		{
			new Guid("7283ead2-0baf-4ccd-b0c7-522a6b5546ae"),
			"PSLS_FIELDNAME_EnterpriseTaskNumber33"
		},
		{
			new Guid("d616abec-7a6f-48f4-be28-dd7e98c8559f"),
			"PSLS_FIELDNAME_EnterpriseTaskNumber34"
		},
		{
			new Guid("03e2ab98-8f04-4d22-b126-27a5875ec666"),
			"PSLS_FIELDNAME_EnterpriseTaskNumber35"
		},
		{
			new Guid("9132360a-97a5-4275-bcc3-6a00087806b3"),
			"PSLS_FIELDNAME_EnterpriseTaskNumber36"
		},
		{
			new Guid("f2b6164c-7efc-487e-98c1-f1041e8ae019"),
			"PSLS_FIELDNAME_EnterpriseTaskNumber37"
		},
		{
			new Guid("83969341-7462-4fe7-80fb-923b3cf9b616"),
			"PSLS_FIELDNAME_EnterpriseTaskNumber38"
		},
		{
			new Guid("fa1b8861-f3b8-4c09-9727-2778ad091f79"),
			"PSLS_FIELDNAME_EnterpriseTaskNumber39"
		},
		{
			new Guid("d803dd10-c417-4362-bd94-ff9bdd786a87"),
			"PSLS_FIELDNAME_EnterpriseTaskNumber40"
		},
		{
			new Guid("bef07c5b-b1bf-48a1-94f1-9dea7f7638f2"),
			"PSLS_FIELDNAME_EnterpriseTaskOutlineCode1"
		},
		{
			new Guid("0ba86d82-10a5-4e7b-b8f9-62ab5c84a1a9"),
			"PSLS_FIELDNAME_EnterpriseTaskOutlineCode2"
		},
		{
			new Guid("a417ae6b-af35-4235-abdd-48262fd700e8"),
			"PSLS_FIELDNAME_EnterpriseTaskOutlineCode3"
		},
		{
			new Guid("4b436a67-54e6-4954-af88-2da998ef9ea2"),
			"PSLS_FIELDNAME_EnterpriseTaskOutlineCode4"
		},
		{
			new Guid("5d6b95c4-6a5a-4b54-a23d-dc151db4d402"),
			"PSLS_FIELDNAME_EnterpriseTaskOutlineCode5"
		},
		{
			new Guid("55bc03bc-a686-44ee-ae95-845ecf99cfb7"),
			"PSLS_FIELDNAME_EnterpriseTaskOutlineCode6"
		},
		{
			new Guid("1f62c426-4fde-4103-a339-011c59db2700"),
			"PSLS_FIELDNAME_EnterpriseTaskOutlineCode7"
		},
		{
			new Guid("f7eb667f-77f3-4f6d-b72d-f5ef842f04fc"),
			"PSLS_FIELDNAME_EnterpriseTaskOutlineCode8"
		},
		{
			new Guid("4a3f4353-1714-4e76-9d72-0cc32cc1b5c5"),
			"PSLS_FIELDNAME_EnterpriseTaskOutlineCode9"
		},
		{
			new Guid("b13b312c-daa6-438e-87a4-92f2b0819159"),
			"PSLS_FIELDNAME_EnterpriseTaskOutlineCode10"
		},
		{
			new Guid("f232754c-916f-4e10-86ab-4a8de8afbc2e"),
			"PSLS_FIELDNAME_EnterpriseTaskOutlineCode11"
		},
		{
			new Guid("77d1d586-ac3c-4a03-b098-77be36149599"),
			"PSLS_FIELDNAME_EnterpriseTaskOutlineCode12"
		},
		{
			new Guid("534408c3-41ec-4f75-9ad4-aa117f424d11"),
			"PSLS_FIELDNAME_EnterpriseTaskOutlineCode13"
		},
		{
			new Guid("1f456e72-0b53-45c5-adf5-f1d59ec15e4b"),
			"PSLS_FIELDNAME_EnterpriseTaskOutlineCode14"
		},
		{
			new Guid("4b19efe5-a6ef-4a13-aae1-f9129377aa75"),
			"PSLS_FIELDNAME_EnterpriseTaskOutlineCode15"
		},
		{
			new Guid("c3163b3b-ed15-4d23-b969-7dc0944e30c9"),
			"PSLS_FIELDNAME_EnterpriseTaskOutlineCode16"
		},
		{
			new Guid("786688e6-a516-47bb-b518-0ac46e174a8c"),
			"PSLS_FIELDNAME_EnterpriseTaskOutlineCode17"
		},
		{
			new Guid("8ca0356d-4540-40ea-b4d6-88951b3bf75e"),
			"PSLS_FIELDNAME_EnterpriseTaskOutlineCode18"
		},
		{
			new Guid("f7996873-4caa-44a7-a1ac-d8f360a08341"),
			"PSLS_FIELDNAME_EnterpriseTaskOutlineCode19"
		},
		{
			new Guid("5070f3e2-590a-43d9-a38f-3f113c6ab9e2"),
			"PSLS_FIELDNAME_EnterpriseTaskOutlineCode20"
		},
		{
			new Guid("3126b540-926b-438d-a047-3d2ca3d3da41"),
			"PSLS_FIELDNAME_EnterpriseTaskOutlineCode21"
		},
		{
			new Guid("0ce57527-81bf-4221-9662-cea11b46ef2f"),
			"PSLS_FIELDNAME_EnterpriseTaskOutlineCode22"
		},
		{
			new Guid("4816d308-606f-4445-b19f-5965826e80c0"),
			"PSLS_FIELDNAME_EnterpriseTaskOutlineCode23"
		},
		{
			new Guid("4257b946-7260-43b5-9fea-32b67c346b2e"),
			"PSLS_FIELDNAME_EnterpriseTaskOutlineCode24"
		},
		{
			new Guid("7599dcc8-f6ea-4063-952b-27c780492668"),
			"PSLS_FIELDNAME_EnterpriseTaskOutlineCode25"
		},
		{
			new Guid("91e4e302-5f0e-46d6-8530-c5925aa92bba"),
			"PSLS_FIELDNAME_EnterpriseTaskOutlineCode26"
		},
		{
			new Guid("b0de404b-659f-43d9-b3a8-8b6aa88192ae"),
			"PSLS_FIELDNAME_EnterpriseTaskOutlineCode27"
		},
		{
			new Guid("51acdb43-dece-4f5e-ae1a-dc4955560fb8"),
			"PSLS_FIELDNAME_EnterpriseTaskOutlineCode28"
		},
		{
			new Guid("b1e21254-e61a-445d-b179-3579c96d80f8"),
			"PSLS_FIELDNAME_EnterpriseTaskOutlineCode29"
		},
		{
			new Guid("d346ac1f-e206-4ffa-bbbd-19c79787656e"),
			"PSLS_FIELDNAME_EnterpriseTaskOutlineCode30"
		},
		{
			new Guid("9b89ed8e-c96c-435b-b397-ce952a0c408d"),
			"PSLS_FIELDNAME_EnterpriseTaskText1"
		},
		{
			new Guid("e3c588fd-da85-429b-8f30-1d406dd86d8e"),
			"PSLS_FIELDNAME_EnterpriseTaskText2"
		},
		{
			new Guid("dd5b1f57-e23b-4016-8975-d56927767667"),
			"PSLS_FIELDNAME_EnterpriseTaskText3"
		},
		{
			new Guid("0684b514-2d3f-422f-8874-a12db7b0e58f"),
			"PSLS_FIELDNAME_EnterpriseTaskText4"
		},
		{
			new Guid("e32211bb-f452-4781-8f7b-d722a6b7afcb"),
			"PSLS_FIELDNAME_EnterpriseTaskText5"
		},
		{
			new Guid("b9f4cd12-9eda-47eb-acfe-c063152c206b"),
			"PSLS_FIELDNAME_EnterpriseTaskText6"
		},
		{
			new Guid("3d63e293-0142-4adc-9f0d-5415a7e07057"),
			"PSLS_FIELDNAME_EnterpriseTaskText7"
		},
		{
			new Guid("8ec1a015-0b66-4691-b367-9df6bd6669ac"),
			"PSLS_FIELDNAME_EnterpriseTaskText8"
		},
		{
			new Guid("e80ad58b-dfa0-4b26-b82a-a305a755873f"),
			"PSLS_FIELDNAME_EnterpriseTaskText9"
		},
		{
			new Guid("f6adf310-e0fc-49d1-a29e-0766a07044aa"),
			"PSLS_FIELDNAME_EnterpriseTaskText10"
		},
		{
			new Guid("f51f64a8-d804-4c6c-adee-59ed9b5f341c"),
			"PSLS_FIELDNAME_EnterpriseTaskText11"
		},
		{
			new Guid("7a21e828-6323-4558-a305-c7e649d5a8df"),
			"PSLS_FIELDNAME_EnterpriseTaskText12"
		},
		{
			new Guid("78fb73eb-0aab-4f7e-bf24-0040adf4e441"),
			"PSLS_FIELDNAME_EnterpriseTaskText13"
		},
		{
			new Guid("acfc054f-aa89-4430-9da0-1ce1faa2700f"),
			"PSLS_FIELDNAME_EnterpriseTaskText14"
		},
		{
			new Guid("f394974a-89b9-4249-8560-9340c8f6a377"),
			"PSLS_FIELDNAME_EnterpriseTaskText15"
		},
		{
			new Guid("58eba2b2-e01c-468a-8563-4f3a16533e2a"),
			"PSLS_FIELDNAME_EnterpriseTaskText16"
		},
		{
			new Guid("a236d671-88f8-4472-8500-4cda18352e02"),
			"PSLS_FIELDNAME_EnterpriseTaskText17"
		},
		{
			new Guid("0b55f556-4a67-4be1-8cd3-10898eb2a90b"),
			"PSLS_FIELDNAME_EnterpriseTaskText18"
		},
		{
			new Guid("4dc95cf5-2b87-4a86-afa4-59b15b1e21cd"),
			"PSLS_FIELDNAME_EnterpriseTaskText19"
		},
		{
			new Guid("ea6d5701-cffc-4eb8-bd6d-a8b27bf1ca38"),
			"PSLS_FIELDNAME_EnterpriseTaskText20"
		},
		{
			new Guid("0768b94f-615d-40d9-a218-9d0fdbe364f2"),
			"PSLS_FIELDNAME_EnterpriseTaskText21"
		},
		{
			new Guid("526aee68-14fd-4d55-86a9-0d6d0a4ca331"),
			"PSLS_FIELDNAME_EnterpriseTaskText22"
		},
		{
			new Guid("8bfee2e5-242c-4885-a049-7b11ac3848f7"),
			"PSLS_FIELDNAME_EnterpriseTaskText23"
		},
		{
			new Guid("01446156-fc1f-491e-9b9d-ec446ea0d19f"),
			"PSLS_FIELDNAME_EnterpriseTaskText24"
		},
		{
			new Guid("99e5384c-fca6-48ea-a627-0996b96b49d8"),
			"PSLS_FIELDNAME_EnterpriseTaskText25"
		},
		{
			new Guid("8be015eb-0803-4153-8fcb-8c98f4c01d67"),
			"PSLS_FIELDNAME_EnterpriseTaskText26"
		},
		{
			new Guid("01180fa0-0b79-4ecb-bc22-7ad830b07db6"),
			"PSLS_FIELDNAME_EnterpriseTaskText27"
		},
		{
			new Guid("e92e332f-3db2-4d3b-bfac-46b8ea7ddce8"),
			"PSLS_FIELDNAME_EnterpriseTaskText28"
		},
		{
			new Guid("d0ab4619-fc42-4b75-a296-d3ca1683714e"),
			"PSLS_FIELDNAME_EnterpriseTaskText29"
		},
		{
			new Guid("987f9415-cdd3-429a-8885-cc6b028cb675"),
			"PSLS_FIELDNAME_EnterpriseTaskText30"
		},
		{
			new Guid("1e542a07-e54d-4d43-a7c8-d777b6ee0e2e"),
			"PSLS_FIELDNAME_EnterpriseTaskText31"
		},
		{
			new Guid("de79c5f6-ce19-4249-8c71-b7e21d9766a9"),
			"PSLS_FIELDNAME_EnterpriseTaskText32"
		},
		{
			new Guid("5459d220-6ee4-4618-bec6-61474019dc24"),
			"PSLS_FIELDNAME_EnterpriseTaskText33"
		},
		{
			new Guid("9ecaacc8-0235-4281-88ab-a225fd2f6d4d"),
			"PSLS_FIELDNAME_EnterpriseTaskText34"
		},
		{
			new Guid("16cbb360-ba4d-4706-a587-03e070f7d834"),
			"PSLS_FIELDNAME_EnterpriseTaskText35"
		},
		{
			new Guid("ed8501eb-6bef-4384-83a8-588be62178ad"),
			"PSLS_FIELDNAME_EnterpriseTaskText36"
		},
		{
			new Guid("0850c2f2-46ad-45a1-8c92-52abb1e24896"),
			"PSLS_FIELDNAME_EnterpriseTaskText37"
		},
		{
			new Guid("720e1b24-81aa-4f28-9614-7ba6a9122b22"),
			"PSLS_FIELDNAME_EnterpriseTaskText38"
		},
		{
			new Guid("a8082166-3dc4-4ddb-9bf0-e2ba147eee1d"),
			"PSLS_FIELDNAME_EnterpriseTaskText39"
		},
		{
			new Guid("81bd8691-31cc-4142-827e-88ee1f8cc7e3"),
			"PSLS_FIELDNAME_EnterpriseTaskText40"
		},
		{
			new Guid("5fc3b7a1-fe52-416b-8442-e06ab881e66d"),
			"PSLS_FIELDNAME_EnterpriseResourceCost1"
		},
		{
			new Guid("451bd74e-ed12-4b35-ae28-a7b8a7ce9460"),
			"PSLS_FIELDNAME_EnterpriseResourceCost2"
		},
		{
			new Guid("04090c1c-6998-40d1-9621-5421f784c869"),
			"PSLS_FIELDNAME_EnterpriseResourceCost3"
		},
		{
			new Guid("1e9a220c-b320-40f3-ac1a-2e723502c9a5"),
			"PSLS_FIELDNAME_EnterpriseResourceCost4"
		},
		{
			new Guid("d51a5696-bac7-4604-aaa8-5578a31685d7"),
			"PSLS_FIELDNAME_EnterpriseResourceCost5"
		},
		{
			new Guid("b2695092-4818-4f60-81f2-59bd5f37ab80"),
			"PSLS_FIELDNAME_EnterpriseResourceCost6"
		},
		{
			new Guid("082407dc-4ec8-440f-af9b-d177dfd8fe22"),
			"PSLS_FIELDNAME_EnterpriseResourceCost7"
		},
		{
			new Guid("4599beb7-4ab7-4554-8f2e-c8b7fb8cff0b"),
			"PSLS_FIELDNAME_EnterpriseResourceCost8"
		},
		{
			new Guid("53c9f494-12cb-4513-bb77-d4948a0d6604"),
			"PSLS_FIELDNAME_EnterpriseResourceCost9"
		},
		{
			new Guid("f8e5b16a-1967-4839-a72e-e0bcba895ba6"),
			"PSLS_FIELDNAME_EnterpriseResourceCost10"
		},
		{
			new Guid("2c18c3cc-ec4a-4f82-990e-925558f9e5be"),
			"PSLS_FIELDNAME_EnterpriseResourceDate1"
		},
		{
			new Guid("30717780-db5b-49fa-9cea-0f925d6a7fb1"),
			"PSLS_FIELDNAME_EnterpriseResourceDate2"
		},
		{
			new Guid("1995dd61-b662-4745-b018-f608b27e55e8"),
			"PSLS_FIELDNAME_EnterpriseResourceDate3"
		},
		{
			new Guid("7e05c536-85a9-42c8-bb03-bbca98ea2b2d"),
			"PSLS_FIELDNAME_EnterpriseResourceDate4"
		},
		{
			new Guid("806799d6-89b4-4196-a7c0-9b272e97d64e"),
			"PSLS_FIELDNAME_EnterpriseResourceDate5"
		},
		{
			new Guid("70cb6cd1-dcad-4522-a727-097fe13a8d2e"),
			"PSLS_FIELDNAME_EnterpriseResourceDate6"
		},
		{
			new Guid("bd67c7fe-41db-4f76-aac4-82ebff7e6042"),
			"PSLS_FIELDNAME_EnterpriseResourceDate7"
		},
		{
			new Guid("e7665ea2-553d-4464-b363-b60ff392951e"),
			"PSLS_FIELDNAME_EnterpriseResourceDate8"
		},
		{
			new Guid("f58b3102-d5a4-4399-b86a-5ab03843149c"),
			"PSLS_FIELDNAME_EnterpriseResourceDate9"
		},
		{
			new Guid("fb5d240c-1a95-4bb8-8943-e096fbfb92e6"),
			"PSLS_FIELDNAME_EnterpriseResourceDate10"
		},
		{
			new Guid("8b1c542a-ae66-4519-99fa-0473b71d2641"),
			"PSLS_FIELDNAME_EnterpriseResourceDate11"
		},
		{
			new Guid("40da2fe0-6895-4d95-aa60-54aae34689aa"),
			"PSLS_FIELDNAME_EnterpriseResourceDate12"
		},
		{
			new Guid("eb0767da-f977-4f93-bf6b-7984f2300eb0"),
			"PSLS_FIELDNAME_EnterpriseResourceDate13"
		},
		{
			new Guid("7838c64e-2930-436e-9190-e2dc6bdafa8d"),
			"PSLS_FIELDNAME_EnterpriseResourceDate14"
		},
		{
			new Guid("5ac63dc1-e803-4226-8e41-7e021762b8c5"),
			"PSLS_FIELDNAME_EnterpriseResourceDate15"
		},
		{
			new Guid("f3b8a9b9-170d-4e99-9d39-3683147a3967"),
			"PSLS_FIELDNAME_EnterpriseResourceDate16"
		},
		{
			new Guid("92fe7889-4440-4a90-a8bd-bc0a036db0b0"),
			"PSLS_FIELDNAME_EnterpriseResourceDate17"
		},
		{
			new Guid("6bb1eace-10df-49c5-8195-87da9e9787f5"),
			"PSLS_FIELDNAME_EnterpriseResourceDate18"
		},
		{
			new Guid("2ad03923-18b6-43c6-bb23-eaf5e02f47f5"),
			"PSLS_FIELDNAME_EnterpriseResourceDate19"
		},
		{
			new Guid("4cd46509-0b77-45c7-8a3d-e30603de1aaa"),
			"PSLS_FIELDNAME_EnterpriseResourceDate20"
		},
		{
			new Guid("27328bae-d3e5-4324-9e65-65cca64b7d6f"),
			"PSLS_FIELDNAME_EnterpriseResourceDate21"
		},
		{
			new Guid("fd264d45-ec88-48aa-9f8b-1f02fc870459"),
			"PSLS_FIELDNAME_EnterpriseResourceDate22"
		},
		{
			new Guid("f427bc2f-e879-402f-974e-ea0078e88baf"),
			"PSLS_FIELDNAME_EnterpriseResourceDate23"
		},
		{
			new Guid("dc8c73bf-a6bf-47f6-b6fe-7e2f30cc0a70"),
			"PSLS_FIELDNAME_EnterpriseResourceDate24"
		},
		{
			new Guid("fd6a99b5-346e-4802-8d13-aea3d2cedb26"),
			"PSLS_FIELDNAME_EnterpriseResourceDate25"
		},
		{
			new Guid("47f5e9b3-2a77-4fce-b68e-0786eb872bb2"),
			"PSLS_FIELDNAME_EnterpriseResourceDate26"
		},
		{
			new Guid("46bdedcd-b8b8-41bc-8a06-347198132559"),
			"PSLS_FIELDNAME_EnterpriseResourceDate27"
		},
		{
			new Guid("00169361-72b3-470a-ab27-945c5ce39261"),
			"PSLS_FIELDNAME_EnterpriseResourceDate28"
		},
		{
			new Guid("0147e328-4a6e-4de3-8659-b49b2e0d5390"),
			"PSLS_FIELDNAME_EnterpriseResourceDate29"
		},
		{
			new Guid("3a4b1c09-2eff-4dcb-92b8-858afb8a2bd4"),
			"PSLS_FIELDNAME_EnterpriseResourceDate30"
		},
		{
			new Guid("8225b1dc-b666-465a-81ca-e7aa4ddaba8f"),
			"PSLS_FIELDNAME_EnterpriseResourceDuration1"
		},
		{
			new Guid("e410b13c-eb10-4aeb-a2ea-03822da20d79"),
			"PSLS_FIELDNAME_EnterpriseResourceDuration2"
		},
		{
			new Guid("44aa0c34-434a-4f0b-ac8c-bb79cefa012b"),
			"PSLS_FIELDNAME_EnterpriseResourceDuration3"
		},
		{
			new Guid("358d21ff-3f42-48b4-836c-60a3a9b8d7a1"),
			"PSLS_FIELDNAME_EnterpriseResourceDuration4"
		},
		{
			new Guid("67bc975c-43bc-4494-895a-7c01d0383bf8"),
			"PSLS_FIELDNAME_EnterpriseResourceDuration5"
		},
		{
			new Guid("67b9f118-0448-4aac-9500-35237e38d1ca"),
			"PSLS_FIELDNAME_EnterpriseResourceDuration6"
		},
		{
			new Guid("5843bd67-00cc-4e3f-9848-17c2370f778b"),
			"PSLS_FIELDNAME_EnterpriseResourceDuration7"
		},
		{
			new Guid("ed70efe6-5db7-4d5e-bee1-2d3a1affc203"),
			"PSLS_FIELDNAME_EnterpriseResourceDuration8"
		},
		{
			new Guid("e85ebd63-7e76-4689-a44b-b9e07a4c5cba"),
			"PSLS_FIELDNAME_EnterpriseResourceDuration9"
		},
		{
			new Guid("f921c541-428f-454a-afca-66f003e4f9f0"),
			"PSLS_FIELDNAME_EnterpriseResourceDuration10"
		},
		{
			new Guid("a31688ba-d423-4ed1-b4bb-d63ffaac8538"),
			"PSLS_FIELDNAME_EnterpriseResourceFlag1"
		},
		{
			new Guid("b366e449-e9d0-4c8b-bdf6-fca75869ee3d"),
			"PSLS_FIELDNAME_EnterpriseResourceFlag2"
		},
		{
			new Guid("3f600125-ce0f-404f-89a1-26f464987172"),
			"PSLS_FIELDNAME_EnterpriseResourceFlag3"
		},
		{
			new Guid("907d752b-6d62-4b02-99c1-18cb3f6b8412"),
			"PSLS_FIELDNAME_EnterpriseResourceFlag4"
		},
		{
			new Guid("70dd3469-b63b-43d5-a61b-cf8e9e9a65d3"),
			"PSLS_FIELDNAME_EnterpriseResourceFlag5"
		},
		{
			new Guid("32e4cf12-d9ce-4ae2-ab33-f1ca8778aa28"),
			"PSLS_FIELDNAME_EnterpriseResourceFlag6"
		},
		{
			new Guid("09033591-9e33-476f-926c-8d76dd3ca115"),
			"PSLS_FIELDNAME_EnterpriseResourceFlag7"
		},
		{
			new Guid("41ffa026-891e-470f-9c8e-b317097c4225"),
			"PSLS_FIELDNAME_EnterpriseResourceFlag8"
		},
		{
			new Guid("a10efd08-a153-4164-83cc-471901353e57"),
			"PSLS_FIELDNAME_EnterpriseResourceFlag9"
		},
		{
			new Guid("e4b055d9-8d0b-4bd5-8082-555da6eb3045"),
			"PSLS_FIELDNAME_EnterpriseResourceFlag10"
		},
		{
			new Guid("5c9942a4-2133-4fb6-8706-d5448a00a3c4"),
			"PSLS_FIELDNAME_EnterpriseResourceFlag11"
		},
		{
			new Guid("57c348ab-4d11-4f18-84be-3e2cf97586b8"),
			"PSLS_FIELDNAME_EnterpriseResourceFlag12"
		},
		{
			new Guid("03dba6ca-59e8-4002-bdf1-c1a80de0a039"),
			"PSLS_FIELDNAME_EnterpriseResourceFlag13"
		},
		{
			new Guid("63081d8b-7cc4-4283-8bbd-cb0e566bb114"),
			"PSLS_FIELDNAME_EnterpriseResourceFlag14"
		},
		{
			new Guid("f2a4b765-5b0d-4ddf-b70e-c3bde5d0b72a"),
			"PSLS_FIELDNAME_EnterpriseResourceFlag15"
		},
		{
			new Guid("f5da711d-95dd-40b2-982f-4a0c2fece5a2"),
			"PSLS_FIELDNAME_EnterpriseResourceFlag16"
		},
		{
			new Guid("1b83091c-a898-4337-b758-ecce28738fc1"),
			"PSLS_FIELDNAME_EnterpriseResourceFlag17"
		},
		{
			new Guid("373690b1-dd77-4dde-b8e7-eb4322630e96"),
			"PSLS_FIELDNAME_EnterpriseResourceFlag18"
		},
		{
			new Guid("468ae84a-3505-4ba4-b169-f902c0908fd9"),
			"PSLS_FIELDNAME_EnterpriseResourceFlag19"
		},
		{
			new Guid("7a375547-3cfe-46dc-a41e-0115cbcc26e6"),
			"PSLS_FIELDNAME_EnterpriseResourceFlag20"
		},
		{
			new Guid("1f366a00-bc7d-450e-940c-5b25929c7b4f"),
			"PSLS_FIELDNAME_EnterpriseResourceNumber1"
		},
		{
			new Guid("bb006cc7-3856-47aa-8a6d-f42d0a73551f"),
			"PSLS_FIELDNAME_EnterpriseResourceNumber2"
		},
		{
			new Guid("3d325eeb-033b-4c7d-a1de-b3b4e0128d47"),
			"PSLS_FIELDNAME_EnterpriseResourceNumber3"
		},
		{
			new Guid("83f23269-7f95-4d84-a963-6a62b310c630"),
			"PSLS_FIELDNAME_EnterpriseResourceNumber4"
		},
		{
			new Guid("c3b5cb31-ec85-4891-a56c-335eb878d1e2"),
			"PSLS_FIELDNAME_EnterpriseResourceNumber5"
		},
		{
			new Guid("2cd1b83a-ca12-47a9-89a0-a2cc775fb548"),
			"PSLS_FIELDNAME_EnterpriseResourceNumber6"
		},
		{
			new Guid("6e14d1a0-34c8-41f9-834d-fe81f14eddd2"),
			"PSLS_FIELDNAME_EnterpriseResourceNumber7"
		},
		{
			new Guid("7412da07-a726-413b-aaa9-03e0eece702a"),
			"PSLS_FIELDNAME_EnterpriseResourceNumber8"
		},
		{
			new Guid("dcf72791-03a8-44a1-84c0-290d939c3d04"),
			"PSLS_FIELDNAME_EnterpriseResourceNumber9"
		},
		{
			new Guid("eed814ac-fcdc-4ad6-b364-7056ab81f501"),
			"PSLS_FIELDNAME_EnterpriseResourceNumber10"
		},
		{
			new Guid("66b52311-8d32-4fdf-b152-5abc6b776ec3"),
			"PSLS_FIELDNAME_EnterpriseResourceNumber11"
		},
		{
			new Guid("29c77d34-2c69-4aa7-bc2d-b631ea9627ea"),
			"PSLS_FIELDNAME_EnterpriseResourceNumber12"
		},
		{
			new Guid("b4847ec0-17b6-44d8-bffb-51603783e165"),
			"PSLS_FIELDNAME_EnterpriseResourceNumber13"
		},
		{
			new Guid("02c4a821-68fa-4db3-a35b-d2314f245b76"),
			"PSLS_FIELDNAME_EnterpriseResourceNumber14"
		},
		{
			new Guid("74a7ba2b-aa14-4f7d-b1ec-4b971a8ab57d"),
			"PSLS_FIELDNAME_EnterpriseResourceNumber15"
		},
		{
			new Guid("44d5388e-e160-4d2e-887f-2cef26c81f77"),
			"PSLS_FIELDNAME_EnterpriseResourceNumber16"
		},
		{
			new Guid("6a060c10-e4f6-4b00-b365-311183b00ec4"),
			"PSLS_FIELDNAME_EnterpriseResourceNumber17"
		},
		{
			new Guid("6d8f6abc-e9fc-4a7e-a14b-4ff969f25fd5"),
			"PSLS_FIELDNAME_EnterpriseResourceNumber18"
		},
		{
			new Guid("27480e3c-3750-4cdb-bf7f-18e1c2e207f1"),
			"PSLS_FIELDNAME_EnterpriseResourceNumber19"
		},
		{
			new Guid("db35e047-8417-41a3-9e5a-15266a79065c"),
			"PSLS_FIELDNAME_EnterpriseResourceNumber20"
		},
		{
			new Guid("5b0497d3-62cf-4ac5-aef7-c643d5d0eeb7"),
			"PSLS_FIELDNAME_EnterpriseResourceNumber21"
		},
		{
			new Guid("688a5b5f-7e9f-4f57-96e8-7499d93cf156"),
			"PSLS_FIELDNAME_EnterpriseResourceNumber22"
		},
		{
			new Guid("0686a613-e4fe-4cf2-acad-d29b97750080"),
			"PSLS_FIELDNAME_EnterpriseResourceNumber23"
		},
		{
			new Guid("d0cff54d-4fe2-4cc1-8af2-9e7471a8aeba"),
			"PSLS_FIELDNAME_EnterpriseResourceNumber24"
		},
		{
			new Guid("ead11812-7d29-43c2-9e9a-2303b46d477d"),
			"PSLS_FIELDNAME_EnterpriseResourceNumber25"
		},
		{
			new Guid("84ebd635-1d83-4d40-89ca-cfcad082ff23"),
			"PSLS_FIELDNAME_EnterpriseResourceNumber26"
		},
		{
			new Guid("c953e7be-9cc6-4ace-9357-878190310c9e"),
			"PSLS_FIELDNAME_EnterpriseResourceNumber27"
		},
		{
			new Guid("93d5ef5e-ffd7-42f7-a7dc-f82d07b07392"),
			"PSLS_FIELDNAME_EnterpriseResourceNumber28"
		},
		{
			new Guid("7b73fc23-f2e6-4207-8dfb-2bb931dd2465"),
			"PSLS_FIELDNAME_EnterpriseResourceNumber29"
		},
		{
			new Guid("cd0a65e5-fe45-4165-853b-f137c41eee43"),
			"PSLS_FIELDNAME_EnterpriseResourceNumber30"
		},
		{
			new Guid("67479c84-526d-4c56-874d-eb780cce1ff5"),
			"PSLS_FIELDNAME_EnterpriseResourceNumber31"
		},
		{
			new Guid("91fda9a6-0f06-4d62-8801-7d588fc3aa09"),
			"PSLS_FIELDNAME_EnterpriseResourceNumber32"
		},
		{
			new Guid("1ed278e4-4cee-4f4a-a972-ee1526d52cbb"),
			"PSLS_FIELDNAME_EnterpriseResourceNumber33"
		},
		{
			new Guid("81d5be22-8fe8-4ba6-8375-187f9204185e"),
			"PSLS_FIELDNAME_EnterpriseResourceNumber34"
		},
		{
			new Guid("c813f9f6-664d-4dd8-b38a-6d5ba2bf6698"),
			"PSLS_FIELDNAME_EnterpriseResourceNumber35"
		},
		{
			new Guid("d1cb2521-fc47-4780-8087-8c7f95f4c937"),
			"PSLS_FIELDNAME_EnterpriseResourceNumber36"
		},
		{
			new Guid("1daee6be-a61d-4152-aa89-712d687295f1"),
			"PSLS_FIELDNAME_EnterpriseResourceNumber37"
		},
		{
			new Guid("d012907b-66c1-4274-9b2c-aee7e46b853a"),
			"PSLS_FIELDNAME_EnterpriseResourceNumber38"
		},
		{
			new Guid("d7ad3449-e19a-467e-b4ef-fbb6f0c776d5"),
			"PSLS_FIELDNAME_EnterpriseResourceNumber39"
		},
		{
			new Guid("4e0559d5-5445-4cdc-8c4d-574fe1e000e9"),
			"PSLS_FIELDNAME_EnterpriseResourceNumber40"
		},
		{
			new Guid("c54386ac-9511-48d2-8ccc-773232b0e2e9"),
			"PSLS_FIELDNAME_EnterpriseResourceOutlineCode1"
		},
		{
			new Guid("90abe50d-92d5-422c-a256-4c85d985b757"),
			"PSLS_FIELDNAME_EnterpriseResourceOutlineCode2"
		},
		{
			new Guid("e3c89581-78bf-48bf-b776-6cc83d85544b"),
			"PSLS_FIELDNAME_EnterpriseResourceOutlineCode3"
		},
		{
			new Guid("8c05272c-0b2b-438a-8aeb-3ea8952d56d9"),
			"PSLS_FIELDNAME_EnterpriseResourceOutlineCode4"
		},
		{
			new Guid("6da0bce4-b7ca-4927-aef3-1f658a58a425"),
			"PSLS_FIELDNAME_EnterpriseResourceOutlineCode5"
		},
		{
			new Guid("523a5edb-6581-42ad-a82c-3c50c715b598"),
			"PSLS_FIELDNAME_EnterpriseResourceOutlineCode6"
		},
		{
			new Guid("98c8ca0d-7a54-4be7-a4d2-873f9f8e0e2d"),
			"PSLS_FIELDNAME_EnterpriseResourceOutlineCode7"
		},
		{
			new Guid("ba0326eb-5ae9-47d4-b0bc-961fd03ecee2"),
			"PSLS_FIELDNAME_EnterpriseResourceOutlineCode8"
		},
		{
			new Guid("2b595a6a-b001-4a2b-ba4a-07558d4b4b9e"),
			"PSLS_FIELDNAME_EnterpriseResourceOutlineCode9"
		},
		{
			new Guid("78424f86-9020-430a-b464-09c233631aa0"),
			"PSLS_FIELDNAME_EnterpriseResourceOutlineCode10"
		},
		{
			new Guid("9332348c-1009-44ea-80bd-c9fe954e542f"),
			"PSLS_FIELDNAME_EnterpriseResourceOutlineCode11"
		},
		{
			new Guid("cc95a207-f958-4b94-80eb-bf08d72af98f"),
			"PSLS_FIELDNAME_EnterpriseResourceOutlineCode12"
		},
		{
			new Guid("517173f1-b5d1-4070-a55d-6fdff1e03fdd"),
			"PSLS_FIELDNAME_EnterpriseResourceOutlineCode13"
		},
		{
			new Guid("216b094e-7281-4c9d-9543-c3edfa5a87bb"),
			"PSLS_FIELDNAME_EnterpriseResourceOutlineCode14"
		},
		{
			new Guid("fe1fa1a5-e5de-43d8-929b-ae01d3b3b64d"),
			"PSLS_FIELDNAME_EnterpriseResourceOutlineCode15"
		},
		{
			new Guid("14758c2e-e91b-4b88-895e-f86e30bb9560"),
			"PSLS_FIELDNAME_EnterpriseResourceOutlineCode16"
		},
		{
			new Guid("b729fbca-cd6f-42a8-862b-00d2a4e5f358"),
			"PSLS_FIELDNAME_EnterpriseResourceOutlineCode17"
		},
		{
			new Guid("b7506a5a-569f-4121-8d5e-270af01bd672"),
			"PSLS_FIELDNAME_EnterpriseResourceOutlineCode18"
		},
		{
			new Guid("b1fbe4d5-32da-4fd5-b72b-b451af2576e9"),
			"PSLS_FIELDNAME_EnterpriseResourceOutlineCode19"
		},
		{
			new Guid("3795ca80-b556-4bb0-99a6-f1f2506144b6"),
			"PSLS_FIELDNAME_EnterpriseResourceOutlineCode20"
		},
		{
			new Guid("7eed0033-7a0a-41c4-b2df-fac17a9d4fbe"),
			"PSLS_FIELDNAME_EnterpriseResourceOutlineCode21"
		},
		{
			new Guid("f9d0186a-2ee0-471a-80e7-d8411f2f574f"),
			"PSLS_FIELDNAME_EnterpriseResourceOutlineCode22"
		},
		{
			new Guid("af0ac2c5-7a86-421d-bd24-b7b6f3fb0a20"),
			"PSLS_FIELDNAME_EnterpriseResourceOutlineCode23"
		},
		{
			new Guid("c4ca855d-4004-4b5a-9c6b-d1640294e032"),
			"PSLS_FIELDNAME_EnterpriseResourceOutlineCode24"
		},
		{
			new Guid("0a30daae-a5a5-487b-b42f-15fff657bc91"),
			"PSLS_FIELDNAME_EnterpriseResourceOutlineCode25"
		},
		{
			new Guid("e92634d2-e697-4f3a-8119-9ddf1f8e3bcc"),
			"PSLS_FIELDNAME_EnterpriseResourceOutlineCode26"
		},
		{
			new Guid("d4c24824-bf62-4e80-afe1-10393905963b"),
			"PSLS_FIELDNAME_EnterpriseResourceOutlineCode27"
		},
		{
			new Guid("37b0e56f-0962-455d-84c7-3dd167943fea"),
			"PSLS_FIELDNAME_EnterpriseResourceOutlineCode28"
		},
		{
			new Guid("6159aa4d-9774-4aa2-b6bc-7172043df431"),
			"PSLS_FIELDNAME_EnterpriseResourceOutlineCode29"
		},
		{
			new Guid("acdfd9ac-8c31-4f58-81a2-5e2ff676b846"),
			"PSLS_FIELDNAME_EnterpriseResourceOutlineCode30"
		},
		{
			new Guid("8eed0c82-ff59-40c1-b88a-a418ad1579f7"),
			"PSLS_FIELDNAME_EnterpriseResourceText1"
		},
		{
			new Guid("483de0f1-c0bf-4095-ad30-370e13ab63a2"),
			"PSLS_FIELDNAME_EnterpriseResourceText2"
		},
		{
			new Guid("490de7e2-d09d-41d0-956e-da92c776ceb9"),
			"PSLS_FIELDNAME_EnterpriseResourceText3"
		},
		{
			new Guid("88ca74ab-bba8-4f96-83b6-c8732c1ecc80"),
			"PSLS_FIELDNAME_EnterpriseResourceText4"
		},
		{
			new Guid("09012a52-dcca-4749-be61-5b4957f06f8f"),
			"PSLS_FIELDNAME_EnterpriseResourceText5"
		},
		{
			new Guid("70340af6-7b42-4276-99fd-782698e09fa0"),
			"PSLS_FIELDNAME_EnterpriseResourceText6"
		},
		{
			new Guid("4fc32a8e-e212-42b5-8e7f-a76abe312324"),
			"PSLS_FIELDNAME_EnterpriseResourceText7"
		},
		{
			new Guid("d5d3f8eb-5a03-435a-86b9-ce957adf0deb"),
			"PSLS_FIELDNAME_EnterpriseResourceText8"
		},
		{
			new Guid("7e72a111-cbb8-4baa-b761-ce8d635e5a92"),
			"PSLS_FIELDNAME_EnterpriseResourceText9"
		},
		{
			new Guid("0d71e39d-d373-4765-b042-35f1d398db06"),
			"PSLS_FIELDNAME_EnterpriseResourceText10"
		},
		{
			new Guid("9c710790-7594-4211-b545-a8e35838a468"),
			"PSLS_FIELDNAME_EnterpriseResourceText11"
		},
		{
			new Guid("9059adb3-b824-405d-b18f-dd3400f518a1"),
			"PSLS_FIELDNAME_EnterpriseResourceText12"
		},
		{
			new Guid("edc239db-7155-4f52-a390-bf7270cf5757"),
			"PSLS_FIELDNAME_EnterpriseResourceText13"
		},
		{
			new Guid("f16b30e2-13cf-40c3-a987-60c6927d78c0"),
			"PSLS_FIELDNAME_EnterpriseResourceText14"
		},
		{
			new Guid("b0c5a135-7575-4180-9d2a-af32fe25062c"),
			"PSLS_FIELDNAME_EnterpriseResourceText15"
		},
		{
			new Guid("5cf3ac6c-ce72-4b48-bd09-afe4916888e7"),
			"PSLS_FIELDNAME_EnterpriseResourceText16"
		},
		{
			new Guid("58a02cae-f357-4639-bb2b-24dbb06cffb0"),
			"PSLS_FIELDNAME_EnterpriseResourceText17"
		},
		{
			new Guid("3b04f9cf-14f2-4ef3-8a28-16cbcdfb7833"),
			"PSLS_FIELDNAME_EnterpriseResourceText18"
		},
		{
			new Guid("38639b21-cf0b-4e96-aea8-fbbbace47643"),
			"PSLS_FIELDNAME_EnterpriseResourceText19"
		},
		{
			new Guid("b10c4dcc-70f0-4656-92df-db7f39999c3b"),
			"PSLS_FIELDNAME_EnterpriseResourceText20"
		},
		{
			new Guid("8e3fd1d1-74f8-4b1d-a96f-44668d853b6b"),
			"PSLS_FIELDNAME_EnterpriseResourceText21"
		},
		{
			new Guid("8dae271a-9aa6-4ff0-9adf-bb318917e6b6"),
			"PSLS_FIELDNAME_EnterpriseResourceText22"
		},
		{
			new Guid("baede340-69f3-442d-8691-aa00ceeb33bb"),
			"PSLS_FIELDNAME_EnterpriseResourceText23"
		},
		{
			new Guid("7a5ad534-c2d3-40a3-8cff-e0c9160e4cd2"),
			"PSLS_FIELDNAME_EnterpriseResourceText24"
		},
		{
			new Guid("8b1ec50a-d10c-4ab0-bd75-094aff1dfe21"),
			"PSLS_FIELDNAME_EnterpriseResourceText25"
		},
		{
			new Guid("59abdf09-dd80-4457-bb97-da3f2c922d73"),
			"PSLS_FIELDNAME_EnterpriseResourceText26"
		},
		{
			new Guid("46b3c20f-e60b-435a-afbe-f2bba230e4c9"),
			"PSLS_FIELDNAME_EnterpriseResourceText27"
		},
		{
			new Guid("fff12376-59c9-4891-8da9-c2bab9e36e99"),
			"PSLS_FIELDNAME_EnterpriseResourceText28"
		},
		{
			new Guid("dfc0f27f-dc1c-4388-a53f-9bf2acebdfc8"),
			"PSLS_FIELDNAME_EnterpriseResourceText29"
		},
		{
			new Guid("0c61836a-c7f6-472b-adbe-329ba91eb779"),
			"PSLS_FIELDNAME_EnterpriseResourceText30"
		},
		{
			new Guid("b52a822d-e916-4776-b568-4d91249024c7"),
			"PSLS_FIELDNAME_EnterpriseResourceText31"
		},
		{
			new Guid("585a5f29-49f6-4db2-9f89-48075f5e6bdb"),
			"PSLS_FIELDNAME_EnterpriseResourceText32"
		},
		{
			new Guid("f5bf6a83-4c3a-4111-984f-5617ebef2618"),
			"PSLS_FIELDNAME_EnterpriseResourceText33"
		},
		{
			new Guid("30555a7d-54af-476e-b0bc-241db1089b2c"),
			"PSLS_FIELDNAME_EnterpriseResourceText34"
		},
		{
			new Guid("3fe42e8b-1a1c-4b54-bfda-5ea355eeac54"),
			"PSLS_FIELDNAME_EnterpriseResourceText35"
		},
		{
			new Guid("93ca0c46-6c09-4c31-b7e4-5746ac0e99d0"),
			"PSLS_FIELDNAME_EnterpriseResourceText36"
		},
		{
			new Guid("caf09d76-b039-4c6c-94ce-356a9570b916"),
			"PSLS_FIELDNAME_EnterpriseResourceText37"
		},
		{
			new Guid("20f4a488-3fe5-4e98-b567-414c433880dd"),
			"PSLS_FIELDNAME_EnterpriseResourceText38"
		},
		{
			new Guid("49656ab6-f8b3-4822-b3f1-287f16876704"),
			"PSLS_FIELDNAME_EnterpriseResourceText39"
		},
		{
			new Guid("7b7e9380-5949-42dd-b601-f03fc437d6f2"),
			"PSLS_FIELDNAME_EnterpriseResourceText40"
		},
		{
			new Guid("1dc7455a-9f0f-470d-b6f5-3642ecf8767b"),
			"PSLS_FIELDNAME_EnterpriseResourceMultiValue20"
		},
		{
			new Guid("b24e002e-c5cd-437b-8d15-ba67081d69f5"),
			"PSLS_FIELDNAME_EnterpriseResourceMultiValue21"
		},
		{
			new Guid("29752d32-fa70-4b59-b9cc-4af3cf347b61"),
			"PSLS_FIELDNAME_EnterpriseResourceMultiValue22"
		},
		{
			new Guid("ba63bd87-1996-4537-a329-c2b1f9881e6d"),
			"PSLS_FIELDNAME_EnterpriseResourceMultiValue23"
		},
		{
			new Guid("0e42ab6d-76be-4289-bfe6-87f5f7b48c36"),
			"PSLS_FIELDNAME_EnterpriseResourceMultiValue24"
		},
		{
			new Guid("95970259-fa2c-4233-ab3a-f73c883f88ba"),
			"PSLS_FIELDNAME_EnterpriseResourceMultiValue25"
		},
		{
			new Guid("47db7eff-0aec-485c-957f-d03e666ff199"),
			"PSLS_FIELDNAME_EnterpriseResourceMultiValue26"
		},
		{
			new Guid("bfeab930-f291-4f79-ba61-74f492a80bb9"),
			"PSLS_FIELDNAME_EnterpriseResourceMultiValue27"
		},
		{
			new Guid("f82a071e-f13e-496a-b16d-5aeb460d7546"),
			"PSLS_FIELDNAME_EnterpriseResourceMultiValue28"
		},
		{
			new Guid("a3834768-1f29-4659-8fae-0b2951e76e98"),
			"PSLS_FIELDNAME_EnterpriseResourceMultiValue29"
		},
		{
			new Guid("cc746095-8add-4e3e-97df-e7c796d2c679"),
			"PSLS_FIELDNAME_EnterpriseProjectCost1"
		},
		{
			new Guid("fd09f714-9684-4681-98af-d7e8fea9a839"),
			"PSLS_FIELDNAME_EnterpriseProjectCost2"
		},
		{
			new Guid("4a72e2d6-0d98-4fe1-88cd-1387ba213008"),
			"PSLS_FIELDNAME_EnterpriseProjectCost3"
		},
		{
			new Guid("a22fb036-8790-496d-b40f-20f2c86d48a0"),
			"PSLS_FIELDNAME_EnterpriseProjectCost4"
		},
		{
			new Guid("26662c4f-699b-472b-817f-780e5e1a2c0f"),
			"PSLS_FIELDNAME_EnterpriseProjectCost5"
		},
		{
			new Guid("fb6eb76d-b09e-4e68-b1ab-86bb50142721"),
			"PSLS_FIELDNAME_EnterpriseProjectCost6"
		},
		{
			new Guid("c20fa837-e8a8-43ca-81d6-9ab18a4ced68"),
			"PSLS_FIELDNAME_EnterpriseProjectCost7"
		},
		{
			new Guid("706a8aa2-e914-49ac-bc78-aaf4cc8d5370"),
			"PSLS_FIELDNAME_EnterpriseProjectCost8"
		},
		{
			new Guid("f7c2c23b-92e6-4259-b434-d269a53b87be"),
			"PSLS_FIELDNAME_EnterpriseProjectCost9"
		},
		{
			new Guid("ab15ddbe-3d97-42f8-9b95-bf80a9e63863"),
			"PSLS_FIELDNAME_EnterpriseProjectCost10"
		},
		{
			new Guid("3b46feca-f060-42ff-bd12-55f5e2fd1377"),
			"PSLS_FIELDNAME_EnterpriseProjectDate1"
		},
		{
			new Guid("87cfabaf-ad51-49dd-8796-7a01a69b0e5a"),
			"PSLS_FIELDNAME_EnterpriseProjectDate2"
		},
		{
			new Guid("229d4c6a-0faa-4656-b517-6dc4955b1e1f"),
			"PSLS_FIELDNAME_EnterpriseProjectDate3"
		},
		{
			new Guid("dc4985cf-db6a-4b70-b4e1-5c0a6dbd5a6b"),
			"PSLS_FIELDNAME_EnterpriseProjectDate4"
		},
		{
			new Guid("9e42b73d-ea44-4bf0-8994-fe3b35a96ef8"),
			"PSLS_FIELDNAME_EnterpriseProjectDate5"
		},
		{
			new Guid("31d3c103-2d78-4a89-ace2-53171f93ed83"),
			"PSLS_FIELDNAME_EnterpriseProjectDate6"
		},
		{
			new Guid("fc9787e0-c825-4c83-b690-3ae4b3af7b21"),
			"PSLS_FIELDNAME_EnterpriseProjectDate7"
		},
		{
			new Guid("0535c66c-8b27-4124-ada9-6a0015fdf43f"),
			"PSLS_FIELDNAME_EnterpriseProjectDate8"
		},
		{
			new Guid("e9b2e12b-d80c-42c3-83e2-93f12890137f"),
			"PSLS_FIELDNAME_EnterpriseProjectDate9"
		},
		{
			new Guid("8d89b455-3b65-4360-aeae-0015b91f959b"),
			"PSLS_FIELDNAME_EnterpriseProjectDate10"
		},
		{
			new Guid("04d12ff8-b477-40f7-b981-f0096d95ba46"),
			"PSLS_FIELDNAME_EnterpriseProjectDate11"
		},
		{
			new Guid("fcced4db-160e-472e-ba11-4bea901e3559"),
			"PSLS_FIELDNAME_EnterpriseProjectDate12"
		},
		{
			new Guid("b6f0a104-19c0-4b09-913a-8960b465ac36"),
			"PSLS_FIELDNAME_EnterpriseProjectDate13"
		},
		{
			new Guid("67dd0fd5-559c-4577-bf25-bc897a824b69"),
			"PSLS_FIELDNAME_EnterpriseProjectDate14"
		},
		{
			new Guid("58b1de1f-240c-4056-aa18-ed3295c6bc49"),
			"PSLS_FIELDNAME_EnterpriseProjectDate15"
		},
		{
			new Guid("03f7b666-8a9f-48b4-a8a5-57d8ad06b086"),
			"PSLS_FIELDNAME_EnterpriseProjectDate16"
		},
		{
			new Guid("07819fda-610f-4f89-ba37-6fdd644f17e1"),
			"PSLS_FIELDNAME_EnterpriseProjectDate17"
		},
		{
			new Guid("30f2f55a-7922-445f-becd-62e3e05f3934"),
			"PSLS_FIELDNAME_EnterpriseProjectDate18"
		},
		{
			new Guid("19582857-f2a1-4443-91f4-ed0217c7900a"),
			"PSLS_FIELDNAME_EnterpriseProjectDate19"
		},
		{
			new Guid("cdca6c99-e9c2-4294-bf26-868cbb52ab8a"),
			"PSLS_FIELDNAME_EnterpriseProjectDate20"
		},
		{
			new Guid("6b9c52e6-07a8-4994-ad6a-cb882337f99f"),
			"PSLS_FIELDNAME_EnterpriseProjectDate21"
		},
		{
			new Guid("f9c2e531-dc22-424a-b878-ef58ab0237d3"),
			"PSLS_FIELDNAME_EnterpriseProjectDate22"
		},
		{
			new Guid("c1817d8a-0504-44fa-bbfe-b196b2b1bcc7"),
			"PSLS_FIELDNAME_EnterpriseProjectDate23"
		},
		{
			new Guid("0bac453c-5b1b-4174-8ac4-f81a0363f1bd"),
			"PSLS_FIELDNAME_EnterpriseProjectDate24"
		},
		{
			new Guid("942cd3a2-2ba5-4c9a-ab4c-a5a13d587acf"),
			"PSLS_FIELDNAME_EnterpriseProjectDate25"
		},
		{
			new Guid("552d504c-7e36-4643-879d-93c28c98292d"),
			"PSLS_FIELDNAME_EnterpriseProjectDate26"
		},
		{
			new Guid("404a157a-62ac-43aa-977b-bd49a54da576"),
			"PSLS_FIELDNAME_EnterpriseProjectDate27"
		},
		{
			new Guid("9037f064-7fc9-47e0-b642-968a86feb0c1"),
			"PSLS_FIELDNAME_EnterpriseProjectDate28"
		},
		{
			new Guid("a0153ef3-a503-42ce-85d6-032b9eb1f021"),
			"PSLS_FIELDNAME_EnterpriseProjectDate29"
		},
		{
			new Guid("7fb638cb-40af-4ff8-a448-ba5654c77de7"),
			"PSLS_FIELDNAME_EnterpriseProjectDate30"
		},
		{
			new Guid("5e7b2706-ed01-4c93-a657-3bc43ba84f3f"),
			"PSLS_FIELDNAME_EnterpriseProjectDuration1"
		},
		{
			new Guid("d9c6113e-4f1a-4114-8154-25b1056ac10a"),
			"PSLS_FIELDNAME_EnterpriseProjectDuration2"
		},
		{
			new Guid("e37f3a1f-b559-44c0-8e6c-a366fa9ae6a7"),
			"PSLS_FIELDNAME_EnterpriseProjectDuration3"
		},
		{
			new Guid("7e4a6802-535c-4ae6-b5d8-f85c89ea6188"),
			"PSLS_FIELDNAME_EnterpriseProjectDuration4"
		},
		{
			new Guid("63ec4b4a-34e8-482c-879a-10cf3f11063b"),
			"PSLS_FIELDNAME_EnterpriseProjectDuration5"
		},
		{
			new Guid("4eae4ce7-3d56-4650-b90c-e826273b352a"),
			"PSLS_FIELDNAME_EnterpriseProjectDuration6"
		},
		{
			new Guid("116308e6-12b2-4e6f-8118-4f295befe966"),
			"PSLS_FIELDNAME_EnterpriseProjectDuration7"
		},
		{
			new Guid("e69ea1d9-7355-47aa-8012-2d224309e771"),
			"PSLS_FIELDNAME_EnterpriseProjectDuration8"
		},
		{
			new Guid("ad3287ff-6109-49f1-9303-fb5651b1d9fd"),
			"PSLS_FIELDNAME_EnterpriseProjectDuration9"
		},
		{
			new Guid("1038c313-93ba-4aa4-b23e-18a72a949e74"),
			"PSLS_FIELDNAME_EnterpriseProjectDuration10"
		},
		{
			new Guid("098e4b11-dae4-49a8-87cf-32c0c3c8cbd8"),
			"PSLS_FIELDNAME_EnterpriseProjectOutlineCode1"
		},
		{
			new Guid("55229ea4-e937-4fa3-9747-0b308b015677"),
			"PSLS_FIELDNAME_EnterpriseProjectOutlineCode2"
		},
		{
			new Guid("44d0b88c-55c9-4bb9-b9a0-262c3d461b7e"),
			"PSLS_FIELDNAME_EnterpriseProjectOutlineCode3"
		},
		{
			new Guid("ea21a01d-e315-45a0-b15a-81a66f9bebd5"),
			"PSLS_FIELDNAME_EnterpriseProjectOutlineCode4"
		},
		{
			new Guid("d5683030-3d34-48d9-91e0-c433316ae988"),
			"PSLS_FIELDNAME_EnterpriseProjectOutlineCode5"
		},
		{
			new Guid("ae7f733b-f96e-4bda-bcac-913140034459"),
			"PSLS_FIELDNAME_EnterpriseProjectOutlineCode6"
		},
		{
			new Guid("07f420c7-be95-4fbc-9c28-b59ed1fae15a"),
			"PSLS_FIELDNAME_EnterpriseProjectOutlineCode7"
		},
		{
			new Guid("aa088e53-6bd0-40f5-a891-3a3459710b3d"),
			"PSLS_FIELDNAME_EnterpriseProjectOutlineCode8"
		},
		{
			new Guid("d7cfa0d1-9e99-49f8-97f8-ee9b79fd9655"),
			"PSLS_FIELDNAME_EnterpriseProjectOutlineCode9"
		},
		{
			new Guid("2ce7656b-8119-46bd-9bfc-19f4b14343f1"),
			"PSLS_FIELDNAME_EnterpriseProjectOutlineCode10"
		},
		{
			new Guid("f145a665-0388-491b-a18e-d29980702fbd"),
			"PSLS_FIELDNAME_EnterpriseProjectOutlineCode11"
		},
		{
			new Guid("1c407f43-c73f-458b-8a69-b45d2015ab13"),
			"PSLS_FIELDNAME_EnterpriseProjectOutlineCode12"
		},
		{
			new Guid("fd2ff9c5-f79d-4618-93f5-b5b7bbe45dfa"),
			"PSLS_FIELDNAME_EnterpriseProjectOutlineCode13"
		},
		{
			new Guid("08afe77e-ae59-43e6-895e-5dda74e410f0"),
			"PSLS_FIELDNAME_EnterpriseProjectOutlineCode14"
		},
		{
			new Guid("d5e1a730-bea1-4f00-8ea7-061b99c08886"),
			"PSLS_FIELDNAME_EnterpriseProjectOutlineCode15"
		},
		{
			new Guid("c6266647-bc92-406e-bd40-8c8dfcdce7bc"),
			"PSLS_FIELDNAME_EnterpriseProjectOutlineCode16"
		},
		{
			new Guid("da34a8ba-09c3-4b0e-8de0-1d57aae76bb2"),
			"PSLS_FIELDNAME_EnterpriseProjectOutlineCode17"
		},
		{
			new Guid("8a59a9dc-d05b-48e8-bea7-c305e87ad13d"),
			"PSLS_FIELDNAME_EnterpriseProjectOutlineCode18"
		},
		{
			new Guid("6f16e7ef-c384-4e4c-86a2-303ed42ff95d"),
			"PSLS_FIELDNAME_EnterpriseProjectOutlineCode19"
		},
		{
			new Guid("5b175374-4153-4e80-aa5e-494f6b1da228"),
			"PSLS_FIELDNAME_EnterpriseProjectOutlineCode20"
		},
		{
			new Guid("94a9ccaf-312a-41aa-89ed-5161aac4ed71"),
			"PSLS_FIELDNAME_EnterpriseProjectOutlineCode21"
		},
		{
			new Guid("8e572caa-a518-45bf-b3e0-430001a5e9af"),
			"PSLS_FIELDNAME_EnterpriseProjectOutlineCode22"
		},
		{
			new Guid("7f9a8b5d-8da6-423b-9762-3502cf9ebbc8"),
			"PSLS_FIELDNAME_EnterpriseProjectOutlineCode23"
		},
		{
			new Guid("3ee3232e-b846-478e-8ad7-52522e0320c4"),
			"PSLS_FIELDNAME_EnterpriseProjectOutlineCode24"
		},
		{
			new Guid("a48af908-997e-4748-8543-601ebb75115d"),
			"PSLS_FIELDNAME_EnterpriseProjectOutlineCode25"
		},
		{
			new Guid("4c898574-2990-4572-8d4b-74fa0da7953d"),
			"PSLS_FIELDNAME_EnterpriseProjectOutlineCode26"
		},
		{
			new Guid("6e68423b-4c16-4c8f-b0e9-add7268ce022"),
			"PSLS_FIELDNAME_EnterpriseProjectOutlineCode27"
		},
		{
			new Guid("75aad26e-960f-4b47-9f98-d57fdc11158f"),
			"PSLS_FIELDNAME_EnterpriseProjectOutlineCode28"
		},
		{
			new Guid("3ac3cac1-6c1a-478d-a16c-e5a10ba090b1"),
			"PSLS_FIELDNAME_EnterpriseProjectOutlineCode29"
		},
		{
			new Guid("2f782e12-3b2f-4515-a8d5-5da17709f9d1"),
			"PSLS_FIELDNAME_EnterpriseProjectOutlineCode30"
		},
		{
			new Guid("00b641ca-784d-4de2-97ab-6030d8bb5afd"),
			"PSLS_FIELDNAME_EnterpriseProjectFlag1"
		},
		{
			new Guid("9f338469-3ef5-4fff-877a-49cb9763f7c2"),
			"PSLS_FIELDNAME_EnterpriseProjectFlag2"
		},
		{
			new Guid("5c24d0ca-a612-4c61-89c2-6a53c6ca348b"),
			"PSLS_FIELDNAME_EnterpriseProjectFlag3"
		},
		{
			new Guid("1420ed88-654d-49ab-8200-d3318e28d942"),
			"PSLS_FIELDNAME_EnterpriseProjectFlag4"
		},
		{
			new Guid("34d2dd7c-c349-4d6b-8305-e2b02c3f2327"),
			"PSLS_FIELDNAME_EnterpriseProjectFlag5"
		},
		{
			new Guid("e5323ad5-3112-4477-8cbf-674e7d0670a8"),
			"PSLS_FIELDNAME_EnterpriseProjectFlag6"
		},
		{
			new Guid("eb7f0835-500f-46e4-a909-805400c471ed"),
			"PSLS_FIELDNAME_EnterpriseProjectFlag7"
		},
		{
			new Guid("bfe6f54f-5df5-4ecf-84d8-72215ac8ee87"),
			"PSLS_FIELDNAME_EnterpriseProjectFlag8"
		},
		{
			new Guid("fde353c4-49bc-4203-8900-5bd1bed5700f"),
			"PSLS_FIELDNAME_EnterpriseProjectFlag9"
		},
		{
			new Guid("332e0ef6-dcb8-4472-b99d-5c88a01ac8c8"),
			"PSLS_FIELDNAME_EnterpriseProjectFlag10"
		},
		{
			new Guid("a5fb8801-782a-46ba-a66f-db1045379b28"),
			"PSLS_FIELDNAME_EnterpriseProjectFlag11"
		},
		{
			new Guid("d9ecaf55-1ea7-49aa-8f24-809cb7a7bae3"),
			"PSLS_FIELDNAME_EnterpriseProjectFlag12"
		},
		{
			new Guid("9820c60b-714d-4605-9d31-d1664014dfe4"),
			"PSLS_FIELDNAME_EnterpriseProjectFlag13"
		},
		{
			new Guid("0e0371d9-4fe2-46d7-a961-6ba6f7aa1526"),
			"PSLS_FIELDNAME_EnterpriseProjectFlag14"
		},
		{
			new Guid("19ab0683-3783-4927-bfd1-1185bcd32903"),
			"PSLS_FIELDNAME_EnterpriseProjectFlag15"
		},
		{
			new Guid("9e5feca5-c54d-400b-aec1-0c36dbce8fd4"),
			"PSLS_FIELDNAME_EnterpriseProjectFlag16"
		},
		{
			new Guid("a5f08bb2-4db9-415d-9996-9c13ab23fbeb"),
			"PSLS_FIELDNAME_EnterpriseProjectFlag17"
		},
		{
			new Guid("de6b0665-eb32-452b-b087-471fec481d35"),
			"PSLS_FIELDNAME_EnterpriseProjectFlag18"
		},
		{
			new Guid("eafb7534-4ae5-4544-9856-00f1ebefab9c"),
			"PSLS_FIELDNAME_EnterpriseProjectFlag19"
		},
		{
			new Guid("2f8656fa-791e-4499-92df-d198fa2729a0"),
			"PSLS_FIELDNAME_EnterpriseProjectFlag20"
		},
		{
			new Guid("eaf5c30e-660c-4b2d-8539-e4e4abf95d08"),
			"PSLS_FIELDNAME_EnterpriseProjectNumber1"
		},
		{
			new Guid("d8059d71-401a-421d-a2d2-b66f5a6bd6d6"),
			"PSLS_FIELDNAME_EnterpriseProjectNumber2"
		},
		{
			new Guid("5aa15c0c-907c-48ea-a5bf-1096f1fc7d14"),
			"PSLS_FIELDNAME_EnterpriseProjectNumber3"
		},
		{
			new Guid("6207b3cf-4b89-4be5-88e1-a287e494001b"),
			"PSLS_FIELDNAME_EnterpriseProjectNumber4"
		},
		{
			new Guid("bcca67eb-83a0-4603-8d9f-fb22a03b14cc"),
			"PSLS_FIELDNAME_EnterpriseProjectNumber5"
		},
		{
			new Guid("d1b88dda-e454-4f97-99a7-cc5e37af3d6c"),
			"PSLS_FIELDNAME_EnterpriseProjectNumber6"
		},
		{
			new Guid("8608ec1a-bb0a-4bee-bb17-031c95175b63"),
			"PSLS_FIELDNAME_EnterpriseProjectNumber7"
		},
		{
			new Guid("979d8dc5-7b39-4866-8ae3-e585579b7aef"),
			"PSLS_FIELDNAME_EnterpriseProjectNumber8"
		},
		{
			new Guid("9ae8e625-b930-4450-add2-5d6e06285335"),
			"PSLS_FIELDNAME_EnterpriseProjectNumber9"
		},
		{
			new Guid("83a57c0b-8ac9-4e17-b02f-0ec8f77c9b39"),
			"PSLS_FIELDNAME_EnterpriseProjectNumber10"
		},
		{
			new Guid("282af4df-ae2b-43cf-9805-5441e507a9e9"),
			"PSLS_FIELDNAME_EnterpriseProjectNumber11"
		},
		{
			new Guid("ff4d6c6d-394d-4814-aa98-088cac8890fb"),
			"PSLS_FIELDNAME_EnterpriseProjectNumber12"
		},
		{
			new Guid("820a2585-f1b3-4fbf-966f-f8151d22bf17"),
			"PSLS_FIELDNAME_EnterpriseProjectNumber13"
		},
		{
			new Guid("b892b19a-15de-417b-b90e-5d33151acf3b"),
			"PSLS_FIELDNAME_EnterpriseProjectNumber14"
		},
		{
			new Guid("e783c7cb-240d-4dd1-aea0-c5f651405c2a"),
			"PSLS_FIELDNAME_EnterpriseProjectNumber15"
		},
		{
			new Guid("f45b0d13-a2f4-4cde-b2bd-2558b5403733"),
			"PSLS_FIELDNAME_EnterpriseProjectNumber16"
		},
		{
			new Guid("23c9d074-db45-4fc4-ae20-23dcfecb25bd"),
			"PSLS_FIELDNAME_EnterpriseProjectNumber17"
		},
		{
			new Guid("912ebe5e-85a4-4ceb-98ea-15699ae0d35b"),
			"PSLS_FIELDNAME_EnterpriseProjectNumber18"
		},
		{
			new Guid("8c9c36c2-4493-4a33-b40b-85b5a9732697"),
			"PSLS_FIELDNAME_EnterpriseProjectNumber19"
		},
		{
			new Guid("5e616648-6d5e-4d55-9062-50cb3a53441e"),
			"PSLS_FIELDNAME_EnterpriseProjectNumber20"
		},
		{
			new Guid("dc4d309a-5526-4b50-a775-98d331495b5b"),
			"PSLS_FIELDNAME_EnterpriseProjectNumber21"
		},
		{
			new Guid("3a0d6d45-8488-47dc-820e-f99a97be7dbf"),
			"PSLS_FIELDNAME_EnterpriseProjectNumber22"
		},
		{
			new Guid("82908ade-2db8-453a-99de-7aa4571bd979"),
			"PSLS_FIELDNAME_EnterpriseProjectNumber23"
		},
		{
			new Guid("b0fdf134-db5f-4683-887b-fb93da15c34b"),
			"PSLS_FIELDNAME_EnterpriseProjectNumber24"
		},
		{
			new Guid("87e62e47-b7b9-4e3d-a2a5-65b90dcba228"),
			"PSLS_FIELDNAME_EnterpriseProjectNumber25"
		},
		{
			new Guid("04efca40-9b26-4bd5-a707-1ca2f63265a7"),
			"PSLS_FIELDNAME_EnterpriseProjectNumber26"
		},
		{
			new Guid("ae62d627-6a92-4f76-9a9f-1c7fbf734c93"),
			"PSLS_FIELDNAME_EnterpriseProjectNumber27"
		},
		{
			new Guid("f707563b-cde6-4b92-9526-5445b3cb5f67"),
			"PSLS_FIELDNAME_EnterpriseProjectNumber28"
		},
		{
			new Guid("532a5ddb-1b73-4bf9-825b-f170b71c3d07"),
			"PSLS_FIELDNAME_EnterpriseProjectNumber29"
		},
		{
			new Guid("906eeec2-22ce-4e9d-a0bf-4b88f63dcc6b"),
			"PSLS_FIELDNAME_EnterpriseProjectNumber30"
		},
		{
			new Guid("e8ccc5a1-9e69-4bf5-93fe-1fd29c3418c9"),
			"PSLS_FIELDNAME_EnterpriseProjectNumber31"
		},
		{
			new Guid("9601fc7a-bf64-4a9f-84eb-247d7e46db3b"),
			"PSLS_FIELDNAME_EnterpriseProjectNumber32"
		},
		{
			new Guid("daf3abc4-0ed6-4517-95f6-b0db79ccd8e2"),
			"PSLS_FIELDNAME_EnterpriseProjectNumber33"
		},
		{
			new Guid("5654fb14-7502-4eaa-9b1b-85bd2948a302"),
			"PSLS_FIELDNAME_EnterpriseProjectNumber34"
		},
		{
			new Guid("103a6c77-8d15-4f8b-a546-c6115143777a"),
			"PSLS_FIELDNAME_EnterpriseProjectNumber35"
		},
		{
			new Guid("375cf84b-a011-484d-86b9-8a6e1568b8d3"),
			"PSLS_FIELDNAME_EnterpriseProjectNumber36"
		},
		{
			new Guid("e493cb4a-1817-44dc-a813-254c73e83a3e"),
			"PSLS_FIELDNAME_EnterpriseProjectNumber37"
		},
		{
			new Guid("663c2c1e-376d-47be-9f40-238151dd4592"),
			"PSLS_FIELDNAME_EnterpriseProjectNumber38"
		},
		{
			new Guid("3ea479f2-f61c-4ff1-a1bc-a65df139e2fa"),
			"PSLS_FIELDNAME_EnterpriseProjectNumber39"
		},
		{
			new Guid("97d372e2-39b8-4e5c-88e5-85e2b6827d67"),
			"PSLS_FIELDNAME_EnterpriseProjectNumber40"
		},
		{
			new Guid("78c2e468-b731-4100-89c7-aea793de6ae4"),
			"PSLS_FIELDNAME_EnterpriseProjectText1"
		},
		{
			new Guid("851b3d3d-f6e1-416c-85d2-49f85b724417"),
			"PSLS_FIELDNAME_EnterpriseProjectText2"
		},
		{
			new Guid("806e216f-8930-4601-8f55-3fde7334decd"),
			"PSLS_FIELDNAME_EnterpriseProjectText3"
		},
		{
			new Guid("b680c531-fbd8-4fe1-9f43-04c96a8b4bfd"),
			"PSLS_FIELDNAME_EnterpriseProjectText4"
		},
		{
			new Guid("1b91a7d9-c868-4f81-bf2e-0f9039335053"),
			"PSLS_FIELDNAME_EnterpriseProjectText5"
		},
		{
			new Guid("46744541-0990-48a9-a074-dd8a7f872374"),
			"PSLS_FIELDNAME_EnterpriseProjectText6"
		},
		{
			new Guid("576c1bb5-905f-4a31-82c8-e574d0d0dcc8"),
			"PSLS_FIELDNAME_EnterpriseProjectText7"
		},
		{
			new Guid("bc668570-12d2-45b1-9511-f957e49e8c8d"),
			"PSLS_FIELDNAME_EnterpriseProjectText8"
		},
		{
			new Guid("74dc6183-7a91-474a-946a-de85ec7d097f"),
			"PSLS_FIELDNAME_EnterpriseProjectText9"
		},
		{
			new Guid("19ca7bb5-caab-4c40-86ca-f17911118f10"),
			"PSLS_FIELDNAME_EnterpriseProjectText10"
		},
		{
			new Guid("9cbe2470-01b5-45d5-a36d-273acef1d997"),
			"PSLS_FIELDNAME_EnterpriseProjectText11"
		},
		{
			new Guid("cbb5a325-c54c-4e04-85d0-d336a5d9eb1a"),
			"PSLS_FIELDNAME_EnterpriseProjectText12"
		},
		{
			new Guid("dfca04db-5289-4afc-aa87-decc24670cfd"),
			"PSLS_FIELDNAME_EnterpriseProjectText13"
		},
		{
			new Guid("d92de22a-daf3-4a95-b8f2-7ccfe49c67fa"),
			"PSLS_FIELDNAME_EnterpriseProjectText14"
		},
		{
			new Guid("b949e2ea-740d-4957-9d93-d085de9885e2"),
			"PSLS_FIELDNAME_EnterpriseProjectText15"
		},
		{
			new Guid("536b2e29-1d13-4e62-ade5-7f88478e9aec"),
			"PSLS_FIELDNAME_EnterpriseProjectText16"
		},
		{
			new Guid("4d130c0e-8bfb-47e4-817e-43cccb91532a"),
			"PSLS_FIELDNAME_EnterpriseProjectText17"
		},
		{
			new Guid("54417760-330a-4e02-b33f-1c9b3e4ee490"),
			"PSLS_FIELDNAME_EnterpriseProjectText18"
		},
		{
			new Guid("dadf4796-2cd5-41a2-a92a-2898b27c9620"),
			"PSLS_FIELDNAME_EnterpriseProjectText19"
		},
		{
			new Guid("066f95cb-302f-4d7b-8b95-2f5065e5069b"),
			"PSLS_FIELDNAME_EnterpriseProjectText20"
		},
		{
			new Guid("b0969c6e-1d81-465d-be65-bca9f5911b42"),
			"PSLS_FIELDNAME_EnterpriseProjectText21"
		},
		{
			new Guid("270189be-b1dd-4a3b-a52e-41c3fc1ce7b4"),
			"PSLS_FIELDNAME_EnterpriseProjectText22"
		},
		{
			new Guid("38aacad1-d3df-4ca9-b083-362d751243de"),
			"PSLS_FIELDNAME_EnterpriseProjectText23"
		},
		{
			new Guid("d641ca43-73bc-453c-b530-b277371bc840"),
			"PSLS_FIELDNAME_EnterpriseProjectText24"
		},
		{
			new Guid("ab3fa2be-22d7-44ac-9fd3-9249f73622f8"),
			"PSLS_FIELDNAME_EnterpriseProjectText25"
		},
		{
			new Guid("36bce38f-c38b-40bc-8e5c-852646f96eb8"),
			"PSLS_FIELDNAME_EnterpriseProjectText26"
		},
		{
			new Guid("a3a70308-d6b2-4c1c-9f16-16f4477d8736"),
			"PSLS_FIELDNAME_EnterpriseProjectText27"
		},
		{
			new Guid("129699b4-4b56-4017-8f73-3054c90ca884"),
			"PSLS_FIELDNAME_EnterpriseProjectText28"
		},
		{
			new Guid("093cceaf-a20d-42c3-a48f-34debc03e2ec"),
			"PSLS_FIELDNAME_EnterpriseProjectText29"
		},
		{
			new Guid("0bf99b4a-0bde-4ff0-9023-0197b1e54251"),
			"PSLS_FIELDNAME_EnterpriseProjectText30"
		},
		{
			new Guid("d6845448-b1b8-4a90-89e3-5728eab807a7"),
			"PSLS_FIELDNAME_EnterpriseProjectText31"
		},
		{
			new Guid("8fda8578-c536-4a1c-ae5b-64352cc12d98"),
			"PSLS_FIELDNAME_EnterpriseProjectText32"
		},
		{
			new Guid("d323d44e-a393-4ba4-8526-0d57d1d761b9"),
			"PSLS_FIELDNAME_EnterpriseProjectText33"
		},
		{
			new Guid("93a109bc-bd4e-4eee-aa80-c3a5db4715e6"),
			"PSLS_FIELDNAME_EnterpriseProjectText34"
		},
		{
			new Guid("7491aac7-11cd-4f1b-833e-75f7292ceef1"),
			"PSLS_FIELDNAME_EnterpriseProjectText35"
		},
		{
			new Guid("f9ee5bb1-6ea8-4eff-afec-d4b2c868f255"),
			"PSLS_FIELDNAME_EnterpriseProjectText36"
		},
		{
			new Guid("bc14cdde-e7b5-4045-85a3-272ab08dc755"),
			"PSLS_FIELDNAME_EnterpriseProjectText37"
		},
		{
			new Guid("0ab6925d-fe4d-4d65-9d61-c5147e053d00"),
			"PSLS_FIELDNAME_EnterpriseProjectText38"
		},
		{
			new Guid("f1506c95-ae44-40b8-8e58-7ebdaec49717"),
			"PSLS_FIELDNAME_EnterpriseProjectText39"
		},
		{
			new Guid("414d05c5-4c4b-4e65-9672-c39a5a60640a"),
			"PSLS_FIELDNAME_EnterpriseProjectText40"
		},
		{
			ViewConstants.EngagementSubmitterResName,
			"PSLS_FIELDNAME_EngagementSubmitterResName"
		},
		{
			ViewConstants.EngagementName,
			"PSLS_FIELDNAME_EngagementName"
		},
		{
			ViewConstants.EngagementProjectName,
			"PSLS_FIELDNAME_Project"
		},
		{
			ViewConstants.EngagementReviewerResName,
			"PSLS_FIELDNAME_EngagementReviewerResName"
		},
		{
			ViewConstants.EngagementResName,
			"PSLS_FIELDNAME_ResourceName"
		},
		{
			ViewConstants.EngagementState,
			"PSLS_FIELDNAME_EngagementState"
		},
		{
			ViewConstants.EngagementStartDate,
			"PSLS_FIELDNAME_EngagementProposedStart"
		},
		{
			ViewConstants.EngagementFinishDate,
			"PSLS_FIELDNAME_EngagementProposedFinish"
		},
		{
			ViewConstants.EngagementWork,
			"PSLS_FIELDNAME_EngagementProposedWork"
		},
		{
			ViewConstants.EngagementMaxUnit,
			"PSLS_FIELDNAME_EngagementProposedUnits"
		},
		{
			ViewConstants.EngagementLastModified,
			"PSLS_FIELDNAME_EngagementLastModified"
		},
		{
			ViewConstants.EngagementCreatedDate,
			"PSLS_FIELDNAME_Created"
		},
		{
			ViewConstants.EngagementSubmittedDate,
			"PSLS_FIELDNAME_EngagementSubmitted"
		},
		{
			ViewConstants.EngagementReviewedDate,
			"PSLS_FIELDNAME_EngagementReviewed"
		},
		{
			ViewConstants.EngagementProposedStartDate,
			"PSLS_FIELDNAME_EngagementProposedStart"
		},
		{
			ViewConstants.EngagementProposedFinishDate,
			"PSLS_FIELDNAME_EngagementProposedFinish"
		},
		{
			ViewConstants.EngagementProposedWork,
			"PSLS_FIELDNAME_EngagementProposedWork"
		},
		{
			ViewConstants.EngagementProposedMaxUnit,
			"PSLS_FIELDNAME_EngagementProposedUnits"
		},
		{
			ViewConstants.EngagementCommittedStartDate,
			"PSLS_FIELDNAME_EngagementCommittedStart"
		},
		{
			ViewConstants.EngagementCommittedFinishDate,
			"PSLS_FIELDNAME_EngagementCommittedFinish"
		},
		{
			ViewConstants.EngagementCommittedWork,
			"PSLS_FIELDNAME_EngagementCommittedWork"
		},
		{
			ViewConstants.EngagementCommittedMaxUnit,
			"PSLS_FIELDNAME_EngagementCommittedUnits"
		}
	};

	public static string TryGetViewFieldToken(Guid fieldGuid)
	{
		s_viewFieldsNameTokens.TryGetValue(fieldGuid, out var value);
		return value;
	}
}
