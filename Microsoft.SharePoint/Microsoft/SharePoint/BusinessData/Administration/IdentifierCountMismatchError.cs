using System;
using System.Globalization;
using System.Security.Permissions;
using Microsoft.BusinessData;
using Microsoft.SharePoint.BusinessData.SharedService;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.BusinessData.Administration
{
	// Token: 0x020035A9 RID: 13737
	[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	public class IdentifierCountMismatchError : MethodError
	{
		// Token: 0x0601FF3C RID: 130876 RVA: 0x00B1364C File Offset: 0x00B1184C
		internal IdentifierCountMismatchError(ActivationErrorRecordStruct errorStruct)
			: base(errorStruct)
		{
			this.tdIDEntityReferenceName = errorStruct.TDIDEntityReferenceName;
			this.tdIDEntityReferenceNamespace = errorStruct.TDIDEntityReferenceNamespace;
		}

		// Token: 0x0601FF3D RID: 130877 RVA: 0x00B13670 File Offset: 0x00B11870
		public override string ToString()
		{
			return string.Format(CultureInfo.CurrentCulture, Resources.ResourceManager.GetString("ApplicationRegistry_EntityActivate_IdentifierSetsDifferDuringSwitchActiveEntityOperation"), new object[]
			{
				base.ContainingMethodName,
				base.ContainingEntityName,
				base.ContainingEntityVersion.ToString(),
				base.ContainingEntityNamespace,
				this.TDIDEntityReferenceName,
				this.TDIDEntityReferenceNamespace
			});
		}

		// Token: 0x1700A411 RID: 42001
		// (get) Token: 0x0601FF3E RID: 130878 RVA: 0x00B136D9 File Offset: 0x00B118D9
		protected string TDIDEntityReferenceName
		{
			get
			{
				return this.tdIDEntityReferenceName;
			}
		}

		// Token: 0x1700A412 RID: 42002
		// (get) Token: 0x0601FF3F RID: 130879 RVA: 0x00B136E1 File Offset: 0x00B118E1
		protected string TDIDEntityReferenceNamespace
		{
			get
			{
				return this.tdIDEntityReferenceNamespace;
			}
		}

		// Token: 0x0401A39E RID: 107422
		private string tdIDEntityReferenceName;

		// Token: 0x0401A39F RID: 107423
		private string tdIDEntityReferenceNamespace;
	}
}
