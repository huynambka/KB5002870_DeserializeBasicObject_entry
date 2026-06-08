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

namespace Microsoft.SharePoint.Mobile.WebControls;

[AspNetHostingPermission(SecurityAction.InheritanceDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public sealed class SPMobileListItemIteratorTask : SPMobileListItemIterator
{
	private Dictionary<int, int> ChildItems = new Dictionary<int, int>();

	private bool ShowFlatList;

	internal override SPQuery ListItemQuery
	{
		get
		{
			SPQuery listItemQuery = base.ListItemQuery;
			XElement xElementFromQuery = GetXElementFromQuery(listItemQuery);
			XElement xElement = xElementFromQuery.Element("OrderBy");
			if (xElement == null)
			{
				xElement = new XElement("OrderBy");
				xElementFromQuery.Add(xElement);
			}
			AppendOrderFieldSort(xElement);
			XElement xElement2 = xElementFromQuery.Element("Where");
			if (xElement2 == null)
			{
				xElement2 = new XElement("Where");
				xElementFromQuery.Add(xElement2);
			}
			TryToAppendClausuleToWhere(xElement2, GetParentIdCaml());
			listItemQuery.Query = GenerateFinalQuery(xElementFromQuery);
			return listItemQuery;
		}
	}

	internal int GetChildCount(int parentId)
	{
		if (ChildItems.TryGetValue(parentId, out var value))
		{
			return value;
		}
		return 0;
	}

	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	protected override void CreateChildControls()
	{
		base.CreateChildControls();
		if (!List.ReadOnlyUI && List.DoesUserHavePermissionsForUI(SPBasePermissions.AddListItems))
		{
			string newFormUrl = SPMobileUtility.GetNewFormUrl(View, SharePointContext);
			newFormUrl = SPMobileUtility.TryAppendFilterQueryStringsFromCurrentUrl(newFormUrl);
			newFormUrl = SPMobileUtility.TryAppendParentIdQueryStringsFromCurrentUrl(newFormUrl);
			HtmlGenericControl htmlGenericControl = new HtmlGenericControl("a");
			htmlGenericControl.Attributes.Add("href", newFormUrl);
			htmlGenericControl.Style.Add(HtmlTextWriterStyle.MarginLeft, "5px");
			htmlGenericControl.Style.Add(HtmlTextWriterStyle.MarginRight, "5px");
			htmlGenericControl.Style.Add(HtmlTextWriterStyle.MarginBottom, "10px");
			htmlGenericControl.Style.Add(HtmlTextWriterStyle.Display, "block");
			htmlGenericControl.Style.Add(HtmlTextWriterStyle.FontSize, "15px");
			HtmlGenericControl htmlGenericControl2 = new HtmlGenericControl("span");
			htmlGenericControl2.Style.Add(HtmlTextWriterStyle.Top, "-2px");
			htmlGenericControl2.Attributes.Add("class", "ms-list-addnew-imgSpan16");
			HtmlImage htmlImage = new HtmlImage();
			htmlImage.Src = SPUtility.MakeLayoutsUrl("/images/spcommon.png", null, localizable: false);
			htmlImage.Attributes.Add("class", "ms-list-addnew-img16");
			htmlGenericControl2.Controls.Add(htmlImage);
			htmlGenericControl.Controls.Add(htmlGenericControl2);
			HtmlGenericControl htmlGenericControl3 = new HtmlGenericControl("span");
			htmlGenericControl3.InnerHtml = SPUtility.GetLocalizedString("$Resources:core,Task_AddNew", null, Web.Language);
			htmlGenericControl.Controls.Add(htmlGenericControl3);
			Controls.AddAt(0, htmlGenericControl);
		}
		if (SPMobileListItemIterator.GetListItemCount() == 0 || ShowFlatList)
		{
			return;
		}
		SPQuery listItemQuery = base.ListItemQuery;
		XElement xElementFromQuery = GetXElementFromQuery(listItemQuery);
		listItemQuery.ViewFields = new XElement("FieldRef", new XAttribute("Name", "ParentID")).ToString();
		XElement xElement = xElementFromQuery.Element("Where");
		if (xElement == null)
		{
			xElement = new XElement("Where");
			xElementFromQuery.Add(xElementFromQuery);
		}
		bool hasElements = false;
		TryToAppendClausuleToWhere(xElement, new XElement("In", new XElement("FieldRef", new XAttribute("Name", "ParentID"), new XAttribute("LookupId", "TRUE")), new XElement("Values", SPMobileListItemIterator.GetPageItems().Select(delegate(SPListItem item)
		{
			hasElements = true;
			return new XElement("Value", new XAttribute("Type", "Integer"), item.ID);
		}))));
		if (!hasElements)
		{
			return;
		}
		XElement xElement2 = new XElement("OrderBy");
		xElementFromQuery.Add(xElement2);
		xElement2.Add(new XElement("FieldRef", new XAttribute("Name", "ParentID"), new XAttribute("LookupId", "TRUE")));
		listItemQuery.Query = GenerateFinalQuery(new XElement("root", xElement, xElement2));
		SPListItemCollection items = List.GetItems(listItemQuery);
		int num = -1;
		int num2 = 0;
		foreach (SPListItem item in items)
		{
			SPFieldLookupValue sPFieldLookupValue = new SPFieldLookupValue(item["ParentID"].ToString());
			if (sPFieldLookupValue.LookupId != num)
			{
				ChildItems[num] = num2;
				num = sPFieldLookupValue.LookupId;
				num2 = 0;
			}
			num2++;
		}
		ChildItems[num] = num2;
	}

	private void AppendOrderFieldSort(XElement orderByElement)
	{
		orderByElement.Add(new XElement("FieldRef", new XAttribute("Name", "Order"), new XAttribute("Ascending", "True")));
	}

	private void TryToAppendClausuleToWhere(XElement whereElement, XElement newClausule)
	{
		if (whereElement.HasElements)
		{
			ShowFlatList = true;
		}
		else
		{
			whereElement.Add(newClausule);
		}
	}

	private static string GenerateFinalQuery(XElement xmlQuery)
	{
		StringBuilder stringBuilder = new StringBuilder();
		foreach (XElement item in xmlQuery.Elements())
		{
			stringBuilder.AppendLine(item.ToString());
		}
		return stringBuilder.ToString();
	}

	private static XElement GetXElementFromQuery(SPQuery spQuery)
	{
		return XElement.Parse("<root>" + spQuery.Query + "</root>");
	}

	private XElement GetParentIdCaml()
	{
		string parentIdQueryString = SPMobileUtility.GetParentIdQueryString();
		if (!string.IsNullOrEmpty(parentIdQueryString))
		{
			return new XElement("Eq", new XElement("FieldRef", new XAttribute("Name", "ParentID"), new XAttribute("LookupId", "TRUE")), new XElement("Value", new XAttribute("Type", "Int"))
			{
				Value = SPHttpUtility.HtmlEncode(parentIdQueryString)
			});
		}
		return new XElement("IsNull", new XElement("FieldRef", new XAttribute("Name", "ParentID"), new XAttribute("LookupId", "TRUE")));
	}
}
