using System;
using System.Diagnostics;
using Microsoft.Office.Server.Utilities;

namespace Microsoft.Office.SecureStoreService.Server.Common;

internal static class GenevaLogger
{
	internal static readonly Guid UseGenevaLogger = new Guid("A3E9C933-F68B-4752-BCCD-E0CD9C717FD0");

	[Conditional("DATACENTER")]
	internal static void LogEvent(SecureStoreOperation operation, GenevaErrorType errorType = GenevaErrorType.Success, string errorInfo = null, SPLogLevel level = SPLogLevel.Information)
	{
	}
}
