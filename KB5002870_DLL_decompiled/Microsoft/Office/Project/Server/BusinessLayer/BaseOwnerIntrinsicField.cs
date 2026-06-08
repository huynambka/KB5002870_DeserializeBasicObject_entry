using System;
using System.Globalization;
using Microsoft.Office.Project.Server.Base;
using Microsoft.Office.Project.Server.Library;
using Microsoft.Office.Project.Server.Schema;

namespace Microsoft.Office.Project.Server.BusinessLayer;

internal abstract class BaseOwnerIntrinsicField : IntrinsicFieldAccess
{
	private IPlatformContext _context;

	protected BaseOwnerIntrinsicField(IPlatformContext context)
	{
		_context = context;
	}

	protected override bool IsNull(ProjectDataSet ds)
	{
		return IntrinsicFieldAccess.GetProjectRow(ds).IsProjectOwnerIDNull();
	}

	protected override Type GetFieldType(ProjectDataSet ds)
	{
		return typeof(string);
	}

	protected override void SetFieldValue(ProjectDataSet ds, object value)
	{
		throw new ArgumentException(string.Format(CultureInfo.InvariantCulture, "Read-only intrinsic field: propertyName = {0}", new object[1] { PropertyName }), "ds");
	}

	protected ResourceDataSet GetOwnerDataSet(ProjectDataSet ds, string field)
	{
		if (IsNull(ds))
		{
			throw new ArgumentException(string.Format(CultureInfo.InvariantCulture, "Missing intrinsic field: propertyName = {0}", new object[1] { ProjectPropertyIntrinsicField.Owner }), "ds");
		}
		ResourceDataSet resourceDataSet = new ResourceDataSet();
		Filter filter = new Filter();
		filter.FilterTableName = resourceDataSet.Resources.TableName;
		filter.Fields.Add(new Filter.Field(resourceDataSet.Resources.TableName, "RES_UID"));
		filter.Fields.Add(new Filter.Field(resourceDataSet.Resources.TableName, field));
		Filter.FieldOperator fieldOperator = new Filter.FieldOperator(Filter.FieldOperationType.Equal, "RES_UID", IntrinsicFieldAccess.GetProjectRow(ds).ProjectOwnerID);
		filter.Criteria = new Filter.LogicalOperator(Filter.LogicalOperationType.Or, fieldOperator);
		string xml = filter.GetXml();
		Resource resource = new Resource(_context);
		if (ds.Project != null && ds.Project[0] != null)
		{
			Guid pROJ_UID = ds.Project[0].PROJ_UID;
			return resource.ReadResourcesByProjectUidList(new Guid[1] { pROJ_UID }, xml);
		}
		return resource.ReadResourcesByProjectUidList(new Guid[0], xml);
	}
}
