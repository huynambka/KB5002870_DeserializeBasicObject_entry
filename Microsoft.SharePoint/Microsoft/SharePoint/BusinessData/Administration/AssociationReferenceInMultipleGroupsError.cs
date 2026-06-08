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
	// Token: 0x020035B8 RID: 13752
	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
	public class AssociationReferenceInMultipleGroupsError : ActivationError
	{
		// Token: 0x0601FF70 RID: 130928 RVA: 0x00B1415B File Offset: 0x00B1235B
		internal AssociationReferenceInMultipleGroupsError(ActivationErrorRecordStruct errorStruct)
			: base(errorStruct)
		{
			this.associationName = errorStruct.AGAssociationReferenceName;
		}

		// Token: 0x0601FF71 RID: 130929 RVA: 0x00B14170 File Offset: 0x00B12370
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

		// Token: 0x0601FF72 RID: 130930 RVA: 0x00B1423C File Offset: 0x00B1243C
		public override string ToString()
		{
			return string.Format(CultureInfo.CurrentCulture, Resources.ResourceManager.GetString("ApplicationRegistry_EntityActivate_AssociationReferenceInMultipleGroups"), new object[]
			{
				this.associationName,
				base.ContainingEntityName,
				base.ContainingEntityVersion.ToString(),
				base.ContainingEntityNamespace
			});
		}

		// Token: 0x0401A3B1 RID: 107441
		private string associationName;
	}
}
