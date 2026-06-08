using System.ComponentModel;
using System.Runtime.InteropServices;
using System.Xml.Serialization;
using Microsoft.AnalysisServices.Core;

namespace Microsoft.AnalysisServices;

[Guid("E866DFE7-0177-43c7-8673-4E487E2A85F7")]
public sealed class RestoreLocation
{
	private string file;

	private string dataSourceID;

	private RestoreDataSourceType dataSourceType;

	private string connectionString;

	private RestoreFolderCollection folders = new RestoreFolderCollection();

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

	[DefaultValue(RestoreDataSourceType.Remote)]
	public RestoreDataSourceType DataSourceType
	{
		get
		{
			return dataSourceType;
		}
		set
		{
			dataSourceType = value;
		}
	}

	[XmlElement(IsNullable = false)]
	public string ConnectionString
	{
		get
		{
			return connectionString;
		}
		set
		{
			connectionString = Utils.Trim(value);
		}
	}

	[XmlArrayItem("Folder", typeof(RestoreFolder))]
	[XmlArray]
	public RestoreFolderCollection Folders => folders;
}
