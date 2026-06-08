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

namespace Microsoft.SharePoint.BusinessData.MetadataModel.Static.DataAccess
{
	// Token: 0x02003825 RID: 14373
	internal class FilterDescriptorMaterializer : AbstractMaterializer, IFilterDescriptorMaterializer, IMetadataObjectMaterializer, ICachedObjectMaterializer, ICachedRelationshipMaterializer, ICachedMaterializer
	{
		// Token: 0x06021298 RID: 135832 RVA: 0x00B81458 File Offset: 0x00B7F658
		internal FilterDescriptorMaterializer(MaterializerFactory materializerFactory)
			: base(materializerFactory)
		{
		}

		// Token: 0x1700A7F5 RID: 42997
		// (get) Token: 0x06021299 RID: 135833 RVA: 0x00B81461 File Offset: 0x00B7F661
		protected override int MaxObjectCount
		{
			get
			{
				return 25000;
			}
		}

		// Token: 0x0602129A RID: 135834 RVA: 0x00B81468 File Offset: 0x00B7F668
		public uint[] GetFilterDescriptorIdsForMethod(uint methodId)
		{
			FilterDescriptorStruct[] filterDescriptorsForMethod = base.MaterializerFactory.MetadataCatalog.ServiceApplicationProxy.GetFilterDescriptorsForMethod(methodId, base.MaterializerFactory.MetadataCatalog.PartitionId);
			if (filterDescriptorsForMethod.Length > 200)
			{
				throw new ExceededMetadataObjectLimitException(string.Format(CultureInfo.InvariantCulture, Resources.ResourceManager.GetString("ApplicationRegistry_Exception_FilterDescriptorMaterializer_cs0"), new object[]
				{
					200,
					this.InterfaceType.Name
				}), this.InterfaceType, 200, ExceptionHelper.Instance);
			}
			ULS.SendTraceTag(962998893U, ULSCat.msoulscat_SPS_BusinessData, ULSTraceLevel.Medium, "Queried {0} FilterDescriptor records for Method with Id '{1}'", new object[] { filterDescriptorsForMethod.Length, methodId });
			uint[] array = new uint[filterDescriptorsForMethod.Length];
			this.ProcessRecordSet(array, filterDescriptorsForMethod);
			this.ValidateFilterDescriptorsForMethod(array);
			return array;
		}

		// Token: 0x0602129B RID: 135835 RVA: 0x00B81544 File Offset: 0x00B7F744
		public FilterDescriptorCollection GetUserInputFilterDescriptorCollection(uint[] filterDescriptorIds)
		{
			FilterDescriptorCollection filterDescriptorCollection = new FilterDescriptorCollection(filterDescriptorIds.Length);
			base.AcquireCacheReadLock();
			try
			{
				foreach (uint num in filterDescriptorIds)
				{
					IFilterDescriptor filterDescriptor = (IFilterDescriptor)this.GetByIdInternal(num);
					if (filterDescriptor.FilterType.IsSubclassOf(typeof(UserInputFilter)) || filterDescriptor.Type == FilterType.InputOutput || filterDescriptor.Type == FilterType.Output || filterDescriptor.Type == FilterType.Batching || filterDescriptor.Type == FilterType.BatchingTermination)
					{
						filterDescriptorCollection.Add(filterDescriptor);
					}
				}
			}
			finally
			{
				base.ReleaseCacheReadLock();
			}
			return filterDescriptorCollection;
		}

		// Token: 0x0602129C RID: 135836 RVA: 0x00B815E8 File Offset: 0x00B7F7E8
		public FilterDescriptorCollection GetSystemFilterDescriptorCollection(uint[] filterDescriptorIds)
		{
			FilterDescriptorCollection filterDescriptorCollection = new FilterDescriptorCollection(filterDescriptorIds.Length);
			base.AcquireCacheReadLock();
			try
			{
				foreach (uint num in filterDescriptorIds)
				{
					IFilterDescriptor filterDescriptor = (IFilterDescriptor)this.GetByIdInternal(num);
					if (filterDescriptor.FilterType.IsSubclassOf(typeof(SystemFilter)))
					{
						filterDescriptorCollection.Add(filterDescriptor);
					}
				}
			}
			finally
			{
				base.ReleaseCacheReadLock();
			}
			return filterDescriptorCollection;
		}

		// Token: 0x0602129D RID: 135837 RVA: 0x00B81664 File Offset: 0x00B7F864
		public FilterDescriptorCollection GetAllFilterDescriptorCollection(uint[] filterDescriptorIds)
		{
			FilterDescriptorCollection filterDescriptorCollection = new FilterDescriptorCollection(filterDescriptorIds.Length);
			base.AcquireCacheReadLock();
			try
			{
				foreach (uint num in filterDescriptorIds)
				{
					IFilterDescriptor filterDescriptor = (IFilterDescriptor)this.GetByIdInternal(num);
					filterDescriptorCollection.Add(filterDescriptor);
				}
			}
			finally
			{
				base.ReleaseCacheReadLock();
			}
			return filterDescriptorCollection;
		}

		// Token: 0x0602129E RID: 135838 RVA: 0x00B816C8 File Offset: 0x00B7F8C8
		protected void ValidateFilterDescriptorsForMethod(uint[] filterDescriptorIds)
		{
			base.AcquireCacheReadLock();
			try
			{
				IDictionary<string, string> dictionary = new Dictionary<string, string>(filterDescriptorIds.Length);
				foreach (uint num in filterDescriptorIds)
				{
					FilterDescriptor filterDescriptor = (FilterDescriptor)this.GetByIdInternal(num);
					if (dictionary.ContainsKey(filterDescriptor.Name))
					{
						throw new DuplicateMetadataObjectException(filterDescriptor, "Name", ExceptionHelper.Instance);
					}
					dictionary[filterDescriptor.Name] = filterDescriptor.Name;
				}
			}
			finally
			{
				base.ReleaseCacheReadLock();
			}
		}

		// Token: 0x0602129F RID: 135839 RVA: 0x00B81754 File Offset: 0x00B7F954
		protected override MetadataObjectStruct LoadMetdataObjectStructFromDatabaseById(uint id)
		{
			return base.MaterializerFactory.MetadataCatalog.ServiceApplicationProxy.GetFilterDescriptorById(id, false, base.MaterializerFactory.MetadataCatalog.PartitionId);
		}

		// Token: 0x1700A7F6 RID: 42998
		// (get) Token: 0x060212A0 RID: 135840 RVA: 0x00B8177D File Offset: 0x00B7F97D
		protected override Type InterfaceType
		{
			get
			{
				return typeof(IFilterDescriptor);
			}
		}
	}
}
