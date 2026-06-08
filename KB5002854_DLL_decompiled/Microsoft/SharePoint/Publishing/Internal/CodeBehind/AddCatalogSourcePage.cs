using System;
using System.Data;
using System.Globalization;
using System.Security.Permissions;
using System.Web.UI;
using System.Web.UI.HtmlControls;
using System.Web.UI.WebControls;
using Microsoft.SharePoint.Utilities;
using Microsoft.SharePoint.WebControls;

namespace Microsoft.SharePoint.Publishing.Internal.CodeBehind;

[PermissionSet(SecurityAction.Demand, Name = "FullTrust")]
public class AddCatalogSourcePage : BasePublishingPage, IAddSourcePageView
{
	private const string LinkId = "connectCatalog";

	internal const string ConnectionPageFormat = "CatalogSource.aspx?id={0}&name={1}";

	protected SPGridViewPager pager;

	protected SPGridView addCatalogSourcesGridView;

	protected SPPageStatusSetter pageStatus;

	protected InputFormTextBox searchResultsFilterInput;

	private string pageErrorMsg;

	private bool isSite;

	private AddSourcePageDataAccess pageDataAccess;

	protected string sourceUrl;

	public string PageErrorMsg
	{
		get
		{
			return pageErrorMsg;
		}
		set
		{
			pageErrorMsg = value;
			pageStatus.AddStatus("", value, (SPPageStatusColor)3);
		}
	}

	public bool IsSite => isSite;

	public GridViewRowCollection Rows => ((GridView)(object)addCatalogSourcesGridView).Rows;

	public EventHandler<GridViewRowEventArgs> SourceRowBound { get; set; }

	public string ManualSourceUrl => null;

	public int PageIndex => ((GridView)(object)addCatalogSourcesGridView).PageIndex;

	public int PageSize => ((GridView)(object)addCatalogSourcesGridView).PageSize;

	public string SearchFilter => ((TextBox)(object)searchResultsFilterInput).Text;

	protected override SPBasePermissions RightsRequired => (SPBasePermissions)1107296256;

	protected override void CreateChildControls()
	{
		((UnsecuredLayoutsPageBase)this).CreateChildControls();
		InitializeGridView();
	}

	protected override void OnLoad(EventArgs e)
	{
		base.OnLoad(e);
		sourceUrl = "ManageCatalogSources.aspx";
		isSite = false;
		if (!((Page)(object)this).IsPostBack)
		{
			((TextBox)(object)searchResultsFilterInput).Text = ((Page)(object)this).Request.QueryString["keyword"];
			pageStatus.AddStatus(Resources.GetString("IBCatalogDiscoveryAddCatalogSourceWarningTitle"), Resources.GetString("IBCatalogDiscoveryAddCatalogSourceWarningText"), (SPPageStatusColor)2);
		}
		pageDataAccess = new AddSourcePageDataAccess(this);
	}

	private void InitializeGridView()
	{
		((GridView)(object)addCatalogSourcesGridView).RowDataBound += GridViewRowDataBound;
		ObjectDataSource objectDataSource = new ObjectDataSource();
		objectDataSource.ID = "AddCatalogSourceObjectDataSource";
		objectDataSource.MaximumRowsParameterName = "numberOfRows";
		objectDataSource.StartRowIndexParameterName = "startRow";
		objectDataSource.SelectCountMethod = "GetCountFromCatalogDiscovery";
		objectDataSource.TypeName = "Microsoft.SharePoint.Publishing.Internal.CodeBehind.AddSourcePageDataAccess";
		objectDataSource.EnablePaging = true;
		objectDataSource.SelectMethod = "GetDataTableFromCatalogDiscovery";
		ObjectDataSource objectDataSource2 = objectDataSource;
		objectDataSource2.ObjectCreating += GridDataSourceObjectCreating;
		((Control)(object)this).Controls.Add(objectDataSource2);
		((Control)(object)addCatalogSourcesGridView).EnableViewState = true;
		((BaseDataBoundControl)(object)addCatalogSourcesGridView).DataSourceID = objectDataSource2.ID;
	}

	private void GridDataSourceObjectCreating(object sender, ObjectDataSourceEventArgs e)
	{
		e.ObjectInstance = pageDataAccess;
	}

	private void GridViewRowDataBound(object sender, GridViewRowEventArgs e)
	{
		if (e.Row.RowType != DataControlRowType.DataRow)
		{
			return;
		}
		HtmlAnchor htmlAnchor = (HtmlAnchor)e.Row.FindControl("connectCatalog");
		if (htmlAnchor != null)
		{
			DataRowView dataRowView = (DataRowView)e.Row.DataItem;
			string text = dataRowView[AddSourcePageDataAccess.ID].ToString();
			string text2 = dataRowView[AddSourcePageDataAccess.Url] as string;
			CatalogConnectionSettings catalogConnectionSettings = pageDataAccess.ConnectedCatalogs.GetCatalogConnectionSettings(text2);
			if (catalogConnectionSettings != null)
			{
				htmlAnchor.Disabled = true;
				htmlAnchor.Attributes.Add("onClick", "return false;");
				htmlAnchor.Style.Add(HtmlTextWriterStyle.Color, "gray");
				htmlAnchor.InnerHtml = SPHttpUtility.HtmlEncode(catalogConnectionSettings.ConnectedWebServerRelativeUrl);
			}
			else
			{
				string hRef = string.Format(CultureInfo.InvariantCulture, "CatalogSource.aspx?id={0}&name={1}", new object[2]
				{
					SPHttpUtility.UrlKeyValueEncode(text),
					SPHttpUtility.UrlKeyValueEncode(text2)
				});
				htmlAnchor.HRef = hRef;
			}
		}
	}

	protected void FilterButtonOnClick(object sender, EventArgs e)
	{
		string searchFilter = SearchFilter;
		if (searchFilter != null)
		{
			searchFilter = searchFilter.Trim();
			if (!string.IsNullOrEmpty(searchFilter))
			{
				sourceUrl = "AddCatalogSource.aspx?keyword=" + SPHttpUtility.HtmlEncode(searchFilter);
			}
			else
			{
				sourceUrl = "AddCatalogSource.aspx";
			}
			SPUtility.Redirect(sourceUrl, (SPRedirectFlags)21, ((Control)(object)this).Context);
		}
	}
}
