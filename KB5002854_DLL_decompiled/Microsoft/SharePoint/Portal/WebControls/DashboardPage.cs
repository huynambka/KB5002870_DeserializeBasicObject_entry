using System;
using System.Globalization;
using System.IO;
using System.Security.Permissions;
using System.Web.UI;
using System.Web.UI.HtmlControls;
using System.Web.UI.WebControls.WebParts;
using Microsoft.Office.Server.Diagnostics;
using Microsoft.Office.Server.Utilities;
using Microsoft.SharePoint.Navigation;
using Microsoft.SharePoint.Portal.Topology;
using Microsoft.SharePoint.Publishing;
using Microsoft.SharePoint.Publishing.Navigation;
using Microsoft.SharePoint.WebPartPages;

namespace Microsoft.SharePoint.Portal.WebControls;

[PermissionSet(SecurityAction.Demand, Name = "FullTrust")]
[PermissionSet(SecurityAction.InheritanceDemand, Name = "FullTrust")]
public class DashboardPage : WebPartPage
{
	public enum DashboardLayout
	{
		ThreeColumnHorizontal,
		OneColumnVertical,
		TwoColumnVertical
	}

	public enum KpiListCreation
	{
		CreateNew,
		SelectExistingLater,
		DoNotCreate
	}

	protected HtmlContainerControl filterZoneLeftNavDiv;

	internal static readonly SPContentTypeId DashboardContentTypeId = new SPContentTypeId("0x010100A2E3C117A0C5482fAEE3D57C48CB042F");

	protected override void OnLoad(EventArgs e)
	{
		//IL_0067: Unknown result type (might be due to invalid IL or missing references)
		//IL_006d: Expected O, but got Unknown
		//IL_00ca: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d1: Expected O, but got Unknown
		((Control)this).OnLoad(e);
		WebPartManager currentWebPartManager = WebPartManager.GetCurrentWebPartManager((Page)(object)this);
		SPWebPartManager val = (SPWebPartManager)(object)((currentWebPartManager is SPWebPartManager) ? currentWebPartManager : null);
		WebPartZoneBase webPartZoneBase = ((WebPartManager)(object)val).Zones["FilterZone"];
		WebPartZone val2 = (WebPartZone)(object)((webPartZoneBase is WebPartZone) ? webPartZoneBase : null);
		if (val2 == null || filterZoneLeftNavDiv == null)
		{
			return;
		}
		bool flag = true;
		if (!PageUtility.IsPageCurrentlyInSomeEditMode((Page)(object)this))
		{
			flag = false;
			if (((WebPartZoneBase)(object)val2).WebParts != null)
			{
				foreach (WebPart webPart in ((WebPartZoneBase)(object)val2).WebParts)
				{
					WebPart val3 = webPart;
					if (!(val3 is ApplyFiltersWebPart) && !(val3 is ContextFilterWebPart) && !(val3 is IApplyAbleFilter))
					{
						flag = true;
						break;
					}
				}
			}
			if (!flag && ((WebPartManager)(object)val).WebParts != null)
			{
				foreach (WebPart webPart2 in ((WebPartManager)(object)val).WebParts)
				{
					WebPart val4 = webPart2;
					if (val4 is IApplyAbleFilter { FilterConfigured: not false })
					{
						flag = true;
						break;
					}
				}
			}
		}
		filterZoneLeftNavDiv.Visible = flag;
	}

