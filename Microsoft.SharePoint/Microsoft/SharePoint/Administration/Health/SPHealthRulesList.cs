using System;
using System.Collections.Generic;
using System.Globalization;
using System.Reflection;
using System.Security.Permissions;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Internal;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.Administration.Health
{
	// Token: 0x02000AE5 RID: 2789
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	public sealed class SPHealthRulesList : SPList, IDisposable
	{
		// Token: 0x170022F9 RID: 8953
		// (get) Token: 0x06007806 RID: 30726 RVA: 0x0037B5B8 File Offset: 0x003797B8
		public static SPHealthRulesList Local
		{
			get
			{
				SPAdministrationWebApplication local = SPAdministrationWebApplication.Local;
				if (local == null)
				{
					throw new InvalidOperationException(SPResource.GetString("HealthRule_Summary_LocalMachineIsNotJoined", new object[0]));
				}
				return local.HealthRules;
			}
		}

		// Token: 0x06007807 RID: 30727 RVA: 0x0037B5F0 File Offset: 0x003797F0
		public SPListItem AddItem(SPHealthAnalysisRule rule)
		{
			return this.AddItem(rule, false);
		}

		// Token: 0x06007808 RID: 30728 RVA: 0x0037B5FC File Offset: 0x003797FC
		public SPListItem AddItem(SPHealthAnalysisRule rule, bool overwrite)
		{
			if (rule == null)
			{
				throw new ArgumentNullException(SPResource.GetString("ArgumentNullExceptionMessage", new object[] { "rule" }));
			}
			if (rule.ErrorLevel == SPHealthCheckErrorLevel.RuleExecutionFailure || rule.ErrorLevel == SPHealthCheckErrorLevel.Success)
			{
				throw new ArgumentOutOfRangeException(SPResource.GetString("HealthEngineInvalidErrorLevel", new object[] { "SPHealthCheckErrorLevel.Success", "SPHealthCheckErrorLevel.RuleExecutionFailure", "ISPHealthAnalysisRule.ErrorLevel" }));
			}
			if (rule.AutomaticExecutionParameters == null)
			{
				throw new MissingMemberException(rule.GetType().AssemblyQualifiedName, "AutomaticExecutionParameters");
			}
			SPListItem splistItem = this.GetItem(rule);
			if (splistItem != null)
			{
				string text = (string)splistItem["HealthRuleVersion"];
				if (text != null)
				{
					Version version = new Version(text);
					if (rule.Version > version)
					{
						overwrite = true;
					}
				}
			}
			if (splistItem != null)
			{
				if (!overwrite)
				{
					goto IL_0218;
				}
			}
			try
			{
				splistItem = base.AddItem();
				splistItem["Title"] = rule.Summary;
				splistItem["HealthRuleSchedule"] = SPHealthAnalyzer.GetLocalizedSchedule(rule.AutomaticExecutionParameters.Schedule);
				splistItem["HealthRuleScope"] = SPHealthAnalyzer.GetLocalizedScope(rule.AutomaticExecutionParameters.Scope);
				splistItem["HealthRuleService"] = SPHealthRulesList.GetServiceIdFromType(rule.AutomaticExecutionParameters.ServiceType);
				splistItem["HealthRuleType"] = rule.GetType().AssemblyQualifiedName;
				splistItem["HealthReportCategory"] = SPHealthRulesList.GetCategoryString(rule);
				splistItem["HealthRuleVersion"] = rule.Version.ToString();
				if (!SPKillSwitch.IsActivated(SPHealthRulesList.CheckEnableStatusKillSwitch, "8/18/2017", "Change the register method of check status."))
				{
					splistItem["HealthRuleCheckEnabled"] = rule.Enabled;
				}
				else
				{
					splistItem["HealthRuleCheckEnabled"] = true;
				}
				bool flag = rule.AutomaticExecutionParameters.RepairAutomatically && rule is SPRepairableHealthAnalysisRule;
				splistItem["HealthRuleAutoRepairEnabled"] = flag;
				splistItem.Update();
				goto IL_027F;
			}
			catch (Exception ex)
			{
				ULS.SendExceptionTag(946238580U, ULSCat.msoulscat_WSS_Health, ex, "The Health Rule of type {0} threw while writing to the health reports list.", new object[] { rule.GetType().FullName });
				throw;
			}
			goto IL_0218;
			IL_027F:
			SPHealthAnalyzerJobDefinition.Ensure(rule.AutomaticExecutionParameters.Schedule, rule.AutomaticExecutionParameters.Scope, rule.AutomaticExecutionParameters.ServiceType);
			return splistItem;
			IL_0218:
			throw new SPException(SPResource.GetString("FileAlreadyExistsError", new object[]
			{
				splistItem[SPBuiltInFieldId.Title],
				new SPFieldLookupValue(splistItem[SPBuiltInFieldId.Editor] as string).LookupValue,
				SPUtility.FormatDate(base.ParentWeb, (DateTime)splistItem[SPBuiltInFieldId.Modified], SPDateFormat.DateTime)
			}));
		}

		// Token: 0x06007809 RID: 30729 RVA: 0x0037B8CC File Offset: 0x00379ACC
		public IDictionary<Type, Exception> AddItems(Assembly ruleAssembly)
		{
			return this.RuleRegistrationHelper(ruleAssembly, true);
		}

		// Token: 0x0600780A RID: 30730 RVA: 0x0037B8D6 File Offset: 0x00379AD6
		public IDictionary<Type, Exception> DeleteItems(Assembly ruleAssembly)
		{
			return this.RuleRegistrationHelper(ruleAssembly, false);
		}

		// Token: 0x0600780B RID: 30731 RVA: 0x0037B8E0 File Offset: 0x00379AE0
		public SPListItem GetItem(SPHealthAnalysisRule rule)
		{
			return SPHealthReportsList.GetItem(rule, this, null);
		}

		// Token: 0x0600780C RID: 30732 RVA: 0x0037B8EA File Offset: 0x00379AEA
		public void Dispose()
		{
			base.ParentWeb.Dispose();
			base.ParentWeb.Site.Dispose();
		}

		// Token: 0x0600780D RID: 30733 RVA: 0x0037B907 File Offset: 0x00379B07
		internal SPHealthRulesList(SPListCollection lists, object[,] arrListProps, uint iRow)
			: base(lists, arrListProps, iRow)
		{
		}

		// Token: 0x0600780E RID: 30734 RVA: 0x0037B914 File Offset: 0x00379B14
		private SPListItem AddItem(Type ruleType)
		{
			ULS.SendTraceTag(946238774U, ULSCat.msoulscat_WSS_Health, ULSTraceLevel.High, "Registering the rule from the type, {0}.", new object[] { ruleType.Name });
			if (!typeof(SPHealthAnalysisRule).IsAssignableFrom(ruleType))
			{
				throw new ArgumentException("ruleType");
			}
			SPHealthAnalysisRule instanceFromType = SPHealthAnalyzer.GetInstanceFromType(ruleType);
			if (instanceFromType.AutomaticExecutionParameters != null)
			{
				return this.AddItem(instanceFromType);
			}
			return null;
		}

		// Token: 0x0600780F RID: 30735 RVA: 0x0037B980 File Offset: 0x00379B80
		private void DeleteItem(Type ruleType)
		{
			ULS.SendTraceTag(946239076U, ULSCat.msoulscat_WSS_Health, ULSTraceLevel.High, "Unregistering the rule from the type, {0}.", new object[] { ruleType.Name });
			if (!typeof(SPHealthAnalysisRule).IsAssignableFrom(ruleType))
			{
				throw new ArgumentException("ruleType");
			}
			SPHealthAnalysisRule instanceFromType = SPHealthAnalyzer.GetInstanceFromType(ruleType);
			SPListItemCollection itemsByTitle = base.GetItemsByTitle(instanceFromType.Summary, 1U);
			if (itemsByTitle.Count == 1)
			{
				itemsByTitle[0].Delete();
			}
		}

		// Token: 0x06007810 RID: 30736 RVA: 0x0037B9FC File Offset: 0x00379BFC
		private Dictionary<Type, Exception> RuleRegistrationHelper(Assembly ruleAssembly, bool register)
		{
			ULS.SendTraceTag(946239081U, ULSCat.msoulscat_WSS_Health, ULSTraceLevel.High, "{0} Registering all rules in the assembly {1}", new object[]
			{
				register ? string.Empty : "Un",
				ruleAssembly.FullName
			});
			if (register && !ruleAssembly.GlobalAssemblyCache)
			{
				throw new ArgumentException(SPResource.GetString("HealthRuleAssembliesMustBeInGAC", new object[] { ruleAssembly.FullName }));
			}
			Dictionary<Type, Exception> dictionary = new Dictionary<Type, Exception>();
			SPFarm local = SPFarm.Local;
			Dictionary<Type, bool> dictionary2 = new Dictionary<Type, bool>();
			if (local != null && local.InitializationSettings.IsEnabled)
			{
				string[] array = local.InitializationSettings.GetValueOrDefault<string>("HealthRulesOverrideTypes", string.Empty).Split(";".ToCharArray(), StringSplitOptions.RemoveEmptyEntries);
				foreach (string text in array)
				{
					Type type = null;
					try
					{
						type = Type.GetType(text);
						dictionary2.Add(type, true);
						ULS.SendTraceTag(4764116U, ULSCat.msoulscat_WSS_Health, ULSTraceLevel.Verbose, "Loaded unattend.txt override health rule - {0}", new object[] { text });
					}
					catch (Exception ex)
					{
						ULS.SendTraceTag(4764117U, ULSCat.msoulscat_WSS_Health, ULSTraceLevel.Unexpected, "The override health rule {0} contained in unattend.txt could not be loaded.   {1}", new object[] { text, ex.Message });
						dictionary[type] = ex;
					}
				}
			}
			foreach (Type type2 in ruleAssembly.GetTypes())
			{
				try
				{
					if (!type2.IsAbstract && typeof(SPHealthAnalysisRule).IsAssignableFrom(type2) && (!register || dictionary2.Count <= 0 || dictionary2.ContainsKey(type2)))
					{
						if (register)
						{
							this.AddItem(type2);
						}
						else
						{
							this.DeleteItem(type2);
						}
					}
				}
				catch (Exception ex2)
				{
					ULS.SendTraceTag(946239082U, ULSCat.msoulscat_WSS_Health, ULSTraceLevel.Unexpected, "The health rule contained in {0} could not be {1} registered.   {2}", new object[]
					{
						type2.FullName,
						register ? string.Empty : "un",
						ex2.Message
					});
					dictionary[type2] = ex2;
				}
			}
			return dictionary;
		}

		// Token: 0x06007811 RID: 30737 RVA: 0x0037BC50 File Offset: 0x00379E50
		internal List<RuleExecutionParameters> FetchRulesToExecute(SPHealthCheckSchedule schedule, SPHealthCheckScope scope, SPService service)
		{
			ULS.SendTraceTag(946239333U, ULSCat.msoulscat_WSS_Health, ULSTraceLevel.Verbose, "Fetching {0} {1} {2} rules from the rule library.", new object[]
			{
				schedule.ToString(),
				scope.ToString(),
				service.TypeName
			});
			List<RuleExecutionParameters> list = new List<RuleExecutionParameters>();
			SPListItemCollection items = base.GetItems(new SPQuery
			{
				ViewFields = SPHealthRulesList.s_ExecutionViewFields,
				Query = string.Format(CultureInfo.InvariantCulture, "<Where><And><And><And>\r\n                    <Eq>\r\n                      <FieldRef Name=\"HealthRuleService\"/>\r\n                      <Value Type=\"Text\">{0}</Value>\r\n                    </Eq>\r\n                    <Eq>\r\n                      <FieldRef Name=\"HealthRuleSchedule\"/>\r\n                      <Value Type=\"Choice\">{1}</Value>\r\n                    </Eq></And>\r\n                    <Eq>\r\n                      <FieldRef Name=\"HealthRuleScope\"/>\r\n                      <Value Type=\"Choice\">{2}</Value>\r\n                    </Eq></And>\r\n                    <Eq>\r\n                      <FieldRef Name=\"HealthRuleCheckEnabled\"/>\r\n                      <Value Type=\"Boolean\">1</Value>\r\n                    </Eq></And>\r\n                </Where>", new object[]
				{
					SPHealthRulesList.GetServiceIdFromType(service.GetType()),
					SPHealthAnalyzer.GetLocalizedSchedule(schedule),
					SPHealthAnalyzer.GetLocalizedScope(scope)
				})
			});
			foreach (object obj in items)
			{
				SPListItem splistItem = (SPListItem)obj;
				list.Add(new RuleExecutionParameters
				{
					ClassName = (string)splistItem["HealthRuleType"],
					RepairErrorsAutomatically = (bool)splistItem["HealthRuleAutoRepairEnabled"],
					RuleListItemUrl = this.GenerateDisplayFormUrlForItem(splistItem.ID)
				});
			}
			return list;
		}

		// Token: 0x06007812 RID: 30738 RVA: 0x0037BDA0 File Offset: 0x00379FA0
		internal string GenerateDisplayFormUrlForItem(int itemId)
		{
			if (SPHealthRulesList.s_DisplayFormUrl == null)
			{
				SPHealthRulesList.s_DisplayFormUrl = base.Forms[PAGETYPE.PAGE_DISPLAYFORM].ServerRelativeUrl + "?ID=";
			}
			return SPHealthRulesList.s_DisplayFormUrl + SPHttpUtility.UrlKeyValueEncode(itemId) + ", " + SPResource.GetString("HealthAnalyzerRuleLinkDescription", new object[0]);
		}

		// Token: 0x06007813 RID: 30739 RVA: 0x0037BDFC File Offset: 0x00379FFC
		internal static string GetCategoryString(SPHealthAnalysisRule rule)
		{
			SPHealthCategory category = rule.Category;
			if (category == SPHealthCategory.Custom && !string.IsNullOrEmpty(rule.CustomCategory))
			{
				return rule.CustomCategory;
			}
			return SPHealthAnalyzer.GetLocalizedCategory(category);
		}

		// Token: 0x06007814 RID: 30740 RVA: 0x0037BE2E File Offset: 0x0037A02E
		private static string GetServiceIdFromType(Type type)
		{
			if (type == null)
			{
				return SPTypeSerializer.SerializeType(typeof(SPTimerService));
			}
			return SPTypeSerializer.SerializeType(type);
		}

		// Token: 0x0400446C RID: 17516
		private static string s_ExecutionViewFields = "<FieldRef Name=\"HealthRuleType\"/><FieldRef Name=\"HealthRuleAutoRepairEnabled\"/>";

		// Token: 0x0400446D RID: 17517
		private static readonly Guid CheckEnableStatusKillSwitch = new Guid("df63f916-9df0-4701-9b6a-a9a3efd036e1");

		// Token: 0x0400446E RID: 17518
		private static string s_DisplayFormUrl;
	}
}
