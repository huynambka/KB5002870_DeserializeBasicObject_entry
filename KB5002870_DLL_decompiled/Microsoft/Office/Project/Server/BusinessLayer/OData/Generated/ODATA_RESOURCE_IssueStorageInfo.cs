using System;

namespace Microsoft.Office.Project.Server.BusinessLayer.OData.Generated;

internal class ODATA_RESOURCE_IssueStorageInfo : EntityStorageInfo
{
	protected ODATA_RESOURCE_IssueStorageInfo(IODataContext context, ReferencesBuilder refBuilder)
		: base(context, refBuilder)
	{
	}

	public static EntityStorageInfo GetInstance(IODataContext context)
	{
		return new ODATA_RESOURCE_IssueStorageInfo(context, ReferencesBuilder.GetInstance("ODATA_RESOURCE_Issue", "MSP_WssIssue", context, "", new KeyPropertyInfo
		{
			PropertyName = "ODATA_RESOURCE_ProjectId",
			ColumnName = "ProjectUID"
		}, new KeyPropertyInfo
		{
			PropertyName = "ODATA_RESOURCE_IssueId",
			ColumnName = "IssueUniqueID"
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
			sqlColumnRef = AddPropertyReference(propertyName, "ProjectUID", "MSP_WssIssue", null);
			break;
		case "ODATA_RESOURCE_IssueId":
			sqlColumnRef = AddPropertyReference(propertyName, "IssueUniqueID", "MSP_WssIssue", null);
			break;
		case "ODATA_RESOURCE_AssignedToResource":
			sqlColumnRef = AddPropertyReference(propertyName, "AssignedToResource", "MSP_WssIssue", null);
			break;
		case "ODATA_RESOURCE_Category":
			sqlColumnRef = AddPropertyReference(propertyName, "Category", "MSP_WssIssue", null);
			break;
		case "ODATA_RESOURCE_CreateByResource":
			sqlColumnRef = AddPropertyReference(propertyName, "CreateByResource", "MSP_WssIssue", null);
			break;
		case "ODATA_RESOURCE_CreatedDate":
			sqlColumnRef = AddPropertyReference(propertyName, "CreatedDate", "MSP_WssIssue", null);
			break;
		case "ODATA_RESOURCE_Discussion":
			sqlColumnRef = AddFormulaPropertyReference("ODATA_RESOURCE_Discussion", "Discussion", "CAST({0} AS NVARCHAR(MAX))", BuildColumnReference("Discussion", "MSP_WssIssue", null));
			break;
		case "ODATA_RESOURCE_DueDate":
			sqlColumnRef = AddPropertyReference(propertyName, "DueDate", "MSP_WssIssue", null);
			break;
		case "ODATA_RESOURCE_IsFolder":
			sqlColumnRef = AddPropertyReference(propertyName, "IsFolder", "MSP_WssIssue", null);
			break;
		case "ODATA_RESOURCE_ItemRelativeUrlPath":
			sqlColumnRef = AddPropertyReference(propertyName, "ItemRelativeUrlPath", "MSP_WssIssue", null);
			break;
		case "ODATA_RESOURCE_ModifiedByResource":
			sqlColumnRef = AddPropertyReference(propertyName, "ModifiedByResource", "MSP_WssIssue", null);
			break;
		case "ODATA_RESOURCE_ModifiedDate":
			sqlColumnRef = AddPropertyReference(propertyName, "ModifiedDate", "MSP_WssIssue", null);
			break;
		case "ODATA_RESOURCE_NumberOfAttachments":
			sqlColumnRef = AddPropertyReference(propertyName, "NumberOfAttachments", "MSP_WssIssue", null);
			break;
		case "ODATA_RESOURCE_Owner":
			sqlColumnRef = AddPropertyReference(propertyName, "Owner", "MSP_WssIssue", null);
			break;
		case "ODATA_RESOURCE_Priority":
			sqlColumnRef = AddPropertyReference(propertyName, "Priority", "MSP_WssIssue", null);
			break;
		case "ODATA_RESOURCE_ProjectName":
			sqlColumnRef = AddPropertyReference(propertyName, "ProjectName", "MSP_EpmProject", null);
			break;
		case "ODATA_RESOURCE_Resolution":
			sqlColumnRef = AddFormulaPropertyReference("ODATA_RESOURCE_Resolution", "Resolution", "CAST({0} AS NVARCHAR(MAX))", BuildColumnReference("Resolution", "MSP_WssIssue", null));
			break;
		case "ODATA_RESOURCE_Status":
			sqlColumnRef = AddPropertyReference(propertyName, "Status", "MSP_WssIssue", null);
			break;
		case "ODATA_RESOURCE_Title":
			sqlColumnRef = AddPropertyReference(propertyName, "Title", "MSP_WssIssue", null);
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
		ExecuteForPropertyName(instance.GetStringValue("ODATA_RESOURCE_CreateByResource", context.LanguageCulture), methodToExecuteForEachProperty);
		ExecuteForPropertyName(instance.GetStringValue("ODATA_RESOURCE_CreatedDate", context.LanguageCulture), methodToExecuteForEachProperty);
		ExecuteForPropertyName(instance.GetStringValue("ODATA_RESOURCE_Discussion", context.LanguageCulture), methodToExecuteForEachProperty);
		ExecuteForPropertyName(instance.GetStringValue("ODATA_RESOURCE_DueDate", context.LanguageCulture), methodToExecuteForEachProperty);
		ExecuteForPropertyName(instance.GetStringValue("ODATA_RESOURCE_IsFolder", context.LanguageCulture), methodToExecuteForEachProperty);
		ExecuteForPropertyName(instance.GetStringValue("ODATA_RESOURCE_IssueId", context.LanguageCulture), methodToExecuteForEachProperty);
		ExecuteForPropertyName(instance.GetStringValue("ODATA_RESOURCE_ItemRelativeUrlPath", context.LanguageCulture), methodToExecuteForEachProperty);
		ExecuteForPropertyName(instance.GetStringValue("ODATA_RESOURCE_ModifiedByResource", context.LanguageCulture), methodToExecuteForEachProperty);
		ExecuteForPropertyName(instance.GetStringValue("ODATA_RESOURCE_ModifiedDate", context.LanguageCulture), methodToExecuteForEachProperty);
		ExecuteForPropertyName(instance.GetStringValue("ODATA_RESOURCE_NumberOfAttachments", context.LanguageCulture), methodToExecuteForEachProperty);
		ExecuteForPropertyName(instance.GetStringValue("ODATA_RESOURCE_Owner", context.LanguageCulture), methodToExecuteForEachProperty);
		ExecuteForPropertyName(instance.GetStringValue("ODATA_RESOURCE_Priority", context.LanguageCulture), methodToExecuteForEachProperty);
		ExecuteForPropertyName(instance.GetStringValue("ODATA_RESOURCE_ProjectId", context.LanguageCulture), methodToExecuteForEachProperty);
		ExecuteForPropertyName(instance.GetStringValue("ODATA_RESOURCE_ProjectName", context.LanguageCulture), methodToExecuteForEachProperty);
		ExecuteForPropertyName(instance.GetStringValue("ODATA_RESOURCE_Resolution", context.LanguageCulture), methodToExecuteForEachProperty);
		ExecuteForPropertyName(instance.GetStringValue("ODATA_RESOURCE_Status", context.LanguageCulture), methodToExecuteForEachProperty);
		ExecuteForPropertyName(instance.GetStringValue("ODATA_RESOURCE_Title", context.LanguageCulture), methodToExecuteForEachProperty);
		base.ExecuteForEachProperty(methodToExecuteForEachProperty);
	}

	protected override ICustomFieldData LazyInitializeCustomFieldData()
	{
		return null;
	}

	protected override JoinProvider GetJoinProvider()
	{
		JoinProvider instance = JoinProvider.GetInstance();
		SqlConditionPart onClause = BuildOnClause("{0}={1}", BuildColumnReference("ProjectUID", "MSP_WssIssue", null), BuildColumnReference("ProjectUID", "MSP_EpmProject", null));
		SqlJoinReference sqlJoinReference = BuildJoin("MSP_EpmProject", null, JoinType.LEFT_JOIN, onClause);
		instance.AppendJoinToPath("MSP_EpmProject", sqlJoinReference);
		return instance;
	}

	protected override JoinProvider GetNavigationalJoinProvider()
	{
		JoinProvider instance = JoinProvider.GetInstance();
		IOdataResourceManager instance2 = OdataResourceManager.Instance;
		SqlConditionPart onClause = BuildOnClause("{0}={1}", BuildColumnReference("ProjectUID", "MSP_EpmProject", null), BuildColumnReference("ProjectUID", "MSP_WssIssue", null));
		SqlJoinReference sqlJoinReference = BuildJoin("MSP_WssIssue", null, JoinType.LEFT_JOIN, onClause);
		instance.AppendJoinToPath(instance2.GetStringValue("ODATA_RESOURCE_Project", context.LanguageCulture), sqlJoinReference);
		onClause = BuildOnClause("{0}={1}", BuildColumnReference("RiskUniqueID", "MSP_WssRisk", null), BuildColumnReference("RelatedItemUID", "MSP_WssListItemAssociation", null));
		sqlJoinReference = BuildJoin("MSP_WssListItemAssociation", null, JoinType.LEFT_JOIN, onClause);
		instance.AppendJoinToPath(instance2.GetStringValue("ODATA_RESOURCE_RelatedRisks", context.LanguageCulture), sqlJoinReference);
		onClause = BuildOnClause("{0}={1} AND {2}=3", BuildColumnReference("ListItemUID", "MSP_WssListItemAssociation", null), BuildColumnReference("IssueUniqueID", "MSP_WssIssue", null), BuildColumnReference("RelationshipTypeID", "MSP_WssListItemAssociation", null));
		sqlJoinReference = BuildJoin("MSP_WssIssue", null, JoinType.LEFT_JOIN, onClause);
		instance.AppendJoinToPath(instance2.GetStringValue("ODATA_RESOURCE_RelatedRisks", context.LanguageCulture), sqlJoinReference);
		onClause = BuildOnClause("{0}={1}", BuildColumnReference("TaskUID", "MSP_EpmTask", null), BuildColumnReference("RelatedItemUID", "MSP_WssListItemAssociation", null));
		sqlJoinReference = BuildJoin("MSP_WssListItemAssociation", null, JoinType.LEFT_JOIN, onClause);
		instance.AppendJoinToPath(instance2.GetStringValue("ODATA_RESOURCE_Tasks", context.LanguageCulture), sqlJoinReference);
		onClause = BuildOnClause("{0}={1}", BuildColumnReference("ListItemUID", "MSP_WssListItemAssociation", null), BuildColumnReference("IssueUniqueID", "MSP_WssIssue", null));
		sqlJoinReference = BuildJoin("MSP_WssIssue", null, JoinType.LEFT_JOIN, onClause);
		instance.AppendJoinToPath(instance2.GetStringValue("ODATA_RESOURCE_Tasks", context.LanguageCulture), sqlJoinReference);
		onClause = BuildOnClause("{0}={1}", BuildColumnReference("IssueUniqueID", "MSP_WssIssue", null), BuildColumnReference("RelatedItemUID", "MSP_WssListItemAssociation", null));
		sqlJoinReference = BuildJoin("MSP_WssListItemAssociation", null, JoinType.LEFT_JOIN, onClause);
		instance.AppendJoinToPath(instance2.GetStringValue("ODATA_RESOURCE_SubIssues", context.LanguageCulture), sqlJoinReference);
		onClause = BuildOnClause("{0}={1} AND {2}=4", BuildColumnReference("ListItemUID", "MSP_WssListItemAssociation", null), BuildColumnReference("IssueUniqueID", "MSP_WssIssue", "SI"), BuildColumnReference("RelationshipTypeID", "MSP_WssListItemAssociation", null));
		sqlJoinReference = BuildJoin("SI", null, JoinType.LEFT_JOIN, onClause);
		instance.AppendJoinToPath(instance2.GetStringValue("ODATA_RESOURCE_SubIssues", context.LanguageCulture), sqlJoinReference);
		return instance;
	}
}
