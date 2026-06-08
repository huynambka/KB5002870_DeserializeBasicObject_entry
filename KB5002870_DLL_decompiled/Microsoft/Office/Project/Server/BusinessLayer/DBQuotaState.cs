using System;
using Microsoft.Office.Project.Server.Administration;
using Microsoft.Office.Project.Server.Base;

namespace Microsoft.Office.Project.Server.BusinessLayer;

internal class DBQuotaState : IDBQuotaState
{
	private Lazy<ProjectInstance> _projectInstance;

	public bool IsServiceDatabaseOverQuota
	{
		get
		{
			return _projectInstance.Value.IsServiceDatabaseOverQuota;
		}
		set
		{
			_projectInstance.Value.IsServiceDatabaseOverQuota = value;
			_projectInstance.Value.Update();
		}
	}

	public static IDBQuotaState GetInstance(IPlatformContext context)
	{
		return new DBQuotaState(context);
	}

	private DBQuotaState(IPlatformContext context)
	{
		Func<ProjectInstance> valueFactory = () => context.GetProjectInstance();
		_projectInstance = new Lazy<ProjectInstance>(valueFactory);
	}
}
