using System.Runtime.Serialization;

namespace Microsoft.PerformancePoint.Scorecards.ServerCommon.Export;

[DataContract]
public class OfficeExportInfo
{
	[DataMember]
	private string _downloadFileName;

	[DataMember]
	private byte[] _exportData;

	[DataMember]
	private string _exportUri;

	public string DownloadFileName => _downloadFileName;

	public string ExportUri => _exportUri;

	public byte[] GetExportData()
	{
		return _exportData;
	}

	public OfficeExportInfo(string downloadFileName, byte[] exportData)
	{
		_downloadFileName = downloadFileName;
		_exportData = exportData;
	}

	public OfficeExportInfo(string downloadFileName, string exportUri)
	{
		_downloadFileName = downloadFileName;
		_exportUri = exportUri;
	}
}
