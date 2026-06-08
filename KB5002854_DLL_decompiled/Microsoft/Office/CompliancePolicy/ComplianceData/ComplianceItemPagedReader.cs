using System;
using System.Collections.Concurrent;
using System.Collections.Generic;
using Microsoft.Office.CompliancePolicy.PolicyConfiguration;
using Microsoft.Office.CompliancePolicy.PolicyEvaluation;

namespace Microsoft.Office.CompliancePolicy.ComplianceData;

public abstract class ComplianceItemPagedReader : IDisposable
{
	private Condition condition;

	private Condition customizedCondition;

	protected ConcurrentDictionary<string, object> workloadPropertiesDict = new ConcurrentDictionary<string, object>(StringComparer.OrdinalIgnoreCase);

	public string Query { get; internal set; }

	public PolicyScenario? Scenario { get; set; }

	public Condition Condition
	{
		get
		{
			return condition;
		}
		set
		{
			condition = value;
			if (CustomizedCondition == null)
			{
				Query = GenerateQuery();
			}
		}
	}

	public int PageSize { get; private set; }

	public bool FilterResults { get; private set; }

	public abstract string PageCookie { get; }

	public Condition CustomizedCondition
	{
		get
		{
			return customizedCondition;
		}
		set
		{
			customizedCondition = value;
			Query = GenerateQuery();
		}
	}

	public PolicyEvaluationContext EvaluationContext { get; set; }

	public IDictionary<string, object> WorkloadProperties => workloadPropertiesDict;

	protected internal virtual bool EnableClientFiltering => false;

	public ComplianceItemPagedReader(int pageSize)
	{
		ArgumentValidator.ThrowIfZeroOrNegative("pageSize", pageSize);
		PageSize = pageSize;
	}

	public ComplianceItemPagedReader(int pageSize, bool filterResults)
		: this(pageSize)
	{
		FilterResults = filterResults;
	}

	public ComplianceItemPagedReader(int pageSize, Condition condition)
	{
		ArgumentValidator.ThrowIfZeroOrNegative("pageSize", pageSize);
		ArgumentValidator.ThrowIfNull("condition", condition);
		PageSize = pageSize;
		Condition = condition;
	}

	public ComplianceItemPagedReader(int pageSize, Condition condition, bool filterResults)
		: this(pageSize, condition)
	{
		FilterResults = filterResults;
	}

	public abstract IEnumerable<ComplianceItem> GetNextPage();

	public void Dispose()
	{
		Dispose(isDisposing: true);
	}

	protected abstract string GenerateQuery();

	protected abstract void Dispose(bool isDisposing);
}
