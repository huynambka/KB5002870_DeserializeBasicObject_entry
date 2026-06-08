using System;
using System.Globalization;
using Microsoft.SharePoint.Client;

namespace Microsoft.SharePoint
{
	// Token: 0x02001485 RID: 5253
	[SubsetCallableType]
	[ClientCallableType(Name = "FileVersionEvent", ServerTypeId = "{478A36FE-CD3D-4F97-99DA-D373D2C2E6E4}")]
	internal class SPFileVersionEvent
	{
		// Token: 0x0600D4B7 RID: 54455 RVA: 0x00544CFF File Offset: 0x00542EFF
		public SPFileVersionEvent(int id, SPFile file, int verisonId, SPFileVersionEventType type, int userId, DateTime time)
		{
			this.m_id = id;
			this.m_file = file;
			this.m_versionId = verisonId;
			this.m_type = type;
			this.m_userId = userId;
			this.m_time = time.ToUniversalTime();
		}

		// Token: 0x170040EE RID: 16622
		// (get) Token: 0x0600D4B8 RID: 54456 RVA: 0x00544D39 File Offset: 0x00542F39
		public int ID
		{
			get
			{
				return this.m_id;
			}
		}

		// Token: 0x170040EF RID: 16623
		// (get) Token: 0x0600D4B9 RID: 54457 RVA: 0x00544D41 File Offset: 0x00542F41
		public SPFile File
		{
			get
			{
				return this.m_file;
			}
		}

		// Token: 0x170040F0 RID: 16624
		// (get) Token: 0x0600D4BA RID: 54458 RVA: 0x00544D49 File Offset: 0x00542F49
		public int VersionId
		{
			get
			{
				return this.m_versionId;
			}
		}

		// Token: 0x170040F1 RID: 16625
		// (get) Token: 0x0600D4BB RID: 54459 RVA: 0x00544D51 File Offset: 0x00542F51
		[ClientCallable(Name = "EventType")]
		public SPFileVersionEventType Type
		{
			get
			{
				return this.m_type;
			}
		}

		// Token: 0x170040F2 RID: 16626
		// (get) Token: 0x0600D4BC RID: 54460 RVA: 0x00544D59 File Offset: 0x00542F59
		[ClientCallable]
		public DateTime Time
		{
			get
			{
				return this.m_time;
			}
		}

		// Token: 0x170040F3 RID: 16627
		// (get) Token: 0x0600D4BD RID: 54461 RVA: 0x00544D61 File Offset: 0x00542F61
		public SPUser User
		{
			get
			{
				if (this.m_user == null && this.m_userId > 0)
				{
					this.m_user = this.File.Web.SiteUsers.GetByIDNoThrow(this.m_userId);
				}
				return this.m_user;
			}
		}

		// Token: 0x170040F4 RID: 16628
		// (get) Token: 0x0600D4BE RID: 54462 RVA: 0x00544D9B File Offset: 0x00542F9B
		[ClientCallable]
		internal string Editor
		{
			get
			{
				if (this.User != null)
				{
					return this.User.Name;
				}
				return string.Empty;
			}
		}

		// Token: 0x170040F5 RID: 16629
		// (get) Token: 0x0600D4BF RID: 54463 RVA: 0x00544DB6 File Offset: 0x00542FB6
		[ClientCallable]
		internal string EditorEmail
		{
			get
			{
				if (this.User != null)
				{
					return this.User.Email;
				}
				return string.Empty;
			}
		}

		// Token: 0x170040F6 RID: 16630
		// (get) Token: 0x0600D4C0 RID: 54464 RVA: 0x00544DD4 File Offset: 0x00542FD4
		[ClientCallableProperty(SetProperty = false)]
		internal SharedWithUser SharedByUser
		{
			get
			{
				if (this.Type != SPFileVersionEventType.Share)
				{
					return null;
				}
				SPListItem item = this.File.Item;
				SharedWithUserCollection sharedWithUserCollection = item.FetchSharedWithArray(this.Time, true);
				if (sharedWithUserCollection.Count == 1)
				{
					return sharedWithUserCollection[0];
				}
				return null;
			}
		}

		// Token: 0x170040F7 RID: 16631
		// (get) Token: 0x0600D4C1 RID: 54465 RVA: 0x00544E18 File Offset: 0x00543018
		[ClientCallableProperty(SetProperty = false)]
		internal SharedWithUserCollection SharedWithUsers
		{
			get
			{
				if (this.Type != SPFileVersionEventType.Share)
				{
					return null;
				}
				SPListItem item = this.File.Item;
				return item.FetchSharedWithArray(this.Time, false);
			}
		}

		// Token: 0x170040F8 RID: 16632
		// (get) Token: 0x0600D4C2 RID: 54466 RVA: 0x00544E49 File Offset: 0x00543049
		internal int UserId
		{
			get
			{
				return this.m_userId;
			}
		}

		// Token: 0x0600D4C3 RID: 54467 RVA: 0x00544E54 File Offset: 0x00543054
		public override string ToString()
		{
			return string.Format(CultureInfo.InvariantCulture, "[SPFileVersionEvent ID = {0}, Type={1}]", new object[] { this.ID, this.Type });
		}

		// Token: 0x04008698 RID: 34456
		private SPFile m_file;

		// Token: 0x04008699 RID: 34457
		private int m_id;

		// Token: 0x0400869A RID: 34458
		private int m_versionId;

		// Token: 0x0400869B RID: 34459
		private SPFileVersionEventType m_type;

		// Token: 0x0400869C RID: 34460
		private SPUser m_user;

		// Token: 0x0400869D RID: 34461
		private int m_userId;

		// Token: 0x0400869E RID: 34462
		private DateTime m_time;
	}
}
