using System;
using System.Collections;
using System.Collections.Generic;
using System.Xml;
using System.Xml.XPath;
using Microsoft.Office.InfoPath.Server.Resources;
using Microsoft.Office.InfoPath.Server.Serialization;
using Microsoft.Office.InfoPath.Server.SolutionLifetime;
using Microsoft.Office.InfoPath.Server.Xml;
using Microsoft.Office.InfoPath.Server.Xml.XPath;

namespace Microsoft.Office.InfoPath.Server.DocumentLifetime;

internal sealed class ErrorBoard : FormErrorCollection, IBinarySerializable
{
	private sealed class Entry : ErrorBoardEntry
	{
		public Entry(XPathNavigator xmlNode, InternalErrorType errorType, string message, string detailedMessage, string name)
			: base(xmlNode, errorType, message, detailedMessage, name)
		{
		}

		public Entry(XPathNavigator xmlNode, InfoPathResourceManager.Ids messageId, InfoPathResourceManager.Ids detailedMessageId, string[] args)
			: base(xmlNode, messageId, detailedMessageId, args)
		{
		}

		public Entry(XPathNavigator xmlNode, DeclarativeValidation.ErrorCondition errorCondition)
			: base(xmlNode, errorCondition)
		{
		}

		public Entry(EnhancedBinaryReader reader, Solution solution)
			: base(reader, solution)
		{
		}
	}

	private sealed class EntryKey
	{
		private InternalErrorType _errorType;

		private string _name;

		internal string Name => _name;

		public EntryKey(InternalErrorType errorType, string name)
		{
			_errorType = errorType;
			_name = name;
		}

		internal void Serialize(EnhancedBinaryWriter writer, bool serializeName)
		{
			InternalErrorType internalErrorType = _errorType;
			if (serializeName)
			{
				internalErrorType |= InternalErrorType.NameWasSerialized;
			}
			writer.Write((byte)internalErrorType);
			if (serializeName)
			{
				writer.Write(_name);
			}
		}

		public override bool Equals(object obj)
		{
			EntryKey entryKey = (EntryKey)obj;
			if (entryKey._errorType == _errorType && entryKey._name == _name)
			{
				return true;
			}
			return false;
		}

		public override int GetHashCode()
		{
			return (int)_errorType ^ _name.GetHashCode();
		}
	}

	private const int SerializationVersion = 1;

	private const string DebugCategory = "Dbg: ErrorBoard";

	private const string NameParameter = "name";

	private const string SiteIndependentToken = "-SI-";

	private Dictionary<EntryKey, List<ErrorBoardEntry>> _errorEntries;

	private Dictionary<EntryKey, List<ErrorBoardEntry>> _errorEntriesPendingRemoval;

	private Dictionary<EntryKey, List<ErrorBoardEntry>> _errorEntriesPendingAddition;

	private List<ErrorBoardEntry> _errorsListTemp;

	private Document _document;

	private Dictionary<int, List<ErrorBoardEntry>> _navIndexedErrors;

	private bool _initedFromSessionState;

	internal List<ErrorBoardEntry> this[XPathNavigator indexNode]
	{
		get
		{
			CreateNavIndexedErrorsHashtable();
			List<ErrorBoardEntry> list = new List<ErrorBoardEntry>();
			int hashCode = XPathNavigator.NavigatorComparer.GetHashCode(indexNode);
			if (_navIndexedErrors.TryGetValue(hashCode, out var value))
			{
				foreach (ErrorBoardEntry item in value)
				{
					if (((FormError)item).Site.IsSamePosition(indexNode))
					{
						if (item.ConstraintType == ConstraintType.BlankConstraint)
						{
							list.Insert(0, item);
						}
						else
						{
							list.Add(item);
						}
					}
				}
			}
			return list;
		}
	}

	public override int Count
	{
		get
		{
			Dictionary<EntryKey, List<ErrorBoardEntry>>[] array = new Dictionary<EntryKey, List<ErrorBoardEntry>>[2] { _errorEntries, _errorEntriesPendingAddition };
			int num = 0;
			for (int i = 0; i < 2; i++)
			{
				IEnumerator enumerator = array[i].Values.GetEnumerator();
				enumerator.Reset();
				while (enumerator.MoveNext())
				{
					List<ErrorBoardEntry> list = (List<ErrorBoardEntry>)enumerator.Current;
					num += list.Count;
				}
			}
			return num;
		}
	}

