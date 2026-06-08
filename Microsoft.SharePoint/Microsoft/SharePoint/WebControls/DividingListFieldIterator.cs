using System;
using System.Collections.Generic;
using System.Globalization;
using System.Security.Permissions;
using System.Web;
using System.Web.UI;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.WebControls
{
	// Token: 0x020022C9 RID: 8905
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
	[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
	[AspNetHostingPermission(SecurityAction.InheritanceDemand, Level = AspNetHostingPermissionLevel.Minimal)]
	public class DividingListFieldIterator : ListFieldIterator
	{
		// Token: 0x170067FC RID: 26620
		// (get) Token: 0x06015D9B RID: 89499 RVA: 0x0085F7BF File Offset: 0x0085D9BF
		// (set) Token: 0x06015D9C RID: 89500 RVA: 0x0085F7C7 File Offset: 0x0085D9C7
		public string TopFields
		{
			get
			{
				return this.m_topFields;
			}
			set
			{
				this.m_topFields = value;
			}
		}

		// Token: 0x170067FD RID: 26621
		// (get) Token: 0x06015D9D RID: 89501 RVA: 0x0085F7D0 File Offset: 0x0085D9D0
		// (set) Token: 0x06015D9E RID: 89502 RVA: 0x0085F7D8 File Offset: 0x0085D9D8
		public bool ShowExpanded { get; set; }

		// Token: 0x06015D9F RID: 89503 RVA: 0x0085F7E4 File Offset: 0x0085D9E4
		public DividingListFieldIterator()
		{
			this.ShowExpanded = SPRequestParameterUtility.QueryStringEquals(this.Context.Request, "Expanded", "1", StringComparison.OrdinalIgnoreCase);
		}

		// Token: 0x170067FE RID: 26622
		// (get) Token: 0x06015DA0 RID: 89504 RVA: 0x0085F839 File Offset: 0x0085DA39
		protected override string DefaultTemplateName
		{
			get
			{
				return "DividingListFieldIterator";
			}
		}

		// Token: 0x06015DA1 RID: 89505 RVA: 0x0085F840 File Offset: 0x0085DA40
		[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
		protected override void CreateChildControls()
		{
			this.Controls.Clear();
			if (this.ControlTemplate == null)
			{
				throw new ArgumentException("Could not find DividingListFieldIterator control template.");
			}
			for (int i = 0; i < base.Fields.Count; i++)
			{
				SPField spfield = base.Fields[i];
				if (!this.IsFieldExcluded(spfield))
				{
					TemplateContainer templateContainer = new TemplateContainer();
					if (this.IsTopField(spfield))
					{
						this.m_top.Add(templateContainer);
					}
					else
					{
						this.m_bottom.Add(templateContainer);
					}
					this.Controls.Add(templateContainer);
					templateContainer.ControlMode = base.ControlMode;
					templateContainer.FieldName = spfield.InternalName;
					this.ControlTemplate.InstantiateIn(templateContainer);
				}
			}
		}

		// Token: 0x06015DA2 RID: 89506 RVA: 0x0085F8F4 File Offset: 0x0085DAF4
		protected virtual bool IsTopField(SPField field)
		{
			if (field.Required)
			{
				return true;
			}
			string text = ";#" + this.TopFields + ";#";
			string text2 = ";#" + field.InternalName + ";#";
			if (text.IndexOf(text2) != -1)
			{
				return true;
			}
			text2 = ";#" + field.Title + ";#";
			return text.IndexOf(text2) != -1;
		}

		// Token: 0x06015DA3 RID: 89507 RVA: 0x0085F968 File Offset: 0x0085DB68
		protected override void RenderChildren(HtmlTextWriter writer)
		{
			foreach (Control control in this.m_top)
			{
				control.RenderControl(writer);
			}
			if (!this.ShowExpanded)
			{
				writer.AddStyleAttribute("display", "none");
				writer.AddAttribute(HtmlTextWriterAttribute.Id, this.ClientID + "-bottom");
				writer.RenderBeginTag("tbody");
			}
			foreach (Control control2 in this.m_bottom)
			{
				control2.RenderControl(writer);
			}
			if (!this.ShowExpanded)
			{
				writer.RenderEndTag();
				this.RenderShowMoreButton(writer);
			}
		}

		// Token: 0x06015DA4 RID: 89508 RVA: 0x0085FA50 File Offset: 0x0085DC50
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
			string text2 = string.Format(CultureInfo.InvariantCulture, "<tr id=\"{0}-button\"><td style=\"{1}\"><a href=\"javascript:\" class=\"ms-commandLink\" onClick=\"rlfiShowMore()\">{2}</a></td><td></td></tr>", new object[]
			{
				this.ClientID,
				text,
				(string)HttpContext.GetGlobalResourceObject("wss", "BeautifulTimeline_ShowMore", CultureInfo.CurrentUICulture)
			});
			string text3 = "\r\n            if (window.frameElement != null && typeof window.frameElement.autoSize == \"function\")\r\n            {\r\n                var workspaceElem = document.getElementById(\"s4-workspace\");\r\n                var oldStyle = workspaceElem.style;\r\n                workspaceElem.style.overflowY = \"hidden\";\r\n                workspaceElem.style.overflowX = \"hidden\";\r\n                window.frameElement.autoSize();\r\n                workspaceElem.style = oldStyle;\r\n                workspaceElem.style.overflowY = \"auto\";\r\n                workspaceElem.style.overflowX = \"hidden\";\r\n                }";
			string text4 = string.Format(CultureInfo.InvariantCulture, "function makeItemVisible(element)\r\n            {{\r\n                if (!element)\r\n                {{\r\n                    return;\r\n                }}\r\n\r\n                var bottom = document.getElementById(\"{0}-bottom\");\r\n                var parent = element.parentNode;\r\n                var prevElt = element;\r\n                while (parent != null && parent != bottom)\r\n                {{\r\n                    prevElt = parent;\r\n                    parent = prevElt.parentNode;\r\n                }}\r\n\r\n                if (parent == bottom)\r\n                {{\r\n                    if (bottom.style.display == \"none\")\r\n                    {{\r\n                        bottom.removeChild(prevElt);\r\n                        bottom.previousSibling.appendChild(prevElt);\r\n                    }}\r\n                }}\r\n            }}", new object[] { this.ClientID });
			string text5 = string.Format(CultureInfo.InvariantCulture, "function rlfiShowMore()\r\n            {{\r\n                var bottom = document.getElementById(\"{0}-bottom\");\r\n                bottom.style.display = 'table-row-group';\r\n                var inputElemsInShowMore = bottom.getElementsByTagName ('input');\r\n                if(inputElemsInShowMore[0] != null && inputElemsInShowMore[0].type == 'text')\r\n                    inputElemsInShowMore[0].focus();\r\n                else\r\n                    bottom.getElementsByClassName('ms-rtestate-field')[0] != null && bottom.getElementsByClassName('ms-rtestate-field')[0].focus();\r\n                var button = document.getElementById(\"{0}-button\");\r\n                button.style.display = 'none';\r\n                {1}\r\n            }}", new object[]
			{
				this.ClientID,
				SPContext.Current.IsPopUI ? text3 : string.Empty
			});
			writer.Write(text2);
			SPPageContentManager.RegisterStartupScript(this, typeof(DividingListFieldIterator), "showMoreHandler", text5);
			SPPageContentManager.RegisterStartupScript(this, typeof(DividingListFieldIterator), "makeItemVisible", text4);
		}

		// Token: 0x0400E0A8 RID: 57512
		private List<Control> m_top = new List<Control>();

		// Token: 0x0400E0A9 RID: 57513
		private List<Control> m_bottom = new List<Control>();

		// Token: 0x0400E0AA RID: 57514
		private string m_topFields = "";
	}
}
