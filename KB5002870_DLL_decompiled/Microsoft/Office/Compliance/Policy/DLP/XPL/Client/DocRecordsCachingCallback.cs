using System;
using System.Collections.Generic;

namespace Microsoft.Office.Compliance.Policy.DLP.XPL.Client;

internal delegate void DocRecordsCachingCallback(DocRecordsCacheCallbackReason reason, IEnumerable<SPComplianceDocRecord> records, Guid transactionId);
