using System.Security.Permissions;
using Microsoft.SharePoint.Security;

namespace Microsoft.Office.Server.Search.Administration;

[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public class CustomConnector
{
	private string protocol;

	private string displayName;

	private string modelFileLocation;

	private SearchServiceApplication searchApp;

	public string Protocol => protocol;

	public string DisplayName => displayName;

	public string ModelFileLocation => modelFileLocation;

	internal SearchServiceApplication SearchApplication => searchApp;

	protected internal CustomConnector(string protocol, string displayName, string modelFileLocation, SearchServiceApplication searchApp)
	{
		this.protocol = protocol;
		this.displayName = displayName;
		this.modelFileLocation = modelFileLocation;
		this.searchApp = searchApp;
	}

	protected internal CustomConnector(string protocol)
	{
		this.protocol = protocol;
		displayName = protocol;
		modelFileLocation = null;
		searchApp = null;
	}
}
