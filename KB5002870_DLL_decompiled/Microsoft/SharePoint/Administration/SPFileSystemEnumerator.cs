using System;
using System.Collections;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Runtime.Serialization;
using System.Xml.Linq;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.Administration;

internal class SPFileSystemEnumerator : ISPFileSystemEnumerator, IEnumerator<SPFileSystemEnumerator.SPFileSlimToProcess>, IDisposable, IEnumerator
{
	[Serializable]
	internal class State
	{
		private const string FoldersNodeName = "Folders";

		private const string FolderNodeName = "F";

		private const string FileSlimsNodeName = "Files";

		private const string FileSlimNodeName = "F";

		private const string DocsNodeName = "Docs";

		private const string DocNodeName = "D";

		private const string VersionNodeName = "Version";

		private const string VersionIdAttrName = "ID";

		private const string Version = "1";

		private Stack<SPFolderToProcess> m_folderPageStack = new Stack<SPFolderToProcess>();

		private SortedSet<SPDocToProcess> m_docsToProcess = new SortedSet<SPDocToProcess>(new SPDocToProcessComparer());

		private List<SPFileSlimToProcess> m_fileSlimSet = new List<SPFileSlimToProcess>();

		internal Stack<SPFolderToProcess> FolderEnumStack => m_folderPageStack;

		internal SortedSet<SPDocToProcess> DocsSet => m_docsToProcess;

		internal List<SPFileSlimToProcess> FileSlimSet => m_fileSlimSet;

		internal static State DeserializeFrom(XElement parentNode)
		{
			if (parentNode == null)
			{
				SPUtility.ThrowArgumentExceptionWithTraceTag(7120192u, ULSCat.msoulscat_WSS_Files, "parentNode", typeof(ArgumentNullException));
			}
			State state = new State();
			XElement xElement = parentNode.Elements("Version").Where(delegate(XElement elem)
			{
				XAttribute xAttribute = elem.Attribute("ID");
				return xAttribute != null && xAttribute.Value == "1";
			}).FirstOrDefault();
			if (xElement == null)
			{
				SPUtility.ThrowArgumentExceptionWithTraceTag(7120193u, ULSCat.msoulscat_WSS_Files, "parentNode", null, "VersionNode is missing", typeof(ArgumentException));
			}
			XElement xElement2 = xElement.Element("Folders");
			foreach (XElement item4 in xElement2.Elements().Reverse())
			{
				SPFolderToProcess item = SPFolderToProcess.DeserializeFrom(item4);
				state.FolderEnumStack.Push(item);
			}
			XElement xElement3 = xElement.Element("Files");
			foreach (XElement item5 in xElement3.Elements())
			{
				SPFileSlimToProcess item2 = SPFileSlimToProcess.DeserializeFrom(item5);
				state.FileSlimSet.Add(item2);
			}
			XElement xElement4 = xElement.Element("Docs");
			foreach (XElement item6 in xElement4.Elements())
			{
				SPDocToProcess item3 = SPDocToProcess.DeserializeFrom(item6);
				state.DocsSet.Add(item3);
			}
			return state;
		}

		public void SerializeTo(XElement parentNode)
		{
			if (parentNode == null)
			{
				throw new ArgumentNullException("parentNode");
			}
			XElement xElement = new XElement("Version");
			xElement.SetAttributeValue("ID", "1");
			parentNode.Add(xElement);
			XElement xElement2 = new XElement("Folders");
			foreach (SPFolderToProcess item in m_folderPageStack)
			{
				XElement xElement3 = new XElement("F");
				xElement2.Add(xElement3);
				item.SerializeTo(xElement3);
			}
			xElement.Add(xElement2);
			XElement xElement4 = new XElement("Docs");
			foreach (SPDocToProcess item2 in m_docsToProcess)
			{
				XElement xElement5 = new XElement("D");
				xElement4.Add(xElement5);
				item2.SerializeTo(xElement5);
			}
			xElement.Add(xElement4);
			XElement xElement6 = new XElement("Files");
			foreach (SPFileSlimToProcess item3 in m_fileSlimSet)
			{
				XElement xElement7 = new XElement("F");
				xElement6.Add(xElement7);
				item3.SerializeTo(xElement7);
			}
			xElement.Add(xElement6);
		}
	}

