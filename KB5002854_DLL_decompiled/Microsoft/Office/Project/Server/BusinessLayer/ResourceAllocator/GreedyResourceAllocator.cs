using System;
using System.Collections.Generic;

namespace Microsoft.Office.Project.Server.BusinessLayer.ResourceAllocator;

public class GreedyResourceAllocator : BaseResourceAllocator
{
	private class RoleUsage
	{
		public Guid roleUID;

		public int timeframe;

		public double capacity;

		public double usage;

		public double hire;

		public double intlHireCapacity;

		public double tempReq;

		public double tempHire;

		public double tempIntlHire;

		public double avail => capacity + hire + intlHireCapacity + tempIntlHire - usage;

		public RoleUsage(Guid aRoleUID, int aTimeframe, double aCapacity)
		{
			roleUID = aRoleUID;
			timeframe = aTimeframe;
			capacity = aCapacity;
		}
	}

	private class DependencyData
	{
		private Guid main;

		private Dictionary<Guid, DependencyData> depOn = new Dictionary<Guid, DependencyData>();

		private Dictionary<Guid, DependencyData> exclW = new Dictionary<Guid, DependencyData>();

		private bool bOnce;

		public DependencyData(Guid aMain)
		{
			main = aMain;
		}

		public void AddDependsOn(DependencyData aDepOn)
		{
			if (!depOn.ContainsKey(aDepOn.main))
			{
				depOn.Add(aDepOn.main, aDepOn);
			}
		}

		public void AddExclusiveWith(DependencyData aExcl)
		{
			if (!exclW.ContainsKey(aExcl.main))
			{
				exclW.Add(aExcl.main, aExcl);
			}
		}

		public bool IsDependableOn(Guid projId)
		{
			if (bOnce)
			{
				return false;
			}
			bOnce = true;
			try
			{
				if (depOn.ContainsKey(projId))
				{
					return true;
				}
				foreach (KeyValuePair<Guid, DependencyData> item in depOn)
				{
					if (item.Value.IsDependableOn(projId))
					{
						return true;
					}
				}
			}
			finally
			{
				bOnce = false;
			}
			return false;
		}

		public bool IsExclusiveWith(Guid projId)
		{
			if (bOnce)
			{
				return false;
			}
			bOnce = true;
			try
			{
				if (exclW.ContainsKey(projId))
				{
					return true;
				}
				foreach (KeyValuePair<Guid, DependencyData> item in depOn)
				{
					if (item.Value.IsExclusiveWith(projId))
					{
						return true;
					}
				}
			}
			finally
			{
				bOnce = false;
			}
			return false;
		}

		public bool IsCompatibleWith(Dictionary<Guid, DecisionStatus> projs, bool selfIn)
		{
			foreach (KeyValuePair<Guid, DecisionStatus> proj in projs)
			{
				if (selfIn && (proj.Value == DecisionStatus.ForceOut || proj.Value == DecisionStatus.Out) && IsDependableOn(proj.Key))
				{
					return false;
				}
				if (selfIn && (proj.Value == DecisionStatus.ForceIn || proj.Value == DecisionStatus.In) && IsExclusiveWith(proj.Key))
				{
					return false;
				}
			}
			return true;
		}
	}

	private double rBudget;

	private double[] workBudget;

	private Dictionary<RoleTimeKey, RoleUsage> roleUsage = new Dictionary<RoleTimeKey, RoleUsage>(1000);

	private List<ProjRoleHireData> hires;

	private Dictionary<Guid, DependencyData> dependencies = new Dictionary<Guid, DependencyData>(10);

	public override double Value
	{
		get
		{
			double num = 0.0;
			foreach (ProjectData proj in projs)
			{
				DecisionStatus decisionStatus = projDecs[proj.UID];
				if (decisionStatus == DecisionStatus.ForceIn || decisionStatus == DecisionStatus.In)
				{
					num += proj.Priority;
				}
			}
			return num;
		}
	}

