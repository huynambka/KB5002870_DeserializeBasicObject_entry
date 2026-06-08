using System.Collections;
using System.Data;
using Microsoft.Office.Server.Diagnostics;

namespace Microsoft.SharePoint.Publishing.Internal.WebControls;

internal class SMFilteredDataSetHelper
{
	internal static string emptyString = Resources.GetString("SmtEmpty");

	internal static string allString = Resources.GetString("SmtAll");

	internal static char[] arrBadChars = new char[42]
	{
		'\0', '\u0001', '\u0002', '\u0003', '\u0004', '\u0005', '\u0006', '\a', '\b', '\t',
		'\u0010', '\u0011', '\u0012', '\u0013', '\u0014', '\u0015', '\u0016', '\u0017', '\u0018', '\u0019',
		' ', '~', '(', ')', '[', ']', '*', '"', '#', '&',
		'\'', '+', '/', '\\', '%', '>', '<', '|', '^', '-',
		'=', '\ufeff'
	};

	private SMFilteredDataSetHelper()
	{
	}

	internal static DataView CreateFilteredDataView(DataTable table, string sortExpression, string filterExpression, IDictionary filterParameters)
	{
		DataView dataView = new DataView(table);
		if (filterParameters.Count > 0 && filterExpression.Length == 0)
		{
			ULS.SendTraceTag(896218744u, ULSCat.msoulscat_CMS_SiteManagement, ULSTraceLevel.Unexpected, "SMFilteredDataHelper.CreateFilteredDataView: filterParameters exist but there is no filterExpression", null);
		}
		if (filterParameters.Count == 0 && filterExpression.Length > 0)
		{
			ULS.SendTraceTag(896218745u, ULSCat.msoulscat_CMS_SiteManagement, ULSTraceLevel.Unexpected, "SMFilteredDataHelper.CreateFilteredDataView: No filterParameters found but there is a filterExpression", null);
		}
		if (sortExpression.Length != 0)
		{
			dataView.Sort = sortExpression;
		}
		if (filterExpression.Length > 0)
		{
			dataView.RowFilter = filterExpression;
		}
		return dataView;
	}
}
