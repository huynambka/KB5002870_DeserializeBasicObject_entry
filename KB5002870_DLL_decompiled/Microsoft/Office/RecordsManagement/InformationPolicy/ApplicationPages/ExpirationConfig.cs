using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Runtime.InteropServices;
using System.Security.Permissions;
using System.Text;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Xml;
using Microsoft.Office.DocumentManagement.Internal;
using Microsoft.Office.RecordsManagement.PolicyFeatures.ApplicationPages;
using Microsoft.Office.Server.Diagnostics;
using Microsoft.Office.Server.WebControls;
using Microsoft.SharePoint;
using Microsoft.SharePoint.Publishing;
using Microsoft.SharePoint.Utilities;
using Microsoft.SharePoint.WebControls;

namespace Microsoft.Office.RecordsManagement.InformationPolicy.ApplicationPages;

[PermissionSet(SecurityAction.Demand, Name = "FullTrust")]
[PermissionSet(SecurityAction.InheritanceDemand, Name = "FullTrust")]
public class ExpirationConfig : LayoutsPageBase
{
	protected PlaceHolder PlaceholderCtrl;

	protected Literal PageTitle;

	protected InputFormSection NameAndDescription;

	protected Label InputControlDescription;

	protected InputFormSection RetentionSourceSelector;

	protected MetaDataNavTree TreeNav1;

	protected RadioButton RBRetentionSrcCT;

	protected RadioButton RBRetentionSrcList;

	private SPList list;

	private SPFolder folder;

	private bool bFolderPolicy;

	private ListPolicySettings retnPolicy;

	private string retentionDescription;

	internal List<string> GetBreakawayNodeUrls()
	{
		ListPolicySettings listPolicySettings = new ListPolicySettings(SPContext.Current.List);
		return new List<string>(from XmlNode node in listPolicySettings.RetentionSchedule.DocumentElement.SelectNodes("a[(*)]")
			select HttpUtility.UrlDecode(node.Attributes["href"].Value.ToUpperInvariant()));
	}

	protected override void OnInit(EventArgs e)
	{
		((UnsecuredLayoutsPageBase)this).OnInit(e);
		TreeNav1.PerLocationPageInit(fShowNonFolderNodes: false, GetBreakawayNodeUrls);
	}

