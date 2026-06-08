using System.Collections;
using System.Globalization;
using System.Web.UI;
using System.Web.UI.WebControls;
using Microsoft.Office.Server.Utilities;
using Microsoft.SharePoint.WebControls;

namespace Microsoft.SharePoint.Publishing.Internal.WebControls;

internal class ToolbarButton : ToolbarObject, IPostBackEventHandler
{
	internal enum TriState
	{
		None,
		Unselected,
		Selected,
		Mixed
	}

	private static readonly object serverclick = new object();

	private string image;

	private string imageAlternate;

	private TriState triStatus;

	public string Image
	{
		get
		{
			return image;
		}
		set
		{
			image = value;
		}
	}

	public string ImageAlt
	{
		get
		{
			if (!string.IsNullOrEmpty(imageAlternate))
			{
				return imageAlternate;
			}
			return string.Empty;
		}
		set
		{
			imageAlternate = value;
		}
	}

	public TriState TriStatus
	{
		get
		{
			return triStatus;
		}
		set
		{
			triStatus = value;
		}
	}

	public event CommandEventHandler ServerClick
	{
		add
		{
			base.Events.AddHandler(serverclick, value);
		}
		remove
		{
			base.Events.RemoveHandler(serverclick, value);
		}
	}

	public ToolbarButton()
	{
		Image = "";
		ImageAlt = "";
		TriStatus = TriState.None;
	}

	public ToolbarButton(string id, string menuText, string title, string accessKey, string image, string imageAlt, string cssStyle, string width, bool displayState, bool enabledState, TriState triStatus)
		: base(id, menuText, title, accessKey, cssStyle, width, displayState, enabledState)
	{
		Image = image;
		ImageAlt = imageAlt;
		TriStatus = triStatus;
	}

	protected override void Render(HtmlTextWriter writer)
	{
		if (!string.IsNullOrEmpty(base.Text) || !string.IsNullOrEmpty(Image))
		{
			if (TriStatus == TriState.None)
			{
				TriStatus = TriState.None;
			}
			if (!base.EventHandlers.Contains("href") && base.EventHandlers.Contains("onclick"))
			{
				base.EventHandlers.Add("href", "javascript:" + base.EventHandlers["onclick"]);
				base.EventHandlers.Remove("onclick");
			}
			RenderBeginTag(writer);
			RenderContents(writer);
			RenderEndTag(writer);
		}
	}

	protected override void AddAttributesToRender(HtmlTextWriter writer)
	{
		writer.AddAttribute(HtmlTextWriterAttribute.Class, CssClass);
	}

	public override void RenderBeginTag(HtmlTextWriter writer)
	{
		AddAttributesToRender(writer);
		writer.RenderBeginTag(HtmlTextWriterTag.Td);
	}

	public override void RenderEndTag(HtmlTextWriter writer)
	{
		CommonUtilities.ConfirmNotNull(writer, "writer");
		writer.RenderEndTag();
	}

