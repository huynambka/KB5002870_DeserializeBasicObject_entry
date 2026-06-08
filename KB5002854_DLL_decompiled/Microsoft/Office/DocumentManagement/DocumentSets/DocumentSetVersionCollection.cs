using System;
using System.Collections;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Security.Permissions;
using System.Text;
using System.Xml;
using Microsoft.Office.DocumentManagement.Internal;
using Microsoft.Office.Server.Utilities;
using Microsoft.SharePoint;
using Microsoft.SharePoint.Internal;
using Microsoft.SharePoint.Publishing;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.Office.DocumentManagement.DocumentSets;

[PermissionSet(SecurityAction.Demand, Name = "FullTrust")]
[PermissionSet(SecurityAction.InheritanceDemand, Name = "FullTrust")]
public class DocumentSetVersionCollection : IEnumerable<DocumentSetVersion>, IEnumerable
{
	private class Enumerator : IEnumerator
	{
		private DocumentSetVersionCollection m_base;

		private int m_index;

		object IEnumerator.Current => m_base[m_index];

		internal Enumerator(DocumentSetVersionCollection DocumentSetVersionCollection)
		{
			m_base = DocumentSetVersionCollection;
			m_index = -1;
		}

		bool IEnumerator.MoveNext()
		{
			m_index++;
			return m_index < m_base.Count;
		}

		void IEnumerator.Reset()
		{
			m_index = -1;
		}
	}

	private static class XmlSchema
	{
		public static class Items
		{
			public static class Item
			{
				public const string Title = "Item";

				public const string ItemId = "Id";

				public const string ItemGuid = "Guid";

				public const string ItemUrl = "Url";

				public const string ItemLinkToDoc = "LinkToDoc";
			}

			public const string Title = "Items";
		}

		public static class Snapshots
		{
			public static class Snapshot
			{
				public static class Fields
				{
					public static class Field
					{
						public const string Title = "Field";

						public const string Id = "Id";
					}

					public const string Title = "Fields";
				}

				public static class SnapshotItems
				{
					public static class SnapshotItem
					{
						public const string Title = "SnapshotItem";

						public const string Id = "Id";

						public const string Version = "Version";

						public const string LinkToDocUrl = "LinkToDocUrl";
					}

					public const string Title = "SnapshotItems";
				}

				public const string Title = "Snapshot";

				public const string Label = "Label";

				public const string Major = "Major";

				public const string Created = "Created";

				public const string By = "By";

				public const string Comments = "Comments";
			}

			public const string Title = "Snapshots";
		}

		public const string Title = "SnapshotCollection";

		public const string NextSnapshotNumber = "NextSnapshotNumber";

		public const string NextInternalId = "NextInternalId";
	}

	private const string VERSION_HISTORY_PROPERTY = "snapshots";

	private SPContentTypeId LINK_TO_DOCUMENT = new SPContentTypeId("0x01010A");

	private Guid URL_FIELD_GUID = new Guid("c29e077d-f466-4d8e-8bbe-72b66c5f205c");

	private bool m_isLoaded;

	private SPFolder m_docSetFolder;

	private SortedList<string, DocumentSetVersion> m_snapshotsCollection;

	private Dictionary<int, ContentItem> m_itemsDictionary;

	private int m_iNextSnapshotNumber;

	private int m_iNextInternalId;

	private XmlWriterSettings m_xmlWriterSettings;

	private Dictionary<Guid, int> m_listItemGuidToInternalIdMap;

	private Dictionary<string, int> m_listItemUrlToInternalIdMap;

	private Dictionary<string, string> m_itemVersionUrls;

	public int Count
	{
		get
		{
			if (!m_isLoaded)
			{
				Load();
			}
			return Snapshots.Count;
		}
	}

	public DocumentSetVersion this[int index]
	{
		get
		{
			if (!m_isLoaded)
			{
				Load();
			}
			return Snapshots.Values[index];
		}
	}

	public DocumentSetVersion this[string label]
	{
		get
		{
			if (!m_isLoaded)
			{
				Load();
			}
			return Snapshots[label];
		}
	}

	public SPFolder Folder
	{
		get
		{
			if (!m_isLoaded)
			{
				Load();
			}
			return m_docSetFolder;
		}
	}

	public SPList List
	{
		get
		{
			if (!m_isLoaded)
			{
				Load();
			}
			return Folder.Item.ParentList;
		}
	}

	private SortedList<string, DocumentSetVersion> Snapshots
	{
		get
		{
			if (m_snapshotsCollection == null)
			{
				m_snapshotsCollection = new SortedList<string, DocumentSetVersion>(new DocumentSetVersionLabelComparer());
			}
			return m_snapshotsCollection;
		}
	}

	internal Dictionary<int, ContentItem> Items
	{
		get
		{
			if (m_itemsDictionary == null)
			{
				m_itemsDictionary = new Dictionary<int, ContentItem>();
			}
			return m_itemsDictionary;
		}
	}

	private int NextInternalId
	{
		get
		{
			return m_iNextInternalId;
		}
		set
		{
			m_iNextInternalId = value;
		}
	}

	private XmlWriterSettings WriterSettings
	{
		get
		{
			if (m_xmlWriterSettings == null)
			{
				m_xmlWriterSettings = new XmlWriterSettings();
				m_xmlWriterSettings.OmitXmlDeclaration = true;
				m_xmlWriterSettings.ConformanceLevel = ConformanceLevel.Document;
				m_xmlWriterSettings.NewLineOnAttributes = false;
				m_xmlWriterSettings.Indent = true;
				m_xmlWriterSettings.IndentChars = "\t";
				m_xmlWriterSettings.Encoding = Encoding.Unicode;
			}
			return m_xmlWriterSettings;
		}
	}

