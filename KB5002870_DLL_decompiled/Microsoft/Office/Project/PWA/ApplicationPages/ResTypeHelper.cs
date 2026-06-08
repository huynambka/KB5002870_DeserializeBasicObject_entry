using Microsoft.Office.Project.Server.Library;

namespace Microsoft.Office.Project.PWA.ApplicationPages;

public static class ResTypeHelper
{
	public static CoreResType GetCoreResType(Resource.Type type)
	{
		type = (Resource.Type)((int)type % 100);
		switch (type)
		{
		case Resource.Type.PureUser:
		case Resource.Type.WorkResource:
		case Resource.Type.CAN_LOG_IN_MAXIMUM:
		case Resource.Type.IS_NONBUDGET_TYPE_MAXIMUM:
		case Resource.Type.GenericBudgetWorkResource:
			return CoreResType.work;
		case Resource.Type.MaterialResource:
		case Resource.Type.GenericMaterialResource:
		case Resource.Type.BudgetMaterialResource:
		case Resource.Type.GenericBudgetMaterialResource:
			return CoreResType.material;
		case Resource.Type.CostResources:
		case Resource.Type.GenericCostResources:
		case Resource.Type.BudgetCostResource:
		case Resource.Type.GenericBudgetCostResource:
			return CoreResType.cost;
		default:
			return CoreResType.work;
		}
	}

	public static bool IsGenericType(Resource.Type type)
	{
		type = (Resource.Type)((int)type % 100);
		switch (type)
		{
		case Resource.Type.PureUser:
		case Resource.Type.WorkResource:
		case Resource.Type.MaterialResource:
		case Resource.Type.CostResources:
		case Resource.Type.IS_NONBUDGET_TYPE_MAXIMUM:
		case Resource.Type.BudgetCostResource:
		case Resource.Type.BudgetMaterialResource:
			return false;
		case Resource.Type.CAN_LOG_IN_MAXIMUM:
		case Resource.Type.GenericMaterialResource:
		case Resource.Type.GenericCostResources:
		case Resource.Type.GenericBudgetWorkResource:
		case Resource.Type.GenericBudgetCostResource:
		case Resource.Type.GenericBudgetMaterialResource:
			return true;
		default:
			return false;
		}
	}

	public static bool IsBudgetType(Resource.Type type)
	{
		type = (Resource.Type)((int)type % 100);
		return type >= Resource.Type.IS_NONBUDGET_TYPE_MAXIMUM;
	}
}
