using System;
using System.Security.Permissions;
using System.Web;
using Microsoft.SharePoint.Client;
using Microsoft.SharePoint.Library;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint;

[ClientCallableType(Name = "RelatedFieldCollection", CollectionChildItemType = typeof(SPRelatedField), CollectionIndexerMethodClientName = "GetByFieldId", ServerTypeId = "{4703193f-e3ed-445b-8612-7c6218e0eb5a}", SampleUrl = "{apiroot}/web/lists({listid})/GetRelatedFields()")]
[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
[SubsetCallableType]
public class SPRelatedFieldCollection : SPBaseCollection
{
	internal enum RelatedFields
	{
		Min = -1,
		WebId,
		ListId,
		FieldId,
		DeleteBehavior,
		Max
	}

	private SPList m_List;

	private int m_iCount;

	private object[,] m_arrRelatedFieldSchema;

	private bool m_bRelatedDataInited;

	private SPRelationshipDeleteBehavior? m_relationshipDeleteBehavior;

	public SPList List => m_List;

	internal override bool IsDirty => false;

	internal SPRelationshipDeleteBehavior? RelationshipDeleteBehavior => m_relationshipDeleteBehavior;

	public override int Count
	{
		[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
		get
		{
			EnsureRelatedFields();
			return m_iCount;
		}
	}

	public SPRelatedField this[int iIndex]
	{
		get
		{
			if (iIndex < 0 || iIndex >= Count)
			{
				throw new ArgumentOutOfRangeException("iIndex");
			}
			return new SPRelatedField(this, m_arrRelatedFieldSchema, iIndex);
		}
	}

	internal SPRelatedFieldCollection(SPList list, SPRelationshipDeleteBehavior? deleteBehavior)
	{
		m_List = list;
		m_relationshipDeleteBehavior = deleteBehavior;
		EnsureRelatedFields();
	}

	internal override object ItemAtIndex(int iIndex)
	{
		return this[iIndex];
	}

	internal override void Undirty()
	{
	}

	internal void EnsureRelatedFields()
	{
		if (!m_bRelatedDataInited)
		{
			uint pdwColCount = 0u;
			uint pdwRowCount = 0u;
			object pvarDataSet = null;
			SPWeb web = m_List.Lists.Web;
			SPRequest request = web.Request;
			SPSecurity.SetListInHttpContext(HttpContext.Current, m_List.InternalName);
			request.GetRelatedFieldsAsSafeArray(web.Url, m_List.InternalName, !m_relationshipDeleteBehavior.HasValue, (int)(m_relationshipDeleteBehavior.HasValue ? m_relationshipDeleteBehavior.Value : SPRelationshipDeleteBehavior.None), out pdwColCount, out pdwRowCount, out pvarDataSet);
			m_bRelatedDataInited = true;
			m_arrRelatedFieldSchema = (object[,])pvarDataSet;
			m_iCount = (int)pdwRowCount;
		}
	}

	[SubsetCallableExcludeMember(SubsetCallableExcludeMemberType.ArrayOfSPTypesParameter)]
	public void CopyTo(SPRelatedField[] array, int index)
	{
		if (array == null)
		{
			throw new ArgumentNullException("array");
		}
		if (index < 0)
		{
			throw new ArgumentOutOfRangeException("index");
		}
		if (array.Rank != 1 || index >= array.Length || Count + index > array.Length)
		{
			throw new ArgumentOutOfRangeException("index");
		}
		int num = 0;
		int num2 = index;
		while (num < Count)
		{
			array.SetValue(this[num++], num2++);
		}
	}

	[ClientCallableMethod(ReturnObjectIdentity = true, ClientLibraryTargets = ClientLibraryTargets.RESTful, OperationType = OperationType.Read)]
	internal SPRelatedField GetByFieldId(Guid fieldId)
	{
		for (int i = 0; i < Count; i++)
		{
			SPRelatedField sPRelatedField = this[i];
			if (sPRelatedField.FieldId == fieldId)
			{
				return sPRelatedField;
			}
		}
		return null;
	}
}
