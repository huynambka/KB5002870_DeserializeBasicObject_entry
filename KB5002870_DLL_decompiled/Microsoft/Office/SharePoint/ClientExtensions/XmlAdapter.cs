using System;
using System.Collections.Generic;
using System.IO;
using System.Xml;
using Microsoft.BusinessData.Infrastructure;
using Microsoft.BusinessData.Infrastructure.Collections;
using Microsoft.BusinessData.MetadataModel;
using Microsoft.BusinessData.MetadataModel.Collections;
using Microsoft.BusinessData.Offlining;
using Microsoft.BusinessData.Runtime;
using Microsoft.SharePoint;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.BusinessData.SharedService;

namespace Microsoft.Office.SharePoint.ClientExtensions;

internal class XmlAdapter
{
	private class EntityEqualityComparer : IEqualityComparer<IEntity>
	{
		public bool Equals(IEntity x, IEntity y)
		{
			return ((IMetadataStruct)x).Id == ((IMetadataStruct)y).Id;
		}

		public int GetHashCode(IEntity obj)
		{
			return (int)(((IMetadataStruct)obj).Id & 0xFFFFFFFFu);
		}
	}

	private const string PickerNamespace = "http://schemas.microsoft.com/office/infopath/2007/PartnerControls";

	private const string Prefix = "Lobi";

	private const string PickerNodesXPath = "/*/*/Lobi:BDCAssociatedEntity";

	private const string PickerAssociationAttributeName = "AssociationName";

	private const string PickerEntityNameAttributeName = "EntityName";

	private const string PickerEntityNamespaceAttributeName = "EntityNamespace";

	private const string PickerLobSystemInstanceAttributeName = "SystemInstanceName";

	private const string EirXPath = "Lobi:BDCEntity[1]/Lobi:EntityInstanceReference[1]";

	private static XmlAdapter instance;

	private static object sync = new object();

	public static XmlAdapter Instance
	{
		get
		{
			if (instance == null)
			{
				lock (sync)
				{
					if (instance == null)
					{
						instance = new XmlAdapter();
					}
				}
			}
			return instance;
		}
	}

	internal IMetadataCatalog Catalog
	{
		get
		{
			BdcService value = ((SPPersistedObjectCollection<SPService>)(object)SPFarm.Local.Services).GetValue<BdcService>(string.Empty);
			if ((SPPersistedObject)(object)value != (SPPersistedObject)null)
			{
				return (IMetadataCatalog)(object)value.GetDatabaseBackedMetadataCatalog(SPServiceContext.Current);
			}
			throw new InvalidOperationException();
		}
	}

	public string ProcessXmlForCreateWithFields(string xml, string entityNamespace, string entityName, string specificFinderName, string lobSystemInstanceName, out string newEir, out string newHash)
	{
		if (string.IsNullOrEmpty(xml))
		{
			throw new ArgumentNullException("xml");
		}
		if (string.IsNullOrEmpty(entityName))
		{
			throw new ArgumentNullException("entityName");
		}
		if (string.IsNullOrEmpty(entityNamespace))
		{
			throw new ArgumentNullException("entityNamespace");
		}
		if (string.IsNullOrEmpty(specificFinderName))
		{
			throw new ArgumentNullException("specificFinderName");
		}
		if (string.IsNullOrEmpty(lobSystemInstanceName))
		{
			throw new ArgumentNullException("lobSystemInstanceName");
		}
		if (string.IsNullOrEmpty(xml))
		{
			throw new ArgumentNullException("xml");
		}
		string xml2 = xml;
		IEntity entity = Catalog.GetEntity(entityNamespace, entityName);
		ILobSystemInstance val = ((IReadOnlyDictionary<string, ILobSystemInstance>)(object)((IDataClass)entity).GetLobSystem().GetLobSystemInstances())[lobSystemInstanceName];
		IView creatorView = entity.GetCreatorView(specificFinderName);
		IFieldValueDictionary defaultValues = creatorView.GetDefaultValues();
		AssociationEntityInstancesDictionary associationInfoForCreate = GetAssociationInfoForCreate(StripAndReturnAssociationInfo(ref xml));
		XmlDocument xmlDocument = new XmlDocument();
		using (XmlTextReader xmlTextReader = new XmlTextReader(new StringReader(creatorView.GetXmlSchema())))
		{
			xmlTextReader.DtdProcessing = DtdProcessing.Prohibit;
			xmlDocument.Load(xmlTextReader);
		}
		XmlDocument xmlDocument2 = new XmlDocument();
		using (XmlTextReader xmlTextReader2 = new XmlTextReader(new StringReader(xml)))
		{
			xmlTextReader2.DtdProcessing = DtdProcessing.Prohibit;
			xmlDocument2.Load(xmlTextReader2);
		}
		TimeZoneFixup(xmlDocument2, xmlDocument, toLocal: false);
		xml = xmlDocument2.OuterXml;
		defaultValues.FromXml(xml);
		string eir = entity.CreateWithFields(defaultValues, associationInfoForCreate, val).Serialize();
		return ProcessXmlForRead(xml2, eir, out newEir, out newHash);
	}