	private void ClearRoleUsageCache(ProjectData proj)
	{
		for (int i = proj.start; i <= nTimeframes; i++)
		{
			foreach (KeyValuePair<Guid, double> role in roles)
			{
				RoleTimeKey roleTime = GetRoleTime(role.Key, i);
				if (this.roleUsage.ContainsKey(roleTime))
				{
					RoleUsage roleUsage = this.roleUsage[roleTime];
					roleUsage.tempReq = 0.0;
					roleUsage.tempHire = 0.0;
					roleUsage.tempIntlHire = 0.0;
				}
			}
		}
	}

	private int AllocateProject(ProjectData proj)
	{
		double num = rBudget;
		for (int i = proj.start; i < proj.start + proj.duration && i <= nTimeframes; i++)
		{
			if (base.BudgetType == BudgetMethod.FTE && base.HireExternal)
			{
				num = workBudget[i];
			}
			foreach (KeyValuePair<Guid, double> role in roles)
			{
				if (!GetProjRoleTimeReq(proj.UID, role.Key, i, out var req) || req <= 0.0)
				{
					continue;
				}
				RoleTimeKey roleTime = GetRoleTime(role.Key, i);
				if (!this.roleUsage.ContainsKey(roleTime))
				{
					this.roleUsage.Add(roleTime, new RoleUsage(role.Key, i, 0.0));
				}
				RoleUsage roleUsage = this.roleUsage[roleTime];
				double num2 = req - roleUsage.avail;
				if (num2 <= 0.0)
				{
					roleUsage.tempReq = req;
					continue;
				}
				double num3 = 1.0;
				if (base.HireExternal)
				{
					num = ((base.BudgetType != BudgetMethod.Dollars) ? (num - num2) : (num - num2 * role.Value));
				}
				else
				{
					num3 = ((!(base.WorkTime[i] > 0.0)) ? 0.0 : Math.Ceiling(num2 / base.WorkTime[i]));
					if (base.BudgetType == BudgetMethod.Dollars)
					{
						for (int j = i; j <= nTimeframes; j++)
						{
							num -= num3 * base.WorkTime[j] * role.Value;
						}
					}
					else
					{
						num -= num3;
					}
				}
				if (num < 0.0)
				{
					if (proj.forceStatus == ProjectData.ForceStatus.ForceIn)
					{
						return 0;
					}
					return -1;
				}
				roleUsage.tempReq = req;
				if (base.HireExternal)
				{
					continue;
				}
				roleUsage.tempHire = num3 * base.WorkTime[i];
				for (int k = i + 1; k <= nTimeframes; k++)
				{
					RoleTimeKey roleTime2 = GetRoleTime(role.Key, k);
					if (!this.roleUsage.ContainsKey(roleTime2))
					{
						this.roleUsage.Add(roleTime2, new RoleUsage(role.Key, k, 0.0));
					}
					this.roleUsage[roleTime2].tempIntlHire += num3 * base.WorkTime[k];
				}
			}
		}
		for (int l = proj.start; l < proj.start + proj.duration; l++)
		{
			foreach (KeyValuePair<Guid, double> role2 in roles)
			{
				if (!GetProjRoleTimeReq(proj.UID, role2.Key, l, out var _))
				{
					continue;
				}
				RoleUsage roleUsage2 = this.roleUsage[GetRoleTime(role2.Key, l)];
				if (roleUsage2.avail >= roleUsage2.tempReq)
				{
					roleUsage2.usage += roleUsage2.tempReq;
					roleUsage2.intlHireCapacity += roleUsage2.tempIntlHire;
				}
				else
				{
					int num4 = hires.BinarySearch(GetProjRoleHireData(proj.UID, role2.Key, l, 1));
					if (num4 < 0)
					{
						num4 = ~num4;
					}
					if (!base.HireExternal)
					{
						double num5 = roleUsage2.tempHire;
						roleUsage2.hire += num5;
						int num6 = (int)(roleUsage2.tempHire / base.WorkTime[l]);
						roleUsage2.usage += roleUsage2.tempReq;
						for (int m = l + 1; m <= nTimeframes; m++)
						{
							RoleUsage roleUsage3 = this.roleUsage[GetRoleTime(role2.Key, m)];
							int num7 = (int)((double)num6 * base.WorkTime[m]);
							roleUsage3.intlHireCapacity += num7;
							num5 += (double)num7;
							roleUsage3.tempIntlHire -= num7;
						}
						hires.Insert(num4, new ProjRoleHireData(proj.UID, role2.Key, l, nTimeframes - l + 1, num5, num5 * role2.Value, (int)Math.Round(num5 / base.WorkTime[l])));
					}
					else
					{
						double num8 = roleUsage2.tempReq - roleUsage2.avail;
						roleUsage2.hire += num8;
						roleUsage2.usage += roleUsage2.tempReq;
						hires.Insert(num4, new ProjRoleHireData(proj.UID, role2.Key, l, 1, num8, num8 * role2.Value, 0));
						if (base.BudgetType == BudgetMethod.FTE)
						{
							workBudget[l] -= num8;
						}
					}
				}
				roleUsage2.tempReq = 0.0;
				roleUsage2.tempIntlHire = 0.0;
				roleUsage2.tempHire = 0.0;
			}
		}
		rBudget = num;
		if (proj.forceStatus == ProjectData.ForceStatus.ForceIn)
		{
			projDecs[proj.UID] = DecisionStatus.ForceIn;
		}
		else
		{
			projDecs[proj.UID] = DecisionStatus.In;
		}
		return 1;
	}

