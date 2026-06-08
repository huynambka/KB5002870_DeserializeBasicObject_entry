using System;
using System.Collections.Generic;
using System.Globalization;
using System.Web.UI;
using System.Web.UI.HtmlControls;
using System.Web.UI.WebControls;
using Microsoft.Office.DocumentManagement.Internal;
using Microsoft.SharePoint;
using Microsoft.SharePoint.Utilities;
using Microsoft.SharePoint.WebControls;

namespace Microsoft.Office.Server.Discovery.CodeBehind;

public class ExportView : LayoutsPageBase
{
	private const int MaxLength = 300;

	protected Literal dlgTitleLiteral;

	protected Literal windowTitleLiteral;

	protected Literal nameDisplayName;

	protected Label nameLabel;

	protected Literal exportStructureDisplayDescription;

	protected Label exportStructureLabel;

	protected Literal rightsManagementDisplayDescription;

	protected Label rightsManagementLabel;

	protected Literal versionsDisplayDescription;

	protected Label versionsLabel;

	protected Literal exportStatusDisplayName;

	protected Label exportStatusLabel;

	protected Literal estimatedItemsDisplayName;

	protected Literal estimatedSizeDisplayName;

	protected Literal exportPageFinePrint;

	protected Literal nonSearchedItemsDisplayDescription;

	protected Label nonSearchedItemsLabel;

	protected Literal exportQueriesHeader;

	protected Button btnClose;

	protected Button btnUpdate;

	protected Literal exportOptionsHeader;

	protected Literal exportStatisticsHeader;

	protected Literal queriesNameHeaderName;

	protected Literal queriesQueryHeaderName;

	protected HtmlAnchor exportDownloadReport;

	protected HtmlAnchor exportDownloadResults;

	protected CheckBox deduplicateCheckbox;

	protected CheckBox rightsManagementCheckBox;

	protected CheckBox versionsCheckBox;

	protected Label estimatedItemsLiteral;

	protected Label estimatedSizeLiteral;

	protected CheckBox nonSearchedItemsCheckBox;

	protected PlaceHolder ListFormWebPartPlaceHolder;

	protected Button btnOK;

	protected HtmlTable newformtable;

	protected HtmlTable newquerytable;

