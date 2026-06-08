using System;
using System.CodeDom.Compiler;
using System.ComponentModel;
using System.Diagnostics;
using System.Runtime.Serialization;

namespace Microsoft.SharePoint.Spx.WebSite.SearchService;

[DataContract(Name = "SearchResultSet", Namespace = "http://dev.virtualearth.net/webservices/v1/search")]
[DebuggerStepThrough]
[GeneratedCode("System.Runtime.Serialization", "3.0.0.0")]
[Serializable]
public class SearchResultSet : IExtensibleDataObject, INotifyPropertyChanged
{
	[NonSerialized]
	private ExtensionDataObject extensionDataField;

	[OptionalField]
	private SearchRegion[] AlternateSearchRegionsField;

	[OptionalField]
	private AvailableFilter[] AvailableFiltersField;

	[OptionalField]
	private CategoryCount[] CategoryCountsField;

	[OptionalField]
	private int EstimatedMatchesField;

	[OptionalField]
	private string ListingTypeField;

	[OptionalField]
	private Parse ParseField;

	[OptionalField]
	private Category QueryCategoryField;

	[OptionalField]
	private bool QueryCorrectedField;

	[OptionalField]
	private SearchResultBase[] ResultsField;

	[OptionalField]
	private SearchRegion SearchRegionField;

	[Browsable(false)]
	public ExtensionDataObject ExtensionData
	{
		get
		{
			return extensionDataField;
		}
		set
		{
			extensionDataField = value;
		}
	}

	[DataMember]
	public SearchRegion[] AlternateSearchRegions
	{
		get
		{
			return AlternateSearchRegionsField;
		}
		set
		{
			if (!object.ReferenceEquals(AlternateSearchRegionsField, value))
			{
				AlternateSearchRegionsField = value;
				RaisePropertyChanged("AlternateSearchRegions");
			}
		}
	}

	[DataMember]
	public AvailableFilter[] AvailableFilters
	{
		get
		{
			return AvailableFiltersField;
		}
		set
		{
			if (!object.ReferenceEquals(AvailableFiltersField, value))
			{
				AvailableFiltersField = value;
				RaisePropertyChanged("AvailableFilters");
			}
		}
	}

	[DataMember]
	public CategoryCount[] CategoryCounts
	{
		get
		{
			return CategoryCountsField;
		}
		set
		{
			if (!object.ReferenceEquals(CategoryCountsField, value))
			{
				CategoryCountsField = value;
				RaisePropertyChanged("CategoryCounts");
			}
		}
	}

	[DataMember]
	public int EstimatedMatches
	{
		get
		{
			return EstimatedMatchesField;
		}
		set
		{
			if (!EstimatedMatchesField.Equals(value))
			{
				EstimatedMatchesField = value;
				RaisePropertyChanged("EstimatedMatches");
			}
		}
	}

	[DataMember]
	public string ListingType
	{
		get
		{
			return ListingTypeField;
		}
		set
		{
			if (!object.ReferenceEquals(ListingTypeField, value))
			{
				ListingTypeField = value;
				RaisePropertyChanged("ListingType");
			}
		}
	}

	[DataMember]
	public Parse Parse
	{
		get
		{
			return ParseField;
		}
		set
		{
			if (!object.ReferenceEquals(ParseField, value))
			{
				ParseField = value;
				RaisePropertyChanged("Parse");
			}
		}
	}

	[DataMember]
	public Category QueryCategory
	{
		get
		{
			return QueryCategoryField;
		}
		set
		{
			if (!object.ReferenceEquals(QueryCategoryField, value))
			{
				QueryCategoryField = value;
				RaisePropertyChanged("QueryCategory");
			}
		}
	}

	[DataMember]
	public bool QueryCorrected
	{
		get
		{
			return QueryCorrectedField;
		}
		set
		{
			if (!QueryCorrectedField.Equals(value))
			{
				QueryCorrectedField = value;
				RaisePropertyChanged("QueryCorrected");
			}
		}
	}

	[DataMember]
	public SearchResultBase[] Results
	{
		get
		{
			return ResultsField;
		}
		set
		{
			if (!object.ReferenceEquals(ResultsField, value))
			{
				ResultsField = value;
				RaisePropertyChanged("Results");
			}
		}
	}

	[DataMember]
	public SearchRegion SearchRegion
	{
		get
		{
			return SearchRegionField;
		}
		set
		{
			if (!object.ReferenceEquals(SearchRegionField, value))
			{
				SearchRegionField = value;
				RaisePropertyChanged("SearchRegion");
			}
		}
	}

	public event PropertyChangedEventHandler PropertyChanged;

	protected void RaisePropertyChanged(string propertyName)
	{
		this.PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
	}
}
