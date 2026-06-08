using System;

namespace Microsoft.Office.Access.Services.Database.GeoReplication;

internal interface IServerVerifier
{
	int DatabasesWithProtectionBeforeEnsure { get; }

	int DatabasesWithProtectionAfterEnsure { get; }

	TimeSpan MaxTimeWithoutProtectionBeforeEnsure { get; }

	TimeSpan MaxTimeWithoutProtectionAfterEnsure { get; }

	int DatabasesWithoutProtectionBeforeEnsure { get; }

	int DatabasesWithoutProtectionAfterEnsure { get; }

	void EnsureContinuousCopy();
}
