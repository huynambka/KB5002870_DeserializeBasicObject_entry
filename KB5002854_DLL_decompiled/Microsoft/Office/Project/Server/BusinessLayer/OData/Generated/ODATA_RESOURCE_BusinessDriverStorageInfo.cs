using System;

namespace Microsoft.Office.Project.Server.BusinessLayer.OData.Generated;

internal class ODATA_RESOURCE_BusinessDriverStorageInfo : EntityStorageInfo
{
	protected ODATA_RESOURCE_BusinessDriverStorageInfo(IODataContext context, ReferencesBuilder refBuilder)
		: base(context, refBuilder)
	{
	}

	public static EntityStorageInfo GetInstance(IODataContext context)
	{
		return new ODATA_RESOURCE_BusinessDriverStorageInfo(context, ReferencesBuilder.GetInstance("ODATA_RESOURCE_BusinessDriver", "MSP_EpmBusinessDriver_UserView", context, "", new KeyPropertyInfo
		{
			PropertyName = "ODATA_RESOURCE_BusinessDriverId",
			ColumnName = "BusinessDriverUID"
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
		case "ODATA_RESOURCE_BusinessDriverId":
			sqlColumnRef = AddPropertyReference(propertyName, "BusinessDriverUID", "MSP_EpmBusinessDriver_UserView", null);
			break;
		case "ODATA_RESOURCE_BusinessDriverCreatedDate":
			sqlColumnRef = AddPropertyReference(propertyName, "CreatedDate", "MSP_EpmBusinessDriver_UserView", null);
			break;
		case "ODATA_RESOURCE_BusinessDriverDescription":
			sqlColumnRef = AddPropertyReference(propertyName, "BusinessDriverDescription", "MSP_EpmBusinessDriver_UserView", null);
			break;
		case "ODATA_RESOURCE_BusinessDriverIsActive":
			sqlColumnRef = AddPropertyReference(propertyName, "BusinessDriverIsActive", "MSP_EpmBusinessDriver_UserView", null);
			break;
		case "ODATA_RESOURCE_BusinessDriverModifiedDate":
			sqlColumnRef = AddPropertyReference(propertyName, "ModifiedDate", "MSP_EpmBusinessDriver_UserView", null);
			break;
		case "ODATA_RESOURCE_BusinessDriverName":
			sqlColumnRef = AddPropertyReference(propertyName, "BusinessDriverName", "MSP_EpmBusinessDriver_UserView", null);
			break;
		case "ODATA_RESOURCE_CreatedByResourceId":
			sqlColumnRef = AddPropertyReference(propertyName, "CreatedByResourceUID", "MSP_EpmBusinessDriver_UserView", null);
			break;
		case "ODATA_RESOURCE_CreatedByResourceName":
			sqlColumnRef = AddPropertyReference(propertyName, "CreatedByResourceName", "MSP_EpmBusinessDriver_UserView", null);
			break;
		case "ODATA_RESOURCE_ImpactDescriptionExtreme":
			sqlColumnRef = AddPropertyReference(propertyName, "ImpactDescriptionExtreme", "MSP_EpmBusinessDriver_UserView", null);
			break;
		case "ODATA_RESOURCE_ImpactDescriptionLow":
			sqlColumnRef = AddPropertyReference(propertyName, "ImpactDescriptionLow", "MSP_EpmBusinessDriver_UserView", null);
			break;
		case "ODATA_RESOURCE_ImpactDescriptionModerate":
			sqlColumnRef = AddPropertyReference(propertyName, "ImpactDescriptionModerate", "MSP_EpmBusinessDriver_UserView", null);
			break;
		case "ODATA_RESOURCE_ImpactDescriptionNone":
			sqlColumnRef = AddPropertyReference(propertyName, "ImpactDescriptionNone", "MSP_EpmBusinessDriver_UserView", null);
			break;
		case "ODATA_RESOURCE_ImpactDescriptionStrong":
			sqlColumnRef = AddPropertyReference(propertyName, "ImpactDescriptionStrong", "MSP_EpmBusinessDriver_UserView", null);
			break;
		case "ODATA_RESOURCE_ModifiedByResourceId":
			sqlColumnRef = AddPropertyReference(propertyName, "ModifiedByResourceUID", "MSP_EpmBusinessDriver_UserView", null);
			break;
		case "ODATA_RESOURCE_ModifiedByResourceName":
			sqlColumnRef = AddPropertyReference(propertyName, "ModifiedByResourceName", "MSP_EpmBusinessDriver_UserView", null);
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
		ExecuteForPropertyName(instance.GetStringValue("ODATA_RESOURCE_BusinessDriverCreatedDate", context.LanguageCulture), methodToExecuteForEachProperty);
		ExecuteForPropertyName(instance.GetStringValue("ODATA_RESOURCE_BusinessDriverDescription", context.LanguageCulture), methodToExecuteForEachProperty);
		ExecuteForPropertyName(instance.GetStringValue("ODATA_RESOURCE_BusinessDriverId", context.LanguageCulture), methodToExecuteForEachProperty);
		ExecuteForPropertyName(instance.GetStringValue("ODATA_RESOURCE_BusinessDriverIsActive", context.LanguageCulture), methodToExecuteForEachProperty);
		ExecuteForPropertyName(instance.GetStringValue("ODATA_RESOURCE_BusinessDriverModifiedDate", context.LanguageCulture), methodToExecuteForEachProperty);
		ExecuteForPropertyName(instance.GetStringValue("ODATA_RESOURCE_BusinessDriverName", context.LanguageCulture), methodToExecuteForEachProperty);
		ExecuteForPropertyName(instance.GetStringValue("ODATA_RESOURCE_CreatedByResourceId", context.LanguageCulture), methodToExecuteForEachProperty);
		ExecuteForPropertyName(instance.GetStringValue("ODATA_RESOURCE_CreatedByResourceName", context.LanguageCulture), methodToExecuteForEachProperty);
		ExecuteForPropertyName(instance.GetStringValue("ODATA_RESOURCE_ImpactDescriptionExtreme", context.LanguageCulture), methodToExecuteForEachProperty);
		ExecuteForPropertyName(instance.GetStringValue("ODATA_RESOURCE_ImpactDescriptionLow", context.LanguageCulture), methodToExecuteForEachProperty);
		ExecuteForPropertyName(instance.GetStringValue("ODATA_RESOURCE_ImpactDescriptionModerate", context.LanguageCulture), methodToExecuteForEachProperty);
		ExecuteForPropertyName(instance.GetStringValue("ODATA_RESOURCE_ImpactDescriptionNone", context.LanguageCulture), methodToExecuteForEachProperty);
		ExecuteForPropertyName(instance.GetStringValue("ODATA_RESOURCE_ImpactDescriptionStrong", context.LanguageCulture), methodToExecuteForEachProperty);
		ExecuteForPropertyName(instance.GetStringValue("ODATA_RESOURCE_ModifiedByResourceId", context.LanguageCulture), methodToExecuteForEachProperty);
		ExecuteForPropertyName(instance.GetStringValue("ODATA_RESOURCE_ModifiedByResourceName", context.LanguageCulture), methodToExecuteForEachProperty);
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
		SqlConditionPart onClause = BuildOnClause("{0}={1}", BuildColumnReference("ResourceUID", "MSP_EpmResource", null), BuildColumnReference("CreatedByResourceUID", "MSP_EpmBusinessDriver_UserView", null));
		SqlJoinReference sqlJoinReference = BuildJoin("MSP_EpmBusinessDriver_UserView", null, JoinType.LEFT_JOIN, onClause);
		instance.AppendJoinToPath(instance2.GetStringValue("ODATA_RESOURCE_CreatedByResource", context.LanguageCulture), sqlJoinReference);
		onClause = BuildOnClause("{0}={1}", BuildColumnReference("BusinessDriverUID", "MSP_EpmBusinessDriverDepartment_UserView", null), BuildColumnReference("BusinessDriverUID", "MSP_EpmBusinessDriver_UserView", null));
		sqlJoinReference = BuildJoin("MSP_EpmBusinessDriver_UserView", null, JoinType.LEFT_JOIN, onClause);
		instance.AppendJoinToPath(instance2.GetStringValue("ODATA_RESOURCE_Departments", context.LanguageCulture), sqlJoinReference);
		onClause = BuildOnClause("{0}={1}", BuildColumnReference("ResourceUID", "MSP_EpmResource", null), BuildColumnReference("ModifiedByResourceUID", "MSP_EpmBusinessDriver_UserView", null));
		sqlJoinReference = BuildJoin("MSP_EpmBusinessDriver_UserView", null, JoinType.LEFT_JOIN, onClause);
		instance.AppendJoinToPath(instance2.GetStringValue("ODATA_RESOURCE_ModifiedByResource", context.LanguageCulture), sqlJoinReference);
		return instance;
	}
}
