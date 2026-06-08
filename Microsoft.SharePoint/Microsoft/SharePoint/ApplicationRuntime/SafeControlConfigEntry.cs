using System;
using System.Text;

namespace Microsoft.SharePoint.ApplicationRuntime
{
	// Token: 0x02000FB7 RID: 4023
	internal abstract class SafeControlConfigEntry
	{
		// Token: 0x0600A370 RID: 41840 RVA: 0x00420113 File Offset: 0x0041E313
		internal SafeControlConfigEntry(bool isSafe, bool SafeForAppWeb, bool allowRemoteDesigner, bool safeAgainstScript, bool allowPropertiesTraversal = false)
		{
			this._isSafe = isSafe;
			this._SafeForAppWeb = SafeForAppWeb;
			this._allowRemoteDesigner = allowRemoteDesigner;
			this._safeAgainstScript = safeAgainstScript;
			this._allowPropertiesTraversal = allowPropertiesTraversal;
		}

		// Token: 0x170031C0 RID: 12736
		// (get) Token: 0x0600A371 RID: 41841 RVA: 0x00420140 File Offset: 0x0041E340
		internal bool IsSafe
		{
			get
			{
				return this._isSafe;
			}
		}

		// Token: 0x170031C1 RID: 12737
		// (get) Token: 0x0600A372 RID: 41842 RVA: 0x00420148 File Offset: 0x0041E348
		internal bool SafeForAppWeb
		{
			get
			{
				return this._SafeForAppWeb;
			}
		}

		// Token: 0x170031C2 RID: 12738
		// (get) Token: 0x0600A373 RID: 41843 RVA: 0x00420150 File Offset: 0x0041E350
		internal bool AllowRemoteDesigner
		{
			get
			{
				return this._allowRemoteDesigner;
			}
		}

		// Token: 0x170031C3 RID: 12739
		// (get) Token: 0x0600A374 RID: 41844 RVA: 0x00420158 File Offset: 0x0041E358
		internal bool SafeAgainstScript
		{
			get
			{
				return this._safeAgainstScript;
			}
		}

		// Token: 0x170031C4 RID: 12740
		// (get) Token: 0x0600A375 RID: 41845 RVA: 0x00420160 File Offset: 0x0041E360
		internal bool AllowPropertiesTraversal
		{
			get
			{
				return this._allowPropertiesTraversal;
			}
		}

		// Token: 0x0600A376 RID: 41846
		internal abstract void AppendConfigEntryHash(StringBuilder sb);

		// Token: 0x0600A377 RID: 41847
		internal abstract SafeControlConfigEntry Clone();

		// Token: 0x0600A378 RID: 41848 RVA: 0x00420168 File Offset: 0x0041E368
		protected void AppendBaseEntryHash(StringBuilder sb)
		{
			sb.Append("b");
			sb.Append(this.IsSafe ? "1" : "0");
			sb.Append("a");
			sb.Append(this.AllowRemoteDesigner ? "1" : "0");
			sb.Append("c");
			sb.Append(this.SafeAgainstScript ? "1" : "0");
			sb.Append("d");
			sb.Append(this.SafeForAppWeb ? "1" : "0");
			sb.Append("e");
			sb.Append(this.AllowPropertiesTraversal ? "1" : "0");
		}

		// Token: 0x04005DCE RID: 24014
		internal const string TagName = "SafeControl";

		// Token: 0x04005DCF RID: 24015
		internal const string SafeAttributeName = "Safe";

		// Token: 0x04005DD0 RID: 24016
		internal const string SafeForAppWebAttributeName = "SafeForAppWeb";

		// Token: 0x04005DD1 RID: 24017
		internal const string AllowRemoteDesignerAttributeName = "AllowRemoteDesigner";

		// Token: 0x04005DD2 RID: 24018
		internal const string SafeAgainstScriptAttributeName = "SafeAgainstScript";

		// Token: 0x04005DD3 RID: 24019
		internal const string AllowPropertiesTraversalAttributeName = "AllowPropertiesTraversal";

		// Token: 0x04005DD4 RID: 24020
		private bool _isSafe;

		// Token: 0x04005DD5 RID: 24021
		private bool _SafeForAppWeb;

		// Token: 0x04005DD6 RID: 24022
		private bool _allowRemoteDesigner;

		// Token: 0x04005DD7 RID: 24023
		private bool _safeAgainstScript;

		// Token: 0x04005DD8 RID: 24024
		private bool _allowPropertiesTraversal;
	}
}
