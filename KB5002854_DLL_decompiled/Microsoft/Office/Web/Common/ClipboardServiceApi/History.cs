using System;
using System.CodeDom.Compiler;
using System.ComponentModel;
using System.Diagnostics;
using System.Runtime.Serialization;

namespace Microsoft.Office.Web.Common.ClipboardServiceApi;

[DataContract(Name = "History", Namespace = "http://schemas.datacontract.org/2004/07/Microsoft.Office.PowerPoint.Clipboard")]
[DebuggerStepThrough]
[GeneratedCode("System.Runtime.Serialization", "4.0.0.0")]
[Serializable]
public class History : IExtensibleDataObject, INotifyPropertyChanged
{
	[NonSerialized]
	private ExtensionDataObject extensionDataField;

	[OptionalField]
	private HistoryItem[] ItemsField;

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
	public HistoryItem[] Items
	{
		get
		{
			return ItemsField;
		}
		set
		{
			if (ItemsField != value)
			{
				ItemsField = value;
				RaisePropertyChanged("Items");
			}
		}
	}

	public event PropertyChangedEventHandler PropertyChanged;

	protected void RaisePropertyChanged(string propertyName)
	{
		this.PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
	}
}
