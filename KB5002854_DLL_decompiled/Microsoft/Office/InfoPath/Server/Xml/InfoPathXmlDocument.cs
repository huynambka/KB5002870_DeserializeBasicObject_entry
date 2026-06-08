using System;
using System.Collections;
using System.Collections.Generic;
using System.Globalization;
using System.Reflection;
using System.Security.Permissions;
using System.Xml;
using System.Xml.XPath;
using Microsoft.Office.InfoPath.Server.Controls;
using Microsoft.Office.InfoPath.Server.DocumentLifetime;
using Microsoft.Office.InfoPath.Server.Resources;
using Microsoft.Office.InfoPath.Server.Serialization;
using Microsoft.Office.InfoPath.Server.SolutionLifetime;
using Microsoft.Office.InfoPath.Server.Util;
using Microsoft.Office.InfoPath.Server.Xml.XPath;

namespace Microsoft.Office.InfoPath.Server.Xml;

internal sealed class InfoPathXmlDocument : XmlDocument, IEnumerable
{
	internal sealed class InternalBehaviorPermitted : IDisposable
	{
		private InfoPathXmlDocument _doc;

		private bool _oldPermitInternalBehavior;

		internal InternalBehaviorPermitted(XmlDocument doc, bool permitInternalBehavior)
		{
			_doc = (InfoPathXmlDocument)doc;
			_oldPermitInternalBehavior = _doc._permitInternalBehavior;
			_doc._permitInternalBehavior = permitInternalBehavior;
		}

		void IDisposable.Dispose()
		{
			if (_doc != null)
			{
				InfoPathXmlDocument doc = _doc;
				_doc = null;
				doc._permitInternalBehavior = _oldPermitInternalBehavior;
			}
		}
	}

	internal sealed class ReadOnly : IDisposable
	{
		private InfoPathXmlDocument _doc;

		private bool _oldReadOnly;

		internal ReadOnly(XmlDocument doc, bool readOnly)
		{
			_doc = (InfoPathXmlDocument)doc;
			_oldReadOnly = _doc._readOnly;
			_doc._readOnly = readOnly;
		}

		void IDisposable.Dispose()
		{
			if (_doc != null)
			{
				InfoPathXmlDocument doc = _doc;
				_doc = null;
				doc._readOnly = _oldReadOnly;
			}
		}
	}

	internal sealed class RemoveElementDefaultAnnotations : IDisposable
	{
		private InfoPathXmlDocument _doc;

		private bool _oldCaptureElementDefaultAnnotations;

		private DomEvents.EventsEnabled _disableEvents;

		private bool _didSomething;

		internal bool DidSomething => _didSomething;

		internal RemoveElementDefaultAnnotations(XmlDocument doc)
		{
			_doc = (InfoPathXmlDocument)doc;
			_oldCaptureElementDefaultAnnotations = _doc._captureElementDefaultAnnotations;
			_doc._captureElementDefaultAnnotations = true;
			if (!_oldCaptureElementDefaultAnnotations)
			{
				_disableEvents = new DomEvents.EventsEnabled(_doc._domEvents, enable: false);
			}
		}

		void IDisposable.Dispose()
		{
			_doc._captureElementDefaultAnnotations = _oldCaptureElementDefaultAnnotations;
			if (_doc._captureElementDefaultAnnotations)
			{
				return;
			}
			foreach (XmlText elementDefaultAnnotation in _doc._elementDefaultAnnotations)
			{
				if (elementDefaultAnnotation.ParentNode != null && elementDefaultAnnotation.ParentNode.NodeType == XmlNodeType.Element)
				{
					elementDefaultAnnotation.ParentNode.RemoveChild(elementDefaultAnnotation);
					_didSomething = true;
				}
			}
			_doc._elementDefaultAnnotations.Clear();
			if (_disableEvents != null)
			{
				((IDisposable)_disableEvents).Dispose();
				_disableEvents = null;
			}
		}
	}

	internal sealed class EnableHideSchemaInfo : IDisposable
	{
		private InfoPathXmlDocument _doc;

		private bool _oldHideSchemaInfo;

		internal EnableHideSchemaInfo(XmlDocument doc, bool hideSchemaInfo)
		{
			_doc = (InfoPathXmlDocument)doc;
			_oldHideSchemaInfo = _doc._hideSchemaInfo;
			_doc._hideSchemaInfo = hideSchemaInfo;
		}

		void IDisposable.Dispose()
		{
			_doc._hideSchemaInfo = _oldHideSchemaInfo;
		}
	}

	internal delegate bool NodeAction(int pos, XPathNavigator nav);

