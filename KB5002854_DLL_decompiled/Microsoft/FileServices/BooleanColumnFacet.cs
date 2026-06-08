using Microsoft.FileServices.StsomWrappers;
using Microsoft.SharePoint;
using Microsoft.SharePoint.Client;

namespace Microsoft.FileServices;

[ClientCallableType(ManagedClientNamespace = "oneDrive", ScriptClientNamespace = "oneDrive", Name = "booleanColumn", RequiredRight = ResourceRight.None, ServerTypeId = "69e2cf51-e51c-4a13-bad1-172bf42ebe5a", ValueObject = true, ClientLibraryTargets = ClientLibraryTargets.RESTful)]
internal class BooleanColumnFacet : BaseColumnFacet
{
	internal override SPFieldType Type => (SPFieldType)8;

	public BooleanColumnFacet()
	{
	}

	public BooleanColumnFacet(ISPFieldBooleanWrapper field)
	{
	}

	internal override void ApplyTo(ISPFieldWrapper field)
	{
	}
}
