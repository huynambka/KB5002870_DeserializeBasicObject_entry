using System;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.Linq;
using Microsoft.Office.CompliancePolicy.ComplianceData;
using Microsoft.Office.CompliancePolicy.ComplianceTask;

namespace Microsoft.Office.CompliancePolicy.Dar;

public class DarIterator
{
	private static readonly ConcurrentDictionary<string, DarIterator> Iterators = new ConcurrentDictionary<string, DarIterator>();

	private readonly string scope;

	private readonly string tenantId;

	private ComplianceItemPagedReader reader;

	private IEnumerable<ComplianceItem> lastPage;

	private ComplianceServiceProvider complianceServiceProvider;

	private int currentPage;

	private int prevPage;

	public DarIterator(ComplianceServiceProvider complianceServiceProvider, string tenantId, string scope)
	{
		if (scope == null)
		{
			throw new ArgumentNullException("scope");
		}
		if (complianceServiceProvider == null)
		{
			throw new ArgumentNullException("complianceServiceProvider");
		}
		this.scope = scope;
		this.complianceServiceProvider = complianceServiceProvider;
		this.tenantId = tenantId;
		reader = complianceServiceProvider.GetPagedReader(complianceServiceProvider.GetComplianceItemContainer(tenantId, scope));
	}

	public static DarIterator Get(string scope, string tenantId, ComplianceServiceProvider complianceServiceProvider)
	{
		return Iterators.GetOrAdd(scope, (string scopeKey) => new DarIterator(complianceServiceProvider, tenantId, scopeKey));
	}

	public DarTaskExecutionResult RunOnNextPage(DarIterationTask task, DarTaskManager darTaskManager)
	{
		if (task.TaskData.ExecutedPage == currentPage)
		{
			try
			{
				lastPage = ReadNextPage();
			}
			catch (Exception ex)
			{
				task.TaskData.FailReason = "Page read error";
				LogError(darTaskManager.ExecutionLog, task, ex);
				return DarTaskExecutionResult.Failed;
			}
		}
		else if (task.TaskData.ExecutedPage != 0 && task.TaskData.ExecutedPage != prevPage)
		{
			task.TaskData.FailReason = "Iteration gap error";
			LogError(darTaskManager.ExecutionLog, task, new InvalidOperationException("Error during scheduling of iteration task"));
			return DarTaskExecutionResult.Failed;
		}
		if (task.TaskData.StartPage == 0)
		{
			task.TaskData.StartPage = currentPage;
		}
		else if (task.TaskData.StartPage == currentPage)
		{
			return DarTaskExecutionResult.Completed;
		}
		foreach (ComplianceItem item in lastPage)
		{
			try
			{
				task.ProcessCurrent(item);
			}
			catch (Exception ex2)
			{
				task.TaskData.FailReason = "Item processing exception";
				LogError(darTaskManager.ExecutionLog, task, ex2);
				return DarTaskExecutionResult.Failed;
			}
		}
		task.TaskData.ExecutedPage = currentPage;
		return DarTaskExecutionResult.Yielded;
	}

	private void LogError(ExecutionLog executionLog, DarIterationTask task, Exception ex)
	{
		executionLog.LogError("DarIterator", tenantId, task.CorrelationId, ex, task.TaskData.FailReason);
	}

	private IEnumerable<ComplianceItem> ReadNextPage()
	{
		prevPage = currentPage;
		IEnumerable<ComplianceItem> nextPage = reader.GetNextPage();
		if (nextPage == null || !nextPage.Any())
		{
			reader = complianceServiceProvider.GetPagedReader(complianceServiceProvider.GetComplianceItemContainer(tenantId, scope));
			nextPage = reader.GetNextPage();
			currentPage = 1;
		}
		else
		{
			currentPage++;
		}
		return nextPage;
	}
}