	internal enum Root
	{
		Visit,
		Skip
	}

	internal enum UnspecifiedDefaultAttrs
	{
		Visit,
		Skip
	}

	private DomChangeTracking _domChangeTracking;

	private DomEvents _domEvents;

	private bool _permitInternalBehavior;

	private bool _readOnly;

	private Dictionary<XmlNode, InfoPathNodeMetadata> _metadataLookaside;

	private bool _captureElementDefaultAnnotations;

	private List<XmlText> _elementDefaultAnnotations;

	private bool _hideSchemaInfo;

	private Document _document;

	internal DomChangeTracking DomChangeTracking => _domChangeTracking;

	internal DomEvents DomEvents => _domEvents;

	internal bool PermitInternalBehavior => _permitInternalBehavior;

	internal bool HideSchemaInfo => _hideSchemaInfo;

	public override bool IsReadOnly => _readOnly;

	internal bool ReadOnlyStatus
	{
		set
		{
			_readOnly = value;
		}
	}

	internal bool AllowedReturnFakeBase64Data
	{
		get
		{
			if (_document != null)
			{
				return _document.AllowedReturnFakeBase64Data;
			}
			return false;
		}
	}

	internal Document GetParentDocument()
	{
		return _document;
	}

	internal void SetParentDocument(Document document)
	{
		_document = document;
	}

	public InfoPathXmlDocument()
		: this(new InfoPathXmlImplementation())
	{
	}

	public InfoPathXmlDocument(XmlNameTable nt)
		: this(new InfoPathXmlImplementation(nt))
	{
	}

	internal InfoPathXmlDocument(InfoPathXmlImplementation imp)
		: base(imp)
	{
		_domChangeTracking = new DomChangeTracking(this);
		_domEvents = new DomEvents(this, _domChangeTracking);
		_metadataLookaside = new Dictionary<XmlNode, InfoPathNodeMetadata>();
		_elementDefaultAnnotations = new List<XmlText>();
		base.PreserveWhitespace = true;
	}

	private InfoPathNodeMetadata EnsureNodeMetadata(XPathNavigator nav, InfoPathNodeMetadata metadataToUse)
	{
		using (new InternalBehaviorPermitted(this, permitInternalBehavior: true))
		{
			return EnsureNodeMetadata((XmlNode)nav.UnderlyingObject, metadataToUse);
		}
	}

	private InfoPathNodeMetadata EnsureNodeMetadata(XmlNode node, InfoPathNodeMetadata metadataToUse)
	{
		if (node.NodeType != XmlNodeType.Document && node.NodeType != XmlNodeType.Element && node.NodeType != XmlNodeType.Attribute)
		{
			throw new ArgumentException();
		}
		InfoPathNodeMetadata value;
		if (node is IInfoPathNodeMetadata infoPathNodeMetadata)
		{
			value = infoPathNodeMetadata.Metadata;
			if (value == null)
			{
				value = (infoPathNodeMetadata.Metadata = ((metadataToUse != null) ? metadataToUse : new InfoPathNodeMetadata()));
			}
		}
		else if (!_metadataLookaside.TryGetValue(node, out value))
		{
			value = ((metadataToUse != null) ? metadataToUse : new InfoPathNodeMetadata());
			_metadataLookaside.Add(node, value);
		}
		return value;
	}

	internal InfoPathNodeMetadata GetNodeMetadata(XPathNavigator nav)
	{
		using (new InternalBehaviorPermitted(this, permitInternalBehavior: true))
		{
			return GetNodeMetadata((XmlNode)nav.UnderlyingObject);
		}
	}

	internal InfoPathNodeMetadata GetNodeMetadata(XmlNode node)
	{
		if (node.NodeType != XmlNodeType.Document && node.NodeType != XmlNodeType.Element && node.NodeType != XmlNodeType.Attribute)
		{
			throw new ArgumentException();
		}
		InfoPathNodeMetadata value;
		if (node is IInfoPathNodeMetadata infoPathNodeMetadata)
		{
			value = infoPathNodeMetadata.Metadata;
			if (value == null)
			{
				value = (infoPathNodeMetadata.Metadata = new InfoPathNodeMetadata());
			}
		}
		else if (!_metadataLookaside.TryGetValue(node, out value))
		{
			value = new InfoPathNodeMetadata();
			_metadataLookaside.Add(node, value);
		}
		return value;
	}

	internal bool ExistsNodeMetadata(XmlNode node)
	{
		if (node.NodeType != XmlNodeType.Document && node.NodeType != XmlNodeType.Element && node.NodeType != XmlNodeType.Attribute)
		{
			throw new ArgumentException();
		}
		if (node is IInfoPathNodeMetadata infoPathNodeMetadata)
		{
			return infoPathNodeMetadata.Metadata != null;
		}
		return _metadataLookaside.ContainsKey(node);
	}

