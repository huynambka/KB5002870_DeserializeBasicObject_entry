using System;
using Microsoft.SharePoint.Client;

namespace Microsoft.Office.Project.Server.Library;

public class Workflow
{
	public enum StrategicImpactBehavior
	{
		ReadOnly,
		ReadWrite,
		Required
	}

	[ClientCallableType(ServerTypeId = "05252418-2cff-4fa7-8a94-12315a88a451", Name = "WorkflowStageStatus", ClientLibraryTargets = ClientLibraryTargets.RESTful)]
	public enum StageStatus
	{
		NotStarted,
		WaitingForInput,
		WaitingForApproval,
		WorkflowProcessing,
		Completed,
		CompletedWithErrors,
		WorkflowCompleted
	}

	public enum WorkflowState
	{
		None,
		NoWorkflow,
		Running,
		Failed
	}

	public enum CustomFieldBehavior
	{
		NotControlled,
		ReadOnly,
		Required
	}

	public class BasicProjectPlanEnterpriseProjectType
	{
		public static readonly Guid EnterpriseProjectTypeUid = new Guid("09FA52B4-059B-4527-926E-99F9BE96437A");

		public static readonly Guid VisibilityEnterpriseProjectTypeUid = new Guid("F4066FEC-BD67-4db9-8E6F-9CB3D3B297A6");
	}

	public class SampleWorkflow
	{
		public class Phases
		{
			public static readonly Guid CreateUid = new Guid("D8BC257B-C2EC-4186-8A5B-44B5B7F21D82");

			public static readonly Guid SelectUid = new Guid("E4DF25DB-9587-4308-B504-48F985698074");

			public static readonly Guid PlanUid = new Guid("4C997519-D9CA-468D-A609-B0015F0D7345");

			public static readonly Guid ManageUid = new Guid("8C1B13E8-E4D6-4B62-8663-FFB1C22D7653");

			public static readonly Guid FinishUid = new Guid("D22D56E5-B4AD-4a59-B1D2-CC1FD9945E64");
		}

		public class Stages
		{
			public static readonly Guid InitialReviewUid = new Guid("1C18BA89-CC47-49C6-B0CE-8EE3BAF4FB84");

			public static readonly Guid RejectedUid = new Guid("1368AF1B-911E-4829-B51C-2A591AFD3B39");

			public static readonly Guid SelectionReviewUid = new Guid("E19C4FFA-C217-4B3A-8846-B9376209803B");

			public static readonly Guid ProposalSummaryUid = new Guid("4FD56302-CB51-4a81-958C-47D499456A61");

			public static readonly Guid ProposalDetailsUid = new Guid("400060E9-5F2B-4e60-82F6-451B83165190");

			public static readonly Guid AutomatedRejectionUid = new Guid("C39007F5-9338-4a0f-AF99-761DC7A2E97C");

			public static readonly Guid ProposalSelectionUid = new Guid("42BEDFBA-8F22-471c-B023-A6C74030DD61");

			public static readonly Guid NotSelectedUid = new Guid("CEB058A6-4E4D-4583-86DC-052FAD340912");

			public static readonly Guid ResourcePlanningUid = new Guid("A36151DB-242E-4db8-9575-C64876858D12");

			public static readonly Guid SchedulingUid = new Guid("8209907F-0504-4e81-ADC2-78FACF37FFF4");

			public static readonly Guid CancelledUid = new Guid("00423DC2-2DF9-43B4-8FFA-0B95940841C9");

			public static readonly Guid ExecutionUid = new Guid("43A1EB7B-562D-42E8-9A96-88817EF74295");

			public static readonly Guid CancelledAfterPartialExecutionUid = new Guid("068509C8-5629-4EB2-B9B7-B0C1DAF68A33");

			public static readonly Guid PostImplementationReviewUid = new Guid("0A659E52-188F-41cc-A251-940E1884A581");

			public static readonly Guid CompletedUid = new Guid("08307B05-D6C8-4fb3-87C1-1E5992C1C996");
		}

		public class CustomFields
		{
			public static readonly Guid PrimaryObjectiveUid = new Guid("EDA98E8A-6E2C-49F4-BDF0-97E8D3941E3E");

			public static readonly Guid BusinessNeedUid = new Guid("F9BFB740-235A-4ED9-AF51-B41130FAE283");

			public static readonly Guid ProposedCostUid = new Guid("DC68B96A-965E-4B25-AC8A-15A5DF729831");

			public static readonly Guid AreasImpactedUid = new Guid("178DCAEC-4F4F-4968-A768-8CACD5CF60A7");

			public static readonly Guid ComplianceProjectUid = new Guid("7334E2CD-60E5-40A0-9419-0073437BEA5F");

			public static readonly Guid AssumptionsUid = new Guid("381B5BB4-2E88-4F73-86E7-F6FFB5E58958");

			public static readonly Guid GoalsUid = new Guid("87369D83-9114-4020-967B-CB6325F262BD");

			public static readonly Guid PostImplReviewDateUid = new Guid("553AB17C-3687-47ca-A431-59EA57DC94BC");

			public static readonly Guid PostImplReviewNotesUid = new Guid("C5D0A3F5-4F6C-4ffa-9103-DE6B7FEFC736");

			public static readonly Guid ProposedStartDateUid = new Guid("0F23BFA7-74AE-4794-BAA7-BFCD3FC9512A");

			public static readonly Guid ProposedFinishDateUid = new Guid("59A099A5-E78E-4801-BC3C-C5F9D4732C21");

			public static readonly Guid ApprovedStartDateUid = new Guid("22E64B13-32DE-466e-B433-04241A26C575");