	public override FormError this[int index]
	{
		get
		{
			if (index >= ((FormErrorCollection)this).Count)
			{
				throw new ArgumentException();
			}
			CreateTemporaryErrorsList();
			return (FormError)(object)_errorsListTemp[index];
		}
	}

	private void RemoveSitedErrors(string name, InternalErrorType errorType, XPathNavigator siteNode, bool addToPendingRemoval)
	{
		EntryKey key = new EntryKey(errorType, name);
		if (_errorEntries.TryGetValue(key, out var value))
		{
			InvalidateTemporaryErrorsList();
			RemoveSitedErrorsFromErrorList(name, errorType, siteNode, addToPendingRemoval, value);
			if (value.Count == 0)
			{
				_errorEntries.Remove(key);
			}
		}
	}

	private void RemoveAllNamedErrorsOfType(InternalErrorType errorType, string name, Dictionary<EntryKey, List<ErrorBoardEntry>> collection, bool addToPendingAddition)
	{
		EntryKey key = new EntryKey(errorType, name);
		if (!collection.ContainsKey(key))
		{
			return;
		}
		InvalidateTemporaryErrorsList();
		if (addToPendingAddition)
		{
			List<ErrorBoardEntry> list = collection[key];
			for (int i = 0; i < list.Count; i++)
			{
				ErrorBoardEntry errorEntry = list[i];
				AddToErrorCollection(errorEntry, _errorEntriesPendingRemoval);
			}
		}
		collection.Remove(key);
	}

	private void RemoveAllNamedErrorsOfTypeNotSited(InternalErrorType errorType, string name, bool addToPendingAddition)
	{
		EntryKey key = new EntryKey(errorType, "-SI-" + name);
		if (!_errorEntries.TryGetValue(key, out var value))
		{
			return;
		}
		int num = 0;
		InvalidateTemporaryErrorsList();
		while (num < value.Count)
		{
			ErrorBoardEntry errorBoardEntry = value[num];
			if (errorBoardEntry.SiteNode == null)
			{
				value.RemoveAt(num);
				if (addToPendingAddition)
				{
					AddToErrorCollection(errorBoardEntry, _errorEntriesPendingRemoval);
				}
			}
			else
			{
				num++;
			}
		}
		if (value.Count == 0)
		{
			_errorEntries.Remove(key);
		}
	}

	private void RemoveErrorsFromSubTree(XPathNavigator rootOfSubtree, string name, InternalErrorType errorType)
	{
		if (name != null)
		{
			EntryKey key = new EntryKey(errorType, name);
			if (_errorEntries.TryGetValue(key, out var value))
			{
				RemoveIfAssociatedWithSubtreeFromErrorList(rootOfSubtree, name, errorType, value);
				if (value.Count == 0)
				{
					_errorEntries.Remove(key);
				}
			}
			return;
		}
		List<EntryKey> list = null;
		IEnumerator enumerator = _errorEntries.Values.GetEnumerator();
		enumerator.Reset();
		while (enumerator.MoveNext())
		{
			List<ErrorBoardEntry> list2 = (List<ErrorBoardEntry>)enumerator.Current;
			string intName = list2[0].IntName;
			InternalErrorType internalErrorType = list2[0].InternalErrorType;
			if (internalErrorType != errorType)
			{
				continue;
			}
			RemoveIfAssociatedWithSubtreeFromErrorList(rootOfSubtree, name, errorType, list2);
			if (list2.Count == 0)
			{
				if (list == null)
				{
					list = new List<EntryKey>();
				}
				list.Add(new EntryKey(errorType, intName));
			}
		}
		DeleteEntriesFromCollection(list, _errorEntries);
	}

	private void RemoveIfAssociatedWithSubtreeFromErrorList(XPathNavigator rootOfSubtree, string name, InternalErrorType errorType, List<ErrorBoardEntry> errorsList)
	{
		int num = 0;
		while (num < errorsList.Count)
		{
			ErrorBoardEntry errorBoardEntry = errorsList[num];
			if (rootOfSubtree.IsSamePosition(((FormError)errorBoardEntry).Site) || rootOfSubtree.IsDescendant(((FormError)errorBoardEntry).Site))
			{
				InvalidateTemporaryErrorsList();
				errorsList.RemoveAt(num);
				AddToErrorCollection(errorBoardEntry, _errorEntriesPendingRemoval);
			}
			else
			{
				num++;
			}
		}
	}

