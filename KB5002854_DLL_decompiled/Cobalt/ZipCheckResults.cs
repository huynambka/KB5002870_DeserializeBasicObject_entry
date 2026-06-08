using System.Collections.Generic;

namespace Cobalt;

public class ZipCheckResults : IDiagnosticDumpable
{
	public class Builder
	{
		public bool IsCorrupt { get; set; }

		public List<string> Issues { get; private set; }

		public List<ZipLocalFileHeader> ZipLocalFileHeaders { get; private set; }

		public List<string> ZipLocalFileHeaderPaths { get; private set; }

		public List<ZipCentralDirectoryFileHeader> ZipCentralDirectoryFileHeaders { get; private set; }

		public List<string> ZipCentralDirectoryHeaderPaths { get; private set; }

		public Builder()
		{
			Issues = new List<string>();
			ZipLocalFileHeaders = new List<ZipLocalFileHeader>();
			ZipLocalFileHeaderPaths = new List<string>();
			ZipCentralDirectoryFileHeaders = new List<ZipCentralDirectoryFileHeader>();
			ZipCentralDirectoryHeaderPaths = new List<string>();
		}

		public ZipCheckResults ToResults()
		{
			return new ZipCheckResults(zipFileDetected: true, IsCorrupt, Issues, ZipLocalFileHeaders, ZipLocalFileHeaderPaths, ZipCentralDirectoryFileHeaders, ZipCentralDirectoryHeaderPaths);
		}

		public void AddIssue(string issue)
		{
			Issues.Add(issue);
		}
	}

	public static readonly ZipCheckResults ForNonZipFile = new ZipCheckResults
	{
		ZipFileDetected = false
	};

	public bool ZipFileDetected { get; private set; }

	public bool IsCorrupt { get; private set; }

	public IList<string> Issues { get; private set; }

	public IList<ZipLocalFileHeader> ZipLocalFileHeaders { get; private set; }

	public IList<string> ZipLocalFileHeaderPaths { get; private set; }

	public IList<ZipCentralDirectoryFileHeader> ZipCentralDirectoryFileHeaders { get; private set; }

	public IList<string> ZipCentralDirectoryHeaderPaths { get; private set; }

	public FormattedString DiagnosticDumpName => "Zip Analysis";

	public object ToDiagnosticDump()
	{
		DiagnosticDumpTable diagnosticDumpTable = new DiagnosticDumpTable();
		diagnosticDumpTable.AddRow("Is Zip File", ZipFileDetected);
		diagnosticDumpTable.AddRow("Is Healthy", !IsCorrupt);
		diagnosticDumpTable.AddRow("Count of Items", ZipLocalFileHeaderPaths.Count);
		diagnosticDumpTable.AddRow("Zip Item Paths", ZipLocalFileHeaderPaths);
		return diagnosticDumpTable;
	}

	private ZipCheckResults()
	{
	}

	private ZipCheckResults(bool zipFileDetected, bool isCorrupt, List<string> issues, List<ZipLocalFileHeader> zipLocalFileHeaders, List<string> zipLocalFileHeaderPaths, List<ZipCentralDirectoryFileHeader> zipCentralDirectoryFileHeaders, List<string> zipCentralDirectoryHeaderPaths)
	{
		ZipFileDetected = zipFileDetected;
		IsCorrupt = isCorrupt;
		Issues = issues.AsReadOnly();
		ZipLocalFileHeaders = zipLocalFileHeaders.AsReadOnly();
		ZipLocalFileHeaderPaths = zipLocalFileHeaderPaths.AsReadOnly();
		ZipCentralDirectoryFileHeaders = zipCentralDirectoryFileHeaders.AsReadOnly();
		ZipCentralDirectoryHeaderPaths = zipCentralDirectoryHeaderPaths.AsReadOnly();
	}
}