	private Dictionary<Guid, int> ListItemGuidToInternalIdMap
	{
		get
		{
			if (m_listItemGuidToInternalIdMap == null)
			{
				m_listItemGuidToInternalIdMap = new Dictionary<Guid, int>(Items.Count);
				foreach (KeyValuePair<int, ContentItem> item in Items)
				{
					ContentItem value = item.Value;
					m_listItemGuidToInternalIdMap.Add(value.ItemGuid, value.InternalId);
				}
			}
			return m_listItemGuidToInternalIdMap;
		}
	}

	private Dictionary<string, int> ListItemUrlToInternalIdMap
	{
		get
		{
			if (m_listItemUrlToInternalIdMap == null)
			{
				m_listItemUrlToInternalIdMap = new Dictionary<string, int>(Items.Count);
				foreach (KeyValuePair<int, ContentItem> item in Items)
				{
					ContentItem value = item.Value;
					if (!m_listItemUrlToInternalIdMap.ContainsKey(value.RelativeUrl))
					{
						m_listItemUrlToInternalIdMap.Add(value.RelativeUrl, value.InternalId);
					}
				}
			}
			return m_listItemUrlToInternalIdMap;
		}
	}

	internal Dictionary<string, string> ItemVersionUrls
	{
		get
		{
			if (m_itemVersionUrls == null)
			{
				m_itemVersionUrls = new Dictionary<string, string>(Items.Count);
			}
			return m_itemVersionUrls;
		}
	}

	internal DocumentSetVersionCollection(SPFolder docSetFolder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		if (docSetFolder == null)
		{
			throw new ArgumentNullException("docSetFolder");
		}
		if (docSetFolder.Item == null)
		{
			throw new ArgumentException(string.Format(CultureInfo.InvariantCulture, DocumentManagementResourceManager.GetString(DocumentManagementResourceManager.Ids.DocSetVersion_FolderNotItemException, CultureInfo.CurrentUICulture), new object[1] { docSetFolder.Name }), "docSetFolder");
		}
		if (docSetFolder.Item.ParentList == null)
		{
			throw new ArgumentException(string.Format(CultureInfo.InvariantCulture, DocumentManagementResourceManager.GetString(DocumentManagementResourceManager.Ids.DocSetVersion_ParentListNullException, CultureInfo.CurrentUICulture), new object[1] { docSetFolder.Name }), "docSetFolder");
		}
		m_docSetFolder = docSetFolder;
	}

