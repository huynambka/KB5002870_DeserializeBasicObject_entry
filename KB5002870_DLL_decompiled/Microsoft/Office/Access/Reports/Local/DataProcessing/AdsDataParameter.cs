using Microsoft.ReportingServices.DataProcessing;

namespace Microsoft.Office.Access.Reports.Local.DataProcessing;

internal class AdsDataParameter : IDataParameter
{
	public string ParameterName { get; set; }

	public object Value { get; set; }
}
