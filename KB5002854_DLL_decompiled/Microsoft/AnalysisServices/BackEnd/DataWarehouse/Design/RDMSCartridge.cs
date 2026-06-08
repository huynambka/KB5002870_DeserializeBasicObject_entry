using System;
using System.Collections;
using System.IO;
using System.Text;
using System.Xml;
using System.Xml.XPath;
using System.Xml.Xsl;

namespace Microsoft.AnalysisServices.BackEnd.DataWarehouse.Design;

public class RDMSCartridge
{
	internal enum ImplementationFlavor
	{
		DontKnow,
		NativeOledb,
		Managed
	}

	internal enum SupportedEnum
	{
		LinkChildToParent,
		RecursiveSelectsSubquery,
		DataSampling,
		DatePartYear,
		DatePartQuarter,
		DatePartMonth,
		DatePartDayOfYear,
		DatePartDay,
		DatePartWeek,
		DatePartDayOfWeek,
		DatePartHour,
		DatePartMinute,
		DatePartSecond,
		DatePartMillisecond,
		MultipleDistinctCount,
		Update,
		Insert,
		Subselect,
		TableAlias,
		ColumnAlias,
		Cast,
		RemoteQuery,
		TopClause,
		Union,
		MatViewPrevalidation,
		UnionAll,
		FastWriteBack,
		RemoteConnectionStringMappings
	}

	internal enum LimitEnum
	{
		RecursiveSelects,
		DatabaseIdentifierLength,
		TableIdentifierLength,
		ColumnIdentifierLength,
		MatViewSupportLevel,
		MatViewColumnLimit,
		MaxConnectionsCount
	}

	private const string xslFileExt = ".XSL";

	private const string uri = "urn:sql-microsoft-com:sqlcrt";

	private const string nsPrefix = "mssqlcrt";

	private const string xsluri = "http://www.w3.org/1999/XSL/Transform";

	private const string xslnsPrefix = "xsl";

	private const string providerXmlTag = "mssqlcrt:provider";

	private const string capabilitiesXmlTag = "mssqlcrt:capabilities";

	private const string schemaClassesXmlTag = "mssqlcrt:schema-classes";

	private const string paramXmlTag = "xsl:param";

	private const int maxNumSupportsRecord = 28;

	private const int maxNumLimitsRecord = 6;

	private string serverName;

	private string serverVersion;

	private XslTransform currentXslTrans;

	private Hashtable supportsToEnumMapping;

	private bool[] supports;

	private Hashtable limitsToEnumMapping;

	private long[] limits;

	private bool canUseParams;

	private string identStartQuote = string.Empty;

	private string identEndQuote = string.Empty;

	private string stringStartQuote = string.Empty;

	private string stringEndQuote = string.Empty;

	private string dateStartQuote;

	private string dateEndQuote;

	private string dateValueFormat = string.Empty;

	private string dateColumnFormat = string.Empty;

	private string identInvalidCharacters = string.Empty;

	private string fastWriteBack;

	private Hashtable remoteConnectionStringMappings;

	private Hashtable schemaClasses;

	public string ServerName => serverName;

	public string ServerVersion => serverVersion;

	public bool CanUseParams => canUseParams;

	public string IdentStartQuote => identStartQuote;

	public string IdentEndQuote => identEndQuote;

	public string StringStartQuote => stringStartQuote;

	public string StringEndQuote => stringEndQuote;

	public string DateStartQuote
	{
		get
		{
			if (dateStartQuote != null)
			{
				return dateStartQuote;
			}
			return stringStartQuote;
		}
	}

	public string DateEndQuote
	{
		get
		{
			if (dateEndQuote != null)
			{
				return dateEndQuote;
			}
			return stringEndQuote;
		}
	}

	public string DateValueFormat
	{
		get
		{
			if (string.IsNullOrEmpty(dateValueFormat))
			{
				return stringStartQuote + "{0:yyyy-MM-dd HH':'mm':'ss}" + stringEndQuote;
			}
			return dateValueFormat;
		}
	}

	public string DateColumnFormat
	{
		get
		{
			if (string.IsNullOrEmpty(dateColumnFormat))
			{
				return identStartQuote + "{0}" + identEndQuote;
			}
			return dateColumnFormat;
		}
	}

	public string IdentInvalidCharacters => identInvalidCharacters;

	public string FastWriteBack => fastWriteBack;

	public Hashtable RemoteConnectionStringMappings => remoteConnectionStringMappings;

	public Hashtable SchemaClasses => schemaClasses;

