using System;
using System.Linq;
using System.Reflection;
using Microsoft.Office.Project.Server.Interfaces;

namespace Microsoft.ProjectServer;

public static class Extensions
{
	internal static Change AddFieldChange(this Change change, PropertyInfo field, object value, string revision = "")
	{
		change.AddFieldChange((IIntrinsicFieldChange)(object)new IntrinsicFieldChange
		{
			EntityType = change.EntityType,
			Field = field,
			Id = change.Id,
			ProjectId = change.ProjectId,
			Value = value,
			Revision = revision
		});
		return change;
	}

	internal static Change AddFieldChange(this Change change, Guid fieldId, object value, bool isLocalCustomField = false, string revision = "")
	{
		change.AddFieldChange((ICustomFieldChange)(object)new CustomFieldValueChange
		{
			CustomFieldUid = fieldId,
			EntityType = change.EntityType,
			Id = change.Id,
			ProjectId = change.ProjectId,
			Value = value,
			IsLocalCustomField = isLocalCustomField,
			Revision = revision
		});
		return change;
	}

	internal static PropertyInfo GetPropertyExtended(this Type type, string propertyName)
	{
		if (string.IsNullOrEmpty(propertyName))
		{
			throw new ArgumentNullException("propertyName");
		}
		PropertyInfo propertyInfo = type.GetProperties().Concat(type.GetInterfaces().SelectMany((Type t) => t.GetProperties())).FirstOrDefault((PropertyInfo p) => p.Name == propertyName);
		if (propertyInfo == null)
		{
			throw new ArgumentException("Could not find property", propertyName);
		}
		return propertyInfo;
	}
}
