using System;
using System.Collections.Generic;
using System.Globalization;

namespace Microsoft.SharePoint.Packaging.Validators
{
	// Token: 0x02001DBD RID: 7613
	internal class SPGenericAppPartValidator : IAppPartValidator
	{
		// Token: 0x06012D13 RID: 77075 RVA: 0x00737FEC File Offset: 0x007361EC
		public bool IsValid(SPAppPart appPart, out string[] validationErrors)
		{
			List<string> list = new List<string>(4);
			bool flag = true;
			if (appPart.AppPartId == Guid.Empty)
			{
				flag = false;
				string @string = SPResource.GetString(CultureInfo.CurrentUICulture, "AppPartConfigInvalidId", new object[] { appPart.AppPartId });
				list.Add(@string);
			}
			validationErrors = list.ToArray();
			return flag;
		}
	}
}
