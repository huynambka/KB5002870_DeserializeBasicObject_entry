using System;
using System.Collections.Generic;
using System.Net;

namespace Microsoft.Office.Compliance.Policy.DLP.XPL.Client;

public class GetDocRecordsResult
{
	internal HttpWebRequest Request { get; set; }

	internal HttpWebResponse Response { get; set; }

	public Uri ServiceEndpoint { get; set; }

	public Guid TransactionId { get; set; }

	public Guid DatabaseId { get; set; }

	public int ApiVersion { get; set; }

	public IEnumerable<SPComplianceDocRecord> DocRecords { get; set; }

	public bool HasMoreRecords { get; set; }

	public GetDocRecordsResult()
	{
		DocRecords = new List<SPComplianceDocRecord>();
	}
}