	public void Add(bool isLastMajor, string comments)
	{
		//IL_002c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0032: Expected O, but got Unknown
		//IL_0034: Unknown result type (might be due to invalid IL or missing references)
		//IL_003a: Expected O, but got Unknown
		//IL_014b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0151: Expected O, but got Unknown
		SPMonitoredScope val = new SPMonitoredScope("DocumentSetVersionCollection: Add", 2147483647u, (ISPScopedPerformanceMonitor[])(object)new ISPScopedPerformanceMonitor[1] { (ISPScopedPerformanceMonitor)new SPSqlQueryCounter() });
		try
		{
			CodeToRunElevated val2 = null;
			if (!m_isLoaded)
			{
				Load();
			}
			((SPSecurableObject)Folder.Item).CheckPermissions((SPBasePermissions)4);
			SPList list = List;
			if (!list.EnableVersioning)
			{
				throw new ArgumentException(string.Format(CultureInfo.InvariantCulture, DocumentManagementResourceManager.GetString(DocumentManagementResourceManager.Ids.DocSetVersion_MajorVersioningOffException, CultureInfo.CurrentUICulture), new object[1] { Folder.Name }), "isLastMajor");
			}
			if (!isLastMajor && !list.EnableMinorVersions)
			{
				throw new ArgumentException(string.Format(CultureInfo.InvariantCulture, DocumentManagementResourceManager.GetString(DocumentManagementResourceManager.Ids.DocSetVersion_MinorVersioningOffException, CultureInfo.CurrentUICulture), new object[1] { Folder.Name }), "isLastMajor");
			}
			DocumentSetVersion snapshot = new DocumentSetVersion(this, GenerateNextSnapshotLabel(), comments, isLastMajor, DateTime.Now, ((SPPrincipal)list.ParentWeb.CurrentUser).LoginName);
			try
			{
				if (val2 == null)
				{
					val2 = (CodeToRunElevated)delegate
					{
						//IL_0018: Unknown result type (might be due to invalid IL or missing references)
						//IL_001e: Expected O, but got Unknown
						SPSite val3 = new SPSite(list.ParentWeb.Site.ID);
						try
						{
							SPWeb val4 = val3.OpenWeb(list.ParentWeb.ID);
							SPList val5 = val4.Lists[List.ID];
							SPFolder folder = val5.GetItemById(((SPItem)Folder.Item).ID).Folder;
							ContentIterator contentIterator = new ContentIterator();
							contentIterator.ProcessItemsInFolder(val5, folder, fRecursive: true, fIncludeFolderItems: false, delegate(SPListItem item)
							{
								//IL_002b: Unknown result type (might be due to invalid IL or missing references)
								//IL_0031: Expected O, but got Unknown
								//IL_0033: Unknown result type (might be due to invalid IL or missing references)
								//IL_0039: Expected O, but got Unknown
								//IL_00b0: Unknown result type (might be due to invalid IL or missing references)
								//IL_00b6: Expected O, but got Unknown
								//IL_00b7: Unknown result type (might be due to invalid IL or missing references)
								//IL_00c1: Invalid comparison between Unknown and I4
								//IL_0106: Unknown result type (might be due to invalid IL or missing references)
								//IL_010b: Unknown result type (might be due to invalid IL or missing references)
								//IL_011a: Unknown result type (might be due to invalid IL or missing references)
								//IL_0067: Unknown result type (might be due to invalid IL or missing references)
								//IL_006d: Expected O, but got Unknown
								//IL_006e: Unknown result type (might be due to invalid IL or missing references)
								//IL_0074: Invalid comparison between Unknown and I4
								//IL_0257: Unknown result type (might be due to invalid IL or missing references)
								//IL_025e: Expected O, but got Unknown
								if (!DocumentSet.ShouldSkipItem(item))
								{
									SPListItemVersion val6 = null;
									SPMonitoredScope val7 = new SPMonitoredScope("DocumentSetVersionCollection: Add - Search for right version for item - " + item.Url, 2147483647u, (ISPScopedPerformanceMonitor[])(object)new ISPScopedPerformanceMonitor[1] { (ISPScopedPerformanceMonitor)new SPSqlQueryCounter() });
									try
									{
										if (isLastMajor)
										{
											if (item.HasPublishedVersion)
											{
												foreach (SPListItemVersion item3 in (SPBaseCollection)item.Versions)
												{
													SPListItemVersion val8 = item3;
													if ((int)val8.Level == 1)
													{
														val6 = val8;
														break;
													}
												}
											}
										}
										else
										{
											foreach (SPListItemVersion item4 in (SPBaseCollection)item.Versions)
											{
												SPListItemVersion val9 = item4;
												if ((int)val9.Level != 255)
												{
													val6 = val9;
													break;
												}
											}
										}
										if (val6 == null)
										{
											return;
										}
									}
									finally
									{
										((IDisposable)val7)?.Dispose();
									}
									SPContentTypeId contentTypeId = item.ContentTypeId;
									bool flag = ((SPContentTypeId)(ref contentTypeId)).IsChildOf(LINK_TO_DOCUMENT);
									int value = 0;
									if (!ListItemGuidToInternalIdMap.TryGetValue(item.UniqueId, out value))
									{
										value = NextInternalId++;
										ListItemGuidToInternalIdMap.Add(item.UniqueId, value);
										Items.Add(value, new ContentItem(value, item.UniqueId, GetDocSetRelativeUrl(item.Url), flag, item));
									}
									else
									{
										ContentItem value2 = Items[value];
										value2.RelativeUrl = GetDocSetRelativeUrl(item.Url);
										Items[value] = value2;
									}
									DocumentSetVersionItem item2 = new DocumentSetVersionItem
									{
										InternalId = value,
										VersionLabel = val6.VersionLabel,
										IsItemFound = true
									};
									if (flag)
									{
										try
										{
											SPFieldUrlValue val10 = new SPFieldUrlValue(item[URL_FIELD_GUID].ToString());
											item2.LinkToDocumentUrl = val10.Url;
										}
										catch (NullReferenceException)
										{
											item2.LinkToDocumentUrl = null;
										}
									}
									snapshot.Contents.Add(item2);
								}
							}, null);
							snapshot.Fields = GetSnapShotFields();
						}
						finally
						{
							((IDisposable)val3)?.Dispose();
						}
					};
				}
				SPSecurity.RunWithElevatedPrivileges(val2);
			}
			catch
			{
				throw;
			}
			Snapshots.Add(snapshot.VersionLabel, snapshot);
			if (list.MajorVersionLimit > 0)
			{
				while (Count > list.MajorVersionLimit)
				{
					Snapshots.RemoveAt(Count - 1);
				}
			}
			Update();
		}
		finally
		{
			((IDisposable)val)?.Dispose();
		}
	}

	public Hashtable Restore(string label)
	{
		return Restore(label, null);
	}

