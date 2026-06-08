using System;
using System.Collections.Generic;
using System.IO;
using System.IO.Packaging;
using System.Xml.Linq;
using Microsoft.SharePoint.Packaging;

namespace Microsoft.SharePoint.ClientSideComponent
{
	// Token: 0x02001087 RID: 4231
	public class SPClientSideComponentMetadataExtractor : IClientSideComponentMetadataExtractorInternal, IClientSideComponentMetadataExtractor
	{
		// Token: 0x0600AB09 RID: 43785 RVA: 0x0044C370 File Offset: 0x0044A570
		public List<IClientSideComponentMetadata> ExtractComponents(IList<PackagePart> elementManifests)
		{
			List<IClientSideComponentMetadata> list = new List<IClientSideComponentMetadata>();
			foreach (PackagePart packagePart in elementManifests)
			{
				List<SPClientSideComponentMetadata> list2 = this.ExtractComponents(packagePart.GetStream());
				foreach (SPClientSideComponentMetadata spclientSideComponentMetadata in list2)
				{
					list.Add(spclientSideComponentMetadata);
				}
			}
			return list;
		}

		// Token: 0x0600AB0A RID: 43786 RVA: 0x0044C408 File Offset: 0x0044A608
		List<SPClientSideComponentMetadata> IClientSideComponentMetadataExtractorInternal.ExtractComponents(SPFeatureAppPart feature)
		{
			List<SPClientSideComponentMetadata> list = new List<SPClientSideComponentMetadata>();
			IList<PackagePart> elementManifests = feature.ElementManifests;
			foreach (PackagePart packagePart in elementManifests)
			{
				list.AddRange(this.ExtractComponents(packagePart.GetStream()));
			}
			return list;
		}

		// Token: 0x0600AB0B RID: 43787 RVA: 0x0044C46C File Offset: 0x0044A66C
		internal List<SPClientSideComponentMetadata> ExtractComponents(Stream stream)
		{
			List<SPClientSideComponentMetadata> list = new List<SPClientSideComponentMetadata>();
			XDocument xdocument = XDocument.Load(stream);
			XNamespace xnamespace = "http://schemas.microsoft.com/sharepoint/";
			IEnumerable<XElement> enumerable = xdocument.Descendants(xnamespace + "ClientSideComponent");
			foreach (XElement xelement in enumerable)
			{
				SPClientSideComponentMetadata spclientSideComponentMetadata = new SPClientSideComponentMetadata();
				spclientSideComponentMetadata.Type = (SPClientSideComponentType)Enum.Parse(typeof(SPClientSideComponentType), xelement.Attribute("Type").Value, true);
				spclientSideComponentMetadata.Name = xelement.Attribute("Name").Value;
				spclientSideComponentMetadata.Id = Guid.Parse(xelement.Attribute("Id").Value);
				spclientSideComponentMetadata.Manifest = xelement.Attribute("ComponentManifest").Value;
				if (xelement.Attribute("ManifestVersion") != null)
				{
					spclientSideComponentMetadata.ManifestVersion = uint.Parse(xelement.Attribute("ManifestVersion").Value);
				}
				if (xelement.Attribute("ManifestType") != null)
				{
					spclientSideComponentMetadata.ManifestType = (SPClientSideManifestType)Enum.Parse(typeof(SPClientSideManifestType), xelement.Attribute("ManifestType").Value, true);
				}
				spclientSideComponentMetadata.ReturnIfCustomScriptDisabled = xelement.Attribute("ReturnIfCustomScriptDisabled") == null || bool.Parse(xelement.Attribute("ReturnIfCustomScriptDisabled").Value);
				list.Add(spclientSideComponentMetadata);
			}
			return list;
		}
	}
}
