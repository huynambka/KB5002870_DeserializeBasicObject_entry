using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Permissions;
using System.Text;
using System.Web;
using System.Web.UI;
using System.Web.UI.HtmlControls;
using System.Xml.Linq;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.Mobile.WebControls
{
	// Token: 0x02002585 RID: 9605
	[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	[AspNetHostingPermission(SecurityAction.InheritanceDemand, Level = AspNetHostingPermissionLevel.Minimal)]
	[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
	public sealed class SPMobileListItemIteratorTask : SPMobileListItemIterator
	{
		// Token: 0x06017825 RID: 96293 RVA: 0x008F4BE4 File Offset: 0x008F2DE4
		internal int GetChildCount(int parentId)
		{
			int num;
			if (this.ChildItems.TryGetValue(parentId, out num))
			{
				return num;
			}
			return 0;
		}

		// Token: 0x06017826 RID: 96294 RVA: 0x008F4C5C File Offset: 0x008F2E5C
		[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
		protected override void CreateChildControls()
		{
			base.CreateChildControls();
			if (!this.List.ReadOnlyUI && this.List.DoesUserHavePermissionsForUI(SPBasePermissions.AddListItems))
			{
				string text = SPMobileUtility.GetNewFormUrl(this.View, this.SharePointContext);
				text = SPMobileUtility.TryAppendFilterQueryStringsFromCurrentUrl(text);
				text = SPMobileUtility.TryAppendParentIdQueryStringsFromCurrentUrl(text);
				HtmlGenericControl htmlGenericControl = new HtmlGenericControl("a");
				htmlGenericControl.Attributes.Add("href", text);
				htmlGenericControl.Style.Add(HtmlTextWriterStyle.MarginLeft, "5px");
				htmlGenericControl.Style.Add(HtmlTextWriterStyle.MarginRight, "5px");
				htmlGenericControl.Style.Add(HtmlTextWriterStyle.MarginBottom, "10px");
				htmlGenericControl.Style.Add(HtmlTextWriterStyle.Display, "block");
				htmlGenericControl.Style.Add(HtmlTextWriterStyle.FontSize, "15px");
				HtmlGenericControl htmlGenericControl2 = new HtmlGenericControl("span");
				htmlGenericControl2.Style.Add(HtmlTextWriterStyle.Top, "-2px");
				htmlGenericControl2.Attributes.Add("class", "ms-list-addnew-imgSpan16");
				HtmlImage htmlImage = new HtmlImage();
				htmlImage.Src = SPUtility.MakeLayoutsUrl("/images/spcommon.png", null, false);
				htmlImage.Attributes.Add("class", "ms-list-addnew-img16");
				htmlGenericControl2.Controls.Add(htmlImage);
				htmlGenericControl.Controls.Add(htmlGenericControl2);
				HtmlGenericControl htmlGenericControl3 = new HtmlGenericControl("span");
				htmlGenericControl3.InnerHtml = SPUtility.GetLocalizedString("$Resources:core,Task_AddNew", null, this.Web.Language);
				htmlGenericControl.Controls.Add(htmlGenericControl3);
				this.Controls.AddAt(0, htmlGenericControl);
			}
			if (SPMobileListItemIterator.GetListItemCount() != 0 && !this.ShowFlatList)
			{
				SPQuery listItemQuery = base.ListItemQuery;
				XElement xelementFromQuery = SPMobileListItemIteratorTask.GetXElementFromQuery(listItemQuery);
				listItemQuery.ViewFields = new XElement("FieldRef", new XAttribute("Name", "ParentID")).ToString();
				XElement xelement = xelementFromQuery.Element("Where");
				if (xelement == null)
				{
					xelement = new XElement("Where");
					xelementFromQuery.Add(xelementFromQuery);
				}
				bool hasElements = false;
				this.TryToAppendClausuleToWhere(xelement, new XElement("In", new object[]
				{
					new XElement("FieldRef", new object[]
					{
						new XAttribute("Name", "ParentID"),
						new XAttribute("LookupId", "TRUE")
					}),
					new XElement("Values", SPMobileListItemIterator.GetPageItems().Select<SPListItem, XElement>(delegate(SPListItem item)
					{
						hasElements = true;
						return new XElement("Value", new object[]
						{
							new XAttribute("Type", "Integer"),
							item.ID
						});
					}))
				}));
				if (hasElements)
				{
					XElement xelement2 = new XElement("OrderBy");
					xelementFromQuery.Add(xelement2);
					xelement2.Add(new XElement("FieldRef", new object[]
					{
						new XAttribute("Name", "ParentID"),
						new XAttribute("LookupId", "TRUE")
					}));
					listItemQuery.Query = SPMobileListItemIteratorTask.GenerateFinalQuery(new XElement("root", new object[] { xelement, xelement2 }));
					SPListItemCollection items = this.List.GetItems(listItemQuery);
					int num = -1;
					int num2 = 0;
					foreach (object obj in items)
					{
						SPListItem splistItem = (SPListItem)obj;
						SPFieldLookupValue spfieldLookupValue = new SPFieldLookupValue(splistItem["ParentID"].ToString());
						if (spfieldLookupValue.LookupId != num)
						{
							this.ChildItems[num] = num2;
							num = spfieldLookupValue.LookupId;
							num2 = 0;
						}
						num2++;
					}
					this.ChildItems[num] = num2;
				}
			}
		}

		// Token: 0x170070CD RID: 28877
		// (get) Token: 0x06017827 RID: 96295 RVA: 0x008F5068 File Offset: 0x008F3268
		internal override SPQuery ListItemQuery
		{
			get
			{
				SPQuery listItemQuery = base.ListItemQuery;
				XElement xelementFromQuery = SPMobileListItemIteratorTask.GetXElementFromQuery(listItemQuery);
				XElement xelement = xelementFromQuery.Element("OrderBy");
				if (xelement == null)
				{
					xelement = new XElement("OrderBy");
					xelementFromQuery.Add(xelement);
				}
				this.AppendOrderFieldSort(xelement);
				XElement xelement2 = xelementFromQuery.Element("Where");
				if (xelement2 == null)
				{
					xelement2 = new XElement("Where");
					xelementFromQuery.Add(xelement2);
				}
				this.TryToAppendClausuleToWhere(xelement2, this.GetParentIdCaml());
				listItemQuery.Query = SPMobileListItemIteratorTask.GenerateFinalQuery(xelementFromQuery);
				return listItemQuery;
			}
		}

		// Token: 0x06017828 RID: 96296 RVA: 0x008F50FC File Offset: 0x008F32FC
		private void AppendOrderFieldSort(XElement orderByElement)
		{
			orderByElement.Add(new XElement("FieldRef", new object[]
			{
				new XAttribute("Name", "Order"),
				new XAttribute("Ascending", "True")
			}));
		}

		// Token: 0x06017829 RID: 96297 RVA: 0x008F5154 File Offset: 0x008F3354
		private void TryToAppendClausuleToWhere(XElement whereElement, XElement newClausule)
		{
			if (whereElement.HasElements)
			{
				this.ShowFlatList = true;
				return;
			}
			whereElement.Add(newClausule);
		}

		// Token: 0x0601782A RID: 96298 RVA: 0x008F5170 File Offset: 0x008F3370
		private static string GenerateFinalQuery(XElement xmlQuery)
		{
			StringBuilder stringBuilder = new StringBuilder();
			foreach (XElement xelement in xmlQuery.Elements())
			{
				stringBuilder.AppendLine(xelement.ToString());
			}
			return stringBuilder.ToString();
		}

		// Token: 0x0601782B RID: 96299 RVA: 0x008F51D0 File Offset: 0x008F33D0
		private static XElement GetXElementFromQuery(SPQuery spQuery)
		{
			return XElement.Parse("<root>" + spQuery.Query + "</root>");
		}

		// Token: 0x0601782C RID: 96300 RVA: 0x008F51EC File Offset: 0x008F33EC
		private XElement GetParentIdCaml()
		{
			string parentIdQueryString = SPMobileUtility.GetParentIdQueryString();
			if (!string.IsNullOrEmpty(parentIdQueryString))
			{
				return new XElement("Eq", new object[]
				{
					new XElement("FieldRef", new object[]
					{
						new XAttribute("Name", "ParentID"),
						new XAttribute("LookupId", "TRUE")
					}),
					new XElement("Value", new XAttribute("Type", "Int"))
					{
						Value = SPHttpUtility.HtmlEncode(parentIdQueryString)
					}
				});
			}
			return new XElement("IsNull", new XElement("FieldRef", new object[]
			{
				new XAttribute("Name", "ParentID"),
				new XAttribute("LookupId", "TRUE")
			}));
		}

		// Token: 0x0400F20A RID: 61962
		private Dictionary<int, int> ChildItems = new Dictionary<int, int>();

		// Token: 0x0400F20B RID: 61963
		private bool ShowFlatList;
	}
}
