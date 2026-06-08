using System;
using System.Globalization;
using System.Runtime.CompilerServices;
using System.Web.UI;
using Microsoft.SharePoint;
using Microsoft.SharePoint.Navigation;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.Office.DocumentManagement.MetadataNavigation;

internal class MetadataHierarchyNodeContentTypeValue : MetadataHierarchyNode, IHierarchyData, ISPHierarchyData
{
	private SPContentTypeId contentTypeIdValue;

	public override object UniqueNodeId => ((object)System.Runtime.CompilerServices.Unsafe.As<SPContentTypeId, SPContentTypeId>(ref contentTypeIdValue)/*cast due to .constrained prefix*/).ToString();

	public override bool HasChildren => false;

	protected override string AdditionalQueryString => AppendChildQueryStringSegment(string.Format(CultureInfo.CurrentCulture, "TreeField={0}&TreeValue={1}", new object[2]
	{
		SPHttpUtility.UrlKeyValueEncode(myhierarchy.FieldTitle),
		SPHttpUtility.UrlKeyValueEncode(((object)System.Runtime.CompilerServices.Unsafe.As<SPContentTypeId, SPContentTypeId>(ref contentTypeIdValue)/*cast due to .constrained prefix*/).ToString())
	}));

	internal MetadataHierarchyNodeContentTypeValue()
	{
	}

	internal MetadataHierarchyNodeContentTypeValue(Guid webId, Guid listId, MetadataNavigationHierarchy hierarchy, SPContentTypeId contentTypeId, string contentTypeTitle)
	{
		//IL_001c: Unknown result type (might be due to invalid IL or missing references)
		//IL_001e: Unknown result type (might be due to invalid IL or missing references)
		parentNode = null;
		myhierarchy = hierarchy;
		mylocalds = null;
		contentTypeIdValue = contentTypeId;
		mylocalname = contentTypeTitle;
		mylocaltype = "ContentTypeNode";
		mylocallistId = listId;
		mylocalwebId = webId;
		mylocalpath = string.Concat("30:", mylocaltype, ":", mylocalwebId, ":", mylocallistId, ":", hierarchy.FieldId, ":", ((object)System.Runtime.CompilerServices.Unsafe.As<SPContentTypeId, SPContentTypeId>(ref contentTypeIdValue)/*cast due to .constrained prefix*/).ToString());
		mylocalchildren = new MetadataHierarchyNodes();
	}
}
