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

namespace Microsoft.SharePoint.Utilities;

[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
[SubsetCallableType]
public sealed class SPColor
{
	private const string XPPaletteIsInvertedAttribute = "./dml:colorPalette/@isInverted";

	private const string XPPreviewSlot1Attribute = "./dml:colorPalette/@previewSlot1";

	private const string XPPreviewSlot2Attribute = "./dml:colorPalette/@previewSlot2";

	private const string XPPreviewSlot3Attribute = "./dml:colorPalette/@previewSlot3";

	private const string XPColor = "./dml:colorPalette/dml:color";

	private const string XPNameAttribute = "./@name";

	private const string XPValueAttribute = "./@value";

	internal const string OutputFilename = "theme.spcolor";

	private SPFile m_spFile;

	private string m_previewSlot1;

	private string m_previewSlot2;

	private string m_previewSlot3;

	private string m_name;

	private bool m_fromColorMap;

	private XmlDocument m_xmlDocument;

	private XmlNamespaceManager m_namespaces;

	private XPathNavigator m_navigator;

	public Dictionary<string, ThemeColor> Colors { get; private set; }

	public string ServerRelativeUrl
	{
		get
		{
			if (m_spFile != null)
			{
				return m_spFile.ServerRelativeUrl;
			}
			return null;
		}
	}

	internal string Name => m_name;

	internal bool IsInverted { get; private set; }

	public string PreviewSlot1 => m_previewSlot1;

	public string PreviewSlot2 => m_previewSlot2;

	public string PreviewSlot3 => m_previewSlot3;

	public string AccessibleDescription => SPResource.GetString(CultureInfo.CurrentUICulture, "AccessibleSPColorDescription", GetThemePreviewSlotColorName(PreviewSlot1, "previewSlot1"), GetThemePreviewSlotColorName(PreviewSlot2, "previewSlot2"), GetThemePreviewSlotColorName(PreviewSlot3, "previewSlot3"));

	private SPColor()
	{
	}

	public static SPColor Open(SPFile file)
	{
		return Open(file, readPublishedVersion: false);
	}

	public static SPColor Open(SPFile file, bool readPublishedVersion)
	{
		SPColor sPColor = null;
		if (file != null && file.Exists)
		{
			Stream stream = null;
			try
			{
				stream = ((!readPublishedVersion) ? file.OpenBinaryStream() : SPFile.GetFileStream(file.Web, file.Path, SPFileLevel.Published, (OpenBinaryFlags)0, null, out var _, out var _));
				if (stream == null)
				{
					return null;
				}
				sPColor = new SPColor();
				sPColor.m_spFile = file;
				sPColor.Initialize(stream);
			}
			finally
			{
				stream?.Close();
			}
		}
		return sPColor;
	}

	internal static SPColor OpenFromLayouts(string layoutsRelativePath)
	{
		SPColor sPColor = null;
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
				stream = File.Open(currentGenericSetupPath, FileMode.Open, FileAccess.Read, FileShare.Read);
				sPColor = new SPColor();
				sPColor.m_spFile = null;
				sPColor.Initialize(stream);
			}
		}
		finally
		{
			stream?.Close();
		}
		return sPColor;
	}

	internal static SPColor FromColors(string paletteName, Dictionary<string, ThemeColor> colors, bool isInverted = false)
	{
		SPColor sPColor = new SPColor();
		sPColor.Colors = colors;
		sPColor.IsInverted = isInverted;
		sPColor.m_name = paletteName;
		sPColor.m_fromColorMap = true;
		return sPColor;
	}

	private void Initialize(Stream stream)
	{
		try
		{
			m_xmlDocument = new XmlDocument();
			XmlReader reader = XmlReader.Create(stream);
			m_xmlDocument.Load(reader);
			m_navigator = m_xmlDocument.CreateNavigator();
			m_namespaces = new XmlNamespaceManager(m_navigator.NameTable);
			m_namespaces.AddNamespace("dml", "http://schemas.microsoft.com/sharepoint/");
			XPathNavigator xPathNavigator = m_navigator.SelectSingleNode("./dml:colorPalette/@isInverted", m_namespaces);
			if (xPathNavigator == null)
			{
				IsInverted = false;
			}
			else
			{
				IsInverted = xPathNavigator.Value.Equals("true", StringComparison.OrdinalIgnoreCase);
			}
			XPathNavigator xPathNavigator2 = m_navigator.SelectSingleNode("./dml:colorPalette/@previewSlot1", m_namespaces);
			if (xPathNavigator2 == null)
			{
				throw new XmlException(SPResource.GetString(CultureInfo.CurrentUICulture, "MissingSPColorAttribute", "previewSlot1", "colorPalette"));
			}
			m_previewSlot1 = xPathNavigator2.Value;
			XPathNavigator xPathNavigator3 = m_navigator.SelectSingleNode("./dml:colorPalette/@previewSlot2", m_namespaces);
			if (xPathNavigator3 == null)
			{
				throw new XmlException(SPResource.GetString(CultureInfo.CurrentUICulture, "MissingSPColorAttribute", "previewSlot2", "colorPalette"));
			}
			m_previewSlot2 = xPathNavigator3.Value;
			XPathNavigator xPathNavigator4 = m_navigator.SelectSingleNode("./dml:colorPalette/@previewSlot3", m_namespaces);
			if (xPathNavigator4 == null)
			{
				throw new XmlException(SPResource.GetString(CultureInfo.CurrentUICulture, "MissingSPColorAttribute", "previewSlot3", "colorPalette"));
			}
			m_previewSlot3 = xPathNavigator4.Value;
			XPathNodeIterator xPathNodeIterator = m_navigator.Select("./dml:colorPalette/dml:color", m_namespaces);
			Colors = new Dictionary<string, ThemeColor>(xPathNodeIterator.Count);
			foreach (XPathNavigator item in xPathNodeIterator)
			{
				string value = item.SelectSingleNode("./@name", m_namespaces).Value;
				string value2 = item.SelectSingleNode("./@value", m_namespaces).Value;
				if (Colors.ContainsKey(value))
				{
					ULS.SendTraceTag(1669329u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.High, "A color node with name \"{0}\" already exists in this SPColor file", value);
					throw new SPException(SPResource.GetString(CultureInfo.CurrentUICulture, "InvalidSPColorXml"));
				}
				Colors.Add(value, new ThemeColor(value2));
			}
		}
		catch (XmlException ex)
		{
			ULS.SendExceptionTag(1669330u, ULSCat.msoulscat_WSS_General, ex, "Invalid color scheme XML");
			throw new SPException(SPResource.GetString(CultureInfo.CurrentUICulture, "InvalidSPColorXml"), ex);
		}
	}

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
		if (!m_fromColorMap)
		{
			if (m_spFile == null || !m_spFile.Exists)
			{
				throw new InvalidOperationException();
			}
			using Stream file = m_spFile.OpenBinaryStream();
			folder.Files.Add("theme.spcolor", file, overwrite: true);
			return;
		}
		SaveGeneratedXml(folder);
	}

	private void SaveGeneratedXml(SPFolder folder)
	{
		if (Colors == null || Colors.Count == 0)
		{
			throw new InvalidOperationException();
		}
		using MemoryStream memoryStream = new MemoryStream();
		XmlWriter xmlWriter = null;
		try
		{
			XmlWriterSettings xmlWriterSettings = new XmlWriterSettings();
			xmlWriterSettings.Indent = true;
			xmlWriterSettings.NewLineOnAttributes = false;
			xmlWriter = XmlWriter.Create(memoryStream, xmlWriterSettings);
			xmlWriter.WriteStartElement("s", "colorPalette", "http://schemas.microsoft.com/sharepoint/");
			xmlWriter.WriteAttributeString("isInverted", IsInverted ? "true" : "false");
			xmlWriter.WriteAttributeString("previewSlot1", "BackgroundOverlay");
			xmlWriter.WriteAttributeString("previewSlot2", "BodyText");
			xmlWriter.WriteAttributeString("previewSlot3", "AccentText");
			xmlWriter.WriteAttributeString("xmlns", "s", null, "http://schemas.microsoft.com/sharepoint/");
			foreach (KeyValuePair<string, ThemeColor> color in Colors)
			{
				string value = ThemingColors.GetARGBFromColor(color.Value.DefaultColor).Substring(1);
				xmlWriter.WriteStartElement("s", "color", "http://schemas.microsoft.com/sharepoint/");
				xmlWriter.WriteAttributeString("name", color.Key);
				xmlWriter.WriteAttributeString("value", value);
				xmlWriter.WriteEndElement();
			}
			xmlWriter.WriteEndElement();
			xmlWriter.Flush();
		}
		finally
		{
			xmlWriter?.Close();
		}
		folder.Files.Add("theme.spcolor", memoryStream, overwrite: true);
	}

	private ThemeColor GetColor(string slot)
	{
		if (string.IsNullOrEmpty(slot))
		{
			return null;
		}
		if (!Colors.ContainsKey(slot))
		{
			return null;
		}
		return Colors[slot];
	}

	public Color? GetColorShadeByName(string name, bool fixContrast)
	{
		if (name == null)
		{
			throw new ArgumentNullException("name");
		}
		string[] array = name.Split('-');
		string slot = array[0];
		int num = 0;
		if (array.Length > 1)
		{
			num = ThemingColors.GetShadeIndexFromShadeName(array[1]);
		}
		ThemeColor color = GetColor(slot);
		if (color == null)
		{
			return null;
		}
		if (fixContrast && IsInverted && num != 0)
		{
			return color.Shades[color.Shades.Count - num];
		}
		return color.Shades[num];
	}

	[SubsetCallableExcludeMember(SubsetCallableExcludeMemberType.ReadOnlyCollectionOfSPTypesParameter)]
	public static ReadOnlyCollection<SPColor> GetColorPalettesFromFolder(SPSite site, string strThemeFolder, bool recursive)
	{
		string themeGalleryUrl = ThmxTheme.GetThemeGalleryUrl(site);
		string folderUrl = (string.IsNullOrEmpty(strThemeFolder) ? themeGalleryUrl : (themeGalleryUrl + "/" + strThemeFolder));
		List<SPColor> colorPalettesFromFolder = GetColorPalettesFromFolder(site.RootWeb, folderUrl, recursive);
		return colorPalettesFromFolder.AsReadOnly();
	}

	private static List<SPColor> GetColorPalettesFromFolder(SPWeb themesWeb, string folderUrl, bool recursive)
	{
		List<SPColor> list = null;
		SPFolder folder = themesWeb.GetFolder(folderUrl);
		if (folder.Exists)
		{
			list = new List<SPColor>(folder.Files.Count);
			AddColorPalettes(folder, list, recursive);
			return list;
		}
		throw new ArgumentException("Unable to find an SPFolder at folderUrl: " + folderUrl);
	}

	private static void AddColorPalettes(SPFolder colorPalettesFolder, List<SPColor> colorPalettes, bool recursive)
	{
		foreach (SPFile file in colorPalettesFolder.Files)
		{
			if (file.ServerRelativeUrl.EndsWith(".spcolor", StringComparison.OrdinalIgnoreCase))
			{
				try
				{
					SPColor item = Open(file, readPublishedVersion: true);
					colorPalettes.Add(item);
				}
				catch (SPException ex)
				{
					ULS.SendTraceTag(1669331u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.High, "Failed to open color palette file at: {0}, message: {1}.", file.ServerRelativeUrl, ex.Message);
				}
				catch (ArgumentException ex2)
				{
					ULS.SendTraceTag(4522496u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.High, "ArgumentException when opening color palette file at: {0}, message: {1}.", file.ServerRelativeUrl, ex2.Message);
				}
			}
		}
		if (!recursive)
		{
			return;
		}
		foreach (SPFolder subFolder in colorPalettesFolder.SubFolders)
		{
			AddColorPalettes(subFolder, colorPalettes, recursive: true);
		}
	}

	private string GetThemePreviewSlotColorName(string slot, string previewSlotName)
	{
		if (!Colors.TryGetValue(slot, out var value))
		{
			ULS.SendTraceTag(1669332u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.High, "Invalid SPColor XML: {0} is undefined or refers to an invalid or missing color slot.", previewSlotName);
			throw new SPException(SPResource.GetString(CultureInfo.CurrentUICulture, "InvalidSPColorXml"));
		}
		return ThemeColor.GetScreenNameForColor(value.DefaultColor);
	}
}
