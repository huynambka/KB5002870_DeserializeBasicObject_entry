using System;
using System.Collections;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Text;
using Microsoft.SharePoint.Internal;

namespace Microsoft.SharePoint.Utilities;

internal class ThemingTable
{
	private List<ReparseNode> m_ReparseList;

	private ISPTheme m_ThemeFile;

	private SPFolder m_OutputFolder;

	private Hashtable m_ImagesTable;

	private StringBuilder m_Text;

	private Dictionary<string, StringBuilder> m_FontFaceBlocks;

	private string m_HeadFile;

	private HashSet<int> m_ThemedLanguages;

	private SPWeb m_Web;

	private static readonly Guid s_supportPoundPercent = new Guid("87EDFD21-2966-47B0-9640-4745D6B648D9");

	internal SPFolder OutputFolder => m_OutputFolder;

	private static bool UsePath => SPResourcePathFlight.UsePathAPIWithInactiveKillSwitch(s_supportPoundPercent, "11/30/2016", "Support PoundPercent for Theming");

	public ThemingTable(ISPTheme themeFile, SPFolder outputFolder, SPWeb sourceWeb)
	{
		m_ReparseList = new List<ReparseNode>();
		m_ThemeFile = themeFile;
		m_OutputFolder = outputFolder;
		m_ImagesTable = new Hashtable();
		m_Text = new StringBuilder();
		m_FontFaceBlocks = new Dictionary<string, StringBuilder>();
		m_HeadFile = null;
		m_ThemedLanguages = new HashSet<int>();
		m_Web = sourceWeb;
	}

	private void EnsureFlush()
	{
		if (m_Text.Length != 0)
		{
			ReparseNode reparseNode = new ReparseNode();
			reparseNode.reparseAction = ReparseAction.None;
			reparseNode.data = m_Text.ToString();
			m_ReparseList.Add(reparseNode);
			m_Text.Remove(0, m_Text.Length);
		}
	}

	public void AddFile(string cssFile)
	{
		EnsureFlush();
		ReparseNode reparseNode = new ReparseNode();
		reparseNode.reparseAction = ReparseAction.StartFile;
		reparseNode.data = cssFile;
		m_ReparseList.Add(reparseNode);
		m_HeadFile = cssFile;
		m_FontFaceBlocks.Add(cssFile, new StringBuilder());
	}

	public void AddText(string text)
	{
		if (m_HeadFile != null)
		{
			m_Text.Append(text);
		}
	}

	public void AddImage(string image, ThemingAnnotations.RecolorImageAttribute recolorInfo)
	{
		if (m_HeadFile == null)
		{
			return;
		}
		EnsureFlush();
		image = SPUtility.RemoveRevisionFromImageUrl(image.Trim('"', '\''));
		string text = image.ToLowerInvariant();
		ImageInfo imageInfo;
		if (m_ImagesTable.ContainsKey(text))
		{
			imageInfo = (ImageInfo)m_ImagesTable[text];
			if (recolorInfo != null && recolorInfo.detach)
			{
				int detachedCount = imageInfo.DetachedCount;
				imageInfo = new ImageInfo(text, m_HeadFile, m_ThemeFile, m_OutputFolder);
				imageInfo.DetachedCount = detachedCount;
				m_ImagesTable.Add(text + "#" + detachedCount.ToString(CultureInfo.InvariantCulture), imageInfo);
			}
		}
		else
		{
			imageInfo = new ImageInfo(text, m_HeadFile, m_ThemeFile, m_OutputFolder);
			m_ImagesTable.Add(text, imageInfo);
		}
		if (recolorInfo != null)
		{
			imageInfo.AddRule(recolorInfo);
		}
		ReparseNode reparseNode = new ReparseNode();
		reparseNode.reparseAction = ReparseAction.GetThemedImage;
		reparseNode.data = imageInfo;
		m_ReparseList.Add(reparseNode);
	}

	internal void AddFontFaceBlock(string fontFaceBlock)
	{
		if (m_HeadFile != null && m_FontFaceBlocks.ContainsKey(m_HeadFile))
		{
			m_FontFaceBlocks[m_HeadFile].AppendLine(fontFaceBlock);
		}
	}

	internal void AddLanguage(int lcid)
	{
		if (m_HeadFile != null)
		{
			m_ThemedLanguages.Add(lcid);
		}
	}

