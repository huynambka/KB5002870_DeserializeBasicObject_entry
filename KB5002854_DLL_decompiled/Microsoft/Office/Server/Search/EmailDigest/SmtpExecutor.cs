using System;
using System.Collections.Generic;
using System.Net.Mail;
using Microsoft.Office.Server.Diagnostics;
using Microsoft.Office.Server.Search.EmailDigest.Common;
using Microsoft.SharePoint;

namespace Microsoft.Office.Server.Search.EmailDigest;

internal class SmtpExecutor : SmtpExecutorBase
{
	private const string ULSPrefix = "EmailDigestSmtpExecutor::";

	private readonly List<string> addedDocTypePictures = new List<string>();

	public SmtpExecutor(SPSite spSite)
		: base(spSite, "EmailDigestSmtpExecutor::")
	{
	}

	[Obsolete("SmtpExecutor(string smtpServer, string fromAddress) is deprecated, please use SmtpExecutor(SPSite spSite) instead.")]
	public SmtpExecutor(string smtpServer, string fromAddress)
		: base(smtpServer, fromAddress, "EmailDigestSmtpExecutor::")
	{
	}

	public MailMessage CreateEmail(EmailDigestContent content, string emailBody, string to)
	{
		ULS.SendTraceTag(7644238u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.Verbose, "EmailDigestSmtpExecutor::Creating email with body of length {0}. Number of documents in this email: {1}", emailBody.Length, content.Documents.Count);
		CreateAleternateViews(emailBody);
		foreach (EmailDigestDocument document in content.Documents)
		{
			if (document != null)
			{
				if (content.DelveIcon != null)
				{
					AddDelveIcon(content.DelveIcon);
				}
				else
				{
					ULS.SendTraceTag(7644239u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.Medium, "EmailDigestSmtpExecutor::missing Delve Icon");
				}
				if (document.DocTypePicture != null)
				{
					AddDocTypePicture(document.DocTypePicture);
				}
				else
				{
					ULS.SendTraceTag(7644240u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.Medium, "EmailDigestSmtpExecutor::missing document type picture for file type {0}", document.DocType);
				}
				if (document.TidbitData != null && document.TidbitData.UserPicture != null)
				{
					AddUserPicture(document.TidbitData.UserPicture);
				}
				else
				{
					ULS.SendTraceTag(7644241u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.Medium, "EmailDigestSmtpExecutor::missing user picture for file type {0}", document.DocType);
				}
				if (document.DocumentPreview != null)
				{
					AddDocPreview(document.DocumentPreview);
					continue;
				}
				ULS.SendTraceTag(7644242u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.Medium, "EmailDigestSmtpExecutor::missing document preview (docviz) picture for file type {0}", document.DocType);
			}
			else
			{
				ULS.SendTraceTag(7644243u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.High, "EmailDigestSmtpExecutor::Document was null.");
			}
		}
		return CreateMailMessage(to, EmailDigestUtils.CommonStrings()["EmailDigest"]);
	}

	private void AddDocPreview(DocumentPreview preview)
	{
		if (preview == null || preview.Data == null)
		{
			ULS.SendTraceTag(7644244u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.Verbose, "EmailDigestSmtpExecutor::no document preview picture for this file");
			return;
		}
		ULS.SendTraceTag(7644245u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.Verbose, "EmailDigestSmtpExecutor::adding attachment picture to represent document");
		AddLinkedPreviews(preview.Id.ToString(), preview.MimeType, preview.Data, preview.Link);
		ULS.SendTraceTag(7644246u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.Verbose, "EmailDigestSmtpExecutor::done with attachment");
	}

	private void AddUserPicture(UserPicture userPicture)
	{
		if (userPicture == null || userPicture.Data == null)
		{
			ULS.SendTraceTag(7644247u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.Medium, "EmailDigestSmtpExecutor::no user picture");
		}
		else if (!addedUserPictures.Contains(userPicture.Id))
		{
			ULS.SendTraceTag(7644248u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.Verbose, "EmailDigestSmtpExecutor::adding attachment picture to represent user: {0}", userPicture.Id);
			addedUserPictures.Add(userPicture.Id);
			AddLinkedPreviews(userPicture.Id.ToString(), userPicture.MimeType, userPicture.Data, userPicture.Link);
			ULS.SendTraceTag(7644249u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.Verbose, "EmailDigestSmtpExecutor::done with attachment");
		}
	}

	private void AddDocTypePicture(DocTypePicture docTypePictPreview)
	{
		if (docTypePictPreview == null || docTypePictPreview.Data == null)
		{
			ULS.SendTraceTag(7644250u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.High, "EmailDigestSmtpExecutor::no document type picture for this file");
		}
		else if (!addedDocTypePictures.Contains(docTypePictPreview.Id))
		{
			ULS.SendTraceTag(7644251u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.Verbose, "EmailDigestSmtpExecutor::adding attachment picture to represent doctype: {0}", docTypePictPreview.Id);
			addedDocTypePictures.Add(docTypePictPreview.Id);
			AddLinkedPreviews(docTypePictPreview.Id, docTypePictPreview.MimeType, docTypePictPreview.Data, docTypePictPreview.Link);
			ULS.SendTraceTag(7644252u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.Verbose, "EmailDigestSmtpExecutor::done with attachment");
		}
	}
}
