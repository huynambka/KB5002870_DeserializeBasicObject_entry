using System;
using System.Globalization;
using System.IO;
using System.Web.UI;
using System.Web.UI.WebControls;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Utilities;
using Microsoft.SharePoint.WebControls;

namespace Microsoft.SharePoint.ApplicationPages;

public class DeleteWebPage : WebAdminPageBase
{
	private const string KEY_SUBWEB = "Subweb";

	private const string KEY_VIEW = "view";

	private const string KEY_DELETE_SUBWEB = "DeleteSubweb";

	protected Button BtnDelete;

	protected Label LabelWebUrl;

	protected PlaceHolder PanelRootWeb;

	protected PlaceHolder PanelGradualDeleteWarning;

	protected PlaceHolder PanelGroupsToDelete;

	protected PlaceHolder PanelDestroyContent;

	protected PlaceHolder PanelRecycleContent;

	protected Label LabelGroupsToDelete;

	protected string strDeleteMessage = string.Empty;

	private bool m_bDeleteSubweb;

	private string m_strSubwebName;

	protected override void OnLoad(EventArgs e)
	{
		//IL_0043: Unknown result type (might be due to invalid IL or missing references)
		base.OnLoad(e);
		if (((UnsecuredLayoutsPageBase)this).Web.IsRootWeb && !SPRequestParameterUtility.HasParameter(((Page)(object)this).Request, "Subweb") && ((UnsecuredLayoutsPageBase)this).Web.IsADAccountCreationMode)
		{
			throw new SPException(SPResource.GetString("PageDisabledInADModeNoStsAdm", new object[0]));
		}
		if (!((Page)(object)this).IsPostBack)
		{
			string text = null;
			SPWeb val = ((UnsecuredLayoutsPageBase)this).Web;
			if (SPRequestParameterUtility.HasParameter(((Page)(object)this).Request, "Subweb"))
			{
				m_bDeleteSubweb = true;
				m_strSubwebName = SPRequestParameterUtility.GetValue<string>(((Page)(object)this).Request, "Subweb");
				val = ((UnsecuredLayoutsPageBase)this).Web.Webs[m_strSubwebName];
			}
			else
			{
				m_bDeleteSubweb = false;
				PanelRootWeb.Visible = ((UnsecuredLayoutsPageBase)this).Web.IsRootWeb;
				PanelGradualDeleteWarning.Visible = ((UnsecuredLayoutsPageBase)this).Web.IsRootWeb;
			}
			if (val.Site.WebApplication.RecycleBinEnabled)
			{
				PanelRecycleContent.Visible = true;
			}
			else
			{
				PanelDestroyContent.Visible = true;
			}
			((SPSecurableObject)val).CheckPermissions((SPBasePermissions)1073741824);
			if (val.Site.WebApplication.RecycleBinEnabled && val.Site.CompatibilityLevel >= 15)
			{
				strDeleteMessage = SPHttpUtility.HtmlEncode(SPResource.GetString("RecycleWebMessage", new object[0]));
			}
			LabelWebUrl.Text = SPHttpUtility.HtmlEncode(val.Url);
			text = val.AllProperties["vti_createdassociategroups"] as string;
			int[] ownerMemberVisitorGroupIds = GetOwnerMemberVisitorGroupIds(val);
			((Control)(object)this).ViewState["DeleteSubweb"] = m_bDeleteSubweb;
			if (m_bDeleteSubweb)
			{
				((Control)(object)this).ViewState["Subweb"] = m_strSubwebName;
			}
			PanelGroupsToDelete.Visible = false;
			if (string.IsNullOrEmpty(text))
			{
				return;
			}
			string[] array = text.Split(';');
			bool flag = true;
			for (int i = 0; i < array.Length; i++)
			{
				try
				{
					int num = int.Parse(array[i], CultureInfo.InvariantCulture);
					if (Array.IndexOf(ownerMemberVisitorGroupIds, num) >= 0)
					{
						SPGroup byID = ((UnsecuredLayoutsPageBase)this).Web.SiteGroups.GetByID(num);
						string name = ((SPPrincipal)byID).Name;
						if (!flag)
						{
							LabelGroupsToDelete.Text += ", ";
						}
						LabelGroupsToDelete.Text += SPHttpUtility.HtmlEncode(name);
						flag = false;
					}
				}
				catch (Exception)
				{
				}
			}
			if (!string.IsNullOrEmpty(LabelGroupsToDelete.Text))
			{
				PanelGroupsToDelete.Visible = true;
			}
			return;
		}
		object obj = ((Control)(object)this).ViewState["DeleteSubweb"];
		if (obj is bool)
		{
			m_bDeleteSubweb = (bool)obj;
		}
		if (m_bDeleteSubweb)
		{
			m_strSubwebName = (string)((Control)(object)this).ViewState["Subweb"];
			if (string.IsNullOrEmpty(m_strSubwebName))
			{
				throw new InvalidOperationException();
			}
		}
	}