	private void RemoveStaleEntriesFromErrorList(List<ErrorBoardEntry> errorsList, bool addToPendingRemoval)
	{
		XPathNavigator xPathNavigator = _document.MainXml.CreateNavigator();
		int num = 0;
		while (num < errorsList.Count)
		{
			ErrorBoardEntry errorBoardEntry = errorsList[num];
			if ((!xPathNavigator.IsDescendant(((FormError)errorBoardEntry).Site) && !xPathNavigator.IsSamePosition(((FormError)errorBoardEntry).Site)) || (errorBoardEntry.SiteNode != null && !xPathNavigator.IsDescendant(errorBoardEntry.SiteNode) && !xPathNavigator.IsSamePosition(errorBoardEntry.SiteNode)))
			{
				InvalidateTemporaryErrorsList();
				errorsList.RemoveAt(num);
				if (addToPendingRemoval)
				{
					AddToErrorCollection(errorBoardEntry, _errorEntriesPendingRemoval);
				}
			}
			else
			{
				num++;
			}
		}
	}

	private void RemoveSitedErrorsFromErrorList(string name, InternalErrorType errorType, XPathNavigator siteNode, bool addToPendingRemoval, List<ErrorBoardEntry> errorsList)
	{
		int num = 0;
		while (num < errorsList.Count)
		{
			ErrorBoardEntry errorBoardEntry = errorsList[num];
			if (errorBoardEntry.SiteNode != null && errorBoardEntry.SiteNode.IsSamePosition(siteNode))
			{
				InvalidateTemporaryErrorsList();
				errorsList.RemoveAt(num);
				if (addToPendingRemoval)
				{
					AddToErrorCollection(errorBoardEntry, _errorEntriesPendingRemoval);
				}
			}
			else
			{
				num++;
			}
		}
	}

	private void InvalidateTemporaryErrorsList()
	{
		_errorsListTemp = null;
		_navIndexedErrors = null;
	}

	private void CreateTemporaryErrorsList()
	{
		if (_errorsListTemp != null)
		{
			return;
		}
		Dictionary<EntryKey, List<ErrorBoardEntry>>[] array = new Dictionary<EntryKey, List<ErrorBoardEntry>>[2] { _errorEntries, _errorEntriesPendingAddition };
		List<ErrorBoardEntry> list = new List<ErrorBoardEntry>();
		for (int i = 0; i < 2; i++)
		{
			IEnumerator enumerator = array[i].Values.GetEnumerator();
			enumerator.Reset();
			while (enumerator.MoveNext())
			{
				List<ErrorBoardEntry> list2 = (List<ErrorBoardEntry>)enumerator.Current;
				for (int j = 0; j < list2.Count; j++)
				{
					ErrorBoardEntry item = list2[j];
					list.Add(item);
				}
			}
		}
		_errorsListTemp = list;
	}

	private FormError AddErrorPrivate(ErrorBoardEntry entry, XPathNavigator siteNode, bool putInPendingCollection)
	{
		XPathNavigator xPathNavigator = _document.MainXml.CreateNavigator();
		if (!xPathNavigator.IsDescendant(((FormError)entry).Site) && !xPathNavigator.IsSamePosition(((FormError)entry).Site))
		{
			return null;
		}
		if (((FormError)entry).Site.NodeType != XPathNodeType.Element && ((FormError)entry).Site.NodeType != XPathNodeType.Attribute)
		{
			return null;
		}
		InvalidateTemporaryErrorsList();
		if (siteNode != null)
		{
			entry.SiteNode = siteNode;
		}
		if (putInPendingCollection)
		{
			AddToErrorCollection(entry, _errorEntriesPendingAddition);
		}
		else
		{
			AddToErrorCollection(entry, _errorEntries);
		}
		return (FormError)(object)entry;
	}

