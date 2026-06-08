using System;
using System.Collections.Generic;
using System.Globalization;
using Microsoft.SharePoint.Utilities;
using Microsoft.SharePoint.WebControls;

namespace Microsoft.SharePoint.ApplicationPages;

public class ViewTypesPage : LayoutsPageBase
{
	private List<SPDisplayTemplateItemInfo> m_allDisplayTemplates;

	protected List<SPView> GetUncustomizedViews(SPList spList)
	{
		return spList.GetUncustomizedViewsMinimal();
	}

	protected List<SPView> GetUncustomizedViewsWhichAreNotInstantiated(SPList spList)
	{
		//IL_0027: Unknown result type (might be due to invalid IL or missing references)
		//IL_002d: Expected O, but got Unknown
		Dictionary<int, string> dictionary = new Dictionary<int, string>(((SPBaseCollection)spList.Views).Count);
		foreach (SPView item in (SPBaseCollection)spList.Views)
		{
			SPView val = item;
			if (!string.IsNullOrEmpty(val.Title) && !val.EditorModified && !val.PersonalView)
			{
				int key = Convert.ToInt32(val.BaseViewID, CultureInfo.InvariantCulture);
				if (!dictionary.ContainsKey(key))
				{
					dictionary.Add(key, string.Empty);
				}
			}
		}
		List<SPView> uncustomizedViews = GetUncustomizedViews(spList);
		List<SPView> list = new List<SPView>();
		foreach (SPView item2 in uncustomizedViews)
		{
			if (!string.IsNullOrEmpty(item2.Title) && !item2.Hidden && !item2.EditorModified)
			{
				int key2 = Convert.ToInt32(item2.BaseViewID, CultureInfo.InvariantCulture);
				if (!dictionary.ContainsKey(key2))
				{
					list.Add(item2);
				}
			}
		}
		return list;
	}

	protected int GetCSRDisplayTemplatesCount(SPList spList)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000f: Expected I4, but got Unknown
		//IL_000a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0010: Expected O, but got Unknown
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		SPDisplayTemplateType val = (SPDisplayTemplateType)1;
		SPDisplayTemplateControl val2 = (SPDisplayTemplateControl)2;
		SPDisplayTemplateTargetValue val3 = new SPDisplayTemplateTargetValue((int)spList.BaseTemplate);
		try
		{
			m_allDisplayTemplates = SPDisplayTemplateUtils.GetAllDisplayTemplates(spList, val, val2, val3);
			return m_allDisplayTemplates.Count;
		}
		catch (SPException)
		{
			return 0;
		}
	}

	protected string GetDisplayTemplateProperty(int idx, string propName)
	{
		if (m_allDisplayTemplates == null)
		{
			return string.Empty;
		}
		if (idx < 0 || idx >= m_allDisplayTemplates.Count)
		{
			return string.Empty;
		}
		return propName switch
		{
			"Title" => m_allDisplayTemplates[idx].Title, 
			"Description" => m_allDisplayTemplates[idx].Description, 
			"IconUrl" => m_allDisplayTemplates[idx].IconUrl, 
			"FileName" => m_allDisplayTemplates[idx].FileName, 
			"ConfigurationUrl" => m_allDisplayTemplates[idx].ConfigurationUrl, 
			_ => string.Empty, 
		};
	}

	protected override void TryToRedirectMobileAccess()
	{
	}
}