			public static readonly Guid ApprovedFinishDateUid = new Guid("5B21E11D-0B2F-4d93-8995-F4A6625EB3EB");
		}

		public class LookupTables
		{
			public static readonly Guid PrimaryObjectiveLTUid = new Guid("9D02DFC9-CDE1-4087-B278-7745086C0830");

			public static readonly Guid PrimaryObjectiveRegulatoryLTValueUid = new Guid("A3B0C914-4E8A-4E68-9713-56BF86ACA037");

			public static readonly Guid PrimaryObjectiveBusinessGrowthLTValueUid = new Guid("4FCD1A3D-5767-4BF1-8C24-1BB54B4EBE46");

			public static readonly Guid PrimaryObjectiveInfrastructureLTValueUid = new Guid("B8122224-B4F9-4391-80CE-89E95E549F38");

			public static readonly Guid PrimaryObjectiveDevelopmentLTValueUid = new Guid("3117B304-F814-47D2-BB4C-236801F402C2");

			public static readonly Guid PrimaryObjectiveEnhancementsLTValueUid = new Guid("C7D677CC-E88C-4715-922C-D88C555FB881");

			public static readonly Guid PrimaryObjectiveInternalEfficienciesLTValueUid = new Guid("C60EB311-6BB6-46FF-8744-692EE78FDED2");

			public static readonly Guid PrimaryObjectiveHRLTValueUid = new Guid("CFD8A267-E6D8-41FD-A3C1-E75A48250B69");

			public static readonly Guid PrimaryObjectiveOtherLTValueUid = new Guid("81E69D2B-0DCF-43c9-B5B4-7920A674A023");

			public static readonly Guid AreasImpactedLTUid = new Guid("4B5AA4D3-80CE-4346-BBCC-DD797A111706");

			public static readonly Guid AreasImpactedFinanceLTValueUid = new Guid("DD397B5F-1AC5-4F7F-93B5-CEB51027144C");

			public static readonly Guid AreasImpactedMarketingLTValueUid = new Guid("37242CC0-EA3A-4630-911A-3B3A25CB96D3");

			public static readonly Guid AreasImpactedProductDevelopmentLTValueUid = new Guid("8473F66D-83C5-4860-9466-10459EE0EBD5");

			public static readonly Guid AreasImpactedHRLTValueUid = new Guid("A39BE83D-D5F5-443F-A2F0-24B39D4E2D55");

			public static readonly Guid AreasImpactedSalesLTValueUid = new Guid("39735622-4D43-43c6-A7AF-ECB3A42F6959");
		}

		public static readonly string OfficeTaskOutcomes = "Approved,;Rejected,";

		public static readonly Guid EnterpriseProjectTypeUid = new Guid("E663D9DC-F78D-4A4E-AC21-B28D22865F58");
	}

	public class CustomFields
	{
		public static readonly Guid WorkflowStageNameUid = new Guid("0000574E-CE35-4550-A53E-AE3BE7EB626C");

		public static readonly Guid WorkflowPhaseNameUid = new Guid("0000DD7F-E625-427f-BA00-8BA66A1F9DEF");

		public static readonly Guid WorkflowStageInfoUid = new Guid("0000660A-96BA-46f5-A808-5A3EA4DCB986");

		public static readonly Guid WorkflowStateUid = new Guid("000041C4-7CAF-4c4a-9971-1539B725ED28");

		public static readonly Guid WorkflowStateNameUid = new Guid("B7AF60FB-592A-4656-A324-4BEB4330F2A2");
	}

	public const string WorkflowHistoryListUrl = "Project Server Workflow History";

	public const string WorkflowTaskListUrl = "Project Server Workflow Tasks";

	public static readonly string InStageRowFilterString = $"STAGE_STATUS IN ({1}, {2}, {3}) ";

	public static readonly string InStageOrWithErrorRowFilterString = $"STAGE_STATUS IN ({1}, {2}, {3}, {5}) ";

	public static readonly string InStageOrWorkflowCompletedOrWithErrorRowFilterString = $"STAGE_STATUS IN ({1}, {2}, {3}, {5}, {6}) ";

	public static readonly Guid EnterpriseProjectTypeEntityUid = new Guid("ECB51A78-71C9-4271-B296-FD6166C5402C");

	public static readonly Guid WorkflowCleanupTimerJobUid = new Guid("f6f64e76-d768-4126-9e8c-84133635c41b");

	public static readonly Guid EndOfWorkflowStageUid = new Guid("F4B904CB-E6BF-463c-A5B7-1134CD616DEF");

	public static bool IsInStage(StageStatus status)
	{
		if (status != StageStatus.WaitingForInput && status != StageStatus.WaitingForApproval)
		{
			return status == StageStatus.WorkflowProcessing;
		}
		return true;
	}

	public static bool IsInStageWaiting(StageStatus status)
	{
		if (status != StageStatus.WaitingForInput)
		{
			return status == StageStatus.WaitingForApproval;
		}
		return true;
	}

	public static bool IsStageCompleted(StageStatus status)
	{
		if (status != StageStatus.Completed && status != StageStatus.CompletedWithErrors)
		{
			return status == StageStatus.WorkflowCompleted;
		}
		return true;
	}

	public static bool IsWorkflowCompleted(StageStatus status)
	{
		if (status != StageStatus.CompletedWithErrors)
		{
			return status == StageStatus.WorkflowCompleted;
		}
		return true;
	}

	public static bool IsStageNotStarted(StageStatus status)
	{
		return status == StageStatus.NotStarted;
	}
}
