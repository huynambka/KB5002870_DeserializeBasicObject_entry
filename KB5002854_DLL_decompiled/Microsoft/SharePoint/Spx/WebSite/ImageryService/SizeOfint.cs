using System;
using System.CodeDom.Compiler;
using System.ComponentModel;
using System.Diagnostics;
using System.Runtime.Serialization;

namespace Microsoft.SharePoint.Spx.WebSite.ImageryService;

[DataContract(Name = "SizeOfint", Namespace = "http://dev.virtualearth.net/webservices/v1/common")]
[DebuggerStepThrough]
[GeneratedCode("System.Runtime.Serialization", "3.0.0.0")]
[Serializable]
public class SizeOfint : IExtensibleDataObject, INotifyPropertyChanged
{
	[NonSerialized]
	private ExtensionDataObject extensionDataField;

	[OptionalField]
	private int HeightField;

	[OptionalField]
	private int WidthField;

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
	public int Height
	{
		get
		{
			return HeightField;
		}
		set
		{
			if (!HeightField.Equals(value))
			{
				HeightField = value;
				RaisePropertyChanged("Height");
			}
		}
	}

	[DataMember]
	public int Width
	{
		get
		{
			return WidthField;
		}
		set
		{
			if (!WidthField.Equals(value))
			{
				WidthField = value;
				RaisePropertyChanged("Width");
			}
		}
	}

	public event PropertyChangedEventHandler PropertyChanged;

	protected void RaisePropertyChanged(string propertyName)
	{
		this.PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
	}
}
