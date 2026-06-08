using System;
using System.Threading.Tasks;

namespace Microsoft.OData;

public abstract class ODataWriter
{
	public abstract void WriteStart(ODataResourceSet resourceSet);

	public ODataWriter Write(ODataResourceSet resourceSet)
	{
		WriteStart(resourceSet);
		WriteEnd();
		return this;
	}

	public ODataWriter Write(ODataResourceSet resourceSet, Action nestedAction)
	{
		WriteStart(resourceSet);
		nestedAction();
		WriteEnd();
		return this;
	}

	public abstract Task WriteStartAsync(ODataResourceSet resourceSet);

	public abstract void WriteStart(ODataResource resource);

	public ODataWriter Write(ODataResource resource)
	{
		WriteStart(resource);
		WriteEnd();
		return this;
	}

	public ODataWriter Write(ODataResource resource, Action nestedAction)
	{
		WriteStart(resource);
		nestedAction();
		WriteEnd();
		return this;
	}

	public abstract Task WriteStartAsync(ODataResource resource);

	public abstract void WriteStart(ODataNestedResourceInfo nestedResourceInfo);

	public ODataWriter Write(ODataNestedResourceInfo nestedResourceInfo)
	{
		WriteStart(nestedResourceInfo);
		WriteEnd();
		return this;
	}

	public ODataWriter Write(ODataNestedResourceInfo nestedResourceInfo, Action nestedAction)
	{
		WriteStart(nestedResourceInfo);
		nestedAction();
		WriteEnd();
		return this;
	}

	public abstract Task WriteStartAsync(ODataNestedResourceInfo nestedResourceInfo);

	public abstract void WriteEnd();

	public abstract Task WriteEndAsync();

	public abstract void WriteEntityReferenceLink(ODataEntityReferenceLink entityReferenceLink);

	public abstract Task WriteEntityReferenceLinkAsync(ODataEntityReferenceLink entityReferenceLink);

	public abstract void Flush();

	public abstract Task FlushAsync();
}
