using System;
using System.Globalization;
using System.IO;
using System.Reflection;
using System.Security;
using System.Security.Permissions;
using System.Text;
using System.Threading;
using System.Xml;
using System.Xml.Schema;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Library;

namespace Microsoft.SharePoint.Administration;

internal sealed class SPScenarioXmlConfiguration : XmlDocument
{
	private const string NameSpacePrefix = "u";

	private const string NameSpaceUri = "urn:Microsoft.SharePoint.Administration";

	private const string SchemaName = "Microsoft.SharePoint.Administration.ScenarioXmlConfigurationSchema.xsd";

	private const string ScenarioXPath = "/u:Scenario";

	private const string SectionXPath = "u:Section";

	private const string PageXPath = "u:Page";

	private static object s_InitializationLock = null;

	private static Stream s_ResourceStream;

	private static XmlTextReader s_XsdTextReader;

	private static XmlNamespaceManager s_NamespaceManager;

	private string m_FileName;

	private uint m_ErrorCount;

	internal bool m_IsValid;

	internal StringBuilder m_ValidationErrors;

	internal bool IsValid
	{
		get
		{
			return m_IsValid;
		}
		private set
		{
			m_IsValid = value;
		}
	}

	internal int Priority
	{
		get
		{
			if (!IsValid)
			{
				return -1;
			}
			XmlNode xmlNode = SelectSingleNode("/u:Scenario", XmlNamespaceManager);
			return int.Parse(xmlNode.Attributes["Priority"].Value, CultureInfo.InvariantCulture.NumberFormat);
		}
	}

	private uint ErrorCount
	{
		get
		{
			return m_ErrorCount;
		}
		set
		{
			m_ErrorCount = value;
		}
	}

	private string FileName
	{
		get
		{
			return m_FileName;
		}
		set
		{
			m_FileName = value;
		}
	}

	private static object InitializationLock
	{
		get
		{
			if (s_InitializationLock == null)
			{
				Interlocked.CompareExchange(ref s_InitializationLock, new object(), null);
			}
			return s_InitializationLock;
		}
	}

	private static Stream ResourceStream
	{
		get
		{
			if (s_ResourceStream == null)
			{
				lock (InitializationLock)
				{
					if (s_ResourceStream == null)
					{
						Assembly executingAssembly = Assembly.GetExecutingAssembly();
						s_ResourceStream = executingAssembly.GetManifestResourceStream("Microsoft.SharePoint.Administration.ScenarioXmlConfigurationSchema.xsd");
					}
				}
			}
			return s_ResourceStream;
		}
	}

	private static XmlTextReader XsdXmlTextReader
	{
		get
		{
			if (s_XsdTextReader == null)
			{
				lock (InitializationLock)
				{
					if (s_XsdTextReader == null)
					{
						s_XsdTextReader = new XmlTextReader(ResourceStream);
						s_XsdTextReader.DtdProcessing = DtdProcessing.Prohibit;
					}
				}
			}
			return s_XsdTextReader;
		}
	}

	private static XmlNamespaceManager XmlNamespaceManager
	{
		get
		{
			if (s_NamespaceManager == null)
			{
				lock (InitializationLock)
				{
					if (s_NamespaceManager == null)
					{
						XmlNameTable nameTable = new NameTable();
						s_NamespaceManager = new XmlNamespaceManager(nameTable);
						s_NamespaceManager.AddNamespace("u", "urn:Microsoft.SharePoint.Administration");
					}
				}
			}
			return s_NamespaceManager;
		}
	}

	internal SPScenarioXmlConfiguration(string fileName, CultureInfo culture)
	{
		if (string.IsNullOrEmpty(fileName))
		{
			throw new ArgumentNullException("fileName");
		}
		if (culture == null)
		{
			throw new ArgumentNullException("culture");
		}
		FileInfo fileInfo = new FileInfo(fileName);
		if (!fileInfo.Exists)
		{
			throw new ArgumentException();
		}
		if (culture.Equals(CultureInfo.InvariantCulture))
		{
			throw new ArgumentException();
		}
		Load(fileName, culture);
	}

