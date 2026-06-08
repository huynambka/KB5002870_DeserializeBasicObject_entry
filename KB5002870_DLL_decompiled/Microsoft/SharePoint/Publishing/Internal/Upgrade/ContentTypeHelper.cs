using System;
using System.Collections.Generic;
using System.Text;
using Microsoft.Office.Server.Diagnostics;

namespace Microsoft.SharePoint.Publishing.Internal.Upgrade;

internal static class ContentTypeHelper
{
	private delegate void FieldOperation(SPField field);

	public static void UpdateGhostedContentTypeAfterUpgrade(SPWeb web, SPContentType siteContentType, SPContentTypeCollection siteContentTypes)
	{
		//IL_0043: Unknown result type (might be due to invalid IL or missing references)
		//IL_013a: Unknown result type (might be due to invalid IL or missing references)
		ULS.SendTraceTag(913846392u, ULSCat.msoulscat_CMS_Publishing, ULSTraceLevel.Medium, "ContentTypeHelper.UpdateGhostedContentTypeAfterUpgrade(web = {0}, siteContentType={1}", web.Url, siteContentType.Name);
		ContentTypeRelationships contentTypeRelationships = new ContentTypeRelationships(siteContentTypes);
		List<SPContentType> list = new List<SPContentType>();
		List<SPContentType> allDerivedTypes = contentTypeRelationships.GetAllDerivedTypes(siteContentType.Id);
		allDerivedTypes.Add(siteContentType);
		foreach (SPContentType item in allDerivedTypes)
		{
			if (item.Sealed)
			{
				ULS.SendTraceTag(913846393u, ULSCat.msoulscat_CMS_Publishing, ULSTraceLevel.Medium, "Temporarily unseal content type {0}", item.Name);
				item.Sealed = false;
				UpdateConflictDetector.Detector.ReportChange(item);
				item.Update();
				list.Add(item);
			}
		}
		UpdateConflictDetector.Detector.ReportChange(siteContentType);
		if (!string.IsNullOrEmpty(siteContentType.DocumentTemplate))
		{
			siteContentType.DocumentTemplate = siteContentType.DocumentTemplate;
		}
		siteContentType.Update(true);
		UpdateGhostedContentTypeAfterUpgrade(web, siteContentType, contentTypeRelationships, list);
		SPWeb val = web.Site.OpenWeb(web.ID);
		try
		{
			SPContentTypeCollection contentTypes = val.ContentTypes;
			foreach (SPContentType item2 in list)
			{
				SPContentType val2 = contentTypes[item2.Id];
				ULS.SendTraceTag(913846576u, ULSCat.msoulscat_CMS_Publishing, ULSTraceLevel.Medium, "Re-seal content type {0}", val2.Name);
				val2.Sealed = true;
				UpdateConflictDetector.Detector.ReportChange(val2);
				val2.Update();
			}
		}
		finally
		{
			((IDisposable)val)?.Dispose();
		}
	}

	private static void UpdateGhostedContentTypeAfterUpgrade(SPWeb web, SPContentType siteContentType, ContentTypeRelationships contentTypeRelations, List<SPContentType> contentTypesToBeResealed)
	{
		//IL_0010: Unknown result type (might be due to invalid IL or missing references)
		//IL_007e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0085: Expected O, but got Unknown
		_ = web.Site;
		IList<SPContentTypeUsage> usages = SPContentTypeUsage.GetUsages(siteContentType);
		List<SPContentType> directDerivedTypes = contentTypeRelations.GetDirectDerivedTypes(siteContentType.Id);
		foreach (SPContentType item in directDerivedTypes)
		{
			UpdateGhostedContentTypeAfterUpgrade(web, item, contentTypeRelations, contentTypesToBeResealed);
		}
		foreach (SPContentTypeUsage item2 in usages)
		{
			if (!item2.IsUrlToList)
			{
				continue;
			}
			string text = web.Site.MakeFullUrl(item2.Url);
			SPSite val = new SPSite(text);
			try
			{
				SPWeb val2 = val.OpenWeb();
				try
				{
					SPList list = val2.GetList(item2.Url);
					UpdateContentTypeOnList(list, siteContentType);
				}
				finally
				{
					((IDisposable)val2)?.Dispose();
				}
			}
			finally
			{
				((IDisposable)val)?.Dispose();
			}
		}
	}

	public static void Delete(SPContentType contentType)
	{
		//IL_006b: Expected O, but got Unknown
		if (contentType == null)
		{
			ULS.SendTraceTag(913846577u, ULSCat.msoulscat_CMS_Publishing, ULSTraceLevel.Unexpected, "ContentTypeHelper.Delete: content type not found");
		}
		ULS.SendTraceTag(913846578u, ULSCat.msoulscat_CMS_Publishing, ULSTraceLevel.High, "ContentTypeHelper.Delete: Delete content type {0}", contentType.Name);
		if (contentType.Sealed)
		{
			contentType.Sealed = false;
			UpdateConflictDetector.Detector.ReportChange(contentType);
			contentType.Update(true);
		}
		try
		{
			contentType.Delete();
		}
		catch (SPException ex)
		{
			SPException ex2 = ex;
			ULS.SendTraceTag(913846579u, ULSCat.msoulscat_CMS_Publishing, ULSTraceLevel.Unexpected, "ContentTypeHelper.Delete: Failed to delete content type");
			TraceDependentUrls(contentType);
			throw ex2;
		}
	}

