using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Xml;

namespace Microsoft.SharePoint.Administration
{
	// Token: 0x020007DA RID: 2010
	internal class SPPersistedObjectMetadata : IComparable<SPPersistedObjectMetadata>
	{
		// Token: 0x06004F7A RID: 20346 RVA: 0x0026A705 File Offset: 0x00268905
		public override int GetHashCode()
		{
			return this.Id.GetHashCode();
		}

		// Token: 0x06004F7B RID: 20347 RVA: 0x0026A718 File Offset: 0x00268918
		public override bool Equals(object obj)
		{
			return this.Id.Equals((obj as SPPersistedObjectMetadata).Id);
		}

		// Token: 0x06004F7C RID: 20348 RVA: 0x0026A730 File Offset: 0x00268930
		public override string ToString()
		{
			return string.Format(CultureInfo.InvariantCulture, "{0} - {1} ({2})", new object[] { this.Type, this.Name, this.Id });
		}

		// Token: 0x06004F7D RID: 20349 RVA: 0x0026A774 File Offset: 0x00268974
		int IComparable<SPPersistedObjectMetadata>.CompareTo(SPPersistedObjectMetadata node)
		{
			return this.Id.CompareTo(node.Id);
		}

		// Token: 0x04003033 RID: 12339
		public Guid Id;

		// Token: 0x04003034 RID: 12340
		public Guid Parent;

		// Token: 0x04003035 RID: 12341
		public string Type;

		// Token: 0x04003036 RID: 12342
		public string Name;

		// Token: 0x04003037 RID: 12343
		public List<SPPersistedObjectMetadata> Dependants = new List<SPPersistedObjectMetadata>();

		// Token: 0x04003038 RID: 12344
		public List<SPPersistedObjectMetadata> Dependencies = new List<SPPersistedObjectMetadata>();

		// Token: 0x04003039 RID: 12345
		public FileInfo ConfigFile;

		// Token: 0x0400303A RID: 12346
		public XmlDocument Config;
	}
}