	private void AddToErrorCollection(ErrorBoardEntry errorEntry, Dictionary<EntryKey, List<ErrorBoardEntry>> errorCollection)
	{
		InvalidateTemporaryErrorsList();
		EntryKey key = new EntryKey(errorEntry.InternalErrorType, errorEntry.IntName);
		if (errorCollection.TryGetValue(key, out var value))
		{
			for (int i = 0; i < value.Count; i++)
			{
				if (((FormError)value[i]).Site.IsSamePosition(((FormError)errorEntry).Site))
				{
					value[i] = errorEntry;
					return;
				}
			}
			value.Add(errorEntry);
		}
		else
		{
			List<ErrorBoardEntry> list = new List<ErrorBoardEntry>();
			list.Add(errorEntry);
			errorCollection.Add(key, list);
		}
	}

	private ErrorBoardEntry DeleteErrorFromErrorCollection(ErrorBoardEntry entry, Dictionary<EntryKey, List<ErrorBoardEntry>> errorCollection, bool addToPendingRemovalCollection, out bool entryFoundInCollection, out List<EntryKey> deleteEntryKeys)
	{
		deleteEntryKeys = null;
		InvalidateTemporaryErrorsList();
		entryFoundInCollection = false;
		EntryKey key = new EntryKey(entry.InternalErrorType, entry.IntName);
		if (errorCollection.TryGetValue(key, out var value))
		{
			for (int i = 0; i < value.Count; i++)
			{
				ErrorBoardEntry errorBoardEntry = value[i];
				if (!((FormError)entry).Site.IsSamePosition(((FormError)errorBoardEntry).Site) || ((entry.SiteNode != null || errorBoardEntry.SiteNode != null) && !entry.SiteNode.IsSamePosition(errorBoardEntry.SiteNode)))
				{
					continue;
				}
				if (addToPendingRemovalCollection)
				{
					AddToErrorCollection(errorBoardEntry, _errorEntriesPendingRemoval);
				}
				value.RemoveAt(i);
				if (value.Count == 0)
				{
					if (deleteEntryKeys == null)
					{
						deleteEntryKeys = new List<EntryKey>();
					}
					deleteEntryKeys.Add(new EntryKey(errorBoardEntry.InternalErrorType, errorBoardEntry.IntName));
				}
				entryFoundInCollection = true;
				return errorBoardEntry;
			}
			throw new ArgumentException();
		}
		return null;
	}

	private void DeleteEntriesFromCollection(List<EntryKey> deletedEntryKeys, Dictionary<EntryKey, List<ErrorBoardEntry>> collection)
	{
		InvalidateTemporaryErrorsList();
		if (deletedEntryKeys != null)
		{
			for (int i = 0; i < deletedEntryKeys.Count; i++)
			{
				collection.Remove(deletedEntryKeys[i]);
			}
		}
	}

	private static void AddToNavIndexedHashtable(ErrorBoardEntry error, XPathNavigator node, Dictionary<int, List<ErrorBoardEntry>> collection)
	{
		int hashCode = XPathNavigator.NavigatorComparer.GetHashCode(node);
		if (!collection.TryGetValue(hashCode, out var value))
		{
			value = new List<ErrorBoardEntry>();
			collection.Add(hashCode, value);
		}
		value.Add(error);
	}

	private void CreateNavIndexedErrorsHashtable()
	{
		Dictionary<EntryKey, List<ErrorBoardEntry>>[] array = new Dictionary<EntryKey, List<ErrorBoardEntry>>[2] { _errorEntries, _errorEntriesPendingAddition };
		if (_navIndexedErrors != null)
		{
			return;
		}
		Dictionary<int, List<ErrorBoardEntry>> dictionary = new Dictionary<int, List<ErrorBoardEntry>>();
		for (int i = 0; i < 2; i++)
		{
			IEnumerator enumerator = array[i].Values.GetEnumerator();
			enumerator.Reset();
			while (enumerator.MoveNext())
			{
				List<ErrorBoardEntry> list = (List<ErrorBoardEntry>)enumerator.Current;
				for (int j = 0; j < list.Count; j++)
				{
					ErrorBoardEntry errorBoardEntry = list[j];
					AddToNavIndexedHashtable(errorBoardEntry, ((FormError)errorBoardEntry).Site, dictionary);
				}
			}
		}
		_navIndexedErrors = dictionary;
	}

	internal ErrorBoard(Document document)
	{
		_errorEntries = new Dictionary<EntryKey, List<ErrorBoardEntry>>();
		_errorEntriesPendingRemoval = new Dictionary<EntryKey, List<ErrorBoardEntry>>();
		_errorEntriesPendingAddition = new Dictionary<EntryKey, List<ErrorBoardEntry>>();
		_document = document;
	}

