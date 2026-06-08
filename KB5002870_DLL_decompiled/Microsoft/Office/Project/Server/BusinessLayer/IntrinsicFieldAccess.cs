using System;
using System.Data;
using System.Globalization;
using Microsoft.Office.Project.Server.Library;
using Microsoft.Office.Project.Server.Schema;

namespace Microsoft.Office.Project.Server.BusinessLayer;

internal abstract class IntrinsicFieldAccess : IFieldAccess
{
	public abstract string PropertyName { get; }

	public virtual bool UsesClaims => false;

	protected virtual DataColumn GetColumn(ProjectDataSet ds)
	{
		throw new NotImplementedException();
	}

	protected virtual Type GetFieldType(ProjectDataSet ds)
	{
		DataColumn column = GetColumn(ds);
		return column.DataType;
	}

	protected virtual bool IsNull(ProjectDataSet ds)
	{
		DataColumn column = GetColumn(ds);
		return GetProjectRow(ds).IsNull(column);
	}

	protected virtual object GetFieldValue(ProjectDataSet ds)
	{
		if (IsNull(ds))
		{
			throw new ArgumentException(string.Format(CultureInfo.InvariantCulture, "Missing intrinsic field: propertyName = {0}", new object[1] { PropertyName }), "ds");
		}
		DataColumn column = GetColumn(ds);
		return GetProjectRow(ds)[column];
	}

	protected virtual void SetFieldValue(ProjectDataSet ds, object value)
	{
		DataColumn column = GetColumn(ds);
		GetProjectRow(ds)[column] = value;
	}

	protected static ProjectDataSet.ProjectRow GetProjectRow(ProjectDataSet ds)
	{
		return ds.Project[0];
	}

	public int CompareProperty(ProjectDataSet ds, object propertyValue)
	{
		Type fieldType = GetFieldType(ds);
		object fieldValue = GetFieldValue(ds);
		switch (Type.GetTypeCode(fieldType))
		{
		case TypeCode.String:
			return ProjectPropertyComparator.Compare((string)fieldValue, ProjectPropertyValues.ToText(propertyValue));
		case TypeCode.Int32:
			return ProjectPropertyComparator.Compare((int)fieldValue, (int)ProjectPropertyValues.ToNumeric(propertyValue));
		case TypeCode.DateTime:
			return ProjectPropertyComparator.Compare((DateTime)fieldValue, ProjectPropertyValues.ToDateTime(propertyValue));
		case TypeCode.Object:
			if (fieldType == typeof(Guid))
			{
				return ((Guid)fieldValue).CompareTo(ProjectPropertyValues.ToCode(propertyValue));
			}
			break;
		}
		throw new ArgumentException(string.Format(CultureInfo.InvariantCulture, "Unsupported property type: type = {0}", new object[1] { fieldType }), "ds");
	}

	public bool PropertyContains(ProjectDataSet ds, object propertyValue)
	{
		Type fieldType = GetFieldType(ds);
		object fieldValue = GetFieldValue(ds);
		switch (Type.GetTypeCode(fieldType))
		{
		case TypeCode.String:
			return ProjectPropertyComparator.Contains((string)fieldValue, ProjectPropertyValues.ToText(propertyValue));
		case TypeCode.Object:
			if (fieldType == typeof(Guid))
			{
				return (Guid)fieldValue == ProjectPropertyValues.ToCode(propertyValue);
			}
			break;
		}
		throw new ArgumentException(string.Format(CultureInfo.InvariantCulture, "Unsupported property type: type = {0}", new object[1] { fieldType }), "ds");
	}

	public object ReadProperty(ProjectDataSet ds)
	{
		return GetFieldValue(ds);
	}

	public void UpdateProperty(ProjectDataSet ds, object propertyValue)
	{
		Type fieldType = GetFieldType(ds);
		switch (Type.GetTypeCode(fieldType))
		{
		case TypeCode.String:
			SetFieldValue(ds, ProjectPropertyValues.ToText(propertyValue));
			return;
		case TypeCode.DateTime:
			SetFieldValue(ds, ProjectPropertyValues.ToDateTime(propertyValue));
			return;
		case TypeCode.Object:
			if (fieldType == typeof(Guid))
			{
				SetFieldValue(ds, ProjectPropertyValues.ToCode(propertyValue));
				return;
			}
			break;
		}
		throw new ArgumentException(string.Format(CultureInfo.InvariantCulture, "Unsupported property type: type = {0}", new object[1] { fieldType }), "ds");
	}
}
