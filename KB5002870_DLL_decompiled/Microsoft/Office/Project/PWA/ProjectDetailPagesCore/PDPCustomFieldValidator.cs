using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using Microsoft.Office.Project.PWA.WebParts;
using Microsoft.Office.Project.Server.Library;
using Microsoft.SharePoint;

namespace Microsoft.Office.Project.PWA.ProjectDetailPagesCore;

internal class PDPCustomFieldValidator : PDPValidation
{
	private class GuidComparer : IComparer
	{
		private static GuidComparer _theInstance = new GuidComparer();

		internal static IComparer GetInstance()
		{
			return _theInstance;
		}

		public int Compare(object x, object y)
		{
			Guid guid = (Guid)x;
			Guid value = (Guid)y;
			return guid.CompareTo(value);
		}
	}

	private Guid[] orderedCustomFieldUids;

	public static PDPCustomFieldValidator GetInstance(SPListItem pdpItem)
	{
		ProjectFieldPartBase[] webParts = PDPValidation.GetWebParts<ProjectFieldPartBase>(pdpItem);
		if (webParts == null || webParts.Length == 0)
		{
			return null;
		}
		Guid[] uniqueCustomFieldsFromFieldParts = GetUniqueCustomFieldsFromFieldParts(webParts);
		if (uniqueCustomFieldsFromFieldParts == null || uniqueCustomFieldsFromFieldParts.Length == 0)
		{
			return null;
		}
		return new PDPCustomFieldValidator(pdpItem.Name, PDPSharePointItem.GetDisplayName(pdpItem), uniqueCustomFieldsFromFieldParts);
	}

	protected static Guid[] GetUniqueCustomFieldsFromFieldParts(ProjectFieldPartBase[] parts)
	{
		List<Guid> list = new List<Guid>();
		foreach (ProjectFieldPartBase projectFieldPartBase in parts)
		{
			if (projectFieldPartBase.FieldList != null)
			{
				Guid[] fieldList = projectFieldPartBase.FieldList;
				foreach (Guid item in fieldList)
				{
					list.Add(item);
				}
			}
		}
		IEnumerable<Guid> collection = list.OrderBy((Guid customFieldUid) => customFieldUid).Distinct();
		return new List<Guid>(collection).ToArray();
	}

	protected PDPCustomFieldValidator(string pageAspName, string pageTitle, Guid[] sortedCustomFields)
		: base(pageAspName, pageTitle)
	{
		orderedCustomFieldUids = sortedCustomFields;
	}

	public bool HandleInvalidField(Guid customFieldUid, string customFieldName)
	{
		int num = Array.BinarySearch(orderedCustomFieldUids, customFieldUid, GuidComparer.GetInstance());
		if (num < 0)
		{
			return false;
		}
		AddInvalidItem(customFieldName);
		return true;
	}
}
