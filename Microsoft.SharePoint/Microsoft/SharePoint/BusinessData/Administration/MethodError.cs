using System;
using System.Collections.Generic;
using System.Globalization;
using System.Security.Permissions;
using Microsoft.BusinessData;
using Microsoft.SharePoint.BusinessData.SharedService;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.BusinessData.Administration
{
	// Token: 0x020035A8 RID: 13736
	[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	public abstract class MethodError : ActivationError
	{
		// Token: 0x0601FF39 RID: 130873 RVA: 0x00B13567 File Offset: 0x00B11767
		internal MethodError(ActivationErrorRecordStruct errorStruct)
			: base(errorStruct)
		{
			this.containingMethodName = errorStruct.ContainingMethodName;
		}

		// Token: 0x0601FF3A RID: 130874 RVA: 0x00B1357C File Offset: 0x00B1177C
		public override MetadataObject GetObjectInError(AdministrationMetadataCatalog catalog)
		{
			if (base.ErrorObject == null)
			{
				Entity entity = (Entity)base.GetObjectInError(catalog);
				foreach (Method method in new List<Method>(entity.Methods))
				{
					if (method.Name.Equals(this.containingMethodName))
					{
						base.ErrorObject = method;
						return base.ErrorObject;
					}
				}
				throw new MetadataObjectNotFoundException(string.Format(CultureInfo.CurrentCulture, Resources.ResourceManager.GetString("ApplicationRegistry_MetadataObjectSearchCriterion_ByName"), new object[] { this.containingMethodName }));
			}
			return base.ErrorObject;
		}

		// Token: 0x1700A410 RID: 42000
		// (get) Token: 0x0601FF3B RID: 130875 RVA: 0x00B13644 File Offset: 0x00B11844
		protected string ContainingMethodName
		{
			get
			{
				return this.containingMethodName;
			}
		}

		// Token: 0x0401A39D RID: 107421
		private string containingMethodName;
	}
}
