using System;

namespace Microsoft.Office.Access.Services.Database;

internal interface IDatabaseServerConfiguration
{
	string ServerName { get; }

	string PrimaryServerName { get; }

	string SecondaryServerName { get; }

	LoginConfiguration ServerCredential { get; }

	Guid ServerReferenceId { get; }

	bool Encrypt { get; }

	bool TrustServerCertificate { get; }

	string UserDomain { get; }

	bool ReadOnly { get; }

	IDatabaseServerConfiguration GetSecondaryServerConfiguration();
}
