using System.Security.Permissions;
using System.Web;
using System.Web.UI.WebControls;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.WebControls;

[AspNetHostingPermission(SecurityAction.InheritanceDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public class ClusteredDirectionalImage : ClusteredImage
{
	public int LTROffsetX { get; set; }

	public int RTLOffsetX { get; set; }

	public override int OffsetX
	{
		[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
		get
		{
			if (SPResource.GetString("DirectionDirValue") == "ltr")
			{
				return LTROffsetX;
			}
			return RTLOffsetX;
		}
		[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
		set
		{
			int lTROffsetX = (RTLOffsetX = value);
			LTROffsetX = lTROffsetX;
		}
	}

	public int LTROffsetY { get; set; }

	public int RTLOffsetY { get; set; }

	public override int OffsetY
	{
		[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
		get
		{
			if (SPResource.GetString("DirectionDirValue") == "ltr")
			{
				return LTROffsetY;
			}
			return RTLOffsetY;
		}
		[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
		set
		{
			int lTROffsetY = (RTLOffsetY = value);
			LTROffsetY = lTROffsetY;
		}
	}

	public Unit LTRWidth { get; set; }

	public Unit RTLWidth { get; set; }

	public override Unit Width
	{
		[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
		get
		{
			if (SPResource.GetString("DirectionDirValue") == "ltr")
			{
				return LTRWidth;
			}
			return RTLWidth;
		}
		[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
		set
		{
			Unit lTRWidth = (RTLWidth = value);
			LTRWidth = lTRWidth;
		}
	}

	public Unit LTRHeight { get; set; }

	public Unit RTLHeight { get; set; }

	public override Unit Height
	{
		[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
		get
		{
			if (SPResource.GetString("DirectionDirValue") == "ltr")
			{
				return LTRHeight;
			}
			return RTLHeight;
		}
		[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
		set
		{
			Unit lTRHeight = (RTLHeight = value);
			LTRHeight = lTRHeight;
		}
	}
}
