using System;

namespace Microsoft.Office.Project.Server.BusinessLayer.OData.Generated;

internal class ODATA_RESOURCE_TimeStorageInfo : EntityStorageInfo
{
	protected ODATA_RESOURCE_TimeStorageInfo(IODataContext context, ReferencesBuilder refBuilder)
		: base(context, refBuilder)
	{
	}

	public static EntityStorageInfo GetInstance(IODataContext context)
	{
		return new ODATA_RESOURCE_TimeStorageInfo(context, ReferencesBuilder.GetInstance("ODATA_RESOURCE_Time", "MSP_TimeByDay", context, "", new KeyPropertyInfo
		{
			PropertyName = "ODATA_RESOURCE_TimeByDay",
			ColumnName = "TimeByDay"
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
		case "ODATA_RESOURCE_TimeByDay":
			sqlColumnRef = AddPropertyReference(propertyName, "TimeByDay", "MSP_TimeByDay", null);
			break;
		case "ODATA_RESOURCE_TimeDayOfTheMonth":
			sqlColumnRef = AddPropertyReference(propertyName, "TimeDayOfTheMonth", "MSP_TimeByDay", null);
			break;
		case "ODATA_RESOURCE_TimeDayOfTheWeek":
			sqlColumnRef = AddPropertyReference(propertyName, "TimeDayOfTheWeek", "MSP_TimeByDay", null);
			break;
		case "ODATA_RESOURCE_TimeMonthOfTheYear":
			sqlColumnRef = AddPropertyReference(propertyName, "TimeMonthOfTheYear", "MSP_TimeByDay", null);
			break;
		case "ODATA_RESOURCE_TimeQuarter":
			sqlColumnRef = AddPropertyReference(propertyName, "TimeQuarter", "MSP_TimeByDay", null);
			break;
		case "ODATA_RESOURCE_TimeWeekOfTheYear":
			sqlColumnRef = AddPropertyReference(propertyName, "TimeWeekOfTheYear", "MSP_TimeByDay", null);
			break;
		case "ODATA_RESOURCE_FiscalPeriodId":
			sqlColumnRef = AddPropertyReference(propertyName, "FiscalPeriodUID", "MSP_FiscalPeriods_ODATAView", null);
			break;
		case "ODATA_RESOURCE_FiscalPeriodName":
			sqlColumnRef = AddPropertyReference(propertyName, "FiscalPeriodName", "MSP_FiscalPeriods_ODATAView", null);
			break;
		case "ODATA_RESOURCE_FiscalPeriodStart":
			sqlColumnRef = AddPropertyReference(propertyName, "FiscalPeriodStart", "MSP_FiscalPeriods_ODATAView", null);
			break;
		case "ODATA_RESOURCE_FiscalQuarter":
			sqlColumnRef = AddPropertyReference(propertyName, "FiscalPeriodQuarter", "MSP_FiscalPeriods_ODATAView", null);
			break;
		case "ODATA_RESOURCE_FiscalPeriodYear":
			sqlColumnRef = AddPropertyReference(propertyName, "FiscalPeriodYear", "MSP_FiscalPeriods_ODATAView", null);
			break;
		case "ODATA_RESOURCE_FiscalPeriodModifiedDate":
			sqlColumnRef = AddPropertyReference(propertyName, "ModifiedDate", "MSP_FiscalPeriods_ODATAView", null);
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
		ExecuteForPropertyName(instance.GetStringValue("ODATA_RESOURCE_TimeByDay", context.LanguageCulture), methodToExecuteForEachProperty);
		ExecuteForPropertyName(instance.GetStringValue("ODATA_RESOURCE_TimeDayOfTheMonth", context.LanguageCulture), methodToExecuteForEachProperty);
		ExecuteForPropertyName(instance.GetStringValue("ODATA_RESOURCE_TimeDayOfTheWeek", context.LanguageCulture), methodToExecuteForEachProperty);
		ExecuteForPropertyName(instance.GetStringValue("ODATA_RESOURCE_TimeMonthOfTheYear", context.LanguageCulture), methodToExecuteForEachProperty);
		ExecuteForPropertyName(instance.GetStringValue("ODATA_RESOURCE_TimeQuarter", context.LanguageCulture), methodToExecuteForEachProperty);
		ExecuteForPropertyName(instance.GetStringValue("ODATA_RESOURCE_TimeWeekOfTheYear", context.LanguageCulture), methodToExecuteForEachProperty);
		ExecuteForPropertyName(instance.GetStringValue("ODATA_RESOURCE_FiscalPeriodId", context.LanguageCulture), methodToExecuteForEachProperty);
		ExecuteForPropertyName(instance.GetStringValue("ODATA_RESOURCE_FiscalPeriodName", context.LanguageCulture), methodToExecuteForEachProperty);
		ExecuteForPropertyName(instance.GetStringValue("ODATA_RESOURCE_FiscalPeriodStart", context.LanguageCulture), methodToExecuteForEachProperty);
		ExecuteForPropertyName(instance.GetStringValue("ODATA_RESOURCE_FiscalQuarter", context.LanguageCulture), methodToExecuteForEachProperty);
		ExecuteForPropertyName(instance.GetStringValue("ODATA_RESOURCE_FiscalPeriodYear", context.LanguageCulture), methodToExecuteForEachProperty);
		ExecuteForPropertyName(instance.GetStringValue("ODATA_RESOURCE_FiscalPeriodModifiedDate", context.LanguageCulture), methodToExecuteForEachProperty);
		base.ExecuteForEachProperty(methodToExecuteForEachProperty);
	}

	protected override ICustomFieldData LazyInitializeCustomFieldData()
	{
		return null;
	}

	protected override JoinProvider GetJoinProvider()
	{
		JoinProvider instance = JoinProvider.GetInstance();
		SqlConditionPart onClause = BuildOnClause("{0} = {1}", BuildColumnReference("FiscalPeriodUID", "MSP_TimeByDay", null), BuildColumnReference("FiscalPeriodUID", "MSP_FiscalPeriods_ODATAView", null));
		SqlJoinReference sqlJoinReference = BuildJoin("MSP_FiscalPeriods_ODATAView", null, JoinType.LEFT_JOIN, onClause);
		instance.AppendJoinToPath("MSP_FiscalPeriods_ODATAView", sqlJoinReference);
		return instance;
	}

	protected override JoinProvider GetNavigationalJoinProvider()
	{
		return JoinProvider.GetInstance();
	}
}
