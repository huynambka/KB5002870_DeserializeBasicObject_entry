using System;

namespace Microsoft.SharePoint
{
	// Token: 0x0200143B RID: 5179
	internal interface ISPFileSyncObject
	{
		// Token: 0x17003F21 RID: 16161
		// (get) Token: 0x0600CFD3 RID: 53203
		string ETag { get; }

		// Token: 0x17003F22 RID: 16162
		// (get) Token: 0x0600CFD4 RID: 53204
		bool Exists { get; }

		// Token: 0x17003F23 RID: 16163
		// (get) Token: 0x0600CFD5 RID: 53205
		SPListItem Item { get; }

		// Token: 0x0600CFD6 RID: 53206
		void MoveTo(SPResourcePath newUrl, string etagMatch, Guid originatorId, out string newETag, SPList list);

		// Token: 0x17003F24 RID: 16164
		// (get) Token: 0x0600CFD7 RID: 53207
		string Name { get; }

		// Token: 0x17003F25 RID: 16165
		// (get) Token: 0x0600CFD8 RID: 53208
		SPFolder ParentFolder { get; }

		// Token: 0x0600CFD9 RID: 53209
		void SetProperty(object key, object value);

		// Token: 0x0600CFDA RID: 53210
		void Update(string matchingETag, Guid originatorId, bool updateNoVersion, bool useIncomingCreatedTime, out string newETag);
	}
}
