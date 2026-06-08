using System;
using System.IO;
using System.Security.Permissions;
using Microsoft.BusinessData.MetadataModel.Collections;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.BusinessData.Infrastructure
{
	// Token: 0x02003608 RID: 13832
	[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	internal interface IDataStreamClient : IDisposable
	{
		// Token: 0x060202D5 RID: 131797
		void SetStream(Stream s);

		// Token: 0x060202D6 RID: 131798
		object[] GetStreamData(IParameterCollection p);
	}
}
