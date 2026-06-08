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
	// Token: 0x02003828 RID: 14376
	internal class IdentifierMaterializer : AbstractMaterializer, IIdentifierMaterializer, IMetadataObjectMaterializer, ICachedObjectMaterializer, ICachedRelationshipMaterializer, ICachedMaterializer
	{
		// Token: 0x060212A6 RID: 135846 RVA: 0x00B81AFE File Offset: 0x00B7FCFE
		internal IdentifierMaterializer(MaterializerFactory materializerFactory)
			: base(materializerFactory)
		{
		}

		// Token: 0x1700A7F7 RID: 42999
		// (get) Token: 0x060212A7 RID: 135847 RVA: 0x00B81B07 File Offset: 0x00B7FD07
		protected override int MaxObjectCount
		{
			get
			{
				return 5000;
			}
		}

		// Token: 0x060212A8 RID: 135848 RVA: 0x00B81B10 File Offset: 0x00B7FD10
		public uint[] GetIdentifierIdsForEntity(uint entityId)
		{
			IdentifierStruct[] identifiersForEntity = base.MaterializerFactory.MetadataCatalog.ServiceApplicationProxy.GetIdentifiersForEntity(entityId, base.MaterializerFactory.MetadataCatalog.PartitionId);
			if (identifiersForEntity.Length > 20)
			{
				throw new ExceededMetadataObjectLimitException(string.Format(CultureInfo.InvariantCulture, Resources.ResourceManager.GetString("ApplicationRegistry_Exception_IdentifierMaterializer_cs0"), new object[]
				{
					20,
					this.InterfaceType.Name
				}), this.InterfaceType, 20, ExceptionHelper.Instance);
			}
			ULS.SendTraceTag(962998895U, ULSCat.msoulscat_SPS_BusinessData, ULSTraceLevel.Medium, "Queried {0} Identifier records for Entity with Id '{1}'", new object[] { identifiersForEntity.Length, entityId });
			uint[] array = new uint[identifiersForEntity.Length];
			this.ProcessRecordSet(array, identifiersForEntity);
			this.ValidateIdentifiersForEntity(array);
			return array;
		}

		// Token: 0x060212A9 RID: 135849 RVA: 0x00B81BE4 File Offset: 0x00B7FDE4
		public IdentifierCollection GetIdentifierCollection(uint[] identifierIds)
		{
			IdentifierCollection identifierCollection = new IdentifierCollection(identifierIds.Length);
			base.AcquireCacheReadLock();
			try
			{
				foreach (uint num in identifierIds)
				{
					IIdentifier identifier = (IIdentifier)this.GetByIdInternal(num);
					identifierCollection.Add(identifier);
				}
			}
			finally
			{
				base.ReleaseCacheReadLock();
			}
			return identifierCollection;
		}

		// Token: 0x060212AA RID: 135850 RVA: 0x00B81C48 File Offset: 0x00B7FE48
		protected void ValidateIdentifiersForEntity(uint[] identifierIds)
		{
			base.AcquireCacheReadLock();
			try
			{
				IDictionary<string, string> dictionary = new Dictionary<string, string>(identifierIds.Length);
				uint num = 0U;
				foreach (uint num2 in identifierIds)
				{
					Identifier identifier = (Identifier)this.GetByIdInternal(num2);
					if (dictionary.ContainsKey(identifier.Name))
					{
						throw new DuplicateMetadataObjectException(identifier, "Name", ExceptionHelper.Instance);
					}
					dictionary[identifier.Name] = identifier.Name;
					if ((uint)identifier.OrdinalNumber != num)
					{
						throw new InvalidMetadataObjectException(identifier, "OrdinalNumber", ExceptionHelper.Instance);
					}
					num += 1U;
				}
			}
			finally
			{
				base.ReleaseCacheReadLock();
			}
		}

		// Token: 0x060212AB RID: 135851 RVA: 0x00B81CF8 File Offset: 0x00B7FEF8
		protected override MetadataObjectStruct LoadMetdataObjectStructFromDatabaseById(uint id)
		{
			return base.MaterializerFactory.MetadataCatalog.ServiceApplicationProxy.GetIdentifierById(id, false, base.MaterializerFactory.MetadataCatalog.PartitionId);
		}

		// Token: 0x1700A7F8 RID: 43000
		// (get) Token: 0x060212AC RID: 135852 RVA: 0x00B81D21 File Offset: 0x00B7FF21
		protected override Type InterfaceType
		{
			get
			{
				return typeof(IIdentifierMaterializer);
			}
		}
	}
}
