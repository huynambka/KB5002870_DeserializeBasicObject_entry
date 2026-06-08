using System;
using System.Collections;
using System.Collections.Generic;
using System.IO;
using Microsoft.SharePoint.Client;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint
{
	// Token: 0x0200129F RID: 4767
	[ClientCallableType(Name = "AttachmentCollection", ServerTypeId = "f4e86471-7dab-4b47-b061-50a40e27140e", CollectionChildItemType = typeof(SPAttachment_Client), CollectionIndexerMethodClientName = "GetByFileName", SampleUrl = "{apiroot}/web/lists({listid})/items({itemid})/attachmentfiles")]
	internal sealed class SPAttachmentCollection_Client : IEnumerable<SPAttachment_Client>, IEnumerable
	{
		// Token: 0x0600BCE0 RID: 48352 RVA: 0x004C88CD File Offset: 0x004C6ACD
		internal SPAttachmentCollection_Client(SPListItem listItem)
		{
			if (listItem == null)
			{
				throw new ArgumentNullException("listItem");
			}
			this.m_listItem = listItem;
		}

		// Token: 0x0600BCE1 RID: 48353 RVA: 0x004C88EC File Offset: 0x004C6AEC
		[ClientCallableExceptionConstraint(FixedId = "2", ErrorType = typeof(ArgumentException), Condition = "1) ContentStream of parameters must not be null.2) FileName of parameters must not be null or empty.")]
		[ClientCallableMethod(Name = "Add", AddReturnValueToCollection = true, ResourceUsageHints = ResourceUsageHints.LongOperation, ClientLibraryTargets = ClientLibraryTargets.DotNetFramework | ClientLibraryTargets.Silverlight | ClientLibraryTargets.RESTful)]
		[ClientCallableExceptionConstraint(FixedId = "1", ErrorType = typeof(ArgumentNullException), Condition = "parameters must not be null.")]
		internal SPAttachment_Client Add([ClientCallableConstraint(FixedId = "a", Type = ClientCallableConstraintType.NotNull)] [ClientCallableParameter(RESTfulParameterSource = RESTfulParameterSource.Path)] SPAttachmentCreationInformation parameters)
		{
			if (parameters == null)
			{
				throw new ArgumentNullException("parameters");
			}
			if (parameters.ContentStream == null)
			{
				throw SPUtility.GetStandardArgumentException("parameters");
			}
			if (string.IsNullOrEmpty(parameters.FileName))
			{
				throw SPUtility.GetStandardArgumentException("parameters");
			}
			SPResourcePath spresourcePath = SPAttachmentCollection.CanonicalizeFileName(parameters.FileName);
			return this.AddUsingPath(spresourcePath, parameters.ContentStream);
		}

		// Token: 0x0600BCE2 RID: 48354 RVA: 0x004C894C File Offset: 0x004C6B4C
		[ClientCallableMethod(Name = "AddUsingPath", IsBeta = true, ResourceUsageHints = ResourceUsageHints.LongOperation, ClientLibraryTargets = ClientLibraryTargets.DotNetFramework | ClientLibraryTargets.Silverlight | ClientLibraryTargets.RESTful)]
		[ClientCallableExceptionConstraint(FixedId = "1", ErrorType = typeof(ArgumentNullException), Condition = "filename must not be null.")]
		[ClientCallableExceptionConstraint(FixedId = "2", ErrorType = typeof(ArgumentNullException), Condition = "contentStream must not be null.")]
		internal SPAttachment_Client AddUsingPath([ClientCallableParameter(RESTfulParameterSource = RESTfulParameterSource.Path)] [ClientCallableConstraint(Type = ClientCallableConstraintType.NotNull)] SPResourcePath filename, [ClientCallableConstraint(Type = ClientCallableConstraintType.NotNull)] Stream contentStream)
		{
			if (SPResourcePath.IsNullOrEmpty(filename))
			{
				throw new ArgumentNullException("filename");
			}
			if (contentStream == null)
			{
				throw new ArgumentNullException("contentStream");
			}
			byte[] array = new byte[contentStream.Length];
			byte[] array2 = new byte[1024];
			int num = 0;
			int num2;
			while ((num2 = contentStream.Read(array2, 0, array2.Length)) > 0)
			{
				Buffer.BlockCopy(array2, 0, array, num, num2);
				num += num2;
			}
			SPResourcePath spresourcePath = this.m_listItem.Attachments.AddNow(filename, array);
			SPResourcePath serverRelativeUrlFromUrl = this.m_listItem.Web.GetServerRelativeUrlFromUrl(spresourcePath, true, false);
			return new SPAttachment_Client(this.m_listItem, serverRelativeUrlFromUrl);
		}

		// Token: 0x0600BCE3 RID: 48355 RVA: 0x004C89F0 File Offset: 0x004C6BF0
		[ClientCallableMethod(OperationType = OperationType.Read)]
		internal SPAttachment_Client GetByFileName(string fileName)
		{
			SPResourcePath spresourcePath = SPAttachmentCollection.CanonicalizeFileName(fileName);
			return this.GetByFileNameAsPath(spresourcePath);
		}

		// Token: 0x0600BCE4 RID: 48356 RVA: 0x004C8A0C File Offset: 0x004C6C0C
		[ClientCallableMethod(OperationType = OperationType.Read, IsBeta = true)]
		internal SPAttachment_Client GetByFileNameAsPath([ClientCallableParameter(RESTfulParameterSource = RESTfulParameterSource.Path)] SPResourcePath fileName)
		{
			foreach (object obj in this.m_listItem.Attachments)
			{
				string text = (string)obj;
				if (SPUtility.StsCompareStrings(text, SPResourcePath.GetDecodedUrlOrDefault(fileName)))
				{
					return new SPAttachment_Client(this.m_listItem, SPResourcePath.Concat(this.m_listItem.Attachments.ServerRelativePathPrefix, SPResourcePath.FromDecodedUrl(text)));
				}
			}
			throw new ArgumentOutOfRangeException("fileName");
		}

		// Token: 0x0600BCE5 RID: 48357 RVA: 0x004C8C24 File Offset: 0x004C6E24
		public IEnumerator<SPAttachment_Client> GetEnumerator()
		{
			foreach (object obj in this.m_listItem.Attachments)
			{
				string leafName = (string)obj;
				yield return new SPAttachment_Client(this.m_listItem, SPResourcePath.Concat(this.m_listItem.Attachments.ServerRelativePathPrefix, SPResourcePath.FromDecodedUrl(leafName)));
			}
			yield break;
		}

		// Token: 0x0600BCE6 RID: 48358 RVA: 0x004C8C40 File Offset: 0x004C6E40
		IEnumerator IEnumerable.GetEnumerator()
		{
			return this.GetEnumerator();
		}

		// Token: 0x04006F5E RID: 28510
		private SPListItem m_listItem;
	}
}
