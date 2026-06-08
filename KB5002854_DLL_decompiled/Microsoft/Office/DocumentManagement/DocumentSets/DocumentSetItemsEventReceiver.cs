using System;
using Microsoft.Office.Server.Diagnostics;
using Microsoft.SharePoint;
using Microsoft.SharePoint.Internal;
using Microsoft.SharePoint.Taxonomy;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.Office.DocumentManagement.DocumentSets;

internal class DocumentSetItemsEventReceiver : SPItemEventReceiver
{
	private static Guid s_guidUseSPResourcePath = new Guid("{A701D850-45F4-4B2B-A839-1C41732154DC}");

	[SuppressPoundPercentUnsafeRef(new string[] { "c107c912-d595-4308-8b62-c898a2a31345" })]
	public override void ItemAdded(SPItemEventProperties properties)
	{
		//IL_0041: Unknown result type (might be due to invalid IL or missing references)
		if (properties == null)
		{
			throw new ArgumentNullException("properties");
		}
		if (properties.AfterProperties["ContentTypeId"] == null)
		{
			return;
		}
		SPContentTypeId val = default(SPContentTypeId);
		((SPContentTypeId)(ref val))._002Ector((string)properties.AfterProperties["ContentTypeId"]);
		if (((SPContentTypeId)(ref val)).IsChildOf(DocumentSetTemplate.Id))
		{
			string text = (string)properties.ListItem.Properties["docset_SkipProvision"];
			if (text == null || text != bool.TrueString)
			{
				DocumentSet documentSet = DocumentSet.GetDocumentSet(properties.ListItem.Folder);
				documentSet.Provision(bProvisionDefaultContent: true);
			}
			ULS.SendTraceTag(3539604u, ULSCat.msoulscat_DLC_DocumentSets, ULSTraceLevel.Medium, "FeatureUsageEvent: Document Set created at {0}", properties.ListItem.Folder.Url);
		}
	}

	[SuppressPoundPercentUnsafeRef(new string[] { "3067afc8-5e8e-44c3-a4e3-21e7c229af83" })]
	public override void ItemAdding(SPItemEventProperties properties)
	{
		//IL_0046: Unknown result type (might be due to invalid IL or missing references)
		//IL_009b: Unknown result type (might be due to invalid IL or missing references)
		if (properties == null)
		{
			throw new ArgumentNullException("properties");
		}
		if (properties.AfterProperties["ContentTypeId"] == null)
		{
			((SPItemEventReceiver)this).ItemUpdating(properties);
			return;
		}
		SPContentTypeId val = default(SPContentTypeId);
		((SPContentTypeId)(ref val))._002Ector((string)properties.AfterProperties["ContentTypeId"]);
		if (((SPContentTypeId)(ref val)).IsChildOf(DocumentSetTemplate.Id))
		{
			properties.AfterProperties["HTML_x0020_File_x0020_Type"] = "Sharepoint.DocumentSet";
		}
		if (SPResourcePathFlight.UsePathAPIWithInactiveKillSwitch(s_guidUseSPResourcePath, "12/31/2016", "DocumentSetItemsEventReceiver.ItemUpdatingKillSwitch"))
		{
			if (SPResourcePath.IsNullOrEmpty(properties.AfterPath))
			{
				return;
			}
		}
		else if (string.IsNullOrEmpty(properties.AfterUrl))
		{
			return;
		}
		if (!((SPContentTypeId)(ref val)).IsChildOf(SPBuiltInContentTypeId.Folder))
		{
			((SPItemEventReceiver)this).ItemUpdating(properties);
		}
	}

