using System;
using System.Collections;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Text;
using Microsoft.SharePoint.Internal;

namespace Microsoft.SharePoint.Utilities
{
	// Token: 0x020021E6 RID: 8678
	internal class ThemingTable
	{
		// Token: 0x1700652E RID: 25902
		// (get) Token: 0x060154BF RID: 87231 RVA: 0x00834957 File Offset: 0x00832B57
		internal SPFolder OutputFolder
		{
			get
			{
				return this.m_OutputFolder;
			}
		}

		// Token: 0x060154C0 RID: 87232 RVA: 0x00834960 File Offset: 0x00832B60
		public ThemingTable(ISPTheme themeFile, SPFolder outputFolder, SPWeb sourceWeb)
		{
			this.m_ReparseList = new List<ReparseNode>();
			this.m_ThemeFile = themeFile;
			this.m_OutputFolder = outputFolder;
			this.m_ImagesTable = new Hashtable();
			this.m_Text = new StringBuilder();
			this.m_FontFaceBlocks = new Dictionary<string, StringBuilder>();
			this.m_HeadFile = null;
			this.m_ThemedLanguages = new HashSet<int>();
			this.m_Web = sourceWeb;
		}

		// Token: 0x060154C1 RID: 87233 RVA: 0x008349C8 File Offset: 0x00832BC8
		private void EnsureFlush()
		{
			if (this.m_Text.Length == 0)
			{
				return;
			}
			ReparseNode reparseNode = new ReparseNode();
			reparseNode.reparseAction = ReparseAction.None;
			reparseNode.data = this.m_Text.ToString();
			this.m_ReparseList.Add(reparseNode);
			this.m_Text.Remove(0, this.m_Text.Length);
		}

		// Token: 0x060154C2 RID: 87234 RVA: 0x00834A28 File Offset: 0x00832C28
		public void AddFile(string cssFile)
		{
			this.EnsureFlush();
			ReparseNode reparseNode = new ReparseNode();
			reparseNode.reparseAction = ReparseAction.StartFile;
			reparseNode.data = cssFile;
			this.m_ReparseList.Add(reparseNode);
			this.m_HeadFile = cssFile;
			this.m_FontFaceBlocks.Add(cssFile, new StringBuilder());
		}

		// Token: 0x060154C3 RID: 87235 RVA: 0x00834A73 File Offset: 0x00832C73
		public void AddText(string text)
		{
			if (this.m_HeadFile == null)
			{
				return;
			}
			this.m_Text.Append(text);
		}

		// Token: 0x060154C4 RID: 87236 RVA: 0x00834A8C File Offset: 0x00832C8C
		public void AddImage(string image, ThemingAnnotations.RecolorImageAttribute recolorInfo)
		{
			if (this.m_HeadFile == null)
			{
				return;
			}
			this.EnsureFlush();
			image = SPUtility.RemoveRevisionFromImageUrl(image.Trim(new char[] { '"', '\'' }));
			string text = image.ToLowerInvariant();
			ImageInfo imageInfo;
			if (this.m_ImagesTable.ContainsKey(text))
			{
				imageInfo = (ImageInfo)this.m_ImagesTable[text];
				if (recolorInfo != null && recolorInfo.detach)
				{
					int detachedCount = imageInfo.DetachedCount;
					imageInfo = new ImageInfo(text, this.m_HeadFile, this.m_ThemeFile, this.m_OutputFolder);
					imageInfo.DetachedCount = detachedCount;
					this.m_ImagesTable.Add(text + "#" + detachedCount.ToString(CultureInfo.InvariantCulture), imageInfo);
				}
			}
			else
			{
				imageInfo = new ImageInfo(text, this.m_HeadFile, this.m_ThemeFile, this.m_OutputFolder);
				this.m_ImagesTable.Add(text, imageInfo);
			}
			if (recolorInfo != null)
			{
				imageInfo.AddRule(recolorInfo);
			}
			ReparseNode reparseNode = new ReparseNode();
			reparseNode.reparseAction = ReparseAction.GetThemedImage;
			reparseNode.data = imageInfo;
			this.m_ReparseList.Add(reparseNode);
		}

