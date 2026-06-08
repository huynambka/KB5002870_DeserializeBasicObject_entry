using System;
using System.Collections.Generic;
using System.Text;

namespace Microsoft.SharePoint.ApplicationRuntime
{
	// Token: 0x02000F9E RID: 3998
	internal class ModifyTagCompatRecord : TagCompatRecord
	{
		// Token: 0x0600A2DE RID: 41694 RVA: 0x0041DFA0 File Offset: 0x0041C1A0
		internal ModifyTagCompatRecord(TagParser tagParser)
			: base(tagParser)
		{
		}

		// Token: 0x0600A2DF RID: 41695 RVA: 0x0041DFA9 File Offset: 0x0041C1A9
		internal ModifyTagCompatRecord(TagParser tagParser, bool writeEvenIfGhosted)
			: base(tagParser)
		{
			this._writeEvenIfGhosted = writeEvenIfGhosted;
		}

		// Token: 0x170031A4 RID: 12708
		// (get) Token: 0x0600A2E0 RID: 41696 RVA: 0x0041DFB9 File Offset: 0x0041C1B9
		internal override int StartPos
		{
			get
			{
				return base.Tag.StartPos;
			}
		}

		// Token: 0x170031A5 RID: 12709
		// (get) Token: 0x0600A2E1 RID: 41697 RVA: 0x0041DFC6 File Offset: 0x0041C1C6
		internal override int Length
		{
			get
			{
				return base.Tag.EndPos - this.StartPos + 1;
			}
		}

		// Token: 0x0600A2E2 RID: 41698 RVA: 0x0041DFDC File Offset: 0x0041C1DC
		internal override string GetText(CompatibilityParser compatParser)
		{
			if (this._comments == null)
			{
				return base.Tag.TagText;
			}
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append(base.Tag.TagText);
			foreach (string text in this._comments)
			{
				stringBuilder.Append("<%-- ");
				stringBuilder.Append(text);
				stringBuilder.Append(" --%> ");
			}
			return stringBuilder.ToString();
		}

		// Token: 0x0600A2E3 RID: 41699 RVA: 0x0041E07C File Offset: 0x0041C27C
		internal override bool WriteRecord(CompatibilityParser compatParser)
		{
			return (this._writeEvenIfGhosted || !compatParser._ghostedPage) && this._tagModified;
		}

		// Token: 0x0600A2E4 RID: 41700 RVA: 0x0041E096 File Offset: 0x0041C296
		internal void RemoveAttribute(string attributeName)
		{
			this.RemoveAttribute(attributeName, null);
		}

		// Token: 0x0600A2E5 RID: 41701 RVA: 0x0041E0A0 File Offset: 0x0041C2A0
		internal void RemoveAttribute(string attributeName, string commentText)
		{
			base.Tag.RemoveAttribute(attributeName);
			if (commentText != null)
			{
				if (this._comments == null)
				{
					this._comments = new List<string>();
				}
				this._comments.Add(commentText);
			}
			this._tagModified = true;
		}

		// Token: 0x0600A2E6 RID: 41702 RVA: 0x0041E0D8 File Offset: 0x0041C2D8
		internal void ModifyAttribute(string attributeName, string attributeValue)
		{
			base.Tag.ModifyAttribute(attributeName, attributeValue);
			this._tagModified = true;
		}

		// Token: 0x0600A2E7 RID: 41703 RVA: 0x0041E0EF File Offset: 0x0041C2EF
		internal void AddAttribute(string attributeName, string attributeValue)
		{
			base.Tag.ModifyAttribute(attributeName, attributeValue);
			this._tagModified = true;
		}

		// Token: 0x04005DA4 RID: 23972
		private bool _tagModified;

		// Token: 0x04005DA5 RID: 23973
		private bool _writeEvenIfGhosted;

		// Token: 0x04005DA6 RID: 23974
		private List<string> _comments;
	}
}
