using System.Collections.Generic;
using System.Security.Permissions;
using Microsoft.SharePoint.Client;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.Navigation;

[ClientCallableType(Name = "MenuState", ValueObject = true, ClientLibraryTargets = ClientLibraryTargets.RESTful, SampleUrl = "{apiroot}/navigation/menustate", ServerTypeId = "{B85A901B-328E-4378-922F-4F9AE35B36E0}")]
[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public class EditableAspMenuState
{
	private List<EditableAspMenuNode> nodes = new List<EditableAspMenuNode>();

	[ClientCallable]
	public string Version { get; set; }

	public int OmittedParentLevels { get; set; }

	[ClientCallable]
	public string StartingNodeKey { get; set; }

	[ClientCallable]
	public string StartingNodeTitle { get; set; }

	[ClientCallable]
	public string SPSitePrefix { get; set; }

	[ClientCallable]
	public string SPWebPrefix { get; set; }

	[ClientCallable]
	public string FriendlyUrlPrefix { get; set; }

	[ClientCallable]
	public string SimpleUrl { get; set; }

	[ClientCallable]
	public List<EditableAspMenuNode> Nodes
	{
		get
		{
			return nodes;
		}
		set
		{
			nodes = value;
		}
	}

	[ClientCallable]
	public EditableAspMenuState()
	{
		Version = string.Empty;
		StartingNodeTitle = string.Empty;
		SPSitePrefix = string.Empty;
		SPWebPrefix = string.Empty;
		FriendlyUrlPrefix = string.Empty;
	}
}
