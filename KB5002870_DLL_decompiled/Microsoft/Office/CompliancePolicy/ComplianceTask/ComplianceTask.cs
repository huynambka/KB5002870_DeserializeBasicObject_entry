using Microsoft.Office.CompliancePolicy.Dar;

namespace Microsoft.Office.CompliancePolicy.ComplianceTask;

public abstract class ComplianceTask<TStore> : DarTask<TStore> where TStore : ComplianceTaskData
{
	private ComplianceServiceProvider complianceServiceProvider;

	public virtual ComplianceServiceProvider ComplianceServiceProvider
	{
		get
		{
			return complianceServiceProvider;
		}
		set
		{
			complianceServiceProvider = value;
		}
	}

	public virtual string WorkloadData
	{
		get
		{
			return string.Empty;
		}
		set
		{
		}
	}

	public virtual string GetWorkloadDataFromWorkload()
	{
		return string.Empty;
	}
}
