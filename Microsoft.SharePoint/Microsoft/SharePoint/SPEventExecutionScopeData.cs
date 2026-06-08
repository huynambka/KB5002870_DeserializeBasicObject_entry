using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Text;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint
{
	// Token: 0x0200137A RID: 4986
	public sealed class SPEventExecutionScopeData
	{
		// Token: 0x17003C4D RID: 15437
		// (get) Token: 0x0600C76F RID: 51055 RVA: 0x00502BDC File Offset: 0x00500DDC
		public static SPEventExecutionScopeData Current
		{
			get
			{
				object obj = SPThreadContext.Get("_SPEventExectionScopeData");
				if (obj == null)
				{
					obj = new SPEventExecutionScopeData();
					SPThreadContext.Set("_SPEventExectionScopeData", obj);
					ULS.SendTraceTag(2417377U, ULSCat.msoulscat_WSS_DevEvents, ULSTraceLevel.Medium, "Added SPEventExecutionScopeData to thread context.");
				}
				return (SPEventExecutionScopeData)obj;
			}
		}

		// Token: 0x17003C4E RID: 15438
		// (get) Token: 0x0600C770 RID: 51056 RVA: 0x00502C24 File Offset: 0x00500E24
		internal List<Exception> EventExecutionExceptions
		{
			get
			{
				if (this.eventExecutionExceptions == null)
				{
					this.eventExecutionExceptions = new List<Exception>();
				}
				return this.eventExecutionExceptions;
			}
		}

		// Token: 0x17003C4F RID: 15439
		// (get) Token: 0x0600C771 RID: 51057 RVA: 0x00502C3F File Offset: 0x00500E3F
		public ReadOnlyCollection<Exception> ExecutionExceptions
		{
			get
			{
				return new ReadOnlyCollection<Exception>(this.EventExecutionExceptions);
			}
		}

		// Token: 0x0600C772 RID: 51058 RVA: 0x00502C4C File Offset: 0x00500E4C
		internal string GetCompoundExceptionString()
		{
			StringBuilder stringBuilder = new StringBuilder();
			foreach (Exception ex in this.EventExecutionExceptions)
			{
				stringBuilder.Append("\n");
				stringBuilder.Append(ex.ToString());
			}
			return stringBuilder.ToString();
		}

		// Token: 0x040080E0 RID: 32992
		private const string SPEventExecutionScopeDataKey = "_SPEventExectionScopeData";

		// Token: 0x040080E1 RID: 32993
		private List<Exception> eventExecutionExceptions;
	}
}
