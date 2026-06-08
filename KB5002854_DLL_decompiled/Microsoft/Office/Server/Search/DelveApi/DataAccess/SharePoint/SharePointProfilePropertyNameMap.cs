using System.Collections.Generic;
using System.Linq;

namespace Microsoft.Office.Server.Search.DelveApi.DataAccess.SharePoint;

internal sealed class SharePointProfilePropertyNameMap
{
	private static Dictionary<string, string> propertyNameMap;

	private static Dictionary<string, string> PropertyNameMap
	{
		get
		{
			if (propertyNameMap != null)
			{
				return propertyNameMap;
			}
			propertyNameMap = new Dictionary<string, string>();
			propertyNameMap["aboutMe"] = "AboutMe";
			propertyNameMap["skills"] = "SPS-Skills";
			propertyNameMap["pastProjects"] = "SPS-PastProjects";
			propertyNameMap["schools"] = "SPS-School";
			propertyNameMap["interest"] = "SPS-Interests";
			propertyNameMap["birthDate"] = "SPS-Birthday";
			propertyNameMap["jobTitle"] = "Title";
			propertyNameMap["department"] = "Department";
			propertyNameMap["officeLocation"] = "Office";
			propertyNameMap["sipAddress"] = "SPS-SipAddress";
			propertyNameMap["workPhone"] = "WorkPhone";
			propertyNameMap["mobilePhone"] = "CellPhone";
			propertyNameMap["homePhone"] = "HomePhone";
			propertyNameMap["responsibilities"] = "SPS-Responsibility";
			propertyNameMap["assistant"] = "Assistant";
			propertyNameMap["fax"] = "Fax";
			propertyNameMap["fullName"] = "PreferredName";
			return propertyNameMap;
		}
	}

	public static string MapToSPoPropertyName(string propertyName)
	{
		if (PropertyNameMap.ContainsKey(propertyName))
		{
			return PropertyNameMap[propertyName];
		}
		return propertyName;
	}

	public static string MapToPropertyName(string propertyName)
	{
		if (PropertyNameMap.ContainsValue(propertyName))
		{
			return PropertyNameMap.First((KeyValuePair<string, string> x) => x.Value == propertyName).Key;
		}
		return propertyName;
	}
}
