using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using System.Runtime.Serialization;

namespace Microsoft.SharePoint.Spx.WebSite.GeocodeService;

[DataContract(Name = "GeocodeRequest", Namespace = "http://dev.virtualearth.net/webservices/v1/geocode")]
[DebuggerStepThrough]
[GeneratedCode("System.Runtime.Serialization", "3.0.0.0")]
[Serializable]
public class GeocodeRequest : RequestBase
{
	[OptionalField]
	private Address AddressField;

	[OptionalField]
	private GeocodeOptions OptionsField;

	[OptionalField]
	private string QueryField;

	[DataMember]
	public Address Address
	{
		get
		{
			return AddressField;
		}
		set
		{
			if (!object.ReferenceEquals(AddressField, value))
			{
				AddressField = value;
				RaisePropertyChanged("Address");
			}
		}
	}

	[DataMember]
	public GeocodeOptions Options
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
	public string Query
	{
		get
		{
			return QueryField;
		}
		set
		{
			if (!object.ReferenceEquals(QueryField, value))
			{
				QueryField = value;
				RaisePropertyChanged("Query");
			}
		}
	}
}
