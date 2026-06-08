using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Security.Permissions;
using System.Text;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.Administration.Health
{
	// Token: 0x02000AE6 RID: 2790
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	public sealed class SPHealthReportsList : SPList, IDisposable
	{
		// Token: 0x170022FA RID: 8954
		// (get) Token: 0x06007816 RID: 30742 RVA: 0x0037BE6C File Offset: 0x0037A06C
		public static SPHealthReportsList Local
		{
			get
			{
				SPAdministrationWebApplication local = SPAdministrationWebApplication.Local;
				if (local == null)
				{
					throw new InvalidOperationException(SPResource.GetString("HealthRule_Summary_LocalMachineIsNotJoined", new object[0]));
				}
				return local.HealthReports;
			}
		}

		// Token: 0x06007817 RID: 30743 RVA: 0x0037BEA4 File Offset: 0x0037A0A4
		public void Dispose()
		{
			base.ParentWeb.Dispose();
			base.ParentWeb.Site.Dispose();
		}

		// Token: 0x06007818 RID: 30744 RVA: 0x0037BEC1 File Offset: 0x0037A0C1
		public SPListItem GetItem(SPHealthAnalysisRule rule)
		{
			return SPHealthReportsList.GetItem(rule, this, null);
		}

		// Token: 0x06007819 RID: 30745 RVA: 0x0037BECC File Offset: 0x0037A0CC
		internal SPListItem AddItem(SPHealthAnalysisRule rule, SPHealthCheckStatus status, SPHealthCheckErrorLevel severity, SPService service, string associatedRuleListItemUrl)
		{
			SPListItem splistItem = SPHealthReportsList.GetItem(rule, this, null);
			if (splistItem == null)
			{
				splistItem = base.AddItem();
			}
			bool flag;
			if (rule.AutomaticExecutionParameters.Scope == SPHealthCheckScope.All)
			{
				string text = SPHealthReportsList.EnsureValueInField(status, splistItem, "HealthReportServers", Environment.MachineName);
				flag = !string.IsNullOrEmpty(text);
			}
			else
			{
				flag = status == SPHealthCheckStatus.Failed;
			}
			try
			{
				string text3;
				string text2;
				if (!flag)
				{
					severity = SPHealthCheckErrorLevel.Success;
					text2 = (text3 = string.Empty);
				}
				else
				{
					if (severity == SPHealthCheckErrorLevel.RuleExecutionFailure)
					{
						text2 = rule.ExceptionText;
					}
					else
					{
						text2 = rule.Explanation;
					}
					text3 = SPHealthAnalyzer.GenerateRemedyString(rule);
				}
				SPHealthReportsList.TrySetValue(splistItem, "Title", rule.Summary, string.Empty);
				SPHealthReportsList.TrySetValue(splistItem, "HealthReportExplanation", text2, string.Empty);
				SPHealthReportsList.TrySetValue(splistItem, "HealthReportRemedy", text3, string.Empty);
				SPHealthReportsList.TrySetValue(splistItem, "HealthReportSeverity", SPHealthAnalyzer.GetLocalizedSeverity(severity), SPHealthAnalyzer.GetLocalizedSeverity(SPHealthCheckErrorLevel.RuleExecutionFailure));
				SPHealthReportsList.TrySetValue(splistItem, "HealthReportCategory", SPHealthRulesList.GetCategoryString(rule), SPHealthAnalyzer.GetLocalizedCategory(SPHealthCategory.Custom));
				SPHealthReportsList.TrySetValue(splistItem, "HealthRuleReportLink", associatedRuleListItemUrl, string.Empty);
				SPHealthReportsList.TrySetValue(splistItem, "HealthReportServices", string.Format(CultureInfo.InvariantCulture, "{0}{1}", new object[]
				{
					service.GetType().Name,
					string.IsNullOrEmpty(service.Name) ? string.Empty : string.Format(CultureInfo.InvariantCulture, " ({0})", new object[] { service.Name })
				}), string.Empty);
				splistItem["HealthRuleType"] = SPTypeSerializer.SerializeType(rule.GetType());
				splistItem.Update();
			}
			catch (Exception ex)
			{
				ULS.SendTraceTag(1667918903U, ULSCat.msoulscat_WSS_Health, ULSTraceLevel.Verbose, "The Health Rule of the following type threw while writing to the health reports list.  Concurrency exceptions are expected here: {0}.  More information: {1}", new object[]
				{
					rule.GetType().FullName,
					ex.Message
				});
			}
			return splistItem;
		}

		// Token: 0x0600781A RID: 30746 RVA: 0x0037C0B4 File Offset: 0x0037A2B4
		private static string EnsureValueInField(SPHealthCheckStatus status, SPListItem item, string fieldName, string value)
		{
			List<string> list = new List<string>();
			string text = (string)item[fieldName];
			if (!string.IsNullOrEmpty(text))
			{
				using (StringReader stringReader = new StringReader(text))
				{
					for (;;)
					{
						string text2 = stringReader.ReadLine();
						if (text2 == null)
						{
							break;
						}
						text2 = text2.Trim();
						if (!string.IsNullOrEmpty(text2))
						{
							list.Add(text2);
						}
					}
				}
			}
			if (status == SPHealthCheckStatus.Passed && list.Contains(value))
			{
				list.Remove(value);
			}
			else if (status == SPHealthCheckStatus.Failed && !list.Contains(value))
			{
				list.Add(value);
			}
			StringBuilder stringBuilder = new StringBuilder();
			foreach (string text3 in list)
			{
				stringBuilder.AppendLine(text3 + " ");
			}
			string text4 = stringBuilder.ToString();
			item[fieldName] = text4;
			return text4;
		}

		// Token: 0x0600781B RID: 30747 RVA: 0x0037C1B8 File Offset: 0x0037A3B8
		internal static SPListItem GetItem(SPHealthAnalysisRule rule, SPList list, string viewFields)
		{
			SPListItemCollection items = list.GetItems(new SPQuery
			{
				ViewFields = viewFields,
				Query = "<Where><Eq><FieldRef Name=\"HealthRuleType\"></FieldRef><Value Type=\"Text\">" + SPTypeSerializer.SerializeType(rule.GetType()) + "</Value></Eq></Where>",
				RowLimit = 1U
			});
			if (items.Count == 0)
			{
				return null;
			}
			return items[0];
		}

		// Token: 0x0600781C RID: 30748 RVA: 0x0037C212 File Offset: 0x0037A412
		internal SPHealthReportsList(SPListCollection lists, object[,] arrListProps, uint iRow)
			: base(lists, arrListProps, iRow)
		{
		}

		// Token: 0x0600781D RID: 30749 RVA: 0x0037C220 File Offset: 0x0037A420
		private static void TrySetValue(SPListItem item, string fieldName, object fieldValue, object defaultFieldValue)
		{
			try
			{
				item[fieldName] = fieldValue;
			}
			catch (Exception ex)
			{
				ULS.SendExceptionTag(946238310U, ULSCat.msoulscat_WSS_Health, ex, "The field value named {0} could not be set in the HealthReports list.", new object[] { fieldName });
				try
				{
					item[fieldName] = defaultFieldValue;
				}
				catch
				{
				}
			}
		}
	}
}
