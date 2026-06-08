using System;
using System.Collections;
using System.Collections.Specialized;
using System.Globalization;
using Microsoft.BusinessData;
using Microsoft.BusinessData.MetadataModel;
using Microsoft.SharePoint.BusinessData.Administration;
using Microsoft.SharePoint.BusinessData.Infrastructure;
using Microsoft.SharePoint.BusinessData.SharedService;

namespace Microsoft.SharePoint.BusinessData.MetadataModel.Static.DataAccess
{
	// Token: 0x0200381F RID: 14367
	internal class DefaultValueMaterializer : IDefaultValueMaterializer
	{
		// Token: 0x06021270 RID: 135792 RVA: 0x00B80919 File Offset: 0x00B7EB19
		internal DefaultValueMaterializer(MaterializerFactory materializerFactory)
		{
			this.materializerFactory = materializerFactory;
		}

		// Token: 0x1700A7F0 RID: 42992
		// (get) Token: 0x06021271 RID: 135793 RVA: 0x00B80928 File Offset: 0x00B7EB28
		public uint CacheInvalidationStamp
		{
			get
			{
				return this.cacheInvalidateStamp;
			}
		}

		// Token: 0x06021272 RID: 135794 RVA: 0x00B80930 File Offset: 0x00B7EB30
		public void InvalidateCachedRelationships()
		{
			if (this.cacheInvalidateStamp < 4294967295U)
			{
				this.cacheInvalidateStamp += 1U;
				return;
			}
			this.cacheInvalidateStamp = 0U;
		}

		// Token: 0x06021273 RID: 135795 RVA: 0x00B80954 File Offset: 0x00B7EB54
		public IDictionary GetDefaultValuesForTypeDescriptor(uint typeDescriptorId)
		{
			IDictionary dictionary = new HybridDictionary();
			DefaultValueStruct[] array = null;
			try
			{
				array = this.materializerFactory.MetadataCatalog.ServiceApplicationProxy.GetDefaultValuesForTypeDescriptor(typeDescriptorId, this.materializerFactory.MetadataCatalog.PartitionId);
			}
			catch (Microsoft.SharePoint.BusinessData.Administration.MetadataObjectNotFoundException ex)
			{
				throw new Microsoft.BusinessData.MetadataModel.MetadataObjectNotFoundException(ex.MetadataObjectType, ex.SearchCriteria, ExceptionHelper.Instance);
			}
			catch (Microsoft.SharePoint.BusinessData.Administration.InvalidMetadataObjectException)
			{
				throw new Microsoft.BusinessData.MetadataModel.InvalidMetadataObjectException(this.materializerFactory.CreateTypeDescriptorMaterializer().GetById(typeDescriptorId), "DefaultValue", ExceptionHelper.Instance);
			}
			if (array.Length > 15)
			{
				throw new Microsoft.BusinessData.MetadataModel.ExceededMetadataObjectLimitException(string.Format(CultureInfo.InvariantCulture, Resources.ResourceManager.GetString("ApplicationRegistry_Exception_DefaultValueMaterializer_cs2"), new object[] { typeDescriptorId, 15 }));
			}
			for (int i = 0; i < array.Length; i++)
			{
				Microsoft.SharePoint.BusinessData.MetadataModel.Static.TypeDescriptor typeDescriptor = (Microsoft.SharePoint.BusinessData.MetadataModel.Static.TypeDescriptor)this.materializerFactory.CreateTypeDescriptorMaterializer().GetById(array[i].TypeDescriptorId);
				dictionary[array[i].MethodInstanceId] = array[i].GetValue(typeDescriptor.GetParameter().TypeReflector, typeDescriptor);
			}
			return dictionary;
		}

		// Token: 0x0401AE51 RID: 110161
		private uint cacheInvalidateStamp;

		// Token: 0x0401AE52 RID: 110162
		private MaterializerFactory materializerFactory;
	}
}
