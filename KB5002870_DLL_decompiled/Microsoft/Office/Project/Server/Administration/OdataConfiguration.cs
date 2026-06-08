using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Runtime.InteropServices;
using Microsoft.SharePoint.Administration;

namespace Microsoft.Office.Project.Server.Administration;

[Guid("BCC32A5C-F46F-4FD7-9BAF-056F57DBF539")]
[Serializable]
internal sealed class OdataConfiguration : SPPersistedObject
{
	[Persisted]
	private Dictionary<string, int> entitySetPageSizeOverrides;

	[Persisted]
	private bool useVerboseErrors;

	[Persisted]
	private int maxResultsPerCollection;

	[Persisted]
	private int defaultMaxPageSize;

	[Persisted]
	private bool acceptCountRequests;

	[Persisted]
	private bool acceptProjectionRequests;

	[Persisted]
	private bool invokeInterceptorsOnLinkDelete;

	public bool UseVerboseErrors
	{
		get
		{
			return useVerboseErrors;
		}
		set
		{
			useVerboseErrors = value;
		}
	}

	public int? MaxResultsPerCollection
	{
		get
		{
			if (maxResultsPerCollection != int.MaxValue)
			{
				return maxResultsPerCollection;
			}
			return null;
		}
		set
		{
			if (value.HasValue)
			{
				maxResultsPerCollection = value.Value;
				defaultMaxPageSize = int.MaxValue;
			}
			else
			{
				maxResultsPerCollection = int.MaxValue;
			}
		}
	}

	public bool AcceptCountRequests
	{
		get
		{
			return acceptCountRequests;
		}
		set
		{
			acceptCountRequests = value;
		}
	}

	public bool AcceptProjectionRequests
	{
		get
		{
			return acceptProjectionRequests;
		}
		set
		{
			acceptProjectionRequests = value;
		}
	}

	public bool InvokeInterceptorsOnLinkDelete
	{
		get
		{
			return invokeInterceptorsOnLinkDelete;
		}
		set
		{
			invokeInterceptorsOnLinkDelete = value;
		}
	}

	public int? DefaultMaxPageSize
	{
		get
		{
			if (defaultMaxPageSize != int.MaxValue)
			{
				return defaultMaxPageSize;
			}
			return null;
		}
		set
		{
			if (value.HasValue)
			{
				defaultMaxPageSize = value.Value;
				maxResultsPerCollection = int.MaxValue;
			}
			else
			{
				defaultMaxPageSize = int.MaxValue;
			}
		}
	}

	public string[] EntitySetsWithMaxPageSizeOverride
	{
		get
		{
			if (entitySetPageSizeOverrides != null)
			{
				return entitySetPageSizeOverrides.Keys.ToArray();
			}
			return new string[0];
		}
	}

	public OdataConfiguration()
	{
	}

	public OdataConfiguration(SPPersistedObject psiService)
		: base("ProjectServerReporting_OdataConfiguration", psiService)
	{
		useVerboseErrors = false;
		maxResultsPerCollection = int.MaxValue;
		defaultMaxPageSize = int.MaxValue;
		acceptCountRequests = true;
		acceptProjectionRequests = true;
		invokeInterceptorsOnLinkDelete = false;
		entitySetPageSizeOverrides = null;
		SetDefaultMaxPageSizeValues();
	}

	public bool HasPageSizeOverride(string entitySetName)
	{
		if (string.IsNullOrWhiteSpace(entitySetName))
		{
			throw new ArgumentException("entitySetName argument cannot be null or empty string");
		}
		if (entitySetPageSizeOverrides != null)
		{
			return entitySetPageSizeOverrides.ContainsKey(entitySetName);
		}
		return false;
	}

	public void ClearEntitySetMaxPageSizeOverride(string entitySetName)
	{
		if (string.IsNullOrWhiteSpace(entitySetName))
		{
			throw new ArgumentException("entitySetName argument cannot be null or empty string");
		}
		if (entitySetName.Equals("*", StringComparison.Ordinal))
		{
			DefaultMaxPageSize = null;
		}
		else if (HasPageSizeOverride(entitySetName))
		{
			entitySetPageSizeOverrides.Remove(entitySetName);
		}
	}