	internal Hashtable Restore(string label, SPLongOperationState progressState)
	{
		//IL_0015: Unknown result type (might be due to invalid IL or missing references)
		//IL_001b: Expected O, but got Unknown
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0023: Expected O, but got Unknown
		//IL_0161: Unknown result type (might be due to invalid IL or missing references)
		//IL_0167: Expected O, but got Unknown
		//IL_0169: Unknown result type (might be due to invalid IL or missing references)
		//IL_0170: Expected O, but got Unknown
		//IL_03e6: Unknown result type (might be due to invalid IL or missing references)
		//IL_03ec: Expected O, but got Unknown
		//IL_03ee: Unknown result type (might be due to invalid IL or missing references)
		//IL_03f5: Expected O, but got Unknown
		//IL_029c: Unknown result type (might be due to invalid IL or missing references)
		//IL_02a2: Expected O, but got Unknown
		//IL_02a4: Unknown result type (might be due to invalid IL or missing references)
		//IL_02ab: Expected O, but got Unknown
		SPMonitoredScope val = new SPMonitoredScope("DocumentSetVersionCollection: Restore", 2147483647u, (ISPScopedPerformanceMonitor[])(object)new ISPScopedPerformanceMonitor[1] { (ISPScopedPerformanceMonitor)new SPSqlQueryCounter() });
		try
		{
			if (string.IsNullOrEmpty(label))
			{
				throw new ArgumentNullException("label");
			}
			if (!Contains(label))
			{
				throw new ArgumentException(string.Format(CultureInfo.InvariantCulture, DocumentManagementResourceManager.GetString(DocumentManagementResourceManager.Ids.DocSetVersion_VersionLabelNotExistsException, CultureInfo.CurrentUICulture), new object[1] { label }), "label");
			}
			if (!m_isLoaded)
			{
				Load();
			}
			((SPSecurableObject)Folder.Item).CheckPermissions((SPBasePermissions)4);
			SPList list = List;
			if (!list.EnableVersioning)
			{
				throw new InvalidOperationException(string.Format(CultureInfo.InvariantCulture, DocumentManagementResourceManager.GetString(DocumentManagementResourceManager.Ids.DocSetVersion_MajorVersioningOffException, CultureInfo.CurrentUICulture), new object[1] { Folder.Name }));
			}
			if (AreItemsCheckedout())
			{
				throw new InvalidOperationException(DocumentManagementResourceManager.GetString(DocumentManagementResourceManager.Ids.DocSetVersion_CheckedOutItemsRestoreException, CultureInfo.CurrentUICulture));
			}
			DocumentSetVersion documentSetVersion = Snapshots[label];
			Add(!list.EnableMinorVersions, null);
			Hashtable hashtable = new Hashtable(documentSetVersion.Contents.Count);
			SPFileVersion fileVersion = null;
			SPListItemVersion listItemVersion = null;
			bool flag = false;
			for (int i = 0; i < documentSetVersion.Contents.Count; i++)
			{
				DocumentSetVersionItem documentSetVersionItem = documentSetVersion.Contents[i];
				SPMonitoredScope val2 = new SPMonitoredScope("DocumentSetVersionCollection: Restore item - " + documentSetVersionItem.InternalId, 2147483647u, (ISPScopedPerformanceMonitor[])(object)new ISPScopedPerformanceMonitor[1] { (ISPScopedPerformanceMonitor)new SPSqlQueryCounter() });
				try
				{
					ContentItem lookup = Items[documentSetVersionItem.InternalId];
					try
					{
						if (progressState != null)
						{
							DocumentSet.UpdateProgressText(progressState, string.Format(CultureInfo.InvariantCulture, DocumentManagementResourceManager.GetString(DocumentManagementResourceManager.Ids.DocSetVersion_RestoreProgressStatus, CultureInfo.CurrentUICulture), new object[2]
							{
								i + 1,
								documentSetVersion.Contents.Count
							}));
						}
						if (lookup.Item != null)
						{
							if (!flag)
							{
								flag = true;
							}
							bool isItemAlreadyAtSpecifiedVersion = false;
							if (DoesSpecifiedItemVersionExist(lookup, documentSetVersionItem.VersionLabel, out fileVersion, out listItemVersion, out isItemAlreadyAtSpecifiedVersion))
							{
								if (isItemAlreadyAtSpecifiedVersion)
								{
									continue;
								}
								if (!list.ForceCheckout)
								{
									goto IL_0271;
								}
								using (EventReceiverUtility.GetDisabledEventFiringScope())
								{
									if (lookup.Item.File != null)
									{
										lookup.Item.File.CheckOut();
										goto IL_0271;
									}
									hashtable.Add(Path.GetFileName(lookup.RelativeUrl), DocumentManagementResourceManager.GetString(DocumentManagementResourceManager.Ids.DocSetVersion_ItemNonAvailableRestoreException, CultureInfo.CurrentUICulture));
								}
								continue;
							}
							hashtable.Add(Path.GetFileName(lookup.Item.Name), string.Format(CultureInfo.InvariantCulture, DocumentManagementResourceManager.GetString(DocumentManagementResourceManager.Ids.DocSetVersion_VersionNonAvailableRestoreException, CultureInfo.CurrentUICulture), new object[1] { documentSetVersionItem.VersionLabel }));
						}
						else
						{
							hashtable.Add(Path.GetFileName(lookup.RelativeUrl), DocumentManagementResourceManager.GetString(DocumentManagementResourceManager.Ids.DocSetVersion_ItemNonAvailableRestoreException, CultureInfo.CurrentUICulture));
						}
						goto end_IL_0184;
						IL_0271:
						SPMonitoredScope val3 = new SPMonitoredScope("DocumentSetVersionCollection: Restore item - " + documentSetVersionItem.InternalId + " - Running restore", 2147483647u, (ISPScopedPerformanceMonitor[])(object)new ISPScopedPerformanceMonitor[1] { (ISPScopedPerformanceMonitor)new SPSqlQueryCounter() });
						try
						{
							if (fileVersion != null)
							{
								lookup.Item.File.Versions.RestoreByLabel(documentSetVersionItem.VersionLabel);
							}
							else
							{
								lookup.Item.Versions.RestoreByLabel(documentSetVersionItem.VersionLabel);
							}
						}
						finally
						{
							((IDisposable)val3)?.Dispose();
						}
						if (list.ForceCheckout)
						{
							using (EventReceiverUtility.GetDisabledEventFiringScope())
							{
								lookup.Item.File.CheckIn(string.Empty);
							}
						}
						end_IL_0184:;
					}
					catch (Exception ex)
					{
						hashtable.Add(Path.GetFileName(lookup.RelativeUrl), ex.Message);
					}
				}
				finally
				{
					((IDisposable)val2)?.Dispose();
				}
			}
			SPMonitoredScope val4 = new SPMonitoredScope("DocumentSetVersionCollection: Restore - setting folder fields", 2147483647u, (ISPScopedPerformanceMonitor[])(object)new ISPScopedPerformanceMonitor[1] { (ISPScopedPerformanceMonitor)new SPSqlQueryCounter() });
			try
			{
				foreach (DocumentSetVersionField field in documentSetVersion.Fields)
				{
					if (field.IsFieldFound)
					{
						try
						{
							DocumentSet.SetFieldValue(Folder.Item, field.Value, ((SPItem)Folder.Item).Fields[field.Id]);
						}
						catch
						{
						}
					}
				}
				Folder.Item.SystemUpdate();
			}
			finally
			{
				((IDisposable)val4)?.Dispose();
			}
			return hashtable;
		}
		finally
		{
			((IDisposable)val)?.Dispose();
		}
	}

