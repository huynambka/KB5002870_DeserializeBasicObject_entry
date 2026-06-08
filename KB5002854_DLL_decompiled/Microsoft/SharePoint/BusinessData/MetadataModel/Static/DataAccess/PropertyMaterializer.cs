using System.Globalization;
using Microsoft.BusinessData;
using Microsoft.BusinessData.MetadataModel;
using Microsoft.SharePoint.BusinessData.Infrastructure;
using Microsoft.SharePoint.BusinessData.MetadataModel.Collections;
using Microsoft.SharePoint.BusinessData.SharedService;

namespace Microsoft.SharePoint.BusinessData.MetadataModel.Static.DataAccess;

internal class PropertyMaterializer : IPropertyMaterializer, ICachedRelationshipMaterializer, ICachedMaterializer
{
	private uint cacheInvalidateStamp;

	private MaterializerFactory materializerFactory;

	public uint RelationshipCacheInvalidationStamp => cacheInvalidateStamp;

	internal PropertyMaterializer(MaterializerFactory materializerFactory)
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
		BdcEventBroker.Instance.NotifyRelationshipCacheInvalidation(typeof(IMetadataObject));
	}

	public NamedPropertyDictionary GetPropertiesForObject(uint metadataObjectId)
	{
		//IL_006a: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e0: Unknown result type (might be due to invalid IL or missing references)
		NamedPropertyDictionary namedPropertyDictionary = new NamedPropertyDictionary();
		PropertyStruct[] allProperties = materializerFactory.MetadataCatalog.ServiceApplicationProxy.GetAllProperties(metadataObjectId, materializerFactory.MetadataCatalog.PartitionId, null, merged: false);
		if (allProperties.Length > 50)
		{
			throw new ExceededMetadataObjectLimitException(string.Format(CultureInfo.InvariantCulture, Resources.ResourceManager.GetString("ApplicationRegistry_Exception_PropertyMaterializer_cs1"), new object[2] { metadataObjectId, 50 }));
		}
		for (int i = 0; i < allProperties.Length; i++)
		{
			if (!namedPropertyDictionary.ContainsKey(allProperties[i].Name))
			{
				namedPropertyDictionary.Set(allProperties[i].Name, allProperties[i].GetValue());
				continue;
			}
			throw new DuplicateMetadataObjectException(string.Format(CultureInfo.InvariantCulture, Resources.ResourceManager.GetString("ApplicationRegistry_Exception_PropertyMaterializer_cs2"), new object[2]
			{
				metadataObjectId,
				allProperties[i].Name
			}), (IMetadataObject)null, "Name", ExceptionHelper.Instance);
		}
		return namedPropertyDictionary;
	}
}
