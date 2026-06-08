using System;
using System.Collections.Generic;
using System.IO;
using System.IO.Packaging;
using Microsoft.SharePoint.Diagnostics;

namespace Microsoft.SharePoint.Packaging.Validators;

internal class SPClientSideAssetAppPartValidator : IAppPartValidator
{
	private const string ClientSideAssetRelativePath = "\\ClientSideAssets";

	public bool IsValid(SPAppPart appPart, out string[] validationErrors)
	{
		SPClientSideAssetAppPart sPClientSideAssetAppPart = appPart as SPClientSideAssetAppPart;
		List<string> list = new List<string>();
		foreach (PackagePart clientSideAssetPart in sPClientSideAssetAppPart.ClientSideAssetParts)
		{
			string directoryName = Path.GetDirectoryName(clientSideAssetPart.Uri.OriginalString);
			if (!directoryName.StartsWith("\\ClientSideAssets", StringComparison.OrdinalIgnoreCase))
			{
				ULS.SendTraceTag(24920089u, ULSCat.msoulscat_WSS_AppDeployment, ULSTraceLevel.High, "Client side asset directory name is not \\ClientSideAssets. Original Uri: {0}, Asset Directory: {1}.", clientSideAssetPart.Uri.OriginalString, directoryName);
				list.Add(SPResource.GetString("ClientSideAssetPathIncorrect"));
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
}