	internal SPScenarioContext Parse(string scenarioId)
	{
		if (!IsValid)
		{
			throw new SPException(SPResource.GetString("ScenarioXmlValidationErrors", FileName, string.Empty));
		}
		XmlNode xmlNode = SelectSingleNode("/u:Scenario", XmlNamespaceManager);
		XmlAttributeCollection attributes = xmlNode.Attributes;
		string value = attributes["Title"].Value;
		string value2 = attributes["Description"].Value;
		bool stateless = false;
		XmlAttribute xmlAttribute = attributes["Stateless"];
		if (xmlAttribute != null)
		{
			stateless = bool.Parse(xmlAttribute.Value);
		}
		SPScenarioContext sPScenarioContext = new SPScenarioContext(scenarioId, value, value2, stateless);
		XmlNodeList xmlNodeList = xmlNode.SelectNodes("u:Section", XmlNamespaceManager);
		bool flag = true;
		bool flag2 = false;
		foreach (XmlNode item in xmlNodeList)
		{
			XmlAttributeCollection attributes2 = item.Attributes;
			string value3 = attributes2["Title"].Value;
			XmlNodeList xmlNodeList2 = item.SelectNodes("u:Page", XmlNamespaceManager);
			foreach (XmlNode item2 in xmlNodeList2)
			{
				XmlAttributeCollection attributes3 = item2.Attributes;
				string normalizedUrlValue = SPScenarioState.GetNormalizedUrlValue(attributes3["CurrentPageUrl"].Value);
				string value4 = attributes3["RedirectOnCancelUrl"].Value;
				string text = string.Empty;
				if (attributes3["NextPageUrl"] != null)
				{
					text = attributes3["NextPageUrl"].Value;
				}
				string text2 = string.Empty;
				if (attributes3["NextPageCallback"] != null)
				{
					text2 = attributes3["NextPageCallback"].Value;
				}
				string text3 = string.Empty;
				if (attributes3["RedirectOnCompletionUrl"] != null)
				{
					text3 = attributes3["RedirectOnCompletionUrl"].Value;
				}
				if (string.IsNullOrEmpty(text) && string.IsNullOrEmpty(text2) && string.IsNullOrEmpty(text3))
				{
					ULS.SendTraceTag(1920625773u, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.High, "Invalid Scenario: NextPageUrl, NextPageCallback and RedirectOnCompletionUrl are all missing for Page '{0}' in scenario xml file '{1}'.", normalizedUrlValue, FileName);
					IsValid = false;
					string text4 = SPResource.GetString("InvalidScenarioMissingElements", "NextPageUrl", "NextPageCallback", "RedirectOnCompletionUrl", normalizedUrlValue);
					throw new SPException(SPResource.GetString("ScenarioXmlValidationErrors", FileName, text4));
				}
				if ((!string.IsNullOrEmpty(text) && !IsValidAdminPageUrl(text)) || (!string.IsNullOrEmpty(text3) && !IsValidAdminPageUrl(text3)) || !IsValidAdminPageUrl(normalizedUrlValue) || !IsValidAdminPageUrl(value4))
				{
					ULS.SendTraceTag(1920625774u, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.High, "Invalid Scenario: Scenario xml file '{0}' contains Urls for non-admin pages", FileName);
					IsValid = false;
					string text5 = SPResource.GetString("InvalidScenarioInvalidPageUrls");
					throw new SPException(SPResource.GetString("ScenarioXmlValidationErrors", FileName, text5));
				}
				if (sPScenarioContext.StateExistsInScenario(normalizedUrlValue))
				{
					ULS.SendTraceTag(1920625775u, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.High, "Invalid Scenario: Page '{0}' appears multiple times in scenario xml file '{1}'. Not adding it to scenario context", normalizedUrlValue, FileName);
					continue;
				}
				SPScenarioStateType sPScenarioStateType = SPScenarioStateType.Intermediate;
				if (string.IsNullOrEmpty(text) && string.IsNullOrEmpty(text2))
				{
					sPScenarioStateType = SPScenarioStateType.End;
					flag2 = true;
				}
				else if (flag)
				{
					sPScenarioStateType = SPScenarioStateType.Start;
					flag = false;
				}
				SPScenarioState value5 = new SPScenarioState(sPScenarioContext, value3, normalizedUrlValue, text, text2, value4, text3, sPScenarioStateType);
				sPScenarioContext.ScenarioStates.Add(normalizedUrlValue, value5);
				if (!sPScenarioContext.SectionTitles.Contains(value3))
				{
					sPScenarioContext.SectionTitles.Add(value3);
				}
				if (sPScenarioStateType == SPScenarioStateType.Start || flag)
				{
					flag = false;
					sPScenarioContext.ChangeState(normalizedUrlValue);
				}
			}
		}
		if (!flag2)
		{
			ULS.SendTraceTag(1920625776u, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.High, "Invalid Scenario: No end state found in scenario xml file '{0}'.", FileName);
			string text6 = SPResource.GetString("InvalidScenarioMissingEndState");
			throw new SPException(SPResource.GetString("ScenarioXmlValidationErrors", FileName, text6));
		}
		return sPScenarioContext;
	}

