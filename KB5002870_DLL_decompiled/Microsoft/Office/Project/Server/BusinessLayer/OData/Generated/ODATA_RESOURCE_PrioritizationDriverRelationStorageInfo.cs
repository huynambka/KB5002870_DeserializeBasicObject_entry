using System;

namespace Microsoft.Office.Project.Server.BusinessLayer.OData.Generated;

internal class ODATA_RESOURCE_PrioritizationDriverRelationStorageInfo : EntityStorageInfo
{
	protected ODATA_RESOURCE_PrioritizationDriverRelationStorageInfo(IODataContext context, ReferencesBuilder refBuilder)
		: base(context, refBuilder)
	{
	}

	public static EntityStorageInfo GetInstance(IODataContext context)
	{
		return new ODATA_RESOURCE_PrioritizationDriverRelationStorageInfo(context, ReferencesBuilder.GetInstance("ODATA_RESOURCE_PrioritizationDriverRelation", "MSP_EpmPrioritizationDriverRelation_UserView", context, "", new KeyPropertyInfo
		{
			PropertyName = "ODATA_RESOURCE_PrioritizationId",
			ColumnName = "PrioritizationUID"
		}, new KeyPropertyInfo
		{
			PropertyName = "ODATA_RESOURCE_BusinessDriver1Id",
			ColumnName = "BusinessDriver1UID"
		}, new KeyPropertyInfo
		{
			PropertyName = "ODATA_RESOURCE_BusinessDriver2Id",
			ColumnName = "BusinessDriver2UID"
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
			sqlColumnRef = AddPropertyReference(propertyName, "PrioritizationUID", "MSP_EpmPrioritizationDriverRelation_UserView", null);
			break;
		case "ODATA_RESOURCE_BusinessDriver1Id":
			sqlColumnRef = AddPropertyReference(propertyName, "BusinessDriver1UID", "MSP_EpmPrioritizationDriverRelation_UserView", null);
			break;
		case "ODATA_RESOURCE_BusinessDriver2Id":
			sqlColumnRef = AddPropertyReference(propertyName, "BusinessDriver2UID", "MSP_EpmPrioritizationDriverRelation_UserView", null);
			break;
		case "ODATA_RESOURCE_BusinessDriver1Name":
			sqlColumnRef = AddPropertyReference(propertyName, "BusinessDriver1Name", "MSP_EpmPrioritizationDriverRelation_UserView", null);
			break;
		case "ODATA_RESOURCE_BusinessDriver2Name":
			sqlColumnRef = AddPropertyReference(propertyName, "BusinessDriver2Name", "MSP_EpmPrioritizationDriverRelation_UserView", null);
			break;
		case "ODATA_RESOURCE_PrioritizationName":
			sqlColumnRef = AddPropertyReference(propertyName, "PrioritizationName", "MSP_EpmPrioritizationDriverRelation_UserView", null);
			break;
		case "ODATA_RESOURCE_RelationValue":
			sqlColumnRef = AddPropertyReference(propertyName, "RelationValue", "MSP_EpmPrioritizationDriverRelation_UserView", null);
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
		ExecuteForPropertyName(instance.GetStringValue("ODATA_RESOURCE_BusinessDriver1Id", context.LanguageCulture), methodToExecuteForEachProperty);
		ExecuteForPropertyName(instance.GetStringValue("ODATA_RESOURCE_BusinessDriver1Name", context.LanguageCulture), methodToExecuteForEachProperty);
		ExecuteForPropertyName(instance.GetStringValue("ODATA_RESOURCE_BusinessDriver2Id", context.LanguageCulture), methodToExecuteForEachProperty);
		ExecuteForPropertyName(instance.GetStringValue("ODATA_RESOURCE_BusinessDriver2Name", context.LanguageCulture), methodToExecuteForEachProperty);
		ExecuteForPropertyName(instance.GetStringValue("ODATA_RESOURCE_PrioritizationId", context.LanguageCulture), methodToExecuteForEachProperty);
		ExecuteForPropertyName(instance.GetStringValue("ODATA_RESOURCE_PrioritizationName", context.LanguageCulture), methodToExecuteForEachProperty);
		ExecuteForPropertyName(instance.GetStringValue("ODATA_RESOURCE_RelationValue", context.LanguageCulture), methodToExecuteForEachProperty);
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
		SqlConditionPart onClause = BuildOnClause("{0}={1}", BuildColumnReference("PrioritizationUID", "MSP_EpmPrioritization_UserView", null), BuildColumnReference("PrioritizationUID", "MSP_EpmPrioritizationDriverRelation_UserView", null));
		SqlJoinReference sqlJoinReference = BuildJoin("MSP_EpmPrioritizationDriverRelation_UserView", null, JoinType.LEFT_JOIN, onClause);
		instance.AppendJoinToPath(instance2.GetStringValue("ODATA_RESOURCE_Prioritization", context.LanguageCulture), sqlJoinReference);
		onClause = BuildOnClause("{0}={1}", BuildColumnReference("BusinessDriverUID", "MSP_EpmBusinessDriver_UserView", null), BuildColumnReference("BusinessDriver1UID", "MSP_EpmPrioritizationDriverRelation_UserView", null));
		sqlJoinReference = BuildJoin("MSP_EpmPrioritizationDriverRelation_UserView", null, JoinType.LEFT_JOIN, onClause);
		instance.AppendJoinToPath(instance2.GetStringValue("ODATA_RESOURCE_BusinessDriver1", context.LanguageCulture), sqlJoinReference);
		onClause = BuildOnClause("{0}={1}", BuildColumnReference("BusinessDriverUID", "MSP_EpmBusinessDriver_UserView", null), BuildColumnReference("BusinessDriver2UID", "MSP_EpmPrioritizationDriverRelation_UserView", null));
		sqlJoinReference = BuildJoin("MSP_EpmPrioritizationDriverRelation_UserView", null, JoinType.LEFT_JOIN, onClause);
		instance.AppendJoinToPath(instance2.GetStringValue("ODATA_RESOURCE_BusinessDriver2", context.LanguageCulture), sqlJoinReference);
		return instance;
	}
}
