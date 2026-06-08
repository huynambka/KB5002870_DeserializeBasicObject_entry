using System;
using System.Globalization;
using System.Web.UI;
using Microsoft.Office.DocumentManagement.Internal;
using Microsoft.SharePoint.Navigation;
using Microsoft.SharePoint.Publishing;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.Office.DocumentManagement.MetadataNavigation;

internal class MetadataHierarchyNodeFieldLabel : MetadataHierarchyNode, IHierarchyData, ISPHierarchyData
{
	internal string parentListDataPath;

	public override object UniqueNodeId => null;

	public override string ToolTip
	{
		get
		{
			if (myhierarchy.IsFolderHierarchy)
			{
				return DocumentManagementResourceManager.GetString(DocumentManagementResourceManager.Ids.MetadataNav_NodeFoldersToolTip, CultureInfo.CurrentUICulture);
			}
			return string.Format(CultureInfo.InvariantCulture, DocumentManagementResourceManager.GetString(DocumentManagementResourceManager.Ids.MetadataNav_NodeFieldLabelToolTip, CultureInfo.CurrentUICulture), new object[1] { Name });
		}
	}

	public override bool HasChildren => true;

	public override string Type
	{
		get
		{
			if (!myhierarchy.IsFolderHierarchy)
			{
				return "FieldNameNode";
			}
			return "FoldersLabelNode";
		}
	}

	protected override string AdditionalQueryString => AppendChildQueryStringSegment(string.Format(CultureInfo.CurrentCulture, "TreeField={0}", new object[1] { SPHttpUtility.UrlKeyValueEncode(myhierarchy.FieldTitle) }));

	internal MetadataHierarchyNodeFieldLabel()
	{
	}

	internal static string EncodeDataPath(string viewDataPath)
	{
		if (string.IsNullOrEmpty(viewDataPath))
		{
			return string.Empty;
		}
		return viewDataPath.Replace(":", "|");
	}

	internal static string DecodeDataPath(string encodedDataPath)
	{
		if (string.IsNullOrEmpty(encodedDataPath))
		{
			return string.Empty;
		}
		return encodedDataPath.Replace("|", ":");
	}

	internal MetadataHierarchyNodeFieldLabel(MetadataNavigationHierarchy hierarchy, Guid webID, Guid listID, string listDataPath)
	{
		CommonUtilities.ConfirmNotNull((object)hierarchy, "hierarchy");
		myhierarchy = hierarchy;
		parentNode = null;
		mylocalds = null;
		mylocalwebId = webID;
		mylocallistId = listID;
		parentListDataPath = listDataPath;
		mylocaltype = (myhierarchy.IsFolderHierarchy ? "FoldersLabelNode" : "FieldNameNode");
		mylocalpath = string.Concat("30:", mylocaltype, ":", mylocalwebId, ":", mylocallistId, ":", hierarchy.FieldId, ":", EncodeDataPath(parentListDataPath));
		mylocalname = hierarchy.FieldDisplayName;
		mylocaltype = "FieldNameNode";
		mylocalchildren = new MetadataHierarchyNodes();
	}
}
