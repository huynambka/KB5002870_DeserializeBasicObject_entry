using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Xml.Linq;
using Microsoft.SharePoint.Diagnostics;

namespace Microsoft.SharePoint.Packaging.Validators
{
	// Token: 0x02001DBB RID: 7611
	internal class PrerequisiteValidator : IAppPackageValidator
	{
		// Token: 0x06012D0B RID: 77067 RVA: 0x007379F4 File Offset: 0x00735BF4
		public bool IsValid(SPAppPackage appPackage, out string[] validationErrors)
		{
			if (appPackage == null)
			{
				throw new ArgumentNullException("appPackage");
			}
			bool flag = true;
			List<string> list = new List<string>(4);
			flag &= PrerequisiteValidator.ValidatePrereqIsMet(appPackage, "http://schemas.microsoft.com/sharepoint/2012/app/relationships/manifest-dacpac", "AutoProvisioning", "Database", list);
			flag &= PrerequisiteValidator.ValidatePrereqIsMet(appPackage, "http://schemas.microsoft.com/sharepoint/2012/app/relationships/manifest-webdeploy", "AutoProvisioning", "RemoteWebHost", list);
			validationErrors = list.ToArray();
			return flag;
		}

		// Token: 0x06012D0C RID: 77068 RVA: 0x00737AB0 File Offset: 0x00735CB0
		private static bool ValidatePrereqIsMet(SPAppPackage appPackage, string relationshipType, string prereqType, string prereqId, List<string> errors)
		{
			if (!appPackage.ContainsAppPart(relationshipType))
			{
				ULS.SendTraceTag(1979658U, ULSCat.msoulscat_WSS_AppDeployment, ULSTraceLevel.Verbose, "PrerequisiteValidator: ValidatePrereqIsMet: No relationship type '{0}' exists in the pacakge, therefore there is no prereq to validate.", new object[] { relationshipType });
				return true;
			}
			if (appPackage.AppManifest.AppPrerequisites == null)
			{
				string @string = SPResource.GetString(CultureInfo.CurrentUICulture, "AppPrerequisiteMissing", new object[] { relationshipType, prereqType, prereqId });
				ULS.SendTraceTag(1979654U, ULSCat.msoulscat_WSS_AppDeployment, ULSTraceLevel.High, "PrerequisiteValidator: relationship '{0}' is defined but no prereqs are in the app manifest.", new object[] { relationshipType });
				errors.Add(@string);
				return false;
			}
			IEnumerable<XElement> enumerable = from e in appPackage.AppManifest.AppPrerequisites.Elements("{http://schemas.microsoft.com/sharepoint/2012/app/manifest}AppPrerequisite")
				where e.Attribute("Type").Value == prereqType && e.Attribute("ID").Value == prereqId
				select e;
			int num = enumerable.Count<XElement>();
			if (num == 0)
			{
				string string2 = SPResource.GetString(CultureInfo.CurrentUICulture, "AppPrerequisiteMissing", new object[] { relationshipType, prereqType, prereqId });
				ULS.SendTraceTag(1979656U, ULSCat.msoulscat_WSS_AppDeployment, ULSTraceLevel.High, "PrerequisiteValidator: Found missing prereq of Type='{0}', Id='{1}' for package relationship '{2}'.", new object[] { prereqType, prereqId, relationshipType });
				errors.Add(string2);
				return false;
			}
			if (num == 1)
			{
				return true;
			}
			string string3 = SPResource.GetString(CultureInfo.CurrentUICulture, "AppPrerequisiteDefinedMoreThanOnce", new object[] { prereqType, prereqId });
			ULS.SendTraceTag(1979657U, ULSCat.msoulscat_WSS_AppDeployment, ULSTraceLevel.High, "PrerequisiteValidator: Found count='{0}' of prereq with type='{1}', Id='{2}' for package relationship '{3}'.", new object[] { num, relationshipType, prereqType, prereqId });
			errors.Add(string3);
			return false;
		}
	}
}