	internal bool LoadXSL(string directory, string provider, ImplementationFlavor implementationFlavor)
	{
		Init();
		if (provider != null)
		{
			currentXslTrans = FindCorrectXSL(directory, provider, implementationFlavor);
		}
		return currentXslTrans != null;
	}

	internal bool LoadXSL(Stream[] cartridges, string serverName, string serverVersion, ImplementationFlavor implementationFlavor)
	{
		Init();
		this.serverName = serverName;
		this.serverVersion = serverVersion;
		string providerString = GetProviderString(this.serverName, this.serverVersion);
		if (providerString != null)
		{
			currentXslTrans = FindCorrectXSL(cartridges, providerString, implementationFlavor);
		}
		return currentXslTrans != null;
	}

	public string Translate(string xmlInput)
	{
		if (currentXslTrans == null)
		{
			return null;
		}
		XmlDocument xmlDocument = new XmlDocument();
		using (XmlTextReader xmlTextReader = new XmlTextReader(new StringReader(xmlInput)))
		{
			xmlTextReader.ProhibitDtd = true;
			xmlDocument.Load(xmlTextReader);
		}
		XPathNavigator input = xmlDocument.DocumentElement.CreateNavigator();
		StringBuilder sb = new StringBuilder();
		StringWriter stringWriter = new StringWriter(sb);
		XmlUrlResolver resolver = new XmlUrlResolver();
		currentXslTrans.Transform(input, null, stringWriter, resolver);
		return stringWriter.ToString();
	}

	internal bool DoesSupport(SupportedEnum supportEnum)
	{
		if ((int)supportEnum < supports.Length)
		{
			return supports[(int)supportEnum];
		}
		return false;
	}

	internal long GetLimit(LimitEnum limitEnum)
	{
		if ((int)limitEnum < limits.Length)
		{
			return limits[(int)limitEnum];
		}
		return -1L;
	}

	internal string RemoveInvalidCharacters(string inString)
	{
		if (!string.IsNullOrEmpty(identInvalidCharacters))
		{
			for (int i = 0; i < identInvalidCharacters.Length; i++)
			{
				inString = inString.Replace(identInvalidCharacters.Substring(i, 1), string.Empty);
			}
		}
		return inString;
	}

	private void Init()
	{
		serverName = string.Empty;
		serverVersion = string.Empty;
		currentXslTrans = null;
		remoteConnectionStringMappings = new Hashtable();
		schemaClasses = new Hashtable();
		CreateSupportsList();
		CreateLimitsList();
	}

	private void CreateSupportsList()
	{
		supportsToEnumMapping = new Hashtable(28);
		supportsToEnumMapping.Add("supports-link-children-to-parent", SupportedEnum.LinkChildToParent);
		supportsToEnumMapping.Add("supports-recursive-select-subquery", SupportedEnum.RecursiveSelectsSubquery);
		supportsToEnumMapping.Add("supports-data-sampling", SupportedEnum.DataSampling);
		supportsToEnumMapping.Add("supports-datepart-year", SupportedEnum.DatePartYear);
		supportsToEnumMapping.Add("supports-datepart-quarter", SupportedEnum.DatePartQuarter);
		supportsToEnumMapping.Add("supports-datepart-month", SupportedEnum.DatePartMonth);
		supportsToEnumMapping.Add("supports-datepart-dayofyear", SupportedEnum.DatePartDayOfYear);
		supportsToEnumMapping.Add("supports-datepart-day", SupportedEnum.DatePartDay);
		supportsToEnumMapping.Add("supports-datepart-week", SupportedEnum.DatePartWeek);
		supportsToEnumMapping.Add("supports-datepart-dayofweek", SupportedEnum.DatePartDayOfWeek);
		supportsToEnumMapping.Add("supports-datepart-hour", SupportedEnum.DatePartHour);
		supportsToEnumMapping.Add("supports-datepart-minute", SupportedEnum.DatePartMinute);
		supportsToEnumMapping.Add("supports-datepart-second", SupportedEnum.DatePartSecond);
		supportsToEnumMapping.Add("supports-datepart-millisecond", SupportedEnum.DatePartMillisecond);
		supportsToEnumMapping.Add("supports-multiple-distinct-count", SupportedEnum.MultipleDistinctCount);
		supportsToEnumMapping.Add("supports-update", SupportedEnum.Update);
		supportsToEnumMapping.Add("supports-insert", SupportedEnum.Insert);
		supportsToEnumMapping.Add("supports-subselect", SupportedEnum.Subselect);
		supportsToEnumMapping.Add("supports-table-alias", SupportedEnum.TableAlias);
		supportsToEnumMapping.Add("supports-column-alias", SupportedEnum.ColumnAlias);
		supportsToEnumMapping.Add("supports-remote-query", SupportedEnum.RemoteQuery);
		supportsToEnumMapping.Add("supports-top-clause", SupportedEnum.TopClause);
		supportsToEnumMapping.Add("supports-union", SupportedEnum.Union);
		supportsToEnumMapping.Add("supports-materialized-view-prevalidation", SupportedEnum.MatViewPrevalidation);
		supportsToEnumMapping.Add("supports-union-all", SupportedEnum.UnionAll);
		supportsToEnumMapping.Add("supports-fast-writeback", SupportedEnum.FastWriteBack);
		supportsToEnumMapping.Add("remote-connection-string-mappings", SupportedEnum.RemoteConnectionStringMappings);
		supportsToEnumMapping.Add("supports-cast", SupportedEnum.Cast);
		supports = new bool[28];
	}

