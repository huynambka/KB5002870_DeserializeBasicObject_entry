using System.Globalization;
using System.Security.Permissions;
using System.Web;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.WebControls;

[AspNetHostingPermission(SecurityAction.InheritanceDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public class AllContentsViewSelectorMenu : ToolBarMenuButton
{
	public override string Text
	{
		get
		{
			SPBaseType sPBaseType = SPBaseType.UnspecifiedBaseType;
			SPListTemplateType sPListTemplateType = SPListTemplateType.InvalidType;
			if (SPRequestParameterUtility.HasParameter(Context.Request, "BaseType") && int.TryParse(SPRequestParameterUtility.GetValue<string>(Context.Request, "BaseType"), NumberStyles.Integer, CultureInfo.InvariantCulture.NumberFormat, out var result))
			{
				sPBaseType = (SPBaseType)result;
			}
			if (SPRequestParameterUtility.HasParameter(Context.Request, "ListTemplate") && int.TryParse(SPRequestParameterUtility.GetValue<string>(Context.Request, "ListTemplate"), NumberStyles.Integer, CultureInfo.InvariantCulture.NumberFormat, out var result2))
			{
				sPListTemplateType = (SPListTemplateType)result2;
			}
			if (sPListTemplateType == SPListTemplateType.PictureLibrary && Web.UIVersion < 15)
			{
				return (string)HttpContext.GetGlobalResourceObject("wss", "viewlsts_L_szImgLib_Text", CultureInfo.CurrentUICulture);
			}
			if (sPBaseType == SPBaseType.DocumentLibrary)
			{
				return (string)HttpContext.GetGlobalResourceObject("wss", "viewlsts_L_szDocLib_Text", CultureInfo.CurrentUICulture);
			}
			if (sPListTemplateType != SPListTemplateType.DiscussionBoard)
			{
				switch (sPBaseType)
				{
				case SPBaseType.DiscussionBoard:
					break;
				case SPBaseType.GenericList:
					return (string)HttpContext.GetGlobalResourceObject("wss", "viewlsts_L_szLists_Text", CultureInfo.CurrentUICulture);
				case SPBaseType.Survey:
					return (string)HttpContext.GetGlobalResourceObject("wss", "viewlsts_L_szSurvey_Text", CultureInfo.CurrentUICulture);
				default:
					if (SPRequestParameterUtility.HasParameter(Context.Request, "ShowSites"))
					{
						return (string)HttpContext.GetGlobalResourceObject("wss", "viewlsts_sitesandworkspaces_title", CultureInfo.CurrentUICulture);
					}
					return GetVersionedGlobalObject("wss", "viewlsts_pagetitle_doclist");
				}
			}
			return (string)HttpContext.GetGlobalResourceObject("wss", "viewlsts_L_szDisc_Text", CultureInfo.CurrentUICulture);
		}
	}

	private static string GetVersionedGlobalObject(string resourceFileName, string resourceName)
	{
		if (SPUtility.IsCompatibilityLevel15Up)
		{
			resourceName += "_15";
		}
		return (string)HttpContext.GetGlobalResourceObject(resourceFileName, resourceName, CultureInfo.CurrentUICulture);
	}

	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	protected override void CreateChildControls()
	{
		if (string.IsNullOrEmpty(base.AccessKey))
		{
			base.AccessKey = SPResource.GetString("ViewSelectorMenuOpenAK");
		}
		base.CreateChildControls();
		base.MenuControl.HoverCellActiveCssClass = "ms-viewselectorhover";
		base.MenuControl.HoverCellInActiveCssClass = "ms-viewselector";
	}

	protected override void AddMenuItems()
	{
		AddViewMenuItem(GetVersionedGlobalObject("wss", "viewlsts_pagetitle_doclist"), "", 100);
		AddViewMenuItem((string)HttpContext.GetGlobalResourceObject("wss", "viewlsts_L_szDocLib_Text", CultureInfo.CurrentUICulture), "BaseType=1", 200);
		AddViewMenuItem((string)HttpContext.GetGlobalResourceObject("wss", "viewlsts_L_szLists_Text", CultureInfo.CurrentUICulture), "BaseType=0", 300);
		AddViewMenuItem((string)HttpContext.GetGlobalResourceObject("wss", "viewlsts_L_szImgLib_Text", CultureInfo.CurrentUICulture), "BaseType=1&ListTemplate=109", 400);
		AddViewMenuItem((string)HttpContext.GetGlobalResourceObject("wss", "viewlsts_L_szDisc_Text", CultureInfo.CurrentUICulture), "BaseType=0&ListTemplate=108", 500);
		AddViewMenuItem((string)HttpContext.GetGlobalResourceObject("wss", "viewlsts_L_szSurvey_Text", CultureInfo.CurrentUICulture), "BaseType=4", 600);
		AddViewMenuItem((string)HttpContext.GetGlobalResourceObject("wss", "viewlsts_sitesandworkspaces_title", CultureInfo.CurrentUICulture), "ShowSites=1", 700);
	}

	private void AddViewMenuItem(string text, string urlParameters, int sequence)
	{
		MenuItemTemplate menuItemTemplate = new MenuItemTemplate();
		menuItemTemplate.MenuGroupId = 100;
		menuItemTemplate.Sequence = sequence;
		menuItemTemplate.Text = text;
		menuItemTemplate.ClientOnClickNavigateUrl = "?" + urlParameters;
		menuItemTemplate.UseShortId = true;
		base.MenuTemplateControl.Controls.Add(menuItemTemplate);
	}
}
