using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Security.Permissions;
using System.Text;
using System.Xml;
using Microsoft.Office.Server;
using Microsoft.Office.Server.Diagnostics;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Taxonomy.ContentTypeSync.Internal;
using Microsoft.SharePoint.Taxonomy.Internal;

namespace Microsoft.SharePoint.Taxonomy.ContentTypeSync;

[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public sealed class ContentTypePublisher
{
	internal delegate void CodeToRun(HubSharedContentTypeManager contentTypeManager);

	private const string nsAllowedContentTypes = "http://schemas.microsoft.com/office/documentsets/allowedcontenttypes";

	private SPSite site;

	public ContentTypePublisher(SPSite hubSite)
	{
		CommonUtilities.ConfirmNotNull(hubSite, "hubSite");
		CommonUtilities.ConfirmNotNull(hubSite.RootWeb, "hubSite.RootWeb");
		if (!IsContentTypeSharingEnabled(hubSite))
		{
			throw new ArgumentException(Resources.GetString("ErrorNotHubSite"), "hubSite");
		}
		site = hubSite;
	}

	public void Publish(SPContentType contentType)
	{
		CheckPermissions();
		CommonUtilities.ConfirmNotNull(contentType, "contentType");
		List<SPContentType> contentTypeList = GetAndValidateContentTypeWithDependents(contentType);
		if (contentTypeList == null)
		{
			throw new ContentTypeSyndicationException(Resources.GetString("ContentTypeContainsLocalTermSets"));
		}
		Run(delegate(HubSharedContentTypeManager contentTypeManager)
		{
			Dictionary<MetadataWebServiceApplicationProxy, bool> result = contentTypeManager.PublishContentTypes(contentTypeList);
			CheckResult(result);
		});
	}

	public void Unpublish(SPContentType contentType)
	{
		CheckPermissions();
		CommonUtilities.ConfirmNotNull(contentType, "contentType");
		Run(delegate(HubSharedContentTypeManager contentTypeManager)
		{
			//IL_0007: Unknown result type (might be due to invalid IL or missing references)
			Dictionary<MetadataWebServiceApplicationProxy, bool> result = contentTypeManager.UnpublishContentType(contentType.Id, contentType.Name);
			CheckResult(result);
		});
	}

	public bool IsPublished(SPContentType contentType)
	{
		CheckPermissions();
		bool isPublished = false;
		Run(delegate(HubSharedContentTypeManager contentTypeManager)
		{
			//IL_0018: Unknown result type (might be due to invalid IL or missing references)
			CommonUtilities.ConfirmNotNull(contentType, "contentType");
			isPublished = contentTypeManager.IsSharedContentType(contentType.Id);
		});
		return isPublished;
	}

	public static bool IsContentTypeSharingEnabled(SPSite hubSite)
	{
		CommonUtilities.ConfirmNotNull(hubSite, "hubSite");
		return hubSite.Features[FeatureIds.MetadataHub] != null;
	}

	internal static List<SPContentType> GetAndValidateContentTypeWithDependents(SPContentType contentType)
	{
		CommonUtilities.ConfirmNotNull(contentType, "contentType");
		List<SPContentType> list = new List<SPContentType>();
		list.Add(contentType);
		if (IsDocumentSetContentType(contentType))
		{
			List<SPContentType> dependentContentTypesForDocumentSet = GetDependentContentTypesForDocumentSet(contentType);
			if (dependentContentTypesForDocumentSet.Count > 0)
			{
				list.AddRange(dependentContentTypesForDocumentSet);
			}
		}
		foreach (SPContentType item in list)
		{
			if (DoesContentTypeContainLocalTermSet(item))
			{
				return null;
			}
		}
		return list;
	}

	private static bool DoesContentTypeContainLocalTermSet(SPContentType contentType)
	{
		//IL_0046: Unknown result type (might be due to invalid IL or missing references)
		//IL_004c: Expected O, but got Unknown
		bool result = false;
		SPFieldCollection fields = contentType.Fields;
		if (SPContext.Current != null && SPContext.Current.Site != null)
		{
			TaxonomySession taxonomySession = new TaxonomySession(SPContext.Current.Site);
			foreach (SPField item in (SPBaseCollection)fields)
			{
				SPField val = item;
				TaxonomyField taxField = val as TaxonomyField;
				if (taxField == null || !(taxField.TermSetId != Guid.Empty))
				{
					continue;
				}
				try
				{
					TermStore termStore = taxonomySession.TermStores.FirstOrDefault((TermStore t) => t.Id == taxField.SspId);
					if (termStore != null)
					{
						TermSet termSet = termStore.GetTermSet(taxField.TermSetId);
						if (termSet != null && termSet.Group.IsSiteCollectionGroup)
						{
							result = true;
							ULS.SendTraceTag(1731343716u, ULSCat.msoulscat_OSRV_Taxonomy, ULSTraceLevel.High, "Failed to publish content type because content type '{0}' contains metadata field '{1}' bound to local term set.", contentType.Name, ((SPField)taxField).Title);
							break;
						}
					}
				}
				catch (IndexOutOfRangeException ex)
				{
					ULS.SendTraceTag(1731343717u, ULSCat.msoulscat_OSRV_Taxonomy, ULSTraceLevel.Unexpected, "Failed to publish content type because term store '{0}' does not exist." + ex.Message + ex.StackTrace, taxField.SspId);
				}
			}
		}
		return result;
	}

	internal DateTime GetLastPublishedDate(SPContentType contentType)
	{
		CommonUtilities.ConfirmNotNull(contentType, "contentType");
		DateTime dateTime = DateTime.MinValue;
		Run(delegate(HubSharedContentTypeManager contentTypeManager)
		{
			//IL_0008: Unknown result type (might be due to invalid IL or missing references)
			dateTime = contentTypeManager.GetLastPublishedDate(contentType.Id);
		});
		return dateTime;
	}

	internal static bool IsDocumentSetContentType(SPContentType contentType)
	{
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0011: Unknown result type (might be due to invalid IL or missing references)
		//IL_0014: Unknown result type (might be due to invalid IL or missing references)
		CommonUtilities.ConfirmNotNull(contentType, "contentType");
		SPContentTypeId id = contentType.Id;
		return ((SPContentTypeId)(ref id)).IsChildOf(ContentTypeIds.DocumentSet);
	}

	private static List<SPContentType> GetDependentContentTypesForDocumentSet(SPContentType docsetContentType)
	{
		//IL_0095: Unknown result type (might be due to invalid IL or missing references)
		//IL_0097: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ae: Unknown result type (might be due to invalid IL or missing references)
		List<SPContentType> list = new List<SPContentType>();
		string text = docsetContentType.XmlDocuments["http://schemas.microsoft.com/office/documentsets/allowedcontenttypes"];
		if (!string.IsNullOrEmpty(text))
		{
			XmlDocument xmlDocument = new XmlDocument();
			using (XmlTextReader xmlTextReader = new XmlTextReader(new StringReader(text)))
			{
				xmlTextReader.DtdProcessing = DtdProcessing.Prohibit;
				xmlDocument.Load(xmlTextReader);
			}
			XmlElement documentElement = xmlDocument.DocumentElement;
			SPContentTypeId val = default(SPContentTypeId);
			foreach (XmlNode childNode in documentElement.ChildNodes)
			{
				string value = childNode.Attributes["id"].Value;
				((SPContentTypeId)(ref val))._002Ector(value);
				if (!(val == SPBuiltInContentTypeId.Document))
				{
					SPContentType val2 = docsetContentType.ParentWeb.AvailableContentTypes[val];
					if (val2 != null)
					{
						list.Add(val2);
					}
				}
			}
		}
		return list;
	}

	private static void CheckResult(Dictionary<MetadataWebServiceApplicationProxy, bool> result)
	{
		if (result.Count == 0)
		{
			throw new ContentTypeSyndicationException(Resources.GetString("ErrorNoValidProxy"));
		}
		StringBuilder stringBuilder = new StringBuilder();
		StringBuilder stringBuilder2 = new StringBuilder();
		bool flag = true;
		bool flag2 = true;
		bool flag3 = false;
		foreach (KeyValuePair<MetadataWebServiceApplicationProxy, bool> item in result)
		{
			if (item.Value)
			{
				if (flag)
				{
					flag = false;
				}
				else
				{
					stringBuilder.Append(",");
				}
				stringBuilder.Append(((SPPersistedObject)item.Key).Name);
				continue;
			}
			flag3 = true;
			if (flag2)
			{
				flag2 = false;
			}
			else
			{
				stringBuilder2.Append(",");
			}
			stringBuilder2.Append(((SPPersistedObject)item.Key).Name);
		}
		if (flag3)
		{
			if (stringBuilder.Length > 0)
			{
				throw new ContentTypeSyndicationException(SyndicationStatus.Failed, Resources.GetFormattedString("ErrorResultOnProxy", stringBuilder.ToString(), stringBuilder2.ToString()));
			}
			throw new ContentTypeSyndicationException(SyndicationStatus.Failed, Resources.GetFormattedString("ErrorFailedOnProxy", stringBuilder2.ToString()));
		}
	}

	private void CheckPermissions()
	{
		if (!((SPSecurableObject)site.RootWeb).DoesUserHavePermissions((SPBasePermissions)262144))
		{
			throw new UnauthorizedAccessException();
		}
	}

	internal void Run(CodeToRun codeToRun)
	{
		//IL_001b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0025: Expected O, but got Unknown
		SPSecurity.RunWithElevatedPrivileges((CodeToRunElevated)delegate
		{
			//IL_001b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0020: Unknown result type (might be due to invalid IL or missing references)
			//IL_0026: Expected O, but got Unknown
			SPSite val = new SPSite(site.ID, site.Zone);
			try
			{
				SPWeb rootWeb = val.RootWeb;
				bool allowUnsafeUpdates = rootWeb.AllowUnsafeUpdates;
				try
				{
					rootWeb.AllowUnsafeUpdates = true;
					HubSharedContentTypeManager contentTypeManager = new HubSharedContentTypeManager(val.RootWeb);
					codeToRun(contentTypeManager);
				}
				finally
				{
					rootWeb.AllowUnsafeUpdates = allowUnsafeUpdates;
				}
			}
			finally
			{
				((IDisposable)val)?.Dispose();
			}
		});
	}
}
