using System.Runtime.Remoting.Contexts;

namespace Microsoft.SharePoint.ApplicationServices;

internal class SPIncomingApplicationContext : IContextProperty
{
	public const string SPIncomingApplicationContextPropertyName = "SPIncomingApplicationContext";

	private string _context;

	private string _appId;

	public string Name => "SPIncomingApplicationContext";

	public string Context
	{
		get
		{
			return _context;
		}
		private set
		{
			_context = value;
		}
	}

	public string AppId
	{
		get
		{
			return _appId;
		}
		private set
		{
			_appId = value;
		}
	}

	public SPIncomingApplicationContext(string context)
	{
		Context = context;
	}

	public SPIncomingApplicationContext(string context, string appId)
	{
		Context = context;
		AppId = appId;
	}

	public void Freeze(Context newContext)
	{
	}

	public bool IsNewContextOK(Context newCtx)
	{
		return false;
	}
}
