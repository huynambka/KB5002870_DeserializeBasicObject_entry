using Cil;

namespace Microsoft.SharePoint.Administration.Generated;

internal class NativeFileActivity : BaseSlapiEvent
{
	[LoggingField(/*Could not decode attribute arguments.*/)]
	public string FileActivity { get; private set; }

	[LoggingField(/*Could not decode attribute arguments.*/)]
	public string Succeeded { get; private set; }

	[LoggingField(/*Could not decode attribute arguments.*/)]
	public string SiteId { get; private set; }

	[LoggingField(/*Could not decode attribute arguments.*/)]
	public string WebTemplateId { get; private set; }

	[LoggingField(/*Could not decode attribute arguments.*/)]
	public string UserKey { get; private set; }

	[LoggingField(/*Could not decode attribute arguments.*/)]
	public string UserAgent { get; private set; }

	[LoggingField(/*Could not decode attribute arguments.*/)]
	public string DocId { get; private set; }

	[LoggingField(/*Could not decode attribute arguments.*/)]
	public string FileExt { get; private set; }

	[LoggingField(/*Could not decode attribute arguments.*/)]
	public string GuidParentId { get; private set; }

	[LoggingField(/*Could not decode attribute arguments.*/)]
	public string FileSize { get; private set; }

	[LoggingField(/*Could not decode attribute arguments.*/)]
	public string Level { get; private set; }

	[LoggingField(/*Could not decode attribute arguments.*/)]
	public string IsDir { get; private set; }

	[LoggingField(/*Could not decode attribute arguments.*/)]
	public string DocFetchType { get; private set; }

	[LoggingField(/*Could not decode attribute arguments.*/)]
	public string PutFlags { get; private set; }

	[LoggingField(/*Could not decode attribute arguments.*/)]
	public string DeleteOp { get; private set; }

	[LoggingField(/*Could not decode attribute arguments.*/)]
	public string DelFlags { get; private set; }

	[LoggingField(/*Could not decode attribute arguments.*/)]
	public string MoveFlags { get; private set; }

	[LoggingField(/*Could not decode attribute arguments.*/)]
	public string ReturnFlags { get; private set; }

	[LoggingField(/*Could not decode attribute arguments.*/)]
	public string OldUrlAttachmentFlag { get; private set; }

	[LoggingField(/*Could not decode attribute arguments.*/)]
	public string NewUrlAttachmentFlag { get; private set; }

	[LoggingField(/*Could not decode attribute arguments.*/)]
	public string HasWebParts { get; private set; }

	[LoggingField(/*Could not decode attribute arguments.*/)]
	public string UrlIsSuggestion { get; private set; }

	[LoggingField(/*Could not decode attribute arguments.*/)]
	public string IsCopy { get; private set; }

	[LoggingField(/*Could not decode attribute arguments.*/)]
	public string InSameFolder { get; private set; }

	[LoggingField(/*Could not decode attribute arguments.*/)]
	public string IsFetchDocInfo { get; private set; }

	[LoggingField(/*Could not decode attribute arguments.*/)]
	public string UrlIsAttachment { get; private set; }

	[LoggingField(/*Could not decode attribute arguments.*/)]
	public string InDocLibrary { get; private set; }

	[LoggingField(/*Could not decode attribute arguments.*/)]
	public string IsCurrent { get; private set; }

	[LoggingField(/*Could not decode attribute arguments.*/)]
	public string NativeUserLogin { get; private set; }

	[LoggingField(/*Could not decode attribute arguments.*/)]
	public string UserAddress { get; private set; }

	[LoggingField(/*Could not decode attribute arguments.*/)]
	public string FileName { get; private set; }

	[LoggingField(/*Could not decode attribute arguments.*/)]
	public string DirName { get; private set; }

	[LoggingField(/*Could not decode attribute arguments.*/)]
	public string Url { get; private set; }

	[LoggingField(/*Could not decode attribute arguments.*/)]
	public string NewUrl { get; private set; }

