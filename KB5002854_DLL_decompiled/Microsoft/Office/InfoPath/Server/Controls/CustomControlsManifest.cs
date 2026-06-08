using System;
using System.Collections.Generic;
using System.Web.UI.WebControls;
using Microsoft.SharePoint.Taxonomy;
using Microsoft.SharePoint.WebControls;

namespace Microsoft.Office.InfoPath.Server.Controls;

internal class CustomControlsManifest
{
	internal static List<CustomControlManifest> CustomControlsList = BuildCustomControlsList();

	private CustomControlsManifest()
	{
	}

	internal static List<CustomControlManifest> BuildCustomControlsList()
	{
		List<CustomControlManifest> list = new List<CustomControlManifest>();
		list.Add(new CustomControlManifest("Microsoft External Item Picker", "{AF339C70-E34E-4E03-B08E-42AB89EA2A0E}", "Microsoft.SharePoint.WebControls", "ItemPicker", "InfoPathValue", "xmlNode", "", "<ict2:schema xmlns:ict2=\"ict2\"><xsd:schema xmlns:xsd=\"http://www.w3.org/2001/XMLSchema\" targetNamespace=\"http://schemas.microsoft.com/office/infopath/2007/PartnerControls/Any\"><xsd:import schemaLocation=\"BuiltInActiveXControls.xsd\" namespace=\"http://schemas.microsoft.com/office/infopath/2007/PartnerControls\"/><!-- placeholder for the element name gets replaced with the localized name for \"group\" --><xsd:element name=\"%1!s!\" xmlns:xdSdl=\"http://schemas.microsoft.com/office/infopath/2003/xct\" xdSdl:anyName=\"true\"><xsd:complexType><xsd:sequence><xsd:element ref=\"pc:BDCAssociatedEntity\" minOccurs=\"0\" maxOccurs=\"1\"/></xsd:sequence></xsd:complexType></xsd:element></xsd:schema></ict2:schema>", "hiddenSpanData"));
		list.Add(new CustomControlManifest("Person/Group Picker", "{61E40D31-993D-4777-8FA0-19CA59B6D0BB}", "Microsoft.SharePoint.WebControls", "PeopleEditor", "Value", "xmlNode", "", "<ict2:schema xmlns:ict2=\"ict2\"><xsd:schema xmlns:xsd=\"http://www.w3.org/2001/XMLSchema\" targetNamespace=\"http://schemas.microsoft.com/office/infopath/2007/PartnerControls/Any\"><xsd:import schemaLocation=\"BuiltInActiveXControls.xsd\" namespace=\"http://schemas.microsoft.com/office/infopath/2007/PartnerControls\"/><!-- placeholder for the element name gets replaced with the localized name for \"group\" --><xsd:element name=\"%1!s!\" xmlns:xdSdl=\"http://schemas.microsoft.com/office/infopath/2003/xct\" xdSdl:anyName=\"true\"><xsd:complexType><xsd:sequence><xsd:element ref=\"pc:Person\" minOccurs=\"0\" maxOccurs=\"unbounded\"/></xsd:sequence></xsd:complexType></xsd:element></xsd:schema></ict2:schema>", "hiddenSpanData"));
		list.Add(new CustomControlManifest("Managed Metadata Picker", "{64247C52-5C34-4597-B2A3-17BF5617F17F}", "Microsoft.SharePoint.Taxonomy", "TaxonomyWebTaggingControl", "Value", "xmlNode", "", "<ict2:schema xmlns:ict2=\"ict2\"><xsd:schema xmlns:xsd=\"http://www.w3.org/2001/XMLSchema\" targetNamespace=\"http://schemas.microsoft.com/office/infopath/2007/PartnerControls/Any\"><xsd:import schemaLocation=\"BuiltInActiveXControls.xsd\" namespace=\"http://schemas.microsoft.com/office/infopath/2007/PartnerControls\"/><!-- placeholder for the element name gets replaced with the localized name for \"group\" --><xsd:element name=\"%1!s!\" xmlns:xdSdl=\"http://schemas.microsoft.com/office/infopath/2003/xct\" xdSdl:anyName=\"true\"><xsd:complexType><xsd:sequence><xsd:element ref=\"pc:Terms\" minOccurs=\"0\" maxOccurs=\"1\"/></xsd:sequence></xsd:complexType></xsd:element></xsd:schema></ict2:schema>", "hiddenHtmlInput"));
		return list;
	}

	internal static WebControl CreateControlByName(string typeName)
	{
		//IL_002e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0034: Expected O, but got Unknown
		//IL_0034: Unknown result type (might be due to invalid IL or missing references)
		//IL_003a: Expected O, but got Unknown
		return typeName switch
		{
			"Microsoft External Item Picker" => (WebControl)new ItemPicker(), 
			"Person/Group Picker" => (WebControl)new PeopleEditor(), 
			"Managed Metadata Picker" => new TaxonomyWebTaggingControl(), 
			_ => throw new NotImplementedException("Type not supported yet:" + typeName), 
		};
	}

	internal static InfoPathSupportImpl CreateControlSupportClassByControlName(string typeName, WebControl control)
	{
		return typeName switch
		{
			"Microsoft External Item Picker" => new EntityEditorIInfoPathSupportImpl(control), 
			"Person/Group Picker" => new PeopleEditorIInfoPathSupportImpl(control), 
			"Managed Metadata Picker" => new TaxonomyPickerIInfoPathSupportImpl(control), 
			_ => throw new NotImplementedException("Type not supported yet:" + typeName), 
		};
	}

	internal static List<string> GetManagedMetaDataXPathConstants(string typeName)
	{
		List<string> list = new List<string>();
		switch (typeName)
		{
		case "Microsoft External Item Picker":
			list.Add("EIRLocation");
			list.Add("DisplayNameLocation");
			list.Add("Id1Location");
			list.Add("Id2Location");
			list.Add("Id3Location");
			list.Add("Id4Location");
			list.Add("Id5Location");
			break;
		}
		return list;
	}
}