	public void SetMaxPageSizeOverride(string entitySetName, int newPageSize)
	{
		if (string.IsNullOrWhiteSpace(entitySetName))
		{
			throw new ArgumentException("The entitySetName cannot be null or an empty string");
		}
		if (newPageSize < 1)
		{
			throw new ArgumentException("The newPageSize argument must have a positive value");
		}
		if (entitySetName.Equals("*", StringComparison.Ordinal))
		{
			DefaultMaxPageSize = newPageSize;
			return;
		}
		if (DefaultMaxPageSize.HasValue && DefaultMaxPageSize.Value == newPageSize)
		{
			ClearEntitySetMaxPageSizeOverride(entitySetName);
			return;
		}
		if (newPageSize == int.MaxValue)
		{
			ClearEntitySetMaxPageSizeOverride(entitySetName);
			return;
		}
		if (entitySetPageSizeOverrides == null)
		{
			entitySetPageSizeOverrides = new Dictionary<string, int>();
		}
		entitySetPageSizeOverrides[entitySetName] = newPageSize;
	}

	public int GetMaxPageSizeOverride(string entitySetName)
	{
		if (string.IsNullOrWhiteSpace(entitySetName))
		{
			throw new ArgumentException("entitySetName argument cannot be null or empty string");
		}
		if (entitySetPageSizeOverrides == null || !entitySetPageSizeOverrides.TryGetValue(entitySetName, out var value))
		{
			throw new ArgumentException(string.Format(CultureInfo.InvariantCulture, "No override is defined for the specified entity set name: {0}", new object[1] { entitySetName }));
		}
		return value;
	}

	public void ResetAllEntitySetsMaxPageSizeToDefault()
	{
		if (entitySetPageSizeOverrides != null && entitySetPageSizeOverrides.Count > 0)
		{
			entitySetPageSizeOverrides.Clear();
		}
	}

	internal void SetDefaultMaxPageSizeValues()
	{
		DefaultMaxPageSize = 300;
		SetMaxPageSizeOverride("ODATA_RESOURCE_AssignmentBaselineTimephasedDataSet", 2000);
		SetMaxPageSizeOverride("ODATA_RESOURCE_Assignments", 1000);
		SetMaxPageSizeOverride("ODATA_RESOURCE_AssignmentTimephasedDataSet", 2000);
		SetMaxPageSizeOverride("ODATA_RESOURCE_CostConstraintScenarios", 1000);
		SetMaxPageSizeOverride("ODATA_RESOURCE_CostScenarioProjects", 2000);
		SetMaxPageSizeOverride("ODATA_RESOURCE_Deliverables", 1000);
		SetMaxPageSizeOverride("ODATA_RESOURCE_EngagementTimephasedDataSet", 2000);
		SetMaxPageSizeOverride("ODATA_RESOURCE_Issues", 1000);
		SetMaxPageSizeOverride("ODATA_RESOURCE_IssueTaskAssociations", 2000);
		SetMaxPageSizeOverride("ODATA_RESOURCE_PortfolioAnalysisProjects", 2000);
		SetMaxPageSizeOverride("ODATA_RESOURCE_PrioritizationDriverRelations", 1000);
		SetMaxPageSizeOverride("ODATA_RESOURCE_PrioritizationDrivers", 1000);
		SetMaxPageSizeOverride("ODATA_RESOURCE_ProjectWorkflowStageDataSet", 2000);
		SetMaxPageSizeOverride("ODATA_RESOURCE_ResourceConstraintScenarios", 1000);
		SetMaxPageSizeOverride("ODATA_RESOURCE_ResourceDemandTimephasedDataSet", 2000);
		SetMaxPageSizeOverride("ODATA_RESOURCE_Resources", 1000);
		SetMaxPageSizeOverride("ODATA_RESOURCE_ResourceScenarioProjects", 2000);
		SetMaxPageSizeOverride("ODATA_RESOURCE_ResourceTimephasedDataSet", 2000);
		SetMaxPageSizeOverride("ODATA_RESOURCE_Risks", 1000);
		SetMaxPageSizeOverride("ODATA_RESOURCE_RiskTaskAssociations", 2000);
		SetMaxPageSizeOverride("ODATA_RESOURCE_TaskBaselineTimephasedDataSet", 2000);
		SetMaxPageSizeOverride("ODATA_RESOURCE_TaskTimephasedDataSet", 2000);
		SetMaxPageSizeOverride("ODATA_RESOURCE_TimeSet", 2000);
		SetMaxPageSizeOverride("ODATA_RESOURCE_TimesheetClasses", 1000);
		SetMaxPageSizeOverride("ODATA_RESOURCE_TimesheetLineActualDataSet", 2000);
		SetMaxPageSizeOverride("ODATA_RESOURCE_TimesheetLines", 1000);
		SetMaxPageSizeOverride("ODATA_RESOURCE_TimesheetPeriods", 1000);
		SetMaxPageSizeOverride("ODATA_RESOURCE_Timesheets", 1000);
	}
}
