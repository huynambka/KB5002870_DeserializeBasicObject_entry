using System;
using System.Globalization;
using System.Security.Permissions;
using Microsoft.BusinessData;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.BusinessData.Administration
{
	// Token: 0x020035D4 RID: 13780
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	public sealed class IdentifierReference
	{
		// Token: 0x060200A1 RID: 131233 RVA: 0x00B1944C File Offset: 0x00B1764C
		internal IdentifierReference(uint rawId, AdministrationMetadataCatalog catalog)
		{
			if (catalog == null)
			{
				throw new ArgumentNullException("catalog");
			}
			this.catalog = catalog;
			this.materializedIdentifierId = rawId;
			Identifier byId = Identifier.GetById(rawId, catalog);
			Entity entity = byId.Entity;
			this.identifierEntityReference = new EntityReference(entity.Id, catalog);
			this.identifierName = byId.Name;
		}

		// Token: 0x060200A2 RID: 131234 RVA: 0x00B194A8 File Offset: 0x00B176A8
		public IdentifierReference(string identifierName, EntityReference identifierEntityReference, AdministrationMetadataCatalog catalog)
		{
			if (identifierName == null)
			{
				throw new ArgumentNullException("identifierName");
			}
			if (identifierEntityReference == null)
			{
				throw new ArgumentNullException("identifierEntityReference");
			}
			if (catalog == null)
			{
				throw new ArgumentNullException("catalog");
			}
			this.identifierName = identifierName;
			this.identifierEntityReference = identifierEntityReference;
			this.catalog = catalog;
		}

		// Token: 0x1700A46D RID: 42093
		// (get) Token: 0x060200A3 RID: 131235 RVA: 0x00B194FA File Offset: 0x00B176FA
		public string Name
		{
			get
			{
				return this.identifierName;
			}
		}

		// Token: 0x1700A46E RID: 42094
		// (get) Token: 0x060200A4 RID: 131236 RVA: 0x00B19502 File Offset: 0x00B17702
		public EntityReference EntityReference
		{
			get
			{
				return this.identifierEntityReference;
			}
		}

		// Token: 0x060200A5 RID: 131237 RVA: 0x00B1950A File Offset: 0x00B1770A
		internal bool IsResolved()
		{
			return this.materializedIdentifierId != 0U;
		}

		// Token: 0x060200A6 RID: 131238 RVA: 0x00B19517 File Offset: 0x00B17717
		public Identifier TryGetIdentifier()
		{
			return this.GetIdentifier(false);
		}

		// Token: 0x060200A7 RID: 131239 RVA: 0x00B19520 File Offset: 0x00B17720
		public Identifier GetIdentifier()
		{
			return this.GetIdentifier(true);
		}

		// Token: 0x060200A8 RID: 131240 RVA: 0x00B1952C File Offset: 0x00B1772C
		internal Identifier GetIdentifier(bool throwIfNotFound)
		{
			Entity entity = this.identifierEntityReference.GetEntity(throwIfNotFound);
			if (entity != null)
			{
				bool flag = false;
				foreach (Identifier identifier in entity.Identifiers)
				{
					if (identifier.Name.Equals(this.identifierName))
					{
						this.materializedIdentifierId = identifier.Id;
						flag = true;
						break;
					}
				}
				if (!flag && throwIfNotFound)
				{
					throw new MetadataObjectNotFoundException(string.Format(CultureInfo.CurrentCulture, Resources.ResourceManager.GetString("ApplicationRegistry_UnboundReference_Identifier"), new object[] { this.identifierName, entity.Name, entity.Namespace }), typeof(Identifier), string.Format(CultureInfo.CurrentCulture, Resources.ResourceManager.GetString("ApplicationRegistry_MetadataObjectSearchCriterion_ByName"), new object[] { this.identifierName }));
				}
			}
			if (this.materializedIdentifierId != 0U)
			{
				return Identifier.GetById(this.materializedIdentifierId, this.catalog);
			}
			return null;
		}

		// Token: 0x0401A412 RID: 107538
		private string identifierName;

		// Token: 0x0401A413 RID: 107539
		private EntityReference identifierEntityReference;

		// Token: 0x0401A414 RID: 107540
		private AdministrationMetadataCatalog catalog;

		// Token: 0x0401A415 RID: 107541
		private uint materializedIdentifierId;
	}
}