	private static bool DoesSpecifiedItemVersionExist(ContentItem lookup, string versionLabel, out SPFileVersion fileVersion, out SPListItemVersion listItemVersion, out bool isItemAlreadyAtSpecifiedVersion)
	{
		fileVersion = null;
		listItemVersion = null;
		isItemAlreadyAtSpecifiedVersion = false;
		fileVersion = lookup.Item.File.Versions.GetVersionFromLabel(versionLabel);
		if (fileVersion == null)
		{
			listItemVersion = lookup.Item.Versions.GetVersionFromLabel(versionLabel);
		}
		bool result = fileVersion != null || listItemVersion != null;
		if (fileVersion != null)
		{
			isItemAlreadyAtSpecifiedVersion = fileVersion.VersionLabel.Equals(lookup.Item.File.UIVersionLabel, StringComparison.Ordinal);
		}
		else if (listItemVersion != null)
		{
			isItemAlreadyAtSpecifiedVersion = listItemVersion.VersionLabel.Equals(lookup.Item.Versions[0].VersionLabel, StringComparison.Ordinal);
		}
		return result;
	}

	internal bool AreItemsCheckedout()
	{
		//IL_004a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0054: Expected O, but got Unknown
		((SPSecurableObject)Folder.Item).CheckPermissions((SPBasePermissions)1);
		bool itemsAreCheckedOut = false;
		CommonUtilities.RunWithElevatedSiteAndWebEx(List.ParentWeb.Site, List.ParentWeb, false, false, (ElevatedSiteAndWebProcessor)delegate(SPSite superUserSite, SPWeb superUserWeb, bool isNewUserToken)
		{
			SPList val = superUserWeb.Lists[List.ID];
			SPFolder folder = val.GetItemById(((SPItem)Folder.Item).ID).Folder;
			itemsAreCheckedOut = CommonUtility.CheckIfListContains("<Where><IsNotNull><FieldRef Name='CheckoutUser'/></IsNotNull></Where>" + ContentIterator.ItemEnumerationOrderByPath, val, folder, fRecursive: true);
		});
		return itemsAreCheckedOut;
	}

	public void DeleteAll()
	{
		if (!m_isLoaded)
		{
			Load();
		}
		Snapshots.Clear();
		Items.Clear();
		NextInternalId = 1;
		Update();
	}

	public bool Contains(string label)
	{
		if (string.IsNullOrEmpty(label))
		{
			throw new ArgumentNullException("label");
		}
		if (!m_isLoaded)
		{
			Load();
		}
		return Snapshots.ContainsKey(label);
	}

	public IEnumerator GetEnumerator()
	{
		if (!m_isLoaded)
		{
			Load();
		}
		return new Enumerator(this);
	}

	IEnumerator<DocumentSetVersion> IEnumerable<DocumentSetVersion>.GetEnumerator()
	{
		return GetEnumerator() as IEnumerator<DocumentSetVersion>;
	}

	private void Load()
	{
		if (m_isLoaded)
		{
			return;
		}
		m_isLoaded = true;
		((SPSecurableObject)Folder.Item).CheckPermissions((SPBasePermissions)1);
		if (!List.EnableVersioning)
		{
			throw new InvalidOperationException(string.Format(CultureInfo.InvariantCulture, DocumentManagementResourceManager.GetString(DocumentManagementResourceManager.Ids.DocSetVersion_MajorVersioningOffException, CultureInfo.CurrentUICulture), new object[1] { Folder.Name }));
		}
		if (m_docSetFolder.Properties.Contains("snapshots"))
		{
			XmlReader reader = null;
			StringReader stringReader = null;
			try
			{
				stringReader = new StringReader((string)Folder.Properties["snapshots"]);
				reader = XmlReader.Create(stringReader);
				if (!reader.ReadToFollowing("SnapshotCollection"))
				{
					stringReader.Close();
					reader.Close();
					return;
				}
				while (reader.MoveToNextAttribute())
				{
					switch (reader.Name)
					{
					case "NextSnapshotNumber":
						m_iNextSnapshotNumber = int.Parse(reader.Value, CultureInfo.InvariantCulture);
						break;
					case "NextInternalId":
						NextInternalId = int.Parse(reader.Value, CultureInfo.InvariantCulture);
						break;
					}
				}
				ReadInContentItems(ref reader);
				CacheListItems();
				ReadInSnapshots(ref reader);
				return;
			}
			finally
			{
				reader?.Close();
				stringReader?.Close();
			}
		}
		m_iNextSnapshotNumber = 1;
		NextInternalId = 1;
	}

