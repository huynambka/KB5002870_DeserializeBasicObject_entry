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
	// Token: 0x02003813 RID: 14355
	internal class ActionParameterMaterializer : AbstractMaterializer, IActionParameterMaterializer, IMetadataObjectMaterializer, ICachedObjectMaterializer, ICachedRelationshipMaterializer, ICachedMaterializer
	{
		// Token: 0x06021230 RID: 135728 RVA: 0x00B7F956 File Offset: 0x00B7DB56
		internal ActionParameterMaterializer(MaterializerFactory materializerFactory)
			: base(materializerFactory)
		{
		}

		// Token: 0x1700A7E5 RID: 42981
		// (get) Token: 0x06021231 RID: 135729 RVA: 0x00B7F95F File Offset: 0x00B7DB5F
		protected override int MaxObjectCount
		{
			get
			{
				return 20000;
			}
		}

		// Token: 0x06021232 RID: 135730 RVA: 0x00B7F968 File Offset: 0x00B7DB68
		public uint[] GetActionParameterIdsForAction(uint actionId)
		{
			ActionParameterStruct[] actionParametersForAction = base.MaterializerFactory.MetadataCatalog.ServiceApplicationProxy.GetActionParametersForAction(actionId, base.MaterializerFactory.MetadataCatalog.PartitionId);
			if (actionParametersForAction.Length > 20)
			{
				throw new ExceededMetadataObjectLimitException(string.Format(CultureInfo.InvariantCulture, Resources.ResourceManager.GetString("ApplicationRegistry_Exception_ActionParameterMaterializer_cs0"), new object[]
				{
					20,
					this.InterfaceType.Name
				}), this.InterfaceType, 20, ExceptionHelper.Instance);
			}
			ULS.SendTraceTag(962998882U, ULSCat.msoulscat_SPS_BusinessData, ULSTraceLevel.Medium, "Queried {0} ActionParameters records for Action with Id '{1}'", new object[] { actionParametersForAction.Length, actionId });
			uint[] array = new uint[actionParametersForAction.Length];
			this.ProcessRecordSet(array, actionParametersForAction);
			this.ValidateActionParametersForAction(array);
			return array;
		}

		// Token: 0x06021233 RID: 135731 RVA: 0x00B7FA3C File Offset: 0x00B7DC3C
		public NamedActionParameterDictionary GetNamedActionParameterDictionary(uint[] actionParameterIds)
		{
			NamedActionParameterDictionary namedActionParameterDictionary = new NamedActionParameterDictionary(actionParameterIds.Length);
			base.AcquireCacheReadLock();
			try
			{
				foreach (uint num in actionParameterIds)
				{
					IActionParameter actionParameter = (IActionParameter)this.GetByIdInternal(num);
					namedActionParameterDictionary.Set(actionParameter.Name, actionParameter);
				}
			}
			finally
			{
				base.ReleaseCacheReadLock();
			}
			return namedActionParameterDictionary;
		}

		// Token: 0x06021234 RID: 135732 RVA: 0x00B7FAA8 File Offset: 0x00B7DCA8
		protected virtual void ValidateActionParametersForAction(uint[] actionParameterIds)
		{
			base.AcquireCacheReadLock();
			try
			{
				IDictionary<string, string> dictionary = new Dictionary<string, string>(actionParameterIds.Length);
				foreach (uint num in actionParameterIds)
				{
					ActionParameter actionParameter = (ActionParameter)this.GetByIdInternal(num);
					if (dictionary.ContainsKey(actionParameter.Name))
					{
						throw new DuplicateMetadataObjectException(actionParameter, "Name", ExceptionHelper.Instance);
					}
					dictionary[actionParameter.Name] = actionParameter.Name;
				}
			}
			finally
			{
				base.ReleaseCacheReadLock();
			}
		}

		// Token: 0x06021235 RID: 135733 RVA: 0x00B7FB38 File Offset: 0x00B7DD38
		protected override MetadataObjectStruct LoadMetdataObjectStructFromDatabaseById(uint id)
		{
			return base.MaterializerFactory.MetadataCatalog.ServiceApplicationProxy.GetActionParameterById(id, false, base.MaterializerFactory.MetadataCatalog.PartitionId);
		}

		// Token: 0x1700A7E6 RID: 42982
		// (get) Token: 0x06021236 RID: 135734 RVA: 0x00B7FB61 File Offset: 0x00B7DD61
		protected override Type InterfaceType
		{
			get
			{
				return typeof(IActionParameter);
			}
		}
	}
}
