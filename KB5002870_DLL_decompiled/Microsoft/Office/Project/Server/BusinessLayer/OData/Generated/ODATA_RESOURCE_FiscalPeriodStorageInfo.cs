using System;

namespace Microsoft.Office.Project.Server.BusinessLayer.OData.Generated;

internal class ODATA_RESOURCE_FiscalPeriodStorageInfo : EntityStorageInfo
{
	protected ODATA_RESOURCE_FiscalPeriodStorageInfo(IODataContext context, ReferencesBuilder refBuilder)
		: base(context, refBuilder)
	{
	}

	public static EntityStorageInfo GetInstance(IODataContext context)
	{
		return new ODATA_RESOURCE_FiscalPeriodStorageInfo(context, ReferencesBuilder.GetInstance("ODATA_RESOURCE_FiscalPeriod", "MSP_FiscalPeriods_ODATAView", context, "", new KeyPropertyInfo
		{
			PropertyName = "ODATA_RESOURCE_FiscalPeriodId",
			ColumnName = "FiscalPeriodUID"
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
		case "ODATA_RESOURCE_FiscalPeriodId":
			sqlColumnRef = AddPropertyReference(propertyName, "FiscalPeriodUID", "MSP_FiscalPeriods_ODATAView", null);
			break;
		case "ODATA_RESOURCE_FiscalPeriodName":
			sqlColumnRef = AddPropertyReference(propertyName, "FiscalPeriodName", "MSP_FiscalPeriods_ODATAView", null);
			break;
		case "ODATA_RESOURCE_FiscalPeriodStart":
			sqlColumnRef = AddPropertyReference(propertyName, "FiscalPeriodStart", "MSP_FiscalPeriods_ODATAView", null);
			break;
		case "ODATA_RESOURCE_FiscalPeriodFinish":
			sqlColumnRef = AddPropertyReference(propertyName, "FiscalPeriodFinish", "MSP_FiscalPeriods_ODATAView", null);
			break;
		case "ODATA_RESOURCE_FiscalPeriodQuarter":
			sqlColumnRef = AddPropertyReference(propertyName, "FiscalPeriodQuarter", "MSP_FiscalPeriods_ODATAView", null);
			break;
		case "ODATA_RESOURCE_FiscalPeriodYear":
			sqlColumnRef = AddPropertyReference(propertyName, "FiscalPeriodYear", "MSP_FiscalPeriods_ODATAView", null);
			break;
		case "ODATA_RESOURCE_CreatedDate":
			sqlColumnRef = AddPropertyReference(propertyName, "CreatedDate", "MSP_FiscalPeriods_ODATAView", null);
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
		ExecuteForPropertyName(instance.GetStringValue("ODATA_RESOURCE_FiscalPeriodId", context.LanguageCulture), methodToExecuteForEachProperty);
		ExecuteForPropertyName(instance.GetStringValue("ODATA_RESOURCE_FiscalPeriodName", context.LanguageCulture), methodToExecuteForEachProperty);
		ExecuteForPropertyName(instance.GetStringValue("ODATA_RESOURCE_FiscalPeriodStart", context.LanguageCulture), methodToExecuteForEachProperty);
		ExecuteForPropertyName(instance.GetStringValue("ODATA_RESOURCE_FiscalPeriodFinish", context.LanguageCulture), methodToExecuteForEachProperty);
		ExecuteForPropertyName(instance.GetStringValue("ODATA_RESOURCE_FiscalPeriodQuarter", context.LanguageCulture), methodToExecuteForEachProperty);
		ExecuteForPropertyName(instance.GetStringValue("ODATA_RESOURCE_FiscalPeriodYear", context.LanguageCulture), methodToExecuteForEachProperty);
		ExecuteForPropertyName(instance.GetStringValue("ODATA_RESOURCE_CreatedDate", context.LanguageCulture), methodToExecuteForEachProperty);
		ExecuteForPropertyName(instance.GetStringValue("ODATA_RESOURCE_FiscalPeriodModifiedDate", context.LanguageCulture), methodToExecuteForEachProperty);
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
		return JoinProvider.GetInstance();
	}
}
