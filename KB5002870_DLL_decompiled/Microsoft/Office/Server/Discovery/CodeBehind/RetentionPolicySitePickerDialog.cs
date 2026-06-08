using System;
using System.Data;
using System.Globalization;
using System.ServiceModel;
using System.Text.RegularExpressions;
using System.Web.UI;
using System.Web.UI.HtmlControls;
using System.Web.UI.WebControls;
using Microsoft.Office.CompliancePolicy.PolicyConfiguration;
using Microsoft.Office.CompliancePolicy.SharePoint;
using Microsoft.Office.Server.Search.Query;
using Microsoft.SharePoint;
using Microsoft.SharePoint.Publishing;
using Microsoft.SharePoint.Utilities;
using Microsoft.SharePoint.WebControls;

namespace Microsoft.Office.Server.Discovery.CodeBehind;

public class RetentionPolicySitePickerDialog : LayoutsPageBase
{
	private const string QueryText = "(Path:\"{0}\" OR Title:\"{0}\") AND contentclass=\"STS_Site\"";

	private const int RowsPerPage = 10;

	private const string RowSelectorClass = "rowSelectorClass";

	private static readonly Regex UrlRegex = new Regex("^(ht|f)tp(s?)\\:\\/\\/[0-9a-zA-Z]([-.\\w]*[0-9a-zA-Z])*(:(0-9)*)*(\\/?)([a-zA-Z0-9\\-\\.\\?\\,\\'\\/\\\\\\+&amp;%\\$#_]*)?$");

	private static readonly string PagingFormat = SPUtility.GetLocalizedString("$Resources:dlccore,RetentionSiteCollectionPickerPagingFormat;", (string)null, (uint)CultureInfo.CurrentUICulture.LCID);

	private int counter;

	protected HtmlTable searchResults;

	protected HtmlButton saveButton;

	protected HtmlAnchor searchLink;

	protected HtmlAnchor linkPrevPage;

	protected HtmlAnchor linkNextPage;

	protected HtmlInputText searchBox;

	protected Literal pagerText;

	protected HtmlGenericControl errorMessageSearch;

	protected HtmlGenericControl errorMessageValidation;

	protected HtmlGenericControl warningMessage;

	protected HtmlGenericControl pagingSection;

	protected HtmlGenericControl noItemsSection;

	protected HtmlInputHidden selectedSiteTitleField;

	protected HtmlInputHidden selectedSiteUrlField;

	protected HtmlInputHidden startRowField;

	protected HtmlInputHidden lastWarnedUrl;

	protected string dialogResult = "";

	private int StartRow
	{
		get
		{
			if (int.TryParse(startRowField.Value, out var result))
			{
				return result;
			}
			return 0;
		}
	}

	protected override void OnLoad(EventArgs e)
	{
		saveButton.ServerClick += saveButton_Click;
		searchLink.ServerClick += searchLink_ServerClick;
		linkPrevPage.ServerClick += linkPrevPage_ServerClick;
		linkNextPage.ServerClick += linkNextPage_ServerClick;
		pagingSection.Visible = false;
		HtmlGenericControl htmlGenericControl = warningMessage;
		HtmlGenericControl htmlGenericControl2 = errorMessageValidation;
		bool flag = (errorMessageSearch.EnableViewState = false);
		bool enableViewState = (htmlGenericControl2.EnableViewState = flag);
		htmlGenericControl.EnableViewState = enableViewState;
	}

	private void searchLink_ServerClick(object sender, EventArgs e)
	{
		PerformSearch();
	}

	private void linkNextPage_ServerClick(object sender, EventArgs e)
	{
		StepPage(10);
	}

	private void linkPrevPage_ServerClick(object sender, EventArgs e)
	{
		StepPage(-10);
	}

	private void StepPage(int delta)
	{
		int startRow = StartRow + delta;
		PerformSearch(startRow);
		startRowField.Value = startRow.ToString(CultureInfo.InvariantCulture);
	}

	private void PerformSearch()
	{
		PerformSearch(StartRow);
	}

	private void PerformSearch(int startRow)
	{
		//IL_004b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0051: Expected O, but got Unknown
		//IL_00bb: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c2: Expected O, but got Unknown
		string text = SPHttpUtility.HtmlEncode(searchBox.Value);
		if (string.IsNullOrEmpty(text) || text.Length < 2)
		{
			return;
		}
		if (!text.EndsWith("*", StringComparison.Ordinal))
		{
			text += "*";
		}
		int totalRows = 0;
		int num = 0;
		KeywordQuery val = new KeywordQuery(SPContext.Current.Site);
		try
		{
			((Query)val).RowLimit = 10;
			((Query)val).SourceId = Source.LocalSharePointSourceGuid;
			((Query)val).TrimDuplicates = false;
			((Query)val).QueryText = string.Format(CultureInfo.InvariantCulture, "(Path:\"{0}\" OR Title:\"{0}\") AND contentclass=\"STS_Site\"", new object[1] { text });
			((Query)val).StartRow = startRow;
			val.SelectProperties.Add("Path");
			val.SelectProperties.Add("Title");
			ResultTableCollection val2 = null;
			try
			{
				SearchExecutor val3 = new SearchExecutor();
				val2 = val3.ExecuteQuery((Query)(object)val);
			}
			catch (CommunicationException ex)
			{
				errorMessageSearch.InnerText = ex.Message;
				return;
			}
			foreach (ResultTable item2 in val2.Filter("TableType", KnownTableTypes.RelevantResults))
			{
				totalRows = item2.TotalRows;
				num = item2.RowCount;
				foreach (DataRow resultRow in item2.ResultRows)
				{
					ScopeDescription scopeDescription = new ScopeDescription();
					scopeDescription.title = (string)resultRow["Title"];
					scopeDescription.name = (string)resultRow["Path"];
					scopeDescription.description = (string)resultRow["Path"];
					ScopeDescription item = scopeDescription;
					searchResults.Rows.Add(CreateRow(item));
				}
			}
		}
		finally
		{
			((IDisposable)val)?.Dispose();
		}
		saveButton.Disabled = string.IsNullOrEmpty(selectedSiteUrlField.Value);
		SetPaging(startRow, totalRows, num);
		noItemsSection.Visible = num < 1;
	}

