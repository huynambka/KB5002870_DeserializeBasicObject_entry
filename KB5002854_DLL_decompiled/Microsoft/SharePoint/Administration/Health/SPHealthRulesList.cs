using System;
using System.Collections.Generic;
using System.Globalization;
using System.Reflection;
using System.Security.Permissions;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Internal;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.Administration.Health;

[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public sealed class SPHealthRulesList : SPList, IDisposable
{
	private static string s_ExecutionViewFields = "<FieldRef Name=\"HealthRuleType\"/><FieldRef Name=\"HealthRuleAutoRepairEnabled\"/>";

	private static readonly Guid CheckEnableStatusKillSwitch = new Guid("df63f916-9df0-4701-9b6a-a9a3efd036e1");

	private static string s_DisplayFormUrl;

	public static SPHealthRulesList Local
	{
		get
		{
			SPAdministrationWebApplication local = SPAdministrationWebApplication.Local;
			if (local == null)
			{
				throw new InvalidOperationException(SPResource.GetString("HealthRule_Summary_LocalMachineIsNotJoined"));
			}
			return local.HealthRules;
		}
	}

	public SPListItem AddItem(SPHealthAnalysisRule rule)
	{
		return AddItem(rule, overwrite: false);
	}

	public SPListItem AddItem(SPHealthAnalysisRule rule, bool overwrite)
	{
		if (rule == null)
		{
			throw new ArgumentNullException(SPResource.GetString("ArgumentNullExceptionMessage", "rule"));
		}
		if (rule.ErrorLevel == SPHealthCheckErrorLevel.RuleExecutionFailure || rule.ErrorLevel == SPHealthCheckErrorLevel.Success)
		{
			throw new ArgumentOutOfRangeException(SPResource.GetString("HealthEngineInvalidErrorLevel", "SPHealthCheckErrorLevel.Success", "SPHealthCheckErrorLevel.RuleExecutionFailure", "ISPHealthAnalysisRule.ErrorLevel"));
		}
		if (rule.AutomaticExecutionParameters == null)
		{
			throw new MissingMemberException(rule.GetType().AssemblyQualifiedName, "AutomaticExecutionParameters");
		}
		SPListItem item = GetItem(rule);
		if (item != null)
		{
			string text = (string)item["HealthRuleVersion"];
			if (text != null)
			{
				Version version = new Version(text);
				if (rule.Version > version)
				{
					overwrite = true;
				}
			}
		}
		if (item == null || overwrite)
		{
			try
			{
				item = AddItem();
				item["Title"] = rule.Summary;
				item["HealthRuleSchedule"] = SPHealthAnalyzer.GetLocalizedSchedule(rule.AutomaticExecutionParameters.Schedule);
				item["HealthRuleScope"] = SPHealthAnalyzer.GetLocalizedScope(rule.AutomaticExecutionParameters.Scope);
				item["HealthRuleService"] = GetServiceIdFromType(rule.AutomaticExecutionParameters.ServiceType);
				item["HealthRuleType"] = rule.GetType().AssemblyQualifiedName;
				item["HealthReportCategory"] = GetCategoryString(rule);
				item["HealthRuleVersion"] = rule.Version.ToString();
				if (!SPKillSwitch.IsActivated(CheckEnableStatusKillSwitch, "8/18/2017", "Change the register method of check status."))
				{
					item["HealthRuleCheckEnabled"] = rule.Enabled;
				}
				else
				{
					item["HealthRuleCheckEnabled"] = true;
				}
				bool flag = rule.AutomaticExecutionParameters.RepairAutomatically && rule is SPRepairableHealthAnalysisRule;
				item["HealthRuleAutoRepairEnabled"] = flag;
				item.Update();
			}
			catch (Exception ex)
			{
				ULS.SendExceptionTag(946238580u, ULSCat.msoulscat_WSS_Health, ex, "The Health Rule of type {0} threw while writing to the health reports list.", rule.GetType().FullName);
				throw;
			}
			SPHealthAnalyzerJobDefinition.Ensure(rule.AutomaticExecutionParameters.Schedule, rule.AutomaticExecutionParameters.Scope, rule.AutomaticExecutionParameters.ServiceType);
			return item;
		}
		throw new SPException(SPResource.GetString("FileAlreadyExistsError", item[SPBuiltInFieldId.Title], new SPFieldLookupValue(item[SPBuiltInFieldId.Editor] as string).LookupValue, SPUtility.FormatDate(base.ParentWeb, (DateTime)item[SPBuiltInFieldId.Modified], SPDateFormat.DateTime)));
	}

	public IDictionary<Type, Exception> AddItems(Assembly ruleAssembly)
	{
		return RuleRegistrationHelper(ruleAssembly, register: true);
	}

	public IDictionary<Type, Exception> DeleteItems(Assembly ruleAssembly)
	{
		return RuleRegistrationHelper(ruleAssembly, register: false);
	}

	public SPListItem GetItem(SPHealthAnalysisRule rule)
	{
		return SPHealthReportsList.GetItem(rule, this, null);
	}

	public void Dispose()
	{
		base.ParentWeb.Dispose();
		base.ParentWeb.Site.Dispose();
	}

	internal SPHealthRulesList(SPListCollection lists, object[,] arrListProps, uint iRow)
		: base(lists, arrListProps, iRow)
	{
	}

	private SPListItem AddItem(Type ruleType)
	{
		ULS.SendTraceTag(946238774u, ULSCat.msoulscat_WSS_Health, ULSTraceLevel.High, "Registering the rule from the type, {0}.", ruleType.Name);
		if (!typeof(SPHealthAnalysisRule).IsAssignableFrom(ruleType))
		{
			throw new ArgumentException("ruleType");
		}
		SPHealthAnalysisRule instanceFromType = SPHealthAnalyzer.GetInstanceFromType(ruleType);
		if (instanceFromType.AutomaticExecutionParameters != null)
		{
			return AddItem(instanceFromType);
		}
		return null;
	}

	private void DeleteItem(Type ruleType)
	{
		ULS.SendTraceTag(946239076u, ULSCat.msoulscat_WSS_Health, ULSTraceLevel.High, "Unregistering the rule from the type, {0}.", ruleType.Name);
		if (!typeof(SPHealthAnalysisRule).IsAssignableFrom(ruleType))
		{
			throw new ArgumentException("ruleType");
		}
		SPHealthAnalysisRule instanceFromType = SPHealthAnalyzer.GetInstanceFromType(ruleType);
		SPListItemCollection itemsByTitle = GetItemsByTitle(instanceFromType.Summary, 1u);
		if (itemsByTitle.Count == 1)
		{
			itemsByTitle[0].Delete();
		}
	}

	private Dictionary<Type, Exception> RuleRegistrationHelper(Assembly ruleAssembly, bool register)
	{
		ULS.SendTraceTag(946239081u, ULSCat.msoulscat_WSS_Health, ULSTraceLevel.High, "{0} Registering all rules in the assembly {1}", register ? string.Empty : "Un", ruleAssembly.FullName);
		if (register && !ruleAssembly.GlobalAssemblyCache)
		{
			throw new ArgumentException(SPResource.GetString("HealthRuleAssembliesMustBeInGAC", ruleAssembly.FullName));
		}
		Dictionary<Type, Exception> dictionary = new Dictionary<Type, Exception>();
		SPFarm local = SPFarm.Local;
		Dictionary<Type, bool> dictionary2 = new Dictionary<Type, bool>();
		if (local != null && local.InitializationSettings.IsEnabled)
		{
			string[] array = local.InitializationSettings.GetValueOrDefault("HealthRulesOverrideTypes", string.Empty).Split(";".ToCharArray(), StringSplitOptions.RemoveEmptyEntries);
			string[] array2 = array;
			foreach (string text in array2)
			{
				Type key = null;
				try
				{
					key = Type.GetType(text);
					dictionary2.Add(key, value: true);
					ULS.SendTraceTag(4764116u, ULSCat.msoulscat_WSS_Health, ULSTraceLevel.Verbose, "Loaded unattend.txt override health rule - {0}", text);
				}
				catch (Exception ex)
				{
					ULS.SendTraceTag(4764117u, ULSCat.msoulscat_WSS_Health, ULSTraceLevel.Unexpected, "The override health rule {0} contained in unattend.txt could not be loaded.   {1}", text, ex.Message);
					dictionary[key] = ex;
				}
			}
		}
		Type[] types = ruleAssembly.GetTypes();
		foreach (Type type in types)
		{
			try
			{
				if (!type.IsAbstract && typeof(SPHealthAnalysisRule).IsAssignableFrom(type) && (!register || dictionary2.Count <= 0 || dictionary2.ContainsKey(type)))
				{
					if (register)
					{
						AddItem(type);
					}
					else
					{
						DeleteItem(type);
					}
				}
			}
			catch (Exception ex2)
			{
				ULS.SendTraceTag(946239082u, ULSCat.msoulscat_WSS_Health, ULSTraceLevel.Unexpected, "The health rule contained in {0} could not be {1} registered.   {2}", type.FullName, register ? string.Empty : "un", ex2.Message);
				dictionary[type] = ex2;
			}
		}
		return dictionary;
	}

	internal List<RuleExecutionParameters> FetchRulesToExecute(SPHealthCheckSchedule schedule, SPHealthCheckScope scope, SPService service)
	{
		ULS.SendTraceTag(946239333u, ULSCat.msoulscat_WSS_Health, ULSTraceLevel.Verbose, "Fetching {0} {1} {2} rules from the rule library.", schedule.ToString(), scope.ToString(), service.TypeName);
		List<RuleExecutionParameters> list = new List<RuleExecutionParameters>();
		SPQuery sPQuery = new SPQuery();
		sPQuery.ViewFields = s_ExecutionViewFields;
		sPQuery.Query = string.Format(CultureInfo.InvariantCulture, "<Where><And><And><And>\r\n                    <Eq>\r\n                      <FieldRef Name=\"HealthRuleService\"/>\r\n                      <Value Type=\"Text\">{0}</Value>\r\n                    </Eq>\r\n                    <Eq>\r\n                      <FieldRef Name=\"HealthRuleSchedule\"/>\r\n                      <Value Type=\"Choice\">{1}</Value>\r\n                    </Eq></And>\r\n                    <Eq>\r\n                      <FieldRef Name=\"HealthRuleScope\"/>\r\n                      <Value Type=\"Choice\">{2}</Value>\r\n                    </Eq></And>\r\n                    <Eq>\r\n                      <FieldRef Name=\"HealthRuleCheckEnabled\"/>\r\n                      <Value Type=\"Boolean\">1</Value>\r\n                    </Eq></And>\r\n                </Where>", new object[3]
		{
			GetServiceIdFromType(service.GetType()),
			SPHealthAnalyzer.GetLocalizedSchedule(schedule),
			SPHealthAnalyzer.GetLocalizedScope(scope)
		});
		SPListItemCollection items = GetItems(sPQuery);
		foreach (SPListItem item in items)
		{
			RuleExecutionParameters ruleExecutionParameters = new RuleExecutionParameters();
			ruleExecutionParameters.ClassName = (string)item["HealthRuleType"];
			ruleExecutionParameters.RepairErrorsAutomatically = (bool)item["HealthRuleAutoRepairEnabled"];
			ruleExecutionParameters.RuleListItemUrl = GenerateDisplayFormUrlForItem(item.ID);
			list.Add(ruleExecutionParameters);
		}
		return list;
	}

	internal string GenerateDisplayFormUrlForItem(int itemId)
	{
		if (s_DisplayFormUrl == null)
		{
			s_DisplayFormUrl = base.Forms[PAGETYPE.PAGE_DISPLAYFORM].ServerRelativeUrl + "?ID=";
		}
		return s_DisplayFormUrl + SPHttpUtility.UrlKeyValueEncode(itemId) + ", " + SPResource.GetString("HealthAnalyzerRuleLinkDescription");
	}

	internal static string GetCategoryString(SPHealthAnalysisRule rule)
	{
		SPHealthCategory category = rule.Category;
		if (category == SPHealthCategory.Custom && !string.IsNullOrEmpty(rule.CustomCategory))
		{
			return rule.CustomCategory;
		}
		return SPHealthAnalyzer.GetLocalizedCategory(category);
	}

	private static string GetServiceIdFromType(Type type)
	{
		if (type == null)
		{
			return SPTypeSerializer.SerializeType(typeof(SPTimerService));
		}
		return SPTypeSerializer.SerializeType(type);
	}
}
