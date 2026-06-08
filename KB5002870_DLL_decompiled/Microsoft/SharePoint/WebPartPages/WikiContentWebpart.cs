using System.Security.Permissions;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls.WebParts;
using Microsoft.SharePoint.ApplicationRuntime;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.WebControls;

namespace Microsoft.SharePoint.WebPartPages;

[AspNetHostingPermission(SecurityAction.InheritanceDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[ParseChildren(true)]
[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
[SupportsAttributeMarkup(true)]
public sealed class WikiContentWebpart : WebPart
{
	private string _content;

	private string _directive = "<%@ Register TagPrefix=\"SharePoint\" Namespace=\"Microsoft.Sharepoint.WebControls\" Assembly=\"Microsoft.SharePoint, Version=16.0.0.0, Culture=neutral, PublicKeyToken=71e9bce111e9429c\" %>";

	[PersistenceMode(PersistenceMode.InnerProperty)]
	public string Content
	{
		get
		{
			return _content;
		}
		set
		{
			_content = value;
		}
	}

	public string Directive
	{
		get
		{
			return _directive;
		}
		set
		{
			_directive = value;
		}
	}

	[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
	public WikiContentWebpart()
	{
		ChromeType = PartChromeType.None;
	}

	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	protected internal override bool RequiresWebPartClientScript()
	{
		return false;
	}

	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	protected override void CreateChildControls()
	{
		if (Visible && Page != null)
		{
			if (Page.AppRelativeVirtualPath == null)
			{
				Page.AppRelativeVirtualPath = SPRequestModuleData.specialVirtualPathForParseControl;
			}
			SPWeb contextWeb = SPControl.GetContextWeb(Context);
			try
			{
				EditingPageParser.VerifyControlOnSafeList(Directive + Content, null, contextWeb, blockServerSideIncludes: true);
			}
			catch (SafeControls.UnsafeControlException ex)
			{
				ULS.SendTraceTag(539068484u, ULSCat.msoulscat_WSS_WebParts, ULSTraceLevel.Medium, "CreateChildControls catch exception on VerifyControlOnSafeList Exception: {0}", ex);
			}
			Control obj;
			using (new AllowUnsafeControlsOverride())
			{
				obj = Page.ParseControl(Directive + Content, ignoreParserFilter: false);
			}
			AddParsedSubObject(obj);
		}
	}
}
