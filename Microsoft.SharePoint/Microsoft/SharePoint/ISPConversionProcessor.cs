using System;
using System.Security.Permissions;
using Microsoft.HtmlTrans;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint
{
	// Token: 0x020016DC RID: 5852
	[Obsolete("This interface is obsolete.", false)]
	[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	public interface ISPConversionProcessor
	{
		// Token: 0x0600EDF3 RID: 60915
		byte[] PreProcess(SPExecutingConversionRequest request, byte[] fileData);

		// Token: 0x0600EDF4 RID: 60916
		void PostProcess(SPExecutingConversionRequest request, CreateDCInfo result, out bool runDefaultPostProcessing);
	}
}
