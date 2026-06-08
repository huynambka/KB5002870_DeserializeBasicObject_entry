using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using System.Runtime.Serialization;

namespace Microsoft.SharePoint.Spx.WebSite.ImageryService;

[DataContract(Name = "MapUriRequest", Namespace = "http://dev.virtualearth.net/webservices/v1/imagery")]
[DebuggerStepThrough]
[GeneratedCode("System.Runtime.Serialization", "3.0.0.0")]
[Serializable]
public class MapUriRequest : RequestBase
{
	[OptionalField]
	private Location CenterField;

	[OptionalField]
	private Location MajorRoutesDestinationField;

	[OptionalField]
	private MapUriOptions OptionsField;

	[OptionalField]
	private Pushpin[] PushpinsField;

	[DataMember]
	public Location Center
	{
		get
		{
			return CenterField;
		}
		set
		{
			if (!object.ReferenceEquals(CenterField, value))
			{
				CenterField = value;
				RaisePropertyChanged("Center");
			}
		}
	}

	[DataMember]
	public Location MajorRoutesDestination
	{
		get
		{
			return MajorRoutesDestinationField;
		}
		set
		{
			if (!object.ReferenceEquals(MajorRoutesDestinationField, value))
			{
				MajorRoutesDestinationField = value;
				RaisePropertyChanged("MajorRoutesDestination");
			}
		}
	}

	[DataMember]
	public MapUriOptions Options
	{
		get
		{
			return OptionsField;
		}
		set
		{
			if (!object.ReferenceEquals(OptionsField, value))
			{
				OptionsField = value;
				RaisePropertyChanged("Options");
			}
		}
	}

	[DataMember]
	public Pushpin[] Pushpins
	{
		get
		{
			return PushpinsField;
		}
		set
		{
			if (!object.ReferenceEquals(PushpinsField, value))
			{
				PushpinsField = value;
				RaisePropertyChanged("Pushpins");
			}
		}
	}
}