		// Token: 0x060154C5 RID: 87237 RVA: 0x00834B99 File Offset: 0x00832D99
		internal void AddFontFaceBlock(string fontFaceBlock)
		{
			if (this.m_HeadFile == null || !this.m_FontFaceBlocks.ContainsKey(this.m_HeadFile))
			{
				return;
			}
			this.m_FontFaceBlocks[this.m_HeadFile].AppendLine(fontFaceBlock);
		}

		// Token: 0x060154C6 RID: 87238 RVA: 0x00834BCF File Offset: 0x00832DCF
		internal void AddLanguage(int lcid)
		{
			if (this.m_HeadFile == null)
			{
				return;
			}
			this.m_ThemedLanguages.Add(lcid);
		}

		// Token: 0x060154C7 RID: 87239 RVA: 0x00834BF8 File Offset: 0x00832DF8
		internal List<ImageRules> GenerateImageRulesList()
		{
			List<ImageRules> list = new List<ImageRules>();
			foreach (ReparseNode reparseNode in this.m_ReparseList)
			{
				if (reparseNode.reparseAction == ReparseAction.GetThemedImage)
				{
					ImageInfo imageInfo = (ImageInfo)reparseNode.data;
					List<ThemingAnnotations.RecolorImageAttribute> list2 = imageInfo.Rules.FindAll((ThemingAnnotations.RecolorImageAttribute x) => !string.IsNullOrEmpty(x.hashOverride));
					if (list2.Count > 0)
					{
						string serverRelativeOldName = imageInfo.GetServerRelativeOldName(this.m_Web);
						list.Add(new ImageRules(serverRelativeOldName, list2));
					}
				}
			}
			return list;
		}

		// Token: 0x060154C8 RID: 87240 RVA: 0x00834CB0 File Offset: 0x00832EB0
		public void GenerateThemeFiles()
		{
			this.EnsureFlush();
			this.GenerateImages();
			Stream stream = null;
			TextWriter textWriter = null;
			foreach (ReparseNode reparseNode in this.m_ReparseList)
			{
				switch (reparseNode.reparseAction)
				{
				case ReparseAction.None:
					textWriter.Write((string)reparseNode.data);
					break;
				case ReparseAction.StartFile:
					if (stream != null)
					{
						this.WriteCurrentFileToTheDB(stream, textWriter);
					}
					if (textWriter != null)
					{
						textWriter.Close();
					}
					this.m_HeadFile = (string)reparseNode.data;
					stream = new MemoryStream();
					textWriter = new StreamWriter(stream, Encoding.UTF8);
					if (this.m_FontFaceBlocks.ContainsKey(this.m_HeadFile))
					{
						textWriter.WriteLine(this.m_FontFaceBlocks[this.m_HeadFile].ToString());
					}
					break;
				case ReparseAction.GetThemedImage:
					textWriter.Write("url(");
					textWriter.Write(((ImageInfo)reparseNode.data).NewName);
					textWriter.Write(")");
					break;
				}
			}
			if (stream != null)
			{
				this.WriteCurrentFileToTheDB(stream, textWriter);
			}
			if (textWriter != null)
			{
				textWriter.Close();
			}
			this.GenerateLanguageSentinels();
		}

		// Token: 0x060154C9 RID: 87241 RVA: 0x00834DF8 File Offset: 0x00832FF8
		private void GenerateImages()
		{
			foreach (object obj in this.m_ImagesTable.Values)
			{
				ImageInfo imageInfo = (ImageInfo)obj;
				imageInfo.GenerateImage();
			}
		}

		// Token: 0x060154CA RID: 87242 RVA: 0x00834E58 File Offset: 0x00833058
		private void GenerateLanguageSentinels()
		{
			foreach (int num in this.m_ThemedLanguages)
			{
				this.WriteLanguageSentinelToTheDB(num);
			}
		}

