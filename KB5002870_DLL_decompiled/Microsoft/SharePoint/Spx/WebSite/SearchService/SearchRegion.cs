using System;
using System.CodeDom.Compiler;
using System.ComponentModel;
using System.Diagnostics;
using System.Runtime.Serialization;

namespace Microsoft.SharePoint.Spx.WebSite.SearchService;

[DataContract(Name = "SearchRegion", Namespace = "http://dev.virtualearth.net/webservices/v1/search")]
[DebuggerStepThrough]
[GeneratedCode("System.Runtime.Serialization", "3.0.0.0")]
[Serializable]
public class SearchRegion : IExtensibleDataObject, INotifyPropertyChanged
{
	[NonSerialized]
	private ExtensionDataObject extensionDataField;

	[OptionalField]
	private ShapeBase BoundingAreaField;

	[OptionalField]
	private GeocodeResult GeocodeLocationField;

	[OptionalField]
	private string SourceField;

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
	public ShapeBase BoundingArea
	{
		get
		{
			return BoundingAreaField;
		}
		set
		{
			if (!object.ReferenceEquals(BoundingAreaField, value))
			{
				BoundingAreaField = value;
				RaisePropertyChanged("BoundingArea");
			}
		}
	}

	[DataMember]
	public GeocodeResult GeocodeLocation
	{
		get
		{
			return GeocodeLocationField;
		}
		set
		{
			if (!object.ReferenceEquals(GeocodeLocationField, value))
			{
				GeocodeLocationField = value;
				RaisePropertyChanged("GeocodeLocation");
			}
		}
	}

	[DataMember]
	public string Source
	{
		get
		{
			return SourceField;
		}
		set
		{
			if (!object.ReferenceEquals(SourceField, value))
			{
				SourceField = value;
				RaisePropertyChanged("Source");
			}
		}
	}

	public event PropertyChangedEventHandler PropertyChanged;

	protected void RaisePropertyChanged(string propertyName)
	{
		this.PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
	}
}
