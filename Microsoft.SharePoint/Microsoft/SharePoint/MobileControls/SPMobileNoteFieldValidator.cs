using System;
using System.Globalization;
using System.Security.Permissions;
using System.Web;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.MobileControls
{
	// Token: 0x020026C3 RID: 9923
	[Obsolete("The System.Web.Mobile.dll assembly has been deprecated and should no longer be used. For information about how to develop ASP.NET mobile applications, see http://go.microsoft.com/fwlink/?LinkId=157231.")]
	[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	[AspNetHostingPermission(SecurityAction.InheritanceDemand, Level = AspNetHostingPermissionLevel.Minimal)]
	[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
	public sealed class SPMobileNoteFieldValidator : SPMobileFieldValidator
	{
		// Token: 0x170073C1 RID: 29633
		// (get) Token: 0x06017ED8 RID: 98008 RVA: 0x0090CFAD File Offset: 0x0090B1AD
		internal SPFieldMultiLineText NoteField
		{
			get
			{
				return this.Field as SPFieldMultiLineText;
			}
		}

		// Token: 0x06017ED9 RID: 98009 RVA: 0x0090CFBC File Offset: 0x0090B1BC
		[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
		public override void Validate()
		{
			base.Validate();
			if (this.FieldControl.List != null && this.FieldControl.List.BaseType == SPBaseType.DocumentLibrary && this.NoteField != null && this.NoteField.UnlimitedLengthInDocumentLibrary && this.FieldControl.Value != null && (long)Convert.ToString(this.FieldControl.Value, CultureInfo.InvariantCulture).Length > 255L)
			{
				base.ErrorMessage = SPResource.GetString("InputLengthGreaterThanMaxLength", new object[] { 255L });
				base.IsValid = false;
			}
		}
	}
}
