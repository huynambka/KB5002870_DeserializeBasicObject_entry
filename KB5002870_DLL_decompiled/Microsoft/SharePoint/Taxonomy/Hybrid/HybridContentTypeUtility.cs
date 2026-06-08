using System;
using System.Collections.Generic;
using System.IO;
using System.Reflection;
using System.Text;
using System.Xml;
using Microsoft.Office.Server.Diagnostics;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Taxonomy.ContentTypeSync.Internal;
using Microsoft.SharePoint.Taxonomy.Internal;
using Microsoft.SharePoint.Taxonomy.Internal.Hybrid;

namespace Microsoft.SharePoint.Taxonomy.Hybrid;

internal static class HybridContentTypeUtility
{
	internal static string ExtractCabFiles(string targetFilesDirectory, string originalFileLocation)
	{
		PropertyInfo property = typeof(SPFarm).GetProperty("RequestNoAuth", BindingFlags.Static | BindingFlags.NonPublic);
		CommonUtilities.ConfirmNotNull(property, "propertyInfo");
		object value = property.GetValue(null);
		MethodInfo method = value.GetType().GetMethod("ExtractFilesFromCabinet", BindingFlags.Instance | BindingFlags.Public);
		CommonUtilities.ConfirmNotNull(method, "extractFilesFromCabinet");
		string text = Path.Combine(targetFilesDirectory, Guid.NewGuid().ToString("N"));
		method.Invoke(value, new object[2] { text, originalFileLocation });
		return text;
	}

	internal static string CompressFilesToCab(string targetFileDirectory, string originalFilesDirectory)
	{
		PropertyInfo property = typeof(SPFarm).GetProperty("RequestNoAuth", BindingFlags.Static | BindingFlags.NonPublic);
		CommonUtilities.ConfirmNotNull(property, "propertyInfo");
		object value = property.GetValue(null);
		MethodInfo method = value.GetType().GetMethod("BuildCabinetFile", BindingFlags.Instance | BindingFlags.Public);
		CommonUtilities.ConfirmNotNull(method, "buildCabinetFile");
		string text = Path.Combine(targetFileDirectory, Guid.NewGuid().ToString("N") + ".cab");
		method.Invoke(value, new object[3]
		{
			originalFilesDirectory,
			text,
			uint.MaxValue
		});
		return text;
	}

	internal static string ModifyContentTypePackage(string targetFileDirectory, string originalFileLocation, Guid oldTermStoreId, Guid newTermStoreId, UserPrincipalNameMapper userPrincipalMapper, ref ContentTypeReplicationStatus replicationStatus, bool isReplicate, bool isMigrate)
	{
		string text = ExtractCabFiles(targetFileDirectory, originalFileLocation);
		RestampTermStoreId(text, oldTermStoreId, newTermStoreId);
		replicationStatus |= MapUserName(text, userPrincipalMapper, isReplicate, isMigrate);
		return CompressFilesToCab(targetFileDirectory, text);
	}

	private static void RestampTermStoreId(string extractedFilesDirectory, Guid oldTermStoreId, Guid newTermStoreId)
	{
		string manifestFile = ContentTypeInfo.GetManifestFile(extractedFilesDirectory);
		try
		{
			XmlDocument xmlDocument = new XmlDocument();
			xmlDocument.Load(manifestFile);
			string xpath = "/*[local-name()='SPObjects']/*[local-name()='SPObject']/*[local-name()='FieldTemplate']/*[local-name()='Field']/*[local-name()='Customization']/*[local-name()='ArrayOfProperty']/*[local-name()='Property']/*[local-name()='Value']";
			XmlNodeList xmlNodeList = xmlDocument.SelectNodes(xpath);
			foreach (XmlNode item in xmlNodeList)
			{
				if (string.Equals(item.InnerText, oldTermStoreId.ToString("D"), StringComparison.OrdinalIgnoreCase))
				{
					item.InnerText = newTermStoreId.ToString("D");
				}
			}
			ULS.SendTraceTag(22836548u, ULSCat.msoulscat_OSRV_Taxonomy, ULSTraceLevel.Medium, "Hybrid Content Type: Term store Id mapping finished, old term store: {0}, new term store: {1}", oldTermStoreId, newTermStoreId);
			xmlDocument.Save(manifestFile);
		}
		catch (Exception ex)
		{
			ULS.SendTraceTag(22836549u, ULSCat.msoulscat_OSRV_Taxonomy, ULSTraceLevel.Unexpected, "Hybrid Content Type: Term store Id mapping failed due to exception: {0}", ex.ToString());
		}
	}

