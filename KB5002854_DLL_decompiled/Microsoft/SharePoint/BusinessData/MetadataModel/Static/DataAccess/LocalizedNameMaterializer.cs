using System;
using System.Globalization;
using Microsoft.BusinessData;
using Microsoft.BusinessData.MetadataModel;
using Microsoft.BusinessData.MetadataModel.Collections;
using Microsoft.SharePoint.BusinessData.Infrastructure;
using Microsoft.SharePoint.BusinessData.MetadataModel.Collections;
using Microsoft.SharePoint.BusinessData.SharedService;

namespace Microsoft.SharePoint.BusinessData.MetadataModel.Static.DataAccess;

internal class LocalizedNameMaterializer : ILocalizedNameMaterializer
{
	private MaterializerFactory materializerFactory;

	internal LocalizedNameMaterializer(MaterializerFactory materializerFactory)
	{
		this.materializerFactory = materializerFactory;
	}

	public ILocalizedNameDictionary GetLocalizedNamesForObject(uint metadataObjectId)
	{
		//IL_006a: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f2: Unknown result type (might be due to invalid IL or missing references)
		LocalizedNameDictionary localizedNameDictionary = new LocalizedNameDictionary();
		LocalizedNameStruct[] allLocalizedNames = materializerFactory.MetadataCatalog.ServiceApplicationProxy.GetAllLocalizedNames(metadataObjectId, materializerFactory.MetadataCatalog.PartitionId, null, merged: false);
		if (allLocalizedNames.Length > 100)
		{
			throw new ExceededMetadataObjectLimitException(string.Format(CultureInfo.InvariantCulture, Resources.ResourceManager.GetString("ApplicationRegistry_Exception_LocalizedNameMaterializer_cs0"), new object[2] { metadataObjectId, 100 }));
		}
		for (int i = 0; i < allLocalizedNames.Length; i++)
		{
			if (!localizedNameDictionary.ContainsKey(Convert.ToInt16(allLocalizedNames[i].LCID)))
			{
				localizedNameDictionary.Set(Convert.ToInt16(allLocalizedNames[i].LCID), allLocalizedNames[i].Value);
				continue;
			}
			throw new DuplicateMetadataObjectException(string.Format(CultureInfo.InvariantCulture, Resources.ResourceManager.GetString("ApplicationRegistry_Exception_LocalizedNameMaterializer_cs1"), new object[2]
			{
				metadataObjectId,
				allLocalizedNames[i].LCID
			}), (IMetadataObject)null, "LocalizedNames", ExceptionHelper.Instance);
		}
		return (ILocalizedNameDictionary)(object)localizedNameDictionary;
	}
}
