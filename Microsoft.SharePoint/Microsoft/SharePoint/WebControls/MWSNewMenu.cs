using System;
using System.Collections.Generic;
using System.Globalization;
using System.Security.Permissions;
using System.Text;
using System.Web;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.WebControls
{
	// Token: 0x02002366 RID: 9062
	[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
	[AspNetHostingPermission(SecurityAction.InheritanceDemand, Level = AspNetHostingPermissionLevel.Minimal)]
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
	public class MWSNewMenu : NewMenu
	{
		// Token: 0x170069DE RID: 27102
		// (get) Token: 0x060162F1 RID: 90865 RVA: 0x0087EB28 File Offset: 0x0087CD28
		private SPListItemCollection Items
		{
			get
			{
				if (this.m_items == null)
				{
					List<string> list = new List<string>();
					list.Add("ID");
					SPField fieldByInternalName = this.List.Fields.GetFieldByInternalName("fRecurrence", false);
					if (fieldByInternalName != null)
					{
						string fieldRefAttrValueByType = SPGlobal.GetFieldRefAttrValueByType(fieldByInternalName.Node, "Name", "EventType");
						string fieldRefAttrValueByType2 = SPGlobal.GetFieldRefAttrValueByType(fieldByInternalName.Node, "Name", "MasterSeriesItemID");
						if (!string.IsNullOrEmpty(fieldRefAttrValueByType))
						{
							list.Add(fieldRefAttrValueByType);
						}
						if (!string.IsNullOrEmpty(fieldRefAttrValueByType2))
						{
							list.Add(fieldRefAttrValueByType2);
						}
					}
					StringBuilder stringBuilder = new StringBuilder();
					foreach (string text in list)
					{
						stringBuilder.Append("<FieldRef Name=\"" + text + "\"/>");
					}
					SPQuery spquery = new SPQuery();
					spquery.ViewFields = stringBuilder.ToString();
					spquery.ViewAttributes = "Scope=\"Recursive\"";
					spquery.Query = "<OrderBy Override=\"TRUE\"><FieldRef Name=\"ID\"/></OrderBy>";
					spquery.RowLimit = 1U;
					this.m_items = this.List.GetItems(spquery);
				}
				return this.m_items;
			}
		}

		// Token: 0x170069DF RID: 27103
		// (get) Token: 0x060162F2 RID: 90866 RVA: 0x0087EC60 File Offset: 0x0087CE60
		public override string Text
		{
			get
			{
				if (this.List.BaseTemplate == SPListTemplateType.TextBox && this.Items.Count > 0)
				{
					return SPHttpUtility.NoEncode(SPResource.GetString("ToolBarEditMenu", new object[0]));
				}
				return base.Text;
			}
		}

		// Token: 0x060162F3 RID: 90867 RVA: 0x0087ECA0 File Offset: 0x0087CEA0
		protected override void AddMenuItems()
		{
			base.AddMenuItems();
			if (this.List.BaseTemplate == SPListTemplateType.TextBox && this.Items.Count > 0)
			{
				MenuItemTemplate menuItem = base.GetMenuItem("New0");
				if (menuItem != null)
				{
					menuItem.Text = SPResource.GetString("ButtonTextBoxEditItem", new object[0]);
					menuItem.Description = null;
					menuItem.UseShortId = true;
					SPListItem splistItem = this.Items[0];
					string text;
					if (!base.InDesign && splistItem != null && !string.IsNullOrEmpty(splistItem.RecurrenceID))
					{
						text = splistItem.RecurrenceID;
					}
					else
					{
						text = Convert.ToString(splistItem.ID, CultureInfo.InvariantCulture);
					}
					string text2 = this.List.ID.ToString("B").ToUpper(CultureInfo.InvariantCulture);
					string text3 = 6.ToString(CultureInfo.InvariantCulture);
					string text4 = string.Concat(new string[]
					{
						this.Web.ServerRelativeUrl,
						(this.Web.ServerRelativeUrl[this.Web.ServerRelativeUrl.Length - 1] == '/') ? "" : "/",
						SPUtility.ContextLayoutsFolder,
						"/listform.aspx?ListId=",
						SPHttpUtility.UrlKeyValueEncode(text2),
						"&PageType=",
						text3
					});
					text4 = text4 + "&ID=" + SPHttpUtility.UrlKeyValueEncode(text);
					string text5 = "javascript:EditItem2(event, '" + SPHttpUtility.EcmaScriptStringLiteralEncode(text4) + "'); return false;";
					menuItem.ClientOnClickScript = text5;
					this.m_DefaultAction = text5;
				}
			}
		}

		// Token: 0x0400E373 RID: 58227
		private SPListItemCollection m_items;
	}
}
