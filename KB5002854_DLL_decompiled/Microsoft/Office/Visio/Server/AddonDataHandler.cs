using System;
using System.Data;
using System.Web;
using Microsoft.Office.Visio.Server.GraphicsServer;

namespace Microsoft.Office.Visio.Server;

[CLSCompliant(true)]
public abstract class AddonDataHandler
{
	private AddonDataSource source;

	private Exception error;

	public string ConnectionString => source.ConnectionString;

	public string QueryString => source.QueryString;

	public DataSet Data => source.Data;

	public Exception Error
	{
		get
		{
			return error;
		}
		set
		{
			error = value;
		}
	}

	internal AddonDataSource Source
	{
		get
		{
			return source;
		}
		set
		{
			source = value;
		}
	}

	public abstract IAsyncResult BeginGetData(HttpContext context, AsyncCallback callback, object asyncState);

	public abstract DataSet EndGetData(IAsyncResult result);

	public abstract void Cancel();
}
