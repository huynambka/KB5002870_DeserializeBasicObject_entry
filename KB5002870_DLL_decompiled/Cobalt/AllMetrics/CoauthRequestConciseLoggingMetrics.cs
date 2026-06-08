using System;
using Cobalt.Base;

namespace Cobalt.AllMetrics;

public class CoauthRequestConciseLoggingMetrics : Metrics
{
	public ThrottleReason ThrottlingReason { get; set; }

	public ArrayGuid CoauthSessionID { get; set; }

	public int NumberOfEditors { get; set; }

	public override string DisplayName => "CoauthRequestConciseLoggingMetrics";

	public CoauthRequestConciseLoggingMetrics CloneMetrics()
	{
		CoauthRequestConciseLoggingMetrics coauthRequestConciseLoggingMetrics = new CoauthRequestConciseLoggingMetrics();
		coauthRequestConciseLoggingMetrics.AddFrom(this, copyNonNumericProperties: true);
		return coauthRequestConciseLoggingMetrics;
	}

	public override object Clone()
	{
		return CloneMetrics();
	}

	public void AddFrom(CoauthRequestConciseLoggingMetrics source, bool copyNonNumericProperties = false)
	{
		checked
		{
			if (source != null)
			{
				ThrottlingReason = source.ThrottlingReason;
				CoauthSessionID = source.CoauthSessionID;
				NumberOfEditors += source.NumberOfEditors;
				if (!copyNonNumericProperties)
				{
					throw new InvalidOperationException("Cannot add metrics that contain non-numeric values");
				}
			}
		}
	}

	public void Subtract(CoauthRequestConciseLoggingMetrics source)
	{
		throw new InvalidOperationException("Cannot subtract metrics that contain non-numeric values");
	}

	public override object ToDiagnosticDump()
	{
		DiagnosticDumpTable diagnosticDumpTable = new DiagnosticDumpTable("Metric", "Value");
		AddToDiagnosticTable(diagnosticDumpTable);
		return diagnosticDumpTable;
	}

	protected void AddToDiagnosticTable(DiagnosticDumpTable table)
	{
		table.AddRow("ThrottlingReason", ThrottlingReason);
		table.AddRow("CoauthSessionID", CoauthSessionID);
		table.AddRow("NumberOfEditors", NumberOfEditors);
	}
}
