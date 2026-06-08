using System;
using System.CodeDom.Compiler;
using System.Collections.Generic;
using System.ComponentModel;
using System.Diagnostics;
using System.Runtime.Serialization;

namespace Microsoft.SharePoint.Spx.WebSite.SearchService;

[DataContract(Name = "CategoryCount", Namespace = "http://dev.virtualearth.net/webservices/v1/search")]
[DebuggerStepThrough]
[GeneratedCode("System.Runtime.Serialization", "3.0.0.0")]
[Serializable]
public class CategoryCount : IExtensibleDataObject, INotifyPropertyChanged
{
	[NonSerialized]
	private ExtensionDataObject extensionDataField;

	[OptionalField]
	private Category CategoryField;

	[OptionalField]
	private int CountField;

	[OptionalField]
	private Dictionary<Neighborhood, int> CountByNeighborhoodField;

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
	public Category Category
	{
		get
		{
			return CategoryField;
		}
		set
		{
			if (!object.ReferenceEquals(CategoryField, value))
			{
				CategoryField = value;
				RaisePropertyChanged("Category");
			}
		}
	}

	[DataMember]
	public int Count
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
	public Dictionary<Neighborhood, int> CountByNeighborhood
	{
		get
		{
			return CountByNeighborhoodField;
		}
		set
		{
			if (!object.ReferenceEquals(CountByNeighborhoodField, value))
			{
				CountByNeighborhoodField = value;
				RaisePropertyChanged("CountByNeighborhood");
			}
		}
	}

	public event PropertyChangedEventHandler PropertyChanged;

	protected void RaisePropertyChanged(string propertyName)
	{
		this.PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
	}
}
