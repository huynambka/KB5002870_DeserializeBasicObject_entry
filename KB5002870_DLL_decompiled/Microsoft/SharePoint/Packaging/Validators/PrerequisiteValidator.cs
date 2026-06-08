using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Xml.Linq;
using Microsoft.SharePoint.Diagnostics;

namespace Microsoft.SharePoint.Packaging.Validators;

internal class PrerequisiteValidator : IAppPackageValidator
{
	public bool IsValid(SPAppPackage appPackage, out string[] validationErrors)
	{
		if (appPackage == null)
		{
			throw new ArgumentNullException("appPackage");
		}
		bool flag = true;
		List<string> list = new List<string>(4);
		flag &= ValidatePrereqIsMet(appPackage, "http://schemas.microsoft.com/sharepoint/2012/app/relationships/manifest-dacpac", "AutoProvisioning", "Database", list);
		flag &= ValidatePrereqIsMet(appPackage, "http://schemas.microsoft.com/sharepoint/2012/app/relationships/manifest-webdeploy", "AutoProvisioning", "RemoteWebHost", list);
		validationErrors = list.ToArray();
		return flag;
	}

	private static bool ValidatePrereqIsMet(SPAppPackage appPackage, string relationshipType, string prereqType, string prereqId, List<string> errors)
	{
		if (appPackage.ContainsAppPart(relationshipType))
		{
			if (appPackage.AppManifest.AppPrerequisites == null)
			{
				string item = SPResource.GetString(CultureInfo.CurrentUICulture, "AppPrerequisiteMissing", relationshipType, prereqType, prereqId);
				ULS.SendTraceTag(1979654u, ULSCat.msoulscat_WSS_AppDeployment, ULSTraceLevel.High, "PrerequisiteValidator: relationship '{0}' is defined but no prereqs are in the app manifest.", relationshipType);
				errors.Add(item);
				return false;
			}
			IEnumerable<XElement> source = from e in appPackage.AppManifest.AppPrerequisites.Elements("{http://schemas.microsoft.com/sharepoint/2012/app/manifest}AppPrerequisite")
				where e.Attribute("Type").Value == prereqType && e.Attribute("ID").Value == prereqId
				select e;
			int num = source.Count();
			switch (num)
			{
			case 0:
			{
				string item3 = SPResource.GetString(CultureInfo.CurrentUICulture, "AppPrerequisiteMissing", relationshipType, prereqType, prereqId);
				ULS.SendTraceTag(1979656u, ULSCat.msoulscat_WSS_AppDeployment, ULSTraceLevel.High, "PrerequisiteValidator: Found missing prereq of Type='{0}', Id='{1}' for package relationship '{2}'.", prereqType, prereqId, relationshipType);
				errors.Add(item3);
				return false;
			}
			case 1:
				return true;
			default:
			{
				string item2 = SPResource.GetString(CultureInfo.CurrentUICulture, "AppPrerequisiteDefinedMoreThanOnce", prereqType, prereqId);
				ULS.SendTraceTag(1979657u, ULSCat.msoulscat_WSS_AppDeployment, ULSTraceLevel.High, "PrerequisiteValidator: Found count='{0}' of prereq with type='{1}', Id='{2}' for package relationship '{3}'.", num, relationshipType, prereqType, prereqId);
				errors.Add(item2);
				return false;
			}
			}
		}
		ULS.SendTraceTag(1979658u, ULSCat.msoulscat_WSS_AppDeployment, ULSTraceLevel.Verbose, "PrerequisiteValidator: ValidatePrereqIsMet: No relationship type '{0}' exists in the pacakge, therefore there is no prereq to validate.", relationshipType);
		return true;
	}
}
