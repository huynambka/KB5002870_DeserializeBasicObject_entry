using System.Runtime.InteropServices;
using System.Xml.Serialization;
using Microsoft.AnalysisServices.Core;

namespace Microsoft.AnalysisServices;

[Guid("D7468114-DC2B-464c-83F8-DD33513DEE47")]
public sealed class BackupLocation
{
	private string file;

	private string dataSourceID;

	[XmlElement(IsNullable = false)]
	public string File
	{
		get
		{
			return file;
		}
		set
		{
			Utils.CheckValidPath(value);
			file = Utils.Trim(value);
		}
	}

	[XmlElement(IsNullable = false)]
	public string DataSourceID
	{
		get
		{
			return dataSourceID;
		}
		set
		{
			dataSourceID = Utils.Trim(value);
		}
	}

	public BackupLocation()
	{
	}

	public BackupLocation(string file, string dataSourceId)
	{
		File = file;
		DataSourceID = dataSourceId;
	}
}
