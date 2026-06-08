using System;
using System.Collections.Specialized;
using System.Text;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Administration.Health;

namespace Microsoft.Office.Project.Server.Administration.Health;

internal sealed class CreatePwaAdminTask : SPHealthAnalysisRule
{
	private StringCollection _listEmptyApps = new StringCollection();

	public override string Summary => PrjAdminResourceManager.GetLocalizedString("HealthRule_CreatePwa_Summary");

	public override string Explanation
	{
		get
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.AppendLine();
			StringEnumerator enumerator = _listEmptyApps.GetEnumerator();
			try
			{
				while (enumerator.MoveNext())
				{
					string current = enumerator.Current;
					stringBuilder.AppendLine(current);
				}
			}
			finally
			{
				if (enumerator is IDisposable disposable)
				{
					disposable.Dispose();
				}
			}
			return PrjAdminResourceManager.GetLocalizedString("HealthRule_CreatePwa_Explanation", stringBuilder.ToString());
		}
	}

	public override string Remedy => PrjAdminResourceManager.GetLocalizedString("HealthRule_CreatePwa_Remedy", ((SPWebApplication)SPAdministrationWebApplication.Local).GetResponseUri((SPUrlZone)0));

	public override SPHealthCategory Category => (SPHealthCategory)0;

	public override SPHealthCheckErrorLevel ErrorLevel => (SPHealthCheckErrorLevel)3;

	public override SPHealthAnalysisRuleAutomaticExecutionParameters AutomaticExecutionParameters
	{
		get
		{
			//IL_0000: Unknown result type (might be due to invalid IL or missing references)
			//IL_0006: Expected O, but got Unknown
			SPHealthAnalysisRuleAutomaticExecutionParameters val = new SPHealthAnalysisRuleAutomaticExecutionParameters();
			val.Schedule = (SPHealthCheckSchedule)0;
			val.Scope = (SPHealthCheckScope)0;
			val.ServiceType = typeof(PsiService);
			return val;
		}
	}

	public override long KnowledgeBaseArticleId => 168897L;

	public override SPHealthCheckStatus Check()
	{
		_listEmptyApps.Clear();
		PsiService local = PsiService.Local;
		if (!((SPPersistedObject)(object)local == (SPPersistedObject)null))
		{
			foreach (PsiServiceApplication item in (SPPersistedObjectCollection<SPServiceApplication>)(object)((SPService)local).Applications)
			{
				if (ProjectInstanceManager.GetFirstValidInstance(item) == null)
				{
					_listEmptyApps.Add(((SPPersistedObject)item).Name);
				}
			}
			if (_listEmptyApps.Count != 0)
			{
				return (SPHealthCheckStatus)1;
			}
			return (SPHealthCheckStatus)0;
		}
		return (SPHealthCheckStatus)0;
	}
}
