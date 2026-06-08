using System;

namespace Microsoft.Office.Project.Server.Library;

public class Optimizer
{
	public enum OptimizerEntities
	{
		Project,
		Program,
		Application,
		Driver,
		Process,
		ArchitectureDriver,
		ProcessFunction
	}

	public enum DependencyTypes
	{
		MutualExclusion = 0,
		MutualInclusion = 1,
		Dependency = 2,
		FinishToStart = 7
	}

	public enum DependencyPositions
	{
		Master,
		Default
	}

	public enum PrioritizationType
	{
		BinaryUsingPrioritization,
		BinaryUsingCustomFields
	}

	public enum AnalysisType
	{
		Cost = 0,
		Cost_and_Schedule = 2
	}

	public enum Solver
	{
		Disolver
	}

	public enum ForceStatus
	{
		ForceIn,
		ForceOut,
		Auto
	}

	public enum DecisionResult
	{
		Out,
		In
	}

	public enum OptimizationStep
	{
		None,
		DriverToDriver,
		ProjectToDriver
	}

	public enum AutoWeights
	{
		DoNotUseAutoWeights,
		UseAutoWeights
	}

	public enum MetricType
	{
		Totals,
		BubbleSize
	}

	public enum MetricUsage
	{
		Cost,
		Schedule
	}

	public enum CommittedDecisionResult
	{
		ForcedIn,
		ForcedOut,
		Out,
		In
	}

	public static class GridCellStyleIds
	{
		public static readonly string GroupSelected = "GroupSelected";

		public static readonly string GroupUnselected = "GroupUnselected";

		public static readonly string ForcedIn = "_itemStyle_ForceIn";

		public static readonly string ForcedOut = "_itemStyle_ForceOut";

		public static readonly string Auto = "_itemStyle_Auto";

		public static readonly string MovedIn = "_itemStyle_MovedIn";

		public static readonly string MovedOut = "_itemStyle_MovedOut";

		public static readonly string Unchanged = "_itemStyle_Unchanged";

		public static readonly string StatusIn = "_itemStyle_StatusIn";

		public static readonly string StatusOut = "_itemStyle_StatusOut";

		public static readonly string Priority = "PriorityCustomStyle";
	}

	public static class Colors
	{
		public static readonly string GroupSelectedBackground = "#C3D69B";

		public static readonly string GroupSelectedForeground = "#000000";

		public static readonly string GroupUnselectedBackground = "#595959";

		public static readonly string GroupUnselectedForeground = "#FFFFFF";

		public static readonly string ForceInBackground = "#77933C";

		public static readonly string ForceInForeground = "#000000";

		public static readonly string ForceOutBackground = "#C00000";

		public static readonly string ForceOutForeground = "#000000";

		public static readonly string MovedInBackground = ForceInBackground;

		public static readonly string MovedInForeground = ForceInForeground;

		public static readonly string MovedOutBackground = ForceOutBackground;

		public static readonly string MovedOutForeground = ForceOutForeground;

		public static readonly string StatusInBackground = "#D7E4BD";

		public static readonly string StatusInForeground = "#000000";

		public static readonly string StatusOutBackground = "#7F7F7F";

		public static readonly string StatusOutForeground = "#000000";
	}

	public const int MaxProjectsInAnalysis = 800;

	public const int MaxDriversInPrioritization = 15;

	public static readonly Guid PROJECT_IMPACT_ENTITY_UID = new Guid("11D24705-BD9C-4a66-8165-35DBC9D72CD9");

	public static readonly Guid RELATIVE_IMPORTANCE_ENTITY_UID = new Guid("2E8242F7-2B0A-4232-B47D-673A380E12ED");

	public static readonly Guid DRIVER_ENTITY_UID = new Guid("84BB516B-D7DF-46B3-A167-7D6F7AEB5086");

	public static readonly Guid ANALYSIS_ENTITY_UID = new Guid("19F24A82-F722-4F89-AB21-DBB47f6A1A0C");

	public static readonly Guid PRIORITIZATION_ENTITY_UID = new Guid("E19DDA4D-94C0-430c-822B-97BAC2FC427A");

	public static readonly Guid MetricUidStrategicValue = new Guid("1136A0E4-907A-4D92-A921-1413A98525CF");

	public static readonly Guid MetricUidProjectsSelected = new Guid("E4E575FD-06F2-41B4-8429-60fDA1ECC7BA");

	public static readonly Guid ForceInUid = new Guid("4B4B4371-0F5A-4b0d-A4C5-B2053945F9EA");

	public static readonly Guid ForceOutUid = new Guid("90A49CE0-310D-4ca8-BD21-764E0B7F63E1");

	public static readonly Guid AutoUid = new Guid("59E7F518-0599-4829-900F-AF6A5AB18F8B");

	public static readonly string ConstraintPrefix = "CONSTRAINT_";

	public static readonly string PriorityColumnName = "SOLUTION_PROJ_PRIORITY";

	public static readonly string StatusColumnName = "SOLUTION_PROJ_STATUS";

	public static readonly string ForcedStatusColumnName = "SOLUTION_PROJ_FORCE_LT_STRUCT_UID";

	public static readonly string MovedStatusColumnName = "SOLUTION_PROJ_MOVED_STATUS";
}
