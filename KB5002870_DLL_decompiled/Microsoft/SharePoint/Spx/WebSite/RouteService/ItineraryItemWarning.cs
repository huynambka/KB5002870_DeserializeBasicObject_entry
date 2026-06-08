using System;
using System.CodeDom.Compiler;
using System.ComponentModel;
using System.Diagnostics;
using System.Runtime.Serialization;

namespace Microsoft.SharePoint.Spx.WebSite.RouteService;

[DataContract(Name = "ItineraryItemWarning", Namespace = "http://dev.virtualearth.net/webservices/v1/route")]
[DebuggerStepThrough]
[GeneratedCode("System.Runtime.Serialization", "3.0.0.0")]
[Serializable]
public class ItineraryItemWarning : IExtensibleDataObject, INotifyPropertyChanged
{
	[NonSerialized]
	private ExtensionDataObject extensionDataField;

	[OptionalField]
	private ItineraryWarningSeverity SeverityField;

	[OptionalField]
	private string TextField;

	[OptionalField]
	private ItineraryWarningType WarningTypeField;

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
	public ItineraryWarningSeverity Severity
	{
		get
		{
			return SeverityField;
		}
		set
		{
			if (!SeverityField.Equals(value))
			{
				SeverityField = value;
				RaisePropertyChanged("Severity");
			}
		}
	}

	[DataMember]
	public string Text
	{
		get
		{
			return TextField;
		}
		set
		{
			if (!object.ReferenceEquals(TextField, value))
			{
				TextField = value;
				RaisePropertyChanged("Text");
			}
		}
	}

	[DataMember]
	public ItineraryWarningType WarningType
	{
		get
		{
			return WarningTypeField;
		}
		set
		{
			if (!WarningTypeField.Equals(value))
			{
				WarningTypeField = value;
				RaisePropertyChanged("WarningType");
			}
		}
	}

	public event PropertyChangedEventHandler PropertyChanged;

	protected void RaisePropertyChanged(string propertyName)
	{
		this.PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
	}
}
