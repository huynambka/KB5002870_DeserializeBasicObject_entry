using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Globalization;
using System.IO;
using System.Reflection;
using System.Security.Permissions;
using System.Text;
using System.Xml;
using System.Xml.Schema;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.Administration.SiteHealth
{
	// Token: 0x02003091 RID: 12433
	[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	public class SPSiteHealthChecker
	{
		// Token: 0x0601E17A RID: 123258 RVA: 0x00A67340 File Offset: 0x00A65540
		public SPSiteHealthChecker(SPSite _spSite)
		{
			if (_spSite == null)
			{
				throw new ArgumentNullException("_spSite");
			}
			this.spSite = _spSite;
			using (XmlTextReader xmlTextReader = new XmlTextReader(this.GetXmlSchemaFileName(false)))
			{
				xmlTextReader.DtdProcessing = DtdProcessing.Prohibit;
				XmlSchema xmlSchema = XmlSchema.Read(xmlTextReader, new ValidationEventHandler(this.ErrorValidationCallback));
				this.errorXmlSchemaSet = new XmlSchemaSet();
				this.errorXmlSchemaSet.Add(xmlSchema);
			}
			using (XmlTextReader xmlTextReader2 = new XmlTextReader(this.GetXmlSchemaFileName(true)))
			{
				xmlTextReader2.DtdProcessing = DtdProcessing.Prohibit;
				XmlSchema xmlSchema2 = XmlSchema.Read(xmlTextReader2, new ValidationEventHandler(this.WarningValidationCallback));
				this.warningXmlSchemaSet = new XmlSchemaSet();
				this.warningXmlSchemaSet.Add(xmlSchema2);
			}
			this.Rules = this.GetRules();
		}

		// Token: 0x17009AC0 RID: 39616
		// (get) Token: 0x0601E17B RID: 123259 RVA: 0x00A67434 File Offset: 0x00A65634
		// (set) Token: 0x0601E17C RID: 123260 RVA: 0x00A6743C File Offset: 0x00A6563C
		public List<SPSiteHealthRule> Rules { get; private set; }

		// Token: 0x0601E17D RID: 123261 RVA: 0x00A67445 File Offset: 0x00A65645
		public SPSiteHealthSummary Test(bool _repair)
		{
			return this.Test(Guid.Empty, _repair, false);
		}

		// Token: 0x0601E17E RID: 123262 RVA: 0x00A67454 File Offset: 0x00A65654
		public SPSiteHealthSummary Test(bool _repair, bool _runAlways)
		{
			return this.Test(Guid.Empty, _repair, _runAlways);
		}

		// Token: 0x0601E17F RID: 123263 RVA: 0x00A67463 File Offset: 0x00A65663
		public SPSiteHealthSummary Test()
		{
			return this.Test(Guid.Empty);
		}

		// Token: 0x0601E180 RID: 123264 RVA: 0x00A67470 File Offset: 0x00A65670
		public SPSiteHealthSummary Test(Guid _ruleId)
		{
			return this.Test(_ruleId, false);
		}

		// Token: 0x0601E181 RID: 123265 RVA: 0x00A6747A File Offset: 0x00A6567A
		public SPSiteHealthSummary Test(Guid _ruleId, bool _repair)
		{
			return this.Test(_ruleId, _repair, false);
		}

		// Token: 0x0601E182 RID: 123266 RVA: 0x00A67485 File Offset: 0x00A65685
		public SPSiteHealthSummary Test(Guid _ruleId, bool _repair, bool _runAlways)
		{
			return this.Test(_ruleId, _repair, _runAlways, null, null);
		}

		// Token: 0x0601E183 RID: 123267 RVA: 0x00A67494 File Offset: 0x00A65694
		internal SPSiteHealthSummary Test(Guid _ruleId, bool _repair, bool _runAlways, SPLongOperationState longOperation, string statusFormat)
		{
			this.ruleId = _ruleId;
			this.repair = _repair;
			this.runAlways = _runAlways;
			this.registrationFolderPath = null;
			this.registrationFileName = null;
			this.longAssemblyName = null;
			this.fullTypeName = null;
			this.siteHealthRule = null;
			List<SPSiteHealthResult> list = null;
			string @string = SPResource.GetString(CultureInfo.CurrentCulture, "SiteHealthCheckProgress", new object[0]);
			try
			{
				list = new List<SPSiteHealthResult>();
				if (this.Rules != null)
				{
					int num = 0;
					int count = this.Rules.Count;
					foreach (SPSiteHealthRule spsiteHealthRule in this.Rules)
					{
						if (longOperation != null && !string.IsNullOrEmpty(statusFormat))
						{
							string text = string.Format(CultureInfo.CurrentCulture, @string, new object[] { num, count });
							longOperation.Status = string.Format(CultureInfo.CurrentCulture, statusFormat, new object[] { text });
							num++;
						}
						this.siteHealthRule = spsiteHealthRule;
						SPSiteHealthResult spsiteHealthResult = null;
						if (!(this.ruleId != Guid.Empty) || !(this.ruleId != this.siteHealthRule.Id))
						{
							SPSiteHealthResult spsiteHealthResult2 = null;
							if (!this.runAlways)
							{
								spsiteHealthResult2 = this.RetrieveResult(this.siteHealthRule);
							}
							if (!this.runAlways && spsiteHealthResult2.Status == SPSiteHealthStatusType.Passed && spsiteHealthResult2.TimeStamp > DateTime.UtcNow.AddMinutes(-5.0))
							{
								spsiteHealthResult2.Rule = this.siteHealthRule;
								spsiteHealthResult = spsiteHealthResult2;
								list.Add(spsiteHealthResult);
								this.ULSLog(ULSTraceLevel.Verbose, string.Format(CultureInfo.InvariantCulture, "Rule fetched from db with result status={0}, message={1}, was stored at {2}", new object[]
								{
									spsiteHealthResult.Status,
									this.Quote(spsiteHealthResult.Message),
									spsiteHealthResult.TimeStamp
								}));
							}
							else
							{
								SPSiteHealthNonrepairableRule spsiteHealthNonrepairableRule = this.siteHealthRule as SPSiteHealthNonrepairableRule;
								if (spsiteHealthNonrepairableRule != null)
								{
									spsiteHealthResult = spsiteHealthNonrepairableRule.Test();
								}
								else
								{
									SPSiteHealthRepairableRule spsiteHealthRepairableRule = this.siteHealthRule as SPSiteHealthRepairableRule;
									if (spsiteHealthRepairableRule != null)
									{
										spsiteHealthResult = spsiteHealthRepairableRule.Test(this.repair);
									}
								}
								if (spsiteHealthResult != null)
								{
									spsiteHealthResult.Rule = this.siteHealthRule;
									list.Add(spsiteHealthResult);
									this.ULSLog(ULSTraceLevel.Medium, string.Format(CultureInfo.InvariantCulture, "Rule tested with result status={0}, message={1}", new object[]
									{
										spsiteHealthResult.Status,
										this.Quote(spsiteHealthResult.Message)
									}));
									this.StoreResult(spsiteHealthResult);
								}
							}
							this.fullTypeName = null;
							this.siteHealthRule = null;
						}
					}
				}
				if (this.ruleId != Guid.Empty && list.Count <= 0)
				{
					this.ThrowException("Rule Id not found.");
				}
			}
			catch (SPSiteHealthCheckerException ex)
			{
				this.ULSLog(ex);
				throw;
			}
			catch (Exception ex2)
			{
				string text2 = string.Format(CultureInfo.InvariantCulture, "{0} exception thrown in SPSiteHealthChecker.Test():\n {1} \n{2}", new object[]
				{
					ex2.GetType().ToString(),
					ex2.Message,
					ex2.StackTrace
				});
				text2 = this.GetDebugInfo(text2);
				SPSiteHealthCheckerException ex3 = new SPSiteHealthCheckerException(text2, ex2);
				this.ULSLog(ex3);
				throw ex3;
			}
			return new SPSiteHealthSummary(this.spSite, list);
		}

		// Token: 0x0601E184 RID: 123268 RVA: 0x00A67840 File Offset: 0x00A65A40
		internal void StoreResult(SPSiteHealthResult result)
		{
			using (SPSqlCommand spsqlCommand = SPStoredProceduresContent.proc_StoreSiteHealthCheckResults(new Guid?(this.spSite.ID), new Guid?(result.Rule.Id), new byte?((byte)result.Status), result.Message))
			{
				this.spSite.SqlSession.ExecuteNonQuery(spsqlCommand);
			}
		}

		// Token: 0x0601E185 RID: 123269 RVA: 0x00A678B8 File Offset: 0x00A65AB8
		internal SPSiteHealthResult RetrieveResult(SPSiteHealthRule rule)
		{
			SPSiteHealthResult spsiteHealthResult = new SPSiteHealthResult(SPSiteHealthStatusType.FailedError, SPResource.GetString(CultureInfo.CurrentCulture, "SiteHealthCheckProgress", new object[0]));
			spsiteHealthResult.Rule = rule;
			using (SPSqlCommand spsqlCommand = SPStoredProceduresContent.proc_RetrieveSiteHealthCheckResults(new Guid?(this.spSite.ID), new Guid?(rule.Id)))
			{
				using (SqlDataReader sqlDataReader = this.spSite.SqlSession.ExecuteReader(spsqlCommand))
				{
					if (sqlDataReader.Read())
					{
						spsiteHealthResult.Status = (SPSiteHealthStatusType)sqlDataReader.GetByte(0);
						spsiteHealthResult.Message = sqlDataReader.GetString(1);
						spsiteHealthResult.TimeStamp = sqlDataReader.GetDateTime(2);
					}
				}
			}
			return spsiteHealthResult;
		}

		// Token: 0x0601E186 RID: 123270 RVA: 0x00A67984 File Offset: 0x00A65B84
		private string GetXmlSchemaFileName(bool includeWarnings)
		{
			string rootSetupPath = SPUtility.GetRootSetupPath(SPWebApplication.TEMPLATE_XML_PATH);
			string text;
			if (includeWarnings)
			{
				text = "SiteHealthRuleRegistrationWarning.xsd";
			}
			else
			{
				text = "SiteHealthRuleRegistrationError.xsd";
			}
			return Path.Combine(rootSetupPath, text);
		}

		// Token: 0x0601E187 RID: 123271 RVA: 0x00A679B6 File Offset: 0x00A65BB6
		private void ErrorValidationCallback(object sender, ValidationEventArgs args)
		{
			throw new SPSiteHealthCheckerException(this.GetDebugInfo(args.Message), args.Exception);
		}

		// Token: 0x0601E188 RID: 123272 RVA: 0x00A679CF File Offset: 0x00A65BCF
		private void WarningValidationCallback(object sender, ValidationEventArgs args)
		{
			this.ULSLog(ULSTraceLevel.Medium, args.Message);
		}

		// Token: 0x0601E189 RID: 123273 RVA: 0x00A679E0 File Offset: 0x00A65BE0
		private List<SPSiteHealthRule> GetRules()
		{
			List<SPSiteHealthRule> list;
			try
			{
				list = new List<SPSiteHealthRule>();
				this.registrationFolderPath = this.GetRegistrationFolderPath();
				DirectoryInfo directoryInfo = new DirectoryInfo(this.registrationFolderPath);
				FileInfo[] files = directoryInfo.GetFiles("*.xml");
				if (files.Length <= 0)
				{
					this.ULSLog(ULSTraceLevel.Medium, "No rule registration files found.");
				}
				XmlDocument xmlDocument = new XmlDocument();
				foreach (FileInfo fileInfo in files)
				{
					XmlDocument registration = this.GetRegistration(fileInfo);
					this.MergeRegistrations(xmlDocument, registration);
				}
				list = this.GetRules(xmlDocument);
			}
			catch (SPSiteHealthCheckerException ex)
			{
				this.ULSLog(ex);
				throw;
			}
			catch (Exception ex2)
			{
				string text = string.Format(CultureInfo.InvariantCulture, "{0} exception thrown in SPSiteHealthChecker.Test():\n {1} \n{2}", new object[]
				{
					ex2.GetType().ToString(),
					ex2.Message,
					ex2.StackTrace
				});
				text = this.GetDebugInfo(text);
				SPSiteHealthCheckerException ex3 = new SPSiteHealthCheckerException(text, ex2);
				this.ULSLog(ex3);
				throw ex3;
			}
			return list;
		}

		// Token: 0x0601E18A RID: 123274 RVA: 0x00A67AF8 File Offset: 0x00A65CF8
		private XmlDocument GetRegistration(FileInfo fileInfo)
		{
			this.registrationFileName = fileInfo.Name;
			string fullName = fileInfo.FullName;
			XmlDocument xmlDocument = new XmlDocument();
			using (XmlTextReader xmlTextReader = new XmlTextReader(fullName))
			{
				xmlTextReader.DtdProcessing = DtdProcessing.Prohibit;
				xmlDocument.Load(xmlTextReader);
			}
			xmlDocument.Schemas = this.errorXmlSchemaSet;
			xmlDocument.Validate(new ValidationEventHandler(this.ErrorValidationCallback));
			xmlDocument.Schemas = this.warningXmlSchemaSet;
			xmlDocument.Validate(new ValidationEventHandler(this.WarningValidationCallback));
			return xmlDocument;
		}

		// Token: 0x0601E18B RID: 123275 RVA: 0x00A67B8C File Offset: 0x00A65D8C
		private void MergeRegistrations(XmlNode merged, XmlNode merging)
		{
			foreach (object obj in merging)
			{
				XmlNode xmlNode = (XmlNode)obj;
				XmlNode xmlNode2 = this.MatchingNode(merged, xmlNode);
				if (xmlNode2 == null)
				{
					XmlDocument xmlDocument = merged.OwnerDocument;
					if (merged.NodeType == XmlNodeType.Document)
					{
						xmlDocument = (XmlDocument)merged;
					}
					xmlNode2 = xmlDocument.ImportNode(xmlNode, true);
					merged.AppendChild(xmlNode2);
				}
				else
				{
					this.MergeRegistrations(xmlNode2, xmlNode);
				}
			}
		}

		// Token: 0x0601E18C RID: 123276 RVA: 0x00A67C1C File Offset: 0x00A65E1C
		private XmlNode MatchingNode(XmlNode mergedParent, XmlNode mergingChild)
		{
			string name = mergingChild.Name;
			XmlNodeType nodeType = mergingChild.NodeType;
			foreach (object obj in mergedParent)
			{
				XmlNode xmlNode = (XmlNode)obj;
				string name2 = xmlNode.Name;
				XmlNodeType nodeType2 = xmlNode.NodeType;
				if (nodeType2 == nodeType && name2.Equals(name))
				{
					if (nodeType2 == XmlNodeType.XmlDeclaration || name2.Equals(SiteHealthStrings.Tag_RuleAssemblies) || name2.Equals(SiteHealthStrings.Tag_Rules) || name2.Equals(SiteHealthStrings.Tag_RegexExclusionFilters))
					{
						return xmlNode;
					}
					if (name2.Equals(SiteHealthStrings.Tag_RuleAssembly) && xmlNode.Attributes[SiteHealthStrings.Attribute_assembly].Value.Equals(mergingChild.Attributes[SiteHealthStrings.Attribute_assembly].Value))
					{
						return xmlNode;
					}
					if (name2.Equals(SiteHealthStrings.Tag_Rule) && xmlNode.Attributes[SiteHealthStrings.Attribute_class].Value.Equals(mergingChild.Attributes[SiteHealthStrings.Attribute_class].Value))
					{
						return xmlNode;
					}
				}
			}
			return null;
		}

		// Token: 0x0601E18D RID: 123277 RVA: 0x00A67D68 File Offset: 0x00A65F68
		private List<SPSiteHealthRule> GetRules(XmlDocument xmlDocument)
		{
			List<SPSiteHealthRule> list = new List<SPSiteHealthRule>();
			XmlNode documentElement = xmlDocument.DocumentElement;
			foreach (object obj in documentElement)
			{
				XmlNode xmlNode = (XmlNode)obj;
				List<SPSiteHealthRule> rules_RuleAssemblyNode = this.GetRules_RuleAssemblyNode(xmlNode);
				foreach (SPSiteHealthRule spsiteHealthRule in rules_RuleAssemblyNode)
				{
					list.Add(spsiteHealthRule);
				}
			}
			return list;
		}

		// Token: 0x0601E18E RID: 123278 RVA: 0x00A67E14 File Offset: 0x00A66014
		private List<SPSiteHealthRule> GetRules_RuleAssemblyNode(XmlNode ruleAssemblyNode)
		{
			List<SPSiteHealthRule> list = new List<SPSiteHealthRule>();
			this.longAssemblyName = ruleAssemblyNode.Attributes[SiteHealthStrings.Attribute_assembly].Value;
			this.assembly = Assembly.Load(this.longAssemblyName);
			foreach (object obj in ruleAssemblyNode)
			{
				XmlNode xmlNode = (XmlNode)obj;
				List<SPSiteHealthRule> rules_RulesNode = this.GetRules_RulesNode(xmlNode);
				foreach (SPSiteHealthRule spsiteHealthRule in rules_RulesNode)
				{
					list.Add(spsiteHealthRule);
				}
			}
			this.longAssemblyName = null;
			return list;
		}

		// Token: 0x0601E18F RID: 123279 RVA: 0x00A67EE8 File Offset: 0x00A660E8
		private List<SPSiteHealthRule> GetRules_RulesNode(XmlNode rulesNode)
		{
			List<SPSiteHealthRule> list = new List<SPSiteHealthRule>();
			foreach (object obj in rulesNode)
			{
				XmlNode xmlNode = (XmlNode)obj;
				SPSiteHealthRule rule = this.GetRule(xmlNode);
				list.Add(rule);
			}
			return list;
		}

		// Token: 0x0601E190 RID: 123280 RVA: 0x00A67F50 File Offset: 0x00A66150
		private SPSiteHealthRule GetRule(XmlNode ruleNode)
		{
			this.fullTypeName = ruleNode.Attributes[SiteHealthStrings.Attribute_class].Value;
			Type type = this.assembly.GetType(this.fullTypeName);
			if (type == null)
			{
				this.ThrowException("Rule class not found.");
			}
			SPSiteHealthRule spsiteHealthRule = Activator.CreateInstance(type, new object[] { this.spSite, ruleNode }) as SPSiteHealthRule;
			if (spsiteHealthRule == null)
			{
				this.ThrowException("Class is not a subclass of SPSiteHealthRule.");
			}
			if (!(spsiteHealthRule is SPSiteHealthNonrepairableRule) && !(spsiteHealthRule is SPSiteHealthRepairableRule))
			{
				this.ThrowException("Class is not a subclass of either SPSiteHealthNonrepairableRule or SPSiteHealthRepairableRule.");
			}
			return spsiteHealthRule;
		}

		// Token: 0x0601E191 RID: 123281 RVA: 0x00A67FEC File Offset: 0x00A661EC
		private void ULSLog(Exception exception)
		{
			string text = string.Format(CultureInfo.InvariantCulture, "{0}\n {1}", new object[] { exception.Message, exception.StackTrace });
			ULS.SendTraceTag(840584U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.High, text);
		}

		// Token: 0x0601E192 RID: 123282 RVA: 0x00A68038 File Offset: 0x00A66238
		private void ULSLog(ULSTraceLevel ulsTraceLevel, string originalMessage)
		{
			string debugInfo = this.GetDebugInfo(originalMessage);
			ULS.SendTraceTag(840585U, ULSCat.msoulscat_WSS_General, ulsTraceLevel, debugInfo);
		}

		// Token: 0x0601E193 RID: 123283 RVA: 0x00A6805E File Offset: 0x00A6625E
		private void ThrowException(string message)
		{
			throw new SPSiteHealthCheckerException(this.GetDebugInfo(message));
		}

		// Token: 0x0601E194 RID: 123284 RVA: 0x00A6806C File Offset: 0x00A6626C
		private string GetDebugInfo(string message)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append(string.Format(CultureInfo.InvariantCulture, "SPSiteHealthChecker: {0}", new object[] { message }));
			if (this.spSite != null)
			{
				stringBuilder.Append(string.Format(CultureInfo.InvariantCulture, "\n SPSite={0}", new object[] { this.Quote(this.spSite.Url.ToString()) }));
				stringBuilder.Append(string.Format(CultureInfo.InvariantCulture, "\n ruleId={0}", new object[] { this.ruleId }));
				stringBuilder.Append(string.Format(CultureInfo.InvariantCulture, "\n repair={0}", new object[] { this.repair }));
				stringBuilder.Append(string.Format(CultureInfo.InvariantCulture, "\n CompatibilityLevel={0}", new object[] { this.spSite.CompatibilityLevel }));
				if (this.registrationFolderPath != null)
				{
					stringBuilder.Append(string.Format(CultureInfo.InvariantCulture, "\n registrationFolderPath={0}", new object[] { this.Quote(this.registrationFolderPath) }));
					if (this.registrationFileName != null)
					{
						stringBuilder.Append(string.Format(CultureInfo.InvariantCulture, "\n registrationFileName={0}", new object[] { this.Quote(this.registrationFileName) }));
						if (this.longAssemblyName != null)
						{
							stringBuilder.Append(string.Format(CultureInfo.InvariantCulture, "\n assembly={0}", new object[] { this.Quote(this.longAssemblyName) }));
							if (this.fullTypeName != null)
							{
								stringBuilder.Append(string.Format(CultureInfo.InvariantCulture, "\n class={0}", new object[] { this.Quote(this.fullTypeName) }));
								if (this.siteHealthRule != null)
								{
									stringBuilder.Append(string.Format(CultureInfo.InvariantCulture, "\n SPSiteHealthRule.Id={0}", new object[] { this.siteHealthRule.Id }));
									stringBuilder.Append(string.Format(CultureInfo.InvariantCulture, "\n SPSiteHealthRule.Name={0}", new object[] { this.siteHealthRule.Name }));
									stringBuilder.Append(string.Format(CultureInfo.InvariantCulture, "\n SPSiteHealthRule.HelpLink={0}", new object[] { this.siteHealthRule.HelpLink }));
									stringBuilder.Append(string.Format(CultureInfo.InvariantCulture, "\n SPSiteHealthRule.IsRepairable={0}", new object[] { this.siteHealthRule.IsRepairable }));
								}
							}
						}
					}
				}
			}
			return stringBuilder.ToString();
		}

		// Token: 0x0601E195 RID: 123285 RVA: 0x00A68338 File Offset: 0x00A66538
		private string Quote(string s)
		{
			return string.Format(CultureInfo.InvariantCulture, "\"{0}\"", new object[] { s });
		}

		// Token: 0x0601E196 RID: 123286 RVA: 0x00A68360 File Offset: 0x00A66560
		private string GetRegistrationFolderPath()
		{
			return SPUtility.GetVersionedGenericSetupPath("CONFIG\\SiteHealthCheck", this.spSite.CompatibilityLevel);
		}

		// Token: 0x040191F0 RID: 102896
		private const int MinutesValid = 5;

		// Token: 0x040191F1 RID: 102897
		private SPSite spSite;

		// Token: 0x040191F2 RID: 102898
		private Guid ruleId = Guid.Empty;

		// Token: 0x040191F3 RID: 102899
		private bool repair;

		// Token: 0x040191F4 RID: 102900
		private bool runAlways;

		// Token: 0x040191F5 RID: 102901
		private string registrationFolderPath;

		// Token: 0x040191F6 RID: 102902
		private string registrationFileName;

		// Token: 0x040191F7 RID: 102903
		private string longAssemblyName;

		// Token: 0x040191F8 RID: 102904
		private Assembly assembly;

		// Token: 0x040191F9 RID: 102905
		private string fullTypeName;

		// Token: 0x040191FA RID: 102906
		private SPSiteHealthRule siteHealthRule;

		// Token: 0x040191FB RID: 102907
		private XmlSchemaSet errorXmlSchemaSet;

		// Token: 0x040191FC RID: 102908
		private XmlSchemaSet warningXmlSchemaSet;
	}
}
