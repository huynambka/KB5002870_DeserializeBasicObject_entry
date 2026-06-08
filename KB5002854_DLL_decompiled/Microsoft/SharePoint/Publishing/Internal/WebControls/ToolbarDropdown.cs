using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Web.UI;
using Microsoft.Office.Server.Utilities;
using Microsoft.SharePoint.WebControls;

namespace Microsoft.SharePoint.Publishing.Internal.WebControls;

internal class ToolbarDropdown : ToolbarObject, IPostBackEventHandler
{
	protected const string SourceParam = "SourceParam";

	protected const string ObjectId = "ObjectID";

	protected Menu dropdownMenu;

	protected string nodeIdentity;

	protected string parentNodeIdentity;

	internal ObjectSerializer wssObject;

	private string image;

	private string imageAlternate;

	private string sourceParam = string.Empty;

	private string navurl;

	private string menuToolTip;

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

	public string SourceParameter
	{
		get
		{
			return sourceParam;
		}
		set
		{
			sourceParam = value;
		}
	}

	public string NavigateRelativeUrl
	{
		get
		{
			if (navurl == null)
			{
				navurl = CommonUtilities.PrependContextLayoutsFolderWithStartSlash("sitemanager.aspx?Filter=1&");
			}
			return navurl;
		}
		set
		{
			navurl = value;
		}
	}

	internal string MenuToolTip
	{
		get
		{
			if (!string.IsNullOrEmpty(menuToolTip))
			{
				return menuToolTip;
			}
			return string.Empty;
		}
		set
		{
			menuToolTip = value;
		}
	}

	public event EventHandler ServerChange;

	public ToolbarDropdown()
	{
	}

	public ToolbarDropdown(string id, string menuText, string title, string accessKey, string image, string imageAlt, string cssStyle, string width, bool displayState, bool enabledState, string nodeIdentity, string parentIdentity)
		: base(id, menuText, title, accessKey, cssStyle, width, displayState, enabledState)
	{
		this.nodeIdentity = nodeIdentity;
		parentNodeIdentity = parentIdentity;
		Image = image;
		ImageAlt = imageAlt;
	}

	protected override void AddAttributesToRender(HtmlTextWriter writer)
	{
		writer.AddAttribute(HtmlTextWriterAttribute.Id, string.Format(CultureInfo.CurrentUICulture, "{0}_Container", new object[1] { ID }));
		writer.AddAttribute(HtmlTextWriterAttribute.Class, CssClass);
	}

	protected override void OnInit(EventArgs e)
	{
		base.OnInit(e);
		if (string.IsNullOrEmpty(parentNodeIdentity))
		{
			parentNodeIdentity = string.Empty;
		}
	}

	protected override void OnLoad(EventArgs e)
	{
		base.OnLoad(e);
		EnsureChildControls();
	}

	protected override void CreateChildControls()
	{
		base.CreateChildControls();
	}

	protected override void Render(HtmlTextWriter writer)
	{
		if (Visible)
		{
			SetupMenuItems();
			RenderBeginTag(writer);
			RenderContents(writer);
			RenderEndTag(writer);
		}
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
		writer.AddAttribute(HtmlTextWriterAttribute.Cellpadding, "1");
		writer.RenderBeginTag(HtmlTextWriterTag.Table);
		writer.RenderBeginTag(HtmlTextWriterTag.Tr);
		if (!string.IsNullOrEmpty(Image))
		{
			writer.AddAttribute(HtmlTextWriterAttribute.Class, HttpEncodingUtility.HtmlAttributeEncode(CssClass));
			writer.AddAttribute(HtmlTextWriterAttribute.Nowrap, "true");
			writer.AddAttribute(HtmlTextWriterAttribute.Tabindex, "-1");
			writer.RenderBeginTag(HtmlTextWriterTag.Td);
			writer.AddAttribute(HtmlTextWriterAttribute.Id, string.Format(CultureInfo.InvariantCulture, "SiteMgr_{0}_ItemImg", new object[1] { ID }));
			writer.AddAttribute(HtmlTextWriterAttribute.Title, base.Text);
			writer.AddAttribute(HtmlTextWriterAttribute.Target, "_self");
			writer.AddAttribute(HtmlTextWriterAttribute.Tabindex, "-1");
			writer.RenderBeginTag(HtmlTextWriterTag.A);
			writer.AddAttribute(HtmlTextWriterAttribute.Id, string.Format(CultureInfo.InvariantCulture, "tbbutton_{0}_img", new object[1] { ID }));
			writer.AddAttribute(HtmlTextWriterAttribute.Src, Image);
			writer.AddAttribute(HtmlTextWriterAttribute.Alt, ImageAlt);
			writer.AddAttribute(HtmlTextWriterAttribute.Border, "1");
			writer.AddAttribute(HtmlTextWriterAttribute.Width, "10");
			writer.AddAttribute(HtmlTextWriterAttribute.Height, "10");
			writer.AddAttribute(HtmlTextWriterAttribute.Tabindex, "-1");
			writer.RenderBeginTag(HtmlTextWriterTag.Img);
			writer.RenderEndTag();
			writer.RenderEndTag();
			writer.RenderEndTag();
		}
		writer.AddAttribute(HtmlTextWriterAttribute.Class, HttpEncodingUtility.HtmlAttributeEncode(CssClass));
		writer.AddAttribute(HtmlTextWriterAttribute.Nowrap, "true");
		writer.RenderBeginTag(HtmlTextWriterTag.Td);
		((Control)(object)dropdownMenu).RenderControl(writer);
		writer.RenderEndTag();
		writer.RenderEndTag();
		writer.RenderEndTag();
	}

	public virtual void RaisePostBackEvent(string eventArgument)
	{
		if (this.ServerChange != null)
		{
			this.ServerChange(this, EventArgs.Empty);
		}
	}

	protected virtual void RenderPreText(HtmlTextWriter writer)
	{
		writer.Write("<span id='SMToolbarPreText_" + ID + "'>");
		writer.Write(dropdownMenu.PreLinkHtml);
		SetupMenuItems();
		Dictionary<string, string> linkExtraAttributesDictionary = dropdownMenu.LinkExtraAttributesDictionary;
		foreach (KeyValuePair<string, string> item in linkExtraAttributesDictionary)
		{
			writer.AddAttribute(item.Key, item.Value);
		}
	}

	protected virtual void SetupMenuItems()
	{
		wssObject = ObjectSerializer.GetObjectSerializer(nodeIdentity);
		dropdownMenu.TokenNamesAndValues.Add("SourceParam", SourceParameter);
		dropdownMenu.TokenNamesAndValues.Add("ObjectID", wssObject.Id.Replace("'", "\\'"));
	}

	protected virtual void RenderPostText(TextWriter writer)
	{
		string empty = string.Empty;
		empty += dropdownMenu.PostLinkHtml;
		empty += "</span>";
		writer.Write(empty);
	}
}
