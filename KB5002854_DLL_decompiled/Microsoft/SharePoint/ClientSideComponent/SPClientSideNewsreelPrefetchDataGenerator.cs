using System;

namespace Microsoft.SharePoint.ClientSideComponent;

internal class SPClientSideNewsreelPrefetchDataGenerator : SPClientSideNewsPrefetchDataGenerator
{
	internal static readonly Guid oldNewsreelWebPartId = new Guid("a5df8fdf-b508-4b66-98a6-d83bc2597f63");

	internal static string OldManifestAlias => "NewsreelWebPart";

	internal override Guid[] GetPreloadedComponentIds()
	{
		return new Guid[1] { oldNewsreelWebPartId };
	}
}
