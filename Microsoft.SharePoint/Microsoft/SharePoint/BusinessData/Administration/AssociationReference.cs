using System;
using System.Globalization;
using System.Security.Permissions;
using Microsoft.BusinessData;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.BusinessData.Administration
{
	// Token: 0x020035BF RID: 13759
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
	public class AssociationReference
	{
		// Token: 0x0601FFC6 RID: 131014 RVA: 0x00B15888 File Offset: 0x00B13A88
		internal AssociationReference(uint rawId, AdministrationMetadataCatalog catalog)
		{
			if (catalog == null)
			{
				throw new ArgumentNullException("catalog");
			}
			this.catalog = catalog;
			this.materializedAssociationId = rawId;
			Association byId = Association.GetById(rawId, catalog);
			Entity entity = byId.Method.Entity;
			this.entityReference = new EntityReference(entity.Id, catalog);
			this.associationName = byId.Name;
		}

		// Token: 0x0601FFC7 RID: 131015 RVA: 0x00B158EC File Offset: 0x00B13AEC
		public AssociationReference(string associationName, EntityReference entityReference, AdministrationMetadataCatalog catalog)
		{
			if (associationName == null)
			{
				throw new ArgumentNullException("associationName");
			}
			if (entityReference == null)
			{
				throw new ArgumentNullException("entityReference");
			}
			if (catalog == null)
			{
				throw new ArgumentNullException("catalog");
			}
			this.associationName = associationName;
			this.entityReference = entityReference;
			this.catalog = catalog;
		}

		// Token: 0x1700A432 RID: 42034
		// (get) Token: 0x0601FFC8 RID: 131016 RVA: 0x00B1593E File Offset: 0x00B13B3E
		public virtual string Name
		{
			get
			{
				return this.associationName;
			}
		}

		// Token: 0x1700A433 RID: 42035
		// (get) Token: 0x0601FFC9 RID: 131017 RVA: 0x00B15946 File Offset: 0x00B13B46
		public virtual EntityReference EntityReference
		{
			get
			{
				return this.entityReference;
			}
		}

		// Token: 0x0601FFCA RID: 131018 RVA: 0x00B1594E File Offset: 0x00B13B4E
		internal virtual bool IsResolved()
		{
			return this.materializedAssociationId != 0U;
		}

		// Token: 0x0601FFCB RID: 131019 RVA: 0x00B1595B File Offset: 0x00B13B5B
		public virtual Association TryGetAssociation()
		{
			return this.GetAssociation(false);
		}

		// Token: 0x0601FFCC RID: 131020 RVA: 0x00B15964 File Offset: 0x00B13B64
		public virtual Association GetAssociation()
		{
			return this.GetAssociation(true);
		}

		// Token: 0x1700A434 RID: 42036
		// (get) Token: 0x0601FFCD RID: 131021 RVA: 0x00B1596D File Offset: 0x00B13B6D
		internal AdministrationMetadataCatalog Catalog
		{
			get
			{
				return this.catalog;
			}
		}

		// Token: 0x0601FFCE RID: 131022 RVA: 0x00B15978 File Offset: 0x00B13B78
		private Association GetAssociation(bool throwIfNotFound)
		{
			Entity entity = this.entityReference.TryGetEntity();
			if (entity != null)
			{
				bool flag = false;
				foreach (MethodInstance methodInstance in entity.MethodInstances)
				{
					Association association = methodInstance as Association;
					if (association != null && association.Name.Equals(this.associationName))
					{
						this.materializedAssociationId = association.Id;
						flag = true;
						break;
					}
				}
				if (!flag && throwIfNotFound)
				{
					throw new MetadataObjectNotFoundException(string.Format(CultureInfo.CurrentCulture, Resources.ResourceManager.GetString("ApplicationRegistry_UnboundReference_Association"), new object[] { this.associationName, entity.Name, entity.Namespace }), typeof(Association), string.Format(CultureInfo.CurrentCulture, Resources.ResourceManager.GetString("ApplicationRegistry_MetadataObjectSearchCriterion_ByName"), new object[] { this.associationName }));
				}
			}
			if (this.materializedAssociationId != 0U)
			{
				return Association.GetById(this.materializedAssociationId, this.catalog);
			}
			return null;
		}

		// Token: 0x0401A3C1 RID: 107457
		private string associationName;

		// Token: 0x0401A3C2 RID: 107458
		private EntityReference entityReference;

		// Token: 0x0401A3C3 RID: 107459
		private AdministrationMetadataCatalog catalog;

		// Token: 0x0401A3C4 RID: 107460
		private uint materializedAssociationId;
	}
}
