using System;
using System.Collections;
using System.Globalization;
using System.Security.Permissions;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace Microsoft.SharePoint.Publishing.Internal.WebControls;

[PermissionSet(SecurityAction.Demand, Name = "FullTrust")]
public class Toolbar : WebControl
{
	private const string ToolBarClass = "ms-menutoolbar";

	private ArrayList tbitems;

	private bool initialized;

	private bool addSpacerTable;

	public ArrayList Items => tbitems;

	public bool Initialized
	{
		get
		{
			return initialized;
		}
		set
		{
			initialized = Convert.ToBoolean(value);
		}
	}

	public bool AddSpacerTable
	{
		get
		{
			return addSpacerTable;
		}
		set
		{
			addSpacerTable = Convert.ToBoolean(value);
		}
	}

	public Toolbar()
	{
		CssClass = "ms-menutoolbar";
		tbitems = new ArrayList();
	}

	public Toolbar(string id)
	{
		ID = id;
		CssClass = "ms-menutoolbar";
		tbitems = new ArrayList();
	}

	internal int Add(ToolbarObject objItem)
	{
		Controls.Add(objItem);
		return Items.Add(objItem);
	}

	protected override void Render(HtmlTextWriter writer)
	{
		if (Visible && Items.Count != 0)
		{
			RenderBeginTag(writer);
			RenderContents(writer);
			RenderEndTag(writer);
		}
	}

	protected override void AddAttributesToRender(HtmlTextWriter writer)
	{
		writer.AddAttribute(HtmlTextWriterAttribute.Id, string.Format(CultureInfo.CurrentUICulture, "{0}_Div", new object[1] { ID }));
		writer.AddAttribute(HtmlTextWriterAttribute.Class, CssClass);
		writer.AddStyleAttribute("border-bottom-style", "none");
		writer.AddStyleAttribute("border-bottom-width", "0");
	}

	public override void RenderBeginTag(HtmlTextWriter writer)
	{
		AddAttributesToRender(writer);
		writer.RenderBeginTag(HtmlTextWriterTag.Div);
	}

	public override void RenderEndTag(HtmlTextWriter writer)
	{
		CommonUtilities.ConfirmNotNull(writer, "writer");
		writer.RenderEndTag();
	}

	protected override void RenderContents(HtmlTextWriter writer)
	{
		writer.AddAttribute(HtmlTextWriterAttribute.Id, "Toolbar");
		writer.AddAttribute(HtmlTextWriterAttribute.Class, CssClass);
		writer.AddStyleAttribute("border-bottom-style", "none");
		writer.AddStyleAttribute("border-bottom-width", "0");
		writer.AddStyleAttribute("width", "100%");
		writer.AddAttribute(HtmlTextWriterAttribute.Cellpadding, "2");
		writer.AddAttribute(HtmlTextWriterAttribute.Cellspacing, "0");
		writer.AddStyleAttribute(HtmlTextWriterStyle.MarginLeft, "0px");
		writer.RenderBeginTag(HtmlTextWriterTag.Table);
		writer.RenderBeginTag(HtmlTextWriterTag.Tr);
		RenderItems(Items, shouldBeRightAligned: false, writer);
		writer.AddStyleAttribute("width", "99%");
		writer.AddAttribute(HtmlTextWriterAttribute.Class, CssClass);
		writer.AddAttribute(HtmlTextWriterAttribute.Tabindex, "-1");
		writer.RenderBeginTag(HtmlTextWriterTag.Td);
		writer.Write("&nbsp;");
		writer.RenderEndTag();
		RenderItems(Items, shouldBeRightAligned: true, writer);
		writer.RenderEndTag();
		writer.RenderEndTag();
		if (AddSpacerTable)
		{
			writer.AddAttribute(HtmlTextWriterAttribute.Id, "SMSpacer");
			writer.AddStyleAttribute("width", "100%");
			writer.AddAttribute(HtmlTextWriterAttribute.Cellpadding, "0");
			writer.AddAttribute(HtmlTextWriterAttribute.Cellspacing, "0");
			writer.RenderBeginTag(HtmlTextWriterTag.Table);
			writer.AddAttribute(HtmlTextWriterAttribute.Class, CssClass);
			writer.RenderBeginTag(HtmlTextWriterTag.Tr);
			writer.AddStyleAttribute("width", "100%");
			writer.AddStyleAttribute("height", "1px");
			writer.AddAttribute(HtmlTextWriterAttribute.Tabindex, "-1");
			writer.RenderBeginTag(HtmlTextWriterTag.Td);
			writer.Write("&nbsp;");
			writer.RenderEndTag();
			writer.RenderEndTag();
			writer.RenderEndTag();
		}
	}

	private void RenderItems(ArrayList items, bool shouldBeRightAligned, HtmlTextWriter writer)
	{
		bool flag = true;
		for (int i = 0; i < items.Count; i = checked(i + 1))
		{
			ToolbarObject toolbarObject = (ToolbarObject)items[i];
			if (toolbarObject.RightAligned == shouldBeRightAligned)
			{
				if (!flag)
				{
					writer.AddAttribute(HtmlTextWriterAttribute.Class, "ms-separator");
					writer.AddAttribute(HtmlTextWriterAttribute.Tabindex, "-1");
					writer.RenderBeginTag(HtmlTextWriterTag.Td);
					writer.Write("<img src='");
					writer.Write(CommonUtilities.PrependContextLayoutsFolderWithStartSlash("images/blank.gif"));
					writer.Write("' Tabindex='-1' alt=''>");
					writer.RenderEndTag();
				}
				flag = false;
				toolbarObject.RenderControl(writer);
			}
		}
	}
}
