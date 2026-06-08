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

internal class MethodInstanceMaterializer : AbstractMaterializer, IMethodInstanceMaterializer, IMetadataObjectMaterializer, ICachedObjectMaterializer, ICachedRelationshipMaterializer, ICachedMaterializer
{
	protected override int MaxObjectCount => 25000;

	protected override Type InterfaceType => typeof(IMethodInstance);

	internal MethodInstanceMaterializer(MaterializerFactory materializerFactory)
		: base(materializerFactory)
	{
	}

	public NamedMethodInstanceDictionary GetNamedMethodInstanceDictionary(uint[] methodInstanceIds)
	{
		//IL_0022: Unknown result type (might be due to invalid IL or missing references)
		//IL_0028: Expected O, but got Unknown
		NamedMethodInstanceDictionary namedMethodInstanceDictionary = new NamedMethodInstanceDictionary(methodInstanceIds.Length);
		AcquireCacheReadLock();
		try
		{
			foreach (uint id in methodInstanceIds)
			{
				IMethodInstance val = (IMethodInstance)GetByIdInternal(id);
				namedMethodInstanceDictionary.Set(((IMetadataStruct)val).Name, val);
			}
			return namedMethodInstanceDictionary;
		}
		finally
		{
			ReleaseCacheReadLock();
		}
	}

	public uint[] GetMethodInstanceIdsForDataClass(uint dataClassId)
	{
		//IL_007d: Unknown result type (might be due to invalid IL or missing references)
		MethodInstanceStruct[] methodInstancesForDataClass = base.MaterializerFactory.MetadataCatalog.ServiceApplicationProxy.GetMethodInstancesForDataClass(dataClassId, base.MaterializerFactory.MetadataCatalog.PartitionId);
		if (methodInstancesForDataClass.Length > 750)
		{
			throw new ExceededMetadataObjectLimitException(string.Format(CultureInfo.InvariantCulture, Resources.ResourceManager.GetString("ApplicationRegistry_Exception_MethodInstanceMaterializer_cs2"), new object[2] { 750, InterfaceType.Name }), InterfaceType, 750, ExceptionHelper.Instance);
		}
		ULS.SendTraceTag(962998903u, ULSCat.msoulscat_SPS_BusinessData, ULSTraceLevel.Medium, "Queried {0} MethodInstance records for Method with Id '{1}'", methodInstancesForDataClass.Length, dataClassId);
		uint[] array = new uint[methodInstancesForDataClass.Length];
		ProcessRecordSet(array, methodInstancesForDataClass);
		ValidateMethodInstancesForDataClass(array);
		return array;
	}

	public uint[] GetMethodInstanceIdsForMethod(uint methodId)
	{
		//IL_004b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0052: Expected O, but got Unknown
		//IL_00ef: Unknown result type (might be due to invalid IL or missing references)
		IDataClass dataClass = ((Method)base.MaterializerFactory.CreateMethodMaterializer().GetById(methodId)).GetDataClass();
		uint[] methodInstanceIdsForDataClass = GetMethodInstanceIdsForDataClass((uint)((IMetadataStruct)dataClass).Id);
		IList<uint> list = new List<uint>();
		AcquireCacheReadLock();
		try
		{
			uint[] array = methodInstanceIdsForDataClass;
			foreach (uint id in array)
			{
				IMethodInstance val = (IMethodInstance)GetByIdInternal(id);
				if (((IMetadataStruct)val.GetMethod()).Id == methodId)
				{
					list.Add((uint)((IMetadataStruct)val).Id);
				}
			}
		}
		finally
		{
			ReleaseCacheReadLock();
		}
		uint[] array2 = new uint[list.Count];
		list.CopyTo(array2, 0);
		if (array2.Length > 15)
		{
			throw new ExceededMetadataObjectLimitException(string.Format(CultureInfo.InvariantCulture, Resources.ResourceManager.GetString("ApplicationRegistry_Exception_MethodInstanceMaterializer_cs0"), new object[2] { 15, InterfaceType.Name }), InterfaceType, 15, ExceptionHelper.Instance);
		}
		return array2;
	}

	public uint GetFinderMethodInstanceIdForEntity(uint entityId)
	{
		//IL_0023: Unknown result type (might be due to invalid IL or missing references)
		//IL_0029: Expected O, but got Unknown
		//IL_002a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0030: Invalid comparison between Unknown and I4
		//IL_0065: Unknown result type (might be due to invalid IL or missing references)
		uint[] methodInstanceIdsForDataClass = GetMethodInstanceIdsForDataClass(entityId);
		AcquireCacheReadLock();
		try
		{
			uint[] array = methodInstanceIdsForDataClass;
			foreach (uint id in array)
			{
				IMethodInstance val = (IMethodInstance)GetByIdInternal(id);
				if ((int)val.MethodInstanceType == 1)
				{
					return (uint)((IMetadataStruct)val).Id;
				}
			}
			throw new MetadataObjectNotFoundException(InterfaceType, "MethodInstanceType=" + (object)(MethodInstanceType)1, ExceptionHelper.Instance);
		}
		finally
		{
			ReleaseCacheReadLock();
		}
	}

