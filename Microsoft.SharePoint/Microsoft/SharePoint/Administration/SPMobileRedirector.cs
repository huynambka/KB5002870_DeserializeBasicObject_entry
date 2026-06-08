using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Security.Permissions;
using System.Web;
using System.Web.Mobile;
using System.Xml;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.Administration
{
	// Token: 0x0200094E RID: 2382
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	internal sealed class SPMobileRedirector
	{
		// Token: 0x17001BEC RID: 7148
		// (get) Token: 0x060062CC RID: 25292 RVA: 0x002E6C68 File Offset: 0x002E4E68
		internal string QueryId
		{
			get
			{
				return this.m_queryId;
			}
		}

		// Token: 0x17001BED RID: 7149
		// (get) Token: 0x060062CD RID: 25293 RVA: 0x002E6C70 File Offset: 0x002E4E70
		internal bool AppendSourceUrl
		{
			get
			{
				return this.m_appendSourceUrl;
			}
		}

		// Token: 0x17001BEE RID: 7150
		// (get) Token: 0x060062CE RID: 25294 RVA: 0x002E6C78 File Offset: 0x002E4E78
		internal string FilePath
		{
			get
			{
				return this.m_filePath;
			}
		}

		// Token: 0x17001BEF RID: 7151
		// (get) Token: 0x060062CF RID: 25295 RVA: 0x002E6C80 File Offset: 0x002E4E80
		internal string FileExtension
		{
			get
			{
				return this.m_fileExtension;
			}
		}

		// Token: 0x17001BF0 RID: 7152
		// (get) Token: 0x060062D0 RID: 25296 RVA: 0x002E6C88 File Offset: 0x002E4E88
		public Guid FeatureId
		{
			get
			{
				return this.m_featureId;
			}
		}

		// Token: 0x060062D1 RID: 25297 RVA: 0x002E6C90 File Offset: 0x002E4E90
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

		// Token: 0x060062D2 RID: 25298 RVA: 0x002E6CD4 File Offset: 0x002E4ED4
		internal static void TryToUpdateValue(XmlNode node, string name, ref string inputToUpdate)
		{
			string value = SPMobileRedirector.GetValue(node, name);
			if (value != null)
			{
				inputToUpdate = value;
			}
		}

		// Token: 0x060062D3 RID: 25299 RVA: 0x002E6CF0 File Offset: 0x002E4EF0
		public SPMobileRedirector(string fileExtension, string filePath, string featureId, string queryId, string appendSourceUrl)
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
			this.m_queryId = queryId;
			this.m_filePath = filePath;
			if (!bool.TryParse(appendSourceUrl, out this.m_appendSourceUrl))
			{
				this.m_appendSourceUrl = false;
			}
		}

		// Token: 0x060062D4 RID: 25300 RVA: 0x002E6D9C File Offset: 0x002E4F9C
		internal static bool ReadMobileRedirectionSetting(string filepath, ref Dictionary<string, SPMobileRedirector> mobilePages)
		{
			if (string.IsNullOrEmpty(filepath) || mobilePages == null)
			{
				return false;
			}
			XmlDocument xmlDocument = SPMobileRedirector.LoadMobileDocViewerXml(filepath);
			foreach (object obj in xmlDocument.DocumentElement)
			{
				XmlNode xmlNode = (XmlNode)obj;
				string text = null;
				string text2 = null;
				string text3 = null;
				string text4 = null;
				string text5 = null;
				if (xmlNode != null && xmlNode.Attributes != null && xmlNode.Attributes.Count > 0 && xmlNode.Name == "MobilePage")
				{
					text = SPMobileRedirector.GetValue(xmlNode, "Name");
					text5 = SPMobileRedirector.GetValue(xmlNode, "FilePath");
					text2 = SPMobileRedirector.GetValue(xmlNode, "FeatureId");
					text3 = SPMobileRedirector.GetValue(xmlNode, "QueryId");
					text4 = SPMobileRedirector.GetValue(xmlNode, "AppendSourceUrl");
					foreach (object obj2 in xmlNode.ChildNodes)
					{
						XmlNode xmlNode2 = (XmlNode)obj2;
						if (xmlNode2 != null && xmlNode2.Name == "BrowserCondition")
						{
							string value = SPMobileRedirector.GetValue(xmlNode2, "Id");
							string value2 = SPMobileRedirector.GetValue(xmlNode2, "Value");
							if (!string.IsNullOrEmpty(value) && value2 != null)
							{
								HttpRequest httpRequest = ((HttpContext.Current != null) ? HttpContext.Current.Request : null);
								MobileCapabilities mobileCapabilities = ((httpRequest != null) ? (httpRequest.Browser as MobileCapabilities) : null);
								if (mobileCapabilities != null)
								{
									string text6 = mobileCapabilities[value];
									if (!SPUtility.StsCompareStrings(value2, text6))
									{
										continue;
									}
								}
								XmlNode firstChild = xmlNode2.FirstChild;
								if (firstChild != null && firstChild.Name == "Override")
								{
									SPMobileRedirector.TryToUpdateValue(firstChild, "QueryId", ref text3);
									SPMobileRedirector.TryToUpdateValue(firstChild, "AppendSourceUrl", ref text4);
									SPMobileRedirector.TryToUpdateValue(firstChild, "FilePath", ref text5);
								}
							}
						}
					}
					SPMobileRedirector spmobileRedirector = new SPMobileRedirector(text, text5, text2, text3, text4);
					try
					{
						mobilePages.Add(text, spmobileRedirector);
					}
					catch (ArgumentException)
					{
						if (mobilePages.Remove(text))
						{
							mobilePages.Add(text, spmobileRedirector);
						}
					}
				}
			}
			return true;
		}

		// Token: 0x060062D5 RID: 25301 RVA: 0x002E7020 File Offset: 0x002E5220
		internal static bool TryToReadMoreMobileRedirectionSetting(string extrafiledirectory, string extrafilenames, ref Dictionary<string, SPMobileRedirector> mobilePages)
		{
			if (string.IsNullOrEmpty(extrafiledirectory) || string.IsNullOrEmpty(extrafilenames) || mobilePages == null)
			{
				return false;
			}
			string[] files = Directory.GetFiles(extrafiledirectory, extrafilenames);
			foreach (string text in files)
			{
				SPMobileRedirector.ReadMobileRedirectionSetting(text, ref mobilePages);
			}
			return true;
		}

		// Token: 0x060062D6 RID: 25302 RVA: 0x002E7068 File Offset: 0x002E5268
		internal static Dictionary<string, SPMobileRedirector> InitializePluggableMobilePages()
		{
			Dictionary<string, SPMobileRedirector> dictionary = new Dictionary<string, SPMobileRedirector>(StringComparer.OrdinalIgnoreCase);
			string text = SPUtility.GetRootSetupPath(SPWebApplication.WEB_CONFIG_PATH) + "\\mredirection.xml";
			SPMobileRedirector.ReadMobileRedirectionSetting(text, ref dictionary);
			string rootSetupPath = SPUtility.GetRootSetupPath(SPWebApplication.WEB_CONFIG_PATH);
			SPMobileRedirector.TryToReadMoreMobileRedirectionSetting(rootSetupPath, "mredirection_*.xml", ref dictionary);
			return dictionary;
		}

		// Token: 0x060062D7 RID: 25303 RVA: 0x002E7104 File Offset: 0x002E5304
		private static XmlDocument LoadMobileDocViewerXml(string filepath)
		{
			XmlDocument xmlDoc = new XmlDocument();
			SecurityContext.RunAsProcess(delegate
			{
				using (FileStream fileStream = File.OpenRead(filepath))
				{
					xmlDoc.Load(fileStream);
				}
			});
			return xmlDoc;
		}

		// Token: 0x04003B18 RID: 15128
		private const string TAG_MobilePage = "MobilePage";

		// Token: 0x04003B19 RID: 15129
		private const string TAG_BrowserCondition = "BrowserCondition";

		// Token: 0x04003B1A RID: 15130
		private const string TAG_Override = "Override";

		// Token: 0x04003B1B RID: 15131
		private const string ATTR_Name = "Name";

		// Token: 0x04003B1C RID: 15132
		private const string ATTR_FeatureId = "FeatureId";

		// Token: 0x04003B1D RID: 15133
		private const string ATTR_QueryId = "QueryId";

		// Token: 0x04003B1E RID: 15134
		private const string ATTR_AppendSourceUrl = "AppendSourceUrl";

		// Token: 0x04003B1F RID: 15135
		private const string ATTR_Id = "Id";

		// Token: 0x04003B20 RID: 15136
		private const string ATTR_Value = "Value";

		// Token: 0x04003B21 RID: 15137
		private const string ATTR_FilePath = "FilePath";

		// Token: 0x04003B22 RID: 15138
		private const string MobilePageSetting = "mredirection.xml";

		// Token: 0x04003B23 RID: 15139
		private const string ExtraDocumentViewSettings = "mredirection_*.xml";

		// Token: 0x04003B24 RID: 15140
		private bool m_appendSourceUrl;

		// Token: 0x04003B25 RID: 15141
		private string m_fileExtension = string.Empty;

		// Token: 0x04003B26 RID: 15142
		private Guid m_featureId = Guid.Empty;

		// Token: 0x04003B27 RID: 15143
		private string m_queryId = string.Empty;

		// Token: 0x04003B28 RID: 15144
		private string m_filePath = string.Empty;
	}
}
