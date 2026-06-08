using System.Security.Permissions;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using Microsoft.SharePoint.Security;

namespace Microsoft.Office.Project.PWA.CommonControls;

[AspNetHostingPermission(SecurityAction.InheritanceDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public abstract class ToolbarObject : TableCell
{
	private static byte _Instances;

	protected string _Text;

	protected string _Title;

	protected string _AccessKey;

	public override string Text
	{
		get
		{
			return _Text;
		}
		set
		{
			_Text = value;
		}
	}

	public string Title
	{
		get
		{
			return _Title;
		}
		set
		{
			_Title = value;
			if (_Title == null)
			{
				_Title = string.Empty;
			}
		}
	}

	public bool IsReadOnlySafe { get; set; }

	public override string AccessKey
	{
		get
		{
			return _AccessKey;
		}
		set
		{
			_AccessKey = value;
		}
	}

	public abstract string ControlID { get; }

	public abstract Control UIControl { get; }

	public virtual Toolbar Toolbar { get; set; }

	protected ToolbarObject()
	{
		ID = "ToolbarButton" + _Instances++;
		Width = Unit.Empty;
		_AccessKey = string.Empty;
		CssClass = "pwa-toolbar";
		_Text = "";
		_Title = "";
		base.Style.Add("text-align", "center");
	}

	protected ToolbarObject(string sID, string sText, string sTitle, string sAccessKey, string sCssClass, Unit sWidth, bool fDisplayState, bool fEnabledState, bool isReadOnlySafe)
	{
		ID = ((sID == null) ? ("ToolbarButton" + _Instances++) : sID);
		_Text = sText;
		_Title = ((sTitle == null) ? sText : sTitle);
		_AccessKey = sAccessKey;
		IsReadOnlySafe = isReadOnlySafe;
		Width = sWidth;
		CssClass = ((sCssClass == null) ? "pwa-toolbar" : sCssClass);
		Visible = fDisplayState;
		Enabled = fEnabledState;
	}

	protected override void Render(HtmlTextWriter writer)
	{
		if (_Text == string.Empty)
		{
			base.Style.Add("padding-left", "5px");
			base.Style.Add("padding-right", "5px");
		}
		base.Render(writer);
	}

	protected string UnderlineAccessKey()
	{
		return _Text;
	}
}
