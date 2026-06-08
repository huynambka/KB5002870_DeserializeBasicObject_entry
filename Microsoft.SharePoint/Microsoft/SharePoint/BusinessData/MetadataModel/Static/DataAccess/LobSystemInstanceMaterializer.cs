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
	// Token: 0x02003833 RID: 14387
	internal class LobSystemInstanceMaterializer : AbstractMaterializer, ILobSystemInstanceMaterializer, IMetadataObjectMaterializer, ICachedObjectMaterializer, ICachedRelationshipMaterializer, ICachedMaterializer
	{
		// Token: 0x060212C9 RID: 135881 RVA: 0x00B82114 File Offset: 0x00B80314
		internal LobSystemInstanceMaterializer(MaterializerFactory materializerFactory)
			: base(materializerFactory)
		{
		}

		// Token: 0x1700A7F9 RID: 43001
		// (get) Token: 0x060212CA RID: 135882 RVA: 0x00B8211D File Offset: 0x00B8031D
		protected override int MaxObjectCount
		{
			get
			{
				return 1000;
			}
		}

		// Token: 0x060212CB RID: 135883 RVA: 0x00B82124 File Offset: 0x00B80324
		public uint[] GetLobSystemInstanceIdsForSystem(uint lobSystemId)
		{
			LobSystemInstanceStruct[] lobSystemInstancesForLobSystem = base.MaterializerFactory.MetadataCatalog.ServiceApplicationProxy.GetLobSystemInstancesForLobSystem(lobSystemId, base.MaterializerFactory.MetadataCatalog.PartitionId);
			if (lobSystemInstancesForLobSystem.Length > 300)
			{
				throw new ExceededMetadataObjectLimitException(string.Format(CultureInfo.InvariantCulture, Resources.ResourceManager.GetString("ApplicationRegistry_Exception_LobSystemInstanceMaterializer_cs0"), new object[]
				{
					300,
					this.InterfaceType.Name
				}), this.InterfaceType, 300, ExceptionHelper.Instance);
			}
			ULS.SendTraceTag(962998898U, ULSCat.msoulscat_SPS_BusinessData, ULSTraceLevel.Medium, "Queried {0} SystemInstance records for LobSystem with Id '{1}'", new object[] { lobSystemInstancesForLobSystem.Length, lobSystemId });
			uint[] array = new uint[lobSystemInstancesForLobSystem.Length];
			this.ProcessRecordSet(array, lobSystemInstancesForLobSystem);
			this.ValidateLobSystemInstances(array);
			return array;
		}

		// Token: 0x060212CC RID: 135884 RVA: 0x00B82200 File Offset: 0x00B80400
		public NamedLobSystemInstanceDictionary GetNamedLobSystemInstanceDictionary(uint[] lobSystemInstanceIds)
		{
			NamedLobSystemInstanceDictionary namedLobSystemInstanceDictionary = new NamedLobSystemInstanceDictionary(lobSystemInstanceIds.Length);
			base.AcquireCacheReadLock();
			try
			{
				foreach (uint num in lobSystemInstanceIds)
				{
					LobSystemInstance lobSystemInstance = (LobSystemInstance)this.GetByIdInternal(num);
					namedLobSystemInstanceDictionary.Set(lobSystemInstance.Name, lobSystemInstance);
				}
			}
			finally
			{
				base.ReleaseCacheReadLock();
			}
			return namedLobSystemInstanceDictionary;
		}

		// Token: 0x060212CD RID: 135885 RVA: 0x00B8226C File Offset: 0x00B8046C
		public LobSystemInstance GetLobSystemInstanceByName(string name, uint[] lobSystemInstanceIds)
		{
			base.AcquireCacheReadLock();
			try
			{
				foreach (uint num in lobSystemInstanceIds)
				{
					LobSystemInstance lobSystemInstance = (LobSystemInstance)this.GetByIdInternal(num);
					if (lobSystemInstance.Name.Equals(name))
					{
						return lobSystemInstance;
					}
				}
				throw new MetadataObjectNotFoundException(this.InterfaceType, "Name=" + name, ExceptionHelper.Instance);
			}
			finally
			{
				base.ReleaseCacheReadLock();
			}
			LobSystemInstance lobSystemInstance2;
			return lobSystemInstance2;
		}

		// Token: 0x060212CE RID: 135886 RVA: 0x00B822EC File Offset: 0x00B804EC
		protected virtual void ValidateLobSystemInstances(uint[] lobSystemInstanceIds)
		{
			base.AcquireCacheReadLock();
			try
			{
				IDictionary<string, string> dictionary = new Dictionary<string, string>(lobSystemInstanceIds.Length);
				foreach (uint num in lobSystemInstanceIds)
				{
					LobSystemInstance lobSystemInstance = (LobSystemInstance)this.GetByIdInternal(num);
					if (dictionary.ContainsKey(lobSystemInstance.Name))
					{
						throw new DuplicateMetadataObjectException(lobSystemInstance, "Name", ExceptionHelper.Instance);
					}
					dictionary[lobSystemInstance.Name] = lobSystemInstance.Name;
				}
			}
			finally
			{
				base.ReleaseCacheReadLock();
			}
		}

		// Token: 0x060212CF RID: 135887 RVA: 0x00B8237C File Offset: 0x00B8057C
		protected override MetadataObjectStruct LoadMetdataObjectStructFromDatabaseById(uint id)
		{
			return base.MaterializerFactory.MetadataCatalog.ServiceApplicationProxy.GetLobSystemInstanceById(id, false, base.MaterializerFactory.MetadataCatalog.PartitionId);
		}

		// Token: 0x1700A7FA RID: 43002
		// (get) Token: 0x060212D0 RID: 135888 RVA: 0x00B823A5 File Offset: 0x00B805A5
		protected override Type InterfaceType
		{
			get
			{
				return typeof(ILobSystemInstance);
			}
		}
	}
}
