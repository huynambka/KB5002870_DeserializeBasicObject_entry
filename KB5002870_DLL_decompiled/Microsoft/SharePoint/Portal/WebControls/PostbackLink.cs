using System;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace Microsoft.SharePoint.Portal.WebControls;

internal class PostbackLink : WebControl, IPostBackEventHandler
{
	private string content = string.Empty;

	public string Content
	{
		get
		{
			return content;
		}
		set
		{
			content = ((value == null) ? string.Empty : value);
		}
	}

	public event EventHandler Click;

	protected override void AddAttributesToRender(HtmlTextWriter writer)
	{
		if (!Enabled)
		{
			writer.AddAttribute(HtmlTextWriterAttribute.Disabled, "disabled");
		}
		else if (Page != null)
		{
			string text = base.Attributes["onclick"];
			if (!string.IsNullOrEmpty(text) && !text.EndsWith(";", StringComparison.Ordinal))
			{
				text += "; ";
			}
			text += Page.ClientScript.GetPostBackEventReference(this, "click");
			text += "; return false;";
			writer.AddAttribute(HtmlTextWriterAttribute.Onclick, text);
			writer.AddAttribute(HtmlTextWriterAttribute.Href, "#");
		}
		base.AddAttributesToRender(writer);
	}

	protected override void Render(HtmlTextWriter writer)
	{
		if (Page != null)
		{
			Page.VerifyRenderingInServerForm(this);
		}
		AddAttributesToRender(writer);
		writer.RenderBeginTag(HtmlTextWriterTag.A);
		RenderContents(writer);
		writer.RenderEndTag();
	}

	protected override void RenderContents(HtmlTextWriter writer)
	{
		writer.Write(Content);
	}

	protected virtual void OnClick()
	{
		if (this.Click != null)
		{
			this.Click(this, EventArgs.Empty);
		}
	}

	protected virtual void RaisePostBackEvent(string eventArgument)
	{
		if (string.Equals(eventArgument, "click", StringComparison.Ordinal))
		{
			OnClick();
		}
	}

	void IPostBackEventHandler.RaisePostBackEvent(string eventArgument)
	{
		RaisePostBackEvent(eventArgument);
	}
}
