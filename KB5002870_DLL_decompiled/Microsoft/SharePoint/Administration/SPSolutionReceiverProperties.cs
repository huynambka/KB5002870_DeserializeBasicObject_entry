using System.Security.Permissions;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.Administration;

[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
internal sealed class SPSolutionReceiverProperties
{
	private SPSolution solution;

	private SPWebApplication webApplication;

	public SPSolution Solution
	{
		get
		{
			return solution;
		}
		internal set
		{
			solution = value;
		}
	}

	public SPWebApplication WebApplication
	{
		get
		{
			return webApplication;
		}
		internal set
		{
			webApplication = value;
		}
	}
}