	public string ProcessXmlForUpdate(string xml, string eir, out string newEir, out string newHash)
	{
		//IL_00e6: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ed: Expected O, but got Unknown
		//IL_0250: Unknown result type (might be due to invalid IL or missing references)
		//IL_0256: Invalid comparison between Unknown and I4
		//IL_010e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0113: Unknown result type (might be due to invalid IL or missing references)
		//IL_0273: Unknown result type (might be due to invalid IL or missing references)
		//IL_025a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0260: Invalid comparison between Unknown and I4
		//IL_01ac: Unknown result type (might be due to invalid IL or missing references)
		//IL_01b1: Unknown result type (might be due to invalid IL or missing references)
		//IL_0177: Unknown result type (might be due to invalid IL or missing references)
		//IL_017c: Unknown result type (might be due to invalid IL or missing references)
		if (string.IsNullOrEmpty(xml))
		{
			throw new ArgumentNullException("xml");
		}
		if (string.IsNullOrEmpty(eir))
		{
			throw new ArgumentNullException("eir");
		}
		string result = xml;
		EntityInstanceReference val = EntityInstanceReference.Deserialize(eir, Catalog);
		IEntityInstance val2 = val.Materialize();
		IDictionary<IAssociation, IDictionary<IEntity, Pair<string, string>>> dictionary = StripAndReturnAssociationInfo(ref xml);
		XmlDocument xmlDocument = new XmlDocument();
		using (XmlTextReader xmlTextReader = new XmlTextReader(new StringReader(((IFieldValueDictionary)val2).ViewDefinition.GetXmlSchema())))
		{
			xmlTextReader.DtdProcessing = DtdProcessing.Prohibit;
			xmlDocument.Load(xmlTextReader);
		}
		XmlDocument xmlDocument2 = new XmlDocument();
		using (XmlTextReader xmlTextReader2 = new XmlTextReader(new StringReader(xml)))
		{
			xmlTextReader2.DtdProcessing = DtdProcessing.Prohibit;
			xmlDocument2.Load(xmlTextReader2);
		}
		TimeZoneFixup(xmlDocument2, xmlDocument, toLocal: false);
		xml = xmlDocument2.OuterXml;
		((IFieldValueDictionary)val2).FromXml(xml);
		foreach (KeyValuePair<IAssociation, IDictionary<IEntity, Pair<string, string>>> item in dictionary)
		{
			EntityInstanceCollection val3 = new EntityInstanceCollection();
			bool flag = true;
			foreach (KeyValuePair<IEntity, Pair<string, string>> item2 in item.Value)
			{
				if (string.IsNullOrEmpty(item2.Value.Second))
				{
					flag = false;
					Identity associatedInstanceIdentity = val2.GetAssociatedInstanceIdentity(item.Key, item2.Key);
					if (associatedInstanceIdentity != null)
					{
						string key = ((IReadOnlyCollection<KeyValuePair<string, IMethodInstance>>)(object)((IDataClass)item2.Key).GetMethodInstances((MethodInstanceType)2))[0].Key;
						ILobSystemInstance val4 = ((IReadOnlyDictionary<string, ILobSystemInstance>)(object)((IDataClass)item2.Key).GetLobSystem().GetLobSystemInstances())[item2.Value.First];
						((List<IEntityInstance>)(object)val3).Add(item2.Key.FindSpecific(associatedInstanceIdentity, key, val4, false));
					}
				}
				else
				{
					((List<IEntityInstance>)(object)val3).Add(EntityInstanceReference.Deserialize(item2.Value.Second, Catalog).Materialize(false));
				}
			}
			if (((List<IEntityInstance>)(object)val3).Count == ((IReadOnlyCollection<KeyValuePair<string, INamedEntityDictionary>>)(object)item.Key.GetSources()).Count)
			{
				if (flag)
				{
					val2.Associate(val3, item.Key);
				}
				else
				{
					val2.Disassociate(val3, item.Key);
				}
			}
		}
		IOfflineEntityInstance val5 = (IOfflineEntityInstance)(object)((val2 is IOfflineEntityInstance) ? val2 : null);
		if (val5 != null && ((int)val5.SynchronizationStatus == 5 || (int)val5.SynchronizationStatus == 4))
		{
			val5.ReplaceChanges();
		}
		else
		{
			val2.Update();
		}
		newEir = new EntityInstanceReference(val2).Serialize();
		newHash = ((object)((IFieldValueDictionary)val2).CalculateHashCode()).ToString();
		return result;
	}

