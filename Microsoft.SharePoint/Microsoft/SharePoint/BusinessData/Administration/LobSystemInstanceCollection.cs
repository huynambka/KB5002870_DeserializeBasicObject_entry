using System;
using System.Collections;
using System.Collections.Generic;
using System.Security.Permissions;
using Microsoft.BusinessData;
using Microsoft.SharePoint.BusinessData.SharedService;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.BusinessData.Administration
{
	// Token: 0x020035DC RID: 13788
	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	public sealed class LobSystemInstanceCollection : IEnumerable<LobSystemInstance>, IEnumerable
	{
		// Token: 0x06020103 RID: 131331 RVA: 0x00B1B2A2 File Offset: 0x00B194A2
		internal LobSystemInstanceCollection(LobSystem lobSystem, AdministrationMetadataCatalog metadataCatalog)
		{
			if (lobSystem == null)
			{
				throw new ArgumentNullException("lobSystem");
			}
			if (metadataCatalog == null)
			{
				throw new ArgumentNullException("metadataCatalog");
			}
			this.lobSystem = lobSystem;
			this.metadataCatalog = metadataCatalog;
		}

		// Token: 0x06020104 RID: 131332 RVA: 0x00B1B2E0 File Offset: 0x00B194E0
		public IEnumerator<LobSystemInstance> GetEnumerator()
		{
			this.EnsureLobSystemInstances(this.lobSystem);
			return this.lobSystemInstances.GetEnumerator();
		}

		// Token: 0x06020105 RID: 131333 RVA: 0x00B1B2F9 File Offset: 0x00B194F9
		IEnumerator IEnumerable.GetEnumerator()
		{
			return ((IEnumerable<LobSystemInstance>)this).GetEnumerator();
		}

		// Token: 0x06020106 RID: 131334 RVA: 0x00B1B301 File Offset: 0x00B19501
		public LobSystemInstance Create(string name, bool isCached)
		{
			if (this.lobSystem != null)
			{
				return LobSystemInstance.Create(name, isCached, this.lobSystem, this.metadataCatalog);
			}
			throw new InvalidOperationException(Resources.ResourceManager.GetString("ApplicationRegistry_LobSystemInstanceCollectionAdmin_MissingLobSystem"));
		}

		// Token: 0x06020107 RID: 131335 RVA: 0x00B1B333 File Offset: 0x00B19533
		public LobSystemInstance Create(string name, bool isCached, LobSystem parentLobSystem)
		{
			if (this.lobSystem != null)
			{
				return LobSystemInstance.Create(name, isCached, parentLobSystem, this.metadataCatalog);
			}
			throw new ArgumentNullException("parentLobSystem");
		}

		// Token: 0x06020108 RID: 131336 RVA: 0x00B1B358 File Offset: 0x00B19558
		private void EnsureLobSystemInstances(LobSystem lobSystemParameter)
		{
			this.lobSystemInstances.Clear();
			LobSystemInstanceStruct[] lobSystemInstancesForLobSystem = this.metadataCatalog.ServiceApplicationProxy.GetLobSystemInstancesForLobSystem(lobSystemParameter.Id, lobSystemParameter.MetadataCatalog.PartitionId);
			foreach (LobSystemInstanceStruct lobSystemInstanceStruct in lobSystemInstancesForLobSystem)
			{
				this.lobSystemInstances.Add(new LobSystemInstance(lobSystemInstanceStruct.Id, lobSystemInstanceStruct.Name, lobSystemInstanceStruct.IsCached, lobSystemInstanceStruct.ObjectVersion, lobSystemInstanceStruct.LobSystemId, this.metadataCatalog));
			}
		}

		// Token: 0x0401A42C RID: 107564
		private LobSystem lobSystem;

		// Token: 0x0401A42D RID: 107565
		private IList<LobSystemInstance> lobSystemInstances = new List<LobSystemInstance>(5);

		// Token: 0x0401A42E RID: 107566
		private AdministrationMetadataCatalog metadataCatalog;
	}
}
