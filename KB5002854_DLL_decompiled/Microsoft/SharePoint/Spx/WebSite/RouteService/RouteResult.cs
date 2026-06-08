using System;
using System.CodeDom.Compiler;
using System.ComponentModel;
using System.Diagnostics;
using System.Runtime.Serialization;

namespace Microsoft.SharePoint.Spx.WebSite.RouteService;

[DataContract(Name = "RouteResult", Namespace = "http://dev.virtualearth.net/webservices/v1/route")]
[DebuggerStepThrough]
[GeneratedCode("System.Runtime.Serialization", "3.0.0.0")]
[Serializable]
public class RouteResult : IExtensibleDataObject, INotifyPropertyChanged
{
	[NonSerialized]
	private ExtensionDataObject extensionDataField;

	[OptionalField]
	private RouteLeg[] LegsField;

	[OptionalField]
	private RoutePath RoutePathField;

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
	public RouteLeg[] Legs
	{
		get
		{
			return LegsField;
		}
		set
		{
			if (!object.ReferenceEquals(LegsField, value))
			{
				LegsField = value;
				RaisePropertyChanged("Legs");
			}
		}
	}

	[DataMember]
	public RoutePath RoutePath
	{
		get
		{
			return RoutePathField;
		}
		set
		{
			if (!object.ReferenceEquals(RoutePathField, value))
			{
				RoutePathField = value;
				RaisePropertyChanged("RoutePath");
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
