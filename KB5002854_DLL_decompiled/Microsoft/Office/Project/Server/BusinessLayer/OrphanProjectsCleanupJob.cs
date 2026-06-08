using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using Microsoft.Office.Project.Server.Administration;
using Microsoft.Office.Project.Server.Base;
using Microsoft.SharePoint;

namespace Microsoft.Office.Project.Server.BusinessLayer;

internal class OrphanProjectsCleanupJob : IProjectInstanceLevelTimerJob, IProjectServerTimerJob
{
	public bool IsReadOnlySafe => false;

	public string Description => PSResourceManager.Administration.GetString("timerjob_orphanprojectscleanup_description");

	public string DisplayName => PSResourceManager.Administration.GetString("timerjob_orphanprojectscleanup_title");

	public string Name => "OrphanProjectsCleanupJob";

	public SPSchedule Schedule => ServiceApplicationLevelTimerJob.DefaultDailySchedule;

	public void Execute(IPlatformContext context)
	{
		Type[] array = null;
		try
		{
			array = Assembly.GetExecutingAssembly().GetTypes();
		}
		catch (ReflectionTypeLoadException ex)
		{
			array = ex.Types;
		}
		catch (Exception)
		{
		}
		if (array == null)
		{
			return;
		}
		IEnumerable<Type> enumerable = array.Where((Type item) => item != null && !item.IsAbstract && item.GetInterface(typeof(IProjectCleanupTask).FullName) != null);
		foreach (Type item in enumerable)
		{
			IProjectCleanupTask projectCleanupTask = Activator.CreateInstance(item) as IProjectCleanupTask;
			projectCleanupTask.ExecuteTask(context);
		}
	}
}