	private static void TraceDependentUrls(SPContentType contentType)
	{
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.AppendFormat("TraceDependentUrls: content type {0}: ", contentType.Name);
		IList<SPContentTypeUsage> usages = SPContentTypeUsage.GetUsages(contentType);
		foreach (SPContentTypeUsage item in usages)
		{
			stringBuilder.AppendFormat("used by {0}, is list ={1};", item.Url, item.IsUrlToList);
		}
		ULS.SendTraceTag(913846580u, ULSCat.msoulscat_CMS_Publishing, ULSTraceLevel.Medium, "{0}", stringBuilder.ToString());
	}

	private static void FindMissingField(SPFieldCollection targetFields, SPFieldCollection referenceFields, FieldOperation missingFieldCallback)
	{
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0015: Expected O, but got Unknown
		foreach (SPField item in (SPBaseCollection)targetFields)
		{
			SPField val = item;
			SPField val2;
			try
			{
				val2 = referenceFields[val.Id];
			}
			catch (ArgumentException)
			{
				val2 = null;
			}
			catch (Exception ex2)
			{
				ULS.SendTraceTag(930046573u, ULSCat.msoulscat_CMS_Publishing, ULSTraceLevel.Unexpected, "ContentTypeHelper.FindMissingField(): failed when accessing field (InternalName={0}, id={1}), with exception {2}", val.InternalName, val.Id.ToString(), ex2.ToString());
				throw;
			}
			if (val2 == null)
			{
				missingFieldCallback(val);
			}
		}
	}

	private static void EnsureFieldCanBeDeleted(SPField field)
	{
		string text = field.SchemaXml;
		bool flag = false;
		if (text.Contains("Hidden=\"TRUE\""))
		{
			ULS.SendTraceTag(930046574u, ULSCat.msoulscat_CMS_Publishing, ULSTraceLevel.Verbose, "ContentTypeHelper.EnsureFieldCanBeDeleted.EnsureFieldCanBeDeleted(field={0}): change Hidden attribute from true to false", field.InternalName);
			text = text.Replace("Hidden=\"TRUE\"", "Hidden=\"FALSE\"");
			flag = true;
		}
		if (text.Contains("ReadOnly=\"TRUE\""))
		{
			ULS.SendTraceTag(930046575u, ULSCat.msoulscat_CMS_Publishing, ULSTraceLevel.Verbose, "ContentTypeHelper.EnsureFieldCanBeDeleted.EnsureFieldCanBeDeleted(field={0}): change ReadOnly attribute from true to false", field.InternalName);
			text = text.Replace("ReadOnly=\"TRUE\"", "ReadOnly=\"FALSE\"");
			flag = true;
		}
		if (flag)
		{
			field.SchemaXml = text;
		}
	}

	internal static void UpdateContentTypeOnList(SPList list, SPContentType contentType)
	{
		//IL_004c: Unknown result type (might be due to invalid IL or missing references)
		bool changed = false;
		ULS.SendTraceTag(930046576u, ULSCat.msoulscat_CMS_Publishing, ULSTraceLevel.Medium, "ContentTypeHelper.UpdateContentTypeOnList(list={0}, contentType={1}) Enter", list.DefaultViewUrl, contentType.Name);
		SPContentTypeCollection contentTypes = list.ContentTypes;
		SPContentType val = CommonUtilities.FindContentTypeOnList(contentTypes, contentType.Id);
		if (val != null)
		{
			SPFieldCollection fields = contentType.Fields;
			SPFieldCollection listFields = list.Fields;
			SPFieldCollection fields2 = val.Fields;
			ULS.SendTraceTag(930046577u, ULSCat.msoulscat_CMS_Publishing, ULSTraceLevel.Verbose, "ContentTypeHelper.UpdateContentTypeOnList(): Add fields that existing in siteFields but not in listFields");
			FindMissingField(fields, listFields, delegate(SPField missingField)
			{
				ULS.SendTraceTag(913846582u, ULSCat.msoulscat_CMS_Publishing, ULSTraceLevel.Medium, "Adding missing field {0}", missingField.InternalName);
				listFields.Add(missingField);
				changed = true;
			});
			ULS.SendTraceTag(930046578u, ULSCat.msoulscat_CMS_Publishing, ULSTraceLevel.Verbose, "ContentTypeHelper.UpdateContentTypeOnList(): Delete fields that existing in listFields but not in siteFields");
			FindMissingField(fields2, fields, delegate(SPField extraField)
			{
				SPField val2 = null;
				try
				{
					val2 = listFields[extraField.Id];
				}
				catch (Exception ex)
				{
					val2 = null;
					ULS.SendTraceTag(930379627u, ULSCat.msoulscat_CMS_Publishing, ULSTraceLevel.Medium, "ContentTypeHelper.FindMissingField(): skipping field not found (InternalName={0}, id={1}), with exception {2}", extraField.InternalName, extraField.Id.ToString(), ex.ToString());
				}
				if (val2 != null)
				{
					ULS.SendTraceTag(913846583u, ULSCat.msoulscat_CMS_Publishing, ULSTraceLevel.Medium, "Delete extra field {0}", val2.InternalName);
					if (val2.Sealed)
					{
						val2.Sealed = false;
					}
					EnsureFieldCanBeDeleted(val2);
					listFields.Delete(val2.InternalName);
					changed = true;
				}
			});
		}
		if (changed)
		{
			list.Update();
		}
		ULS.SendTraceTag(930046579u, ULSCat.msoulscat_CMS_Publishing, ULSTraceLevel.Medium, "ContentTypeHelper.UpdateContentTypeOnList() Exit");
	}
}
