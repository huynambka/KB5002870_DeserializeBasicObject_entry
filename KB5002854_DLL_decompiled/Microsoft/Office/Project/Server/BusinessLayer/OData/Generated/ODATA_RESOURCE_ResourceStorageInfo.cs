using System;

namespace Microsoft.Office.Project.Server.BusinessLayer.OData.Generated;

internal class ODATA_RESOURCE_ResourceStorageInfo : EntityStorageInfo
{
	protected ODATA_RESOURCE_ResourceStorageInfo(IODataContext context, ReferencesBuilder refBuilder)
		: base(context, refBuilder)
	{
	}

	public static EntityStorageInfo GetInstance(IODataContext context)
	{
		return new ODATA_RESOURCE_ResourceStorageInfo(context, ReferencesBuilder.GetInstance("ODATA_RESOURCE_Resource", "MSP_EpmResource", context, "ResourceUID", new KeyPropertyInfo
		{
			PropertyName = "ODATA_RESOURCE_ResourceId",
			ColumnName = "ResourceUID"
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
			sqlColumnRef = AddPropertyReference(propertyName, "ResourceUID", "MSP_EpmResource", null);
			break;
		case "ODATA_RESOURCE_ResourceBaseCalendar":
			sqlColumnRef = AddPropertyReference(propertyName, "ResourceBaseCalendar", "MSP_EpmResource", null);
			break;
		case "ODATA_RESOURCE_ResourceBookingType":
			sqlColumnRef = AddPropertyReference(propertyName, "ResourceBookingType", "MSP_EpmResource", null);
			break;
		case "ODATA_RESOURCE_ResourceCanLevel":
			sqlColumnRef = AddPropertyReference(propertyName, "ResourceCanLevel", "MSP_EpmResource", null);
			break;
		case "ODATA_RESOURCE_ResourceCode":
			sqlColumnRef = AddPropertyReference(propertyName, "ResourceCode", "MSP_EpmResource", null);
			break;
		case "ODATA_RESOURCE_ResourceCostCenter":
			sqlColumnRef = AddPropertyReference(propertyName, "ResourceCostCenter", "MSP_EpmResource", null);
			break;
		case "ODATA_RESOURCE_ResourceCostPerUse":
			sqlColumnRef = AddPropertyReference(propertyName, "ResourceCostPerUse", "MSP_EpmResource", null);
			break;
		case "ODATA_RESOURCE_ResourceCreatedDate":
			sqlColumnRef = AddPropertyReference(propertyName, "ResourceCreatedDate", "MSP_EpmResource", null);
			break;
		case "ODATA_RESOURCE_ResourceEarliestAvailableFrom":
			sqlColumnRef = AddPropertyReference(propertyName, "ResourceEarliestAvailableFrom", "MSP_EpmResource", null);
			break;
		case "ODATA_RESOURCE_ResourceEmailAddress":
			sqlColumnRef = AddPropertyReference(propertyName, "ResourceEmailAddress", "MSP_EpmResource", null);
			break;
		case "ODATA_RESOURCE_ResourceGroup":
			sqlColumnRef = AddPropertyReference(propertyName, "ResourceGroup", "MSP_EpmResource", null);
			break;
		case "ODATA_RESOURCE_ResourceHyperlink":
			sqlColumnRef = AddPropertyReference(propertyName, "ResourceHyperlink", "MSP_EpmResource", null);
			break;
		case "ODATA_RESOURCE_ResourceHyperlinkHref":
			sqlColumnRef = AddPropertyReference(propertyName, "ResourceHyperlinkHref", "MSP_EpmResource", null);
			break;
		case "ODATA_RESOURCE_ResourceInitials":
			sqlColumnRef = AddPropertyReference(propertyName, "ResourceInitials", "MSP_EpmResource", null);
			break;
		case "ODATA_RESOURCE_ResourceIsActive":
			sqlColumnRef = AddPropertyReference(propertyName, "ResourceIsActive", "MSP_EpmResource", null);
			break;
		case "ODATA_RESOURCE_ResourceIsGeneric":
			sqlColumnRef = AddPropertyReference(propertyName, "ResourceIsGeneric", "MSP_EpmResource", null);
			break;
		case "ODATA_RESOURCE_ResourceIsTeam":
			sqlColumnRef = AddPropertyReference(propertyName, "ResourceIsTeam", "MSP_EpmResource", null);
			break;
		case "ODATA_RESOURCE_ResourceLatestAvailableTo":
			sqlColumnRef = AddPropertyReference(propertyName, "ResourceLatestAvailableTo", "MSP_EpmResource", null);
			break;
		case "ODATA_RESOURCE_ResourceMaterialLabel":
			sqlColumnRef = AddPropertyReference(propertyName, "ResourceMaterialLabel", "MSP_EpmResource", null);
			break;
		case "ODATA_RESOURCE_ResourceMaxUnits":
			sqlColumnRef = AddPropertyReference(propertyName, "ResourceMaxUnits", "MSP_EpmResource", null);
			break;
		case "ODATA_RESOURCE_ResourceModifiedDate":
			sqlColumnRef = AddPropertyReference(propertyName, "ResourceModifiedDate", "MSP_EpmResource", null);
			break;
		case "ODATA_RESOURCE_ResourceName":
			sqlColumnRef = AddPropertyReference(propertyName, "ResourceName", "MSP_EpmResource", null);
			break;
		case "ODATA_RESOURCE_ResourceNTAccount":
			sqlColumnRef = AddPropertyReference(propertyName, "ResourceNTAccount", "MSP_EpmResource", null);
			break;
		case "ODATA_RESOURCE_ResourceOvertimeRate":
			sqlColumnRef = AddPropertyReference(propertyName, "ResourceOvertimeRate", "MSP_EpmResource", null);
			break;
		case "ODATA_RESOURCE_ResourceStandardRate":
			sqlColumnRef = AddPropertyReference(propertyName, "ResourceStandardRate", "MSP_EpmResource", null);
			break;
		case "ODATA_RESOURCE_ResourceStatusId":
			sqlColumnRef = AddPropertyReference(propertyName, "ResourceStatusUID", "MSP_EpmResource", null);
			break;
		case "ODATA_RESOURCE_ResourceStatusName":
			sqlColumnRef = AddPropertyReference(propertyName, "ResourceStatusName", "MSP_EpmResourceStatus", null);
			break;
		case "ODATA_RESOURCE_ResourceTimesheetManageId":
			sqlColumnRef = AddPropertyReference(propertyName, "ResourceTimesheetManagerUID", "MSP_EpmResource", null);
			break;
		case "ODATA_RESOURCE_ResourceType":
			sqlColumnRef = AddPropertyReference(propertyName, "ResourceType", "MSP_EpmResource", null);
			break;
		case "ODATA_RESOURCE_ResourceWorkgroup":
			sqlColumnRef = AddPropertyReference(propertyName, "ResourceWorkgroup", "MSP_EpmResource", null);
			break;
		case "ODATA_RESOURCE_TypeDescription":
			sqlColumnRef = AddPropertyReference(propertyName, "TypeDescription", "MSP_EpmResourceType", null);
			break;
		case "ODATA_RESOURCE_TypeName":
			sqlColumnRef = AddPropertyReference(propertyName, "TypeName", "MSP_EpmResourceType", null);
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
		ExecuteForPropertyName(instance.GetStringValue("ODATA_RESOURCE_ResourceBaseCalendar", context.LanguageCulture), methodToExecuteForEachProperty);
		ExecuteForPropertyName(instance.GetStringValue("ODATA_RESOURCE_ResourceBookingType", context.LanguageCulture), methodToExecuteForEachProperty);
		ExecuteForPropertyName(instance.GetStringValue("ODATA_RESOURCE_ResourceCanLevel", context.LanguageCulture), methodToExecuteForEachProperty);
		ExecuteForPropertyName(instance.GetStringValue("ODATA_RESOURCE_ResourceCode", context.LanguageCulture), methodToExecuteForEachProperty);
		ExecuteForPropertyName(instance.GetStringValue("ODATA_RESOURCE_ResourceCostCenter", context.LanguageCulture), methodToExecuteForEachProperty);
		ExecuteForPropertyName(instance.GetStringValue("ODATA_RESOURCE_ResourceCostPerUse", context.LanguageCulture), methodToExecuteForEachProperty);
		ExecuteForPropertyName(instance.GetStringValue("ODATA_RESOURCE_ResourceCreatedDate", context.LanguageCulture), methodToExecuteForEachProperty);
		ExecuteForPropertyName(instance.GetStringValue("ODATA_RESOURCE_ResourceEarliestAvailableFrom", context.LanguageCulture), methodToExecuteForEachProperty);
		ExecuteForPropertyName(instance.GetStringValue("ODATA_RESOURCE_ResourceEmailAddress", context.LanguageCulture), methodToExecuteForEachProperty);
		ExecuteForPropertyName(instance.GetStringValue("ODATA_RESOURCE_ResourceGroup", context.LanguageCulture), methodToExecuteForEachProperty);
		ExecuteForPropertyName(instance.GetStringValue("ODATA_RESOURCE_ResourceHyperlink", context.LanguageCulture), methodToExecuteForEachProperty);
		ExecuteForPropertyName(instance.GetStringValue("ODATA_RESOURCE_ResourceHyperlinkHref", context.LanguageCulture), methodToExecuteForEachProperty);
		ExecuteForPropertyName(instance.GetStringValue("ODATA_RESOURCE_ResourceId", context.LanguageCulture), methodToExecuteForEachProperty);
		ExecuteForPropertyName(instance.GetStringValue("ODATA_RESOURCE_ResourceInitials", context.LanguageCulture), methodToExecuteForEachProperty);
		ExecuteForPropertyName(instance.GetStringValue("ODATA_RESOURCE_ResourceIsActive", context.LanguageCulture), methodToExecuteForEachProperty);
		ExecuteForPropertyName(instance.GetStringValue("ODATA_RESOURCE_ResourceIsGeneric", context.LanguageCulture), methodToExecuteForEachProperty);
		ExecuteForPropertyName(instance.GetStringValue("ODATA_RESOURCE_ResourceIsTeam", context.LanguageCulture), methodToExecuteForEachProperty);
		ExecuteForPropertyName(instance.GetStringValue("ODATA_RESOURCE_ResourceLatestAvailableTo", context.LanguageCulture), methodToExecuteForEachProperty);
		ExecuteForPropertyName(instance.GetStringValue("ODATA_RESOURCE_ResourceMaterialLabel", context.LanguageCulture), methodToExecuteForEachProperty);
		ExecuteForPropertyName(instance.GetStringValue("ODATA_RESOURCE_ResourceMaxUnits", context.LanguageCulture), methodToExecuteForEachProperty);
		ExecuteForPropertyName(instance.GetStringValue("ODATA_RESOURCE_ResourceModifiedDate", context.LanguageCulture), methodToExecuteForEachProperty);
		ExecuteForPropertyName(instance.GetStringValue("ODATA_RESOURCE_ResourceName", context.LanguageCulture), methodToExecuteForEachProperty);
		ExecuteForPropertyName(instance.GetStringValue("ODATA_RESOURCE_ResourceNTAccount", context.LanguageCulture), methodToExecuteForEachProperty);
		ExecuteForPropertyName(instance.GetStringValue("ODATA_RESOURCE_ResourceOvertimeRate", context.LanguageCulture), methodToExecuteForEachProperty);
		ExecuteForPropertyName(instance.GetStringValue("ODATA_RESOURCE_ResourceStandardRate", context.LanguageCulture), methodToExecuteForEachProperty);
		ExecuteForPropertyName(instance.GetStringValue("ODATA_RESOURCE_ResourceStatusId", context.LanguageCulture), methodToExecuteForEachProperty);
		ExecuteForPropertyName(instance.GetStringValue("ODATA_RESOURCE_ResourceStatusName", context.LanguageCulture), methodToExecuteForEachProperty);
		ExecuteForPropertyName(instance.GetStringValue("ODATA_RESOURCE_ResourceTimesheetManageId", context.LanguageCulture), methodToExecuteForEachProperty);
		ExecuteForPropertyName(instance.GetStringValue("ODATA_RESOURCE_ResourceType", context.LanguageCulture), methodToExecuteForEachProperty);
		ExecuteForPropertyName(instance.GetStringValue("ODATA_RESOURCE_ResourceWorkgroup", context.LanguageCulture), methodToExecuteForEachProperty);
		ExecuteForPropertyName(instance.GetStringValue("ODATA_RESOURCE_TypeDescription", context.LanguageCulture), methodToExecuteForEachProperty);
		ExecuteForPropertyName(instance.GetStringValue("ODATA_RESOURCE_TypeName", context.LanguageCulture), methodToExecuteForEachProperty);
		base.ExecuteForEachProperty(methodToExecuteForEachProperty);
	}

	protected override ICustomFieldData LazyInitializeCustomFieldData()
	{
		if (!context.CustomFieldDataFactory.TryGetCustomFieldData(new Guid("c8c72436-f730-4443-b82b-52341abff84c"), out var customFieldData))
		{
			return null;
		}
		return customFieldData;
	}

	protected override JoinProvider GetJoinProvider()
	{
		JoinProvider instance = JoinProvider.GetInstance();
		SqlConditionPart onClause = BuildOnClause("{0}={1}", BuildColumnReference("ResourceType", "MSP_EpmResource", null), BuildColumnReference("ResourceType", "MSP_EpmResourceType", null));
		SqlJoinReference sqlJoinReference = BuildJoin("MSP_EpmResourceType", null, JoinType.LEFT_JOIN, onClause);
		instance.AppendJoinToPath("MSP_EpmResourceType", sqlJoinReference);
		onClause = BuildOnClause("{0}={1}", BuildColumnReference("ResourceStatusUID", "MSP_EpmResource", null), BuildColumnReference("ResourceStatusUID", "MSP_EpmResourceStatus", null));
		sqlJoinReference = BuildJoin("MSP_EpmResourceStatus", null, JoinType.LEFT_JOIN, onClause);
		instance.AppendJoinToPath("MSP_EpmResourceStatus", sqlJoinReference);
		return instance;
	}

	protected override JoinProvider GetNavigationalJoinProvider()
	{
		JoinProvider instance = JoinProvider.GetInstance();
		IOdataResourceManager instance2 = OdataResourceManager.Instance;
		SqlConditionPart onClause = BuildOnClause("{0}={1}", BuildColumnReference("ResourceUID", "MSP_EpmAssignment", null), BuildColumnReference("ResourceUID", "MSP_EpmResource", null));
		SqlJoinReference sqlJoinReference = BuildJoin("MSP_EpmResource", null, JoinType.LEFT_JOIN, onClause);
		instance.AppendJoinToPath(instance2.GetStringValue("ODATA_RESOURCE_Assignments", context.LanguageCulture), sqlJoinReference);
		onClause = BuildOnClause("{0}={1}", BuildColumnReference("ResourceUID", "MSP_EpmResourceByDay", null), BuildColumnReference("ResourceUID", "MSP_EpmResource", null));
		sqlJoinReference = BuildJoin("MSP_EpmResource", null, JoinType.LEFT_JOIN, onClause);
		instance.AppendJoinToPath(instance2.GetStringValue("ODATA_RESOURCE_TimephasedInfoDataSet", context.LanguageCulture), sqlJoinReference);
		onClause = BuildOnClause("{0}={1}", BuildColumnReference("ResourceUID", "MSP_EpmResourceDemandByDay_UserView", null), BuildColumnReference("ResourceUID", "MSP_EpmResource", null));
		sqlJoinReference = BuildJoin("MSP_EpmResource", null, JoinType.LEFT_JOIN, onClause);
		instance.AppendJoinToPath(instance2.GetStringValue("ODATA_RESOURCE_ResourceDemandTimephasedInfo", context.LanguageCulture), sqlJoinReference);
		return instance;
	}
}
