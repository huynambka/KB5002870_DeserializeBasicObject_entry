using System;
using System.Collections.Generic;

namespace Microsoft.SharePoint.WebPartPages;

internal static class ClientWebPartComponentIdGenerator
{
	private const int ClientWebPartComponentIdPrefix = 1177;

	internal static Guid GenerateComponentId(WebPartAdder.SPAppsWebPartGalleryProvider.SPAppsWebPartItem item)
	{
		return GenerateComponentId(item.ProductId, item.FeatureId, item.Name);
	}

	internal static Guid GenerateComponentId(ClientWebPart clientWebPart)
	{
		return GenerateComponentId(clientWebPart.ProductId, clientWebPart.FeatureId, clientWebPart.ClientWebPartElement.Name);
	}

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
}