	public string ProcessXmlForRead(string xml, string eir, out string newEir, out string newHash)
	{
		//IL_0233: Unknown result type (might be due to invalid IL or missing references)
		//IL_01dd: Unknown result type (might be due to invalid IL or missing references)
		if (string.IsNullOrEmpty(xml))
		{
			throw new ArgumentNullException("xml");
		}
		if (string.IsNullOrEmpty(eir))
		{
			throw new ArgumentNullException("eir");
		}
		StripAndReturnAssociationInfo(ref xml, strip: false);
		IEntityInstance val = EntityInstanceReference.Deserialize(eir, Catalog).Materialize();
		string s = ((IFieldValueDictionary)val).ToXml();
		XmlDocument xmlDocument = new XmlDocument();
		using (XmlTextReader xmlTextReader = new XmlTextReader(new StringReader(xml)))
		{
			xmlTextReader.DtdProcessing = DtdProcessing.Prohibit;
			xmlDocument.Load(xmlTextReader);
		}
		XmlDocument xmlDocument2 = new XmlDocument();
		using (XmlTextReader xmlTextReader2 = new XmlTextReader(new StringReader(s)))
		{
			xmlTextReader2.DtdProcessing = DtdProcessing.Prohibit;
			xmlDocument2.Load(xmlTextReader2);
		}
		CopyPickerNodes(xmlDocument2, xmlDocument);
		XmlNamespaceManager xmlNamespaceManager = new XmlNamespaceManager(xmlDocument2.NameTable);
		xmlNamespaceManager.PushScope();
		xmlNamespaceManager.AddNamespace("Lobi", "http://schemas.microsoft.com/office/infopath/2007/PartnerControls");
		XmlNodeList xmlNodeList = xmlDocument2.SelectNodes("/*/*/Lobi:BDCAssociatedEntity", xmlNamespaceManager);
		IAssociation val2 = default(IAssociation);
		foreach (XmlNode item in xmlNodeList)
		{
			XmlElement xmlElement = (XmlElement)item;
			string attribute = xmlElement.GetAttribute("EntityName", "http://schemas.microsoft.com/office/infopath/2007/PartnerControls");
			string attribute2 = xmlElement.GetAttribute("EntityNamespace", "http://schemas.microsoft.com/office/infopath/2007/PartnerControls");
			IEntity entity = Catalog.GetEntity(attribute2, attribute);
			string attribute3 = xmlElement.GetAttribute("AssociationName", "http://schemas.microsoft.com/office/infopath/2007/PartnerControls");
			if (!((IReadOnlyDictionary<string, IAssociation>)(object)entity.GetSourceAssociations()).TryGetValue(attribute3, ref val2))
			{
				val2 = ((IReadOnlyDictionary<string, IAssociation>)(object)entity.GetDestinationAssociations())[attribute3];
			}
			string attribute4 = xmlElement.GetAttribute("SystemInstanceName", "http://schemas.microsoft.com/office/infopath/2007/PartnerControls");
			string innerText = string.Empty;
			Identity associatedInstanceIdentity = val.GetAssociatedInstanceIdentity(val2, entity);
			if (associatedInstanceIdentity != null)
			{
				string key = ((IReadOnlyCollection<KeyValuePair<string, IMethodInstance>>)(object)((IDataClass)entity).GetMethodInstances((MethodInstanceType)2))[0].Key;
				ILobSystemInstance val3 = ((IReadOnlyDictionary<string, ILobSystemInstance>)(object)((IDataClass)entity).GetLobSystem().GetLobSystemInstances())[attribute4];
				innerText = new EntityInstanceReference(entity.FindSpecific(associatedInstanceIdentity, key, val3, false)).Serialize();
			}
			XmlNode xmlNode2 = item.SelectSingleNode("Lobi:BDCEntity[1]/Lobi:EntityInstanceReference[1]", xmlNamespaceManager);
			if (xmlNode2 != null)
			{
				xmlNode2.InnerText = innerText;
			}
		}
		xmlNamespaceManager.PopScope();
		newEir = new EntityInstanceReference(val).Serialize();
		newHash = ((object)((IFieldValueDictionary)val).CalculateHashCode()).ToString();
		XmlDocument xmlDocument3 = new XmlDocument();
		using (XmlTextReader xmlTextReader3 = new XmlTextReader(new StringReader(((IFieldValueDictionary)val).ViewDefinition.GetXmlSchema())))
		{
			xmlTextReader3.DtdProcessing = DtdProcessing.Prohibit;
			xmlDocument3.Load(xmlTextReader3);
		}
		TimeZoneFixup(xmlDocument2, xmlDocument3, toLocal: true);
		return xmlDocument2.OuterXml;
	}

