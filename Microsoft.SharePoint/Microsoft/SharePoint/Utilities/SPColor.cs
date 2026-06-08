using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Drawing;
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
	// Token: 0x020021C1 RID: 8641
	[SubsetCallableType]
	[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	public sealed class SPColor
	{
		// Token: 0x170064F0 RID: 25840
		// (get) Token: 0x06015386 RID: 86918 RVA: 0x0082A03E File Offset: 0x0082823E
		// (set) Token: 0x06015387 RID: 86919 RVA: 0x0082A046 File Offset: 0x00828246
		public Dictionary<string, ThemeColor> Colors { get; private set; }

		// Token: 0x170064F1 RID: 25841
		// (get) Token: 0x06015388 RID: 86920 RVA: 0x0082A04F File Offset: 0x0082824F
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

		// Token: 0x170064F2 RID: 25842
		// (get) Token: 0x06015389 RID: 86921 RVA: 0x0082A066 File Offset: 0x00828266
		internal string Name
		{
			get
			{
				return this.m_name;
			}
		}

		// Token: 0x170064F3 RID: 25843
		// (get) Token: 0x0601538A RID: 86922 RVA: 0x0082A06E File Offset: 0x0082826E
		// (set) Token: 0x0601538B RID: 86923 RVA: 0x0082A076 File Offset: 0x00828276
		internal bool IsInverted { get; private set; }

		// Token: 0x170064F4 RID: 25844
		// (get) Token: 0x0601538C RID: 86924 RVA: 0x0082A07F File Offset: 0x0082827F
		public string PreviewSlot1
		{
			get
			{
				return this.m_previewSlot1;
			}
		}

		// Token: 0x170064F5 RID: 25845
		// (get) Token: 0x0601538D RID: 86925 RVA: 0x0082A087 File Offset: 0x00828287
		public string PreviewSlot2
		{
			get
			{
				return this.m_previewSlot2;
			}
		}

		// Token: 0x170064F6 RID: 25846
		// (get) Token: 0x0601538E RID: 86926 RVA: 0x0082A08F File Offset: 0x0082828F
		public string PreviewSlot3
		{
			get
			{
				return this.m_previewSlot3;
			}
		}

		// Token: 0x170064F7 RID: 25847
		// (get) Token: 0x0601538F RID: 86927 RVA: 0x0082A098 File Offset: 0x00828298
		public string AccessibleDescription
		{
			get
			{
				return SPResource.GetString(CultureInfo.CurrentUICulture, "AccessibleSPColorDescription", new object[]
				{
					this.GetThemePreviewSlotColorName(this.PreviewSlot1, "previewSlot1"),
					this.GetThemePreviewSlotColorName(this.PreviewSlot2, "previewSlot2"),
					this.GetThemePreviewSlotColorName(this.PreviewSlot3, "previewSlot3")
				});
			}
		}

		// Token: 0x06015390 RID: 86928 RVA: 0x0082A0F8 File Offset: 0x008282F8
		private SPColor()
		{
		}

		// Token: 0x06015391 RID: 86929 RVA: 0x0082A100 File Offset: 0x00828300
		public static SPColor Open(SPFile file)
		{
			return SPColor.Open(file, false);
		}

		// Token: 0x06015392 RID: 86930 RVA: 0x0082A10C File Offset: 0x0082830C
		public static SPColor Open(SPFile file, bool readPublishedVersion)
		{
			SPColor spcolor = null;
			if (file != null && file.Exists)
			{
				Stream stream = null;
				try
				{
					if (readPublishedVersion)
					{
						string text;
						string text2;
						stream = SPFile.GetFileStream(file.Web, file.Path, SPFileLevel.Published, OpenBinaryFlags.OpenBinaryFlags_None, null, out text, out text2);
					}
					else
					{
						stream = file.OpenBinaryStream();
					}
					if (stream == null)
					{
						return null;
					}
					spcolor = new SPColor();
					spcolor.m_spFile = file;
					spcolor.Initialize(stream);
				}
				finally
				{
					if (stream != null)
					{
						stream.Close();
					}
				}
				return spcolor;
			}
			return spcolor;
		}

		// Token: 0x06015393 RID: 86931 RVA: 0x0082A18C File Offset: 0x0082838C
		internal static SPColor OpenFromLayouts(string layoutsRelativePath)
		{
			SPColor spcolor = null;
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
					spcolor = new SPColor();
					spcolor.m_spFile = null;
					spcolor.Initialize(stream);
				}
			}
			finally
			{
				if (stream != null)
				{
					stream.Close();
				}
			}
			return spcolor;
		}

		// Token: 0x06015394 RID: 86932 RVA: 0x0082A204 File Offset: 0x00828404
		internal static SPColor FromColors(string paletteName, Dictionary<string, ThemeColor> colors, bool isInverted = false)
		{
			return new SPColor
			{
				Colors = colors,
				IsInverted = isInverted,
				m_name = paletteName,
				m_fromColorMap = true
			};
		}

		// Token: 0x06015395 RID: 86933 RVA: 0x0082A234 File Offset: 0x00828434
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
				XPathNavigator xpathNavigator = this.m_navigator.SelectSingleNode("./dml:colorPalette/@isInverted", this.m_namespaces);
				if (xpathNavigator == null)
				{
					this.IsInverted = false;
				}
				else
				{
					this.IsInverted = xpathNavigator.Value.Equals("true", StringComparison.OrdinalIgnoreCase);
				}
				XPathNavigator xpathNavigator2 = this.m_navigator.SelectSingleNode("./dml:colorPalette/@previewSlot1", this.m_namespaces);
				if (xpathNavigator2 == null)
				{
					throw new XmlException(SPResource.GetString(CultureInfo.CurrentUICulture, "MissingSPColorAttribute", new object[] { "previewSlot1", "colorPalette" }));
				}
				this.m_previewSlot1 = xpathNavigator2.Value;
				XPathNavigator xpathNavigator3 = this.m_navigator.SelectSingleNode("./dml:colorPalette/@previewSlot2", this.m_namespaces);
				if (xpathNavigator3 == null)
				{
					throw new XmlException(SPResource.GetString(CultureInfo.CurrentUICulture, "MissingSPColorAttribute", new object[] { "previewSlot2", "colorPalette" }));
				}
				this.m_previewSlot2 = xpathNavigator3.Value;
				XPathNavigator xpathNavigator4 = this.m_navigator.SelectSingleNode("./dml:colorPalette/@previewSlot3", this.m_namespaces);
				if (xpathNavigator4 == null)
				{
					throw new XmlException(SPResource.GetString(CultureInfo.CurrentUICulture, "MissingSPColorAttribute", new object[] { "previewSlot3", "colorPalette" }));
				}
				this.m_previewSlot3 = xpathNavigator4.Value;
				XPathNodeIterator xpathNodeIterator = this.m_navigator.Select("./dml:colorPalette/dml:color", this.m_namespaces);
				this.Colors = new Dictionary<string, ThemeColor>(xpathNodeIterator.Count);
				foreach (object obj in xpathNodeIterator)
				{
					XPathNavigator xpathNavigator5 = (XPathNavigator)obj;
					string value = xpathNavigator5.SelectSingleNode("./@name", this.m_namespaces).Value;
					string value2 = xpathNavigator5.SelectSingleNode("./@value", this.m_namespaces).Value;
					if (this.Colors.ContainsKey(value))
					{
						ULS.SendTraceTag(1669329U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.High, "A color node with name \"{0}\" already exists in this SPColor file", new object[] { value });
						throw new SPException(SPResource.GetString(CultureInfo.CurrentUICulture, "InvalidSPColorXml", new object[0]));
					}
					this.Colors.Add(value, new ThemeColor(value2));
				}
			}
			catch (XmlException ex)
			{
				ULS.SendExceptionTag(1669330U, ULSCat.msoulscat_WSS_General, ex, "Invalid color scheme XML", new object[0]);
				throw new SPException(SPResource.GetString(CultureInfo.CurrentUICulture, "InvalidSPColorXml", new object[0]), ex);
			}
		}

		// Token: 0x06015396 RID: 86934 RVA: 0x0082A550 File Offset: 0x00828750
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
			if (!this.m_fromColorMap)
			{
				if (this.m_spFile == null || !this.m_spFile.Exists)
				{
					throw new InvalidOperationException();
				}
				using (Stream stream = this.m_spFile.OpenBinaryStream())
				{
					folder.Files.Add("theme.spcolor", stream, true);
					return;
				}
			}
			this.SaveGeneratedXml(folder);
		}

		// Token: 0x06015397 RID: 86935 RVA: 0x0082A5E0 File Offset: 0x008287E0
		private void SaveGeneratedXml(SPFolder folder)
		{
			if (this.Colors == null || this.Colors.Count == 0)
			{
				throw new InvalidOperationException();
			}
			using (MemoryStream memoryStream = new MemoryStream())
			{
				XmlWriter xmlWriter = null;
				try
				{
					xmlWriter = XmlWriter.Create(memoryStream, new XmlWriterSettings
					{
						Indent = true,
						NewLineOnAttributes = false
					});
					xmlWriter.WriteStartElement("s", "colorPalette", "http://schemas.microsoft.com/sharepoint/");
					xmlWriter.WriteAttributeString("isInverted", this.IsInverted ? "true" : "false");
					xmlWriter.WriteAttributeString("previewSlot1", "BackgroundOverlay");
					xmlWriter.WriteAttributeString("previewSlot2", "BodyText");
					xmlWriter.WriteAttributeString("previewSlot3", "AccentText");
					xmlWriter.WriteAttributeString("xmlns", "s", null, "http://schemas.microsoft.com/sharepoint/");
					foreach (KeyValuePair<string, ThemeColor> keyValuePair in this.Colors)
					{
						string text = ThemingColors.GetARGBFromColor(keyValuePair.Value.DefaultColor).Substring(1);
						xmlWriter.WriteStartElement("s", "color", "http://schemas.microsoft.com/sharepoint/");
						xmlWriter.WriteAttributeString("name", keyValuePair.Key);
						xmlWriter.WriteAttributeString("value", text);
						xmlWriter.WriteEndElement();
					}
					xmlWriter.WriteEndElement();
					xmlWriter.Flush();
				}
				finally
				{
					if (xmlWriter != null)
					{
						xmlWriter.Close();
					}
				}
				folder.Files.Add("theme.spcolor", memoryStream, true);
			}
		}

		// Token: 0x06015398 RID: 86936 RVA: 0x0082A7AC File Offset: 0x008289AC
		private ThemeColor GetColor(string slot)
		{
			if (string.IsNullOrEmpty(slot))
			{
				return null;
			}
			if (!this.Colors.ContainsKey(slot))
			{
				return null;
			}
			return this.Colors[slot];
		}

		// Token: 0x06015399 RID: 86937 RVA: 0x0082A7D4 File Offset: 0x008289D4
		public Color? GetColorShadeByName(string name, bool fixContrast)
		{
			if (name == null)
			{
				throw new ArgumentNullException("name");
			}
			string[] array = name.Split(new char[] { '-' });
			string text = array[0];
			int num = 0;
			if (array.Length > 1)
			{
				num = ThemingColors.GetShadeIndexFromShadeName(array[1]);
			}
			ThemeColor color = this.GetColor(text);
			if (color == null)
			{
				return null;
			}
			if (fixContrast && this.IsInverted && num != 0)
			{
				return new Color?(color.Shades[color.Shades.Count - num]);
			}
			return new Color?(color.Shades[num]);
		}

		// Token: 0x0601539A RID: 86938 RVA: 0x0082A870 File Offset: 0x00828A70
		[SubsetCallableExcludeMember(SubsetCallableExcludeMemberType.ReadOnlyCollectionOfSPTypesParameter)]
		public static ReadOnlyCollection<SPColor> GetColorPalettesFromFolder(SPSite site, string strThemeFolder, bool recursive)
		{
			string themeGalleryUrl = ThmxTheme.GetThemeGalleryUrl(site);
			string text = (string.IsNullOrEmpty(strThemeFolder) ? themeGalleryUrl : (themeGalleryUrl + "/" + strThemeFolder));
			List<SPColor> colorPalettesFromFolder = SPColor.GetColorPalettesFromFolder(site.RootWeb, text, recursive);
			return colorPalettesFromFolder.AsReadOnly();
		}

		// Token: 0x0601539B RID: 86939 RVA: 0x0082A8B0 File Offset: 0x00828AB0
		private static List<SPColor> GetColorPalettesFromFolder(SPWeb themesWeb, string folderUrl, bool recursive)
		{
			SPFolder folder = themesWeb.GetFolder(folderUrl);
			if (folder.Exists)
			{
				List<SPColor> list = new List<SPColor>(folder.Files.Count);
				SPColor.AddColorPalettes(folder, list, recursive);
				return list;
			}
			throw new ArgumentException("Unable to find an SPFolder at folderUrl: " + folderUrl);
		}

		// Token: 0x0601539C RID: 86940 RVA: 0x0082A8FC File Offset: 0x00828AFC
		private static void AddColorPalettes(SPFolder colorPalettesFolder, List<SPColor> colorPalettes, bool recursive)
		{
			foreach (object obj in colorPalettesFolder.Files)
			{
				SPFile spfile = (SPFile)obj;
				if (spfile.ServerRelativeUrl.EndsWith(".spcolor", StringComparison.OrdinalIgnoreCase))
				{
					try
					{
						SPColor spcolor = SPColor.Open(spfile, true);
						colorPalettes.Add(spcolor);
					}
					catch (SPException ex)
					{
						ULS.SendTraceTag(1669331U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.High, "Failed to open color palette file at: {0}, message: {1}.", new object[] { spfile.ServerRelativeUrl, ex.Message });
					}
					catch (ArgumentException ex2)
					{
						ULS.SendTraceTag(4522496U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.High, "ArgumentException when opening color palette file at: {0}, message: {1}.", new object[] { spfile.ServerRelativeUrl, ex2.Message });
					}
				}
			}
			if (recursive)
			{
				foreach (object obj2 in colorPalettesFolder.SubFolders)
				{
					SPFolder spfolder = (SPFolder)obj2;
					SPColor.AddColorPalettes(spfolder, colorPalettes, true);
				}
			}
		}

		// Token: 0x0601539D RID: 86941 RVA: 0x0082AA5C File Offset: 0x00828C5C
		private string GetThemePreviewSlotColorName(string slot, string previewSlotName)
		{
			ThemeColor themeColor;
			if (!this.Colors.TryGetValue(slot, out themeColor))
			{
				ULS.SendTraceTag(1669332U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.High, "Invalid SPColor XML: {0} is undefined or refers to an invalid or missing color slot.", new object[] { previewSlotName });
				throw new SPException(SPResource.GetString(CultureInfo.CurrentUICulture, "InvalidSPColorXml", new object[0]));
			}
			return ThemeColor.GetScreenNameForColor(themeColor.DefaultColor);
		}

		// Token: 0x0400DC62 RID: 56418
		private const string XPPaletteIsInvertedAttribute = "./dml:colorPalette/@isInverted";

		// Token: 0x0400DC63 RID: 56419
		private const string XPPreviewSlot1Attribute = "./dml:colorPalette/@previewSlot1";

		// Token: 0x0400DC64 RID: 56420
		private const string XPPreviewSlot2Attribute = "./dml:colorPalette/@previewSlot2";

		// Token: 0x0400DC65 RID: 56421
		private const string XPPreviewSlot3Attribute = "./dml:colorPalette/@previewSlot3";

		// Token: 0x0400DC66 RID: 56422
		private const string XPColor = "./dml:colorPalette/dml:color";

		// Token: 0x0400DC67 RID: 56423
		private const string XPNameAttribute = "./@name";

		// Token: 0x0400DC68 RID: 56424
		private const string XPValueAttribute = "./@value";

		// Token: 0x0400DC69 RID: 56425
		internal const string OutputFilename = "theme.spcolor";

		// Token: 0x0400DC6A RID: 56426
		private SPFile m_spFile;

		// Token: 0x0400DC6B RID: 56427
		private string m_previewSlot1;

		// Token: 0x0400DC6C RID: 56428
		private string m_previewSlot2;

		// Token: 0x0400DC6D RID: 56429
		private string m_previewSlot3;

		// Token: 0x0400DC6E RID: 56430
		private string m_name;

		// Token: 0x0400DC6F RID: 56431
		private bool m_fromColorMap;

		// Token: 0x0400DC70 RID: 56432
		private XmlDocument m_xmlDocument;

		// Token: 0x0400DC71 RID: 56433
		private XmlNamespaceManager m_namespaces;

		// Token: 0x0400DC72 RID: 56434
		private XPathNavigator m_navigator;
	}
}
