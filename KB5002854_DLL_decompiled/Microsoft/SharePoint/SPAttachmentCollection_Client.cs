using System;
using System.Collections;
using System.Collections.Generic;
using System.IO;
using Microsoft.SharePoint.Client;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint;

[ClientCallableType(Name = "AttachmentCollection", ServerTypeId = "f4e86471-7dab-4b47-b061-50a40e27140e", CollectionChildItemType = typeof(SPAttachment_Client), CollectionIndexerMethodClientName = "GetByFileName", SampleUrl = "{apiroot}/web/lists({listid})/items({itemid})/attachmentfiles")]
internal sealed class SPAttachmentCollection_Client : IEnumerable<SPAttachment_Client>, IEnumerable
{
	private SPListItem m_listItem;

	internal SPAttachmentCollection_Client(SPListItem listItem)
	{
		if (listItem == null)
		{
			throw new ArgumentNullException("listItem");
		}
		m_listItem = listItem;
	}

	[ClientCallableExceptionConstraint(FixedId = "1", ErrorType = typeof(ArgumentNullException), Condition = "parameters must not be null.")]
	[ClientCallableExceptionConstraint(FixedId = "2", ErrorType = typeof(ArgumentException), Condition = "1) ContentStream of parameters must not be null.2) FileName of parameters must not be null or empty.")]
	[ClientCallableMethod(Name = "Add", AddReturnValueToCollection = true, ResourceUsageHints = ResourceUsageHints.LongOperation, ClientLibraryTargets = (ClientLibraryTargets.DotNetFramework | ClientLibraryTargets.Silverlight | ClientLibraryTargets.RESTful))]
	internal SPAttachment_Client Add([ClientCallableConstraint(FixedId = "a", Type = ClientCallableConstraintType.NotNull)][ClientCallableParameter(RESTfulParameterSource = RESTfulParameterSource.Path)] SPAttachmentCreationInformation parameters)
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
		SPResourcePath filename = SPAttachmentCollection.CanonicalizeFileName(parameters.FileName);
		return AddUsingPath(filename, parameters.ContentStream);
	}

	[ClientCallableExceptionConstraint(FixedId = "1", ErrorType = typeof(ArgumentNullException), Condition = "filename must not be null.")]
	[ClientCallableExceptionConstraint(FixedId = "2", ErrorType = typeof(ArgumentNullException), Condition = "contentStream must not be null.")]
	[ClientCallableMethod(Name = "AddUsingPath", IsBeta = true, ResourceUsageHints = ResourceUsageHints.LongOperation, ClientLibraryTargets = (ClientLibraryTargets.DotNetFramework | ClientLibraryTargets.Silverlight | ClientLibraryTargets.RESTful))]
	internal SPAttachment_Client AddUsingPath([ClientCallableConstraint(Type = ClientCallableConstraintType.NotNull)][ClientCallableParameter(RESTfulParameterSource = RESTfulParameterSource.Path)] SPResourcePath filename, [ClientCallableConstraint(Type = ClientCallableConstraintType.NotNull)] Stream contentStream)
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
		SPResourcePath fullOrRelativePath = m_listItem.Attachments.AddNow(filename, array);
		SPResourcePath serverRelativeUrlFromUrl = m_listItem.Web.GetServerRelativeUrlFromUrl(fullOrRelativePath, includeQueryString: true, canonicalizeUrl: false);
		return new SPAttachment_Client(m_listItem, serverRelativeUrlFromUrl);
	}

	[ClientCallableMethod(OperationType = OperationType.Read)]
	internal SPAttachment_Client GetByFileName(string fileName)
	{
		SPResourcePath fileName2 = SPAttachmentCollection.CanonicalizeFileName(fileName);
		return GetByFileNameAsPath(fileName2);
	}

	[ClientCallableMethod(OperationType = OperationType.Read, IsBeta = true)]
	internal SPAttachment_Client GetByFileNameAsPath([ClientCallableParameter(RESTfulParameterSource = RESTfulParameterSource.Path)] SPResourcePath fileName)
	{
		foreach (string attachment in m_listItem.Attachments)
		{
			if (SPUtility.StsCompareStrings(attachment, SPResourcePath.GetDecodedUrlOrDefault(fileName)))
			{
				return new SPAttachment_Client(m_listItem, SPResourcePath.Concat(m_listItem.Attachments.ServerRelativePathPrefix, SPResourcePath.FromDecodedUrl(attachment)));
			}
		}
		throw new ArgumentOutOfRangeException("fileName");
	}

	public IEnumerator<SPAttachment_Client> GetEnumerator()
	{
		foreach (string leafName in m_listItem.Attachments)
		{
			yield return new SPAttachment_Client(m_listItem, SPResourcePath.Concat(m_listItem.Attachments.ServerRelativePathPrefix, SPResourcePath.FromDecodedUrl(leafName)));
		}
	}

	IEnumerator IEnumerable.GetEnumerator()
	{
		return GetEnumerator();
	}
}
