using System;
using Microsoft.SharePoint.ApplicationRuntime;
using Microsoft.SharePoint.Diagnostics;

namespace Microsoft.SharePoint.WebPartPages
{
	// Token: 0x02003012 RID: 12306
	internal class PTCSerializationBinder : SPSerializationBinderBase
	{
		// Token: 0x0601DCB5 RID: 122037 RVA: 0x00A4B901 File Offset: 0x00A49B01
		internal PTCSerializationBinder()
		{
		}

		// Token: 0x0601DCB6 RID: 122038 RVA: 0x00A4B90C File Offset: 0x00A49B0C
		protected override void IsAllowedType(Type type)
		{
			if (base.ControlCompatMode)
			{
				ULS.SendTraceTag(3981574U, ULSCat.msoulscat_WSS_WebParts, ULSTraceLevel.High, "PTC Serializer Allowing ControlCompatMode=true object in ObjectFormatter. Type = {0}", new object[] { type.AssemblyQualifiedName });
				return;
			}
			ULS.SendTraceTag(3981575U, ULSCat.msoulscat_WSS_WebParts, ULSTraceLevel.High, "PTC Serializer Allowing ControlCompatMode=false object in ObjectFormatter. Type = {0}", new object[] { type.AssemblyQualifiedName });
			throw new SafeControls.UnsafeControlException(SPResource.GetString("UnsafeControlPageParserFilterError", new object[]
			{
				type.FullName,
				string.Empty
			}));
		}
	}
}
