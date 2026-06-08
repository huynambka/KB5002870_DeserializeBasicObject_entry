using System;
using System.Collections.Generic;
using System.Globalization;
using System.Text.RegularExpressions;
using System.Xml;
using Microsoft.Office.Project.Reporting.ReportingSystemMetadata;
using Microsoft.Office.Project.Server.BusinessLayer.OData.Generated;

namespace Microsoft.Office.Project.Server.BusinessLayer.OData;

internal class CustomFieldData : ICustomFieldData
{
	private string parentEntityName;

	private Dictionary<string, CfInfo> result;

	private IODataContext context;

	private static Regex _invalidOdataCharsRegEx = new Regex("[\\[\\]\\.\\,\\;\\'\\`\\:\\/\\\\\\*\\|\\?\\&\\%\\$\\!\\-\\+\\=\\(\\)\\{\\}\\#\\^\\<\\>\\\"\\~\\@]|(\\s+)");

	public string ParentEntityName => parentEntityName;

	public Dictionary<string, CfInfo> CustomFields => result;

	protected CustomFieldData(string entityType, IODataContext context)
	{
		parentEntityName = entityType;
		this.context = context;
	}

	internal static CustomFieldData GetInstance(string entityType, List<CustomField> cfListForEntity, IODataContext context, Dictionary<Guid, CfInfo> secondaryCustomFieldToPrimaryCache)
	{
		if (string.IsNullOrWhiteSpace(entityType))
		{
			throw new ArgumentException("entityType cannot be null or empty string");
		}
		if (cfListForEntity == null)
		{
			throw new ArgumentNullException("cfListForEntity");
		}
		CustomFieldData customFieldData = new CustomFieldData(entityType, context);
		customFieldData.LoadResolvedCustomfields(cfListForEntity, secondaryCustomFieldToPrimaryCache);
		return customFieldData;
	}

	private void LoadResolvedCustomfields(List<CustomField> customFieldList, Dictionary<Guid, CfInfo> secondaryCustomFieldToPrimaryCache)
	{
		result = new Dictionary<string, CfInfo>(StringComparer.OrdinalIgnoreCase);
		foreach (CustomField customField in customFieldList)
		{
			string text = RemoveIllegalCharacters(customField.CustomFieldName);
			string text2 = text;
			int num = 1;
			while (IsDuplicateName(text2, result, parentEntityName, context))
			{
				text2 = string.Format(CultureInfo.InvariantCulture, "{0}{1}", new object[2] { text, num });
				num++;
			}
			CfInfo instance = CfInfo.GetInstance(customField);
			if (secondaryCustomFieldToPrimaryCache.TryGetValue(customField.m_customFieldTypeGuid, out var value))
			{
				instance.PrimaryCustomField = value;
			}
			result.Add(text2, instance);
		}
	}

	public static string RemoveIllegalCharacters(string cfName)
	{
		string name = _invalidOdataCharsRegEx.Replace(cfName, string.Empty);
		name = XmlConvert.EncodeName(name);
		if (!string.IsNullOrWhiteSpace(name) && !int.TryParse(name, out var _))
		{
			return name;
		}
		return "Field";
	}

	private static bool IsDuplicateName(string cfName, Dictionary<string, CfInfo> result, string parentEntityName, IODataContext context)
	{
		if (IsNameMatchStatic(cfName, GetEntityNameId(parentEntityName), context.LanguageCulture))
		{
			return true;
		}
		return result.ContainsKey(cfName);
	}

	private static string GetEntityNameId(string entityName)
	{
		Dictionary<string, string> dictionary = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase);
		dictionary.Add("Project", "ODATA_RESOURCE_Project");
		dictionary.Add("Task", "ODATA_RESOURCE_Task");
		dictionary.Add("Resource", "ODATA_RESOURCE_Resource");
		dictionary.Add("Assignment", "ODATA_RESOURCE_Assignment");
		Dictionary<string, string> dictionary2 = dictionary;
		if (dictionary2.TryGetValue(entityName, out var value))
		{
			return value;
		}
		return entityName;
	}

	private static bool IsNameMatchStatic(string name, string entityId, CultureInfo ci)
	{
		IOdataResourceManager instance = OdataResourceManager.Instance;
		string resourceIdForString = instance.GetResourceIdForString(name, ci);
		if (!EntityPropertyMapping.mapping.ContainsKey(entityId))
		{
			return false;
		}
		return EntityPropertyMapping.mapping[entityId].Contains(resourceIdForString);
	}
}
