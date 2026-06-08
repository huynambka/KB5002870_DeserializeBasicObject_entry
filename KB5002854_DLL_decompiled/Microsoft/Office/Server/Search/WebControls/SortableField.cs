using System.Web.UI.WebControls;
using System.Xml.Serialization;
using Microsoft.Office.Server.Search.Query;
using Microsoft.SharePoint.Search.Extended.Administration.Schema;

namespace Microsoft.Office.Server.Search.WebControls;

public class SortableField
{
	private const string ASCENDING_VALUE = "asc";

	private const string DESCENDING_VALUE = "dec";

	public const string FASTSEARCH_SORTING_ASCENDING_PREFIX = "+";

	public const string FASTSEARCH_SORTING_DESCENDING_PREFIX = "-";

	private string fieldId;

	private bool doDisplay;

	private bool isDefault;

	private string fqlFormula;

	private string displayText;

	private bool supportsSortDirection;

	private Microsoft.Office.Server.Search.Query.SortDirection defaultSortDirection;

	private bool isSS14RankProfile;

	private ManagedType managedType = (ManagedType)1;

	[XmlElement("FieldID")]
	public string FieldID
	{
		get
		{
			if (fieldId != null)
			{
				return fieldId.ToLowerInvariant();
			}
			return fieldId;
		}
		set
		{
			fieldId = value;
		}
	}

	[XmlElement("Display")]
	public bool Display
	{
		get
		{
			return doDisplay;
		}
		set
		{
			doDisplay = value;
		}
	}

	[XmlElement("FQLFormula")]
	public string FQLFormula
	{
		get
		{
			return fqlFormula;
		}
		set
		{
			fqlFormula = value;
		}
	}

	[XmlElement("DisplayText")]
	public string DisplayText
	{
		get
		{
			return displayText;
		}
		set
		{
			displayText = value;
		}
	}

	[XmlAttribute(AttributeName = "SupportsSortDirection")]
	public bool SupportsSortDirection
	{
		get
		{
			return supportsSortDirection;
		}
		set
		{
			supportsSortDirection = value;
		}
	}

	[XmlAttribute(AttributeName = "DefaultSortDirection")]
	public Microsoft.Office.Server.Search.Query.SortDirection DefaultSortDirection
	{
		get
		{
			return defaultSortDirection;
		}
		set
		{
			defaultSortDirection = value;
		}
	}

	[XmlAttribute(AttributeName = "IsSS14RankProfile")]
	public bool IsSS14RankProfile
	{
		get
		{
			return isSS14RankProfile;
		}
		set
		{
			isSS14RankProfile = value;
		}
	}

	[XmlAttribute(AttributeName = "IsDefault")]
	public bool IsDefault
	{
		get
		{
			return isDefault;
		}
		set
		{
			isDefault = value;
		}
	}

	[XmlAttribute(AttributeName = "Type")]
	public ManagedType Type
	{
		get
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			return managedType;
		}
		set
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			//IL_0002: Unknown result type (might be due to invalid IL or missing references)
			managedType = value;
		}
	}

	internal string GetLocalizedDisplayAscDesc(bool ascending)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Invalid comparison between Unknown and I4
		if ((int)Type == 6)
		{
			if (ascending)
			{
				return string.Format(StringResourceManager.GetString(LocStringId.SearchResultsSortingNewestFirstLabel), DisplayText);
			}
			return string.Format(StringResourceManager.GetString(LocStringId.SearchResultsSortingOldestFirstLabel), DisplayText);
		}
		if (ascending)
		{
			return string.Format(StringResourceManager.GetString(LocStringId.SearchResultsSortingAscendingLabel), DisplayText);
		}
		return string.Format(StringResourceManager.GetString(LocStringId.SearchResultsSortingDescendingLabel), DisplayText);
	}

	internal ListItem[] GetLocalizedSortDirectionDropDownItems()
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Invalid comparison between Unknown and I4
		if ((int)Type == 6)
		{
			return GetNewesOldestSortDirectionDropDownItems();
		}
		return GetAscDescSortDirectionDropDownItems();
	}

	private ListItem[] GetAscDescSortDirectionDropDownItems()
	{
		return new ListItem[2]
		{
			new ListItem(StringResourceManager.GetString(LocStringId.SearchResultsSortingAscending), "asc"),
			new ListItem(StringResourceManager.GetString(LocStringId.SearchResultsSortingDescending), "dec")
		};
	}

	private ListItem[] GetNewesOldestSortDirectionDropDownItems()
	{
		return new ListItem[2]
		{
			new ListItem(StringResourceManager.GetString(LocStringId.SearchResultsSortingNewestFirst), "dec"),
			new ListItem(StringResourceManager.GetString(LocStringId.SearchResultsSortingOldestFirst), "asc")
		};
	}

	public override string ToString()
	{
		//IL_00a5: Unknown result type (might be due to invalid IL or missing references)
		return string.Concat(" \nfieldId: ", fieldId, " \n\tdisplayText: ", displayText, " \n\tdoDisplay: ", doDisplay, " \n\tfqlformula: ", fqlFormula, " \n\tsupportsSortDirection: ", supportsSortDirection, " \n\tdefaultSortDirection: ", defaultSortDirection, " \n\tisSS14RankProfile: ", isSS14RankProfile, " \n\ttype: ", managedType, " \n\tisDefault: ", isDefault);
	}

	public string GetFSSortProperty(bool ascending)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Invalid comparison between Unknown and I4
		if ((int)Type == 6)
		{
			return (ascending ? "-" : "+") + FieldID;
		}
		return (ascending ? "+" : "-") + FieldID;
	}

	public bool IsAscendingSort(bool ascendingSort)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Invalid comparison between Unknown and I4
		if ((int)Type == 6)
		{
			return !ascendingSort;
		}
		return ascendingSort;
	}
}