	internal List<ImageRules> GenerateImageRulesList()
	{
		List<ImageRules> list = new List<ImageRules>();
		foreach (ReparseNode reparse in m_ReparseList)
		{
			if (reparse.reparseAction == ReparseAction.GetThemedImage)
			{
				ImageInfo imageInfo = (ImageInfo)reparse.data;
				List<ThemingAnnotations.RecolorImageAttribute> list2 = imageInfo.Rules.FindAll((ThemingAnnotations.RecolorImageAttribute x) => !string.IsNullOrEmpty(x.hashOverride));
				if (list2.Count > 0)
				{
					string serverRelativeOldName = imageInfo.GetServerRelativeOldName(m_Web);
					list.Add(new ImageRules(serverRelativeOldName, list2));
				}
			}
		}
		return list;
	}

	public void GenerateThemeFiles()
	{
		EnsureFlush();
		GenerateImages();
		Stream stream = null;
		TextWriter textWriter = null;
		foreach (ReparseNode reparse in m_ReparseList)
		{
			switch (reparse.reparseAction)
			{
			case ReparseAction.None:
				textWriter.Write((string)reparse.data);
				break;
			case ReparseAction.StartFile:
				if (stream != null)
				{
					WriteCurrentFileToTheDB(stream, textWriter);
				}
				textWriter?.Close();
				m_HeadFile = (string)reparse.data;
				stream = new MemoryStream();
				textWriter = new StreamWriter(stream, Encoding.UTF8);
				if (m_FontFaceBlocks.ContainsKey(m_HeadFile))
				{
					textWriter.WriteLine(m_FontFaceBlocks[m_HeadFile].ToString());
				}
				break;
			case ReparseAction.GetThemedImage:
				textWriter.Write("url(");
				textWriter.Write(((ImageInfo)reparse.data).NewName);
				textWriter.Write(")");
				break;
			}
		}
		if (stream != null)
		{
			WriteCurrentFileToTheDB(stream, textWriter);
		}
		textWriter?.Close();
		GenerateLanguageSentinels();
	}

	private void GenerateImages()
	{
		foreach (ImageInfo value in m_ImagesTable.Values)
		{
			value.GenerateImage();
		}
	}

	private void GenerateLanguageSentinels()
	{
		foreach (int themedLanguage in m_ThemedLanguages)
		{
			WriteLanguageSentinelToTheDB(themedLanguage);
		}
	}

	private void WriteCurrentFileToTheDB(Stream output, TextWriter writer)
	{
		writer.Flush();
		string uniqueNameFromUrl = ThmxTheme.GetUniqueNameFromUrl(ThmxTheme.GetStyleLibraryHashKey(m_HeadFile), null, maintainExtension: true, useFileName: true, m_OutputFolder.ParentWeb.Site.CompatibilityLevel >= 15);
		SPResourcePath sPResourcePath = SPResourcePath.FromDecodedUrl(uniqueNameFromUrl);
		SPFile sPFile = ((!UsePath) ? m_OutputFolder.ParentWeb.GetFile(SPUrlUtility.CombineUrl(m_OutputFolder.ServerRelativeUrl, uniqueNameFromUrl)) : m_OutputFolder.ParentWeb.GetFile(SPUrlUtility.CombineUrl(m_OutputFolder.ServerRelativePath, sPResourcePath)));
		if (sPFile == null || !sPFile.Exists)
		{
			sPFile = ((!UsePath) ? m_OutputFolder.Files.Add(uniqueNameFromUrl, output) : m_OutputFolder.Files.Add(sPResourcePath, output, new SPFileCollectionAddParameters()));
		}
		else
		{
			sPFile.SaveBinary(output);
		}
		if (sPFile.DocumentLibrary != null && sPFile.Item.ParentList.ForceCheckout)
		{
			sPFile.CheckIn(string.Empty, SPCheckinType.MajorCheckIn);
		}
	}

	private void WriteLanguageSentinelToTheDB(int lcid)
	{
		SPResourcePath sPResourcePath = SPResourcePath.FromDecodedUrl(lcid + ".themedlcid");
		SPFile file = m_OutputFolder.ParentWeb.GetFile(SPUrlUtility.CombineUrl(m_OutputFolder.ServerRelativePath, sPResourcePath));
		if (file == null || !file.Exists)
		{
			file = m_OutputFolder.Files.Add(sPResourcePath, new byte[0], new SPFileCollectionAddParameters());
			if (file.DocumentLibrary != null && file.Item.ParentList.ForceCheckout)
			{
				file.CheckIn(string.Empty, SPCheckinType.MajorCheckIn);
			}
		}
	}
}
