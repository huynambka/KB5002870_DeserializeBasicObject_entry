using System;
using Microsoft.Office.Project.Server.Library;
using Microsoft.SharePoint.Client;

namespace Microsoft.ProjectServer;

[ClientCallableType(ServerTypeId = "E98C4BE3-A6B6-4801-BA6A-9394A5C25177", ValueObject = true)]
public class CustomFieldCreationInformation
{
	[ClientCallableProperty]
	public Guid Id { get; set; }

	[ClientCallableProperty]
	public string Name { get; set; }

	[ClientCallableProperty]
	public Microsoft.Office.Project.Server.Library.CustomField.Type FieldType { get; set; }

	[ClientCallableProperty(ClientLibraryTargets = ClientLibraryTargets.IntrinsicRESTful)]
	internal Guid EntityTypeId { get; set; }

	[ClientCallableProperty(ClientLibraryTargets = ClientLibraryTargets.NonRESTful)]
	public Entity EntityType { get; set; }

	[ClientCallableProperty(ClientLibraryTargets = ClientLibraryTargets.IntrinsicRESTful)]
	internal Guid LookupTableId { get; set; }

	[ClientCallableProperty(ClientLibraryTargets = ClientLibraryTargets.NonRESTful)]
	public LookupTable LookupTable { get; set; }

	[ClientCallableProperty]
	public bool LookupAllowMultiSelect { get; set; }

	[ClientCallableProperty]
	public Guid LookupDefaultValue { get; set; }

	[ClientCallableProperty]
	public string Formula { get; set; }

	[ClientCallableProperty]
	public string GraphicalIndicatorNonSummary { get; set; }

	[ClientCallableProperty]
	public string GraphicalIndicatorSummary { get; set; }

	[ClientCallableProperty]
	public string GraphicalIndicatorProjectSummary { get; set; }

	[ClientCallableProperty]
	public bool ShowToolTip { get; set; }

	[ClientCallableProperty]
	public string Description { get; set; }

	[ClientCallableProperty]
	public bool IsRequired { get; set; }

	[ClientCallableProperty]
	public bool IsWorkflowControlled { get; set; }

	[ClientCallableProperty]
	public bool IsEditableInVisibility { get; set; }

	[ClientCallableProperty]
	public bool IsMultilineText { get; set; }

	internal Guid AppAlternateId { get; set; }
}
