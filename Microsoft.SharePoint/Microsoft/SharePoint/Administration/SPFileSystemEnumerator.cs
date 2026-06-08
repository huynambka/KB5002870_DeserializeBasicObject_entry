using System;
using System.Collections;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Runtime.Serialization;
using System.Xml.Linq;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.Administration
{
	// Token: 0x020008D1 RID: 2257
	internal class SPFileSystemEnumerator : ISPFileSystemEnumerator, IEnumerator<SPFileSystemEnumerator.SPFileSlimToProcess>, IDisposable, IEnumerator
	{
		// Token: 0x06005D84 RID: 23940 RVA: 0x002CAEDC File Offset: 0x002C90DC
		internal SPFileSystemEnumerator(ISPFileSystemEnumeratorHost host, SPContentDatabase contentDatabase, Guid siteId, Guid webId, Guid docId, byte level, bool isFolder)
		{
			SPFileSystemEnumerator.State state = new SPFileSystemEnumerator.State();
			if (isFolder)
			{
				state.FolderEnumStack.Push(new SPFileSystemEnumerator.SPFolderToProcess(siteId, webId, docId, Guid.Empty));
			}
			else if (level != 0)
			{
				state.FileSlimSet.Add(new SPFileSystemEnumerator.SPFileSlimToProcess(siteId, docId, (SPFileLevel)level, 0, null));
			}
			else
			{
				state.DocsSet.Add(new SPFileSystemEnumerator.SPDocToProcess(siteId, webId, docId, null));
			}
			this.Init(host, contentDatabase, state);
		}

		// Token: 0x06005D85 RID: 23941 RVA: 0x002CAF54 File Offset: 0x002C9154
		internal SPFileSystemEnumerator(ISPFileSystemEnumeratorHost host, SPContentDatabase contentDatabase, XElement serializedStateNode)
		{
			SPFileSystemEnumerator.State state = SPFileSystemEnumerator.State.DeserializeFrom(serializedStateNode);
			this.Init(host, contentDatabase, state);
		}

		// Token: 0x06005D86 RID: 23942 RVA: 0x002CAF78 File Offset: 0x002C9178
		private void Init(ISPFileSystemEnumeratorHost host, SPContentDatabase contentDatabase, SPFileSystemEnumerator.State state)
		{
			if (host == null)
			{
				SPUtility.ThrowArgumentExceptionWithTraceTag(7120160U, ULSCat.msoulscat_WSS_Files, "host", typeof(ArgumentNullException));
			}
			if (contentDatabase == null)
			{
				SPUtility.ThrowArgumentExceptionWithTraceTag(7120161U, ULSCat.msoulscat_WSS_Files, "contentDatabase", typeof(ArgumentNullException));
			}
			if (state == null)
			{
				SPUtility.ThrowArgumentExceptionWithTraceTag(7120162U, ULSCat.msoulscat_WSS_Files, "state", typeof(ArgumentNullException));
			}
			this.m_host = host;
			this.m_database = contentDatabase;
			this.m_state = state;
			this.m_isValidIndex = false;
		}

		// Token: 0x17001A2A RID: 6698
		// (get) Token: 0x06005D87 RID: 23943 RVA: 0x002CB00A File Offset: 0x002C920A
		public SPFileSystemEnumerator.SPFileSlimToProcess Current
		{
			get
			{
				if (!this.m_isValidIndex || !this.HasMoreWork)
				{
					return null;
				}
				return this.GetCurrent();
			}
		}

		// Token: 0x17001A2B RID: 6699
		// (get) Token: 0x06005D88 RID: 23944 RVA: 0x002CB024 File Offset: 0x002C9224
		object IEnumerator.Current
		{
			get
			{
				return this.GetCurrent();
			}
		}

		// Token: 0x06005D89 RID: 23945 RVA: 0x002CB02C File Offset: 0x002C922C
		public bool MoveNext()
		{
			if (!this.m_isValidIndex)
			{
				this.m_isValidIndex = true;
			}
			else
			{
				this.PurgeTopFileSlim();
			}
			return this.GetCurrent() != null;
		}

		// Token: 0x06005D8A RID: 23946 RVA: 0x002CB051 File Offset: 0x002C9251
		public void Reset()
		{
			throw new NotSupportedException();
		}

		// Token: 0x06005D8B RID: 23947 RVA: 0x002CB058 File Offset: 0x002C9258
		public void Dispose()
		{
		}

		// Token: 0x06005D8C RID: 23948 RVA: 0x002CB05A File Offset: 0x002C925A
		public void SerializeStateTo(XElement parentNode)
		{
			this.m_state.SerializeTo(parentNode);
		}

		// Token: 0x17001A2C RID: 6700
		// (get) Token: 0x06005D8D RID: 23949 RVA: 0x002CB068 File Offset: 0x002C9268
		private bool HasMoreWork
		{
			get
			{
				return this.m_state.FileSlimSet.Count != 0 || this.m_state.FolderEnumStack.Count != 0 || this.m_state.DocsSet.Count != 0;
			}
		}

		// Token: 0x06005D8E RID: 23950 RVA: 0x002CB0A8 File Offset: 0x002C92A8
		private SPFileSystemEnumerator.SPFileSlimToProcess GetCurrent()
		{
			if (!this.HasMoreWork)
			{
				return null;
			}
			while (this.HasMoreWork)
			{
				if (this.m_state.FileSlimSet.Count > 0)
				{
					return this.m_state.FileSlimSet[0];
				}
				if (this.m_state.DocsSet.Count > 0)
				{
					this.FetchNextDoc();
				}
				else if (this.m_state.FolderEnumStack.Count > 0)
				{
					this.FetchNextFolderBatch();
				}
			}
			return null;
		}

		// Token: 0x06005D8F RID: 23951 RVA: 0x002CB124 File Offset: 0x002C9324
		private void FetchNextFolderBatch()
		{
			SPFileSystemEnumerator.SPFolderToProcess spfolderToProcess = this.m_state.FolderEnumStack.Pop();
			Guid lastDocIdProcessed = spfolderToProcess.LastDocIdProcessed;
			List<SPFileSystemEnumerator.SPFolderToProcess> list = null;
			List<SPFileSystemEnumerator.SPDocToProcess> list2 = null;
			bool flag = false;
			try
			{
				flag = this.m_host.EnumerateFolder(this.m_database, spfolderToProcess.SiteId, spfolderToProcess.FolderId, ref lastDocIdProcessed, out list2, out list);
			}
			catch (Exception ex)
			{
				ULS.SendTraceTag(7464854U, ULSCat.msoulscat_WSS_Files, ULSTraceLevel.Medium, "SPFileSystemEnumerator: Could not fetch the subfolders and files. [DocId:{0}] [SiteId:{1}] [LastDocId:{2}] [Exception:{3}]. Ignore and continue.", new object[]
				{
					spfolderToProcess.FolderId,
					spfolderToProcess.SiteId,
					lastDocIdProcessed,
					ex.ToString()
				});
			}
			if (list != null)
			{
				foreach (SPFileSystemEnumerator.SPFolderToProcess spfolderToProcess2 in list)
				{
					this.m_state.FolderEnumStack.Push(spfolderToProcess2);
				}
			}
			if (list2 != null)
			{
				foreach (SPFileSystemEnumerator.SPDocToProcess spdocToProcess in list2)
				{
					this.m_state.DocsSet.Add(spdocToProcess);
				}
			}
			if (flag)
			{
				spfolderToProcess.LastDocIdProcessed = lastDocIdProcessed;
				this.m_state.FolderEnumStack.Push(spfolderToProcess);
			}
		}

		// Token: 0x06005D90 RID: 23952 RVA: 0x002CB298 File Offset: 0x002C9498
		private void FetchNextDoc()
		{
			SPFileSystemEnumerator.SPDocToProcess min = this.m_state.DocsSet.Min;
			this.m_state.DocsSet.Remove(min);
			List<SPFileSystemEnumerator.SPFileSlimToProcess> list = null;
			try
			{
				list = this.m_host.EnumerateCurrentStreams(this.m_database, min.SiteId, min.DocId);
			}
			catch (Exception ex)
			{
				ULS.SendTraceTag(7464855U, ULSCat.msoulscat_WSS_Files, ULSTraceLevel.Medium, "SPFileSystemEnumerator: Could not fetch the streams for file. [DocId:{0}] [SiteId:{1}] [Exception:{2}]. Ignore and continue.", new object[]
				{
					min.DocId,
					min.SiteId,
					ex.ToString()
				});
			}
			if (list == null || list.Count == 0)
			{
				ULS.SendTraceTag(7120163U, ULSCat.msoulscat_WSS_Files, ULSTraceLevel.Medium, "SPFileSystemEnumerator: The file has been deleted or processed after queueing for enumeration. [DocId:{0}] [SiteId:{1}].", new object[] { min.DocId, min.SiteId });
				return;
			}
			foreach (SPFileSystemEnumerator.SPFileSlimToProcess spfileSlimToProcess in list)
			{
				this.m_state.FileSlimSet.Add(spfileSlimToProcess);
			}
		}

		// Token: 0x06005D91 RID: 23953 RVA: 0x002CB3D8 File Offset: 0x002C95D8
		private void PurgeTopFileSlim()
		{
			if (this.m_state.FileSlimSet.Count > 0)
			{
				this.m_state.FileSlimSet.RemoveAt(0);
			}
		}

		// Token: 0x04003874 RID: 14452
		private SPFileSystemEnumerator.State m_state;

		// Token: 0x04003875 RID: 14453
		private bool m_isValidIndex;

		// Token: 0x04003876 RID: 14454
		private ISPFileSystemEnumeratorHost m_host;

		// Token: 0x04003877 RID: 14455
		private SPContentDatabase m_database;

		// Token: 0x020008D2 RID: 2258
		[Serializable]
		internal class State
		{
			// Token: 0x17001A2D RID: 6701
			// (get) Token: 0x06005D92 RID: 23954 RVA: 0x002CB3FE File Offset: 0x002C95FE
			internal Stack<SPFileSystemEnumerator.SPFolderToProcess> FolderEnumStack
			{
				get
				{
					return this.m_folderPageStack;
				}
			}

			// Token: 0x17001A2E RID: 6702
			// (get) Token: 0x06005D93 RID: 23955 RVA: 0x002CB406 File Offset: 0x002C9606
			internal SortedSet<SPFileSystemEnumerator.SPDocToProcess> DocsSet
			{
				get
				{
					return this.m_docsToProcess;
				}
			}

			// Token: 0x17001A2F RID: 6703
			// (get) Token: 0x06005D94 RID: 23956 RVA: 0x002CB40E File Offset: 0x002C960E
			internal List<SPFileSystemEnumerator.SPFileSlimToProcess> FileSlimSet
			{
				get
				{
					return this.m_fileSlimSet;
				}
			}

			// Token: 0x06005D95 RID: 23957 RVA: 0x002CB44C File Offset: 0x002C964C
			internal static SPFileSystemEnumerator.State DeserializeFrom(XElement parentNode)
			{
				if (parentNode == null)
				{
					SPUtility.ThrowArgumentExceptionWithTraceTag(7120192U, ULSCat.msoulscat_WSS_Files, "parentNode", typeof(ArgumentNullException));
				}
				SPFileSystemEnumerator.State state = new SPFileSystemEnumerator.State();
				XElement xelement = parentNode.Elements("Version").Where<XElement>(delegate(XElement elem)
				{
					XAttribute xattribute = elem.Attribute("ID");
					return xattribute != null && xattribute.Value == "1";
				}).FirstOrDefault<XElement>();
				if (xelement == null)
				{
					SPUtility.ThrowArgumentExceptionWithTraceTag(7120193U, ULSCat.msoulscat_WSS_Files, "parentNode", null, "VersionNode is missing", typeof(ArgumentException));
				}
				XElement xelement2 = xelement.Element("Folders");
				foreach (XElement xelement3 in xelement2.Elements().Reverse<XElement>())
				{
					SPFileSystemEnumerator.SPFolderToProcess spfolderToProcess = SPFileSystemEnumerator.SPFolderToProcess.DeserializeFrom(xelement3);
					state.FolderEnumStack.Push(spfolderToProcess);
				}
				XElement xelement4 = xelement.Element("Files");
				foreach (XElement xelement5 in xelement4.Elements())
				{
					SPFileSystemEnumerator.SPFileSlimToProcess spfileSlimToProcess = SPFileSystemEnumerator.SPFileSlimToProcess.DeserializeFrom(xelement5);
					state.FileSlimSet.Add(spfileSlimToProcess);
				}
				XElement xelement6 = xelement.Element("Docs");
				foreach (XElement xelement7 in xelement6.Elements())
				{
					SPFileSystemEnumerator.SPDocToProcess spdocToProcess = SPFileSystemEnumerator.SPDocToProcess.DeserializeFrom(xelement7);
					state.DocsSet.Add(spdocToProcess);
				}
				return state;
			}

			// Token: 0x06005D96 RID: 23958 RVA: 0x002CB614 File Offset: 0x002C9814
			public void SerializeTo(XElement parentNode)
			{
				if (parentNode == null)
				{
					throw new ArgumentNullException("parentNode");
				}
				XElement xelement = new XElement("Version");
				xelement.SetAttributeValue("ID", "1");
				parentNode.Add(xelement);
				XElement xelement2 = new XElement("Folders");
				foreach (SPFileSystemEnumerator.SPFolderToProcess spfolderToProcess in this.m_folderPageStack)
				{
					XElement xelement3 = new XElement("F");
					xelement2.Add(xelement3);
					spfolderToProcess.SerializeTo(xelement3);
				}
				xelement.Add(xelement2);
				XElement xelement4 = new XElement("Docs");
				foreach (SPFileSystemEnumerator.SPDocToProcess spdocToProcess in this.m_docsToProcess)
				{
					XElement xelement5 = new XElement("D");
					xelement4.Add(xelement5);
					spdocToProcess.SerializeTo(xelement5);
				}
				xelement.Add(xelement4);
				XElement xelement6 = new XElement("Files");
				foreach (SPFileSystemEnumerator.SPFileSlimToProcess spfileSlimToProcess in this.m_fileSlimSet)
				{
					XElement xelement7 = new XElement("F");
					xelement6.Add(xelement7);
					spfileSlimToProcess.SerializeTo(xelement7);
				}
				xelement.Add(xelement6);
			}

			// Token: 0x04003878 RID: 14456
			private const string FoldersNodeName = "Folders";

			// Token: 0x04003879 RID: 14457
			private const string FolderNodeName = "F";

			// Token: 0x0400387A RID: 14458
			private const string FileSlimsNodeName = "Files";

			// Token: 0x0400387B RID: 14459
			private const string FileSlimNodeName = "F";

			// Token: 0x0400387C RID: 14460
			private const string DocsNodeName = "Docs";

			// Token: 0x0400387D RID: 14461
			private const string DocNodeName = "D";

			// Token: 0x0400387E RID: 14462
			private const string VersionNodeName = "Version";

			// Token: 0x0400387F RID: 14463
			private const string VersionIdAttrName = "ID";

			// Token: 0x04003880 RID: 14464
			private const string Version = "1";

			// Token: 0x04003881 RID: 14465
			private Stack<SPFileSystemEnumerator.SPFolderToProcess> m_folderPageStack = new Stack<SPFileSystemEnumerator.SPFolderToProcess>();

			// Token: 0x04003882 RID: 14466
			private SortedSet<SPFileSystemEnumerator.SPDocToProcess> m_docsToProcess = new SortedSet<SPFileSystemEnumerator.SPDocToProcess>(new SPFileSystemEnumerator.SPDocToProcessComparer());

			// Token: 0x04003883 RID: 14467
			private List<SPFileSystemEnumerator.SPFileSlimToProcess> m_fileSlimSet = new List<SPFileSystemEnumerator.SPFileSlimToProcess>();
		}

		// Token: 0x020008D3 RID: 2259
		internal class SPFolderToProcess
		{
			// Token: 0x06005D99 RID: 23961 RVA: 0x002CB7F4 File Offset: 0x002C99F4
			public SPFolderToProcess(Guid siteId, Guid webId, Guid folderId, Guid lastDocIdProcessed)
			{
				if (siteId == Guid.Empty)
				{
					SPUtility.ThrowArgumentExceptionWithTraceTag(7120194U, ULSCat.msoulscat_WSS_Files, "siteId", typeof(ArgumentNullException));
				}
				if (webId == Guid.Empty)
				{
					SPUtility.ThrowArgumentExceptionWithTraceTag(7120195U, ULSCat.msoulscat_WSS_Files, "webId", typeof(ArgumentNullException));
				}
				if (folderId == Guid.Empty)
				{
					SPUtility.ThrowArgumentExceptionWithTraceTag(7120196U, ULSCat.msoulscat_WSS_Files, "folderId", typeof(ArgumentNullException));
				}
				this.m_siteId = siteId;
				this.m_webId = webId;
				this.m_folderId = folderId;
				this.m_lastDocId = lastDocIdProcessed;
			}

			// Token: 0x17001A30 RID: 6704
			// (get) Token: 0x06005D9A RID: 23962 RVA: 0x002CB8A5 File Offset: 0x002C9AA5
			internal Guid SiteId
			{
				get
				{
					return this.m_siteId;
				}
			}

			// Token: 0x17001A31 RID: 6705
			// (get) Token: 0x06005D9B RID: 23963 RVA: 0x002CB8AD File Offset: 0x002C9AAD
			internal Guid WebId
			{
				get
				{
					return this.m_webId;
				}
			}

			// Token: 0x17001A32 RID: 6706
			// (get) Token: 0x06005D9C RID: 23964 RVA: 0x002CB8B5 File Offset: 0x002C9AB5
			internal Guid FolderId
			{
				get
				{
					return this.m_folderId;
				}
			}

			// Token: 0x17001A33 RID: 6707
			// (get) Token: 0x06005D9D RID: 23965 RVA: 0x002CB8BD File Offset: 0x002C9ABD
			// (set) Token: 0x06005D9E RID: 23966 RVA: 0x002CB8C5 File Offset: 0x002C9AC5
			internal Guid LastDocIdProcessed
			{
				get
				{
					return this.m_lastDocId;
				}
				set
				{
					this.m_lastDocId = value;
				}
			}

			// Token: 0x06005D9F RID: 23967 RVA: 0x002CB8D0 File Offset: 0x002C9AD0
			internal void SerializeTo(XElement parentNode)
			{
				if (parentNode == null)
				{
					throw new ArgumentNullException("parentNode");
				}
				parentNode.Add(new XElement("S", this.m_siteId));
				parentNode.Add(new XElement("W", this.m_webId));
				parentNode.Add(new XElement("D", this.m_folderId));
				if (this.m_lastDocId != Guid.Empty)
				{
					parentNode.Add(new XElement("L", this.m_lastDocId));
				}
			}

			// Token: 0x06005DA0 RID: 23968 RVA: 0x002CB980 File Offset: 0x002C9B80
			internal static SPFileSystemEnumerator.SPFolderToProcess DeserializeFrom(XElement folderNode)
			{
				if (folderNode == null)
				{
					throw new ArgumentNullException("folderNode");
				}
				Guid empty = Guid.Empty;
				Guid empty2 = Guid.Empty;
				Guid empty3 = Guid.Empty;
				Guid empty4 = Guid.Empty;
				foreach (XElement xelement in folderNode.Elements())
				{
					SPFileSystemEnumerator.StateDeserializationHelper.DeserializeOnNameMatch(xelement, "S", ref empty);
					SPFileSystemEnumerator.StateDeserializationHelper.DeserializeOnNameMatch(xelement, "W", ref empty2);
					SPFileSystemEnumerator.StateDeserializationHelper.DeserializeOnNameMatch(xelement, "D", ref empty3);
					SPFileSystemEnumerator.StateDeserializationHelper.DeserializeOnNameMatch(xelement, "L", ref empty4);
				}
				return new SPFileSystemEnumerator.SPFolderToProcess(empty, empty2, empty3, empty4);
			}

			// Token: 0x04003885 RID: 14469
			private const string SiteIdNodeName = "S";

			// Token: 0x04003886 RID: 14470
			private const string WebIdNodeName = "W";

			// Token: 0x04003887 RID: 14471
			private const string FolderIdNodeName = "D";

			// Token: 0x04003888 RID: 14472
			private const string LastDocIdNodeName = "L";

			// Token: 0x04003889 RID: 14473
			private Guid m_siteId;

			// Token: 0x0400388A RID: 14474
			private Guid m_webId;

			// Token: 0x0400388B RID: 14475
			private Guid m_folderId;

			// Token: 0x0400388C RID: 14476
			private Guid m_lastDocId;
		}

		// Token: 0x020008D4 RID: 2260
		internal class SPDocToProcess
		{
			// Token: 0x17001A34 RID: 6708
			// (get) Token: 0x06005DA1 RID: 23969 RVA: 0x002CBA34 File Offset: 0x002C9C34
			internal Guid SiteId
			{
				get
				{
					return this.m_siteId;
				}
			}

			// Token: 0x17001A35 RID: 6709
			// (get) Token: 0x06005DA2 RID: 23970 RVA: 0x002CBA3C File Offset: 0x002C9C3C
			internal Guid WebId
			{
				get
				{
					return this.m_webId;
				}
			}

			// Token: 0x17001A36 RID: 6710
			// (get) Token: 0x06005DA3 RID: 23971 RVA: 0x002CBA44 File Offset: 0x002C9C44
			internal Guid DocId
			{
				get
				{
					return this.m_docId;
				}
			}

			// Token: 0x17001A37 RID: 6711
			// (get) Token: 0x06005DA4 RID: 23972 RVA: 0x002CBA4C File Offset: 0x002C9C4C
			internal string ServerRelativeUrl
			{
				get
				{
					return this.m_serverRelativeUrl;
				}
			}

			// Token: 0x06005DA5 RID: 23973 RVA: 0x002CBA54 File Offset: 0x002C9C54
			internal SPDocToProcess(Guid siteId, Guid webId, Guid docId, string serverRelativeUrl)
			{
				if (siteId == Guid.Empty)
				{
					SPUtility.ThrowArgumentExceptionWithTraceTag(7120197U, ULSCat.msoulscat_WSS_Files, "siteId", typeof(ArgumentNullException));
				}
				if (webId == Guid.Empty)
				{
					SPUtility.ThrowArgumentExceptionWithTraceTag(7120198U, ULSCat.msoulscat_WSS_Files, "webId", typeof(ArgumentNullException));
				}
				if (docId == Guid.Empty)
				{
					SPUtility.ThrowArgumentExceptionWithTraceTag(7120199U, ULSCat.msoulscat_WSS_Files, "docId", typeof(ArgumentNullException));
				}
				this.m_siteId = siteId;
				this.m_webId = webId;
				this.m_docId = docId;
				this.m_serverRelativeUrl = serverRelativeUrl;
			}

			// Token: 0x06005DA6 RID: 23974 RVA: 0x002CBB08 File Offset: 0x002C9D08
			internal void SerializeTo(XElement parentNode)
			{
				if (parentNode == null)
				{
					throw new SerializationException();
				}
				parentNode.Add(new XElement("S", this.m_siteId));
				parentNode.Add(new XElement("W", this.m_webId));
				parentNode.Add(new XElement("D", this.m_docId));
				if (!string.IsNullOrEmpty(this.m_serverRelativeUrl))
				{
					parentNode.Add(new XElement("U", this.m_serverRelativeUrl));
				}
			}

			// Token: 0x06005DA7 RID: 23975 RVA: 0x002CBBA8 File Offset: 0x002C9DA8
			internal static SPFileSystemEnumerator.SPDocToProcess DeserializeFrom(XElement docNode)
			{
				if (docNode == null)
				{
					throw new SerializationException();
				}
				Guid empty = Guid.Empty;
				Guid empty2 = Guid.Empty;
				Guid empty3 = Guid.Empty;
				string text = null;
				foreach (XElement xelement in docNode.Elements())
				{
					SPFileSystemEnumerator.StateDeserializationHelper.DeserializeOnNameMatch(xelement, "S", ref empty);
					SPFileSystemEnumerator.StateDeserializationHelper.DeserializeOnNameMatch(xelement, "W", ref empty2);
					SPFileSystemEnumerator.StateDeserializationHelper.DeserializeOnNameMatch(xelement, "D", ref empty3);
					SPFileSystemEnumerator.StateDeserializationHelper.DeserializeOnNameMatch(xelement, "U", ref text);
				}
				return new SPFileSystemEnumerator.SPDocToProcess(empty, empty2, empty3, text);
			}

			// Token: 0x0400388D RID: 14477
			private const string SiteIdNodeName = "S";

			// Token: 0x0400388E RID: 14478
			private const string WebIdNodeName = "W";

			// Token: 0x0400388F RID: 14479
			private const string DocIdNodeName = "D";

			// Token: 0x04003890 RID: 14480
			private const string UrlNodeName = "U";

			// Token: 0x04003891 RID: 14481
			private Guid m_siteId;

			// Token: 0x04003892 RID: 14482
			private Guid m_webId;

			// Token: 0x04003893 RID: 14483
			private Guid m_docId;

			// Token: 0x04003894 RID: 14484
			private string m_serverRelativeUrl;
		}

		// Token: 0x020008D5 RID: 2261
		internal class SPFileSlimToProcess
		{
			// Token: 0x17001A38 RID: 6712
			// (get) Token: 0x06005DA8 RID: 23976 RVA: 0x002CBC54 File Offset: 0x002C9E54
			internal Guid SiteId
			{
				get
				{
					return this.m_siteId;
				}
			}

			// Token: 0x17001A39 RID: 6713
			// (get) Token: 0x06005DA9 RID: 23977 RVA: 0x002CBC5C File Offset: 0x002C9E5C
			internal Guid DocId
			{
				get
				{
					return this.m_docId;
				}
			}

			// Token: 0x17001A3A RID: 6714
			// (get) Token: 0x06005DAA RID: 23978 RVA: 0x002CBC64 File Offset: 0x002C9E64
			internal string ServerRelativeUrl
			{
				get
				{
					return this.m_serverRelativeUrl;
				}
			}

			// Token: 0x17001A3B RID: 6715
			// (get) Token: 0x06005DAB RID: 23979 RVA: 0x002CBC6C File Offset: 0x002C9E6C
			internal SPFileLevel Level
			{
				get
				{
					return this.m_level;
				}
			}

			// Token: 0x17001A3C RID: 6716
			// (get) Token: 0x06005DAC RID: 23980 RVA: 0x002CBC74 File Offset: 0x002C9E74
			internal int HistVer
			{
				get
				{
					return this.m_histVer;
				}
			}

			// Token: 0x06005DAD RID: 23981 RVA: 0x002CBC7C File Offset: 0x002C9E7C
			internal SPFileSlimToProcess(Guid siteId, Guid docId, SPFileLevel level, int histVer, string serverRelativeUrl)
			{
				if (siteId == Guid.Empty)
				{
					SPUtility.ThrowArgumentExceptionWithTraceTag(7120200U, ULSCat.msoulscat_WSS_Files, "siteId", typeof(ArgumentNullException));
				}
				if (docId == Guid.Empty)
				{
					SPUtility.ThrowArgumentExceptionWithTraceTag(7120201U, ULSCat.msoulscat_WSS_Files, "docId", typeof(ArgumentNullException));
				}
				if (level == (SPFileLevel)0)
				{
					SPUtility.ThrowArgumentExceptionWithTraceTag(7120202U, ULSCat.msoulscat_WSS_Files, "level", typeof(ArgumentOutOfRangeException));
				}
				this.m_siteId = siteId;
				this.m_docId = docId;
				this.m_serverRelativeUrl = serverRelativeUrl;
				this.m_level = level;
				this.m_histVer = histVer;
			}

			// Token: 0x06005DAE RID: 23982 RVA: 0x002CBD2C File Offset: 0x002C9F2C
			internal void SerializeTo(XElement parentNode)
			{
				if (parentNode == null)
				{
					throw new ArgumentNullException("parentNode");
				}
				parentNode.Add(new XElement("S", this.m_siteId));
				parentNode.Add(new XElement("D", this.m_docId));
				if (!string.IsNullOrEmpty(this.m_serverRelativeUrl))
				{
					parentNode.Add(new XElement("U", this.m_serverRelativeUrl));
				}
				parentNode.Add(new XElement("L", (byte)this.m_level));
				parentNode.Add(new XElement("V", this.m_histVer));
			}

			// Token: 0x06005DAF RID: 23983 RVA: 0x002CBDF0 File Offset: 0x002C9FF0
			internal static SPFileSystemEnumerator.SPFileSlimToProcess DeserializeFrom(XElement parentNode)
			{
				if (parentNode == null)
				{
					throw new ArgumentNullException("parentNode");
				}
				Guid empty = Guid.Empty;
				Guid empty2 = Guid.Empty;
				string text = null;
				byte b = 0;
				int num = 0;
				foreach (XElement xelement in parentNode.Elements())
				{
					SPFileSystemEnumerator.StateDeserializationHelper.DeserializeOnNameMatch(xelement, "S", ref empty);
					SPFileSystemEnumerator.StateDeserializationHelper.DeserializeOnNameMatch(xelement, "D", ref empty2);
					SPFileSystemEnumerator.StateDeserializationHelper.DeserializeOnNameMatch(xelement, "U", ref text);
					SPFileSystemEnumerator.StateDeserializationHelper.DeserializeOnNameMatch(xelement, "L", ref b);
					SPFileSystemEnumerator.StateDeserializationHelper.DeserializeOnNameMatch(xelement, "V", ref num);
				}
				return new SPFileSystemEnumerator.SPFileSlimToProcess(empty, empty2, (SPFileLevel)b, num, text);
			}

			// Token: 0x04003895 RID: 14485
			private const string SiteIdNodeName = "S";

			// Token: 0x04003896 RID: 14486
			private const string DocIdNodeName = "D";

			// Token: 0x04003897 RID: 14487
			private const string UrlNodeName = "U";

			// Token: 0x04003898 RID: 14488
			private const string LevelNodeName = "L";

			// Token: 0x04003899 RID: 14489
			private const string VersionNodeName = "V";

			// Token: 0x0400389A RID: 14490
			private Guid m_siteId;

			// Token: 0x0400389B RID: 14491
			private Guid m_docId;

			// Token: 0x0400389C RID: 14492
			private SPFileLevel m_level;

			// Token: 0x0400389D RID: 14493
			private int m_histVer;

			// Token: 0x0400389E RID: 14494
			private string m_serverRelativeUrl;
		}

		// Token: 0x020008D6 RID: 2262
		internal static class StateDeserializationHelper
		{
			// Token: 0x06005DB0 RID: 23984 RVA: 0x002CBEB0 File Offset: 0x002CA0B0
			internal static void DeserializeOnNameMatch(XElement node, string nameToMatch, ref Guid value)
			{
				if (node.Name.LocalName.Equals(nameToMatch))
				{
					value = new Guid(node.Value);
				}
			}

			// Token: 0x06005DB1 RID: 23985 RVA: 0x002CBED6 File Offset: 0x002CA0D6
			internal static void DeserializeOnNameMatch(XElement node, string nameToMatch, ref string value)
			{
				if (node.Name.LocalName.Equals(nameToMatch))
				{
					value = node.Value;
				}
			}

			// Token: 0x06005DB2 RID: 23986 RVA: 0x002CBEF3 File Offset: 0x002CA0F3
			internal static void DeserializeOnNameMatch(XElement node, string nameToMatch, ref byte value)
			{
				if (node.Name.LocalName.Equals(nameToMatch))
				{
					value = byte.Parse(node.Value, CultureInfo.InvariantCulture);
				}
			}

			// Token: 0x06005DB3 RID: 23987 RVA: 0x002CBF1A File Offset: 0x002CA11A
			internal static void DeserializeOnNameMatch(XElement node, string nameToMatch, ref int value)
			{
				if (node.Name.LocalName.Equals(nameToMatch))
				{
					value = int.Parse(node.Value, CultureInfo.InvariantCulture);
				}
			}
		}

		// Token: 0x020008D7 RID: 2263
		internal class SPDocToProcessComparer : Comparer<SPFileSystemEnumerator.SPDocToProcess>
		{
			// Token: 0x06005DB4 RID: 23988 RVA: 0x002CBF44 File Offset: 0x002CA144
			public override int Compare(SPFileSystemEnumerator.SPDocToProcess doc1, SPFileSystemEnumerator.SPDocToProcess doc2)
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
	}
}
