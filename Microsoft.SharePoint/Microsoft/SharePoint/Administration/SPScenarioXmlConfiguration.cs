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

namespace Microsoft.SharePoint.Administration
{
	// Token: 0x020009B4 RID: 2484
	internal sealed class SPScenarioXmlConfiguration : XmlDocument
	{
		// Token: 0x17001D32 RID: 7474
		// (get) Token: 0x0600669E RID: 26270 RVA: 0x00304E04 File Offset: 0x00303004
		// (set) Token: 0x0600669F RID: 26271 RVA: 0x00304E0C File Offset: 0x0030300C
		internal bool IsValid
		{
			get
			{
				return this.m_IsValid;
			}
			private set
			{
				this.m_IsValid = value;
			}
		}

		// Token: 0x17001D33 RID: 7475
		// (get) Token: 0x060066A0 RID: 26272 RVA: 0x00304E18 File Offset: 0x00303018
		internal int Priority
		{
			get
			{
				if (!this.IsValid)
				{
					return -1;
				}
				XmlNode xmlNode = base.SelectSingleNode("/u:Scenario", SPScenarioXmlConfiguration.XmlNamespaceManager);
				return int.Parse(xmlNode.Attributes["Priority"].Value, CultureInfo.InvariantCulture.NumberFormat);
			}
		}

		// Token: 0x17001D34 RID: 7476
		// (get) Token: 0x060066A1 RID: 26273 RVA: 0x00304E64 File Offset: 0x00303064
		// (set) Token: 0x060066A2 RID: 26274 RVA: 0x00304E6C File Offset: 0x0030306C
		private uint ErrorCount
		{
			get
			{
				return this.m_ErrorCount;
			}
			set
			{
				this.m_ErrorCount = value;
			}
		}

		// Token: 0x17001D35 RID: 7477
		// (get) Token: 0x060066A3 RID: 26275 RVA: 0x00304E75 File Offset: 0x00303075
		// (set) Token: 0x060066A4 RID: 26276 RVA: 0x00304E7D File Offset: 0x0030307D
		private string FileName
		{
			get
			{
				return this.m_FileName;
			}
			set
			{
				this.m_FileName = value;
			}
		}

		// Token: 0x17001D36 RID: 7478
		// (get) Token: 0x060066A5 RID: 26277 RVA: 0x00304E86 File Offset: 0x00303086
		private static object InitializationLock
		{
			get
			{
				if (SPScenarioXmlConfiguration.s_InitializationLock == null)
				{
					Interlocked.CompareExchange(ref SPScenarioXmlConfiguration.s_InitializationLock, new object(), null);
				}
				return SPScenarioXmlConfiguration.s_InitializationLock;
			}
		}

		// Token: 0x17001D37 RID: 7479
		// (get) Token: 0x060066A6 RID: 26278 RVA: 0x00304EA8 File Offset: 0x003030A8
		private static Stream ResourceStream
		{
			get
			{
				if (SPScenarioXmlConfiguration.s_ResourceStream == null)
				{
					lock (SPScenarioXmlConfiguration.InitializationLock)
					{
						if (SPScenarioXmlConfiguration.s_ResourceStream == null)
						{
							Assembly executingAssembly = Assembly.GetExecutingAssembly();
							SPScenarioXmlConfiguration.s_ResourceStream = executingAssembly.GetManifestResourceStream("Microsoft.SharePoint.Administration.ScenarioXmlConfigurationSchema.xsd");
						}
					}
				}
				return SPScenarioXmlConfiguration.s_ResourceStream;
			}
		}

		// Token: 0x17001D38 RID: 7480
		// (get) Token: 0x060066A7 RID: 26279 RVA: 0x00304F0C File Offset: 0x0030310C
		private static XmlTextReader XsdXmlTextReader
		{
			get
			{
				if (SPScenarioXmlConfiguration.s_XsdTextReader == null)
				{
					lock (SPScenarioXmlConfiguration.InitializationLock)
					{
						if (SPScenarioXmlConfiguration.s_XsdTextReader == null)
						{
							SPScenarioXmlConfiguration.s_XsdTextReader = new XmlTextReader(SPScenarioXmlConfiguration.ResourceStream);
							SPScenarioXmlConfiguration.s_XsdTextReader.DtdProcessing = DtdProcessing.Prohibit;
						}
					}
				}
				return SPScenarioXmlConfiguration.s_XsdTextReader;
			}
		}

