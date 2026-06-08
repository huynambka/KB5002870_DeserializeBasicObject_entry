using System;
using System.Globalization;
using System.Security.Permissions;
using System.Web;
using System.Web.UI;
using System.Web.UI.HtmlControls;
using System.Web.UI.WebControls;
using Microsoft.BusinessData.Infrastructure.Collections;
using Microsoft.BusinessData.MetadataModel;
using Microsoft.SharePoint.Utilities;
using Microsoft.SharePoint.WebControls;

namespace Microsoft.SharePoint.ApplicationPages;

[PermissionSet(SecurityAction.Demand, Name = "FullTrust")]
[PermissionSet(SecurityAction.InheritanceDemand, Name = "FullTrust")]
public class BusinessDataSynchronizerPage : WebAdminPageBase
{
	private const string NoItemsKey = "NoItems";

	protected Literal pageTitle;

	protected Literal pageHeader;

	protected Label ConfirmationText;

	protected RadioButton rbFolderOnly;

	protected RadioButton rbFolderAndSubFolders;

	protected Label ErrorText;

	protected Button BtnSave;

	protected HtmlGenericControl divRadioButtons;

	private Guid listId;

	private Guid webId;

	private string columnName;

	private string columnTitle;

	private ILobSystemInstance sysinst;

	private SPFolder folder;

	private string sourceUrl;

	public BusinessDataSynchronizerPage()
	{
		((Control)(object)this).Load += Page_Load;
	}

	private void Page_Load(object sender, EventArgs args)
	{
		//IL_01fc: Unknown result type (might be due to invalid IL or missing references)
		//IL_0203: Expected O, but got Unknown
		//IL_018e: Unknown result type (might be due to invalid IL or missing references)
		//IL_00df: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e9: Expected O, but got Unknown
		try
		{
			listId = SPRequestParameterUtility.GetValue<Guid?>(((Control)(object)this).Page.Request, "ListId").Value;
			SPWeb web = SPContext.Current.Web;
			webId = web.ID;
			SPList list = web.Lists.GetList(listId, true);
			int num = list.ItemCount - ((SPBaseCollection)list.Folders).Count;
			sourceUrl = SPRequestParameterUtility.GetValue<string>(((Control)(object)this).Page.Request, "Source");
			if (SPUtility.IsCompatibilityLevel15Up)
			{
				if (!string.IsNullOrEmpty(sourceUrl) && SPUtility.RedirectValidate(sourceUrl, ((Control)(object)this).Context))
				{
					Uri uri = new Uri(sourceUrl);
					string text = HttpUtility.ParseQueryString(uri.Query)["RootFolder"];
					if (!string.IsNullOrEmpty(text))
					{
						folder = new SPFolder(web, web.GetWebRelativeUrlFromUrl(text));
					}
				}
			}
			else if (num == 0)
			{
				ConfirmationText.Text = SPHttpUtility.HtmlEncodeAllowSimpleTextFormatting(SPResource.GetString("BusinessDataSync_NoItems_Text", new object[0]));
				((Control)(object)this).ViewState["NoItems"] = true;
				return;
			}
			columnName = SPRequestParameterUtility.GetValue<string>(((Control)(object)this).Page.Request, "ColumnName");
			SPField fieldByInternalName = list.Fields.GetFieldByInternalName(columnName);
			if (!(fieldByInternalName is SPBusinessDataField))
			{
				throw new BusinessDataListConfigurationException(string.Format(CultureInfo.InvariantCulture, SPResource.GetString("BusinessDataSync_NotABusinessColumn", new object[0]), new object[1] { columnName }));
			}
			columnTitle = fieldByInternalName.Title;
			pageTitle.Text = SPHttpUtility.HtmlEncodeAllowSimpleTextFormatting(string.Format(CultureInfo.InvariantCulture, SPResource.GetString("BusinessDataSync_Title", new object[0]), new object[1] { columnTitle }));
			pageHeader.Text = SPHttpUtility.NoEncode(pageTitle.Text);
			SPBusinessDataField val = (SPBusinessDataField)fieldByInternalName;
			IEntity entity = BdcClientUtil.MetadataCatalog.GetEntity(val.EntityNamespace, val.EntityName);
			sysinst = ((IReadOnlyDictionary<string, ILobSystemInstance>)(object)((IDataClass)entity).GetLobSystem().GetLobSystemInstances())[val.SystemInstanceName];
			if (SPUtility.IsCompatibilityLevel15Up)
			{
				ConfirmationText.Text = SPHttpUtility.HtmlEncodeAllowSimpleTextFormatting(string.Format(CultureInfo.CurrentCulture, SPResource.GetString("BusinessDataSync_Confirmation_Message", new object[0])));
				return;
			}
			ConfirmationText.Text = SPHttpUtility.HtmlEncodeAllowSimpleTextFormatting(string.Format(CultureInfo.CurrentCulture, SPResource.GetString("BusinessDataSync_Confirmation_Text", new object[0]), new object[2]
			{
				num,
				((IMetadataStruct)sysinst).Name
			}));
		}
		catch (Exception ex)
		{
			ErrorText.Text = SPHttpUtility.NoEncode(BdcClientUtil.ConstructErrorMessage(ex, sysinst, (IEntity)null, false));
			if (SPUtility.IsCompatibilityLevel15Up)
			{
				divRadioButtons.Style["display"] = "none";
			}
			BtnSave.Enabled = false;
		}
	}

