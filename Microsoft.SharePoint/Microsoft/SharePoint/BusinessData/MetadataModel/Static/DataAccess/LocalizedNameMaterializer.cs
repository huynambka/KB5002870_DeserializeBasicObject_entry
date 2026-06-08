using System;
using System.Globalization;
using Microsoft.BusinessData;
using Microsoft.BusinessData.MetadataModel;
using Microsoft.BusinessData.MetadataModel.Collections;
using Microsoft.SharePoint.BusinessData.Infrastructure;
using Microsoft.SharePoint.BusinessData.MetadataModel.Collections;
using Microsoft.SharePoint.BusinessData.SharedService;

namespace Microsoft.SharePoint.BusinessData.MetadataModel.Static.DataAccess
{
	// Token: 0x02003835 RID: 14389
	internal class LocalizedNameMaterializer : ILocalizedNameMaterializer
	{
		// Token: 0x060212D8 RID: 135896 RVA: 0x00B82574 File Offset: 0x00B80774
		internal LocalizedNameMaterializer(MaterializerFactory materializerFactory)
		{
			this.materializerFactory = materializerFactory;
		}

		// Token: 0x060212D9 RID: 135897 RVA: 0x00B82584 File Offset: 0x00B80784
		public ILocalizedNameDictionary GetLocalizedNamesForObject(uint metadataObjectId)
		{
			LocalizedNameDictionary localizedNameDictionary = new LocalizedNameDictionary();
			LocalizedNameStruct[] allLocalizedNames = this.materializerFactory.MetadataCatalog.ServiceApplicationProxy.GetAllLocalizedNames(metadataObjectId, this.materializerFactory.MetadataCatalog.PartitionId, null, false);
			if (allLocalizedNames.Length > 100)
			{
				throw new ExceededMetadataObjectLimitException(string.Format(CultureInfo.InvariantCulture, Resources.ResourceManager.GetString("ApplicationRegistry_Exception_LocalizedNameMaterializer_cs0"), new object[] { metadataObjectId, 100 }));
			}
			for (int i = 0; i < allLocalizedNames.Length; i++)
			{
				if (localizedNameDictionary.ContainsKey((int)Convert.ToInt16(allLocalizedNames[i].LCID)))
				{
					throw new DuplicateMetadataObjectException(string.Format(CultureInfo.InvariantCulture, Resources.ResourceManager.GetString("ApplicationRegistry_Exception_LocalizedNameMaterializer_cs1"), new object[]
					{
						metadataObjectId,
						allLocalizedNames[i].LCID
					}), null, "LocalizedNames", ExceptionHelper.Instance);
				}
				localizedNameDictionary.Set((int)Convert.ToInt16(allLocalizedNames[i].LCID), allLocalizedNames[i].Value);
			}
			return localizedNameDictionary;
		}

		// Token: 0x0401AE66 RID: 110182
		private MaterializerFactory materializerFactory;
	}
}