		// Token: 0x1700652F RID: 25903
		// (get) Token: 0x060154CB RID: 87243 RVA: 0x00834EAC File Offset: 0x008330AC
		private static bool UsePath
		{
			get
			{
				return SPResourcePathFlight.UsePathAPIWithInactiveKillSwitch(ThemingTable.s_supportPoundPercent, "11/30/2016", "Support PoundPercent for Theming");
			}
		}

		// Token: 0x060154CC RID: 87244 RVA: 0x00834EC4 File Offset: 0x008330C4
		private void WriteCurrentFileToTheDB(Stream output, TextWriter writer)
		{
			writer.Flush();
			string uniqueNameFromUrl = ThmxTheme.GetUniqueNameFromUrl(ThmxTheme.GetStyleLibraryHashKey(this.m_HeadFile), null, true, true, new bool?(this.m_OutputFolder.ParentWeb.Site.CompatibilityLevel >= 15));
			SPResourcePath spresourcePath = SPResourcePath.FromDecodedUrl(uniqueNameFromUrl);
			SPFile spfile;
			if (ThemingTable.UsePath)
			{
				spfile = this.m_OutputFolder.ParentWeb.GetFile(SPUrlUtility.CombineUrl(this.m_OutputFolder.ServerRelativePath, spresourcePath));
			}
			else
			{
				spfile = this.m_OutputFolder.ParentWeb.GetFile(SPUrlUtility.CombineUrl(this.m_OutputFolder.ServerRelativeUrl, uniqueNameFromUrl));
			}
			if (spfile != null && spfile.Exists)
			{
				spfile.SaveBinary(output);
			}
			else if (ThemingTable.UsePath)
			{
				spfile = this.m_OutputFolder.Files.Add(spresourcePath, output, new SPFileCollectionAddParameters());
			}
			else
			{
				spfile = this.m_OutputFolder.Files.Add(uniqueNameFromUrl, output);
			}
			if (spfile.DocumentLibrary != null && spfile.Item.ParentList.ForceCheckout)
			{
				spfile.CheckIn(string.Empty, SPCheckinType.MajorCheckIn);
			}
		}

		// Token: 0x060154CD RID: 87245 RVA: 0x00834FD0 File Offset: 0x008331D0
		private void WriteLanguageSentinelToTheDB(int lcid)
		{
			SPResourcePath spresourcePath = SPResourcePath.FromDecodedUrl(lcid + ".themedlcid");
			SPFile spfile = this.m_OutputFolder.ParentWeb.GetFile(SPUrlUtility.CombineUrl(this.m_OutputFolder.ServerRelativePath, spresourcePath));
			if (spfile == null || !spfile.Exists)
			{
				spfile = this.m_OutputFolder.Files.Add(spresourcePath, new byte[0], new SPFileCollectionAddParameters());
				if (spfile.DocumentLibrary != null && spfile.Item.ParentList.ForceCheckout)
				{
					spfile.CheckIn(string.Empty, SPCheckinType.MajorCheckIn);
				}
			}
		}

		// Token: 0x0400DD43 RID: 56643
		private List<ReparseNode> m_ReparseList;

		// Token: 0x0400DD44 RID: 56644
		private ISPTheme m_ThemeFile;

		// Token: 0x0400DD45 RID: 56645
		private SPFolder m_OutputFolder;

		// Token: 0x0400DD46 RID: 56646
		private Hashtable m_ImagesTable;

		// Token: 0x0400DD47 RID: 56647
		private StringBuilder m_Text;

		// Token: 0x0400DD48 RID: 56648
		private Dictionary<string, StringBuilder> m_FontFaceBlocks;

		// Token: 0x0400DD49 RID: 56649
		private string m_HeadFile;

		// Token: 0x0400DD4A RID: 56650
		private HashSet<int> m_ThemedLanguages;

		// Token: 0x0400DD4B RID: 56651
		private SPWeb m_Web;

		// Token: 0x0400DD4C RID: 56652
		private static readonly Guid s_supportPoundPercent = new Guid("87EDFD21-2966-47B0-9640-4745D6B648D9");
	}
}
