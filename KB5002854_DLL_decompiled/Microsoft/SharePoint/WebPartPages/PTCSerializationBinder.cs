using System;
using Microsoft.SharePoint.ApplicationRuntime;
using Microsoft.SharePoint.Diagnostics;

namespace Microsoft.SharePoint.WebPartPages;

internal class PTCSerializationBinder : SPSerializationBinderBase
{
	internal PTCSerializationBinder()
	{
	}

	protected override void IsAllowedType(Type type)
	{
		if (base.ControlCompatMode)
		{
			ULS.SendTraceTag(3981574u, ULSCat.msoulscat_WSS_WebParts, ULSTraceLevel.High, "PTC Serializer Allowing ControlCompatMode=true object in ObjectFormatter. Type = {0}", type.AssemblyQualifiedName);
			return;
		}
		ULS.SendTraceTag(3981575u, ULSCat.msoulscat_WSS_WebParts, ULSTraceLevel.High, "PTC Serializer Allowing ControlCompatMode=false object in ObjectFormatter. Type = {0}", type.AssemblyQualifiedName);
		throw new SafeControls.UnsafeControlException(SPResource.GetString("UnsafeControlPageParserFilterError", type.FullName, string.Empty));
	}
}
