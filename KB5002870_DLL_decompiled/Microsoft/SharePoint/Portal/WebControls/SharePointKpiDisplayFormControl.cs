using System;
using System.Globalization;
using System.IO;
using System.Security.Permissions;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Web.UI.WebControls.WebParts;
using System.Xml;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;
using Microsoft.SharePoint.WebPartPages;

namespace Microsoft.SharePoint.Portal.WebControls;

[AspNetHostingPermission(SecurityAction.InheritanceDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
public class SharePointKpiDisplayFormControl : KpiDisplayFormControlBase
{
	protected PlaceHolder ListViewWebPartPlaceHolder;

	protected override void CreateChildControls()
	{
		//IL_002e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0034: Expected O, but got Unknown
		//IL_00b5: Unknown result type (might be due to invalid IL or missing references)
		//IL_00bb: Invalid comparison between Unknown and I4
		//IL_029d: Unknown result type (might be due to invalid IL or missing references)
		//IL_02a4: Expected O, but got Unknown
		SPListItem listItem = SPContext.Current.ListItem;
		if (listItem != null)
		{
			try
			{
				SharePointKpi sharePointKpi = (SharePointKpi)KpiFactory.GetKpi(listItem);
				SPSite val = new SPSite(KPIHelper.GetAsAbsoluteUrl(SPHttpUtility.UrlPathDecode(sharePointKpi.DataSource, false)));
				try
				{
					SPWeb val2 = val.OpenWeb();
					try
					{
						SPList val3 = null;
						bool catchAccessDeniedException = SPSecurity.CatchAccessDeniedException;
						try
						{
							SPSecurity.CatchAccessDeniedException = false;
							val3 = val2.GetList(sharePointKpi.DataSource);
						}
						catch
						{
							throw new FileNotFoundException();
						}
						finally
						{
							SPSecurity.CatchAccessDeniedException = catchAccessDeniedException;
						}
						SPView val4 = null;
						try
						{
							val4 = val3.Views[sharePointKpi.ListViewGuid];
						}
						catch (ArgumentException)
						{
							val4 = val3.Views[sharePointKpi.ListViewName];
						}
						string text = "<OrderBy><FieldRef Name=\"Order\"/></OrderBy>";
						string text2 = string.Empty;
						string title = val3.Title;
						if ((int)val4.Scope != 1)
						{
							SPFolder folderFromURL = KPIHelper.GetFolderFromURL(sharePointKpi.DataSource);
							if (folderFromURL != null)
							{
								title = folderFromURL.ServerRelativeUrl;
								if (title[0] == '/')
								{
									title = title.Substring(1, checked(title.Length - 1));
								}
								text2 = "<Where><Eq><FieldRef Name=\"FileDirRef\"/><Value Type=\"Text\">" + title + "</Value></Eq></Where>";
								val4.Scope = (SPViewScope)1;
							}
						}
						if (val3.ServerTemplateCanCreateFolders)
						{
							text2 = KPIHelper.CombineIgnoreFolders(val3, text2);
						}
						if (!string.IsNullOrEmpty(val4.Query))
						{
							int num = val4.Query.IndexOf("<Where>", StringComparison.Ordinal);
							int num2 = val4.Query.IndexOf("</Where>", StringComparison.Ordinal);
							if (num >= 0 && num2 >= 0)
							{
								string query = checked(val4.Query.Substring(num + 7, num2 - num - 7));
								text2 = "<Where>" + KPIHelper.CombineItems(query, StripWhereClause(text2), "And") + "</Where>";
							}
						}
						text += text2;
						val4.Query = text;
						SPViewFieldCollection viewFields = val4.ViewFields;
						bool flag = false;
						if (viewFields.Exists("LinkTitle"))
						{
							viewFields.Delete("LinkTitle");
							flag = true;
						}
						if (viewFields.Exists("LinkTitleNoMenu"))
						{
							viewFields.Delete("LinkTitleNoMenu");
							flag = true;
						}
						if (flag && !viewFields.Exists("Title"))
						{
							viewFields.Add("Title");
						}
						string text3 = val4.SchemaXml;
						if (val4.TabularView)
						{
							XmlDocument xmlDocument = new XmlDocument();
							using (XmlTextReader xmlTextReader = new XmlTextReader(new StringReader(text3)))
							{
								xmlTextReader.DtdProcessing = DtdProcessing.Prohibit;
								xmlDocument.Load(xmlTextReader);
							}
							XmlAttribute xmlAttribute = xmlDocument.CreateAttribute("TabularView");
							xmlAttribute.Value = "false";
							xmlDocument.ChildNodes[0].Attributes.Append(xmlAttribute);
							text3 = xmlDocument.InnerXml;
						}
						XsltListViewWebPart val5 = new XsltListViewWebPart();
						((WebPart)(object)val5).AllowEdit = false;
						((Control)(object)val5).ID = ClientID + "_LVWP";
						val5.ViewFlag = "1";
						((BaseXsltListWebPart)val5).WebId = val2.ID;
						((DataFormWebPart)val5).XmlDefinition = text3;
						((DataFormWebPart)val5).ListName = val3.ID.ToString("B").ToUpper(CultureInfo.InvariantCulture);
						((Part)(object)val5).ChromeType = PartChromeType.None;
						((Part)(object)val5).Description = val3.Description;
						((WebPart)(object)val5).CatalogIconImageUrl = val3.ImageUrl;
						ListViewWebPartPlaceHolder.Controls.Add((Control)(object)val5);
					}
					finally
					{
						((IDisposable)val2)?.Dispose();
					}
				}
				finally
				{
					((IDisposable)val)?.Dispose();
				}
			}
			catch (FileNotFoundException)
			{
			}
			catch (ArgumentException)
			{
			}
		}
		base.CreateChildControls();
	}

	protected override void Render(HtmlTextWriter writer)
	{
		EnsureChildControls();
		base.Render(writer);
	}

	private static string StripWhereClause(string query)
	{
		string result = string.Empty;
		if (!string.IsNullOrEmpty(query))
		{
			int num = query.IndexOf("<Where>", StringComparison.Ordinal);
			int num2 = query.IndexOf("</Where>", StringComparison.Ordinal);
			if (num >= 0 && num2 >= 0)
			{
				result = checked(query.Substring(num + 7, num2 - num - 7));
			}
		}
		return result;
	}
}
