using System;
using System.Globalization;
using System.Security.Permissions;
using System.Web;
using System.Web.UI;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;
using Microsoft.SharePoint.WebPartPages;

namespace Microsoft.SharePoint.WebControls;

[AspNetHostingPermission(SecurityAction.InheritanceDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
[ToolboxData("<{0}:ProjectProperty runat=\"server\" />")]
public class ProjectProperty : SPControl
{
	private string m_strProperty;

	public string Property
	{
		get
		{
			return m_strProperty;
		}
		set
		{
			m_strProperty = value;
		}
	}

	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	protected override void Render(HtmlTextWriter output)
	{
		using (SPControl.NewSPMonitoredScope("ProjectProperty Control Render"))
		{
			SPContext sPContext = null;
			SPSite sPSite = null;
			SPWeb sPWeb = null;
			SPList sPList = null;
			new SPStringCallback();
			if (Context != null)
			{
				sPSite = SPControl.GetContextSite(Context);
				sPWeb = SPControl.GetContextWeb(Context);
			}
			switch (Property)
			{
			case "Title":
				SPHttpUtility.HtmlEncode((sPWeb != null) ? sPWeb.Title : string.Empty, output);
				break;
			case "BlogPostTitle":
			{
				sPContext = SPContext.Current;
				SPListItem sPListItem = sPContext.Item as SPListItem;
				if (sPWeb.UIVersion == 4)
				{
					if (sPListItem != null)
					{
						SPHttpUtility.HtmlEncode(sPListItem.Title + " - ", output);
					}
					SPHttpUtility.HtmlEncode((sPWeb != null) ? sPWeb.Title : string.Empty, output);
				}
				else if (sPListItem != null)
				{
					SPHttpUtility.HtmlEncode(sPListItem.Title, output);
				}
				break;
			}
			case "BlogCategoryTitle":
			{
				string text = string.Empty;
				if (sPWeb == null)
				{
					break;
				}
				if (SPRequestParameterUtility.HasParameter(Context.Request, "CategoryId"))
				{
					int? num = SPRequestParameterUtility.TryGetValue<int?>(Context.Request, "CategoryId");
					if (num.HasValue)
					{
						SPList sPList2 = BlogAdminWebPart.TryGetCategoriesList(sPWeb);
						if (sPList2 != null)
						{
							try
							{
								text = sPList2.GetItemById(num.Value).Title;
							}
							catch (ArgumentException)
							{
							}
						}
					}
				}
				else if (SPRequestParameterUtility.HasParameter(Context.Request, "StartDateTime"))
				{
					text = GetLocalMonthTitle(sPWeb, SPRequestParameterUtility.GetValue<string>(Context.Request, "StartDateTime"));
				}
				if (4 == sPWeb.UIVersion)
				{
					if (!string.IsNullOrEmpty(text))
					{
						SPHttpUtility.HtmlEncode(text + " - ", output);
					}
					SPHttpUtility.HtmlEncode(sPWeb.Title, output);
				}
				else if (!string.IsNullOrEmpty(text))
				{
					SPHttpUtility.HtmlEncode(text, output);
				}
				break;
			}
			case "BlogMonthTitle":
			{
				if (sPWeb == null)
				{
					break;
				}
				string text2 = string.Empty;
				if (SPRequestParameterUtility.HasParameter(Context.Request, "StartDateTime"))
				{
					text2 = GetLocalMonthTitle(sPWeb, SPRequestParameterUtility.GetValue<string>(Context.Request, "StartDateTime"));
				}
				if (4 == sPWeb.UIVersion)
				{
					if (!string.IsNullOrEmpty(text2))
					{
						SPHttpUtility.HtmlEncode(text2 + " - ", output);
					}
					SPHttpUtility.HtmlEncode(sPWeb.Title, output);
				}
				else if (!string.IsNullOrEmpty(text2))
				{
					SPHttpUtility.HtmlEncode(text2, output);
				}
				break;
			}
			case "ListItemDisplayName":
			{
				sPContext = SPContext.Current;
				string listItemDisplayName = sPContext.ListItemDisplayName;
				if (sPWeb != null && sPWeb.UIVersion == 4)
				{
					if (!string.IsNullOrEmpty(listItemDisplayName))
					{
						SPHttpUtility.HtmlEncode(listItemDisplayName + " - ", output);
					}
					SPHttpUtility.HtmlEncode(sPWeb.Title, output);
				}
				else if (!string.IsNullOrEmpty(listItemDisplayName))
				{
					SPHttpUtility.HtmlEncode(listItemDisplayName, output);
				}
				break;
			}
			case "Description":
				if (sPWeb != null)
				{
					output.Write(SPHttpUtility.NoEncode(SPUtility.AutoHyperLinking(sPWeb, sPWeb.Description)));
				}
				break;
			case "Url":
				if (sPWeb != null)
				{
					output.Write(SPHttpUtility.HtmlEncode(SPHttpUtility.UrlPathEncodeEx(sPWeb.Url, allowHashParameter: true)));
				}
				break;
			case "SiteUrl":
				if (sPSite != null)
				{
					output.Write(SPHttpUtility.HtmlEncode(SPHttpUtility.UrlPathEncodeEx(sPSite.Url, allowHashParameter: true)));
				}
				break;
			case "SiteOwnerName":
				if (sPSite != null)
				{
					SPHttpUtility.HtmlEncode(sPSite.Owner.Name, output);
				}
				break;
			case "RecycleBinEnabled":
				if (sPSite != null)
				{
					sPContext = SPContext.Current;
					sPList = sPContext.List;
					bool flag = sPWeb.Site.WebApplication.RecycleBinEnabled;
					if (sPList != null && sPList.HasExternalDataSource)
					{
						flag = false;
					}
					output.Write(flag ? "1" : "0");
				}
				break;
			case "CascadeDeleteWarningMessage":
			{
				sPContext = SPContext.Current;
				sPList = sPContext.List;
				string value = string.Empty;
				if (sPList != null && sPList.HasRelatedLists == true)
				{
					SPRelatedFieldCollection relatedFields = sPList.GetRelatedFields(SPRelationshipDeleteBehavior.Cascade);
					if (relatedFields.Count > 0)
					{
						value = SPHttpUtility.EcmaScriptStringLiteralEncode(SPUtility.GetCascadeDeleteWarningMessage(relatedFields, sPList.ParentWeb));
					}
				}
				output.Write(value);
				break;
			}
			default:
				output.Write("Unknown Project Property");
				break;
			}
		}
	}

	private string GetLocalMonthTitle(SPWeb web, string dateTimeStr)
	{
		string result = string.Empty;
		try
		{
			DateTime dateTime = DateTime.Parse(dateTimeStr, CultureInfo.InvariantCulture);
			DateTime dateTime2 = web.RegionalSettings.TimeZone.UTCToLocalTime(dateTime.ToUniversalTime());
			result = web.UICulture.DateTimeFormat.GetMonthName(dateTime2.Month);
		}
		catch (FormatException)
		{
		}
		return result;
	}
}
