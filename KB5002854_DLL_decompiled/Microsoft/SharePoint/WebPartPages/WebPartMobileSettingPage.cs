using System;
using System.Collections;
using System.Collections.Generic;
using System.Globalization;
using System.Security.Permissions;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls.WebParts;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;
using Microsoft.SharePoint.WebControls;

namespace Microsoft.SharePoint.WebPartPages;

[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[PermissionSet(SecurityAction.InheritanceDemand, Name = "FullTrust")]
[PermissionSet(SecurityAction.LinkDemand, Name = "FullTrust")]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public class WebPartMobileSettingPage : LayoutsPageBase
{
	private SPLimitedWebPartManager m_targetWebPartManager;

	protected override SPBasePermissions RightsRequired
	{
		get
		{
			//IL_000b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0010: Unknown result type (might be due to invalid IL or missing references)
			//IL_0011: Unknown result type (might be due to invalid IL or missing references)
			PageView val = SPWeb.PageViewFromUri(SPAlternateUrl.ContextUri, ((Control)(object)this).Context);
			if ((int)val == 0)
			{
				SPWeb web = TargetWebPartManager.Web;
				if (!SPMobileUtility.IsWikiDocument(TargetWebPartPageUrl, web))
				{
					return (SPBasePermissions)262144;
				}
				return (SPBasePermissions)0;
			}
			return (SPBasePermissions)536870912;
		}
	}

	protected IList<WebPart> WebParts
	{
		get
		{
			SPWebPartManager webPartManager = TargetWebPartManager.WebPartManager;
			return WebPartMobileUtility.GetWebPartsInMobilePage(webPartManager, true);
		}
	}

	protected SPLimitedWebPartManager TargetWebPartManager
	{
		get
		{
			if (m_targetWebPartManager == null)
			{
				SPWeb contextWeb = WebPartMobileUtility.GetContextWeb();
				if (contextWeb != null)
				{
					PersonalizationScope pageScope = SPMobileUtility.GetPageScope(((Control)(object)this).Context);
					m_targetWebPartManager = contextWeb.GetLimitedWebPartManager(TargetWebPartPageUrl, pageScope);
				}
			}
			return m_targetWebPartManager;
		}
	}

	protected string TargetWebPartPageUrl => WebPartMobileUtility.GetTargetWebPartPageUrlForEditMobilePage();

	protected string RedirectUrl
	{
		get
		{
			string sourceQueryString = SPMobileUtility.GetSourceQueryString();
			if (!string.IsNullOrEmpty(sourceQueryString))
			{
				sourceQueryString = SPHttpUtility.UrlPathDecode(sourceQueryString, true);
				sourceQueryString = SPHttpUtility.UrlPathEncode(sourceQueryString, true, true);
				if (SPUtility.RedirectValidate(sourceQueryString, ((Control)(object)this).Context))
				{
					return SPHttpUtility.HtmlUrlAttributeEncode(sourceQueryString);
				}
			}
			string targetWebPartPageUrl = TargetWebPartPageUrl;
			if (SPUtility.RedirectValidate(targetWebPartPageUrl, ((Control)(object)this).Context))
			{
				return SPHttpUtility.HtmlUrlAttributeEncode(targetWebPartPageUrl);
			}
			return string.Empty;
		}
	}

	protected string TargetWebPartPageTitle
	{
		get
		{
			//IL_0046: Unknown result type (might be due to invalid IL or missing references)
			if (TargetWebPartManager == null || TargetWebPartManager.Web == null)
			{
				return string.Empty;
			}
			foreach (WebPart item in (ReadOnlyCollectionBase)(object)TargetWebPartManager.WebParts)
			{
				if (item != null && item is TitleBarWebPart)
				{
					return ((TitleBarWebPart)item).HeaderTitle;
				}
			}
			return TargetWebPartManager.Web.Title;
		}
	}

	internal PersonalizationScope Scope => PersonalizationScope.Shared;

	protected WebPartMobileSettingPage()
	{
		((LayoutsPageBase)this).RightsCheckMode = (RightsCheckModes)1;
	}

	protected string GetDisplayTitle(WebPart webPart)
	{
		return TargetWebPartManager.GetDisplayTitleInMobilePage(webPart, true);
	}

	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	protected override void OnInit(EventArgs e)
	{
		if (TargetWebPartManager != null && TargetWebPartManager.WebPartManager != null)
		{
			((Page)this).InitComplete += TargetWebPartManager.WebPartManager.OnPageLoadComplete;
			((UnsecuredLayoutsPageBase)this).OnInit(e);
		}
	}

	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	protected override void OnLoad(EventArgs e)
	{
		((LayoutsPageBase)this).OnLoad(e);
		if (((Page)this).IsPostBack)
		{
			UpdateMobileProperties();
			SPUtility.Redirect(TargetWebPartPageUrl, (SPRedirectFlags)64, ((Control)(object)this).Context);
		}
	}

	protected SPAttachedProperty GetMobileIsClosedProperty(SPLimitedWebPartManager manager, WebPart webPart)
	{
		if (manager == null || webPart == null)
		{
			throw new ArgumentNullException();
		}
		return WebPartMobileUtility.GetMobileIsClosed(manager.WebPartManager, webPart);
	}

	protected SPAttachedProperty GetMobileZoneIndexProperty(SPLimitedWebPartManager manager, WebPart webPart)
	{
		if (manager == null || webPart == null)
		{
			throw new ArgumentException();
		}
		return WebPartMobileUtility.GetMobileZoneIndex(manager.WebPartManager, webPart);
	}

	protected void UpdateMobileProperties()
	{
		StringSplitOptions options = StringSplitOptions.RemoveEmptyEntries;
		string text = ((Page)this).Request["__WebPartsToDisplay"];
		if (string.IsNullOrEmpty(text))
		{
			HandleNoWebPartsToDisplay();
			return;
		}
		string[] array = text.Split(new char[1] { ',' }, options);
		int num = 0;
		foreach (WebPart webPart in WebParts)
		{
			string text2 = array[num];
			string[] array2 = text2.Split(new char[1] { ':' }, 2, options);
			if (array2[1].Equals(webPart.ID))
			{
				uint num2 = Convert.ToUInt32(array2[0], CultureInfo.InvariantCulture);
				TargetWebPartManager.OpenWebPartInMobilePage(webPart);
				TargetWebPartManager.MoveWebPartInMobilePage(webPart, num2);
				if (num < array.Length - 1)
				{
					num++;
				}
			}
			else
			{
				TargetWebPartManager.CloseWebPartInMobilePage(webPart);
				ClearMobileProperty(webPart, WebPartMobileUtility.MobileZoneIndexProperty);
			}
			TargetWebPartManager.SaveChanges(webPart);
		}
	}

	private void HandleNoWebPartsToDisplay()
	{
		foreach (WebPart webPart in WebParts)
		{
			TargetWebPartManager.CloseWebPartInMobilePage(webPart);
			ClearMobileProperty(webPart, WebPartMobileUtility.MobileZoneIndexProperty);
			TargetWebPartManager.SaveChanges(webPart);
		}
	}

	private void ClearMobileProperty(WebPart webPart, string propertyName)
	{
		if (webPart == null)
		{
			throw new ArgumentNullException("webPart");
		}
		if (string.IsNullOrEmpty(propertyName))
		{
			throw new ArgumentException("propertyName");
		}
		SPWebPartManager webPartManager = TargetWebPartManager.WebPartManager;
		if (webPartManager != null && webPartManager.AttachedProperties != null)
		{
			webPartManager.AttachedProperties.Remove((object)webPart, propertyName);
		}
	}
}
