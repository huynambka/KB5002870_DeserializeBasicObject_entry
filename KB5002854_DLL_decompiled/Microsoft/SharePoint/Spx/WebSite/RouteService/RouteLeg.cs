using System;
using System.CodeDom.Compiler;
using System.ComponentModel;
using System.Diagnostics;
using System.Runtime.Serialization;

namespace Microsoft.SharePoint.Spx.WebSite.RouteService;

[DataContract(Name = "RouteLeg", Namespace = "http://dev.virtualearth.net/webservices/v1/route")]
[DebuggerStepThrough]
[GeneratedCode("System.Runtime.Serialization", "3.0.0.0")]
[Serializable]
public class RouteLeg : IExtensibleDataObject, INotifyPropertyChanged
{
	[NonSerialized]
	private ExtensionDataObject extensionDataField;

	[OptionalField]
	private Location ActualEndField;

	[OptionalField]
	private Location ActualStartField;

	[OptionalField]
	private ItineraryItem[] ItineraryField;

	[OptionalField]
	private RouteSummary SummaryField;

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
	public Location ActualEnd
	{
		get
		{
			return ActualEndField;
		}
		set
		{
			if (!object.ReferenceEquals(ActualEndField, value))
			{
				ActualEndField = value;
				RaisePropertyChanged("ActualEnd");
			}
		}
	}

	[DataMember]
	public Location ActualStart
	{
		get
		{
			return ActualStartField;
		}
		set
		{
			if (!object.ReferenceEquals(ActualStartField, value))
			{
				ActualStartField = value;
				RaisePropertyChanged("ActualStart");
			}
		}
	}

	[DataMember]
	public ItineraryItem[] Itinerary
	{
		get
		{
			return ItineraryField;
		}
		set
		{
			if (!object.ReferenceEquals(ItineraryField, value))
			{
				ItineraryField = value;
				RaisePropertyChanged("Itinerary");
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

	public event PropertyChangedEventHandler PropertyChanged;

	protected void RaisePropertyChanged(string propertyName)
	{
		this.PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
	}
}
