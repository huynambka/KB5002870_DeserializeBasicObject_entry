using System;
using System.Collections.Generic;
using System.Globalization;
using System.Web.UI;
using System.Web.UI.HtmlControls;
using System.Web.UI.WebControls;
using Microsoft.Office.DocumentManagement.Internal;
using Microsoft.SharePoint;
using Microsoft.SharePoint.Flighting;
using Microsoft.SharePoint.Flighting.Runtime;
using Microsoft.SharePoint.Utilities;
using Microsoft.SharePoint.WebControls;

namespace Microsoft.Office.Server.Discovery.CodeBehind;

public class ExportPage : LayoutsPageBase
{
	internal const string SelectedItemsQueryStringName = "selectedItems";

	internal const char SelectedItemsDelimiter = '|';

	private const int MaxLength = 300;

	protected Literal dlgTitleLiteral;

	protected Literal windowTitleLiteral;

	protected Literal nameDisplayName;

	protected Literal estimatedItemsDisplayName;

	protected Literal estimatedSizeDisplayName;

	protected Literal exportPageFinePrint;

	protected Literal exportQueriesHeader;

	protected Literal exportStatisticsHeader;

	protected Literal queriesNameHeaderName;

	protected Literal queriesQueryHeaderName;

	protected Literal exportOptionsHeader;

	protected Literal exportOptionsDescription;

	protected TextBox nameTextBox;

	protected CheckBox deduplicateCheckbox;

	protected CheckBox rightsManagementCheckBox;

	protected CheckBox versionsCheckBox;

	protected Label estimatedItemsLiteral;

	protected Label estimatedSizeLiteral;

	protected HiddenField estimatedItemsHidden;

	protected HiddenField estimatedSizeHidden;

	protected CheckBox nonSearchedItemsCheckBox;

	protected PlaceHolder ListFormWebPartPlaceHolder;

	protected Button btnOK;

	protected Button btnUpdate;

	protected HtmlTable newformtable;

	protected HtmlTable newquerytable;

	protected HtmlGenericControl validExportContent;

	protected HtmlGenericControl invalidExportContent;

	protected Literal invalidExportMessage;

	private int selectedQueriesCount;

	private bool disableSearchOnSingleQueryExport;

	private bool FieldsValid
	{
		get
		{
			if (((Page)this).IsValid)
			{
				if (string.IsNullOrEmpty(nameTextBox.Text))
				{
					return false;
				}
				return true;
			}
			return false;
		}
	}

