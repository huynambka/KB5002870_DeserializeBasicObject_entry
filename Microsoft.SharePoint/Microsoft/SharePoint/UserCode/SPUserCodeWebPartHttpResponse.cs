using System;
using Microsoft.SharePoint.WebPartPages;

namespace Microsoft.SharePoint.UserCode
{
	// Token: 0x02001F67 RID: 8039
	[Serializable]
	internal sealed class SPUserCodeWebPartHttpResponse : SPUserCodeWebPartWrapperContextResponse
	{
		// Token: 0x17005FC6 RID: 24518
		// (get) Token: 0x06013DC5 RID: 81349 RVA: 0x007B25C5 File Offset: 0x007B07C5
		internal string AssemblyFullName
		{
			get
			{
				return this.m_assemblyFullName;
			}
		}

		// Token: 0x17005FC7 RID: 24519
		// (get) Token: 0x06013DC6 RID: 81350 RVA: 0x007B25CD File Offset: 0x007B07CD
		internal string TypeFullName
		{
			get
			{
				return this.m_typeFullName;
			}
		}

		// Token: 0x0400CFFD RID: 53245
		internal byte[] _output;

		// Token: 0x0400CFFE RID: 53246
		internal string _htmlContent;

		// Token: 0x0400CFFF RID: 53247
		internal object PageProperties;

		// Token: 0x0400D000 RID: 53248
		internal object PageStateCache;

		// Token: 0x0400D001 RID: 53249
		internal string Subtitle;

		// Token: 0x0400D002 RID: 53250
		internal string m_assemblyFullName;

		// Token: 0x0400D003 RID: 53251
		internal string m_typeFullName;

		// Token: 0x0400D004 RID: 53252
		internal UpdatePropertiesWebPartDataSet _updatedPropertiesDataSet;

		// Token: 0x0400D005 RID: 53253
		internal WebPartChromeDataSet _partChromeDataSet;

		// Token: 0x0400D006 RID: 53254
		internal SPEditorChromeEditorPartSettings _customPropertyGrid;

		// Token: 0x0400D007 RID: 53255
		internal SPEditorChromeEditorPartSettings[] _editorPartsSettings;
	}
}
