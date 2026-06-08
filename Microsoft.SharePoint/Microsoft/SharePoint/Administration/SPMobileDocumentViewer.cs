using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Security.Permissions;
using System.Web;
using System.Xml;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.Administration
{
	// Token: 0x0200094D RID: 2381
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	public sealed class SPMobileDocumentViewer
	{
		// Token: 0x17001BE7 RID: 7143
		// (get) Token: 0x060062C0 RID: 25280 RVA: 0x002E6793 File Offset: 0x002E4993
		internal string QueryId
		{
			get
			{
				return this.m_queryId;
			}
		}

		// Token: 0x17001BE8 RID: 7144
		// (get) Token: 0x060062C1 RID: 25281 RVA: 0x002E679B File Offset: 0x002E499B
		internal bool AppendSourceUrl
		{
			get
			{
				return this.m_appendSourceUrl;
			}
		}

		// Token: 0x17001BE9 RID: 7145
		// (get) Token: 0x060062C2 RID: 25282 RVA: 0x002E67A3 File Offset: 0x002E49A3
		internal string FilePath
		{
			get
			{
				return this.m_filePath;
			}
		}

		// Token: 0x17001BEA RID: 7146
		// (get) Token: 0x060062C3 RID: 25283 RVA: 0x002E67AB File Offset: 0x002E49AB
		internal string FileExtension
		{
			get
			{
				return this.m_fileExtension;
			}
		}

		// Token: 0x17001BEB RID: 7147
		// (get) Token: 0x060062C4 RID: 25284 RVA: 0x002E67B3 File Offset: 0x002E49B3
		public Guid FeatureId
		{
			get
			{
				return this.m_featureId;
			}
		}

		// Token: 0x060062C5 RID: 25285 RVA: 0x002E67BC File Offset: 0x002E49BC
		internal static string GetValue(XmlNode node, string name)
		{
			string text = null;
			if (node == null || string.IsNullOrEmpty(name))
			{
				return text;
			}
			try
			{
				text = node.Attributes[name].Value;
			}
			catch (NullReferenceException)
			{
			}
			return text;
		}

		// Token: 0x060062C6 RID: 25286 RVA: 0x002E6800 File Offset: 0x002E4A00
		internal static void TryToUpdateValue(XmlNode node, string name, ref string inputToUpdate)
		{
			string value = SPMobileDocumentViewer.GetValue(node, name);
			if (value != null)
			{
				inputToUpdate = value;
			}
		}

		// Token: 0x060062C7 RID: 25287 RVA: 0x002E681C File Offset: 0x002E4A1C
		public SPMobileDocumentViewer(string fileExtension, string filePath, string featureId, string queryid, string appendsourceurl)
		{
			if (fileExtension == null)
			{
				throw new ArgumentNullException("fileExtension");
			}
			if (filePath == null)
			{
				throw new ArgumentNullException("filePath");
			}
			this.m_fileExtension = fileExtension.ToUpper(CultureInfo.InvariantCulture);
			this.m_featureId = (string.IsNullOrEmpty(featureId) ? Guid.Empty : new Guid(featureId));
			this.m_queryId = queryid;
			this.m_filePath = filePath;
			if (!bool.TryParse(appendsourceurl, out this.m_appendSourceUrl))
			{
				this.m_appendSourceUrl = false;
			}
		}

		// Token: 0x060062C8 RID: 25288 RVA: 0x002E68C8 File Offset: 0x002E4AC8
		internal static bool ReadMobileRedirectionSetting(string filepath, ref Dictionary<string, SPMobileDocumentViewer> mobileViewers)
		{
			if (string.IsNullOrEmpty(filepath) || mobileViewers == null)
			{
				return false;
			}
			XmlDocument xmlDocument = SPMobileDocumentViewer.LoadMobileDocViewerXml(filepath);
			foreach (object obj in xmlDocument.DocumentElement)
			{
				XmlNode xmlNode = (XmlNode)obj;
				string text = null;
				string text2 = null;
				string text3 = null;
				string text4 = null;
				string text5 = null;
				if (xmlNode != null && xmlNode.Attributes != null && xmlNode.Attributes.Count > 0 && xmlNode.Name == "MobileDocViewer")
				{
					text = SPMobileDocumentViewer.GetValue(xmlNode, "Name");
					text5 = SPMobileDocumentViewer.GetValue(xmlNode, "FilePath");
					text2 = SPMobileDocumentViewer.GetValue(xmlNode, "FeatureId");
					text3 = SPMobileDocumentViewer.GetValue(xmlNode, "QueryId");
					text4 = SPMobileDocumentViewer.GetValue(xmlNode, "AppendSourceUrl");
					foreach (object obj2 in xmlNode.ChildNodes)
					{
						XmlNode xmlNode2 = (XmlNode)obj2;
						if (xmlNode2 != null && xmlNode2.Name == "BrowserCondition")
						{
							string value = SPMobileDocumentViewer.GetValue(xmlNode2, "Id");
							string value2 = SPMobileDocumentViewer.GetValue(xmlNode2, "Value");
							if (!string.IsNullOrEmpty(value) && value2 != null)
							{
								HttpRequest httpRequest = ((HttpContext.Current != null) ? HttpContext.Current.Request : null);
								HttpBrowserCapabilities httpBrowserCapabilities = ((httpRequest != null) ? httpRequest.Browser : null);
								if (httpBrowserCapabilities != null)
								{
									string text6 = httpBrowserCapabilities[value];
									if (!SPUtility.StsCompareStrings(value2, text6))
									{
										continue;
									}
								}
								XmlNode firstChild = xmlNode2.FirstChild;
								if (firstChild != null && firstChild.Name == "Override")
								{
									SPMobileDocumentViewer.TryToUpdateValue(firstChild, "QueryId", ref text3);
									SPMobileDocumentViewer.TryToUpdateValue(firstChild, "AppendSourceUrl", ref text4);
									SPMobileDocumentViewer.TryToUpdateValue(firstChild, "FilePath", ref text5);
								}
							}
						}
					}
					SPMobileDocumentViewer spmobileDocumentViewer = new SPMobileDocumentViewer(text, text5, text2, text3, text4);
					try
					{
						mobileViewers.Add(text, spmobileDocumentViewer);
					}
					catch (ArgumentException)
					{
						if (mobileViewers.Remove(text))
						{
							mobileViewers.Add(text, spmobileDocumentViewer);
						}
					}
				}
			}
			return true;
		}

		// Token: 0x060062C9 RID: 25289 RVA: 0x002E6B48 File Offset: 0x002E4D48
		internal static bool TryToReadMoreMobileRedirectionSetting(string extrafiledirectory, string extrafilenames, ref Dictionary<string, SPMobileDocumentViewer> mobileViewers)
		{
			if (string.IsNullOrEmpty(extrafiledirectory) || string.IsNullOrEmpty(extrafilenames) || mobileViewers == null)
			{
				return false;
			}
			string[] files = Directory.GetFiles(extrafiledirectory, extrafilenames);
			foreach (string text in files)
			{
				SPMobileDocumentViewer.ReadMobileRedirectionSetting(text, ref mobileViewers);
			}
			return true;
		}

		// Token: 0x060062CA RID: 25290 RVA: 0x002E6B90 File Offset: 0x002E4D90
		internal static Dictionary<string, SPMobileDocumentViewer> InitializePluggableMobileViewers()
		{
			Dictionary<string, SPMobileDocumentViewer> dictionary = new Dictionary<string, SPMobileDocumentViewer>(StringComparer.OrdinalIgnoreCase);
			string text = SPUtility.GetRootSetupPath(SPWebApplication.WEB_CONFIG_PATH) + "\\mdocview.xml";
			SPMobileDocumentViewer.ReadMobileRedirectionSetting(text, ref dictionary);
			string rootSetupPath = SPUtility.GetRootSetupPath(SPWebApplication.WEB_CONFIG_PATH);
			SPMobileDocumentViewer.TryToReadMoreMobileRedirectionSetting(rootSetupPath, "mdocview_*.xml", ref dictionary);
			return dictionary;
		}

		// Token: 0x060062CB RID: 25291 RVA: 0x002E6C2C File Offset: 0x002E4E2C
		private static XmlDocument LoadMobileDocViewerXml(string filepath)
		{
			XmlDocument xd = new XmlDocument();
			SecurityContext.RunAsProcess(delegate
			{
				using (FileStream fileStream = File.OpenRead(filepath))
				{
					xd.Load(fileStream);
				}
			});
			return xd;
		}

		// Token: 0x04003B07 RID: 15111
		private const string TAG_MobileDocViewer = "MobileDocViewer";

		// Token: 0x04003B08 RID: 15112
		private const string TAG_BrowserCondition = "BrowserCondition";

		// Token: 0x04003B09 RID: 15113
		private const string TAG_Override = "Override";

		// Token: 0x04003B0A RID: 15114
		private const string ATTR_Name = "Name";

		// Token: 0x04003B0B RID: 15115
		private const string ATTR_FeatureId = "FeatureId";

		// Token: 0x04003B0C RID: 15116
		private const string ATTR_QueryId = "QueryId";

		// Token: 0x04003B0D RID: 15117
		private const string ATTR_AppendSourceUrl = "AppendSourceUrl";

		// Token: 0x04003B0E RID: 15118
		private const string ATTR_Id = "Id";

		// Token: 0x04003B0F RID: 15119
		private const string ATTR_Value = "Value";

		// Token: 0x04003B10 RID: 15120
		private const string ATTR_FilePath = "FilePath";

		// Token: 0x04003B11 RID: 15121
		private const string DocumentViewSetting = "mdocview.xml";

		// Token: 0x04003B12 RID: 15122
		private const string ExtraDocumentViewSettings = "mdocview_*.xml";

		// Token: 0x04003B13 RID: 15123
		private string m_fileExtension = string.Empty;

		// Token: 0x04003B14 RID: 15124
		private Guid m_featureId = Guid.Empty;

		// Token: 0x04003B15 RID: 15125
		private string m_queryId = string.Empty;

		// Token: 0x04003B16 RID: 15126
		private bool m_appendSourceUrl;

		// Token: 0x04003B17 RID: 15127
		private string m_filePath = string.Empty;
	}
}
