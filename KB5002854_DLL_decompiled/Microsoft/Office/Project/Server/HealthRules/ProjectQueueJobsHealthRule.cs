using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using Microsoft.Office.Project.Server.Administration;
using Microsoft.Office.Project.Server.Library;
using Microsoft.Office.Project.Server.Schema;
using Microsoft.SharePoint.Administration.SiteHealth;

namespace Microsoft.Office.Project.Server.HealthRules;

internal class ProjectQueueJobsHealthRule : ProjectSiteHealthRule
{
	public ProjectQueueJobsHealthRule(IProjectSiteHealthRuleContext context)
		: base(context, ProjectSiteHealthRuleName.QueueJobs)
	{
	}

	public override ProjectSiteHealthResult Check()
	{
		IDisposable disposable = null;
		try
		{
			Assembly executingAssembly = Assembly.GetExecutingAssembly();
			disposable = PsiServiceApplication.GetPlatformContext(_context.SiteId);
			Type typeViaReflection = Utils.GetTypeViaReflection(executingAssembly, "Microsoft.Office.Project.Server.BusinessLayer.QueueSystem");
			dynamic val = Activator.CreateInstance(typeViaReflection, disposable);
			QueueStatusRequestDataSet queueStatusRequestDataSet = new QueueStatusRequestDataSet();
			foreach (object value in Enum.GetValues(typeof(QueueConstants.GroupState)))
			{
				QueueStatusRequestDataSet.StatusRequestRow statusRequestRow = queueStatusRequestDataSet.StatusRequest.NewStatusRequestRow();
				statusRequestRow.JobCompletionState = (int)value;
				queueStatusRequestDataSet.StatusRequest.AddStatusRequestRow(statusRequestRow);
			}
			queueStatusRequestDataSet.StatusRequest.AcceptChanges();
			QueueStatusDataSet queueStatusDataSet = (QueueStatusDataSet)val.ReadJobStatus(queueStatusRequestDataSet, true, QueueConstants.SortColumn.Undefined, QueueConstants.SortOrder.Undefined);
			IEnumerable<QueueJobHealthResult> results = from row in queueStatusDataSet.Status.Rows.OfType<QueueStatusDataSet.StatusRow>()
				select new QueueJobHealthResult(row);
			return new ProjectSiteHealthResult(base.Name, (SPSiteHealthStatusType)0, string.Empty, results);
		}
		finally
		{
			PSUtility.SafeDispose(ref disposable);
		}
	}
}
