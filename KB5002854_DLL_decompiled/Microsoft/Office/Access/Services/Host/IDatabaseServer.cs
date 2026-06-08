using System;

namespace Microsoft.Office.Access.Services.Host;

public interface IDatabaseServer
{
	Guid ServerReferenceId { get; }

	string ServerName { get; }

	string PrimaryServerName { get; }

	string SecondaryServerName { get; }

	string ServerSecretId { get; }

	bool AvailableForCreate { get; }

	bool Encrypt { get; }

	bool Failover { get; }

	bool TrustServerCertificate { get; }

	string UserDomain { get; }

	bool ReadOnly { get; }
}
