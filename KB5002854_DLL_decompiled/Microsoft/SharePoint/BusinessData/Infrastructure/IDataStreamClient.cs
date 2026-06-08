using System;
using System.IO;
using System.Security.Permissions;
using Microsoft.BusinessData.MetadataModel.Collections;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.BusinessData.Infrastructure;

[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
internal interface IDataStreamClient : IDisposable
{
	void SetStream(Stream s);

	object[] GetStreamData(IParameterCollection p);
}
