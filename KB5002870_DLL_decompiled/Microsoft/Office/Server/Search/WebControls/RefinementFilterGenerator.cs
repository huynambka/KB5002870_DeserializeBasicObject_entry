using System;
using System.Collections.Generic;
using System.Globalization;
using System.Security.Permissions;
using System.Web;
using System.Xml;
using Microsoft.SharePoint.Security;

namespace Microsoft.Office.Server.Search.WebControls;

[AspNetHostingPermission(SecurityAction.InheritanceDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public abstract class RefinementFilterGenerator
{
	private int _NumberOfCharsToDisplay = 19;

	private RefinementManager _ParentRefinementManager;

	protected List<FilterCategory> _Categories = new List<FilterCategory>();

	protected bool _IsInitialized;

	public static string FilterType => string.Empty;

	public int NumberOfCharsToDisplay
	{
		get
		{
			return _NumberOfCharsToDisplay;
		}
		set
		{
			_NumberOfCharsToDisplay = ((value >= 0) ? value : 0);
		}
	}

	public RefinementManager ParentRefinementManager
	{
		get
		{
			return _ParentRefinementManager;
		}
		set
		{
			_ParentRefinementManager = value;
		}
	}

	public RefinementFilterGenerator()
	{
	}

	public void SetRelevantFilterCategories(List<FilterCategory> filterCategories, string filterType)
	{
		_IsInitialized = true;
		foreach (FilterCategory filterCategory in filterCategories)
		{
			if (filterCategory.FilterType.Equals(filterType, StringComparison.InvariantCultureIgnoreCase))
			{
				_Categories.Add(filterCategory);
			}
		}
	}

	public virtual Dictionary<string, string> GetCategoryConstraints(string propName)
	{
		return null;
	}

	public abstract List<XmlElement> GetRefinement(Dictionary<string, Dictionary<string, RefinementDataElement>> refinedData, XmlDocument filterXml, int maxFilterCats);

	protected static string TruncatedString(string origStr, int maxCharacters)
	{
		if (string.IsNullOrEmpty(origStr))
		{
			return string.Empty;
		}
		if (origStr.Length <= maxCharacters)
		{
			return origStr;
		}
		int length = ((maxCharacters > 2) ? (maxCharacters - 2) : maxCharacters);
		return string.Format(CultureInfo.InvariantCulture, StringResourceManager.GetString(LocStringId.RefinementPanel_TruncatedFilterValue_StringFormat), new object[1] { origStr.Substring(0, length) });
	}
}
