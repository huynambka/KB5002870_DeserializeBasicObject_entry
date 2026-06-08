using System;

namespace Microsoft.Office.Project.Server.BusinessLayer.OData.Generated;

internal class ODATA_RESOURCE_TimesheetPeriodStorageInfo : EntityStorageInfo
{
	protected ODATA_RESOURCE_TimesheetPeriodStorageInfo(IODataContext context, ReferencesBuilder refBuilder)
		: base(context, refBuilder)
	{
	}

	public static EntityStorageInfo GetInstance(IODataContext context)
	{
		return new ODATA_RESOURCE_TimesheetPeriodStorageInfo(context, ReferencesBuilder.GetInstance("ODATA_RESOURCE_TimesheetPeriod", "MSP_TimesheetPeriod", context, "", new KeyPropertyInfo
		{
			PropertyName = "ODATA_RESOURCE_PeriodId",
			ColumnName = "PeriodUID"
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
		case "ODATA_RESOURCE_PeriodId":
			sqlColumnRef = AddPropertyReference(propertyName, "PeriodUID", "MSP_TimesheetPeriod", null);
			break;
		case "ODATA_RESOURCE_Description":
			sqlColumnRef = AddPropertyReference(propertyName, "Description", "MSP_TimesheetPeriodStatus", null);
			break;
		case "ODATA_RESOURCE_EndDate":
			sqlColumnRef = AddPropertyReference(propertyName, "EndDate", "MSP_TimesheetPeriod", null);
			break;
		case "ODATA_RESOURCE_LCID":
			sqlColumnRef = AddPropertyReference(propertyName, "LCID", "MSP_TimesheetPeriod", null);
			break;
		case "ODATA_RESOURCE_PeriodName":
			sqlColumnRef = AddPropertyReference(propertyName, "PeriodName", "MSP_TimesheetPeriod", null);
			break;
		case "ODATA_RESOURCE_PeriodStatusId":
			sqlColumnRef = AddPropertyReference(propertyName, "PeriodStatusID", "MSP_TimesheetPeriod", null);
			break;
		case "ODATA_RESOURCE_StartDate":
			sqlColumnRef = AddPropertyReference(propertyName, "StartDate", "MSP_TimesheetPeriod", null);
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
		ExecuteForPropertyName(instance.GetStringValue("ODATA_RESOURCE_Description", context.LanguageCulture), methodToExecuteForEachProperty);
		ExecuteForPropertyName(instance.GetStringValue("ODATA_RESOURCE_EndDate", context.LanguageCulture), methodToExecuteForEachProperty);
		ExecuteForPropertyName(instance.GetStringValue("ODATA_RESOURCE_LCID", context.LanguageCulture), methodToExecuteForEachProperty);
		ExecuteForPropertyName(instance.GetStringValue("ODATA_RESOURCE_PeriodId", context.LanguageCulture), methodToExecuteForEachProperty);
		ExecuteForPropertyName(instance.GetStringValue("ODATA_RESOURCE_PeriodName", context.LanguageCulture), methodToExecuteForEachProperty);
		ExecuteForPropertyName(instance.GetStringValue("ODATA_RESOURCE_PeriodStatusId", context.LanguageCulture), methodToExecuteForEachProperty);
		ExecuteForPropertyName(instance.GetStringValue("ODATA_RESOURCE_StartDate", context.LanguageCulture), methodToExecuteForEachProperty);
		base.ExecuteForEachProperty(methodToExecuteForEachProperty);
	}

	protected override ICustomFieldData LazyInitializeCustomFieldData()
	{
		return null;
	}

	protected override JoinProvider GetJoinProvider()
	{
		JoinProvider instance = JoinProvider.GetInstance();
		SqlConditionPart onClause = BuildOnClause("{0}={1}", BuildColumnReference("PeriodStatusID", "MSP_TimesheetPeriod", null), BuildColumnReference("PeriodStatusID", "MSP_TimesheetPeriodStatus", null));
		SqlJoinReference sqlJoinReference = BuildJoin("MSP_TimesheetPeriodStatus", null, JoinType.LEFT_JOIN, onClause);
		instance.AppendJoinToPath("MSP_TimesheetPeriodStatus", sqlJoinReference);
		return instance;
	}

	protected override JoinProvider GetNavigationalJoinProvider()
	{
		return JoinProvider.GetInstance();
	}
}
