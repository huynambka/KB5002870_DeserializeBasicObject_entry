using System.CodeDom.Compiler;

namespace Microsoft.Office.Server.Search.DelveEmbed.DataModel;

[GeneratedCode("Microsoft.VisualStudio.TextTemplating", "12.0.0.0")]
internal class DelveEmbedHtml : DelveEmbedHtmlBase
{
	private readonly EmbedItem embedItem;

	private DelveEmbedProviderVersion1 delveEmbedProvider;

	public virtual string TransformText()
	{
		Write("<div style=\"margin-top: 20px; margin-bottom: 20px; overflow: auto; width: 100%;\" contenteditable=\"false\">");
		Write("<table style=\"border-top-style: solid; width: 80%; border-top-width: 1px; border-bottom-color: rgb(204,204,204); position: relative; border-bottom-width: 1px; border-top-color: rgb(204,204,204); background-color: rgb(255,255,255); border-bottom-style: solid; overflow: auto");
		Write("<tr valign=\"top\">");
		Write("<td style=\"position: relative; display: table-cell;\">");
		if (embedItem.DocVizPreview != null && !string.IsNullOrEmpty(embedItem.DocVizPreview.ImageInBase64) && !string.IsNullOrEmpty(embedItem.DocumentUrl.ToString()))
		{
			Write("<div style=\"margin-top: 12px; margin-bottom: 12px; height: auto; width: v; position: relative; display: table; background-color: rgb(255,255,255);\">");
			Write("<a href=");
			Write(base.ToStringHelper.ToStringWithCulture(delveEmbedProvider.CreateDelveEmbedRedirectLink(embedItem.DocumentUrl.ToString(), 2)));
			Write(" target=\"_blank\" style=\"display: table-cell; text-align: center;\">");
			Write("<img src=");
			Write(base.ToStringHelper.ToStringWithCulture("data:image/png;base64," + embedItem.DocVizPreview.ImageInBase64));
			Write(" width=\"300\" height=\"144\" style=\"display: inline-block; margin-left: auto; margin-right: auto; max-width: 300px; max-height: 144px; height: 144px; width: 300px; border-width: 0px;\" />");
			Write("</a>");
			Write("</div>");
		}
		Write("</td>");
		Write("<td>");
		if (!string.IsNullOrEmpty(embedItem.Title) && !string.IsNullOrEmpty(embedItem.DocumentUrl.ToString()))
		{
			Write("<a href=");
			Write(base.ToStringHelper.ToStringWithCulture(delveEmbedProvider.CreateDelveEmbedRedirectLink(embedItem.DocumentUrl.ToString(), 1)));
			Write(" style=\"top: 0px; margin-top: 8px; font-size: 21px; color: rgb(51,51,51); margin-left: 14px; margin-right: 14px;\">");
			Write(base.ToStringHelper.ToStringWithCulture(embedItem.Title));
			Write("</a>");
		}
		if (!string.IsNullOrEmpty(embedItem.Location) && !string.IsNullOrEmpty(embedItem.LocationUrl.ToString()))
		{
			Write("<div style=\"margin: 8px 14px 10px; height: 18px; text-overflow: ellipsis; overflow: hidden; white-space: nowrap;\">");
			if (!string.IsNullOrEmpty(embedItem.ItemIcon) && !string.IsNullOrEmpty(embedItem.ItemType))
			{
				Write("<img src=");
				Write(base.ToStringHelper.ToStringWithCulture(embedItem.ItemIcon));
				Write(" width=\"16\" height=\"16\" style=\"display: inline-block; margin-left: auto; margin-right: auto; max-width: 16px; max-height: 16px; height: 16px; width: 16px; border-width: 0px; padding-right: 5px; padding-left: 5px;\" />");
				Write("<span style=\"font-size: 13px; color: rgb(102,102,102);\">");
				Write(base.ToStringHelper.ToStringWithCulture(embedItem.ItemType));
				Write("</span>");
			}
			Write("<span style=\"width: 4px; height: 4px; background: rgb(204,204,204); display: inline-block; position: relative; border-radius: 2px; margin-right: 5px;  margin-left: 5px; top: -2px;\" />");
			Write("<a href=");
			Write(base.ToStringHelper.ToStringWithCulture(delveEmbedProvider.CreateDelveEmbedRedirectLink(embedItem.LocationUrl.ToString(), 3)));
			Write(" style=\"text-decoration: none; font-size: 13px;\">");
			Write(base.ToStringHelper.ToStringWithCulture(embedItem.Location));
			Write("</a>");
			Write("</div>");
		}
		if (!string.IsNullOrEmpty(embedItem.Summary))
		{
			Write("<div style=\"margin-top: 8px; font-size: 13px; color: rgb(102,102,102); margin-left: 14px; margin-right: 14px;\">");
			Write(base.ToStringHelper.ToStringWithCulture(embedItem.Summary));
			Write("</div>");
		}
		if (embedItem.DelveLinkEssentials != null)
		{
			Write("<div style=\"margin-top: 8px; font-size: 11px; color: rgb(102,102,102); margin-left: 14px; margin-right: 14px;\">");
			Write(base.ToStringHelper.ToStringWithCulture(delveEmbedProvider.CreateDelveLink(embedItem.DelveLinkEssentials)));
			Write("</div>");
		}
		Write("</td>");
		Write("</tr>");
		Write("</table>");
		Write("</div>");
		return base.GenerationEnvironment.ToString();
	}

	public DelveEmbedHtml(EmbedItem embedItem, DelveEmbedProviderVersion1 delveEmbedProvider)
	{
		this.embedItem = embedItem;
		this.delveEmbedProvider = delveEmbedProvider;
	}
}
