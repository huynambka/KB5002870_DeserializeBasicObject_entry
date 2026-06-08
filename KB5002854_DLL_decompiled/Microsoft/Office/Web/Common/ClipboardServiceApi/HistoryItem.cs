using System;
using System.CodeDom.Compiler;
using System.ComponentModel;
using System.Diagnostics;
using System.Runtime.Serialization;

namespace Microsoft.Office.Web.Common.ClipboardServiceApi;

[DataContract(Name = "HistoryItem", Namespace = "http://schemas.datacontract.org/2004/07/Microsoft.Office.PowerPoint.Clipboard")]
[DebuggerStepThrough]
[GeneratedCode("System.Runtime.Serialization", "4.0.0.0")]
[Serializable]
public class HistoryItem : IExtensibleDataObject, INotifyPropertyChanged
{
	[NonSerialized]
	private ExtensionDataObject extensionDataField;

	[OptionalField]
	private string ContentTypeField;

	[OptionalField]
	private string IdField;

	[OptionalField]
	private string ImageUrlField;

	[OptionalField]
	private string TimeField;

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
	public string ContentType
	{
		get
		{
			return ContentTypeField;
		}
		set
		{
			if ((object)ContentTypeField != value)
			{
				ContentTypeField = value;
				RaisePropertyChanged("ContentType");
			}
		}
	}

	[DataMember]
	public string Id
	{
		get
		{
			return IdField;
		}
		set
		{
			if ((object)IdField != value)
			{
				IdField = value;
				RaisePropertyChanged("Id");
			}
		}
	}

	[DataMember]
	public string ImageUrl
	{
		get
		{
			return ImageUrlField;
		}
		set
		{
			if ((object)ImageUrlField != value)
			{
				ImageUrlField = value;
				RaisePropertyChanged("ImageUrl");
			}
		}
	}

	[DataMember]
	public string Time
	{
		get
		{
			return TimeField;
		}
		set
		{
			if ((object)TimeField != value)
			{
				TimeField = value;
				RaisePropertyChanged("Time");
			}
		}
	}

	public event PropertyChangedEventHandler PropertyChanged;

	protected void RaisePropertyChanged(string propertyName)
	{
		this.PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
	}
}
