using System;

namespace Microsoft.Office.Project.Server.BusinessLayer.OData.Generated;

internal class ODATA_RESOURCE_ProjectWorkflowStageDataStorageInfo : EntityStorageInfo
{
	protected ODATA_RESOURCE_ProjectWorkflowStageDataStorageInfo(IODataContext context, ReferencesBuilder refBuilder)
		: base(context, refBuilder)
	{
	}

	public static EntityStorageInfo GetInstance(IODataContext context)
	{
		return new ODATA_RESOURCE_ProjectWorkflowStageDataStorageInfo(context, ReferencesBuilder.GetInstance("ODATA_RESOURCE_ProjectWorkflowStageData", "MSP_EpmProjectWorkflowStatusInformation_UserView", context, "", new KeyPropertyInfo
		{
			PropertyName = "ODATA_RESOURCE_ProjectId",
			ColumnName = "ProjectId"
		}, new KeyPropertyInfo
		{
			PropertyName = "ODATA_RESOURCE_StageId",
			ColumnName = "StageId"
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
			sqlColumnRef = AddPropertyReference(propertyName, "ProjectId", "MSP_EpmProjectWorkflowStatusInformation_UserView", null);
			break;
		case "ODATA_RESOURCE_StageId":
			sqlColumnRef = AddPropertyReference(propertyName, "StageId", "MSP_EpmProjectWorkflowStatusInformation_UserView", null);
			break;
		case "ODATA_RESOURCE_LastModifiedDate":
			sqlColumnRef = AddPropertyReference(propertyName, "LastModifiedDate", "MSP_EpmProjectWorkflowStatusInformation_UserView", null);
			break;
		case "ODATA_RESOURCE_LCID":
			sqlColumnRef = AddPropertyReference(propertyName, "LCID", "MSP_EpmProjectWorkflowStatusInformation_UserView", null);
			break;
		case "ODATA_RESOURCE_PhaseDescription":
			sqlColumnRef = AddPropertyReference(propertyName, "PhaseDescription", "MSP_EpmProjectWorkflowStatusInformation_UserView", null);
			break;
		case "ODATA_RESOURCE_PhaseName":
			sqlColumnRef = AddPropertyReference(propertyName, "PhaseName", "MSP_EpmProjectWorkflowStatusInformation_UserView", null);
			break;
		case "ODATA_RESOURCE_ProjectName":
			sqlColumnRef = AddPropertyReference(propertyName, "ProjectName", "MSP_EpmProjectWorkflowStatusInformation_UserView", null);
			break;
		case "ODATA_RESOURCE_StageCompletionDate":
			sqlColumnRef = AddPropertyReference(propertyName, "StageCompletionDate", "MSP_EpmProjectWorkflowStatusInformation_UserView", null);
			break;
		case "ODATA_RESOURCE_StageDescription":
			sqlColumnRef = AddPropertyReference(propertyName, "StageDescription", "MSP_EpmProjectWorkflowStatusInformation_UserView", null);
			break;
		case "ODATA_RESOURCE_StageEntryDate":
			sqlColumnRef = AddPropertyReference(propertyName, "StageEntryDate", "MSP_EpmProjectWorkflowStatusInformation_UserView", null);
			break;
		case "ODATA_RESOURCE_StageInformation":
			sqlColumnRef = AddPropertyReference(propertyName, "StageInformation", "MSP_EpmProjectWorkflowStatusInformation_UserView", null);
			break;
		case "ODATA_RESOURCE_StageLastSubmittedDate":
			sqlColumnRef = AddPropertyReference(propertyName, "StageLastSubmitted", "MSP_EpmProjectWorkflowStatusInformation_UserView", null);
			break;
		case "ODATA_RESOURCE_StageName":
			sqlColumnRef = AddPropertyReference(propertyName, "StageName", "MSP_EpmProjectWorkflowStatusInformation_UserView", null);
			break;
		case "ODATA_RESOURCE_StageOrder":
			sqlColumnRef = AddPropertyReference(propertyName, "StageOrder", "MSP_EpmProjectWorkflowStatusInformation_UserView", null);
			break;
		case "ODATA_RESOURCE_StageStateDescription":
			sqlColumnRef = AddPropertyReference(propertyName, "StageStateDescription", "MSP_EpmProjectWorkflowStatusInformation_UserView", null);
			break;
		case "ODATA_RESOURCE_StageStatus":
			sqlColumnRef = AddPropertyReference(propertyName, "StageStatus", "MSP_EpmProjectWorkflowStatusInformation_UserView", null);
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
		ExecuteForPropertyName(instance.GetStringValue("ODATA_RESOURCE_LastModifiedDate", context.LanguageCulture), methodToExecuteForEachProperty);
		ExecuteForPropertyName(instance.GetStringValue("ODATA_RESOURCE_LCID", context.LanguageCulture), methodToExecuteForEachProperty);
		ExecuteForPropertyName(instance.GetStringValue("ODATA_RESOURCE_PhaseDescription", context.LanguageCulture), methodToExecuteForEachProperty);
		ExecuteForPropertyName(instance.GetStringValue("ODATA_RESOURCE_PhaseName", context.LanguageCulture), methodToExecuteForEachProperty);
		ExecuteForPropertyName(instance.GetStringValue("ODATA_RESOURCE_ProjectId", context.LanguageCulture), methodToExecuteForEachProperty);
		ExecuteForPropertyName(instance.GetStringValue("ODATA_RESOURCE_ProjectName", context.LanguageCulture), methodToExecuteForEachProperty);
		ExecuteForPropertyName(instance.GetStringValue("ODATA_RESOURCE_StageCompletionDate", context.LanguageCulture), methodToExecuteForEachProperty);
		ExecuteForPropertyName(instance.GetStringValue("ODATA_RESOURCE_StageDescription", context.LanguageCulture), methodToExecuteForEachProperty);
		ExecuteForPropertyName(instance.GetStringValue("ODATA_RESOURCE_StageEntryDate", context.LanguageCulture), methodToExecuteForEachProperty);
		ExecuteForPropertyName(instance.GetStringValue("ODATA_RESOURCE_StageId", context.LanguageCulture), methodToExecuteForEachProperty);
		ExecuteForPropertyName(instance.GetStringValue("ODATA_RESOURCE_StageInformation", context.LanguageCulture), methodToExecuteForEachProperty);
		ExecuteForPropertyName(instance.GetStringValue("ODATA_RESOURCE_StageLastSubmittedDate", context.LanguageCulture), methodToExecuteForEachProperty);
		ExecuteForPropertyName(instance.GetStringValue("ODATA_RESOURCE_StageName", context.LanguageCulture), methodToExecuteForEachProperty);
		ExecuteForPropertyName(instance.GetStringValue("ODATA_RESOURCE_StageOrder", context.LanguageCulture), methodToExecuteForEachProperty);
		ExecuteForPropertyName(instance.GetStringValue("ODATA_RESOURCE_StageStateDescription", context.LanguageCulture), methodToExecuteForEachProperty);
		ExecuteForPropertyName(instance.GetStringValue("ODATA_RESOURCE_StageStatus", context.LanguageCulture), methodToExecuteForEachProperty);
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
		SqlConditionPart onClause = BuildOnClause("{0}={1}", BuildColumnReference("ProjectUID", "MSP_EpmProject", null), BuildColumnReference("ProjectId", "MSP_EpmProjectWorkflowStatusInformation_UserView", null));
		SqlJoinReference sqlJoinReference = BuildJoin("MSP_EpmProjectWorkflowStatusInformation_UserView", null, JoinType.LEFT_JOIN, onClause);
		instance.AppendJoinToPath(instance2.GetStringValue("ODATA_RESOURCE_Project", context.LanguageCulture), sqlJoinReference);
		return instance;
	}
}
