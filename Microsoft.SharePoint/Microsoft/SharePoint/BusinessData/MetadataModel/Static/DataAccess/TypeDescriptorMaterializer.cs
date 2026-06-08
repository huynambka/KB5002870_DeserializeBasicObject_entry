using System;
using System.Globalization;
using Microsoft.BusinessData;
using Microsoft.BusinessData.MetadataModel;
using Microsoft.SharePoint.BusinessData.Infrastructure;
using Microsoft.SharePoint.BusinessData.MetadataModel.Collections;
using Microsoft.SharePoint.BusinessData.SharedService;
using Microsoft.SharePoint.BusinessData.SharedService.Structs.ExtensionMethods;
using Microsoft.SharePoint.Diagnostics;

namespace Microsoft.SharePoint.BusinessData.MetadataModel.Static.DataAccess
{
	// Token: 0x0200383E RID: 14398
	internal class TypeDescriptorMaterializer : AbstractMaterializer, ITypeDescriptorMaterializer, IMetadataObjectMaterializer, ICachedObjectMaterializer, ICachedRelationshipMaterializer, ICachedMaterializer
	{
		// Token: 0x06021319 RID: 135961 RVA: 0x00B83F6A File Offset: 0x00B8216A
		internal TypeDescriptorMaterializer(MaterializerFactory materializerFactory)
			: base(materializerFactory)
		{
		}

		// Token: 0x1700A807 RID: 43015
		// (get) Token: 0x0602131A RID: 135962 RVA: 0x00B83F73 File Offset: 0x00B82173
		protected override int MaxObjectCount
		{
			get
			{
				return 500000;
			}
		}

		// Token: 0x0602131B RID: 135963 RVA: 0x00B83F7C File Offset: 0x00B8217C
		public uint GetRootTypeDescriptorId(uint parameterId)
		{
			TypeDescriptorStruct rootTypeDescriptorForParameter = base.MaterializerFactory.MetadataCatalog.ServiceApplicationProxy.GetRootTypeDescriptorForParameter(parameterId, base.MaterializerFactory.MetadataCatalog.PartitionId);
			if (rootTypeDescriptorForParameter == null)
			{
				throw new MetadataObjectNotFoundException(this.InterfaceType, "ParameterId=" + parameterId, ExceptionHelper.Instance);
			}
			TypeDescriptor typeDescriptor = (TypeDescriptor)rootTypeDescriptorForParameter.CreateShell(base.MaterializerFactory.MetadataCatalog);
			rootTypeDescriptorForParameter.GetBuilder().MaterializeInto(typeDescriptor, rootTypeDescriptorForParameter);
			return (uint)typeDescriptor.Id;
		}

		// Token: 0x0602131C RID: 135964 RVA: 0x00B84000 File Offset: 0x00B82200
		public uint[] GetChildTypeDescriptorIds(uint parentTypeDescriptorId)
		{
			TypeDescriptorStruct[] childTypeDescriptorsForTypeDescriptor = base.MaterializerFactory.MetadataCatalog.ServiceApplicationProxy.GetChildTypeDescriptorsForTypeDescriptor(parentTypeDescriptorId, base.MaterializerFactory.MetadataCatalog.PartitionId);
			if (childTypeDescriptorsForTypeDescriptor.Length > 300)
			{
				throw new ExceededMetadataObjectLimitException(string.Format(CultureInfo.InvariantCulture, Resources.ResourceManager.GetString("ApplicationRegistry_Exception_TypeDescriptorMaterializer_cs0"), new object[]
				{
					300,
					this.InterfaceType.Name
				}), this.InterfaceType, 300, ExceptionHelper.Instance);
			}
			ULS.SendTraceTag(962999089U, ULSCat.msoulscat_SPS_BusinessData, ULSTraceLevel.Medium, "Queried {0} TypeDescriptor records for TypeDescriptor with Id '{1}'", new object[] { childTypeDescriptorsForTypeDescriptor.Length, parentTypeDescriptorId });
			uint[] array = new uint[childTypeDescriptorsForTypeDescriptor.Length];
			this.ProcessRecordSet(array, childTypeDescriptorsForTypeDescriptor);
			this.ValidateChildTypeDescriptorsForParent(array, parentTypeDescriptorId);
			return array;
		}

