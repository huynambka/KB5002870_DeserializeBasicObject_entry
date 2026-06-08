using System;
using System.Collections.Generic;
using System.Globalization;
using System.Security.Permissions;
using Microsoft.BusinessData;
using Microsoft.SharePoint.BusinessData.SharedService;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.BusinessData.Administration
{
	// Token: 0x020035AF RID: 13743
	[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	public class AssociationCardinalityMismatchError : MethodError
	{
		// Token: 0x0601FF57 RID: 130903 RVA: 0x00B13B4B File Offset: 0x00B11D4B
		internal AssociationCardinalityMismatchError(ActivationErrorRecordStruct errorStruct)
			: base(errorStruct)
		{
			this.associationName = errorStruct.AGAssociationReferenceName;
		}

		// Token: 0x0601FF58 RID: 130904 RVA: 0x00B13B60 File Offset: 0x00B11D60
		public override MetadataObject GetObjectInError(AdministrationMetadataCatalog catalog)
		{
			if (base.ErrorObject == null)
			{
				Method method = (Method)base.GetObjectInError(catalog);
				foreach (MethodInstance methodInstance in new List<MethodInstance>(method.MethodInstances))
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

		// Token: 0x0601FF59 RID: 130905 RVA: 0x00B13C28 File Offset: 0x00B11E28
		public override string ToString()
		{
			return string.Format(CultureInfo.CurrentCulture, Resources.ResourceManager.GetString("ApplicationRegistry_EntityActivate_AssociationCardinalityMismatch"), new object[]
			{
				this.associationName,
				base.ContainingEntityName,
				base.ContainingEntityVersion.ToString(),
				base.ContainingEntityNamespace
			});
		}

		// Token: 0x0401A3AB RID: 107435
		private string associationName;
	}
}
