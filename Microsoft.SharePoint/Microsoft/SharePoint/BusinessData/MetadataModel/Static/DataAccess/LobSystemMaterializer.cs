using System;
using System.Collections.Generic;
using System.Globalization;
using Microsoft.BusinessData.MetadataModel;
using Microsoft.SharePoint.BusinessData.Infrastructure;
using Microsoft.SharePoint.BusinessData.MetadataModel.Collections;
using Microsoft.SharePoint.BusinessData.SharedService;
using Microsoft.SharePoint.Diagnostics;

namespace Microsoft.SharePoint.BusinessData.MetadataModel.Static.DataAccess
{
	// Token: 0x02003834 RID: 14388
	internal class LobSystemMaterializer : AbstractMaterializer, ILobSystemMaterializer, IMetadataObjectMaterializer, ICachedObjectMaterializer, ICachedRelationshipMaterializer, ICachedMaterializer
	{
		// Token: 0x060212D1 RID: 135889 RVA: 0x00B823B1 File Offset: 0x00B805B1
		internal LobSystemMaterializer(MaterializerFactory materializerFactory)
			: base(materializerFactory)
		{
		}

		// Token: 0x060212D2 RID: 135890 RVA: 0x00B823BC File Offset: 0x00B805BC
		public NamedLobSystemDictionary GetNamedLobSystemDictionary(string wildcardedLobSystemName)
		{
			LobSystemStruct[] lobSystemsLikeName = base.MaterializerFactory.MetadataCatalog.ServiceApplicationProxy.GetLobSystemsLikeName(wildcardedLobSystemName, CultureInfo.CurrentUICulture.LCID, base.MaterializerFactory.MetadataCatalog.PartitionId);
			ULS.SendTraceTag(962998899U, ULSCat.msoulscat_SPS_BusinessData, ULSTraceLevel.Medium, "Queried {0} LobSystem records", new object[] { lobSystemsLikeName.Length });
			uint[] array = new uint[lobSystemsLikeName.Length];
			this.ProcessRecordSet(array, lobSystemsLikeName);
			return this.GetNamedLobSystemDictionary(array);
		}

		// Token: 0x060212D3 RID: 135891 RVA: 0x00B8243C File Offset: 0x00B8063C
		public NamedLobSystemDictionary GetNamedLobSystemDictionary(uint[] lobSystemIds)
		{
			NamedLobSystemDictionary namedLobSystemDictionary = new NamedLobSystemDictionary(lobSystemIds.Length);
			base.AcquireCacheReadLock();
			try
			{
				foreach (uint num in lobSystemIds)
				{
					ILobSystem lobSystem = (ILobSystem)this.GetByIdInternal(num);
					namedLobSystemDictionary.Set(lobSystem.Name, lobSystem);
				}
			}
			finally
			{
				base.ReleaseCacheReadLock();
			}
			return namedLobSystemDictionary;
		}

		// Token: 0x060212D4 RID: 135892 RVA: 0x00B824A8 File Offset: 0x00B806A8
		protected virtual void ValidateLobSystems(uint[] lobSystemIds)
		{
			base.AcquireCacheReadLock();
			try
			{
				IDictionary<string, string> dictionary = new Dictionary<string, string>(lobSystemIds.Length);
				foreach (uint num in lobSystemIds)
				{
					LobSystem lobSystem = (LobSystem)this.GetByIdInternal(num);
					if (dictionary.ContainsKey(lobSystem.Name))
					{
						throw new DuplicateMetadataObjectException(lobSystem, "Name", ExceptionHelper.Instance);
					}
					dictionary[lobSystem.Name] = lobSystem.Name;
				}
			}
			finally
			{
				base.ReleaseCacheReadLock();
			}
		}

		// Token: 0x1700A7FB RID: 43003
		// (get) Token: 0x060212D5 RID: 135893 RVA: 0x00B82538 File Offset: 0x00B80738
		protected override int MaxObjectCount
		{
			get
			{
				return 1000;
			}
		}

		// Token: 0x060212D6 RID: 135894 RVA: 0x00B8253F File Offset: 0x00B8073F
		protected override MetadataObjectStruct LoadMetdataObjectStructFromDatabaseById(uint id)
		{
			return base.MaterializerFactory.MetadataCatalog.ServiceApplicationProxy.GetLobSystemById(id, false, base.MaterializerFactory.MetadataCatalog.PartitionId);
		}

		// Token: 0x1700A7FC RID: 43004
		// (get) Token: 0x060212D7 RID: 135895 RVA: 0x00B82568 File Offset: 0x00B80768
		protected override Type InterfaceType
		{
			get
			{
				return typeof(ILobSystem);
			}
		}
	}
}