	private IDictionary<IAssociation, IDictionary<IEntity, Pair<string, string>>> StripAndReturnAssociationInfo(ref string xml)
	{
		return StripAndReturnAssociationInfo(ref xml, strip: true);
	}

	private IDictionary<IAssociation, IDictionary<IEntity, Pair<string, string>>> StripAndReturnAssociationInfo(ref string xml, bool strip)
	{
		//IL_01a2: Unknown result type (might be due to invalid IL or missing references)
		IDictionary<IAssociation, IDictionary<IEntity, Pair<string, string>>> dictionary = new Dictionary<IAssociation, IDictionary<IEntity, Pair<string, string>>>();
		XmlDocument xmlDocument = new XmlDocument();
		using (XmlTextReader xmlTextReader = new XmlTextReader(new StringReader(xml)))
		{
			xmlTextReader.DtdProcessing = DtdProcessing.Prohibit;
			xmlDocument.Load(xmlTextReader);
		}
		XmlNamespaceManager xmlNamespaceManager = new XmlNamespaceManager(xmlDocument.NameTable);
		xmlNamespaceManager.PushScope();
		xmlNamespaceManager.AddNamespace("Lobi", "http://schemas.microsoft.com/office/infopath/2007/PartnerControls");
		XmlNodeList xmlNodeList = xmlDocument.SelectNodes("/*/*/Lobi:BDCAssociatedEntity", xmlNamespaceManager);
		if (strip)
		{
			foreach (XmlNode item in xmlNodeList)
			{
				xmlDocument.DocumentElement.RemoveChild(item.ParentNode);
			}
		}
		IAssociation key = default(IAssociation);
		foreach (XmlNode item2 in xmlNodeList)
		{
			XmlElement xmlElement = (XmlElement)item2;
			string attribute = xmlElement.GetAttribute("EntityName", "http://schemas.microsoft.com/office/infopath/2007/PartnerControls");
			string attribute2 = xmlElement.GetAttribute("EntityNamespace", "http://schemas.microsoft.com/office/infopath/2007/PartnerControls");
			IEntity entity = Catalog.GetEntity(attribute2, attribute);
			string attribute3 = xmlElement.GetAttribute("AssociationName", "http://schemas.microsoft.com/office/infopath/2007/PartnerControls");
			if (!((IReadOnlyDictionary<string, IAssociation>)(object)entity.GetSourceAssociations()).TryGetValue(attribute3, ref key))
			{
				key = ((IReadOnlyDictionary<string, IAssociation>)(object)entity.GetDestinationAssociations())[attribute3];
			}
			string attribute4 = xmlElement.GetAttribute("SystemInstanceName", "http://schemas.microsoft.com/office/infopath/2007/PartnerControls");
			string text = xmlElement.SelectSingleNode("Lobi:BDCEntity[1]/Lobi:EntityInstanceReference[1]", xmlNamespaceManager)?.InnerText;
			IDictionary<IEntity, Pair<string, string>> value = null;
			if (!dictionary.TryGetValue(key, out value))
			{
				value = new Dictionary<IEntity, Pair<string, string>>(new EntityEqualityComparer());
				dictionary.Add(key, value);
			}
			value.Add(entity, new Pair<string, string>(attribute4, text));
		}
		xmlNamespaceManager.PopScope();
		if (strip)
		{
			xml = xmlDocument.OuterXml;
		}
		return dictionary;
	}

