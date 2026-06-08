using System;

namespace Microsoft.Office.Project.Server.BusinessLayer.OData.Generated;

internal class ODATA_RESOURCE_DeliverableStorageInfo : EntityStorageInfo
{
	protected ODATA_RESOURCE_DeliverableStorageInfo(IODataContext context, ReferencesBuilder refBuilder)
		: base(context, refBuilder)
	{
	}

	public static EntityStorageInfo GetInstance(IODataContext context)
	{
		return new ODATA_RESOURCE_DeliverableStorageInfo(context, ReferencesBuilder.GetInstance("ODATA_RESOURCE_Deliverable", "MSP_WssDeliverable", context, "", new KeyPropertyInfo
		{
			PropertyName = "ODATA_RESOURCE_ProjectId",
			ColumnName = "ProjectUID"
		}, new KeyPropertyInfo
		{
			PropertyName = "ODATA_RESOURCE_DeliverableId",
			ColumnName = "DeliverableUniqueID"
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
			sqlColumnRef = AddPropertyReference(propertyName, "ProjectUID", "MSP_WssDeliverable", null);
			break;
		case "ODATA_RESOURCE_DeliverableId":
			sqlColumnRef = AddPropertyReference(propertyName, "DeliverableUniqueID", "MSP_WssDeliverable", null);
			break;
		case "ODATA_RESOURCE_CreateByResource":
			sqlColumnRef = AddPropertyReference(propertyName, "CreateByResource", "MSP_WssDeliverable", null);
			break;
		case "ODATA_RESOURCE_CreatedDate":
			sqlColumnRef = AddPropertyReference(propertyName, "CreatedDate", "MSP_WssDeliverable", null);
			break;
		case "ODATA_RESOURCE_Description":
			sqlColumnRef = AddFormulaPropertyReference("ODATA_RESOURCE_Description", "Description", "CAST({0} AS NVARCHAR(MAX))", BuildColumnReference("Description", "MSP_WssDeliverable", null));
			break;
		case "ODATA_RESOURCE_FinishDate":
			sqlColumnRef = AddPropertyReference(propertyName, "FinishDate", "MSP_WssDeliverable", null);
			break;
		case "ODATA_RESOURCE_IsFolder":
			sqlColumnRef = AddPropertyReference(propertyName, "IsFolder", "MSP_WssDeliverable", null);
			break;
		case "ODATA_RESOURCE_ItemRelativeUrlPath":
			sqlColumnRef = AddPropertyReference(propertyName, "ItemRelativeUrlPath", "MSP_WssDeliverable", null);
			break;
		case "ODATA_RESOURCE_ModifiedByResource":
			sqlColumnRef = AddPropertyReference(propertyName, "ModifiedByResource", "MSP_WssDeliverable", null);
			break;
		case "ODATA_RESOURCE_ModifiedDate":
			sqlColumnRef = AddPropertyReference(propertyName, "ModifiedDate", "MSP_WssDeliverable", null);
			break;
		case "ODATA_RESOURCE_ProjectName":
			sqlColumnRef = AddPropertyReference(propertyName, "ProjectName", "MSP_EpmProject", "P1");
			break;
		case "ODATA_RESOURCE_StartDate":
			sqlColumnRef = AddPropertyReference(propertyName, "StartDate", "MSP_WssDeliverable", null);
			break;
		case "ODATA_RESOURCE_Title":
			sqlColumnRef = AddPropertyReference(propertyName, "Title", "MSP_WssDeliverable", null);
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
		ExecuteForPropertyName(instance.GetStringValue("ODATA_RESOURCE_CreateByResource", context.LanguageCulture), methodToExecuteForEachProperty);
		ExecuteForPropertyName(instance.GetStringValue("ODATA_RESOURCE_CreatedDate", context.LanguageCulture), methodToExecuteForEachProperty);
		ExecuteForPropertyName(instance.GetStringValue("ODATA_RESOURCE_DeliverableId", context.LanguageCulture), methodToExecuteForEachProperty);
		ExecuteForPropertyName(instance.GetStringValue("ODATA_RESOURCE_Description", context.LanguageCulture), methodToExecuteForEachProperty);
		ExecuteForPropertyName(instance.GetStringValue("ODATA_RESOURCE_FinishDate", context.LanguageCulture), methodToExecuteForEachProperty);
		ExecuteForPropertyName(instance.GetStringValue("ODATA_RESOURCE_IsFolder", context.LanguageCulture), methodToExecuteForEachProperty);
		ExecuteForPropertyName(instance.GetStringValue("ODATA_RESOURCE_ItemRelativeUrlPath", context.LanguageCulture), methodToExecuteForEachProperty);
		ExecuteForPropertyName(instance.GetStringValue("ODATA_RESOURCE_ModifiedByResource", context.LanguageCulture), methodToExecuteForEachProperty);
		ExecuteForPropertyName(instance.GetStringValue("ODATA_RESOURCE_ModifiedDate", context.LanguageCulture), methodToExecuteForEachProperty);
		ExecuteForPropertyName(instance.GetStringValue("ODATA_RESOURCE_ProjectId", context.LanguageCulture), methodToExecuteForEachProperty);
		ExecuteForPropertyName(instance.GetStringValue("ODATA_RESOURCE_ProjectName", context.LanguageCulture), methodToExecuteForEachProperty);
		ExecuteForPropertyName(instance.GetStringValue("ODATA_RESOURCE_StartDate", context.LanguageCulture), methodToExecuteForEachProperty);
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
		SqlConditionPart onClause = BuildOnClause("{0}={1}", BuildColumnReference("ProjectUID", "MSP_WssDeliverable", null), BuildColumnReference("ProjectUID", "MSP_EpmProject", "P1"));
		SqlJoinReference sqlJoinReference = BuildJoin("P1", null, JoinType.LEFT_JOIN, onClause);
		instance.AppendJoinToPath("P1", sqlJoinReference);
		return instance;
	}

	protected override JoinProvider GetNavigationalJoinProvider()
	{
		JoinProvider instance = JoinProvider.GetInstance();
		IOdataResourceManager instance2 = OdataResourceManager.Instance;
		SqlConditionPart onClause = BuildOnClause("{0}={1}", BuildColumnReference("ProjectUID", "MSP_EpmProject", null), BuildColumnReference("RelatedProjectUID", "MSP_WssListItemAssociation", null));
		SqlJoinReference sqlJoinReference = BuildJoin("MSP_WssListItemAssociation", null, JoinType.LEFT_JOIN, onClause);
		instance.AppendJoinToPath(instance2.GetStringValue("ODATA_RESOURCE_DependentProjects", context.LanguageCulture), sqlJoinReference);
		onClause = BuildOnClause("{0}={1} AND {2}=14", BuildColumnReference("ListItemUID", "MSP_WssListItemAssociation", null), BuildColumnReference("DeliverableUniqueID", "MSP_WssDeliverable", null), BuildColumnReference("RelationshipTypeID", "MSP_WssListItemAssociation", null));
		sqlJoinReference = BuildJoin("MSP_WssDeliverable", null, JoinType.LEFT_JOIN, onClause);
		instance.AppendJoinToPath(instance2.GetStringValue("ODATA_RESOURCE_DependentProjects", context.LanguageCulture), sqlJoinReference);
		onClause = BuildOnClause("{0}={1}", BuildColumnReference("TaskUID", "MSP_EpmTask", null), BuildColumnReference("RelatedItemUID", "MSP_WssListItemAssociation", null));
		sqlJoinReference = BuildJoin("MSP_WssListItemAssociation", null, JoinType.LEFT_JOIN, onClause);
		instance.AppendJoinToPath(instance2.GetStringValue("ODATA_RESOURCE_DependentTasks", context.LanguageCulture), sqlJoinReference);
		onClause = BuildOnClause("{0}={1} AND {2}=12", BuildColumnReference("ListItemUID", "MSP_WssListItemAssociation", null), BuildColumnReference("DeliverableUniqueID", "MSP_WssDeliverable", null), BuildColumnReference("RelationshipTypeID", "MSP_WssListItemAssociation", null));
		sqlJoinReference = BuildJoin("MSP_WssDeliverable", null, JoinType.LEFT_JOIN, onClause);
		instance.AppendJoinToPath(instance2.GetStringValue("ODATA_RESOURCE_DependentTasks", context.LanguageCulture), sqlJoinReference);
		onClause = BuildOnClause("{0}={1}", BuildColumnReference("ProjectUID", "MSP_EpmProject", null), BuildColumnReference("RelatedProjectUID", "MSP_WssListItemAssociation", null));
		sqlJoinReference = BuildJoin("MSP_WssListItemAssociation", null, JoinType.LEFT_JOIN, onClause);
		instance.AppendJoinToPath(instance2.GetStringValue("ODATA_RESOURCE_ParentProjects", context.LanguageCulture), sqlJoinReference);
		onClause = BuildOnClause("{0}={1} AND {2}=13", BuildColumnReference("ListItemUID", "MSP_WssListItemAssociation", null), BuildColumnReference("DeliverableUniqueID", "MSP_WssDeliverable", null), BuildColumnReference("RelationshipTypeID", "MSP_WssListItemAssociation", null));
		sqlJoinReference = BuildJoin("MSP_WssDeliverable", null, JoinType.LEFT_JOIN, onClause);
		instance.AppendJoinToPath(instance2.GetStringValue("ODATA_RESOURCE_ParentProjects", context.LanguageCulture), sqlJoinReference);
		onClause = BuildOnClause("{0}={1}", BuildColumnReference("TaskUID", "MSP_EpmTask", null), BuildColumnReference("RelatedItemUID", "MSP_WssListItemAssociation", null));
		sqlJoinReference = BuildJoin("MSP_WssListItemAssociation", null, JoinType.LEFT_JOIN, onClause);
		instance.AppendJoinToPath(instance2.GetStringValue("ODATA_RESOURCE_ParentTasks", context.LanguageCulture), sqlJoinReference);
		onClause = BuildOnClause("{0}={1} AND {2}=11", BuildColumnReference("ListItemUID", "MSP_WssListItemAssociation", null), BuildColumnReference("DeliverableUniqueID", "MSP_WssDeliverable", null), BuildColumnReference("RelationshipTypeID", "MSP_WssListItemAssociation", null));
		sqlJoinReference = BuildJoin("MSP_WssDeliverable", null, JoinType.LEFT_JOIN, onClause);
		instance.AppendJoinToPath(instance2.GetStringValue("ODATA_RESOURCE_ParentTasks", context.LanguageCulture), sqlJoinReference);
		onClause = BuildOnClause("{0}={1}", BuildColumnReference("ProjectUID", "MSP_EpmProject", null), BuildColumnReference("ProjectUID", "MSP_WssDeliverable", null));
		sqlJoinReference = BuildJoin("MSP_WssDeliverable", null, JoinType.LEFT_JOIN, onClause);
		instance.AppendJoinToPath(instance2.GetStringValue("ODATA_RESOURCE_Project", context.LanguageCulture), sqlJoinReference);
		return instance;
	}
}
