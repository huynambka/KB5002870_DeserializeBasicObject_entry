using System;
using System.Collections.Generic;
using System.Globalization;
using Microsoft.BusinessData;
using Microsoft.BusinessData.MetadataModel;
using Microsoft.SharePoint.BusinessData.Infrastructure;
using Microsoft.SharePoint.BusinessData.MetadataModel.Collections;
using Microsoft.SharePoint.BusinessData.SharedService;
using Microsoft.SharePoint.Diagnostics;

namespace Microsoft.SharePoint.BusinessData.MetadataModel.Static.DataAccess;

internal class IdentifierMaterializer : AbstractMaterializer, IIdentifierMaterializer, IMetadataObjectMaterializer, ICachedObjectMaterializer, ICachedRelationshipMaterializer, ICachedMaterializer
{
	protected override int MaxObjectCount => 5000;

	protected override Type InterfaceType => typeof(IIdentifierMaterializer);

	internal IdentifierMaterializer(MaterializerFactory materializerFactory)
		: base(materializerFactory)
	{
	}

	public uint[] GetIdentifierIdsForEntity(uint entityId)
	{
		//IL_0074: Unknown result type (might be due to invalid IL or missing references)
		IdentifierStruct[] identifiersForEntity = base.MaterializerFactory.MetadataCatalog.ServiceApplicationProxy.GetIdentifiersForEntity(entityId, base.MaterializerFactory.MetadataCatalog.PartitionId);
		if (identifiersForEntity.Length > 20)
		{
			throw new ExceededMetadataObjectLimitException(string.Format(CultureInfo.InvariantCulture, Resources.ResourceManager.GetString("ApplicationRegistry_Exception_IdentifierMaterializer_cs0"), new object[2] { 20, InterfaceType.Name }), InterfaceType, 20, ExceptionHelper.Instance);
		}
		ULS.SendTraceTag(962998895u, ULSCat.msoulscat_SPS_BusinessData, ULSTraceLevel.Medium, "Queried {0} Identifier records for Entity with Id '{1}'", identifiersForEntity.Length, entityId);
		uint[] array = new uint[identifiersForEntity.Length];
		ProcessRecordSet(array, identifiersForEntity);
		ValidateIdentifiersForEntity(array);
		return array;
	}

	public IdentifierCollection GetIdentifierCollection(uint[] identifierIds)
	{
		//IL_0022: Unknown result type (might be due to invalid IL or missing references)
		//IL_0028: Expected O, but got Unknown
		IdentifierCollection identifierCollection = new IdentifierCollection(identifierIds.Length);
		AcquireCacheReadLock();
		try
		{
			foreach (uint id in identifierIds)
			{
				IIdentifier t = (IIdentifier)GetByIdInternal(id);
				identifierCollection.Add(t);
			}
			return identifierCollection;
		}
		finally
		{
			ReleaseCacheReadLock();
		}
	}

	protected void ValidateIdentifiersForEntity(uint[] identifierIds)
	{
		//IL_0045: Unknown result type (might be due to invalid IL or missing references)
		//IL_0071: Unknown result type (might be due to invalid IL or missing references)
		AcquireCacheReadLock();
		try
		{
			IDictionary<string, string> dictionary = new Dictionary<string, string>(identifierIds.Length);
			uint num = 0u;
			foreach (uint id in identifierIds)
			{
				Identifier identifier = (Identifier)GetByIdInternal(id);
				if (dictionary.ContainsKey(identifier.Name))
				{
					throw new DuplicateMetadataObjectException((IMetadataObject)(object)identifier, "Name", ExceptionHelper.Instance);
				}
				dictionary[identifier.Name] = identifier.Name;
				if (identifier.OrdinalNumber != num)
				{
					throw new InvalidMetadataObjectException((IMetadataObject)(object)identifier, "OrdinalNumber", ExceptionHelper.Instance);
				}
				num++;
			}
		}
		finally
		{
			ReleaseCacheReadLock();
		}
	}

	protected override MetadataObjectStruct LoadMetdataObjectStructFromDatabaseById(uint id)
	{
		return base.MaterializerFactory.MetadataCatalog.ServiceApplicationProxy.GetIdentifierById(id, performErrorCheck: false, base.MaterializerFactory.MetadataCatalog.PartitionId);
	}
}
