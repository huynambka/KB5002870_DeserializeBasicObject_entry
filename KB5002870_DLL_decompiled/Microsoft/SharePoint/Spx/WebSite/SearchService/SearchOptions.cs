using System;
using System.CodeDom.Compiler;
using System.ComponentModel;
using System.Diagnostics;
using System.Runtime.Serialization;

namespace Microsoft.SharePoint.Spx.WebSite.SearchService;

[DataContract(Name = "SearchOptions", Namespace = "http://dev.virtualearth.net/webservices/v1/search")]
[DebuggerStepThrough]
[GeneratedCode("System.Runtime.Serialization", "3.0.0.0")]
[Serializable]
public class SearchOptions : IExtensibleDataObject, INotifyPropertyChanged
{
	[NonSerialized]
	private ExtensionDataObject extensionDataField;

	[OptionalField]
	private bool? AutocorrectQueryField;

	[OptionalField]
	private int? CountField;

	[OptionalField]
	private FilterExpressionBase FiltersField;

	[OptionalField]
	private ListingType ListingTypeField;

	[OptionalField]
	private bool ParseOnlyField;

	[OptionalField]
	private double? RadiusField;

	[OptionalField]
	private SortOrder SortOrderField;

	[OptionalField]
	private int StartingIndexField;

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
	public bool? AutocorrectQuery
	{
		get
		{
			return AutocorrectQueryField;
		}
		set
		{
			if (!AutocorrectQueryField.Equals(value))
			{
				AutocorrectQueryField = value;
				RaisePropertyChanged("AutocorrectQuery");
			}
		}
	}

	[DataMember]
	public int? Count
	{
		get
		{
			return CountField;
		}
		set
		{
			if (!CountField.Equals(value))
			{
				CountField = value;
				RaisePropertyChanged("Count");
			}
		}
	}

	[DataMember]
	public FilterExpressionBase Filters
	{
		get
		{
			return FiltersField;
		}
		set
		{
			if (!object.ReferenceEquals(FiltersField, value))
			{
				FiltersField = value;
				RaisePropertyChanged("Filters");
			}
		}
	}

	[DataMember]
	public ListingType ListingType
	{
		get
		{
			return ListingTypeField;
		}
		set
		{
			if (!ListingTypeField.Equals(value))
			{
				ListingTypeField = value;
				RaisePropertyChanged("ListingType");
			}
		}
	}

	[DataMember]
	public bool ParseOnly
	{
		get
		{
			return ParseOnlyField;
		}
		set
		{
			if (!ParseOnlyField.Equals(value))
			{
				ParseOnlyField = value;
				RaisePropertyChanged("ParseOnly");
			}
		}
	}

	[DataMember]
	public double? Radius
	{
		get
		{
			return RadiusField;
		}
		set
		{
			if (!RadiusField.Equals(value))
			{
				RadiusField = value;
				RaisePropertyChanged("Radius");
			}
		}
	}

	[DataMember]
	public SortOrder SortOrder
	{
		get
		{
			return SortOrderField;
		}
		set
		{
			if (!SortOrderField.Equals(value))
			{
				SortOrderField = value;
				RaisePropertyChanged("SortOrder");
			}
		}
	}

	[DataMember]
	public int StartingIndex
	{
		get
		{
			return StartingIndexField;
		}
		set
		{
			if (!StartingIndexField.Equals(value))
			{
				StartingIndexField = value;
				RaisePropertyChanged("StartingIndex");
			}
		}
	}

	public event PropertyChangedEventHandler PropertyChanged;

	protected void RaisePropertyChanged(string propertyName)
	{
		this.PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
	}
}
