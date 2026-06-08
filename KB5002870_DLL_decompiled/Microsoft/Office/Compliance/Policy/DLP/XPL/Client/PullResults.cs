using System;
using System.Collections.Generic;

namespace Microsoft.Office.Compliance.Policy.DLP.XPL.Client;

public class PullResults
{
	public IEnumerable<SPComplianceDocRecord> DocRecords { get; set; }

	public Guid TransactionId { get; set; }

	public bool HasMoreRecords { get; set; }
}
