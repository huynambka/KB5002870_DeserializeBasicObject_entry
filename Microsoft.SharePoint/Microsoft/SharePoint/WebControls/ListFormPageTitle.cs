using System;
using System.Security.Permissions;
using System.Web;
using System.Web.UI;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.WebControls
{
	// Token: 0x0200222B RID: 8747
	[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
	[AspNetHostingPermission(SecurityAction.InheritanceDemand, Level = AspNetHostingPermissionLevel.Minimal)]
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
	public sealed class ListFormPageTitle : SPControl
	{
		// Token: 0x0601577C RID: 87932 RVA: 0x00840388 File Offset: 0x0083E588
		[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
		protected override void Render(HtmlTextWriter output)
		{
			using (SPControl.NewSPMonitoredScope("ListFormPageTitle Control Render"))
			{
				SPFormContext formContext = SPContext.Current.FormContext;
				SPList list = SPContext.Current.List;
				if (!SPContext.Current.InSavePostBack)
				{
					if (formContext != null && list != null)
					{
						output.Write(SPHttpUtility.HtmlEncode(list.Title));
						if (formContext.FormMode == SPControlMode.New)
						{
							output.Write(" - ");
							output.Write(SPHttpUtility.HtmlEncode(SPResource.GetString("NewFormTitleNewItem", new object[0])));
						}
						else
						{
							SPListItem listItem = SPContext.Current.ListItem;
							if (list != null && listItem != null)
							{
								if (list.AllowContentTypes && listItem.ContentTypeId.IsChildOf(SPBuiltInContentTypeId.Link))
								{
									string text = ListFormPageTitle.ParseUrlTitle((string)listItem.GetValue("URL", false));
									if (!string.IsNullOrEmpty(text))
									{
										output.Write(" - ");
										output.Write(SPHttpUtility.HtmlEncode(SPUtility.SummarizeText(text, 40)));
									}
								}
								else if (SPContext.Current.ItemId == 0)
								{
									if (formContext.FormMode == SPControlMode.Display)
									{
										output.Write(" - ");
										output.Write(SPHttpUtility.HtmlEncode(SPResource.GetString("DisplayFormTitleViewItem", new object[0])));
									}
									else if (formContext.FormMode == SPControlMode.Edit)
									{
										output.Write(" - ");
										output.Write(SPHttpUtility.HtmlEncode(SPResource.GetString("EditFormTitleEditItem", new object[0])));
									}
								}
								else if (list.BaseType == SPBaseType.DocumentLibrary)
								{
									if (list.BaseTemplate != SPListTemplateType.WebPageLibrary && list.BaseTemplate != SPListTemplateType.PictureLibrary)
									{
										output.Write(" - ");
										output.Write(SPHttpUtility.HtmlEncode(SPUtility.SummarizeText(listItem.Name, 40)));
									}
								}
								else
								{
									output.Write(" - ");
									string text2;
									if (list.HasExternalDataSource)
									{
										text2 = SPExternalList.GetEntityName(list);
									}
									else
									{
										text2 = listItem.Title;
									}
									output.Write(SPHttpUtility.HtmlEncode(SPUtility.SummarizeText(text2, 40)));
								}
							}
						}
					}
				}
			}
		}

		// Token: 0x0601577D RID: 87933 RVA: 0x008405B0 File Offset: 0x0083E7B0
		private static string ParseUrlTitle(string sUrl)
		{
			string text = null;
			if (!string.IsNullOrEmpty(sUrl))
			{
				int num = sUrl.IndexOf(',');
				if (num > -1 && num < sUrl.Length - 1)
				{
					return sUrl.Substring(num + 1);
				}
			}
			return text;
		}
	}
}
