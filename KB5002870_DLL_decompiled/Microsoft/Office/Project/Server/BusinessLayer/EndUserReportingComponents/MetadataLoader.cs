using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Xml;
using Microsoft.Office.Project.Server.Diagnostics;

namespace Microsoft.Office.Project.Server.BusinessLayer.EndUserReportingComponents;

internal class MetadataLoader : IMetadataLoader
{
	private class MetadataItemBaseWithState
	{
		public MetadataItemBase Item;

		public bool IsActive;

		public MetadataItemBaseWithState(MetadataItemBase item, bool isActive)
		{
			Item = item;
			IsActive = isActive;
		}
	}

	private XmlDocument _metadata;

	private IHelpersFactory _helpersFactory;

	private Dictionary<MetadataItemBase, List<MetadataItemBaseWithState>> _itemDependencies;

	private List<MetadataItemBaseWithState> _items;

	private Dictionary<CultureInfo, Dictionary<Guid, string[]>> _cfNames;

	public int MetadataItemsCount
	{
		get
		{
			if (_items != null)
			{
				return _items.Count;
			}
			return 0;
		}
	}

	public MetadataLoader(IHelpersFactory helpersFactory, Dictionary<CultureInfo, Dictionary<Guid, string[]>> customFieldNames)
	{
		_helpersFactory = helpersFactory;
		_cfNames = customFieldNames;
	}

	public void LoadFromFile(string fileName)
	{
		if (_metadata == null)
		{
			_metadata = new XmlDocument();
		}
		using (Stream input = OpenMetadataFileWithValidation(fileName))
		{
			using XmlReader reader = XmlReader.Create(input);
			try
			{
				_metadata.Load(reader);
			}
			catch (XmlException ex)
			{
				ULS.SendTraceTag(1702066740u, ULSCat.msoulscat_PS_ServerBI, ULSTraceLevel.High, string.Format(CultureInfo.InvariantCulture, "Failed to load the metadata file '{0}'. The file has an invalid XML format: {1}", new object[2] { fileName, ex.Message }));
				throw new PsReportCenterException(PsReportCenterException.ErrorCodes.FailedToLoadMetadata, string.Format(CultureInfo.InvariantCulture, "Failed to load metadata file '{0}': Invalid XML format", new object[1] { fileName }), ex);
			}
		}
		if (_itemDependencies == null)
		{
			_itemDependencies = new Dictionary<MetadataItemBase, List<MetadataItemBaseWithState>>();
		}
		else
		{
			_itemDependencies.Clear();
		}
		if (_items == null)
		{
			_items = new List<MetadataItemBaseWithState>();
		}
		else
		{
			_items.Clear();
		}
		XmlNode dataConnectionsGroupNode = GetDataConnectionsGroupNode(_metadata);
		LoadOdcMetadataItemsFromNode(dataConnectionsGroupNode);
		dataConnectionsGroupNode = GetTemplatesGroupNode(_metadata);
		LoadXlMetadataItemsFromNode(dataConnectionsGroupNode);
		dataConnectionsGroupNode = GetReportsGroupNode(_metadata);
		LoadXlMetadataItemsFromNode(dataConnectionsGroupNode);
	}

	public MetadataItemBase GetMetadataItem(int index)
	{
		if (index >= 0 && index < MetadataItemsCount)
		{
			return _items[index].Item;
		}
		return null;
	}

	public bool IsMetadataItemActive(int index)
	{
		if (index < 0 || index >= MetadataItemsCount)
		{
			throw new ArgumentOutOfRangeException("index", string.Format(CultureInfo.InvariantCulture, "Parameter out of range ({0})", new object[1] { index }));
		}
		return _items[index].IsActive;
	}

	public void ActivateMetadataItem(int index, bool activateDependentsToo)
	{
		if (index < 0 || index >= MetadataItemsCount)
		{
			throw new ArgumentOutOfRangeException("index", string.Format(CultureInfo.InvariantCulture, "Parameter out of range ({0})", new object[1] { index }));
		}
		MetadataItemBaseWithState metadataItemBaseWithState = _items[index];
		metadataItemBaseWithState.IsActive = true;
		if (activateDependentsToo)
		{
			SetDependentsActiveState(metadataItemBaseWithState, active: true);
		}
	}

	public void DeactivateMetadataItem(int index)
	{
		if (index < 0 || index >= MetadataItemsCount)
		{
			throw new ArgumentOutOfRangeException("index", string.Format(CultureInfo.InvariantCulture, "Parameter out of range ({0})", new object[1] { index }));
		}
		MetadataItemBaseWithState metadataItemBaseWithState = _items[index];
		metadataItemBaseWithState.IsActive = false;
		SetDependentsActiveState(metadataItemBaseWithState, active: false);
	}

	public int FindMetadataItemIndex(MetadataItemBase item)
	{
		if (item == null)
		{
			throw new ArgumentNullException("item");
		}
		return FindMetadataItemIndexById(item.Id);
	}