	private int[] GetOwnerMemberVisitorGroupIds(SPWeb web)
	{
		int[] array = new int[3] { -1, -1, -1 };
		string text = web.AllProperties["vti_associateownergroup"] as string;
		if (!string.IsNullOrEmpty(text))
		{
			array[0] = int.Parse(text, CultureInfo.InvariantCulture);
		}
		text = web.AllProperties["vti_associatemembergroup"] as string;
		if (!string.IsNullOrEmpty(text))
		{
			array[1] = int.Parse(text, CultureInfo.InvariantCulture);
		}
		text = web.AllProperties["vti_associatevisitorgroup"] as string;
		if (!string.IsNullOrEmpty(text))
		{
			array[2] = int.Parse(text, CultureInfo.InvariantCulture);
		}
		return array;
	}

	protected void BtnDelete_Click(object sender, EventArgs e)
	{
		//IL_002d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0033: Expected O, but got Unknown
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		//IL_001c: Expected O, but got Unknown
		BeginOperation val = null;
		BeginOperation val2 = null;
		if (m_bDeleteSubweb)
		{
			if (val == null)
			{
				val = (BeginOperation)delegate(SPLongOperation longOperation)
				{
					ULS.SendTraceTag(3549210u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_General, (ULSTraceLevel)15, "DeleteWebPage.BtnDelete_Click.DeleteWeb: start");
					if (((UnsecuredLayoutsPageBase)this).Web.Site.WebApplication.RecycleBinEnabled)
					{
						SPWeb val3 = ((UnsecuredLayoutsPageBase)this).Web.Webs[m_strSubwebName];
						if (val3 == null)
						{
							throw new FileNotFoundException(m_strSubwebName);
						}
						val3.Recycle(false, true);
					}
					else
					{
						((UnsecuredLayoutsPageBase)this).Web.Webs.Delete(m_strSubwebName, true);
					}
					string text = ((!SPRequestParameterUtility.HasParameter(((Page)(object)this).Request, "view")) ? null : ("view=" + SPRequestParameterUtility.GetValue<string>(((Page)(object)this).Request, "view")));
					ULS.SendTraceTag(3549211u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_General, (ULSTraceLevel)15, "DeleteWebPage.BtnDelete_Click.DeleteWeb: success");
					longOperation.End("mngsubwebs.aspx", (SPRedirectFlags)5, ((Control)(object)this).Context, text);
				};
			}
			SPLongOperation.Begin(val);
			return;
		}
		if (val2 == null)
		{
			val2 = (BeginOperation)delegate(SPLongOperation longOperation)
			{
				ULS.SendTraceTag(3549212u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_General, (ULSTraceLevel)15, "DeleteWebPage.BtnDelete_Click.DeleteSubWeb: start");
				int lCID = ((UnsecuredLayoutsPageBase)this).Web.Locale.LCID;
				uint num = ((UnsecuredLayoutsPageBase)this).Web.Language;
				int uIVersion = ((UnsecuredLayoutsPageBase)this).Web.UIVersion;
				if (((UnsecuredLayoutsPageBase)this).Web.CurrentUser != null && ((SPBaseCollection)((UnsecuredLayoutsPageBase)this).Web.CurrentUser.LanguageSettings.PreferredDisplayLanguages).Count > 0)
				{
					num = (uint)((UnsecuredLayoutsPageBase)this).Web.CurrentUser.LanguageSettings.PreferredDisplayLanguages[0].LCID;
				}
				string text;
				if (((UnsecuredLayoutsPageBase)this).Web.IsRootWeb)
				{
					((UnsecuredLayoutsPageBase)this).Web.Site.Delete(false, true, false, true);
					text = SPUtility.DetermineLayoutsUrl((SPWeb)null, ((Control)(object)this).Context, false, false);
				}
				else
				{
					if (((UnsecuredLayoutsPageBase)this).Web.Site.WebApplication.RecycleBinEnabled)
					{
						((UnsecuredLayoutsPageBase)this).Web.Recycle(false, true);
					}
					else
					{
						((UnsecuredLayoutsPageBase)this).Web.Delete(false, true);
					}
					text = SPUtility.DetermineLayoutsUrl(((UnsecuredLayoutsPageBase)this).Site.RootWeb, ((Control)(object)this).Context, false, false);
				}
				string text2 = "c=" + lCID.ToString(CultureInfo.InvariantCulture) + "&ui=" + num.ToString(CultureInfo.InvariantCulture) + "&uiv=" + uIVersion.ToString(CultureInfo.InvariantCulture);
				ULS.SendTraceTag(3549213u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_General, (ULSTraceLevel)15, "DeleteWebPage.BtnDelete_Click.DeleteSubWeb: success");
				longOperation.End(text + "webdeleted.aspx", (SPRedirectFlags)16, ((Control)(object)this).Context, text2);
			};
		}
		SPLongOperation.Begin(val2);
	}
}
