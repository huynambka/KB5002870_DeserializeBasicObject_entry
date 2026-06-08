using System;
using System.IO;
using System.Xml.Linq;
using Microsoft.SharePoint.Packaging;

namespace Microsoft.SharePoint.ClientSideComponent
{
	// Token: 0x0200108F RID: 4239
	public class SPFeatureMetadataBuilder : IFeatureMetadataBuilder
	{
		// Token: 0x0600AB42 RID: 43842 RVA: 0x0044E1AD File Offset: 0x0044C3AD
		SPFeatureMetadata IFeatureMetadataBuilder.BuildFromAppPart(SPAppPart feature)
		{
			return this.BuildFromStream(feature.GetStream());
		}

		// Token: 0x0600AB43 RID: 43843 RVA: 0x0044E1BC File Offset: 0x0044C3BC
		internal SPFeatureMetadata BuildFromStream(Stream stream)
		{
			XDocument xdocument = XDocument.Load(stream);
			return new SPFeatureMetadata
			{
				Name = xdocument.Root.Attribute("Title").Value,
				Id = xdocument.Root.Attribute("Id").Value,
				Description = xdocument.Root.Attribute("Description").Value,
				Scope = (SPFeatureScope)Enum.Parse(typeof(SPFeatureScope), xdocument.Root.Attribute("Scope").Value, true)
			};
		}
	}
}
