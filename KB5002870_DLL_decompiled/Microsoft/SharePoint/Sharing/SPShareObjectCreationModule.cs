using System;
using Microsoft.SharePoint.Flighting;
using Microsoft.SharePoint.Flighting.Runtime;
using Microsoft.SharePoint.Internal;

namespace Microsoft.SharePoint.Sharing;

internal class SPShareObjectCreationModule : ISPShareOperationsModule
{
	private static readonly Guid checkListTemplateTypeKillswitchId = new Guid("23B79176-E503-4DF1-9175-C1BEC9B8E320");

	public string Name => "SPShareObjectCreationModule";

	public bool Process(SPSharePipelineWorkingObject pipelineWorkingObject)
	{
		pipelineWorkingObject.Share = new SPShare(pipelineWorkingObject.SharingManager, pipelineWorkingObject.SharedObject, pipelineWorkingObject.Settings);
		if (pipelineWorkingObject.Settings.UpdatePassword)
		{
			pipelineWorkingObject.Share.SetPassword(pipelineWorkingObject.Settings.Password, pipelineWorkingObject.SystemWeb);
		}
		if (VariantConfiguration.IsExpFeatureToggleEnabled(SPContext.Current, ExpFeatureId.NewLinksGoToPreviewer))
		{
			SPListTemplateType sPListTemplateType = (pipelineWorkingObject.SharedObject.Item?.ParentList)?.BaseTemplate ?? SPListTemplateType.InvalidType;
			if (SPKillSwitch.IsActivated(checkListTemplateTypeKillswitchId, "3/20/2018", "Check list template type during share killswitch") || sPListTemplateType == SPListTemplateType.DocumentLibrary || sPListTemplateType == SPListTemplateType.MySiteDocumentLibrary || (!SPKillSwitch.IsActivated(SPSharingUtility.SupportPictureLibraryPreviewersKillSwitchId, "3-30-2018", "Support previewers in Picture Libraries") && sPListTemplateType == SPListTemplateType.PictureLibrary))
			{
				pipelineWorkingObject.Share.RedirectToModernPreviewer = true;
			}
		}
		return true;
	}

	public bool RollBack(SPSharePipelineWorkingObject pipelineWorkingObject)
	{
		if (pipelineWorkingObject.Share != null)
		{
			return pipelineWorkingObject.Share.Delete(pipelineWorkingObject.SystemWeb);
		}
		return true;
	}
}
