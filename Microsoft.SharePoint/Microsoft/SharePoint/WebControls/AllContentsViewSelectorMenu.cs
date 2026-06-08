using System;
using System.Globalization;
using System.Security.Permissions;
using System.Web;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.WebControls
{
	// Token: 0x02002373 RID: 9075
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
	[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
	[AspNetHostingPermission(SecurityAction.InheritanceDemand, Level = AspNetHostingPermissionLevel.Minimal)]
	public class AllContentsViewSelectorMenu : ToolBarMenuButton
	{
		// Token: 0x170069EE RID: 27118
		// (get) Token: 0x06016322 RID: 90914 RVA: 0x00881E0C File Offset: 0x0088000C
		public override string Text
		{
			get
			{
				SPBaseType spbaseType = SPBaseType.UnspecifiedBaseType;
				SPListTemplateType splistTemplateType = SPListTemplateType.InvalidType;
				int num;
				if (SPRequestParameterUtility.HasParameter(this.Context.Request, "BaseType") && int.TryParse(SPRequestParameterUtility.GetValue<string>(this.Context.Request, "BaseType"), NumberStyles.Integer, CultureInfo.InvariantCulture.NumberFormat, out num))
				{
					spbaseType = (SPBaseType)num;
				}
				int num2;
				if (SPRequestParameterUtility.HasParameter(this.Context.Request, "ListTemplate") && int.TryParse(SPRequestParameterUtility.GetValue<string>(this.Context.Request, "ListTemplate"), NumberStyles.Integer, CultureInfo.InvariantCulture.NumberFormat, out num2))
				{
					splistTemplateType = (SPListTemplateType)num2;
				}
				if (splistTemplateType == SPListTemplateType.PictureLibrary && this.Web.UIVersion < 15)
				{
					return (string)HttpContext.GetGlobalResourceObject("wss", "viewlsts_L_szImgLib_Text", CultureInfo.CurrentUICulture);
				}
				if (spbaseType == SPBaseType.DocumentLibrary)
				{
					return (string)HttpContext.GetGlobalResourceObject("wss", "viewlsts_L_szDocLib_Text", CultureInfo.CurrentUICulture);
				}
				if (splistTemplateType == SPListTemplateType.DiscussionBoard || spbaseType == SPBaseType.DiscussionBoard)
				{
					return (string)HttpContext.GetGlobalResourceObject("wss", "viewlsts_L_szDisc_Text", CultureInfo.CurrentUICulture);
				}
				if (spbaseType == SPBaseType.GenericList)
				{
					return (string)HttpContext.GetGlobalResourceObject("wss", "viewlsts_L_szLists_Text", CultureInfo.CurrentUICulture);
				}
				if (spbaseType == SPBaseType.Survey)
				{
					return (string)HttpContext.GetGlobalResourceObject("wss", "viewlsts_L_szSurvey_Text", CultureInfo.CurrentUICulture);
				}
				if (SPRequestParameterUtility.HasParameter(this.Context.Request, "ShowSites"))
				{
					return (string)HttpContext.GetGlobalResourceObject("wss", "viewlsts_sitesandworkspaces_title", CultureInfo.CurrentUICulture);
				}
				return AllContentsViewSelectorMenu.GetVersionedGlobalObject("wss", "viewlsts_pagetitle_doclist");
			}
		}

		// Token: 0x06016323 RID: 90915 RVA: 0x00881F8B File Offset: 0x0088018B
		private static string GetVersionedGlobalObject(string resourceFileName, string resourceName)
		{
			if (SPUtility.IsCompatibilityLevel15Up)
			{
				resourceName += "_15";
			}
			return (string)HttpContext.GetGlobalResourceObject(resourceFileName, resourceName, CultureInfo.CurrentUICulture);
		}

		// Token: 0x06016324 RID: 90916 RVA: 0x00881FB4 File Offset: 0x008801B4
		[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
		protected override void CreateChildControls()
		{
			if (string.IsNullOrEmpty(base.AccessKey))
			{
				base.AccessKey = SPResource.GetString("ViewSelectorMenuOpenAK", new object[0]);
			}
			base.CreateChildControls();
			base.MenuControl.HoverCellActiveCssClass = "ms-viewselectorhover";
			base.MenuControl.HoverCellInActiveCssClass = "ms-viewselector";
		}

		// Token: 0x06016325 RID: 90917 RVA: 0x0088200C File Offset: 0x0088020C
		protected override void AddMenuItems()
		{
			this.AddViewMenuItem(AllContentsViewSelectorMenu.GetVersionedGlobalObject("wss", "viewlsts_pagetitle_doclist"), "", 100);
			this.AddViewMenuItem((string)HttpContext.GetGlobalResourceObject("wss", "viewlsts_L_szDocLib_Text", CultureInfo.CurrentUICulture), "BaseType=1", 200);
			this.AddViewMenuItem((string)HttpContext.GetGlobalResourceObject("wss", "viewlsts_L_szLists_Text", CultureInfo.CurrentUICulture), "BaseType=0", 300);
			this.AddViewMenuItem((string)HttpContext.GetGlobalResourceObject("wss", "viewlsts_L_szImgLib_Text", CultureInfo.CurrentUICulture), "BaseType=1&ListTemplate=109", 400);
			this.AddViewMenuItem((string)HttpContext.GetGlobalResourceObject("wss", "viewlsts_L_szDisc_Text", CultureInfo.CurrentUICulture), "BaseType=0&ListTemplate=108", 500);
			this.AddViewMenuItem((string)HttpContext.GetGlobalResourceObject("wss", "viewlsts_L_szSurvey_Text", CultureInfo.CurrentUICulture), "BaseType=4", 600);
			this.AddViewMenuItem((string)HttpContext.GetGlobalResourceObject("wss", "viewlsts_sitesandworkspaces_title", CultureInfo.CurrentUICulture), "ShowSites=1", 700);
		}

		// Token: 0x06016326 RID: 90918 RVA: 0x0088212C File Offset: 0x0088032C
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
}
