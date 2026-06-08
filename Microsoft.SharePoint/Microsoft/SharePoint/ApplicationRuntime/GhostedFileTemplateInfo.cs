using System;
using System.Collections;
using System.IO;
using System.Text;

namespace Microsoft.SharePoint.ApplicationRuntime
{
	// Token: 0x02000FEA RID: 4074
	internal class GhostedFileTemplateInfo : TemplateInfo
	{
		// Token: 0x0600A58E RID: 42382 RVA: 0x004356E4 File Offset: 0x004338E4
		internal GhostedFileTemplateInfo(string physicalPath)
		{
			this._fileInfoGhosted = SPLocalFileInfo.GetSPLocalFileInfo(physicalPath, true);
			this._verGhostedPage = this._fileInfoGhosted.SetupPathVersion;
		}

		// Token: 0x17003256 RID: 12886
		// (get) Token: 0x0600A58F RID: 42383 RVA: 0x0043570A File Offset: 0x0043390A
		internal override string VirtualPathProviderCacheKeyPrefix
		{
			get
			{
				return this._fileInfoGhosted.VirtualPathProviderCacheKeyPrefix;
			}
		}

		// Token: 0x17003257 RID: 12887
		// (get) Token: 0x0600A590 RID: 42384 RVA: 0x00435717 File Offset: 0x00433917
		internal override string TemplateUrl
		{
			get
			{
				return this._fileInfoGhosted.PhysicalPath;
			}
		}

		// Token: 0x17003258 RID: 12888
		// (get) Token: 0x0600A591 RID: 42385 RVA: 0x00435724 File Offset: 0x00433924
		internal override string CacheKey
		{
			get
			{
				return this._fileInfoGhosted.CacheKey;
			}
		}

		// Token: 0x17003259 RID: 12889
		// (get) Token: 0x0600A592 RID: 42386 RVA: 0x00435731 File Offset: 0x00433931
		internal override string Hash
		{
			get
			{
				return this._fileInfoGhosted.Hash;
			}
		}

		// Token: 0x0600A593 RID: 42387 RVA: 0x00435740 File Offset: 0x00433940
		internal override Stream Open()
		{
			Stream stream = null;
			Stream stream2 = null;
			bool flag = true;
			try
			{
				if (!this._checkedUpgrade)
				{
					bool flag2 = this.TemplateUrl.EndsWith(".master", StringComparison.OrdinalIgnoreCase);
					if ((flag2 && 3 >= this._verGhostedPage) || (!flag2 && 2 >= this._verGhostedPage))
					{
						stream2 = this._fileInfoGhosted.OpenRead();
						StreamReader streamReader = new StreamReader(stream2, Encoding.UTF8, true);
						string text = streamReader.ReadToEnd();
						CompatibilityParser compatibilityParser;
						if (flag2)
						{
							compatibilityParser = new MasterPageCompatibilityParser("71e9bce111e9429c", true, text);
						}
						else
						{
							compatibilityParser = new CompatibilityParser("71e9bce111e9429c", true, text);
						}
						string text2;
						ArrayList arrayList;
						string text3;
						if (compatibilityParser.RenderForCompat(out text2, out arrayList, out text3, false, false))
						{
							this._upgradedContent = Encoding.UTF8.GetBytes(text2);
						}
						else
						{
							stream2.Seek(0L, SeekOrigin.Begin);
						}
					}
					this._checkedUpgrade = true;
				}
				if (this._upgradedContent != null)
				{
					stream = new MemoryStream(this._upgradedContent, false);
				}
				else if (stream2 != null)
				{
					stream = stream2;
					flag = false;
				}
				else
				{
					stream = this._fileInfoGhosted.OpenRead();
				}
			}
			catch
			{
				flag = true;
				throw;
			}
			finally
			{
				if (flag && stream2 != null)
				{
					stream2.Close();
				}
			}
			return stream;
		}

		// Token: 0x04005F8F RID: 24463
		private SPLocalFileInfo _fileInfoGhosted;

		// Token: 0x04005F90 RID: 24464
		private byte _verGhostedPage;

		// Token: 0x04005F91 RID: 24465
		private bool _checkedUpgrade;

		// Token: 0x04005F92 RID: 24466
		private byte[] _upgradedContent;
	}
}
