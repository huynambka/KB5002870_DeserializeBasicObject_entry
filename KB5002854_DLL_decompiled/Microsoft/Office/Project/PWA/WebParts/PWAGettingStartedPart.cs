using System;
using System.ComponentModel;
using System.Globalization;
using System.Net;
using System.Security.Permissions;
using System.Threading;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls.WebParts;
using Microsoft.Office.Project.Server;
using Microsoft.Office.Project.Server.Library;
using Microsoft.Office.Project.Server.Utility;
using Microsoft.SharePoint;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Flighting;
using Microsoft.SharePoint.Flighting.Runtime;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;
using Microsoft.SharePoint.WebControls;
using Microsoft.SharePoint.WebPartPages;

namespace Microsoft.Office.Project.PWA.WebParts;

[AspNetHostingPermission(SecurityAction.InheritanceDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public class PWAGettingStartedPart : PWAPart
{
	private PWATilesViewWebPart _pwaTiles;

	private string _imageLocation;

	private PermissionBitmask _globalPermissions;

	[DefaultValue("1")]
	[Personalizable(PersonalizationScope.Shared)]
	[WebBrowsable(false)]
	public string BaseViewID { get; set; }

	protected override bool MinimizeRibbon => true;

	internal override ClientApi? JsApiType => ClientApi.Home;

	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	protected override void PWA_OnInit(EventArgs e)
	{
		base.PWA_OnInit(e);
		_globalPermissions = PJContext.Current.Security.GetGlobalPermissions();
		_pwaTiles = new PWATilesViewWebPart();
		_pwaTiles.SetViewTitle(PJUtility.GetLocalizedString("WEBPARTS_PWAGETTINGSTARTED_TITLE"));
		_imageLocation = GetClusterImageLocation();
		RibbonScriptManager.ManualInitRibbon(((Control)(object)this).Page, PjContext);
	}

	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	protected override void PWA_CreateChildControls()
	{
		((Control)(object)this).Controls.Clear();
		try
		{
			if (CheckPermissions())
			{
				AddTiles();
				if (_pwaTiles.GetTileCount() > 0)
				{
					((TilesViewWebPart)_pwaTiles).BaseViewID = BaseViewID;
					_pwaTiles.SetWebPartQualifier(((WebPart)this).Qualifier);
					((Control)(object)this).Controls.Add((Control)(object)_pwaTiles);
					((WebPart)(object)this).Hidden = false;
				}
				else
				{
					((WebPart)(object)this).Hidden = true;
				}
			}
			else
			{
				((WebPart)(object)this).Hidden = true;
			}
		}
		catch (WebException)
		{
			if (string.IsNullOrEmpty(PsiUrl))
			{
				((Control)(object)this).Controls.Add(new LiteralControl(PJUtility.GetLocalizedString(string.IsNullOrEmpty(PsiUrl) ? "WEBPARTS_PWAPART_BLANKPSIURL_ERR" : "WEBPARTS_PWAPART_INVALIDPSIURL_ERR", ((Part)(object)this).Title)));
			}
		}
		((Control)(object)this).ChildControlsCreated = true;
	}

	protected override void PWA_OnLoad(EventArgs e)
	{
		PJUtility.RegisterRMBannerStatusBarScripts(((Control)(object)this).Page, PjContext);
		LogUserEngagement("PWAGettingStarted");
		base.PWA_OnLoad(e);
	}

	protected override void PWA_OnPreRender(EventArgs e)
	{
		base.PWA_OnPreRender(e);
		JsApiManager.RegisterJsApiScript(((Control)(object)this).Page, ((Control)(object)this).Context);
		RegisterJSApiScript();
	}

	private bool CheckPermissions()
	{
		return _globalPermissions[PSSecurityGlobalPermission.ManageServerConfiguration];
	}

	private void AddTiles()
	{
		//IL_001b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0021: Expected O, but got Unknown
		//IL_00b0: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b6: Expected O, but got Unknown
		//IL_0149: Unknown result type (might be due to invalid IL or missing references)
		//IL_014f: Expected O, but got Unknown
		//IL_01dd: Unknown result type (might be due to invalid IL or missing references)
		//IL_01e3: Expected O, but got Unknown
		//IL_028d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0294: Expected O, but got Unknown
		//IL_031c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0323: Expected O, but got Unknown
		//IL_03d8: Unknown result type (might be due to invalid IL or missing references)
		//IL_03df: Expected O, but got Unknown
		//IL_04b3: Unknown result type (might be due to invalid IL or missing references)
		//IL_04ba: Expected O, but got Unknown
		//IL_062a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0631: Expected O, but got Unknown
		//IL_0586: Unknown result type (might be due to invalid IL or missing references)
		//IL_058d: Expected O, but got Unknown
		if (_globalPermissions[PSSecurityGlobalPermission.NewProject])
		{
			PWATilesViewWebPart pwaTiles = _pwaTiles;
			TileData val = new TileData();
			val.ID = 1;
			val.Title = PJUtility.GetLocalizedString("WEBPARTS_PWAGETTINGSTARTED_ITEM1_TITLE");
			val.Description = PJUtility.GetLocalizedString("WEBPARTS_PWAGETTINGSTARTED_ITEM1_DESCRIPTION");
			val.BackgroundImageLocation = _imageLocation;
			val.LaunchBehavior = (TileLaunchBehavior)0;
			val.LinkLocation = SPHttpUtility.UrlPathEncode(PjContext.GetPWAPageUrl("Wizards/CreateProject.aspx?src=GettingStarted"), true);
			val.TileOrder = 1;
			val.BackgroundImageClusterLeft = ClusteredImageDimensions.PWAGettingStarted.X[0];
			val.BackgroundImageClusterTop = ClusteredImageDimensions.PWAGettingStarted.Y[0];
			pwaTiles.AddTile(val);
			PWATilesViewWebPart pwaTiles2 = _pwaTiles;
			TileData val2 = new TileData();
			val2.ID = 2;
			val2.Title = PJUtility.GetLocalizedString("WEBPARTS_PWAGETTINGSTARTED_DOCUMENTATION_TITLE");
			val2.Description = PJUtility.GetLocalizedString("WEBPARTS_PWAGETTINGSTARTED_DOCUMENTATION_DESCRIPTION");
			val2.BackgroundImageLocation = _imageLocation;
			val2.LaunchBehavior = (TileLaunchBehavior)2;
			val2.LinkLocation = "https://go.microsoft.com/fwlink/?LinkId=699280";
			val2.TileOrder = 3;
			val2.BackgroundImageClusterLeft = ClusteredImageDimensions.PWAGettingStarted.X[7];
			val2.BackgroundImageClusterTop = ClusteredImageDimensions.PWAGettingStarted.Y[7];
			pwaTiles2.AddTile(val2);
		}
		if (_globalPermissions[PSSecurityGlobalPermission.ManageServerConfiguration])
		{
			PWATilesViewWebPart pwaTiles3 = _pwaTiles;
			TileData val3 = new TileData();
			val3.ID = 3;
			val3.Title = PJUtility.GetLocalizedString("WEBPARTS_PWAGETTINGSTARTED_ITEM2_TITLE");
			val3.Description = PJUtility.GetLocalizedString("WEBPARTS_PWAGETTINGSTARTED_ITEM2_DESCRIPTION");
			val3.BackgroundImageLocation = _imageLocation;
			val3.LinkLocation = SPUrlUtility.CombineUrl(PjContext.PWALayoutPath, "/ReportCenter/ReportCenterHome.aspx?ShowList=Reports");
			val3.LaunchBehavior = (TileLaunchBehavior)0;
			val3.TileOrder = 6;
			val3.BackgroundImageClusterLeft = ClusteredImageDimensions.PWAGettingStarted.X[1];
			val3.BackgroundImageClusterTop = ClusteredImageDimensions.PWAGettingStarted.Y[1];
			pwaTiles3.AddTile(val3);
			PWATilesViewWebPart pwaTiles4 = _pwaTiles;
			TileData val4 = new TileData();
			val4.ID = 4;
			val4.Title = SPUtility.GetLocalizedString("$Resources:core,GS_Item1_Title;", "core", (uint)PJContext.Current.LanguageCulture.LCID);
			val4.Description = SPUtility.GetLocalizedString("$Resources:core,GS_Item1_Description;", "core", (uint)PJContext.Current.LanguageCulture.LCID);
			val4.BackgroundImageLocation = _imageLocation;
			val4.LaunchBehavior = (TileLaunchBehavior)1;
			val4.LinkLocation = PjContext.WSSLayoutPath + "aclinv.aspx?IsDlg=1";
			val4.TileOrder = 7;
			val4.BackgroundImageClusterLeft = ClusteredImageDimensions.PWAGettingStarted.X[2];
			val4.BackgroundImageClusterTop = ClusteredImageDimensions.PWAGettingStarted.Y[2];
			pwaTiles4.AddTile(val4);
			PWATilesViewWebPart pwaTiles5 = _pwaTiles;
			TileData val5 = new TileData();
			val5.ID = 5;
			val5.Title = PJUtility.GetLocalizedString("WEBPARTS_PWAGETTINGSTARTED_ITEM4_TITLE");
			val5.Description = PJUtility.GetLocalizedString("WEBPARTS_PWAGETTINGSTARTED_ITEM4_DESCRIPTION");
			val5.BackgroundImageLocation = _imageLocation;
			val5.LaunchBehavior = (TileLaunchBehavior)2;
			val5.LinkLocation = "https://go.microsoft.com/fwlink/p/?LinkId=245663";
			val5.TileOrder = 8;
			val5.BackgroundImageClusterLeft = ClusteredImageDimensions.PWAGettingStarted.X[3];
			val5.BackgroundImageClusterTop = ClusteredImageDimensions.PWAGettingStarted.Y[3];
			pwaTiles5.AddTile(val5);
			PWATilesViewWebPart pwaTiles6 = _pwaTiles;
			TileData val6 = new TileData();
			val6.ID = 6;
			val6.Title = SPUtility.GetLocalizedString("$Resources:core,GS_Item5_Title;", "core", (uint)PJContext.Current.LanguageCulture.LCID);
			val6.Description = SPUtility.GetLocalizedString("$Resources:core,GS_Item5_Description;", "core", (uint)PJContext.Current.LanguageCulture.LCID);
			val6.BackgroundImageLocation = _imageLocation;
			val6.LaunchBehavior = (TileLaunchBehavior)0;
			val6.LinkLocation = PjContext.WSSLayoutPath + "prjsetng.aspx?Source=~source";
			val6.TileOrder = 9;
			val6.BackgroundImageClusterLeft = ClusteredImageDimensions.PWAGettingStarted.X[4];
			val6.BackgroundImageClusterTop = ClusteredImageDimensions.PWAGettingStarted.Y[4];
			pwaTiles6.AddTile(val6);
			PWATilesViewWebPart pwaTiles7 = _pwaTiles;
			TileData val7 = new TileData();
			val7.ID = 7;
			val7.Title = SPUtility.GetLocalizedString("$Resources:core,GS_Item3_Title;", "core", (uint)PJContext.Current.LanguageCulture.LCID);
			val7.Description = SPUtility.GetLocalizedString("$Resources:core,GS_Item3_Description;", "core", (uint)PJContext.Current.LanguageCulture.LCID);
			val7.BackgroundImageLocation = _imageLocation;
			val7.LaunchBehavior = (TileLaunchBehavior)0;
			val7.LinkLocation = PjContext.WSSLayoutPath + "addanapp.aspx?Source=~source";
			val7.TileOrder = 10;
			val7.BackgroundImageClusterLeft = ClusteredImageDimensions.PWAGettingStarted.X[5];
			val7.BackgroundImageClusterTop = ClusteredImageDimensions.PWAGettingStarted.Y[5];
			pwaTiles7.AddTile(val7);
		}
		if (_globalPermissions[PSSecurityGlobalPermission.NewProject] && GraphApiUtility.DoesUserHaveProjectClientSubscription())
		{
			PWATilesViewWebPart pwaTiles8 = _pwaTiles;
			TileData val8 = new TileData();
			val8.ID = 8;
			val8.Title = PJUtility.GetLocalizedString("WEBPARTS_PWAGETTINGSTARTED_DOWNLOAD_PROJ_TITLE");
			val8.Description = PJUtility.GetLocalizedString("WEBPARTS_PWAGETTINGSTARTED_DOWNLOAD_PROJ_DESCRIPTION");
			val8.BackgroundImageLocation = _imageLocation;
			val8.LaunchBehavior = (TileLaunchBehavior)0;
			val8.LinkLocation = SPHttpUtility.UrlPathEncode(PjContext.GetPWAPageUrl("GettingStarted/InstallAndConnect.aspx?Source=GettingStarted"), true);
			val8.TileOrder = 4;
			val8.BackgroundImageClusterLeft = ClusteredImageDimensions.PWAGettingStarted.X[6];
			val8.BackgroundImageClusterTop = ClusteredImageDimensions.PWAGettingStarted.Y[6];
			pwaTiles8.AddTile(val8);
		}
		if (_globalPermissions[PSSecurityGlobalPermission.AccessProjectDataService] && VariantConfiguration.IsExpFeatureToggleEnabled(SPContext.Current, ExpFeatureId.ProjectServer_PowerBIIntegration) && SPFarm.IsSPO)
		{
			PWATilesViewWebPart pwaTiles9 = _pwaTiles;
			TileData val9 = new TileData();
			val9.ID = 9;
			val9.Title = PJUtility.GetLocalizedString("WEBPARTS_PWAGETTINGSTARTED_PBIPRODUCT_TITLE");
			val9.Description = PJUtility.GetLocalizedString("WEBPARTS_PWAGETTINGSTARTED_PBIPRODUCT_DESCRIPTION");
			val9.BackgroundImageLocation = _imageLocation;
			val9.LaunchBehavior = (TileLaunchBehavior)2;
			val9.LinkLocation = "https://go.microsoft.com/fwlink/?LinkId=708250";
			val9.TileOrder = 5;
			val9.BackgroundImageClusterLeft = ClusteredImageDimensions.PWAGettingStarted.X[8];
			val9.BackgroundImageClusterTop = ClusteredImageDimensions.PWAGettingStarted.Y[8];
			pwaTiles9.AddTile(val9);
		}
		if (VariantConfiguration.IsExpFeatureToggleEnabled(SPContext.Current, ExpFeatureId.ProjectServer_NewProjectOnlineExperience))
		{
			PWATilesViewWebPart pwaTiles10 = _pwaTiles;
			TileData val10 = new TileData();
			val10.ID = 10;
			val10.Title = PJUtility.GetLocalizedString("WEBPARTS_PWAGETTINGSTARTED_NEWPROJECTONLINE");
			val10.BackgroundImageLocation = _imageLocation;
			val10.LaunchBehavior = (TileLaunchBehavior)0;
			val10.LinkLocation = SPUrlUtility.CombineUrl(PjContext.PWAWebSitePath, "/pjo.aspx");
			val10.TileOrder = 2;
			val10.BackgroundImageClusterLeft = ClusteredImageDimensions.PWAGettingStarted.X[9];
			val10.BackgroundImageClusterTop = ClusteredImageDimensions.PWAGettingStarted.Y[9];
			pwaTiles10.AddTile(val10);
		}
	}

	private string GetClusterImageLocation()
	{
		return string.Format(CultureInfo.InvariantCulture, "/{0}/{1}/images/pwagettingstarted.png", new object[2]
		{
			SPUtility.ContextLayoutsFolder,
			Thread.CurrentThread.CurrentUICulture.LCID
		});
	}

	private void RegisterJSApiScript()
	{
		string text = string.Format(CultureInfo.InvariantCulture, "\r\nType.registerNamespace('PJ');\r\n\r\nPJ.HomePage = function ()\r\n{{\r\n    this.Init = function ()\r\n    {{\r\n        PJ.Home.WrapImplementationInApiAndMarkInitComplete(this);\r\n    }}\r\n\r\n    this.LaunchNewQuickProject = function ()\r\n    {{\r\n        SP.SOD.executeFunc('inc/pwa/library/shell.js', 'PJ', function()\r\n            {{\r\n                var options = {{}};\r\n                PJShowWSSModalDialog(PJ_CombineUrl(unescape('{0}'),'{1}','PWA/Project/NewProjectDialog.aspx'), options);\r\n            }});\r\n    }}\r\n}}\r\n\r\nExecuteOrDelayUntilScriptLoaded(function()\r\n{{\r\n    var homePage = new PJ.HomePage();\r\n    homePage.Init();\r\n}}, '{2}');\r\n", new object[3]
		{
			PJUtility.PJEscape(PsiUrl),
			PJUtility.WssLayoutsFolder,
			PJUtility.PWALibraryPath("SharedApi.generated.js")
		});
		SPPageContentManager.RegisterClientScriptBlock(((Control)(object)this).Page, ((Control)(object)this).Page.GetType(), "PWAGettingStartedJSAPI", text);
	}
}
