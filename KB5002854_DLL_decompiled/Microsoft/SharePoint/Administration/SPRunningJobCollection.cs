using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Security.Permissions;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.Administration;

[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public sealed class SPRunningJobCollection : SPBaseCollection
{
	internal enum RunningJobFields
	{
		Min = 0,
		ServiceId = 0,
		WebApplicationId = 1,
		JobDefinitionId = 2,
		JobDefinitionTitle = 3,
		ServerId = 4,
		Status = 5,
		StartTime = 6,
		CurrentTarget = 7,
		TargetCount = 8,
		CurrentTargetPercentDone = 9,
		Max = 10
	}

	private SPPersistedObject m_parent;

	private List<SPRunningJob> m_runningJobs;

	private bool m_bRunningJobsDataInited;

	public SPPersistedObject Parent => m_parent;

	[Obsolete("Use Parent as SPService instead.", false)]
	public SPService Service => m_parent as SPService;

	[Obsolete("Use Parent as SPWebApplication instead.", false)]
	public SPWebApplication WebApplication => m_parent as SPWebApplication;

	public override int Count
	{
		[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
		get
		{
			EnsureRunningJobsData();
			return m_runningJobs.Count;
		}
	}

	internal override bool IsDirty => !m_bRunningJobsDataInited;

	public SPRunningJob this[int index]
	{
		get
		{
			EnsureRunningJobsData();
			if (index < 0 || index >= Count)
			{
				throw new ArgumentOutOfRangeException();
			}
			return m_runningJobs[index];
		}
	}

	internal SPRunningJobCollection(SPFarm farm)
	{
		m_parent = farm;
	}

	internal SPRunningJobCollection(SPService service)
	{
		m_parent = service;
	}

	internal SPRunningJobCollection(SPWebApplication webApp)
	{
		m_parent = webApp;
	}

	internal SPRunningJobCollection(SPServer server)
	{
		m_parent = server;
	}

	internal SPRunningJobCollection(SPJobDefinition jobDefinition)
	{
		m_parent = jobDefinition;
	}

	internal override void Undirty()
	{
		EnsureRunningJobsData();
	}

	internal override object ItemAtIndex(int iIndex)
	{
		return this[iIndex];
	}

	public SPRunningJob GetInstance(Guid jobDefinitionId, string serverName)
	{
		EnsureRunningJobsData();
		foreach (SPRunningJob runningJob in m_runningJobs)
		{
			if (runningJob.JobDefinitionId == jobDefinitionId && runningJob.ServerName == serverName)
			{
				return runningJob;
			}
		}
		throw new ArgumentOutOfRangeException();
	}

	private void EnsureRunningJobsData()
	{
		if (m_bRunningJobsDataInited)
		{
			return;
		}
		m_runningJobs = new List<SPRunningJob>();
		using (SPSqlCommand sPSqlCommand = SPStoredProceduresConfig.proc_GetTimerRunningJobs((Parent as SPService != null) ? new Guid?(Parent.Id) : ((Guid?)null), (Parent as SPWebApplication != null) ? new Guid?(Parent.Id) : ((Guid?)null), (Parent as SPServer != null) ? new Guid?(Parent.Id) : ((Guid?)null), (Parent as SPJobDefinition != null) ? new Guid?(Parent.Id) : ((Guid?)null)))
		{
			using SqlDataReader sqlDataReader = SPConfigurationDatabase.Local.SqlSession.ExecuteReader(sPSqlCommand, CommandBehavior.CloseConnection);
			while (sqlDataReader.Read())
			{
				int @int = sqlDataReader.GetInt32(7);
				int int2 = sqlDataReader.GetInt32(8);
				double num = (double)@int / (double)int2 * 100.0;
				if (@int < int2 && !sqlDataReader.IsDBNull(9))
				{
					int int3 = sqlDataReader.GetInt32(9);
					num += (double)(int3 / int2);
				}
				int num2 = (int)num;
				if (num2 < 0)
				{
					num2 = 0;
				}
				else if (num2 > 100)
				{
					num2 = 100;
				}
				Guid webApplicationId = Guid.Empty;
				if (!sqlDataReader.IsDBNull(1))
				{
					webApplicationId = sqlDataReader.GetGuid(1);
				}
				m_runningJobs.Add(new SPRunningJob(this, sqlDataReader.GetGuid(4), sqlDataReader.GetGuid(0), webApplicationId, sqlDataReader.GetGuid(2), sqlDataReader.GetString(3), (SPRunningJobStatus)sqlDataReader.GetInt32(5), sqlDataReader.GetDateTime(6), num2));
			}
		}
		m_bRunningJobsDataInited = true;
	}
}
