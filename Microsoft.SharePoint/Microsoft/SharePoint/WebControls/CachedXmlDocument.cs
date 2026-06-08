using System;
using System.Xml;

namespace Microsoft.SharePoint.WebControls
{
	// Token: 0x02003039 RID: 12345
	internal class CachedXmlDocument : ICacheableErrorObject
	{
		// Token: 0x170099B4 RID: 39348
		// (get) Token: 0x0601DE66 RID: 122470 RVA: 0x00A51D57 File Offset: 0x00A4FF57
		// (set) Token: 0x0601DE67 RID: 122471 RVA: 0x00A51D5F File Offset: 0x00A4FF5F
		public DateTime LastCacheCheck
		{
			get
			{
				return this._timeOfLastCachecheck;
			}
			set
			{
				this._timeOfLastCachecheck = value;
			}
		}

		// Token: 0x170099B5 RID: 39349
		// (get) Token: 0x0601DE68 RID: 122472 RVA: 0x00A51D68 File Offset: 0x00A4FF68
		// (set) Token: 0x0601DE69 RID: 122473 RVA: 0x00A51D70 File Offset: 0x00A4FF70
		public DateTime LastModifiedOfDoc
		{
			get
			{
				return this._timeOfLastModified;
			}
			set
			{
				this._timeOfLastModified = value;
			}
		}

		// Token: 0x170099B6 RID: 39350
		// (get) Token: 0x0601DE6A RID: 122474 RVA: 0x00A51D79 File Offset: 0x00A4FF79
		// (set) Token: 0x0601DE6B RID: 122475 RVA: 0x00A51D81 File Offset: 0x00A4FF81
		public XmlDocument DataDocument
		{
			get
			{
				return this._dataDocument;
			}
			set
			{
				this._dataDocument = value;
			}
		}

		// Token: 0x170099B7 RID: 39351
		// (get) Token: 0x0601DE6C RID: 122476 RVA: 0x00A51D8A File Offset: 0x00A4FF8A
		// (set) Token: 0x0601DE6D RID: 122477 RVA: 0x00A51D92 File Offset: 0x00A4FF92
		public Exception ExceptionObject
		{
			get
			{
				return this._exceptionObject;
			}
			set
			{
				this._exceptionObject = value;
			}
		}

		// Token: 0x170099B8 RID: 39352
		// (get) Token: 0x0601DE6E RID: 122478 RVA: 0x00A51D9B File Offset: 0x00A4FF9B
		public bool IsObjectInErrorState
		{
			get
			{
				return this.ExceptionObject != null;
			}
		}

		// Token: 0x04019024 RID: 102436
		private DateTime _timeOfLastCachecheck;

		// Token: 0x04019025 RID: 102437
		private DateTime _timeOfLastModified;

		// Token: 0x04019026 RID: 102438
		private XmlDocument _dataDocument;

		// Token: 0x04019027 RID: 102439
		private Exception _exceptionObject;
	}
}
