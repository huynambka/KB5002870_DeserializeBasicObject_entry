using System;
using System.CodeDom.Compiler;
using System.ComponentModel;
using System.Diagnostics;
using System.Runtime.Serialization;

namespace Microsoft.SharePoint.Spx.WebSite.ImageryService;

[DataContract(Name = "Pushpin", Namespace = "http://dev.virtualearth.net/webservices/v1/common")]
[DebuggerStepThrough]
[GeneratedCode("System.Runtime.Serialization", "3.0.0.0")]
[Serializable]
public class Pushpin : IExtensibleDataObject, INotifyPropertyChanged
{
	[NonSerialized]
	private ExtensionDataObject extensionDataField;

	[OptionalField]
	private string IconStyleField;

	[OptionalField]
	private string LabelField;

	[OptionalField]
	private Location LocationField;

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
	public string IconStyle
	{
		get
		{
			return IconStyleField;
		}
		set
		{
			if (!object.ReferenceEquals(IconStyleField, value))
			{
				IconStyleField = value;
				RaisePropertyChanged("IconStyle");
			}
		}
	}

	[DataMember]
	public string Label
	{
		get
		{
			return LabelField;
		}
		set
		{
			if (!object.ReferenceEquals(LabelField, value))
			{
				LabelField = value;
				RaisePropertyChanged("Label");
			}
		}
	}

	[DataMember]
	public Location Location
	{
		get
		{
			return LocationField;
		}
		set
		{
			if (!object.ReferenceEquals(LocationField, value))
			{
				LocationField = value;
				RaisePropertyChanged("Location");
			}
		}
	}

	public event PropertyChangedEventHandler PropertyChanged;

	protected void RaisePropertyChanged(string propertyName)
	{
		this.PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
	}
}