	protected override void OnLoad(EventArgs e)
	{
		if (!((Control)(object)this).Page.IsPostBack)
		{
			dlgTitleLiteral.Text = SPUtility.GetLocalizedString("$Resources:dlccore,EDiscoveryExportsNewItem;", (string)null, (uint)CultureInfo.CurrentUICulture.LCID);
			windowTitleLiteral.Text = SPUtility.GetLocalizedString("$Resources:dlccore,EDiscoveryExportsNewItem;", (string)null, (uint)CultureInfo.CurrentUICulture.LCID);
			exportOptionsHeader.Text = SPUtility.GetLocalizedString("$Resources:dlccore,EDiscoveryExportOptionsHeader;", (string)null, (uint)CultureInfo.CurrentUICulture.LCID);
			exportOptionsDescription.Text = SPUtility.GetLocalizedString("$Resources:dlccore,EDiscoveryExportOptionsDescription;", (string)null, (uint)CultureInfo.CurrentUICulture.LCID);
			nameDisplayName.Text = SPUtility.GetLocalizedString("$Resources:dlccore,DlcFieldDisplayName_EDiscoveryName;", (string)null, (uint)CultureInfo.CurrentUICulture.LCID);
			deduplicateCheckbox.Text = SPUtility.GetLocalizedString("$Resources:dlccore,DlcFieldDisplayName_EDiscoveryExportStructureDescription;", (string)null, (uint)CultureInfo.CurrentUICulture.LCID);
			rightsManagementCheckBox.Text = SPUtility.GetLocalizedString("$Resources:dlccore,DlcFieldDisplayName_EDiscoveryRightsManagementDescription;", (string)null, (uint)CultureInfo.CurrentUICulture.LCID);
			versionsCheckBox.Text = SPUtility.GetLocalizedString("$Resources:dlccore,DlcFieldDisplayName_EDiscoveryVersionsDescription;", (string)null, (uint)CultureInfo.CurrentUICulture.LCID);
			exportStatisticsHeader.Text = SPUtility.GetLocalizedString("$Resources:dlccore,EDiscoveryExportStatisticsHeader;", (string)null, (uint)CultureInfo.CurrentUICulture.LCID);
			estimatedItemsDisplayName.Text = SPUtility.GetLocalizedString("$Resources:dlccore,EDiscoveryExportItemLabel;", (string)null, (uint)CultureInfo.CurrentUICulture.LCID);
			estimatedItemsLiteral.Text = string.Empty;
			estimatedSizeDisplayName.Text = SPUtility.GetLocalizedString("$Resources:dlccore,EDiscoveryExportSizeLabel;", (string)null, (uint)CultureInfo.CurrentUICulture.LCID);
			estimatedSizeLiteral.Text = string.Empty;
			nonSearchedItemsCheckBox.Text = SPUtility.GetLocalizedString("$Resources:dlccore,DlcFieldDisplayName_EDiscoveryNonSearchedItemsDescription;", (string)null, (uint)CultureInfo.CurrentUICulture.LCID);
			exportPageFinePrint.Text = SPUtility.GetLocalizedString("$Resources:dlccore,EDiscoveryExportPageFinePrint;", (string)null, (uint)CultureInfo.CurrentUICulture.LCID);
			exportQueriesHeader.Text = SPUtility.GetLocalizedString("$Resources:dlccore,EDiscoveryExportQueriesHeader;", (string)null, (uint)CultureInfo.CurrentUICulture.LCID);
			queriesNameHeaderName.Text = SPUtility.GetLocalizedString("$Resources:dlccore,DlcFieldDisplayName_EDiscoveryName;", (string)null, (uint)CultureInfo.CurrentUICulture.LCID);
			queriesQueryHeaderName.Text = SPUtility.GetLocalizedString("$Resources:dlccore,DlcFieldDisplayName_EDiscoveryQuery;", (string)null, (uint)CultureInfo.CurrentUICulture.LCID);
			disableSearchOnSingleQueryExport = DiscoveryHelper.IsFlightedFeatureEnabled(DiscoveryHelper.FlightedFeatures.DisableSearchOnSingleQueryExport);
			if (disableSearchOnSingleQueryExport)
			{
				btnUpdate.Text = SPUtility.GetLocalizedString("$Resources:dlccore,EDiscoveryExportPageUpdateStatistics;", (string)null, (uint)CultureInfo.CurrentUICulture.LCID);
				btnUpdate.OnClientClick = string.Concat("Discovery.SourcePickerControl.getExportStatistics('", btnUpdate.ClientID, "','", estimatedItemsLiteral.ClientID, "','", estimatedItemsHidden.ClientID, "','", estimatedSizeLiteral.ClientID, "','", estimatedSizeHidden.ClientID, "',\"", DiscoverySourceAdder.WebServiceUrl, "\",'", SPHttpUtility.EcmaScriptStringLiteralEncode(((Page)this).Request.QueryString["selectedItems"]), "'); return false");
			}
			else
			{
				btnUpdate.Visible = false;
			}
		}
		if (ContainsDLPFeature())
		{
			deduplicateCheckbox.Visible = false;
		}
		Case obj = new Case(((UnsecuredLayoutsPageBase)this).Web);
		HashSet<int> sources = new HashSet<int>();
		bool flag = obj.Sources.Count > 100 || obj.Sources.Count > 1500;
		int spCount = 0;
		int exCount = 0;
		string text = ((Page)this).Request.QueryString["selectedItems"];
		if (!string.IsNullOrEmpty(text))
		{
			char[] separator = new char[1] { '|' };
			string[] array = text.Split(separator);
			bool flag2 = true;
			selectedQueriesCount = array.Length;
			string[] array2 = array;
			foreach (string s in array2)
			{
				if (!int.TryParse(s, out var result) || !obj.TryGetSavedSearchById(result, out var savedSearch))
				{
					continue;
				}
				if (savedSearch.SearchEverythingOptions != SearchEverythingOptions.None)
				{
					if (!VariantConfiguration.IsExpFeatureToggleEnabled(SPContext.Current, ExpFeatureId.EDiscoverySearchEverythingSharePointExport))
					{
						invalidExportMessage.Text = SPUtility.GetLocalizedString("$Resources:dlccore,EDiscoveryExportSearchEverythingNotSupportedWarning;", (string)null, (uint)CultureInfo.CurrentUICulture.LCID);
						invalidExportContent.Attributes["class"] = "ms-show";
						validExportContent.Attributes["class"] = "ms-hide";
						break;
					}
					if (savedSearch.SearchEverythingOptions != SearchEverythingOptions.Sharepoint)
					{
						invalidExportMessage.Text = SPUtility.GetLocalizedString("$Resources:dlccore,EDiscoveryExportExchangeSearchEverythingNotSupportedWarning;", (string)null, (uint)CultureInfo.CurrentUICulture.LCID);
						invalidExportContent.Attributes["class"] = "ms-show";
						validExportContent.Attributes["class"] = "ms-hide";
						break;
					}
				}
				else if (flag)
				{
					GetSourcesFromSavedSearch(savedSearch, ref sources, ref spCount, ref exCount);
					if (spCount > 100 || exCount > 1500)
					{
						invalidExportMessage.Text = SPUtility.GetLocalizedString("$Resources:dlccore,EDiscoveryExportTooManySourcesWarning;", (string)null, (uint)CultureInfo.CurrentUICulture.LCID);
						invalidExportContent.Attributes["class"] = "ms-show";
						validExportContent.Attributes["class"] = "ms-hide";
						break;
					}
				}
				HtmlTableRow htmlTableRow = new HtmlTableRow();
				HtmlTableCell htmlTableCell = new HtmlTableCell();
				HtmlAnchor htmlAnchor = new HtmlAnchor();
				htmlAnchor.HRef = savedSearch.Item.Web.Url + "/" + savedSearch.Item.ParentList.Forms[(PAGETYPE)4].Url + "?ID=" + ((SPItem)savedSearch.Item).ID.ToString(CultureInfo.InvariantCulture);
				htmlAnchor.Target = "_blank";
				htmlAnchor.InnerText = savedSearch.Name;
				htmlTableCell.Controls.Add(htmlAnchor);
				htmlTableCell.Attributes.Add("class", "ms-formlabel discovery-export-queries-left");
				htmlTableRow.Cells.Add(htmlTableCell);
				HtmlTableCell htmlTableCell2 = new HtmlTableCell();
				string text2 = savedSearch.Query;
				if (!string.IsNullOrEmpty(text2) && text2.Length > 300)
				{
					text2 = text2.Substring(0, 300) + SPUtility.GetLocalizedString("$Resources:dlccore,EDiscoveryExportEllipsis;", (string)null, (uint)CultureInfo.CurrentUICulture.LCID);
				}
				htmlTableCell2.InnerText = text2;
				htmlTableRow.Cells.Add(htmlTableCell2);
				newquerytable.Rows.Add(htmlTableRow);
				if (flag2 && !((Page)this).IsPostBack && selectedQueriesCount == 1)
				{
					flag2 = false;
					nameTextBox.Text = savedSearch.Name;
					if (disableSearchOnSingleQueryExport)
					{
						Label label = estimatedItemsLiteral;
						string text3 = (estimatedItemsHidden.Value = savedSearch.ItemCount.ToString(SPContext.Current.Web.UICulture));
						label.Text = text3;
						estimatedSizeHidden.Value = (savedSearch.TotalSize * 1048576.0).ToString(SPContext.Current.Web.UICulture);
						estimatedSizeLiteral.Text = DiscoveryHelper.FormatSize(savedSearch.TotalSize);
					}
				}
			}
		}
		((LayoutsPageBase)this).OnLoad(e);
	}

