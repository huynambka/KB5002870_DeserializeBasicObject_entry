using System;
using System.Collections.ObjectModel;
using System.Security.Permissions;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.WebPartPages
{
	// Token: 0x02002D96 RID: 11670
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
	public interface IFilterValues
	{
		// Token: 0x17009362 RID: 37730
		// (get) Token: 0x0601C4D8 RID: 115928
		string ParameterName { get; }

		// Token: 0x17009363 RID: 37731
		// (get) Token: 0x0601C4D9 RID: 115929
		ReadOnlyCollection<string> ParameterValues { get; }

		// Token: 0x0601C4DA RID: 115930
		void SetConsumerParameters(ReadOnlyCollection<ConsumerParameter> parameters);
	}
}
