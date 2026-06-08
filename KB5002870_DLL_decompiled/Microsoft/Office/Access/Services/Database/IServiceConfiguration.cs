using System;
using System.Collections.Generic;
using Microsoft.Office.Access.Services.Host;

namespace Microsoft.Office.Access.Services.Database;

internal interface IServiceConfiguration
{
	Version BestSystemSchemaVersion { get; }

	Version BestProtocolVersion { get; }

	string RCChicagoBuildNumber { get; }

	string SterlingEdition { get; }

	string SterlingSLO { get; }

	int SterlingMaxDBSize { get; }

	IEnumerable<IDatabaseServer> GetDatabaseServers(PackageSource packageSource);
}
