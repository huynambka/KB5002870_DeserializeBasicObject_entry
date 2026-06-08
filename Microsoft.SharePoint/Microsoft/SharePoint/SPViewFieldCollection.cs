using System;
using System.Collections.Specialized;
using System.Security.Permissions;
using System.Xml;
using Microsoft.SharePoint.Client;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint
{
	// Token: 0x020016FC RID: 5884
	[ClientCallableType(Name = "ViewFieldCollection", CollectionChildItemType = typeof(string), ServerTypeId = "{AF975F76-8A94-4e6d-8325-BD1E20B7C301}", SampleUrl = "{apiroot}/web/lists({listid})/Views({viewid})/ViewFields")]
	[SubsetCallableType]
	[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	public class SPViewFieldCollection : SPBaseCollection
	{
		// Token: 0x0600F060 RID: 61536 RVA: 0x005E24D5 File Offset: 0x005E06D5
		internal SPViewFieldCollection(SPView view, XmlNode node)
		{
			this.m_View = view;
			this.InitViewFields(node);
		}

		// Token: 0x0600F061 RID: 61537 RVA: 0x005E24EB File Offset: 0x005E06EB
		internal SPViewFieldCollection(SPView view, string innerXml)
		{
			this.m_View = view;
			this.m_strInnerXml = innerXml;
		}

		// Token: 0x0600F062 RID: 61538 RVA: 0x005E2501 File Offset: 0x005E0701
		internal SPViewFieldCollection(SPViewStyle viewStyle, XmlNode node)
		{
			this.m_ViewStyle = viewStyle;
			this.InitViewFields(node);
		}

		// Token: 0x170049AF RID: 18863
		// (get) Token: 0x0600F063 RID: 61539 RVA: 0x005E2517 File Offset: 0x005E0717
		public SPView View
		{
			get
			{
				return this.m_View;
			}
		}

		// Token: 0x170049B0 RID: 18864
		// (get) Token: 0x0600F064 RID: 61540 RVA: 0x005E251F File Offset: 0x005E071F
		public override int Count
		{
			[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
			get
			{
				this.EnsureViewFields();
				return this.m_iCount;
			}
		}

		// Token: 0x170049B1 RID: 18865
		// (get) Token: 0x0600F065 RID: 61541 RVA: 0x005E252D File Offset: 0x005E072D
		internal override bool IsDirty
		{
			get
			{
				return false;
			}
		}

		// Token: 0x0600F066 RID: 61542 RVA: 0x005E2530 File Offset: 0x005E0730
		internal override object ItemAtIndex(int iIndex)
		{
			return this[iIndex];
		}

		// Token: 0x0600F067 RID: 61543 RVA: 0x005E2539 File Offset: 0x005E0739
		internal override void Undirty()
		{
		}

		// Token: 0x170049B2 RID: 18866
		// (get) Token: 0x0600F068 RID: 61544 RVA: 0x005E253B File Offset: 0x005E073B
		[ClientCallableConstraint(FixedId = "validCAMLString", Type = ClientCallableConstraintType.Custom, Value = "It MUST conform to ViewFields as defined in [MS-WSSCAML].")]
		[ClientCallableConstraint(Type = ClientCallableConstraintType.NotNull)]
		[ClientCallable]
		public string SchemaXml
		{
			get
			{
				if (this.m_node != null)
				{
					return this.m_node.InnerXml;
				}
				return this.m_strInnerXml;
			}
		}

		// Token: 0x0600F069 RID: 61545 RVA: 0x005E2558 File Offset: 0x005E0758
		[ClientCallableExceptionConstraint(FixedId = "fieldNameDoesNotExist", Condition = "The field does not exist in the collection of view fields.", ErrorType = typeof(SPException), ErrorCode = -2146232832)]
		[ClientCallableMethod(ClientLibraryTargets = ClientLibraryTargets.NonRESTful)]
		public void MoveFieldTo([ClientCallableConstraint(Type = ClientCallableConstraintType.NotNull)] string field, [ClientCallableConstraint(Type = ClientCallableConstraintType.MinValue, Value = 0)] int index)
		{
			if (index < 0)
			{
				index = 0;
			}
			if (field == null)
			{
				throw new ArgumentNullException("field");
			}
			XmlNode xmlNode = this.XmlNode;
			int i;
			for (i = 0; i < this.Count; i++)
			{
				XmlNode xmlNode2 = xmlNode.ChildNodes.Item(i);
				string namedStringItem = SPGlobal.GetNamedStringItem(xmlNode2, "Name");
				if (namedStringItem == field)
				{
					break;
				}
			}
			if (i >= this.Count)
			{
				throw new SPException(SPResource.GetString("NonExistantField", new object[0]));
			}
			if (i == index)
			{
				return;
			}
			if (index == 0)
			{
				xmlNode.InsertBefore(xmlNode.ChildNodes[i], xmlNode.ChildNodes[0]);
				return;
			}
			xmlNode.InsertAfter(xmlNode.ChildNodes[i], xmlNode.ChildNodes[index - 1]);
		}

		// Token: 0x0600F06A RID: 61546 RVA: 0x005E261E File Offset: 0x005E081E
		[ClientCallableMethod(Name = "MoveViewFieldTo", ClientLibraryTargets = ClientLibraryTargets.RESTful)]
		[SubsetCallableExcludeMember(SubsetCallableExcludeMemberType.PerSpec)]
		public void MoveFieldTo_Client([ClientCallableConstraint(Type = ClientCallableConstraintType.NotNull)] string field, [ClientCallableConstraint(Type = ClientCallableConstraintType.MinValue, Value = 0)] int index)
		{
			this.MoveFieldTo(field, index);
			this.View.Update();
		}

		// Token: 0x170049B3 RID: 18867
		// (get) Token: 0x0600F06B RID: 61547 RVA: 0x005E2633 File Offset: 0x005E0833
		internal string SchemaOuterXml
		{
			get
			{
				this.EnsureViewFields();
				return this.m_node.OuterXml;
			}
		}

		// Token: 0x170049B4 RID: 18868
		// (get) Token: 0x0600F06C RID: 61548 RVA: 0x005E2646 File Offset: 0x005E0846
		internal XmlNode XmlNode
		{
			get
			{
				this.EnsureViewFields();
				return this.m_node;
			}
		}

		// Token: 0x0600F06D RID: 61549 RVA: 0x005E2654 File Offset: 0x005E0854
		private void EnsureViewFields()
		{
			if (this.m_node != null)
			{
				this.m_iCount = this.m_node.ChildNodes.Count;
				return;
			}
			this.m_View.EnsureFullBlownXmlDocument();
			this.InitViewFields(this.m_View.Node);
		}

		// Token: 0x0600F06E RID: 61550 RVA: 0x005E2694 File Offset: 0x005E0894
		private void InitViewFields(XmlNode node)
		{
			XmlNodeList childNodes = node.ChildNodes;
			for (int i = 0; i < childNodes.Count; i++)
			{
				if (childNodes.Item(i).Name == "ViewFields")
				{
					this.m_node = childNodes.Item(i);
					break;
				}
			}
			if (this.m_node == null)
			{
				XmlDocument xmlDocument;
				if (this.m_ViewStyle != null)
				{
					xmlDocument = node.OwnerDocument;
				}
				else
				{
					xmlDocument = this.m_View.Node.OwnerDocument;
				}
				this.m_node = xmlDocument.CreateElement("ViewFields");
				node.AppendChild(this.m_node);
				this.m_iCount = 0;
				return;
			}
			this.m_iCount = this.m_node.ChildNodes.Count;
		}

		// Token: 0x170049B5 RID: 18869
		public string this[int iIndex]
		{
			get
			{
				if (iIndex < 0 || iIndex >= this.Count)
				{
					throw new ArgumentOutOfRangeException();
				}
				XmlNode xmlNode = this.m_node.ChildNodes.Item(iIndex);
				return SPGlobal.GetNamedStringItem(xmlNode, "Name");
			}
		}

		// Token: 0x0600F070 RID: 61552 RVA: 0x005E2788 File Offset: 0x005E0988
		public bool Explicit(int iIndex)
		{
			if (iIndex < 0 || iIndex >= this.Count)
			{
				throw new ArgumentOutOfRangeException();
			}
			XmlNode xmlNode = this.m_node.ChildNodes.Item(iIndex);
			string namedStringItem = SPGlobal.GetNamedStringItem(xmlNode, "Explicit");
			return "TRUE" == namedStringItem;
		}

		// Token: 0x0600F071 RID: 61553 RVA: 0x005E27D4 File Offset: 0x005E09D4
		public StringCollection ToStringCollection()
		{
			StringCollection stringCollection = new StringCollection();
			int count = this.Count;
			for (int i = 0; i < count; i++)
			{
				stringCollection.Add(this[i]);
			}
			return stringCollection;
		}

		// Token: 0x0600F072 RID: 61554 RVA: 0x005E280C File Offset: 0x005E0A0C
		public bool Exists(string Name)
		{
			for (int i = 0; i < this.Count; i++)
			{
				XmlNode xmlNode = this.m_node.ChildNodes.Item(i);
				string namedStringItem = SPGlobal.GetNamedStringItem(xmlNode, "Name");
				if (namedStringItem == Name)
				{
					return true;
				}
			}
			return false;
		}

		// Token: 0x0600F073 RID: 61555 RVA: 0x005E2854 File Offset: 0x005E0A54
		public bool Explicit(string Name)
		{
			for (int i = 0; i < this.Count; i++)
			{
				XmlNode xmlNode = this.m_node.ChildNodes.Item(i);
				string namedStringItem = SPGlobal.GetNamedStringItem(xmlNode, "Name");
				if (namedStringItem == Name)
				{
					string namedStringItem2 = SPGlobal.GetNamedStringItem(xmlNode, "Explicit");
					return "TRUE" == namedStringItem2;
				}
			}
			return false;
		}

		// Token: 0x0600F074 RID: 61556 RVA: 0x005E28B2 File Offset: 0x005E0AB2
		[ClientCallableMethod(ClientLibraryTargets = ClientLibraryTargets.NonRESTful, ClientMethodEndCodeSnippet = "OnAdd({0});")]
		public void Add([ClientCallableConstraint(Type = ClientCallableConstraintType.NotNull)] string strField)
		{
			this.Add(strField, false);
		}

		// Token: 0x0600F075 RID: 61557 RVA: 0x005E28BC File Offset: 0x005E0ABC
		[ClientCallableMethod(Name = "AddViewField", ClientLibraryTargets = ClientLibraryTargets.RESTful, ClientMethodEndCodeSnippet = "OnAdd({0});")]
		internal void Add_Client([ClientCallableConstraint(Type = ClientCallableConstraintType.NotNull)] string strField)
		{
			this.Add(strField, false);
			this.View.Update();
		}

		// Token: 0x0600F076 RID: 61558 RVA: 0x005E28D4 File Offset: 0x005E0AD4
		internal void Add(string strField, bool fPrepend)
		{
			this.EnsureViewFields();
			XmlNode xmlNode;
			if (this.m_View != null && this.m_View.IsProjectedField(strField))
			{
				xmlNode = SPGlobal.CreateNodeAndSetAttrib(this.m_View.Node.OwnerDocument, "FieldRef", "Name", strField);
			}
			else
			{
				SPField field = this.m_View.Views.List.Fields.GetField(strField);
				xmlNode = SPGlobal.CreateNodeAndSetAttrib(this.m_View.Node.OwnerDocument, "FieldRef", "Name", field.InternalName);
			}
			if (fPrepend)
			{
				this.m_node.PrependChild(xmlNode);
				return;
			}
			this.m_node.AppendChild(xmlNode);
		}

		// Token: 0x0600F077 RID: 61559 RVA: 0x005E2982 File Offset: 0x005E0B82
		public void Add(SPField field)
		{
			this.Add(field.InternalName);
		}

		// Token: 0x0600F078 RID: 61560 RVA: 0x005E2990 File Offset: 0x005E0B90
		[ClientCallableMethod(ClientLibraryTargets = ClientLibraryTargets.NonRESTful, Name = "Remove", ClientMethodEndCodeSnippet = "OnRemove({0});")]
		public void Delete([ClientCallableConstraint(Type = ClientCallableConstraintType.NotNull)] string strField)
		{
			this.EnsureViewFields();
			bool flag = false;
			XmlNodeList childNodes = this.m_node.ChildNodes;
			for (int i = 0; i < childNodes.Count; i++)
			{
				XmlNode xmlNode = childNodes.Item(i);
				if (strField == SPGlobal.GetNamedStringItem(xmlNode, "Name"))
				{
					this.m_node.RemoveChild(xmlNode);
					flag = true;
					break;
				}
			}
			if (!flag)
			{
				throw new SPException(SPResource.GetString("NonExistantField", new object[0]));
			}
		}

		// Token: 0x0600F079 RID: 61561 RVA: 0x005E2A07 File Offset: 0x005E0C07
		[ClientCallableExceptionConstraint(FixedId = "fieldDoesNotExist", Condition = "The field does not exist in the collection of view fields.", ErrorType = typeof(SPException), ErrorCode = -2146232832)]
		[ClientCallableMethod(Name = "RemoveViewField", ClientLibraryTargets = ClientLibraryTargets.RESTful, ClientMethodEndCodeSnippet = "OnRemove({0});")]
		internal void RemoveViewField([ClientCallableConstraint(Type = ClientCallableConstraintType.NotNull)] string strField)
		{
			this.Delete(strField);
			this.View.Update();
		}

		// Token: 0x0600F07A RID: 61562 RVA: 0x005E2A1B File Offset: 0x005E0C1B
		public void Delete(SPField field)
		{
			this.Delete(field.InternalName);
		}

		// Token: 0x0600F07B RID: 61563 RVA: 0x005E2A29 File Offset: 0x005E0C29
		[ClientCallableMethod(ClientLibraryTargets = ClientLibraryTargets.NonRESTful, Name = "RemoveAll", ClientMethodEndCodeSnippet = "OnRemoveAll();")]
		public void DeleteAll()
		{
			this.EnsureViewFields();
			this.m_node.RemoveAll();
		}

		// Token: 0x0600F07C RID: 61564 RVA: 0x005E2A3C File Offset: 0x005E0C3C
		[ClientCallableMethod(Name = "RemoveAllViewFields", ClientLibraryTargets = ClientLibraryTargets.RESTful)]
		internal void DeleteAll_Client()
		{
			this.DeleteAll();
			this.View.Update();
		}

		// Token: 0x04009616 RID: 38422
		private SPView m_View;

		// Token: 0x04009617 RID: 38423
		private SPViewStyle m_ViewStyle;

		// Token: 0x04009618 RID: 38424
		private XmlNode m_node;

		// Token: 0x04009619 RID: 38425
		private int m_iCount;

		// Token: 0x0400961A RID: 38426
		private string m_strInnerXml;
	}
}
