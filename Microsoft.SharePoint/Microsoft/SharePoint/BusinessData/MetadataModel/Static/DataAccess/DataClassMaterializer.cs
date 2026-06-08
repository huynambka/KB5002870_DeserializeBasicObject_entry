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

namespace Microsoft.SharePoint.BusinessData.MetadataModel.Static.DataAccess
{
	// Token: 0x0200381D RID: 14365
	internal class DataClassMaterializer : AbstractMaterializer, IDataClassMaterializer, IMetadataObjectMaterializer, ICachedObjectMaterializer, ICachedRelationshipMaterializer, ICachedMaterializer
	{
		// Token: 0x06021265 RID: 135781 RVA: 0x00B80680 File Offset: 0x00B7E880
		internal DataClassMaterializer(MaterializerFactory materializerFactory)
			: base(materializerFactory)
		{
		}

		// Token: 0x06021266 RID: 135782 RVA: 0x00B8068C File Offset: 0x00B7E88C
		public override MetadataObject GetById(uint id)
		{
			MetadataObject byId = base.GetById(id);
			DataClass dataClass = byId as DataClass;
			if (dataClass.Active)
			{
				return dataClass;
			}
			throw new MetadataObjectNotFoundException(this.InterfaceType, "Id=" + id, ExceptionHelper.Instance);
		}

		// Token: 0x06021267 RID: 135783 RVA: 0x00B806D4 File Offset: 0x00B7E8D4
		public uint[] GetDataClassIdsForSystem(uint lobSystemId)
		{
			MetadataObjectStruct[] dataClassesForSystem = base.MaterializerFactory.MetadataCatalog.ServiceApplicationProxy.GetDataClassesForSystem(lobSystemId, true, base.MaterializerFactory.MetadataCatalog.PartitionId);
			if (dataClassesForSystem.Length > 500)
			{
				throw new ExceededMetadataObjectLimitException(string.Format(CultureInfo.InvariantCulture, Resources.ResourceManager.GetString("ApplicationRegistry_Exception_DataClassMaterializer_cs0"), new object[]
				{
					500,
					this.InterfaceType.Name
				}), this.InterfaceType, 500, ExceptionHelper.Instance);
			}
			ULS.SendTraceTag(962998887U, ULSCat.msoulscat_SPS_BusinessData, ULSTraceLevel.Medium, "Queried {0} DataClass records for LobSystem with Id '{1}'", new object[] { dataClassesForSystem.Length, lobSystemId });
			uint[] array = new uint[dataClassesForSystem.Length];
			this.ProcessRecordSet(array, dataClassesForSystem);
			this.ValidateDataClassesForSystem(array);
			return array;
		}

		// Token: 0x06021268 RID: 135784 RVA: 0x00B807B0 File Offset: 0x00B7E9B0
		public NamespacedDataClassDictionaryDictionary GetNamedDataClassDictionary(uint[] dataClassIds)
		{
			NamespacedDataClassDictionaryDictionary namespacedDataClassDictionaryDictionary = new NamespacedDataClassDictionaryDictionary(dataClassIds.Length);
			base.AcquireCacheReadLock();
			try
			{
				foreach (uint num in dataClassIds)
				{
					DataClass dataClass = (DataClass)this.GetByIdInternal(num);
					INamedDataClassDictionary namedDataClassDictionary = null;
					namespacedDataClassDictionaryDictionary.TryGetValue(dataClass.Namespace, out namedDataClassDictionary);
					if (namedDataClassDictionary == null)
					{
						namedDataClassDictionary = new NamedDataClassDictionary(5);
						namespacedDataClassDictionaryDictionary.Set(dataClass.Namespace, namedDataClassDictionary);
					}
					((NamedDataClassDictionary)namedDataClassDictionary).Set(dataClass.Name, dataClass);
				}
			}
			finally
			{
				base.ReleaseCacheReadLock();
			}
			return namespacedDataClassDictionaryDictionary;
		}

		// Token: 0x1700A7ED RID: 42989
		// (get) Token: 0x06021269 RID: 135785 RVA: 0x00B8084C File Offset: 0x00B7EA4C
		protected override int MaxObjectCount
		{
			get
			{
				return 5000;
			}
		}

		// Token: 0x0602126A RID: 135786 RVA: 0x00B80854 File Offset: 0x00B7EA54
		protected virtual void ValidateDataClassesForSystem(uint[] dataClassIds)
		{
			base.AcquireCacheReadLock();
			try
			{
				IDictionary<string, string> dictionary = new Dictionary<string, string>(dataClassIds.Length);
				foreach (uint num in dataClassIds)
				{
					DataClass dataClass = (DataClass)this.GetByIdInternal(num);
					if (dictionary.ContainsKey(dataClass.Name))
					{
						throw new DuplicateMetadataObjectException(dataClass, "Name", ExceptionHelper.Instance);
					}
					dictionary[dataClass.Name] = dataClass.Name;
				}
			}
			finally
			{
				base.ReleaseCacheReadLock();
			}
		}

		// Token: 0x0602126B RID: 135787 RVA: 0x00B808E4 File Offset: 0x00B7EAE4
		protected override MetadataObjectStruct LoadMetdataObjectStructFromDatabaseById(uint id)
		{
			return base.MaterializerFactory.MetadataCatalog.ServiceApplicationProxy.GetDataClassById(id, false, base.MaterializerFactory.MetadataCatalog.PartitionId);
		}

		// Token: 0x1700A7EE RID: 42990
		// (get) Token: 0x0602126C RID: 135788 RVA: 0x00B8090D File Offset: 0x00B7EB0D
		protected override Type InterfaceType
		{
			get
			{
				return typeof(IDataClass);
			}
		}
	}
}
