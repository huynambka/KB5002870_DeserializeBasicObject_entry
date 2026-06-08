using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using System.Runtime.Serialization;

namespace Microsoft.SharePoint.Spx.WebSite.SearchService;

[DataContract(Name = "PersonSearchResult", Namespace = "http://dev.virtualearth.net/webservices/v1/search")]
[DebuggerStepThrough]
[GeneratedCode("System.Runtime.Serialization", "3.0.0.0")]
[Serializable]
public class PersonSearchResult : SearchResultBase
{
	[OptionalField]
	private Address AddressField;

	[OptionalField]
	private string PhoneNumberField;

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
	public string PhoneNumber
	{
		get
		{
			return PhoneNumberField;
		}
		set
		{
			if (!object.ReferenceEquals(PhoneNumberField, value))
			{
				PhoneNumberField = value;
				RaisePropertyChanged("PhoneNumber");
			}
		}
	}
}