	internal static void OrderedWalk(XmlDocument document, Root visitRoot, UnspecifiedDefaultAttrs visitUnspecifiedDefaultAttrs, NodeAction action)
	{
		using (new InternalBehaviorPermitted(document, permitInternalBehavior: true))
		{
			int num = 0;
			XPathNavigator xPathNavigator = document.CreateNavigator();
			if (visitRoot == Root.Skip)
			{
				xPathNavigator.MoveToFollowing(XPathNodeType.Element);
			}
			do
			{
				num++;
				if (!action(num, xPathNavigator))
				{
					break;
				}
				if (!xPathNavigator.MoveToFirstAttribute())
				{
					continue;
				}
				do
				{
					if (xPathNavigator.UnderlyingObject is InfoPathXmlAttribute)
					{
						num++;
						if (!action(num, xPathNavigator))
						{
							return;
						}
					}
					else if (xPathNavigator.UnderlyingObject.GetType().Name == "XmlUnspecifiedAttribute" && (XmlUnspecifiedAttributeIsSpecified(xPathNavigator) || visitUnspecifiedDefaultAttrs == UnspecifiedDefaultAttrs.Visit))
					{
						num++;
						if (!action(num, xPathNavigator))
						{
							return;
						}
					}
				}
				while (xPathNavigator.MoveToNextAttribute());
				xPathNavigator.MoveToParent();
			}
			while (xPathNavigator.MoveToFollowing(XPathNodeType.Element));
		}
	}

	[ReflectionPermission(SecurityAction.Assert, MemberAccess = true)]
	internal static bool XmlUnspecifiedAttributeIsSpecified(XPathNavigator unspecifiedAttribute)
	{
		object underlyingObject = unspecifiedAttribute.UnderlyingObject;
		return (bool)underlyingObject.GetType().InvokeMember("Specified", BindingFlags.Instance | BindingFlags.Public | BindingFlags.GetProperty, null, underlyingObject, null, CultureInfo.InvariantCulture);
	}

	internal void PersistMetadata(EnhancedBinaryWriter writer)
	{
		List<InfoPathNodeMetadata> metadataCollection = new List<InfoPathNodeMetadata>();
		OrderedWalk(this, Root.Visit, UnspecifiedDefaultAttrs.Visit, delegate(int pos, XPathNavigator nav)
		{
			IInfoPathNodeMetadata infoPathNodeMetadata = (IInfoPathNodeMetadata)nav;
			if (infoPathNodeMetadata.Exists && infoPathNodeMetadata.Metadata.NeedsSerialization())
			{
				infoPathNodeMetadata.Metadata.CollectionKey = pos;
				metadataCollection.Add(infoPathNodeMetadata.Metadata);
			}
			return true;
		});
		writer.WriteObjectList(metadataCollection);
	}

	internal void UnpersistMetadata(EnhancedBinaryReader reader)
	{
		List<InfoPathNodeMetadata> metadataCollection = new List<InfoPathNodeMetadata>();
		reader.ReadObjectList(metadataCollection, delegate(EnhancedBinaryReader innerReader, out InfoPathNodeMetadata newObject)
		{
			newObject = new InfoPathNodeMetadata(innerReader);
		});
		if (metadataCollection.Count == 0)
		{
			return;
		}
		int collectionIndex = 0;
		OrderedWalk(this, Root.Visit, UnspecifiedDefaultAttrs.Visit, delegate(int pos, XPathNavigator nav)
		{
			if (metadataCollection[collectionIndex].CollectionKey == pos)
			{
				InfoPathNodeMetadata infoPathNodeMetadata = metadataCollection[collectionIndex];
				EnsureNodeMetadata(nav, infoPathNodeMetadata);
				if (infoPathNodeMetadata.HasBase64DataId)
				{
					SetBase64NodeToFakeValue((InfoPathXPathNavigator)nav);
				}
				collectionIndex++;
			}
			return collectionIndex < metadataCollection.Count;
		});
	}

