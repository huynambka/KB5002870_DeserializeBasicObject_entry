using System;
using System.Collections.Generic;
using System.Globalization;
using System.Security.Permissions;
using Microsoft.BusinessData;
using Microsoft.SharePoint.BusinessData.SharedService;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.BusinessData.Administration
{
	// Token: 0x020035B0 RID: 13744
	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
	public abstract class AssociationGroupError : ActivationError
	{
		// Token: 0x0601FF5A RID: 130906 RVA: 0x00B13C7F File Offset: 0x00B11E7F
		internal AssociationGroupError(ActivationErrorRecordStruct errorStruct)
			: base(errorStruct)
		{
			this.containingAssociationGroupName = errorStruct.ContainingAssociationGroupName;
		}

		// Token: 0x0601FF5B RID: 130907 RVA: 0x00B13C94 File Offset: 0x00B11E94
		public override MetadataObject GetObjectInError(AdministrationMetadataCatalog catalog)
		{
			if (base.ErrorObject == null)
			{
				Entity entity = (Entity)base.GetObjectInError(catalog);
				foreach (AssociationGroup associationGroup in new List<AssociationGroup>(entity.AssociationGroups))
				{
					if (associationGroup.Name.Equals(this.containingAssociationGroupName))
					{
						base.ErrorObject = associationGroup;
						return base.ErrorObject;
					}
				}
				throw new MetadataObjectNotFoundException(string.Format(CultureInfo.CurrentCulture, Resources.ResourceManager.GetString("ApplicationRegistry_MetadataObjectSearchCriterion_ByName"), new object[] { this.containingAssociationGroupName }));
			}
			return base.ErrorObject;
		}

		// Token: 0x1700A41D RID: 42013
		// (get) Token: 0x0601FF5C RID: 130908 RVA: 0x00B13D5C File Offset: 0x00B11F5C
		protected string ContainingAssociationGroupName
		{
			get
			{
				return this.containingAssociationGroupName;
			}
		}

		// Token: 0x0401A3AC RID: 107436
		private string containingAssociationGroupName;
	}
}
