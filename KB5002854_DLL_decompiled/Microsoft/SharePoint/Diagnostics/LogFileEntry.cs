using System;
using System.Collections.Generic;
using System.Globalization;
using System.Security.Permissions;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.Diagnostics;

[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public sealed class LogFileEntry
{
	public DateTime Timestamp { get; set; }

	public bool Continuation { get; set; }

	public string Process { get; set; }

	public uint ThreadID { get; set; }

	public string Area { get; set; }

	public string Category { get; set; }

	public string EventID { get; set; }

	public string Level { get; set; }

	public string Message { get; set; }

	public Guid Correlation { get; set; }

	public Dictionary<string, string> Context { get; internal set; }

	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	public override string ToString()
	{
		return string.Format(CultureInfo.InvariantCulture, "{0:MM/dd/yyyy HH:mm:ss.ff}{1}\t{2,-40}\t0x{3:X4}\t{4,-30}\t{5,-30}\t{6}\t{7,-8}\t{8}\t{9}", Timestamp, Continuation ? "*" : "", Process, ThreadID, Area, Category, EventID, Level, Message, (Correlation == Guid.Empty) ? "" : Correlation.ToString());
	}
}
