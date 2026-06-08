using System;
using System.Collections.Generic;
using System.Globalization;
using Microsoft.BusinessData;
using Microsoft.BusinessData.MetadataModel;
using Microsoft.SharePoint.BusinessData.Infrastructure;
using Microsoft.SharePoint.BusinessData.MetadataModel.Collections;
using Microsoft.SharePoint.BusinessData.Runtime;
using Microsoft.SharePoint.BusinessData.SharedService;
using Microsoft.SharePoint.Diagnostics;

namespace Microsoft.SharePoint.BusinessData.MetadataModel.Static.DataAccess;

internal class FilterDescriptorMaterializer : AbstractMaterializer, IFilterDescriptorMaterializer, IMetadataObjectMaterializer, ICachedObjectMaterializer, ICachedRelationshipMaterializer, ICachedMaterializer
{
	protected override int MaxObjectCount => 25000;

	protected override Type InterfaceType => typeof(IFilterDescriptor);

	internal FilterDescriptorMaterializer(MaterializerFactory materializerFactory)
		: base(materializerFactory)
	{
	}

	public uint[] GetFilterDescriptorIdsForMethod(uint methodId)
	{
		//IL_007d: Unknown result type (might be due to invalid IL or missing references)
		FilterDescriptorStruct[] filterDescriptorsForMethod = base.MaterializerFactory.MetadataCatalog.ServiceApplicationProxy.GetFilterDescriptorsForMethod(methodId, base.MaterializerFactory.MetadataCatalog.PartitionId);
		if (filterDescriptorsForMethod.Length > 200)
		{
			throw new ExceededMetadataObjectLimitException(string.Format(CultureInfo.InvariantCulture, Resources.ResourceManager.GetString("ApplicationRegistry_Exception_FilterDescriptorMaterializer_cs0"), new object[2] { 200, InterfaceType.Name }), InterfaceType, 200, ExceptionHelper.Instance);
		}
		ULS.SendTraceTag(962998893u, ULSCat.msoulscat_SPS_BusinessData, ULSTraceLevel.Medium, "Queried {0} FilterDescriptor records for Method with Id '{1}'", filterDescriptorsForMethod.Length, methodId);
		uint[] array = new uint[filterDescriptorsForMethod.Length];
		ProcessRecordSet(array, filterDescriptorsForMethod);
		ValidateFilterDescriptorsForMethod(array);
		return array;
	}

	public FilterDescriptorCollection GetUserInputFilterDescriptorCollection(uint[] filterDescriptorIds)
	{
		//IL_0022: Unknown result type (might be due to invalid IL or missing references)
		//IL_0028: Expected O, but got Unknown
		//IL_0040: Unknown result type (might be due to invalid IL or missing references)
		//IL_0047: Invalid comparison between Unknown and I4
		//IL_004a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0051: Invalid comparison between Unknown and I4
		//IL_0054: Unknown result type (might be due to invalid IL or missing references)
		//IL_005b: Invalid comparison between Unknown and I4
		//IL_005e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0065: Invalid comparison between Unknown and I4
		FilterDescriptorCollection filterDescriptorCollection = new FilterDescriptorCollection(filterDescriptorIds.Length);
		AcquireCacheReadLock();
		try
		{
			foreach (uint id in filterDescriptorIds)
			{
				IFilterDescriptor val = (IFilterDescriptor)GetByIdInternal(id);
				if (val.FilterType.IsSubclassOf(typeof(UserInputFilter)) || (int)val.Type == 16 || (int)val.Type == 15 || (int)val.Type == 17 || (int)val.Type == 18)
				{
					filterDescriptorCollection.Add(val);
				}
			}
			return filterDescriptorCollection;
		}
		finally
		{
			ReleaseCacheReadLock();
		}
	}

	public FilterDescriptorCollection GetSystemFilterDescriptorCollection(uint[] filterDescriptorIds)
	{
		//IL_0022: Unknown result type (might be due to invalid IL or missing references)
		//IL_0028: Expected O, but got Unknown
		FilterDescriptorCollection filterDescriptorCollection = new FilterDescriptorCollection(filterDescriptorIds.Length);
		AcquireCacheReadLock();
		try
		{
			foreach (uint id in filterDescriptorIds)
			{
				IFilterDescriptor val = (IFilterDescriptor)GetByIdInternal(id);
				if (val.FilterType.IsSubclassOf(typeof(SystemFilter)))
				{
					filterDescriptorCollection.Add(val);
				}
			}
			return filterDescriptorCollection;
		}
		finally
		{
			ReleaseCacheReadLock();
		}
	}

	public FilterDescriptorCollection GetAllFilterDescriptorCollection(uint[] filterDescriptorIds)
	{
		//IL_0022: Unknown result type (might be due to invalid IL or missing references)
		//IL_0028: Expected O, but got Unknown
		FilterDescriptorCollection filterDescriptorCollection = new FilterDescriptorCollection(filterDescriptorIds.Length);
		AcquireCacheReadLock();
		try
		{
			foreach (uint id in filterDescriptorIds)
			{
				IFilterDescriptor t = (IFilterDescriptor)GetByIdInternal(id);
				filterDescriptorCollection.Add(t);
			}
			return filterDescriptorCollection;
		}
		finally
		{
			ReleaseCacheReadLock();
		}
	}

	protected void ValidateFilterDescriptorsForMethod(uint[] filterDescriptorIds)
	{
		//IL_0041: Unknown result type (might be due to invalid IL or missing references)
		AcquireCacheReadLock();
		try
		{
			IDictionary<string, string> dictionary = new Dictionary<string, string>(filterDescriptorIds.Length);
			foreach (uint id in filterDescriptorIds)
			{
				FilterDescriptor filterDescriptor = (FilterDescriptor)GetByIdInternal(id);
				if (dictionary.ContainsKey(filterDescriptor.Name))
				{
					throw new DuplicateMetadataObjectException((IMetadataObject)(object)filterDescriptor, "Name", ExceptionHelper.Instance);
				}
				dictionary[filterDescriptor.Name] = filterDescriptor.Name;
			}
		}
		finally
		{
			ReleaseCacheReadLock();
		}
	}

	protected override MetadataObjectStruct LoadMetdataObjectStructFromDatabaseById(uint id)
	{
		return base.MaterializerFactory.MetadataCatalog.ServiceApplicationProxy.GetFilterDescriptorById(id, performErrorCheck: false, base.MaterializerFactory.MetadataCatalog.PartitionId);
	}
}
