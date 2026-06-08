using System;
using System.Collections.Generic;
using System.Globalization;
using System.Reflection;
using Microsoft.SharePoint.Administration;

namespace Microsoft.Office.Server.Upgrade;

internal class ProjectSite12Factory
{
	public class MissingPersistedFieldException : Exception
	{
		public MissingPersistedFieldException(string message)
			: base(message)
		{
		}
	}

	private const string PROJECT_SITE_TYPE_FULL_NAME = "Microsoft.Office.Project.Server.Administration.ProjectSite";

	private Dictionary<string, CloneableFieldInfo> _cloneableFields;

	public ProjectSite12Factory()
	{
		_cloneableFields = DetermineCloneableFields(typeof(ProjectSite12));
	}

	private static Dictionary<string, CloneableFieldInfo> DetermineCloneableFields(Type projectSite12Type)
	{
		Dictionary<string, CloneableFieldInfo> dictionary = new Dictionary<string, CloneableFieldInfo>();
		FieldInfo[] fields = projectSite12Type.GetFields(BindingFlags.DeclaredOnly | BindingFlags.Instance | BindingFlags.NonPublic | BindingFlags.GetField);
		FieldInfo[] array = fields;
		foreach (FieldInfo fieldInfo in array)
		{
			object[] customAttributes = fieldInfo.GetCustomAttributes(typeof(CloneAttribute), inherit: false);
			if (customAttributes != null && customAttributes.Length != 0 && customAttributes[0] is CloneAttribute cloneAttribute)
			{
				dictionary.Add(cloneAttribute.MappedFieldName, new CloneableFieldInfo(fieldInfo, cloneAttribute.Behavior));
			}
		}
		return dictionary;
	}

	public bool CloneProjectSiteState(SPAutoSerializingObject source, out ProjectSite12 target)
	{
		target = null;
		if (!IsProjectSiteType(source))
		{
			return false;
		}
		target = CreateProjectSite12(source);
		return true;
	}

	private static bool IsProjectSiteType(SPAutoSerializingObject obj)
	{
		return "Microsoft.Office.Project.Server.Administration.ProjectSite" == ((object)obj).GetType().FullName;
	}

	private ProjectSite12 CreateProjectSite12(SPAutoSerializingObject projectSite)
	{
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		ProjectSite12 projectSite2 = new ProjectSite12();
		projectSite2.ProjectSiteId = ((SPPersistedObject)projectSite).Id;
		Dictionary<string, bool> dictionary = new Dictionary<string, bool>(_cloneableFields.Count);
		foreach (string key in _cloneableFields.Keys)
		{
			dictionary.Add(key, value: false);
		}
		FieldInfo[] fields = ((object)projectSite).GetType().GetFields(BindingFlags.DeclaredOnly | BindingFlags.Instance | BindingFlags.NonPublic | BindingFlags.GetField);
		FieldInfo[] array = fields;
		foreach (FieldInfo fieldInfo in array)
		{
			CloneableFieldInfo value = null;
			if (!_cloneableFields.TryGetValue(fieldInfo.Name, out value))
			{
				continue;
			}
			if (value.CloneBehavior == CloneBehavior.Direct)
			{
				CopyPrimitiveFieldState(projectSite, fieldInfo, projectSite2, value.FieldInfo);
			}
			else
			{
				if (value.CloneBehavior != CloneBehavior.SPDatabase)
				{
					throw new ArgumentException(string.Format(CultureInfo.InvariantCulture, "Unexpected CloneBehavior: {0}.", new object[1] { value.CloneBehavior }));
				}
				CopySpDatabaseFieldState(projectSite, fieldInfo, projectSite2, value.FieldInfo);
			}
			dictionary[fieldInfo.Name] = true;
		}
		foreach (KeyValuePair<string, bool> item in dictionary)
		{
			if (!item.Value)
			{
				throw new MissingPersistedFieldException(string.Format(CultureInfo.InvariantCulture, "Field '{0}' for ProjectSite12 container was not copied.", new object[1] { item.Key }));
			}
		}
		return projectSite2;
	}

	private static void CopyPrimitiveFieldState(SPAutoSerializingObject source, FieldInfo fromField, ProjectSite12 target, FieldInfo toField)
	{
		toField.SetValue(target, fromField.GetValue(source));
	}

	private static void CopySpDatabaseFieldState(SPAutoSerializingObject source, FieldInfo fromField, ProjectSite12 target, FieldInfo toField)
	{
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_000d: Expected O, but got Unknown
		SPDatabase val = (SPDatabase)fromField.GetValue(source);
		toField.SetValue(target, val.DatabaseConnectionString);
	}
}
