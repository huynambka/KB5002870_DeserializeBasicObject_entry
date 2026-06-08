using System;
using System.CodeDom.Compiler;
using System.ComponentModel;
using System.Diagnostics;
using System.Runtime.Serialization;

namespace Microsoft.SharePoint.Spx.WebSite.ImageryService;

[DataContract(Name = "RangeOfdateTime", Namespace = "http://dev.virtualearth.net/webservices/v1/common")]
[DebuggerStepThrough]
[GeneratedCode("System.Runtime.Serialization", "3.0.0.0")]
[Serializable]
public class RangeOfdateTime : IExtensibleDataObject, INotifyPropertyChanged
{
	[NonSerialized]
	private ExtensionDataObject extensionDataField;

	[OptionalField]
	private DateTime FromField;

	[OptionalField]
	private DateTime ToField;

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
	public DateTime From
	{
		get
		{
			return FromField;
		}
		set
		{
			if (!FromField.Equals(value))
			{
				FromField = value;
				RaisePropertyChanged("From");
			}
		}
	}

	[DataMember]
	public DateTime To
	{
		get
		{
			return ToField;
		}
		set
		{
			if (!ToField.Equals(value))
			{
				ToField = value;
				RaisePropertyChanged("To");
			}
		}
	}

	public event PropertyChangedEventHandler PropertyChanged;

	protected void RaisePropertyChanged(string propertyName)
	{
		this.PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
	}
}