	private void ReadInContentItems(ref XmlReader reader)
	{
		if (reader.ReadToFollowing("Items") && reader.ReadToDescendant("Item"))
		{
			do
			{
				int num = int.Parse(reader.GetAttribute("Id"), CultureInfo.InvariantCulture);
				Guid guid = XmlConvert.ToGuid(reader.GetAttribute("Guid"));
				string attribute = reader.GetAttribute("Url");
				bool isLinkToDoc = bool.Parse(reader.GetAttribute("LinkToDoc"));
				Items.Add(num, new ContentItem(num, guid, attribute, isLinkToDoc, null));
			}
			while (reader.ReadToNextSibling("Item"));
		}
	}

	private void CacheListItems()
	{
		ContentIterator contentIterator = new ContentIterator();
		contentIterator.ProcessItemsInFolder(List, Folder, fRecursive: true, fIncludeFolderItems: false, delegate(SPListItem item)
		{
			if (ListItemGuidToInternalIdMap.ContainsKey(item.UniqueId))
			{
				ContentItem value = Items[ListItemGuidToInternalIdMap[item.UniqueId]];
				value.Item = item;
				Items[ListItemGuidToInternalIdMap[item.UniqueId]] = value;
			}
			else if (ListItemUrlToInternalIdMap.ContainsKey(item.Url))
			{
				ContentItem value2 = Items[ListItemUrlToInternalIdMap[item.Url]];
				if (value2.Item == null)
				{
					value2.Item = item;
					value2.ItemGuid = item.UniqueId;
					Items[ListItemUrlToInternalIdMap[item.Url]] = value2;
				}
			}
		}, null);
	}

	private void ReadInSnapshots(ref XmlReader reader)
	{
		if (!reader.ReadToFollowing("Snapshot"))
		{
			return;
		}
		do
		{
			string attribute = reader.GetAttribute("Label");
			bool isLastMajor = bool.Parse(reader.GetAttribute("Major"));
			DateTime createdOn = DateTime.Parse(reader.GetAttribute("Created"), CultureInfo.InvariantCulture);
			string attribute2 = reader.GetAttribute("By");
			string comments = null;
			if (reader.ReadToFollowing("Comments") && reader.Read() && reader.NodeType == XmlNodeType.Text)
			{
				comments = reader.Value;
			}
			DocumentSetVersion snapshot = new DocumentSetVersion(this, attribute, comments, isLastMajor, createdOn, attribute2);
			ReadInSnapshotFields(ref reader, ref snapshot);
			ReadInSnapshotItems(ref reader, ref snapshot);
			Snapshots.Add(attribute, snapshot);
			while (reader.Read() && reader.Name != "Snapshot")
			{
			}
		}
		while (reader.ReadToNextSibling("Snapshot"));
	}

	private void ReadInSnapshotFields(ref XmlReader reader, ref DocumentSetVersion snapshot)
	{
		//IL_007d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0083: Invalid comparison between Unknown and I4
		if (!reader.ReadToFollowing("Fields") || !reader.ReadToDescendant("Field"))
		{
			return;
		}
		List<DocumentSetVersionField> list = new List<DocumentSetVersionField>(10);
		do
		{
			DocumentSetVersionField item = new DocumentSetVersionField
			{
				Id = XmlConvert.ToGuid(reader.GetAttribute("Id"))
			};
			try
			{
				SPField val = ((SPItem)Folder.Item).Fields[item.Id];
				if (reader.Read() && reader.NodeType == XmlNodeType.Text)
				{
					object obj = null;
					obj = (item.Value = (((int)val.Type != 4 || reader.Value == null) ? val.GetFieldValue(reader.Value) : ((object)DateTime.Parse(reader.Value, CultureInfo.InvariantCulture))));
					if (obj != null)
					{
						item.ValidatedString = val.GetValidatedString(item.Value);
					}
				}
				item.IsFieldFound = true;
				list.Add(item);
			}
			catch
			{
			}
			finally
			{
				if (reader.NodeType != XmlNodeType.Whitespace)
				{
					reader.Read();
				}
			}
		}
		while (reader.ReadToNextSibling("Field"));
		snapshot.Fields = list;
	}

	private void ReadInSnapshotItems(ref XmlReader reader, ref DocumentSetVersion snapshot)
	{
		if (!reader.ReadToFollowing("SnapshotItems") || !reader.ReadToDescendant("SnapshotItem"))
		{
			return;
		}
		List<DocumentSetVersionItem> list = new List<DocumentSetVersionItem>(10);
		do
		{
			DocumentSetVersionItem item = new DocumentSetVersionItem
			{
				InternalId = int.Parse(reader.GetAttribute("Id"), CultureInfo.InvariantCulture),
				VersionLabel = reader.GetAttribute("Version")
			};
			if (Items[item.InternalId].IsLinkToDoc)
			{
				item.LinkToDocumentUrl = reader.GetAttribute("LinkToDocUrl");
			}
			item.IsItemFound = Items[item.InternalId].Item != null;
			list.Add(item);
		}
		while (reader.ReadToNextSibling("SnapshotItem"));
		snapshot.Contents = list;
	}