	protected override void OnLoad(EventArgs e)
	{
		//IL_032c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0332: Invalid comparison between Unknown and I4
		//IL_019c: Unknown result type (might be due to invalid IL or missing references)
		//IL_01a1: Unknown result type (might be due to invalid IL or missing references)
		//IL_01a5: Unknown result type (might be due to invalid IL or missing references)
		((LayoutsPageBase)this).OnLoad(e);
		SPWeb contextWeb = SPControl.GetContextWeb(((Control)(object)this).Context);
		string text = ((Page)this).Request.QueryString["List"];
		if (string.IsNullOrEmpty(text))
		{
			throw new ArgumentException((string)((TemplateControl)this).GetGlobalResourceObject("dlcpolicy", "expirationconfigerrorListNotFound"));
		}
		try
		{
			if (!CommonUtilities.TryGetListByID(contextWeb, new Guid(text), false, ref list))
			{
				throw new ArgumentException((string)((TemplateControl)this).GetGlobalResourceObject("dlcpolicy", "expirationconfigerrorListNotFound"));
			}
		}
		catch (FormatException ex)
		{
			ULS.SendTraceTag(1953856115u, ULSCat.msoulscat_DLC_Policy, ULSTraceLevel.Medium, "List Id was not in correct format: FormatException when attempting get list id from {0}: {1}", text, ex.StackTrace);
			throw;
		}
		((SPSecurableObject)list).CheckPermissions((SPBasePermissions)2048);
		retnPolicy = new ListPolicySettings(list);
		bool useListPolicy = retnPolicy.UseListPolicy;
		TreeNav1.PerLocationPageLoad();
		bool selectedNodeChanged = TreeNav1.SelectedNodeChanged;
		folder = TreeNav1.SelectedFolderNode;
		string a = ((list.RootFolder.ServerRelativePath != (SPResourcePath)null) ? list.RootFolder.ServerRelativePath.DecodedUrl : null);
		string b = ((folder.ServerRelativePath != (SPResourcePath)null) ? folder.ServerRelativePath.DecodedUrl : null);
		bFolderPolicy = !string.Equals(a, b, StringComparison.OrdinalIgnoreCase);
		if (!((Control)(object)this).Page.IsPostBack)
		{
			if (folder.Item != null)
			{
				SPContentTypeId contentTypeId = folder.Item.ContentTypeId;
				if (((SPContentTypeId)(ref contentTypeId)).IsChildOf(DlcContentTypeIds.DocumentSet))
				{
					SPUtility.TransferToErrorPage((string)((TemplateControl)this).GetGlobalResourceObject("dlcpolicy", "expirationconfigerrorDocsetBlocked"));
				}
			}
			RBRetentionSrcCT.Checked = !retnPolicy.UseListPolicy;
			RBRetentionSrcList.Checked = retnPolicy.UseListPolicy;
			if (bFolderPolicy && !useListPolicy)
			{
				RedirectToErrorPage(text);
			}
		}
		string retentionSchedule = retnPolicy.GetRetentionSchedule(folder.ServerRelativePath);
		if (!((Control)(object)this).Page.IsPostBack || selectedNodeChanged)
		{
			InitPageProperties();
		}
		RetentionSettings retentionSettings = (RetentionSettings)((TemplateControl)this).LoadControl("retentionsettings.ascx");
		retentionSettings.ID = retentionSettings.ID + '_' + folder.UniqueId.ToString("N");
		PlaceholderCtrl.Controls.Add(retentionSettings);
		retentionSettings.List = list;
		retentionSettings.IsFolderPolicy = bFolderPolicy;
		retentionSettings.NodeChanged = selectedNodeChanged;
		retentionSettings.Description = retentionDescription;
		try
		{
			if (!((Page)this).IsPostBack || selectedNodeChanged)
			{
				((Control)(object)RetentionSourceSelector).Visible = !bFolderPolicy;
				retentionSettings.Visible = true;
				retentionSettings.CustomData = retentionSchedule;
			}
		}
		catch (Exception ex2)
		{
			if (ex2 is NullReferenceException || ex2 is SEHException)
			{
				throw;
			}
		}
		SPPageContentManager.RegisterStartupScript(((Control)(object)this).Page, typeof(ExpirationConfig), "confirmlist", "var confirmlist = '" + (((int)list.BaseType == 1) ? SPHttpUtility.EcmaScriptStringLiteralEncode((string)((TemplateControl)this).GetGlobalResourceObject("dlcpolicy", "policyedit_confirmsrc_lb")) : SPHttpUtility.EcmaScriptStringLiteralEncode((string)((TemplateControl)this).GetGlobalResourceObject("dlcpolicy", "policyedit_confirmsrc_list"))) + "';\n");
		SPPageContentManager.RegisterStartupScript(((Control)(object)this).Page, typeof(ExpirationConfig), "confirmct", "var confirmct = '" + SPHttpUtility.EcmaScriptStringLiteralEncode((string)((TemplateControl)this).GetGlobalResourceObject("dlcpolicy", "policyedit_confirmsrc_ct")) + "';\n");
	}

	protected void ApplyBtn_Click(object sender, EventArgs e)
	{
		Update();
	}

	protected void SaveBtn_Click(object sender, EventArgs e)
	{
		Update();
		Redirect();
	}

	protected void CancelBtn_Click(object sender, EventArgs e)
	{
		Redirect();
	}

	protected void Redirect()
	{
		//IL_000e: Unknown result type (might be due to invalid IL or missing references)
		//IL_003f: Unknown result type (might be due to invalid IL or missing references)
		//IL_003a: Unknown result type (might be due to invalid IL or missing references)
		//IL_003c: Unknown result type (might be due to invalid IL or missing references)
		//IL_003d: Unknown result type (might be due to invalid IL or missing references)
		string text = list.DefaultViewUrl;
		SPRedirectFlags val = (SPRedirectFlags)16;
		if (!bFolderPolicy)
		{
			text = "policycts.aspx?List=" + list.ID.ToString("B");
			val = (SPRedirectFlags)(val | 5);
		}
		SPUtility.Redirect(text, val, ((Control)(object)this).Context);
	}

