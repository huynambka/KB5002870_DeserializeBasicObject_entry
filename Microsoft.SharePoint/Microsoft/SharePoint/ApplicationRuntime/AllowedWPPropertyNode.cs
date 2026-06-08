using System;

namespace Microsoft.SharePoint.ApplicationRuntime
{
	// Token: 0x02000FC7 RID: 4039
	internal class AllowedWPPropertyNode
	{
		// Token: 0x0600A3F0 RID: 41968 RVA: 0x004231B0 File Offset: 0x004213B0
		internal AllowedWPPropertyNode(string assemblyQualifiedName, string propertyName)
		{
			this.m_assemblyQualifiedName = assemblyQualifiedName;
			this.m_propertyName = propertyName;
		}

		// Token: 0x170031FA RID: 12794
		// (get) Token: 0x0600A3F1 RID: 41969 RVA: 0x004231C6 File Offset: 0x004213C6
		internal string AssemblyQualifiedName
		{
			get
			{
				return this.m_assemblyQualifiedName;
			}
		}

		// Token: 0x170031FB RID: 12795
		// (get) Token: 0x0600A3F2 RID: 41970 RVA: 0x004231CE File Offset: 0x004213CE
		internal string PropertyName
		{
			get
			{
				return this.m_propertyName;
			}
		}

		// Token: 0x04005E23 RID: 24099
		internal const string AssemblyQualifiedAttriName = "type";

		// Token: 0x04005E24 RID: 24100
		internal const string PropertyAttriName = "propertyName";

		// Token: 0x04005E25 RID: 24101
		private string m_assemblyQualifiedName;

		// Token: 0x04005E26 RID: 24102
		private string m_propertyName;
	}
}
