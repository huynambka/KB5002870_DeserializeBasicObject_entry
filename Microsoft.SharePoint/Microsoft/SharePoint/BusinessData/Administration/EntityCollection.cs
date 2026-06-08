using System;
using System.Collections;
using System.Collections.Generic;
using System.Globalization;
using System.Security.Permissions;
using Microsoft.BusinessData;
using Microsoft.SharePoint.BusinessData.MetadataModel.Constants;
using Microsoft.SharePoint.BusinessData.SharedService;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.BusinessData.Administration
{
	// Token: 0x020035CA RID: 13770
	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	public sealed class EntityCollection : IEnumerable<Entity>, IEnumerable
	{
		// Token: 0x06020056 RID: 131158 RVA: 0x00B17D60 File Offset: 0x00B15F60
		internal EntityCollection(LobSystem lobSystem, bool activeOnly, AdministrationMetadataCatalog metadataCatalog)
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
			this.activeOnly = activeOnly;
			this.queryToUse = "proc_ar_GetEntitiesForSystemWithCount";
		}

		// Token: 0x06020057 RID: 131159 RVA: 0x00B17DB0 File Offset: 0x00B15FB0
		internal EntityCollection(Model model, EntityConstants.EntitiesInModelQuery q, bool activeOnly, AdministrationMetadataCatalog metadataCatalog)
		{
			if (metadataCatalog == null)
			{
				throw new ArgumentNullException("metadataCatalog");
			}
			if (model == null)
			{
				throw new ArgumentNullException("model");
			}
			this.metadataCatalog = metadataCatalog;
			this.model = model;
			this.entitiesInModelQuery = q;
			this.activeOnly = activeOnly;
			this.queryToUse = "proc_ar_GetEntitiesReferencedByModelId";
		}

		// Token: 0x06020058 RID: 131160 RVA: 0x00B17E08 File Offset: 0x00B16008
		internal EntityCollection(string @namespace, string name, Version version, AdministrationMetadataCatalog metadataCatalog)
		{
			if (@namespace == null)
			{
				throw new ArgumentNullException("wildcardedNamespace");
			}
			if (name == null)
			{
				throw new ArgumentNullException("wildcardedName");
			}
			if (metadataCatalog == null)
			{
				throw new ArgumentNullException("metadataCatalog");
			}
			if (name != null && name.Length > 255)
			{
				throw new ArgumentException(Resources.ResourceManager.GetString("ApplicationRegistry_CollectionAdmin_QueryTooLong"));
			}
			if (@namespace != null && @namespace.Length > 255)
			{
				throw new ArgumentException(Resources.ResourceManager.GetString("ApplicationRegistry_CollectionAdmin_QueryTooLong"));
			}
			if (version == null)
			{
				this.queryToUse = "proc_ar_GetEntityWithNameAndNamespace";
			}
			else
			{
				this.queryToUse = "proc_ar_GetEntityWithNameAndNamespaceAndVersion";
			}
			this.version = version;
			this.@namespace = @namespace;
			this.name = name;
			this.metadataCatalog = metadataCatalog;
		}

		// Token: 0x06020059 RID: 131161 RVA: 0x00B17ED0 File Offset: 0x00B160D0
		internal EntityCollection(string wildcardedNamespace, string wildcardedName, bool activeOnly, AdministrationMetadataCatalog metadataCatalog)
		{
			if (wildcardedNamespace == null)
			{
				throw new ArgumentNullException("wildcardedNamespace");
			}
			if (wildcardedName == null)
			{
				throw new ArgumentNullException("wildcardedName");
			}
			if (metadataCatalog == null)
			{
				throw new ArgumentNullException("metadataCatalog");
			}
			if (wildcardedName != null && wildcardedName.Length > 255)
			{
				throw new ArgumentException(Resources.ResourceManager.GetString("ApplicationRegistry_CollectionAdmin_QueryTooLong"));
			}
			if (wildcardedNamespace != null && wildcardedNamespace.Length > 255)
			{
				throw new ArgumentException(Resources.ResourceManager.GetString("ApplicationRegistry_CollectionAdmin_QueryTooLong"));
			}
			this.@namespace = wildcardedNamespace;
			this.name = wildcardedName;
			this.metadataCatalog = metadataCatalog;
			this.activeOnly = activeOnly;
			this.queryToUse = "proc_ar_GetEntitiesLikeNameAndNamespace";
		}

		// Token: 0x0602005A RID: 131162 RVA: 0x00B17F80 File Offset: 0x00B16180
		public IEnumerator<Entity> GetEnumerator()
		{
			this.EnsureEntities();
			return this.entities.GetEnumerator();
		}

		// Token: 0x0602005B RID: 131163 RVA: 0x00B17F93 File Offset: 0x00B16193
		IEnumerator IEnumerable.GetEnumerator()
		{
			return ((IEnumerable<Entity>)this).GetEnumerator();
		}

		// Token: 0x0602005C RID: 131164 RVA: 0x00B17F9C File Offset: 0x00B1619C
		private void EnsureEntities()
		{
			this.entities = new List<Entity>(5);
			EntityStruct[] array = null;
			if (this.queryToUse.Equals("proc_ar_GetEntitiesForSystemWithCount"))
			{
				array = this.metadataCatalog.ServiceApplicationProxy.GetEntitiesForSystem(this.lobSystem.Id, this.activeOnly, this.metadataCatalog.PartitionId);
			}
			else if (this.queryToUse.Equals("proc_ar_GetEntitiesReferencedByModelId"))
			{
				array = this.metadataCatalog.ServiceApplicationProxy.GetEntitiesReferencedByModelId(this.model.Id, this.entitiesInModelQuery, this.activeOnly, this.metadataCatalog.PartitionId);
			}
			else if (this.queryToUse.Equals("proc_ar_GetEntitiesLikeNameAndNamespace"))
			{
				array = this.metadataCatalog.ServiceApplicationProxy.GetEntitiesLikeNameAndNamespace(this.@namespace, this.name, CultureInfo.CurrentUICulture.LCID, this.activeOnly, this.metadataCatalog.PartitionId);
			}
			else if (this.queryToUse.Equals("proc_ar_GetEntityWithNameAndNamespace"))
			{
				array = new EntityStruct[] { this.metadataCatalog.ServiceApplicationProxy.GetEntityWithNameAndNamespace(this.@namespace, this.name, this.metadataCatalog.PartitionId) };
			}
			else if (this.queryToUse.Equals("proc_ar_GetEntityWithNameAndNamespaceAndVersion"))
			{
				array = new EntityStruct[] { this.metadataCatalog.ServiceApplicationProxy.GetEntityWithNameAndNamespaceAndVersion(this.@namespace, this.name, this.version, this.metadataCatalog.PartitionId) };
			}
			foreach (EntityStruct entityStruct in array)
			{
				this.entities.Add(new Entity(entityStruct.Id, entityStruct.Name, entityStruct.Namespace, entityStruct.IsCached, entityStruct.Version.ToString(), entityStruct.Active, entityStruct.ObjectVersion, string.Empty, entityStruct.EstimatedInstanceCount, entityStruct.CacheUsage, entityStruct.LobSystemId, this.metadataCatalog));
			}
		}

		// Token: 0x0401A3EE RID: 107502
		private LobSystem lobSystem;

		// Token: 0x0401A3EF RID: 107503
		private bool activeOnly;

		// Token: 0x0401A3F0 RID: 107504
		private string @namespace;

		// Token: 0x0401A3F1 RID: 107505
		private string name;

		// Token: 0x0401A3F2 RID: 107506
		private Version version;

		// Token: 0x0401A3F3 RID: 107507
		private string queryToUse;

		// Token: 0x0401A3F4 RID: 107508
		private Model model;

		// Token: 0x0401A3F5 RID: 107509
		private EntityConstants.EntitiesInModelQuery entitiesInModelQuery;

		// Token: 0x0401A3F6 RID: 107510
		private AdministrationMetadataCatalog metadataCatalog;

		// Token: 0x0401A3F7 RID: 107511
		private IList<Entity> entities;
	}
}
