using System;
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

namespace Microsoft.SharePoint.Utilities;

[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
[SubsetCallableType]
public sealed class SPFont
{
	internal const string OutputFilename = "theme.spfont";

	private const string XPName = "./dml:fontScheme/@name";

	private const string XPPreviewSlot1 = "./dml:fontScheme/@previewSlot1";

	private const string XPPreviewSlot2 = "./dml:fontScheme/@previewSlot2";

	private const string XPFontSlot = "./dml:fontScheme/dml:fontSlots/dml:fontSlot";

	private const string XPNameAttribute = "./@name";

	private const string XPValAttribute = "./@val";

	private SPFile m_spFile;

	private XmlDocument m_xmlDocument;

	private XmlNamespaceManager m_namespaces;

	private XPathNavigator m_navigator;

	private string m_name;

	private string m_previewSlot1;

	private string m_previewSlot2;

	public string Name => m_name;

	public string PreviewSlot1 => m_previewSlot1;

	public string PreviewSlot2 => m_previewSlot2;

	public Dictionary<string, ThemeFont> FontSlots { get; private set; }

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

	private SPFont()
	{
	}

	public static SPFont Open(SPFile file)
	{
		return Open(file, readPublishedVersion: false);
	}

	public static SPFont Open(SPFile file, bool readPublishedVersion)
	{
		SPFont sPFont = null;
		if (file != null && file.Exists)
		{
			Stream stream = null;
			try
			{
				stream = ((!readPublishedVersion) ? file.OpenBinaryStream() : SPFile.GetFileStream(file.Web, SPResourcePath.FromDecodedUrlUnsafe(file.Url), SPFileLevel.Published, (OpenBinaryFlags)0, null, out var _, out var _));
				sPFont = new SPFont();
				sPFont.m_spFile = file;
				sPFont.Initialize(stream);
			}
			finally
			{
				stream?.Close();
			}
		}
		return sPFont;
	}

	internal static SPFont OpenFromLayouts(string layoutsRelativePath)
	{
		SPFont sPFont = null;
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
				sPFont = new SPFont();
				sPFont.m_spFile = null;
				sPFont.Initialize(stream);
			}
		}
		finally
		{
			stream?.Close();
		}
		return sPFont;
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
			XPathNavigator xPathNavigator = m_navigator.SelectSingleNode("./dml:fontScheme/@name", m_namespaces);
			if (xPathNavigator == null)
			{
				throw new XmlException(SPResource.GetString(CultureInfo.CurrentUICulture, "MissingSPFontAttribute", "name", "fontScheme"));
			}
			m_name = xPathNavigator.Value;
			XPathNavigator xPathNavigator2 = m_navigator.SelectSingleNode("./dml:fontScheme/@previewSlot1", m_namespaces);
			if (xPathNavigator2 == null)
			{
				throw new XmlException(SPResource.GetString(CultureInfo.CurrentUICulture, "MissingSPFontAttribute", "previewSlot1", "fontScheme"));
			}
			m_previewSlot1 = xPathNavigator2.Value;
			XPathNavigator xPathNavigator3 = m_navigator.SelectSingleNode("./dml:fontScheme/@previewSlot2", m_namespaces);
			if (xPathNavigator3 == null)
			{
				throw new XmlException(SPResource.GetString(CultureInfo.CurrentUICulture, "MissingSPFontAttribute", "previewSlot2", "fontScheme"));
			}
			m_previewSlot2 = xPathNavigator3.Value;
			XPathNodeIterator xPathNodeIterator = m_navigator.Select("./dml:fontScheme/dml:fontSlots/dml:fontSlot", m_namespaces);
			FontSlots = new Dictionary<string, ThemeFont>(xPathNodeIterator.Count);
			foreach (XPathNavigator item in xPathNodeIterator)
			{
				FontSlots.Add(item.SelectSingleNode("./@name", m_namespaces).Value, new ThemeFont(item, m_namespaces));
			}
		}
		catch (XmlException ex)
		{
			ULS.SendExceptionTag(1407005u, ULSCat.msoulscat_WSS_General, ex, "Invalid font scheme XML");
			throw new SPException(SPResource.GetString(CultureInfo.CurrentUICulture, "InvalidSPFontXml"), ex);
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
		if (m_spFile == null || !m_spFile.Exists)
		{
			throw new InvalidOperationException();
		}
		using Stream file = m_spFile.OpenBinaryStream();
		folder.Files.Add("theme.spfont", file, overwrite: true);
	}

	public ThemeFont GetFont(string slot)
	{
		if (string.IsNullOrEmpty(slot))
		{
			return null;
		}
		if (!FontSlots.ContainsKey(slot))
		{
			return null;
		}
		return FontSlots[slot];
	}

	[SubsetCallableExcludeMember(SubsetCallableExcludeMemberType.ReadOnlyCollectionOfSPTypesParameter)]
	public static ReadOnlyCollection<SPFont> GetFontSchemesFromFolder(SPSite site, string strThemeFolder)
	{
		string themeGalleryUrl = ThmxTheme.GetThemeGalleryUrl(site);
		string folderUrl = (string.IsNullOrEmpty(strThemeFolder) ? themeGalleryUrl : (themeGalleryUrl + "/" + strThemeFolder));
		List<SPFont> fontSchemesFromFolder = GetFontSchemesFromFolder(site.RootWeb, folderUrl);
		return fontSchemesFromFolder.AsReadOnly();
	}

	private static List<SPFont> GetFontSchemesFromFolder(SPWeb themesWeb, string folderUrl)
	{
		List<SPFont> list = null;
		SPFolder folder = themesWeb.GetFolder(folderUrl);
		if (folder.Exists)
		{
			list = new List<SPFont>(folder.Files.Count);
			{
				foreach (SPFile file in folder.Files)
				{
					if (file.ServerRelativeUrl.EndsWith(".spfont", StringComparison.OrdinalIgnoreCase))
					{
						try
						{
							SPFont item = Open(file, readPublishedVersion: true);
							list.Add(item);
						}
						catch (SPException ex)
						{
							ULS.SendTraceTag(1407006u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.High, "Failed to open font scheme file at: {0}, message: {1}.", file.ServerRelativeUrl, ex.Message);
						}
					}
				}
				return list;
			}
		}
		throw new ArgumentException("Unable to find an SPFolder at folderUrl: " + folderUrl);
	}
}
