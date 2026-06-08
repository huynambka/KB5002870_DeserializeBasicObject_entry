using System;
using System.CodeDom.Compiler;
using System.ComponentModel;
using System.Diagnostics;
using System.Runtime.Serialization;

namespace Microsoft.SharePoint.Spx.WebSite.RouteService;

[DataContract(Name = "ItineraryItem", Namespace = "http://dev.virtualearth.net/webservices/v1/route")]
[DebuggerStepThrough]
[GeneratedCode("System.Runtime.Serialization", "3.0.0.0")]
[Serializable]
public class ItineraryItem : IExtensibleDataObject, INotifyPropertyChanged
{
	[NonSerialized]
	private ExtensionDataObject extensionDataField;

	[OptionalField]
	private string CompassDirectionField;

	[OptionalField]
	private ItineraryItemHint[] HintsField;

	[OptionalField]
	private Location LocationField;

	[OptionalField]
	private ManeuverType ManeuverTypeField;

	[OptionalField]
	private RouteSummary SummaryField;

	[OptionalField]
	private string TextField;

	[OptionalField]
	private ItineraryItemWarning[] WarningsField;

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
	public string CompassDirection
	{
		get
		{
			return CompassDirectionField;
		}
		set
		{
			if (!object.ReferenceEquals(CompassDirectionField, value))
			{
				CompassDirectionField = value;
				RaisePropertyChanged("CompassDirection");
			}
		}
	}

	[DataMember]
	public ItineraryItemHint[] Hints
	{
		get
		{
			return HintsField;
		}
		set
		{
			if (!object.ReferenceEquals(HintsField, value))
			{
				HintsField = value;
				RaisePropertyChanged("Hints");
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

	[DataMember]
	public ManeuverType ManeuverType
	{
		get
		{
			return ManeuverTypeField;
		}
		set
		{
			if (!ManeuverTypeField.Equals(value))
			{
				ManeuverTypeField = value;
				RaisePropertyChanged("ManeuverType");
			}
		}
	}

	[DataMember]
	public RouteSummary Summary
	{
		get
		{
			return SummaryField;
		}
		set
		{
			if (!object.ReferenceEquals(SummaryField, value))
			{
				SummaryField = value;
				RaisePropertyChanged("Summary");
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
	public ItineraryItemWarning[] Warnings
	{
		get
		{
			return WarningsField;
		}
		set
		{
			if (!object.ReferenceEquals(WarningsField, value))
			{
				WarningsField = value;
				RaisePropertyChanged("Warnings");
			}
		}
	}

	public event PropertyChangedEventHandler PropertyChanged;

	protected void RaisePropertyChanged(string propertyName)
	{
		this.PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
	}
}
