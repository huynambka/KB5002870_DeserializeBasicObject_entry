using System.Collections;
using System.Data;
using System.IO;
using System.Security.Permissions;
using System.Web;
using System.Web.UI;
using Microsoft.Office.Server.Diagnostics;

namespace Microsoft.SharePoint.Publishing.Internal.WebControls;

[PermissionSet(SecurityAction.Demand, Name = "FullTrust")]
public class SMContainerDataSourceView : SMDataSourceView
{
	internal SMContainerDataSourceView(SMDataSource owner, string name, HttpContext context)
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
		ULS.SendTraceTag(828995954u, ULSCat.msoulscat_CMS_SiteManagement, ULSTraceLevel.Verbose, "SMContainerDataSourceView.ExecuteSelect - called {0} times; args: SortExpression='{1}' StartRowIndex='{2}' RetrievTotalRowCount='{3}'", data);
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
		string text2 = base.OwnerDataSource.PopulateContainerDataSet();
		if (text2 == null)
		{
			ULS.SendTraceTag(828995955u, ULSCat.msoulscat_CMS_SiteManagement, ULSTraceLevel.Unexpected, "SMContainerDataSourceView.ExecuteSelect: dataindex is null", null);
			throw new InvalidDataException(Resources.GetString("SMDataTableIsNull"));
		}
		DataTable dataTable = base.OwnerDataSource[text2];
		if (dataTable == null)
		{
			ULS.SendTraceTag(828995956u, ULSCat.msoulscat_CMS_SiteManagement, ULSTraceLevel.Unexpected, "SMContainerDataSourceView.ExecuteSelect: DataTable with name {0} is null", base.Name);
			throw new InvalidDataException(Resources.GetString("SMDataTableIsNull"));
		}
		return SMFilteredDataSetHelper.CreateFilteredDataView(dataTable, base.OwnerDataSource.SortExpression, base.OwnerDataSource.FilterExpression, base.OwnerDataSource.FilterParameters.GetValues(base.CurrentContext, base.OwnerDataSource));
	}
}
