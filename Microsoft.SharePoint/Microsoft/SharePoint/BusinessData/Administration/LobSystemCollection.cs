using System;
using System.Collections;
using System.Collections.Generic;
using System.Globalization;
using System.Security.Permissions;
using Microsoft.BusinessData;
using Microsoft.BusinessData.MetadataModel;
using Microsoft.SharePoint.BusinessData.MetadataModel.Constants;
using Microsoft.SharePoint.BusinessData.SharedService;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.BusinessData.Administration
{
	// Token: 0x020035DA RID: 13786
	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	public sealed class LobSystemCollection : IEnumerable<LobSystem>, IEnumerable
	{
		// Token: 0x060200ED RID: 131309 RVA: 0x00B1AB60 File Offset: 0x00B18D60
		internal LobSystemCollection(string searchName, bool wildcardedSearch, AdministrationMetadataCatalog metadataCatalog)
		{
			if (metadataCatalog == null)
			{
				throw new ArgumentNullException("metadataCatalog");
			}
			if (searchName == null)
			{
				throw new ArgumentNullException("searchName");
			}
			if (searchName != null && searchName.Length > 255)
			{
				throw new ArgumentException(Resources.ResourceManager.GetString("ApplicationRegistry_CollectionAdmin_QueryTooLong"));
			}
			this.metadataCatalog = metadataCatalog;
			this.lobSystems = new List<LobSystem>();
			this.searchName = searchName;
			this.wildcardedSearch = wildcardedSearch;
		}

		// Token: 0x060200EE RID: 131310 RVA: 0x00B1ABE0 File Offset: 0x00B18DE0
		internal LobSystemCollection(Model model, LobSystemConstants.LobSystemsInModelQuery q, AdministrationMetadataCatalog metadataCatalog)
		{
			if (metadataCatalog == null)
			{
				throw new ArgumentNullException("metadataCatalog");
			}
			if (model == null)
			{
				throw new ArgumentNullException("model");
			}
			this.query = q;
			this.metadataCatalog = metadataCatalog;
			this.model = model;
		}

		// Token: 0x060200EF RID: 131311 RVA: 0x00B1AC2F File Offset: 0x00B18E2F
		public IEnumerator<LobSystem> GetEnumerator()
		{
			this.EnsureLobSystems();
			return this.lobSystems.GetEnumerator();
		}

		// Token: 0x060200F0 RID: 131312 RVA: 0x00B1AC42 File Offset: 0x00B18E42
		IEnumerator IEnumerable.GetEnumerator()
		{
			return ((IEnumerable<LobSystem>)this).GetEnumerator();
		}

		// Token: 0x060200F1 RID: 131313 RVA: 0x00B1AC4A File Offset: 0x00B18E4A
		public LobSystem Create(string name, bool isCached, SystemType type)
		{
			return LobSystem.Create(name, isCached, type, this.metadataCatalog);
		}

		// Token: 0x060200F2 RID: 131314 RVA: 0x00B1AC5C File Offset: 0x00B18E5C
		internal void EnsureLobSystems()
		{
			this.lobSystems.Clear();
			LobSystemStruct[] array;
			if (this.model != null)
			{
				array = this.metadataCatalog.ServiceApplicationProxy.GetLobSystemsReferencedByEntitiesAssociatedWithModel(this.model.Id, this.query, this.model.MetadataCatalog.PartitionId);
			}
			else if (!this.wildcardedSearch)
			{
				array = new LobSystemStruct[] { this.metadataCatalog.ServiceApplicationProxy.GetLobSystemByName(this.searchName, this.metadataCatalog.PartitionId) };
			}
			else
			{
				array = this.metadataCatalog.ServiceApplicationProxy.GetLobSystemsLikeName(this.searchName, CultureInfo.CurrentUICulture.LCID, this.metadataCatalog.PartitionId);
			}
			foreach (LobSystemStruct lobSystemStruct in array)
			{
				this.lobSystems.Add(new LobSystem(lobSystemStruct.Id, lobSystemStruct.Name, lobSystemStruct.IsCached, lobSystemStruct.ObjectVersion, lobSystemStruct.SystemType, this.metadataCatalog));
			}
		}

		// Token: 0x0401A424 RID: 107556
		private AdministrationMetadataCatalog metadataCatalog;

		// Token: 0x0401A425 RID: 107557
		private IList<LobSystem> lobSystems = new List<LobSystem>();

		// Token: 0x0401A426 RID: 107558
		private string searchName;

		// Token: 0x0401A427 RID: 107559
		private bool wildcardedSearch;

		// Token: 0x0401A428 RID: 107560
		private Model model;

		// Token: 0x0401A429 RID: 107561
		private LobSystemConstants.LobSystemsInModelQuery query;
	}
}
