using System;
using System.Security.Permissions;
using Microsoft.SharePoint.Client;
using Microsoft.SharePoint.Mobile.WebControls;
using Microsoft.SharePoint.MobileControls;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.WebControls;

namespace Microsoft.SharePoint;

[ClientCallableType(Name = "FieldComputed", ServerTypeId = "{379B8994-F0E7-4c74-A1E6-185EB8600C3C}")]
[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
[SubsetCallableType]
public class SPFieldComputed : SPField
{
	internal override bool ShowInVersionHistoryDefault => false;

	[ClientCallable]
	public bool EnableLookup
	{
		get
		{
			return GetFieldBoolValue("EnableLookup");
		}
		set
		{
			SetFieldBoolValue("EnableLookup", value);
		}
	}

	[SubsetCallableExcludeMember(SubsetCallableExcludeMemberType.UnsupportedSPType)]
	public override BaseFieldControl FieldRenderingControl
	{
		get
		{
			BaseFieldControl baseFieldControl = new ComputedField();
			baseFieldControl.FieldName = base.InternalName;
			return baseFieldControl;
		}
	}

	[Obsolete("The System.Web.Mobile.dll assembly has been deprecated and should no longer be used. For information about how to develop ASP.NET mobile applications, see http://go.microsoft.com/fwlink/?LinkId=157231.")]
	[SubsetCallableExcludeMember(SubsetCallableExcludeMemberType.UnsupportedSPType)]
	public override Microsoft.SharePoint.MobileControls.SPMobileBaseFieldControl FieldRenderingMobileControl => new Microsoft.SharePoint.MobileControls.SPMobileComputedField();

	[SubsetCallableExcludeMember(SubsetCallableExcludeMemberType.UnsupportedSPType)]
	public override Microsoft.SharePoint.Mobile.WebControls.SPMobileBaseFieldControl FieldRenderingMobileWebControl => new Microsoft.SharePoint.Mobile.WebControls.SPMobileComputedField();

	public SPFieldComputed(SPFieldCollection fields, string fieldName)
		: base(fields, fieldName)
	{
	}

	public SPFieldComputed(SPFieldCollection fields, string typeName, string displayName)
		: base(fields, typeName, displayName)
	{
	}

	internal SPFieldComputed(SPFieldCollection fields, int index)
		: base(fields, index)
	{
	}
}
