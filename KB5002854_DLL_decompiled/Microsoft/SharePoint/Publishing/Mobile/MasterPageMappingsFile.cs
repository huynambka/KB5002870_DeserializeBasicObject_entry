using System;
using System.Xml.Linq;

namespace Microsoft.SharePoint.Publishing.Mobile;

internal class MasterPageMappingsFile : MappingsFile<MappingTargetMasterPage>
{
	public override string VirtualPathPrefix => "~CustomMasterUrlForMapping";

	public MasterPageMappingsFile(SPWeb web, bool isElevatedWeb = false, SPWeb rootWeb = null)
	{
		base.RootWebToBeUsedForSavingNoMobileMappingsProperty = rootWeb;
		Initialize(web, isElevatedWeb, "_catalogs/masterpage", "__DeviceChannelMappings.aspx");
	}

	public override Tuple<string, MappingTargetMasterPage> CreateFromXElement(XElement xmlMapping)
	{
		Tuple<string, MappingTargetMasterPage> result = null;
		if (xmlMapping != null)
		{
			string childElementValue = MappingsFile<MappingTargetMasterPage>.GetChildElementValue(xmlMapping, "channelAlias");
			string childElementAttributeValue = MappingsFile<MappingTargetMasterPage>.GetChildElementAttributeValue(xmlMapping, "masterUrl", "token");
			if (childElementAttributeValue == null)
			{
				childElementAttributeValue = MappingsFile<MappingTargetMasterPage>.GetChildElementAttributeValue(xmlMapping, "masterUrl", "href");
			}
			if (childElementValue != null && childElementAttributeValue != null)
			{
				result = new Tuple<string, MappingTargetMasterPage>(childElementValue, new MappingTargetMasterPage(ExpandUrlTokens(childElementAttributeValue)));
			}
		}
		return result;
	}

	public override XElement ToXElement(Tuple<string, MappingTargetMasterPage> mapping)
	{
		string masterPageUrl = mapping.Item2.MasterPageUrl;
		string value = UrlTokenize(masterPageUrl);
		XElement xElement = new XElement("mapping");
		xElement.Add(new XElement("channelAlias", mapping.Item1), new XElement("masterUrl", new XAttribute("href", masterPageUrl), new XAttribute("token", value)));
		return xElement;
	}
}
