using System;
using System.Drawing;
using System.Security.Permissions;
using System.Web;
using System.Web.UI;
using System.Web.UI.DataVisualization.Charting;
using System.Web.UI.WebControls;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.Office.Server.Internal.Charting.UI.WebControls;

[AspNetHostingPermission(SecurityAction.InheritanceDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[PermissionSet(SecurityAction.InheritanceDemand, Name = "FullTrust")]
[PermissionSet(SecurityAction.LinkDemand, Name = "FullTrust")]
public class PositionSelector : UserControl
{
	protected RadioButton rbtPositionTopNear;

	protected RadioButton rbtPositionTopCenter;

	protected RadioButton rbtPositionTopFar;

	protected RadioButton rbtPositionLeftNear;

	protected RadioButton rbtPositionLeftCenter;

	protected RadioButton rbtPositionLeftFar;

	protected RadioButton rbtPositionRightNear;

	protected RadioButton rbtPositionRightCenter;

	protected RadioButton rbtPositionRightFar;

	protected RadioButton rbtPositionBottomNear;

	protected RadioButton rbtPositionBottomCenter;

	protected RadioButton rbtPositionBottomFar;

	public void LoadUI(Legend legend)
	{
		Verify.ArgumentNotNull(legend, "legend", 0u, ULSCat.msoulscat_mosschart);
		Docking docking = (Docking)Enum.Parse(typeof(Docking), legend.Docking.ToString());
		StringAlignment alignment = legend.Alignment;
		SetAlignmentDocking(docking, alignment);
	}

	public void LoadUI(Title title)
	{
		Verify.ArgumentNotNull(title, "title", 0u, ULSCat.msoulscat_mosschart);
		Docking docking = title.Docking;
		StringAlignment alignment = Convert_ContentAlignmentIntoStringAlignment(title.Alignment, docking);
		SetAlignmentDocking(docking, alignment);
	}

	public void SaveUI(Legend legend)
	{
		Verify.ArgumentNotNull(legend, "legend", 0u, ULSCat.msoulscat_mosschart);
		legend.Docking = (Docking)Enum.Parse(typeof(Docking), GetDocking().ToString());
		legend.Alignment = GetAlignment();
	}

	public static void SaveUI(Legend legend, string radioValue)
	{
		Verify.ArgumentNotNull(legend, "legend", 0u, ULSCat.msoulscat_mosschart);
		Verify.ArgumentNotEmpty(radioValue, "radioValue", 0u, ULSCat.msoulscat_mosschart);
		legend.Docking = (Docking)Enum.Parse(typeof(Docking), GetDocking(radioValue).ToString());
		legend.Alignment = GetAlignment(radioValue);
	}

	public void SaveUI(Title title)
	{
		Verify.ArgumentNotNull(title, "title", 0u, ULSCat.msoulscat_mosschart);
		title.Docking = GetDocking();
		title.Alignment = Convert_StringAlignmentIntoContentAlignment(GetAlignment(), title.Docking);
	}

	public static void SaveUI(Title title, string radioValue)
	{
		Verify.ArgumentNotNull(title, "title", 0u, ULSCat.msoulscat_mosschart);
		Verify.ArgumentNotEmpty(radioValue, "radioValue", 0u, ULSCat.msoulscat_mosschart);
		title.Docking = GetDocking(radioValue);
		title.Alignment = Convert_StringAlignmentIntoContentAlignment(GetAlignment(radioValue), title.Docking);
	}

	public void SetCallbackFunctions(string command, ChartPreview chartPreview)
	{
		Verify.ArgumentNotEmpty(command, "command", 0u, ULSCat.msoulscat_mosschart);
		Verify.ArgumentNotNull(chartPreview, "chartPreview", 0u, ULSCat.msoulscat_mosschart);
		rbtPositionTopNear.Attributes.Add("onclick", chartPreview.GetCallbackFunction(command, ClientID, rbtPositionTopNear));
		rbtPositionTopCenter.Attributes.Add("onclick", chartPreview.GetCallbackFunction(command, ClientID, rbtPositionTopCenter));
		rbtPositionTopFar.Attributes.Add("onclick", chartPreview.GetCallbackFunction(command, ClientID, rbtPositionTopFar));
		rbtPositionLeftNear.Attributes.Add("onclick", chartPreview.GetCallbackFunction(command, ClientID, rbtPositionLeftNear));
		rbtPositionLeftCenter.Attributes.Add("onclick", chartPreview.GetCallbackFunction(command, ClientID, rbtPositionLeftCenter));
		rbtPositionLeftFar.Attributes.Add("onclick", chartPreview.GetCallbackFunction(command, ClientID, rbtPositionLeftFar));
		rbtPositionRightNear.Attributes.Add("onclick", chartPreview.GetCallbackFunction(command, ClientID, rbtPositionRightNear));
		rbtPositionRightCenter.Attributes.Add("onclick", chartPreview.GetCallbackFunction(command, ClientID, rbtPositionRightCenter));
		rbtPositionRightFar.Attributes.Add("onclick", chartPreview.GetCallbackFunction(command, ClientID, rbtPositionRightFar));
		rbtPositionBottomNear.Attributes.Add("onclick", chartPreview.GetCallbackFunction(command, ClientID, rbtPositionBottomNear));
		rbtPositionBottomCenter.Attributes.Add("onclick", chartPreview.GetCallbackFunction(command, ClientID, rbtPositionBottomCenter));
		rbtPositionBottomFar.Attributes.Add("onclick", chartPreview.GetCallbackFunction(command, ClientID, rbtPositionBottomFar));
	}

	private Docking GetDocking()
	{
		if (rbtPositionTopNear.Checked || rbtPositionTopCenter.Checked || rbtPositionTopFar.Checked)
		{
			return Docking.Top;
		}
		if (rbtPositionLeftNear.Checked || rbtPositionLeftCenter.Checked || rbtPositionLeftFar.Checked)
		{
			return Docking.Left;
		}
		if (rbtPositionRightNear.Checked || rbtPositionRightCenter.Checked || rbtPositionRightFar.Checked)
		{
			return Docking.Right;
		}
		if (rbtPositionBottomNear.Checked || rbtPositionBottomCenter.Checked || rbtPositionBottomFar.Checked)
		{
			return Docking.Bottom;
		}
		return Docking.Top;
	}

	private StringAlignment GetAlignment()
	{
		if (rbtPositionTopNear.Checked || rbtPositionLeftNear.Checked || rbtPositionRightNear.Checked || rbtPositionBottomNear.Checked)
		{
			return StringAlignment.Near;
		}
		if (rbtPositionTopCenter.Checked || rbtPositionLeftCenter.Checked || rbtPositionRightCenter.Checked || rbtPositionBottomCenter.Checked)
		{
			return StringAlignment.Center;
		}
		if (rbtPositionTopFar.Checked || rbtPositionLeftFar.Checked || rbtPositionRightFar.Checked || rbtPositionBottomFar.Checked)
		{
			return StringAlignment.Far;
		}
		return StringAlignment.Near;
	}

	private void SetAlignmentDocking(Docking docking, StringAlignment alignment)
	{
		rbtPositionTopNear.Checked = docking == Docking.Top && alignment == StringAlignment.Near;
		rbtPositionTopCenter.Checked = docking == Docking.Top && alignment == StringAlignment.Center;
		rbtPositionTopFar.Checked = docking == Docking.Top && alignment == StringAlignment.Far;
		rbtPositionLeftNear.Checked = docking == Docking.Left && alignment == StringAlignment.Near;
		rbtPositionLeftCenter.Checked = docking == Docking.Left && alignment == StringAlignment.Center;
		rbtPositionLeftFar.Checked = docking == Docking.Left && alignment == StringAlignment.Far;
		rbtPositionRightNear.Checked = docking == Docking.Right && alignment == StringAlignment.Near;
		rbtPositionRightCenter.Checked = docking == Docking.Right && alignment == StringAlignment.Center;
		rbtPositionRightFar.Checked = docking == Docking.Right && alignment == StringAlignment.Far;
		rbtPositionBottomNear.Checked = docking == Docking.Bottom && alignment == StringAlignment.Near;
		rbtPositionBottomCenter.Checked = docking == Docking.Bottom && alignment == StringAlignment.Center;
		rbtPositionBottomFar.Checked = docking == Docking.Bottom && alignment == StringAlignment.Far;
	}

	private static Docking GetDocking(string radioValue)
	{
		switch (radioValue)
		{
		case "rbtPositionTopNear":
		case "rbtPositionTopCenter":
		case "rbtPositionTopFar":
			return Docking.Top;
		case "rbtPositionLeftNear":
		case "rbtPositionLeftCenter":
		case "rbtPositionLeftFar":
			return Docking.Left;
		case "rbtPositionRightNear":
		case "rbtPositionRightCenter":
		case "rbtPositionRightFar":
			return Docking.Right;
		case "rbtPositionBottomNear":
		case "rbtPositionBottomCenter":
		case "rbtPositionBottomFar":
			return Docking.Bottom;
		default:
			return Docking.Top;
		}
	}

	private static StringAlignment GetAlignment(string radioValue)
	{
		switch (radioValue)
		{
		case "rbtPositionTopNear":
		case "rbtPositionLeftNear":
		case "rbtPositionRightNear":
		case "rbtPositionBottomNear":
			return StringAlignment.Near;
		case "rbtPositionTopCenter":
		case "rbtPositionLeftCenter":
		case "rbtPositionRightCenter":
		case "rbtPositionBottomCenter":
			return StringAlignment.Center;
		case "rbtPositionTopFar":
		case "rbtPositionLeftFar":
		case "rbtPositionRightFar":
		case "rbtPositionBottomFar":
			return StringAlignment.Far;
		default:
			return StringAlignment.Near;
		}
	}

	private static ContentAlignment Convert_StringAlignmentIntoContentAlignment(StringAlignment alignment, Docking docking)
	{
		switch (alignment)
		{
		case StringAlignment.Near:
			if (docking != Docking.Left)
			{
				return ContentAlignment.MiddleLeft;
			}
			return ContentAlignment.MiddleRight;
		case StringAlignment.Far:
			if (docking != Docking.Left)
			{
				return ContentAlignment.MiddleRight;
			}
			return ContentAlignment.MiddleLeft;
		default:
			return ContentAlignment.MiddleCenter;
		}
	}

	private static StringAlignment Convert_ContentAlignmentIntoStringAlignment(ContentAlignment alignment, Docking docking)
	{
		switch (alignment)
		{
		case ContentAlignment.TopLeft:
		case ContentAlignment.MiddleLeft:
		case ContentAlignment.BottomLeft:
			if (docking != Docking.Left)
			{
				return StringAlignment.Near;
			}
			return StringAlignment.Far;
		case ContentAlignment.TopRight:
		case ContentAlignment.MiddleRight:
		case ContentAlignment.BottomRight:
			if (docking != Docking.Left)
			{
				return StringAlignment.Far;
			}
			return StringAlignment.Near;
		default:
			return StringAlignment.Center;
		}
	}
}