	private static ContentTypeReplicationStatus MapUserName(string extractedFilesDirectory, UserPrincipalNameMapper userPrincipalNameMapper, bool isReplicate, bool isMigrate)
	{
		ContentTypeReplicationStatus contentTypeReplicationStatus = ContentTypeReplicationStatus.Successful;
		string text = Path.Combine(extractedFilesDirectory, "workflowassociation.xml");
		if (!File.Exists(text))
		{
			ULS.SendTraceTag(22836550u, ULSCat.msoulscat_OSRV_Taxonomy, ULSTraceLevel.Medium, "Hybrid Content Type: There is no work flow in this content type.");
			return contentTypeReplicationStatus;
		}
		HashSet<string> hashSet = new HashSet<string>();
		string xpath = "/WorkflowAssociations/WorkflowAssociation/object/sFld[@name='m_associationData']";
		string xpath2 = "/*[local-name()='myFields']/*[local-name()='dataFields']/*[local-name()='SharePointListItem_RW']//*[local-name()='Person']/*[local-name()='AccountId']";
		try
		{
			XmlDocument xmlDocument = new XmlDocument();
			xmlDocument.Load(text);
			XmlNodeList xmlNodeList = xmlDocument.SelectNodes(xpath);
			foreach (XmlNode item in xmlNodeList)
			{
				XmlDocument xmlDocument2 = new XmlDocument();
				xmlDocument2.LoadXml(item.InnerText);
				XmlNodeList xmlNodeList2 = xmlDocument2.SelectNodes(xpath2);
				foreach (XmlNode item2 in xmlNodeList2)
				{
					if (!string.IsNullOrEmpty(item2.InnerText))
					{
						hashSet.Add(item2.InnerText);
					}
				}
			}
			Dictionary<string, string> dictionary = new Dictionary<string, string>();
			if (isReplicate)
			{
				dictionary = userPrincipalNameMapper.GetMappedPrincipalNamesInOnPremises(hashSet);
			}
			else if (isMigrate)
			{
				dictionary = userPrincipalNameMapper.GetMappedUserPrincipalNamesInCloud(hashSet);
			}
			foreach (XmlNode item3 in xmlNodeList)
			{
				XmlDocument xmlDocument3 = new XmlDocument();
				xmlDocument3.LoadXml(item3.InnerText);
				XmlNodeList xmlNodeList3 = xmlDocument3.SelectNodes(xpath2);
				foreach (XmlNode item4 in xmlNodeList3)
				{
					if (dictionary.TryGetValue(item4.InnerText, out var value) && !string.IsNullOrEmpty(value))
					{
						item4.InnerText = value;
						ULS.SendTraceTag(22836551u, ULSCat.msoulscat_OSRV_Taxonomy, ULSTraceLevel.Verbose, "Hybrid Content Type: Map user name: {0} to {1}", item4.InnerText, value);
					}
					else
					{
						ULS.SendTraceTag(22836552u, ULSCat.msoulscat_OSRV_Taxonomy, ULSTraceLevel.Verbose, "Hybrid Content Type: Fail to map user name: {0}", item4.InnerText);
						contentTypeReplicationStatus |= ContentTypeReplicationStatus.IdMappingFailure;
					}
				}
				using StringWriter stringWriter = new StringWriter();
				xmlDocument3.Save(stringWriter);
				StringBuilder stringBuilder = stringWriter.GetStringBuilder();
				item3.InnerText = stringBuilder.ToString(0, stringBuilder.Length);
			}
			xmlDocument.Save(text);
		}
		catch (Exception ex)
		{
			ULS.SendTraceTag(22836553u, ULSCat.msoulscat_OSRV_Taxonomy, ULSTraceLevel.Unexpected, "Hybrid Content Type: User name mapping failed due to exception: {0}", ex.ToString());
			contentTypeReplicationStatus |= ContentTypeReplicationStatus.IdMappingFailure;
		}
		return contentTypeReplicationStatus;
	}

