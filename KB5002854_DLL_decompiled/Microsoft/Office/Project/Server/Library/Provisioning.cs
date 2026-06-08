using System.Collections.Generic;

namespace Microsoft.Office.Project.Server.Library;

internal static class Provisioning
{
	public enum FeatureAction
	{
		Create,
		Upgrade,
		Delete
	}

	public const string Id = "Id";

	public const string CustomField = "CustomField";

	public const string LookupTable = "LookupTable";

	public const string Module = "Module";

	public const string ProjectServerEntity = "ProjectServerEntity";

	public const string IsProjectServerProvisionModuleAttrName = "IsProjectServerProvisionModule";

	public const string WorkflowPhase = "WorkflowPhase";

	public const string WorkflowStage = "WorkflowStage";

	public const string EnterpriseProjectType = "EnterpriseProjectType";

	public const string EventHandler = "EventHandler";

	public static SortedList<int, string> ProvisionOrder = new SortedList<int, string>
	{
		{ 0, "Microsoft.Office.Project.Server.Extensibility.ProvisionWorkflowPhases" },
		{ 1, "Microsoft.Office.Project.Server.Extensibility.ProvisionLookupTables" },
		{ 2, "Microsoft.Office.Project.Server.Extensibility.ProvisionCustomFields" },
		{ 3, "Microsoft.Office.Project.Server.Extensibility.ProvisionWorkflowStages" },
		{ 4, "Microsoft.Office.Project.Server.Extensibility.ProvisionEnterpriseProjectTypes" },
		{ 5, "Microsoft.Office.Project.Server.Extensibility.ProvisionEventHandlers" }
	};
}
