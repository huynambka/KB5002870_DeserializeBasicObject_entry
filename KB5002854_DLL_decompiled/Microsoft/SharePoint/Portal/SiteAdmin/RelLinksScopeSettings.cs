using System;
using System.Globalization;
using System.Security.Permissions;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using Microsoft.Office.Server.Diagnostics;
using Microsoft.Office.Server.Search.Administration;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Portal.WebControls;
using Microsoft.SharePoint.Utilities;
using Microsoft.SharePoint.WebControls;

namespace Microsoft.SharePoint.Portal.SiteAdmin;

[PermissionSet(SecurityAction.Demand, Name = "FullTrust")]
[PermissionSet(SecurityAction.InheritanceDemand, Name = "FullTrust")]
public class RelLinksScopeSettings : SiteAdminPage
{
	protected RemoteScopes ScopesObject;

	protected Scope RelatedLinksScope;

	protected LinkPicker LinkPickerInstance;

	protected InputFormSection LinkPickerSection;

	protected Button BtnOk;

	protected Button BtnCancel;

	protected PageLevelError PageLevelError;

	private bool DoesRelatedLinksScopeExist => CurrentScope != null;

	private Scope CurrentScope
	{
		get
		{
			EnsureRelatedLinksScope();
			return RelatedLinksScope;
		}
	}

	private RemoteScopes Scopes
	{
		get
		{
			EnsureScopes();
			return ScopesObject;
		}
	}

	private void Page_Load(object sender, EventArgs e)
	{
		SPSite contextSite = SPControl.GetContextSite(Context);
		if (!contextSite.RootWeb.CurrentUser.IsSiteAdmin)
		{
			SPUtility.HandleAccessDenied((Exception)new UnauthorizedAccessException());
		}
		SPServiceContext current = SPServiceContext.Current;
		SPServiceApplicationProxy defaultProxy = current.GetDefaultProxy(typeof(SearchServiceApplicationProxy));
		SearchServiceApplicationProxy val = (SearchServiceApplicationProxy)(object)((defaultProxy is SearchServiceApplicationProxy) ? defaultProxy : null);
		if ((SPPersistedObject)(object)val == (SPPersistedObject)null)
		{
			SetPageLevelError(StringResourceManager.GetString((LocStringId)7891));
			((Control)(object)LinkPickerSection).Visible = false;
			BtnOk.Visible = false;
			BtnCancel.Visible = false;
		}
		else
		{
			InitializeControls();
		}
	}

	protected override void OnInit(EventArgs e)
	{
		InitializeComponent();
		base.OnInit(e);
	}

	private void InitializeComponent()
	{
		BtnOk.Click += BtnOk_Click;
		BtnCancel.Click += BtnCancel_Click;
	}

	private void InitializeControls()
	{
		LinkPickerInstance.Enabled = true;
		LinkPickerInstance.Visible = true;
		if (DoesRelatedLinksScopeExist)
		{
			LinkPickerInstance.Initialize(CurrentScope);
		}
	}

	private Scope EnsureRelatedLinksScope()
	{
		if (RelatedLinksScope == null)
		{
			SPWeb contextWeb = SPControl.GetContextWeb(HttpContext.Current);
			string text = contextWeb.ID.ToString("D", CultureInfo.InvariantCulture);
			try
			{
				RelatedLinksScope = ((ScopesManager)Scopes).GetScope((Uri)null, text);
				return RelatedLinksScope;
			}
			catch (Exception ex)
			{
				ULS.SendTraceTag(930115176u, ULSCat.msoulscat_SPS_Administration, ULSTraceLevel.High, "EnsureRelatedLinksScope: {0}", ex);
				RelatedLinksScope = null;
			}
		}
		return RelatedLinksScope;
	}

	private void SetPageLevelError(LocStringId errorLocId)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		PageLevelError.ErrorTextLocId = errorLocId;
	}

	private void SetPageLevelError(string strError)
	{
		PageLevelError.ErrorText = strError;
	}

	private bool CreateSearchScope()
	{
		SPWeb contextWeb = SPControl.GetContextWeb(HttpContext.Current);
		string text = contextWeb.ID.ToString("D", CultureInfo.InvariantCulture);
		try
		{
			((ScopesManager)Scopes).AllScopes.Create(text, text, (Uri)null, false, (string)null, (ScopeCompilationType)0);
		}
		catch (Exception ex)
		{
			ULS.SendTraceTag(930115177u, ULSCat.msoulscat_SPS_Administration, ULSTraceLevel.High, "EnsureRelatedLinksScope: {0}", ex);
			SetPageLevelError(ex.ToString());
			return false;
		}
		return true;
	}

	private void EnsureScopes()
	{
		//IL_000e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0018: Expected O, but got Unknown
		if (ScopesObject == null)
		{
			try
			{
				ScopesObject = new RemoteScopes(SPServiceContext.Current);
			}
			catch (Exception ex)
			{
				ULS.SendTraceTag(930115178u, ULSCat.msoulscat_SPS_Administration, ULSTraceLevel.High, "EnsureScopes: Error getting search application. {0}", ex);
			}
		}
	}

	protected void BtnOk_Click(object sender, EventArgs e)
	{
		if (SPUtility.ValidateFormDigest() && Page.IsValid)
		{
			if (DoesRelatedLinksScopeExist)
			{
				LinkPickerInstance.Initialize(CurrentScope);
				LinkPickerInstance.Save();
				SPUtility.Redirect("settings.aspx", (SPRedirectFlags)5, HttpContext.Current);
			}
			else if (!CreateSearchScope())
			{
				SetPageLevelError((LocStringId)6343);
			}
			else
			{
				LinkPickerInstance.Initialize(CurrentScope);
				LinkPickerInstance.Save();
				SPUtility.Redirect("settings.aspx", (SPRedirectFlags)5, HttpContext.Current);
			}
		}
	}

	protected void BtnCancel_Click(object sender, EventArgs e)
	{
		SPUtility.Redirect("settings.aspx", (SPRedirectFlags)5, HttpContext.Current);
	}
}