	private static void GetSourcesFromSavedSearch(SavedSearch search, ref HashSet<int> sources, ref int spCount, ref int exCount)
	{
		switch (search.SourceManagement)
		{
		case SourceManagementType.AllContent:
		{
			foreach (Source source2 in search.ParentCase.Sources)
			{
				if (!sources.Contains(source2.ItemId))
				{
					sources.Add(source2.ItemId);
					if (source2.IsLocation)
					{
						spCount++;
					}
					else
					{
						exCount++;
					}
				}
			}
			break;
		}
		case SourceManagementType.Source:
		{
			foreach (int sourceId in search.SourceIds)
			{
				if (sources.Contains(sourceId))
				{
					continue;
				}
				if (search.ParentCase.TryGetSourceById(sourceId, out var source))
				{
					if (source.IsLocation)
					{
						spCount++;
					}
					else
					{
						exCount++;
					}
				}
				sources.Add(sourceId);
			}
			break;
		}
		case SourceManagementType.SourceGroup:
		{
			foreach (int sourceGroupId in search.SourceGroupIds)
			{
				if (!search.ParentCase.TryGetSourceGroupById(sourceGroupId, out var sourceGroup))
				{
					continue;
				}
				foreach (Source source3 in sourceGroup.Sources)
				{
					if (!sources.Contains(source3.ItemId))
					{
						sources.Add(source3.ItemId);
						if (source3.IsLocation)
						{
							spCount++;
						}
						else
						{
							exCount++;
						}
					}
				}
			}
			break;
		}
		}
	}

