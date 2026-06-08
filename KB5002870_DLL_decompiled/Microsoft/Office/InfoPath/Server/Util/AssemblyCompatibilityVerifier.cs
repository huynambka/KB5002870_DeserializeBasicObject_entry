using System;
using System.Collections.Generic;
using System.IO;
using System.Reflection;
using System.Security.Cryptography;
using Microsoft.Office.InfoPath.Server.Administration;
using Microsoft.Office.InfoPath.Server.Resources;
using Microsoft.Office.Server.Diagnostics;
using Microsoft.SharePoint.Administration;

namespace Microsoft.Office.InfoPath.Server.Util;

internal static class AssemblyCompatibilityVerifier
{
	private class AssemblyRecord
	{
		public string HashedIdentity;

		public string FileHash;

		public string TemplateFileName;

		public string TemplateUrn;
	}

	internal delegate void VisitFormVersion(FormTemplate template, FormTemplate.TemplateInformation templateInformation);

	internal static void CheckForConflicts(string rootFolder, string templateUrn, string templateFileName)
	{
		Dictionary<string, AssemblyRecord> assemblyInformation = CollectAssemblyInformation();
		FileInfo[] files = new DirectoryInfo(rootFolder).GetFiles("*.dll", SearchOption.AllDirectories);
		foreach (FileInfo fileInfo in files)
		{
			CheckForConflicts(assemblyInformation, fileInfo.FullName, templateUrn, templateFileName);
		}
	}

	private static void CheckForConflicts(Dictionary<string, AssemblyRecord> assemblyInformation, string assemblyFullFileName, string templateUrn, string templateFileName)
	{
		string key = ComputeAssemblyIdentity(assemblyFullFileName);
		if (!assemblyInformation.TryGetValue(key, out var value))
		{
			return;
		}
		string a = ComputeAssemblyFileHash(assemblyFullFileName);
		if (!string.Equals(a, value.FileHash, StringComparison.Ordinal))
		{
			if (value.TemplateUrn == templateUrn)
			{
				ULS.SendTraceTag(1831959140u, ULSCat.msoulscat_formservices_deployment, ULSTraceLevel.Medium, "CheckForConflicts: The assembly {0} from form template {1}({2}) conflicts with a same named assembly in an older version of this form. ", Path.GetFileName(assemblyFullFileName), templateFileName, templateUrn);
				throw new InfoPathLocalizedException(InfoPathResourceManager.Ids.AdminOMErrorDeployAssemblyCollisionOnUpgrade, Path.GetFileName(assemblyFullFileName), templateFileName, templateUrn);
			}
			ULS.SendTraceTag(1831959141u, ULSCat.msoulscat_formservices_deployment, ULSTraceLevel.Medium, "The assembly {0} from form template {1}({2}) conflicts with a same named assembly in form template {3}({4}).", Path.GetFileName(assemblyFullFileName), templateFileName, templateUrn, value.TemplateFileName, value.TemplateUrn);
			throw new InfoPathLocalizedException(InfoPathResourceManager.Ids.AdminOMErrorDeployAssemblyCollision, Path.GetFileName(assemblyFullFileName), templateFileName, templateUrn, value.TemplateFileName, value.TemplateUrn);
		}
	}

	internal static void VisitAllAssemblies(FormTemplateCollection formTemplateCollection, VisitFormVersion visitVersionDelegate)
	{
		foreach (FormTemplate item in (SPPersistedObjectCollection<FormTemplate>)(object)formTemplateCollection)
		{
			foreach (FormTemplate.TemplateInformation value in item.SolutionVersions.Values)
			{
				visitVersionDelegate(item, value);
			}
		}
	}

	private static Dictionary<string, AssemblyRecord> CollectAssemblyInformation()
	{
		if ((SPPersistedObject)(object)SPFarm.Local == (SPPersistedObject)null)
		{
			throw new InfoPathLocalizedException(InfoPathResourceManager.Ids.FormsServerCantFindFarm);
		}
		FormsService formsService = FormsService.TryGetLocal();
		FormTemplateCollection formTemplateCollection = (((SPPersistedObject)(object)formsService != (SPPersistedObject)null) ? formsService.FormTemplates : new FormTemplateCollection(SPFarm.Local));
		Dictionary<string, AssemblyRecord> result = new Dictionary<string, AssemblyRecord>(StringComparer.Ordinal);
		VisitAllAssemblies(formTemplateCollection, delegate(FormTemplate template, FormTemplate.TemplateInformation templateInformation)
		{
			foreach (string key in templateInformation.AssemblyIdentities.Keys)
			{
				AssemblyRecord assemblyRecord = new AssemblyRecord
				{
					HashedIdentity = templateInformation.AssemblyIdentities[key].ClrIdentity,
					FileHash = templateInformation.AssemblyIdentities[key].FileHash,
					TemplateFileName = template.OriginalFileName,
					TemplateUrn = template.FormId
				};
				if (result.TryGetValue(assemblyRecord.HashedIdentity, out var value))
				{
					if (!string.Equals(assemblyRecord.FileHash, value.FileHash, StringComparison.Ordinal))
					{
						ReportAssemblyCollision(assemblyRecord, value);
					}
				}
				else
				{
					result.Add(assemblyRecord.HashedIdentity, assemblyRecord);
				}
			}
		});
		return result;
	}

	private static void ReportAssemblyCollision(AssemblyRecord firstExistingAssembly, AssemblyRecord secondExistingAssembly)
	{
		Monitoring.LogEventTag(1831959142u, MonitoringEvent.IpfsConflictingAssemblyIdentitiesFound, firstExistingAssembly.HashedIdentity, firstExistingAssembly.TemplateFileName, secondExistingAssembly.TemplateFileName);
		ULS.SendTraceTag(1831959143u, ULSCat.msoulscat_formservices_deployment, ULSTraceLevel.High, "ReportAssemblyCollision: Different assemblies with the same identity {0} exist on this farm in {1}({2}) and {3}({4}) form templates.", firstExistingAssembly.HashedIdentity.ToString(), firstExistingAssembly.TemplateFileName.ToString(), firstExistingAssembly.TemplateUrn.ToString(), secondExistingAssembly.TemplateFileName.ToString(), secondExistingAssembly.TemplateUrn.ToString());
		throw new InfoPathLocalizedException(InfoPathResourceManager.Ids.AdminOMErrorDeployExistingAssemblyCollision, firstExistingAssembly.HashedIdentity, firstExistingAssembly.TemplateFileName, firstExistingAssembly.TemplateUrn, secondExistingAssembly.TemplateFileName, secondExistingAssembly.TemplateUrn);
	}

	internal static string ComputeAssemblyIdentity(string fileName)
	{
		AssemblyName assemblyName = AssemblyName.GetAssemblyName(fileName);
		if (assemblyName.GetPublicKey() == null)
		{
			return assemblyName.Name;
		}
		return assemblyName.FullName;
	}

	internal static string ComputeAssemblyFileHash(string fileName)
	{
		byte[] inArray;
		using (SHA256 sHA = new SHA256Managed())
		{
			using FileStream inputStream = new FileStream(fileName, FileMode.Open, FileAccess.Read);
			inArray = sHA.ComputeHash(inputStream);
		}
		return Convert.ToBase64String(inArray);
	}
}
