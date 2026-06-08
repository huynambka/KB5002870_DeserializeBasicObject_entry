using System;

namespace Microsoft.Office.Project.Server.BusinessLayer.OData.Generated;

internal class ODATA_RESOURCE_RiskStorageInfo : EntityStorageInfo
{
	protected ODATA_RESOURCE_RiskStorageInfo(IODataContext context, ReferencesBuilder refBuilder)
		: base(context, refBuilder)
	{
	}

	public static EntityStorageInfo GetInstance(IODataContext context)
	{
		return new ODATA_RESOURCE_RiskStorageInfo(context, ReferencesBuilder.GetInstance("ODATA_RESOURCE_Risk", "MSP_WssRisk", context, "", new KeyPropertyInfo
		{
			PropertyName = "ODATA_RESOURCE_ProjectId",
			ColumnName = "ProjectUID"
		}, new KeyPropertyInfo
		{
			PropertyName = "ODATA_RESOURCE_RiskId",
			ColumnName = "RiskUniqueID"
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
		case "ODATA_RESOURCE_ProjectId":
			sqlColumnRef = AddPropertyReference(propertyName, "ProjectUID", "MSP_WssRisk", null);
			break;
		case "ODATA_RESOURCE_RiskId":
			sqlColumnRef = AddPropertyReference(propertyName, "RiskUniqueID", "MSP_WssRisk", null);
			break;
		case "ODATA_RESOURCE_AssignedToResource":
			sqlColumnRef = AddPropertyReference(propertyName, "AssignedToResource", "MSP_WssRisk", null);
			break;
		case "ODATA_RESOURCE_Category":
			sqlColumnRef = AddPropertyReference(propertyName, "Category", "MSP_WssRisk", null);
			break;
		case "ODATA_RESOURCE_ContingencyPlan":
			sqlColumnRef = AddFormulaPropertyReference("ODATA_RESOURCE_ContingencyPlan", "ContingencyPlan", "CAST({0} AS NVARCHAR(MAX))", BuildColumnReference("ContingencyPlan", "MSP_WssRisk", null));
			break;
		case "ODATA_RESOURCE_Cost":
			sqlColumnRef = AddPropertyReference(propertyName, "Cost", "MSP_WssRisk", null);
			break;
		case "ODATA_RESOURCE_CostExposure":
			sqlColumnRef = AddPropertyReference(propertyName, "CostExposure", "MSP_WssRisk", null);
			break;
		case "ODATA_RESOURCE_CreateByResource":
			sqlColumnRef = AddPropertyReference(propertyName, "CreateByResource", "MSP_WssRisk", null);
			break;
		case "ODATA_RESOURCE_CreatedDate":
			sqlColumnRef = AddPropertyReference(propertyName, "CreatedDate", "MSP_WssRisk", null);
			break;
		case "ODATA_RESOURCE_Description":
			sqlColumnRef = AddFormulaPropertyReference("ODATA_RESOURCE_Description", "Description", "CAST({0} AS NVARCHAR(MAX))", BuildColumnReference("Description", "MSP_WssRisk", null));
			break;
		case "ODATA_RESOURCE_DueDate":
			sqlColumnRef = AddPropertyReference(propertyName, "DueDate", "MSP_WssRisk", null);
			break;
		case "ODATA_RESOURCE_Exposure":
			sqlColumnRef = AddPropertyReference(propertyName, "Exposure", "MSP_WssRisk", null);
			break;
		case "ODATA_RESOURCE_Impact":
			sqlColumnRef = AddPropertyReference(propertyName, "Impact", "MSP_WssRisk", null);
			break;
		case "ODATA_RESOURCE_IsFolder":
			sqlColumnRef = AddPropertyReference(propertyName, "IsFolder", "MSP_WssRisk", null);
			break;
		case "ODATA_RESOURCE_ItemRelativeUrlPath":
			sqlColumnRef = AddPropertyReference(propertyName, "ItemRelativeUrlPath", "MSP_WssRisk", null);
			break;
		case "ODATA_RESOURCE_MitigationPlan":
			sqlColumnRef = AddFormulaPropertyReference("ODATA_RESOURCE_MitigationPlan", "MitigationPlan", "CAST({0} AS NVARCHAR(MAX))", BuildColumnReference("MitigationPlan", "MSP_WssRisk", null));
			break;
		case "ODATA_RESOURCE_ModifiedByResource":
			sqlColumnRef = AddPropertyReference(propertyName, "ModifiedByResource", "MSP_WssRisk", null);
			break;
		case "ODATA_RESOURCE_ModifiedDate":
			sqlColumnRef = AddPropertyReference(propertyName, "ModifiedDate", "MSP_WssRisk", null);
			break;
		case "ODATA_RESOURCE_NumberOfAttachments":
			sqlColumnRef = AddPropertyReference(propertyName, "NumberOfAttachments", "MSP_WssRisk", null);
			break;
		case "ODATA_RESOURCE_Owner":
			sqlColumnRef = AddPropertyReference(propertyName, "Owner", "MSP_WssRisk", null);
			break;
		case "ODATA_RESOURCE_Probability":
			sqlColumnRef = AddPropertyReference(propertyName, "Probability", "MSP_WssRisk", null);
			break;
		case "ODATA_RESOURCE_ProjectName":
			sqlColumnRef = AddPropertyReference(propertyName, "ProjectName", "MSP_EpmProject", null);
			break;
		case "ODATA_RESOURCE_Status":
			sqlColumnRef = AddPropertyReference(propertyName, "Status", "MSP_WssRisk", null);
			break;
		case "ODATA_RESOURCE_Title":
			sqlColumnRef = AddPropertyReference(propertyName, "Title", "MSP_WssRisk", null);
			break;
		case "ODATA_RESOURCE_TriggerDescription":
			sqlColumnRef = AddFormulaPropertyReference("ODATA_RESOURCE_TriggerDescription", "TriggerDescription", "CAST({0} AS NVARCHAR(MAX))", BuildColumnReference("TriggerDescription", "MSP_WssRisk", null));
			break;
		case "ODATA_RESOURCE_TriggerTask":
			sqlColumnRef = AddPropertyReference(propertyName, "TriggerTask", "MSP_WssRisk", null);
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
		ExecuteForPropertyName(instance.GetStringValue("ODATA_RESOURCE_AssignedToResource", context.LanguageCulture), methodToExecuteForEachProperty);
		ExecuteForPropertyName(instance.GetStringValue("ODATA_RESOURCE_Category", context.LanguageCulture), methodToExecuteForEachProperty);
		ExecuteForPropertyName(instance.GetStringValue("ODATA_RESOURCE_ContingencyPlan", context.LanguageCulture), methodToExecuteForEachProperty);
		ExecuteForPropertyName(instance.GetStringValue("ODATA_RESOURCE_Cost", context.LanguageCulture), methodToExecuteForEachProperty);
		ExecuteForPropertyName(instance.GetStringValue("ODATA_RESOURCE_CostExposure", context.LanguageCulture), methodToExecuteForEachProperty);
		ExecuteForPropertyName(instance.GetStringValue("ODATA_RESOURCE_CreateByResource", context.LanguageCulture), methodToExecuteForEachProperty);
		ExecuteForPropertyName(instance.GetStringValue("ODATA_RESOURCE_CreatedDate", context.LanguageCulture), methodToExecuteForEachProperty);
		ExecuteForPropertyName(instance.GetStringValue("ODATA_RESOURCE_Description", context.LanguageCulture), methodToExecuteForEachProperty);
		ExecuteForPropertyName(instance.GetStringValue("ODATA_RESOURCE_DueDate", context.LanguageCulture), methodToExecuteForEachProperty);
		ExecuteForPropertyName(instance.GetStringValue("ODATA_RESOURCE_Exposure", context.LanguageCulture), methodToExecuteForEachProperty);
		ExecuteForPropertyName(instance.GetStringValue("ODATA_RESOURCE_Impact", context.LanguageCulture), methodToExecuteForEachProperty);
		ExecuteForPropertyName(instance.GetStringValue("ODATA_RESOURCE_IsFolder", context.LanguageCulture), methodToExecuteForEachProperty);
		ExecuteForPropertyName(instance.GetStringValue("ODATA_RESOURCE_ItemRelativeUrlPath", context.LanguageCulture), methodToExecuteForEachProperty);
		ExecuteForPropertyName(instance.GetStringValue("ODATA_RESOURCE_MitigationPlan", context.LanguageCulture), methodToExecuteForEachProperty);
		ExecuteForPropertyName(instance.GetStringValue("ODATA_RESOURCE_ModifiedByResource", context.LanguageCulture), methodToExecuteForEachProperty);
		ExecuteForPropertyName(instance.GetStringValue("ODATA_RESOURCE_ModifiedDate", context.LanguageCulture), methodToExecuteForEachProperty);
		ExecuteForPropertyName(instance.GetStringValue("ODATA_RESOURCE_NumberOfAttachments", context.LanguageCulture), methodToExecuteForEachProperty);
		ExecuteForPropertyName(instance.GetStringValue("ODATA_RESOURCE_Owner", context.LanguageCulture), methodToExecuteForEachProperty);
		ExecuteForPropertyName(instance.GetStringValue("ODATA_RESOURCE_Probability", context.LanguageCulture), methodToExecuteForEachProperty);
		ExecuteForPropertyName(instance.GetStringValue("ODATA_RESOURCE_ProjectId", context.LanguageCulture), methodToExecuteForEachProperty);
		ExecuteForPropertyName(instance.GetStringValue("ODATA_RESOURCE_ProjectName", context.LanguageCulture), methodToExecuteForEachProperty);
		ExecuteForPropertyName(instance.GetStringValue("ODATA_RESOURCE_RiskId", context.LanguageCulture), methodToExecuteForEachProperty);
		ExecuteForPropertyName(instance.GetStringValue("ODATA_RESOURCE_Status", context.LanguageCulture), methodToExecuteForEachProperty);
		ExecuteForPropertyName(instance.GetStringValue("ODATA_RESOURCE_Title", context.LanguageCulture), methodToExecuteForEachProperty);
		ExecuteForPropertyName(instance.GetStringValue("ODATA_RESOURCE_TriggerDescription", context.LanguageCulture), methodToExecuteForEachProperty);
		ExecuteForPropertyName(instance.GetStringValue("ODATA_RESOURCE_TriggerTask", context.LanguageCulture), methodToExecuteForEachProperty);
		base.ExecuteForEachProperty(methodToExecuteForEachProperty);
	}

	protected override ICustomFieldData LazyInitializeCustomFieldData()
	{
		return null;
	}

	protected override JoinProvider GetJoinProvider()
	{
		JoinProvider instance = JoinProvider.GetInstance();
		SqlConditionPart onClause = BuildOnClause("{0}={1}", BuildColumnReference("ProjectUID", "MSP_WssRisk", null), BuildColumnReference("ProjectUID", "MSP_EpmProject", null));
		SqlJoinReference sqlJoinReference = BuildJoin("MSP_EpmProject", null, JoinType.LEFT_JOIN, onClause);
		instance.AppendJoinToPath("MSP_EpmProject", sqlJoinReference);
		return instance;
	}

	protected override JoinProvider GetNavigationalJoinProvider()
	{
		JoinProvider instance = JoinProvider.GetInstance();
		IOdataResourceManager instance2 = OdataResourceManager.Instance;
		SqlConditionPart onClause = BuildOnClause("{0}={1}", BuildColumnReference("ProjectUID", "MSP_EpmProject", null), BuildColumnReference("ProjectUID", "MSP_WssRisk", null));
		SqlJoinReference sqlJoinReference = BuildJoin("MSP_WssRisk", null, JoinType.LEFT_JOIN, onClause);
		instance.AppendJoinToPath(instance2.GetStringValue("ODATA_RESOURCE_Project", context.LanguageCulture), sqlJoinReference);
		onClause = BuildOnClause("{0}={1}", BuildColumnReference("IssueUniqueID", "MSP_WssIssue", null), BuildColumnReference("RelatedItemUID", "MSP_WssListItemAssociation", null));
		sqlJoinReference = BuildJoin("MSP_WssListItemAssociation", null, JoinType.LEFT_JOIN, onClause);
		instance.AppendJoinToPath(instance2.GetStringValue("ODATA_RESOURCE_RelatedIssues", context.LanguageCulture), sqlJoinReference);
		onClause = BuildOnClause("{0}={1} AND {2}=10", BuildColumnReference("ListItemUID", "MSP_WssListItemAssociation", null), BuildColumnReference("RiskUniqueID", "MSP_WssRisk", null), BuildColumnReference("RelationshipTypeID", "MSP_WssListItemAssociation", null));
		sqlJoinReference = BuildJoin("MSP_WssRisk", null, JoinType.LEFT_JOIN, onClause);
		instance.AppendJoinToPath(instance2.GetStringValue("ODATA_RESOURCE_RelatedIssues", context.LanguageCulture), sqlJoinReference);
		onClause = BuildOnClause("{0}={1}", BuildColumnReference("RiskUniqueID", "MSP_WssRisk", null), BuildColumnReference("RelatedItemUID", "MSP_WssListItemAssociation", null));
		sqlJoinReference = BuildJoin("MSP_WssListItemAssociation", null, JoinType.LEFT_JOIN, onClause);
		instance.AppendJoinToPath(instance2.GetStringValue("ODATA_RESOURCE_SubRisks", context.LanguageCulture), sqlJoinReference);
		onClause = BuildOnClause("{0}={1} AND {2}=4", BuildColumnReference("ListItemUID", "MSP_WssListItemAssociation", null), BuildColumnReference("RiskUniqueID", "MSP_WssRisk", "SR"), BuildColumnReference("RelationshipTypeID", "MSP_WssListItemAssociation", null));
		sqlJoinReference = BuildJoin("SR", null, JoinType.LEFT_JOIN, onClause);
		instance.AppendJoinToPath(instance2.GetStringValue("ODATA_RESOURCE_SubRisks", context.LanguageCulture), sqlJoinReference);
		onClause = BuildOnClause("{0}={1}", BuildColumnReference("TaskUID", "MSP_EpmTask", null), BuildColumnReference("RelatedItemUID", "MSP_WssListItemAssociation", null));
		sqlJoinReference = BuildJoin("MSP_WssListItemAssociation", null, JoinType.LEFT_JOIN, onClause);
		instance.AppendJoinToPath(instance2.GetStringValue("ODATA_RESOURCE_Tasks", context.LanguageCulture), sqlJoinReference);
		onClause = BuildOnClause("{0}={1}", BuildColumnReference("ListItemUID", "MSP_WssListItemAssociation", null), BuildColumnReference("RiskUniqueID", "MSP_WssRisk", null));
		sqlJoinReference = BuildJoin("MSP_WssRisk", null, JoinType.LEFT_JOIN, onClause);
		instance.AppendJoinToPath(instance2.GetStringValue("ODATA_RESOURCE_Tasks", context.LanguageCulture), sqlJoinReference);
		return instance;
	}
}
