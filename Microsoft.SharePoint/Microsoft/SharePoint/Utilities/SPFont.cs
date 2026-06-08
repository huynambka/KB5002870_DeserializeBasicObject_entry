using System;
using System.Collections;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Globalization;
using System.IO;
using System.Security.Permissions;
using System.Xml;
using System.Xml.XPath;
using Microsoft.SharePoint.Client;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Library;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.Utilities
{
	// Token: 0x020021C2 RID: 8642
	[SubsetCallableType]
	[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	public sealed class SPFont
	{
		// Token: 0x170064F8 RID: 25848
		// (get) Token: 0x0601539E RID: 86942 RVA: 0x0082AAC1 File Offset: 0x00828CC1
		public string Name
		{
			get
			{
				return this.m_name;
			}
		}

		// Token: 0x170064F9 RID: 25849
		// (get) Token: 0x0601539F RID: 86943 RVA: 0x0082AAC9 File Offset: 0x00828CC9
		public string PreviewSlot1
		{
			get
			{
				return this.m_previewSlot1;
			}
		}

		// Token: 0x170064FA RID: 25850
		// (get) Token: 0x060153A0 RID: 86944 RVA: 0x0082AAD1 File Offset: 0x00828CD1
		public string PreviewSlot2
		{
			get
			{
				return this.m_previewSlot2;
			}
		}

		// Token: 0x170064FB RID: 25851
		// (get) Token: 0x060153A1 RID: 86945 RVA: 0x0082AAD9 File Offset: 0x00828CD9
		// (set) Token: 0x060153A2 RID: 86946 RVA: 0x0082AAE1 File Offset: 0x00828CE1
		public Dictionary<string, ThemeFont> FontSlots { get; private set; }

		// Token: 0x170064FC RID: 25852
		// (get) Token: 0x060153A3 RID: 86947 RVA: 0x0082AAEA File Offset: 0x00828CEA
		public string ServerRelativeUrl
		{
			get
			{
				if (this.m_spFile != null)
				{
					return this.m_spFile.ServerRelativeUrl;
				}
				return null;
			}
		}

		// Token: 0x060153A4 RID: 86948 RVA: 0x0082AB01 File Offset: 0x00828D01
		private SPFont()
		{
		}

		// Token: 0x060153A5 RID: 86949 RVA: 0x0082AB09 File Offset: 0x00828D09
		public static SPFont Open(SPFile file)
		{
			return SPFont.Open(file, false);
		}

		// Token: 0x060153A6 RID: 86950 RVA: 0x0082AB14 File Offset: 0x00828D14
		public static SPFont Open(SPFile file, bool readPublishedVersion)
		{
			SPFont spfont = null;
			if (file != null && file.Exists)
			{
				Stream stream = null;
				try
				{
					if (readPublishedVersion)
					{
						string text;
						string text2;
						stream = SPFile.GetFileStream(file.Web, SPResourcePath.FromDecodedUrlUnsafe(file.Url, false), SPFileLevel.Published, OpenBinaryFlags.OpenBinaryFlags_None, null, out text, out text2);
					}
					else
					{
						stream = file.OpenBinaryStream();
					}
					spfont = new SPFont();
					spfont.m_spFile = file;
					spfont.Initialize(stream);
				}
				finally
				{
					if (stream != null)
					{
						stream.Close();
					}
				}
			}
			return spfont;
		}

		// Token: 0x060153A7 RID: 86951 RVA: 0x0082AB8C File Offset: 0x00828D8C
		internal static SPFont OpenFromLayouts(string layoutsRelativePath)
		{
			SPFont spfont = null;
			if (string.IsNullOrEmpty(layoutsRelativePath))
			{
				throw new ArgumentNullException("layoutsRelativePath");
			}
			Stream stream = null;
			try
			{
				string currentGenericSetupPath = SPUtility.GetCurrentGenericSetupPath(Path.Combine("template\\layouts\\", layoutsRelativePath));
				if (!string.IsNullOrEmpty(currentGenericSetupPath))
				{
					stream = global::System.IO.File.Open(currentGenericSetupPath, FileMode.Open, FileAccess.Read, FileShare.Read);
					spfont = new SPFont();
					spfont.m_spFile = null;
					spfont.Initialize(stream);
				}
			}
			finally
			{
				if (stream != null)
				{
					stream.Close();
				}
			}
			return spfont;
		}

		// Token: 0x060153A8 RID: 86952 RVA: 0x0082AC04 File Offset: 0x00828E04
		private void Initialize(Stream stream)
		{
			try
			{
				this.m_xmlDocument = new XmlDocument();
				XmlReader xmlReader = XmlReader.Create(stream);
				this.m_xmlDocument.Load(xmlReader);
				this.m_navigator = this.m_xmlDocument.CreateNavigator();
				this.m_namespaces = new XmlNamespaceManager(this.m_navigator.NameTable);
				this.m_namespaces.AddNamespace("dml", "http://schemas.microsoft.com/sharepoint/");
				XPathNavigator xpathNavigator = this.m_navigator.SelectSingleNode("./dml:fontScheme/@name", this.m_namespaces);
				if (xpathNavigator == null)
				{
					throw new XmlException(SPResource.GetString(CultureInfo.CurrentUICulture, "MissingSPFontAttribute", new object[] { "name", "fontScheme" }));
				}
				this.m_name = xpathNavigator.Value;
				XPathNavigator xpathNavigator2 = this.m_navigator.SelectSingleNode("./dml:fontScheme/@previewSlot1", this.m_namespaces);
				if (xpathNavigator2 == null)
				{
					throw new XmlException(SPResource.GetString(CultureInfo.CurrentUICulture, "MissingSPFontAttribute", new object[] { "previewSlot1", "fontScheme" }));
				}
				this.m_previewSlot1 = xpathNavigator2.Value;
				XPathNavigator xpathNavigator3 = this.m_navigator.SelectSingleNode("./dml:fontScheme/@previewSlot2", this.m_namespaces);
				if (xpathNavigator3 == null)
				{
					throw new XmlException(SPResource.GetString(CultureInfo.CurrentUICulture, "MissingSPFontAttribute", new object[] { "previewSlot2", "fontScheme" }));
				}
				this.m_previewSlot2 = xpathNavigator3.Value;
				XPathNodeIterator xpathNodeIterator = this.m_navigator.Select("./dml:fontScheme/dml:fontSlots/dml:fontSlot", this.m_namespaces);
				this.FontSlots = new Dictionary<string, ThemeFont>(xpathNodeIterator.Count);
				foreach (object obj in xpathNodeIterator)
				{
					XPathNavigator xpathNavigator4 = (XPathNavigator)obj;
					this.FontSlots.Add(xpathNavigator4.SelectSingleNode("./@name", this.m_namespaces).Value, new ThemeFont(xpathNavigator4, this.m_namespaces, true));
				}
			}
			catch (XmlException ex)
			{
				ULS.SendExceptionTag(1407005U, ULSCat.msoulscat_WSS_General, ex, "Invalid font scheme XML", new object[0]);
				throw new SPException(SPResource.GetString(CultureInfo.CurrentUICulture, "InvalidSPFontXml", new object[0]), ex);
			}
		}

		// Token: 0x060153A9 RID: 86953 RVA: 0x0082AE74 File Offset: 0x00829074
		internal void SaveCopy(SPFolder folder)
		{
			if (folder == null)
			{
				throw new ArgumentNullException("folder");
			}
			if (!folder.Exists)
			{
				throw new FileNotFoundException();
			}
			if (this.m_spFile == null || !this.m_spFile.Exists)
			{
				throw new InvalidOperationException();
			}
			using (Stream stream = this.m_spFile.OpenBinaryStream())
			{
				folder.Files.Add("theme.spfont", stream, true);
			}
		}

		// Token: 0x060153AA RID: 86954 RVA: 0x0082AEF4 File Offset: 0x008290F4
		public ThemeFont GetFont(string slot)
		{
			if (string.IsNullOrEmpty(slot))
			{
				return null;
			}
			if (!this.FontSlots.ContainsKey(slot))
			{
				return null;
			}
			return this.FontSlots[slot];
		}

		// Token: 0x060153AB RID: 86955 RVA: 0x0082AF1C File Offset: 0x0082911C
		[SubsetCallableExcludeMember(SubsetCallableExcludeMemberType.ReadOnlyCollectionOfSPTypesParameter)]
		public static ReadOnlyCollection<SPFont> GetFontSchemesFromFolder(SPSite site, string strThemeFolder)
		{
			string themeGalleryUrl = ThmxTheme.GetThemeGalleryUrl(site);
			string text = (string.IsNullOrEmpty(strThemeFolder) ? themeGalleryUrl : (themeGalleryUrl + "/" + strThemeFolder));
			List<SPFont> fontSchemesFromFolder = SPFont.GetFontSchemesFromFolder(site.RootWeb, text);
			return fontSchemesFromFolder.AsReadOnly();
		}

		// Token: 0x060153AC RID: 86956 RVA: 0x0082AF5C File Offset: 0x0082915C
		private static List<SPFont> GetFontSchemesFromFolder(SPWeb themesWeb, string folderUrl)
		{
			List<SPFont> list = null;
			SPFolder folder = themesWeb.GetFolder(folderUrl);
			if (folder.Exists)
			{
				list = new List<SPFont>(folder.Files.Count);
				using (IEnumerator enumerator = folder.Files.GetEnumerator())
				{
					while (enumerator.MoveNext())
					{
						object obj = enumerator.Current;
						SPFile spfile = (SPFile)obj;
						if (spfile.ServerRelativeUrl.EndsWith(".spfont", StringComparison.OrdinalIgnoreCase))
						{
							try
							{
								SPFont spfont = SPFont.Open(spfile, true);
								list.Add(spfont);
							}
							catch (SPException ex)
							{
								ULS.SendTraceTag(1407006U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.High, "Failed to open font scheme file at: {0}, message: {1}.", new object[] { spfile.ServerRelativeUrl, ex.Message });
							}
						}
					}
					return list;
				}
			}
			throw new ArgumentException("Unable to find an SPFolder at folderUrl: " + folderUrl);
		}

		// Token: 0x0400DC75 RID: 56437
		internal const string OutputFilename = "theme.spfont";

		// Token: 0x0400DC76 RID: 56438
		private const string XPName = "./dml:fontScheme/@name";

		// Token: 0x0400DC77 RID: 56439
		private const string XPPreviewSlot1 = "./dml:fontScheme/@previewSlot1";

		// Token: 0x0400DC78 RID: 56440
		private const string XPPreviewSlot2 = "./dml:fontScheme/@previewSlot2";

		// Token: 0x0400DC79 RID: 56441
		private const string XPFontSlot = "./dml:fontScheme/dml:fontSlots/dml:fontSlot";

		// Token: 0x0400DC7A RID: 56442
		private const string XPNameAttribute = "./@name";

		// Token: 0x0400DC7B RID: 56443
		private const string XPValAttribute = "./@val";

		// Token: 0x0400DC7C RID: 56444
		private SPFile m_spFile;

		// Token: 0x0400DC7D RID: 56445
		private XmlDocument m_xmlDocument;

		// Token: 0x0400DC7E RID: 56446
		private XmlNamespaceManager m_namespaces;

		// Token: 0x0400DC7F RID: 56447
		private XPathNavigator m_navigator;

		// Token: 0x0400DC80 RID: 56448
		private string m_name;

		// Token: 0x0400DC81 RID: 56449
		private string m_previewSlot1;

		// Token: 0x0400DC82 RID: 56450
		private string m_previewSlot2;
	}
}
