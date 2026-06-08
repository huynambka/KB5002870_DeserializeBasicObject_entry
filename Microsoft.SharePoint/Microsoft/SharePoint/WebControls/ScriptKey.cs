using System;
using System.Reflection;

namespace Microsoft.SharePoint.WebControls
{
	// Token: 0x02000D91 RID: 3473
	internal class ScriptKey
	{
		// Token: 0x060095D7 RID: 38359 RVA: 0x00403A7D File Offset: 0x00401C7D
		internal ScriptKey(Type type, string key)
			: this(type, key, false, false)
		{
		}

		// Token: 0x060095D8 RID: 38360 RVA: 0x00403A89 File Offset: 0x00401C89
		internal ScriptKey(Type type, string key, bool isInclude, bool isResource)
		{
			this._type = type;
			if (string.IsNullOrEmpty(key))
			{
				key = null;
			}
			this._key = key;
			this._isInclude = isInclude;
			this._isResource = isResource;
		}

		// Token: 0x17002D01 RID: 11521
		// (get) Token: 0x060095D9 RID: 38361 RVA: 0x00403AB9 File Offset: 0x00401CB9
		public Assembly Assembly
		{
			get
			{
				if (!(this._type == null))
				{
					return this._type.Assembly;
				}
				return null;
			}
		}

		// Token: 0x17002D02 RID: 11522
		// (get) Token: 0x060095DA RID: 38362 RVA: 0x00403AD6 File Offset: 0x00401CD6
		public bool IsResource
		{
			get
			{
				return this._isResource;
			}
		}

		// Token: 0x17002D03 RID: 11523
		// (get) Token: 0x060095DB RID: 38363 RVA: 0x00403ADE File Offset: 0x00401CDE
		public string Key
		{
			get
			{
				return this._key;
			}
		}

		// Token: 0x060095DC RID: 38364 RVA: 0x00403AE6 File Offset: 0x00401CE6
		internal static int CombineHashCodes(int h1, int h2)
		{
			return ((h1 << 5) + h1) ^ h2;
		}

		// Token: 0x060095DD RID: 38365 RVA: 0x00403AEF File Offset: 0x00401CEF
		internal static int CombineHashCodes(int h1, int h2, int h3)
		{
			return ScriptKey.CombineHashCodes(ScriptKey.CombineHashCodes(h1, h2), h3);
		}

		// Token: 0x060095DE RID: 38366 RVA: 0x00403AFE File Offset: 0x00401CFE
		public override int GetHashCode()
		{
			return ScriptKey.CombineHashCodes(this._type.GetHashCode(), this._key.GetHashCode(), this._isInclude.GetHashCode());
		}

		// Token: 0x060095DF RID: 38367 RVA: 0x00403B28 File Offset: 0x00401D28
		public override bool Equals(object o)
		{
			ScriptKey scriptKey = (ScriptKey)o;
			return scriptKey._type == this._type && scriptKey._key == this._key && scriptKey._isInclude == this._isInclude;
		}

		// Token: 0x0400536E RID: 21358
		private Type _type;

		// Token: 0x0400536F RID: 21359
		private string _key;

		// Token: 0x04005370 RID: 21360
		private bool _isInclude;

		// Token: 0x04005371 RID: 21361
		private bool _isResource;
	}
}