	internal class SPFolderToProcess
	{
		private const string SiteIdNodeName = "S";

		private const string WebIdNodeName = "W";

		private const string FolderIdNodeName = "D";

		private const string LastDocIdNodeName = "L";

		private Guid m_siteId;

		private Guid m_webId;

		private Guid m_folderId;

		private Guid m_lastDocId;

		internal Guid SiteId => m_siteId;

		internal Guid WebId => m_webId;

		internal Guid FolderId => m_folderId;

		internal Guid LastDocIdProcessed
		{
			get
			{
				return m_lastDocId;
			}
			set
			{
				m_lastDocId = value;
			}
		}

		public SPFolderToProcess(Guid siteId, Guid webId, Guid folderId, Guid lastDocIdProcessed)
		{
			if (siteId == Guid.Empty)
			{
				SPUtility.ThrowArgumentExceptionWithTraceTag(7120194u, ULSCat.msoulscat_WSS_Files, "siteId", typeof(ArgumentNullException));
			}
			if (webId == Guid.Empty)
			{
				SPUtility.ThrowArgumentExceptionWithTraceTag(7120195u, ULSCat.msoulscat_WSS_Files, "webId", typeof(ArgumentNullException));
			}
			if (folderId == Guid.Empty)
			{
				SPUtility.ThrowArgumentExceptionWithTraceTag(7120196u, ULSCat.msoulscat_WSS_Files, "folderId", typeof(ArgumentNullException));
			}
			m_siteId = siteId;
			m_webId = webId;
			m_folderId = folderId;
			m_lastDocId = lastDocIdProcessed;
		}

		internal void SerializeTo(XElement parentNode)
		{
			if (parentNode == null)
			{
				throw new ArgumentNullException("parentNode");
			}
			parentNode.Add(new XElement("S", m_siteId));
			parentNode.Add(new XElement("W", m_webId));
			parentNode.Add(new XElement("D", m_folderId));
			if (m_lastDocId != Guid.Empty)
			{
				parentNode.Add(new XElement("L", m_lastDocId));
			}
		}

		internal static SPFolderToProcess DeserializeFrom(XElement folderNode)
		{
			if (folderNode == null)
			{
				throw new ArgumentNullException("folderNode");
			}
			Guid value = Guid.Empty;
			Guid value2 = Guid.Empty;
			Guid value3 = Guid.Empty;
			Guid value4 = Guid.Empty;
			foreach (XElement item in folderNode.Elements())
			{
				StateDeserializationHelper.DeserializeOnNameMatch(item, "S", ref value);
				StateDeserializationHelper.DeserializeOnNameMatch(item, "W", ref value2);
				StateDeserializationHelper.DeserializeOnNameMatch(item, "D", ref value3);
				StateDeserializationHelper.DeserializeOnNameMatch(item, "L", ref value4);
			}
			return new SPFolderToProcess(value, value2, value3, value4);
		}
	}

	internal class SPDocToProcess
	{
		private const string SiteIdNodeName = "S";

		private const string WebIdNodeName = "W";

		private const string DocIdNodeName = "D";

		private const string UrlNodeName = "U";

		private Guid m_siteId;

		private Guid m_webId;

		private Guid m_docId;

		private string m_serverRelativeUrl;

		internal Guid SiteId => m_siteId;

		internal Guid WebId => m_webId;

		internal Guid DocId => m_docId;

		internal string ServerRelativeUrl => m_serverRelativeUrl;

		internal SPDocToProcess(Guid siteId, Guid webId, Guid docId, string serverRelativeUrl)
		{
			if (siteId == Guid.Empty)
			{
				SPUtility.ThrowArgumentExceptionWithTraceTag(7120197u, ULSCat.msoulscat_WSS_Files, "siteId", typeof(ArgumentNullException));
			}
			if (webId == Guid.Empty)
			{
				SPUtility.ThrowArgumentExceptionWithTraceTag(7120198u, ULSCat.msoulscat_WSS_Files, "webId", typeof(ArgumentNullException));
			}
			if (docId == Guid.Empty)
			{
				SPUtility.ThrowArgumentExceptionWithTraceTag(7120199u, ULSCat.msoulscat_WSS_Files, "docId", typeof(ArgumentNullException));
			}
			m_siteId = siteId;
			m_webId = webId;
			m_docId = docId;
			m_serverRelativeUrl = serverRelativeUrl;
		}

