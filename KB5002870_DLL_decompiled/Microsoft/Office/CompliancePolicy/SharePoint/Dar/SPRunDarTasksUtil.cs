using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Globalization;
using System.IO;
using System.Linq;
using Microsoft.Office.CompliancePolicy.Dar;
using Microsoft.Office.Server.Diagnostics;
using Microsoft.Office.Server.Utilities;
using Microsoft.SharePoint;
using Microsoft.SharePoint.Administration;

namespace Microsoft.Office.CompliancePolicy.SharePoint.Dar;

public static class SPRunDarTasksUtil
{
	public static bool RunDarTasks(DarTaskManager taskManager, DarTaskCategory darTaskCategory, string timerJobName, TimeSpan maxRunTime, DateTime startTime, SPJobState jobState)
	{
		bool flag = false;
		IEnumerable<DarTask> enumerable = null;
		using (SPReliabilityMonitor sPReliabilityMonitor = new SPReliabilityMonitor(string.Format(CultureInfo.InvariantCulture, "DAR-Task-Dequeue: {0}", new object[1] { darTaskCategory.ToString() }), TaggingUtilities.ReserveTag(9187356u), TaggingUtilities.ReserveTag(9187357u), TaggingUtilities.ReserveTag(9187358u), (SPLogType)0))
		{
			try
			{
				enumerable = taskManager.Dequeue(1, darTaskCategory);
				sPReliabilityMonitor.Success();
			}
			catch (Exception ex)
			{
				ULSEvent.eventDlcDarTaskDequeueFailed_s.Send(ex.ToString());
				ULS.SendTraceTag(6608205u, ULSCat.msoulscat_DLC_Policy, ULSTraceLevel.Unexpected, "{0} failed attempting to dequeue tasks. Exception : {1} ", ex, timerJobName);
				flag = true;
				Dictionary<string, object> dictionary = new Dictionary<string, object>();
				dictionary["TimerJobName"] = timerJobName;
				sPReliabilityMonitor.UnexpectedFailure(TaggingUtilities.ReserveTag(9187359u), ex, dictionary);
			}
		}
		if (enumerable != null && enumerable.Count() > 0)
		{
			foreach (DarTask item in enumerable)
			{
				Guid result = Guid.Empty;
				Guid.TryParse(item.TenantId, out result);
				using SPReliabilityMonitor sPReliabilityMonitor2 = new SPReliabilityMonitor(string.Format(CultureInfo.InvariantCulture, "DAR-Task-Execute: {0}", new object[1] { item.TaskType.ToString() }), TaggingUtilities.ReserveTag(9187360u), TaggingUtilities.ReserveTag(9187361u), TaggingUtilities.ReserveTag(9187362u), string.Empty, result, null, null, (SPLogType)1);
				try
				{
					if (jobState != null && jobState.ShouldStop)
					{
						ULS.SendTraceTag(6608206u, ULSCat.msoulscat_DLC_Policy, ULSTraceLevel.Medium, "{0} is aborting as Stop signal is received", timerJobName);
						sPReliabilityMonitor2.Success();
						break;
					}
					item.InvokeTask(taskManager);
					sPReliabilityMonitor2.Success();
				}
				catch (Exception ex2)
				{
					ULSEvent.eventDlcDarTaskProcessingFailed_sss.Send(item.Id, item.TenantId, ex2.ToString());
					ULS.SendTraceTag(6608207u, ULSCat.msoulscat_DLC_Policy, ULSTraceLevel.Unexpected, "{0} failed for task {1}. Tenant Id {1}. Exception : {3} ", timerJobName, item.Id, item.TenantId, ex2);
					flag = true;
					Dictionary<string, object> dictionary2 = new Dictionary<string, object>();
					dictionary2["TimerJobName"] = timerJobName;
					dictionary2["TenantId"] = item.TenantId;
					sPReliabilityMonitor2.UnexpectedFailure(TaggingUtilities.ReserveTag(9187363u), ex2, dictionary2);
				}
			}
		}
		else
		{
			ULS.SendTraceTag(6608208u, ULSCat.msoulscat_DLC_Policy, ULSTraceLevel.Medium, "{0} did not process any tasks as 0 / null tasks returned from Dequeue.", timerJobName);
			flag = true;
		}
		if (!flag && DateTime.UtcNow - startTime > maxRunTime)
		{
			ULS.SendTraceTag(6608209u, ULSCat.msoulscat_DLC_Policy, ULSTraceLevel.Medium, "{0} stopping as max runtime reached", timerJobName);
			flag = true;
		}
		return flag;
	}