	protected override void OnPreRender(EventArgs e)
	{
		ScriptLink.RegisterScriptAfterUI(((Control)(object)this).Page, "EDiscovery.SourcePickerControl.js", false);
		ScriptLink.RegisterOnDemand(((Control)(object)this).Page, "Discovery.Resources.resx", false);
		if (!((Control)(object)this).Page.IsPostBack && (!disableSearchOnSingleQueryExport || selectedQueriesCount > 1))
		{
			string text = "EDiscoverySourcePickerControlIncludeOnce";
			SPPageContentManager.RegisterStartupScript(((Control)(object)this).Page, ((object)this).GetType(), text, GetJavascriptBlock());
		}
		((UnsecuredLayoutsPageBase)this).OnPreRender(e);
	}

	protected override void OnInit(EventArgs e)
	{
		((SPSecurableObject)SPContext.Current.Web).CheckPermissions((SPBasePermissions)4);
		((UnsecuredLayoutsPageBase)this).OnInit(e);
	}

	public void CancelBtn_Click(object sender, EventArgs e)
	{
		CloseFormOnReturn(null);
	}

	public void OKBtn_Click(object sender, EventArgs e)
	{
		if (!FieldsValid)
		{
			return;
		}
		Case obj = new Case(((UnsecuredLayoutsPageBase)this).Web);
		Export export = obj.CreateExport();
		export.Name = nameTextBox.Text;
		if (double.TryParse(estimatedItemsHidden.Value, out var result))
		{
			export.EstimatedItems = result;
		}
		else
		{
			export.EstimatedItems = 0.0;
		}
		if (double.TryParse(estimatedSizeHidden.Value, out result))
		{
			export.EstimatedSize = result / 1048576.0;
		}
		else
		{
			export.EstimatedSize = 0.0;
		}
		export.ExportStructure = deduplicateCheckbox.Checked;
		export.IncludeVersions = versionsCheckBox.Checked;
		export.RightsManagement = rightsManagementCheckBox.Checked;
		export.IncludeNonSearchableItems = nonSearchedItemsCheckBox.Checked;
		string text = ((Page)this).Request.QueryString["selectedItems"];
		if (!string.IsNullOrEmpty(text))
		{
			char[] separator = new char[1] { '|' };
			string[] array = text.Split(separator);
			string[] array2 = array;
			foreach (string s in array2)
			{
				if (int.TryParse(s, out var result2) && obj.TryGetSavedSearchById(result2, out var savedSearch))
				{
					export.AddSearch(savedSearch);
				}
			}
		}
		export.Update();
		CloseFormOnReturn(export);
	}

