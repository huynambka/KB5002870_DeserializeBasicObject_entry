using System;
using System.CodeDom.Compiler;
using System.ComponentModel;
using System.Xml.Serialization;

namespace Microsoft.SharePoint.Spx.WebSite.Controls.MapPointService;

[DesignerCategory("code")]
[GeneratedCode("System.Xml", "2.0.50727.42")]
[Serializable]
[XmlType(Namespace = "http://s.mappoint.net/mappoint-30/")]
public class GetInfoOptions
{
	private bool includeAddressesField;

	private bool includeAllEntityTypesField;

	private string[] entityTypesToReturnField;

	[DefaultValue(true)]
	public bool IncludeAddresses
	{
		get
		{
			return includeAddressesField;
		}
		set
		{
			includeAddressesField = value;
		}
	}

	[DefaultValue(true)]
	public bool IncludeAllEntityTypes
	{
		get
		{
			return includeAllEntityTypesField;
		}
		set
		{
			includeAllEntityTypesField = value;
		}
	}

	public string[] EntityTypesToReturn
	{
		get
		{
			return entityTypesToReturnField;
		}
		set
		{
			entityTypesToReturnField = value;
		}
	}

	public GetInfoOptions()
	{
		includeAddressesField = true;
		includeAllEntityTypesField = true;
	}
}
