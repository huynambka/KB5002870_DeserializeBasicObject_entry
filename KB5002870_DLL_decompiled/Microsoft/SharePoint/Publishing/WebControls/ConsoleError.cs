using System.Security.Permissions;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.Publishing.WebControls;

[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public sealed class ConsoleError
{
	private string message;

	private ConsoleNode providedActions;

	private bool alreadyEncoded;

	public string Message => message;

	public ConsoleNode Actions => providedActions;

	internal bool AlreadyEncoded
	{
		get
		{
			return alreadyEncoded;
		}
		set
		{
			alreadyEncoded = value;
		}
	}

	private ConsoleError()
	{
		message = string.Empty;
		providedActions = new ConsoleNode();
	}

	public ConsoleError(string message)
	{
		this.message = message;
		providedActions = new ConsoleNode();
	}

	public ConsoleError(string message, ConsoleNode actions)
	{
		this.message = message;
		providedActions = actions;
	}
}
