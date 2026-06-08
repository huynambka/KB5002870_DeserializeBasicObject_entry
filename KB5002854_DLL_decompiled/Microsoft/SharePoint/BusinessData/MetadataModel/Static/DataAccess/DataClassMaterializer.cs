using System;
using System.Collections.Generic;
using System.Globalization;
using Microsoft.BusinessData;
using Microsoft.BusinessData.MetadataModel;
using Microsoft.BusinessData.MetadataModel.Collections;
using Microsoft.SharePoint.BusinessData.Infrastructure;
using Microsoft.SharePoint.BusinessData.MetadataModel.Collections;
using Microsoft.SharePoint.BusinessData.SharedService;
using Microsoft.SharePoint.Diagnostics;

namespace Microsoft.SharePoint.BusinessData.MetadataModel.Static.DataAccess;

internal class DataClassMaterializer : AbstractMaterializer, IDataClassMaterializer, IMetadataObjectMaterializer, ICachedObjectMaterializer, ICachedRelationshipMaterializer, ICachedMaterializer
{
	protected override int MaxObjectCount => 5000;

	protected override Type InterfaceType => typeof(IDataClass);

	internal DataClassMaterializer(MaterializerFactory materializerFactory)
		: base(materializerFactory)
	{
	}

	public override MetadataObject GetById(uint id)
	{
		//IL_0034: Unknown result type (might be due to invalid IL or missing references)
		MetadataObject byId = base.GetById(id);
		DataClass dataClass = byId as DataClass;
		if (dataClass.Active)
		{
			return dataClass;
		}
		throw new MetadataObjectNotFoundException(InterfaceType, "Id=" + id, ExceptionHelper.Instance);
	}

	public uint[] GetDataClassIdsForSystem(uint lobSystemId)
	{
		//IL_007e: Unknown result type (might be due to invalid IL or missing references)
		MetadataObjectStruct[] dataClassesForSystem = base.MaterializerFactory.MetadataCatalog.ServiceApplicationProxy.GetDataClassesForSystem(lobSystemId, activeOnly: true, base.MaterializerFactory.MetadataCatalog.PartitionId);
		if (dataClassesForSystem.Length > 500)
		{
			throw new ExceededMetadataObjectLimitException(string.Format(CultureInfo.InvariantCulture, Resources.ResourceManager.GetString("ApplicationRegistry_Exception_DataClassMaterializer_cs0"), new object[2] { 500, InterfaceType.Name }), InterfaceType, 500, ExceptionHelper.Instance);
		}
		ULS.SendTraceTag(962998887u, ULSCat.msoulscat_SPS_BusinessData, ULSTraceLevel.Medium, "Queried {0} DataClass records for LobSystem with Id '{1}'", dataClassesForSystem.Length, lobSystemId);
		uint[] array = new uint[dataClassesForSystem.Length];
		ProcessRecordSet(array, dataClassesForSystem);
		ValidateDataClassesForSystem(array);
		return array;
	}

	public NamespacedDataClassDictionaryDictionary GetNamedDataClassDictionary(uint[] dataClassIds)
	{
		NamespacedDataClassDictionaryDictionary namespacedDataClassDictionaryDictionary = new NamespacedDataClassDictionaryDictionary(dataClassIds.Length);
		AcquireCacheReadLock();
		try
		{
			foreach (uint id in dataClassIds)
			{
				DataClass dataClass = (DataClass)GetByIdInternal(id);
				INamedDataClassDictionary value = null;
				namespacedDataClassDictionaryDictionary.TryGetValue(dataClass.Namespace, out value);
				if (value == null)
				{
					value = (INamedDataClassDictionary)(object)new NamedDataClassDictionary(5);
					namespacedDataClassDictionaryDictionary.Set(dataClass.Namespace, value);
				}
				((NamedDataClassDictionary)(object)value).Set(dataClass.Name, (IDataClass)(object)dataClass);
			}
			return namespacedDataClassDictionaryDictionary;
		}
		finally
		{
			ReleaseCacheReadLock();
		}
	}

	protected virtual void ValidateDataClassesForSystem(uint[] dataClassIds)
	{
		//IL_0055: Unknown result type (might be due to invalid IL or missing references)
		AcquireCacheReadLock();
		try
		{
			IDictionary<string, string> dictionary = new Dictionary<string, string>(dataClassIds.Length);
			foreach (uint id in dataClassIds)
			{
				DataClass dataClass = (DataClass)GetByIdInternal(id);
				if (!dictionary.ContainsKey(dataClass.Name))
				{
					dictionary[dataClass.Name] = dataClass.Name;
					continue;
				}
				throw new DuplicateMetadataObjectException((IMetadataObject)(object)dataClass, "Name", ExceptionHelper.Instance);
			}
		}
		finally
		{
			ReleaseCacheReadLock();
		}
	}

	protected override MetadataObjectStruct LoadMetdataObjectStructFromDatabaseById(uint id)
	{
		return base.MaterializerFactory.MetadataCatalog.ServiceApplicationProxy.GetDataClassById(id, performErrorCheck: false, base.MaterializerFactory.MetadataCatalog.PartitionId);
	}
}
