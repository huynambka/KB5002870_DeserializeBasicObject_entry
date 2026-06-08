using System;
using System.Collections.Generic;
using System.IO;
using System.IO.Packaging;
using System.Xml.Linq;
using Microsoft.SharePoint.Packaging;

namespace Microsoft.SharePoint.ClientSideComponent;

public class SPClientSideComponentMetadataExtractor : IClientSideComponentMetadataExtractorInternal, IClientSideComponentMetadataExtractor
{
	public List<IClientSideComponentMetadata> ExtractComponents(IList<PackagePart> elementManifests)
	{
		List<IClientSideComponentMetadata> list = new List<IClientSideComponentMetadata>();
		foreach (PackagePart elementManifest in elementManifests)
		{
			List<SPClientSideComponentMetadata> list2 = ExtractComponents(elementManifest.GetStream());
			foreach (SPClientSideComponentMetadata item in list2)
			{
				list.Add(item);
			}
		}
		return list;
	}

	List<SPClientSideComponentMetadata> IClientSideComponentMetadataExtractorInternal.ExtractComponents(SPFeatureAppPart feature)
	{
		List<SPClientSideComponentMetadata> list = new List<SPClientSideComponentMetadata>();
		IList<PackagePart> elementManifests = feature.ElementManifests;
		foreach (PackagePart item in elementManifests)
		{
			list.AddRange(ExtractComponents(item.GetStream()));
		}
		return list;
	}

	internal List<SPClientSideComponentMetadata> ExtractComponents(Stream stream)
	{
		List<SPClientSideComponentMetadata> list = new List<SPClientSideComponentMetadata>();
		XDocument xDocument = XDocument.Load(stream);
		XNamespace xNamespace = "http://schemas.microsoft.com/sharepoint/";
		IEnumerable<XElement> enumerable = xDocument.Descendants(xNamespace + "ClientSideComponent");
		foreach (XElement item in enumerable)
		{
			SPClientSideComponentMetadata sPClientSideComponentMetadata = new SPClientSideComponentMetadata();
			sPClientSideComponentMetadata.Type = (SPClientSideComponentType)Enum.Parse(typeof(SPClientSideComponentType), item.Attribute("Type").Value, ignoreCase: true);
			sPClientSideComponentMetadata.Name = item.Attribute("Name").Value;
			sPClientSideComponentMetadata.Id = Guid.Parse(item.Attribute("Id").Value);
			sPClientSideComponentMetadata.Manifest = item.Attribute("ComponentManifest").Value;
			if (item.Attribute("ManifestVersion") != null)
			{
				sPClientSideComponentMetadata.ManifestVersion = uint.Parse(item.Attribute("ManifestVersion").Value);
			}
			if (item.Attribute("ManifestType") != null)
			{
				sPClientSideComponentMetadata.ManifestType = (SPClientSideManifestType)Enum.Parse(typeof(SPClientSideManifestType), item.Attribute("ManifestType").Value, ignoreCase: true);
			}
			sPClientSideComponentMetadata.ReturnIfCustomScriptDisabled = item.Attribute("ReturnIfCustomScriptDisabled") == null || bool.Parse(item.Attribute("ReturnIfCustomScriptDisabled").Value);
			list.Add(sPClientSideComponentMetadata);
		}
		return list;
	}
}
