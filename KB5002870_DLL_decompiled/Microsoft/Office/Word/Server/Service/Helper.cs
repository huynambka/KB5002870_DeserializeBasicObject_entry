using System;
using System.Globalization;
using Microsoft.SharePoint.Administration;

namespace Microsoft.Office.Word.Server.Service;

internal static class Helper
{
	internal static SPAdministrationLink GetManageLink(Guid serviceAppId)
	{
		//IL_0020: Unknown result type (might be due to invalid IL or missing references)
		//IL_0026: Expected O, but got Unknown
		return new SPAdministrationLink(string.Format(CultureInfo.CurrentCulture, "/_admin/WordServerManage.aspx?id={0:N}", new object[1] { serviceAppId }));
	}

	internal static SPAdministrationLink GetPropertiesLink(Guid serviceAppId)
	{
		//IL_0020: Unknown result type (might be due to invalid IL or missing references)
		//IL_0026: Expected O, but got Unknown
		return new SPAdministrationLink(string.Format(CultureInfo.CurrentCulture, "/_admin/WordServerProperties.aspx?id={0:N}", new object[1] { serviceAppId }));
	}

	internal static SPAdministrationLink GetCreateLink()
	{
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Expected O, but got Unknown
		return new SPAdministrationLink("/_admin/WordServerCreate.aspx");
	}
}