	private void Update()
	{
		//IL_048e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0494: Expected O, but got Unknown
		//IL_0496: Unknown result type (might be due to invalid IL or missing references)
		//IL_049d: Expected O, but got Unknown
		XmlWriterSettings xmlWriterSettings = new XmlWriterSettings();
		xmlWriterSettings.OmitXmlDeclaration = true;
		xmlWriterSettings.ConformanceLevel = ConformanceLevel.Document;
		xmlWriterSettings.NewLineOnAttributes = false;
		xmlWriterSettings.Indent = true;
		xmlWriterSettings.IndentChars = "\t";
		xmlWriterSettings.Encoding = Encoding.Unicode;
		XmlWriter xmlWriter = null;
		MemoryStream memoryStream = null;
		try
		{
			memoryStream = new MemoryStream();
			xmlWriter = XmlWriter.Create(memoryStream, WriterSettings);
			xmlWriter.WriteStartElement("SnapshotCollection");
			xmlWriter.WriteAttributeString("NextSnapshotNumber", m_iNextSnapshotNumber.ToString(CultureInfo.InvariantCulture));
			xmlWriter.WriteAttributeString("NextInternalId", NextInternalId.ToString(CultureInfo.InvariantCulture));
			xmlWriter.WriteStartElement("Items");
			foreach (KeyValuePair<int, ContentItem> item in Items)
			{
				ContentItem value = item.Value;
				xmlWriter.WriteStartElement("Item");
				xmlWriter.WriteAttributeString("Id", value.InternalId.ToString(CultureInfo.InvariantCulture));
				xmlWriter.WriteAttributeString("Guid", value.ItemGuid.ToString());
				xmlWriter.WriteAttributeString("Url", value.RelativeUrl);
				xmlWriter.WriteAttributeString("LinkToDoc", value.IsLinkToDoc.ToString(CultureInfo.InvariantCulture));
				xmlWriter.WriteEndElement();
			}
			xmlWriter.WriteEndElement();
			xmlWriter.WriteStartElement("Snapshots");
			foreach (DocumentSetVersion value3 in Snapshots.Values)
			{
				xmlWriter.WriteStartElement("Snapshot");
				xmlWriter.WriteAttributeString("Label", value3.VersionLabel);
				xmlWriter.WriteAttributeString("Major", value3.IsLastMajor.ToString(CultureInfo.InvariantCulture));
				xmlWriter.WriteAttributeString("Created", value3.Created.ToString(CultureInfo.InvariantCulture));
				xmlWriter.WriteAttributeString("By", value3.CreatedBy);
				xmlWriter.WriteStartElement("Comments");
				if (value3.Comments != null)
				{
					xmlWriter.WriteValue(value3.Comments);
				}
				xmlWriter.WriteEndElement();
				xmlWriter.WriteStartElement("Fields");
				foreach (DocumentSetVersionField field in value3.Fields)
				{
					xmlWriter.WriteStartElement("Field");
					xmlWriter.WriteAttributeString("Id", field.Id.ToString());
					if (field.Value != null)
					{
						if (field.Value is double)
						{
							xmlWriter.WriteValue(((double)field.Value).ToString(CultureInfo.InvariantCulture));
						}
						else if (field.Value is DateTime)
						{
							DateTime dateTime = (DateTime)field.Value;
							if (dateTime.Kind == DateTimeKind.Local)
							{
								dateTime = dateTime.ToUniversalTime();
							}
							xmlWriter.WriteValue(dateTime.ToString(CultureInfo.InvariantCulture));
						}
						else
						{
							string text = field.ValidatedString ?? field.Value.ToString();
							if (text == null)
							{
								text = string.Empty;
							}
							xmlWriter.WriteValue(text);
						}
					}
					xmlWriter.WriteEndElement();
				}
				xmlWriter.WriteEndElement();
				xmlWriter.WriteStartElement("SnapshotItems");
				foreach (DocumentSetVersionItem content in value3.Contents)
				{
					xmlWriter.WriteStartElement("SnapshotItem");
					xmlWriter.WriteAttributeString("Id", content.InternalId.ToString(CultureInfo.InvariantCulture));
					xmlWriter.WriteAttributeString("Version", content.VersionLabel);
					if (content.LinkToDocumentUrl != null)
					{
						xmlWriter.WriteAttributeString("LinkToDocUrl", content.LinkToDocumentUrl);
					}
					xmlWriter.WriteEndElement();
				}
				xmlWriter.WriteEndElement();
				xmlWriter.WriteEndElement();
			}
			xmlWriter.WriteEndElement();
			xmlWriter.WriteEndElement();
			xmlWriter.Flush();
			string value2 = Encoding.Unicode.GetString(memoryStream.ToArray()).Substring(1);
			if (!m_docSetFolder.Properties.Contains("snapshots"))
			{
				Folder.Properties.Add("snapshots", value2);
			}
			else
			{
				Folder.Properties["snapshots"] = value2;
			}
			SPMonitoredScope val = new SPMonitoredScope("DocumentSetVersionCollection: Update - Running Folder Update", 2147483647u, (ISPScopedPerformanceMonitor[])(object)new ISPScopedPerformanceMonitor[1] { (ISPScopedPerformanceMonitor)new SPSqlQueryCounter() });
			try
			{
				Folder.Update();
			}
			finally
			{
				((IDisposable)val)?.Dispose();
			}
			memoryStream.Close();
		}
		finally
		{
			xmlWriter?.Close();
			memoryStream?.Close();
		}
	}

	internal void Delete(string label)
	{
		if (!Snapshots.ContainsKey(label))
		{
			throw new InvalidOperationException("There is no such object in the collection");
		}
		Snapshots.Remove(label);
		Update();
	}

