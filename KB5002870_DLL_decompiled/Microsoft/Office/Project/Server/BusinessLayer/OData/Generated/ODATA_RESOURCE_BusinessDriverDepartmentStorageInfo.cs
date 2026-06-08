using System;

namespace Microsoft.Office.Project.Server.BusinessLayer.OData.Generated;

internal class ODATA_RESOURCE_BusinessDriverDepartmentStorageInfo : EntityStorageInfo
{
	protected ODATA_RESOURCE_BusinessDriverDepartmentStorageInfo(IODataContext context, ReferencesBuilder refBuilder)
		: base(context, refBuilder)
	{
	}

	public static EntityStorageInfo GetInstance(IODataContext context)
	{
		return new ODATA_RESOURCE_BusinessDriverDepartmentStorageInfo(context, ReferencesBuilder.GetInstance("ODATA_RESOURCE_BusinessDriverDepartment", "MSP_EpmBusinessDriverDepartment_UserView", context, "", new KeyPropertyInfo
		{
			PropertyName = "ODATA_RESOURCE_BusinessDriverId",
			ColumnName = "BusinessDriverUID"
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
		case "ODATA_RESOURCE_BusinessDriverId":
			sqlColumnRef = AddPropertyReference(propertyName, "BusinessDriverUID", "MSP_EpmBusinessDriverDepartment_UserView", null);
			break;
		case "ODATA_RESOURCE_DepartmentId":
			sqlColumnRef = AddPropertyReference(propertyName, "DepartmentUID", "MSP_EpmBusinessDriverDepartment_UserView", null);
			break;
		case "ODATA_RESOURCE_BusinessDriverName":
			sqlColumnRef = AddPropertyReference(propertyName, "BusinessDriverName", "MSP_EpmBusinessDriverDepartment_UserView", null);
			break;
		case "ODATA_RESOURCE_DepartmentName":
			sqlColumnRef = AddPropertyReference(propertyName, "DepartmentName", "MSP_EpmBusinessDriverDepartment_UserView", null);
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
		ExecuteForPropertyName(instance.GetStringValue("ODATA_RESOURCE_BusinessDriverId", context.LanguageCulture), methodToExecuteForEachProperty);
		ExecuteForPropertyName(instance.GetStringValue("ODATA_RESOURCE_BusinessDriverName", context.LanguageCulture), methodToExecuteForEachProperty);
		ExecuteForPropertyName(instance.GetStringValue("ODATA_RESOURCE_DepartmentId", context.LanguageCulture), methodToExecuteForEachProperty);
		ExecuteForPropertyName(instance.GetStringValue("ODATA_RESOURCE_DepartmentName", context.LanguageCulture), methodToExecuteForEachProperty);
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
		SqlConditionPart onClause = BuildOnClause("{0}={1}", BuildColumnReference("BusinessDriverUID", "MSP_EpmBusinessDriver_UserView", null), BuildColumnReference("BusinessDriverUID", "MSP_EpmBusinessDriverDepartment_UserView", null));
		SqlJoinReference sqlJoinReference = BuildJoin("MSP_EpmBusinessDriverDepartment_UserView", null, JoinType.LEFT_JOIN, onClause);
		instance.AppendJoinToPath(instance2.GetStringValue("ODATA_RESOURCE_BusinessDriver", context.LanguageCulture), sqlJoinReference);
		return instance;
	}
}
