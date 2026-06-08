using System;
using System.Security.Permissions;
using System.Web.UI;
using System.Web.UI.WebControls;
using Microsoft.SharePoint.Utilities;
using Microsoft.SharePoint.WebControls;

namespace Microsoft.SharePoint.Publishing.Internal.CodeBehind;

[PermissionSet(SecurityAction.Demand, Name = "FullTrust")]
public class AddSiteSourcePage : BasePublishingPage, IAddSourcePageView
{
	private const string HttpUriSchema = "http";

	private const string HttpsUriSchema = "https";

	protected Button btnSave;

	protected SPGridViewPager pager;

	protected SPGridView addSiteSourcesGridView;

	protected InputFormTextBox manualSiteUrlInput;

	protected SPPageStatusSetter pageStatus;

	private string pageErrorMsg;

	private bool isSite = true;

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

	public GridViewRowCollection Rows => ((GridView)(object)addSiteSourcesGridView).Rows;

	public EventHandler<GridViewRowEventArgs> SourceRowBound { get; set; }

	public string ManualSourceUrl => ((TextBox)(object)manualSiteUrlInput).Text;

	public int PageIndex => ((GridView)(object)addSiteSourcesGridView).PageIndex;

	public int PageSize => ((GridView)(object)addSiteSourcesGridView).PageSize;

	public string SearchFilter => null;

	protected override bool RequireSiteAdministrator => true;

	protected override void CreateChildControls()
	{
		((UnsecuredLayoutsPageBase)this).CreateChildControls();
		InitializeGridView();
	}

	protected override void OnLoad(EventArgs e)
	{
		base.OnLoad(e);
		sourceUrl = "ManageCatalogSources.aspx";
		isSite = true;
		pageDataAccess = new AddSourcePageDataAccess(this);
	}

	private void InitializeGridView()
	{
		((GridView)(object)addSiteSourcesGridView).RowDataBound += GridViewRowDataBound;
		ObjectDataSource objectDataSource = new ObjectDataSource();
		objectDataSource.ID = "AddSiteSourceObjectDataSource";
		objectDataSource.TypeName = "Microsoft.SharePoint.Publishing.Internal.CodeBehind.AddSourcePageDataAccess";
		objectDataSource.EnablePaging = true;
		objectDataSource.MaximumRowsParameterName = "numberOfRows";
		objectDataSource.StartRowIndexParameterName = "startRow";
		objectDataSource.SelectCountMethod = "GetCountFromCatalogDiscovery";
		objectDataSource.SelectMethod = "GetDataTableFromCatalogDiscovery";
		ObjectDataSource objectDataSource2 = objectDataSource;
		objectDataSource2.ObjectCreating += GridDataSourceObjectCreating;
		((Control)(object)this).Controls.Add(objectDataSource2);
		((Control)(object)addSiteSourcesGridView).EnableViewState = true;
		((BaseDataBoundControl)(object)addSiteSourcesGridView).DataSourceID = objectDataSource2.ID;
	}

	private void ValidateManualSiteUrl()
	{
		string text = ((TextBox)(object)manualSiteUrlInput).Text;
		if (string.IsNullOrEmpty(text))
		{
			return;
		}
		text = text.Trim();
		try
		{
			Uri uri = new Uri(text);
			if (uri.Scheme != "http" && uri.Scheme != "https")
			{
				PageErrorMsg = Resources.GetString("IBCatalogDiscoveryInvalidSiteUrl");
			}
		}
		catch (UriFormatException)
		{
			PageErrorMsg = Resources.GetString("IBCatalogDiscoveryInvalidSiteUrl");
		}
	}

	private void GridViewRowDataBound(object sender, GridViewRowEventArgs e)
	{
		if (SourceRowBound != null)
		{
			SourceRowBound(sender, e);
		}
	}

	private void GridDataSourceObjectCreating(object sender, ObjectDataSourceEventArgs e)
	{
		e.ObjectInstance = pageDataAccess;
	}

	protected void BtnSaveClick(object sender, EventArgs e)
	{
		//IL_0011: Unknown result type (might be due to invalid IL or missing references)
		if (!SPUtility.ValidateFormDigest())
		{
			throw new SPException(Resources.GetString("ErrorSecurityValidationFailed"));
		}
		ValidateManualSiteUrl();
		if (PageErrorMsg == null && pageDataAccess.AddSourcesToCatalogConfig())
		{
			SPUtility.Redirect(sourceUrl, (SPRedirectFlags)21, ((Control)(object)this).Context);
		}
	}
}