	protected override void OnLoad(EventArgs e)
	{
		if (SPContext.Current.ListItem != null)
		{
			Export export = new Export(SPContext.Current.ListItem, Case.Current);
			if (export != null)
			{
				btnClose.Text = SPUtility.GetLocalizedString("$Resources:dlccore,EDiscoveryExportPageClose;", (string)null, (uint)CultureInfo.CurrentUICulture.LCID);
				btnUpdate.Text = SPUtility.GetLocalizedString("$Resources:dlccore,EDiscoveryExportPageUpdateStatistics;", (string)null, (uint)CultureInfo.CurrentUICulture.LCID);
				btnUpdate.Enabled = ((SPSecurableObject)SPContext.Current.Web).DoesUserHavePermissions((SPBasePermissions)4);
				btnUpdate.CssClass = "ms-floatRight";
				dlgTitleLiteral.Text = SPUtility.GetLocalizedString("$Resources:dlccore,EDiscoveryExportPageTitle;", (string)null, (uint)CultureInfo.CurrentUICulture.LCID);
				windowTitleLiteral.Text = SPUtility.GetLocalizedString("$Resources:dlccore,EDiscoveryExportPageTitle;", (string)null, (uint)CultureInfo.CurrentUICulture.LCID);
				exportOptionsHeader.Text = SPUtility.GetLocalizedString("$Resources:dlccore,EDiscoveryExportOptionsHeader;", (string)null, (uint)CultureInfo.CurrentUICulture.LCID);
				nameDisplayName.Text = SPUtility.GetLocalizedString("$Resources:dlccore,DlcFieldDisplayName_EDiscoveryName;", (string)null, (uint)CultureInfo.CurrentUICulture.LCID);
				nameLabel.Text = SPHttpUtility.HtmlEncode(export.Name);
				exportStructureDisplayDescription.Text = SPUtility.GetLocalizedString("$Resources:dlccore,DlcFieldDisplayName_EDiscoveryExportStructureDescription;", (string)null, (uint)CultureInfo.CurrentUICulture.LCID);
				exportStructureLabel.Text = GetYesOrNo(export.ExportStructure, SPContext.Current.Web);
				rightsManagementDisplayDescription.Text = SPUtility.GetLocalizedString("$Resources:dlccore,DlcFieldDisplayName_EDiscoveryRightsManagementDescription;", (string)null, (uint)CultureInfo.CurrentUICulture.LCID);
				rightsManagementLabel.Text = GetYesOrNo(export.RightsManagement, SPContext.Current.Web);
				versionsDisplayDescription.Text = SPUtility.GetLocalizedString("$Resources:dlccore,DlcFieldDisplayName_EDiscoveryVersionsDescription;", (string)null, (uint)CultureInfo.CurrentUICulture.LCID);
				versionsLabel.Text = GetYesOrNo(export.IncludeVersions, SPContext.Current.Web);
				exportStatusDisplayName.Text = SPUtility.GetLocalizedString("$Resources:dlccore,DlcFieldDisplayName_EDiscoveryExportStatus;", (string)null, (uint)CultureInfo.CurrentUICulture.LCID);
				exportStatusLabel.Text = SPHttpUtility.HtmlEncode(export.StatusAsString);
				exportStatisticsHeader.Text = SPUtility.GetLocalizedString("$Resources:dlccore,EDiscoveryExportStatisticsHeader;", (string)null, (uint)CultureInfo.CurrentUICulture.LCID);
				estimatedItemsDisplayName.Text = SPUtility.GetLocalizedString("$Resources:dlccore,EDiscoveryExportItemLabel;", (string)null, (uint)CultureInfo.CurrentUICulture.LCID);
				estimatedItemsLiteral.Text = export.EstimatedItems.ToString(SPContext.Current.Web.UICulture);
				estimatedSizeDisplayName.Text = SPUtility.GetLocalizedString("$Resources:dlccore,EDiscoveryExportSizeLabel;", (string)null, (uint)CultureInfo.CurrentUICulture.LCID);
				estimatedSizeLiteral.Text = DiscoveryHelper.FormatSize(export.EstimatedSize);
				exportPageFinePrint.Text = SPUtility.GetLocalizedString("$Resources:dlccore,EDiscoveryExportPageFinePrint;", (string)null, (uint)CultureInfo.CurrentUICulture.LCID);
				nonSearchedItemsDisplayDescription.Text = SPUtility.GetLocalizedString("$Resources:dlccore,DlcFieldDisplayName_EDiscoveryNonSearchedItemsDescription;", (string)null, (uint)CultureInfo.CurrentUICulture.LCID);
				nonSearchedItemsLabel.Text = GetYesOrNo(export.IncludeNonSearchableItems, SPContext.Current.Web);
				exportQueriesHeader.Text = SPUtility.GetLocalizedString("$Resources:dlccore,EDiscoveryExportQueriesHeader;", (string)null, (uint)CultureInfo.CurrentUICulture.LCID);
				queriesNameHeaderName.Text = SPUtility.GetLocalizedString("$Resources:dlccore,DlcFieldDisplayName_EDiscoveryName;", (string)null, (uint)CultureInfo.CurrentUICulture.LCID);
				queriesQueryHeaderName.Text = SPUtility.GetLocalizedString("$Resources:dlccore,DlcFieldDisplayName_EDiscoveryQuery;", (string)null, (uint)CultureInfo.CurrentUICulture.LCID);
				exportDownloadReport.InnerText = SPUtility.GetLocalizedString("$Resources:dlccore,EDiscoveryExportDownloadReportLink;", (string)null, (uint)CultureInfo.CurrentUICulture.LCID);
				exportDownloadReport.HRef = export.ResultLink;
				exportDownloadReport.Disabled = !((SPSecurableObject)SPContext.Current.Web).DoesUserHavePermissions((SPBasePermissions)6);
				exportDownloadResults.InnerText = SPUtility.GetLocalizedString("$Resources:dlccore,EDiscoveryExportDownloadResultsLink;", (string)null, (uint)CultureInfo.CurrentUICulture.LCID);
				exportDownloadResults.HRef = export.DownloadLink;
				exportDownloadResults.Disabled = !((SPSecurableObject)SPContext.Current.Web).DoesUserHavePermissions((SPBasePermissions)6);
				SPFieldLookupValueCollection queryLookupTyped = export.GetQueryLookupTyped();
				foreach (SPFieldLookupValue item in (List<SPFieldLookupValue>)(object)queryLookupTyped)
				{
					if (!export.ParentCase.TryGetSavedSearchById(item.LookupId, out var savedSearch))
					{
						continue;
					}
					HtmlTableRow htmlTableRow = null;
					HtmlTableCell htmlTableCell = null;
					HtmlTableCell htmlTableCell2 = null;
					HtmlAnchor htmlAnchor = null;
					try
					{
						htmlTableRow = new HtmlTableRow();
						htmlTableCell = new HtmlTableCell();
						htmlAnchor = new HtmlAnchor();
						htmlAnchor.HRef = savedSearch.Item.Web.Url + "/" + savedSearch.Item.ParentList.Forms[(PAGETYPE)4].Url + "?ID=" + item.LookupId.ToString(CultureInfo.InvariantCulture);
						htmlAnchor.Target = "_blank";
						htmlAnchor.InnerText = savedSearch.Name;
						htmlTableCell.Controls.Add(htmlAnchor);
						htmlTableCell.Attributes.Add("class", "ms-formlabel discovery-export-queries-left");
						htmlTableRow.Cells.Add(htmlTableCell);
						htmlTableCell2 = new HtmlTableCell();
						string text = savedSearch.Query;
						if (!string.IsNullOrEmpty(text) && text.Length > 300)
						{
							text = text.Substring(0, 300) + SPUtility.GetLocalizedString("$Resources:dlccore,EDiscoveryExportEllipsis;", (string)null, (uint)CultureInfo.CurrentUICulture.LCID);
						}
						htmlTableCell2.InnerText = text;
						htmlTableRow.Cells.Add(htmlTableCell2);
						newquerytable.Rows.Add(htmlTableRow);
					}
					finally
					{
						htmlTableRow?.Dispose();
						htmlTableCell?.Dispose();
						htmlAnchor?.Dispose();
						htmlTableCell2?.Dispose();
					}
				}
			}
		}
		((LayoutsPageBase)this).OnLoad(e);
	}

