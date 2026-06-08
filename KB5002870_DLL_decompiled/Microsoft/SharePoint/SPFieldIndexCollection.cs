using System;
using System.Collections;
using System.Collections.Generic;
using System.Globalization;
using System.Security.Permissions;
using System.Text;
using System.Xml;
using Microsoft.SharePoint.Client;
using Microsoft.SharePoint.Internal;
using Microsoft.SharePoint.Library;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint;

[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
[SubsetCallableType]
public sealed class SPFieldIndexCollection : SPBaseCollection
{
	private const int c_cfldMaximum = 20;

	private const string c_strTagIndexStart = "<Index ID=\"";

	private const string c_strTagIndexEnd = "</Index>";

	private SPList m_list;

	private ArrayList m_arrCmpFldIx;

	private bool m_bDirty = true;

	public override int Count
	{
		[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
		get
		{
			EnsureIndexesSafeArray();
			return m_arrCmpFldIx.Count;
		}
	}

	public SPFieldIndex this[int index]
	{
		get
		{
			EnsureIndexesSafeArray();
			if (index < 0)
			{
				throw new ArgumentOutOfRangeException();
			}
			if (index >= m_arrCmpFldIx.Count)
			{
				throw new ArgumentException();
			}
			return (SPFieldIndex)m_arrCmpFldIx[index];
		}
	}

	public SPFieldIndex this[Guid uniqueId] => GetFieldIndexById(uniqueId, bThrowException: true);

	public static int Capacity => 20;

	private SPRequest Request => m_list.Lists.Web.Request;

	internal override bool IsDirty => m_bDirty;

	internal SPFieldIndexCollection(SPList list)
	{
		m_list = list;
	}

	private Guid Add(ArrayList fields)
	{
		if (fields == null)
		{
			throw new ArgumentNullException("fields");
		}
		if (Count >= Capacity)
		{
			throw new ArgumentOutOfRangeException();
		}
		if (fields.Count == 1)
		{
			Guid guid = IndexOneField(fields[0], bIndexed: true);
			if (guid == Guid.Empty)
			{
				throw new ArgumentException();
			}
			MakeDirty();
			return guid;
		}
		if (fields.Count != 2)
		{
			throw new ArgumentException();
		}
		Guid result = Guid.NewGuid();
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.Append("<Index ID=\"");
		stringBuilder.Append(result.ToString("B").ToUpper(CultureInfo.InvariantCulture));
		stringBuilder.Append("\">");
		for (int i = 0; i < fields.Count; i++)
		{
			object fldRef = fields[i];
			SPField fieldObject = GetFieldObject(fldRef);
			if (fieldObject == null)
			{
				throw new ArgumentException();
			}
			SPFieldType sPFieldType = fieldObject.Type;
			if (sPFieldType == SPFieldType.Invalid)
			{
				SPFieldTypeDefinition fieldTypeDefinition = fieldObject.FieldTypeDefinition;
				try
				{
					sPFieldType = (SPFieldType)Enum.Parse(typeof(SPFieldType), fieldTypeDefinition.BaseRenderingTypeName);
				}
				catch (ArgumentException)
				{
				}
			}
			switch (sPFieldType)
			{
			case SPFieldType.Lookup:
			{
				SPFieldLookup sPFieldLookup = (SPFieldLookup)fieldObject;
				if (sPFieldLookup != null && (sPFieldLookup.AllowMultipleValues || sPFieldLookup.CountRelated))
				{
					throw new ArgumentException();
				}
				break;
			}
			case SPFieldType.DateTime:
				if (i == 0)
				{
					throw new ArgumentException();
				}
				break;
			default:
				throw new ArgumentException();
			case SPFieldType.Integer:
			case SPFieldType.Boolean:
			case SPFieldType.Number:
			case SPFieldType.Currency:
			case SPFieldType.User:
			case SPFieldType.ContentTypeId:
				break;
			}
			stringBuilder.Append("<FieldRef ID=\"");
			stringBuilder.Append(fieldObject.Id.ToString("B").ToUpper(CultureInfo.InvariantCulture));
			stringBuilder.Append("\" />");
		}
		stringBuilder.Append("</Index>");
		string bstrIndexDefinition = stringBuilder.ToString();
		Request.AddOrDeleteCompoundFieldIndex(m_list.Lists.Web.Url, m_list.InternalName, bstrIndexDefinition, null);
		MakeDirty();
		m_list.DirtyProps();
		return result;
	}

	public Guid Add(SPField field)
	{
		return Add(field, autoIndexed: false);
	}

	internal Guid Add(SPField field, bool autoIndexed)
	{
		if (field == null)
		{
			throw new ArgumentNullException("field");
		}
		if (Count >= Capacity)
		{
			throw new ArgumentOutOfRangeException();
		}
		Guid guid = IndexOneField(field, bIndexed: true, autoIndexed);
		if (guid == Guid.Empty)
		{
			throw new ArgumentException();
		}
		return guid;
	}

	internal Guid Add(SPField field, TimeSpan? duration)
	{
		if (field == null)
		{
			throw new ArgumentNullException("field");
		}
		if (Count >= Capacity)
		{
			throw new ArgumentOutOfRangeException();
		}
		DateTime? obj;
		if (duration.HasValue)
		{
			DateTime utcNow = DateTime.UtcNow;
			TimeSpan? timeSpan = duration;
			obj = utcNow + timeSpan;
		}
		else
		{
			obj = null;
		}
		DateTime? expiration = obj;
		Guid guid = IndexOneField(field, bIndexed: true, bAutoIndexed: true, expiration);
		if (guid == Guid.Empty)
		{
			throw new ArgumentException();
		}
		return guid;
	}

	public Guid Add(SPField primaryField, SPField secondaryField)
	{
		if (primaryField == null)
		{
			throw new ArgumentNullException("primaryField");
		}
		if (secondaryField == null)
		{
			throw new ArgumentNullException("secondaryField");
		}
		if (primaryField.Id.Equals(secondaryField.Id))
		{
			throw new ArgumentException();
		}
		if (Count >= Capacity)
		{
			throw new ArgumentOutOfRangeException();
		}
		ArrayList arrayList = new ArrayList(2);
		arrayList.Add(primaryField);
		arrayList.Add(secondaryField);
		return Add(arrayList);
	}

	internal static bool AddAsXml(SPWeb web, SPList list, string strDeploymentXml)
	{
		bool result = true;
		string internalName = list.InternalName;
		Dictionary<Guid, string> dictionary = new Dictionary<Guid, string>();
		try
		{
			using (XmlTextReader xmlTextReader = new XmlTextReader(strDeploymentXml, XmlNodeType.Element, null))
			{
				xmlTextReader.DtdProcessing = DtdProcessing.Prohibit;
				if (!xmlTextReader.Read())
				{
					return false;
				}
				xmlTextReader.ReadStartElement("FieldIndexes");
				while (!xmlTextReader.EOF)
				{
					if (xmlTextReader.NodeType == XmlNodeType.EndElement)
					{
						if (xmlTextReader.Name != "FieldIndexes")
						{
							return false;
						}
						break;
					}
					if (xmlTextReader.NodeType != XmlNodeType.Element)
					{
						return false;
					}
					if (xmlTextReader.Name != "Index")
					{
						return false;
					}
					string attribute = xmlTextReader.GetAttribute("ID");
					string value = xmlTextReader.ReadOuterXml();
					if (string.IsNullOrEmpty(value))
					{
						return false;
					}
					if (string.IsNullOrEmpty(attribute))
					{
						result = false;
						continue;
					}
					try
					{
						Guid key = new Guid(attribute);
						dictionary[key] = value;
					}
					catch (FormatException)
					{
						result = false;
					}
				}
			}
			Dictionary<Guid, bool> dictionary2 = new Dictionary<Guid, bool>();
			foreach (SPFieldIndex fieldIndex in list.FieldIndexes)
			{
				if (fieldIndex.FieldCount >= 2)
				{
					if (dictionary.ContainsKey(fieldIndex.Id))
					{
						dictionary.Remove(fieldIndex.Id);
					}
					else
					{
						dictionary2[fieldIndex.Id] = true;
					}
				}
			}
			foreach (Guid key2 in dictionary2.Keys)
			{
				list.FieldIndexes.GetFieldIndexById(key2, bThrowException: false)?.Delete();
			}
			foreach (string value2 in dictionary.Values)
			{
				web.Request.AddOrDeleteCompoundFieldIndex(web.Url, internalName, value2, null);
			}
			return result;
		}
		catch (XmlException)
		{
			return false;
		}
	}

	private Guid IndexOneField(object field, bool bIndexed)
	{
		return IndexOneField(field, bIndexed, bAutoIndexed: false, null);
	}

	private Guid IndexOneField(object field, bool bIndexed, bool bAutoIndexed)
	{
		return IndexOneField(field, bIndexed, bAutoIndexed, null);
	}

	private Guid IndexOneField(object field, bool bIndexed, bool bAutoIndexed, DateTime? expiration)
	{
		SPField fieldObject = GetFieldObject(field);
		if (fieldObject == null)
		{
			return Guid.Empty;
		}
		fieldObject.SetFieldIndexedValues(bIndexed, bAutoIndexed, expiration);
		fieldObject.Update();
		return fieldObject.Id;
	}

	internal SPFieldIndex GetFieldIndexById(Guid uniqueId, bool bThrowException)
	{
		EnsureIndexesSafeArray();
		for (int i = 0; i < m_arrCmpFldIx.Count; i++)
		{
			SPFieldIndex sPFieldIndex = (SPFieldIndex)m_arrCmpFldIx[i];
			if (sPFieldIndex.Id == uniqueId)
			{
				return sPFieldIndex;
			}
		}
		if (bThrowException)
		{
			throw new ArgumentException();
		}
		return null;
	}

	public void Delete(Guid uniqueId)
	{
		SPFieldIndex sPFieldIndex = this[uniqueId];
		if (sPFieldIndex.FieldCount == 1)
		{
			Guid guid = IndexOneField(sPFieldIndex.GetField(0), bIndexed: false);
			if (guid == Guid.Empty)
			{
				throw new ArgumentException();
			}
		}
		else
		{
			Request.AddOrDeleteCompoundFieldIndex(m_list.Lists.Web.Url, m_list.InternalName, null, sPFieldIndex.Id.ToString("B").ToUpper(CultureInfo.InvariantCulture));
		}
		MakeDirty();
	}

	private SPField GetFieldObject(object fldRef)
	{
		Guid id;
		if (fldRef is Guid)
		{
			id = (Guid)fldRef;
		}
		else if (fldRef is string)
		{
			id = new Guid((string)fldRef);
		}
		else if (fldRef is byte[])
		{
			id = new Guid((byte[])fldRef);
		}
		else
		{
			if (!(fldRef is SPField))
			{
				return null;
			}
			id = ((SPField)fldRef).Id;
		}
		return m_list.Fields[id];
	}

	private void EnsureIndexesSafeArray()
	{
		if (IsDirty)
		{
			Undirty();
		}
	}

	internal override object ItemAtIndex(int iIndex)
	{
		return this[iIndex];
	}

	internal override void Undirty()
	{
		SP1DSafeArrayWriter sP1DSafeArrayWriter = new SP1DSafeArrayWriter();
		Request.GetFieldIndexesSafeArray(m_list.Lists.Web.Url, m_list.InternalName, (ISP1DSafeArrayWriter)(object)sP1DSafeArrayWriter);
		object[] dataArray = sP1DSafeArrayWriter.DataArray;
		m_arrCmpFldIx = new ArrayList();
		int num = 0;
		while (num < sP1DSafeArrayWriter.ElementCount)
		{
			Guid guid = (Guid)dataArray[num++];
			bool bComplete = true;
			ArrayList arrayList = null;
			Guid empty = Guid.Empty;
			while (num < sP1DSafeArrayWriter.ElementCount)
			{
				empty = (Guid)dataArray[num++];
				if (empty == Guid.Empty)
				{
					break;
				}
				if (arrayList == null)
				{
					arrayList = new ArrayList();
				}
				arrayList.Add(empty);
			}
			if (!SPKillSwitch.IsActivated(SPField.s_guidGradualIndex, "11/1/2017", "SNAP_GradualIndex") && arrayList == null)
			{
				SPField fieldById = m_list.Fields.GetFieldById(guid, bThrowException: false);
				if (fieldById != null)
				{
					bComplete = fieldById.IndexStatus == SPFieldIndexStatus.Indexed;
				}
			}
			SPFieldIndex value = new SPFieldIndex(this, guid, arrayList, bComplete);
			m_arrCmpFldIx.Add(value);
		}
		m_bDirty = false;
	}

	private void MakeDirty()
	{
		m_arrCmpFldIx = null;
		m_bDirty = true;
	}

	[SubsetCallableExcludeMember(SubsetCallableExcludeMemberType.ArrayOfSPTypesParameter)]
	public void CopyTo(SPFieldIndex[] array, int index)
	{
		if (array == null)
		{
			throw new ArgumentNullException();
		}
		if (index < 0)
		{
			throw new ArgumentOutOfRangeException();
		}
		if (array.Rank != 1 || index >= array.Length || Count + index > array.Length)
		{
			throw new ArgumentException();
		}
		int num = 0;
		int num2 = index;
		while (num < Count)
		{
			array.SetValue(this[num++], num2++);
		}
	}
}
