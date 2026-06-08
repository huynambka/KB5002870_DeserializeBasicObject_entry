using System;
using System.Globalization;
using System.Xml;

namespace Microsoft.Office.Server.Search.WebControls;

public class FilterCategory
{
	public const string SortBy_Frequency = "Frequency";

	public const string SortBy_StringValue = "Name";

	public const string SortBy_NumericValue = "NumericValue";

	public const string SortBy_Custom = "Custom";

	public const string SortDirection_Ascending = "Ascending";

	public const string SortDirection_Descending = "Descending";

	private string _Title;

	private string _Description;

	private string _MappedProperty;

	private int _NumberOfFiltersToDisplay = 4;

	private int _MaxNumberOfFilters;

	private string _SortBy = "Frequency";

	private string _SortByForMoreFilters = string.Empty;

	private string _SortDirection = "Descending";

	private string _SortDirectionForMoreFilters = string.Empty;

	private string _FilterType;

	private int _MetadataThreshold = 5;

	private string _ShowMoreLink = "False";

	private string _FreeFormFilterHint = string.Empty;

	private string _MoreLinkText = StringResourceManager.GetString(LocStringId.RefinementPanel_DefaultMoreLinkLable_Text);

	private string _LessLinkText = StringResourceManager.GetString(LocStringId.RefinementPanel_DefaultMoreLinkLable_Text);

	private string _ShowCounts = string.Empty;

	private string _CustomFiltersValueType;

	private string _ShowAllInMore = "False";

	private XmlElement _CustomFiltersConfiguration;

	public string Id => (FilterType + "__" + Title.GetHashCode().ToString(CultureInfo.InvariantCulture)).Replace('.', '_').Replace(' ', '_');

	public string Title
	{
		get
		{
			return _Title;
		}
		set
		{
			_Title = value;
		}
	}

	public string Description
	{
		get
		{
			return _Description;
		}
		set
		{
			_Description = value;
		}
	}

	public string MappedProperty
	{
		get
		{
			return _MappedProperty;
		}
		set
		{
			_MappedProperty = value;
		}
	}

	public int NumberOfFiltersToDisplay
	{
		get
		{
			return _NumberOfFiltersToDisplay;
		}
		set
		{
			_NumberOfFiltersToDisplay = value;
		}
	}

	public int MaxNumberOfFilters
	{
		get
		{
			return _MaxNumberOfFilters;
		}
		set
		{
			if (value < 0 || value > 250)
			{
				throw new ArgumentException("Max number of filters has to be between 0 and 250");
			}
			_MaxNumberOfFilters = value;
		}
	}

	public string SortBy
	{
		get
		{
			return _SortBy;
		}
		set
		{
			if (!string.IsNullOrEmpty(value) && !"Frequency".Equals(value) && !"NumericValue".Equals(value) && !"Name".Equals(value) && !"Custom".Equals(value))
			{
				throw new ArgumentException(string.Format(CultureInfo.InvariantCulture, StringResourceManager.GetString(LocStringId.Refinement_Invalid_Config), new object[1] { "SortBy" }));
			}
			_SortBy = (string.IsNullOrEmpty(value) ? "Frequency" : value);
		}
	}

	public string SortByForMoreFilters
	{
		get
		{
			return _SortByForMoreFilters;
		}
		set
		{
			if (!string.IsNullOrEmpty(value) && !"Frequency".Equals(value) && !"NumericValue".Equals(value) && !"Name".Equals(value) && !"Custom".Equals(value))
			{
				throw new ArgumentException(string.Format(CultureInfo.InvariantCulture, StringResourceManager.GetString(LocStringId.Refinement_Invalid_Config), new object[1] { "SortByForMoreFilters" }));
			}
			_SortByForMoreFilters = (string.IsNullOrEmpty(value) ? string.Empty : value);
		}
	}

	public string SortDirection
	{
		get
		{
			return _SortDirection;
		}
		set
		{
			if (!string.IsNullOrEmpty(value) && !"Ascending".Equals(value) && !"Descending".Equals(value))
			{
				throw new ArgumentException(string.Format(CultureInfo.InvariantCulture, StringResourceManager.GetString(LocStringId.Refinement_Invalid_Config), new object[1] { "SortDirection" }));
			}
			_SortDirection = (string.IsNullOrEmpty(value) ? "Descending" : value);
		}
	}

	public string SortDirectionForMoreFilters
	{
		get
		{
			return _SortDirectionForMoreFilters;
		}
		set
		{
			if (!string.IsNullOrEmpty(value) && !"Ascending".Equals(value) && !"Descending".Equals(value))
			{
				throw new ArgumentException(string.Format(CultureInfo.InvariantCulture, StringResourceManager.GetString(LocStringId.Refinement_Invalid_Config), new object[1] { "SortDirectionForMoreFilters" }));
			}
			_SortDirectionForMoreFilters = (string.IsNullOrEmpty(value) ? string.Empty : value);
		}
	}

	public string FilterType
	{
		get
		{
			return _FilterType;
		}
		set
		{
			_FilterType = value;
		}
	}

	public int MetadataThreshold
	{
		get
		{
			return _MetadataThreshold;
		}
		set
		{
			_MetadataThreshold = value;
		}
	}

	public string ShowMoreLink
	{
		get
		{
			return _ShowMoreLink;
		}
		set
		{
			_ShowMoreLink = value;
		}
	}

	public string FreeFormFilterHint
	{
		get
		{
			return _FreeFormFilterHint;
		}
		set
		{
			_FreeFormFilterHint = value;
		}
	}

	public string MoreLinkText
	{
		get
		{
			return _MoreLinkText;
		}
		set
		{
			_MoreLinkText = value;
		}
	}

	public string LessLinkText
	{
		get
		{
			return _LessLinkText;
		}
		set
		{
			_LessLinkText = value;
		}
	}

	public string ShowCounts
	{
		get
		{
			return _ShowCounts;
		}
		set
		{
			_ShowCounts = value;
		}
	}

	public string CustomFiltersValueType
	{
		get
		{
			return _CustomFiltersValueType;
		}
		set
		{
			_CustomFiltersValueType = value;
		}
	}

	public string ShowAllInMore
	{
		get
		{
			return _ShowAllInMore;
		}
		set
		{
			_ShowAllInMore = value;
		}
	}

	public XmlElement CustomFiltersConfiguration
	{
		get
		{
			return _CustomFiltersConfiguration;
		}
		set
		{
			_CustomFiltersConfiguration = value;
		}
	}
}
