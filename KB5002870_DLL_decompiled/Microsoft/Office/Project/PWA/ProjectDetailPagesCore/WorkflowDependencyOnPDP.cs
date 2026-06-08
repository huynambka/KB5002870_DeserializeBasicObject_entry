using System;
using System.Collections.Generic;
using System.Data;
using System.Globalization;

namespace Microsoft.Office.Project.PWA.ProjectDetailPagesCore;

internal class WorkflowDependencyOnPDP
{
	internal enum DependencyTypeValues
	{
		NewProject,
		StageStatus,
		EptOnlyVisible,
		OnlyVisible,
		Visible,
		DependencyValueCount
	}

	private const int Columns_DependencyType = 0;

	private const int Columns_ItemName = 1;

	public readonly Guid PDPUid;

	private readonly PDPDependencyInformation[] pdpDependencies;

	private readonly Exception requestException;

	public bool ExceptionRequestingDependencies => null != requestException;

	public string ExceptionMessage
	{
		get
		{
			if (requestException == null)
			{
				return string.Empty;
			}
			return requestException.Message;
		}
	}

	public PDPDependencyInformation NewProjectDependency => GetDependencyInfo(DependencyTypeValues.NewProject);

	public PDPDependencyInformation WorkflowStageStatusDependency => GetDependencyInfo(DependencyTypeValues.StageStatus);

	public PDPDependencyInformation OnlyVisiblePDPInStageDependency => GetDependencyInfo(DependencyTypeValues.OnlyVisible);

	public PDPDependencyInformation OnlyVisiblePDPInEPTDependency => GetDependencyInfo(DependencyTypeValues.EptOnlyVisible);

	public PDPDependencyInformation WorkflowDisplaysPDPDependency => GetDependencyInfo(DependencyTypeValues.Visible);

	public static WorkflowDependencyOnPDP GetInstance(Guid pdpUid, DataSet dependencyDataSet)
	{
		List<PDPDependencyInformation> list = new List<PDPDependencyInformation>();
		for (int i = 0; i < Convert.ToInt32(DependencyTypeValues.DependencyValueCount, CultureInfo.InvariantCulture); i++)
		{
			list.Add(new PDPDependencyInformation());
		}
		try
		{
			FillDependencyInfoFromDataSet(dependencyDataSet, list);
		}
		catch (IndexOutOfRangeException exception)
		{
			return GetInstance(pdpUid, exception);
		}
		return GetInstance(pdpUid, list.ToArray(), null);
	}

	public static WorkflowDependencyOnPDP GetInstance(Guid PdpUid, Exception exception)
	{
		return GetInstance(PdpUid, null, exception);
	}

	internal static WorkflowDependencyOnPDP GetInstance(Guid pdpUid, PDPDependencyInformation[] dependencies, Exception excepion)
	{
		return new WorkflowDependencyOnPDP(pdpUid, dependencies, excepion);
	}

	private static void FillDependencyInfoFromDataSet(DataSet dependencyDataSet, List<PDPDependencyInformation> pdpDependencyInfo)
	{
		foreach (DataRow row in dependencyDataSet.Tables[0].Rows)
		{
			string itemName = string.Empty;
			if (row[1] != null)
			{
				itemName = Convert.ToString(row[1], CultureInfo.InvariantCulture);
			}
			int index = Convert.ToInt32(row[0], CultureInfo.InvariantCulture);
			pdpDependencyInfo[index].AddDependency(itemName);
		}
	}

	protected WorkflowDependencyOnPDP(Guid pdpUid, PDPDependencyInformation[] dependencies, Exception exception)
	{
		PDPUid = pdpUid;
		pdpDependencies = dependencies;
		requestException = exception;
	}

	private PDPDependencyInformation GetDependencyInfo(DependencyTypeValues depType)
	{
		int num = Convert.ToInt32(depType, CultureInfo.InvariantCulture);
		if (pdpDependencies == null || num >= pdpDependencies.Length)
		{
			return new PDPDependencyInformation();
		}
		return pdpDependencies[num];
	}
}
