using Microsoft.SharePoint.Client;

namespace Microsoft.FileServices.Facets;

[ClientCallableType(ManagedClientNamespace = "oneDrive", ScriptClientNamespace = "oneDrive", Name = "contentTypeOrderFacet", RequiredRight = ResourceRight.None, ServerTypeId = "367c1a64-91f7-4435-86e0-5d2b9f01719d", ValueObject = true, ClientLibraryTargets = ClientLibraryTargets.RESTful)]
internal class ContentTypeOrderFacet
{
	private int? m_position;

	[ClientCallableProperty(Name = "default", RequiredRight = ResourceRight.None, SetProperty = false)]
	public bool Default { get; set; }

	[ClientCallableProperty(Name = "position", RequiredRight = ResourceRight.None)]
	public int Position
	{
		get
		{
			return m_position.GetValueOrDefault();
		}
		set
		{
			m_position = value;
		}
	}

	internal bool PositionSpecified => m_position.HasValue;
}
