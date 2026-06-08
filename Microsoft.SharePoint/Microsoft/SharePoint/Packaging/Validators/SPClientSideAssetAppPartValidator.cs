using System;
using System.Collections.Generic;
using System.IO;
using System.IO.Packaging;
using Microsoft.SharePoint.Diagnostics;

namespace Microsoft.SharePoint.Packaging.Validators
{
	// Token: 0x02001DBF RID: 7615
	internal class SPClientSideAssetAppPartValidator : IAppPartValidator
	{
		// Token: 0x06012D1A RID: 77082 RVA: 0x00738384 File Offset: 0x00736584
		public bool IsValid(SPAppPart appPart, out string[] validationErrors)
		{
			SPClientSideAssetAppPart spclientSideAssetAppPart = appPart as SPClientSideAssetAppPart;
			List<string> list = new List<string>();
			foreach (PackagePart packagePart in spclientSideAssetAppPart.ClientSideAssetParts)
			{
				string directoryName = Path.GetDirectoryName(packagePart.Uri.OriginalString);
				if (!directoryName.StartsWith("\\ClientSideAssets", StringComparison.OrdinalIgnoreCase))
				{
					ULS.SendTraceTag(24920089U, ULSCat.msoulscat_WSS_AppDeployment, ULSTraceLevel.High, "Client side asset directory name is not \\ClientSideAssets. Original Uri: {0}, Asset Directory: {1}.", new object[]
					{
						packagePart.Uri.OriginalString,
						directoryName
					});
					list.Add(SPResource.GetString("ClientSideAssetPathIncorrect", new object[0]));
				}
			}
			if (list.Count > 0)
			{
				validationErrors = list.ToArray();
				return false;
			}
			validationErrors = null;
			return true;
		}

		// Token: 0x0400C599 RID: 50585
		private const string ClientSideAssetRelativePath = "\\ClientSideAssets";
	}
}
