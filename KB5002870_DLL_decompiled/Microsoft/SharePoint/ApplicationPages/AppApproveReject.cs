using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Xml.Linq;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Marketplace;
using Microsoft.SharePoint.Marketplace.CorporateCuratedGallery;
using Microsoft.SharePoint.Marketplace.OfficeProxy;
using Microsoft.SharePoint.Utilities;
using Microsoft.SharePoint.WebControls;

namespace Microsoft.SharePoint.ApplicationPages;

public class AppApproveReject : StorefrontDialogBase
{
	protected InputFormTextBox TxtComments;

	protected Button BtnApprove;

	protected Button BtnReject;

	protected Guid m_requestId;

	protected string m_title;

	protected string m_justification;

	protected string m_permissionsRequired;

	private Guid RequestID
	{
		get
		{
			//IL_0055: Unknown result type (might be due to invalid IL or missing references)
			if (m_requestId == Guid.Empty)
			{
				string input = ((Control)(object)this).Page.Request["requestid"];
				if (!Guid.TryParse(input, out m_requestId))
				{
					throw new SPException(SPResource.GetString(CultureInfo.CurrentUICulture, "InvalidQueryString", new object[1] { "requestid" }));
				}
			}
			return m_requestId;
		}
	}

	protected string AppTitle
	{
		get
		{
			if (m_title != null)
			{
				return m_title;
			}
			return string.Empty;
		}
	}

	protected string Justification
	{
		get
		{
			if (m_justification != null)
			{
				return m_justification;
			}
			return string.Empty;
		}
	}

	protected string PermissionsRequired
	{
		get
		{
			if (m_permissionsRequired != null)
			{
				return m_permissionsRequired;
			}
			return string.Empty;
		}
	}

	protected override SPBasePermissions RightsRequired => (SPBasePermissions)(((LayoutsPageBase)this).RightsRequired | 0x2000000);

	protected override void OnLoad(EventArgs e)
	{
		//IL_0051: Unknown result type (might be due to invalid IL or missing references)
		//IL_0057: Expected O, but got Unknown
		//IL_0170: Unknown result type (might be due to invalid IL or missing references)
		//IL_017a: Invalid comparison between Unknown and I4
		((LayoutsPageBase)this).OnLoad(e);
		SQM.DpIncrementOne((SQMDP)11333);
		MarketplaceUtilities.DemandAppPermissionFlowEnabled();
		MarketplaceUtilities.DemandCorpGallerySite(((UnsecuredLayoutsPageBase)this).Web);
		((Control)(object)TxtComments).Visible = false;
		BtnApprove.Visible = false;
		BtnReject.Visible = false;
		SPAppRequest val = null;
		SPAppRequestsAccessor val2 = new SPAppRequestsAccessor(SPContext.Current.Web);
		try
		{
			val = SPAppRequestsAccessor.GetAppRequestFromId(RequestID.ToString("D"), val2);
		}
		finally
		{
			((IDisposable)val2)?.Dispose();
		}
		EnsureValidAppRequest(val);
		if (((Control)(object)this).Page.IsPostBack)
		{
			return;
		}
		m_title = val.Title;
		m_permissionsRequired = string.Empty;
		if (!string.IsNullOrEmpty(val.PermissionXml))
		{
			StringWriter stringWriter = new StringWriter(CultureInfo.InvariantCulture);
			HtmlTextWriter htmlTextWriter = new HtmlTextWriter(stringWriter);
			string text = string.Format(CultureInfo.InvariantCulture, "<App xmlns=\"http://schemas.microsoft.com/sharepoint/2012/app/manifest\" ProductID=\"{{af7895ca-b63d-407d-bfef-445bfb3da193}}\" Version=\"1.0.0.0\" SharePointMinVersion=\"15.0.0.0\" Name=\"Sample\">\r\n<Properties>\r\n    <StartPage>http://sample.com</StartPage>\r\n    <Title>Sample</Title>\r\n</Properties>\r\n{0}\r\n</App>\r\n", new object[1] { val.PermissionXml });
			XDocument xDocument = XDocument.Parse(text);
			XElement xElement = null;
			using (IEnumerator<XElement> enumerator = xDocument.Root.Elements("{http://schemas.microsoft.com/sharepoint/2012/app/manifest}AppPermissionRequests").GetEnumerator())
			{
				if (enumerator.MoveNext())
				{
					XElement current = enumerator.Current;
					xElement = current;
				}
			}
			if (xElement != null)
			{
				SPAppPermissionProvider.GenerateDescriptionForPermissionRequestXml(((UnsecuredLayoutsPageBase)this).Web, xElement, htmlTextWriter, false);
				m_permissionsRequired = stringWriter.ToString();
			}
		}
		m_justification = val.Justification;
		if ((int)val.Status == 128 && ((UnsecuredLayoutsPageBase)this).Web.CurrentUser.IsSiteAdmin)
		{
			((Control)(object)TxtComments).Visible = true;
			BtnApprove.Visible = true;
			BtnReject.Visible = true;
		}
		else
		{
			((Control)(object)TxtComments).Visible = false;
			BtnApprove.Visible = false;
			BtnReject.Visible = false;
		}
	}

