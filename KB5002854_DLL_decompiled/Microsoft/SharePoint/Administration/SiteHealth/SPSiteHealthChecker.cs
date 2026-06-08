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

namespace Microsoft.SharePoint.Administration.SiteHealth;

[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public class SPSiteHealthChecker
{
	private const int MinutesValid = 5;

	private SPSite spSite;

	private Guid ruleId = Guid.Empty;

	private bool repair;

	private bool runAlways;

	private string registrationFolderPath;

	private string registrationFileName;

	private string longAssemblyName;

	private Assembly assembly;

	private string fullTypeName;

	private SPSiteHealthRule siteHealthRule;

	private XmlSchemaSet errorXmlSchemaSet;

	private XmlSchemaSet warningXmlSchemaSet;

	public List<SPSiteHealthRule> Rules { get; private set; }

	public SPSiteHealthChecker(SPSite _spSite)
	{
		if (_spSite == null)
		{
			throw new ArgumentNullException("_spSite");
		}
		spSite = _spSite;
		using (XmlTextReader xmlTextReader = new XmlTextReader(GetXmlSchemaFileName(includeWarnings: false)))
		{
			xmlTextReader.DtdProcessing = DtdProcessing.Prohibit;
			XmlSchema schema = XmlSchema.Read(xmlTextReader, ErrorValidationCallback);
			errorXmlSchemaSet = new XmlSchemaSet();
			errorXmlSchemaSet.Add(schema);
		}
		using (XmlTextReader xmlTextReader2 = new XmlTextReader(GetXmlSchemaFileName(includeWarnings: true)))
		{
			xmlTextReader2.DtdProcessing = DtdProcessing.Prohibit;
			XmlSchema schema2 = XmlSchema.Read(xmlTextReader2, WarningValidationCallback);
			warningXmlSchemaSet = new XmlSchemaSet();
			warningXmlSchemaSet.Add(schema2);
		}
		Rules = GetRules();
	}

	public SPSiteHealthSummary Test(bool _repair)
	{
		return Test(Guid.Empty, _repair, _runAlways: false);
	}

	public SPSiteHealthSummary Test(bool _repair, bool _runAlways)
	{
		return Test(Guid.Empty, _repair, _runAlways);
	}

	public SPSiteHealthSummary Test()
	{
		return Test(Guid.Empty);
	}

	public SPSiteHealthSummary Test(Guid _ruleId)
	{
		return Test(_ruleId, _repair: false);
	}

	public SPSiteHealthSummary Test(Guid _ruleId, bool _repair)
	{
		return Test(_ruleId, _repair, _runAlways: false);
	}

	public SPSiteHealthSummary Test(Guid _ruleId, bool _repair, bool _runAlways)
	{
		return Test(_ruleId, _repair, _runAlways, null, null);
	}

	internal SPSiteHealthSummary Test(Guid _ruleId, bool _repair, bool _runAlways, SPLongOperationState longOperation, string statusFormat)
	{
		ruleId = _ruleId;
		repair = _repair;
		runAlways = _runAlways;
		registrationFolderPath = null;
		registrationFileName = null;
		longAssemblyName = null;
		fullTypeName = null;
		siteHealthRule = null;
		List<SPSiteHealthResult> list = null;
		string format = SPResource.GetString(CultureInfo.CurrentCulture, "SiteHealthCheckProgress");
		try
		{
			list = new List<SPSiteHealthResult>();
			if (Rules != null)
			{
				int num = 0;
				int count = Rules.Count;
				foreach (SPSiteHealthRule rule in Rules)
				{
					if (longOperation != null && !string.IsNullOrEmpty(statusFormat))
					{
						string text = string.Format(CultureInfo.CurrentCulture, format, new object[2] { num, count });
						longOperation.Status = string.Format(CultureInfo.CurrentCulture, statusFormat, new object[1] { text });
						num++;
					}
					siteHealthRule = rule;
					SPSiteHealthResult sPSiteHealthResult = null;
					if (ruleId != Guid.Empty && ruleId != siteHealthRule.Id)
					{
						continue;
					}
					SPSiteHealthResult sPSiteHealthResult2 = null;
					if (!runAlways)
					{
						sPSiteHealthResult2 = RetrieveResult(siteHealthRule);
					}
					if (!runAlways && sPSiteHealthResult2.Status == SPSiteHealthStatusType.Passed && sPSiteHealthResult2.TimeStamp > DateTime.UtcNow.AddMinutes(-5.0))
					{
						sPSiteHealthResult2.Rule = siteHealthRule;
						sPSiteHealthResult = sPSiteHealthResult2;
						list.Add(sPSiteHealthResult);
						ULSLog(ULSTraceLevel.Verbose, string.Format(CultureInfo.InvariantCulture, "Rule fetched from db with result status={0}, message={1}, was stored at {2}", new object[3]
						{
							sPSiteHealthResult.Status,
							Quote(sPSiteHealthResult.Message),
							sPSiteHealthResult.TimeStamp
						}));
					}
					else
					{
						if (siteHealthRule is SPSiteHealthNonrepairableRule sPSiteHealthNonrepairableRule)
						{
							sPSiteHealthResult = sPSiteHealthNonrepairableRule.Test();
						}
						else if (siteHealthRule is SPSiteHealthRepairableRule sPSiteHealthRepairableRule)
						{
							sPSiteHealthResult = sPSiteHealthRepairableRule.Test(repair);
						}
						if (sPSiteHealthResult != null)
						{
							sPSiteHealthResult.Rule = siteHealthRule;
							list.Add(sPSiteHealthResult);
							ULSLog(ULSTraceLevel.Medium, string.Format(CultureInfo.InvariantCulture, "Rule tested with result status={0}, message={1}", new object[2]
							{
								sPSiteHealthResult.Status,
								Quote(sPSiteHealthResult.Message)
							}));
							StoreResult(sPSiteHealthResult);
						}
					}
					fullTypeName = null;
					siteHealthRule = null;
				}
			}
			if (ruleId != Guid.Empty && list.Count <= 0)
			{
				ThrowException("Rule Id not found.");
			}
		}
		catch (SPSiteHealthCheckerException exception)
		{
			ULSLog(exception);
			throw;
		}
		catch (Exception ex)
		{
			string message = string.Format(CultureInfo.InvariantCulture, "{0} exception thrown in SPSiteHealthChecker.Test():\n {1} \n{2}", new object[3]
			{
				ex.GetType().ToString(),
				ex.Message,
				ex.StackTrace
			});
			message = GetDebugInfo(message);
			SPSiteHealthCheckerException ex2 = new SPSiteHealthCheckerException(message, ex);
			ULSLog(ex2);
			throw ex2;
		}
		return new SPSiteHealthSummary(spSite, list);
	}

	internal void StoreResult(SPSiteHealthResult result)
	{
		using SPSqlCommand sPSqlCommand = SPStoredProceduresContent.proc_StoreSiteHealthCheckResults(spSite.ID, result.Rule.Id, (byte)result.Status, result.Message);
		spSite.SqlSession.ExecuteNonQuery(sPSqlCommand);
	}

	internal SPSiteHealthResult RetrieveResult(SPSiteHealthRule rule)
	{
		SPSiteHealthResult sPSiteHealthResult = new SPSiteHealthResult(SPSiteHealthStatusType.FailedError, SPResource.GetString(CultureInfo.CurrentCulture, "SiteHealthCheckProgress"));
		sPSiteHealthResult.Rule = rule;
		using (SPSqlCommand sPSqlCommand = SPStoredProceduresContent.proc_RetrieveSiteHealthCheckResults(spSite.ID, rule.Id))
		{
			using SqlDataReader sqlDataReader = spSite.SqlSession.ExecuteReader(sPSqlCommand);
			if (sqlDataReader.Read())
			{
				sPSiteHealthResult.Status = (SPSiteHealthStatusType)sqlDataReader.GetByte(0);
				sPSiteHealthResult.Message = sqlDataReader.GetString(1);
				sPSiteHealthResult.TimeStamp = sqlDataReader.GetDateTime(2);
			}
		}
		return sPSiteHealthResult;
	}

	private string GetXmlSchemaFileName(bool includeWarnings)
	{
		string rootSetupPath = SPUtility.GetRootSetupPath(SPWebApplication.TEMPLATE_XML_PATH);
		string path = ((!includeWarnings) ? "SiteHealthRuleRegistrationError.xsd" : "SiteHealthRuleRegistrationWarning.xsd");
		return Path.Combine(rootSetupPath, path);
	}

	private void ErrorValidationCallback(object sender, ValidationEventArgs args)
	{
		throw new SPSiteHealthCheckerException(GetDebugInfo(args.Message), args.Exception);
	}

	private void WarningValidationCallback(object sender, ValidationEventArgs args)
	{
		ULSLog(ULSTraceLevel.Medium, args.Message);
	}

	private List<SPSiteHealthRule> GetRules()
	{
		try
		{
			List<SPSiteHealthRule> list = new List<SPSiteHealthRule>();
			registrationFolderPath = GetRegistrationFolderPath();
			DirectoryInfo directoryInfo = new DirectoryInfo(registrationFolderPath);
			FileInfo[] files = directoryInfo.GetFiles("*.xml");
			if (files.Length <= 0)
			{
				ULSLog(ULSTraceLevel.Medium, "No rule registration files found.");
			}
			XmlDocument xmlDocument = new XmlDocument();
			FileInfo[] array = files;
			foreach (FileInfo fileInfo in array)
			{
				XmlDocument registration = GetRegistration(fileInfo);
				MergeRegistrations(xmlDocument, registration);
			}
			return GetRules(xmlDocument);
		}
		catch (SPSiteHealthCheckerException exception)
		{
			ULSLog(exception);
			throw;
		}
		catch (Exception ex)
		{
			string message = string.Format(CultureInfo.InvariantCulture, "{0} exception thrown in SPSiteHealthChecker.Test():\n {1} \n{2}", new object[3]
			{
				ex.GetType().ToString(),
				ex.Message,
				ex.StackTrace
			});
			message = GetDebugInfo(message);
			SPSiteHealthCheckerException ex2 = new SPSiteHealthCheckerException(message, ex);
			ULSLog(ex2);
			throw ex2;
		}
	}

	private XmlDocument GetRegistration(FileInfo fileInfo)
	{
		registrationFileName = fileInfo.Name;
		string fullName = fileInfo.FullName;
		XmlDocument xmlDocument = new XmlDocument();
		using (XmlTextReader xmlTextReader = new XmlTextReader(fullName))
		{
			xmlTextReader.DtdProcessing = DtdProcessing.Prohibit;
			xmlDocument.Load(xmlTextReader);
		}
		xmlDocument.Schemas = errorXmlSchemaSet;
		xmlDocument.Validate(ErrorValidationCallback);
		xmlDocument.Schemas = warningXmlSchemaSet;
		xmlDocument.Validate(WarningValidationCallback);
		return xmlDocument;
	}

	private void MergeRegistrations(XmlNode merged, XmlNode merging)
	{
		foreach (XmlNode item in merging)
		{
			XmlNode xmlNode2 = MatchingNode(merged, item);
			if (xmlNode2 == null)
			{
				XmlDocument xmlDocument = merged.OwnerDocument;
				if (merged.NodeType == XmlNodeType.Document)
				{
					xmlDocument = (XmlDocument)merged;
				}
				xmlNode2 = xmlDocument.ImportNode(item, deep: true);
				merged.AppendChild(xmlNode2);
			}
			else
			{
				MergeRegistrations(xmlNode2, item);
			}
		}
	}

	private XmlNode MatchingNode(XmlNode mergedParent, XmlNode mergingChild)
	{
		string name = mergingChild.Name;
		XmlNodeType nodeType = mergingChild.NodeType;
		foreach (XmlNode item in mergedParent)
		{
			string name2 = item.Name;
			XmlNodeType nodeType2 = item.NodeType;
			if (nodeType2 == nodeType && name2.Equals(name))
			{
				if (nodeType2 == XmlNodeType.XmlDeclaration || name2.Equals(SiteHealthStrings.Tag_RuleAssemblies) || name2.Equals(SiteHealthStrings.Tag_Rules) || name2.Equals(SiteHealthStrings.Tag_RegexExclusionFilters))
				{
					return item;
				}
				if (name2.Equals(SiteHealthStrings.Tag_RuleAssembly) && item.Attributes[SiteHealthStrings.Attribute_assembly].Value.Equals(mergingChild.Attributes[SiteHealthStrings.Attribute_assembly].Value))
				{
					return item;
				}
				if (name2.Equals(SiteHealthStrings.Tag_Rule) && item.Attributes[SiteHealthStrings.Attribute_class].Value.Equals(mergingChild.Attributes[SiteHealthStrings.Attribute_class].Value))
				{
					return item;
				}
			}
		}
		return null;
	}

	private List<SPSiteHealthRule> GetRules(XmlDocument xmlDocument)
	{
		List<SPSiteHealthRule> list = new List<SPSiteHealthRule>();
		XmlNode documentElement = xmlDocument.DocumentElement;
		foreach (XmlNode item in documentElement)
		{
			List<SPSiteHealthRule> rules_RuleAssemblyNode = GetRules_RuleAssemblyNode(item);
			foreach (SPSiteHealthRule item2 in rules_RuleAssemblyNode)
			{
				list.Add(item2);
			}
		}
		return list;
	}

	private List<SPSiteHealthRule> GetRules_RuleAssemblyNode(XmlNode ruleAssemblyNode)
	{
		List<SPSiteHealthRule> list = new List<SPSiteHealthRule>();
		longAssemblyName = ruleAssemblyNode.Attributes[SiteHealthStrings.Attribute_assembly].Value;
		assembly = Assembly.Load(longAssemblyName);
		foreach (XmlNode item in ruleAssemblyNode)
		{
			List<SPSiteHealthRule> rules_RulesNode = GetRules_RulesNode(item);
			foreach (SPSiteHealthRule item2 in rules_RulesNode)
			{
				list.Add(item2);
			}
		}
		longAssemblyName = null;
		return list;
	}

	private List<SPSiteHealthRule> GetRules_RulesNode(XmlNode rulesNode)
	{
		List<SPSiteHealthRule> list = new List<SPSiteHealthRule>();
		foreach (XmlNode item in rulesNode)
		{
			SPSiteHealthRule rule = GetRule(item);
			list.Add(rule);
		}
		return list;
	}

	private SPSiteHealthRule GetRule(XmlNode ruleNode)
	{
		SPSiteHealthRule sPSiteHealthRule = null;
		fullTypeName = ruleNode.Attributes[SiteHealthStrings.Attribute_class].Value;
		Type type = assembly.GetType(fullTypeName);
		if (type == null)
		{
			ThrowException("Rule class not found.");
		}
		sPSiteHealthRule = Activator.CreateInstance(type, spSite, ruleNode) as SPSiteHealthRule;
		if (sPSiteHealthRule == null)
		{
			ThrowException("Class is not a subclass of SPSiteHealthRule.");
		}
		if (!(sPSiteHealthRule is SPSiteHealthNonrepairableRule) && !(sPSiteHealthRule is SPSiteHealthRepairableRule))
		{
			ThrowException("Class is not a subclass of either SPSiteHealthNonrepairableRule or SPSiteHealthRepairableRule.");
		}
		return sPSiteHealthRule;
	}

	private void ULSLog(Exception exception)
	{
		string output = string.Format(CultureInfo.InvariantCulture, "{0}\n {1}", new object[2] { exception.Message, exception.StackTrace });
		ULS.SendTraceTag(840584u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.High, output);
	}

	private void ULSLog(ULSTraceLevel ulsTraceLevel, string originalMessage)
	{
		string debugInfo = GetDebugInfo(originalMessage);
		ULS.SendTraceTag(840585u, ULSCat.msoulscat_WSS_General, ulsTraceLevel, debugInfo);
	}

	private void ThrowException(string message)
	{
		throw new SPSiteHealthCheckerException(GetDebugInfo(message));
	}

	private string GetDebugInfo(string message)
	{
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.Append(string.Format(CultureInfo.InvariantCulture, "SPSiteHealthChecker: {0}", new object[1] { message }));
		if (spSite != null)
		{
			stringBuilder.Append(string.Format(CultureInfo.InvariantCulture, "\n SPSite={0}", new object[1] { Quote(spSite.Url.ToString()) }));
			stringBuilder.Append(string.Format(CultureInfo.InvariantCulture, "\n ruleId={0}", new object[1] { ruleId }));
			stringBuilder.Append(string.Format(CultureInfo.InvariantCulture, "\n repair={0}", new object[1] { repair }));
			stringBuilder.Append(string.Format(CultureInfo.InvariantCulture, "\n CompatibilityLevel={0}", new object[1] { spSite.CompatibilityLevel }));
			if (registrationFolderPath != null)
			{
				stringBuilder.Append(string.Format(CultureInfo.InvariantCulture, "\n registrationFolderPath={0}", new object[1] { Quote(registrationFolderPath) }));
				if (registrationFileName != null)
				{
					stringBuilder.Append(string.Format(CultureInfo.InvariantCulture, "\n registrationFileName={0}", new object[1] { Quote(registrationFileName) }));
					if (longAssemblyName != null)
					{
						stringBuilder.Append(string.Format(CultureInfo.InvariantCulture, "\n assembly={0}", new object[1] { Quote(longAssemblyName) }));
						if (fullTypeName != null)
						{
							stringBuilder.Append(string.Format(CultureInfo.InvariantCulture, "\n class={0}", new object[1] { Quote(fullTypeName) }));
							if (siteHealthRule != null)
							{
								stringBuilder.Append(string.Format(CultureInfo.InvariantCulture, "\n SPSiteHealthRule.Id={0}", new object[1] { siteHealthRule.Id }));
								stringBuilder.Append(string.Format(CultureInfo.InvariantCulture, "\n SPSiteHealthRule.Name={0}", new object[1] { siteHealthRule.Name }));
								stringBuilder.Append(string.Format(CultureInfo.InvariantCulture, "\n SPSiteHealthRule.HelpLink={0}", new object[1] { siteHealthRule.HelpLink }));
								stringBuilder.Append(string.Format(CultureInfo.InvariantCulture, "\n SPSiteHealthRule.IsRepairable={0}", new object[1] { siteHealthRule.IsRepairable }));
							}
						}
					}
				}
			}
		}
		return stringBuilder.ToString();
	}

	private string Quote(string s)
	{
		return string.Format(CultureInfo.InvariantCulture, "\"{0}\"", new object[1] { s });
	}

	private string GetRegistrationFolderPath()
	{
		return SPUtility.GetVersionedGenericSetupPath("CONFIG\\SiteHealthCheck", spSite.CompatibilityLevel);
	}
}