	internal static string ComputeHumanReadableApproximatedXPath(XmlNode node)
	{
		if (node == null)
		{
			return "null";
		}
		List<string> list = new List<string>(32);
		bool flag = false;
		while (node != null)
		{
			switch (node.NodeType)
			{
			case XmlNodeType.Element:
			{
				int num = 0;
				for (XmlNode xmlNode = node; xmlNode != null; xmlNode = xmlNode.PreviousSibling)
				{
					if (xmlNode.NodeType == XmlNodeType.Element && xmlNode.LocalName == node.LocalName && xmlNode.NamespaceURI == node.NamespaceURI)
					{
						num++;
					}
				}
				list.Add("]");
				list.Add(num.ToString(CultureInfo.InvariantCulture));
				list.Add("[");
				list.Add(node.Name);
				list.Add("/");
				break;
			}
			case XmlNodeType.Attribute:
				list.Add(node.Name);
				list.Add("/@");
				break;
			case XmlNodeType.Text:
				list.Add("/text()");
				break;
			case XmlNodeType.Document:
				if (list.Count == 0)
				{
					list.Add("/");
				}
				flag = true;
				break;
			default:
				list.Add("?");
				list.Add(node.NodeType.ToString());
				list.Add("/?");
				break;
			}
			node = ((node.NodeType != XmlNodeType.Attribute) ? node.ParentNode : ((XmlAttribute)node).OwnerElement);
		}
		if (!flag)
		{
			list.Add("?DocFragment?");
		}
		list.Reverse();
		return string.Concat(list.ToArray());
	}

	internal static string ComputeHumanReadableApproximatedXPath(XPathNavigator nav)
	{
		if (nav is IGetXmlDocument getXmlDocument)
		{
			using (new InternalBehaviorPermitted(getXmlDocument.OwningDocument, permitInternalBehavior: true))
			{
				return ComputeHumanReadableApproximatedXPath((XmlNode)nav.UnderlyingObject);
			}
		}
		return ComputeHumanReadableApproximatedXPath((XmlNode)nav.UnderlyingObject);
	}

	protected override XPathNavigator CreateNavigator(XmlNode node)
	{
		XPathNavigator inner = base.CreateNavigator(node);
		return new InfoPathXPathNavigator(inner, this);
	}

	public override XmlAttribute CreateAttribute(string prefix, string localName, string namespaceURI)
	{
		return new InfoPathXmlAttribute(prefix, localName, namespaceURI, this);
	}

	public override XmlElement CreateElement(string prefix, string localName, string namespaceURI)
	{
		return new InfoPathXmlElement(prefix, localName, namespaceURI, this);
	}

	public override XmlText CreateTextNode(string text)
	{
		XmlText xmlText = new InfoPathXmlText(text, this);
		if (_captureElementDefaultAnnotations)
		{
			_elementDefaultAnnotations.Add(xmlText);
		}
		return xmlText;
	}

	internal void ThrowIfReadOnly(XmlNode node)
	{
		if (!IsReadOnly)
		{
			return;
		}
		if (node != null)
		{
			if (node.NodeType == XmlNodeType.Attribute)
			{
				node = ((XmlAttribute)node).OwnerElement;
			}
			XmlNode xmlNode;
			while ((xmlNode = node.ParentNode) != null)
			{
				node = xmlNode;
			}
			if (node.NodeType != XmlNodeType.Document)
			{
				return;
			}
		}
		throw new InvalidOperationException();
	}

	internal void ThrowIfReadOnly(XPathNavigator nav)
	{
		if (IsReadOnly)
		{
			XmlNode node;
			using (new InternalBehaviorPermitted(this, permitInternalBehavior: true))
			{
				node = (XmlNode)nav.UnderlyingObject;
			}
			ThrowIfReadOnly(node);
		}
	}

	public override void Load(XmlReader reader)
	{
		using (new DomEvents.EventsEnabled(_domEvents, enable: false))
		{
			base.Load(reader);
		}
	}

	internal string GetAttachmentData(XmlNode xmlNode)
	{
		InfoPathNodeMetadata nodeMetadata = GetNodeMetadata(xmlNode);
		if (_document != null && nodeMetadata != null)
		{
			return _document.Base64DataStorage.GetAttachmentDataAsString(nodeMetadata.Base64DataId);
		}
		throw new InfoPathLocalizedException(InfoPathResourceManager.Ids.ServerGenericError);
	}

