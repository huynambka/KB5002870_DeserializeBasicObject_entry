using System;
using System.Security.Permissions;
using Microsoft.HtmlTrans;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint;

[Obsolete("This interface is obsolete.", false)]
[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public interface ISPConversionProcessor
{
	byte[] PreProcess(SPExecutingConversionRequest request, byte[] fileData);

	void PostProcess(SPExecutingConversionRequest request, CreateDCInfo result, out bool runDefaultPostProcessing);
}