		internal void SerializeTo(XElement parentNode)
		{
			if (parentNode == null)
			{
				throw new SerializationException();
			}
			parentNode.Add(new XElement("S", m_siteId));
			parentNode.Add(new XElement("W", m_webId));
			parentNode.Add(new XElement("D", m_docId));
			if (!string.IsNullOrEmpty(m_serverRelativeUrl))
			{
				parentNode.Add(new XElement("U", m_serverRelativeUrl));
			}
		}

		internal static SPDocToProcess DeserializeFrom(XElement docNode)
		{
			if (docNode == null)
			{
				throw new SerializationException();
			}
			Guid value = Guid.Empty;
			Guid value2 = Guid.Empty;
			Guid value3 = Guid.Empty;
			string value4 = null;
			foreach (XElement item in docNode.Elements())
			{
				StateDeserializationHelper.DeserializeOnNameMatch(item, "S", ref value);
				StateDeserializationHelper.DeserializeOnNameMatch(item, "W", ref value2);
				StateDeserializationHelper.DeserializeOnNameMatch(item, "D", ref value3);
				StateDeserializationHelper.DeserializeOnNameMatch(item, "U", ref value4);
			}
			return new SPDocToProcess(value, value2, value3, value4);
		}
	}

	internal class SPFileSlimToProcess
	{
		private const string SiteIdNodeName = "S";

		private const string DocIdNodeName = "D";

		private const string UrlNodeName = "U";

		private const string LevelNodeName = "L";

		private const string VersionNodeName = "V";

		private Guid m_siteId;

		private Guid m_docId;

		private SPFileLevel m_level;

		private int m_histVer;

		private string m_serverRelativeUrl;

		internal Guid SiteId => m_siteId;

		internal Guid DocId => m_docId;

		internal string ServerRelativeUrl => m_serverRelativeUrl;

		internal SPFileLevel Level => m_level;

		internal int HistVer => m_histVer;

		internal SPFileSlimToProcess(Guid siteId, Guid docId, SPFileLevel level, int histVer, string serverRelativeUrl)
		{
			if (siteId == Guid.Empty)
			{
				SPUtility.ThrowArgumentExceptionWithTraceTag(7120200u, ULSCat.msoulscat_WSS_Files, "siteId", typeof(ArgumentNullException));
			}
			if (docId == Guid.Empty)
			{
				SPUtility.ThrowArgumentExceptionWithTraceTag(7120201u, ULSCat.msoulscat_WSS_Files, "docId", typeof(ArgumentNullException));
			}
			if (level == (SPFileLevel)0)
			{
				SPUtility.ThrowArgumentExceptionWithTraceTag(7120202u, ULSCat.msoulscat_WSS_Files, "level", typeof(ArgumentOutOfRangeException));
			}
			m_siteId = siteId;
			m_docId = docId;
			m_serverRelativeUrl = serverRelativeUrl;
			m_level = level;
			m_histVer = histVer;
		}

		internal void SerializeTo(XElement parentNode)
		{
			if (parentNode == null)
			{
				throw new ArgumentNullException("parentNode");
			}
			parentNode.Add(new XElement("S", m_siteId));
			parentNode.Add(new XElement("D", m_docId));
			if (!string.IsNullOrEmpty(m_serverRelativeUrl))
			{
				parentNode.Add(new XElement("U", m_serverRelativeUrl));
			}
			parentNode.Add(new XElement("L", (byte)m_level));
			parentNode.Add(new XElement("V", m_histVer));
		}

