namespace Microsoft.SharePoint.IR;

internal interface IIRFactory
{
	IIRStorage<IRCollection> CreateCollection();

	IIRStorage<IRReference> CreateReference();

	IIRStorage<IRReferenceCollection> CreateReferenceCollection();
}
