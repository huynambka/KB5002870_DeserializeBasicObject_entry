using System;
using System.ComponentModel;
using System.Globalization;
using System.Security.Permissions;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.WebControls;

[AspNetHostingPermission(SecurityAction.InheritanceDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[ParseChildren(ChildrenAsProperties = false)]
[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public class AjaxDelta : WebControl
{
	private bool _container;

	private bool _isMainContent;

	public bool Container
	{
		get
		{
			return _container;
		}
		set
		{
			_container = value;
		}
	}

	public bool IsMainContent
	{
		get
		{
			return _isMainContent;
		}
		set
		{
			_isMainContent = value;
		}
	}

	public bool BlockElement { get; set; }

	[Category("Important")]
	public override string CssClass
	{
		get
		{
			return base.CssClass;
		}
		set
		{
			base.CssClass = value;
		}
	}

	protected override HtmlTextWriterTag TagKey
	{
		[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
		get
		{
			if (!BlockElement)
			{
				return HtmlTextWriterTag.Span;
			}
			return HtmlTextWriterTag.Div;
		}
	}

	public AjaxDelta()
	{
		_container = true;
	}

	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	protected override void OnLoad(EventArgs e)
	{
		if (!DeltaPage.IsStartPage)
		{
			base.OnLoad(e);
		}
	}

	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	protected override void OnInit(EventArgs e)
	{
		if (DeltaPage.IsStartPage)
		{
			Controls.Clear();
		}
		else
		{
			base.OnInit(e);
		}
	}

	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	protected override void OnPreRender(EventArgs e)
	{
		ClientIDMode = ClientIDMode.Static;
		if (Page is DeltaPage { RenderDelta: false } deltaPage && DeltaPage.IsStartPage)
		{
			if (IsMainContent)
			{
				SPPageContentManager.RegisterStartupScript(this, typeof(AjaxDelta), "phMain", "var phMain = '" + ClientID + "';");
			}
			deltaPage.RegisterAjaxDelta(this);
		}
		if (!DeltaPage.IsStartPage)
		{
			base.OnPreRender(e);
		}
	}

	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	protected override void RenderChildren(HtmlTextWriter output)
	{
		if (!DeltaPage.IsStartPage)
		{
			base.RenderChildren(output);
		}
	}

	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	protected override void Render(HtmlTextWriter writer)
	{
		if (Page is DeltaPage { RenderDelta: not false, Output: var output } deltaPage)
		{
			deltaPage.Output = deltaPage.DirectOutput;
			RenderChildren(deltaPage.DirectOutput);
			DeltaPage.EncodeString(deltaPage.DeltaOutput, "controlDelta", ClientID, deltaPage.CurrentID.ToString("D", CultureInfo.InvariantCulture));
			deltaPage.DirectOutput.Write(deltaPage.DeltaBoundary);
			deltaPage.Output = output;
		}
		else if (Container)
		{
			base.Render(writer);
		}
		else
		{
			base.RenderChildren(writer);
		}
	}
}
