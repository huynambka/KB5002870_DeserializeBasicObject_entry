using System;
using System.Globalization;
using System.Security.Permissions;
using System.Text;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using Microsoft.Office.Server.WebControls;
using Microsoft.SharePoint.Publishing.Internal.WebControls;
using Microsoft.SharePoint.Utilities;
using Microsoft.SharePoint.WebControls;

namespace Microsoft.SharePoint.Publishing.Internal.CodeBehind;

[PermissionSet(SecurityAction.Demand, Name = "FullTrust")]
public class VariationsListSettingsPage : BasePublishingPage
{
	private const string ListQueryStringParamName = "List";

	protected PageError pageErrorControl;

	protected InputFormSection listSyncStateSection;

	protected RadioButton enableVariationsUpdatesTrue;

	protected RadioButton enableVariationsUpdatesFalse;

	protected ButtonSection okCancelButtonSection;

	protected Button buttonOkUpdatePage;

	protected Button buttonCancel;

	protected DelegateControl listTranslatableColumnsDelegate;

	private MultiLingualResourceList multiLangList;

	private SPList currentList;

	protected SPList CurrentList
	{
		get
		{
			if (currentList == null)
			{
				string text = SPHttpUtility.UrlKeyValueDecode(((Page)(object)this).Request.QueryString["List"]);
				if (!string.IsNullOrEmpty(text))
				{
					Guid guid = new Guid(text);
					currentList = ((UnsecuredLayoutsPageBase)this).Web.Lists[guid];
				}
			}
			return currentList;
		}
	}

	private bool IsVariationsInErrorMode => !string.IsNullOrWhiteSpace(pageErrorControl.ErrorText);

	private void SetPageErrorString(string errorMessage)
	{
		pageErrorControl.ErrorText = errorMessage;
		pageErrorControl.Visible = true;
		((Control)(object)listSyncStateSection).Visible = false;
		if (SPUtility.ContextCompatibilityLevel < 15)
		{
			((Control)(object)okCancelButtonSection).Visible = false;
			return;
		}
		buttonOkUpdatePage.Visible = false;
		buttonCancel.Text = SPResource.GetString(CultureInfo.CurrentCulture, "PageStateOkButton", new object[0]);
	}

	protected override void OnLoad(EventArgs e)
	{
		((SPSecurableObject)((UnsecuredLayoutsPageBase)this).Web).CheckPermissions((SPBasePermissions)264192);
		base.OnLoad(e);
		PublishingWeb publishingWeb = PublishingWeb.GetPublishingWeb(((UnsecuredLayoutsPageBase)this).Web);
		CancelUrl = ((Page)(object)this).Request.QueryString["Source"];
		if (!publishingWeb.IsInVariationHierarchy)
		{
			SetPageErrorString(Resources.GetString("VariationsErrorListNotInVariationsHierarchy"));
			return;
		}
		if (publishingWeb.IsInVariationSourceHierarchy)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append(SiteAdminUrls.GetUrl(SiteAdminPages.CreateVariation));
			stringBuilder.Append("?mode=list&");
			stringBuilder.Append("VariationsPageBase");
			stringBuilder.Append("=");
			ObjectSerializer objectSerializer = ObjectSerializer.GetObjectSerializer(CurrentList);
			stringBuilder.Append(objectSerializer.Id);
			stringBuilder.Append("&Source=");
			stringBuilder.Append(((Page)(object)this).Request.QueryString["Source"]);
			SPUtility.Redirect(stringBuilder.ToString(), (SPRedirectFlags)0, HttpContext.Current);
			return;
		}
		multiLangList = new MultiLingualResourceList(CurrentList);
		if (!multiLangList.MultiLingualResource)
		{
			SetPageErrorString(Resources.GetString("VariationsErrorListNotNominated"));
			return;
		}
		FinishUrl = multiLangList.RootFolderUrl;
		((Control)(object)listSyncStateSection).Visible = true;
		if (!((Page)(object)this).IsPostBack)
		{
			enableVariationsUpdatesTrue.Checked = multiLangList.IsReceivingUpdates;
			enableVariationsUpdatesFalse.Checked = !enableVariationsUpdatesTrue.Checked;
		}
	}

	protected void ButtonOkUpdatePageClick(object sender, EventArgs e)
	{
		//IL_001c: Unknown result type (might be due to invalid IL or missing references)
		if (!SPUtility.ValidateFormDigest())
		{
			throw new SPException(SPResource.GetString(CultureInfo.CurrentUICulture, "PageSecurityValidationFailed", new object[0]));
		}
		if (!IsVariationsInErrorMode)
		{
			multiLangList.IsReceivingUpdates = enableVariationsUpdatesTrue.Checked;
			multiLangList.Update();
		}
		if (listTranslatableColumnsDelegate != null && ((Control)(object)listTranslatableColumnsDelegate).Controls.Count == 1)
		{
			Control control = ((Control)(object)listTranslatableColumnsDelegate).Controls[0];
			IFormDelegateControlSource val = (IFormDelegateControlSource)(object)((control is IFormDelegateControlSource) ? control : null);
			if (val != null)
			{
				try
				{
					val.OnFormSave((object)null);
				}
				catch (InvalidOperationException)
				{
					return;
				}
			}
		}
		RedirectToFinishUrl((SPRedirectFlags)0);
	}

	protected override void OnPreRender(EventArgs e)
	{
		if (!IsVariationsInErrorMode && listTranslatableColumnsDelegate != null && ((Control)(object)listTranslatableColumnsDelegate).Controls.Count == 1 && ((Control)(object)listTranslatableColumnsDelegate).Controls[0].Visible)
		{
			((Control)(object)okCancelButtonSection).Visible = true;
		}
	}
}
