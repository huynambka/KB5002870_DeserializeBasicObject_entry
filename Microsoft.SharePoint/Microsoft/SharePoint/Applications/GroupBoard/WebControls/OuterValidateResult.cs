using System;
using System.ComponentModel;
using System.Security.Permissions;
using System.Web;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.Applications.GroupBoard.WebControls
{
	// Token: 0x02003574 RID: 13684
	[EditorBrowsable(EditorBrowsableState.Never)]
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
	[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
	[AspNetHostingPermission(SecurityAction.InheritanceDemand, Level = AspNetHostingPermissionLevel.Minimal)]
	public class OuterValidateResult
	{
		// Token: 0x0601FD5E RID: 130398 RVA: 0x00B0956D File Offset: 0x00B0776D
		public OuterValidateResult(bool isValid, string errorMsg)
		{
			this.ErrorMessage = errorMsg;
			this.IsValid = isValid;
		}

		// Token: 0x1700A37C RID: 41852
		// (get) Token: 0x0601FD5F RID: 130399 RVA: 0x00B09583 File Offset: 0x00B07783
		// (set) Token: 0x0601FD60 RID: 130400 RVA: 0x00B0958B File Offset: 0x00B0778B
		public string ErrorMessage
		{
			get
			{
				return this.m_errorMessage;
			}
			set
			{
				this.m_errorMessage = value;
			}
		}

		// Token: 0x1700A37D RID: 41853
		// (get) Token: 0x0601FD61 RID: 130401 RVA: 0x00B09594 File Offset: 0x00B07794
		// (set) Token: 0x0601FD62 RID: 130402 RVA: 0x00B0959C File Offset: 0x00B0779C
		public bool IsValid
		{
			get
			{
				return this.m_valid;
			}
			set
			{
				this.m_valid = value;
			}
		}

		// Token: 0x1700A37E RID: 41854
		// (get) Token: 0x0601FD63 RID: 130403 RVA: 0x00B095A5 File Offset: 0x00B077A5
		public static OuterValidateResult Success
		{
			get
			{
				return new OuterValidateResult(true, string.Empty);
			}
		}

		// Token: 0x0601FD64 RID: 130404 RVA: 0x00B095B2 File Offset: 0x00B077B2
		public static OuterValidateResult Fail(string errorMsg)
		{
			return new OuterValidateResult(false, errorMsg);
		}

		// Token: 0x04019FBF RID: 106431
		private string m_errorMessage;

		// Token: 0x04019FC0 RID: 106432
		private bool m_valid;
	}
}
