using System;
using System.IO;
using System.Xml.Linq;
using Microsoft.SharePoint.Packaging;

namespace Microsoft.SharePoint.ClientSideComponent;

public class SPFeatureMetadataBuilder : IFeatureMetadataBuilder
{
	SPFeatureMetadata IFeatureMetadataBuilder.BuildFromAppPart(SPAppPart feature)
	{
		return BuildFromStream(feature.GetStream());
	}

	internal SPFeatureMetadata BuildFromStream(Stream stream)
	{
		XDocument xDocument = XDocument.Load(stream);
		SPFeatureMetadata sPFeatureMetadata = new SPFeatureMetadata();
		sPFeatureMetadata.Name = xDocument.Root.Attribute("Title").Value;
		sPFeatureMetadata.Id = xDocument.Root.Attribute("Id").Value;
		sPFeatureMetadata.Description = xDocument.Root.Attribute("Description").Value;
		sPFeatureMetadata.Scope = (SPFeatureScope)Enum.Parse(typeof(SPFeatureScope), xDocument.Root.Attribute("Scope").Value, ignoreCase: true);
		return sPFeatureMetadata;
	}
}
