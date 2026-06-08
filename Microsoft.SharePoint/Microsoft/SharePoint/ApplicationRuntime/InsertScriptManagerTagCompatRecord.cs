using System;

namespace Microsoft.SharePoint.ApplicationRuntime
{
	// Token: 0x02000FA3 RID: 4003
	internal class InsertScriptManagerTagCompatRecord : InsertTagCompatRecord
	{
		// Token: 0x0600A2F4 RID: 41716 RVA: 0x0041E201 File Offset: 0x0041C401
		internal InsertScriptManagerTagCompatRecord(int startPos)
			: base(startPos, false)
		{
		}

		// Token: 0x0600A2F5 RID: 41717 RVA: 0x0041E20B File Offset: 0x0041C40B
		internal override string GetText(CompatibilityParser compatParser)
		{
			if (this._tagText == null)
			{
				this._tagText = "<asp:ScriptManager ID=\"ScriptManager\" runat=\"server\" EnablePageMethods=\"false\" EnablePartialRendering=\"true\" EnableScriptGlobalization=\"false\" EnableScriptLocalization=\"true\" />";
			}
			return this._tagText;
		}

		// Token: 0x0600A2F6 RID: 41718 RVA: 0x0041E228 File Offset: 0x0041C428
		internal override bool WriteRecord(CompatibilityParser compatParser)
		{
			MasterPageCompatibilityParser masterPageCompatibilityParser = compatParser as MasterPageCompatibilityParser;
			return masterPageCompatibilityParser != null && masterPageCompatibilityParser._addScriptManager;
		}

		// Token: 0x04005DAC RID: 23980
		private string _tagText;
	}
}
