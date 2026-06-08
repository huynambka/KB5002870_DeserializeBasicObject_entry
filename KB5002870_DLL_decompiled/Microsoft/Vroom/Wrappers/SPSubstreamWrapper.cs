using System.IO;
using Microsoft.OneDrive.ServiceLocation;
using Microsoft.OneDrive.ServiceLocation.Attributes;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.Vroom.Wrappers;

[ServiceImplementation(typeof(ISPSubstream))]
internal class SPSubstreamWrapper : SPWrapperBase<SPSubStream>, ISPSubstream
{
	public SPSubstreamWrapper(Stream source, long from, long length, bool seekBaseEachTime, bool transferOwnership, ISelma selma)
		: base(new SPSubStream(source, from, length, seekBaseEachTime, transferOwnership), selma)
	{
	}//IL_0008: Unknown result type (might be due to invalid IL or missing references)
	//IL_0014: Expected O, but got Unknown


	public Stream AsStream()
	{
		return (Stream)(object)base.Underlying;
	}
}
