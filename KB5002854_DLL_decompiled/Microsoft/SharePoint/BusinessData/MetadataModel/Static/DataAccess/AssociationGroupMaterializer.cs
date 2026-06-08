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

internal class AssociationGroupMaterializer : AbstractMaterializer, IAssociationGroupMaterializer, IMetadataObjectMaterializer, ICachedObjectMaterializer, ICachedRelationshipMaterializer, ICachedMaterializer
{
	protected override int MaxObjectCount => 15000;

	protected override Type InterfaceType => typeof(IAssociationGroup);

	internal AssociationGroupMaterializer(MaterializerFactory materializerFactory)
		: base(materializerFactory)
	{
	}

	public uint[] GetAssociationGroupIdsForEntityId(uint entityId)
	{
		//IL_0074: Unknown result type (might be due to invalid IL or missing references)
		MetadataObjectStruct[] associationGroupsForEntity = base.MaterializerFactory.MetadataCatalog.ServiceApplicationProxy.GetAssociationGroupsForEntity(entityId, base.MaterializerFactory.MetadataCatalog.PartitionId);
		if (associationGroupsForEntity.Length > 100)
		{
			throw new ExceededMetadataObjectLimitException(string.Format(CultureInfo.InvariantCulture, Resources.ResourceManager.GetString("ApplicationRegistry_Exception_AssociationGroupMaterializer_cs0"), new object[2] { 100, InterfaceType.Name }), InterfaceType, 100, ExceptionHelper.Instance);
		}
		ULS.SendTraceTag(1647866229u, ULSCat.msoulscat_SPS_BusinessData, ULSTraceLevel.Medium, "Queried {0} AssociationGroup records for Entity with Id '{1}'", associationGroupsForEntity.Length, entityId);
		uint[] array = new uint[associationGroupsForEntity.Length];
		ProcessRecordSet(array, associationGroupsForEntity);
		ValidateAssociationGroupsForEntity(array);
		return array;
	}

	public NamedAssociationGroupDictionary GetNamedAssociationGroupDictionary(uint[] associationGroupIds)
	{
		//IL_0022: Unknown result type (might be due to invalid IL or missing references)
		//IL_0028: Expected O, but got Unknown
		NamedAssociationGroupDictionary namedAssociationGroupDictionary = new NamedAssociationGroupDictionary(associationGroupIds.Length);
		AcquireCacheReadLock();
		try
		{
			foreach (uint id in associationGroupIds)
			{
				IAssociationGroup val = (IAssociationGroup)GetByIdInternal(id);
				namedAssociationGroupDictionary.Set(((IMetadataStruct)val).Name, val);
			}
			return namedAssociationGroupDictionary;
		}
		finally
		{
			ReleaseCacheReadLock();
		}
	}

	protected void ValidateAssociationGroupsForEntity(uint[] associationGroupIds)
	{
		//IL_0055: Unknown result type (might be due to invalid IL or missing references)
		AcquireCacheReadLock();
		try
		{
			IDictionary<string, string> dictionary = new Dictionary<string, string>(associationGroupIds.Length);
			foreach (uint id in associationGroupIds)
			{
				AssociationGroup associationGroup = (AssociationGroup)GetByIdInternal(id);
				if (!dictionary.ContainsKey(associationGroup.Name))
				{
					dictionary[associationGroup.Name] = associationGroup.Name;
					continue;
				}
				throw new DuplicateMetadataObjectException((IMetadataObject)(object)associationGroup, "Name", ExceptionHelper.Instance);
			}
		}
		finally
		{
			ReleaseCacheReadLock();
		}
	}

	protected override MetadataObjectStruct LoadMetdataObjectStructFromDatabaseById(uint id)
	{
		return base.MaterializerFactory.MetadataCatalog.ServiceApplicationProxy.GetAssociationGroupById(id, performErrorCheck: false, base.MaterializerFactory.MetadataCatalog.PartitionId);
	}
}
