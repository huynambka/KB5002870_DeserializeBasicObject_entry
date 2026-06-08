using System;
using System.Collections.Generic;
using System.Globalization;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Library;

namespace Microsoft.SharePoint.Administration;

internal class SPMultiInstanceJobDBSelector<T> where T : SPJobDefinition, new()
{
	private string m_defaultJobName;

	private string m_jobCountOverridePropertyName;

	private int m_jobCount = -1;

	private T m_job;

	private int m_maxJobCount;

	internal bool CanEnableJob => JobIndex < JobCount;

	private int JobIndex
	{
		get
		{
			int result = 0;
			string name = m_job.Name;
			if (name != null && name.Length > m_defaultJobName.Length && name.StartsWith(m_defaultJobName, StringComparison.OrdinalIgnoreCase))
			{
				string s = name.Substring(m_defaultJobName.Length);
				if (!int.TryParse(s, out result))
				{
					result = 0;
				}
			}
			return result;
		}
	}

	private int JobCount
	{
		get
		{
			if (m_jobCount == -1)
			{
				int num = m_maxJobCount;
				if (!string.IsNullOrEmpty(m_jobCountOverridePropertyName) && SPFarm.Local.InitializationSettings.ContainsKey(m_jobCountOverridePropertyName))
				{
					int num2 = SPFarm.Local.InitializationSettings.GetValueOrDefault(m_jobCountOverridePropertyName, 1);
					if (num2 > num || num2 <= 0)
					{
						ULS.SendTraceTag(8192667u, ULSCat.msoulscat_WSS_Files, ULSTraceLevel.High, "JobCount - Override Count is above existing number of jobs. Falling back to existing number of jobs - JobType - [{0}]", typeof(T).ToString());
						num2 = num;
					}
					num = num2;
				}
				m_jobCount = num;
			}
			return m_jobCount;
		}
	}

	private SPJobDefinitionCollection JobDefinitions
	{
		get
		{
			if (m_job.WebApplication != null)
			{
				return m_job.WebApplication.JobDefinitions;
			}
			throw new NotImplementedException("Unsupported for service based jobdefinitions");
		}
	}

	internal SPMultiInstanceJobDBSelector(T job, string defaultJobName, string jobCountOverridePropertyName, int maxJobCount)
	{
		if (job == null)
		{
			throw new ArgumentNullException("job");
		}
		if (string.IsNullOrEmpty(defaultJobName))
		{
			throw new ArgumentNullException("defaultJobName");
		}
		m_job = job;
		m_defaultJobName = defaultJobName;
		m_jobCountOverridePropertyName = jobCountOverridePropertyName;
		m_maxJobCount = maxJobCount;
	}

	internal static IEnumerable<string> GetJobNames(string defaultJobName, int count)
	{
		if (string.IsNullOrEmpty(defaultJobName))
		{
			throw new ArgumentNullException("defaultJobName");
		}
		List<string> list = new List<string>(count);
		for (int i = 0; i < count; i++)
		{
			list.Add(defaultJobName + ((i == 0) ? string.Empty : i.ToString(CultureInfo.InvariantCulture)));
		}
		return list;
	}

	internal bool CanExecute(SPContentDatabase db)
	{
		if (db == null)
		{
			throw new ArgumentNullException("db");
		}
		bool flag = false;
		if (SPFarm.CheckFlag((ServerDebugFlags)25035))
		{
			byte[] value = db.Id.ToByteArray();
			int num = BitConverter.ToInt32(value, 12);
			flag = JobIndex == Math.Abs(num % JobCount);
		}
		else
		{
			flag = string.Equals(m_job.Name, m_defaultJobName);
		}
		ULS.SendTraceTag(8192666u, ULSCat.msoulscat_WSS_Files, (flag || SPFarm.CheckFlag((ServerDebugFlags)25027)) ? ULSTraceLevel.Medium : ULSTraceLevel.Verbose, "CanExecute - [Database={0}][DBId={1}][JobName={2}][shouldExecuteOnDatabase={3}]", db.Name, db.Id, m_job.Name, flag);
		return flag;
	}
}
