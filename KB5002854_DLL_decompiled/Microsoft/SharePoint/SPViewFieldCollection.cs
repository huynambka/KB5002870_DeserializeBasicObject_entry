using System;
using System.Collections.Specialized;
using System.Security.Permissions;
using System.Xml;
using Microsoft.SharePoint.Client;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint;

[ClientCallableType(Name = "ViewFieldCollection", CollectionChildItemType = typeof(string), ServerTypeId = "{AF975F76-8A94-4e6d-8325-BD1E20B7C301}", SampleUrl = "{apiroot}/web/lists({listid})/Views({viewid})/ViewFields")]
[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
[SubsetCallableType]
public class SPViewFieldCollection : SPBaseCollection
{
	private SPView m_View;

	private SPViewStyle m_ViewStyle;

	private XmlNode m_node;

	private int m_iCount;

	private string m_strInnerXml;

	public SPView View => m_View;

	public override int Count
	{
		[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
		get
		{
			EnsureViewFields();
			return m_iCount;
		}
	}

	internal override bool IsDirty => false;

	[ClientCallableConstraint(FixedId = "validCAMLString", Type = ClientCallableConstraintType.Custom, Value = "It MUST conform to ViewFields as defined in [MS-WSSCAML].")]
	[ClientCallableConstraint(Type = ClientCallableConstraintType.NotNull)]
	[ClientCallable]
	public string SchemaXml
	{
		get
		{
			if (m_node != null)
			{
				return m_node.InnerXml;
			}
			return m_strInnerXml;
		}
	}

	internal string SchemaOuterXml
	{
		get
		{
			EnsureViewFields();
			return m_node.OuterXml;
		}
	}

	internal XmlNode XmlNode
	{
		get
		{
			EnsureViewFields();
			return m_node;
		}
	}

	public string this[int iIndex]
	{
		get
		{
			if (iIndex < 0 || iIndex >= Count)
			{
				throw new ArgumentOutOfRangeException();
			}
			XmlNode node = m_node.ChildNodes.Item(iIndex);
			return SPGlobal.GetNamedStringItem(node, "Name");
		}
	}

	internal SPViewFieldCollection(SPView view, XmlNode node)
	{
		m_View = view;
		InitViewFields(node);
	}

	internal SPViewFieldCollection(SPView view, string innerXml)
	{
		m_View = view;
		m_strInnerXml = innerXml;
	}

	internal SPViewFieldCollection(SPViewStyle viewStyle, XmlNode node)
	{
		m_ViewStyle = viewStyle;
		InitViewFields(node);
	}

	internal override object ItemAtIndex(int iIndex)
	{
		return this[iIndex];
	}

	internal override void Undirty()
	{
	}

	[ClientCallableExceptionConstraint(FixedId = "fieldNameDoesNotExist", Condition = "The field does not exist in the collection of view fields.", ErrorType = typeof(SPException), ErrorCode = -2146232832)]
	[ClientCallableMethod(ClientLibraryTargets = ClientLibraryTargets.NonRESTful)]
	public void MoveFieldTo([ClientCallableConstraint(Type = ClientCallableConstraintType.NotNull)] string field, [ClientCallableConstraint(Type = ClientCallableConstraintType.MinValue, Value = 0)] int index)
	{
		int num = 0;
		if (index < 0)
		{
			index = 0;
		}
		if (field == null)
		{
			throw new ArgumentNullException("field");
		}
		XmlNode xmlNode = XmlNode;
		for (num = 0; num < Count; num++)
		{
			XmlNode node = xmlNode.ChildNodes.Item(num);
			string namedStringItem = SPGlobal.GetNamedStringItem(node, "Name");
			if (namedStringItem == field)
			{
				break;
			}
		}
		if (num >= Count)
		{
			throw new SPException(SPResource.GetString("NonExistantField"));
		}
		if (num != index)
		{
			if (index == 0)
			{
				xmlNode.InsertBefore(xmlNode.ChildNodes[num], xmlNode.ChildNodes[0]);
			}
			else
			{
				xmlNode.InsertAfter(xmlNode.ChildNodes[num], xmlNode.ChildNodes[index - 1]);
			}
		}
	}

	[ClientCallableMethod(Name = "MoveViewFieldTo", ClientLibraryTargets = ClientLibraryTargets.RESTful)]
	[SubsetCallableExcludeMember(SubsetCallableExcludeMemberType.PerSpec)]
	public void MoveFieldTo_Client([ClientCallableConstraint(Type = ClientCallableConstraintType.NotNull)] string field, [ClientCallableConstraint(Type = ClientCallableConstraintType.MinValue, Value = 0)] int index)
	{
		MoveFieldTo(field, index);
		View.Update();
	}

	private void EnsureViewFields()
	{
		if (m_node != null)
		{
			m_iCount = m_node.ChildNodes.Count;
			return;
		}
		m_View.EnsureFullBlownXmlDocument();
		InitViewFields(m_View.Node);
	}

	private void InitViewFields(XmlNode node)
	{
		XmlNodeList childNodes = node.ChildNodes;
		for (int i = 0; i < childNodes.Count; i++)
		{
			if (childNodes.Item(i).Name == "ViewFields")
			{
				m_node = childNodes.Item(i);
				break;
			}
		}
		if (m_node == null)
		{
			XmlDocument xmlDocument = ((m_ViewStyle == null) ? m_View.Node.OwnerDocument : node.OwnerDocument);
			m_node = xmlDocument.CreateElement("ViewFields");
			node.AppendChild(m_node);
			m_iCount = 0;
		}
		else
		{
			m_iCount = m_node.ChildNodes.Count;
		}
	}

	public bool Explicit(int iIndex)
	{
		if (iIndex < 0 || iIndex >= Count)
		{
			throw new ArgumentOutOfRangeException();
		}
		XmlNode node = m_node.ChildNodes.Item(iIndex);
		string namedStringItem = SPGlobal.GetNamedStringItem(node, "Explicit");
		return "TRUE" == namedStringItem;
	}

	public StringCollection ToStringCollection()
	{
		StringCollection stringCollection = new StringCollection();
		int count = Count;
		for (int i = 0; i < count; i++)
		{
			stringCollection.Add(this[i]);
		}
		return stringCollection;
	}

	public bool Exists(string Name)
	{
		for (int i = 0; i < Count; i++)
		{
			XmlNode node = m_node.ChildNodes.Item(i);
			string namedStringItem = SPGlobal.GetNamedStringItem(node, "Name");
			if (namedStringItem == Name)
			{
				return true;
			}
		}
		return false;
	}

	public bool Explicit(string Name)
	{
		for (int i = 0; i < Count; i++)
		{
			XmlNode node = m_node.ChildNodes.Item(i);
			string namedStringItem = SPGlobal.GetNamedStringItem(node, "Name");
			if (namedStringItem == Name)
			{
				string namedStringItem2 = SPGlobal.GetNamedStringItem(node, "Explicit");
				return "TRUE" == namedStringItem2;
			}
		}
		return false;
	}

	[ClientCallableMethod(ClientLibraryTargets = ClientLibraryTargets.NonRESTful, ClientMethodEndCodeSnippet = "OnAdd({0});")]
	public void Add([ClientCallableConstraint(Type = ClientCallableConstraintType.NotNull)] string strField)
	{
		Add(strField, fPrepend: false);
	}

	[ClientCallableMethod(Name = "AddViewField", ClientLibraryTargets = ClientLibraryTargets.RESTful, ClientMethodEndCodeSnippet = "OnAdd({0});")]
	internal void Add_Client([ClientCallableConstraint(Type = ClientCallableConstraintType.NotNull)] string strField)
	{
		Add(strField, fPrepend: false);
		View.Update();
	}

	internal void Add(string strField, bool fPrepend)
	{
		EnsureViewFields();
		XmlNode xmlNode = null;
		if (m_View != null && m_View.IsProjectedField(strField))
		{
			xmlNode = SPGlobal.CreateNodeAndSetAttrib(m_View.Node.OwnerDocument, "FieldRef", "Name", strField);
		}
		else
		{
			SPField field = m_View.Views.List.Fields.GetField(strField);
			xmlNode = SPGlobal.CreateNodeAndSetAttrib(m_View.Node.OwnerDocument, "FieldRef", "Name", field.InternalName);
		}
		if (fPrepend)
		{
			m_node.PrependChild(xmlNode);
		}
		else
		{
			m_node.AppendChild(xmlNode);
		}
	}

	public void Add(SPField field)
	{
		Add(field.InternalName);
	}

	[ClientCallableMethod(ClientLibraryTargets = ClientLibraryTargets.NonRESTful, Name = "Remove", ClientMethodEndCodeSnippet = "OnRemove({0});")]
	public void Delete([ClientCallableConstraint(Type = ClientCallableConstraintType.NotNull)] string strField)
	{
		EnsureViewFields();
		bool flag = false;
		XmlNodeList childNodes = m_node.ChildNodes;
		for (int i = 0; i < childNodes.Count; i++)
		{
			XmlNode xmlNode = childNodes.Item(i);
			if (strField == SPGlobal.GetNamedStringItem(xmlNode, "Name"))
			{
				m_node.RemoveChild(xmlNode);
				flag = true;
				break;
			}
		}
		if (!flag)
		{
			throw new SPException(SPResource.GetString("NonExistantField"));
		}
	}

	[ClientCallableExceptionConstraint(FixedId = "fieldDoesNotExist", Condition = "The field does not exist in the collection of view fields.", ErrorType = typeof(SPException), ErrorCode = -2146232832)]
	[ClientCallableMethod(Name = "RemoveViewField", ClientLibraryTargets = ClientLibraryTargets.RESTful, ClientMethodEndCodeSnippet = "OnRemove({0});")]
	internal void RemoveViewField([ClientCallableConstraint(Type = ClientCallableConstraintType.NotNull)] string strField)
	{
		Delete(strField);
		View.Update();
	}

	public void Delete(SPField field)
	{
		Delete(field.InternalName);
	}

	[ClientCallableMethod(ClientLibraryTargets = ClientLibraryTargets.NonRESTful, Name = "RemoveAll", ClientMethodEndCodeSnippet = "OnRemoveAll();")]
	public void DeleteAll()
	{
		EnsureViewFields();
		m_node.RemoveAll();
	}

	[ClientCallableMethod(Name = "RemoveAllViewFields", ClientLibraryTargets = ClientLibraryTargets.RESTful)]
	internal void DeleteAll_Client()
	{
		DeleteAll();
		View.Update();
	}
}
