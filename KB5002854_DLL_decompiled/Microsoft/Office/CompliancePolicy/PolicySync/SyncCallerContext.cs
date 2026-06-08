using System;
using System.Diagnostics;
using System.Runtime.Serialization;

namespace Microsoft.Office.CompliancePolicy.PolicySync;

[DataContract]
public sealed class SyncCallerContext : ISyncCallerContext
{
	private const string ContextSeparator = "-";

	[DataMember]
	private readonly string context;

	[DataMember]
	public string PartnerName { get; private set; }

	private SyncCallerContext()
	{
		using Process process = Process.GetCurrentProcess();
		context = string.Join("-", Environment.MachineName, process.ProcessName, CommonUtility.GetAssemblyFileVersion(), DateTime.UtcNow.ToString("yyyyMMddhhmmss"), Guid.NewGuid().ToString("N"));
	}

	public static SyncCallerContext Create(string partnerName)
	{
		if (string.IsNullOrWhiteSpace(partnerName))
		{
			throw new ArgumentException("partnerName");
		}
		SyncCallerContext syncCallerContext = new SyncCallerContext();
		syncCallerContext.PartnerName = partnerName;
		return syncCallerContext;
	}

	public override string ToString()
	{
		return string.Join("-", PartnerName, context);
	}
}
