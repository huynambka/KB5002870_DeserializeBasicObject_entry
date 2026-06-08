using System.Collections.Generic;
using System.Security.Permissions;
using Microsoft.SharePoint.Client;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.Navigation;

[ClientCallableType(Name = "MenuNode", ValueObject = true, ClientLibraryTargets = ClientLibraryTargets.RESTful, ServerTypeId = "{B85A901B-328E-4378-922F-4F9AE35B36E1}")]
[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public class EditableAspMenuNode
{
	private List<EditableAspMenuNode> nodes = new List<EditableAspMenuNode>();

	[ClientCallable]
	public EditableAspMenuNodeType NodeType { get; set; }

	[ClientCallable]
	public string Key { get; set; }

	[ClientCallable]
	public string Title { get; set; }

	[ClientCallable]
	public string SimpleUrl { get; set; }

	[ClientCallable]
	public string FriendlyUrlSegment { get; set; }

	[ClientCallable]
	public bool IsDeleted { get; set; }

	public bool DisallowDelete { get; set; }

	public bool DisallowEdit { get; set; }

	public bool DisallowChangeParent { get; set; }

	public bool DisallowAddChildren { get; set; }

	[ClientCallable]
	public bool IsHidden { get; set; }

	public bool AllowHide { get; set; }

	public bool IsTrimmed { get; set; }

	public int OmittedChildren { get; set; }

	[ClientCallable]
	public Dictionary<string, string> CustomProperties { get; set; }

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
	public EditableAspMenuNode()
	{
		NodeType = EditableAspMenuNodeType.SimpleLink;
		Key = null;
		Title = string.Empty;
		SimpleUrl = string.Empty;
		FriendlyUrlSegment = string.Empty;
	}
}
