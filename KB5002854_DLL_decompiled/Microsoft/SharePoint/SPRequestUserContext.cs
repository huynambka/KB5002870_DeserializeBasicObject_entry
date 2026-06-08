using Microsoft.SharePoint.Client;

namespace Microsoft.SharePoint;

[ClientCallableType(Name = "RequestUserContext", ServerTypeId = "{56E4C4BC-9C90-400C-8EFD-940E74794E3A}")]
public class SPRequestUserContext
{
	private SPContext context;

	[ClientCallableProperty]
	public SPUser User => context.Web.CurrentUser;

	public SPContext Context => context;

	[ClientCallableProperty]
	public static SPRequestUserContext Current => new SPRequestUserContext(SPContext.Current);

	private SPRequestUserContext(SPContext context)
	{
		this.context = context;
	}
}
