using System;
using System.Security.Permissions;
using Microsoft.SharePoint.Client;
using Microsoft.SharePoint.Internal;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint
{
	// Token: 0x02001352 RID: 4946
	[ClientCallableType(Name = "CheckedOutFile", ServerTypeId = "{f1ab6895-066d-4b51-86bc-afdda92e5a8c}", FactoryType = typeof(SPObjectFactory), ObjectIdentityPropertyName = "CanonicalId")]
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	public sealed class SPCheckedOutFile
	{
		// Token: 0x0600C5BC RID: 50620 RVA: 0x004FBE30 File Offset: 0x004FA030
		internal SPCheckedOutFile(SPWeb web, SPDocumentLibrary list, string dirName, string leafName, int listItemId, int checkedOutById, string checkedOutByName, string checkedOutByEmail, DateTime timeLastModified, long length)
		{
			if (web == null)
			{
				throw new ArgumentNullException("web");
			}
			if (list == null)
			{
				throw new ArgumentNullException("list");
			}
			if (string.IsNullOrEmpty(dirName))
			{
				throw new ArgumentException(SPUtility.GetStringNullOrEmptyMessage("dirName"));
			}
			if (leafName == null || leafName.Length == 0)
			{
				throw new ArgumentException(SPUtility.GetStringNullOrEmptyMessage("leafName"));
			}
			if (listItemId <= 0)
			{
				throw new ArgumentOutOfRangeException("listItemId");
			}
			if (string.IsNullOrEmpty(checkedOutByName))
			{
				throw new ArgumentException(SPUtility.GetStringNullOrEmptyMessage("checkedOutByName"));
			}
			if (checkedOutByEmail == null)
			{
				checkedOutByEmail = string.Empty;
			}
			this.m_web = web;
			this.m_list = list;
			this.m_dirName = dirName;
			this.m_leafName = leafName;
			this.m_listItemId = listItemId;
			this.m_checkedOutById = checkedOutById;
			this.m_checkedOutByName = checkedOutByName;
			this.m_checkedOutByEmail = checkedOutByEmail;
			this.m_timeLastModified = timeLastModified;
			this.m_length = length;
		}

		// Token: 0x17003B90 RID: 15248
		// (get) Token: 0x0600C5BD RID: 50621 RVA: 0x004FBF15 File Offset: 0x004FA115
		public string Url
		{
			get
			{
				if (this.m_dirName.Length == 0)
				{
					return this.m_leafName;
				}
				return this.m_dirName + "/" + this.m_leafName;
			}
		}

		// Token: 0x17003B91 RID: 15249
		// (get) Token: 0x0600C5BE RID: 50622 RVA: 0x004FBF41 File Offset: 0x004FA141
		public SPResourcePath Path
		{
			get
			{
				return SPResourcePath.FromDecodedUrl(this.Url);
			}
		}

		// Token: 0x17003B92 RID: 15250
		// (get) Token: 0x0600C5BF RID: 50623 RVA: 0x004FBF50 File Offset: 0x004FA150
		[ClientCallable(IsBeta = true)]
		public SPResourcePath ServerRelativePath
		{
			get
			{
				if (this.m_web.ServerRelativeUrl == "/")
				{
					return SPResourcePath.Concat(this.m_web.ServerRelativePath, this.Path);
				}
				return SPResourcePath.Concat(this.m_web.ServerRelativePath, SPResourcePath.DirectorySeparator, this.Path);
			}
		}

		// Token: 0x17003B93 RID: 15251
		// (get) Token: 0x0600C5C0 RID: 50624 RVA: 0x004FBFA6 File Offset: 0x004FA1A6
		public string DirName
		{
			get
			{
				return this.m_dirName;
			}
		}

		// Token: 0x17003B94 RID: 15252
		// (get) Token: 0x0600C5C1 RID: 50625 RVA: 0x004FBFAE File Offset: 0x004FA1AE
		public string LeafName
		{
			get
			{
				return this.m_leafName;
			}
		}

		// Token: 0x17003B95 RID: 15253
		// (get) Token: 0x0600C5C2 RID: 50626 RVA: 0x004FBFB6 File Offset: 0x004FA1B6
		public int ListItemId
		{
			get
			{
				return this.m_listItemId;
			}
		}

		// Token: 0x17003B96 RID: 15254
		// (get) Token: 0x0600C5C3 RID: 50627 RVA: 0x004FBFBE File Offset: 0x004FA1BE
		[ClientCallableProperty(ExcludeFromDefaultRetrieve = true, IsBeta = true)]
		public SPUser CheckedOutBy
		{
			get
			{
				if (this.m_checkedOutBy != null)
				{
					return this.m_checkedOutBy;
				}
				this.m_checkedOutBy = this.m_web.SiteUsers.GetByID(this.m_checkedOutById);
				return this.m_checkedOutBy;
			}
		}

		// Token: 0x17003B97 RID: 15255
		// (get) Token: 0x0600C5C4 RID: 50628 RVA: 0x004FBFF1 File Offset: 0x004FA1F1
		[ClientCallable(IsBeta = true)]
		public int CheckedOutById
		{
			get
			{
				return this.m_checkedOutById;
			}
		}

		// Token: 0x17003B98 RID: 15256
		// (get) Token: 0x0600C5C5 RID: 50629 RVA: 0x004FBFF9 File Offset: 0x004FA1F9
		private static bool UsePath
		{
			get
			{
				return SPResourcePathFlight.UsePathAPIWithInactiveKillSwitch(SPCheckedOutFile.s_supportPoundPercent, "11/30/2016", "Support PoundPercent for Theming");
			}
		}

		// Token: 0x17003B99 RID: 15257
		// (get) Token: 0x0600C5C6 RID: 50630 RVA: 0x004FC00F File Offset: 0x004FA20F
		public string CheckedOutByName
		{
			get
			{
				return this.m_checkedOutByName;
			}
		}

		// Token: 0x17003B9A RID: 15258
		// (get) Token: 0x0600C5C7 RID: 50631 RVA: 0x004FC017 File Offset: 0x004FA217
		public string CheckedOutByEmail
		{
			get
			{
				return this.m_checkedOutByEmail;
			}
		}

		// Token: 0x17003B9B RID: 15259
		// (get) Token: 0x0600C5C8 RID: 50632 RVA: 0x004FC01F File Offset: 0x004FA21F
		public DateTime TimeLastModified
		{
			get
			{
				return this.m_timeLastModified;
			}
		}

		// Token: 0x17003B9C RID: 15260
		// (get) Token: 0x0600C5C9 RID: 50633 RVA: 0x004FC027 File Offset: 0x004FA227
		public long Length
		{
			get
			{
				return this.m_length;
			}
		}

		// Token: 0x17003B9D RID: 15261
		// (get) Token: 0x0600C5CA RID: 50634 RVA: 0x004FC030 File Offset: 0x004FA230
		public string ImageUrl
		{
			get
			{
				if (this.m_imageUrl != null)
				{
					return this.m_imageUrl;
				}
				this.m_imageUrl = SPUtility.GetImagesRoot(this.m_web.Site) + SPUtility.MapToIcon(this.m_web, this.LeafName, string.Empty);
				return this.m_imageUrl;
			}
		}

		// Token: 0x17003B9E RID: 15262
		// (get) Token: 0x0600C5CB RID: 50635 RVA: 0x004FC083 File Offset: 0x004FA283
		internal string CanonicalId
		{
			get
			{
				return SPObjectFactory.GetCheckedOutFileCanonicalId(this);
			}
		}

		// Token: 0x17003B9F RID: 15263
		// (get) Token: 0x0600C5CC RID: 50636 RVA: 0x004FC08B File Offset: 0x004FA28B
		internal SPDocumentLibrary DocumentLibrary
		{
			get
			{
				return this.m_list;
			}
		}

		// Token: 0x17003BA0 RID: 15264
		// (get) Token: 0x0600C5CD RID: 50637 RVA: 0x004FC093 File Offset: 0x004FA293
		private SPFile File
		{
			get
			{
				if (SPCheckedOutFile.UsePath)
				{
					return new SPFile(this.m_web, this.Path);
				}
				return new SPFile(this.m_web, this.Url);
			}
		}

		// Token: 0x0600C5CE RID: 50638 RVA: 0x004FC0BF File Offset: 0x004FA2BF
		public void Delete()
		{
			this.File.Delete();
			this.m_list.m_checkedOutFiles = null;
		}

		// Token: 0x0600C5CF RID: 50639 RVA: 0x004FC0D8 File Offset: 0x004FA2D8
		[ClientCallableMethod(IsBeta = true)]
		public void TakeOverCheckOut()
		{
			if (this.m_web.DoesUserHavePermissions(SPBasePermissions.ManageLists))
			{
				this.m_list.TakeOverCheckedOutFile(this.Url);
				return;
			}
			throw new UnauthorizedAccessException("Needs ManageLists Permission");
		}

		// Token: 0x04007470 RID: 29808
		private readonly SPWeb m_web;

		// Token: 0x04007471 RID: 29809
		private readonly SPDocumentLibrary m_list;

		// Token: 0x04007472 RID: 29810
		private readonly string m_dirName;

		// Token: 0x04007473 RID: 29811
		private readonly string m_leafName;

		// Token: 0x04007474 RID: 29812
		private readonly int m_listItemId;

		// Token: 0x04007475 RID: 29813
		private readonly int m_checkedOutById;

		// Token: 0x04007476 RID: 29814
		private readonly string m_checkedOutByName;

		// Token: 0x04007477 RID: 29815
		private readonly string m_checkedOutByEmail;

		// Token: 0x04007478 RID: 29816
		private readonly DateTime m_timeLastModified;

		// Token: 0x04007479 RID: 29817
		private readonly long m_length;

		// Token: 0x0400747A RID: 29818
		private SPUser m_checkedOutBy;

		// Token: 0x0400747B RID: 29819
		private string m_imageUrl;

		// Token: 0x0400747C RID: 29820
		private static readonly Guid s_supportPoundPercent = new Guid("F44D352C-EBF4-4F45-9358-B4676831D396");
	}
}
