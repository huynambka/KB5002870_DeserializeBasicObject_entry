using Microsoft.BusinessData.Infrastructure;
using Microsoft.SharePoint.BusinessData.Infrastructure;
using Microsoft.SharePoint.BusinessData.SharedService;

namespace Microsoft.SharePoint.BusinessData.MetadataModel.Static.DataAccess;

internal class AccessControlListMaterializer : IAccessControlListMaterializer, ICachedRelationshipMaterializer, ICachedMaterializer
{
	private uint cacheInvalidateStamp;

	private MaterializerFactory materializerFactory;

	public uint RelationshipCacheInvalidationStamp => cacheInvalidateStamp;

	internal AccessControlListMaterializer(MaterializerFactory materializerFactory)
	{
		this.materializerFactory = materializerFactory;
	}

	public void InvalidateCachedRelationships()
	{
		if (cacheInvalidateStamp < uint.MaxValue)
		{
			cacheInvalidateStamp++;
		}
		else
		{
			cacheInvalidateStamp = 0u;
		}
		BdcEventBroker.Instance.NotifyRelationshipCacheInvalidation(typeof(IAccessControlList));
	}

	public IAccessControlList GetAccessControlListForObject(MetadataObjectStruct metadataObjectStruct)
	{
		return (IAccessControlList)(object)new BdcAccessControlList(metadataObjectStruct, materializerFactory.MetadataCatalog.ServiceApplicationProxy);
	}
}