	internal ErrorBoard(EnhancedBinaryReader reader, Solution solution)
	{
		_errorEntries = new Dictionary<EntryKey, List<ErrorBoardEntry>>();
		_errorEntriesPendingRemoval = new Dictionary<EntryKey, List<ErrorBoardEntry>>();
		_errorEntriesPendingAddition = new Dictionary<EntryKey, List<ErrorBoardEntry>>();
		_initedFromSessionState = true;
		if (reader.VersionTable[VersionTableEntryId.ErrorBoard] != 1)
		{
			reader.VersionTable.FailDueToUnexpectedVersion(VersionTableEntryId.ErrorBoard);
		}
		int num = reader.ReadCompressedInt();
		for (int i = 0; i < num; i++)
		{
			string intName = string.Empty;
			InternalErrorType errorType = (InternalErrorType)reader.ReadByte();
			if ((errorType & InternalErrorType.NameWasSerialized) != 0)
			{
				intName = reader.ReadString();
				errorType ^= InternalErrorType.NameWasSerialized;
			}
			List<ErrorBoardEntry> list = new List<ErrorBoardEntry>();
			reader.ReadObjectList(list, delegate(EnhancedBinaryReader innerReader, out ErrorBoardEntry newObject)
			{
				newObject = new Entry(innerReader, solution);
				newObject.SetSerializedInfoFromErrorBoard(intName, errorType);
			});
			EntryKey key = new EntryKey(errorType, list[0].IntName);
			_errorEntries.Add(key, list);
		}
	}

	void IBinarySerializable.Serialize(EnhancedBinaryWriter writer)
	{
		writer.VersionTable[VersionTableEntryId.ErrorBoard] = 1;
		writer.WriteCompressedInt(_errorEntries.Count);
		foreach (KeyValuePair<EntryKey, List<ErrorBoardEntry>> errorEntry in _errorEntries)
		{
			errorEntry.Key.Serialize(writer, errorEntry.Value[0].NameNeedsToBeSerialized);
			writer.WriteObjectList(errorEntry.Value);
		}
	}

	internal void FinishDeserialization(Document document)
	{
		_document = document;
		ConvertTokensToNodesInErrorsCollection();
	}

	internal void ConvertNodesToTokensInErrorsCollection()
	{
		int num = 0;
		XmlDocument mainXml = _document.MainXml;
		InfoPathXmlDocument.OrderedWalk(mainXml, InfoPathXmlDocument.Root.Visit, InfoPathXmlDocument.UnspecifiedDefaultAttrs.Visit, delegate(int pos, XPathNavigator nav)
		{
			IInfoPathNodeMetadata infoPathNodeMetadata2 = (IInfoPathNodeMetadata)nav;
			if (infoPathNodeMetadata2.Exists)
			{
				if (infoPathNodeMetadata2.Metadata.HasErrorBoardNodeTokens)
				{
					infoPathNodeMetadata2.Metadata.ErrorBoardNodeTokens.Clear();
				}
				if (infoPathNodeMetadata2.Metadata.HasErrorBoardSiteTokens)
				{
					infoPathNodeMetadata2.Metadata.ErrorBoardSiteTokens.Clear();
				}
			}
			return true;
		});
		IEnumerator enumerator = _errorEntries.Values.GetEnumerator();
		enumerator.Reset();
		while (enumerator.MoveNext())
		{
			List<ErrorBoardEntry> list = (List<ErrorBoardEntry>)enumerator.Current;
			for (int num2 = 0; num2 < list.Count; num2++)
			{
				ErrorBoardEntry errorBoardEntry = list[num2];
				num++;
				int num3 = num;
				IInfoPathNodeMetadata infoPathNodeMetadata = (IInfoPathNodeMetadata)((FormError)errorBoardEntry).Site;
				infoPathNodeMetadata.Metadata.ErrorBoardNodeTokens.Add(num3);
				errorBoardEntry.NodePositionToken = num3;
				if (errorBoardEntry.SiteNode != null)
				{
					num++;
					int num4 = num;
					infoPathNodeMetadata = (IInfoPathNodeMetadata)errorBoardEntry.SiteNode;
					infoPathNodeMetadata.Metadata.ErrorBoardSiteTokens.Add(num4);
					errorBoardEntry.SitePositionToken = num4;
				}
			}
		}
	}

