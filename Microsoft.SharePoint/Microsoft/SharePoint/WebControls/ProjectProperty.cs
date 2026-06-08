using System;
using System.Globalization;
using System.Security.Permissions;
using System.Web;
using System.Web.UI;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;
using Microsoft.SharePoint.WebPartPages;

namespace Microsoft.SharePoint.WebControls
{
	// Token: 0x02002235 RID: 8757
	[ToolboxData("<{0}:ProjectProperty runat=\"server\" />")]
	[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
	[AspNetHostingPermission(SecurityAction.InheritanceDemand, Level = AspNetHostingPermissionLevel.Minimal)]
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
	public class ProjectProperty : SPControl
	{
		// Token: 0x1700660C RID: 26124
		// (get) Token: 0x060157B2 RID: 87986 RVA: 0x00840FC4 File Offset: 0x0083F1C4
		// (set) Token: 0x060157B3 RID: 87987 RVA: 0x00840FCC File Offset: 0x0083F1CC
		public string Property
		{
			get
			{
				return this.m_strProperty;
			}
			set
			{
				this.m_strProperty = value;
			}
		}

		// Token: 0x060157B4 RID: 87988 RVA: 0x00840FD8 File Offset: 0x0083F1D8
		[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
		protected override void Render(HtmlTextWriter output)
		{
			using (SPControl.NewSPMonitoredScope("ProjectProperty Control Render"))
			{
				SPSite spsite = null;
				SPWeb spweb = null;
				new SPStringCallback();
				if (this.Context != null)
				{
					spsite = SPControl.GetContextSite(this.Context);
					spweb = SPControl.GetContextWeb(this.Context);
				}
				string property;
				switch (property = this.Property)
				{
				case "Title":
					SPHttpUtility.HtmlEncode((spweb != null) ? spweb.Title : string.Empty, output);
					goto IL_04D4;
				case "BlogPostTitle":
				{
					SPContext spcontext = SPContext.Current;
					SPListItem splistItem = spcontext.Item as SPListItem;
					if (spweb.UIVersion == 4)
					{
						if (splistItem != null)
						{
							SPHttpUtility.HtmlEncode(splistItem.Title + " - ", output);
						}
						SPHttpUtility.HtmlEncode((spweb != null) ? spweb.Title : string.Empty, output);
						goto IL_04D4;
					}
					if (splistItem != null)
					{
						SPHttpUtility.HtmlEncode(splistItem.Title, output);
						goto IL_04D4;
					}
					goto IL_04D4;
				}
				case "BlogCategoryTitle":
				{
					string text = string.Empty;
					if (spweb == null)
					{
						goto IL_04D4;
					}
					if (SPRequestParameterUtility.HasParameter(this.Context.Request, "CategoryId"))
					{
						int? num2 = SPRequestParameterUtility.TryGetValue<int?>(this.Context.Request, "CategoryId");
						if (num2 == null)
						{
							goto IL_025A;
						}
						SPList splist = BlogAdminWebPart.TryGetCategoriesList(spweb);
						if (splist == null)
						{
							goto IL_025A;
						}
						try
						{
							text = splist.GetItemById(num2.Value).Title;
							goto IL_025A;
						}
						catch (ArgumentException)
						{
							goto IL_025A;
						}
					}
					if (SPRequestParameterUtility.HasParameter(this.Context.Request, "StartDateTime"))
					{
						text = this.GetLocalMonthTitle(spweb, SPRequestParameterUtility.GetValue<string>(this.Context.Request, "StartDateTime"));
					}
					IL_025A:
					if (4 == spweb.UIVersion)
					{
						if (!string.IsNullOrEmpty(text))
						{
							SPHttpUtility.HtmlEncode(text + " - ", output);
						}
						SPHttpUtility.HtmlEncode(spweb.Title, output);
						goto IL_04D4;
					}
					if (!string.IsNullOrEmpty(text))
					{
						SPHttpUtility.HtmlEncode(text, output);
						goto IL_04D4;
					}
					goto IL_04D4;
				}
				case "BlogMonthTitle":
				{
					if (spweb == null)
					{
						goto IL_04D4;
					}
					string text2 = string.Empty;
					if (SPRequestParameterUtility.HasParameter(this.Context.Request, "StartDateTime"))
					{
						text2 = this.GetLocalMonthTitle(spweb, SPRequestParameterUtility.GetValue<string>(this.Context.Request, "StartDateTime"));
					}
					if (4 == spweb.UIVersion)
					{
						if (!string.IsNullOrEmpty(text2))
						{
							SPHttpUtility.HtmlEncode(text2 + " - ", output);
						}
						SPHttpUtility.HtmlEncode(spweb.Title, output);
						goto IL_04D4;
					}
					if (!string.IsNullOrEmpty(text2))
					{
						SPHttpUtility.HtmlEncode(text2, output);
						goto IL_04D4;
					}
					goto IL_04D4;
				}
				case "ListItemDisplayName":
				{
					SPContext spcontext = SPContext.Current;
					string listItemDisplayName = spcontext.ListItemDisplayName;
					if (spweb != null && spweb.UIVersion == 4)
					{
						if (!string.IsNullOrEmpty(listItemDisplayName))
						{
							SPHttpUtility.HtmlEncode(listItemDisplayName + " - ", output);
						}
						SPHttpUtility.HtmlEncode(spweb.Title, output);
						goto IL_04D4;
					}
					if (!string.IsNullOrEmpty(listItemDisplayName))
					{
						SPHttpUtility.HtmlEncode(listItemDisplayName, output);
						goto IL_04D4;
					}
					goto IL_04D4;
				}
				case "Description":
					if (spweb != null)
					{
						output.Write(SPHttpUtility.NoEncode(SPUtility.AutoHyperLinking(spweb, spweb.Description)));
						goto IL_04D4;
					}
					goto IL_04D4;
				case "Url":
					if (spweb != null)
					{
						output.Write(SPHttpUtility.HtmlEncode(SPHttpUtility.UrlPathEncodeEx(spweb.Url, true)));
						goto IL_04D4;
					}
					goto IL_04D4;
				case "SiteUrl":
					if (spsite != null)
					{
						output.Write(SPHttpUtility.HtmlEncode(SPHttpUtility.UrlPathEncodeEx(spsite.Url, true)));
						goto IL_04D4;
					}
					goto IL_04D4;
				case "SiteOwnerName":
					if (spsite != null)
					{
						SPHttpUtility.HtmlEncode(spsite.Owner.Name, output);
						goto IL_04D4;
					}
					goto IL_04D4;
				case "RecycleBinEnabled":
					if (spsite != null)
					{
						SPContext spcontext = SPContext.Current;
						SPList splist2 = spcontext.List;
						bool flag = spweb.Site.WebApplication.RecycleBinEnabled;
						if (splist2 != null && splist2.HasExternalDataSource)
						{
							flag = false;
						}
						output.Write(flag ? "1" : "0");
						goto IL_04D4;
					}
					goto IL_04D4;
				case "CascadeDeleteWarningMessage":
				{
					SPContext spcontext = SPContext.Current;
					SPList splist2 = spcontext.List;
					string text3 = string.Empty;
					if (splist2 != null && splist2.HasRelatedLists == true)
					{
						SPRelatedFieldCollection relatedFields = splist2.GetRelatedFields(SPRelationshipDeleteBehavior.Cascade);
						if (relatedFields.Count > 0)
						{
							text3 = SPHttpUtility.EcmaScriptStringLiteralEncode(SPUtility.GetCascadeDeleteWarningMessage(relatedFields, splist2.ParentWeb));
						}
					}
					output.Write(text3);
					goto IL_04D4;
				}
				}
				output.Write("Unknown Project Property");
				IL_04D4:;
			}
		}

		// Token: 0x060157B5 RID: 87989 RVA: 0x008414FC File Offset: 0x0083F6FC
		private string GetLocalMonthTitle(SPWeb web, string dateTimeStr)
		{
			string text = string.Empty;
			try
			{
				DateTime dateTime = DateTime.Parse(dateTimeStr, CultureInfo.InvariantCulture);
				DateTime dateTime2 = web.RegionalSettings.TimeZone.UTCToLocalTime(dateTime.ToUniversalTime());
				text = web.UICulture.DateTimeFormat.GetMonthName(dateTime2.Month);
			}
			catch (FormatException)
			{
			}
			return text;
		}

		// Token: 0x0400DE69 RID: 56937
		private string m_strProperty;
	}
}
