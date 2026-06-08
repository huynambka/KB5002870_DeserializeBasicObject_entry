using System;
using System.Collections.Generic;
using System.Globalization;
using Microsoft.BusinessData;
using Microsoft.BusinessData.MetadataModel;
using Microsoft.SharePoint.BusinessData.Infrastructure;
using Microsoft.SharePoint.BusinessData.MetadataModel.Collections;
using Microsoft.SharePoint.BusinessData.SharedService;
using Microsoft.SharePoint.Diagnostics;

namespace Microsoft.SharePoint.BusinessData.MetadataModel.Static.DataAccess
{
	// Token: 0x02003839 RID: 14393
	internal class MethodMaterializer : AbstractMaterializer, IMethodMaterializer, IMetadataObjectMaterializer, ICachedObjectMaterializer, ICachedRelationshipMaterializer, ICachedMaterializer
	{
		// Token: 0x060212FF RID: 135935 RVA: 0x00B833B9 File Offset: 0x00B815B9
		internal MethodMaterializer(MaterializerFactory materializerFactory)
			: base(materializerFactory)
		{
		}

		// Token: 0x1700A802 RID: 43010
		// (get) Token: 0x06021300 RID: 135936 RVA: 0x00B833C2 File Offset: 0x00B815C2
		protected override int MaxObjectCount
		{
			get
			{
				return 25000;
			}
		}

		// Token: 0x06021301 RID: 135937 RVA: 0x00B833CC File Offset: 0x00B815CC
		public uint[] GetMethodIdsForDataClass(uint dataClassId)
		{
			MetadataObjectStruct[] methodsForDataClass = base.MaterializerFactory.MetadataCatalog.ServiceApplicationProxy.GetMethodsForDataClass(dataClassId, base.MaterializerFactory.MetadataCatalog.PartitionId);
			if (methodsForDataClass.Length > 50)
			{
				throw new ExceededMetadataObjectLimitException(string.Format(CultureInfo.InvariantCulture, Resources.ResourceManager.GetString("ApplicationRegistry_Exception_MethodMaterializer_cs0"), new object[]
				{
					50,
					this.InterfaceType.Name
				}), this.InterfaceType, 50, ExceptionHelper.Instance);
			}
			ULS.SendTraceTag(962998904U, ULSCat.msoulscat_SPS_BusinessData, ULSTraceLevel.Medium, "Queried {0} Method records for DataClass with Id '{1}'", new object[] { methodsForDataClass.Length, dataClassId });
			uint[] array = new uint[methodsForDataClass.Length];
			this.ProcessRecordSet(array, methodsForDataClass);
			this.ValidateMethodsForDataClass(array);
			return array;
		}

		// Token: 0x06021302 RID: 135938 RVA: 0x00B834A0 File Offset: 0x00B816A0
		public NamedMethodDictionary GetNamedMethodDictionary(uint[] methodIds)
		{
			NamedMethodDictionary namedMethodDictionary = new NamedMethodDictionary(methodIds.Length);
			base.AcquireCacheReadLock();
			try
			{
				foreach (uint num in methodIds)
				{
					IMethod method = (IMethod)this.GetByIdInternal(num);
					namedMethodDictionary.Set(method.Name, method);
				}
			}
			finally
			{
				base.ReleaseCacheReadLock();
			}
			return namedMethodDictionary;
		}

		// Token: 0x06021303 RID: 135939 RVA: 0x00B8350C File Offset: 0x00B8170C
		protected void ValidateMethodsForDataClass(uint[] methodIds)
		{
			base.AcquireCacheReadLock();
			try
			{
				IDictionary<string, string> dictionary = new Dictionary<string, string>(methodIds.Length);
				foreach (uint num in methodIds)
				{
					Method method = (Method)this.GetByIdInternal(num);
					if (dictionary.ContainsKey(method.Name))
					{
						throw new DuplicateMetadataObjectException(method, "Name", ExceptionHelper.Instance);
					}
					dictionary[method.Name] = method.Name;
				}
			}
			finally
			{
				base.ReleaseCacheReadLock();
			}
		}

		// Token: 0x06021304 RID: 135940 RVA: 0x00B8359C File Offset: 0x00B8179C
		protected override MetadataObjectStruct LoadMetdataObjectStructFromDatabaseById(uint id)
		{
			return base.MaterializerFactory.MetadataCatalog.ServiceApplicationProxy.GetMethodById(id, false, base.MaterializerFactory.MetadataCatalog.PartitionId);
		}

		// Token: 0x1700A803 RID: 43011
		// (get) Token: 0x06021305 RID: 135941 RVA: 0x00B835C5 File Offset: 0x00B817C5
		protected override Type InterfaceType
		{
			get
			{
				return typeof(IMethod);
			}
		}
	}
}
