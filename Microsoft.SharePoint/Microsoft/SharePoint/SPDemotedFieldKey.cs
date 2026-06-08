using System;
using System.Xml;

namespace Microsoft.SharePoint
{
	// Token: 0x02001322 RID: 4898
	internal sealed class SPDemotedFieldKey
	{
		// Token: 0x17003ADB RID: 15067
		// (get) Token: 0x0600C3F9 RID: 50169 RVA: 0x004F1F0D File Offset: 0x004F010D
		public string Value
		{
			get
			{
				return this.m_DecodedKey;
			}
		}

		// Token: 0x0600C3FA RID: 50170 RVA: 0x004F1F15 File Offset: 0x004F0115
		public SPDemotedFieldKey(string key)
		{
			if (key == null)
			{
				throw new ArgumentNullException("key");
			}
			this.m_DecodedKey = XmlConvert.DecodeName(key);
		}

		// Token: 0x0600C3FB RID: 50171 RVA: 0x004F1F38 File Offset: 0x004F0138
		public override bool Equals(object obj)
		{
			SPDemotedFieldKey spdemotedFieldKey = obj as SPDemotedFieldKey;
			return spdemotedFieldKey != null && this.m_DecodedKey == spdemotedFieldKey.Value;
		}

		// Token: 0x0600C3FC RID: 50172 RVA: 0x004F1F62 File Offset: 0x004F0162
		public override int GetHashCode()
		{
			return this.m_DecodedKey.GetHashCode();
		}

		// Token: 0x0600C3FD RID: 50173 RVA: 0x004F1F6F File Offset: 0x004F016F
		public override string ToString()
		{
			return this.m_DecodedKey;
		}

		// Token: 0x040072ED RID: 29421
		private string m_DecodedKey;
	}
}
