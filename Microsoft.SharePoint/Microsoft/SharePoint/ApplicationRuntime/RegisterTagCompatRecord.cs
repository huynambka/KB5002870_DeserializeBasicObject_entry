using System;

namespace Microsoft.SharePoint.ApplicationRuntime
{
	// Token: 0x02000F9F RID: 3999
	internal class RegisterTagCompatRecord : ModifyTagCompatRecord
	{
		// Token: 0x0600A2E8 RID: 41704 RVA: 0x0041E106 File Offset: 0x0041C306
		internal RegisterTagCompatRecord(string tagPrefix, TagParser tagParser)
			: base(tagParser, true)
		{
			this._tagPrefix = tagPrefix;
		}

		// Token: 0x0600A2E9 RID: 41705 RVA: 0x0041E117 File Offset: 0x0041C317
		internal override string GetText(CompatibilityParser compatParser)
		{
			if (this._directiveRemoved)
			{
				return string.Empty;
			}
			return base.GetText(compatParser);
		}

		// Token: 0x0600A2EA RID: 41706 RVA: 0x0041E130 File Offset: 0x0041C330
		internal override bool WriteRecord(CompatibilityParser compatParser)
		{
			CompatibilityParser.RegisterTagData registerTagData = compatParser.GetRegisterTagData(this._tagPrefix);
			if (registerTagData != null && !registerTagData.IsReferenced)
			{
				this._directiveRemoved = true;
				return true;
			}
			return base.WriteRecord(compatParser);
		}

		// Token: 0x04005DA7 RID: 23975
		private string _tagPrefix;

		// Token: 0x04005DA8 RID: 23976
		private bool _directiveRemoved;
	}
}