	public int FindMetadataItemIndexById(string itemId)
	{
		if (itemId == null)
		{
			throw new ArgumentNullException("item");
		}
		if (MetadataItemsCount == 0)
		{
			return -1;
		}
		return _items.FindIndex((MetadataItemBaseWithState listItem) => listItem.Item.Id.Equals(itemId, StringComparison.Ordinal));
	}

	public void PushAttributeToDependents(MetadataItemBase sourceItem, CultureInfo ci)
	{
		if (!_itemDependencies.ContainsKey(sourceItem))
		{
			return;
		}
		List<MetadataItemBaseWithState> list = _itemDependencies[sourceItem];
		if (list.Count <= 0)
		{
			return;
		}
		Dictionary<string, string> attributesToExportToDependents = sourceItem.GetAttributesToExportToDependents(ci);
		if (attributesToExportToDependents == null || attributesToExportToDependents.Count <= 0)
		{
			return;
		}
		foreach (MetadataItemBaseWithState item in list)
		{
			try
			{
				item.Item.ImportAttributesAsDependent(sourceItem.Id, attributesToExportToDependents, ci);
			}
			catch (Exception ex)
			{
				ULS.SendTraceTag(1702066741u, ULSCat.msoulscat_PS_ServerBI, ULSTraceLevel.High, string.Format(CultureInfo.InvariantCulture, "Failed to import the attributes from '{0}' into '{1}' with exception: {2}", new object[3]
				{
					sourceItem.Id,
					item.Item.Id,
					ex.ToString()
				}));
			}
		}
	}

	protected virtual void LoadOdcMetadataItemsFromNode(XmlNode groupNode)
	{
		XmlNodeList childMetadataItemNodes = GetChildMetadataItemNodes(groupNode);
		if (childMetadataItemNodes == null || childMetadataItemNodes.Count == 0)
		{
			ULS.SendTraceTag(1702066742u, ULSCat.msoulscat_PS_ServerBI, ULSTraceLevel.High, "No data connection nodes were found in the metadata file");
			return;
		}
		for (int i = 0; i < childMetadataItemNodes.Count; i++)
		{
			MetadataItemOdcBase metadataItemOdcBase = null;
			try
			{
				XmlNode xmlNode = childMetadataItemNodes[i];
				ProjectServerReportCenter.ContentTarget targetAttributeValue = MetadataXmlHelper.GetTargetAttributeValue(xmlNode);
				metadataItemOdcBase = targetAttributeValue switch
				{
					ProjectServerReportCenter.ContentTarget.ForOlapDb => new MetadataItemOlapOdc(_helpersFactory, xmlNode), 
					ProjectServerReportCenter.ContentTarget.ForOData => new MetadataItemODataOdc(_helpersFactory, xmlNode, _cfNames), 
					_ => throw new NotImplementedException(string.Format(CultureInfo.InvariantCulture, "Unexpected '{0}' attribute value ({1}) encountered on a <{2}> node. There is no code to handle this value", new object[3] { "target", targetAttributeValue, xmlNode.Name })), 
				};
				_items.Add(new MetadataItemBaseWithState(metadataItemOdcBase, isActive: true));
			}
			catch (Exception ex)
			{
				ULS.SendTraceTag(1702066743u, ULSCat.msoulscat_PS_ServerBI, ULSTraceLevel.High, string.Format(CultureInfo.InvariantCulture, "Failed to read the metadata for {0} Data Connection: {1}", new object[2]
				{
					(metadataItemOdcBase == null) ? "a" : ("'" + metadataItemOdcBase.Id + "'"),
					ex.Message
				}));
				ULS.SendTraceTag(1702066744u, ULSCat.msoulscat_PS_ServerBI, ULSTraceLevel.High, string.Format(CultureInfo.InvariantCulture, "Data Connection metadata read failure stack trace: {0}", new object[1] { ex.ToString() }));
			}
		}
	}

