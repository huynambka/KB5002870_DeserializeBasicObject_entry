using System;
using System.Collections.Generic;
using Microsoft.Office.DocumentManagement.Internal;
using Microsoft.Office.RecordsManagement.Preservation;
using Microsoft.Office.Server.Search.Discovery.Internal;
using Microsoft.SharePoint;
using Microsoft.SharePoint.WebControls;

namespace Microsoft.Office.Server.Discovery;

public class SourceGroup
{
	internal const int MB_Size = 1048576;

	private BaseSourceGroup sourceGroup;

	internal Case ParentCase => sourceGroup.ParentCase;

	public Guid HoldId => sourceGroup.HoldId;

	public string Name
	{
		get
		{
			return sourceGroup.Name;
		}
		set
		{
			sourceGroup.Name = value;
		}
	}

	internal IList<Source> Sources => sourceGroup.Sources;

	public SourceCollection Sources_Client => sourceGroup.Sources_Client;

	public string Query
	{
		get
		{
			return sourceGroup.Query;
		}
		set
		{
			sourceGroup.Query = value;
		}
	}

	internal List<PickerEntity> AuthorFilter
	{
		get
		{
			return sourceGroup.AuthorFilter;
		}
		set
		{
			sourceGroup.AuthorFilter = value;
		}
	}

	public DateTime DateStartFilter
	{
		get
		{
			return sourceGroup.DateStartFilter;
		}
		set
		{
			sourceGroup.DateStartFilter = value;
		}
	}

	public DateTime DateEndFilter
	{
		get
		{
			return sourceGroup.DateEndFilter;
		}
		set
		{
			sourceGroup.DateEndFilter = value;
		}
	}

	public int ItemHoldPeriod
	{
		get
		{
			return sourceGroup.ItemHoldPeriod;
		}
		set
		{
			sourceGroup.ItemHoldPeriod = value;
		}
	}

	public HoldPeriodType ItemHoldPeriodType
	{
		get
		{
			return sourceGroup.ItemHoldPeriodType;
		}
		set
		{
			sourceGroup.ItemHoldPeriodType = value;
		}
	}

	public HoldPeriodSourceColumn ItemHoldPeriodUseCreated
	{
		get
		{
			return sourceGroup.ItemHoldPeriodUseCreated;
		}
		set
		{
			sourceGroup.ItemHoldPeriodUseCreated = value;
		}
	}

	public string DomainFilter
	{
		get
		{
			return sourceGroup.DomainFilter;
		}
		set
		{
			sourceGroup.DomainFilter = value;
		}
	}

	internal string SPPropertiesFilter => sourceGroup.SPPropertiesFilter;

	internal string ExPropertiesFilter => sourceGroup.ExPropertiesFilter;

	public bool Preserve
	{
		get
		{
			return sourceGroup.Preserve;
		}
		set
		{
			sourceGroup.Preserve = value;
		}
	}

	public double Items
	{
		get
		{
			return sourceGroup.Items;
		}
		set
		{
			sourceGroup.Items = value;
		}
	}

	public double Size
	{
		get
		{
			return sourceGroup.Size;
		}
		set
		{
			sourceGroup.Size = value;
		}
	}

	public string CanonicalId => sourceGroup.CanonicalId;

	internal bool BlockDelete => sourceGroup.BlockDelete;

	internal int ItemId => sourceGroup.ItemId;

	internal SPListItem Item => sourceGroup.Item;

	internal DateTime? HoldValidationProcessTime
	{
		get
		{
			if (Item.Properties.ContainsKey("HoldValidationProcessTime"))
			{
				return (DateTime?)Item.Properties["HoldValidationProcessTime"];
			}
			return null;
		}
		set
		{
			Item.Properties["HoldValidationProcessTime"] = value;
		}
	}

	internal DateTime? HoldValidationSuccessTime
	{
		get
		{
			if (Item.Properties.ContainsKey("HoldValidationSuccessTime"))
			{
				return (DateTime?)Item.Properties["HoldValidationSuccessTime"];
			}
			return null;
		}
		set
		{
			Item.Properties["HoldValidationSuccessTime"] = value;
		}
	}

	internal HoldValidationStatus? HoldValidationStatus
	{
		get
		{
			if (Item.Properties.ContainsKey("HoldValidationStatus") && Enum.TryParse<HoldValidationStatus>(Item.Properties["HoldValidationStatus"] as string, out var result))
			{
				return result;
			}
			return null;
		}
		set
		{
			if (value.HasValue)
			{
				Item.Properties["HoldValidationStatus"] = value.Value.ToString();
			}
		}
	}

	internal event EventHandler<EventArgs> Created;

	internal event EventHandler<EventArgs> Deleted;

	internal SourceGroup(SPListItem item, Case parentCase)
	{
		if (item == null)
		{
			throw new ArgumentNullException("item");
		}
		if (item.ParentList.TemplateFeatureId == DlcFeatureIds.EDiscoveryCaseResources)
		{
			sourceGroup = new EDiscoverySourceGroup(item, parentCase, this);
			return;
		}
		if (item.ParentList.TemplateFeatureId == DlcFeatureIds.TimeBasedHoldConsole)
		{
			sourceGroup = new TbhSourceGroup(item, parentCase, this);
			return;
		}
		throw new ArgumentException("item.ParentList");
	}

	public SourceGroup(SPListItem item)
		: this(item, null)
	{
	}

	public void Update()
	{
		sourceGroup.Update();
	}

	public void Delete()
	{
		sourceGroup.Delete();
	}

	public void AddSource(Source sourceToAdd)
	{
		sourceGroup.AddSource(sourceToAdd);
	}

	public void RemoveSource(Source sourceToRemove)
	{
		sourceGroup.RemoveSource(sourceToRemove);
	}

	public void ClearSources()
	{
		sourceGroup.ClearSources();
	}

	internal void SourceGroupCreated()
	{
		if (this.Created != null)
		{
			this.Created(this, new EventArgs());
		}
	}

	internal void SourceGroupDeleted()
	{
		if (this.Deleted != null)
		{
			this.Deleted(this, new EventArgs());
		}
	}

	internal string GetQuery(Source source)
	{
		return sourceGroup.GetQuery(source);
	}

	internal DiscoveryAction GetDiscoveryAction(DiscoveryActionType actionType, Source source, out SPListItem item)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return sourceGroup.GetDiscoveryAction(actionType, source, out item);
	}

	internal bool ContainsSourceId(int id)
	{
		return sourceGroup.ContainsSourceId(id);
	}

	internal bool TryGetSourceById(int id, out Source source)
	{
		return sourceGroup.TryGetSourceById(id, out source);
	}
}
