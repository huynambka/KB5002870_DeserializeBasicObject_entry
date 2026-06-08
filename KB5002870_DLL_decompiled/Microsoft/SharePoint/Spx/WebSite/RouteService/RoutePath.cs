using System;
using System.CodeDom.Compiler;
using System.ComponentModel;
using System.Diagnostics;
using System.Runtime.Serialization;

namespace Microsoft.SharePoint.Spx.WebSite.RouteService;

[DataContract(Name = "RoutePath", Namespace = "http://dev.virtualearth.net/webservices/v1/route")]
[DebuggerStepThrough]
[GeneratedCode("System.Runtime.Serialization", "3.0.0.0")]
[Serializable]
public class RoutePath : IExtensibleDataObject, INotifyPropertyChanged
{
	[NonSerialized]
	private ExtensionDataObject extensionDataField;

	[OptionalField]
	private Location[] PointsField;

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
	public Location[] Points
	{
		get
		{
			return PointsField;
		}
		set
		{
			if (!object.ReferenceEquals(PointsField, value))
			{
				PointsField = value;
				RaisePropertyChanged("Points");
			}
		}
	}

	public event PropertyChangedEventHandler PropertyChanged;

	protected void RaisePropertyChanged(string propertyName)
	{
		this.PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
	}
}
