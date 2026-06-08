using System.Collections;
using System.Data;
using System.IO;
using System.Security.Permissions;
using System.Web;
using System.Web.UI;
using Microsoft.Office.Server.Diagnostics;

namespace Microsoft.SharePoint.Publishing.Internal.WebControls;

[PermissionSet(SecurityAction.Demand, Name = "FullTrust")]
public class SMPictureLibraryDataSourceView : SMDataSourceView
{
	public override bool CanPage => true;

	public override bool CanSort => true;

	public override bool CanRetrieveTotalRowCount => true;

	internal SMPictureLibraryDataSourceView(SMDataSource owner, string name, HttpContext context)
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
		ULS.SendTraceTag(846674276u, ULSCat.msoulscat_CMS_SiteManagement, ULSTraceLevel.Verbose, "SMPictureLibraryDataSourceView.ExecuteSelect - called {0} times; args: SortExpression='{1}' StartRowIndex='{2}' RetrieveTotalRowCount='{3}'", data);
		if (base.CancelSorting || !IsDefinedColumn(base.OwnerDataSource.SortExpression))
		{
			base.OwnerDataSource.SortExpression = string.Empty;
		}
		base.OwnerDataSource.SortExpression = GenerateCamlSortExpression(base.OwnerDataSource.SortExpression, base.OwnerDataSource.SortDirection);
		base.OwnerDataSource.FilterExpression = GenerateCamlFilterExpression(base.OwnerDataSource.FilterParameters);
		arguments.AddSupportedCapabilities(DataSourceCapabilities.Sort);
		arguments.AddSupportedCapabilities(DataSourceCapabilities.Page);
		arguments.AddSupportedCapabilities(DataSourceCapabilities.RetrieveTotalRowCount);
		arguments.RaiseUnsupportedCapabilitiesError(this);
		if (arguments.StartRowIndex == 0)
		{
			base.OwnerDataSource.PagingInfoArray.Clear();
			base.OwnerDataSource.PageIndex = 0;
		}
		string text2 = base.OwnerDataSource.PopulatePictureLibraryDataSet(arguments);
		if (text2 == null)
		{
			ULS.SendTraceTag(846674277u, ULSCat.msoulscat_CMS_SiteManagement, ULSTraceLevel.Unexpected, "SMPictureLibraryDataSourceView.ExecuteSelect: dataindex is null", null);
			throw new InvalidDataException(Resources.GetString("SMDataTableIsNull"));
		}
		if (arguments.StartRowIndex > 0)
		{
			base.OwnerDataSource.MaxRows = arguments.MaximumRows;
			base.OwnerDataSource.StartRowIndex = arguments.StartRowIndex;
		}
		DataTable dataTable = base.OwnerDataSource[text2];
		if (dataTable == null)
		{
			ULS.SendTraceTag(846674278u, ULSCat.msoulscat_CMS_SiteManagement, ULSTraceLevel.Unexpected, "SMPictureLibraryDataSourceView.ExecuteSelect: DataTable with name {0} is null", base.Name);
			throw new InvalidDataException(Resources.GetString("SMDataTableIsNull"));
		}
		if (arguments.RetrieveTotalRowCount)
		{
			arguments.TotalRowCount = base.OwnerDataSource.TotalRowCount;
		}
		return new DataView(dataTable);
	}
}
