using System;
using System.IO;
using Microsoft.SharePoint.Client;
using Microsoft.SharePoint.Internal;

namespace Microsoft.SharePoint
{
	// Token: 0x0200129E RID: 4766
	[ClientCallableType(Name = "Attachment", ServerTypeId = "abd102de-1731-4be2-ae7e-3515371cc5c7", ReadStreamMethodClientName = "OpenBinaryStream", WriteStreamMethodClientName = "SaveBinaryStream", DeleteMethodClientName = "DeleteObject", ObjectUrlPathPropertyName = "Microsoft.SharePoint.SPObjectUrlPath.GetUrlPath", ObjectIdentityPropertyName = "Microsoft.SharePoint.SPObjectFactory.GetCanonicalId", FactoryType = typeof(SPObjectFactory), EntityKeyPropertyNames = "FileName", SampleUrl = "{apiroot}/web/lists({listid})/items({itemid})/attachmentfiles({filename})")]
	internal sealed class SPAttachment_Client
	{
		// Token: 0x0600BCD6 RID: 48342 RVA: 0x004C87AF File Offset: 0x004C69AF
		internal SPAttachment_Client(SPListItem item, SPResourcePath serverRelativeUrl)
		{
			this.m_item = item;
			this.m_serverRelativeUrl = serverRelativeUrl;
		}

		// Token: 0x17003880 RID: 14464
		// (get) Token: 0x0600BCD7 RID: 48343 RVA: 0x004C87C5 File Offset: 0x004C69C5
		[ClientCallable]
		[PoundPercentUnsafe(ID = "16452162-ba05-46b1-acdb-edb2a9efb9fe", AlternateNotImplemented = false)]
		public string ServerRelativeUrl
		{
			get
			{
				return SPResourcePath.GetDecodedUrlOrDefault(this.ServerRelativePath);
			}
		}

		// Token: 0x17003881 RID: 14465
		// (get) Token: 0x0600BCD8 RID: 48344 RVA: 0x004C87D2 File Offset: 0x004C69D2
		[ClientCallable(IsBeta = true)]
		public SPResourcePath ServerRelativePath
		{
			get
			{
				return this.m_serverRelativeUrl;
			}
		}

		// Token: 0x17003882 RID: 14466
		// (get) Token: 0x0600BCD9 RID: 48345 RVA: 0x004C87DA File Offset: 0x004C69DA
		[ClientCallable]
		public string FileName
		{
			get
			{
				return SPResourcePath.GetDecodedUrlOrDefault(this.FileNameAsPath);
			}
		}

		// Token: 0x17003883 RID: 14467
		// (get) Token: 0x0600BCDA RID: 48346 RVA: 0x004C87E8 File Offset: 0x004C69E8
		[ClientCallable]
		public SPResourcePath FileNameAsPath
		{
			get
			{
				int num = this.m_serverRelativeUrl.DecodedUrl.LastIndexOf('/');
				if (num > 0)
				{
					return SPResourcePath.FromDecodedUrl(this.m_serverRelativeUrl.DecodedUrl.Substring(num + 1));
				}
				return this.m_serverRelativeUrl;
			}
		}

		// Token: 0x17003884 RID: 14468
		// (get) Token: 0x0600BCDB RID: 48347 RVA: 0x004C882B File Offset: 0x004C6A2B
		internal SPListItem Item
		{
			get
			{
				return this.m_item;
			}
		}

		// Token: 0x0600BCDC RID: 48348 RVA: 0x004C8834 File Offset: 0x004C6A34
		[ClientCallableMethod(OperationType = OperationType.Read, ClientLibraryTargets = ClientLibraryTargets.IntrinsicRESTful)]
		internal Stream OpenBinaryStream()
		{
			SPFile fileByServerRelativePath_Client = this.m_item.ParentList.Lists.Web.GetFileByServerRelativePath_Client(this.m_serverRelativeUrl);
			return fileByServerRelativePath_Client.OpenBinaryStream();
		}

		// Token: 0x0600BCDD RID: 48349 RVA: 0x004C8868 File Offset: 0x004C6A68
		[ClientCallableMethod(ClientLibraryTargets = ClientLibraryTargets.IntrinsicRESTful)]
		internal void SaveBinaryStream(Stream stream)
		{
			SPFile fileByServerRelativePath_Client = this.m_item.ParentList.Lists.Web.GetFileByServerRelativePath_Client(this.m_serverRelativeUrl);
			fileByServerRelativePath_Client.SaveBinary(stream);
		}

		// Token: 0x0600BCDE RID: 48350 RVA: 0x004C889D File Offset: 0x004C6A9D
		[ClientCallableMethod(Name = "DeleteObject", RemoveThisObjectFromParentCollection = true)]
		internal void Delete()
		{
			this.m_item.Attachments.DeleteNow(this.FileNameAsPath);
		}

		// Token: 0x0600BCDF RID: 48351 RVA: 0x004C88B5 File Offset: 0x004C6AB5
		[ClientCallableMethod(Name = "RecycleObject", RemoveThisObjectFromParentCollection = true)]
		internal void Recycle()
		{
			this.m_item.Attachments.RecycleNow(this.FileNameAsPath);
		}

		// Token: 0x04006F5C RID: 28508
		private SPListItem m_item;

		// Token: 0x04006F5D RID: 28509
		private SPResourcePath m_serverRelativeUrl;
	}
}
