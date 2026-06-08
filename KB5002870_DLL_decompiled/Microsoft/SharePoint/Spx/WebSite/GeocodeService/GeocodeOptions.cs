using System;
using System.CodeDom.Compiler;
using System.ComponentModel;
using System.Diagnostics;
using System.Runtime.Serialization;

namespace Microsoft.SharePoint.Spx.WebSite.GeocodeService;

[DataContract(Name = "GeocodeOptions", Namespace = "http://dev.virtualearth.net/webservices/v1/geocode")]
[DebuggerStepThrough]
[GeneratedCode("System.Runtime.Serialization", "3.0.0.0")]
[Serializable]
public class GeocodeOptions : IExtensibleDataObject, INotifyPropertyChanged
{
	[NonSerialized]
	private ExtensionDataObject extensionDataField;

	[OptionalField]
	private int? CountField;

	[OptionalField]
	private FilterBase[] FiltersField;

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
	public FilterBase[] Filters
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

	public event PropertyChangedEventHandler PropertyChanged;

	protected void RaisePropertyChanged(string propertyName)
	{
		this.PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
	}
}
