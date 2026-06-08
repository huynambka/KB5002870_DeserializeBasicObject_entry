using System;
using System.Globalization;
using System.Security.Permissions;
using System.Text;
using System.Web;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.WebControls;

[AspNetHostingPermission(SecurityAction.InheritanceDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public class SolutionItemButton : FormButton
{
	private string m_id;

	private string m_operation;

	private string m_text;

	public override string ButtonID
	{
		get
		{
			if (base.ButtonID == null)
			{
				return m_id;
			}
			return base.ButtonID;
		}
	}

	public override bool Visible
	{
		[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
		get
		{
			if (base.List == null || base.List.BaseTemplate != SPListTemplateType.SolutionCatalog || ControlMode != SPControlMode.Display || !SPRequestParameterUtility.QueryStringEquals(Page.Request, "Op", m_operation, StringComparison.Ordinal))
			{
				return false;
			}
			return base.Visible;
		}
		[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
		set
		{
			base.Visible = value;
		}
	}

	public SolutionItemButton(string id, string operation, string text)
	{
		m_id = id;
		m_operation = operation;
		m_text = text;
	}

	[AspNetHostingPermission(SecurityAction.InheritanceDemand, Level = AspNetHostingPermissionLevel.Minimal)]
	[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	protected override void OnLoad(EventArgs e)
	{
		base.OnLoad(e);
		if (Visible)
		{
			if (string.IsNullOrEmpty(base.Text))
			{
				base.Text = SPHttpUtility.NoEncode(m_text);
			}
			bool solutionHasAssemblies = true;
			if (base.ListItem != null)
			{
				solutionHasAssemblies = SPUtility.ParseBoolean(base.ListItem.Properties["SolutionHasAssemblies"]);
			}
			SPSite site = null;
			if (base.Web != null && base.Web.Site != null)
			{
				site = base.Web.Site;
			}
			try
			{
				SPUserSolution.EnsureCurrentUserCanActivateSolution(site, solutionHasAssemblies);
			}
			catch (UnauthorizedAccessException ex)
			{
				SPGlobal.HandleUnauthorizedAccessException(ex);
			}
		}
	}

	internal string GetRedirectUrl()
	{
		string text = RedirectUrl;
		if (base.Item is SPListItem)
		{
			SPListItem sPListItem = base.Item as SPListItem;
			string url = sPListItem.Url;
			string text2 = SPUtility.GetUrlKeyValue(text, "RootFolder");
			if (!string.IsNullOrEmpty(text2))
			{
				text2 = sPListItem.ParentList.ParentWeb.GetWebRelativeUrlFromUrl(SPHttpUtility.UrlKeyValueDecode(text2));
			}
			if (SPUtility.StsCompareStrings(url, text2))
			{
				int length = RedirectUrl.IndexOf('?');
				text = RedirectUrl.Substring(0, length);
				string urlDirectory = SPUtility.GetUrlDirectory(text2);
				if (!string.IsNullOrEmpty(urlDirectory))
				{
					text = text + "?RootFolder=" + SPHttpUtility.UrlKeyValueEncode("/" + urlDirectory);
				}
			}
		}
		return text;
	}

	internal void CloseAction()
	{
		string redirectUrl = GetRedirectUrl();
		if (base.ItemContext.IsPopUI)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("<script type='text/javascript'>window.frameElement.cancelPopUp();window.frameElement.navigateParent('");
			stringBuilder.Append(SPHttpUtility.EcmaScriptStringLiteralEncode(SPHttpUtility.UrlPathEncode(redirectUrl, allowHashParameter: false)));
			stringBuilder.Append("');</script>");
			Context.Response.Write(stringBuilder);
			Context.Response.Flush();
			Context.Response.End();
		}
		else
		{
			SPUtility.Redirect(redirectUrl, SPRedirectFlags.Default, Context);
		}
	}

	[AspNetHostingPermission(SecurityAction.InheritanceDemand, Level = AspNetHostingPermissionLevel.Minimal)]
	[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	internal void ActivateItem()
	{
		if (base.ListItem != null)
		{
			string value = base.ListItem["SolutionId"] as string;
			if (!string.IsNullOrEmpty(value) && base.ListItem.Web != null && base.ListItem.Web.Site != null)
			{
				SPUserSolutionCollection solutions = base.ListItem.Web.Site.Solutions;
				if (solutions != null)
				{
					SPUserSolution sPUserSolution = solutions.Add(base.ListItem.ID);
					if (sPUserSolution.HasAssemblies && !SPUserCodeService.Local.IsEnabled)
					{
						throw new InvalidOperationException(SPResource.GetString("ActivatingSolutionFailedUserCodeServiceNotRunning"));
					}
					if (!solutions.EnsureSiteCollectionFeaturesActivated(sPUserSolution, bCheckCompatibilityVersion: true))
					{
						solutions.Remove(sPUserSolution);
						throw new SPException(SPResource.GetString(CultureInfo.CurrentUICulture, "CannotInstallOlderVersionWebSolutions"));
					}
				}
			}
		}
		CloseAction();
	}

	[AspNetHostingPermission(SecurityAction.InheritanceDemand, Level = AspNetHostingPermissionLevel.Minimal)]
	[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	internal void DeactivateItem()
	{
		if (base.ListItem != null)
		{
			string text = base.ListItem["SolutionId"] as string;
			if (!string.IsNullOrEmpty(text) && base.ListItem.Web != null && base.ListItem.Web.Site != null)
			{
				SPUserSolutionCollection solutions = base.ListItem.Web.Site.Solutions;
				if (solutions != null)
				{
					Guid solutionId = new Guid(text);
					SPUserSolution solution = solutions[solutionId];
					solutions.Remove(solution);
				}
			}
		}
		CloseAction();
	}

	internal bool IsSandboxedCodeActivationAllowed()
	{
		bool result = true;
		if (!SPUtility.IsSandboxedCodeActivationCapabilityFlighted())
		{
			return true;
		}
		if (base.ListItem.Web != null && base.ListItem.Web.Site != null && base.ListItem.Properties != null && SPUtility.ParseBoolean(base.ListItem.Properties["SolutionHasAssemblies"]))
		{
			string value = base.ItemContext.ListItem["SolutionId"] as string;
			if (!string.IsNullOrEmpty(value))
			{
				result = SPUserSolutionCollection.IsSandboxedCodeActivationAllowed(base.ListItem.Web.Site);
			}
		}
		return result;
	}
}