	private void EnsureValidAppRequest(SPAppRequest appRequest)
	{
		//IL_001f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0029: Invalid comparison between Unknown and I4
		//IL_0018: Unknown result type (might be due to invalid IL or missing references)
		//IL_0040: Unknown result type (might be due to invalid IL or missing references)
		if (appRequest == null)
		{
			throw new SPException(SPResource.GetString(CultureInfo.CurrentUICulture, "AppApproval_CannotFindAppRequest", new object[0]));
		}
		if ((int)appRequest.Status != 128)
		{
			throw new SPException(SPResource.GetString(CultureInfo.CurrentUICulture, "AppApproval_InvalidStatus", new object[0]));
		}
	}

	protected void BtnApprove_Click(object sender, EventArgs e)
	{
		//IL_004b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0055: Expected O, but got Unknown
		//IL_001c: Unknown result type (might be due to invalid IL or missing references)
		//IL_007c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0086: Invalid comparison between Unknown and I4
		//IL_0119: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f8: Unknown result type (might be due to invalid IL or missing references)
		//IL_0102: Expected O, but got Unknown
		if (!SPUtility.ValidateFormDigest())
		{
			throw new SPException(SPResource.GetString(CultureInfo.CurrentUICulture, "PageSecurityValidationFailed", new object[0]));
		}
		MarketplaceUtilities.DemandCorpGallerySite(((UnsecuredLayoutsPageBase)this).Web);
		MarketplaceUtilities.DemandSiteAdmin(((UnsecuredLayoutsPageBase)this).Web);
		SPAppRequest val = null;
		SPAppRequestsAccessor accessor = new SPAppRequestsAccessor(SPContext.Current.Web);
		try
		{
			val = SPAppRequestsAccessor.GetAppRequestFromId(RequestID.ToString("D"), accessor);
			EnsureValidAppRequest(val);
			if ((int)val.Status != 128)
			{
				throw new SPException(SPResource.GetString(CultureInfo.CurrentUICulture, "AppApproval_InvalidStatus", new object[0]));
			}
			List<SPAppRequest> appRequests = accessor.GetPendingPermissionRequestsForProductId(val.ProductID);
			SQM.DpIncrementOne((SQMDP)11329);
			SPUserEngagement.WriteLog("AppPermissionRequestApprove", (Dictionary<string, object>)null);
			SPAppApprovalUtility.AddAppApproval(val.ProductID, val.AssetID, val.Title, val.Justification, val.PermissionXml, ((UnsecuredLayoutsPageBase)this).Web);
			SPSecurity.RunWithElevatedPrivileges((CodeToRunElevated)delegate
			{
				Dictionary<string, bool> dictionary = new Dictionary<string, bool>();
				foreach (SPAppRequest item in appRequests)
				{
					if (item.RequestedBy != null && item.RequestedBy.Email != null && !dictionary.ContainsKey(item.RequestedBy.Email))
					{
						SendAppApprovedEmail(item);
						dictionary[item.RequestedBy.Email] = true;
					}
					accessor.DeleteRequest(item);
				}
			});
		}
		finally
		{
			if (accessor != null)
			{
				((IDisposable)accessor).Dispose();
			}
		}
		CloseDialog();
	}

