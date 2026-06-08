using System;
using System.Diagnostics.Tracing;
using Microsoft.Office.Web.Common;

namespace Microsoft.Office.ServiceInfrastructure.Runtime.SystemHealth;

[EventSource(Name = "Microsoft-OfficeOsi-Health")]
internal class OsiSystemHealthEventSource : EventSource
{
	private const string UnknownString = "<unknown>";

	private static readonly OsiSystemHealthEventSource Singleton = new OsiSystemHealthEventSource();

	[NonEvent]
	public static void ActivityStarted(string activityName, LogCategory activityCategory, SystemHealthType activityType)
	{
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		Singleton.WriteActivityStarted(activityName ?? "<unknown>", Log.GetCategoryName(activityCategory) ?? "<unknown>", activityType.ToString());
	}

	[Event(1, Version = 1, Level = EventLevel.Informational)]
	private unsafe void WriteActivityStarted(string activityName, string activityCategory, string activityType)
	{
		EventData* ptr = stackalloc EventData[3];
		fixed (char* ptr2 = activityName)
		{
			fixed (char* ptr3 = activityCategory)
			{
				fixed (char* ptr4 = activityType)
				{
					ptr->DataPointer = (IntPtr)ptr2;
					checked
					{
						ptr->Size = (activityName.Length + 1) * 2;
						ptr[1].DataPointer = (IntPtr)ptr3;
						ptr[1].Size = (activityCategory.Length + 1) * 2;
					}
					((EventData*)((byte*)ptr + checked((nint)2 * unchecked((nint)sizeof(EventData)))))->DataPointer = (IntPtr)ptr4;
					((EventData*)((byte*)ptr + checked((nint)2 * unchecked((nint)sizeof(EventData)))))->Size = checked((activityType.Length + 1) * 2);
				}
			}
		}
		WriteEventCore(1, 3, ptr);
	}

	[NonEvent]
	public static void ActivityCompleted(string activityName, LogCategory activityCategory, SystemHealthType activityType, SystemHealthCompletionType activityCompletionType, TimeSpan duration)
	{
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		Singleton.WriteActivityCompleted(activityName ?? "<unknown>", Log.GetCategoryName(activityCategory) ?? "<unknown>", activityType.ToString(), activityCompletionType.ToString(), checked((long)duration.TotalMilliseconds));
	}

	[Event(2, Version = 1, Level = EventLevel.Informational)]
	private unsafe void WriteActivityCompleted(string activityName, string activityCategory, string activityType, string activityCompletionType, long durationMillies)
	{
		EventData* ptr = stackalloc EventData[5];
		fixed (char* ptr2 = activityName)
		{
			fixed (char* ptr3 = activityCategory)
			{
				fixed (char* ptr4 = activityType)
				{
					fixed (char* ptr5 = activityCompletionType)
					{
						ptr->DataPointer = (IntPtr)ptr2;
						checked
						{
							ptr->Size = (activityName.Length + 1) * 2;
							ptr[1].DataPointer = (IntPtr)ptr3;
							ptr[1].Size = (activityCategory.Length + 1) * 2;
						}
						((EventData*)((byte*)ptr + checked((nint)2 * unchecked((nint)sizeof(EventData)))))->DataPointer = (IntPtr)ptr4;
						((EventData*)((byte*)ptr + checked((nint)2 * unchecked((nint)sizeof(EventData)))))->Size = checked((activityType.Length + 1) * 2);
						((EventData*)((byte*)ptr + checked((nint)3 * unchecked((nint)sizeof(EventData)))))->DataPointer = (IntPtr)ptr5;
						((EventData*)((byte*)ptr + checked((nint)3 * unchecked((nint)sizeof(EventData)))))->Size = checked((activityCompletionType.Length + 1) * 2);
					}
				}
			}
		}
		((EventData*)((byte*)ptr + checked((nint)4 * unchecked((nint)sizeof(EventData)))))->DataPointer = (IntPtr)(&durationMillies);
		((EventData*)((byte*)ptr + checked((nint)4 * unchecked((nint)sizeof(EventData)))))->Size = 8;
		WriteEventCore(2, 5, ptr);
	}
}
