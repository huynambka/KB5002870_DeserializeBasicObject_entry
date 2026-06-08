using System;
using System.Reflection;

namespace Cobalt;

public abstract class ObjectWithInputOutput : IDiagnosticDumpable
{
	public abstract InputData InputObject { get; set; }

	public abstract OutputData OutputObject { get; set; }

	public abstract Type TypeOfInputObject { get; }

	public abstract Type TypeOfOutputObject { get; }

	public FormattedString DiagnosticDumpName => $"{GetType().Name}";

	public abstract void EnsureInputObject();

	public abstract void EnsureOutputObject();

	public object ToDiagnosticDump()
	{
		DiagnosticDumpTable diagnosticDumpTable = null;
		DiagnosticDumpTable diagnosticDumpTable2 = null;
		InputData inputObject = InputObject;
		if (inputObject != null)
		{
			diagnosticDumpTable = new DiagnosticDumpTable();
			MemberInfo[] members = inputObject.GetType().GetMembers(BindingFlags.Instance | BindingFlags.Public);
			foreach (MemberInfo member in members)
			{
				diagnosticDumpTable.AddRow(member, inputObject);
			}
		}
		OutputData outputObject = OutputObject;
		if (outputObject != null)
		{
			diagnosticDumpTable2 = new DiagnosticDumpTable();
			MemberInfo[] members2 = outputObject.GetType().GetMembers(BindingFlags.Instance | BindingFlags.Public);
			foreach (MemberInfo member2 in members2)
			{
				diagnosticDumpTable2.AddRow(member2, outputObject);
			}
		}
		DiagnosticDumpTable diagnosticDumpTable3 = new DiagnosticDumpTable();
		AddToDiagnosticDump(diagnosticDumpTable3, beforeBaseClassAddsInfo: true);
		diagnosticDumpTable3.AddRow("Input", ((object)diagnosticDumpTable) ?? ((object)"<no input>"));
		diagnosticDumpTable3.AddRow("Output", ((object)diagnosticDumpTable2) ?? ((object)"<no output>"));
		AddToDiagnosticDump(diagnosticDumpTable3, beforeBaseClassAddsInfo: false);
		return diagnosticDumpTable3;
	}

	protected virtual void AddToDiagnosticDump(DiagnosticDumpTable table, bool beforeBaseClassAddsInfo)
	{
	}
}
