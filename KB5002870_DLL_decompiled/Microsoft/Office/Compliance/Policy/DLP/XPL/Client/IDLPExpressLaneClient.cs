using System;
using System.Threading.Tasks;

namespace Microsoft.Office.Compliance.Policy.DLP.XPL.Client;

public interface IDLPExpressLaneClient : IDisposable
{
	PullResults Pull(object context, Guid databaseId);

	Task<PullResults> PullAsync(object context, Guid databaseId);

	PullResults Pull(object context, Guid databaseId, Guid transactionId);

	Task<PullResults> PullAsync(object context, Guid databaseId, Guid transactionId);

	void Push(object context, SPComplianceDocRecord docRecord);

	Task PushAsync(object context, SPComplianceDocRecord docRecord);
}
