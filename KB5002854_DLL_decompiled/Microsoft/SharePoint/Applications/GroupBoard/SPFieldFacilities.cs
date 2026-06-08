using System;
using System.ComponentModel;
using System.Security.Permissions;
using Microsoft.SharePoint.Applications.GroupBoard.MobileControls;
using Microsoft.SharePoint.Applications.GroupBoard.WebControls;
using Microsoft.SharePoint.Client;
using Microsoft.SharePoint.MobileControls;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.WebControls;

namespace Microsoft.SharePoint.Applications.GroupBoard;

[EditorBrowsable(EditorBrowsableState.Never)]
[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
[SubsetCallableType]
public class SPFieldFacilities : SPFieldLookup
{
	[SubsetCallableExcludeMember(SubsetCallableExcludeMemberType.UnsupportedSPType)]
	public override BaseFieldControl FieldRenderingControl
	{
		get
		{
			BaseFieldControl baseFieldControl = new FacilitiesField();
			baseFieldControl.FieldName = base.InternalName;
			return baseFieldControl;
		}
	}

	[Obsolete("The System.Web.Mobile.dll assembly has been deprecated and should no longer be used. For information about how to develop ASP.NET mobile applications, see http://go.microsoft.com/fwlink/?LinkId=157231.")]
	[SubsetCallableExcludeMember(SubsetCallableExcludeMemberType.UnsupportedSPType)]
	public override SPMobileBaseFieldControl FieldRenderingMobileControl => new SPMobileGroupBoardFacilitiesField();

	public SPFieldFacilities(SPFieldCollection fields, string fieldName)
		: base(fields, fieldName)
	{
	}

	public SPFieldFacilities(SPFieldCollection fields, string typeName, string displayName)
		: base(fields, typeName, displayName)
	{
	}

	internal SPFieldFacilities(SPFieldCollection fields, int index)
		: base(fields, index)
	{
	}

	public override object GetFieldValue(string value)
	{
		if (string.IsNullOrEmpty(value))
		{
			return value;
		}
		if (AllowMultipleValues)
		{
			return new SPFieldLookupValueCollection(value);
		}
		return new SPFieldLookupValue(value);
	}
}
