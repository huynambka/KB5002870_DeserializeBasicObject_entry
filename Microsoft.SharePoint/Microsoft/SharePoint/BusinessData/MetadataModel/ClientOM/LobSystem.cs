using System;
using System.Security.Permissions;
using Microsoft.BusinessData.MetadataModel;
using Microsoft.BusinessData.MetadataModel.Collections;
using Microsoft.SharePoint.BusinessData.MetadataModel.Collections;
using Microsoft.SharePoint.Client;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.BusinessData.MetadataModel.ClientOM
{
	// Token: 0x0200367B RID: 13947
	[ClientCallableType(ServerTypeId = "84EFF1C0-D351-441f-A57F-F73A0785CCEC")]
	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	internal sealed class LobSystem : ILobSystem, IMetadataObject, ILobSystemStruct, IMetadataStruct
	{
		// Token: 0x060204D9 RID: 132313 RVA: 0x00B2FDCB File Offset: 0x00B2DFCB
		internal LobSystem(ILobSystem lobSystem)
		{
			this.m_lobSystem = lobSystem;
		}

		// Token: 0x1700A553 RID: 42323
		// (get) Token: 0x060204DA RID: 132314 RVA: 0x00B2FDDA File Offset: 0x00B2DFDA
		[ClientCallable]
		internal string Name
		{
			get
			{
				return this.m_lobSystem.Name;
			}
		}

		// Token: 0x060204DB RID: 132315 RVA: 0x00B2FDE8 File Offset: 0x00B2DFE8
		[ClientCallable]
		internal Microsoft.SharePoint.BusinessData.MetadataModel.Collections.LobSystemInstanceCollection GetLobSystemInstances()
		{
			INamedLobSystemInstanceDictionary lobSystemInstances = this.m_lobSystem.GetLobSystemInstances();
			Microsoft.SharePoint.BusinessData.MetadataModel.Collections.LobSystemInstanceCollection lobSystemInstanceCollection = new Microsoft.SharePoint.BusinessData.MetadataModel.Collections.LobSystemInstanceCollection(lobSystemInstances.Count);
			foreach (string text in lobSystemInstances.Keys)
			{
				lobSystemInstanceCollection.Add(new LobSystemInstance(lobSystemInstances[text]));
			}
			return lobSystemInstanceCollection;
		}

		// Token: 0x1700A554 RID: 42324
		// (get) Token: 0x060204DC RID: 132316 RVA: 0x00B2FE5C File Offset: 0x00B2E05C
		IMetadataCatalog ILobSystem.Catalog
		{
			get
			{
				return this.m_lobSystem.Catalog;
			}
		}

		// Token: 0x060204DD RID: 132317 RVA: 0x00B2FE69 File Offset: 0x00B2E069
		INamespacedDataClassDictionaryDictionary ILobSystem.GetDataClasses()
		{
			return this.m_lobSystem.GetDataClasses();
		}

		// Token: 0x060204DE RID: 132318 RVA: 0x00B2FE76 File Offset: 0x00B2E076
		INamespacedEntityDictionaryDictionary ILobSystem.GetEntities()
		{
			return this.m_lobSystem.GetEntities();
		}

		// Token: 0x060204DF RID: 132319 RVA: 0x00B2FE83 File Offset: 0x00B2E083
		INamedLobSystemInstanceDictionary ILobSystem.GetLobSystemInstances()
		{
			return this.m_lobSystem.GetLobSystemInstances();
		}

		// Token: 0x060204E0 RID: 132320 RVA: 0x00B2FE90 File Offset: 0x00B2E090
		bool IMetadataObject.ContainsLocalizedDisplayName()
		{
			return this.m_lobSystem.ContainsLocalizedDisplayName();
		}

		// Token: 0x060204E1 RID: 132321 RVA: 0x00B2FE9D File Offset: 0x00B2E09D
		string IMetadataObject.GetDefaultDisplayName()
		{
			return this.m_lobSystem.GetDefaultDisplayName();
		}

		// Token: 0x060204E2 RID: 132322 RVA: 0x00B2FEAA File Offset: 0x00B2E0AA
		string IMetadataObject.GetLocalizedDisplayName()
		{
			return this.m_lobSystem.GetLocalizedDisplayName();
		}

		// Token: 0x060204E3 RID: 132323 RVA: 0x00B2FEB7 File Offset: 0x00B2E0B7
		ILocalizedNameDictionary IMetadataObject.GetLocalizedNames()
		{
			return this.m_lobSystem.GetLocalizedNames();
		}

		// Token: 0x060204E4 RID: 132324 RVA: 0x00B2FEC4 File Offset: 0x00B2E0C4
		INamedPropertyDictionary IMetadataObject.GetProperties()
		{
			return this.m_lobSystem.GetProperties();
		}

		// Token: 0x1700A555 RID: 42325
		// (get) Token: 0x060204E5 RID: 132325 RVA: 0x00B2FED1 File Offset: 0x00B2E0D1
		long IMetadataStruct.Id
		{
			get
			{
				return this.m_lobSystem.Id;
			}
		}

		// Token: 0x1700A556 RID: 42326
		// (get) Token: 0x060204E6 RID: 132326 RVA: 0x00B2FEDE File Offset: 0x00B2E0DE
		bool IMetadataStruct.IsCached
		{
			get
			{
				return this.m_lobSystem.IsCached;
			}
		}

		// Token: 0x1700A557 RID: 42327
		// (get) Token: 0x060204E7 RID: 132327 RVA: 0x00B2FEEB File Offset: 0x00B2E0EB
		string IMetadataStruct.Name
		{
			get
			{
				return this.m_lobSystem.Name;
			}
		}

		// Token: 0x1700A558 RID: 42328
		// (get) Token: 0x060204E8 RID: 132328 RVA: 0x00B2FEF8 File Offset: 0x00B2E0F8
		Type ILobSystemStruct.ConnectionManagerType
		{
			get
			{
				return this.m_lobSystem.ConnectionManagerType;
			}
		}

		// Token: 0x1700A559 RID: 42329
		// (get) Token: 0x060204E9 RID: 132329 RVA: 0x00B2FF05 File Offset: 0x00B2E105
		SystemType ILobSystemStruct.SystemType
		{
			get
			{
				return this.m_lobSystem.SystemType;
			}
		}

		// Token: 0x1700A55A RID: 42330
		// (get) Token: 0x060204EA RID: 132330 RVA: 0x00B2FF12 File Offset: 0x00B2E112
		Type ILobSystemStruct.SystemUtilityType
		{
			get
			{
				return this.m_lobSystem.SystemUtilityType;
			}
		}

		// Token: 0x0401A851 RID: 108625
		private ILobSystem m_lobSystem;
	}
}
