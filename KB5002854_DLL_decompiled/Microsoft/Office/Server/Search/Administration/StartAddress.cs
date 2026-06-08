using System;
using System.Runtime.Serialization;

namespace Microsoft.Office.Server.Search.Administration;

[Serializable]
public sealed class StartAddress : Uri
{
	public string CrawlTarget { get; set; }

	public bool UseSSLWithCT { get; set; }

	public bool UseCTForIntranet { get; set; }

	public StartAddress(string u)
		: base(u)
	{
		CrawlTarget = string.Empty;
	}

	private StartAddress(SerializationInfo info, StreamingContext context)
		: base(info, context)
	{
	}

	public new void GetObjectData(SerializationInfo info, StreamingContext context)
	{
		base.GetObjectData(info, context);
	}
}