	internal void ConvertTokensToNodesInErrorsCollection()
	{
		if (!_initedFromSessionState)
		{
			return;
		}
		XmlDocument mainXml = _document.MainXml;
		Dictionary<int, XPathNavigator> tokenResolver = new Dictionary<int, XPathNavigator>();
		InfoPathXmlDocument.OrderedWalk(mainXml, InfoPathXmlDocument.Root.Visit, InfoPathXmlDocument.UnspecifiedDefaultAttrs.Visit, delegate(int pos, XPathNavigator nav)
		{
			IInfoPathNodeMetadata infoPathNodeMetadata = (IInfoPathNodeMetadata)nav;
			if (infoPathNodeMetadata.Exists)
			{
				if (infoPathNodeMetadata.Metadata.HasErrorBoardNodeTokens)
				{
					foreach (int errorBoardNodeToken in infoPathNodeMetadata.Metadata.ErrorBoardNodeTokens)
					{
						tokenResolver.Add(errorBoardNodeToken, nav.Clone());
					}
				}
				if (infoPathNodeMetadata.Metadata.HasErrorBoardSiteTokens)
				{
					foreach (int errorBoardSiteToken in infoPathNodeMetadata.Metadata.ErrorBoardSiteTokens)
					{
						tokenResolver.Add(errorBoardSiteToken, nav.Clone());
					}
				}
			}
			return true;
		});
		IEnumerator enumerator = _errorEntries.Values.GetEnumerator();
		enumerator.Reset();
		while (enumerator.MoveNext())
		{
			List<ErrorBoardEntry> list = (List<ErrorBoardEntry>)enumerator.Current;
			for (int num = 0; num < list.Count; num++)
			{
				ErrorBoardEntry errorBoardEntry = list[num];
				errorBoardEntry.SetXmlNode(tokenResolver[errorBoardEntry.NodePositionToken]);
				if (errorBoardEntry.SitePositionToken != 0)
				{
					errorBoardEntry.SiteNode = tokenResolver[errorBoardEntry.SitePositionToken];
				}
				errorBoardEntry.NodePositionToken = 0;
				errorBoardEntry.SitePositionToken = 0;
			}
		}
	}

	internal bool HasPendingSchemaValidationError(XPathNavigator node)
	{
		foreach (List<ErrorBoardEntry> value in _errorEntriesPendingAddition.Values)
		{
			foreach (ErrorBoardEntry item in value)
			{
				if (item.InternalErrorType == InternalErrorType.SchemaValidation && ((FormError)item).Site.IsSamePosition(node))
				{
					return true;
				}
			}
		}
		return false;
	}

	internal FormError AddSchemaValidationError(XPathNavigator xmlNode, InfoPathResourceManager.Ids messageId, InfoPathResourceManager.Ids detailedMessageId, string[] args)
	{
		return AddErrorPrivate(new Entry(xmlNode, messageId, detailedMessageId, args), null, putInPendingCollection: true);
	}

	internal FormError AddDeclarativeValidationError(XPathNavigator xmlNode, DeclarativeValidation.ErrorCondition errorCondition, XPathNavigator siteNode)
	{
		return AddErrorPrivate(new Entry(xmlNode, errorCondition), siteNode, putInPendingCollection: true);
	}

	internal FormError ReportError(XPathNavigator xmlNode, bool isSiteIndependent, XPathNavigator siteNode, string context, string shortErrorMessage, string detailedErrorMessage)
	{
		if (xmlNode == null)
		{
			throw new ArgumentNullException("xmlNode");
		}
		if (shortErrorMessage == null)
		{
			shortErrorMessage = string.Empty;
		}
		if (detailedErrorMessage == null)
		{
			detailedErrorMessage = string.Empty;
		}
		return AddErrorPrivate(new Entry(xmlNode, InternalErrorType.SystemGeneratedCode, shortErrorMessage, detailedErrorMessage, isSiteIndependent ? ("-SI-" + context) : context), isSiteIndependent ? null : siteNode, putInPendingCollection: false);
	}