	internal void PrepareBase64Fields(Base64DataStorage base64Storage)
	{
		Base64NodeNamesTable nodeNames = _document.Solution.Base64NodeNames;
		if (!nodeNames.HasEntries)
		{
			return;
		}
		OrderedWalk(this, Root.Visit, UnspecifiedDefaultAttrs.Visit, delegate(int pos, XPathNavigator nav)
		{
			if ((nav.NodeType != XPathNodeType.Element && nav.NodeType != XPathNodeType.Attribute) || !nodeNames.Contains(nav.LocalName, nav.NamespaceURI))
			{
				return true;
			}
			InfoPathXPathNavigator infoPathXPathNavigator = (InfoPathXPathNavigator)nav;
			switch (NeedToPersistAttachmentData(infoPathXPathNavigator))
			{
			case Base64ItemState.Updated:
			case Base64ItemState.New:
			{
				string value = infoPathXPathNavigator.Value;
				if (!infoPathXPathNavigator.Metadata.HasBase64DataId)
				{
					Base64SerializationId base64SerializationId = new Base64SerializationId();
					base64Storage.ReportActiveNode(base64SerializationId, Base64ItemState.New);
					infoPathXPathNavigator.Metadata.Base64DataId = base64SerializationId;
					base64Storage.Add(infoPathXPathNavigator.Metadata.Base64DataId, value);
				}
				else
				{
					Base64SerializationId base64DataId = infoPathXPathNavigator.Metadata.Base64DataId;
					base64Storage.ReportActiveNode(base64DataId, Base64ItemState.Updated);
					base64Storage.Update(base64DataId, value);
				}
				UpdateAttachmentMetadataInfo(infoPathXPathNavigator, infoPathXPathNavigator.Metadata);
				SetBase64NodeToFakeValue(infoPathXPathNavigator);
				break;
			}
			case Base64ItemState.Removed:
				base64Storage.Remove(infoPathXPathNavigator.Metadata.Base64DataId);
				infoPathXPathNavigator.Metadata.Base64DataId = null;
				infoPathXPathNavigator.Metadata.SetAttachmentInfo(isValid: false, 0, string.Empty);
				break;
			case Base64ItemState.NoChange:
				if (infoPathXPathNavigator.Metadata.HasBase64DataId)
				{
					base64Storage.ReportActiveNode(infoPathXPathNavigator.Metadata.Base64DataId, Base64ItemState.NoChange);
				}
				break;
			}
			return true;
		});
	}

	private static void UpdateAttachmentMetadataInfo(XPathNavigator node, InfoPathNodeMetadata metadata)
	{
		if (FileAttachment.GetAttachmentInfoUncached(node, null, out var fileSize, out var fileName))
		{
			metadata.SetAttachmentInfo(isValid: true, fileSize, fileName);
		}
		else
		{
			metadata.SetAttachmentInfo(isValid: false, 0, string.Empty);
		}
	}

	private static void SetBase64NodeToFakeValue(InfoPathXPathNavigator navigator)
	{
		if (navigator.NodeType == XPathNodeType.Attribute)
		{
			InfoPathXmlAttribute infoPathXmlAttribute = navigator.UnderlyingObject as InfoPathXmlAttribute;
			infoPathXmlAttribute.HasRealData = false;
		}
		else if (navigator.NodeType == XPathNodeType.Element && navigator.MoveToChild(XPathNodeType.Text))
		{
			InfoPathXmlText infoPathXmlText = navigator.UnderlyingObject as InfoPathXmlText;
			infoPathXmlText.HasRealData = false;
			navigator.MoveToParent();
		}
	}

	private Base64ItemState NeedToPersistAttachmentData(InfoPathXPathNavigator infopathNav)
	{
		bool flag = false;
		bool flag2 = false;
		bool flag3 = false;
		bool flag4 = false;
		if (infopathNav.NodeType == XPathNodeType.Attribute)
		{
			flag = true;
			if (!(infopathNav.UnderlyingObject is InfoPathXmlAttribute infoPathXmlAttribute))
			{
				return Base64ItemState.NoChange;
			}
			flag2 = infoPathXmlAttribute.HasRealData;
			if (flag2)
			{
				flag3 = string.IsNullOrEmpty(infoPathXmlAttribute.Value);
			}
		}
		else if (infopathNav.MoveToChild(XPathNodeType.Text))
		{
			flag = true;
			InfoPathXmlText infoPathXmlText = infopathNav.UnderlyingObject as InfoPathXmlText;
			flag2 = infoPathXmlText.HasRealData;
			if (flag2)
			{
				flag3 = string.IsNullOrEmpty(infoPathXmlText.Value);
			}
			infopathNav.MoveToParent();
		}
		if (((IInfoPathNodeMetadata)infopathNav).Exists && infopathNav.Metadata.HasBase64DataId)
		{
			flag4 = true;
		}
		if (flag4)
		{
			if (!flag)
			{
				return Base64ItemState.Removed;
			}
			if (!flag2)
			{
				return Base64ItemState.NoChange;
			}
			if (flag3)
			{
				return Base64ItemState.Removed;
			}
			return Base64ItemState.Updated;
		}
		if (flag && !flag3)
		{
			return Base64ItemState.New;
		}
		return Base64ItemState.NoChange;
	}
}
