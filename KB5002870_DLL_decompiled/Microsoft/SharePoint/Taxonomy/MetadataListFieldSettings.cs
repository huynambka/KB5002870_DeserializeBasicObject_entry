using System;
using System.Reflection;

namespace Microsoft.SharePoint.Taxonomy;

internal class MetadataListFieldSettings
{
	private SPList metadataList;

	private bool? enableKeywords;

	private bool? enablePromotion;

	private Guid guidKeywords = new Guid("{23F27201-BEE3-471e-B2E7-B64FD8B7CA38}");

	internal bool ListHasKeywordsField => metadataList.Fields.Contains(guidKeywords);

	internal bool EnableKeywordsField
	{
		get
		{
			if (!enableKeywords.HasValue)
			{
				enableKeywords = IsKeywordsFieldEnabled(metadataList);
			}
			return enableKeywords.Value;
		}
		set
		{
			enableKeywords = value;
		}
	}

	internal bool EnableMetadataPromotion
	{
		get
		{
			if (!enablePromotion.HasValue)
			{
				enablePromotion = IsMetadataPromotionEnabled(metadataList);
			}
			return enablePromotion.Value;
		}
		set
		{
			enablePromotion = value;
		}
	}

	public MetadataListFieldSettings(SPList list)
	{
		if (list == null)
		{
			throw new ArgumentNullException("list");
		}
		metadataList = list;
	}

	internal bool IsKeywordsFieldEnabled(SPList list)
	{
		if (list == null)
		{
			throw new ArgumentNullException("list");
		}
		if (ListHasKeywordsField)
		{
			return KeywordsFieldExistsInContentTypes(bAdd: false);
		}
		return false;
	}

	internal static bool IsMetadataPromotionEnabled(SPList list)
	{
		//IL_0050: Unknown result type (might be due to invalid IL or missing references)
		//IL_005a: Invalid comparison between Unknown and I4
		if (list == null)
		{
			throw new ArgumentNullException("list");
		}
		Assembly executingAssembly = Assembly.GetExecutingAssembly();
		string fullName = executingAssembly.FullName;
		bool flag = false;
		int num = checked(((SPBaseCollection)list.EventReceivers).Count - 1);
		while (num >= 0 && !flag)
		{
			SPEventReceiverDefinition val = list.EventReceivers[num];
			if (val.Name == "TaxonomyItemAddedAsyncEventReceiver" && (int)val.Type == 10001 && val.Assembly == fullName)
			{
				flag = true;
			}
			num = checked(num - 1);
		}
		return flag;
	}

	internal void Update()
	{
		if (EnableKeywordsField)
		{
			EnsureKeywordsField();
		}
		EnsureListEventHandlers(EnableMetadataPromotion);
	}

	private void EnsureKeywordsField()
	{
		SPField val = null;
		if (!metadataList.Fields.Contains(guidKeywords))
		{
			SPWeb parentWeb = metadataList.ParentWeb;
			val = parentWeb.AvailableFields[guidKeywords];
			metadataList.Fields.Add(val);
		}
		else
		{
			KeywordsFieldExistsInContentTypes(bAdd: true);
		}
	}

	private void EnsureListEventHandlers(bool bAdd)
	{
		//IL_008d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0097: Invalid comparison between Unknown and I4
		//IL_00c2: Unknown result type (might be due to invalid IL or missing references)
		//IL_00cc: Invalid comparison between Unknown and I4
		Assembly executingAssembly = Assembly.GetExecutingAssembly();
		string fullName = executingAssembly.FullName;
		if (bAdd)
		{
			TaxonomyField.AddEventReceiverIfNotExists(metadataList.EventReceivers, (SPEventReceiverType)10001, fullName, "Microsoft.SharePoint.Taxonomy.TaxonomyItemAsyncEventReceiver", "TaxonomyItemAddedAsyncEventReceiver", (SPEventReceiverSynchronization)2);
			TaxonomyField.AddEventReceiverIfNotExists(metadataList.EventReceivers, (SPEventReceiverType)10002, fullName, "Microsoft.SharePoint.Taxonomy.TaxonomyItemAsyncEventReceiver", "TaxonomyItemUpdatedEventReceiver", (SPEventReceiverSynchronization)2);
			return;
		}
		for (int num = checked(((SPBaseCollection)metadataList.EventReceivers).Count - 1); num >= 0; num = checked(num - 1))
		{
			SPEventReceiverDefinition val = metadataList.EventReceivers[num];
			if (val.Name == "TaxonomyItemAddedAsyncEventReceiver" && (int)val.Type == 10001 && val.Assembly == fullName)
			{
				val.Delete();
			}
			else if (val.Name == "TaxonomyItemUpdatedEventReceiver" && (int)val.Type == 10002 && val.Assembly == fullName)
			{
				val.Delete();
			}
		}
	}

	internal bool KeywordsFieldExistsInContentTypes(bool bAdd)
	{
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		//IL_0037: Expected O, but got Unknown
		//IL_0038: Unknown result type (might be due to invalid IL or missing references)
		//IL_003d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0041: Unknown result type (might be due to invalid IL or missing references)
		//IL_004e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0053: Unknown result type (might be due to invalid IL or missing references)
		//IL_0057: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ca: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d1: Expected O, but got Unknown
		SPField val = null;
		bool result = true;
		if (!metadataList.AllowContentTypes)
		{
			return result;
		}
		foreach (SPContentType item in (SPBaseCollection)metadataList.ContentTypes)
		{
			SPContentType val2 = item;
			SPContentTypeId id = val2.Id;
			if (!((SPContentTypeId)(ref id)).IsChildOf(SPBuiltInContentTypeId.Document))
			{
				SPContentTypeId id2 = val2.Id;
				if (!((SPContentTypeId)(ref id2)).IsChildOf(SPBuiltInContentTypeId.DocumentSet))
				{
					continue;
				}
			}
			if (val2.FieldLinks[guidKeywords] != null)
			{
				continue;
			}
			if (bAdd)
			{
				bool flag = val2.Sealed;
				bool readOnly = val2.ReadOnly;
				try
				{
					if (flag || readOnly)
					{
						val2.Sealed = false;
						val2.ReadOnly = false;
					}
					if (val == null)
					{
						SPWeb parentWeb = metadataList.ParentWeb;
						val = parentWeb.AvailableFields[guidKeywords];
					}
					SPFieldLink val3 = new SPFieldLink(val);
					val2.FieldLinks.Add(val3);
					val2.Update(false, false);
				}
				finally
				{
					if (flag || readOnly)
					{
						val2.Sealed = flag;
						val2.ReadOnly = readOnly;
						val2.Update(false, false);
					}
				}
			}
			else
			{
				result = false;
				if (!bAdd)
				{
					break;
				}
			}
		}
		return result;
	}
}
