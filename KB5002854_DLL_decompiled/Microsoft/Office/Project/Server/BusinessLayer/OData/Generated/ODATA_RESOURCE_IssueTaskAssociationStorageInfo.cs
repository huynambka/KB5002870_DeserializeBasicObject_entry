using System;

namespace Microsoft.Office.Project.Server.BusinessLayer.OData.Generated;

internal class ODATA_RESOURCE_IssueTaskAssociationStorageInfo : EntityStorageInfo
{
	protected ODATA_RESOURCE_IssueTaskAssociationStorageInfo(IODataContext context, ReferencesBuilder refBuilder)
		: base(context, refBuilder)
	{
	}

	public static EntityStorageInfo GetInstance(IODataContext context)
	{
		return new ODATA_RESOURCE_IssueTaskAssociationStorageInfo(context, ReferencesBuilder.GetInstance("ODATA_RESOURCE_IssueTaskAssociation", "MSP_WssIssueTaskAssociation_UserView", context, "", new KeyPropertyInfo
		{
			PropertyName = "ODATA_RESOURCE_ProjectId",
			ColumnName = "ProjectId"
		}, new KeyPropertyInfo
		{
			PropertyName = "ODATA_RESOURCE_IssueId",
			ColumnName = "IssueId"
		}, new KeyPropertyInfo
		{
			PropertyName = "ODATA_RESOURCE_TaskId",
			ColumnName = "TaskId"
		}, new KeyPropertyInfo
		{
			PropertyName = "ODATA_RESOURCE_RelationshipType",
			ColumnName = "RelationshipType"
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
			sqlColumnRef = AddPropertyReference(propertyName, "ProjectId", "MSP_WssIssueTaskAssociation_UserView", null);
			break;
		case "ODATA_RESOURCE_IssueId":
			sqlColumnRef = AddPropertyReference(propertyName, "IssueId", "MSP_WssIssueTaskAssociation_UserView", null);
			break;
		case "ODATA_RESOURCE_TaskId":
			sqlColumnRef = AddPropertyReference(propertyName, "TaskId", "MSP_WssIssueTaskAssociation_UserView", null);
			break;
		case "ODATA_RESOURCE_RelationshipType":
			sqlColumnRef = AddPropertyReference(propertyName, "RelationshipType", "MSP_WssIssueTaskAssociation_UserView", null);
			break;
		case "ODATA_RESOURCE_ProjectName":
			sqlColumnRef = AddPropertyReference(propertyName, "ProjectName", "MSP_WssIssueTaskAssociation_UserView", null);
			break;
		case "ODATA_RESOURCE_RelatedProjectId":
			sqlColumnRef = AddPropertyReference(propertyName, "RelatedProjectId", "MSP_WssIssueTaskAssociation_UserView", null);
			break;
		case "ODATA_RESOURCE_RelatedProjectName":
			sqlColumnRef = AddPropertyReference(propertyName, "RelatedProjectName", "MSP_WssIssueTaskAssociation_UserView", null);
			break;
		case "ODATA_RESOURCE_TaskName":
			sqlColumnRef = AddPropertyReference(propertyName, "TaskName", "MSP_WssIssueTaskAssociation_UserView", null);
			break;
		case "ODATA_RESOURCE_Title":
			sqlColumnRef = AddPropertyReference(propertyName, "Title", "MSP_WssIssueTaskAssociation_UserView", null);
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
		ExecuteForPropertyName(instance.GetStringValue("ODATA_RESOURCE_IssueId", context.LanguageCulture), methodToExecuteForEachProperty);
		ExecuteForPropertyName(instance.GetStringValue("ODATA_RESOURCE_ProjectId", context.LanguageCulture), methodToExecuteForEachProperty);
		ExecuteForPropertyName(instance.GetStringValue("ODATA_RESOURCE_ProjectName", context.LanguageCulture), methodToExecuteForEachProperty);
		ExecuteForPropertyName(instance.GetStringValue("ODATA_RESOURCE_RelatedProjectId", context.LanguageCulture), methodToExecuteForEachProperty);
		ExecuteForPropertyName(instance.GetStringValue("ODATA_RESOURCE_RelatedProjectName", context.LanguageCulture), methodToExecuteForEachProperty);
		ExecuteForPropertyName(instance.GetStringValue("ODATA_RESOURCE_RelationshipType", context.LanguageCulture), methodToExecuteForEachProperty);
		ExecuteForPropertyName(instance.GetStringValue("ODATA_RESOURCE_TaskId", context.LanguageCulture), methodToExecuteForEachProperty);
		ExecuteForPropertyName(instance.GetStringValue("ODATA_RESOURCE_TaskName", context.LanguageCulture), methodToExecuteForEachProperty);
		ExecuteForPropertyName(instance.GetStringValue("ODATA_RESOURCE_Title", context.LanguageCulture), methodToExecuteForEachProperty);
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
		SqlConditionPart onClause = BuildOnClause("{0}={1}", BuildColumnReference("IssueUniqueID", "MSP_WssIssue", null), BuildColumnReference("IssueId", "MSP_WssIssueTaskAssociation_UserView", null));
		SqlJoinReference sqlJoinReference = BuildJoin("MSP_WssIssueTaskAssociation_UserView", null, JoinType.LEFT_JOIN, onClause);
		instance.AppendJoinToPath(instance2.GetStringValue("ODATA_RESOURCE_Issue", context.LanguageCulture), sqlJoinReference);
		onClause = BuildOnClause("{0}={1}", BuildColumnReference("TaskUID", "MSP_EpmTask", null), BuildColumnReference("TaskId", "MSP_WssIssueTaskAssociation_UserView", null));
		sqlJoinReference = BuildJoin("MSP_WssIssueTaskAssociation_UserView", null, JoinType.LEFT_JOIN, onClause);
		instance.AppendJoinToPath(instance2.GetStringValue("ODATA_RESOURCE_Task", context.LanguageCulture), sqlJoinReference);
		onClause = BuildOnClause("{0}={1}", BuildColumnReference("ProjectUID", "MSP_EpmProject", "P1"), BuildColumnReference("ProjectId", "MSP_WssIssueTaskAssociation_UserView", null));
		sqlJoinReference = BuildJoin("MSP_WssIssueTaskAssociation_UserView", null, JoinType.LEFT_JOIN, onClause);
		instance.AppendJoinToPath(instance2.GetStringValue("ODATA_RESOURCE_Project", context.LanguageCulture), sqlJoinReference);
		onClause = BuildOnClause("{0}={1}", BuildColumnReference("ProjectUID", "MSP_EpmProject", "P2"), BuildColumnReference("ProjectId", "MSP_WssIssueTaskAssociation_UserView", null));
		sqlJoinReference = BuildJoin("MSP_WssIssueTaskAssociation_UserView", null, JoinType.LEFT_JOIN, onClause);
		instance.AppendJoinToPath(instance2.GetStringValue("ODATA_RESOURCE_RelatedProject", context.LanguageCulture), sqlJoinReference);
		return instance;
	}
}
