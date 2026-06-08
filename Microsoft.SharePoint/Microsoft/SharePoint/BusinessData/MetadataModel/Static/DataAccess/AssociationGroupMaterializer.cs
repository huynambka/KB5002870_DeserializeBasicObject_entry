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
	// Token: 0x02003818 RID: 14360
	internal class AssociationGroupMaterializer : AbstractMaterializer, IAssociationGroupMaterializer, IMetadataObjectMaterializer, ICachedObjectMaterializer, ICachedRelationshipMaterializer, ICachedMaterializer
	{
		// Token: 0x06021242 RID: 135746 RVA: 0x00B7FDCC File Offset: 0x00B7DFCC
		internal AssociationGroupMaterializer(MaterializerFactory materializerFactory)
			: base(materializerFactory)
		{
		}

		// Token: 0x1700A7E7 RID: 42983
		// (get) Token: 0x06021243 RID: 135747 RVA: 0x00B7FDD5 File Offset: 0x00B7DFD5
		protected override int MaxObjectCount
		{
			get
			{
				return 15000;
			}
		}

		// Token: 0x06021244 RID: 135748 RVA: 0x00B7FDDC File Offset: 0x00B7DFDC
		public uint[] GetAssociationGroupIdsForEntityId(uint entityId)
		{
			MetadataObjectStruct[] associationGroupsForEntity = base.MaterializerFactory.MetadataCatalog.ServiceApplicationProxy.GetAssociationGroupsForEntity(entityId, base.MaterializerFactory.MetadataCatalog.PartitionId);
			if (associationGroupsForEntity.Length > 100)
			{
				throw new ExceededMetadataObjectLimitException(string.Format(CultureInfo.InvariantCulture, Resources.ResourceManager.GetString("ApplicationRegistry_Exception_AssociationGroupMaterializer_cs0"), new object[]
				{
					100,
					this.InterfaceType.Name
				}), this.InterfaceType, 100, ExceptionHelper.Instance);
			}
			ULS.SendTraceTag(1647866229U, ULSCat.msoulscat_SPS_BusinessData, ULSTraceLevel.Medium, "Queried {0} AssociationGroup records for Entity with Id '{1}'", new object[] { associationGroupsForEntity.Length, entityId });
			uint[] array = new uint[associationGroupsForEntity.Length];
			this.ProcessRecordSet(array, associationGroupsForEntity);
			this.ValidateAssociationGroupsForEntity(array);
			return array;
		}

		// Token: 0x06021245 RID: 135749 RVA: 0x00B7FEB0 File Offset: 0x00B7E0B0
		public NamedAssociationGroupDictionary GetNamedAssociationGroupDictionary(uint[] associationGroupIds)
		{
			NamedAssociationGroupDictionary namedAssociationGroupDictionary = new NamedAssociationGroupDictionary(associationGroupIds.Length);
			base.AcquireCacheReadLock();
			try
			{
				foreach (uint num in associationGroupIds)
				{
					IAssociationGroup associationGroup = (IAssociationGroup)this.GetByIdInternal(num);
					namedAssociationGroupDictionary.Set(associationGroup.Name, associationGroup);
				}
			}
			finally
			{
				base.ReleaseCacheReadLock();
			}
			return namedAssociationGroupDictionary;
		}

		// Token: 0x06021246 RID: 135750 RVA: 0x00B7FF1C File Offset: 0x00B7E11C
		protected void ValidateAssociationGroupsForEntity(uint[] associationGroupIds)
		{
			base.AcquireCacheReadLock();
			try
			{
				IDictionary<string, string> dictionary = new Dictionary<string, string>(associationGroupIds.Length);
				foreach (uint num in associationGroupIds)
				{
					AssociationGroup associationGroup = (AssociationGroup)this.GetByIdInternal(num);
					if (dictionary.ContainsKey(associationGroup.Name))
					{
						throw new DuplicateMetadataObjectException(associationGroup, "Name", ExceptionHelper.Instance);
					}
					dictionary[associationGroup.Name] = associationGroup.Name;
				}
			}
			finally
			{
				base.ReleaseCacheReadLock();
			}
		}

		// Token: 0x06021247 RID: 135751 RVA: 0x00B7FFAC File Offset: 0x00B7E1AC
		protected override MetadataObjectStruct LoadMetdataObjectStructFromDatabaseById(uint id)
		{
			return base.MaterializerFactory.MetadataCatalog.ServiceApplicationProxy.GetAssociationGroupById(id, false, base.MaterializerFactory.MetadataCatalog.PartitionId);
		}

		// Token: 0x1700A7E8 RID: 42984
		// (get) Token: 0x06021248 RID: 135752 RVA: 0x00B7FFD5 File Offset: 0x00B7E1D5
		protected override Type InterfaceType
		{
			get
			{
				return typeof(IAssociationGroup);
			}
		}
	}
}
