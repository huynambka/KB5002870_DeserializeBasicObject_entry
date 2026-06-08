using System;

namespace Microsoft.Office.Project.Server.BusinessLayer.OData.Generated;

internal class ODATA_RESOURCE_PrioritizationStorageInfo : EntityStorageInfo
{
	protected ODATA_RESOURCE_PrioritizationStorageInfo(IODataContext context, ReferencesBuilder refBuilder)
		: base(context, refBuilder)
	{
	}

	public static EntityStorageInfo GetInstance(IODataContext context)
	{
		return new ODATA_RESOURCE_PrioritizationStorageInfo(context, ReferencesBuilder.GetInstance("ODATA_RESOURCE_Prioritization", "MSP_EpmPrioritization_UserView", context, "", new KeyPropertyInfo
		{
			PropertyName = "ODATA_RESOURCE_PrioritizationId",
			ColumnName = "PrioritizationUID"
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
		case "ODATA_RESOURCE_PrioritizationId":
			sqlColumnRef = AddPropertyReference(propertyName, "PrioritizationUID", "MSP_EpmPrioritization_UserView", null);
			break;
		case "ODATA_RESOURCE_ConsistencyRatio":
			sqlColumnRef = AddPropertyReference(propertyName, "ConsistencyRatio", "MSP_EpmPrioritization_UserView", null);
			break;
		case "ODATA_RESOURCE_CreatedByResourceId":
			sqlColumnRef = AddPropertyReference(propertyName, "CreatedByResourceUID", "MSP_EpmPrioritization_UserView", null);
			break;
		case "ODATA_RESOURCE_CreatedByResourceName":
			sqlColumnRef = AddPropertyReference(propertyName, "CreatedByResourceName", "MSP_EpmPrioritization_UserView", null);
			break;
		case "ODATA_RESOURCE_DepartmentId":
			sqlColumnRef = AddPropertyReference(propertyName, "DepartmentUID", "MSP_EpmPrioritization_UserView", null);
			break;
		case "ODATA_RESOURCE_DepartmentName":
			sqlColumnRef = AddPropertyReference(propertyName, "DepartmentName", "MSP_EpmPrioritization_UserView", null);
			break;
		case "ODATA_RESOURCE_ModifiedByResourceId":
			sqlColumnRef = AddPropertyReference(propertyName, "ModifiedByResourceUID", "MSP_EpmPrioritization_UserView", null);
			break;
		case "ODATA_RESOURCE_ModifiedByResourceName":
			sqlColumnRef = AddPropertyReference(propertyName, "ModifiedByResourceName", "MSP_EpmPrioritization_UserView", null);
			break;
		case "ODATA_RESOURCE_PrioritizationCreatedDate":
			sqlColumnRef = AddPropertyReference(propertyName, "CreatedDate", "MSP_EpmPrioritization_UserView", null);
			break;
		case "ODATA_RESOURCE_PrioritizationDescription":
			sqlColumnRef = AddPropertyReference(propertyName, "PrioritizationDescription", "MSP_EpmPrioritization_UserView", null);
			break;
		case "ODATA_RESOURCE_PrioritizationIsManual":
			sqlColumnRef = AddPropertyReference(propertyName, "PrioritizationIsManual", "MSP_EpmPrioritization_UserView", null);
			break;
		case "ODATA_RESOURCE_PrioritizationModifiedDate":
			sqlColumnRef = AddPropertyReference(propertyName, "ModifiedDate", "MSP_EpmPrioritization_UserView", null);
			break;
		case "ODATA_RESOURCE_PrioritizationName":
			sqlColumnRef = AddPropertyReference(propertyName, "PrioritizationName", "MSP_EpmPrioritization_UserView", null);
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
		ExecuteForPropertyName(instance.GetStringValue("ODATA_RESOURCE_ConsistencyRatio", context.LanguageCulture), methodToExecuteForEachProperty);
		ExecuteForPropertyName(instance.GetStringValue("ODATA_RESOURCE_CreatedByResourceId", context.LanguageCulture), methodToExecuteForEachProperty);
		ExecuteForPropertyName(instance.GetStringValue("ODATA_RESOURCE_CreatedByResourceName", context.LanguageCulture), methodToExecuteForEachProperty);
		ExecuteForPropertyName(instance.GetStringValue("ODATA_RESOURCE_DepartmentId", context.LanguageCulture), methodToExecuteForEachProperty);
		ExecuteForPropertyName(instance.GetStringValue("ODATA_RESOURCE_DepartmentName", context.LanguageCulture), methodToExecuteForEachProperty);
		ExecuteForPropertyName(instance.GetStringValue("ODATA_RESOURCE_ModifiedByResourceId", context.LanguageCulture), methodToExecuteForEachProperty);
		ExecuteForPropertyName(instance.GetStringValue("ODATA_RESOURCE_ModifiedByResourceName", context.LanguageCulture), methodToExecuteForEachProperty);
		ExecuteForPropertyName(instance.GetStringValue("ODATA_RESOURCE_PrioritizationCreatedDate", context.LanguageCulture), methodToExecuteForEachProperty);
		ExecuteForPropertyName(instance.GetStringValue("ODATA_RESOURCE_PrioritizationDescription", context.LanguageCulture), methodToExecuteForEachProperty);
		ExecuteForPropertyName(instance.GetStringValue("ODATA_RESOURCE_PrioritizationId", context.LanguageCulture), methodToExecuteForEachProperty);
		ExecuteForPropertyName(instance.GetStringValue("ODATA_RESOURCE_PrioritizationIsManual", context.LanguageCulture), methodToExecuteForEachProperty);
		ExecuteForPropertyName(instance.GetStringValue("ODATA_RESOURCE_PrioritizationModifiedDate", context.LanguageCulture), methodToExecuteForEachProperty);
		ExecuteForPropertyName(instance.GetStringValue("ODATA_RESOURCE_PrioritizationName", context.LanguageCulture), methodToExecuteForEachProperty);
		base.ExecuteForEachProperty(methodToExecuteForEachProperty);
	}

	protected override ICustomFieldData LazyInitializeCustomFieldData()
	{
		return null;
	}

	protected override JoinProvider GetJoinProvider()
	{
		return JoinProvider.GetInstance();
	}

	protected override JoinProvider GetNavigationalJoinProvider()
	{
		JoinProvider instance = JoinProvider.GetInstance();
		IOdataResourceManager instance2 = OdataResourceManager.Instance;
		SqlConditionPart onClause = BuildOnClause("{0}={1}", BuildColumnReference("ResourceUID", "MSP_EpmResource", null), BuildColumnReference("CreatedByResourceUID", "MSP_EpmPrioritization_UserView", null));
		SqlJoinReference sqlJoinReference = BuildJoin("MSP_EpmPrioritization_UserView", null, JoinType.LEFT_JOIN, onClause);
		instance.AppendJoinToPath(instance2.GetStringValue("ODATA_RESOURCE_CreatedByResource", context.LanguageCulture), sqlJoinReference);
		onClause = BuildOnClause("{0}={1}", BuildColumnReference("ResourceUID", "MSP_EpmResource", null), BuildColumnReference("ModifiedByResourceUID", "MSP_EpmPrioritization_UserView", null));
		sqlJoinReference = BuildJoin("MSP_EpmPrioritization_UserView", null, JoinType.LEFT_JOIN, onClause);
		instance.AppendJoinToPath(instance2.GetStringValue("ODATA_RESOURCE_ModifiedByResource", context.LanguageCulture), sqlJoinReference);
		onClause = BuildOnClause("{0}={1}", BuildColumnReference("PrioritizationUID", "MSP_EpmPrioritizationDriver_UserView", null), BuildColumnReference("PrioritizationUID", "MSP_EpmPrioritization_UserView", null));
		sqlJoinReference = BuildJoin("MSP_EpmPrioritization_UserView", null, JoinType.LEFT_JOIN, onClause);
		instance.AppendJoinToPath(instance2.GetStringValue("ODATA_RESOURCE_PrioritizationDrivers", context.LanguageCulture), sqlJoinReference);
		onClause = BuildOnClause("{0}={1}", BuildColumnReference("PrioritizationUID", "MSP_EpmPrioritizationDriverRelation_UserView", null), BuildColumnReference("PrioritizationUID", "MSP_EpmPrioritization_UserView", null));
		sqlJoinReference = BuildJoin("MSP_EpmPrioritization_UserView", null, JoinType.LEFT_JOIN, onClause);
		instance.AppendJoinToPath(instance2.GetStringValue("ODATA_RESOURCE_PrioritizationDriverRelations", context.LanguageCulture), sqlJoinReference);
		return instance;
	}
}
