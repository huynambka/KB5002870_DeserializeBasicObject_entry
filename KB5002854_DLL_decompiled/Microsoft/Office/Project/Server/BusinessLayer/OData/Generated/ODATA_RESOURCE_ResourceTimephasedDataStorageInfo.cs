using System;

namespace Microsoft.Office.Project.Server.BusinessLayer.OData.Generated;

internal class ODATA_RESOURCE_ResourceTimephasedDataStorageInfo : EntityStorageInfo
{
	protected ODATA_RESOURCE_ResourceTimephasedDataStorageInfo(IODataContext context, ReferencesBuilder refBuilder)
		: base(context, refBuilder)
	{
	}

	public static EntityStorageInfo GetInstance(IODataContext context)
	{
		return new ODATA_RESOURCE_ResourceTimephasedDataStorageInfo(context, ReferencesBuilder.GetInstance("ODATA_RESOURCE_ResourceTimephasedData", "MSP_EpmResourceByDay", context, "", new KeyPropertyInfo
		{
			PropertyName = "ODATA_RESOURCE_ResourceId",
			ColumnName = "ResourceUID"
		}, new KeyPropertyInfo
		{
			PropertyName = "ODATA_RESOURCE_TimeByDay",
			ColumnName = "TimeByDay"
		}));
	}

	public override bool TryGetColumnRef(string propertyName, out SqlColumnReferenceBase sqlColumnRef)
	{
		if (base.TryGetColumnRef(propertyName, out sqlColumnRef))
		{
			return true;
		}
		IOdataResourceManager instance = OdataResourceManager.Instance;
		switch (instance.GetResourceIdForString(propertyName, context.LanguageCulture))
		{
		case "ODATA_RESOURCE_ResourceId":
			sqlColumnRef = AddPropertyReference(propertyName, "ResourceUID", "MSP_EpmResourceByDay", null);
			break;
		case "ODATA_RESOURCE_TimeByDay":
			sqlColumnRef = AddPropertyReference(propertyName, "TimeByDay", "MSP_EpmResourceByDay", null);
			break;
		case "ODATA_RESOURCE_BaseCapacity":
			sqlColumnRef = AddPropertyReference(propertyName, "BaseCapacity", "MSP_EpmResourceByDay", null);
			break;
		case "ODATA_RESOURCE_Capacity":
			sqlColumnRef = AddPropertyReference(propertyName, "Capacity", "MSP_EpmResourceByDay", null);
			break;
		case "ODATA_RESOURCE_FiscalPeriodId":
			sqlColumnRef = AddPropertyReference(propertyName, "FiscalPeriodUID", "MSP_TimeByDay", null);
			break;
		case "ODATA_RESOURCE_ResourceModifiedDate":
			sqlColumnRef = AddPropertyReference(propertyName, "ResourceModifiedDate", "MSP_EpmResource", null);
			break;
		case "ODATA_RESOURCE_ResourceName":
			sqlColumnRef = AddPropertyReference(propertyName, "ResourceName", "MSP_EpmResource", null);
			break;
		default:
			sqlColumnRef = null;
			return false;
		}
		return true;
	}

	public override void ExecuteForEachProperty(Action<string, SqlColumnReferenceBase> methodToExecuteForEachProperty)
	{
		IOdataResourceManager instance = OdataResourceManager.Instance;
		ExecuteForPropertyName(instance.GetStringValue("ODATA_RESOURCE_BaseCapacity", context.LanguageCulture), methodToExecuteForEachProperty);
		ExecuteForPropertyName(instance.GetStringValue("ODATA_RESOURCE_Capacity", context.LanguageCulture), methodToExecuteForEachProperty);
		ExecuteForPropertyName(instance.GetStringValue("ODATA_RESOURCE_FiscalPeriodId", context.LanguageCulture), methodToExecuteForEachProperty);
		ExecuteForPropertyName(instance.GetStringValue("ODATA_RESOURCE_ResourceId", context.LanguageCulture), methodToExecuteForEachProperty);
		ExecuteForPropertyName(instance.GetStringValue("ODATA_RESOURCE_ResourceModifiedDate", context.LanguageCulture), methodToExecuteForEachProperty);
		ExecuteForPropertyName(instance.GetStringValue("ODATA_RESOURCE_ResourceName", context.LanguageCulture), methodToExecuteForEachProperty);
		ExecuteForPropertyName(instance.GetStringValue("ODATA_RESOURCE_TimeByDay", context.LanguageCulture), methodToExecuteForEachProperty);
		base.ExecuteForEachProperty(methodToExecuteForEachProperty);
	}

	protected override ICustomFieldData LazyInitializeCustomFieldData()
	{
		return null;
	}

	protected override JoinProvider GetJoinProvider()
	{
		JoinProvider instance = JoinProvider.GetInstance();
		SqlConditionPart onClause = BuildOnClause("{0}={1}", BuildColumnReference("ResourceUID", "MSP_EpmResourceByDay", null), BuildColumnReference("ResourceUID", "MSP_EpmResource", null));
		SqlJoinReference sqlJoinReference = BuildJoin("MSP_EpmResource", null, JoinType.LEFT_JOIN, onClause);
		instance.AppendJoinToPath("MSP_EpmResource", sqlJoinReference);
		onClause = BuildOnClause("{0} = {1}", BuildColumnReference("TimeByDay", "MSP_EpmResourceByDay", null), BuildColumnReference("TimeByDay", "MSP_TimeByDay", null));
		sqlJoinReference = BuildJoin("MSP_TimeByDay", null, JoinType.LEFT_JOIN, onClause);
		instance.AppendJoinToPath("MSP_TimeByDay", sqlJoinReference);
		return instance;
	}

	protected override JoinProvider GetNavigationalJoinProvider()
	{
		JoinProvider instance = JoinProvider.GetInstance();
		IOdataResourceManager instance2 = OdataResourceManager.Instance;
		SqlConditionPart onClause = BuildOnClause("{0}={1}", BuildColumnReference("ResourceUID", "MSP_EpmResourceByDay", null), BuildColumnReference("ResourceUID", "MSP_EpmResource", null));
		SqlJoinReference sqlJoinReference = BuildJoin("MSP_EpmResourceByDay", null, JoinType.LEFT_JOIN, onClause);
		instance.AppendJoinToPath(instance2.GetStringValue("ODATA_RESOURCE_Resource", context.LanguageCulture), sqlJoinReference);
		onClause = BuildOnClause("{0} = {1}", BuildColumnReference("TimeByDay", "MSP_EpmResourceByDay", null), BuildColumnReference("TimeByDay", "MSP_TimeByDay", null));
		sqlJoinReference = BuildJoin("MSP_EpmResourceByDay", null, JoinType.LEFT_JOIN, onClause);
		instance.AppendJoinToPath(instance2.GetStringValue("ODATA_RESOURCE_Time", context.LanguageCulture), sqlJoinReference);
		return instance;
	}
}