	private void RemoveStaleEntriesFromCollection(Dictionary<EntryKey, List<ErrorBoardEntry>> collection, bool addToPendingRemoval)
	{
		InvalidateTemporaryErrorsList();
		List<EntryKey> list = null;
		IEnumerator enumerator = collection.Values.GetEnumerator();
		enumerator.Reset();
		while (enumerator.MoveNext())
		{
			List<ErrorBoardEntry> list2 = (List<ErrorBoardEntry>)enumerator.Current;
			string intName = list2[0].IntName;
			InternalErrorType internalErrorType = list2[0].InternalErrorType;
			RemoveStaleEntriesFromErrorList(list2, addToPendingRemoval);
			if (list2.Count == 0)
			{
				if (list == null)
				{
					list = new List<EntryKey>();
				}
				list.Add(new EntryKey(internalErrorType, intName));
			}
		}
		DeleteEntriesFromCollection(list, collection);
	}

	internal void RemoveStaleEntries()
	{
		RemoveStaleEntriesFromCollection(_errorEntries, addToPendingRemoval: true);
		RemoveStaleEntriesFromCollection(_errorEntriesPendingAddition, addToPendingRemoval: false);
	}

	internal void RemoveCodeValidationErrors(XPathNavigator siteNode, string context)
	{
		RemoveAllNamedErrorsOfTypeNotSited(InternalErrorType.SystemGeneratedCode, context, addToPendingAddition: false);
		RemoveSitedErrors(context, InternalErrorType.SystemGeneratedCode, siteNode, addToPendingRemoval: false);
	}

	internal void RemoveDeclarativeValidationErrors(DeclarativeValidation.ErrorCondition errorCondition, XPathNavigator siteNode)
	{
		RemoveSitedErrors(errorCondition.Name, InternalErrorType.SystemGeneratedXsf, siteNode, addToPendingRemoval: true);
	}

	internal void RemoveSchemaValidationErrorsFromSubTree(XPathNavigator rootOfSubtree)
	{
		RemoveErrorsFromSubTree(rootOfSubtree, string.Empty, InternalErrorType.SchemaValidation);
	}

	internal void AcceptChanges()
	{
		InvalidateTemporaryErrorsList();
		IEnumerator enumerator = _errorEntriesPendingAddition.Values.GetEnumerator();
		enumerator.Reset();
		while (enumerator.MoveNext())
		{
			List<ErrorBoardEntry> list = (List<ErrorBoardEntry>)enumerator.Current;
			for (int i = 0; i < list.Count; i++)
			{
				ErrorBoardEntry errorEntry = list[i];
				AddToErrorCollection(errorEntry, _errorEntries);
			}
		}
		_errorEntriesPendingRemoval.Clear();
		_errorEntriesPendingAddition.Clear();
	}

	internal void RejectChanges()
	{
		InvalidateTemporaryErrorsList();
		IEnumerator enumerator = _errorEntriesPendingRemoval.Values.GetEnumerator();
		enumerator.Reset();
		while (enumerator.MoveNext())
		{
			List<ErrorBoardEntry> list = (List<ErrorBoardEntry>)enumerator.Current;
			for (int i = 0; i < list.Count; i++)
			{
				ErrorBoardEntry errorEntry = list[i];
				AddToErrorCollection(errorEntry, _errorEntries);
			}
		}
		_errorEntriesPendingAddition.Clear();
		_errorEntriesPendingRemoval.Clear();
	}

	public override FormError[] GetErrors(string errorName)
	{
		//IL_001e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0024: Invalid comparison between Unknown and I4
		CreateTemporaryErrorsList();
		List<ErrorBoardEntry> list = new List<ErrorBoardEntry>();
		for (int i = 0; i < _errorsListTemp.Count; i++)
		{
			ErrorBoardEntry errorBoardEntry = _errorsListTemp[i];
			if ((int)((FormError)errorBoardEntry).FormErrorType == 3 && errorBoardEntry.IntName == errorName)
			{
				list.Add(errorBoardEntry);
			}
		}
		return (FormError[])(object)list.ToArray();
	}

	public override FormError[] GetErrors(FormErrorType errorType)
	{
		//IL_001e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0023: Unknown result type (might be due to invalid IL or missing references)
		CreateTemporaryErrorsList();
		List<ErrorBoardEntry> list = new List<ErrorBoardEntry>();
		for (int i = 0; i < _errorsListTemp.Count; i++)
		{
			ErrorBoardEntry errorBoardEntry = _errorsListTemp[i];
			if (((FormError)errorBoardEntry).FormErrorType == errorType)
			{
				list.Add(errorBoardEntry);
			}
		}
		return (FormError[])(object)list.ToArray();
	}

