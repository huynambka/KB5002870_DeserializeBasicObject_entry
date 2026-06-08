using System;
using System.Collections.Generic;
using System.Globalization;
using System.Security.Permissions;
using System.Web;
using System.Web.UI;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.WebControls;

[AspNetHostingPermission(SecurityAction.InheritanceDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public class DividingListFieldIterator : ListFieldIterator
{
	private List<Control> m_top = new List<Control>();

	private List<Control> m_bottom = new List<Control>();

	private string m_topFields = "";

	public string TopFields
	{
		get
		{
			return m_topFields;
		}
		set
		{
			m_topFields = value;
		}
	}

	public bool ShowExpanded { get; set; }

	protected override string DefaultTemplateName => "DividingListFieldIterator";

	public DividingListFieldIterator()
	{
		ShowExpanded = SPRequestParameterUtility.QueryStringEquals(Context.Request, "Expanded", "1", StringComparison.OrdinalIgnoreCase);
	}

	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	protected override void CreateChildControls()
	{
		Controls.Clear();
		if (ControlTemplate == null)
		{
			throw new ArgumentException("Could not find DividingListFieldIterator control template.");
		}
		for (int i = 0; i < base.Fields.Count; i++)
		{
			SPField sPField = base.Fields[i];
			if (!IsFieldExcluded(sPField))
			{
				TemplateContainer templateContainer = new TemplateContainer();
				if (IsTopField(sPField))
				{
					m_top.Add(templateContainer);
				}
				else
				{
					m_bottom.Add(templateContainer);
				}
				Controls.Add(templateContainer);
				templateContainer.ControlMode = base.ControlMode;
				templateContainer.FieldName = sPField.InternalName;
				ControlTemplate.InstantiateIn(templateContainer);
			}
		}
	}

	protected virtual bool IsTopField(SPField field)
	{
		if (field.Required)
		{
			return true;
		}
		string text = ";#" + TopFields + ";#";
		string value = ";#" + field.InternalName + ";#";
		if (text.IndexOf(value) != -1)
		{
			return true;
		}
		value = ";#" + field.Title + ";#";
		if (text.IndexOf(value) != -1)
		{
			return true;
		}
		return false;
	}

	protected override void RenderChildren(HtmlTextWriter writer)
	{
		foreach (Control item in m_top)
		{
			item.RenderControl(writer);
		}
		if (!ShowExpanded)
		{
			writer.AddStyleAttribute("display", "none");
			writer.AddAttribute(HtmlTextWriterAttribute.Id, ClientID + "-bottom");
			writer.RenderBeginTag("tbody");
		}
		foreach (Control item2 in m_bottom)
		{
			item2.RenderControl(writer);
		}
		if (!ShowExpanded)
		{
			writer.RenderEndTag();
			RenderShowMoreButton(writer);
		}
	}

	protected void RenderShowMoreButton(HtmlTextWriter writer)
	{
		string text = "";
		if (base.ControlMode == SPControlMode.Edit || base.ControlMode == SPControlMode.New)
		{
			text = "padding-top:18px; padding-bottom:11px;";
		}
		if (base.ControlMode == SPControlMode.Display)
		{
			text = "padding-top:14px; padding-bottom:11px;";
		}
		string value = string.Format(CultureInfo.InvariantCulture, "<tr id=\"{0}-button\"><td style=\"{1}\"><a href=\"javascript:\" class=\"ms-commandLink\" onClick=\"rlfiShowMore()\">{2}</a></td><td></td></tr>", new object[3]
		{
			ClientID,
			text,
			(string)HttpContext.GetGlobalResourceObject("wss", "BeautifulTimeline_ShowMore", CultureInfo.CurrentUICulture)
		});
		string text2 = "\r\n            if (window.frameElement != null && typeof window.frameElement.autoSize == \"function\")\r\n            {\r\n                var workspaceElem = document.getElementById(\"s4-workspace\");\r\n                var oldStyle = workspaceElem.style;\r\n                workspaceElem.style.overflowY = \"hidden\";\r\n                workspaceElem.style.overflowX = \"hidden\";\r\n                window.frameElement.autoSize();\r\n                workspaceElem.style = oldStyle;\r\n                workspaceElem.style.overflowY = \"auto\";\r\n                workspaceElem.style.overflowX = \"hidden\";\r\n                }";
		string script = string.Format(CultureInfo.InvariantCulture, "function makeItemVisible(element)\r\n            {{\r\n                if (!element)\r\n                {{\r\n                    return;\r\n                }}\r\n\r\n                var bottom = document.getElementById(\"{0}-bottom\");\r\n                var parent = element.parentNode;\r\n                var prevElt = element;\r\n                while (parent != null && parent != bottom)\r\n                {{\r\n                    prevElt = parent;\r\n                    parent = prevElt.parentNode;\r\n                }}\r\n\r\n                if (parent == bottom)\r\n                {{\r\n                    if (bottom.style.display == \"none\")\r\n                    {{\r\n                        bottom.removeChild(prevElt);\r\n                        bottom.previousSibling.appendChild(prevElt);\r\n                    }}\r\n                }}\r\n            }}", new object[1] { ClientID });
		string script2 = string.Format(CultureInfo.InvariantCulture, "function rlfiShowMore()\r\n            {{\r\n                var bottom = document.getElementById(\"{0}-bottom\");\r\n                bottom.style.display = 'table-row-group';\r\n                var inputElemsInShowMore = bottom.getElementsByTagName ('input');\r\n                if(inputElemsInShowMore[0] != null && inputElemsInShowMore[0].type == 'text')\r\n                    inputElemsInShowMore[0].focus();\r\n                else\r\n                    bottom.getElementsByClassName('ms-rtestate-field')[0] != null && bottom.getElementsByClassName('ms-rtestate-field')[0].focus();\r\n                var button = document.getElementById(\"{0}-button\");\r\n                button.style.display = 'none';\r\n                {1}\r\n            }}", new object[2]
		{
			ClientID,
			SPContext.Current.IsPopUI ? text2 : string.Empty
		});
		writer.Write(value);
		SPPageContentManager.RegisterStartupScript(this, typeof(DividingListFieldIterator), "showMoreHandler", script2);
		SPPageContentManager.RegisterStartupScript(this, typeof(DividingListFieldIterator), "makeItemVisible", script);
	}
}
