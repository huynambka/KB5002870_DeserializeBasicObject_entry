using System.Security.Permissions;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using Microsoft.SharePoint.Publishing.Internal;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.Publishing.WebControls;

[AspNetHostingPermission(SecurityAction.InheritanceDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public sealed class PublishingPageVersionStyleIndicator : WebControl
{
	private string majorVersionStyle;

	private string minorVersionStyle;

	private string checkedOutVersionStyle;

	public string MajorVersionStyle
	{
		get
		{
			return majorVersionStyle;
		}
		set
		{
			majorVersionStyle = value;
		}
	}

	public string MinorVersionStyle
	{
		get
		{
			return minorVersionStyle;
		}
		set
		{
			minorVersionStyle = value;
		}
	}

	public string CheckedOutVersionStyle
	{
		get
		{
			return checkedOutVersionStyle;
		}
		set
		{
			checkedOutVersionStyle = value;
		}
	}

	public PublishingPageVersionStyleIndicator()
	{
		majorVersionStyle = string.Empty;
		minorVersionStyle = string.Empty;
		checkedOutVersionStyle = string.Empty;
	}

	[PermissionSet(SecurityAction.InheritanceDemand, Name = "FullTrust")]
	[PermissionSet(SecurityAction.LinkDemand, Name = "FullTrust")]
	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	protected override void Render(HtmlTextWriter writer)
	{
		//IL_0024: Unknown result type (might be due to invalid IL or missing references)
		//IL_002e: Invalid comparison between Unknown and I4
		//IL_0043: Unknown result type (might be due to invalid IL or missing references)
		//IL_0049: Invalid comparison between Unknown and I4
		//IL_005e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0064: Invalid comparison between Unknown and I4
		ICachedListItem contextualListItemCached = ConsoleUtilities.ContextualListItemCached;
		if (contextualListItemCached == null || !contextualListItemCached.HasFile)
		{
			writer.Write(SPHttpUtility.HtmlEncode(majorVersionStyle));
		}
		else if ((int)contextualListItemCached.Level == 255)
		{
			writer.Write(SPHttpUtility.HtmlEncode(checkedOutVersionStyle));
		}
		else if ((int)contextualListItemCached.Level == 2)
		{
			writer.Write(SPHttpUtility.HtmlEncode(minorVersionStyle));
		}
		else if ((int)contextualListItemCached.Level == 1)
		{
			writer.Write(SPHttpUtility.HtmlEncode(majorVersionStyle));
		}
	}
}
