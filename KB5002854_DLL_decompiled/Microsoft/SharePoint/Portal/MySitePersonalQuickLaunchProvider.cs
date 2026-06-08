using System;
using System.Security.Permissions;
using System.Web;
using System.Web.UI;
using Microsoft.Office.Server.UserProfiles;
using Microsoft.SharePoint.Navigation;
using Microsoft.SharePoint.Portal.WebControls;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.WebControls;

namespace Microsoft.SharePoint.Portal;

[AspNetHostingPermission(SecurityAction.InheritanceDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public class MySitePersonalQuickLaunchProvider : SPNavigationProvider
{
	private const string OWNERPROFILE = "MySiteHostQuickLaunchProvider_OwnerProfile";

	private const string PERSONALWEB = "MySitePersonalQuickLaunchProvider_Web";

	private const string CURRENTNODE = "MySitePersonalQuickLaunchProvider_CurrentNode";

	private const string PERSONALWEBINITIALIZED = "MySitePersonalQuickLaunchProvider_Initialized";

	private static UserProfile OwnerProfile
	{
		get
		{
			return GetContext<UserProfile>("MySiteHostQuickLaunchProvider_OwnerProfile");
		}
		set
		{
			if (HttpContext.Current != null)
			{
				HttpContext.Current.Items["MySiteHostQuickLaunchProvider_OwnerProfile"] = value;
			}
		}
	}

	private static SPWeb PersonalWeb
	{
		get
		{
			if (HttpContext.Current.Handler is IPersonalPage personalPage)
			{
				return personalPage.PersonalWeb;
			}
			return GetContext<SPWeb>("MySitePersonalQuickLaunchProvider_Web");
		}
		set
		{
			if (HttpContext.Current != null)
			{
				HttpContext.Current.Items["MySitePersonalQuickLaunchProvider_Web"] = value;
			}
		}
	}

	protected override SPWeb Web
	{
		[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
		get
		{
			Initialize();
			return PersonalWeb;
		}
	}

	private static SiteMapNode SelectedNode
	{
		get
		{
			return GetContext<SiteMapNode>("MySitePersonalQuickLaunchProvider_CurrentNode");
		}
		set
		{
			if (HttpContext.Current != null)
			{
				HttpContext.Current.Items["MySitePersonalQuickLaunchProvider_CurrentNode"] = value;
			}
		}
	}

	public override SiteMapNode CurrentNode
	{
		[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
		get
		{
			if (MyTasksDashboardNavigationUtilities.IsOnTasksPage(((SPNavigationProvider)this).Web) && SelectedNode == null)
			{
				SiteMapNode tasksNode = MyTasksDashboardNavigationUtilities.GetTasksNode(((SPNavigationProvider)this).Web, ((SiteMapProvider)(object)this).RootNode);
				if (tasksNode != null)
				{
					SelectedNode = tasksNode;
				}
			}
			if (SelectedNode == null)
			{
				return ((SPNavigationProvider)this).CurrentNode;
			}
			return SelectedNode;
		}
	}

	private static T GetContext<T>(string key)
	{
		if (HttpContext.Current == null)
		{
			return default(T);
		}
		object obj = HttpContext.Current.Items[key];
		if (obj != null)
		{
			return (T)obj;
		}
		return default(T);
	}

	private static void Initialize()
	{
		object obj = HttpContext.Current.Items["MySitePersonalQuickLaunchProvider_Initialized"];
		if (obj != null)
		{
			return;
		}
		PersonalWeb = null;
		SelectedNode = null;
		OwnerProfile = IdentityControl.GetOwnerProfile(HttpContext.Current.Handler as Page, SPControl.GetContextWeb(HttpContext.Current));
		if (OwnerProfile != null && OwnerProfile.IsSelf)
		{
			IPersonalPage personalPage = HttpContext.Current.Handler as IPersonalPage;
			if (personalPage == null)
			{
				SPSite personalSite = OwnerProfile.PersonalSite;
				if (personalSite != null)
				{
					PersonalWeb = personalSite.OpenWeb();
				}
			}
			EnsureStartupScript();
		}
		HttpContext.Current.Items["MySitePersonalQuickLaunchProvider_Initialized"] = true;
	}

	private static void EnsureStartupScript()
	{
		if (PersonalWeb != null)
		{
			string text = "\r\n                    var menuDiv = document.getElementById('js-mysite-userquicklaunch');\r\n                    if (menuDiv != null)\r\n                      menuDiv.style.display = 'block';\r\n                    ";
			Page page = HttpContext.Current.Handler as Page;
			SPPageContentManager.RegisterStartupScript(page, typeof(MySitePersonalQuickLaunchProvider), "ShowUserQLMenu", text);
		}
	}

	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	public override SiteMapNodeCollection GetChildNodes(SiteMapNode parent)
	{
		if (parent == null)
		{
			return null;
		}
		SiteMapNodeCollection siteMapNodeCollection = null;
		if (OwnerProfile != null)
		{
			siteMapNodeCollection = ((SPNavigationProvider)this).GetChildNodes(parent);
			SiteMapNode siteMapNode = null;
			foreach (SiteMapNode item in siteMapNodeCollection)
			{
				if (!string.IsNullOrEmpty(item.Url) && item.Url.EndsWith("AllTasks.aspx", StringComparison.OrdinalIgnoreCase))
				{
					siteMapNode = item;
					break;
				}
			}
			if (siteMapNode != null)
			{
				siteMapNodeCollection.Remove(siteMapNode);
			}
		}
		return siteMapNodeCollection;
	}

	internal void PopulateChildNodes(SiteMapNode parent, SiteMapNodeCollection children)
	{
		foreach (SiteMapNode childNode in ((SPNavigationProvider)this).GetChildNodes(parent))
		{
			children.Add(childNode);
			PopulateChildNodes(childNode, children);
		}
	}

	protected override void SaveUpdatedMenuState(EditableAspMenuState newState)
	{
		bool flag = false;
		bool flag2 = false;
		if (SPContext.Current != null && SPContext.Current.Web != null && SPContext.Current.Web.ID != PersonalWeb.ID)
		{
			flag = true;
		}
		try
		{
			if (flag)
			{
				flag2 = PersonalWeb.AllowUnsafeUpdates;
				PersonalWeb.AllowUnsafeUpdates = true;
			}
			((SPNavigationProvider)this).SaveUpdatedMenuState(newState);
		}
		finally
		{
			if (flag && PersonalWeb.AllowUnsafeUpdates != flag2)
			{
				PersonalWeb.AllowUnsafeUpdates = flag2;
			}
		}
	}
}
