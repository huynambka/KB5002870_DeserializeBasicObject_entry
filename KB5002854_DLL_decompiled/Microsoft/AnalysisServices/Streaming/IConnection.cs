using System;

namespace Microsoft.AnalysisServices.Streaming;

internal interface IConnection : IDisposable, ICloneable
{
	IDatabase Database { get; }

	string UserName { get; set; }

	object UsageHandle { get; set; }

	new IConnection Clone();

	void Close();

	string GetAccessToken(string userId, BIServiceType serviceType, DatabaseAccess access);

	bool IsLicenseRequired(uint algorithmId, byte[] algorithmParams, out byte[] additionalDecisionData);
}
