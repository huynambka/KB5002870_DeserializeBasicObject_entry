using System;
using System.Globalization;
using Microsoft.BusinessData;
using Microsoft.BusinessData.MetadataModel;
using Microsoft.SharePoint.BusinessData.Infrastructure;
using Microsoft.SharePoint.BusinessData.MetadataModel.Collections;
using Microsoft.SharePoint.BusinessData.SharedService;

namespace Microsoft.SharePoint.BusinessData.MetadataModel.Static.DataAccess
{
	// Token: 0x0200383C RID: 14396
	internal class PropertyMaterializer : IPropertyMaterializer, ICachedRelationshipMaterializer, ICachedMaterializer
	{
		// Token: 0x06021311 RID: 135953 RVA: 0x00B839E9 File Offset: 0x00B81BE9
		internal PropertyMaterializer(MaterializerFactory materializerFactory)
		{
			this.materializerFactory = materializerFactory;
		}

		// Token: 0x1700A806 RID: 43014
		// (get) Token: 0x06021312 RID: 135954 RVA: 0x00B839F8 File Offset: 0x00B81BF8
		public uint RelationshipCacheInvalidationStamp
		{
			get
			{
				return this.cacheInvalidateStamp;
			}
		}

		// Token: 0x06021313 RID: 135955 RVA: 0x00B83A00 File Offset: 0x00B81C00
		public void InvalidateCachedRelationships()
		{
			if (this.cacheInvalidateStamp < 4294967295U)
			{
				this.cacheInvalidateStamp += 1U;
			}
			else
			{
				this.cacheInvalidateStamp = 0U;
			}
			BdcEventBroker.Instance.NotifyRelationshipCacheInvalidation(typeof(IMetadataObject));
		}

		// Token: 0x06021314 RID: 135956 RVA: 0x00B83A38 File Offset: 0x00B81C38
		public NamedPropertyDictionary GetPropertiesForObject(uint metadataObjectId)
		{
			NamedPropertyDictionary namedPropertyDictionary = new NamedPropertyDictionary();
			PropertyStruct[] allProperties = this.materializerFactory.MetadataCatalog.ServiceApplicationProxy.GetAllProperties(metadataObjectId, this.materializerFactory.MetadataCatalog.PartitionId, null, false);
			if (allProperties.Length > 50)
			{
				throw new ExceededMetadataObjectLimitException(string.Format(CultureInfo.InvariantCulture, Resources.ResourceManager.GetString("ApplicationRegistry_Exception_PropertyMaterializer_cs1"), new object[] { metadataObjectId, 50 }));
			}
			for (int i = 0; i < allProperties.Length; i++)
			{
				if (namedPropertyDictionary.ContainsKey(allProperties[i].Name))
				{
					throw new DuplicateMetadataObjectException(string.Format(CultureInfo.InvariantCulture, Resources.ResourceManager.GetString("ApplicationRegistry_Exception_PropertyMaterializer_cs2"), new object[]
					{
						metadataObjectId,
						allProperties[i].Name
					}), null, "Name", ExceptionHelper.Instance);
				}
				namedPropertyDictionary.Set(allProperties[i].Name, allProperties[i].GetValue());
			}
			return namedPropertyDictionary;
		}

		// Token: 0x0401AE85 RID: 110213
		private uint cacheInvalidateStamp;

		// Token: 0x0401AE86 RID: 110214
		private MaterializerFactory materializerFactory;
	}
}
