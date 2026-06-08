using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;

namespace Cobalt;

public class DumpReport : IDiagnosticDumpable
{
	public enum IssueSeverity
	{
		Info = 0,
		Warning = 1,
		Unhealthy = 2,
		High = 2
	}

	public class Issue
	{
		public IssueSeverity IssueSeverity { get; private set; }

		public string Message { get; private set; }

		public Issue(IssueSeverity severity, string message)
		{
			IssueSeverity = severity;
			Message = message;
		}

		public override string ToString()
		{
			if (IssueSeverity == IssueSeverity.Info)
			{
				return $"(Info) : {Message}";
			}
			return Message;
		}
	}

	private bool _checked;

	private bool _notApplicable;

	private readonly List<Issue> _issues = new List<Issue>();

	private readonly List<Tuple<string, object>> _diagnosticObjects = new List<Tuple<string, object>>();

	public string Title { get; set; }

	public DumpHealth Health
	{
		get
		{
			if (Issues.Any((Issue x) => x.IssueSeverity >= IssueSeverity.Unhealthy))
			{
				return DumpHealth.NotHealthy;
			}
			if (!_checked)
			{
				return DumpHealth.NotChecked;
			}
			if (_notApplicable)
			{
				return DumpHealth.NotApplicable;
			}
			return DumpHealth.Healthy;
		}
	}

	public IList<Issue> Issues => _issues.AsReadOnly();

	public FormattedString DiagnosticDumpName => (!string.IsNullOrEmpty(Title)) ? Title : "Dump Report";

	public DumpReport()
	{
	}

	public DumpReport(string title)
	{
		Title = title;
	}

	public void MarkChecked()
	{
		if (_checked)
		{
			throw new InvalidOperationException("Already marked checked");
		}
		_checked = true;
	}

	public void MarkNotApplicable()
	{
		if (_checked)
		{
			throw new InvalidOperationException("Already marked checked");
		}
		_checked = true;
		_notApplicable = true;
	}

	public void AddIssue(Issue analysisIssue)
	{
		_issues.Add(analysisIssue);
	}

	public void AddIssue(string format, params object[] args)
	{
		AddIssue(new Issue(IssueSeverity.Unhealthy, string.Format(CultureInfo.InvariantCulture, format, args)));
	}

	public void AddIssue(string format, Exception exception)
	{
		AddIssue(new Issue(IssueSeverity.Unhealthy, string.Format(CultureInfo.InvariantCulture, "{0}. Exception: {1}", new object[2] { format, exception })));
	}

	public void AddIssue(Exception exception)
	{
		AddIssue("Exception occurred during report generation", exception);
	}

	public void AddIssue(IssueSeverity severity, string format, params object[] args)
	{
		AddIssue(new Issue(severity, string.Format(CultureInfo.InvariantCulture, format, args)));
	}

	public void AddIssueOnException(Action action, string format, params object[] args)
	{
		try
		{
			action();
		}
		catch (Exception ex)
		{
			AddIssue($"{string.Format(format, args)}. Exception: {ex.GetType().Name}, Message: {ex.Message}");
		}
	}

	public void SortIssues()
	{
		_issues.Sort((Issue a, Issue b) => string.Compare(a.Message, b.Message, StringComparison.Ordinal));
	}

	public void AddDiagnosticObject(string label, object obj)
	{
		_diagnosticObjects.Add(new Tuple<string, object>(label, obj));
	}

	public T GetObject<T>()
	{
		return _diagnosticObjects.Select((Tuple<string, object> x) => x.Item2).OfType<T>().Single();
	}

	public object ToDiagnosticDump()
	{
		DiagnosticDumpTable diagnosticDumpTable = new DiagnosticDumpTable();
		diagnosticDumpTable.AddRow("Health", Health);
		if (Issues.Count > 0)
		{
			diagnosticDumpTable.AddRow("Issues", Issues);
		}
		foreach (Tuple<string, object> diagnosticObject in _diagnosticObjects)
		{
			diagnosticDumpTable.AddRow(diagnosticObject.Item1, diagnosticObject.Item2);
		}
		return diagnosticDumpTable;
	}

	public override string ToString()
	{
		MultiLineStringDiagnosticDumpWriter multiLineStringDiagnosticDumpWriter = new MultiLineStringDiagnosticDumpWriter();
		multiLineStringDiagnosticDumpWriter.WriteObject("", this);
		return multiLineStringDiagnosticDumpWriter.ToString();
	}
}