	internal unsafe static SPFile CreateDashboard(DashboardLayout layout, string fileName, string folderUrl, int? navNodeId, string title, string description, SPList reportDocLib, KpiListCreation kpiListCreation, out string newKpiListUrl)
	{
		//IL_01ce: Unknown result type (might be due to invalid IL or missing references)
		//IL_01d4: Invalid comparison between Unknown and I4
		//IL_0064: Unknown result type (might be due to invalid IL or missing references)
		//IL_0069: Unknown result type (might be due to invalid IL or missing references)
		//IL_006e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0077: Unknown result type (might be due to invalid IL or missing references)
		newKpiListUrl = null;
		SPWeb parentWeb = reportDocLib.ParentWeb;
		string dashboardTemplatePath = GetDashboardTemplatePath(layout);
		byte[] array = null;
		using (FileStream fileStream = new FileStream(dashboardTemplatePath, FileMode.Open, FileAccess.Read))
		{
			BinaryReader binaryReader = new BinaryReader(fileStream);
			array = binaryReader.ReadBytes(checked((int)fileStream.Length));
		}
		SPFolder val = ((!string.IsNullOrEmpty(folderUrl)) ? parentWeb.GetFolder(folderUrl) : reportDocLib.RootFolder);
		SPContentTypeId val2 = reportDocLib.ContentTypes.BestMatch(DashboardContentTypeId);
		string name = reportDocLib.ContentTypes[val2].Name;
		string text = ((object)(*(SPContentTypeId*)(&val2))/*cast due to .constrained prefix*/).ToString();
		SPFile val3 = val.Files.Add(fileName + ".aspx", array);
		((SPItem)val3.Item)["ContentType"] = name;
		((SPItem)val3.Item)["ContentTypeId"] = text;
		val3.Item[new Guid("2A16B911-B094-46e6-A7CD-227EEA3EFFDB")] = description;
		if (string.IsNullOrEmpty(title))
		{
			int num = fileName.LastIndexOf('.');
			title = ((num <= 0) ? fileName : fileName.Substring(0, num));
		}
		val3.Item[new Guid("FA564E0F-0C70-4AB9-B863-0177E6DDD247")] = title;
		((SPItem)val3.Item).Update();
		try
		{
			if (navNodeId.HasValue)
			{
				SPNavigationNode navNodeById = GetNavNodeById(parentWeb.Navigation.QuickLaunch, navNodeId.Value);
				string text2 = (string.IsNullOrEmpty(title) ? val3.Name : title);
				SPNavigationSiteMapNode.CreateSPNavigationNode(text2, val3.Url, (NodeTypes)256, navNodeById.Children);
			}
		}
		catch (Exception ex)
		{
			ULS.SendExceptionTag(947352372u, ULSCat.msoulscat_SPS_BusinessData, ex, string.Format(CultureInfo.InvariantCulture, "Failed to add the newly-created dashboard {0} to the QuickLaunch.", new object[1] { val3.Name }));
		}
		if ((int)val3.CheckOutType == 2)
		{
			val3.CheckOut();
		}
		if (kpiListCreation == KpiListCreation.CreateNew && ((SPSecurableObject)parentWeb).DoesUserHavePermissions((SPBasePermissions)2048))
		{
			try
			{
				string uniqueKpiListName = GetUniqueKpiListName(parentWeb, fileName);
				Guid guid = parentWeb.Lists.Add(uniqueKpiListName, string.Format(parentWeb.Locale, StringResourceManager.GetStringWithCultureInfo((LocStringId)2426, parentWeb.Locale), new object[1] { fileName }), (string)null, "065C78BE-5231-477e-A972-14177CC5B3C7", 432, (string)null);
				newKpiListUrl = parentWeb.Lists[guid].DefaultViewUrl;
			}
			catch (Exception ex2)
			{
				ULS.SendExceptionTag(947352373u, ULSCat.msoulscat_SPS_BusinessData, ex2, "Error adding KPI list and binding it to the webpart.  KPI List {0}", fileName);
				throw;
			}
		}
		return val3;
	}

	private static SPNavigationNode GetNavNodeById(SPNavigationNodeCollection nodeCollection, int id)
	{
		//IL_0011: Unknown result type (might be due to invalid IL or missing references)
		//IL_0017: Expected O, but got Unknown
		SPNavigationNode result = null;
		foreach (SPNavigationNode item in (SPBaseCollection)nodeCollection)
		{
			SPNavigationNode val = item;
			if (val.Id == id)
			{
				result = val;
				break;
			}
		}
		return result;
	}

	private static string GetUniqueKpiListName(SPWeb web, string dashboardName)
	{
		string text = string.Format(web.Locale, StringResourceManager.GetStringWithCultureInfo((LocStringId)5949, web.Locale), new object[1] { dashboardName });
		string text2 = text;
		string stringWithCultureInfo = StringResourceManager.GetStringWithCultureInfo((LocStringId)2428, web.Locale);
		int num = 1;
		while (ListExists(web, text2))
		{
			text2 = string.Format(web.Locale, stringWithCultureInfo, new object[2] { text, num });
			num = checked(num + 1);
		}
		return text2;
	}

	private static bool ListExists(SPWeb web, string listName)
	{
		bool result = false;
		try
		{
			_ = web.Lists[listName];
			result = true;
		}
		catch (ArgumentException)
		{
		}
		return result;
	}

	private static string GetDashboardTemplatePath(DashboardLayout layout)
	{
		string text = TopologyManager.TemplatePath + "Features\\BizAppsCTypes\\";
		return layout switch
		{
			DashboardLayout.OneColumnVertical => text + "DashboardTemplate1CV.aspx", 
			DashboardLayout.TwoColumnVertical => text + "DashboardTemplate2CV.aspx", 
			_ => text + "DashboardTemplateH.aspx", 
		};
	}

	public static string GetRelatedLinksZone(DashboardLayout layout)
	{
		string empty = string.Empty;
		return layout switch
		{
			DashboardLayout.ThreeColumnHorizontal => "MiddleMiddleZone", 
			DashboardLayout.OneColumnVertical => string.Empty, 
			_ => "MiddleRightZone", 
		};
	}

	public static string GetEwr1Zone(DashboardLayout layout)
	{
		string empty = string.Empty;
		return layout switch
		{
			DashboardLayout.ThreeColumnHorizontal => "BottomLeftZone", 
			DashboardLayout.OneColumnVertical => "BottomZone", 
			_ => "BottomLeftZone", 
		};
	}

	public static string GetEwr2Zone(DashboardLayout layout)
	{
		string empty = string.Empty;
		return layout switch
		{
			DashboardLayout.ThreeColumnHorizontal => "BottomMiddleZone", 
			DashboardLayout.OneColumnVertical => string.Empty, 
			_ => "BottomRightZone", 
		};
	}

	public static string GetKpiZone(DashboardLayout layout)
	{
		string empty = string.Empty;
		return layout switch
		{
			DashboardLayout.ThreeColumnHorizontal => "MiddleLeftZone", 
			DashboardLayout.OneColumnVertical => "BottomZone", 
			_ => "MiddleLeftZone", 
		};
	}
}