	private void Load(string fileName, CultureInfo culture)
	{
		StringReader stringReader = null;
		XmlReader xmlReader = null;
		XmlReaderSettings xmlReaderSettings = null;
		string s = null;
		FileName = fileName;
		new FileIOPermission(FileIOPermissionAccess.Read, FileName).Assert();
		try
		{
			XmlDocument xmlDocument = new XmlDocument();
			xmlDocument.XmlResolver = null;
			xmlDocument.Load(FileName);
			using SPRequest sPRequest = SPFarm.RequestNoAuth;
			s = sPRequest.LocalizeXml(FileName, null, null, (uint)culture.LCID, 15, null, null, null);
		}
		catch (XmlException ex)
		{
			ULS.SendTraceTag(1920625777u, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.High, "Failed to load scenario configuration file {0}. The exception thrown was: {1}", FileName, ex.ToString());
			throw;
		}
		catch (SPException ex2)
		{
			if (ex2.InnerException != null)
			{
				ULS.SendTraceTag(1920625778u, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.High, "Failed to load scenario configuration file {0}. The exception thrown was: {1}. Inner Exception: {2}", FileName, ex2.ToString(), ex2.InnerException.ToString());
			}
			else
			{
				ULS.SendTraceTag(1920625779u, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.High, "Failed to load scenario configuration file {0}. The exception thrown was: {1}", FileName, ex2.ToString());
			}
			throw;
		}
		finally
		{
			CodeAccessPermission.RevertAssert();
		}
		try
		{
			stringReader = new StringReader(s);
			xmlReaderSettings = new XmlReaderSettings();
			xmlReaderSettings.ValidationType = ValidationType.Schema;
			xmlReaderSettings.Schemas.Add("urn:Microsoft.SharePoint.Administration", XsdXmlTextReader);
			m_ValidationErrors = new StringBuilder();
			xmlReaderSettings.ValidationEventHandler += ValidationCallBack;
			xmlReader = XmlReader.Create(stringReader, xmlReaderSettings);
			ResourceStream.Seek(0L, SeekOrigin.Begin);
			XsdXmlTextReader.ResetState();
			base.Load(xmlReader);
			if (ErrorCount == 0)
			{
				IsValid = true;
				return;
			}
			ULS.SendTraceTag(1920625780u, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.High, "Scenario configuration file {0} failed validation", FileName);
			throw new SPException(SPResource.GetString("ScenarioXmlValidationErrors", FileName, m_ValidationErrors));
		}
		catch (XmlException ex3)
		{
			ULS.SendTraceTag(1920625781u, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.High, "Failed to load scenario configuration file {0}. The exception thrown was: {1}", FileName, ex3.ToString());
			throw;
		}
		catch (XmlSchemaException ex4)
		{
			ULS.SendTraceTag(1920625782u, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.High, "Failed to validate the schema of scenario configuration file {0}. The exception thrown was: {1}", FileName, ex4.ToString());
			throw;
		}
		finally
		{
			if (stringReader != null)
			{
				stringReader.Close();
				stringReader = null;
			}
			if (xmlReader != null)
			{
				xmlReader.Close();
				xmlReader = null;
			}
		}
	}

	private void ValidationCallBack(object sender, ValidationEventArgs args)
	{
		ErrorCount++;
		ULS.SendTraceTag(1920625783u, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.High, "Validation error in scenario configuration file {0} : {1}", FileName, args.Message);
		m_ValidationErrors.Append("\r\n");
		XmlSchemaException exception = args.Exception;
		if (exception != null)
		{
			ULS.SendTraceTag(1920625784u, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.High, "Line {0}, character {1}", exception.LineNumber.ToString(CultureInfo.InvariantCulture), exception.LinePosition.ToString(CultureInfo.InvariantCulture));
			m_ValidationErrors.Append(SPResource.GetString("ScenarioXmlValidationErrorMessage", exception.Message, exception.LineNumber.ToString(CultureInfo.CurrentCulture), exception.LinePosition.ToString(CultureInfo.CurrentCulture)));
		}
		else
		{
			m_ValidationErrors.Append(args.Message);
		}
	}

	private bool IsValidAdminPageUrl(string pageUrl)
	{
		bool result = false;
		if (string.IsNullOrEmpty(pageUrl))
		{
			throw new ArgumentNullException();
		}
		try
		{
			new Uri(pageUrl, UriKind.Relative);
			result = true;
		}
		catch (UriFormatException ex)
		{
			ULS.SendTraceTag(1920625785u, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.High, "PageUrl '{0}' is not a valid server relative url. Exception: {1}", pageUrl, ex.ToString());
		}
		return result;
	}
}
