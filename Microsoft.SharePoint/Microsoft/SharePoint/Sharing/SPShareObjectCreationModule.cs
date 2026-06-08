using System;
using Microsoft.SharePoint.Flighting;
using Microsoft.SharePoint.Flighting.Runtime;
using Microsoft.SharePoint.Internal;

namespace Microsoft.SharePoint.Sharing
{
	// Token: 0x02001E9E RID: 7838
	internal class SPShareObjectCreationModule : ISPShareOperationsModule
	{
		// Token: 0x17005E13 RID: 24083
		// (get) Token: 0x06013604 RID: 79364 RVA: 0x007722CA File Offset: 0x007704CA
		public string Name
		{
			get
			{
				return "SPShareObjectCreationModule";
			}
		}

		// Token: 0x06013605 RID: 79365 RVA: 0x007722D4 File Offset: 0x007704D4
		public bool Process(SPSharePipelineWorkingObject pipelineWorkingObject)
		{
			pipelineWorkingObject.Share = new SPShare(pipelineWorkingObject.SharingManager, pipelineWorkingObject.SharedObject, pipelineWorkingObject.Settings);
			if (pipelineWorkingObject.Settings.UpdatePassword)
			{
				pipelineWorkingObject.Share.SetPassword(pipelineWorkingObject.Settings.Password, pipelineWorkingObject.SystemWeb);
			}
			if (VariantConfiguration.IsExpFeatureToggleEnabled(SPContext.Current, ExpFeatureId.NewLinksGoToPreviewer))
			{
				SPListItem item = pipelineWorkingObject.SharedObject.Item;
				SPList splist = ((item != null) ? item.ParentList : null);
				SPListTemplateType splistTemplateType = ((splist != null) ? splist.BaseTemplate : SPListTemplateType.InvalidType);
				if (SPKillSwitch.IsActivated(SPShareObjectCreationModule.checkListTemplateTypeKillswitchId, "3/20/2018", "Check list template type during share killswitch") || splistTemplateType == SPListTemplateType.DocumentLibrary || splistTemplateType == SPListTemplateType.MySiteDocumentLibrary || (!SPKillSwitch.IsActivated(SPSharingUtility.SupportPictureLibraryPreviewersKillSwitchId, "3-30-2018", "Support previewers in Picture Libraries") && splistTemplateType == SPListTemplateType.PictureLibrary))
				{
					pipelineWorkingObject.Share.RedirectToModernPreviewer = true;
				}
			}
			return true;
		}

		// Token: 0x06013606 RID: 79366 RVA: 0x007723AA File Offset: 0x007705AA
		public bool RollBack(SPSharePipelineWorkingObject pipelineWorkingObject)
		{
			return pipelineWorkingObject.Share == null || pipelineWorkingObject.Share.Delete(pipelineWorkingObject.SystemWeb);
		}

		// Token: 0x0400CA3E RID: 51774
		private static readonly Guid checkListTemplateTypeKillswitchId = new Guid("23B79176-E503-4DF1-9175-C1BEC9B8E320");
	}
}