	private void BuildAllocatedRoles()
	{
		roleAlloc.Clear();
		foreach (KeyValuePair<ProjRoleTimeKey, double> req in reqs)
		{
			if (projDecs.ContainsKey(req.Key.projectUID))
			{
				DecisionStatus decisionStatus = projDecs[req.Key.projectUID];
				ProjRoleTimeKey key = new ProjRoleTimeKey(req.Key.projectUID, req.Key.roleUID, req.Key.timeframe);
				if (decisionStatus == DecisionStatus.In || decisionStatus == DecisionStatus.ForceIn)
				{
					roleAlloc.Add(key, req.Value * base.AllocThreshold);
				}
			}
		}
	}

	private void RebuildHiredRoles()
	{
		if (hires == null)
		{
			return;
		}
		hires.Sort();
		if (!base.HireExternal)
		{
			for (int i = 0; i < hires.Count; i++)
			{
				roleHire.Add(hires[i]);
			}
			return;
		}
		int num;
		for (num = 0; num < hires.Count; num++)
		{
			Guid projectUID = hires[num].projectUID;
			Guid roleUID = hires[num].roleUID;
			int num2 = num;
			while (num2 < hires.Count && projectUID == hires[num2].projectUID && roleUID == hires[num2].roleUID && (num2 == num || hires[num2 - 1].start == hires[num2].start - 1))
			{
				while (hires[num2].work > 0.0)
				{
					double work = hires[num2].work;
					bool flag = false;
					int j;
					for (j = num2 + 1; j < hires.Count && projectUID == hires[j].projectUID && roleUID == hires[j].roleUID && hires[j - 1].start == hires[j].start - 1; j++)
					{
						if (hires[j].work == 0.0)
						{
							j--;
							flag = true;
							break;
						}
						if (hires[j].work < work)
						{
							work = hires[j].work;
						}
					}
					if (!flag)
					{
						j--;
					}
					int num3 = hires[j].start - hires[num2].start + 1;
					roleHire.Add(new ProjRoleHireData(projectUID, roleUID, hires[num2].start, num3, (double)num3 * work, (double)num3 * work * roles[roleUID], 0));
					for (int k = num2 + 1; k <= j; k++)
					{
						hires[k].work -= work;
					}
					hires[num2].work -= work;
				}
				num2++;
				num++;
			}
			num--;
		}
	}

