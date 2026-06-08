using System;
using System.CodeDom.Compiler;
using System.ComponentModel;
using System.Diagnostics;
using System.Runtime.Serialization;

namespace Microsoft.Office.Web.Common.ClipboardServiceApi;

[DataContract(Name = "Message", Namespace = "http://schemas.datacontract.org/2004/07/Microsoft.Office.PowerPoint.Clipboard")]
[DebuggerStepThrough]
[GeneratedCode("System.Runtime.Serialization", "4.0.0.0")]
[Serializable]
public class Message : IExtensibleDataObject, INotifyPropertyChanged
{
	[NonSerialized]
	private ExtensionDataObject extensionDataField;

	[OptionalField]
	private string ContentTypeField;

	[OptionalField]
	private byte[] DataField;

	[OptionalField]
	private string IdField;

	[OptionalField]
	private string UserTokenField;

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
	public byte[] Data
	{
		get
		{
			return DataField;
		}
		set
		{
			if (DataField != value)
			{
				DataField = value;
				RaisePropertyChanged("Data");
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
	public string UserToken
	{
		get
		{
			return UserTokenField;
		}
		set
		{
			if ((object)UserTokenField != value)
			{
				UserTokenField = value;
				RaisePropertyChanged("UserToken");
			}
		}
	}

	public event PropertyChangedEventHandler PropertyChanged;

	protected void RaisePropertyChanged(string propertyName)
	{
		this.PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
	}
}
