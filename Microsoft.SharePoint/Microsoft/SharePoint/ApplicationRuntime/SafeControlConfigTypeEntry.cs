using System;
using System.Text;

namespace Microsoft.SharePoint.ApplicationRuntime
{
	// Token: 0x02000FB9 RID: 4025
	internal class SafeControlConfigTypeEntry : SafeControlConfigEntry
	{
		// Token: 0x0600A380 RID: 41856 RVA: 0x00420370 File Offset: 0x0041E570
		internal SafeControlConfigTypeEntry(string assemblyString, string nameSpace, string typeName, string unsafeErrorMessage, bool isSafe, bool isSafeForAppWeb, bool allowRemoteDesigner, bool safeAgainstScript, bool allowPropertiesTraversal)
			: base(isSafe, isSafeForAppWeb, allowRemoteDesigner, safeAgainstScript, allowPropertiesTraversal)
		{
			this._assemblyString = assemblyString;
			this._namespace = nameSpace;
			this._typeName = typeName;
			this._unsafeErrorMessage = unsafeErrorMessage;
		}

		// Token: 0x0600A381 RID: 41857 RVA: 0x004203A0 File Offset: 0x0041E5A0
		internal override SafeControlConfigEntry Clone()
		{
			return new SafeControlConfigTypeEntry(this.AssemblyString, this.Namespace, this.TypeName, this.UnsafeErrorMessage, base.IsSafe, base.SafeForAppWeb, base.AllowRemoteDesigner, base.SafeAgainstScript, base.AllowPropertiesTraversal);
		}

		// Token: 0x0600A382 RID: 41858 RVA: 0x004203E8 File Offset: 0x0041E5E8
		internal string GetAssemblyNormalizedName()
		{
			if (this._assemblyNormalizedName == null)
			{
				this._assemblyNormalizedName = SPAssemblyLoader.AssemblyNameFromString(this._assemblyString).ToString();
			}
			return this._assemblyNormalizedName;
		}

		// Token: 0x170031C8 RID: 12744
		// (get) Token: 0x0600A383 RID: 41859 RVA: 0x0042040E File Offset: 0x0041E60E
		internal string AssemblyString
		{
			get
			{
				return this._assemblyString;
			}
		}

		// Token: 0x170031C9 RID: 12745
		// (get) Token: 0x0600A384 RID: 41860 RVA: 0x00420416 File Offset: 0x0041E616
		internal string Namespace
		{
			get
			{
				return this._namespace;
			}
		}

		// Token: 0x170031CA RID: 12746
		// (get) Token: 0x0600A385 RID: 41861 RVA: 0x0042041E File Offset: 0x0041E61E
		internal string TypeName
		{
			get
			{
				return this._typeName;
			}
		}

		// Token: 0x170031CB RID: 12747
		// (get) Token: 0x0600A386 RID: 41862 RVA: 0x00420426 File Offset: 0x0041E626
		internal string UnsafeErrorMessage
		{
			get
			{
				return this._unsafeErrorMessage;
			}
		}

		// Token: 0x0600A387 RID: 41863 RVA: 0x00420430 File Offset: 0x0041E630
		internal override void AppendConfigEntryHash(StringBuilder sb)
		{
			base.AppendBaseEntryHash(sb);
			sb.Append("a");
			sb.Append(this._assemblyString);
			sb.Append("n");
			sb.Append(this._namespace);
			sb.Append("t");
			sb.Append(this._typeName);
		}

		// Token: 0x04005DDE RID: 24030
		internal const string AssemblyAttributeName = "Assembly";

		// Token: 0x04005DDF RID: 24031
		internal const string NamespaceAttributeName = "Namespace";

		// Token: 0x04005DE0 RID: 24032
		internal const string TypeNameAttributeName = "TypeName";

		// Token: 0x04005DE1 RID: 24033
		internal const string UnsafeErrorMessageAttributeName = "UnsafeErrorMessage";

		// Token: 0x04005DE2 RID: 24034
		private string _assemblyString;

		// Token: 0x04005DE3 RID: 24035
		private string _namespace;

		// Token: 0x04005DE4 RID: 24036
		private string _typeName;

		// Token: 0x04005DE5 RID: 24037
		private string _unsafeErrorMessage;

		// Token: 0x04005DE6 RID: 24038
		private string _assemblyNormalizedName;
	}
}