		internal static SPFileSlimToProcess DeserializeFrom(XElement parentNode)
		{
			if (parentNode == null)
			{
				throw new ArgumentNullException("parentNode");
			}
			Guid value = Guid.Empty;
			Guid value2 = Guid.Empty;
			string value3 = null;
			byte value4 = 0;
			int value5 = 0;
			foreach (XElement item in parentNode.Elements())
			{
				StateDeserializationHelper.DeserializeOnNameMatch(item, "S", ref value);
				StateDeserializationHelper.DeserializeOnNameMatch(item, "D", ref value2);
				StateDeserializationHelper.DeserializeOnNameMatch(item, "U", ref value3);
				StateDeserializationHelper.DeserializeOnNameMatch(item, "L", ref value4);
				StateDeserializationHelper.DeserializeOnNameMatch(item, "V", ref value5);
			}
			return new SPFileSlimToProcess(value, value2, (SPFileLevel)value4, value5, value3);
		}
	}

	internal static class StateDeserializationHelper
	{
		internal static void DeserializeOnNameMatch(XElement node, string nameToMatch, ref Guid value)
		{
			if (node.Name.LocalName.Equals(nameToMatch))
			{
				value = new Guid(node.Value);
			}
		}

		internal static void DeserializeOnNameMatch(XElement node, string nameToMatch, ref string value)
		{
			if (node.Name.LocalName.Equals(nameToMatch))
			{
				value = node.Value;
			}
		}

		internal static void DeserializeOnNameMatch(XElement node, string nameToMatch, ref byte value)
		{
			if (node.Name.LocalName.Equals(nameToMatch))
			{
				value = byte.Parse(node.Value, CultureInfo.InvariantCulture);
			}
		}

		internal static void DeserializeOnNameMatch(XElement node, string nameToMatch, ref int value)
		{
			if (node.Name.LocalName.Equals(nameToMatch))
			{
				value = int.Parse(node.Value, CultureInfo.InvariantCulture);
			}
		}
	}

	internal class SPDocToProcessComparer : Comparer<SPDocToProcess>
	{
		public override int Compare(SPDocToProcess doc1, SPDocToProcess doc2)
		{
			int num = doc1.SiteId.CompareTo(doc2.SiteId);
			if (num != 0)
			{
				return num;
			}
			num = doc1.WebId.CompareTo(doc2.WebId);
			if (num != 0)
			{
				return num;
			}
			return doc1.DocId.CompareTo(doc2.DocId);
		}
	}

	private State m_state;

	private bool m_isValidIndex;

	private ISPFileSystemEnumeratorHost m_host;

	private SPContentDatabase m_database;

	public SPFileSlimToProcess Current
	{
		get
		{
			if (!m_isValidIndex || !HasMoreWork)
			{
				return null;
			}
			return GetCurrent();
		}
	}

	object IEnumerator.Current => GetCurrent();

	private bool HasMoreWork
	{
		get
		{
			if (m_state.FileSlimSet.Count == 0 && m_state.FolderEnumStack.Count == 0)
			{
				return m_state.DocsSet.Count != 0;
			}
			return true;
		}
	}

	internal SPFileSystemEnumerator(ISPFileSystemEnumeratorHost host, SPContentDatabase contentDatabase, Guid siteId, Guid webId, Guid docId, byte level, bool isFolder)
	{
		State state = new State();
		if (isFolder)
		{
			state.FolderEnumStack.Push(new SPFolderToProcess(siteId, webId, docId, Guid.Empty));
		}
		else if (level != 0)
		{
			state.FileSlimSet.Add(new SPFileSlimToProcess(siteId, docId, (SPFileLevel)level, 0, null));
		}
		else
		{
			state.DocsSet.Add(new SPDocToProcess(siteId, webId, docId, null));
		}
		Init(host, contentDatabase, state);
	}

	internal SPFileSystemEnumerator(ISPFileSystemEnumeratorHost host, SPContentDatabase contentDatabase, XElement serializedStateNode)
	{
		State state = State.DeserializeFrom(serializedStateNode);
		Init(host, contentDatabase, state);
	}

	private void Init(ISPFileSystemEnumeratorHost host, SPContentDatabase contentDatabase, State state)
	{
		if (host == null)
		{
			SPUtility.ThrowArgumentExceptionWithTraceTag(7120160u, ULSCat.msoulscat_WSS_Files, "host", typeof(ArgumentNullException));
		}
		if (contentDatabase == null)
		{
			SPUtility.ThrowArgumentExceptionWithTraceTag(7120161u, ULSCat.msoulscat_WSS_Files, "contentDatabase", typeof(ArgumentNullException));
		}
		if (state == null)
		{
			SPUtility.ThrowArgumentExceptionWithTraceTag(7120162u, ULSCat.msoulscat_WSS_Files, "state", typeof(ArgumentNullException));
		}
		m_host = host;
		m_database = contentDatabase;
		m_state = state;
		m_isValidIndex = false;
	}