	protected virtual void LoadXlMetadataItemsFromNode(XmlNode groupNode)
	{
		XmlNodeList childMetadataItemNodes = GetChildMetadataItemNodes(groupNode);
		if (childMetadataItemNodes == null || childMetadataItemNodes.Count == 0)
		{
			return;
		}
		MetadataItemXl metadataItemXl = null;
		for (int i = 0; i < childMetadataItemNodes.Count; i++)
		{
			try
			{
				metadataItemXl = new MetadataItemXl(_helpersFactory, childMetadataItemNodes[i]);
				MetadataItemBaseWithState metadataItemBaseWithState = new MetadataItemBaseWithState(metadataItemXl, isActive: true);
				string[] allReferencedDataConnectionIds = metadataItemXl.GetAllReferencedDataConnectionIds();
				foreach (string itemId in allReferencedDataConnectionIds)
				{
					int num = FindMetadataItemIndexById(itemId);
					if (num == -1)
					{
						metadataItemBaseWithState.IsActive = false;
						continue;
					}
					MetadataItemBaseWithState metadataItemBaseWithState2 = _items[num];
					if (!_itemDependencies.ContainsKey(metadataItemBaseWithState2.Item))
					{
						_itemDependencies.Add(metadataItemBaseWithState2.Item, new List<MetadataItemBaseWithState>());
					}
					_itemDependencies[metadataItemBaseWithState2.Item].Add(metadataItemBaseWithState);
					metadataItemBaseWithState.IsActive &= metadataItemBaseWithState2.IsActive;
				}
				_items.Add(metadataItemBaseWithState);
			}
			catch (Exception ex)
			{
				ULS.SendTraceTag(1702066745u, ULSCat.msoulscat_PS_ServerBI, ULSTraceLevel.High, string.Format(CultureInfo.InvariantCulture, "Failed to read the metadata for {0} {1}: {2}", new object[3]
				{
					(metadataItemXl == null) ? "a" : ("'" + metadataItemXl.Id + "'"),
					groupNode.Name.Equals("Reports", StringComparison.Ordinal) ? "Sample Report" : "Template",
					ex.Message
				}));
				ULS.SendTraceTag(1702113328u, ULSCat.msoulscat_PS_ServerBI, ULSTraceLevel.High, string.Format(CultureInfo.InvariantCulture, "{0} metadata read failure stack trace: {1}", new object[2]
				{
					groupNode.Name.Equals("Reports", StringComparison.Ordinal) ? "Sample Report" : "Template",
					ex.ToString()
				}));
			}
			metadataItemXl = null;
		}
	}

	private void SetDependentsActiveState(MetadataItemBaseWithState item, bool active)
	{
		List<MetadataItemBaseWithState> list = _itemDependencies[item.Item];
		if (list == null)
		{
			return;
		}
		foreach (MetadataItemBaseWithState item2 in list)
		{
			item2.IsActive = true;
		}
	}

	private Stream OpenMetadataFileWithValidation(string fileName)
	{
		if (!File.Exists(fileName))
		{
			throw new PsReportCenterException(PsReportCenterException.ErrorCodes.FailedToLoadMetadata, string.Format(CultureInfo.InvariantCulture, "Failed to open the metadata file '{0}': File not found", new object[1] { fileName }));
		}
		try
		{
			return File.OpenRead(fileName);
		}
		catch (PathTooLongException inner)
		{
			throw new PsReportCenterException(PsReportCenterException.ErrorCodes.FailedToLoadMetadata, string.Format(CultureInfo.InvariantCulture, "Failed to load metadata file '{0}': Invalid path specified (too long)", new object[1] { fileName }), inner);
		}
		catch (DirectoryNotFoundException inner2)
		{
			throw new PsReportCenterException(PsReportCenterException.ErrorCodes.FailedToLoadMetadata, string.Format(CultureInfo.InvariantCulture, "Failed to load metadata file '{0}': Path not found", new object[1] { fileName }), inner2);
		}
		catch (UnauthorizedAccessException inner3)
		{
			throw new PsReportCenterException(PsReportCenterException.ErrorCodes.FailedToLoadMetadata, string.Format(CultureInfo.InvariantCulture, "Failed to load metadata file '{0}': Access denided", new object[1] { fileName }), inner3);
		}
	}

	private static XmlNode GetDataConnectionsGroupNode(XmlDocument metadata)
	{
		XmlNodeList selectResults = metadata.SelectNodes(string.Format(CultureInfo.InvariantCulture, "{0}/{1}", new object[2] { "Metadata", "DataConnections" }));
		return MetadataXmlHelper.ValidateSingleNodeAndReturn(selectResults, "DataConnections");
	}

	private static XmlNode GetTemplatesGroupNode(XmlDocument metadata)
	{
		XmlNodeList selectResults = metadata.SelectNodes(string.Format(CultureInfo.InvariantCulture, "{0}/{1}", new object[2] { "Metadata", "Templates" }));
		return MetadataXmlHelper.ValidateSingleNodeAndReturn(selectResults, "Templates");
	}

	private static XmlNode GetReportsGroupNode(XmlDocument metadata)
	{
		XmlNodeList selectResults = metadata.SelectNodes(string.Format(CultureInfo.InvariantCulture, "{0}/{1}", new object[2] { "Metadata", "Reports" }));
		return MetadataXmlHelper.ValidateSingleNodeAndReturn(selectResults, "Reports");
	}

	private static XmlNodeList GetChildMetadataItemNodes(XmlNode groupNode)
	{
		switch (groupNode.Name)
		{
		case "DataConnections":
			return groupNode.SelectNodes("connection");
		case "Templates":
		case "Reports":
			return groupNode.SelectNodes("file");
		default:
			throw new NotImplementedException(string.Format(CultureInfo.InvariantCulture, "There is no code for getting the children of <{0}> nodes", new object[1] { groupNode.Name }));
		}
	}
}