	public uint GetSpecificFinderMethodInstanceIdForEntity(uint entityId)
	{
		//IL_0023: Unknown result type (might be due to invalid IL or missing references)
		//IL_0029: Expected O, but got Unknown
		//IL_002a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0030: Invalid comparison between Unknown and I4
		//IL_0065: Unknown result type (might be due to invalid IL or missing references)
		uint[] methodInstanceIdsForDataClass = GetMethodInstanceIdsForDataClass(entityId);
		AcquireCacheReadLock();
		try
		{
			uint[] array = methodInstanceIdsForDataClass;
			foreach (uint id in array)
			{
				IMethodInstance val = (IMethodInstance)GetByIdInternal(id);
				if ((int)val.MethodInstanceType == 2)
				{
					return (uint)((IMetadataStruct)val).Id;
				}
			}
			throw new MetadataObjectNotFoundException(InterfaceType, "MethodInstanceType=" + (object)(MethodInstanceType)2, ExceptionHelper.Instance);
		}
		finally
		{
			ReleaseCacheReadLock();
		}
	}

	public uint GetCheckAccessMethodInstanceIdForEntity(uint entityId)
	{
		//IL_0023: Unknown result type (might be due to invalid IL or missing references)
		//IL_0029: Expected O, but got Unknown
		//IL_002a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0030: Invalid comparison between Unknown and I4
		//IL_0065: Unknown result type (might be due to invalid IL or missing references)
		uint[] methodInstanceIdsForDataClass = GetMethodInstanceIdsForDataClass(entityId);
		AcquireCacheReadLock();
		try
		{
			uint[] array = methodInstanceIdsForDataClass;
			foreach (uint id in array)
			{
				IMethodInstance val = (IMethodInstance)GetByIdInternal(id);
				if ((int)val.MethodInstanceType == 7)
				{
					return (uint)((IMetadataStruct)val).Id;
				}
			}
			throw new MetadataObjectNotFoundException(InterfaceType, "MethodInstanceType=" + (object)(MethodInstanceType)7, ExceptionHelper.Instance);
		}
		finally
		{
			ReleaseCacheReadLock();
		}
	}

	protected void ValidateMethodInstancesForDataClass(uint[] methodInstanceIds)
	{
		//IL_0029: Unknown result type (might be due to invalid IL or missing references)
		//IL_002f: Expected O, but got Unknown
		//IL_005c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0063: Unknown result type (might be due to invalid IL or missing references)
		//IL_0069: Invalid comparison between Unknown and I4
		//IL_009e: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a4: Invalid comparison between Unknown and I4
		//IL_0097: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b4: Unknown result type (might be due to invalid IL or missing references)
		AcquireCacheReadLock();
		try
		{
			bool flag = false;
			IDictionary<string, string> dictionary = new Dictionary<string, string>(methodInstanceIds.Length);
			foreach (uint id in methodInstanceIds)
			{
				IMethodInstance val = (IMethodInstance)GetByIdInternal(id);
				if (!dictionary.ContainsKey(((IMetadataStruct)val).Name))
				{
					dictionary[((IMetadataStruct)val).Name] = ((IMetadataStruct)val).Name;
					if ((int)val.MethodInstanceType != 4 && !(val.GetMethod().GetDataClass() is Entity))
					{
						throw new InvalidMetadataObjectException(Resources.ResourceManager.GetString("ApplicationRegistry_Exception_MethodInstanceMaterializer_cs1"), (IMetadataObject)(object)val, "MethodInstanceType", ExceptionHelper.Instance);
					}
					if ((int)val.MethodInstanceType == 7)
					{
						if (flag)
						{
							throw new DuplicateMetadataObjectException((IMetadataObject)(object)val, "MethodInstanceType", ExceptionHelper.Instance);
						}
						flag = true;
					}
					continue;
				}
				throw new DuplicateMetadataObjectException((IMetadataObject)(object)val, "Name", ExceptionHelper.Instance);
			}
		}
		finally
		{
			ReleaseCacheReadLock();
		}
	}

	protected override MetadataObjectStruct LoadMetdataObjectStructFromDatabaseById(uint id)
	{
		return base.MaterializerFactory.MetadataCatalog.ServiceApplicationProxy.GetMethodInstanceById(id, performErrorCheck: false, base.MaterializerFactory.MetadataCatalog.PartitionId);
	}
}