	private AssociationEntityInstancesDictionary GetAssociationInfoForCreate(IDictionary<IAssociation, IDictionary<IEntity, Pair<string, string>>> associationInformation)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0006: Expected O, but got Unknown
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0023: Expected O, but got Unknown
		//IL_0042: Unknown result type (might be due to invalid IL or missing references)
		//IL_0047: Unknown result type (might be due to invalid IL or missing references)
		AssociationEntityInstancesDictionary val = new AssociationEntityInstancesDictionary();
		foreach (IAssociation key in associationInformation.Keys)
		{
			EntityInstanceCollection val2 = new EntityInstanceCollection();
			((Dictionary<IAssociation, EntityInstanceCollection>)(object)val).Add(key, val2);
			foreach (Pair<string, string> value in associationInformation[key].Values)
			{
				if (!string.IsNullOrEmpty(value.Second))
				{
					((List<IEntityInstance>)(object)val2).Add(EntityInstanceReference.Deserialize(value.Second, Catalog).Materialize(false));
				}
			}
		}
		IList<IAssociation> list = new List<IAssociation>();
		foreach (IAssociation key2 in ((Dictionary<IAssociation, EntityInstanceCollection>)(object)val).Keys)
		{
			if (((IReadOnlyCollection<KeyValuePair<string, INamedEntityDictionary>>)(object)key2.GetSources()).Count != ((List<IEntityInstance>)(object)((Dictionary<IAssociation, EntityInstanceCollection>)(object)val)[key2]).Count)
			{
				list.Add(key2);
			}
		}
		foreach (IAssociation item in list)
		{
			((Dictionary<IAssociation, EntityInstanceCollection>)(object)val).Remove(item);
		}
		return val;
	}

	private static void CopyPickerNodes(XmlDocument bdc, XmlDocument picker)
	{
		if (!CompareNodes(bdc.DocumentElement, picker.DocumentElement))
		{
			throw new InvalidOperationException();
		}
		for (int i = 0; i < bdc.DocumentElement.ChildNodes.Count; i++)
		{
			if (!CompareNodes(picker.DocumentElement.FirstChild, bdc.DocumentElement.ChildNodes[i]))
			{
				bdc.DocumentElement.InsertBefore(bdc.ImportNode(picker.DocumentElement.FirstChild.CloneNode(deep: true), deep: true), bdc.DocumentElement.ChildNodes[i]);
				i--;
			}
			else
			{
				picker.DocumentElement.RemoveChild(picker.DocumentElement.FirstChild);
			}
		}
		foreach (XmlNode childNode in picker.DocumentElement.ChildNodes)
		{
			bdc.DocumentElement.AppendChild(bdc.ImportNode(childNode.CloneNode(deep: true), deep: true));
		}
	}

	private static bool CompareNodes(XmlNode a, XmlNode b)
	{
		if (a.LocalName == b.LocalName)
		{
			return a.NamespaceURI == b.NamespaceURI;
		}
		return false;
	}

	private void TimeZoneFixup(XmlDocument doc, XmlDocument xsd, bool toLocal)
	{
		XmlNamespaceManager xmlNamespaceManager = new XmlNamespaceManager(xsd.NameTable);
		xmlNamespaceManager.PushScope();
		xmlNamespaceManager.AddNamespace("xs", "http://www.w3.org/2001/XMLSchema");
		XmlNodeList xmlNodeList = xsd.SelectNodes("//xs:element[@type='xs:dateTime']", xmlNamespaceManager);
		foreach (XmlNode item in xmlNodeList)
		{
			Queue<XmlNode> queue = new Queue<XmlNode>();
			queue.Enqueue(doc);
			TimeZoneFixupRecursive(item, queue);
			while (queue.Count > 0)
			{
				XmlElement xmlElement = queue.Dequeue() as XmlElement;
				if (!string.IsNullOrEmpty(xmlElement.InnerText))
				{
					DateTime dateTime = XmlConvert.ToDateTime(xmlElement.InnerText, XmlDateTimeSerializationMode.RoundtripKind);
					if (toLocal)
					{
						dateTime = SPContext.Current.RegionalSettings.TimeZone.UTCToLocalTime(dateTime);
					}
					else
					{
						dateTime = SPContext.Current.RegionalSettings.TimeZone.LocalTimeToUTC(dateTime);
						dateTime = DateTime.SpecifyKind(dateTime, DateTimeKind.Utc);
					}
					xmlElement.InnerText = XmlConvert.ToString(dateTime, XmlDateTimeSerializationMode.RoundtripKind);
				}
			}
		}
		xmlNamespaceManager.PopScope();
	}

	private void TimeZoneFixupRecursive(XmlNode xsdCurrent, Queue<XmlNode> documentCurrent)
	{
		if (xsdCurrent.NodeType == XmlNodeType.Element && xsdCurrent.LocalName == "element" && xsdCurrent.NamespaceURI == "http://www.w3.org/2001/XMLSchema")
		{
			TimeZoneFixupRecursive(xsdCurrent.ParentNode, documentCurrent);
			int count = documentCurrent.Count;
			for (int i = 0; i < count; i++)
			{
				XmlNode xmlNode = documentCurrent.Dequeue();
				foreach (XmlNode childNode in xmlNode.ChildNodes)
				{
					if (childNode.NodeType == XmlNodeType.Element && childNode.LocalName == xsdCurrent.Attributes["name"].Value)
					{
						documentCurrent.Enqueue(childNode);
					}
				}
			}
		}
		else if (xsdCurrent.NodeType != XmlNodeType.Document)
		{
			TimeZoneFixupRecursive(xsdCurrent.ParentNode, documentCurrent);
		}
	}
}
