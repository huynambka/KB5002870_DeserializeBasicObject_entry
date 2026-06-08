using System.Collections.Generic;
using Microsoft.Office.Server.Diagnostics;

namespace Microsoft.SharePoint.Publishing.Internal.Upgrade;

internal class ContentTypeRelationships
{
	private class Node
	{
		private SPContentType contentType;

		private List<SPContentType> children;

		public List<SPContentType> Children => children;

		public SPContentType ContentType => contentType;

		public Node(SPContentType contentType)
		{
			this.contentType = contentType;
			children = new List<SPContentType>();
		}

		public void AddChild(SPContentType child)
		{
			children.Add(child);
		}
	}

	private Dictionary<SPContentTypeId, Node> contentTypesDict;

	public ContentTypeRelationships(SPContentTypeCollection contentTypes)
	{
		//IL_0028: Unknown result type (might be due to invalid IL or missing references)
		//IL_002e: Expected O, but got Unknown
		//IL_0035: Unknown result type (might be due to invalid IL or missing references)
		//IL_0076: Unknown result type (might be due to invalid IL or missing references)
		//IL_007c: Expected O, but got Unknown
		//IL_008d: Unknown result type (might be due to invalid IL or missing references)
		contentTypesDict = new Dictionary<SPContentTypeId, Node>(((SPBaseCollection)contentTypes).Count);
		foreach (SPContentType item in (SPBaseCollection)contentTypes)
		{
			SPContentType val = item;
			contentTypesDict.Add(val.Id, new Node(val));
		}
		foreach (SPContentType item2 in (SPBaseCollection)contentTypes)
		{
			SPContentType val2 = item2;
			SPContentType parent = val2.Parent;
			if (parent != null)
			{
				Node node = contentTypesDict[parent.Id];
				node.AddChild(val2);
			}
		}
	}

	public List<SPContentType> GetDirectDerivedTypes(SPContentTypeId contentTypeId)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return contentTypesDict[contentTypeId].Children;
	}

	public List<SPContentType> GetAllDerivedTypes(SPContentTypeId contentTypeId)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0029: Unknown result type (might be due to invalid IL or missing references)
		List<SPContentType> directDerivedTypes = GetDirectDerivedTypes(contentTypeId);
		List<SPContentType> list = new List<SPContentType>();
		list.AddRange(directDerivedTypes);
		foreach (SPContentType item in directDerivedTypes)
		{
			list.AddRange(GetDirectDerivedTypes(item.Id));
		}
		return list;
	}

	internal void Print()
	{
		//IL_0052: Unknown result type (might be due to invalid IL or missing references)
		//IL_0057: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b4: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b9: Unknown result type (might be due to invalid IL or missing references)
		foreach (KeyValuePair<SPContentTypeId, Node> item in contentTypesDict)
		{
			Node value = item.Value;
			ULS.SendTraceTag(913846389u, ULSCat.msoulscat_CMS_Publishing, ULSTraceLevel.Verbose, "ContentType: {0} id = {1}", value.ContentType.Name, ((object)value.ContentType.Id/*cast due to .constrained prefix*/).ToString());
			foreach (SPContentType child in value.Children)
			{
				value = item.Value;
				ULS.SendTraceTag(913846390u, ULSCat.msoulscat_CMS_Publishing, ULSTraceLevel.Verbose, "\t\tContentType: {0} id = {1}", child.Name, ((object)child.Id/*cast due to .constrained prefix*/).ToString());
			}
		}
	}
}
