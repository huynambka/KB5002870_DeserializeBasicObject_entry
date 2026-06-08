using System;

namespace Microsoft.Office.Project.Server.BusinessLayer.OData.Generated;

internal class ODATA_RESOURCE_TimesheetClassStorageInfo : EntityStorageInfo
{
	protected ODATA_RESOURCE_TimesheetClassStorageInfo(IODataContext context, ReferencesBuilder refBuilder)
		: base(context, refBuilder)
	{
	}

	public static EntityStorageInfo GetInstance(IODataContext context)
	{
		return new ODATA_RESOURCE_TimesheetClassStorageInfo(context, ReferencesBuilder.GetInstance("ODATA_RESOURCE_TimesheetClass", "MSP_TimesheetClass_UserView", context, "", new KeyPropertyInfo
		{
			PropertyName = "ODATA_RESOURCE_TimesheetClassId",
			ColumnName = "ClassUID"
		}, new KeyPropertyInfo
		{
			PropertyName = "ODATA_RESOURCE_DepartmentId",
			ColumnName = "DepartmentUID"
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
		case "ODATA_RESOURCE_TimesheetClassId":
			sqlColumnRef = AddPropertyReference(propertyName, "ClassUID", "MSP_TimesheetClass_UserView", null);
			break;
		case "ODATA_RESOURCE_DepartmentId":
			sqlColumnRef = AddPropertyReference(propertyName, "DepartmentUID", "MSP_TimesheetClass_UserView", null);
			break;
		case "ODATA_RESOURCE_DepartmentName":
			sqlColumnRef = AddPropertyReference(propertyName, "DepartmentName", "MSP_TimesheetClass_UserView", null);
			break;
		case "ODATA_RESOURCE_Description":
			sqlColumnRef = AddPropertyReference(propertyName, "Description", "MSP_TimesheetClass_UserView", null);
			break;
		case "ODATA_RESOURCE_LCID":
			sqlColumnRef = AddPropertyReference(propertyName, "LCID", "MSP_TimesheetClass_UserView", null);
			break;
		case "ODATA_RESOURCE_TimesheetClassName":
			sqlColumnRef = AddPropertyReference(propertyName, "ClassName", "MSP_TimesheetClass_UserView", null);
			break;
		case "ODATA_RESOURCE_TimesheetClassType":
			sqlColumnRef = AddPropertyReference(propertyName, "Type", "MSP_TimesheetClass_UserView", null);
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
		ExecuteForPropertyName(instance.GetStringValue("ODATA_RESOURCE_DepartmentId", context.LanguageCulture), methodToExecuteForEachProperty);
		ExecuteForPropertyName(instance.GetStringValue("ODATA_RESOURCE_DepartmentName", context.LanguageCulture), methodToExecuteForEachProperty);
		ExecuteForPropertyName(instance.GetStringValue("ODATA_RESOURCE_Description", context.LanguageCulture), methodToExecuteForEachProperty);
		ExecuteForPropertyName(instance.GetStringValue("ODATA_RESOURCE_LCID", context.LanguageCulture), methodToExecuteForEachProperty);
		ExecuteForPropertyName(instance.GetStringValue("ODATA_RESOURCE_TimesheetClassId", context.LanguageCulture), methodToExecuteForEachProperty);
		ExecuteForPropertyName(instance.GetStringValue("ODATA_RESOURCE_TimesheetClassName", context.LanguageCulture), methodToExecuteForEachProperty);
		ExecuteForPropertyName(instance.GetStringValue("ODATA_RESOURCE_TimesheetClassType", context.LanguageCulture), methodToExecuteForEachProperty);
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
