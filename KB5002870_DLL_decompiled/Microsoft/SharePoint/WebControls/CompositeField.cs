using System;
using System.Security.Permissions;
using System.Web;
using System.Web.UI;
using Microsoft.SharePoint.Internal;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.WebControls;

[AspNetHostingPermission(SecurityAction.InheritanceDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[ParseChildren(true)]
[PersistChildren(false)]
[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public class CompositeField : FieldMetadata
{
	private static readonly Guid DipMinFieldKillSwitchId = new Guid("a43ca3db-4557-4a55-8f1b-8e0586892561");

	protected override string DefaultTemplateName
	{
		get
		{
			if (!SPKillSwitch.IsActivated(DipMinFieldKillSwitchId, "03/24/2017", "InfoPath_DipReplacement"))
			{
				if (base.ControlMode == SPControlMode.Display)
				{
					return "DisplayCompositeField";
				}
				if (SPRequestParameterUtility.HasParameter(HttpContext.Current.Request, "Minimized"))
				{
					return "MinimizeCompositeField";
				}
				return "CompositeField";
			}
			if (base.ControlMode == SPControlMode.Display)
			{
				return "DisplayCompositeField";
			}
			return "CompositeField";
		}
	}

	public override bool Visible
	{
		[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
		get
		{
			if (Field == null || Field.Hidden)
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
}