	public override bool AddDependency(ProjectsDependencyType aType, List<Guid> someProjects)
	{
		if (someProjects == null || someProjects.Count < 2)
		{
			return false;
		}
		DependencyData dependencyData;
		if (dependencies.ContainsKey(someProjects[0]))
		{
			dependencyData = dependencies[someProjects[0]];
		}
		else
		{
			dependencyData = new DependencyData(someProjects[0]);
			dependencies.Add(someProjects[0], dependencyData);
		}
		foreach (Guid someProject in someProjects)
		{
			if (someProject != someProjects[0])
			{
				DependencyData dependencyData2;
				if (dependencies.ContainsKey(someProject))
				{
					dependencyData2 = dependencies[someProject];
				}
				else
				{
					dependencyData2 = new DependencyData(someProject);
					dependencies.Add(someProject, dependencyData2);
				}
				switch (aType)
				{
				case ProjectsDependencyType.DependsOn:
					dependencyData.AddDependsOn(dependencyData2);
					break;
				case ProjectsDependencyType.MutualInclusive:
					dependencyData.AddDependsOn(dependencyData2);
					dependencyData2.AddDependsOn(dependencyData);
					break;
				case ProjectsDependencyType.MutualExclusive:
					dependencyData.AddExclusiveWith(dependencyData2);
					dependencyData2.AddExclusiveWith(dependencyData);
					break;
				}
			}
		}
		return true;
	}

	private int CompareProjectReDependencies(ProjectData project1, ProjectData project2)
	{
		if (project1 == project2)
		{
			return 0;
		}
		if (project1 == null)
		{
			return -1;
		}
		if (project2 == null)
		{
			return 1;
		}
		bool flag = CheckDependencies(project1.UID, project2.UID);
		bool flag2 = CheckDependencies(project2.UID, project1.UID);
		if (flag != flag2)
		{
			if (flag)
			{
				return -1;
			}
			if (flag2)
			{
				return 1;
			}
		}
		return project1.CompareTo(project2);
	}

	private void SortProjectsReDependencies()
	{
		for (int i = 0; i < projs.Count; i++)
		{
			for (int j = i + 1; j < projs.Count; j++)
			{
				if (CompareProjectReDependencies(projs[i], projs[j]) < 0)
				{
					ProjectData value = projs[i];
					projs[i] = projs[j];
					projs[j] = value;
					if (dependencies.ContainsKey(projs[i].UID))
					{
						j = i;
					}
				}
			}
		}
	}

	private bool CheckDependencies(Guid project1Uid, Guid project2Uid)
	{
		if (dependencies.ContainsKey(project1Uid))
		{
			return dependencies[project1Uid].IsDependableOn(project2Uid);
		}
		return false;
	}

	private void InitDecisions()
	{
		projDecs.Clear();
		foreach (ProjectData proj in projs)
		{
			if (proj.forceStatus == ProjectData.ForceStatus.ForceOut)
			{
				projDecs.Add(proj.UID, DecisionStatus.ForceOut);
			}
			else
			{
				projDecs.Add(proj.UID, DecisionStatus.Out);
			}
		}
	}

	private void SignalUnfeasible(ref double usedBudget)
	{
		usedBudget = 0.0;
		InitDecisions();
		base.Status = SolutionStatus.Unfeasible;
	}

	private void InitWorkBudget(double budget)
	{
		if (workBudget == null)
		{
			workBudget = new double[nTimeframes + 1];
		}
		for (int i = 0; i <= nTimeframes; i++)
		{
			workBudget[i] = budget * base.WorkTime[i];
		}
	}