	public bool MoveNext()
	{
		if (!m_isValidIndex)
		{
			m_isValidIndex = true;
		}
		else
		{
			PurgeTopFileSlim();
		}
		return GetCurrent() != null;
	}

	public void Reset()
	{
		throw new NotSupportedException();
	}

	public void Dispose()
	{
	}

	public void SerializeStateTo(XElement parentNode)
	{
		m_state.SerializeTo(parentNode);
	}

	private SPFileSlimToProcess GetCurrent()
	{
		if (!HasMoreWork)
		{
			return null;
		}
		while (HasMoreWork)
		{
			if (m_state.FileSlimSet.Count > 0)
			{
				return m_state.FileSlimSet[0];
			}
			if (m_state.DocsSet.Count > 0)
			{
				FetchNextDoc();
			}
			else if (m_state.FolderEnumStack.Count > 0)
			{
				FetchNextFolderBatch();
			}
		}
		return null;
	}

	private void FetchNextFolderBatch()
	{
		SPFolderToProcess sPFolderToProcess = m_state.FolderEnumStack.Pop();
		Guid lastDocId = sPFolderToProcess.LastDocIdProcessed;
		List<SPFolderToProcess> folders = null;
		List<SPDocToProcess> files = null;
		bool flag = false;
		try
		{
			flag = m_host.EnumerateFolder(m_database, sPFolderToProcess.SiteId, sPFolderToProcess.FolderId, ref lastDocId, out files, out folders);
		}
		catch (Exception ex)
		{
			ULS.SendTraceTag(7464854u, ULSCat.msoulscat_WSS_Files, ULSTraceLevel.Medium, "SPFileSystemEnumerator: Could not fetch the subfolders and files. [DocId:{0}] [SiteId:{1}] [LastDocId:{2}] [Exception:{3}]. Ignore and continue.", sPFolderToProcess.FolderId, sPFolderToProcess.SiteId, lastDocId, ex.ToString());
		}
		if (folders != null)
		{
			foreach (SPFolderToProcess item in folders)
			{
				m_state.FolderEnumStack.Push(item);
			}
		}
		if (files != null)
		{
			foreach (SPDocToProcess item2 in files)
			{
				m_state.DocsSet.Add(item2);
			}
		}
		if (flag)
		{
			sPFolderToProcess.LastDocIdProcessed = lastDocId;
			m_state.FolderEnumStack.Push(sPFolderToProcess);
		}
	}

	private void FetchNextDoc()
	{
		SPDocToProcess min = m_state.DocsSet.Min;
		m_state.DocsSet.Remove(min);
		List<SPFileSlimToProcess> list = null;
		try
		{
			list = m_host.EnumerateCurrentStreams(m_database, min.SiteId, min.DocId);
		}
		catch (Exception ex)
		{
			ULS.SendTraceTag(7464855u, ULSCat.msoulscat_WSS_Files, ULSTraceLevel.Medium, "SPFileSystemEnumerator: Could not fetch the streams for file. [DocId:{0}] [SiteId:{1}] [Exception:{2}]. Ignore and continue.", min.DocId, min.SiteId, ex.ToString());
		}
		if (list == null || list.Count == 0)
		{
			ULS.SendTraceTag(7120163u, ULSCat.msoulscat_WSS_Files, ULSTraceLevel.Medium, "SPFileSystemEnumerator: The file has been deleted or processed after queueing for enumeration. [DocId:{0}] [SiteId:{1}].", min.DocId, min.SiteId);
			return;
		}
		foreach (SPFileSlimToProcess item in list)
		{
			m_state.FileSlimSet.Add(item);
		}
	}

	private void PurgeTopFileSlim()
	{
		if (m_state.FileSlimSet.Count > 0)
		{
			m_state.FileSlimSet.RemoveAt(0);
		}
	}
}