	protected override void OnPreRender(EventArgs e)
	{
		((UnsecuredLayoutsPageBase)this).OnPreRender(e);
	}

	protected override void OnInit(EventArgs e)
	{
		((SPSecurableObject)SPContext.Current.Web).CheckPermissions((SPBasePermissions)4096);
		((UnsecuredLayoutsPageBase)this).OnInit(e);
	}

	private static string GetYesOrNo(bool value, SPWeb web)
	{
		if (value)
		{
			return SPUtility.GetLocalizedString("$Resources:dlccore,export_YesValue", (string)null, web.Language);
		}
		return SPUtility.GetLocalizedString("$Resources:dlccore,export_NoValue", (string)null, web.Language);
	}

	public void UpdateStatistics(object sender, EventArgs e)
	{
		//IL_001c: Unknown result type (might be due to invalid IL or missing references)
		if (!SPUtility.ValidateFormDigest())
		{
			throw new SPException(SPResource.GetString(CultureInfo.CurrentCulture, "PageSecurityValidationFailed", new object[0]));
		}
		if (SPContext.Current.ListItem != null)
		{
			Export export = new Export(SPContext.Current.ListItem, Case.Current);
			if (export.PopulateSizeAndItemCountsViaSearch())
			{
				export.Update();
				estimatedItemsLiteral.Text = export.EstimatedItems.ToString(SPContext.Current.Web.UICulture);
				estimatedSizeLiteral.Text = DiscoveryHelper.FormatSize(export.EstimatedSize);
			}
		}
	}

	public void CloseBtn_Click(object sender, EventArgs e)
	{
		CloseFormOnReturn();
	}

	private void CloseFormOnReturn()
	{
		if (((UnsecuredLayoutsPageBase)this).IsDialogMode)
		{
			ScriptLink.RegisterOnDemand(((Control)(object)this).Page, "SP.UI.Dialog.js", false);
			SPPageContentManager.RegisterStartupScript(((Control)(object)this).Page, ((Control)(object)this).Page.GetType(), "__closeCurrentDialog", "var closeCurrentDialog = function() \r\n                    { var results = {};\r\n                      results['redirectLink'] = '" + EcmCommonUrls.GetServerRelativeUrl(SPContext.Current.Web, EcmCommonUrls.Id.EDiscoveryExportsList) + "';SP.UI.ModalDialog.get_childDialog().set_returnValue(results);\r\n                      SP.UI.ModalDialog.get_childDialog().close(SP.UI.DialogResult.OK);\r\n                    }\r\n                    SP.SOD.executeFunc('sp.ui.dialog.js', 'SP.UI.ModalDialog.showModalDialog', closeCurrentDialog);");
		}
		else
		{
			SPUtility.Redirect(EcmCommonUrls.GetServerRelativeUrl(SPContext.Current.Web, EcmCommonUrls.Id.EDiscoveryExportsList), (SPRedirectFlags)1, ((Control)(object)this).Context);
		}
	}
}