	private void CreateLimitsList()
	{
		limitsToEnumMapping = new Hashtable(6);
		limitsToEnumMapping.Add("supports-recursive-select", LimitEnum.RecursiveSelects);
		limitsToEnumMapping.Add("limit-database-identifier-length", LimitEnum.DatabaseIdentifierLength);
		limitsToEnumMapping.Add("limit-table-identifier-length", LimitEnum.TableIdentifierLength);
		limitsToEnumMapping.Add("limit-column-identifier-length", LimitEnum.ColumnIdentifierLength);
		limitsToEnumMapping.Add("supports-materialized-view", LimitEnum.MatViewSupportLevel);
		limitsToEnumMapping.Add("limit-materialized-view-column-count", LimitEnum.MatViewColumnLimit);
		limitsToEnumMapping.Add("limit-max-connections-count", LimitEnum.MaxConnectionsCount);
		limits = new long[6];
		for (int i = 0; i < 6; i++)
		{
			limits[i] = -1L;
		}
	}

	private string GetProviderString(string serverName, string serverVersion)
	{
		return $"{serverName}.{serverVersion}";
	}

	private XslTransform FindCorrectXSL(object[] cartridges, string provider, ImplementationFlavor implementationFlavor)
	{
		XmlDocument xmlDocument = null;
		XslTransform xslTransform = null;
		int num = -1;
		foreach (object obj in cartridges)
		{
			try
			{
				if (obj is FileInfo)
				{
					FileInfo fileInfo = (FileInfo)obj;
					if (fileInfo.Extension.Equals(".XSL", StringComparison.OrdinalIgnoreCase))
					{
						XmlReader reader = XmlReader.Create(fileInfo.FullName);
						xmlDocument = new XmlDocument();
						xmlDocument.Load(reader);
						goto IL_007f;
					}
				}
				else if (obj is Stream)
				{
					xmlDocument = new XmlDocument();
					xmlDocument.Load((Stream)obj);
					goto IL_007f;
				}
				goto end_IL_0017;
				IL_007f:
				int specificSize = -1;
				XmlNodeList capabilities = null;
				XmlNodeList xmlNodeList = null;
				XmlNodeList paramss = null;
				if (IsCorrectXSLDoc(xmlDocument, provider, implementationFlavor, ref specificSize, out capabilities, out xmlNodeList, out paramss) && (-1 == specificSize || specificSize > num))
				{
					SetSupportedCapabilities(capabilities);
					SetSchemaClasses(xmlNodeList);
					SetParamProperties(paramss);
					xslTransform = new XslTransform();
					if (obj is FileInfo)
					{
						xslTransform.Load(((FileInfo)obj).FullName);
					}
					else
					{
						((Stream)obj).Position = 0L;
						XmlReader stylesheet = XmlReader.Create((Stream)obj);
						xslTransform.Load(stylesheet);
					}
					num = specificSize;
					if (-1 == num)
					{
						break;
					}
				}
				end_IL_0017:;
			}
			catch (Exception)
			{
			}
		}
		return xslTransform;
	}

	private XslTransform FindCorrectXSL(string directory, string provider, ImplementationFlavor implementationFlavor)
	{
		DirectoryInfo directoryInfo = new DirectoryInfo(directory);
		FileInfo[] files = directoryInfo.GetFiles();
		return FindCorrectXSL(files, provider, implementationFlavor);
	}

