using System;
using System.CodeDom.Compiler;
using System.ComponentModel;
using System.Diagnostics;
using System.Runtime.Serialization;

namespace Microsoft.SharePoint.Spx.WebSite.RouteService;

[DataContract(Name = "RouteSummary", Namespace = "http://dev.virtualearth.net/webservices/v1/route")]
[DebuggerStepThrough]
[GeneratedCode("System.Runtime.Serialization", "3.0.0.0")]
[Serializable]
public class RouteSummary : IExtensibleDataObject, INotifyPropertyChanged
{
	[NonSerialized]
	private ExtensionDataObject extensionDataField;

	[OptionalField]
	private Rectangle BoundingRectangleField;

	[OptionalField]
	private double DistanceField;

	[OptionalField]
	private long TimeInSecondsField;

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
	public Rectangle BoundingRectangle
	{
		get
		{
			return BoundingRectangleField;
		}
		set
		{
			if (!object.ReferenceEquals(BoundingRectangleField, value))
			{
				BoundingRectangleField = value;
				RaisePropertyChanged("BoundingRectangle");
			}
		}
	}

	[DataMember]
	public double Distance
	{
		get
		{
			return DistanceField;
		}
		set
		{
			if (!DistanceField.Equals(value))
			{
				DistanceField = value;
				RaisePropertyChanged("Distance");
			}
		}
	}

	[DataMember]
	public long TimeInSeconds
	{
		get
		{
			return TimeInSecondsField;
		}
		set
		{
			if (!TimeInSecondsField.Equals(value))
			{
				TimeInSecondsField = value;
				RaisePropertyChanged("TimeInSeconds");
			}
		}
	}

	public event PropertyChangedEventHandler PropertyChanged;

	protected void RaisePropertyChanged(string propertyName)
	{
		this.PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
	}
}
