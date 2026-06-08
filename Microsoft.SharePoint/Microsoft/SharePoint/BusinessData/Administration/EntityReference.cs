using System;
using System.Collections.Generic;
using System.Globalization;
using System.Security.Permissions;
using Microsoft.BusinessData;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.BusinessData.Administration
{
	// Token: 0x020035CB RID: 13771
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	public sealed class EntityReference
	{
		// Token: 0x0602005D RID: 131165 RVA: 0x00B181A0 File Offset: 0x00B163A0
		internal EntityReference(uint rawId, AdministrationMetadataCatalog catalog)
		{
			if (catalog == null)
			{
				throw new ArgumentNullException("catalog");
			}
			this.catalog = catalog;
			this.materializedEntityId = rawId;
			Entity byId = Entity.GetById(rawId, catalog);
			this.name = byId.Name;
			this.@namespace = byId.Namespace;
		}

		// Token: 0x0602005E RID: 131166 RVA: 0x00B181F0 File Offset: 0x00B163F0
		public EntityReference(string @namespace, string name, AdministrationMetadataCatalog catalog)
		{
			if (@namespace == null)
			{
				throw new ArgumentNullException("namespace");
			}
			if (name == null)
			{
				throw new ArgumentNullException("name");
			}
			if (catalog == null)
			{
				throw new ArgumentNullException("catalog");
			}
			this.name = name;
			this.@namespace = @namespace;
			this.catalog = catalog;
		}

		// Token: 0x1700A461 RID: 42081
		// (get) Token: 0x0602005F RID: 131167 RVA: 0x00B18242 File Offset: 0x00B16442
		public string Name
		{
			get
			{
				return this.name;
			}
		}

		// Token: 0x1700A462 RID: 42082
		// (get) Token: 0x06020060 RID: 131168 RVA: 0x00B1824A File Offset: 0x00B1644A
		public string Namespace
		{
			get
			{
				return this.@namespace;
			}
		}

		// Token: 0x06020061 RID: 131169 RVA: 0x00B18252 File Offset: 0x00B16452
		internal bool IsResolved()
		{
			return this.materializedEntityId != 0U;
		}

		// Token: 0x06020062 RID: 131170 RVA: 0x00B18260 File Offset: 0x00B16460
		public Entity TryGetEntity()
		{
			return this.GetEntity(false);
		}

		// Token: 0x06020063 RID: 131171 RVA: 0x00B18269 File Offset: 0x00B16469
		public Entity GetEntity()
		{
			return this.GetEntity(true);
		}

		// Token: 0x06020064 RID: 131172 RVA: 0x00B18274 File Offset: 0x00B16474
		public Entity GetEntity(bool throwIfNotFound)
		{
			if (this.materializedEntityId == 0U)
			{
				IList<Entity> list = new List<Entity>(this.catalog.GetEntities(this.@namespace, this.name, true));
				Entity entity = null;
				if (list.Count == 1)
				{
					entity = list[0];
				}
				this.materializedEntityId = ((entity != null) ? entity.Id : 0U);
			}
			if (this.materializedEntityId != 0U)
			{
				return Entity.GetById(this.materializedEntityId, this.catalog);
			}
			if (throwIfNotFound)
			{
				throw new MetadataObjectNotFoundException(string.Format(CultureInfo.CurrentCulture, Resources.ResourceManager.GetString("ApplicationRegistry_UnboundReference_Entity"), new object[] { this.name, this.@namespace }), typeof(Entity), string.Format(CultureInfo.CurrentCulture, Resources.ResourceManager.GetString("ApplicationRegistry_MetadataObjectSearchCriterion_ByName"), new object[] { this.name }));
			}
			return null;
		}

		// Token: 0x0401A3F8 RID: 107512
		private string name;

		// Token: 0x0401A3F9 RID: 107513
		private string @namespace;

		// Token: 0x0401A3FA RID: 107514
		private AdministrationMetadataCatalog catalog;

		// Token: 0x0401A3FB RID: 107515
		private uint materializedEntityId;
	}
}
