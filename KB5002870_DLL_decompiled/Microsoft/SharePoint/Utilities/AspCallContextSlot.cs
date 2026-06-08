using System;
using System.Threading;
using System.Web;
using Cobalt;
using Microsoft.SharePoint.Diagnostics;

namespace Microsoft.SharePoint.Utilities;

internal class AspCallContextSlot : CallContext.Slot
{
	private struct IntegerIdAllocator
	{
		private int _latestId;

		public int New()
		{
			return Interlocked.Increment(ref _latestId);
		}
	}

	private const string IdKey = "Cobalt.CallContextSlot.Id";

	private const string CallContextKey = "Cobalt.CallContextSlot.CallContext";

	private const string ActiveEnsurersCountKey = "Cobalt.CallContextSlot.ActiveEnsurersCount";

	public static readonly Guid KillSwitchId = new Guid("28192956-3FFD-4ACD-9ED4-3AC207FC0D5D");

	private static IntegerIdAllocator _callIdAllocator = default(IntegerIdAllocator);

	public override bool IsAvailable => HttpContext.Current != null;

	public override bool IsInUse
	{
		get
		{
			if (HttpContext.Current != null)
			{
				return HttpContext.Current.Items["Cobalt.CallContextSlot.CallContext"] != null;
			}
			return false;
		}
	}

	protected override object Id => HttpContext.Current.Items["Cobalt.CallContextSlot.Id"];

	protected override int ActiveEnsurersCount
	{
		get
		{
			object obj = HttpContext.Current.Items["Cobalt.CallContextSlot.ActiveEnsurersCount"];
			if (obj != null && !(obj is int))
			{
				ULS.SendTraceTag(22848199u, ULSCat.msoulscat_WSS_Cobalt, ULSTraceLevel.Unexpected, $"CallContext ActiveEnsurersCount has been set to {obj} for this HTTP request, but it is not an integer type. Functionality depending on CallContext is jeopardized.");
				HttpContext.Current.Items["Cobalt.CallContextSlot.ActiveEnsurersCount"] = null;
			}
			return (int)(obj ?? ((object)0));
		}
		set
		{
			HttpContext.Current.Items["Cobalt.CallContextSlot.ActiveEnsurersCount"] = value;
		}
	}

	public override CallContext GetCallContext()
	{
		object obj = HttpContext.Current.Items["Cobalt.CallContextSlot.CallContext"];
		CallContext callContext = obj as CallContext;
		if (obj != null && callContext == null)
		{
			ULS.SendTraceTag(22848198u, ULSCat.msoulscat_WSS_Cobalt, ULSTraceLevel.Unexpected, $"Object {obj} has been set as the CallContext for this HTTP request, but it is not a Cobalt CallContext object. Functionality depending on CallContext is jeopardized.");
			HttpContext.Current.Items["Cobalt.CallContextSlot.CallContext"] = null;
		}
		return callContext;
	}

	protected override void OnSetCallContext(CallContext callContext)
	{
		object obj = HttpContext.Current.Items["Cobalt.CallContextSlot.CallContext"];
		if (obj != null)
		{
			throw new InvalidOperationException($"HTTP Request {Id} already has a CallContext");
		}
		HttpContext.Current.Items["Cobalt.CallContextSlot.CallContext"] = callContext;
		HttpContext.Current.Items["Cobalt.CallContextSlot.Id"] = _callIdAllocator.New();
	}

	protected override void OnClearCallContext(CallContext callContext)
	{
		object objA = HttpContext.Current.Items["Cobalt.CallContextSlot.CallContext"];
		if (!object.ReferenceEquals(objA, callContext))
		{
			throw new InvalidOperationException($"The specified CallContext is not associated to the Slot on the current HTTP request, ID {Id}.");
		}
		HttpContext.Current.Items["Cobalt.CallContextSlot.CallContext"] = null;
	}

	public override string ToString()
	{
		return $"ASP.NET CallContext Slot for Call {Id}";
	}
}
