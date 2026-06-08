using System;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace Microsoft.Office.Compliance.Policy.DLP.XPL.Client;

public interface IFrontEndService
{
	Uri ServiceEndpoint { get; set; }

	GetDocRecordsResult GetDocRecords(object context, Guid transactionId, bool isNewTransaction, Guid databaseId, int version);

	Task<GetDocRecordsResult> GetDocRecordsAsync(object context, Guid transactionId, bool isNewTransaction, Guid databaseId, int version);

	void PostDocRecords(object context, Guid transactionId, IEnumerable<SPComplianceDocRecord> docRecords, int version);

	Task PostDocRecordsAsync(object context, Guid transactionId, IEnumerable<SPComplianceDocRecord> docRecords, int version);

	void PostTransactionNotification(object context, Guid transactionId, Guid databaseId, string operation, int version);

	Task PostTransactionNotificationAsync(object context, Guid transactionId, Guid databaseId, string operation, int version);
}
