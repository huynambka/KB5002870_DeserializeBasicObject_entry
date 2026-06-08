using System;

namespace Microsoft.SharePoint.UserCode
{
	// Token: 0x02001F62 RID: 8034
	[Serializable]
	internal sealed class WorkerRequestData
	{
		// Token: 0x0400CFC0 RID: 53184
		internal string[] _serverVariableKeys;

		// Token: 0x0400CFC1 RID: 53185
		internal string[] _serverVariableValues;

		// Token: 0x0400CFC2 RID: 53186
		internal string[][] _unknownHeaders;

		// Token: 0x0400CFC3 RID: 53187
		internal string[] _knownHeaders;

		// Token: 0x0400CFC4 RID: 53188
		internal byte[] _inputStream;

		// Token: 0x0400CFC5 RID: 53189
		internal string _filePath;

		// Token: 0x0400CFC6 RID: 53190
		internal string _queryString;

		// Token: 0x0400CFC7 RID: 53191
		internal string _rawUrl;

		// Token: 0x0400CFC8 RID: 53192
		internal string _pathInfo;

		// Token: 0x0400CFC9 RID: 53193
		internal bool _haveSPContext;

		// Token: 0x0400CFCA RID: 53194
		internal Guid _spContextListId;

		// Token: 0x0400CFCB RID: 53195
		internal int _spContextItemId;

		// Token: 0x0400CFCC RID: 53196
		internal bool _spContextIsDesignTime;
	}
}
