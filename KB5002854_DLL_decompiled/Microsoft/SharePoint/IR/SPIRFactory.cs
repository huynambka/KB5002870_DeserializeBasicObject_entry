namespace Microsoft.SharePoint.IR;

internal class SPIRFactory : IIRFactory
{
	private SPWeb web;

	public SPIRFactory(SPWeb web)
	{
		this.web = web;
	}

	public IIRStorage<IRCollection> CreateCollection()
	{
		return new SPIRCollection(web);
	}

	public IIRStorage<IRReference> CreateReference()
	{
		return new SPIRReference(web);
	}

	public IIRStorage<IRReferenceCollection> CreateReferenceCollection()
	{
		return new SPIRReferenceCollection(web);
	}
}
