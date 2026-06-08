using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Web;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.Portal.WebControls;

internal abstract class ProjectSummaryPanelInfo
{
	internal const uint ItemsPerColumn = 3u;

	internal const uint MaxColumns = 6u;

	internal const uint MaxQueryItems = 100u;

	internal static readonly string[] SupportedDateFields = new string[3] { "DueDate", "CommitmentFinish", "EventDate" };

	protected ProjectSummaryPanelConfig _panelConfig;

	protected uint _itemCount;

	protected ProjectSummaryInfo _info;

	private List<SPListItem> _items = new List<SPListItem>();

	private string _baseId;

	private uint? _allowedColumns;

	private uint? _desiredColumns;

	public uint AllowedColumns
	{
		get
		{
			return Math.Min(_allowedColumns ?? DesiredColumns, 6u);
		}
		set
		{
			_allowedColumns = value;
		}
	}

	public uint AllowedItems => checked(AllowedColumns * 3);

	protected virtual string CssClassForPanelTitleItemCount => null;

	protected virtual string CssClassForPreviewItemCount => null;

	public uint DesiredColumns
	{
		get
		{
			checked
			{
				if (!_desiredColumns.HasValue)
				{
					_desiredColumns = 0u;
					if (_itemCount != 0)
					{
						_desiredColumns = (uint)unchecked(checked(unchecked((ulong)_itemCount) + 3uL - 1) / 3);
						_desiredColumns = Math.Min(_desiredColumns.Value, 6u);
					}
				}
				return _desiredColumns.Value;
			}
		}
	}

	public string FormattedPanelPreview => GetFormattedPanelInfo(CssClassForPreviewItemCount);

	public string FormattedPanelTitle => GetFormattedPanelInfo(CssClassForPanelTitleItemCount);

	public IEnumerable<SPListItem> Items => _items;

	internal uint ItemCount => _itemCount;

	public abstract string NoItemsText { get; }

	protected string PanelTitle => _panelConfig.Title;

	internal string[] ListUrls => _panelConfig.ListUrls;

	protected virtual bool SortAscending => true;

	public abstract string PanelInternalName { get; }

	protected ProjectSummaryPanelInfo(ProjectSummaryInfo info, ProjectSummaryPanelConfig panelConfig, string baseId)
	{
		_info = info;
		_panelConfig = panelConfig;
		_baseId = baseId;
	}

	public static ProjectSummaryPanelInfo Create(ProjectSummaryInfo info, ProjectSummaryPanelConfig panelConfig, string baseId)
	{
		if (panelConfig.IsLatePanel)
		{
			return new ProjectSummaryLatePanel(info, panelConfig, baseId);
		}
		return new ProjectSummaryUpcomingPanel(info, panelConfig, baseId);
	}

	public static string GenerateItemAddress(SPListItem item)
	{
		//IL_0049: Unknown result type (might be due to invalid IL or missing references)
		//IL_004e: Unknown result type (might be due to invalid IL or missing references)
		return SPUtility.ConcatUrls(SPUtility.GetWebLayoutsFolder(item.Web), string.Format(CultureInfo.InvariantCulture, "listform.aspx?PageType={0}&ListId={1}&ID={2}&ContentTypeID={3}&Source={4}", 4, item.ParentList.ID, ((SPItem)item).ID, ((object)item.ContentTypeId/*cast due to .constrained prefix*/).ToString(), SPHttpUtility.UrlKeyValueEncode(SPUtility.GetPageUrlPath(HttpContext.Current))));
	}

	public static string GenerateNewItemAddress(SPList list)
	{
		return SPUtility.ConcatUrls(SPUtility.GetWebLayoutsFolder(list.ParentWeb), string.Format(CultureInfo.InvariantCulture, "listform.aspx?PageType={0}&ListId={1}&Source={2}", new object[3]
		{
			8,
			list.ID,
			SPHttpUtility.UrlKeyValueEncode(SPUtility.GetPageUrlPath(HttpContext.Current))
		}));
	}

	public virtual string GetAssignedToTextForItem(SPListItem item)
	{
		string result = null;
		if (((SPItem)item).Fields.ContainsField("AssignedTo"))
		{
			SPFieldUser field = default(SPFieldUser);
			ref SPFieldUser reference = ref field;
			SPField fieldByInternalName = ((SPItem)item).Fields.GetFieldByInternalName("AssignedTo");
			reference = (SPFieldUser)(object)((fieldByInternalName is SPFieldUser) ? fieldByInternalName : null);
			object obj = ((SPItem)item)["AssignedTo"];
			SPFieldUserValueCollection val = (SPFieldUserValueCollection)((obj is SPFieldUserValueCollection) ? obj : null);
			if (val != null && ((List<SPFieldUserValue>)(object)val).Count != 0 && field != null)
			{
				field.Presence = true;
				result = string.Format(CultureInfo.InvariantCulture, StringResourceManager.GetString((LocStringId)8228), new object[1] { string.Concat("<span class='ms-psum-assignTo'>", string.Concat(((IEnumerable<SPFieldUserValue>)val).Select((SPFieldUserValue user) => ((SPField)field).GetFieldValueAsHtml((object)user) + " ")), "</span>") });
			}
		}
		return result;
	}

