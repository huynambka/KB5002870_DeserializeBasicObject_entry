using System;
using System.Collections.Generic;
using System.IO;
using System.IO.Packaging;
using Microsoft.Office.Visio.Server.Model;

namespace Microsoft.Office.Visio.Server.IO;

internal class VsdxMetroPart
{
	internal ColorItem CurrentColorItem;

	internal int CurrentVarColorIndex;

	private PackagePart part;

	private Stream stream;

	private Dictionary<string, Uri> masterOrPageRelationshipToUriMap;

	private Dictionary<VObject, Uri> masterOrPageToPartUriMap;

	private List<LinkedStyleIDs> linkedStyleIDsList;

	private List<Tuple<Page, long>> backgroundPageList;

	private List<long> publishedForegoundPageIds;

	private bool allForegoundPagePublished;

	private List<long> refreshableDataIds;

	private bool allDataRefreshable;

	private bool rowDefLoaded;

	private bool loadingRowDef;

	public PackagePart Part => part;

	public Stream Stream => stream;

	public Dictionary<VObject, Uri> MasterOrPageToPartUriMap => masterOrPageToPartUriMap;

	public List<LinkedStyleIDs> LinkedStyleIDsList
	{
		get
		{
			return linkedStyleIDsList;
		}
		set
		{
			linkedStyleIDsList = value;
		}
	}

	public List<Tuple<Page, long>> BackgroundPageList
	{
		get
		{
			return backgroundPageList;
		}
		set
		{
			backgroundPageList = value;
		}
	}

	public object TargetModel { get; set; }

	public List<long> PublishedForegoundPageIds
	{
		set
		{
			publishedForegoundPageIds = value;
			if (value != null && value.Count > 0)
			{
				allForegoundPagePublished = false;
			}
		}
	}

	public int PublishedForegoundPageCount => publishedForegoundPageIds.Count;

	public int RefreshableDataCount => refreshableDataIds.Count;

	public List<long> RefreshableDataIds
	{
		set
		{
			refreshableDataIds = value;
			if (value != null && value.Count > 0)
			{
				allDataRefreshable = false;
			}
		}
	}

	public bool NoPublishedForegroundPage
	{
		get
		{
			if (!allForegoundPagePublished)
			{
				return publishedForegoundPageIds.Count == 0;
			}
			return false;
		}
	}

	public bool NoRefreshableData
	{
		get
		{
			if (!allDataRefreshable)
			{
				return refreshableDataIds.Count == 0;
			}
			return false;
		}
	}

	internal bool RowDefLoaded
	{
		get
		{
			return rowDefLoaded;
		}
		set
		{
			rowDefLoaded = value;
		}
	}

	internal bool LoadingRowDef
	{
		get
		{
			return loadingRowDef;
		}
		set
		{
			loadingRowDef = value;
		}
	}

	public VsdxMetroPart(PackagePart part, bool mastersOrPagesPart = false)
	{
		this.part = part;
		stream = part.GetStream();
		allForegoundPagePublished = true;
		allDataRefreshable = true;
		TargetModel = null;
		if (!mastersOrPagesPart)
		{
			return;
		}
		masterOrPageRelationshipToUriMap = new Dictionary<string, Uri>();
		masterOrPageToPartUriMap = new Dictionary<VObject, Uri>();
		foreach (PackageRelationship relationship in Part.GetRelationships())
		{
			XmlNameID xmlNameID = XmlNameMap.GetXmlNameID(relationship.RelationshipType);
			if (xmlNameID == XmlNameID.PageRelationshipType || xmlNameID == XmlNameID.MasterRelationshipType)
			{
				Uri value = PackUriHelper.ResolvePartUri(Part.Uri, relationship.TargetUri);
				masterOrPageRelationshipToUriMap.Add(relationship.Id, value);
			}
		}
	}

	public void Close()
	{
		if (stream != null)
		{
			stream.Close();
		}
	}

	public Uri GetContentMetroPartUriBy(string metroRelationshipID)
	{
		if (masterOrPageRelationshipToUriMap != null)
		{
			return masterOrPageRelationshipToUriMap[metroRelationshipID];
		}
		return null;
	}

	public void AddMasterOrPageToMetroPartUriPair(VObject masterOrPage, Uri metroPartUri)
	{
		if (MasterOrPageToPartUriMap != null)
		{
			MasterOrPageToPartUriMap.Add(masterOrPage, metroPartUri);
		}
	}

	public PackagePart GetRelatedPart(string relationshipID)
	{
		return XmlLoadUtility.GetRelatedPart(Part, relationshipID, null);
	}

	public void LoadMasterContentOnDemand(Master master)
	{
		if (object.ReferenceEquals(master.Shapes, ShapeContainer.Empty))
		{
			MetroHandler.LoadMaster(Part.Package, master);
		}
	}

	public void AddPublishedPage(long id)
	{
		if (publishedForegoundPageIds == null)
		{
			throw new InvalidOperationException("No published page ID set exists");
		}
		if (allForegoundPagePublished)
		{
			allForegoundPagePublished = false;
		}
		publishedForegoundPageIds.Add(id);
	}

	public void AddRefreshableData(long id)
	{
		if (refreshableDataIds == null)
		{
			throw new InvalidOperationException("No refreshable data ID set exists");
		}
		if (allDataRefreshable)
		{
			allDataRefreshable = false;
		}
		refreshableDataIds.Add(id);
	}

	public bool IsForegoundPagePublished(Page page)
	{
		if (page.IsBackground)
		{
			throw new ArgumentException(null, "page");
		}
		if (allForegoundPagePublished)
		{
			return true;
		}
		return publishedForegoundPageIds.Contains(page.ID);
	}

	public bool IsDataRefreshable(long recordsetID)
	{
		if (allDataRefreshable)
		{
			return true;
		}
		return refreshableDataIds.Contains(recordsetID);
	}

	public void MarkZeroPublishedPage()
	{
		allForegoundPagePublished = false;
	}

	public void MarkZeroRefreshableData()
	{
		allDataRefreshable = false;
	}
}
