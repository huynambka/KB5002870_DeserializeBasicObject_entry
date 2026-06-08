using System;
using System.IO;
using Microsoft.SharePoint.Internal;
using Microsoft.SharePoint.TrackedItem;

namespace Microsoft.SharePoint.IR;

internal class RemoteItemHandler : BaseHandler
{
	private static readonly Guid ReadFieldsByNameKillSwitch = new Guid("{3B842C9E-23F5-4572-A99F-A3F6E0FA7D1D}");

	internal override void HandleRequestImpl(SharedWithContext context, IRReference aIRReference)
	{
		aIRReference.RemoteItemFileSystemObjectType = context.SourceItem.FileSystemObjectType.ToString();
		aIRReference.RemoteItemFileType = GetTargetItemFileType(context);
		if (!SPKillSwitch.IsActivated(ReadFieldsByNameKillSwitch, "3/20/2018", "Read field values using field name."))
		{
			aIRReference.RemoteItemPath = context.SourceItem["EncodedAbsUrl"] as string;
		}
		else
		{
			aIRReference.RemoteItemPath = context.SourceItem[SPBuiltInFieldId.EncodedAbsUrl] as string;
		}
		aIRReference.RemoteItemProgId = context.SourceItem.ProgId;
		aIRReference.RemoteItemSize = ((context.SourceItem.File == null) ? 0 : context.SourceItem.File.Length);
		aIRReference.RemoteItemParentUniqueId = context.SourceItem.ParentUniqueId;
		aIRReference.RemoteItemWebTemplate = context.SourceItem.Web.WebTemplate;
		aIRReference.RemoteItemWebTemplateId = context.SourceItem.Web.WebTemplateId;
	}

	private string GetTargetItemFileType(SharedWithContext context)
	{
		string result = string.Empty;
		if (!string.IsNullOrEmpty(context.SourceItem.Url))
		{
			result = Path.GetExtension(context.SourceItem.Url);
		}
		return result;
	}
}
