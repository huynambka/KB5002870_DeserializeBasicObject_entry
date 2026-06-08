using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Security.Permissions;
using System.Text;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.Administration.Health;

[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public sealed class SPHealthReportsList : SPList, IDisposable
{
	public static SPHealthReportsList Local
	{
		get
		{
			SPAdministrationWebApplication local = SPAdministrationWebApplication.Local;
			if (local == null)
			{
				throw new InvalidOperationException(SPResource.GetString("HealthRule_Summary_LocalMachineIsNotJoined"));
			}
			return local.HealthReports;
		}
	}

	public void Dispose()
	{
		base.ParentWeb.Dispose();
		base.ParentWeb.Site.Dispose();
	}

	public SPListItem GetItem(SPHealthAnalysisRule rule)
	{
		return GetItem(rule, this, null);
	}

	internal SPListItem AddItem(SPHealthAnalysisRule rule, SPHealthCheckStatus status, SPHealthCheckErrorLevel severity, SPService service, string associatedRuleListItemUrl)
	{
		bool flag = false;
		SPListItem sPListItem = GetItem(rule, this, null);
		if (sPListItem == null)
		{
			sPListItem = AddItem();
		}
		if (rule.AutomaticExecutionParameters.Scope == SPHealthCheckScope.All)
		{
			string value = EnsureValueInField(status, sPListItem, "HealthReportServers", Environment.MachineName);
			flag = !string.IsNullOrEmpty(value);
		}
		else
		{
			flag = status == SPHealthCheckStatus.Failed;
		}
		try
		{
			string fieldValue;
			string fieldValue2;
			if (!flag)
			{
				severity = SPHealthCheckErrorLevel.Success;
				fieldValue = (fieldValue2 = string.Empty);
			}
			else
			{
				fieldValue2 = ((severity != SPHealthCheckErrorLevel.RuleExecutionFailure) ? rule.Explanation : rule.ExceptionText);
				fieldValue = SPHealthAnalyzer.GenerateRemedyString(rule);
			}
			TrySetValue(sPListItem, "Title", rule.Summary, string.Empty);
			TrySetValue(sPListItem, "HealthReportExplanation", fieldValue2, string.Empty);
			TrySetValue(sPListItem, "HealthReportRemedy", fieldValue, string.Empty);
			TrySetValue(sPListItem, "HealthReportSeverity", SPHealthAnalyzer.GetLocalizedSeverity(severity), SPHealthAnalyzer.GetLocalizedSeverity(SPHealthCheckErrorLevel.RuleExecutionFailure));
			TrySetValue(sPListItem, "HealthReportCategory", SPHealthRulesList.GetCategoryString(rule), SPHealthAnalyzer.GetLocalizedCategory(SPHealthCategory.Custom));
			TrySetValue(sPListItem, "HealthRuleReportLink", associatedRuleListItemUrl, string.Empty);
			TrySetValue(sPListItem, "HealthReportServices", string.Format(CultureInfo.InvariantCulture, "{0}{1}", new object[2]
			{
				service.GetType().Name,
				string.IsNullOrEmpty(service.Name) ? string.Empty : string.Format(CultureInfo.InvariantCulture, " ({0})", new object[1] { service.Name })
			}), string.Empty);
			sPListItem["HealthRuleType"] = SPTypeSerializer.SerializeType(rule.GetType());
			sPListItem.Update();
		}
		catch (Exception ex)
		{
			ULS.SendTraceTag(1667918903u, ULSCat.msoulscat_WSS_Health, ULSTraceLevel.Verbose, "The Health Rule of the following type threw while writing to the health reports list.  Concurrency exceptions are expected here: {0}.  More information: {1}", rule.GetType().FullName, ex.Message);
		}
		return sPListItem;
	}

	private static string EnsureValueInField(SPHealthCheckStatus status, SPListItem item, string fieldName, string value)
	{
		List<string> list = new List<string>();
		string text = (string)item[fieldName];
		if (!string.IsNullOrEmpty(text))
		{
			using StringReader stringReader = new StringReader(text);
			while (true)
			{
				string text2 = stringReader.ReadLine();
				if (text2 != null)
				{
					text2 = text2.Trim();
					if (!string.IsNullOrEmpty(text2))
					{
						list.Add(text2);
					}
					continue;
				}
				break;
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
		foreach (string item2 in list)
		{
			stringBuilder.AppendLine(item2 + " ");
		}
		return (string)(item[fieldName] = stringBuilder.ToString());
	}

	internal static SPListItem GetItem(SPHealthAnalysisRule rule, SPList list, string viewFields)
	{
		SPQuery sPQuery = new SPQuery();
		sPQuery.ViewFields = viewFields;
		sPQuery.Query = "<Where><Eq><FieldRef Name=\"HealthRuleType\"></FieldRef><Value Type=\"Text\">" + SPTypeSerializer.SerializeType(rule.GetType()) + "</Value></Eq></Where>";
		sPQuery.RowLimit = 1u;
		SPListItemCollection items = list.GetItems(sPQuery);
		if (items.Count == 0)
		{
			return null;
		}
		return items[0];
	}

	internal SPHealthReportsList(SPListCollection lists, object[,] arrListProps, uint iRow)
		: base(lists, arrListProps, iRow)
	{
	}

	private static void TrySetValue(SPListItem item, string fieldName, object fieldValue, object defaultFieldValue)
	{
		try
		{
			item[fieldName] = fieldValue;
		}
		catch (Exception ex)
		{
			ULS.SendExceptionTag(946238310u, ULSCat.msoulscat_WSS_Health, ex, "The field value named {0} could not be set in the HealthReports list.", fieldName);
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