	protected static DateTime GetDateForItem(SPListItem item)
	{
		string text = SupportedDateFields.FirstOrDefault((string field) => ((SPItem)item).Fields.ContainsField(field) && ((SPItem)item)[field] != null);
		if (text == null)
		{
			throw new InvalidOperationException("An item was seleced for the late or upcoming panel, but the item had no date fields.");
		}
		return (DateTime)((SPItem)item)[text];
	}

	protected static bool DoesItemHaveDate(SPListItem item)
	{
		return SupportedDateFields.FirstOrDefault((string field) => ((SPItem)item).Fields.ContainsField(field) && ((SPItem)item)[field] != null) != null;
	}

	internal static bool IsItemIncompleted(SPListItem item)
	{
		if (((SPItem)item).Fields.Contains(SPBuiltInFieldId.PercentComplete))
		{
			if (item[SPBuiltInFieldId.PercentComplete] != null)
			{
				return (double)item[SPBuiltInFieldId.PercentComplete] < 1.0;
			}
			return true;
		}
		return true;
	}

	public virtual string GetDateTextForItem(SPListItem item)
	{
		DateTime dateForItem = GetDateForItem(item);
		int num = checked((int)Math.Floor(dateForItem.Date.Subtract(ProjectSite.SharePointToday).TotalDays));
		string text = num switch
		{
			0 => StringResourceManager.GetString((LocStringId)8253), 
			1 => StringResourceManager.GetString((LocStringId)8254), 
			-1 => StringResourceManager.GetString((LocStringId)8235), 
			_ => dateForItem.ToString("d", CultureInfo.CurrentCulture), 
		};
		if (ShouldShowTimeForItem(item))
		{
			text = string.Format(CultureInfo.InvariantCulture, StringResourceManager.GetString((LocStringId)8237), new object[2]
			{
				text,
				dateForItem.ToString("t", CultureInfo.CurrentCulture)
			});
		}
		if (num < 0)
		{
			text = string.Format(CultureInfo.InvariantCulture, "<span class='ms-psum-late'>{0}</span>", new object[1] { text });
		}
		if (((SPItem)item).Fields.ContainsField("PercentComplete"))
		{
			text = string.Format(CultureInfo.InvariantCulture, StringResourceManager.GetString((LocStringId)8236), new object[1] { text });
		}
		return text;
	}

	private string GetFormattedPanelInfo(string cssClassForItemCount)
	{
		string text = ((_itemCount >= 100) ? StringResourceManager.GetString((LocStringId)8227) : _itemCount.ToString(CultureInfo.CurrentCulture));
		string text2 = (string.IsNullOrEmpty(_baseId) ? string.Empty : string.Format(CultureInfo.InvariantCulture, " id='{0}_{1}_ItemCount'", new object[2] { _baseId, PanelInternalName }));
		string text3 = (string.IsNullOrEmpty(cssClassForItemCount) ? string.Empty : string.Format(CultureInfo.InvariantCulture, " class='{0}'", new object[1] { cssClassForItemCount }));
		text = string.Format(CultureInfo.InvariantCulture, "<span{1}{2}>{0}</span>", new object[3] { text, text2, text3 });
		string text4 = string.Format(CultureInfo.InvariantCulture, StringResourceManager.GetString((LocStringId)8250), new object[2] { text, PanelTitle });
		string panelTitleLinkUrl = GetPanelTitleLinkUrl();
		if (!string.IsNullOrEmpty(panelTitleLinkUrl))
		{
			return string.Format(CultureInfo.InvariantCulture, "<a class='ms-listlink' style='display:inline-block' href=\"{0}\">{1}</a>", new object[2] { panelTitleLinkUrl, text4 });
		}
		return text4;
	}

	protected abstract string GetPanelTitleLinkUrl();

	protected abstract bool DoesItemBelongToPanel(SPListItem item);

	private static bool ShouldShowTimeForItem(SPListItem item)
	{
		return item.ParentList.TemplateFeatureId == ProjectSite.EventListFeatureUid;
	}

	internal void LoadItems(IEnumerable<SPListItem> items)
	{
		_items.AddRange(items.Where((SPListItem item) => DoesItemBelongToPanel(item)));
	}

	internal virtual void ProcessItems()
	{
		_items = (SortAscending ? _items.OrderBy((SPListItem item) => GetDateForItem(item)) : _items.OrderByDescending((SPListItem item) => GetDateForItem(item))).Take(100).ToList();
		_itemCount = checked((uint)_items.Count);
	}
}