		// Token: 0x17001D39 RID: 7481
		// (get) Token: 0x060066A8 RID: 26280 RVA: 0x00304F74 File Offset: 0x00303174
		private static XmlNamespaceManager XmlNamespaceManager
		{
			get
			{
				if (SPScenarioXmlConfiguration.s_NamespaceManager == null)
				{
					lock (SPScenarioXmlConfiguration.InitializationLock)
					{
						if (SPScenarioXmlConfiguration.s_NamespaceManager == null)
						{
							XmlNameTable xmlNameTable = new NameTable();
							SPScenarioXmlConfiguration.s_NamespaceManager = new XmlNamespaceManager(xmlNameTable);
							SPScenarioXmlConfiguration.s_NamespaceManager.AddNamespace("u", "urn:Microsoft.SharePoint.Administration");
						}
					}
				}
				return SPScenarioXmlConfiguration.s_NamespaceManager;
			}
		}

		// Token: 0x060066A9 RID: 26281 RVA: 0x00304FE8 File Offset: 0x003031E8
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
			this.Load(fileName, culture);
		}

		// Token: 0x060066AA RID: 26282 RVA: 0x0030504C File Offset: 0x0030324C
		internal SPScenarioContext Parse(string scenarioId)
		{
			if (!this.IsValid)
			{
				throw new SPException(SPResource.GetString("ScenarioXmlValidationErrors", new object[]
				{
					this.FileName,
					string.Empty
				}));
			}
			XmlNode xmlNode = base.SelectSingleNode("/u:Scenario", SPScenarioXmlConfiguration.XmlNamespaceManager);
			XmlAttributeCollection attributes = xmlNode.Attributes;
			string value = attributes["Title"].Value;
			string value2 = attributes["Description"].Value;
			bool flag = false;
			XmlAttribute xmlAttribute = attributes["Stateless"];
			if (xmlAttribute != null)
			{
				flag = bool.Parse(xmlAttribute.Value);
			}
			SPScenarioContext spscenarioContext = new SPScenarioContext(scenarioId, value, value2, flag);
			XmlNodeList xmlNodeList = xmlNode.SelectNodes("u:Section", SPScenarioXmlConfiguration.XmlNamespaceManager);
			bool flag2 = true;
			bool flag3 = false;
			foreach (object obj in xmlNodeList)
			{
				XmlNode xmlNode2 = (XmlNode)obj;
				XmlAttributeCollection attributes2 = xmlNode2.Attributes;
				string value3 = attributes2["Title"].Value;
				XmlNodeList xmlNodeList2 = xmlNode2.SelectNodes("u:Page", SPScenarioXmlConfiguration.XmlNamespaceManager);
				foreach (object obj2 in xmlNodeList2)
				{
					XmlNode xmlNode3 = (XmlNode)obj2;
					XmlAttributeCollection attributes3 = xmlNode3.Attributes;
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
						ULS.SendTraceTag(1920625773U, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.High, "Invalid Scenario: NextPageUrl, NextPageCallback and RedirectOnCompletionUrl are all missing for Page '{0}' in scenario xml file '{1}'.", new object[] { normalizedUrlValue, this.FileName });
						this.IsValid = false;
						string @string = SPResource.GetString("InvalidScenarioMissingElements", new object[] { "NextPageUrl", "NextPageCallback", "RedirectOnCompletionUrl", normalizedUrlValue });
						throw new SPException(SPResource.GetString("ScenarioXmlValidationErrors", new object[] { this.FileName, @string }));
					}
					if ((!string.IsNullOrEmpty(text) && !this.IsValidAdminPageUrl(text)) || (!string.IsNullOrEmpty(text3) && !this.IsValidAdminPageUrl(text3)) || !this.IsValidAdminPageUrl(normalizedUrlValue) || !this.IsValidAdminPageUrl(value4))
					{
						ULS.SendTraceTag(1920625774U, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.High, "Invalid Scenario: Scenario xml file '{0}' contains Urls for non-admin pages", new object[] { this.FileName });
						this.IsValid = false;
						string string2 = SPResource.GetString("InvalidScenarioInvalidPageUrls", new object[0]);
						throw new SPException(SPResource.GetString("ScenarioXmlValidationErrors", new object[] { this.FileName, string2 }));
					}
					if (spscenarioContext.StateExistsInScenario(normalizedUrlValue))
					{
						ULS.SendTraceTag(1920625775U, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.High, "Invalid Scenario: Page '{0}' appears multiple times in scenario xml file '{1}'. Not adding it to scenario context", new object[] { normalizedUrlValue, this.FileName });
					}
					else
					{
						SPScenarioStateType spscenarioStateType = SPScenarioStateType.Intermediate;
						if (string.IsNullOrEmpty(text) && string.IsNullOrEmpty(text2))
						{
							spscenarioStateType = SPScenarioStateType.End;
							flag3 = true;
						}
						else if (flag2)
						{
							spscenarioStateType = SPScenarioStateType.Start;
							flag2 = false;
						}
						SPScenarioState spscenarioState = new SPScenarioState(spscenarioContext, value3, normalizedUrlValue, text, text2, value4, text3, spscenarioStateType);
						spscenarioContext.ScenarioStates.Add(normalizedUrlValue, spscenarioState);
						if (!spscenarioContext.SectionTitles.Contains(value3))
						{
							spscenarioContext.SectionTitles.Add(value3);
						}
						if (spscenarioStateType == SPScenarioStateType.Start || flag2)
						{
							flag2 = false;
							spscenarioContext.ChangeState(normalizedUrlValue);
						}
					}
				}
			}
			if (!flag3)
			{
				ULS.SendTraceTag(1920625776U, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.High, "Invalid Scenario: No end state found in scenario xml file '{0}'.", new object[] { this.FileName });
				string string3 = SPResource.GetString("InvalidScenarioMissingEndState", new object[0]);
				throw new SPException(SPResource.GetString("ScenarioXmlValidationErrors", new object[] { this.FileName, string3 }));
			}
			return spscenarioContext;
		}

		// Token: 0x060066AB RID: 26283 RVA: 0x0030552C File Offset: 0x0030372C
		private void Load(string fileName, CultureInfo culture)
		{
			StringReader stringReader = null;
			XmlReader xmlReader = null;
			string text = null;
			this.FileName = fileName;
			new FileIOPermission(FileIOPermissionAccess.Read, this.FileName).Assert();
			try
			{
				new XmlDocument
				{
					XmlResolver = null
				}.Load(this.FileName);
				using (SPRequest requestNoAuth = SPFarm.RequestNoAuth)
				{
					text = requestNoAuth.LocalizeXml(this.FileName, null, null, (uint)culture.LCID, 15, null, null, null);
				}
			}
			catch (XmlException ex)
			{
				ULS.SendTraceTag(1920625777U, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.High, "Failed to load scenario configuration file {0}. The exception thrown was: {1}", new object[]
				{
					this.FileName,
					ex.ToString()
				});
				throw;
			}
			catch (SPException ex2)
			{
				if (ex2.InnerException != null)
				{
					ULS.SendTraceTag(1920625778U, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.High, "Failed to load scenario configuration file {0}. The exception thrown was: {1}. Inner Exception: {2}", new object[]
					{
						this.FileName,
						ex2.ToString(),
						ex2.InnerException.ToString()
					});
				}
				else
				{
					ULS.SendTraceTag(1920625779U, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.High, "Failed to load scenario configuration file {0}. The exception thrown was: {1}", new object[]
					{
						this.FileName,
						ex2.ToString()
					});
				}
				throw;
			}
			finally
			{
				CodeAccessPermission.RevertAssert();
			}
			try
			{
				stringReader = new StringReader(text);
				XmlReaderSettings xmlReaderSettings = new XmlReaderSettings();
				xmlReaderSettings.ValidationType = ValidationType.Schema;
				xmlReaderSettings.Schemas.Add("urn:Microsoft.SharePoint.Administration", SPScenarioXmlConfiguration.XsdXmlTextReader);
				this.m_ValidationErrors = new StringBuilder();
				xmlReaderSettings.ValidationEventHandler += this.ValidationCallBack;
				xmlReader = XmlReader.Create(stringReader, xmlReaderSettings);
				SPScenarioXmlConfiguration.ResourceStream.Seek(0L, SeekOrigin.Begin);
				SPScenarioXmlConfiguration.XsdXmlTextReader.ResetState();
				base.Load(xmlReader);
				if (this.ErrorCount != 0U)
				{
					ULS.SendTraceTag(1920625780U, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.High, "Scenario configuration file {0} failed validation", new object[] { this.FileName });
					throw new SPException(SPResource.GetString("ScenarioXmlValidationErrors", new object[] { this.FileName, this.m_ValidationErrors }));
				}
				this.IsValid = true;
			}
			catch (XmlException ex3)
			{
				ULS.SendTraceTag(1920625781U, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.High, "Failed to load scenario configuration file {0}. The exception thrown was: {1}", new object[]
				{
					this.FileName,
					ex3.ToString()
				});
				throw;
			}
			catch (XmlSchemaException ex4)
			{
				ULS.SendTraceTag(1920625782U, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.High, "Failed to validate the schema of scenario configuration file {0}. The exception thrown was: {1}", new object[]
				{
					this.FileName,
					ex4.ToString()
				});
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

		// Token: 0x060066AC RID: 26284 RVA: 0x00305884 File Offset: 0x00303A84
		private void ValidationCallBack(object sender, ValidationEventArgs args)
		{
			this.ErrorCount += 1U;
			ULS.SendTraceTag(1920625783U, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.High, "Validation error in scenario configuration file {0} : {1}", new object[] { this.FileName, args.Message });
			this.m_ValidationErrors.Append("\r\n");
			XmlSchemaException exception = args.Exception;
			if (exception != null)
			{
				ULS.SendTraceTag(1920625784U, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.High, "Line {0}, character {1}", new object[]
				{
					exception.LineNumber.ToString(CultureInfo.InvariantCulture),
					exception.LinePosition.ToString(CultureInfo.InvariantCulture)
				});
				this.m_ValidationErrors.Append(SPResource.GetString("ScenarioXmlValidationErrorMessage", new object[]
				{
					exception.Message,
					exception.LineNumber.ToString(CultureInfo.CurrentCulture),
					exception.LinePosition.ToString(CultureInfo.CurrentCulture)
				}));
				return;
			}
			this.m_ValidationErrors.Append(args.Message);
		}

		// Token: 0x060066AD RID: 26285 RVA: 0x003059A8 File Offset: 0x00303BA8
		private bool IsValidAdminPageUrl(string pageUrl)
		{
			bool flag = false;
			if (string.IsNullOrEmpty(pageUrl))
			{
				throw new ArgumentNullException();
			}
			try
			{
				new Uri(pageUrl, UriKind.Relative);
				flag = true;
			}
			catch (UriFormatException ex)
			{
				ULS.SendTraceTag(1920625785U, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.High, "PageUrl '{0}' is not a valid server relative url. Exception: {1}", new object[]
				{
					pageUrl,
					ex.ToString()
				});
			}
			return flag;
		}

		// Token: 0x04003D43 RID: 15683
		private const string NameSpacePrefix = "u";

		// Token: 0x04003D44 RID: 15684
		private const string NameSpaceUri = "urn:Microsoft.SharePoint.Administration";

		// Token: 0x04003D45 RID: 15685
		private const string SchemaName = "Microsoft.SharePoint.Administration.ScenarioXmlConfigurationSchema.xsd";

		// Token: 0x04003D46 RID: 15686
		private const string ScenarioXPath = "/u:Scenario";

		// Token: 0x04003D47 RID: 15687
		private const string SectionXPath = "u:Section";

		// Token: 0x04003D48 RID: 15688
		private const string PageXPath = "u:Page";

		// Token: 0x04003D49 RID: 15689
		private static object s_InitializationLock = null;

		// Token: 0x04003D4A RID: 15690
		private static Stream s_ResourceStream;

		// Token: 0x04003D4B RID: 15691
		private static XmlTextReader s_XsdTextReader;

		// Token: 0x04003D4C RID: 15692
		private static XmlNamespaceManager s_NamespaceManager;

		// Token: 0x04003D4D RID: 15693
		private string m_FileName;

		// Token: 0x04003D4E RID: 15694
		private uint m_ErrorCount;

		// Token: 0x04003D4F RID: 15695
		internal bool m_IsValid;

		// Token: 0x04003D50 RID: 15696
		internal StringBuilder m_ValidationErrors;
	}
}
