using System;
using System.Security.Permissions;
using Microsoft.BusinessData.MetadataModel;
using Microsoft.BusinessData.MetadataModel.Collections;
using Microsoft.SharePoint.Client;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.BusinessData.MetadataModel.ClientOM
{
	// Token: 0x0200367C RID: 13948
	[ClientCallableType(ServerTypeId = "A59E617A-FED3-4c3f-8B2C-BB11EDBF7827", FactoryType = typeof(BCSObjectFactory), ObjectIdentityPropertyName = "CanonicalId")]
	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	internal sealed class LobSystemInstance : ILobSystemInstance, IMetadataObject, IMetadataStruct
	{
		// Token: 0x060204EB RID: 132331 RVA: 0x00B2FF1F File Offset: 0x00B2E11F
		internal LobSystemInstance(ILobSystemInstance lobSystemInstance)
		{
			this.m_lobSystemInstance = lobSystemInstance;
		}

		// Token: 0x1700A55B RID: 42331
		// (get) Token: 0x060204EC RID: 132332 RVA: 0x00B2FF2E File Offset: 0x00B2E12E
		internal string CanonicalId
		{
			get
			{
				return BCSObjectFactory.GetLobSystemInstanceCanonicalId(this.m_lobSystemInstance);
			}
		}

		// Token: 0x1700A55C RID: 42332
		// (get) Token: 0x060204ED RID: 132333 RVA: 0x00B2FF3B File Offset: 0x00B2E13B
		[ClientCallable]
		internal string Name
		{
			get
			{
				return this.m_lobSystemInstance.Name;
			}
		}

		// Token: 0x060204EE RID: 132334 RVA: 0x00B2FF48 File Offset: 0x00B2E148
		void ILobSystemInstance.AssociateConnection(object connection)
		{
			this.m_lobSystemInstance.AssociateConnection(connection);
		}

		// Token: 0x060204EF RID: 132335 RVA: 0x00B2FF56 File Offset: 0x00B2E156
		void ILobSystemInstance.CloseConnection()
		{
			this.m_lobSystemInstance.CloseConnection();
		}

		// Token: 0x1700A55D RID: 42333
		// (get) Token: 0x060204F0 RID: 132336 RVA: 0x00B2FF63 File Offset: 0x00B2E163
		object ILobSystemInstance.CurrentConnection
		{
			get
			{
				return this.m_lobSystemInstance.CurrentConnection;
			}
		}

		// Token: 0x060204F1 RID: 132337 RVA: 0x00B2FF70 File Offset: 0x00B2E170
		void ILobSystemInstance.DisassociateConnection()
		{
			this.m_lobSystemInstance.DisassociateConnection();
		}

		// Token: 0x060204F2 RID: 132338 RVA: 0x00B2FF7D File Offset: 0x00B2E17D
		void ILobSystemInstance.FlushConnections()
		{
			this.m_lobSystemInstance.FlushConnections();
		}

		// Token: 0x060204F3 RID: 132339 RVA: 0x00B2FF8A File Offset: 0x00B2E18A
		INamespacedDataClassDictionaryDictionary ILobSystemInstance.GetDataClasses()
		{
			return this.m_lobSystemInstance.GetDataClasses();
		}

		// Token: 0x060204F4 RID: 132340 RVA: 0x00B2FF97 File Offset: 0x00B2E197
		INamespacedEntityDictionaryDictionary ILobSystemInstance.GetEntities()
		{
			return this.m_lobSystemInstance.GetEntities();
		}

		// Token: 0x060204F5 RID: 132341 RVA: 0x00B2FFA4 File Offset: 0x00B2E1A4
		ILobSystem ILobSystemInstance.GetLobSystem()
		{
			return this.m_lobSystemInstance.GetLobSystem();
		}

		// Token: 0x060204F6 RID: 132342 RVA: 0x00B2FFB1 File Offset: 0x00B2E1B1
		void ILobSystemInstance.OpenConnection()
		{
			this.m_lobSystemInstance.OpenConnection();
		}

		// Token: 0x060204F7 RID: 132343 RVA: 0x00B2FFBE File Offset: 0x00B2E1BE
		bool IMetadataObject.ContainsLocalizedDisplayName()
		{
			return this.m_lobSystemInstance.ContainsLocalizedDisplayName();
		}

		// Token: 0x060204F8 RID: 132344 RVA: 0x00B2FFCB File Offset: 0x00B2E1CB
		string IMetadataObject.GetDefaultDisplayName()
		{
			return this.m_lobSystemInstance.GetDefaultDisplayName();
		}

		// Token: 0x060204F9 RID: 132345 RVA: 0x00B2FFD8 File Offset: 0x00B2E1D8
		string IMetadataObject.GetLocalizedDisplayName()
		{
			return this.m_lobSystemInstance.GetLocalizedDisplayName();
		}

		// Token: 0x060204FA RID: 132346 RVA: 0x00B2FFE5 File Offset: 0x00B2E1E5
		ILocalizedNameDictionary IMetadataObject.GetLocalizedNames()
		{
			return this.m_lobSystemInstance.GetLocalizedNames();
		}

		// Token: 0x060204FB RID: 132347 RVA: 0x00B2FFF2 File Offset: 0x00B2E1F2
		INamedPropertyDictionary IMetadataObject.GetProperties()
		{
			return this.m_lobSystemInstance.GetProperties();
		}

		// Token: 0x1700A55E RID: 42334
		// (get) Token: 0x060204FC RID: 132348 RVA: 0x00B2FFFF File Offset: 0x00B2E1FF
		long IMetadataStruct.Id
		{
			get
			{
				return this.m_lobSystemInstance.Id;
			}
		}

		// Token: 0x1700A55F RID: 42335
		// (get) Token: 0x060204FD RID: 132349 RVA: 0x00B3000C File Offset: 0x00B2E20C
		bool IMetadataStruct.IsCached
		{
			get
			{
				return this.m_lobSystemInstance.IsCached;
			}
		}

		// Token: 0x1700A560 RID: 42336
		// (get) Token: 0x060204FE RID: 132350 RVA: 0x00B30019 File Offset: 0x00B2E219
		string IMetadataStruct.Name
		{
			get
			{
				return this.m_lobSystemInstance.Name;
			}
		}

		// Token: 0x0401A852 RID: 108626
		private ILobSystemInstance m_lobSystemInstance;
	}
}