	protected override void RenderContents(HtmlTextWriter writer)
	{
		writer.AddAttribute(HtmlTextWriterAttribute.Id, string.Format(CultureInfo.InvariantCulture, "SiteMgr_{0}_ButtonTable", new object[1] { ID }));
		if (string.IsNullOrEmpty(CssClass))
		{
			CssClass = "ms-toolbar";
		}
		writer.AddAttribute(HtmlTextWriterAttribute.Class, CssClass);
		writer.AddAttribute(HtmlTextWriterAttribute.Cellpadding, "1");
		if (!base.EnabledState)
		{
			writer.AddAttribute(HtmlTextWriterAttribute.Disabled, "true");
		}
		writer.RenderBeginTag(HtmlTextWriterTag.Table);
		writer.RenderBeginTag(HtmlTextWriterTag.Tr);
		if (!string.IsNullOrEmpty(Image))
		{
			writer.AddAttribute(HtmlTextWriterAttribute.Class, CssClass);
			writer.RenderBeginTag(HtmlTextWriterTag.Td);
			if (!string.IsNullOrEmpty(base.Text))
			{
				writer.AddAttribute(HtmlTextWriterAttribute.Tabindex, "-1");
			}
			writer.AddAttribute(HtmlTextWriterAttribute.Id, string.Format(CultureInfo.InvariantCulture, "SiteMgr_{0}_ItemImg", new object[1] { ID }));
			if (!base.EventHandlers.Contains("href"))
			{
				writer.AddAttribute(HtmlTextWriterAttribute.Href, "javascript:SmtToolbarHrefDoNothing();");
			}
			if ((object)base.Events[serverclick] != null && base.EventHandlers["onclick"] == null)
			{
				writer.AddAttribute(HtmlTextWriterAttribute.Onclick, Page.ClientScript.GetPostBackEventReference(this, ""));
			}
			if (!base.EventHandlers.Contains("target"))
			{
				writer.AddAttribute(HtmlTextWriterAttribute.Target, "_self");
			}
			if (base.EventHandlers != null)
			{
				IDictionaryEnumerator enumerator = base.EventHandlers.GetEnumerator();
				while (enumerator.MoveNext())
				{
					writer.AddAttribute(enumerator.Key.ToString(), enumerator.Value.ToString(), fEndode: true);
				}
			}
			writer.RenderBeginTag(HtmlTextWriterTag.A);
			writer.AddAttribute(HtmlTextWriterAttribute.Tabindex, "-1");
			writer.AddAttribute(HtmlTextWriterAttribute.Id, string.Format(CultureInfo.InvariantCulture, "tbbutton_{0}_img", new object[1] { ID }));
			writer.AddAttribute(HtmlTextWriterAttribute.Src, Image);
			writer.AddAttribute(HtmlTextWriterAttribute.Alt, ImageAlt);
			writer.AddAttribute(HtmlTextWriterAttribute.Title, base.Title);
			writer.AddAttribute(HtmlTextWriterAttribute.Border, "0");
			writer.AddAttribute(HtmlTextWriterAttribute.Width, "16");
			writer.AddAttribute(HtmlTextWriterAttribute.Height, "16");
			writer.RenderBeginTag(HtmlTextWriterTag.Img);
			writer.RenderEndTag();
			writer.RenderEndTag();
			writer.RenderEndTag();
		}
		if (!string.IsNullOrEmpty(base.Text))
		{
			writer.AddAttribute(HtmlTextWriterAttribute.Nowrap, "true");
			writer.RenderBeginTag(HtmlTextWriterTag.Td);
			writer.AddAttribute(HtmlTextWriterAttribute.Class, HttpEncodingUtility.HtmlAttributeEncode(CssClass));
			writer.AddAttribute(HtmlTextWriterAttribute.Id, string.Format(CultureInfo.InvariantCulture, "tbbutton_{0}_text", new object[1] { ID }));
			writer.AddAttribute(HtmlTextWriterAttribute.Title, base.Title);
			if (!string.IsNullOrEmpty(AccessKey))
			{
				writer.AddAttribute(HtmlTextWriterAttribute.Accesskey, HttpEncodingUtility.HtmlAttributeEncode(AccessKey));
			}
			if (!base.EventHandlers.Contains("href"))
			{
				writer.AddAttribute(HtmlTextWriterAttribute.Href, "javascript:SmtToolbarHrefDoNothing();");
			}
			string text = "var _fV4UI = false;";
			if (Page != null)
			{
				SPPageContentManager.RegisterStartupScript(Page, Page.GetType(), "v4flag", text);
				SPPageContentManager.RegisterClientScriptBlock(Page, Page.GetType(), "v4flag", text);
			}
			if ((object)base.Events[serverclick] != null && base.EventHandlers["onclick"] == null)
			{
				writer.AddAttribute("onclick", Page.ClientScript.GetPostBackEventReference(this, ""));
			}
			if (!base.EventHandlers.Contains("target"))
			{
				writer.AddAttribute(HtmlTextWriterAttribute.Target, "_self");
			}
			if (base.EventHandlers != null)
			{
				IDictionaryEnumerator enumerator2 = base.EventHandlers.GetEnumerator();
				while (enumerator2.MoveNext())
				{
					writer.AddAttribute(enumerator2.Key.ToString(), enumerator2.Value.ToString(), fEndode: true);
				}
			}
			writer.AddAttribute("onmouseover", "this.className='" + base.HoverActiveStyle + "'");
			writer.AddAttribute("onmouseout", "this.className='" + base.HoverInActiveStyle + "'");
			writer.AddAttribute("onfocusin", "this.className='" + base.HoverActiveStyle + "'");
			writer.AddAttribute("onfocusout", "this.className='" + base.HoverInActiveStyle + "'");
			writer.RenderBeginTag(HtmlTextWriterTag.A);
			writer.Write(base.Text);
			writer.RenderEndTag();
			writer.RenderEndTag();
		}
		writer.RenderEndTag();
		writer.RenderEndTag();
	}

	public void RaisePostBackEvent(string eventArgument)
	{
		((CommandEventHandler)base.Events[serverclick])?.Invoke(this, new CommandEventArgs(ID, eventArgument));
	}
}
