using Microsoft.Office.Project.Server.DataAccessLayer.Generated;
using Microsoft.Office.Project.Server.Library;

namespace Microsoft.Office.Project.Server.DataAccessLayer;

internal class MetadataDal : MetadataDalBase
{
	private static readonly DataStoreEnum _metadataStore = DataStoreEnum.PublishedStore;

	internal MetadataDal(DAL dal)
		: base(dal, _metadataStore)
	{
	}
}
