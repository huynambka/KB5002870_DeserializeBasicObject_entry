using System.Collections;
using System.Data;
using System.Security.Permissions;
using System.Web;
using System.Web.UI;
using Microsoft.Office.Server.Diagnostics;

namespace Microsoft.SharePoint.Publishing.Internal.WebControls;

[PermissionSet(SecurityAction.Demand, Name = "FullTrust")]
public class SMViewRelatedDataSourceView : SMDataSourceView
{
	public override bool CanPage => false;

	public string PagingInformation
	{
		get
		{
			return base.ViewState["PagingInfo"] as string;
		}
		set
		{
			base.ViewState["PagingInfo"] = value;
		}
	}

	public override bool CanSort => true;

	public override bool CanRetrieveTotalRowCount => false;

	internal SMViewRelatedDataSourceView(SMDataSource owner, string name, HttpContext context)
		: base(owner, name, context)
	{
	}

	public override IEnumerable Select(DataSourceSelectArguments arguments)
	{
		return ExecuteSelect(arguments);
	}

	protected override IEnumerable ExecuteSelect(DataSourceSelectArguments arguments)
	{
		if (!base.OwnerDataSource.IsConfigured)
		{
			return null;
		}
		string text = (arguments.RetrieveTotalRowCount ? "true" : "false");
		object[] data = new object[4]
		{
			checked(++base.NumberOfDataBinds),
			arguments.SortExpression,
			arguments.StartRowIndex,
			text
		};
		ULS.SendTraceTag(828995960u, ULSCat.msoulscat_CMS_SiteManagement, ULSTraceLevel.Verbose, "SMRelatedItemsDataSourceVew.ExecuteSelect - called {0} times; args: SortExpression='{1}' StartRowIndex='{2}' RetrievTotalRowCount='{3}'", data);
		if (base.CancelSorting || !IsDefinedColumn(base.OwnerDataSource.SortExpression))
		{
			base.OwnerDataSource.SortExpression = string.Empty;
		}
		if (!string.IsNullOrEmpty(base.OwnerDataSource.SortExpression) && base.OwnerDataSource.SortDirection.Equals("DESC"))
		{
			base.OwnerDataSource.SortExpression = base.OwnerDataSource.SortExpression + " " + base.OwnerDataSource.SortDirection;
		}
		base.OwnerDataSource.FilterExpression = GenerateFilterExpression(base.OwnerDataSource.FilterParameters);
		arguments.AddSupportedCapabilities(DataSourceCapabilities.Sort);
		arguments.RaiseUnsupportedCapabilitiesError(this);
		string text2 = base.OwnerDataSource.PopulateViewRelatedDataSet(arguments);
		if (text2 == null)
		{
			ULS.SendTraceTag(828995961u, ULSCat.msoulscat_CMS_SiteManagement, ULSTraceLevel.Unexpected, "SMRelatedItemsDataSourceVew.ExecuteSelect: dataindex is null", null);
			return null;
		}
		if (arguments.StartRowIndex > 0)
		{
			base.OwnerDataSource.MaxRows = arguments.MaximumRows;
			base.OwnerDataSource.StartRowIndex = arguments.StartRowIndex;
		}
		DataTable dataTable = base.OwnerDataSource[text2];
		if (dataTable == null)
		{
			ULS.SendTraceTag(828995962u, ULSCat.msoulscat_CMS_SiteManagement, ULSTraceLevel.Unexpected, "SMRelatedItemsDataSourceVew.ExecuteSelect: DataTable with name {0} is null", base.Name);
			return null;
		}
		return SMFilteredDataSetHelper.CreateFilteredDataView(dataTable, arguments.SortExpression, base.OwnerDataSource.FilterExpression, base.OwnerDataSource.FilterParameters.GetValues(base.CurrentContext, base.OwnerDataSource));
	}
}
