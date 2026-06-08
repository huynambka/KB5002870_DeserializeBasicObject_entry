using System;
using System.Collections;
using System.Globalization;

namespace Microsoft.SharePoint.ApplicationRuntime
{
	// Token: 0x02000F97 RID: 3991
	internal class MasterPageCompatibilityParser : CompatibilityParser
	{
		// Token: 0x0600A2B3 RID: 41651 RVA: 0x0041DA78 File Offset: 0x0041BC78
		public MasterPageCompatibilityParser(string publicKeyToken, bool ghostedPage, string pageText)
			: base(publicKeyToken, ghostedPage, pageText)
		{
		}

		// Token: 0x0600A2B4 RID: 41652 RVA: 0x0041DA84 File Offset: 0x0041BC84
		public override bool RenderForCompat(out string updatedContent, out ArrayList renamedWebPartZoneIdArrayList)
		{
			string text;
			return this.RenderForCompat(out updatedContent, out renamedWebPartZoneIdArrayList, out text, false, false);
		}

		// Token: 0x0600A2B5 RID: 41653 RVA: 0x0041DAA0 File Offset: 0x0041BCA0
		public override bool RenderForCompat(out string updatedContent, out ArrayList renamedWebPartZoneIdArrayList, out string updateInfo, bool showServerSideMarkup, bool showDiff)
		{
			bool flag = false;
			renamedWebPartZoneIdArrayList = null;
			updatedContent = null;
			updateInfo = null;
			base.Parse(false);
			if (!this._usingMasterPageFile && !this._hasScriptManager && this._hasFormTag)
			{
				this._addScriptManager = true;
			}
			if (this._compatRecordArrayList.Count > 0)
			{
				CompatParserOutput compatParserOutput = new CompatParserOutput(this, this._pageText.Length);
				flag = base.RenderToParserOutput(compatParserOutput, out updateInfo);
				if (flag)
				{
					updatedContent = compatParserOutput.Text;
				}
			}
			return flag;
		}

		// Token: 0x0600A2B6 RID: 41654 RVA: 0x0041DB14 File Offset: 0x0041BD14
		protected override bool OnMasterDirective()
		{
			TagParser currentTag = base.CurrentTag;
			if (currentTag.ContainsAttribute("MasterPageFile"))
			{
				this._usingMasterPageFile = true;
			}
			return false;
		}

		// Token: 0x0600A2B7 RID: 41655 RVA: 0x0041DB40 File Offset: 0x0041BD40
		protected override bool OnPageDirective()
		{
			string text = string.Format(CultureInfo.InvariantCulture, "Master page should not contains Page directive.", new object[0]);
			this._abortRecord = new AbortFixupCompatRecord(base.CurrentTag, text);
			this._compatRecordArrayList.Add(this._abortRecord);
			return true;
		}

		// Token: 0x0600A2B8 RID: 41656 RVA: 0x0041DB88 File Offset: 0x0041BD88
		protected override bool OnUnknownDirective()
		{
			return false;
		}

		// Token: 0x0600A2B9 RID: 41657 RVA: 0x0041DB8B File Offset: 0x0041BD8B
		protected override bool OnBadDirective()
		{
			return false;
		}

		// Token: 0x0600A2BA RID: 41658 RVA: 0x0041DB8E File Offset: 0x0041BD8E
		protected override int OnInvalidASPBlock(int textPos)
		{
			return textPos;
		}

		// Token: 0x0600A2BB RID: 41659 RVA: 0x0041DB91 File Offset: 0x0041BD91
		protected override bool OnRegisterDirective()
		{
			return false;
		}

		// Token: 0x0600A2BC RID: 41660 RVA: 0x0041DB94 File Offset: 0x0041BD94
		protected override bool OnBeginTag()
		{
			if (!base.CurrentTag.ContainsRunAt)
			{
				return false;
			}
			if (base.CurrentTag.CompareName("script") == 0)
			{
				return false;
			}
			bool flag = false;
			try
			{
				flag = base.CurrentTag.ParseAttributes();
			}
			catch
			{
				flag = false;
			}
			if (!flag)
			{
				string text = string.Format(CultureInfo.InvariantCulture, "Error parsing tag {0} attributes.", new object[] { base.CurrentTag.Name });
				this._abortRecord = new AbortFixupCompatRecord(base.CurrentTag, text);
				this._compatRecordArrayList.Add(this._abortRecord);
				return false;
			}
			CompatibilityParser.TagTypeName tagTypeName = CompatibilityParser.TagTypeName.Unknown;
			string name = base.CurrentTag.Name;
			string text2;
			if ((text2 = name.ToLowerInvariant()) != null)
			{
				if (!(text2 == "form"))
				{
					if (text2 == "asp:scriptmanager")
					{
						tagTypeName = CompatibilityParser.TagTypeName.ScriptManager;
					}
				}
				else
				{
					tagTypeName = CompatibilityParser.TagTypeName.HtmlForm;
				}
			}
			int num = name.IndexOf(':');
			if (tagTypeName == CompatibilityParser.TagTypeName.Unknown && num > 0)
			{
				string text3 = name.Substring(0, num);
				string text4 = name.Substring(num + 1);
				CompatibilityParser.RegisterTagData registerTagData = base.GetRegisterTagData(text3);
				if (registerTagData != null)
				{
					registerTagData.IsReferenced = true;
					if (registerTagData.AssemblyName != null && registerTagData.AssemblyName.Name != null)
					{
						string text5 = (registerTagData.NamespaceName + "." + text4).ToLowerInvariant();
						string text6;
						if ((text6 = registerTagData.AssemblyName.Name.ToLowerInvariant()) != null)
						{
							string text8;
							if (!(text6 == "system.web"))
							{
								if (text6 == "system.web.extensions")
								{
									string text7;
									if ((text7 = text5) != null && text7 == "system.web.ui.scriptmanager")
									{
										tagTypeName = CompatibilityParser.TagTypeName.ScriptManager;
									}
								}
							}
							else if ((text8 = text5) != null && text8 == "system.web.ui.htmlcontrols.htmlform")
							{
								tagTypeName = CompatibilityParser.TagTypeName.HtmlForm;
							}
						}
					}
				}
			}
			switch (tagTypeName)
			{
			case CompatibilityParser.TagTypeName.HtmlForm:
			{
				this._hasFormTag = true;
				InsertScriptManagerTagCompatRecord insertScriptManagerTagCompatRecord = new InsertScriptManagerTagCompatRecord(base.CurrentTag.EndPos + 1);
				this._compatRecordArrayList.Add(insertScriptManagerTagCompatRecord);
				break;
			}
			case CompatibilityParser.TagTypeName.ScriptManager:
				this._hasScriptManager = true;
				break;
			}
			return true;
		}

		// Token: 0x04005D96 RID: 23958
		private bool _hasScriptManager;

		// Token: 0x04005D97 RID: 23959
		internal bool _addScriptManager;
	}
}