	[SuppressPoundPercentUnsafeRef(new string[] { "3067afc8-5e8e-44c3-a4e3-21e7c229af83", "7f123b55-8d4a-4710-a343-cddca8102b1c" })]
	public override void ItemUpdating(SPItemEventProperties properties)
	{
		//IL_0204: Unknown result type (might be due to invalid IL or missing references)
		//IL_020b: Expected O, but got Unknown
		//IL_0086: Unknown result type (might be due to invalid IL or missing references)
		//IL_01be: Unknown result type (might be due to invalid IL or missing references)
		//IL_01c3: Unknown result type (might be due to invalid IL or missing references)
		//IL_01c7: Unknown result type (might be due to invalid IL or missing references)
		if (properties == null)
		{
			throw new ArgumentNullException("properties");
		}
		ULS.SendTraceTag(7475277u, ULSCat.msoulscat_DLC_DocumentSets, ULSTraceLevel.Verbose, "DocumentSetItemsEventReceiver.ItemUpdating started");
		if (SPResourcePathFlight.UsePathAPIWithInactiveKillSwitch(s_guidUseSPResourcePath, "12/31/2016", "DocumentSetItemsEventReceiver.ItemUpdatingKillSwitch"))
		{
			if (SPResourcePath.IsNullOrEmpty(properties.AfterPath))
			{
				return;
			}
		}
		else if (string.IsNullOrEmpty(properties.AfterUrl))
		{
			return;
		}
		if (properties.AfterProperties["ContentTypeId"] != null)
		{
			SPContentTypeId val = default(SPContentTypeId);
			((SPContentTypeId)(ref val))._002Ector((string)properties.AfterProperties["ContentTypeId"]);
			if (((SPContentTypeId)(ref val)).IsChildOf(SPBuiltInContentTypeId.Folder))
			{
				return;
			}
		}
		if (properties.AfterProperties["_docset_NoMedatataSyncRequired"] != null)
		{
			bool.TryParse((string)properties.AfterProperties["_docset_NoMedatataSyncRequired"], out var result);
			if (result)
			{
				properties.AfterProperties["_docset_NoMedatataSyncRequired"] = bool.FalseString;
				return;
			}
		}
		int num = properties.AfterUrl.LastIndexOf('/');
		if (num <= 0)
		{
			return;
		}
		string text = ((!SPResourcePathFlight.UsePathAPIWithInactiveKillSwitch(s_guidUseSPResourcePath, "12/31/2016", "DocumentSetItemsEventReceiver.ItemUpdatingKillSwitchId")) ? properties.AfterUrl.Substring(0, num) : properties.AfterPath.DecodedUrl.Substring(0, num));
		SPWeb web = properties.Web;
		try
		{
			SPListItem listItem;
			if (SPResourcePathFlight.UsePathAPIWithInactiveKillSwitch(s_guidUseSPResourcePath, "12/31/2016", "DocumentSetItemsEventReceiver.ItemUpdatingKillSwitchId"))
			{
				SPResourcePath val2 = SPUrlUtility.CombineUrl(web.ServerRelativePath, SPResourcePath.FromDecodedUrl(text));
				listItem = web.GetListItem(val2);
			}
			else
			{
				text = SPUrlUtility.CombineUrl(web.ServerRelativeUrl, text);
				listItem = web.GetListItem(text);
			}
			DocumentSet documentSet = DocumentSet.FindParentDocumentSet(listItem);
			if (documentSet == null)
			{
				return;
			}
			DocumentSetTemplate contentTypeTemplate = documentSet.ContentTypeTemplate;
			SharedFieldCollection sharedFields = contentTypeTemplate.SharedFields;
			if (sharedFields != null && sharedFields.Count > 0 && properties.ListItem != null)
			{
				SPContentTypeId contentTypeId = properties.ListItem.ContentTypeId;
				if (((SPContentTypeId)(ref contentTypeId)).IsChildOf(SPBuiltInContentTypeId.Folder) && properties.ListItem.ProgId != "OneNote.Notebook")
				{
					return;
				}
			}
			foreach (SPField item in sharedFields)
			{
				SPField val3 = item;
				ULS.SendTraceTag(7475278u, ULSCat.msoulscat_DLC_DocumentSets, ULSTraceLevel.Verbose, "DocumentSetItemsEventReceiver.ItemUpdating processing shared field {0}", val3.InternalName);
				try
				{
					if (properties.AfterUrl == null)
					{
						goto IL_0254;
					}
					string afterUrl = properties.AfterUrl;
					if (!DocumentSet.ShouldSkipItem(afterUrl))
					{
						goto IL_0254;
					}
					goto end_IL_0236;
					IL_0254:
					if (val3.TypeAsString == "TaxonomyFieldType" || val3.TypeAsString == "TaxonomyFieldTypeMulti")
					{
						TaxonomyField taxonomyField = val3 as TaxonomyField;
						string unescapedInternalName = DocumentSet.GetUnescapedInternalName(val3.InternalName);
						string unescapedInternalName2 = DocumentSet.GetUnescapedInternalName(documentSet.ContentType.Fields[taxonomyField.TextField].InternalName);
						if (unescapedInternalName == "TaxKeyword")
						{
							properties.AfterProperties[unescapedInternalName] = ";#";
						}
						else
						{
							properties.AfterProperties[unescapedInternalName] = ((SPField)taxonomyField).GetValidatedString(documentSet.Item[val3.Id]);
						}
						if (documentSet.Item[val3.Id] != null)
						{
							properties.AfterProperties[unescapedInternalName2] = documentSet.Item[val3.Id].ToString();
						}
						else
						{
							properties.AfterProperties[unescapedInternalName2] = null;
						}
						continue;
					}
					string unescapedInternalName3 = DocumentSet.GetUnescapedInternalName(val3.InternalName);
					SPFieldLookup val4 = (SPFieldLookup)(object)((val3 is SPFieldLookup) ? val3 : null);
					if (val4 != null)
					{
						if (!val4.AllowMultipleValues)
						{
							string validatedString = val3.GetValidatedString(documentSet.Item[val3.Id]);
							if (!string.IsNullOrEmpty(validatedString))
							{
								string s = validatedString.Substring(0, validatedString.IndexOf(';'));
								int result2 = 0;
								if (int.TryParse(s, out result2))
								{
									properties.AfterProperties[unescapedInternalName3] = result2;
								}
							}
						}
						else
						{
							properties.AfterProperties[unescapedInternalName3] = val3.GetValidatedString(documentSet.Item[val3.Id]);
						}
					}
					else if (val3 is SPFieldNumber)
					{
						properties.AfterProperties[unescapedInternalName3] = documentSet.Item[val3.Id];
					}
					else
					{
						properties.AfterProperties[unescapedInternalName3] = val3.GetValidatedString(documentSet.Item[val3.Id]);
					}
					end_IL_0236:;
				}
				catch (Exception ex)
				{
					ULS.SendTraceTag(7475279u, ULSCat.msoulscat_DLC_DocumentSets, ULSTraceLevel.Unexpected, "DocSet properties copying failed for field {0} with exception: {1}", val3.InternalName, ex.ToString());
				}
			}
		}
		finally
		{
			((IDisposable)web)?.Dispose();
		}
		ULS.SendTraceTag(7475280u, ULSCat.msoulscat_DLC_DocumentSets, ULSTraceLevel.Verbose, "DocumentSetItemsEventReceiver.ItemUpdating completed");
	}
}
