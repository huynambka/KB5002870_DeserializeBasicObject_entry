using System;
using System.Collections;
using System.Security.Permissions;
using Microsoft.SharePoint.Client;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint;

[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
[SubsetCallableType]
public class SPFieldTypeDefinitionCollection : SPBaseCollection
{
	private int m_count;

	private ArrayList m_fieldTypeList = new ArrayList();

	private Hashtable m_fieldTypeHash = new Hashtable();

	public override int Count
	{
		[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
		get
		{
			return m_count;
		}
	}

	internal override bool IsDirty => false;

	public SPFieldTypeDefinition this[int iIndex]
	{
		get
		{
			if (iIndex < 0 || iIndex >= Count)
			{
				throw new ArgumentOutOfRangeException();
			}
			return (SPFieldTypeDefinition)m_fieldTypeList[iIndex];
		}
	}

	public SPFieldTypeDefinition this[string typeName] => (SPFieldTypeDefinition)m_fieldTypeHash[typeName];

	public SPFieldTypeDefinitionCollection(SPWeb web)
		: this(web, internalCall: false)
	{
	}

	internal SPFieldTypeDefinitionCollection(SPWeb web, bool internalCall)
	{
		web.Request.GetFieldTypeInfo(web.Url, internalCall, out var pvarTypeNames, out var pvarTypeDisplayNames, out var pvarTypeShortDescriptions, out var pvarBaseRenderingTypeNames, out var pvarFieldTypeClasses, out var pvarFieldEditorUserControls, out var pvarPropertySchema, out var pvarTypeInfoFlags);
		string[] array = (string[])pvarTypeNames;
		string[] array2 = (string[])pvarTypeDisplayNames;
		string[] array3 = (string[])pvarTypeShortDescriptions;
		string[] array4 = (string[])pvarBaseRenderingTypeNames;
		string[] array5 = (string[])pvarFieldTypeClasses;
		string[] array6 = (string[])pvarFieldEditorUserControls;
		string[] array7 = (string[])pvarPropertySchema;
		int[] array8 = (int[])pvarTypeInfoFlags;
		m_count = array.Length;
		for (int i = 0; i < m_count; i++)
		{
			SPFieldTypeDefinition value = new SPFieldTypeDefinition(array[i], array2[i], array3[i], array4[i], array5[i], array6[i], array7[i], array8[i]);
			m_fieldTypeList.Add(value);
			m_fieldTypeHash[array[i]] = value;
		}
	}

	internal override void Undirty()
	{
	}

	internal override object ItemAtIndex(int iIndex)
	{
		return this[iIndex];
	}
}
