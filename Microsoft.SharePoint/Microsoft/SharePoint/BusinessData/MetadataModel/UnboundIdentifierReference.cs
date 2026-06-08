using System;
using System.Globalization;
using System.Security.Permissions;
using Microsoft.BusinessData;
using Microsoft.BusinessData.MetadataModel;
using Microsoft.SharePoint.BusinessData.Infrastructure;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.BusinessData.MetadataModel
{
	// Token: 0x02003644 RID: 13892
	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
	internal class UnboundIdentifierReference : MarshalByRefObject, IIdentifierReference
	{
		// Token: 0x0602041B RID: 132123 RVA: 0x00B2DA46 File Offset: 0x00B2BC46
		public UnboundIdentifierReference(string identifierName, IEntity entity)
		{
			if (identifierName == null)
			{
				throw new ArgumentNullException("identifierName");
			}
			if (entity == null)
			{
				throw new ArgumentNullException("entity");
			}
			this.identifierName = identifierName;
			this.entity = entity;
		}

		// Token: 0x0602041C RID: 132124 RVA: 0x00B2DA78 File Offset: 0x00B2BC78
		public UnboundIdentifierReference(string identifierName, UnboundEntityReference identifierEntityReference)
		{
			if (identifierName == null)
			{
				throw new ArgumentNullException("identifierName");
			}
			if (identifierEntityReference == null)
			{
				throw new ArgumentNullException("identifierEntityReference");
			}
			this.identifierName = identifierName;
			this.identifierEntityReference = identifierEntityReference;
		}

		// Token: 0x0602041D RID: 132125 RVA: 0x00B2DAAC File Offset: 0x00B2BCAC
		public IIdentifier Bind(IMetadataCatalog metadataCatalog)
		{
			IEntity entity = this.entity ?? this.identifierEntityReference.Bind(metadataCatalog);
			foreach (IIdentifier identifier in entity.GetIdentifiers())
			{
				if (identifier.Name.Equals(this.identifierName))
				{
					return identifier;
				}
			}
			throw new MetadataObjectNotFoundException(string.Format(CultureInfo.CurrentCulture, Resources.ResourceManager.GetString("ApplicationRegistry_UnboundReference_IdentifierBind"), new object[] { this.identifierName, entity.Name, entity.Namespace }), typeof(IIdentifier), string.Format(CultureInfo.CurrentCulture, Resources.ResourceManager.GetString("ApplicationRegistry_MetadataObjectSearchCriterion_ByNameAndNamespace"), new object[] { entity.Name, entity.Namespace }), ExceptionHelper.Instance);
		}

		// Token: 0x0602041E RID: 132126 RVA: 0x00B2DBB4 File Offset: 0x00B2BDB4
		public bool TryBind(IMetadataCatalog metadataCatalog, out IIdentifier identifier)
		{
			if (this.entity == null && !this.identifierEntityReference.TryBind(metadataCatalog, out this.entity))
			{
				identifier = null;
				return false;
			}
			identifier = this.Bind(metadataCatalog);
			return true;
		}

		// Token: 0x1700A517 RID: 42263
		// (get) Token: 0x0602041F RID: 132127 RVA: 0x00B2DBE1 File Offset: 0x00B2BDE1
		public IEntityReference Entity
		{
			get
			{
				if (this.entity == null)
				{
					return this.identifierEntityReference;
				}
				return new UnboundEntityReference(this.entity);
			}
		}

		// Token: 0x1700A518 RID: 42264
		// (get) Token: 0x06020420 RID: 132128 RVA: 0x00B2DBFD File Offset: 0x00B2BDFD
		public string Name
		{
			get
			{
				return this.identifierName;
			}
		}

		// Token: 0x0401A57D RID: 107901
		private string identifierName;

		// Token: 0x0401A57E RID: 107902
		private UnboundEntityReference identifierEntityReference;

		// Token: 0x0401A57F RID: 107903
		private IEntity entity;
	}
}