	protected void BtnSave_Click(object sender, EventArgs e)
	{
		//IL_011f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0032: Unknown result type (might be due to invalid IL or missing references)
		//IL_0038: Expected O, but got Unknown
		bool flag = false;
		try
		{
			flag = SPUtility.ValidateFormDigest();
		}
		catch
		{
		}
		if (flag)
		{
			if (!SPUtility.IsCompatibilityLevel15Up && ((Control)(object)this).ViewState["NoItems"] != null)
			{
				ReturnToList();
			}
			BusinessDataSynchronizerJob val = new BusinessDataSynchronizerJob();
			((IMetadataObject)sysinst).GetProperties();
			val.WebId = webId;
			val.ListId = listId;
			val.ColumnName = columnName;
			val.ColumnTitle = columnTitle;
			if (SPUtility.IsCompatibilityLevel15Up)
			{
				val.Folder = folder;
				val.SyncRecursively = rbFolderAndSubFolders.Checked;
			}
			if (!string.IsNullOrEmpty(sourceUrl) && SPUtility.RedirectValidate(sourceUrl, ((Control)(object)this).Context))
			{
				((LongRunningOperationJob)val).NavigateWhenDoneUrl = sourceUrl;
			}
			else
			{
				((LongRunningOperationJob)val).NavigateWhenDoneUrl = SPContext.Current.List.DefaultViewUrl;
			}
			SPSite site = ((UnsecuredLayoutsPageBase)this).Web.Site;
			try
			{
				((LongRunningOperationJob)val).Start(site);
			}
			finally
			{
				((IDisposable)site)?.Dispose();
			}
			SPUtility.Redirect(getStatusPageUrl(val), (SPRedirectFlags)5, ((Control)(object)this).Context);
			return;
		}
		throw new SPException(SPResource.GetString("BDC_PageDigestInvalid", new object[0]));
	}

	private string getStatusPageUrl(BusinessDataSynchronizerJob job)
	{
		return string.Format(CultureInfo.InvariantCulture, "LayoutsLROperationStatus.aspx?JobId={0}", new object[1] { SPHttpUtility.UrlKeyValueEncode(((LongRunningOperationJob)job).JobId.ToString()) });
	}

	protected void BtnCancel_Click(object sender, EventArgs e)
	{
		ReturnToList();
	}

	private void ReturnToList()
	{
		string value = SPRequestParameterUtility.GetValue<string>(((Control)(object)this).Page.Request, "Source");
		if (!string.IsNullOrEmpty(value))
		{
			SPUtility.Redirect(value, (SPRedirectFlags)64, ((Control)(object)this).Context);
		}
		if (((Control)(object)this).ViewState["Referrer"] != null)
		{
			SPUtility.Redirect(((Control)(object)this).ViewState["Referrer"].ToString(), (SPRedirectFlags)64, ((Control)(object)this).Context);
		}
	}
}