	internal static void VisitAllCompliancePolicyCenterWebs(SPContentDatabase contentDatabase, string actionName, bool readOnly, bool continueOnError, Func<SPWeb, Guid, bool> action)
	{
		//IL_003e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0169: Unknown result type (might be due to invalid IL or missing references)
		//IL_0170: Expected O, but got Unknown
		string text = string.Format(CultureInfo.InvariantCulture, "{0} [ID={1}, Name={2}, Status={3}]", ((object)contentDatabase).GetType().Name, ((SPPersistedObject)contentDatabase).Id, ((SPPersistedObject)contentDatabase).Name, ((SPPersistedObject)contentDatabase).Status);
		ULS.SendTraceTag(9200728u, ULSCat.msoulscat_DLC_Policy, ULSTraceLevel.Medium, "VisitAllCompliancePolicyCenterWebs: Start action [{0}] for {1}.", actionName, text);
		List<Tuple<Guid, Guid, Guid>> list = ListPolicyCenterSitesInDatabase(contentDatabase);
		int count = list.Count;
		int num = 0;
		int num2 = 0;
		ULS.SendTraceTag(9200729u, ULSCat.msoulscat_DLC_Policy, ULSTraceLevel.Medium, "VisitAllCompliancePolicyCenterWebs: There are {0:n0} compliance policy center site(s) in {1}.", count, text);
		foreach (Tuple<Guid, Guid, Guid> item4 in list)
		{
			Guid item = item4.Item1;
			Guid item2 = item4.Item2;
			Guid item3 = item4.Item3;
			bool flag = false;
			string text2 = string.Format(CultureInfo.InvariantCulture, "Policy center SPSite [{0}] from {1}", new object[2] { item, text });
			num2++;
			ULS.SendTraceTag(9200730u, ULSCat.msoulscat_DLC_Policy, ULSTraceLevel.Medium, "VisitAllCompliancePolicyCenterWebs: [{0:n0}/{1:n0}] Performing [{2}] on {3}...", num2, count, actionName, text2);
			try
			{
				SPSite val = new SPSite(item, SPUserToken.SystemAccount);
				try
				{
					if (val.IsReadLocked)
					{
						num++;
						ULS.SendTraceTag(9200731u, ULSCat.msoulscat_DLC_Policy, ULSTraceLevel.Monitorable, "{0} is read locked while the action requires read/write. This site is skipped.", text2);
						continue;
					}
					if (!readOnly && val.ReadOnly)
					{
						num++;
						ULS.SendTraceTag(9200732u, ULSCat.msoulscat_DLC_Policy, ULSTraceLevel.Monitorable, "{0} is readonly while the action requires read/write. This site is skipped.", text2);
						continue;
					}
					if (!SPComplianceUtility.IsSiteLevelPolicyFeatureEnabled(val))
					{
						num++;
						ULS.SendTraceTag(9200733u, ULSCat.msoulscat_DLC_Policy, ULSTraceLevel.Monitorable, "[{0}] hasn't enabled policy feature. This site is skipped.", text2);
						continue;
					}
					SPWeb val2 = val.OpenWeb(item2);
					try
					{
						string value = val2.WebTemplate + "#" + val2.Configuration;
						if (!SPComplianceConstants.CompliancePolicyCenterTemplate.Equals(value, StringComparison.OrdinalIgnoreCase))
						{
							num++;
							ULS.SendTraceTag(9200734u, ULSCat.msoulscat_DLC_Policy, ULSTraceLevel.Monitorable, "{0} has unexpected template: {1}. This site is skipped.", text2, val2.WebTemplate);
							continue;
						}
						flag = true;
						if (action(val2, item3))
						{
							ULS.SendTraceTag(9200735u, ULSCat.msoulscat_DLC_Policy, ULSTraceLevel.Monitorable, "Received STOP signal after processing {0}. #Sites have not been processed: {1:n0}.", text2, count - num2);
							break;
						}
					}
					finally
					{
						((IDisposable)val2)?.Dispose();
					}
				}
				finally
				{
					((IDisposable)val)?.Dispose();
				}
			}
			catch (FileNotFoundException ex)
			{
				if (flag && !continueOnError)
				{
					throw;
				}
				num++;
				ULS.SendExceptionTag(9200736u, ULSCat.msoulscat_DLC_Policy, ex, "[NOT FOUND] Failed to open {0}.", text2);
			}
			catch (UnauthorizedAccessException ex2)
			{
				if (flag && !continueOnError)
				{
					throw;
				}
				num++;
				ULS.SendExceptionTag(9200737u, ULSCat.msoulscat_DLC_Policy, ex2, "[ACCESS DENIED] Failed to open {0}.", text2);
			}
			catch (Exception ex3)
			{
				if (continueOnError)
				{
					num++;
					ULS.SendExceptionTag(9200738u, ULSCat.msoulscat_DLC_Policy, ex3, "[GENERAL] Failed to perform action [{0}] on {1}.", actionName, text2);
					continue;
				}
				throw;
			}
			finally
			{
				ULS.SendTraceTag(9200739u, ULSCat.msoulscat_DLC_Policy, ULSTraceLevel.Medium, "VisitAllCompliancePolicyCenterWebs: Completed [{0}] on {1}.", actionName, text2);
			}
		}
		ULS.SendTraceTag(9200768u, ULSCat.msoulscat_DLC_Policy, ULSTraceLevel.Medium, "VisitAllCompliancePolicyCenterWebs: Completed action [{0}] on {1}. Total #sites: {2:n0}, failed #sites: {3:n0}.", actionName, text, count, num);
	}

