using System;
using System.Globalization;
using System.Security.Permissions;
using System.Web;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.MobileControls;

[AspNetHostingPermission(SecurityAction.InheritanceDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[Obsolete("The System.Web.Mobile.dll assembly has been deprecated and should no longer be used. For information about how to develop ASP.NET mobile applications, see http://go.microsoft.com/fwlink/?LinkId=157231.")]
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
			base.ErrorMessage = SPResource.GetString("InputLengthGreaterThanMaxLength", 255L);
			base.IsValid = false;
		}
	}
}
