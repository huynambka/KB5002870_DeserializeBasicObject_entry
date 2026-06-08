using System;
using System.Collections;
using System.Collections.Generic;
using System.Security.Permissions;
using Microsoft.SharePoint.BusinessData.SharedService;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.BusinessData.Administration
{
	// Token: 0x020035A4 RID: 13732
	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	public sealed class ActionCollection : IEnumerable<Action>, IEnumerable
	{
		// Token: 0x0601FF13 RID: 130835 RVA: 0x00B12901 File Offset: 0x00B10B01
		internal ActionCollection(Entity entity, AdministrationMetadataCatalog metadataCatalog)
		{
			if (entity == null)
			{
				throw new ArgumentNullException("entity");
			}
			if (metadataCatalog == null)
			{
				throw new ArgumentNullException("metadataCatalog");
			}
			this.entity = entity;
			this.metadataCatalog = metadataCatalog;
		}

		// Token: 0x0601FF14 RID: 130836 RVA: 0x00B1293F File Offset: 0x00B10B3F
		public IEnumerator<Action> GetEnumerator()
		{
			this.EnsureActions();
			return this.actions.GetEnumerator();
		}

		// Token: 0x0601FF15 RID: 130837 RVA: 0x00B12952 File Offset: 0x00B10B52
		IEnumerator IEnumerable.GetEnumerator()
		{
			return ((IEnumerable<Action>)this).GetEnumerator();
		}

		// Token: 0x0601FF16 RID: 130838 RVA: 0x00B1295A File Offset: 0x00B10B5A
		public Action Create(string name, bool isCached, byte position, bool isOpenedInNewWindow, string url, string imageUrl)
		{
			return Action.Create(name, isCached, position, isOpenedInNewWindow, url, imageUrl, this.entity, this.metadataCatalog);
		}

		// Token: 0x0601FF17 RID: 130839 RVA: 0x00B12978 File Offset: 0x00B10B78
		private void EnsureActions()
		{
			this.actions.Clear();
			ActionStruct[] actionsForEntity = this.metadataCatalog.ServiceApplicationProxy.GetActionsForEntity(this.entity.Id, this.entity.MetadataCatalog.PartitionId);
			foreach (ActionStruct actionStruct in actionsForEntity)
			{
				this.actions.Add(new Action(actionStruct.Name, actionStruct.IsCached, actionStruct.ObjectVersion, actionStruct.Position, actionStruct.IsOpenedInNewWindow, actionStruct.Url, actionStruct.ImageUrl, actionStruct.EntityId, actionStruct.Id, this.metadataCatalog));
			}
		}

		// Token: 0x0401A391 RID: 107409
		private AdministrationMetadataCatalog metadataCatalog;

		// Token: 0x0401A392 RID: 107410
		private Entity entity;

		// Token: 0x0401A393 RID: 107411
		private IList<Action> actions = new List<Action>(5);
	}
}
