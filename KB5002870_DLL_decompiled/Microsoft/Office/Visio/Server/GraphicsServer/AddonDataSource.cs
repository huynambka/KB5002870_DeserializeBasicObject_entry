using System.Data;
using System.Runtime.Serialization;

namespace Microsoft.Office.Visio.Server.GraphicsServer;

[DataContract]
public class AddonDataSource
{
	private int id;

	private string connectionString;

	private string queryString;

	private DataSet data;

	[DataMember]
	public int Id
	{
		get
		{
			return id;
		}
		set
		{
			id = value;
		}
	}

	[DataMember]
	public string ConnectionString
	{
		get
		{
			return connectionString;
		}
		set
		{
			connectionString = value;
		}
	}

	[DataMember]
	public string QueryString
	{
		get
		{
			return queryString;
		}
		set
		{
			queryString = value;
		}
	}

	[DataMember]
	public DataSet Data
	{
		get
		{
			return data;
		}
		set
		{
			data = value;
		}
	}
}
