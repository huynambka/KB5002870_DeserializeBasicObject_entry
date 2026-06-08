using System;
using System.Collections.Generic;
using System.Globalization;
using System.Security.Permissions;
using Microsoft.BusinessData;
using Microsoft.SharePoint.BusinessData.SharedService;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.BusinessData.Administration
{
	// Token: 0x020035AE RID: 13742
	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
	public class DestinationNotFromContainingLobSystemError : MethodError
	{
		// Token: 0x0601FF54 RID: 130900 RVA: 0x00B13A15 File Offset: 0x00B11C15
		internal DestinationNotFromContainingLobSystemError(ActivationErrorRecordStruct errorStruct)
			: base(errorStruct)
		{
			this.associationName = errorStruct.AGAssociationReferenceName;
		}

		// Token: 0x0601FF55 RID: 130901 RVA: 0x00B13A2C File Offset: 0x00B11C2C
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

		// Token: 0x0601FF56 RID: 130902 RVA: 0x00B13AF4 File Offset: 0x00B11CF4
		public override string ToString()
		{
			return string.Format(CultureInfo.CurrentCulture, Resources.ResourceManager.GetString("ApplicationRegistry_EntityActivate_DestinationNotFromContainingLobSystem"), new object[]
			{
				this.associationName,
				base.ContainingEntityName,
				base.ContainingEntityVersion.ToString(),
				base.ContainingEntityNamespace
			});
		}

		// Token: 0x0401A3AA RID: 107434
		private string associationName;
	}
}
