using System;
using System.Data.SqlClient;
using System.Web.UI.WebControls;
using Microsoft.Office.Server.Diagnostics;
using Microsoft.Office.Server.Search.Administration;
using Microsoft.SharePoint.Portal.WebControls;

namespace Microsoft.Office.Server.Search.Internal.UI;

internal class SpecialTermUtil
{
	internal static void HandleGenericException(Exception ex, InputFormCustomValidator validator)
	{
		if (SearchAdminUtils.ClassifyException<SqlException>(ex))
		{
			HandleSpecificException(ex, validator, Microsoft.SharePoint.Portal.WebControls.StringResourceManager.GetString(Microsoft.SharePoint.Portal.WebControls.LocStringId.ProfileAdmin_GeneralError_Text));
		}
		else if (SearchAdminUtils.ClassifyException<ArgumentException>(ex))
		{
			HandleSpecificException(ex, validator, ex.Message);
		}
		else
		{
			HandleSpecificException(ex, validator, Microsoft.SharePoint.Portal.WebControls.StringResourceManager.GetString(Microsoft.SharePoint.Portal.WebControls.LocStringId.AddFederatedLocation_GenericError_Text));
		}
	}

	private static void HandleSpecificException(Exception ex, InputFormCustomValidator validator, string errorMessage)
	{
		ULS.SendExceptionTag(1679490u, ULSCat.msoulscat_SEARCH_Admin, ex, "SpecialTermUtil::HandleSpecificException(ex = {0})", ex.ToString());
		validator.ErrorMessage = errorMessage;
		((BaseValidator)(object)validator).IsValid = false;
	}
}