	private List<DocumentSetVersionField> GetSnapShotFields()
	{
		//IL_003e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0044: Expected O, but got Unknown
		//IL_0080: Unknown result type (might be due to invalid IL or missing references)
		//IL_0087: Invalid comparison between Unknown and I4
		//IL_008d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0094: Invalid comparison between Unknown and I4
		//IL_0097: Unknown result type (might be due to invalid IL or missing references)
		//IL_009e: Invalid comparison between Unknown and I4
		//IL_00a1: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a8: Invalid comparison between Unknown and I4
		List<DocumentSetVersionField> list = new List<DocumentSetVersionField>(((SPBaseCollection)((SPItem)Folder.Item).Fields).Count);
		foreach (SPField item2 in (SPBaseCollection)((SPItem)Folder.Item).Fields)
		{
			SPField val = item2;
			if ((!val.ShowInDisplayForm.HasValue || val.ShowInDisplayForm.Value) && !val.Hidden && !val.ReadOnlyField && (int)val.Type != 19 && (int)val.Type != 17 && (int)val.Type != 12 && (int)val.Type != 26 && Folder.Item.ContentType.Fields.ContainsField(val.InternalName))
			{
				DocumentSetVersionField item = new DocumentSetVersionField
				{
					Id = val.Id
				};
				object obj = (item.Value = Folder.Item[val.Id]);
				item.ValidatedString = val.GetValidatedString(obj);
				list.Add(item);
			}
		}
		return list;
	}

	[SuppressPoundPercentUnsafeRef(new string[] { "bf217e6e-5f10-48d3-8027-d90262c941c3" })]
	internal void FixRenamedItemLink(SPListItem item, string beforeUrl)
	{
		//IL_00ec: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f2: Expected O, but got Unknown
		CodeToRunElevated val = null;
		if (item == null)
		{
			throw new ArgumentNullException("item");
		}
		if (string.IsNullOrEmpty(beforeUrl))
		{
			throw new ArgumentException(string.Format(CultureInfo.InvariantCulture, DocumentManagementResourceManager.GetString(DocumentManagementResourceManager.Ids.DocSetVersion_ParentListNullException, CultureInfo.CurrentUICulture), new object[1] { item.Name }), "beforeUrl");
		}
		if (item.Url == beforeUrl || item.Folder != null || !SPResourcePath.Equals(item.File.ParentFolder.Path, Folder.Path))
		{
			return;
		}
		beforeUrl = GetDocSetRelativeUrl(beforeUrl);
		try
		{
			if (val == null)
			{
				val = (CodeToRunElevated)delegate
				{
					//IL_001a: Unknown result type (might be due to invalid IL or missing references)
					//IL_0020: Expected O, but got Unknown
					SPSite val2 = new SPSite(List.ParentWeb.Site.ID);
					try
					{
						SPWeb val3 = val2.OpenWeb(List.ParentWeb.ID);
						SPList val4 = val3.Lists[List.ID];
						SPFolder folder = val4.GetItemById(((SPItem)Folder.Item).ID).Folder;
						if (!folder.Properties.Contains("snapshots"))
						{
							return;
						}
						XmlReader xmlReader = null;
						XmlWriter xmlWriter = null;
						MemoryStream memoryStream = null;
						try
						{
							xmlReader = XmlReader.Create(new StringReader((string)Folder.Properties["snapshots"]));
							if (xmlReader.ReadToFollowing("SnapshotCollection"))
							{
								memoryStream = new MemoryStream();
								xmlWriter = XmlWriter.Create(memoryStream, WriterSettings);
								xmlWriter.WriteStartElement("SnapshotCollection");
								xmlWriter.WriteAttributes(xmlReader, defattr: true);
								if (xmlReader.ReadToFollowing("Items"))
								{
									xmlWriter.WriteStartElement("Items");
									if (xmlReader.ReadToFollowing("Item"))
									{
										do
										{
											string attribute = xmlReader.GetAttribute("Url");
											if (attribute == beforeUrl)
											{
												xmlWriter.WriteStartElement("Item");
												while (xmlReader.MoveToNextAttribute())
												{
													string name;
													if ((name = xmlReader.Name) != null && name == "Url")
													{
														xmlWriter.WriteAttributeString(xmlReader.Name, GetDocSetRelativeUrl(item.Url));
													}
													else
													{
														xmlWriter.WriteAttributeString(xmlReader.Name, xmlReader.Value);
													}
												}
												xmlWriter.WriteEndElement();
												break;
											}
											xmlWriter.WriteNode(xmlReader, defattr: true);
										}
										while (xmlReader.ReadToNextSibling("Item"));
									}
									while (xmlReader.NodeType != XmlNodeType.None)
									{
										xmlWriter.WriteNode(xmlReader, defattr: true);
									}
									xmlWriter.Flush();
									string value = Encoding.Unicode.GetString(memoryStream.ToArray()).Substring(1);
									if (!m_docSetFolder.Properties.Contains("snapshots"))
									{
										Folder.Properties.Add("snapshots", value);
									}
									else
									{
										Folder.Properties["snapshots"] = value;
									}
									Folder.Update();
								}
							}
						}
						finally
						{
							xmlReader?.Close();
							xmlWriter?.Close();
							memoryStream?.Close();
						}
					}
					finally
					{
						((IDisposable)val2)?.Dispose();
					}
				};
			}
			SPSecurity.RunWithElevatedPrivileges(val);
		}
		catch
		{
			throw;
		}
	}

	internal string GenerateNextSnapshotLabel()
	{
		if (!m_isLoaded)
		{
			Load();
		}
		return m_iNextSnapshotNumber++.ToString(CultureInfo.InvariantCulture);
	}

	internal string GetDocSetRelativeUrl(string itemUrl)
	{
		return itemUrl.Substring(Folder.Url.Length + 1);
	}

	internal string GetUrlFromDocSetRelativeUrl(string docSetRelativeUrl)
	{
		return SPUrlUtility.CombineUrl(Folder.Url, docSetRelativeUrl);
	}
}
