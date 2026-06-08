using System;
using System.CodeDom.Compiler;
using System.ComponentModel;
using System.Diagnostics;
using System.Runtime.Serialization;

namespace Microsoft.SharePoint.Spx.WebSite.RouteService;

[DataContract(Name = "RouteOptions", Namespace = "http://dev.virtualearth.net/webservices/v1/route")]
[DebuggerStepThrough]
[GeneratedCode("System.Runtime.Serialization", "3.0.0.0")]
[KnownType(typeof(MajorRoutesOptions))]
[Serializable]
public class RouteOptions : IExtensibleDataObject, INotifyPropertyChanged
{
	[NonSerialized]
	private ExtensionDataObject extensionDataField;

	[OptionalField]
	private TravelMode ModeField;

	[OptionalField]
	private RouteOptimization OptimizationField;

	[OptionalField]
	private RoutePathType RoutePathTypeField;

	[OptionalField]
	private TrafficUsage TrafficUsageField;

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
	public TravelMode Mode
	{
		get
		{
			return ModeField;
		}
		set
		{
			if (!ModeField.Equals(value))
			{
				ModeField = value;
				RaisePropertyChanged("Mode");
			}
		}
	}

	[DataMember]
	public RouteOptimization Optimization
	{
		get
		{
			return OptimizationField;
		}
		set
		{
			if (!OptimizationField.Equals(value))
			{
				OptimizationField = value;
				RaisePropertyChanged("Optimization");
			}
		}
	}

	[DataMember]
	public RoutePathType RoutePathType
	{
		get
		{
			return RoutePathTypeField;
		}
		set
		{
			if (!RoutePathTypeField.Equals(value))
			{
				RoutePathTypeField = value;
				RaisePropertyChanged("RoutePathType");
			}
		}
	}

	[DataMember]
	public TrafficUsage TrafficUsage
	{
		get
		{
			return TrafficUsageField;
		}
		set
		{
			if (!TrafficUsageField.Equals(value))
			{
				TrafficUsageField = value;
				RaisePropertyChanged("TrafficUsage");
			}
		}
	}

	public event PropertyChangedEventHandler PropertyChanged;

	protected void RaisePropertyChanged(string propertyName)
	{
		this.PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
	}
}
