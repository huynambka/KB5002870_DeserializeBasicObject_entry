using System;
using System.Collections.Generic;
using System.Globalization;
using System.Security.Permissions;
using Microsoft.BusinessData;
using Microsoft.BusinessData.MetadataModel;
using Microsoft.SharePoint.BusinessData.SharedService;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.BusinessData.Administration
{
	// Token: 0x020035B7 RID: 13751
	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
	public class AssociationGroupAloneBulkNavigatorError : ActivationError
	{
		// Token: 0x0601FF6D RID: 130925 RVA: 0x00B14023 File Offset: 0x00B12223
		internal AssociationGroupAloneBulkNavigatorError(ActivationErrorRecordStruct errorStruct)
			: base(errorStruct)
		{
			this.associationName = errorStruct.AGAssociationReferenceName;
		}

		// Token: 0x0601FF6E RID: 130926 RVA: 0x00B14038 File Offset: 0x00B12238
		public override MetadataObject GetObjectInError(AdministrationMetadataCatalog catalog)
		{
			if (base.ErrorObject == null)
			{
				Entity entity = (Entity)base.GetObjectInError(catalog);
				foreach (MethodInstance methodInstance in new List<MethodInstance>(entity.GetMethodInstances(MethodInstanceType.BulkAssociationNavigator)))
				{
					if (methodInstance.Name.Equals(this.associationName))
					{
						base.ErrorObject = methodInstance;
						return base.ErrorObject;
					}
				}
				throw new MetadataObjectNotFoundException(string.Format(CultureInfo.CurrentCulture, Resources.ResourceManager.GetString("ApplicationRegistry_MetadataObjectSearchCriterion_ByName"), new object[] { this.associationName }));
			}
			return base.ErrorObject;
		}

		// Token: 0x0601FF6F RID: 130927 RVA: 0x00B14104 File Offset: 0x00B12304
		public override string ToString()
		{
			return string.Format(CultureInfo.CurrentCulture, Resources.ResourceManager.GetString("ApplicationRegistry_EntityActivate_AssociationGroupBulkNavigatorWithoutNavigator"), new object[]
			{
				this.associationName,
				base.ContainingEntityName,
				base.ContainingEntityVersion.ToString(),
				base.ContainingEntityNamespace
			});
		}

		// Token: 0x0401A3B0 RID: 107440
		private string associationName;
	}
}
