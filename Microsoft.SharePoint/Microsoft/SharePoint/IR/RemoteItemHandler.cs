using System;
using System.IO;
using Microsoft.SharePoint.Internal;
using Microsoft.SharePoint.TrackedItem;

namespace Microsoft.SharePoint.IR
{
	// Token: 0x02001BD9 RID: 7129
	internal class RemoteItemHandler : BaseHandler
	{
		// Token: 0x06011B56 RID: 72534 RVA: 0x006D8C54 File Offset: 0x006D6E54
		internal override void HandleRequestImpl(SharedWithContext context, IRReference aIRReference)
		{
			aIRReference.RemoteItemFileSystemObjectType = context.SourceItem.FileSystemObjectType.ToString();
			aIRReference.RemoteItemFileType = this.GetTargetItemFileType(context);
			if (!SPKillSwitch.IsActivated(RemoteItemHandler.ReadFieldsByNameKillSwitch, "3/20/2018", "Read field values using field name."))
			{
				aIRReference.RemoteItemPath = context.SourceItem["EncodedAbsUrl"] as string;
			}
			else
			{
				aIRReference.RemoteItemPath = context.SourceItem[SPBuiltInFieldId.EncodedAbsUrl] as string;
			}
			aIRReference.RemoteItemProgId = context.SourceItem.ProgId;
			aIRReference.RemoteItemSize = (double)((context.SourceItem.File == null) ? 0L : context.SourceItem.File.Length);
			aIRReference.RemoteItemParentUniqueId = context.SourceItem.ParentUniqueId;
			aIRReference.RemoteItemWebTemplate = context.SourceItem.Web.WebTemplate;
			aIRReference.RemoteItemWebTemplateId = context.SourceItem.Web.WebTemplateId;
		}

		// Token: 0x06011B57 RID: 72535 RVA: 0x006D8D50 File Offset: 0x006D6F50
		private string GetTargetItemFileType(SharedWithContext context)
		{
			string text = string.Empty;
			if (!string.IsNullOrEmpty(context.SourceItem.Url))
			{
				text = Path.GetExtension(context.SourceItem.Url);
			}
			return text;
		}

		// Token: 0x0400B9E3 RID: 47587
		private static readonly Guid ReadFieldsByNameKillSwitch = new Guid("{3B842C9E-23F5-4572-A99F-A3F6E0FA7D1D}");
	}
}
