using System;
using System.Security.Permissions;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.Administration
{
	// Token: 0x0200088F RID: 2191
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	public sealed class SPUpdatedConcurrencyException : SPConcurrencyException
	{
		// Token: 0x060059BB RID: 22971 RVA: 0x002B2235 File Offset: 0x002B0435
		internal SPUpdatedConcurrencyException()
			: base(SPResource.GetString("UpdatedConcurrencyException", new object[0]))
		{
		}

		// Token: 0x060059BC RID: 22972 RVA: 0x002B2250 File Offset: 0x002B0450
		internal SPUpdatedConcurrencyException(SPPersistedObject obj, LastUpdateInfo previousUpdate, LastUpdateInfo currentUpdate)
			: base(SPResource.GetString("UpdatedObjectConcurrencyException", new object[]
			{
				obj.ToString(),
				previousUpdate.User,
				previousUpdate.Process,
				previousUpdate.Machine
			}))
		{
			this.TraceMessage = SPResource.GetString("UpdatedObjectConcurrencyExceptionTraceMessage", new object[]
			{
				obj.ToString(),
				previousUpdate.ToString(),
				currentUpdate.ToString(),
				"\n"
			});
		}

		// Token: 0x0400366E RID: 13934
		internal string TraceMessage;
	}
}
