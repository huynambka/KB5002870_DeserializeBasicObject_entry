using System;
using System.Threading;
using System.Web;
using Cobalt;
using Microsoft.SharePoint.Diagnostics;

namespace Microsoft.SharePoint.Utilities
{
	// Token: 0x020010C2 RID: 4290
	internal class AspCallContextSlot : CallContext.Slot
	{
		// Token: 0x1700342E RID: 13358
		// (get) Token: 0x0600ACB7 RID: 44215 RVA: 0x004582DC File Offset: 0x004564DC
		public override bool IsAvailable
		{
			get
			{
				return HttpContext.Current != null;
			}
		}

		// Token: 0x1700342F RID: 13359
		// (get) Token: 0x0600ACB8 RID: 44216 RVA: 0x004582E9 File Offset: 0x004564E9
		public override bool IsInUse
		{
			get
			{
				return HttpContext.Current != null && HttpContext.Current.Items["Cobalt.CallContextSlot.CallContext"] != null;
			}
		}

		// Token: 0x17003430 RID: 13360
		// (get) Token: 0x0600ACB9 RID: 44217 RVA: 0x0045830E File Offset: 0x0045650E
		protected override object Id
		{
			get
			{
				return HttpContext.Current.Items["Cobalt.CallContextSlot.Id"];
			}
		}

		// Token: 0x0600ACBA RID: 44218 RVA: 0x00458324 File Offset: 0x00456524
		public override CallContext GetCallContext()
		{
			object obj = HttpContext.Current.Items["Cobalt.CallContextSlot.CallContext"];
			CallContext callContext = obj as CallContext;
			if (obj != null && callContext == null)
			{
				ULS.SendTraceTag(22848198U, ULSCat.msoulscat_WSS_Cobalt, ULSTraceLevel.Unexpected, string.Format("Object {0} has been set as the CallContext for this HTTP request, but it is not a Cobalt CallContext object. Functionality depending on CallContext is jeopardized.", obj));
				HttpContext.Current.Items["Cobalt.CallContextSlot.CallContext"] = null;
			}
			return callContext;
		}

		// Token: 0x0600ACBB RID: 44219 RVA: 0x00458388 File Offset: 0x00456588
		protected override void OnSetCallContext(CallContext callContext)
		{
			object obj = HttpContext.Current.Items["Cobalt.CallContextSlot.CallContext"];
			if (obj != null)
			{
				throw new InvalidOperationException(string.Format("HTTP Request {0} already has a CallContext", this.Id));
			}
			HttpContext.Current.Items["Cobalt.CallContextSlot.CallContext"] = callContext;
			HttpContext.Current.Items["Cobalt.CallContextSlot.Id"] = AspCallContextSlot._callIdAllocator.New();
		}

		// Token: 0x0600ACBC RID: 44220 RVA: 0x004583FC File Offset: 0x004565FC
		protected override void OnClearCallContext(CallContext callContext)
		{
			object obj = HttpContext.Current.Items["Cobalt.CallContextSlot.CallContext"];
			if (!object.ReferenceEquals(obj, callContext))
			{
				throw new InvalidOperationException(string.Format("The specified CallContext is not associated to the Slot on the current HTTP request, ID {0}.", this.Id));
			}
			HttpContext.Current.Items["Cobalt.CallContextSlot.CallContext"] = null;
		}

		// Token: 0x17003431 RID: 13361
		// (get) Token: 0x0600ACBD RID: 44221 RVA: 0x00458454 File Offset: 0x00456654
		// (set) Token: 0x0600ACBE RID: 44222 RVA: 0x004584C2 File Offset: 0x004566C2
		protected override int ActiveEnsurersCount
		{
			get
			{
				object obj = HttpContext.Current.Items["Cobalt.CallContextSlot.ActiveEnsurersCount"];
				if (obj != null && !(obj is int))
				{
					ULS.SendTraceTag(22848199U, ULSCat.msoulscat_WSS_Cobalt, ULSTraceLevel.Unexpected, string.Format("CallContext ActiveEnsurersCount has been set to {0} for this HTTP request, but it is not an integer type. Functionality depending on CallContext is jeopardized.", obj));
					HttpContext.Current.Items["Cobalt.CallContextSlot.ActiveEnsurersCount"] = null;
				}
				return (int)(obj ?? 0);
			}
			set
			{
				HttpContext.Current.Items["Cobalt.CallContextSlot.ActiveEnsurersCount"] = value;
			}
		}

		// Token: 0x0600ACBF RID: 44223 RVA: 0x004584DE File Offset: 0x004566DE
		public override string ToString()
		{
			return string.Format("ASP.NET CallContext Slot for Call {0}", this.Id);
		}

		// Token: 0x0400633A RID: 25402
		private const string IdKey = "Cobalt.CallContextSlot.Id";

		// Token: 0x0400633B RID: 25403
		private const string CallContextKey = "Cobalt.CallContextSlot.CallContext";

		// Token: 0x0400633C RID: 25404
		private const string ActiveEnsurersCountKey = "Cobalt.CallContextSlot.ActiveEnsurersCount";

		// Token: 0x0400633D RID: 25405
		public static readonly Guid KillSwitchId = new Guid("28192956-3FFD-4ACD-9ED4-3AC207FC0D5D");

		// Token: 0x0400633E RID: 25406
		private static AspCallContextSlot.IntegerIdAllocator _callIdAllocator = default(AspCallContextSlot.IntegerIdAllocator);

		// Token: 0x020010C3 RID: 4291
		private struct IntegerIdAllocator
		{
			// Token: 0x0600ACC2 RID: 44226 RVA: 0x00458514 File Offset: 0x00456714
			public int New()
			{
				return Interlocked.Increment(ref this._latestId);
			}

			// Token: 0x0400633F RID: 25407
			private int _latestId;
		}
	}
}