	protected void RedirectToErrorPage(string listGuid)
	{
		if (string.IsNullOrEmpty(listGuid))
		{
			throw new ArgumentNullException("listGuid");
		}
		StringBuilder stringBuilder = new StringBuilder(1024);
		stringBuilder.Append("expirationconfig.aspx?List=");
		stringBuilder.Append(listGuid);
		stringBuilder.Append("&Source=");
		stringBuilder.Append(SPHttpUtility.UrlKeyValueEncode(((Control)(object)this).Context.Request.RawUrl));
		SPUtility.TransferToErrorPage((string)((TemplateControl)this).GetGlobalResourceObject("dlcpolicy", "expirationconfigerror_listpolicydisallowed"), (string)((TemplateControl)this).GetGlobalResourceObject("dlcpolicy", "expirationconfigerror_listpolicylink"), stringBuilder.ToString());
	}

	protected void Update()
	{
		//IL_001c: Unknown result type (might be due to invalid IL or missing references)
		if (!SPUtility.ValidateFormDigest())
		{
			throw new SPException((string)((TemplateControl)this).GetGlobalResourceObject("dlcpolicy", "ErrorSecurityValidationFailed"));
		}
		RetentionSettings retentionSettings = (RetentionSettings)PlaceholderCtrl.Controls[0];
		bool useListPolicy = retnPolicy.UseListPolicy;
		string description = retentionSettings.Description;
		if (bFolderPolicy)
		{
			if (useListPolicy)
			{
				retnPolicy.SetRetentionSchedule(folder.ServerRelativePath, retentionSettings.CustomData, description);
			}
		}
		else
		{
			bool flag = RBRetentionSrcList.Checked;
			retnPolicy.UseListPolicy = flag;
			if (flag)
			{
				retnPolicy.SetRetentionSchedule(retentionSettings.CustomData, description);
			}
		}
		retnPolicy.Update();
		TreeNav1.RefreshTree();
	}

	private void InitPageProperties()
	{
		//IL_00f2: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f8: Invalid comparison between Unknown and I4
		string text = CommonUtilities.ConcatUrls(((UnsecuredLayoutsPageBase)this).Web.ServerRelativeUrl, "/" + SPUtility.GetLayoutsFolder(((UnsecuredLayoutsPageBase)this).Web) + "/customizereport.aspx?Category=FilePlan&backtype=list&List=" + list.ID.ToString());
		if (bFolderPolicy)
		{
			PageTitle.Text = SPHttpUtility.HtmlEncode((string)((TemplateControl)this).GetGlobalResourceObject("dlcpolicy", "policyedit_title_folder"));
			NameAndDescription.Title = (string)((TemplateControl)this).GetGlobalResourceObject("dlcpolicy", "policyconfig_title_folder");
			InputControlDescription.Text = SPHttpUtility.NoEncode(string.Format(CultureInfo.CurrentUICulture, (string)((TemplateControl)this).GetGlobalResourceObject("dlcpolicy", "policyconfig_description_folder"), new object[1] { text }));
			retentionDescription = retnPolicy.GetScheduleDescription(folder.ServerRelativePath);
			return;
		}
		if ((int)list.BaseType == 1)
		{
			PageTitle.Text = SPHttpUtility.HtmlEncode((string)((TemplateControl)this).GetGlobalResourceObject("dlcpolicy", "policyedit_title_lb"));
			NameAndDescription.Title = (string)((TemplateControl)this).GetGlobalResourceObject("dlcpolicy", "policyconfig_title_lb");
			InputControlDescription.Text = SPHttpUtility.NoEncode(string.Format(CultureInfo.CurrentUICulture, SPHttpUtility.NoEncode((string)((TemplateControl)this).GetGlobalResourceObject("dlcpolicy", "policyconfig_description_lb")), new object[1] { text }));
		}
		else
		{
			PageTitle.Text = SPHttpUtility.HtmlEncode((string)((TemplateControl)this).GetGlobalResourceObject("dlcpolicy", "policyedit_title_list"));
			NameAndDescription.Title = (string)((TemplateControl)this).GetGlobalResourceObject("dlcpolicy", "policyconfig_title_list");
			InputControlDescription.Text = SPHttpUtility.NoEncode(string.Format(CultureInfo.CurrentUICulture, SPHttpUtility.NoEncode((string)((TemplateControl)this).GetGlobalResourceObject("dlcpolicy", "policyconfig_description_list")), new object[1] { text }));
		}
		retentionDescription = retnPolicy.GetScheduleDescription(list.RootFolder.ServerRelativePath);
	}
}
