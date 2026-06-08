namespace Microsoft.ProjectServer.Client;

public enum ResourceType
{
	WinProjScratchpadResource = -1,
	WinProjUnknownResource = -2,
	WinProjUnassignedResource = -3,
	WinProjSummaryResource = -4,
	PureUser = 1,
	WorkResource = 2,
	CAN_LOG_IN_MAXIMUM = 20,
	GenericWorkResource = 20,
	MaterialResource = 21,
	GenericMaterialResource = 22,
	CostResources = 25,
	GenericCostResources = 26,
	IS_NONBUDGET_TYPE_MAXIMUM = 50,
	BudgetWorkResource = 50,
	BudgetCostResource = 51,
	BudgetMaterialResource = 52,
	GenericBudgetWorkResource = 53,
	GenericBudgetCostResource = 54,
	GenericBudgetMaterialResource = 55,
	INACTIVATED_OFFSET = 100
}
