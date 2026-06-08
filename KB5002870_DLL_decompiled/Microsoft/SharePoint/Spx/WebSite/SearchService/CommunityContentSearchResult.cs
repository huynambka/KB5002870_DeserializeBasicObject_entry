using System;
using System.CodeDom.Compiler;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.Serialization;

namespace Microsoft.SharePoint.Spx.WebSite.SearchService;

[DataContract(Name = "CommunityContentSearchResult", Namespace = "http://dev.virtualearth.net/webservices/v1/search")]
[DebuggerStepThrough]
[GeneratedCode("System.Runtime.Serialization", "3.0.0.0")]
[Serializable]
public class CommunityContentSearchResult : SearchResultBase
{
	[OptionalField]
	private Dictionary<string, object> AdditionalPropertiesField;

	[OptionalField]
	private string DescriptionField;

	[DataMember]
	public Dictionary<string, object> AdditionalProperties
	{
		get
		{
			return AdditionalPropertiesField;
		}
		set
		{
			if (!object.ReferenceEquals(AdditionalPropertiesField, value))
			{
				AdditionalPropertiesField = value;
				RaisePropertyChanged("AdditionalProperties");
			}
		}
	}

	[DataMember]
	public string Description
	{
		get
		{
			return DescriptionField;
		}
		set
		{
			if (!object.ReferenceEquals(DescriptionField, value))
			{
				DescriptionField = value;
				RaisePropertyChanged("Description");
			}
		}
	}
}