	private bool IsCorrectXSLDoc(XmlDocument xmlDoc, string provider, ImplementationFlavor implementationFlavor, ref int specificSize, out XmlNodeList capabilities, out XmlNodeList schemaClasses, out XmlNodeList paramss)
	{
		capabilities = null;
		paramss = null;
		schemaClasses = null;
		try
		{
			specificSize = -1;
			XmlNamespaceManager xmlNamespaceManager = new XmlNamespaceManager(xmlDoc.NameTable);
			xmlNamespaceManager.AddNamespace("mssqlcrt", "urn:sql-microsoft-com:sqlcrt");
			XmlNamespaceManager xmlNamespaceManager2 = new XmlNamespaceManager(xmlDoc.NameTable);
			xmlNamespaceManager2.AddNamespace("xsl", "http://www.w3.org/1999/XSL/Transform");
			XmlNodeList xmlNodeList = xmlDoc.DocumentElement.SelectNodes("mssqlcrt:provider", xmlNamespaceManager);
			foreach (XmlNode item in xmlNodeList)
			{
				bool flag = true;
				bool flag2 = false;
				if (item.Attributes.Count > 0)
				{
					foreach (XmlNode attribute in item.Attributes)
					{
						if (attribute.Name.Equals("type") && attribute.InnerText.Equals("prefix"))
						{
							flag2 = true;
							continue;
						}
						if (ImplementationFlavor.Managed == implementationFlavor && attribute.Name.Equals("managed") && attribute.InnerText.Equals("no"))
						{
							flag = false;
							break;
						}
						if (ImplementationFlavor.NativeOledb == implementationFlavor && attribute.Name.Equals("native") && attribute.InnerText.Equals("no"))
						{
							flag = false;
							break;
						}
					}
				}
				if (flag)
				{
					if (!flag2 && provider.Equals(item.InnerText))
					{
						capabilities = xmlDoc.DocumentElement.SelectNodes("mssqlcrt:capabilities", xmlNamespaceManager);
						schemaClasses = xmlDoc.DocumentElement.SelectNodes("mssqlcrt:schema-classes", xmlNamespaceManager);
						paramss = xmlDoc.DocumentElement.SelectNodes("xsl:param", xmlNamespaceManager2);
						specificSize = -1;
						return true;
					}
					if (flag2 && provider.StartsWith(item.InnerText) && item.InnerText.Length > specificSize)
					{
						capabilities = xmlDoc.DocumentElement.SelectNodes("mssqlcrt:capabilities", xmlNamespaceManager);
						schemaClasses = xmlDoc.DocumentElement.SelectNodes("mssqlcrt:schema-classes", xmlNamespaceManager);
						paramss = xmlDoc.DocumentElement.SelectNodes("xsl:param", xmlNamespaceManager2);
						specificSize = item.InnerText.Length;
					}
				}
			}
			if (-1 == specificSize)
			{
				return false;
			}
			return true;
		}
		catch (Exception)
		{
			return false;
		}
	}

	private void SetParamProperties(XmlNodeList nodeListParams)
	{
		foreach (XmlNode nodeListParam in nodeListParams)
		{
			switch (nodeListParam.Attributes["name"].Value)
			{
			case "in_CanUseParams":
				canUseParams = nodeListParam.InnerText.Equals("yes", StringComparison.OrdinalIgnoreCase);
				break;
			case "in_IdentStartQuotingCharacter":
				identStartQuote = nodeListParam.InnerText;
				break;
			case "in_IdentEndQuotingCharacter":
				identEndQuote = nodeListParam.InnerText;
				break;
			case "in_StringStartQuotingCharacter":
				stringStartQuote = nodeListParam.InnerText;
				break;
			case "in_StringEndQuotingCharacter":
				stringEndQuote = nodeListParam.InnerText;
				break;
			case "in_UnicodeStringPrefix":
				stringStartQuote = nodeListParam.InnerText;
				break;
			case "in_StringQuotingCharacter":
				stringStartQuote += nodeListParam.InnerText;
				stringEndQuote = nodeListParam.InnerText;
				break;
			case "in_DateStartQuotingCharacter":
				dateStartQuote = nodeListParam.InnerText;
				break;
			case "in_DateEndQuotingCharacter":
				dateEndQuote = nodeListParam.InnerText;
				break;
			case "in_DateValueFormat":
				dateValueFormat = nodeListParam.InnerText;
				break;
			case "in_DateColumnFormat":
				dateColumnFormat = nodeListParam.InnerText;
				break;
			case "in_IdentInvalidCharacters":
				identInvalidCharacters = nodeListParam.InnerText;
				break;
			}
		}
	}