	internal static void ImportPackage(string packageId, Stream stream, TaxonomySession session, SPSite site)
	{
		//IL_0045: Unknown result type (might be due to invalid IL or missing references)
		//IL_004f: Expected O, but got Unknown
		//IL_01c0: Unknown result type (might be due to invalid IL or missing references)
		//IL_01ca: Expected O, but got Unknown
		//IL_00cb: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d2: Expected O, but got Unknown
		//IL_013d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0144: Expected O, but got Unknown
		CodeToRunElevated val = null;
		string text = Path.Combine(Path.GetTempPath(), Guid.NewGuid().ToString("N"));
		DirectoryInfo tempFileDir = new DirectoryInfo(text);
		SPSecurity.RunWithElevatedPrivileges((CodeToRunElevated)delegate
		{
			if (tempFileDir.Exists)
			{
				tempFileDir.Delete(recursive: true);
			}
			tempFileDir.Create();
		});
		string temporaryFilePath = Path.Combine(text, Guid.NewGuid().ToString("N") + ".cab");
		_ = temporaryFilePath;
		ULS.SendTraceTag(22902417u, ULSCat.msoulscat_OSRV_Taxonomy, ULSTraceLevel.Medium, "[Hybrid Content Type]: Start to import content type package under: {0}", temporaryFilePath);
		try
		{
			CodeToRunElevated val2 = null;
			if (val == null)
			{
				val = (CodeToRunElevated)delegate
				{
					using FileStream destination = new FileStream(temporaryFilePath, FileMode.Create);
					stream.CopyTo(destination);
				};
			}
			SPSecurity.RunWithElevatedPrivileges(val);
			SyndicationResult result = new SyndicationResult();
			Dictionary<Guid, Dictionary<SPContentTypeId, bool>> sharedContentTypeIds = Subscriber.GetSharedContentTypeIds(site, session.TermStores);
			SubscriberImport importer = new SubscriberImport(site, session, session.DefaultSiteCollectionTermStore, shouldPushdown: true, sharedContentTypeIds, result);
			PackageInfo packageInfo = new PackageInfo(packageId, HubConstants.TypeIdContentType, isPublished: false);
			packageInfo.LocalFilePath = temporaryFilePath;
			bool needToMarkSiteAsHavingExpirationPolicy = false;
			try
			{
				if (val2 == null)
				{
					val2 = (CodeToRunElevated)delegate
					{
						importer.Import(packageInfo, ref needToMarkSiteAsHavingExpirationPolicy);
					};
				}
				SPSecurity.RunWithElevatedPrivileges(val2);
				ULS.SendTraceTag(22902418u, ULSCat.msoulscat_OSRV_Taxonomy, ULSTraceLevel.Medium, "[Hybrid Content Type]: Succeeded importing the package. Package Id: {0}", packageId);
			}
			catch (Exception ex)
			{
				ULS.SendExceptionTag(22902419u, ULSCat.msoulscat_OSRV_Taxonomy, ex, "[Hybrid Content Type]: Failed to import the package. Package Id: {0}", packageId);
				throw;
			}
		}
		finally
		{
			DirectoryInfo tempDir = new DirectoryInfo(text);
			SPSecurity.RunWithElevatedPrivileges((CodeToRunElevated)delegate
			{
				if (tempDir.Exists)
				{
					tempDir.Delete(recursive: true);
				}
			});
		}
	}
}
