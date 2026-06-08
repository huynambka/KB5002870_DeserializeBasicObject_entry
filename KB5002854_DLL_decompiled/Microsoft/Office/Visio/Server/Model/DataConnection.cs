namespace Microsoft.Office.Visio.Server.Model;

internal sealed class DataConnection
{
	private long id;

	private string fileName;

	private string connectString;

	private string commandQuery;

	internal long ID => id;

	internal string FilePath
	{
		get
		{
			return fileName;
		}
		set
		{
			fileName = value;
		}
	}

	internal string ConnectionString
	{
		get
		{
			return connectString;
		}
		set
		{
			connectString = value;
		}
	}

	internal string Command
	{
		get
		{
			return commandQuery;
		}
		set
		{
			commandQuery = value;
		}
	}

	internal DataConnection(long id)
	{
		this.id = id;
	}
}