	private void SetPaging(int start, int totalRows, int rowsCount)
	{
		pagingSection.Visible = totalRows > 10;
		if (pagingSection.Visible)
		{
			linkPrevPage.Visible = start > 0;
			linkNextPage.Visible = start + rowsCount < totalRows;
			pagerText.Text = string.Format(CultureInfo.CurrentUICulture, PagingFormat, new object[3]
			{
				start + 1,
				start + rowsCount,
				totalRows
			});
		}
	}

	private HtmlTableRow CreateRow(ScopeDescription item)
	{
		HtmlTableRow htmlTableRow = new HtmlTableRow();
		HtmlTableCell htmlTableCell = new HtmlTableCell();
		string text = "url" + counter++.ToString(CultureInfo.InvariantCulture);
		string text2 = "titl" + counter++.ToString(CultureInfo.InvariantCulture);
		counter++;
		HtmlInputCheckBox htmlInputCheckBox = new HtmlInputCheckBox();
		htmlInputCheckBox.Checked = selectedSiteUrlField.Value == item.name;
		HtmlInputCheckBox htmlInputCheckBox2 = htmlInputCheckBox;
		htmlInputCheckBox2.Attributes["class"] = "rowSelectorClass";
		htmlInputCheckBox2.Attributes["onclick"] = "checkCell(this, \"" + text + "\", \"" + text2 + "\")";
		htmlTableCell.Controls.Add(htmlInputCheckBox2);
		htmlTableRow.Cells.Add(htmlTableCell);
		htmlTableRow.Cells.Add(new HtmlTableCell
		{
			InnerText = item.title,
			ID = text2,
			ClientIDMode = ClientIDMode.Static
		});
		htmlTableRow.Cells.Add(new HtmlTableCell
		{
			InnerText = item.name,
			ID = text,
			ClientIDMode = ClientIDMode.Static
		});
		return htmlTableRow;
	}

	private void saveButton_Click(object sender, EventArgs e)
	{
		if (ValidatePage(selectedSiteUrlField.Value))
		{
			ScopeDescription scopeDescription = new ScopeDescription();
			scopeDescription.description = selectedSiteUrlField.Value;
			scopeDescription.name = selectedSiteUrlField.Value;
			scopeDescription.title = selectedSiteTitleField.Value;
			string text = CommonUtilities.ToJson<ScopeDescription>(scopeDescription);
			((Page)this).Response.Clear();
			((Page)this).Response.Write("<script type=\"text/javascript\">frameElement.commonModalDialogClose(1, " + text + ");</script>");
			((Page)this).Response.End();
		}
		else
		{
			PerformSearch();
		}
	}

	private bool ValidatePage(string urlString)
	{
		Uri uri = null;
		try
		{
			uri = new Uri(SPHttpUtility.HtmlEncode(urlString));
		}
		catch (UriFormatException)
		{
			errorMessageValidation.InnerText = SPUtility.GetLocalizedString("$Resources:dlccore,RetentionSiteAssociationPickerIncorrectUrl;", (string)null, (uint)CultureInfo.CurrentUICulture.LCID);
			return false;
		}
		if (!(((Page)this).Request.QueryString["Scenario"] == "Dlp"))
		{
			AssociationType? associationStatus = GetAssociationStatus(uri);
			if (associationStatus.GetValueOrDefault() == AssociationType.SPSiteCollection && associationStatus.HasValue)
			{
				errorMessageValidation.InnerText = SPUtility.GetLocalizedString("$Resources:dlccore,RetentionSiteCollectionPickerSiteAssignmentAlreadyExists;", (string)null, (uint)CultureInfo.CurrentUICulture.LCID);
				return false;
			}
			AssociationType? associationStatus2 = GetAssociationStatus(uri);
			if (associationStatus2 == AssociationType.SPTemplate && associationStatus2.HasValue && lastWarnedUrl.Value != urlString)
			{
				lastWarnedUrl.Value = urlString;
				warningMessage.InnerText = SPUtility.GetLocalizedString("$Resources:dlccore,RetentionSiteCollectionPickerTemplateAssignmentAlreadyExists;", (string)null, (uint)CultureInfo.CurrentUICulture.LCID);
				return false;
			}
		}
		return true;
	}

	private static AssociationType? GetAssociationStatus(Uri url)
	{
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		//IL_001c: Expected O, but got Unknown
		using SPPolicyStore sPPolicyStore = new SPPolicyStore(SPContext.Current.Web);
		SPSite val = new SPSite(url.ToString());
		try
		{
			using SPSiteComplianceItemContainer container = new SPSiteComplianceItemContainer(val);
			if (!(sPPolicyStore.GetAssociationForContainerOrTemplate(container) is SPPolicyAssociation sPPolicyAssociation))
			{
				return null;
			}
			return sPPolicyAssociation.AssociationType;
		}
		finally
		{
			((IDisposable)val)?.Dispose();
		}
	}
}
