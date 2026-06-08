using System;
using System.IO;
using Microsoft.Office.Project.Server.Diagnostics;
using Microsoft.SharePoint;

namespace Microsoft.Office.Project.Server.Library;

internal class PDPListItemValidator : PDPSharePointItem
{
	protected class SharePointItemValidator
	{
		public bool ValidateSharePointItem(PDPSharePointItem item)
		{
			try
			{
				ValidateDisplayName(item);
				return true;
			}
			catch (Exception exception)
			{
				LogValidationException(exception);
				return false;
			}
		}

		protected virtual void LogValidationException(Exception exception)
		{
			ULS.SendTraceTag(2883602u, ULSCat.msoulscat_PS_ProjectServerGeneral, ULSTraceLevel.Verbose, "{0}", exception);
		}

		private static void ValidateDisplayName(PDPSharePointItem item)
		{
			if (!item.HasDisplayName())
			{
				item.DisplayName = Path.GetFileNameWithoutExtension(item.UrlName);
			}
		}
	}

	protected static SharePointItemValidator theValidatorInstance = new SharePointItemValidator();

	internal static PDPSharePointItem GetSharePointListItem(SPListItem pdpListItem)
	{
		PDPSharePointItem pDPSharePointItem = new PDPListItemValidator(pdpListItem);
		if (!theValidatorInstance.ValidateSharePointItem(pDPSharePointItem))
		{
			return null;
		}
		return pDPSharePointItem;
	}

	protected PDPListItemValidator(SPListItem pdpListItem)
		: base(pdpListItem)
	{
	}
}
