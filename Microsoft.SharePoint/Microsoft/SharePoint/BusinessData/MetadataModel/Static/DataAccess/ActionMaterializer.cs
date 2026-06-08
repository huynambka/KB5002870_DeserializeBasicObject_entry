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
	// Token: 0x02003810 RID: 14352
	internal class ActionMaterializer : AbstractMaterializer, IActionMaterializer, IMetadataObjectMaterializer, ICachedObjectMaterializer, ICachedRelationshipMaterializer, ICachedMaterializer
	{
		// Token: 0x06021224 RID: 135716 RVA: 0x00B7F65A File Offset: 0x00B7D85A
		internal ActionMaterializer(MaterializerFactory materializerFactory)
			: base(materializerFactory)
		{
		}

		// Token: 0x1700A7E3 RID: 42979
		// (get) Token: 0x06021225 RID: 135717 RVA: 0x00B7F663 File Offset: 0x00B7D863
		protected override int MaxObjectCount
		{
			get
			{
				return 5000;
			}
		}

		// Token: 0x06021226 RID: 135718 RVA: 0x00B7F66C File Offset: 0x00B7D86C
		public uint[] GetActionIdsForEntity(uint entityId)
		{
			ActionStruct[] actionsForEntity = base.MaterializerFactory.MetadataCatalog.ServiceApplicationProxy.GetActionsForEntity(entityId, base.MaterializerFactory.MetadataCatalog.PartitionId);
			if (actionsForEntity.Length > 20)
			{
				throw new ExceededMetadataObjectLimitException(string.Format(CultureInfo.InvariantCulture, Resources.ResourceManager.GetString("ApplicationRegistry_Exception_ActionMaterializer_cs0"), new object[]
				{
					20,
					this.InterfaceType.Name
				}), this.InterfaceType, 20, ExceptionHelper.Instance);
			}
			ULS.SendTraceTag(962998841U, ULSCat.msoulscat_SPS_BusinessData, ULSTraceLevel.Medium, "Queried {0} Action records for Entity with Id '{1}'", new object[] { actionsForEntity.Length, entityId });
			uint[] array = new uint[actionsForEntity.Length];
			this.ProcessRecordSet(array, actionsForEntity);
			this.ValidateActionsForEntity(array);
			return array;
		}

		// Token: 0x06021227 RID: 135719 RVA: 0x00B7F740 File Offset: 0x00B7D940
		public NamedActionDictionary GetNamedActionDictionary(uint[] actionIds)
		{
			NamedActionDictionary namedActionDictionary = new NamedActionDictionary(actionIds.Length);
			base.AcquireCacheReadLock();
			try
			{
				foreach (uint num in actionIds)
				{
					Action action = (Action)this.GetByIdInternal(num);
					namedActionDictionary.Set(action.Name, action);
				}
			}
			finally
			{
				base.ReleaseCacheReadLock();
			}
			return namedActionDictionary;
		}

		// Token: 0x06021228 RID: 135720 RVA: 0x00B7F7AC File Offset: 0x00B7D9AC
		protected virtual void ValidateActionsForEntity(uint[] actionIds)
		{
			base.AcquireCacheReadLock();
			try
			{
				IDictionary<string, string> dictionary = new Dictionary<string, string>(actionIds.Length);
				foreach (uint num in actionIds)
				{
					Action action = (Action)this.GetByIdInternal(num);
					if (dictionary.ContainsKey(action.Name))
					{
						throw new DuplicateMetadataObjectException(action, "Name", ExceptionHelper.Instance);
					}
					dictionary[action.Name] = action.Name;
				}
			}
			finally
			{
				base.ReleaseCacheReadLock();
			}
		}

		// Token: 0x06021229 RID: 135721 RVA: 0x00B7F83C File Offset: 0x00B7DA3C
		protected override MetadataObjectStruct LoadMetdataObjectStructFromDatabaseById(uint id)
		{
			return base.MaterializerFactory.MetadataCatalog.ServiceApplicationProxy.GetActionById(id, false, base.MaterializerFactory.MetadataCatalog.PartitionId);
		}

		// Token: 0x1700A7E4 RID: 42980
		// (get) Token: 0x0602122A RID: 135722 RVA: 0x00B7F865 File Offset: 0x00B7DA65
		protected override Type InterfaceType
		{
			get
			{
				return typeof(IAction);
			}
		}
	}
}
