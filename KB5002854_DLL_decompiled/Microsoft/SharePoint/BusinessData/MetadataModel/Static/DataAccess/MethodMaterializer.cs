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

internal class MethodMaterializer : AbstractMaterializer, IMethodMaterializer, IMetadataObjectMaterializer, ICachedObjectMaterializer, ICachedRelationshipMaterializer, ICachedMaterializer
{
	protected override int MaxObjectCount => 25000;

	protected override Type InterfaceType => typeof(IMethod);

	internal MethodMaterializer(MaterializerFactory materializerFactory)
		: base(materializerFactory)
	{
	}

	public uint[] GetMethodIdsForDataClass(uint dataClassId)
	{
		//IL_0074: Unknown result type (might be due to invalid IL or missing references)
		MetadataObjectStruct[] methodsForDataClass = base.MaterializerFactory.MetadataCatalog.ServiceApplicationProxy.GetMethodsForDataClass(dataClassId, base.MaterializerFactory.MetadataCatalog.PartitionId);
		if (methodsForDataClass.Length > 50)
		{
			throw new ExceededMetadataObjectLimitException(string.Format(CultureInfo.InvariantCulture, Resources.ResourceManager.GetString("ApplicationRegistry_Exception_MethodMaterializer_cs0"), new object[2] { 50, InterfaceType.Name }), InterfaceType, 50, ExceptionHelper.Instance);
		}
		ULS.SendTraceTag(962998904u, ULSCat.msoulscat_SPS_BusinessData, ULSTraceLevel.Medium, "Queried {0} Method records for DataClass with Id '{1}'", methodsForDataClass.Length, dataClassId);
		uint[] array = new uint[methodsForDataClass.Length];
		ProcessRecordSet(array, methodsForDataClass);
		ValidateMethodsForDataClass(array);
		return array;
	}

	public NamedMethodDictionary GetNamedMethodDictionary(uint[] methodIds)
	{
		//IL_0022: Unknown result type (might be due to invalid IL or missing references)
		//IL_0028: Expected O, but got Unknown
		NamedMethodDictionary namedMethodDictionary = new NamedMethodDictionary(methodIds.Length);
		AcquireCacheReadLock();
		try
		{
			foreach (uint id in methodIds)
			{
				IMethod val = (IMethod)GetByIdInternal(id);
				namedMethodDictionary.Set(((IMetadataStruct)val).Name, val);
			}
			return namedMethodDictionary;
		}
		finally
		{
			ReleaseCacheReadLock();
		}
	}

	protected void ValidateMethodsForDataClass(uint[] methodIds)
	{
		//IL_0055: Unknown result type (might be due to invalid IL or missing references)
		AcquireCacheReadLock();
		try
		{
			IDictionary<string, string> dictionary = new Dictionary<string, string>(methodIds.Length);
			foreach (uint id in methodIds)
			{
				Method method = (Method)GetByIdInternal(id);
				if (!dictionary.ContainsKey(method.Name))
				{
					dictionary[method.Name] = method.Name;
					continue;
				}
				throw new DuplicateMetadataObjectException((IMetadataObject)(object)method, "Name", ExceptionHelper.Instance);
			}
		}
		finally
		{
			ReleaseCacheReadLock();
		}
	}

	protected override MetadataObjectStruct LoadMetdataObjectStructFromDatabaseById(uint id)
	{
		return base.MaterializerFactory.MetadataCatalog.ServiceApplicationProxy.GetMethodById(id, performErrorCheck: false, base.MaterializerFactory.MetadataCatalog.PartitionId);
	}
}
