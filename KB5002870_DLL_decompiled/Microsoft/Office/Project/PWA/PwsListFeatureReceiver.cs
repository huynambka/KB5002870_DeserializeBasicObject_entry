using System.Collections;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using Microsoft.SharePoint;
using Microsoft.SharePoint.Upgrade;

namespace Microsoft.Office.Project.PWA;

public class PwsListFeatureReceiver : SPFeatureReceiver
{
	private static readonly SPContentTypeId IssuesContentType = new SPContentTypeId("0x0100DD9A1416BBC74a968F6E648718051133");

	private static readonly SPContentTypeId RisksContentType = new SPContentTypeId("0x010024290FBE2869495eB819832776560730");

	private static readonly SPContentTypeId PwsDocumentsContentType = new SPContentTypeId("0x0101008A98423170284beeB635F43C3CF4E98B");

	private SPLog _log;

	private SPLog Log
	{
		get
		{
			if (_log == null)
			{
				_log = SPLog.GetInstance(((object)this).GetType());
			}
			return _log;
		}
	}

	public override void FeatureUpgrading(SPFeatureReceiverProperties properties, string upgradeActionName, IDictionary<string, string> parameters)
	{
		//IL_0034: Unknown result type (might be due to invalid IL or missing references)
		((SPFeatureReceiver)this).FeatureUpgrading(properties, upgradeActionName, parameters);
		SPFeature feature = properties.Feature;
		object parent = feature.Parent;
		SPWeb val = (SPWeb)((parent is SPWeb) ? parent : null);
		if (val == null)
		{
			throw new SPException(SPResource.GetString(CultureInfo.CurrentUICulture, "FeatureIsNotWebScope", new object[0]));
		}
		if (upgradeActionName.Equals("UpdateRelatedItemsField"))
		{
			Log.InfoTag(2454688u, "Begin UpdateRelatedItemsField() [SPWeb Url=" + val.Url + "]");
			UpdateRelatedItemsField(val, feature);
			Log.InfoTag(2454689u, "End UpdateRelatedItemsField()");
		}
		else if (upgradeActionName.Equals("EnableMobileViews"))
		{
			Log.InfoTag(2454690u, "Begin EnableMobileViews() [SPWeb Url=" + val.Url + "]");
			EnableMobileViews(val, feature);
			Log.InfoTag(2454691u, "End EnableMobileViews()");
		}
	}

	private void EnableMobileViews(SPWeb web, SPFeature feature)
	{
		List<SPView> list = (from val in ((IEnumerable)web.Lists).OfType<SPList>()
			where val.TemplateFeatureId == feature.DefinitionId
			select val).SelectMany((SPList val) => ((IEnumerable)val.Views).OfType<SPView>()).ToList();
		foreach (SPView item in list)
		{
			try
			{
				item.MobileView = true;
				item.MobileDefaultView = item.DefaultView;
				item.Update();
			}
			catch (SPException)
			{
				Log.InfoTag(3219680u, "Mobile view can not be enabled for View [SPView Title=" + item.Title + ",SPWeb Url=" + web.Url + "]");
			}
		}
	}

	private void UpdateRelatedItemsField(SPWeb web, SPFeature feature)
	{
		List<SPList> list = (from val in ((IEnumerable)web.Lists).OfType<SPList>()
			where val.TemplateFeatureId == feature.DefinitionId
			select val).ToList();
		foreach (SPList item in list)
		{
			AddRelatedItemsColumn(item);
			AddRelatedItemsFieldLink(item);
		}
	}

	private void AddRelatedItemsColumn(SPList list)
	{
		if (!list.Fields.Contains(SPBuiltInFieldId.RelatedItems))
		{
			SPField val = list.ParentWeb.AvailableFields[SPBuiltInFieldId.RelatedItems];
			list.Fields.Add(val);
			list.Update();
		}
	}

	private void AddRelatedItemsFieldLink(SPList list)
	{
		//IL_005a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0064: Expected O, but got Unknown
		List<SPContentType> list2 = (from type in ((IEnumerable)list.ContentTypes).OfType<SPContentType>()
			where type.Id == IssuesContentType || type.Id == RisksContentType || type.Id == PwsDocumentsContentType
			select type).ToList();
		foreach (SPContentType item in list2)
		{
			item.FieldLinks.Add(new SPFieldLink(list.Fields[SPBuiltInFieldId.RelatedItems]));
			item.Update();
		}
	}
}
