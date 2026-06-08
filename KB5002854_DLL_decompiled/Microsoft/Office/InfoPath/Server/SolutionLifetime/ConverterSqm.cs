using System;
using System.Collections.Generic;
using System.Threading;
using Microsoft.Office.InfoPath.Server.Diagnostics;
using Microsoft.Office.Server.Diagnostics;

namespace Microsoft.Office.InfoPath.Server.SolutionLifetime;

internal sealed class ConverterSqm
{
	private static long _nrOfSolutionConversionDuringLifeTimeOfAppDomain;

	private static object _lockUniqueSolutionIds = new object();

	private static Dictionary<string, string> _uniqueSolutionIds = new Dictionary<string, string>(StringComparer.Ordinal);

	private ConverterSqm()
	{
	}

	internal static void RecordSolutionConvertedDataForSqm(SolutionIdentity solutionId)
	{
		Interlocked.Increment(ref _nrOfSolutionConversionDuringLifeTimeOfAppDomain);
		string clientSideId = solutionId.ClientSideId;
		lock (_lockUniqueSolutionIds)
		{
			if (!_uniqueSolutionIds.ContainsKey(clientSideId))
			{
				_uniqueSolutionIds.Add(clientSideId, clientSideId);
			}
		}
	}

	internal static void ReportSolutionConvertedDataOnAppDomainUnLoad()
	{
		long value = Interlocked.Read(ref _nrOfSolutionConversionDuringLifeTimeOfAppDomain);
		InfoPathSqm.AddToAvg(SQMDP.DATAID_IPFSTOTALFORMSPERAPPDOMAINUNLOAD, Convert.ToUInt32(value));
		lock (_lockUniqueSolutionIds)
		{
			InfoPathSqm.AddToAvg(SQMDP.DATAID_IPFSUNIQUEFORMSPERAPPDOMAINUNLOAD, Convert.ToUInt32(_uniqueSolutionIds.Count));
		}
	}
}