	public override bool Compute(double budget, out double usedBudget, out int iAllocMSec, out int iOptimizeHireMSec)
	{
		iAllocMSec = (iOptimizeHireMSec = -1);
		usedBudget = 0.0;
		try
		{
			if (base.UseDependencies)
			{
				SortProjectsReDependencies();
			}
			else
			{
				projs.Sort((ProjectData p1, ProjectData p2) => -p1.CompareTo(p2));
			}
			if (hires == null)
			{
				hires = new List<ProjRoleHireData>(roles.Count * projs.Count);
			}
			else
			{
				hires.Clear();
			}
			long ticks = DateTime.UtcNow.Ticks;
			Dictionary<Guid, DecisionStatus> dictionary = new Dictionary<Guid, DecisionStatus>(projs.Count);
			Dictionary<Guid, bool> dictionary2 = new Dictionary<Guid, bool>(projs.Count / 2);
			bool flag = true;
			while (flag)
			{
				flag = false;
				rBudget = budget;
				roleUsage.Clear();
				hires.Clear();
				foreach (KeyValuePair<RoleTimeKey, double> cap in caps)
				{
					roleUsage.Add(cap.Key, new RoleUsage(cap.Key.roleUID, cap.Key.timeframe, cap.Value));
					if (cap.Key.timeframe > nTimeframes)
					{
						nTimeframes = cap.Key.timeframe;
					}
				}
				for (int num = 0; num <= nTimeframes; num++)
				{
					if (!base.WorkTime.ContainsKey(num))
					{
						base.WorkTime.Add(num, defaultWorkTime);
					}
				}
				if (base.BudgetType == BudgetMethod.FTE)
				{
					InitWorkBudget(budget);
				}
				roleHire.Clear();
				InitDecisions();
				dictionary.Clear();
				foreach (ProjectData proj in projs)
				{
					if (dictionary2.ContainsKey(proj.UID))
					{
						dictionary.Add(proj.UID, DecisionStatus.Out);
						continue;
					}
					int num2 = 0;
					if (base.UseDependencies && dependencies.ContainsKey(proj.UID) && !dependencies[proj.UID].IsCompatibleWith(dictionary, selfIn: true))
					{
						if (proj.forceStatus == ProjectData.ForceStatus.ForceIn)
						{
							SignalUnfeasible(ref usedBudget);
							return false;
						}
						projDecs[proj.UID] = DecisionStatus.Out;
						num2 = -1;
					}
					if (num2 >= 0)
					{
						num2 = ((proj.forceStatus == ProjectData.ForceStatus.ForceOut) ? (-1) : AllocateProject(proj));
					}
					if (num2 == 0)
					{
						SignalUnfeasible(ref usedBudget);
						return false;
					}
					if (num2 < 0)
					{
						foreach (KeyValuePair<Guid, DecisionStatus> item in dictionary)
						{
							if (base.UseDependencies && (item.Value == DecisionStatus.ForceIn || item.Value == DecisionStatus.In) && dependencies.ContainsKey(item.Key) && dependencies[item.Key].IsDependableOn(proj.UID))
							{
								if (item.Value == DecisionStatus.ForceIn)
								{
									SignalUnfeasible(ref usedBudget);
									return false;
								}
								flag = true;
								dictionary2.Add(item.Key, value: true);
								break;
							}
						}
						if (flag || proj.forceStatus == ProjectData.ForceStatus.ForceOut)
						{
							break;
						}
						ClearRoleUsageCache(proj);
					}
					dictionary.Add(proj.UID, projDecs[proj.UID]);
				}
			}
			ticks = (DateTime.UtcNow.Ticks - ticks) / 10000;
			iAllocMSec = (int)ticks;
			usedBudget = budget - rBudget;
			BuildAllocatedRoles();
			ticks = DateTime.UtcNow.Ticks;
			RebuildHiredRoles();
			ticks = (DateTime.UtcNow.Ticks - ticks) / 10000;
			iOptimizeHireMSec = (int)ticks;
			roleUsage.Clear();
		}
		catch
		{
			base.Status = SolutionStatus.InternalError;
			return false;
		}
		base.Status = SolutionStatus.Suboptimal;
		return true;
	}
}