	public override FormError Add(XPathNavigator xmlNode, string name, string errorMessage)
	{
		InvalidateTemporaryErrorsList();
		if (name == null || name.Length == 0)
		{
			throw OMExceptionManager.CreateOMArgumentException("name");
		}
		return AddErrorPrivate(new Entry(XPathNavigatorHost.UnWrap(xmlNode), InternalErrorType.UserDefined, errorMessage, string.Empty, name), null, putInPendingCollection: false);
	}

	public override FormError Add(XPathNavigator xmlNode, string name, string errorMessage, string errorMessageDetails)
	{
		InvalidateTemporaryErrorsList();
		if (name == null || name.Length == 0)
		{
			throw OMExceptionManager.CreateOMArgumentException("name");
		}
		return AddErrorPrivate(new Entry(XPathNavigatorHost.UnWrap(xmlNode), InternalErrorType.UserDefined, errorMessage, errorMessageDetails, name), null, putInPendingCollection: false);
	}

	public override FormError Add(XPathNavigator xmlNode, string name, string errorMessage, string errorMessageDetails, int errorCode)
	{
		throw new NotImplementedException();
	}

	public override FormError Add(XPathNavigator xmlNode, string name, string errorMessage, string errorMessageDetails, int errorCode, ErrorMode errorMode)
	{
		throw new NotImplementedException();
	}

	public override void Delete(FormError err)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Invalid comparison between Unknown and I4
		if ((int)err.FormErrorType != 3)
		{
			throw OMExceptionManager.CreateErrorBoardRemoveException();
		}
		InvalidateTemporaryErrorsList();
		bool entryFoundInCollection = false;
		List<EntryKey> deleteEntryKeys = null;
		ErrorBoardEntry entry = (ErrorBoardEntry)(object)err;
		DeleteErrorFromErrorCollection(entry, _errorEntries, addToPendingRemovalCollection: false, out entryFoundInCollection, out deleteEntryKeys);
		DeleteEntriesFromCollection(deleteEntryKeys, _errorEntries);
		if (!entryFoundInCollection)
		{
			deleteEntryKeys = null;
			entryFoundInCollection = false;
			DeleteErrorFromErrorCollection(entry, _errorEntriesPendingAddition, addToPendingRemovalCollection: false, out entryFoundInCollection, out deleteEntryKeys);
			DeleteEntriesFromCollection(deleteEntryKeys, _errorEntriesPendingAddition);
			if (!entryFoundInCollection && !entryFoundInCollection)
			{
				throw OMExceptionManager.CreateNotInCollectionException();
			}
		}
	}

	public override void Delete(string name)
	{
		if (name == null || name.Length == 0)
		{
			throw OMExceptionManager.CreateOMArgumentException("name");
		}
		if (!IsErrorRecorded(InternalErrorType.UserDefined, name))
		{
			if (IsErrorRecorded(InternalErrorType.SchemaValidation, name) || IsErrorRecorded(InternalErrorType.SystemGeneratedCode, name) || IsErrorRecorded(InternalErrorType.SystemGeneratedXsf, name))
			{
				throw OMExceptionManager.CreateErrorBoardRemoveException();
			}
			throw OMExceptionManager.CreateNotInCollectionException();
		}
		RemoveAllNamedErrorsOfType(InternalErrorType.UserDefined, name, _errorEntries, addToPendingAddition: false);
		RemoveAllNamedErrorsOfType(InternalErrorType.UserDefined, name, _errorEntriesPendingAddition, addToPendingAddition: false);
	}

	private bool IsErrorRecorded(InternalErrorType errorType, string name)
	{
		EntryKey key = new EntryKey(errorType, name);
		if (!_errorEntries.ContainsKey(key))
		{
			return _errorEntriesPendingAddition.ContainsKey(key);
		}
		return true;
	}

	public override void DeleteAll()
	{
		InvalidateTemporaryErrorsList();
		_errorEntries.Clear();
		_errorEntriesPendingAddition.Clear();
		_errorEntriesPendingRemoval.Clear();
	}

	public override IEnumerator GetEnumerator()
	{
		CreateTemporaryErrorsList();
		return _errorsListTemp.GetEnumerator();
	}
}