	private void SendAppApprovedEmail(SPAppRequest ar)
	{
		//IL_0011: Unknown result type (might be due to invalid IL or missing references)
		//IL_0017: Expected O, but got Unknown
		if (ar.RequestedBy == null)
		{
			return;
		}
		try
		{
			SPSite val = new SPSite(ar.InstallationSiteId);
			try
			{
				SPWeb val2 = val.OpenWeb(ar.InstallationWebId);
				try
				{
					SPAppApprovalUtility.SendAppApprovedEmail(val2, GetAppMetadata(ar.ProductID, ar.AssetID, ar.ContentMarket, ar.BillingMarket), ar.RequestedBy.Email, GetUserLanguage(ar.RequestedBy, val2), ((TextBox)(object)TxtComments).Text, ar.ContentMarket);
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
		catch (Exception ex)
		{
			ULS.SendTraceTag(3540828u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_AppMarketplace, (ULSTraceLevel)50, "Cannot construct requestorSite or requestorWeb while trying to send emails for app approval.  Maybe they have been deleted. {0}", new object[1] { ex.ToString() });
			if (SPUtility.FIsFatalException(ex))
			{
				throw;
			}
		}
	}

	protected void BtnReject_Click(object sender, EventArgs e)
	{
		//IL_0058: Unknown result type (might be due to invalid IL or missing references)
		//IL_005e: Expected O, but got Unknown
		//IL_002b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0117: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c4: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ce: Invalid comparison between Unknown and I4
		//IL_00da: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e0: Expected O, but got Unknown
		CodeToRunElevated val = null;
		if (!SPUtility.ValidateFormDigest())
		{
			throw new SPException(SPResource.GetString(CultureInfo.CurrentUICulture, "PageSecurityValidationFailed", new object[0]));
		}
		MarketplaceUtilities.DemandCorpGallerySite(((UnsecuredLayoutsPageBase)this).Web);
		MarketplaceUtilities.DemandSiteAdmin(((UnsecuredLayoutsPageBase)this).Web);
		SPAppRequest appRequest = null;
		SPAppRequestsAccessor val2 = new SPAppRequestsAccessor(SPContext.Current.Web);
		try
		{
			appRequest = SPAppRequestsAccessor.GetAppRequestFromId(RequestID.ToString("D"), val2);
			EnsureValidAppRequest(appRequest);
			SQM.DpIncrementOne((SQMDP)11330);
			SPUserEngagement.WriteLog("AppPermissionRequestReject", (Dictionary<string, object>)null);
			val2.DeleteRequest(appRequest);
		}
		finally
		{
			((IDisposable)val2)?.Dispose();
		}
		if (appRequest != null && (int)appRequest.Status == 128)
		{
			if (val == null)
			{
				val = (CodeToRunElevated)delegate
				{
					SendAppRejectedEmail(appRequest);
				};
			}
			SPSecurity.RunWithElevatedPrivileges(val);
		}
		ULS.SendTraceTag(3540829u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_AppMarketplace, (ULSTraceLevel)50, "AppRequest or approval with id:{0} and status: {1} has been removed.", new object[2] { RequestID, appRequest.Status });
		CloseDialog();
	}

	private int GetUserLanguage(SPUser user, SPWeb web)
	{
		if (((SPBaseCollection)user.LanguageSettings.PreferredDisplayLanguages).Count > 0)
		{
			return user.LanguageSettings.PreferredDisplayLanguages[0].LCID;
		}
		return Convert.ToInt32(web.Language);
	}

	private void SendAppRejectedEmail(SPAppRequest appRequest)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		//IL_000c: Expected O, but got Unknown
		try
		{
			SPSite val = new SPSite(appRequest.InstallationSiteId);
			try
			{
				SPWeb val2 = val.OpenWeb(appRequest.InstallationWebId);
				try
				{
					SPAppApprovalUtility.SendAppRejectedEmail(val2, GetAppMetadata(appRequest.ProductID, appRequest.AssetID, appRequest.ContentMarket, appRequest.BillingMarket), appRequest.RequestedBy.Email, GetUserLanguage(appRequest.RequestedBy, val2), ((TextBox)(object)TxtComments).Text, appRequest.ContentMarket);
					ULS.SendTraceTag(3540830u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_AppMarketplace, (ULSTraceLevel)50, "Email sent to app requestor for app with request id: {0}", new object[1] { RequestID });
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
		catch (Exception ex)
		{
			ULS.SendTraceTag(3540831u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_AppMarketplace, (ULSTraceLevel)50, "Cannot construct requestorSite or requestorWeb while trying to send emails for app approval rejection.  Maybe they have been deleted. {0}", new object[1] { ex.ToString() });
			if (SPUtility.FIsFatalException(ex))
			{
				throw;
			}
		}
	}

	private SPAppMetadataDetail GetAppMetadata(Guid productId, string assetId, string contentMarket, string billingMarket)
	{
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		//IL_002b: Expected O, but got Unknown
		SPAppMetadataDetail result = null;
		if (assetId != null)
		{
			OfficeProxy.GetAppDetails(billingMarket, contentMarket, assetId, ref result);
		}
		else if (SPTenantCorporateCatalogAccessor.IsCorporateCatalogOn(((UnsecuredLayoutsPageBase)this).Web))
		{
			SPTenantCorporateCatalogAccessor val = new SPTenantCorporateCatalogAccessor(((UnsecuredLayoutsPageBase)this).Web);
			try
			{
				result = ((SPCorporateCatalogAccessorBase)val).GetAppDetailsByProductID(productId);
			}
			finally
			{
				((IDisposable)val)?.Dispose();
			}
		}
		return result;
	}

	private void CloseDialog()
	{
		//IL_0037: Unknown result type (might be due to invalid IL or missing references)
		//IL_003d: Expected O, but got Unknown
		if (((UnsecuredLayoutsPageBase)this).IsDialogMode)
		{
			string s = "<script type=\"text/javascript\">window.frameElement.commonModalDialogClose(0, null);</script>";
			((Page)(object)this).Response.Clear();
			((Page)(object)this).Response.Write(s);
			((Page)(object)this).Response.End();
			return;
		}
		SPAppRequestsAccessor val = new SPAppRequestsAccessor(((UnsecuredLayoutsPageBase)this).Web);
		try
		{
			SPUtility.Redirect(val.AppRequestListDefaultViewUrl, (SPRedirectFlags)16, ((Control)(object)this).Context);
		}
		finally
		{
			((IDisposable)val)?.Dispose();
		}
	}
}
