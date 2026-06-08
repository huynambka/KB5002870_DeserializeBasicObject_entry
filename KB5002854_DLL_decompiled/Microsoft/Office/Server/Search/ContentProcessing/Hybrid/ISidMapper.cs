using System;

namespace Microsoft.Office.Server.Search.ContentProcessing.Hybrid;

public interface ISidMapper
{
	string Map(byte[] spClaimBytes, Guid tenantId);
}
