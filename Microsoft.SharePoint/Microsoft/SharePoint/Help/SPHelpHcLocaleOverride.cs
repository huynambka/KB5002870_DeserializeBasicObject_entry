using System;
using System.IO;
using System.Xml;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.Help
{
	// Token: 0x02001AF3 RID: 6899
	internal class SPHelpHcLocaleOverride
	{
		// Token: 0x1700540D RID: 21517
		// (get) Token: 0x060112C0 RID: 70336 RVA: 0x006A981C File Offset: 0x006A7A1C
		// (set) Token: 0x060112C1 RID: 70337 RVA: 0x006A9824 File Offset: 0x006A7A24
		public string OvrFilePath
		{
			get
			{
				return this.m_sOvrFilePath;
			}
			set
			{
				this.m_sOverrideLocaleNumId = null;
				this.m_sOvrFilePath = value;
				if (this.m_sOvrFilePath != null && !this.m_sOvrFilePath.EndsWith("\\"))
				{
					this.m_sOvrFilePath += "\\";
				}
			}
		}

		// Token: 0x1700540E RID: 21518
		// (get) Token: 0x060112C2 RID: 70338 RVA: 0x006A9864 File Offset: 0x006A7A64
		public string OvrFilePathLocale
		{
			get
			{
				if (this.OvrFilePath != null && this.OriginalLocaleNumId != null)
				{
					return this.OvrFilePath + this.OriginalLocaleNumId + "\\";
				}
				return null;
			}
		}

		// Token: 0x1700540F RID: 21519
		// (get) Token: 0x060112C3 RID: 70339 RVA: 0x006A988E File Offset: 0x006A7A8E
		// (set) Token: 0x060112C4 RID: 70340 RVA: 0x006A9898 File Offset: 0x006A7A98
		public string OriginalLocaleNumId
		{
			get
			{
				return this.m_sOriginalLocaleNumId;
			}
			set
			{
				try
				{
					this.m_sOverrideLocaleNumId = null;
					Convert.ToInt32(value);
					Convert.ToUInt32(value);
					this.m_sOriginalLocaleNumId = value;
				}
				catch (Exception ex)
				{
					this.m_sOriginalLocaleNumId = null;
					this.m_latestExcepn = ex;
				}
			}
		}

		// Token: 0x17005410 RID: 21520
		// (get) Token: 0x060112C5 RID: 70341 RVA: 0x006A98E4 File Offset: 0x006A7AE4
		public string OverrideLocaleNumId
		{
			get
			{
				return this.m_sOverrideLocaleNumId;
			}
		}

		// Token: 0x060112C6 RID: 70342 RVA: 0x006A98EC File Offset: 0x006A7AEC
		public SPHelpHcLocaleOverride(string sOriginalLocaleNumId)
		{
			this.OriginalLocaleNumId = sOriginalLocaleNumId;
			this.ConstructorsAllCallThis();
		}

		// Token: 0x060112C7 RID: 70343 RVA: 0x006A9904 File Offset: 0x006A7B04
		private void SetOverrideLocaleNumId(string sLcid)
		{
			try
			{
				if (sLcid == null)
				{
					this.m_sOverrideLocaleNumId = null;
				}
				else
				{
					Convert.ToInt32(sLcid);
					Convert.ToUInt32(sLcid);
					this.m_sOverrideLocaleNumId = sLcid;
				}
			}
			catch (Exception ex)
			{
				this.m_sOverrideLocaleNumId = null;
				this.m_latestExcepn = ex;
			}
		}

		// Token: 0x060112C8 RID: 70344 RVA: 0x006A9958 File Offset: 0x006A7B58
		private void ConstructorsAllCallThis()
		{
			this.OvrFilePath = SPUtility.GetCurrentGenericSetupPath("HCCab") + "\\";
		}

		// Token: 0x060112C9 RID: 70345 RVA: 0x006A9974 File Offset: 0x006A7B74
		public bool DetermineLcidOverride()
		{
			FileStream fileStream = null;
			XmlReader xmlReader = null;
			bool flag = false;
			try
			{
				this.SetOverrideLocaleNumId(null);
				string text = this.OvrFilePathLocale + "hclocovr.xml";
				if (File.Exists(text))
				{
					fileStream = new FileStream(text, FileMode.Open, FileAccess.Read, FileShare.Read);
					xmlReader = XmlReader.Create(fileStream);
					while (xmlReader.Read())
					{
						xmlReader.MoveToContent();
						if (xmlReader.NodeType == XmlNodeType.None)
						{
							break;
						}
						if (XmlNodeType.Element == xmlReader.NodeType)
						{
							if ("HcLocaleOverride" == xmlReader.LocalName)
							{
								flag = true;
							}
							else if ("RedirectToLcid" == xmlReader.LocalName)
							{
								if (!flag)
								{
									break;
								}
								for (int i = 0; i < xmlReader.AttributeCount; i++)
								{
									xmlReader.MoveToAttribute(i);
									if (xmlReader.Name == "Lcid")
									{
										this.SetOverrideLocaleNumId(xmlReader.Value);
										break;
									}
								}
							}
						}
						else
						{
							xmlReader.Skip();
						}
					}
				}
			}
			catch (Exception ex)
			{
				this.SetOverrideLocaleNumId(null);
				this.m_latestExcepn = ex;
			}
			finally
			{
				if (fileStream != null)
				{
					fileStream.Close();
				}
				if (xmlReader != null)
				{
					xmlReader.Close();
				}
			}
			return this.OverrideLocaleNumId != null;
		}

		// Token: 0x0400B676 RID: 46710
		private string m_sOvrFilePath;

		// Token: 0x0400B677 RID: 46711
		private string m_sOriginalLocaleNumId;

		// Token: 0x0400B678 RID: 46712
		private string m_sOverrideLocaleNumId;

		// Token: 0x0400B679 RID: 46713
		private Exception m_latestExcepn;

		// Token: 0x02001AF4 RID: 6900
		internal class ConstantsHlo
		{
			// Token: 0x0400B67A RID: 46714
			public const string FileName = "hclocovr.xml";

			// Token: 0x0400B67B RID: 46715
			public const string RootNode = "HcLocaleOverride";

			// Token: 0x0400B67C RID: 46716
			public const string NodeRedirectToLcid = "RedirectToLcid";

			// Token: 0x0400B67D RID: 46717
			public const string AttribLcid = "Lcid";
		}
	}
}