	private void SetSchemaClasses(XmlNodeList nodeListSchemaClasses)
	{
		if (nodeListSchemaClasses == null)
		{
			return;
		}
		foreach (XmlNode nodeListSchemaClass in nodeListSchemaClasses)
		{
			GenerateSchemaClasses(nodeListSchemaClass);
		}
	}

	private void SetSupportedCapabilities(XmlNodeList nodeListCapabilities)
	{
		foreach (XmlNode nodeListCapability in nodeListCapabilities)
		{
			foreach (XmlNode childNode in nodeListCapability.ChildNodes)
			{
				object obj = supportsToEnumMapping[childNode.LocalName];
				if (obj != null)
				{
					int num = (int)obj;
					if (num < supports.Length)
					{
						supports[num] = true;
					}
					if (childNode.LocalName == "supports-fast-writeback")
					{
						fastWriteBack = childNode.InnerText;
					}
					if (childNode.LocalName == "remote-connection-string-mappings")
					{
						GenerateRemoteConnectionStringMappings(childNode);
					}
					continue;
				}
				object obj2 = limitsToEnumMapping[childNode.LocalName];
				if (obj2 != null)
				{
					int num2 = (int)obj2;
					if (num2 < limits.Length)
					{
						limits[num2] = Convert.ToInt64(childNode.InnerText);
					}
				}
			}
		}
	}

	private void GenerateSchemaClasses(XmlNode xmlParentNode)
	{
		foreach (XmlNode childNode in xmlParentNode.ChildNodes)
		{
			if (childNode.LocalName == "schema-class")
			{
				GenerateSchemaClass(childNode);
			}
		}
	}

	private void GenerateSchemaClass(XmlNode xmlParentNode)
	{
		string text = null;
		SchemaClassInfo schemaClassInfo = new SchemaClassInfo();
		foreach (XmlNode childNode in xmlParentNode.ChildNodes)
		{
			if (childNode.LocalName == "managed-provider")
			{
				string text2 = (schemaClassInfo.ManagedProvider = childNode.InnerText);
				text = text2;
			}
			else if (childNode.LocalName == "type")
			{
				string innerText2 = childNode.InnerText;
				int num = innerText2.IndexOf(",");
				if (num >= 0)
				{
					schemaClassInfo.ClassName = innerText2.Substring(0, num).Trim();
					schemaClassInfo.AssemblyName = innerText2.Substring(num + 1).Trim();
				}
				else
				{
					schemaClassInfo.AssemblyName = innerText2;
				}
			}
			else
			{
				if (!(childNode.LocalName == "query-designer"))
				{
					continue;
				}
				foreach (XmlNode childNode2 in childNode.ChildNodes)
				{
					if (childNode2.LocalName == "type")
					{
						string innerText3 = childNode2.InnerText;
						int num2 = innerText3.IndexOf(",");
						if (num2 >= 0)
						{
							schemaClassInfo.QueryDesignerClassName = innerText3.Substring(0, num2).Trim();
							schemaClassInfo.QueryDesignerAssemblyName = innerText3.Substring(num2 + 1).Trim();
						}
						else
						{
							schemaClassInfo.QueryDesignerAssemblyName = innerText3;
						}
					}
				}
			}
		}
		if (text != null && !schemaClasses.Contains(text) && schemaClassInfo != null)
		{
			schemaClasses.Add(text, schemaClassInfo);
		}
	}

	private void GenerateRemoteConnectionStringMappings(XmlNode xmlParentNode)
	{
		foreach (XmlNode childNode in xmlParentNode.ChildNodes)
		{
			if (childNode.LocalName == "remote-connection-string-mapping")
			{
				GenerateRemoteConnectionStringMapping(childNode);
			}
		}
	}

	private void GenerateRemoteConnectionStringMapping(XmlNode xmlParentNode)
	{
		string text = null;
		string text2 = null;
		foreach (XmlNode childNode in xmlParentNode.ChildNodes)
		{
			if (childNode.LocalName == "datasource-property")
			{
				text = childNode.InnerText;
			}
			else if (childNode.LocalName == "remote-property")
			{
				text2 = childNode.InnerText;
			}
		}
		if (text != null && !remoteConnectionStringMappings.Contains(text))
		{
			if (text2 == null)
			{
				text2 = string.Empty;
			}
			remoteConnectionStringMappings.Add(text, text2);
		}
	}
}
