using System;
using System.Collections;
using System.Collections.Specialized;
using System.ComponentModel;
using System.Globalization;
using System.Security.Permissions;
using System.Text;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using Microsoft.Office.Server.Internal.Charting.Utilities;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.Office.Server.Internal.Charting.UI.WebControls;

[AspNetHostingPermission(SecurityAction.InheritanceDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[PermissionSet(SecurityAction.InheritanceDemand, Name = "FullTrust")]
[PermissionSet(SecurityAction.LinkDemand, Name = "FullTrust")]
public class ImageListControl : DataBoundControl, IPostBackDataHandler, IPostBackEventHandler
{
	private bool autoPostBack;

	private bool causesValidation = true;

	private bool appendDataBoundItems;

	private string imageUrlFormat = "{0}";

	private string dataValueField;

	private string dataValueFormatString;

	private string dataTextField;

	private string dataTextFormatString;

	private string dataImageUrlField;

	private string dataImageUrlFormatString;

	private string dataParentValueField;

	private string dataParentValueFormatString;

	private ImageListItemCollection items = new ImageListItemCollection();

	private BrowserTheme browserTheme;

	private int selectedIndex;

	private bool selectedIndexChangeFlag;

	private bool unbound;

	private ListSelectionMode selectionMode;

	private string customStylesheetUrl;

	private string resourceKey;

	private string onChangeJS;

	[Category("Appearance")]
	public BrowserTheme BrowserTheme
	{
		get
		{
			return browserTheme;
		}
		set
		{
			browserTheme = value;
		}
	}

	[Category("Appearance")]
	public string CustomStylesheetUrl
	{
		get
		{
			return customStylesheetUrl;
		}
		set
		{
			customStylesheetUrl = value;
		}
	}

	[Category("Behavior")]
	public bool AutoPostBack
	{
		get
		{
			return autoPostBack;
		}
		set
		{
			autoPostBack = value;
		}
	}

	[Category("Behavior")]
	public bool CausesValidation
	{
		get
		{
			return causesValidation;
		}
		set
		{
			causesValidation = value;
		}
	}

	[Category("Behavior")]
	public bool AppendDataBoundItems
	{
		get
		{
			return appendDataBoundItems;
		}
		set
		{
			appendDataBoundItems = value;
		}
	}

	[Category("Data")]
	public string DataValueField
	{
		get
		{
			return dataValueField;
		}
		set
		{
			dataValueField = value;
			if (base.Initialized)
			{
				OnDataPropertyChanged();
			}
		}
	}

	[Category("Data")]
	public string DataValueFormatString
	{
		get
		{
			return dataValueFormatString;
		}
		set
		{
			dataValueFormatString = value;
			if (base.Initialized)
			{
				OnDataPropertyChanged();
			}
		}
	}

	[Category("Data")]
	public string DataTextField
	{
		get
		{
			return dataTextField;
		}
		set
		{
			dataTextField = value;
			if (base.Initialized)
			{
				OnDataPropertyChanged();
			}
		}
	}

	[Category("Data")]
	public string DataTextFormatString
	{
		get
		{
			return dataTextFormatString;
		}
		set
		{
			dataTextFormatString = value;
			if (base.Initialized)
			{
				OnDataPropertyChanged();
			}
		}
	}

	[Category("Data")]
	public string DataImageUrlField
	{
		get
		{
			return dataImageUrlField;
		}
		set
		{
			dataImageUrlField = value;
			if (base.Initialized)
			{
				OnDataPropertyChanged();
			}
		}
	}

	[Category("Data")]
	public string DataImageUrlFormatString
	{
		get
		{
			return dataImageUrlFormatString;
		}
		set
		{
			dataImageUrlFormatString = value;
			if (base.Initialized)
			{
				OnDataPropertyChanged();
			}
		}
	}

	[Category("Data")]
	public string DataParentValueField
	{
		get
		{
			return dataParentValueField;
		}
		set
		{
			dataParentValueField = value;
			if (base.Initialized)
			{
				OnDataPropertyChanged();
			}
		}
	}

	[Category("Data")]
	public string DataParentValueFormatString
	{
		get
		{
			return dataParentValueFormatString;
		}
		set
		{
			dataParentValueFormatString = value;
			if (base.Initialized)
			{
				OnDataPropertyChanged();
			}
		}
	}

	[Category("Misc")]
	public string ImageUrlFormat
	{
		get
		{
			return imageUrlFormat;
		}
		set
		{
			imageUrlFormat = value;
		}
	}

	[Category("Misc")]
	[PersistenceMode(PersistenceMode.InnerProperty)]
	public ImageListItemCollection Items => items;

	[Category("Misc")]
	public string ResourceKey
	{
		get
		{
			return resourceKey;
		}
		set
		{
			resourceKey = value;
		}
	}

	[Browsable(false)]
	public string OnChangeJS
	{
		get
		{
			return onChangeJS;
		}
		set
		{
			onChangeJS = value;
		}
	}

	protected bool Unbound
	{
		get
		{
			return unbound;
		}
		set
		{
			unbound = value;
		}
	}

	public virtual ListSelectionMode SelectionMode
	{
		get
		{
			return selectionMode;
		}
		set
		{
			selectionMode = value;
		}
	}

	[Browsable(false)]
	public int SelectedIndex
	{
		get
		{
			return selectedIndex;
		}
		set
		{
			ClearSelection();
			Items[value].Selected = true;
			selectedIndex = value;
			selectedIndexChangeFlag = true;
		}
	}

	[Browsable(false)]
	public string SelectedValues
	{
		get
		{
			StringBuilder stringBuilder = new StringBuilder();
			foreach (ImageListItem item in Items)
			{
				if (item.Selected)
				{
					stringBuilder.Append(item.Value + ",");
				}
			}
			string text = stringBuilder.ToString();
			if (text.Length <= 0)
			{
				return "";
			}
			return text.Remove(checked(text.Length - 1), 1);
		}
		set
		{
			ClearSelection();
			if (value == null)
			{
				return;
			}
			string[] array = value.Split(',');
			string[] array2 = array;
			foreach (string index in array2)
			{
				ImageListItem imageListItem = Items[index];
				if (imageListItem != null)
				{
					imageListItem.Selected = true;
					selectedIndex = Items.IndexOf(Items[index]);
				}
			}
		}
	}

	[Browsable(false)]
	public ImageListItem SelectedItem => Items[selectedIndex];

	[Browsable(false)]
	protected string BrowserThemePath => browserTheme switch
	{
		BrowserTheme.Win2K => "Win2K", 
		BrowserTheme.MacOS => "MacOS", 
		_ => "WinXP", 
	};

	public event EventHandler SelectedIndexChanged;

	protected virtual void OnSelectedIndexChanged(EventArgs e)
	{
		if (this.SelectedIndexChanged != null)
		{
			this.SelectedIndexChanged(this, e);
		}
	}

	public void ClearSelection()
	{
		selectedIndex = -1;
		foreach (ImageListItem item in Items)
		{
			item.Selected = false;
		}
	}

	protected void SyncSelection()
	{
		if (SelectionMode != ListSelectionMode.Single)
		{
			return;
		}
		if (!selectedIndexChangeFlag)
		{
			for (int i = 0; i < Items.Count; i = checked(i + 1))
			{
				if (Items[i].Selected)
				{
					selectedIndex = i;
					return;
				}
			}
			selectedIndex = 0;
		}
		if (Items.Count > 0 && Items[selectedIndex] != null)
		{
			Items[selectedIndex].Selected = true;
		}
	}

	protected static void EnsureItemsExist()
	{
	}

	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	protected override void PerformSelect()
	{
		if (!base.IsBoundUsingDataSourceID)
		{
			OnDataBinding(EventArgs.Empty);
		}
		DataSourceView data = GetData();
		DataSourceSelectArguments arguments = new DataSourceSelectArguments();
		data.Select(arguments, OnDataSourceViewSelectCallback);
		base.RequiresDataBinding = false;
	}

	protected void OnDataSourceViewSelectCallback(IEnumerable data)
	{
		if (base.IsBoundUsingDataSourceID)
		{
			OnDataBinding(EventArgs.Empty);
		}
		PerformDataBinding(data);
		MarkAsDataBound();
		OnDataBound(EventArgs.Empty);
	}

	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	protected override void PerformDataBinding(IEnumerable data)
	{
		base.PerformDataBinding(data);
		if (base.DesignMode || data == null || dataValueField == null || dataTextField == null)
		{
			return;
		}
		if (!appendDataBoundItems)
		{
			Items.Clear();
		}
		foreach (object datum in data)
		{
			ImageListItem imageListItem = new ImageListItem();
			imageListItem.Value = ((dataValueFormatString != null) ? DataBinder.GetPropertyValue(datum, dataValueField, dataValueFormatString) : Convert.ToString(DataBinder.GetPropertyValue(datum, dataValueField), CultureInfo.InvariantCulture));
			imageListItem.Text = ((dataTextFormatString != null) ? DataBinder.GetPropertyValue(datum, dataTextField, dataTextFormatString) : Convert.ToString(DataBinder.GetPropertyValue(datum, dataTextField), CultureInfo.InvariantCulture));
			if (dataImageUrlField != null)
			{
				imageListItem.ImageUrl = ((dataImageUrlFormatString != null) ? DataBinder.GetPropertyValue(datum, dataImageUrlField, dataImageUrlFormatString) : Convert.ToString(DataBinder.GetPropertyValue(datum, dataImageUrlField), CultureInfo.InvariantCulture));
			}
			if (dataParentValueField != null)
			{
				imageListItem.ParentValue = ((dataParentValueFormatString != null) ? DataBinder.GetPropertyValue(datum, dataParentValueField, dataParentValueFormatString) : Convert.ToString(DataBinder.GetPropertyValue(datum, dataParentValueField), CultureInfo.InvariantCulture));
			}
			Items.Add(imageListItem);
		}
	}

	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	protected override object SaveControlState()
	{
		object obj = base.SaveControlState();
		return new object[7] { obj, selectedIndex, SelectedValues, autoPostBack, causesValidation, browserTheme, imageUrlFormat };
	}

	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	protected override void LoadControlState(object savedState)
	{
		base.LoadControlState(savedState);
		if (savedState != null)
		{
			object[] array = (object[])savedState;
			base.LoadViewState(array[0]);
			selectedIndex = (int)array[1];
			SelectedValues = (string)array[2];
			autoPostBack = (bool)array[3];
			causesValidation = (bool)array[4];
			browserTheme = (BrowserTheme)array[5];
			imageUrlFormat = (string)array[6];
		}
	}

	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	protected override object SaveViewState()
	{
		object obj = base.SaveViewState();
		return new object[2]
		{
			obj,
			ImageListItemCollection.SaveToCsvString(Items)
		};
	}

	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	protected override void LoadViewState(object savedState)
	{
		if (savedState != null)
		{
			object[] array = (object[])savedState;
			base.LoadViewState(array[0]);
			items = ImageListItemCollection.LoadFromCsvString((string)array[1]);
		}
	}

	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	protected override void AddParsedSubObject(object obj)
	{
		if (obj is ImageListItem item)
		{
			Items.Add(item);
		}
	}

	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	protected override void OnInit(EventArgs e)
	{
		base.OnInit(e);
		if (Page != null)
		{
			Page.RegisterRequiresPostBack(this);
			Page.RegisterRequiresControlState(this);
		}
	}

	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	protected override void OnLoad(EventArgs e)
	{
		base.OnLoad(e);
	}

	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	protected override void OnDataBinding(EventArgs e)
	{
		base.OnDataBinding(e);
	}

	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	protected override void OnPreRender(EventArgs e)
	{
		base.OnPreRender(e);
		EnsureItemsExist();
		SyncSelection();
		Items.SortByParent();
		Page.ClientScript.RegisterClientScriptBlock(GetType(), "Js_EventHelper", string.Format(CultureInfo.InvariantCulture, "<script type=\"text/javascript\" language=\"javascript\" src=\"{0}\"></script>", new object[1] { Constant.Path.ContextLayoutsFolder + "/Chart/WebControls/Resources/EventHelper.js" }));
		Page.ClientScript.RegisterClientScriptBlock(GetType(), "Js_ImageListItem", string.Format(CultureInfo.InvariantCulture, "<script type=\"text/javascript\" language=\"javascript\" src=\"{0}\"></script>", new object[1] { Constant.Path.ContextLayoutsFolder + "/Chart/WebControls/Resources/ImageListItem.js" }));
	}

	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	protected override void RenderContents(HtmlTextWriter writer)
	{
		base.RenderContents(writer);
	}

	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	public virtual bool LoadPostData(string postDataKey, NameValueCollection postCollection)
	{
		Verify.ArgumentNotNull(postCollection, "postCollection", 0u, ULSCat.msoulscat_mosschart);
		if (Enabled && Visible)
		{
			string selectedValues = SelectedValues;
			string text = (SelectedValues = ((SelectionMode == ListSelectionMode.Single) ? postCollection[ClientID] : postCollection[ClientID + "_M"]));
			if (selectedValues == null || selectedValues != text)
			{
				return true;
			}
		}
		return false;
	}

	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	public virtual void RaisePostDataChangedEvent()
	{
		OnSelectedIndexChanged(EventArgs.Empty);
	}

	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	public void RaisePostBackEvent(string eventArgument)
	{
		if (eventArgument == "selectedIndexChanged")
		{
			OnSelectedIndexChanged(EventArgs.Empty);
		}
	}
}
