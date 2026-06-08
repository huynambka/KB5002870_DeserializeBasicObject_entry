using System;
using System.Globalization;
using System.Security.Permissions;
using System.Web;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.Mobile.WebControls;

[AspNetHostingPermission(SecurityAction.InheritanceDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public sealed class SPMobileNoteFieldValidator : SPMobileFieldValidator
{
	internal SPFieldMultiLineText NoteField => Field as SPFieldMultiLineText;

	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	public override void Validate()
	{
		base.Validate();
		if (FieldControl.List != null && FieldControl.List.BaseType == SPBaseType.DocumentLibrary && NoteField != null && NoteField.UnlimitedLengthInDocumentLibrary && FieldControl.Value != null && (long)Convert.ToString(FieldControl.Value, CultureInfo.InvariantCulture).Length > 255L)
		{
			base.ErrorMessage = SPResource.GetString(CultureInfo.CurrentUICulture, "InputLengthGreaterThanMaxLength", 255L);
			base.IsValid = false;
		}
	}
}
