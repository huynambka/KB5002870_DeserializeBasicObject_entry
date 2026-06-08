using System;
using System.Globalization;
using System.Runtime.InteropServices;
using System.Threading;
using Microsoft.Office.Server.Diagnostics;
using Microsoft.Office.Server.Search.Internal.Administration;
using Microsoft.Office.Server.Security;

namespace Microsoft.Office.Server.Search.Administration;

internal class TaskScheduler
{
	private CultureInfo cultureInfo;

	private TaskTrigger taskTrigger;

	private string triggerDescription;

	private DateTime nextStart;

	private string taskFileName;

	private Exception threadException;

	internal static Guid ITaskGuid;

	internal static Guid CTaskGuid;

	internal string TaskFileName
	{
		get
		{
			return taskFileName;
		}
		set
		{
			taskFileName = value;
		}
	}

	internal TaskScheduler()
		: this(default(TaskTrigger))
	{
	}

	internal TaskScheduler(TaskTrigger trigger)
		: this(SearchAdminUtils.ServerCulture, trigger)
	{
	}

	internal TaskScheduler(CultureInfo ci, TaskTrigger trigger)
	{
		cultureInfo = ci;
		taskTrigger = trigger;
	}

	static TaskScheduler()
	{
		ITaskGuid = Marshal.GenerateGuidForType(typeof(ITask));
		CTaskGuid = new Guid("148BD520-A2AB-11CE-B11F-00AA00530503");
	}

	internal ITask OpenTask(string name)
	{
		try
		{
			ITaskScheduler taskScheduler = new CTaskScheduler();
			taskScheduler.Activate(name, ref ITaskGuid, out var obj);
			if (Marshal.IsComObject(taskScheduler))
			{
				Marshal.ReleaseComObject(taskScheduler);
			}
			return (ITask)obj;
		}
		catch
		{
			return null;
		}
	}

	private ITask GetITask(string fileName)
	{
		string taskName = "temp";
		if (!string.IsNullOrEmpty(TaskFileName))
		{
			taskName = TaskFileName;
		}
		ITaskScheduler taskScheduler = new CTaskScheduler();
		taskScheduler.NewWorkItem(taskName, ref CTaskGuid, ref ITaskGuid, out var obj);
		if (Marshal.IsComObject(taskScheduler))
		{
			Marshal.ReleaseComObject(taskScheduler);
		}
		return (ITask)obj;
	}

	private static ITaskTrigger GetITaskTrigger(ITask itaskArg, TaskTrigger taskTriggerArg)
	{
		ushort NewTriggerIndex = 0;
		itaskArg.CreateTrigger(out NewTriggerIndex, out var Trigger);
		Trigger.SetTrigger(ref taskTriggerArg);
		return Trigger;
	}

	private string GetTriggerDescription(TaskTrigger taskTriggerArg)
	{
		ITask iTask = GetITask(TaskFileName);
		ITaskTrigger iTaskTrigger = GetITaskTrigger(iTask, taskTriggerArg);
		iTaskTrigger.GetTriggerString(out var TriggerString);
		return Marshal.PtrToStringAuto(TriggerString);
	}

	private DateTime GetNextStartDateTime(TaskTrigger taskTriggerArg)
	{
		ITask iTask = GetITask(TaskFileName);
		GetITaskTrigger(iTask, taskTriggerArg);
		SystemTime NextRun = default(SystemTime);
		iTask.GetNextRunTime(ref NextRun);
		return new DateTime(NextRun.Year, NextRun.Month, NextRun.Day, NextRun.Hour, NextRun.Minute, NextRun.Second);
	}

	private void GetTriggerDescriptionInSecurityContext()
	{
		try
		{
			Microsoft.Office.Server.Security.SecurityContext.RunAsProcess(delegate
			{
				triggerDescription = string.Empty;
				triggerDescription = GetTriggerDescription(taskTrigger);
			});
		}
		catch (Exception ex)
		{
			ULS.SendTraceTag(2446021u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.High, "Exception in GetTriggerDescriptionInSecurityContext(): {0}", ex.GetType());
			threadException = ex;
		}
	}

	private void GetNextStartDateTimeInSecurityContext()
	{
		try
		{
			Microsoft.Office.Server.Security.SecurityContext.RunAsProcess(delegate
			{
				nextStart = GetNextStartDateTime(taskTrigger);
			});
		}
		catch (Exception ex)
		{
			ULS.SendTraceTag(2446022u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.High, "Exception in GetNextStartDateTimeInSecurityContext(): {0}", ex.GetType());
			threadException = ex;
		}
	}

	private void RunThreadInCultureInfoContext(ThreadStart threadStart)
	{
		Thread thread = new Thread(threadStart);
		if (!thread.CurrentCulture.Equals(cultureInfo))
		{
			thread.CurrentCulture = cultureInfo;
		}
		if (!thread.CurrentUICulture.Equals(cultureInfo))
		{
			thread.CurrentUICulture = cultureInfo;
		}
		threadException = null;
		thread.Start();
		thread.Join();
		if (threadException != null)
		{
			throw threadException;
		}
	}

	internal string GetTriggerDescription()
	{
		ThreadStart threadStart = GetTriggerDescriptionInSecurityContext;
		RunThreadInCultureInfoContext(threadStart);
		return triggerDescription;
	}

	internal DateTime GetNextStartDateTime()
	{
		ThreadStart threadStart = GetNextStartDateTimeInSecurityContext;
		RunThreadInCultureInfoContext(threadStart);
		return nextStart;
	}

	private unsafe static TaskTrigger GetTaskTrigger(byte[] trigger)
	{
		int num = Marshal.SizeOf(typeof(TaskTrigger));
		TaskTrigger result = default(TaskTrigger);
		TaskTrigger* ptr = &result;
		fixed (byte* ptr2 = trigger)
		{
			byte* ptr3 = ptr2;
			byte* ptr4 = (byte*)ptr;
			for (int i = 0; i < num; i++)
			{
				*(ptr4++) = *(ptr3++);
			}
		}
		return result;
	}

	internal static TriggerUpdate GetTriggerUpdate(byte[] trigger, string fileName)
	{
		TaskTrigger taskTrigger = default(TaskTrigger);
		taskTrigger = GetTaskTrigger(trigger);
		TriggerUpdate result = default(TriggerUpdate);
		TaskScheduler taskScheduler = new TaskScheduler(taskTrigger);
		taskScheduler.TaskFileName = fileName;
		result.description = taskScheduler.GetTriggerDescription();
		result.nextStart = taskScheduler.GetNextStartDateTime();
		return result;
	}
}