	private void CloseFormOnReturn(Export newExport)
	{
		if (((UnsecuredLayoutsPageBase)this).IsDialogMode)
		{
			ScriptLink.RegisterOnDemand(((Control)(object)this).Page, "SP.UI.Dialog.js", false);
			SPPageContentManager.RegisterStartupScript(((Control)(object)this).Page, ((Control)(object)this).Page.GetType(), "__closeCurrentDialog", "var closeCurrentDialog = function() \r\n                    { var results = {};\r\n                      results['redirectLink'] = '" + EcmCommonUrls.GetServerRelativeUrl(SPContext.Current.Web, EcmCommonUrls.Id.EDiscoveryExportsList) + "';SP.UI.ModalDialog.get_childDialog().set_returnValue(results);\r\n                      SP.UI.ModalDialog.get_childDialog().close(SP.UI.DialogResult.OK);\r\n                    }\r\n                    SP.SOD.executeFunc('sp.ui.dialog.js', 'SP.UI.ModalDialog.showModalDialog', closeCurrentDialog);");
		}
		else if (newExport != null)
		{
			SPUtility.Redirect("ExportDownload.aspx?List=" + EcmCommonUrls.GetList(SPContext.Current.Web, EcmCommonUrls.Id.EDiscoveryExportsList).ID.ToString() + "&ID=" + newExport.ItemId.ToString(CultureInfo.InvariantCulture), (SPRedirectFlags)5, ((Control)(object)this).Context);
		}
		else
		{
			SPUtility.Redirect(EcmCommonUrls.GetServerRelativeUrl(SPContext.Current.Web, EcmCommonUrls.Id.EDiscoveryExportsList), (SPRedirectFlags)1, ((Control)(object)this).Context);
		}
	}

	private string GetJavascriptBlock()
	{
		return string.Concat("function markEDiscoveryLoaded ()\r\n            {\r\n                Discovery.SourcePickerControl.getExportStatistics('", btnUpdate.ClientID, "','", estimatedItemsLiteral.ClientID, "','", estimatedItemsHidden.ClientID, "','", estimatedSizeLiteral.ClientID, "','", estimatedSizeHidden.ClientID, "',\"", DiscoverySourceAdder.WebServiceUrl, "\",'", SPHttpUtility.EcmaScriptStringLiteralEncode(((Page)this).Request.QueryString["selectedItems"]), "');\r\n            }\r\n            function loadEDiscovery()\r\n            {\r\n                EnsureScript('EDiscovery.SourcePickerControl.js', typeof(EDiscovery), null);\r\n                ExecuteOrDelayUntilScriptLoaded(markEDiscoveryLoaded, 'EDiscovery.SourcePickerControl.js');\r\n            }\r\n            var app = Sys.Application;\r\n            app.add_load(loadEDiscovery);\r\n                    ");
	}

	private bool ContainsDLPFeature()
	{
		SPWeb contextWeb = SPControl.GetContextWeb(((Control)(object)this).Context);
		if (contextWeb != null)
		{
			return null != contextWeb.Features[DlcFeatureIds.EDiscoveryDataLossPrevention];
		}
		return false;
	}
}
