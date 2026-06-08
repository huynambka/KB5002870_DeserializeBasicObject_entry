using System;
using Microsoft.OneDrive.ServiceLocation;
using Microsoft.OneDrive.ServiceLocation.Attributes;
using Microsoft.SharePoint;

namespace Microsoft.Vroom.Wrappers;

[ServiceImplementation(typeof(ISPResourcePath))]
internal class SPResourcePathWrapper : SPWrapperBase<SPResourcePath>, ISPResourcePath
{
	public string DecodedUrl => Get<string>(null, "DecodedUrl");

	public SPResourcePathWrapper(SPResourcePath underlying, ISelma selma)
		: base(underlying, selma)
	{
	}

	public Uri ToUri()
	{
		return Get((SPResourcePath x) => x.ToUri(), "ToUri");
	}
}
