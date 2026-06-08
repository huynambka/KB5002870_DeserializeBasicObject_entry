using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Security.Permissions;
using System.Web;
using System.Web.UI;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Administration.Diagnostics;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.Mobile.WebControls;

[AspNetHostingPermission(SecurityAction.InheritanceDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public class SPMobileSimpleViewTasksFieldIterator : SPMobileSimpleViewItemFieldIterator
{
	private SPListItem _allColumnsItem;

	public override string DefaultTemplateName => "Adv_MobileSimpleViewTasksFieldIterator";

	private SPListItem AllColumnsItem
	{
		get
		{
			if (_allColumnsItem == null)
			{
				_allColumnsItem = List.GetItemById(ListItem.ID);
			}
			return _allColumnsItem;
		}
	}

	protected override void CreateChildControlsForListView()
	{
		SPField fieldByInternalName = List.Fields.GetFieldByInternalName("FileLeafRef", bThrowException: false);
		if (fieldByInternalName != null)
		{
			InstantiateFormField(fieldByInternalName);
		}
	}

	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	protected override void Render(HtmlTextWriter writer)
	{
		writer.AddAttribute(HtmlTextWriterAttribute.Class, "mb-list-item");
		writer.AddAttribute(HtmlTextWriterAttribute.Id, Convert.ToString(ItemId, CultureInfo.CurrentCulture));
		writer.RenderBeginTag(HtmlTextWriterTag.Table);
		writer.RenderBeginTag(HtmlTextWriterTag.Tr);
		RenderTaskCompleteCheckbox(writer);
		string text = null;
		writer.AddAttribute(HtmlTextWriterAttribute.Class, "mb-list-strip");
		writer.RenderBeginTag(HtmlTextWriterTag.Td);
		writer.AddAttribute(HtmlTextWriterAttribute.Href, GetItemUrl());
		writer.RenderBeginTag(HtmlTextWriterTag.A);
		writer.AddAttribute(HtmlTextWriterAttribute.Class, "mb-list-1tier");
		writer.RenderBeginTag(HtmlTextWriterTag.Div);
		writer.Write(SPHttpUtility.HtmlEncode(ListItem.Title));
		writer.RenderEndTag();
		writer.AddAttribute(HtmlTextWriterAttribute.Class, "mb-list-2tier");
		writer.RenderBeginTag(HtmlTextWriterTag.Div);
		writer.Write(SPHttpUtility.HtmlEncode(GetInformationText()));
		writer.RenderEndTag();
		writer.RenderEndTag();
		writer.RenderEndTag();
		writer.AddAttribute(HtmlTextWriterAttribute.Class, "mb-list-icon-td");
		writer.AddAttribute(HtmlTextWriterAttribute.Style, "text-align:center");
		writer.RenderBeginTag(HtmlTextWriterTag.Td);
		writer.AddAttribute(HtmlTextWriterAttribute.Class, "ms-rteThemeForeColor-5-0 mb-list-icon");
		writer.AddAttribute(HtmlTextWriterAttribute.Style, "font-size:20px");
		writer.RenderBeginTag(HtmlTextWriterTag.Span);
		text = GetChildTasksText();
		writer.Write(SPHttpUtility.HtmlEncode(text));
		writer.RenderEndTag();
		writer.RenderEndTag();
		writer.AddAttribute(HtmlTextWriterAttribute.Class, "mb-list-icon-td");
		writer.AddAttribute(HtmlTextWriterAttribute.Style, "text-align:center");
		writer.RenderBeginTag(HtmlTextWriterTag.Td);
		writer.AddAttribute(HtmlTextWriterAttribute.Href, GetChildUrl());
		writer.RenderBeginTag(HtmlTextWriterTag.A);
		writer.AddAttribute(HtmlTextWriterAttribute.Class, "mb-list-icon mb-list-1tier");
		writer.AddAttribute(HtmlTextWriterAttribute.Style, "font-family: Arial");
		writer.RenderBeginTag(HtmlTextWriterTag.Span);
		if (CultureInfo.CurrentCulture.TextInfo.IsRightToLeft)
		{
			writer.Write(SPHttpUtility.HtmlEncode("<"));
		}
		else
		{
			writer.Write(SPHttpUtility.HtmlEncode(">"));
		}
		writer.RenderEndTag();
		writer.RenderEndTag();
		writer.RenderEndTag();
		writer.RenderEndTag();
		writer.RenderEndTag();
	}

	private void RenderTaskCompleteCheckbox(HtmlTextWriter writer)
	{
		if (AllColumnsItem.Fields.ContainsField("PercentComplete"))
		{
			writer.AddAttribute(HtmlTextWriterAttribute.Class, "mb-list-icon-td");
			writer.RenderBeginTag(HtmlTextWriterTag.Td);
			writer.AddAttribute(HtmlTextWriterAttribute.Class, "mb-list-icon");
			writer.AddAttribute(HtmlTextWriterAttribute.Type, "checkbox");
			if (!List.ReadOnlyUI && List.DoesUserHavePermissionsForUI(SPBasePermissions.AddListItems))
			{
				writer.AddAttribute(HtmlTextWriterAttribute.Onclick, "ToggleComplete(this, '" + ListItem.ID.ToString(CultureInfo.InvariantCulture) + "')");
			}
			else
			{
				writer.AddAttribute(HtmlTextWriterAttribute.Disabled, "true");
			}
			if (IsTaskCompleted())
			{
				writer.AddAttribute(HtmlTextWriterAttribute.Checked, "true");
			}
			writer.AddStyleAttribute(HtmlTextWriterStyle.Height, "20px");
			writer.AddStyleAttribute(HtmlTextWriterStyle.Width, "20px");
			writer.RenderBeginTag(HtmlTextWriterTag.Input);
			writer.RenderEndTag();
			writer.RenderEndTag();
		}
	}

	private string GetItemUrl()
	{
		return SPMobileUtility.GetDispFormUrl(View, Item, SharePointContext);
	}

	private bool IsTaskCompleted()
	{
		double num = (double)(AllColumnsItem["PercentComplete"] ?? ((object)0.0));
		return num == 1.0;
	}

	private string GetChildUrl()
	{
		return SPMobileUtility.UpdateQueryVariable(SPAlternateUrl.ContextUri, new KeyValuePair<string, string>[2]
		{
			new KeyValuePair<string, string>("ParentId", ListItem.ID.ToString(CultureInfo.InvariantCulture)),
			new KeyValuePair<string, string>("PageFirstRow", null)
		});
	}

	private string GetChildTasksText()
	{
		SPMobileListItemIteratorTask sPMobileListItemIteratorTask = null;
		Control parent = Parent;
		while (sPMobileListItemIteratorTask == null && parent != null)
		{
			sPMobileListItemIteratorTask = parent as SPMobileListItemIteratorTask;
			parent = parent.Parent;
		}
		if (sPMobileListItemIteratorTask != null)
		{
			int childCount = sPMobileListItemIteratorTask.GetChildCount(ListItem.ID);
			if (childCount > 0)
			{
				return string.Format(CultureInfo.CurrentCulture, SPUtility.GetLocalizedString("$Resources:core,Task_SubtasksQtd", null, Web.Language), new object[1] { childCount });
			}
			return string.Empty;
		}
		ULS.SendTraceTag(2361441u, (ULSCat)0, (ULSTraceLevel)20, "SPMobileListItemIteratorTask not found", new object[0]);
		return string.Empty;
	}

	private string GetInformationText()
	{
		string localizedString = SPUtility.GetLocalizedString("$Resources:core,Task_Due", null, Web.Language);
		string localizedString2 = SPUtility.GetLocalizedString("$Resources:core,Task_Due_Yesterday", null, Web.Language);
		string localizedString3 = SPUtility.GetLocalizedString("$Resources:core,Task_Due_Tomorrow", null, Web.Language);
		string localizedString4 = SPUtility.GetLocalizedString("$Resources:core,Task_Due_Today", null, Web.Language);
		string localizedString5 = SPUtility.GetLocalizedString("$Resources:core,Task_By", null, Web.Language);
		string text = string.Empty;
		if (AllColumnsItem.Fields.ContainsField("DueDate"))
		{
			DateTime? dateTime = (DateTime?)AllColumnsItem["DueDate"];
			if (dateTime.HasValue)
			{
				DateTime date = dateTime.Value.Date;
				DateTime date2 = SPContext.Current.RegionalSettings.TimeZone.UTCToLocalTime(DateTime.UtcNow).Date;
				switch ((int)Math.Floor(date.Subtract(date2).TotalDays))
				{
				case 0:
					text = localizedString4;
					break;
				case 1:
					text = localizedString3;
					break;
				case -1:
					text = localizedString2;
					break;
				default:
					try
					{
						text = string.Format(CultureInfo.InvariantCulture, localizedString, new object[1] { dateTime.Value.ToString("d", CultureInfo.CurrentCulture) });
					}
					catch (ArgumentException)
					{
					}
					break;
				}
			}
		}
		string text2 = string.Empty;
		if (AllColumnsItem.Fields.ContainsField("AssignedTo") && AllColumnsItem["AssignedTo"] is SPFieldUserValueCollection { Count: not 0 } sPFieldUserValueCollection)
		{
			text2 = string.Format(CultureInfo.InvariantCulture, " " + localizedString5, new object[1] { sPFieldUserValueCollection.Select((SPFieldUserValue user) => user.LookupValue).Aggregate((string aggregate, string user) => aggregate + ", " + user) });
		}
		return text + text2;
	}
}
