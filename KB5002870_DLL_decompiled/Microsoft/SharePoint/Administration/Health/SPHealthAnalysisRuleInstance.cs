using System;
using System.Collections.Generic;
using System.Security.Permissions;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.Administration.Health;

[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public class SPHealthAnalysisRuleInstance
{
	private const string HealthRuleCheckEnabledFieldName = "HealthRuleCheckEnabled";

	private const string HealthRuleTypeFieldName = "HealthRuleType";

	private const string HealthRuleCategoryFieldName = "HealthReportCategory";

	private const string HealthRuleTitleFieldName = "Title";

	private SPListItem ruleListItem;

	private bool isEnabled;

	public Guid ID => ruleListItem.UniqueId;

	public string Name => GetFriendlyName(ruleListItem["HealthRuleType"].ToString());

	public bool Enabled
	{
		get
		{
			return isEnabled;
		}
		set
		{
			isEnabled = value;
		}
	}

	public string Category => ruleListItem["HealthReportCategory"].ToString();

	public string Summary => ruleListItem["Title"].ToString();

	internal SPHealthAnalysisRuleInstance()
	{
	}

	public static List<SPHealthAnalysisRuleInstance> Lookup(string name)
	{
		List<SPHealthAnalysisRuleInstance> list = new List<SPHealthAnalysisRuleInstance>();
		foreach (SPListItem item in SPHealthRulesList.Local.Items)
		{
			Type type = Type.GetType(item["HealthRuleType"].ToString());
			if (type.Name.Equals(name))
			{
				list.Add(GetInstanceByListItem(item));
			}
		}
		return list;
	}

	public static SPHealthAnalysisRuleInstance Lookup(Guid id)
	{
		SPListItem sPListItem = null;
		try
		{
			sPListItem = SPHealthRulesList.Local.GetItemByUniqueId(id);
		}
		catch (ArgumentException)
		{
			return null;
		}
		return GetInstanceByListItem(sPListItem);
	}

	public void Update()
	{
		ruleListItem["HealthRuleCheckEnabled"] = Enabled;
		ruleListItem.Update();
	}

	internal static SPHealthAnalysisRuleInstance GetInstanceByListItem(SPListItem rule)
	{
		SPHealthAnalysisRuleInstance sPHealthAnalysisRuleInstance = new SPHealthAnalysisRuleInstance();
		sPHealthAnalysisRuleInstance.ruleListItem = rule;
		sPHealthAnalysisRuleInstance.isEnabled = bool.Parse(rule["HealthRuleCheckEnabled"].ToString());
		return sPHealthAnalysisRuleInstance;
	}

	private static string GetFriendlyName(string ruleAssemblyQualifiedName)
	{
		return Type.GetType(ruleAssemblyQualifiedName).Name;
	}
}
