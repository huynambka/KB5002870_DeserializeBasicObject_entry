using System;
using System.Collections.Generic;
using System.Globalization;
using System.Security.Permissions;
using Microsoft.BusinessData;
using Microsoft.BusinessData.MetadataModel;
using Microsoft.SharePoint.BusinessData.Infrastructure;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.BusinessData.MetadataModel
{
	// Token: 0x02003641 RID: 13889
	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
	internal class UnboundAssociationReference : MarshalByRefObject, IAssociationReference
	{
		// Token: 0x0602040D RID: 132109 RVA: 0x00B2D769 File Offset: 0x00B2B969
		public UnboundAssociationReference(string associationName, UnboundEntityReference entityReference)
		{
			if (associationName == null)
			{
				throw new ArgumentNullException("associationName");
			}
			if (entityReference == null)
			{
				throw new ArgumentNullException("entityReference");
			}
			this.associationName = associationName;
			this.entityReference = entityReference;
		}

		// Token: 0x0602040E RID: 132110 RVA: 0x00B2D79C File Offset: 0x00B2B99C
		public virtual IAssociation Bind(IMetadataCatalog metadataCatalog)
		{
			IEntity entity = this.entityReference.Bind(metadataCatalog);
			return this.FindAssociationOnEntity(entity);
		}

		// Token: 0x0602040F RID: 132111 RVA: 0x00B2D7C0 File Offset: 0x00B2B9C0
		private IAssociation FindAssociationOnEntity(IEntity e)
		{
			foreach (KeyValuePair<string, IMethodInstance> keyValuePair in e.GetMethodInstances())
			{
				if (keyValuePair.Value.Name.Equals(this.associationName))
				{
					IAssociation association = keyValuePair.Value as IAssociation;
					if (association != null)
					{
						return association;
					}
					throw new MetadataObjectNotFoundException(typeof(IAssociation), string.Format(CultureInfo.CurrentCulture, Resources.ResourceManager.GetString("ApplicationRegistry_MetadataObjectSearchCriterion_ByName"), new object[] { this.associationName }), ExceptionHelper.Instance);
				}
			}
			throw new MetadataObjectNotFoundException(string.Format(CultureInfo.CurrentCulture, Resources.ResourceManager.GetString("ApplicationRegistry_UnboundReference_AssociationBind"), new object[] { this.associationName, e.Name, e.Namespace }), typeof(IAssociation), string.Format(CultureInfo.CurrentCulture, Resources.ResourceManager.GetString("ApplicationRegistry_MetadataObjectSearchCriterion_ByName"), new object[] { this.associationName }), ExceptionHelper.Instance);
		}

		// Token: 0x06020410 RID: 132112 RVA: 0x00B2D900 File Offset: 0x00B2BB00
		public bool TryBind(IMetadataCatalog metadataCatalog, out IAssociation association)
		{
			IEntity entity;
			if (!this.entityReference.TryBind(metadataCatalog, out entity))
			{
				association = null;
				return false;
			}
			association = this.FindAssociationOnEntity(entity);
			return association.IsBound;
		}

		// Token: 0x1700A512 RID: 42258
		// (get) Token: 0x06020411 RID: 132113 RVA: 0x00B2D932 File Offset: 0x00B2BB32
		public IEntityReference Entity
		{
			get
			{
				return this.entityReference;
			}
		}

		// Token: 0x1700A513 RID: 42259
		// (get) Token: 0x06020412 RID: 132114 RVA: 0x00B2D93A File Offset: 0x00B2BB3A
		public string Name
		{
			get
			{
				return this.associationName;
			}
		}

		// Token: 0x0401A578 RID: 107896
		private string associationName;

		// Token: 0x0401A579 RID: 107897
		private UnboundEntityReference entityReference;
	}
}
