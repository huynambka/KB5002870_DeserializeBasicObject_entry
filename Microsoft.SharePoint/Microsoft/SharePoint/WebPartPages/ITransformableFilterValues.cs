using System;
using System.Collections.ObjectModel;
using System.Security.Permissions;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.WebPartPages
{
	// Token: 0x02002FF7 RID: 12279
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
	public interface ITransformableFilterValues
	{
		// Token: 0x170098EF RID: 39151
		// (get) Token: 0x0601DBDF RID: 121823
		bool AllowAllValue { get; }

		// Token: 0x170098F0 RID: 39152
		// (get) Token: 0x0601DBE0 RID: 121824
		bool AllowEmptyValue { get; }

		// Token: 0x170098F1 RID: 39153
		// (get) Token: 0x0601DBE1 RID: 121825
		bool AllowMultipleValues { get; }

		// Token: 0x170098F2 RID: 39154
		// (get) Token: 0x0601DBE2 RID: 121826
		string ParameterName { get; }

		// Token: 0x170098F3 RID: 39155
		// (get) Token: 0x0601DBE3 RID: 121827
		ReadOnlyCollection<string> ParameterValues { get; }
	}
}