	internal static List<Tuple<Guid, Guid, Guid>> ListPolicyCenterSitesInDatabase(SPContentDatabase contentDatabase)
	{
		List<Tuple<Guid, Guid, Guid>> list = new List<Tuple<Guid, Guid, Guid>>();
		try
		{
			ULS.SendTraceTag(9200770u, ULSCat.msoulscat_DLC_Policy, ULSTraceLevel.Medium, "ListPolicyCenterSitesInDatabase: Querying database: {0} [ID={1}, Name={2}] to list sites...", ((object)contentDatabase).GetType().Name, ((SPPersistedObject)contentDatabase).Id, ((SPPersistedObject)contentDatabase).Name);
			using SqlCommand sqlCommand = new SqlCommand("\r\n                    SELECT\r\n                        S.Id AS SiteId,\r\n                        W.Id AS WebId,\r\n                        CONVERT(uniqueidentifier, S.SubscriptionId) AS SubscriptionId\r\n                    FROM dbo.Webs W WITH (NOLOCK)\r\n                    JOIN dbo.Sites S WITH (NOLOCK)\r\n                        ON W.SiteId = S.Id AND W.Id = S.RootWebId\r\n                    WHERE W.WebTemplate = 3500");
			sqlCommand.CommandType = CommandType.Text;
			using SqlDataReader sqlDataReader = ((SPDatabase)contentDatabase).SqlSession.ExecuteReader(sqlCommand);
			while (sqlDataReader.Read())
			{
				Guid guid = sqlDataReader.GetGuid(0);
				Guid guid2 = sqlDataReader.GetGuid(1);
				Guid item = (sqlDataReader.IsDBNull(2) ? Guid.Empty : sqlDataReader.GetGuid(2));
				list.Add(new Tuple<Guid, Guid, Guid>(guid, guid2, item));
			}
		}
		catch (Exception ex)
		{
			ULS.SendExceptionTag(9200771u, ULSCat.msoulscat_DLC_Policy, ex, "ListPolicyCenterSitesInDatabase: Failed to query {0} [ID={1}, Name={2}] to list compliance policy center sites.", ((object)contentDatabase).GetType().Name, ((SPPersistedObject)contentDatabase).Id, ((SPPersistedObject)contentDatabase).Name);
		}
		return list;
	}
}
