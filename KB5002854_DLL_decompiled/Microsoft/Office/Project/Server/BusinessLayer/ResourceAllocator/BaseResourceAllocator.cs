using System;
using System.Collections.Generic;

namespace Microsoft.Office.Project.Server.BusinessLayer.ResourceAllocator;

public abstract class BaseResourceAllocator
{
	public enum ProjectsDependencyType
	{
		DependsOn = 2,
		MutualInclusive = 1,
		MutualExclusive = 0
	}

	public enum SolutionStatus
	{
		Optimal,
		Suboptimal,
		Unfeasible,
		InternalError
	}

	public enum DecisionStatus
	{
		ForceIn,
		ForceOut,
		In,
		Out
	}

	public enum BudgetMethod
	{
		FTE,
		Dollars
	}

	internal List<ProjectData> projs;

	internal Dictionary<Guid, double> roles;

	internal Dictionary<RoleTimeKey, double> caps;

	internal Dictionary<ProjRoleTimeKey, double> reqs;

	internal Dictionary<Guid, DecisionStatus> projDecs;

	internal Dictionary<ProjRoleTimeKey, double> roleAlloc;

	internal List<ProjRoleHireData> roleHire;

	internal Dictionary<int, double> workTime;

	internal double defaultWorkTime;

	internal int nTimeframes;

	private bool _hireExternal;

	private BudgetMethod _budgetType;

	private double _AllocThreshold;

	private SolutionStatus _status;

	private bool _useDependencies;

	private ProjRoleTimeKey prt;

	private RoleTimeKey rtkey;

	private ProjRoleHireData prhd;

	public double AllocThreshold
	{
		get
		{
			return _AllocThreshold;
		}
		set
		{
			_AllocThreshold = value;
		}
	}

	public SolutionStatus Status
	{
		get
		{
			return _status;
		}
		set
		{
			_status = value;
		}
	}

	public BudgetMethod BudgetType
	{
		get
		{
			return _budgetType;
		}
		set
		{
			_budgetType = value;
		}
	}

	public bool UseDependencies
	{
		get
		{
			return _useDependencies;
		}
		set
		{
			_useDependencies = value;
		}
	}

	public bool HireExternal
	{
		get
		{
			return _hireExternal;
		}
		set
		{
			_hireExternal = value;
		}
	}

	public List<ProjectData> Projects => projs;

	public Dictionary<Guid, double> Roles => roles;

	public Dictionary<RoleTimeKey, double> Capacities => caps;

	public Dictionary<ProjRoleTimeKey, double> Requirements => reqs;

	public Dictionary<Guid, DecisionStatus> ProjDecisions => projDecs;

	public Dictionary<ProjRoleTimeKey, double> RoleAllocations => roleAlloc;

	public List<ProjRoleHireData> RoleHire => roleHire;

	public abstract double Value { get; }

	public Dictionary<int, double> WorkTime => workTime;

	public BaseResourceAllocator()
	{
		projs = new List<ProjectData>(100);
		roles = new Dictionary<Guid, double>();
		caps = new Dictionary<RoleTimeKey, double>(1000);
		reqs = new Dictionary<ProjRoleTimeKey, double>();
		projDecs = new Dictionary<Guid, DecisionStatus>();
		roleAlloc = new Dictionary<ProjRoleTimeKey, double>();
		roleHire = new List<ProjRoleHireData>(100);
		workTime = new Dictionary<int, double>(50);
		_useDependencies = true;
		_hireExternal = true;
		_AllocThreshold = 1.0;
		_budgetType = BudgetMethod.Dollars;
	}

	public abstract bool AddDependency(ProjectsDependencyType aType, List<Guid> someProjects);

	public abstract bool Compute(double budget, out double usedBudget, out int iAllocMSec, out int iOptimizeHireMSec);

	protected bool GetProjRoleTimeReq(Guid projUID, Guid roleUID, int time, out double req)
	{
		if (prt == null)
		{
			prt = new ProjRoleTimeKey(projUID, roleUID, time);
		}
		else
		{
			prt.projectUID = projUID;
			prt.roleUID = roleUID;
			prt.timeframe = time;
		}
		if (!reqs.ContainsKey(prt))
		{
			req = 0.0;
			return false;
		}
		req = reqs[prt] * _AllocThreshold;
		return true;
	}

	protected RoleTimeKey GetRoleTime(Guid aRoleUID, int timeFrame)
	{
		if (rtkey == null)
		{
			rtkey = new RoleTimeKey(aRoleUID, timeFrame);
		}
		else
		{
			rtkey.roleUID = aRoleUID;
			rtkey.timeframe = timeFrame;
		}
		return rtkey;
	}

	protected ProjRoleHireData GetProjRoleHireData(Guid aProjectUID, Guid aRoleUID, int aStart, int aDuration)
	{
		if (prhd == null)
		{
			prhd = new ProjRoleHireData(aProjectUID, aRoleUID, aStart, aDuration, 0.0, 0.0, 0);
		}
		else
		{
			prhd.projectUID = aProjectUID;
			prhd.roleUID = aRoleUID;
			prhd.start = aStart;
			prhd.duration = aDuration;
		}
		return prhd;
	}
}
