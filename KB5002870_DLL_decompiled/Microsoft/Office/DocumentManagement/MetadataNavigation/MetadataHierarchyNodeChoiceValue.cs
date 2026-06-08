using System;
using System.Globalization;
using System.Web.UI;
using Microsoft.SharePoint.Navigation;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.Office.DocumentManagement.MetadataNavigation;

internal class MetadataHierarchyNodeChoiceValue : MetadataHierarchyNode, IHierarchyData, ISPHierarchyData
{
	private string choiceValueString;

	public override object UniqueNodeId => choiceValueString;

	public override bool HasChildren => false;

	protected override string AdditionalQueryString => AppendChildQueryStringSegment(string.Format(CultureInfo.CurrentCulture, "TreeField={0}&TreeValue={1}", new object[2]
	{
		SPHttpUtility.UrlKeyValueEncode(myhierarchy.FieldTitle),
		SPHttpUtility.UrlKeyValueEncode(choiceValueString)
	}));

	internal MetadataHierarchyNodeChoiceValue()
	{
	}

	internal MetadataHierarchyNodeChoiceValue(Guid webId, Guid listId, MetadataNavigationHierarchy hierarchy, string choiceValue)
	{
		parentNode = null;
		myhierarchy = hierarchy;
		mylocalds = null;
		choiceValueString = choiceValue;
		mylocalname = choiceValueString;
		mylocaltype = "ChoiceNode";
		mylocallistId = listId;
		mylocalwebId = webId;
		mylocalpath = string.Concat("30:", mylocaltype, ":", mylocalwebId, ":", mylocallistId, ":", hierarchy.FieldId, ":", choiceValueString);
		mylocalchildren = new MetadataHierarchyNodes();
	}
}
