using System;
using System.Collections.Generic;

namespace Microsoft.SharePoint.WebPartPages
{
	// Token: 0x02002D83 RID: 11651
	internal static class ClientWebPartComponentIdGenerator
	{
		// Token: 0x0601C3D7 RID: 115671 RVA: 0x0099FBD6 File Offset: 0x0099DDD6
		internal static Guid GenerateComponentId(WebPartAdder.SPAppsWebPartGalleryProvider.SPAppsWebPartItem item)
		{
			return ClientWebPartComponentIdGenerator.GenerateComponentId(item.ProductId, item.FeatureId, item.Name);
		}

		// Token: 0x0601C3D8 RID: 115672 RVA: 0x0099FBEF File Offset: 0x0099DDEF
		internal static Guid GenerateComponentId(ClientWebPart clientWebPart)
		{
			return ClientWebPartComponentIdGenerator.GenerateComponentId(clientWebPart.ProductId, clientWebPart.FeatureId, clientWebPart.ClientWebPartElement.Name);
		}

		// Token: 0x0601C3D9 RID: 115673 RVA: 0x0099FC10 File Offset: 0x0099DE10
		internal static Guid GenerateComponentId(Guid productId, Guid featureId, string name)
		{
			int hashCode = productId.GetHashCode();
			int hashCode2 = featureId.GetHashCode();
			int hashCode3 = name.GetHashCode();
			List<byte> list = new List<byte>();
			list.AddRange(BitConverter.GetBytes(1177));
			list.AddRange(BitConverter.GetBytes(hashCode));
			list.AddRange(BitConverter.GetBytes(hashCode2));
			list.AddRange(BitConverter.GetBytes(hashCode3));
			return new Guid(list.ToArray());
		}

		// Token: 0x04017868 RID: 96360
		private const int ClientWebPartComponentIdPrefix = 1177;
	}
}
