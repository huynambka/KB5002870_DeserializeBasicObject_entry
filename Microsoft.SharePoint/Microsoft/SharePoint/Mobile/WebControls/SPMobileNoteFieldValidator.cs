using System;
using System.Globalization;
using System.Security.Permissions;
using System.Web;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.Mobile.WebControls
{
	// Token: 0x020025E0 RID: 9696
	[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	[AspNetHostingPermission(SecurityAction.InheritanceDemand, Level = AspNetHostingPermissionLevel.Minimal)]
	[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
	public sealed class SPMobileNoteFieldValidator : SPMobileFieldValidator
	{
		// Token: 0x17007178 RID: 29048
		// (get) Token: 0x060179DF RID: 96735 RVA: 0x008FBA51 File Offset: 0x008F9C51
		internal SPFieldMultiLineText NoteField
		{
			get
			{
				return this.Field as SPFieldMultiLineText;
			}
		}

		// Token: 0x060179E0 RID: 96736 RVA: 0x008FBA60 File Offset: 0x008F9C60
		[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
		public override void Validate()
		{
			base.Validate();
			if (this.FieldControl.List != null && this.FieldControl.List.BaseType == SPBaseType.DocumentLibrary && this.NoteField != null && this.NoteField.UnlimitedLengthInDocumentLibrary && this.FieldControl.Value != null && (long)Convert.ToString(this.FieldControl.Value, CultureInfo.InvariantCulture).Length > 255L)
			{
				base.ErrorMessage = SPResource.GetString(CultureInfo.CurrentUICulture, "InputLengthGreaterThanMaxLength", new object[] { 255L });
				base.IsValid = false;
			}
		}
	}
}
