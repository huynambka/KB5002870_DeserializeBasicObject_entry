using System;

namespace Microsoft.Office.Project.Server.BusinessLayer.OData.Generated;

internal class ODATA_RESOURCE_PortfolioAnalysisProjectStorageInfo : EntityStorageInfo
{
	protected ODATA_RESOURCE_PortfolioAnalysisProjectStorageInfo(IODataContext context, ReferencesBuilder refBuilder)
		: base(context, refBuilder)
	{
	}

	public static EntityStorageInfo GetInstance(IODataContext context)
	{
		return new ODATA_RESOURCE_PortfolioAnalysisProjectStorageInfo(context, ReferencesBuilder.GetInstance("ODATA_RESOURCE_PortfolioAnalysisProject", "MSP_EpmPortfolioAnalysisProject_UserView", context, "", new KeyPropertyInfo
		{
			PropertyName = "ODATA_RESOURCE_AnalysisId",
			ColumnName = "AnalysisUID"
		}, new KeyPropertyInfo
		{
			PropertyName = "ODATA_RESOURCE_ProjectId",
			ColumnName = "ProjectUID"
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
		case "ODATA_RESOURCE_AnalysisId":
			sqlColumnRef = AddPropertyReference(propertyName, "AnalysisUID", "MSP_EpmPortfolioAnalysisProject_UserView", null);
			break;
		case "ODATA_RESOURCE_ProjectId":
			sqlColumnRef = AddPropertyReference(propertyName, "ProjectUID", "MSP_EpmPortfolioAnalysisProject_UserView", null);
			break;
		case "ODATA_RESOURCE_AbsolutePriority":
			sqlColumnRef = AddPropertyReference(propertyName, "AbsolutePriority", "MSP_EpmPortfolioAnalysisProject_UserView", null);
			break;
		case "ODATA_RESOURCE_AnalysisName":
			sqlColumnRef = AddPropertyReference(propertyName, "AnalysisName", "MSP_EpmPortfolioAnalysisProject_UserView", null);
			break;
		case "ODATA_RESOURCE_Duration":
			sqlColumnRef = AddPropertyReference(propertyName, "Duration", "MSP_EpmPortfolioAnalysisProject_UserView", null);
			break;
		case "ODATA_RESOURCE_FinishNoLaterThan":
			sqlColumnRef = AddPropertyReference(propertyName, "FinishNoLaterThan", "MSP_EpmPortfolioAnalysisProject_UserView", null);
			break;
		case "ODATA_RESOURCE_Locked":
			sqlColumnRef = AddPropertyReference(propertyName, "Locked", "MSP_EpmPortfolioAnalysisProject_UserView", null);
			break;
		case "ODATA_RESOURCE_OriginalEndDate":
			sqlColumnRef = AddPropertyReference(propertyName, "OriginalEndDate", "MSP_EpmPortfolioAnalysisProject_UserView", null);
			break;
		case "ODATA_RESOURCE_OriginalStartDate":
			sqlColumnRef = AddPropertyReference(propertyName, "OriginalStartDate", "MSP_EpmPortfolioAnalysisProject_UserView", null);
			break;
		case "ODATA_RESOURCE_Priority":
			sqlColumnRef = AddPropertyReference(propertyName, "Priority", "MSP_EpmPortfolioAnalysisProject_UserView", null);
			break;
		case "ODATA_RESOURCE_ProjectName":
			sqlColumnRef = AddPropertyReference(propertyName, "ProjectName", "MSP_EpmPortfolioAnalysisProject_UserView", null);
			break;
		case "ODATA_RESOURCE_StartDate":
			sqlColumnRef = AddPropertyReference(propertyName, "StartDate", "MSP_EpmPortfolioAnalysisProject_UserView", null);
			break;
		case "ODATA_RESOURCE_StartNoEarlierThan":
			sqlColumnRef = AddPropertyReference(propertyName, "StartNoEarlierThan", "MSP_EpmPortfolioAnalysisProject_UserView", null);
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
		ExecuteForPropertyName(instance.GetStringValue("ODATA_RESOURCE_AbsolutePriority", context.LanguageCulture), methodToExecuteForEachProperty);
		ExecuteForPropertyName(instance.GetStringValue("ODATA_RESOURCE_AnalysisId", context.LanguageCulture), methodToExecuteForEachProperty);
		ExecuteForPropertyName(instance.GetStringValue("ODATA_RESOURCE_AnalysisName", context.LanguageCulture), methodToExecuteForEachProperty);
		ExecuteForPropertyName(instance.GetStringValue("ODATA_RESOURCE_Duration", context.LanguageCulture), methodToExecuteForEachProperty);
		ExecuteForPropertyName(instance.GetStringValue("ODATA_RESOURCE_FinishNoLaterThan", context.LanguageCulture), methodToExecuteForEachProperty);
		ExecuteForPropertyName(instance.GetStringValue("ODATA_RESOURCE_Locked", context.LanguageCulture), methodToExecuteForEachProperty);
		ExecuteForPropertyName(instance.GetStringValue("ODATA_RESOURCE_OriginalEndDate", context.LanguageCulture), methodToExecuteForEachProperty);
		ExecuteForPropertyName(instance.GetStringValue("ODATA_RESOURCE_OriginalStartDate", context.LanguageCulture), methodToExecuteForEachProperty);
		ExecuteForPropertyName(instance.GetStringValue("ODATA_RESOURCE_Priority", context.LanguageCulture), methodToExecuteForEachProperty);
		ExecuteForPropertyName(instance.GetStringValue("ODATA_RESOURCE_ProjectId", context.LanguageCulture), methodToExecuteForEachProperty);
		ExecuteForPropertyName(instance.GetStringValue("ODATA_RESOURCE_ProjectName", context.LanguageCulture), methodToExecuteForEachProperty);
		ExecuteForPropertyName(instance.GetStringValue("ODATA_RESOURCE_StartDate", context.LanguageCulture), methodToExecuteForEachProperty);
		ExecuteForPropertyName(instance.GetStringValue("ODATA_RESOURCE_StartNoEarlierThan", context.LanguageCulture), methodToExecuteForEachProperty);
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
		SqlConditionPart onClause = BuildOnClause("{0}={1}", BuildColumnReference("AnalysisUID", "MSP_EpmPortfolioAnalysis_UserView", null), BuildColumnReference("AnalysisUID", "MSP_EpmPortfolioAnalysisProject_UserView", null));
		SqlJoinReference sqlJoinReference = BuildJoin("MSP_EpmPortfolioAnalysisProject_UserView", null, JoinType.LEFT_JOIN, onClause);
		instance.AppendJoinToPath(instance2.GetStringValue("ODATA_RESOURCE_Analysis", context.LanguageCulture), sqlJoinReference);
		onClause = BuildOnClause("{0}={1}", BuildColumnReference("ProjectUID", "MSP_EpmProject", null), BuildColumnReference("ProjectUID", "MSP_EpmPortfolioAnalysisProject_UserView", null));
		sqlJoinReference = BuildJoin("MSP_EpmPortfolioAnalysisProject_UserView", null, JoinType.LEFT_JOIN, onClause);
		instance.AppendJoinToPath(instance2.GetStringValue("ODATA_RESOURCE_Project", context.LanguageCulture), sqlJoinReference);
		return instance;
	}
}
