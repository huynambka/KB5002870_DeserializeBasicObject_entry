using System.Collections.ObjectModel;

namespace Microsoft.Office.Visio.Server.GraphicsServer;

internal class Connection
{
	private string recordsetID;

	private string connectionID;

	private Collection<Binding> bindings = new Collection<Binding>();

	public string RecordsetID
	{
		get
		{
			return recordsetID;
		}
		set
		{
			recordsetID = value;
		}
	}

	public string ConnectionID
	{
		get
		{
			return connectionID;
		}
		set
		{
			connectionID = value;
		}
	}

	public Collection<Binding> Bindings => bindings;
}
