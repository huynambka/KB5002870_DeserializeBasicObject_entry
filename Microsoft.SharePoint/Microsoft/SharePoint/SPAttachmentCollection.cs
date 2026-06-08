using System;
using System.Collections;
using System.Globalization;
using System.Security.Permissions;
using Microsoft.SharePoint.Client;
using Microsoft.SharePoint.Internal;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint
{
	// Token: 0x0200129C RID: 4764
	[SubsetCallableType]
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
	public class SPAttachmentCollection : ICollection, IEnumerable
	{
		// Token: 0x0600BCAA RID: 48298 RVA: 0x004C7FA8 File Offset: 0x004C61A8
		internal SPAttachmentCollection(SPListItem spItem, SPResourcePath strServerRelativeUrlPrefix, uint uiRowCount, object[,] objArrAttachments)
		{
			this.m_spItem = spItem;
			this.m_strServerRelativeUrlPrefix = strServerRelativeUrlPrefix;
			this.m_Attachments = new ArrayList();
			this.m_AttachmentsToBeAdded = new ArrayList();
			this.m_AttachmentsToBeDeleted = new ArrayList();
			this.m_AttachmentsToBeRecycled = new ArrayList();
			this.m_AttachmentNamesToBeDeleted = new ArrayList();
			this.m_AttachmentNamesToBeRecycled = new ArrayList();
			if (this.m_strServerRelativeUrlPrefix != null)
			{
				int num = 0;
				while ((long)num < (long)((ulong)uiRowCount))
				{
					SPAttachment spattachment = new SPAttachment((byte[])objArrAttachments[0, num], SPResourcePath.FromDecodedUrl((string)objArrAttachments[1, num]), null);
					this.m_Attachments.Add(spattachment);
					num++;
				}
			}
		}

		// Token: 0x17003870 RID: 14448
		// (get) Token: 0x0600BCAB RID: 48299 RVA: 0x004C805C File Offset: 0x004C625C
		[PoundPercentUnsafe(ID = "8570b726-b891-40d8-a7fd-212f246dcad9", AlternateNotImplemented = false)]
		public string UrlPrefix
		{
			get
			{
				return SPResourcePath.GetDecodedUrlOrDefault(this.PathPrefix);
			}
		}

		// Token: 0x17003871 RID: 14449
		// (get) Token: 0x0600BCAC RID: 48300 RVA: 0x004C806C File Offset: 0x004C626C
		public SPResourcePath PathPrefix
		{
			get
			{
				if (null == this.m_strFullUrlPrefix)
				{
					this.m_strFullUrlPrefix = this.m_spItem.ListItems.List.Lists.Web.Site.MakeFullUrl(this.m_strServerRelativeUrlPrefix);
					this.m_strFullUrlPrefix = SPResourcePath.Concat(this.m_strFullUrlPrefix, SPResourcePath.FromDecodedUrl("/"));
				}
				return this.m_strFullUrlPrefix;
			}
		}

		// Token: 0x17003872 RID: 14450
		// (get) Token: 0x0600BCAD RID: 48301 RVA: 0x004C80D8 File Offset: 0x004C62D8
		public int Count
		{
			[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
			get
			{
				return this.m_Attachments.Count;
			}
		}

		// Token: 0x0600BCAE RID: 48302 RVA: 0x004C80E8 File Offset: 0x004C62E8
		private static string GetIDListString(ArrayList list)
		{
			string text = null;
			foreach (object obj in list)
			{
				text = text + ((Guid)obj).ToString("D", CultureInfo.InvariantCulture) + ";";
			}
			return text;
		}

		// Token: 0x17003873 RID: 14451
		// (get) Token: 0x0600BCAF RID: 48303 RVA: 0x004C8158 File Offset: 0x004C6358
		internal string ServerRelativeUrlPrefix
		{
			get
			{
				return SPResourcePath.GetDecodedUrlOrDefault(this.m_strServerRelativeUrlPrefix);
			}
		}

		// Token: 0x17003874 RID: 14452
		// (get) Token: 0x0600BCB0 RID: 48304 RVA: 0x004C8165 File Offset: 0x004C6365
		internal SPResourcePath ServerRelativePathPrefix
		{
			get
			{
				return this.m_strServerRelativeUrlPrefix;
			}
		}

		// Token: 0x0600BCB1 RID: 48305 RVA: 0x004C8170 File Offset: 0x004C6370
		private static string GetNameListString(ArrayList list)
		{
			string text = null;
			foreach (object obj in list)
			{
				string text2 = (string)obj;
				text = text + text2 + ";";
			}
			return text;
		}

		// Token: 0x17003875 RID: 14453
		// (get) Token: 0x0600BCB2 RID: 48306 RVA: 0x004C81D0 File Offset: 0x004C63D0
		internal string FilesToBeDeleted
		{
			get
			{
				return SPAttachmentCollection.GetIDListString(this.m_AttachmentsToBeDeleted);
			}
		}

		// Token: 0x17003876 RID: 14454
		// (get) Token: 0x0600BCB3 RID: 48307 RVA: 0x004C81DD File Offset: 0x004C63DD
		internal string FilesToBeRecycled
		{
			get
			{
				return SPAttachmentCollection.GetIDListString(this.m_AttachmentsToBeRecycled);
			}
		}

		// Token: 0x17003877 RID: 14455
		// (get) Token: 0x0600BCB4 RID: 48308 RVA: 0x004C81EA File Offset: 0x004C63EA
		internal string FileNamesToBeDeleted
		{
			get
			{
				return SPAttachmentCollection.GetNameListString(this.m_AttachmentNamesToBeDeleted);
			}
		}

		// Token: 0x17003878 RID: 14456
		// (get) Token: 0x0600BCB5 RID: 48309 RVA: 0x004C81F7 File Offset: 0x004C63F7
		internal string FileNamesToBeRecycled
		{
			get
			{
				return SPAttachmentCollection.GetNameListString(this.m_AttachmentNamesToBeRecycled);
			}
		}

		// Token: 0x17003879 RID: 14457
		// (get) Token: 0x0600BCB6 RID: 48310 RVA: 0x004C8204 File Offset: 0x004C6404
		internal string[] FileNamesToBeAdded
		{
			get
			{
				string[] array = new string[this.m_AttachmentsToBeAdded.Count];
				for (int i = 0; i < this.m_AttachmentsToBeAdded.Count; i++)
				{
					array[i] = SPResourcePath.GetDecodedUrlOrDefault(((SPAttachment)this.m_AttachmentsToBeAdded[i]).FileName);
				}
				return array;
			}
		}

		// Token: 0x1700387A RID: 14458
		// (get) Token: 0x0600BCB7 RID: 48311 RVA: 0x004C8258 File Offset: 0x004C6458
		internal object[] FileContentsToBeAdded
		{
			get
			{
				object[] array = new object[this.m_AttachmentsToBeAdded.Count];
				for (int i = 0; i < this.m_AttachmentsToBeAdded.Count; i++)
				{
					array[i] = ((SPAttachment)this.m_AttachmentsToBeAdded[i]).Data;
				}
				return array;
			}
		}

		// Token: 0x0600BCB8 RID: 48312 RVA: 0x004C82A8 File Offset: 0x004C64A8
		private int FindIndexByFileName(SPResourcePath FileName)
		{
			int num = 0;
			while (num < this.Count && !SPUtility.StsCompareStrings(SPResourcePath.GetDecodedUrlOrDefault(((SPAttachment)this.m_Attachments[num]).FileName), SPResourcePath.GetDecodedUrlOrDefault(FileName)))
			{
				num++;
			}
			return num;
		}

		// Token: 0x0600BCB9 RID: 48313 RVA: 0x004C82F4 File Offset: 0x004C64F4
		private int FindIndexById(Guid rowId)
		{
			int num = 0;
			while (num < this.Count && !(((SPAttachment)this.m_Attachments[num]).ROWID == rowId))
			{
				num++;
			}
			return num;
		}

		// Token: 0x1700387B RID: 14459
		public string this[int iIndex]
		{
			get
			{
				if (iIndex < 0 || iIndex >= this.Count)
				{
					throw new ArgumentOutOfRangeException();
				}
				return SPResourcePath.GetDecodedUrlOrDefault(this.GetAttachmentByIndex(iIndex).FileName);
			}
		}

		// Token: 0x0600BCBB RID: 48315 RVA: 0x004C8359 File Offset: 0x004C6559
		internal SPAttachment GetAttachmentByIndex(int iIndex)
		{
			if (iIndex < 0 || iIndex >= this.Count)
			{
				throw new ArgumentOutOfRangeException("iIndex");
			}
			return (SPAttachment)this.m_Attachments[iIndex];
		}

		// Token: 0x0600BCBC RID: 48316 RVA: 0x004C8384 File Offset: 0x004C6584
		internal void AddAttachment(SPResourcePath leafName, byte[] data)
		{
			SPAttachment spattachment = new SPAttachment(null, leafName, data);
			this.m_Attachments.Add(spattachment);
			this.m_AttachmentsToBeAdded.Add(spattachment);
		}

		// Token: 0x0600BCBD RID: 48317 RVA: 0x004C83B4 File Offset: 0x004C65B4
		public string AddNow(string leafName, byte[] data)
		{
			SPResourcePath spresourcePath = SPAttachmentCollection.CanonicalizeFileName(leafName);
			return SPResourcePath.GetDecodedUrlOrDefault(this.AddNow(spresourcePath, data));
		}

		// Token: 0x0600BCBE RID: 48318 RVA: 0x004C83D8 File Offset: 0x004C65D8
		public SPResourcePath AddNow(SPResourcePath leafName, byte[] data)
		{
			if (null == this.m_strServerRelativeUrlPrefix)
			{
				throw new SPException(SPResource.GetString("AttachToNewItemError", new object[0]));
			}
			if (data == null)
			{
				throw new ArgumentNullException();
			}
			SPResourcePath spresourcePath = SPResourcePath.Concat(this.m_strServerRelativeUrlPrefix, leafName);
			this.AddAttachment(leafName, data);
			SPModerationInformation moderationInformation = this.m_spItem.ModerationInformation;
			if (moderationInformation != null && moderationInformation.Status == SPModerationStatusType.Approved && this.m_spItem.ParentList.DoesUserHavePermissions(SPBasePermissions.ApproveItems))
			{
				moderationInformation.Status = SPModerationStatusType.Approved;
			}
			this.m_spItem.Update();
			return this.m_spItem.ListItems.List.Lists.Web.GetWebRelativeUrlFromUrl(spresourcePath, true, false);
		}

		// Token: 0x0600BCBF RID: 48319 RVA: 0x004C8488 File Offset: 0x004C6688
		public void DeleteNow(string leafName)
		{
			SPResourcePath spresourcePath = SPAttachmentCollection.CanonicalizeFileName(leafName);
			this.DeleteNow(spresourcePath);
		}

		// Token: 0x0600BCC0 RID: 48320 RVA: 0x004C84A4 File Offset: 0x004C66A4
		public void DeleteNow(SPResourcePath leafName)
		{
			this.Delete(leafName);
			SPModerationInformation moderationInformation = this.m_spItem.ModerationInformation;
			if (moderationInformation != null && moderationInformation.Status == SPModerationStatusType.Approved && this.m_spItem.ParentList.DoesUserHavePermissions(SPBasePermissions.ApproveItems))
			{
				moderationInformation.Status = SPModerationStatusType.Approved;
			}
			this.m_spItem.Update();
		}

		// Token: 0x0600BCC1 RID: 48321 RVA: 0x004C84F8 File Offset: 0x004C66F8
		public void RecycleNow(string leafName)
		{
			SPResourcePath spresourcePath = SPAttachmentCollection.CanonicalizeFileName(leafName);
			this.RecycleNow(spresourcePath);
		}

		// Token: 0x0600BCC2 RID: 48322 RVA: 0x004C8514 File Offset: 0x004C6714
		public void RecycleNow(SPResourcePath leafName)
		{
			this.Recycle(leafName);
			SPModerationInformation moderationInformation = this.m_spItem.ModerationInformation;
			if (moderationInformation != null && moderationInformation.Status == SPModerationStatusType.Approved && this.m_spItem.ParentList.DoesUserHavePermissions(SPBasePermissions.ApproveItems))
			{
				moderationInformation.Status = SPModerationStatusType.Approved;
			}
			this.m_spItem.Update();
		}

		// Token: 0x0600BCC3 RID: 48323 RVA: 0x004C8568 File Offset: 0x004C6768
		public void Add(string leafName, byte[] data)
		{
			SPResourcePath spresourcePath = SPAttachmentCollection.CanonicalizeFileName(leafName);
			this.Add(spresourcePath, data);
		}

		// Token: 0x0600BCC4 RID: 48324 RVA: 0x004C8584 File Offset: 0x004C6784
		public void Add(SPResourcePath leafName, byte[] data)
		{
			if (data == null)
			{
				throw new ArgumentNullException();
			}
			int num = this.FindIndexByFileName(leafName);
			if (num < this.Count)
			{
				throw new SPException(SPResource.GetString("FileNameExists", new object[0]))
				{
					ErrorCode = -2130245374
				};
			}
			this.AddAttachment(leafName, data);
		}

		// Token: 0x0600BCC5 RID: 48325 RVA: 0x004C85D8 File Offset: 0x004C67D8
		private void DeleteCore(SPResourcePath leafName, Guid attachmentRowId, ArrayList listDeleted, ArrayList listNamesDeleted)
		{
			int num;
			if (leafName != null)
			{
				num = this.FindIndexByFileName(leafName);
			}
			else
			{
				num = this.FindIndexById(attachmentRowId);
			}
			if (num >= this.Count)
			{
				throw new ArgumentOutOfRangeException((leafName != null) ? "leafName" : "attachmentRowId");
			}
			SPAttachment spattachment = (SPAttachment)this.m_Attachments[num];
			if (spattachment.ROWID != Guid.Empty)
			{
				listDeleted.Add(spattachment.ROWID);
				listNamesDeleted.Add(spattachment.FileName.DecodedUrl);
			}
			else
			{
				this.m_AttachmentsToBeAdded.Remove(spattachment);
			}
			this.m_Attachments.RemoveAt(num);
		}

		// Token: 0x0600BCC6 RID: 48326 RVA: 0x004C8688 File Offset: 0x004C6888
		public void Delete(string leafName)
		{
			SPResourcePath spresourcePath = SPAttachmentCollection.CanonicalizeFileName(leafName);
			this.Delete(spresourcePath);
		}

		// Token: 0x0600BCC7 RID: 48327 RVA: 0x004C86A3 File Offset: 0x004C68A3
		public void Delete(SPResourcePath leafName)
		{
			this.DeleteCore(leafName, Guid.Empty, this.m_AttachmentsToBeDeleted, this.m_AttachmentNamesToBeDeleted);
		}

		// Token: 0x0600BCC8 RID: 48328 RVA: 0x004C86BD File Offset: 0x004C68BD
		internal void Delete(Guid attachmentRowId)
		{
			this.DeleteCore(null, attachmentRowId, this.m_AttachmentsToBeDeleted, this.m_AttachmentNamesToBeDeleted);
		}

		// Token: 0x0600BCC9 RID: 48329 RVA: 0x004C86D4 File Offset: 0x004C68D4
		public void Recycle(string leafName)
		{
			SPResourcePath spresourcePath = SPAttachmentCollection.CanonicalizeFileName(leafName);
			this.Recycle(spresourcePath);
		}

		// Token: 0x0600BCCA RID: 48330 RVA: 0x004C86EF File Offset: 0x004C68EF
		public void Recycle(SPResourcePath leafName)
		{
			this.DeleteCore(leafName, Guid.Empty, this.m_AttachmentsToBeRecycled, this.m_AttachmentNamesToBeRecycled);
		}

		// Token: 0x0600BCCB RID: 48331 RVA: 0x004C8709 File Offset: 0x004C6909
		internal void Recycle(Guid attachmentRowId)
		{
			this.DeleteCore(null, attachmentRowId, this.m_AttachmentsToBeRecycled, this.m_AttachmentNamesToBeRecycled);
		}

		// Token: 0x1700387C RID: 14460
		// (get) Token: 0x0600BCCC RID: 48332 RVA: 0x004C871F File Offset: 0x004C691F
		public object SyncRoot
		{
			[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
			get
			{
				return this.m_Attachments.SyncRoot;
			}
		}

		// Token: 0x1700387D RID: 14461
		// (get) Token: 0x0600BCCD RID: 48333 RVA: 0x004C872C File Offset: 0x004C692C
		public bool IsSynchronized
		{
			[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
			get
			{
				return this.m_Attachments.IsSynchronized;
			}
		}

		// Token: 0x0600BCCE RID: 48334 RVA: 0x004C8739 File Offset: 0x004C6939
		[SubsetCallableIncludeAsNotImplemented]
		[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
		void ICollection.CopyTo(Array array, int index)
		{
			this.m_Attachments.CopyTo(array, index);
		}

		// Token: 0x0600BCCF RID: 48335 RVA: 0x004C8748 File Offset: 0x004C6948
		[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
		public IEnumerator GetEnumerator()
		{
			return new SPAttachmentsEnumerator(this.m_Attachments.GetEnumerator());
		}

		// Token: 0x0600BCD0 RID: 48336 RVA: 0x004C875A File Offset: 0x004C695A
		internal static SPResourcePath CanonicalizeFileName(string fileName)
		{
			if (string.IsNullOrEmpty(fileName))
			{
				return SPResourcePath.FromDecodedUrl(fileName);
			}
			fileName = fileName.Replace('\\', '/');
			fileName = SPUtility.GetUrlFileName(fileName);
			return SPResourcePath.FromDecodedUrl(fileName);
		}

		// Token: 0x04006F51 RID: 28497
		private SPListItem m_spItem;

		// Token: 0x04006F52 RID: 28498
		private SPResourcePath m_strServerRelativeUrlPrefix;

		// Token: 0x04006F53 RID: 28499
		private SPResourcePath m_strFullUrlPrefix;

		// Token: 0x04006F54 RID: 28500
		private ArrayList m_Attachments;

		// Token: 0x04006F55 RID: 28501
		private ArrayList m_AttachmentsToBeDeleted;

		// Token: 0x04006F56 RID: 28502
		private ArrayList m_AttachmentsToBeRecycled;

		// Token: 0x04006F57 RID: 28503
		private ArrayList m_AttachmentNamesToBeDeleted;

		// Token: 0x04006F58 RID: 28504
		private ArrayList m_AttachmentNamesToBeRecycled;

		// Token: 0x04006F59 RID: 28505
		private ArrayList m_AttachmentsToBeAdded;
	}
}
