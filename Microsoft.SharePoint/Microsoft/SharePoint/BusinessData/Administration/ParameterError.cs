using System;
using System.Collections.Generic;
using System.Globalization;
using System.Security.Permissions;
using Microsoft.BusinessData;
using Microsoft.SharePoint.BusinessData.SharedService;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.BusinessData.Administration
{
	// Token: 0x020035AA RID: 13738
	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
	public abstract class ParameterError : MethodError
	{
		// Token: 0x0601FF40 RID: 130880 RVA: 0x00B136E9 File Offset: 0x00B118E9
		internal ParameterError(ActivationErrorRecordStruct errorStruct)
			: base(errorStruct)
		{
			this.containingParameterName = errorStruct.ContainingParameterName;
		}

		// Token: 0x0601FF41 RID: 130881 RVA: 0x00B13700 File Offset: 0x00B11900
		public override MetadataObject GetObjectInError(AdministrationMetadataCatalog catalog)
		{
			if (base.ErrorObject == null)
			{
				Method method = (Method)base.GetObjectInError(catalog);
				foreach (Parameter parameter in new List<Parameter>(method.Parameters))
				{
					if (parameter.Name.Equals(this.containingParameterName))
					{
						base.ErrorObject = parameter;
						return base.ErrorObject;
					}
				}
				throw new MetadataObjectNotFoundException(string.Format(CultureInfo.CurrentCulture, Resources.ResourceManager.GetString("ApplicationRegistry_MetadataObjectSearchCriterion_ByName"), new object[] { this.containingParameterName }));
			}
			return base.ErrorObject;
		}

		// Token: 0x1700A413 RID: 42003
		// (get) Token: 0x0601FF42 RID: 130882 RVA: 0x00B137C8 File Offset: 0x00B119C8
		protected string ContainingParameterName
		{
			get
			{
				return this.containingParameterName;
			}
		}

		// Token: 0x0401A3A0 RID: 107424
		private string containingParameterName;
	}
}