	public NativeFileActivity(SPLogEventUsageEntry entry)
		: base(entry)
	{
		if (entry.CustomProperties.TryGetValue("FileActivity", out var value))
		{
			FileActivity = value as string;
		}
		if (entry.CustomProperties.TryGetValue("Succeeded", out value))
		{
			Succeeded = value as string;
		}
		if (entry.CustomProperties.TryGetValue("SiteId", out value))
		{
			SiteId = value as string;
		}
		if (entry.CustomProperties.TryGetValue("WebTemplateId", out value))
		{
			WebTemplateId = value as string;
		}
		if (entry.CustomProperties.TryGetValue("UserKey", out value))
		{
			UserKey = value as string;
		}
		if (entry.CustomProperties.TryGetValue("UserAgent", out value))
		{
			UserAgent = value as string;
		}
		if (entry.CustomProperties.TryGetValue("DocId", out value))
		{
			DocId = value as string;
		}
		if (entry.CustomProperties.TryGetValue("FileExt", out value))
		{
			FileExt = value as string;
		}
		if (entry.CustomProperties.TryGetValue("GuidParentId", out value))
		{
			GuidParentId = value as string;
		}
		if (entry.CustomProperties.TryGetValue("FileSize", out value))
		{
			FileSize = value as string;
		}
		if (entry.CustomProperties.TryGetValue("Level", out value))
		{
			Level = value as string;
		}
		if (entry.CustomProperties.TryGetValue("IsDir", out value))
		{
			IsDir = value as string;
		}
		if (entry.CustomProperties.TryGetValue("DocFetchType", out value))
		{
			DocFetchType = value as string;
		}
		if (entry.CustomProperties.TryGetValue("PutFlags", out value))
		{
			PutFlags = value as string;
		}
		if (entry.CustomProperties.TryGetValue("DeleteOp", out value))
		{
			DeleteOp = value as string;
		}
		if (entry.CustomProperties.TryGetValue("DelFlags", out value))
		{
			DelFlags = value as string;
		}
		if (entry.CustomProperties.TryGetValue("MoveFlags", out value))
		{
			MoveFlags = value as string;
		}
		if (entry.CustomProperties.TryGetValue("ReturnFlags", out value))
		{
			ReturnFlags = value as string;
		}
		if (entry.CustomProperties.TryGetValue("OldUrlAttachmentFlag", out value))
		{
			OldUrlAttachmentFlag = value as string;
		}
		if (entry.CustomProperties.TryGetValue("NewUrlAttachmentFlag", out value))
		{
			NewUrlAttachmentFlag = value as string;
		}
		if (entry.CustomProperties.TryGetValue("HasWebParts", out value))
		{
			HasWebParts = value as string;
		}
		if (entry.CustomProperties.TryGetValue("UrlIsSuggestion", out value))
		{
			UrlIsSuggestion = value as string;
		}
		if (entry.CustomProperties.TryGetValue("IsCopy", out value))
		{
			IsCopy = value as string;
		}
		if (entry.CustomProperties.TryGetValue("InSameFolder", out value))
		{
			InSameFolder = value as string;
		}
		if (entry.CustomProperties.TryGetValue("IsFetchDocInfo", out value))
		{
			IsFetchDocInfo = value as string;
		}
		if (entry.CustomProperties.TryGetValue("UrlIsAttachment", out value))
		{
			UrlIsAttachment = value as string;
		}
		if (entry.CustomProperties.TryGetValue("InDocLibrary", out value))
		{
			InDocLibrary = value as string;
		}
		if (entry.CustomProperties.TryGetValue("IsCurrent", out value))
		{
			IsCurrent = value as string;
		}
		if (entry.CustomProperties.TryGetValue("NativeUserLogin", out value))
		{
			NativeUserLogin = value as string;
		}
		if (entry.CustomProperties.TryGetValue("UserAddress", out value))
		{
			UserAddress = value as string;
		}
		if (entry.CustomProperties.TryGetValue("FileName", out value))
		{
			FileName = value as string;
		}
		if (entry.CustomProperties.TryGetValue("DirName", out value))
		{
			DirName = value as string;
		}
		if (entry.CustomProperties.TryGetValue("Url", out value))
		{
			Url = value as string;
		}
		if (entry.CustomProperties.TryGetValue("NewUrl", out value))
		{
			NewUrl = value as string;
		}
	}
}
