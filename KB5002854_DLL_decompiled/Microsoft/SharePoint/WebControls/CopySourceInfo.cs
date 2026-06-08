using System;
using System.Security.Permissions;
using System.Web;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.WebControls;

[AspNetHostingPermission(SecurityAction.InheritanceDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public sealed class CopySourceInfo : FormComponent
{
	public override bool Visible
	{
		[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
		get
		{
			if (base.ControlMode == SPControlMode.New || base.ItemContext.InSavePostBack || !IsCopySourceValid(ListItem.CopySource))
			{
				return false;
			}
			return base.Visible;
		}
		[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
		set
		{
			base.Visible = value;
		}
	}

	public override bool ComponentRequiresPostback => false;

	protected override string DefaultTemplateName => "CopySourceInfo";

	internal static bool IsCopySourceValid(string copySource)
	{
		bool flag = false;
		if (string.IsNullOrEmpty(copySource))
		{
			flag = true;
		}
		else
		{
			try
			{
				new Uri(copySource);
			}
			catch (UriFormatException)
			{
				flag = true;
			}
			catch (ArgumentNullException)
			{
				flag = true;
			}
		}
		return !flag;
	}
}