		// Token: 0x0602131D RID: 135965 RVA: 0x00B840DC File Offset: 0x00B822DC
		public uint[] GetTypeDescriptorIdsForFilterDescriptor(uint filterDescriptorId)
		{
			TypeDescriptorStruct[] typeDescriptorsForFilterDescriptor = base.MaterializerFactory.MetadataCatalog.ServiceApplicationProxy.GetTypeDescriptorsForFilterDescriptor(filterDescriptorId, base.MaterializerFactory.MetadataCatalog.PartitionId);
			if (typeDescriptorsForFilterDescriptor.Length > 20)
			{
				throw new ExceededMetadataObjectLimitException(string.Format(CultureInfo.InvariantCulture, Resources.ResourceManager.GetString("ApplicationRegistry_Exception_TypeDescriptorMaterializer_cs0"), new object[]
				{
					300,
					this.InterfaceType.Name
				}), this.InterfaceType, 300, ExceptionHelper.Instance);
			}
			ULS.SendTraceTag(962999090U, ULSCat.msoulscat_SPS_BusinessData, ULSTraceLevel.Medium, "Queried {0} TypeDescriptor records for FilterDescriptor with Id '{1}'", new object[] { typeDescriptorsForFilterDescriptor.Length, filterDescriptorId });
			uint[] array = new uint[typeDescriptorsForFilterDescriptor.Length];
			this.ProcessRecordSet(array, typeDescriptorsForFilterDescriptor);
			return array;
		}

		// Token: 0x0602131E RID: 135966 RVA: 0x00B841B0 File Offset: 0x00B823B0
		public TypeDescriptorCollection GetTypeDescriptorCollection(uint[] typeDescriptorIds)
		{
			TypeDescriptorCollection typeDescriptorCollection = new TypeDescriptorCollection(typeDescriptorIds.Length);
			base.AcquireCacheReadLock();
			try
			{
				foreach (uint num in typeDescriptorIds)
				{
					ITypeDescriptor typeDescriptor = (ITypeDescriptor)this.GetByIdInternal(num);
					typeDescriptorCollection.Add(typeDescriptor);
				}
			}
			finally
			{
				base.ReleaseCacheReadLock();
			}
			return typeDescriptorCollection;
		}

		// Token: 0x0602131F RID: 135967 RVA: 0x00B84214 File Offset: 0x00B82414
		protected void ValidateChildTypeDescriptorsForParent(uint[] childTypeDescriptorIds, uint parentTypeDescriptorId)
		{
			IParameter parameter = ((TypeDescriptor)base.MaterializerFactory.CreateTypeDescriptorMaterializer().GetById(parentTypeDescriptorId)).GetParameter();
			base.AcquireCacheReadLock();
			try
			{
				foreach (uint num in childTypeDescriptorIds)
				{
					TypeDescriptor typeDescriptor = (TypeDescriptor)this.GetByIdInternal(num);
					if (typeDescriptor.GetParameter().Id != parameter.Id)
					{
						throw new InvalidMetadataObjectException(typeDescriptor, "Parameter", ExceptionHelper.Instance);
					}
				}
			}
			finally
			{
				base.ReleaseCacheReadLock();
			}
		}

		// Token: 0x06021320 RID: 135968 RVA: 0x00B842A8 File Offset: 0x00B824A8
		protected override MetadataObjectStruct LoadMetdataObjectStructFromDatabaseById(uint id)
		{
			return base.MaterializerFactory.MetadataCatalog.ServiceApplicationProxy.GetTypeDescriptorById(id, false, base.MaterializerFactory.MetadataCatalog.PartitionId);
		}

		// Token: 0x1700A808 RID: 43016
		// (get) Token: 0x06021321 RID: 135969 RVA: 0x00B842D1 File Offset: 0x00B824D1
		protected override Type InterfaceType
		{
			get
			{
				return typeof(ITypeDescriptor);
			}
		}
	}
}
