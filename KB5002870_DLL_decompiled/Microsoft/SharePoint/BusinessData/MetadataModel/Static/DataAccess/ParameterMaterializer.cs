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

internal class ParameterMaterializer : AbstractMaterializer, IParameterMaterializer, IMetadataObjectMaterializer, ICachedObjectMaterializer, ICachedRelationshipMaterializer, ICachedMaterializer
{
	protected override int MaxObjectCount => 100000;

	protected override Type InterfaceType => typeof(IParameter);

	internal ParameterMaterializer(MaterializerFactory materializerFactory)
		: base(materializerFactory)
	{
	}

	public uint[] GetParameterIdsForMethod(uint methodId)
	{
		//IL_007d: Unknown result type (might be due to invalid IL or missing references)
		ParameterStruct[] parametersForMethod = base.MaterializerFactory.MetadataCatalog.ServiceApplicationProxy.GetParametersForMethod(methodId, base.MaterializerFactory.MetadataCatalog.PartitionId);
		if (parametersForMethod.Length > 255)
		{
			throw new ExceededMetadataObjectLimitException(string.Format(CultureInfo.InvariantCulture, Resources.ResourceManager.GetString("ApplicationRegistry_Exception_ParameterMaterializer_cs0"), new object[2] { 255, InterfaceType.Name }), InterfaceType, 255, ExceptionHelper.Instance);
		}
		ULS.SendTraceTag(962998906u, ULSCat.msoulscat_SPS_BusinessData, ULSTraceLevel.Medium, "Queried {0} Parameter records for Method with Id '{1}'", parametersForMethod.Length, methodId);
		uint[] array = new uint[parametersForMethod.Length];
		ProcessRecordSet(array, parametersForMethod);
		ValidateParametersForMethod(array);
		return array;
	}

	public ParameterCollection GetParameterCollection(uint[] parameterIds)
	{
		//IL_0022: Unknown result type (might be due to invalid IL or missing references)
		//IL_0028: Expected O, but got Unknown
		ParameterCollection parameterCollection = new ParameterCollection(parameterIds.Length);
		AcquireCacheReadLock();
		try
		{
			foreach (uint id in parameterIds)
			{
				IParameter t = (IParameter)GetByIdInternal(id);
				parameterCollection.Add(t);
			}
			return parameterCollection;
		}
		finally
		{
			ReleaseCacheReadLock();
		}
	}

	public ParameterCollection GetInputParameterCollection(uint[] parameterIds)
	{
		//IL_0022: Unknown result type (might be due to invalid IL or missing references)
		//IL_0028: Expected O, but got Unknown
		//IL_0029: Unknown result type (might be due to invalid IL or missing references)
		//IL_002f: Invalid comparison between Unknown and I4
		ParameterCollection parameterCollection = new ParameterCollection(parameterIds.Length);
		AcquireCacheReadLock();
		try
		{
			foreach (uint id in parameterIds)
			{
				IParameter val = (IParameter)GetByIdInternal(id);
				if ((int)val.Direction != 4)
				{
					parameterCollection.Add(val);
				}
			}
			return parameterCollection;
		}
		finally
		{
			ReleaseCacheReadLock();
		}
	}

	protected virtual void ValidateParametersForMethod(uint[] parameterIds)
	{
		//IL_0059: Unknown result type (might be due to invalid IL or missing references)
		//IL_0060: Unknown result type (might be due to invalid IL or missing references)
		//IL_0066: Invalid comparison between Unknown and I4
		//IL_0076: Unknown result type (might be due to invalid IL or missing references)
		AcquireCacheReadLock();
		try
		{
			bool flag = false;
			IDictionary<uint, uint> dictionary = new Dictionary<uint, uint>(parameterIds.Length);
			foreach (uint id in parameterIds)
			{
				Parameter parameter = (Parameter)GetByIdInternal(id);
				if (!dictionary.ContainsKey(parameter.OrdinalNumber))
				{
					dictionary[parameter.OrdinalNumber] = parameter.OrdinalNumber;
					if ((int)parameter.Direction == 4)
					{
						if (flag)
						{
							throw new DuplicateMetadataObjectException((IMetadataObject)(object)parameter, "Direction", ExceptionHelper.Instance);
						}
						flag = true;
					}
					continue;
				}
				throw new DuplicateMetadataObjectException((IMetadataObject)(object)parameter, "OrdinalNumber", ExceptionHelper.Instance);
			}
		}
		finally
		{
			ReleaseCacheReadLock();
		}
	}

	protected override MetadataObjectStruct LoadMetdataObjectStructFromDatabaseById(uint id)
	{
		return base.MaterializerFactory.MetadataCatalog.ServiceApplicationProxy.GetParameterById(id, performErrorCheck: false, base.MaterializerFactory.MetadataCatalog.PartitionId);
	}
}
