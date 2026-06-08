using System;
using System.Collections;
using System.Collections.Generic;
using System.Collections.Specialized;
using System.ComponentModel;
using System.Data;
using System.Globalization;
using System.IO;
using System.Security.Permissions;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls.WebParts;
using Microsoft.Office.InfoPath.Server.Administration;
using Microsoft.Office.InfoPath.Server.DocumentLifetime;
using Microsoft.Office.InfoPath.Server.DocumentLifetime.PartToPartScript;
using Microsoft.Office.InfoPath.Server.Resources;
using Microsoft.Office.InfoPath.Server.Serialization;
using Microsoft.Office.InfoPath.Server.SolutionLifetime;
using Microsoft.Office.InfoPath.Server.Util;
using Microsoft.Office.Server.Diagnostics;
using Microsoft.SharePoint;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;
using Microsoft.SharePoint.WebControls;
using Microsoft.SharePoint.WebPartPages;
using Microsoft.SharePoint.WebPartPages.Communication;

namespace Microsoft.Office.InfoPath.Server.Controls.WebUI;

[MdsCompliant(IsCompliant = false)]
[ToolboxItem(false)]
public sealed class BrowserFormWebPart : WebPart, IWebPartRow, IListWebPart, IRelatedFormWebPart, IWebPartConnectionCompatibility, IWebPartPageComponentProvider
{
	private XmlFormView _form;

	private int _controlId;

	private string _formLocation;

	private string _defaultView;

	private SubmitBehavior _submitBehavior;

	private string _contentTypeId;

	private ListFormMode _listFormMode;

	private bool _showFormRibbon;

	private bool _sendDataOnPostback;

	private ToolPart[] _toolparts;

	private string _inlineErrorMessage;

	private bool _inlineErrorMessageFatal;

	private bool _dataBindCalled;

	private string _webPartId;

	private DataTable _consumerTable;

	private DataTable _providerTable;

	private PropertyDescriptorCollection _consumerParametersSchema;

	private PropertyDescriptorCollection _providerParametersSchema;

	private bool _usedDisplayNames;

	private IWebPartRow _rowProvider;

	private DataRowView _rowConsumerData;

	private string _rowConsumerListItemId;

	private string _rowConsumerFilename;

	private IWebPartParameters _paramProvider;

	private bool _paramConsumerDataUpdated;

	private IDictionary _paramConsumerData;

	private List<RowCallback> _rowProviderCallbacks;

	private Guid _listId = Guid.Empty;

	private PAGETYPE _pageType;

	private SPViewFlags _viewFlags;

	private int _viewId;

	private bool? _isListItemPage;

	private bool CanDisplayToolPart
	{
		get
		{
			if (((WebPart)this).IsShared && ((WebPart)this).HasUserData)
			{
				return false;
			}
			return true;
		}
	}

	private BrowserFormToolPart ToolPart
	{
		get
		{
			if (_toolparts != null)
			{
				return _toolparts[0] as BrowserFormToolPart;
			}
			return null;
		}
	}

	protected override bool OverflowAuto => false;

	internal bool Designing
	{
		get
		{
			if (!((Control)this).DesignMode)
			{
				return ((Control)(object)this).Parent is WebPartPreview;
			}
			return true;
		}
	}

	[ManagedLink(Fixup = true)]
	public string FormLocation
	{
		get
		{
			return _formLocation;
		}
		set
		{
			if (_formLocation != value && (!string.IsNullOrEmpty(_formLocation) || !string.IsNullOrEmpty(value)))
			{
				ULS.SendTraceTag(1819965239u, ULSCat.msoulscat_formservices_runtime, ULSTraceLevel.Verbose, "BrowserFormWebPart: Changing the SharePoint location from {0} to {1}", _formLocation, value);
				ResetForm();
				_formLocation = value;
			}
		}
	}

	public string ContentTypeId
	{
		get
		{
			return _contentTypeId;
		}
		set
		{
			if (_contentTypeId != value)
			{
				ULS.SendTraceTag(1819965240u, ULSCat.msoulscat_formservices_runtime, ULSTraceLevel.Verbose, "BrowserFormWebPart: Changing the content type id from {0} to {1}", _contentTypeId, value);
				if (!string.IsNullOrEmpty(_formLocation))
				{
					ResetForm();
				}
				_contentTypeId = value;
			}
		}
	}

	public string DefaultView
	{
		get
		{
			return _defaultView;
		}
		set
		{
			if (_defaultView != value)
			{
				ULS.SendTraceTag(1819965241u, ULSCat.msoulscat_formservices_runtime, ULSTraceLevel.Verbose, "BrowserFormWebPart: Changing the view from {0} to {1}", _defaultView, value);
				ResetForm();
				_defaultView = value;
			}
		}
	}

	public bool ShowFormRibbon
	{
		get
		{
			return _showFormRibbon;
		}
		set
		{
			if (_showFormRibbon != value)
			{
				ULS.SendTraceTag(1819965488u, ULSCat.msoulscat_formservices_runtime, ULSTraceLevel.Verbose, "BrowserFormWebPart: Changing the ribbon visibility from {0} to {1}", _showFormRibbon, value);
				ResetForm();
				_showFormRibbon = value;
			}
		}
	}

	public bool SendDataOnPostback
	{
		get
		{
			return _sendDataOnPostback;
		}
		set
		{
			_sendDataOnPostback = value;
		}
	}

	public SubmitBehavior SubmitBehavior
	{
		get
		{
			return _submitBehavior;
		}
		set
		{
			if (_submitBehavior != value)
			{
				ULS.SendTraceTag(1819965489u, ULSCat.msoulscat_formservices_runtime, ULSTraceLevel.Verbose, "BrowserFormWebPart: Changing the SubmitBehavior from {0} to {1}", _submitBehavior, value);
				_submitBehavior = value;
				SetSubmitBehaviorInternal(_submitBehavior);
			}
		}
	}

	public ListFormMode ListFormMode
	{
		get
		{
			return _listFormMode;
		}
		set
		{
			_listFormMode = value;
		}
	}

	private string WebPartId
	{
		get
		{
			if (string.IsNullOrEmpty(_webPartId))
			{
				_webPartId = ((Control)(object)this).UniqueID.Replace('$', '_');
			}
			return _webPartId;
		}
	}

	private string PostbackData => WebPartId + "__PostbackData";

	internal DataTable ConsumerTable
	{
		get
		{
			if (_consumerTable == null)
			{
				_consumerTable = GetTable(input: true);
			}
			return _consumerTable;
		}
	}

	internal DataTable ProviderTable
	{
		get
		{
			if (_providerTable == null)
			{
				_providerTable = GetTable(input: false);
			}
			return _providerTable;
		}
	}

	internal PropertyDescriptorCollection SchemaParameterConsumer
	{
		get
		{
			if (_consumerParametersSchema == null)
			{
				_consumerParametersSchema = GetSchema(input: true);
			}
			return _consumerParametersSchema;
		}
	}

	internal PropertyDescriptorCollection SchemaParameterProvider
	{
		get
		{
			if (_providerParametersSchema == null)
			{
				_providerParametersSchema = GetSchema(input: false);
			}
			return _providerParametersSchema;
		}
	}

	internal bool UsesMasterDetailsConsumerWebPartConnection => _rowProvider != null;

	internal bool ProvidesWebPartData
	{
		get
		{
			if (!UsesMasterDetailsConsumerWebPartConnection)
			{
				if (_rowProviderCallbacks != null)
				{
					return _rowProviderCallbacks.Count > 0;
				}
				return false;
			}
			return true;
		}
	}

	internal bool ConsumesWebPartParameterData => _paramProvider != null;

	PropertyDescriptorCollection IWebPartRow.Schema => SchemaParameterProvider;

	Guid IListWebPart.ListId
	{
		[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
		[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
		get
		{
			return _listId;
		}
		[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
		[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
		set
		{
			_listId = value;
			UpdateListItemPageMode();
		}
	}

	PAGETYPE IListWebPart.PageType
	{
		[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
		[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
		get
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			return _pageType;
		}
		[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
		[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
		set
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			//IL_0002: Unknown result type (might be due to invalid IL or missing references)
			_pageType = value;
			UpdateListItemPageMode();
		}
	}

	SPViewFlags IListWebPart.ViewFlags
	{
		[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
		[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
		get
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			return _viewFlags;
		}
		[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
		[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
		set
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			//IL_0002: Unknown result type (might be due to invalid IL or missing references)
			_viewFlags = value;
		}
	}

	int IListWebPart.ViewId
	{
		[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
		[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
		get
		{
			return _viewId;
		}
		[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
		[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
		set
		{
			_viewId = value;
		}
	}

	public WebPartContextualInfo WebPartContextualInfo
	{
		[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
		get
		{
			//IL_004c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0052: Expected O, but got Unknown
			EnsureDataBinding();
			WebPartContextualInfo val = null;
			if (_form != null)
			{
				SPList sPListFromLocation = GetSPListFromLocation(FormLocation);
				EnsureFormId();
				val = _form.CreateWebPartContextualInfo(RibbonID, ListFormMode == ListFormMode.ReadOnly, !(sPListFromLocation is SPDocumentLibrary));
			}
			if (val == null)
			{
				return new WebPartContextualInfo();
			}
			return val;
		}
	}

	internal string RibbonID => ((Control)(object)this).ID;

	bool IRelatedFormWebPart.SupportsRelatedWebPartConnections
	{
		[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
		[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
		get
		{
			return true;
		}
	}

	internal bool IsListItemForm
	{
		get
		{
			if (!(_listId != Guid.Empty))
			{
				if (!string.IsNullOrEmpty(FormLocation))
				{
					return FormLocation.StartsWith("~list/", StringComparison.OrdinalIgnoreCase);
				}
				return false;
			}
			return true;
		}
	}

	private bool IsListItemPage
	{
		get
		{
			//IL_007a: Unknown result type (might be due to invalid IL or missing references)
			if (!_isListItemPage.HasValue)
			{
				if (((Control)(object)this).Page is WikiEditPage)
				{
					_isListItemPage = false;
				}
				else if (SPContext.Current != null && SPContext.Current.ContextPageInfo != null && SPContext.Current.ContextPageInfo.ItemId != 0)
				{
					_isListItemPage = false;
				}
				else if (SPContext.Current != null && SPContext.Current.FormContext != null && (int)SPContext.Current.FormContext.FormMode == 0)
				{
					_isListItemPage = false;
				}
				else
				{
					_isListItemPage = true;
				}
			}
			return _isListItemPage == true;
		}
	}

	internal bool ProvidesCrossPageData
	{
		get
		{
			//IL_0030: Unknown result type (might be due to invalid IL or missing references)
			//IL_0036: Expected O, but got Unknown
			if (((Control)(object)this).Page != null)
			{
				WebPartManager currentWebPartManager = WebPartManager.GetCurrentWebPartManager(((Control)(object)this).Page);
				SPWebPartManager val = (SPWebPartManager)(object)((currentWebPartManager is SPWebPartManager) ? currentWebPartManager : null);
				if (val != null)
				{
					foreach (SPWebPartConnection item in (CollectionBase)(object)val.SPWebPartConnections)
					{
						SPWebPartConnection val2 = item;
						if ((object)val2.Provider == this && IsCrossPage(val2))
						{
							return true;
						}
					}
				}
			}
			return false;
		}
	}

	public BrowserFormWebPart()
	{
		//IL_0089: Unknown result type (might be due to invalid IL or missing references)
		_submitBehavior = SubmitBehavior.KeepOpen;
		if (!Designing && ((Control)(object)this).Controls.Count > 0)
		{
			int index = 0;
			if (((Control)(object)this).Controls[0] is InformationBar)
			{
				index = 1;
			}
			ULS.SendTraceTag(1819965233u, ULSCat.msoulscat_formservices_runtime, ULSTraceLevel.Verbose, "BrowserFormWebPart: Constructor found a form already in the controls");
			_form = ((Control)(object)this).Controls[index] as XmlFormView;
		}
		_listFormMode = ListFormMode.Editable;
		_showFormRibbon = true;
		_sendDataOnPostback = true;
		_pageType = (PAGETYPE)(-1);
		((Control)this).Init += BrowserFormWebPart_Init;
		((Control)this).Load += BrowserFormWebPart_Load;
		((Control)this).PreRender += BrowserFormWebPart_PreRender;
		((WebPart)this).UseDefaultStyles = false;
	}

	private void InitializeToolParts()
	{
		//IL_003c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0042: Expected O, but got Unknown
		//IL_0065: Unknown result type (might be due to invalid IL or missing references)
		//IL_006b: Expected O, but got Unknown
		//IL_0028: Unknown result type (might be due to invalid IL or missing references)
		//IL_002e: Expected O, but got Unknown
		//IL_0035: Unknown result type (might be due to invalid IL or missing references)
		//IL_003b: Expected O, but got Unknown
		if (CanDisplayToolPart)
		{
			_toolparts = (ToolPart[])(object)new ToolPart[3];
			_toolparts[0] = (ToolPart)(object)new BrowserFormToolPart();
			_toolparts[1] = (ToolPart)new WebPartToolPart();
			_toolparts[2] = (ToolPart)new CustomPropertyToolPart();
		}
		else
		{
			WebPartToolPart val = new WebPartToolPart();
			val.Expand((Categories)0);
			_toolparts = (ToolPart[])(object)new ToolPart[2];
			_toolparts[0] = (ToolPart)(object)val;
			_toolparts[1] = (ToolPart)new CustomPropertyToolPart();
		}
	}

	public override ToolPart[] GetToolParts()
	{
		if (_toolparts == null)
		{
			InitializeToolParts();
		}
		return _toolparts;
	}

	private void BrowserFormWebPart_Init(object sender, EventArgs e)
	{
		if (((Control)(object)this).Page.IsPostBack)
		{
			LoadPostbackData();
		}
	}

	private void BrowserFormWebPart_Load(object sender, EventArgs e)
	{
		if (!Designing && ((Control)(object)this).Page.IsCallback)
		{
			AssignFiles(ignorePostbackDataOnInit: false);
		}
	}

	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	protected override bool RequiresWebPartClientScript()
	{
		return false;
	}

	private void BrowserFormWebPart_PreRender(object sender, EventArgs e)
	{
		EnsureDataBinding();
	}

	private void UpdatePartToPartConnections()
	{
		if (_form != null)
		{
			if (_paramConsumerDataUpdated)
			{
				_form.SetPartToPartConnections(_rowProviderCallbacks, _paramConsumerData);
			}
			else
			{
				_form.SetPartToPartConnections(_rowProviderCallbacks, null);
			}
		}
	}

	protected override void CreateChildControls()
	{
		((Control)this).CreateChildControls();
		if (!Designing)
		{
			_form = new XmlFormView();
			_form.EditingStatus = XmlFormView.EditingState.Init;
		}
	}

	private void UpdateListItemPageMode()
	{
		//IL_001b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0021: Invalid comparison between Unknown and I4
		//IL_0037: Unknown result type (might be due to invalid IL or missing references)
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		//IL_003e: Unknown result type (might be due to invalid IL or missing references)
		//IL_003f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0041: Unknown result type (might be due to invalid IL or missing references)
		//IL_005f: Expected I4, but got Unknown
		//IL_0062: Unknown result type (might be due to invalid IL or missing references)
		//IL_0066: Unknown result type (might be due to invalid IL or missing references)
		//IL_006a: Unknown result type (might be due to invalid IL or missing references)
		//IL_006b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0078: Unknown result type (might be due to invalid IL or missing references)
		if (!Designing && _listId != Guid.Empty && (int)_pageType != -1 && SPContext.Current != null && SPContext.Current.FormContext != null)
		{
			SPControlMode val = (SPControlMode)0;
			PAGETYPE pageType = _pageType;
			switch (pageType - 4)
			{
			case 0:
			case 1:
				val = (SPControlMode)1;
				break;
			case 2:
			case 3:
				val = (SPControlMode)2;
				break;
			case 4:
			case 5:
				val = (SPControlMode)3;
				break;
			}
			if ((int)val != 0)
			{
				SPContext.Current.FormContext.FormMode = val;
			}
		}
	}

	internal void ResetForm(bool forceReset)
	{
		if (((Control)(object)this).Page != null && ((Control)(object)this).Page.IsCallback)
		{
			if (forceReset)
			{
				ULS.SendTraceTag(1819965236u, ULSCat.msoulscat_formservices_runtime, ULSTraceLevel.Medium, "BrowserFormWebPart: Although forceReset is equal to true, the form will not be reset since this is an AJAX callback");
			}
			return;
		}
		if (_form != null)
		{
			_consumerParametersSchema = null;
			_form.ShutdownDocumentState();
			_dataBindCalled = false;
			if (forceReset || _form.EditingStatus != XmlFormView.EditingState.Init || _form.DataBindCalled)
			{
				ULS.SendTraceTag(1819965237u, ULSCat.msoulscat_formservices_runtime, ULSTraceLevel.Verbose, "BrowserFormWebPart: Resetting form");
				_form = null;
				((Control)(object)this).Controls.Clear();
				((Control)this).ChildControlsCreated = false;
				_controlId++;
				ULS.SendTraceTag(1819965238u, ULSCat.msoulscat_formservices_runtime, ULSTraceLevel.Verbose, "BrowserFormWebPart: Done resetting form");
			}
		}
		_paramConsumerData = null;
	}

	internal void ResetForm()
	{
		ResetForm(forceReset: false);
	}

	protected override void OnEditModeChanged(EventArgs e)
	{
		((WebPart)this).OnEditModeChanged(e);
		ResetForm();
	}

	internal void SetInlineErrorMessage(string errorMessage, bool fatalMessage)
	{
		_inlineErrorMessageFatal = fatalMessage;
		_inlineErrorMessage = errorMessage;
		if (!string.IsNullOrEmpty(errorMessage))
		{
			_paramConsumerData = null;
		}
	}

	internal static string MakeFilePathRelative(string path)
	{
		return TryMakePathRelative(path, forceFolder: false);
	}

	internal static string MakeFolderPathRelative(string path)
	{
		return TryMakePathRelative(path, forceFolder: true);
	}

	private static string TryMakePathRelative(string path, bool forceFolder)
	{
		if (string.IsNullOrEmpty(path) || path.Trim().Length == 0)
		{
			return path;
		}
		string text = path;
		string absoluteLocation = string.Empty;
		SPFile file = null;
		SPFolder folder = null;
		SPList list = null;
		SPSite val = null;
		try
		{
			FormInvocation.GetListFromLocation(text, out absoluteLocation, out file, out folder, out list);
			if (file == null || forceFolder)
			{
				if (folder != null && folder.Item != null)
				{
					text = folder.ServerRelativeUrl;
					val = folder.ParentWeb.Site;
				}
				else
				{
					text = GetSaveLocation(list);
					val = list.ParentWeb.Site;
				}
			}
			else
			{
				text = file.ServerRelativeUrl;
				val = file.ParentFolder.ParentWeb.Site;
			}
		}
		catch (FileNotFoundException)
		{
			return text;
		}
		catch (SPException)
		{
			return text;
		}
		if (!SiteAndWebCache.IsUrlTildeRelative(text) && !text.Contains("://") && val != null && !string.IsNullOrEmpty(text) && UrlUtils.TryCreateSiteCollectionPrefixedUrl(val, text, out var siteCollectionPrefixedUrl))
		{
			text = siteCollectionPrefixedUrl;
		}
		ULS.SendTraceTag(1819965490u, ULSCat.msoulscat_formservices_runtime, ULSTraceLevel.Verbose, "BrowserFormWebPart: Turned {0} to {1}", path, text);
		if (string.IsNullOrEmpty(text))
		{
			return path;
		}
		return text;
	}

	private static string GetFilenameFromListItemId(SPList list, string listItemId)
	{
		string result = string.Empty;
		if (int.TryParse(listItemId, out var result2) && result2 > 0 && list != null)
		{
			SPListItem itemById = list.GetItemById(result2);
			result = GetFilenameFromContentTypeInternal(list, itemById.ContentType);
		}
		return result;
	}

	private static string GetFilenameFromContentType(SPList list, string id)
	{
		string result = string.Empty;
		SPContentType contentType = GetContentType(list, id);
		if (contentType != null)
		{
			result = GetFilenameFromContentTypeInternal(list, contentType);
		}
		return result;
	}

	private static string GetFilenameFromContentTypeInternal(SPList list, SPContentType ct)
	{
		//IL_0034: Unknown result type (might be due to invalid IL or missing references)
		string result = string.Empty;
		if (ct != null)
		{
			string oldSoutionName;
			if (ct.DocumentTemplateUrl.EndsWith(".xsn", StringComparison.OrdinalIgnoreCase))
			{
				result = ct.DocumentTemplateUrl;
			}
			else if (!(list is SPDocumentLibrary) && ListItemSolution.IsListInfoPathEnabled(ct.ParentList, ct.Id, out oldSoutionName))
			{
				result = ListItemSolution.SoutionFileUrl(ct, oldSoutionName);
			}
		}
		return result;
	}

	internal static SPContentType GetContentType(SPList list, string id)
	{
		//IL_0052: Unknown result type (might be due to invalid IL or missing references)
		//IL_0058: Expected O, but got Unknown
		//IL_0059: Unknown result type (might be due to invalid IL or missing references)
		//IL_005e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0062: Unknown result type (might be due to invalid IL or missing references)
		//IL_0069: Unknown result type (might be due to invalid IL or missing references)
		SPContentType val = null;
		if (list == null || string.IsNullOrEmpty(id))
		{
			ULS.SendTraceTag(1819965491u, ULSCat.msoulscat_formservices_runtime, ULSTraceLevel.Verbose, "BrowserFormWebPart: Could not find content type {0}", id);
			return null;
		}
		try
		{
			SPContentTypeId val2 = default(SPContentTypeId);
			((SPContentTypeId)(ref val2))._002Ector(id);
			foreach (SPContentType item in (SPBaseCollection)list.ContentTypes)
			{
				SPContentType val3 = item;
				SPContentTypeId id2 = val3.Id;
				if (((SPContentTypeId)(ref id2)).Parent == ((SPContentTypeId)(ref val2)).Parent && BrowserFormToolPart.IsValidContentType(val3))
				{
					val = val3;
					break;
				}
				if (!list.AllowContentTypes || !list.ContentTypesEnabled)
				{
					break;
				}
			}
			if (val == null)
			{
				ULS.SendTraceTag(1819965492u, ULSCat.msoulscat_formservices_runtime, ULSTraceLevel.Verbose, "BrowserFormWebPart: Could not find content type {0} in {1}", id, ((object)list).ToString());
			}
		}
		catch (ArgumentException ex)
		{
			ULS.SendTraceTag(1819965493u, ULSCat.msoulscat_formservices_runtime, ULSTraceLevel.Verbose, "BrowserFormWebPart: Could not find content type {0} in {1} ({2})", id, ((object)list).ToString(), ex.Message);
		}
		catch (UnauthorizedAccessException ex2)
		{
			ULS.SendTraceTag(1819965494u, ULSCat.msoulscat_formservices_runtime, ULSTraceLevel.Verbose, "BrowserFormWebPart: Could not find content type {0} in {1} ({2})", id, ((object)list).ToString(), ex2.Message);
		}
		return val;
	}

	internal static SPList GetSPListFromLocation(string location)
	{
		SPList result = null;
		if (string.IsNullOrEmpty(location))
		{
			return null;
		}
		try
		{
			string absoluteLocation;
			SPWeb sPWebFromLocation = FormInvocation.GetSPWebFromLocation(location, out absoluteLocation);
			if (sPWebFromLocation != null)
			{
				using (new AllowAccessDeniedException(allowAccessDenied: true))
				{
					result = sPWebFromLocation.GetList(absoluteLocation);
				}
			}
		}
		catch (FileNotFoundException)
		{
			ULS.SendTraceTag(1819965495u, ULSCat.msoulscat_formservices_runtime, ULSTraceLevel.Verbose, "BrowserFormWebPart: Could not find list {0}", location);
			return null;
		}
		catch (ArgumentException)
		{
			ULS.SendTraceTag(1819965496u, ULSCat.msoulscat_formservices_runtime, ULSTraceLevel.Verbose, "BrowserFormWebPart: Could not find list {0}", location);
			return null;
		}
		catch (UnauthorizedAccessException)
		{
			ULS.SendTraceTag(1819965497u, ULSCat.msoulscat_formservices_runtime, ULSTraceLevel.Verbose, "BrowserFormWebPart: Could not access list {0}", location);
			return null;
		}
		return result;
	}

	private static string GetSaveLocation(SPList list)
	{
		if (list != null && UrlUtils.TryCreateSiteCollectionPrefixedUrl(SPContext.Current.Site, list.RootFolder.ServerRelativeUrl, out var siteCollectionPrefixedUrl))
		{
			return siteCollectionPrefixedUrl;
		}
		return string.Empty;
	}

	internal void GetFilenames(out string xsnLocation, out string xmlLocation, out string saveLocation, out bool listItemEditingMode, out SPList list)
	{
		xsnLocation = string.Empty;
		xmlLocation = string.Empty;
		saveLocation = string.Empty;
		listItemEditingMode = false;
		list = null;
		if (!string.IsNullOrEmpty(_formLocation))
		{
			if (IsListItemForm && SPContext.Current != null)
			{
				GetFilenamesForListMode(out xsnLocation, out listItemEditingMode, out list);
			}
			else
			{
				GetFilenamesForNonListMode(out xsnLocation, out xmlLocation, out saveLocation, out list);
			}
		}
	}

	private void GetFilenamesForNonListMode(out string xsnLocation, out string xmlLocation, out string saveLocation, out SPList list)
	{
		//IL_00fd: Unknown result type (might be due to invalid IL or missing references)
		//IL_0102: Unknown result type (might be due to invalid IL or missing references)
		string text = string.Empty;
		string text2 = string.Empty;
		string location = string.Empty;
		xsnLocation = string.Empty;
		xmlLocation = string.Empty;
		saveLocation = string.Empty;
		list = null;
		if (!FormServerPageQueryParameters.TryParseAndSplitUrl(_formLocation, out location, out var parameters))
		{
			location = _formLocation;
		}
		list = GetSPListFromLocation(location);
		if (location.EndsWith(".xsn", StringComparison.OrdinalIgnoreCase))
		{
			text = _formLocation;
		}
		else if (location.EndsWith(".xml", StringComparison.OrdinalIgnoreCase))
		{
			text2 = _formLocation;
		}
		else if (list != null)
		{
			if (parameters != null && !string.IsNullOrEmpty(parameters["ID"]))
			{
				try
				{
					text = GetFilenameFromListItemId(list, parameters["ID"]);
				}
				catch (ArgumentException)
				{
					SetInlineErrorMessage(InfoPathResourceManager.GetString(InfoPathResourceManager.Ids.DataAdapterListItemSubmitToDeletedItem), fatalMessage: true);
				}
			}
			else if (UsesMasterDetailsConsumerWebPartConnection)
			{
				SetInlineErrorMessage(InfoPathResourceManager.GetString(InfoPathResourceManager.Ids.DataAdapterListItemSubmitToDeletedItem), fatalMessage: true);
			}
			else if (string.IsNullOrEmpty(text) && !string.IsNullOrEmpty(_contentTypeId) && _contentTypeId != ((object)SPContentTypeId.Empty/*cast due to .constrained prefix*/).ToString())
			{
				text = GetFilenameFromContentType(list, _contentTypeId);
			}
		}
		if (!string.IsNullOrEmpty(text) || !string.IsNullOrEmpty(text2))
		{
			xsnLocation = text;
			xmlLocation = text2;
			saveLocation = GetSaveLocation(list);
			return;
		}
		ULS.SendTraceTag(1819965744u, ULSCat.msoulscat_formservices_runtime, ULSTraceLevel.Verbose, "BrowserFormWebPart: Could not find a valid form at {0} ({1})", _formLocation, _contentTypeId);
		if (!_inlineErrorMessageFatal || string.IsNullOrEmpty(_inlineErrorMessage))
		{
			SetInlineErrorMessage(InfoPathResourceManager.GetString(InfoPathResourceManager.Ids.BrowserFormWebPartFailedToLoad), fatalMessage: true);
		}
	}

	private void RevertSPFormsAndRedirect(SPList list)
	{
		bool allowUnsafeUpdates = list.Lists.Web.AllowUnsafeUpdates;
		try
		{
			list.Lists.Web.AllowUnsafeUpdates = true;
			ListItemSolution.RevertInfoPathEnabledList(list, _contentTypeId, removeForm: false);
		}
		finally
		{
			list.Lists.Web.AllowUnsafeUpdates = allowUnsafeUpdates;
		}
		if (((Control)(object)this).Context != null && ((Control)(object)this).Context.Request != null && ((Control)(object)this).Context.Request.Url != null)
		{
			string defaultListForm = ListItemSolution.GetDefaultListForm(list, ((Control)(object)this).Context.Request.Url.ToString());
			if (!string.IsNullOrEmpty(defaultListForm))
			{
				SPUtility.Redirect(defaultListForm + ((Control)(object)this).Context.Request.Url.Query, (SPRedirectFlags)0, ((Control)(object)this).Context);
			}
		}
	}

	private void GetFilenamesForListMode(out string xsnLocation, out bool listItemEditingMode, out SPList list)
	{
		//IL_00a8: Unknown result type (might be due to invalid IL or missing references)
		string text = string.Empty;
		xsnLocation = string.Empty;
		listItemEditingMode = false;
		list = SPContext.Current.List;
		if (list == null)
		{
			list = SPContext.Current.Web.Lists[_listId];
		}
		else
		{
			FormsService local = FormsService.GetLocal();
			SPSite val = SiteAndWebCache.Fetch().EnsureRequestSite();
			SPServiceContext context = SPServiceContext.GetContext(val);
			if (!local.IsUserFormBrowserRenderingAllowed(context, SPContext.Current.SiteSubscription))
			{
				RevertSPFormsAndRedirect(list);
			}
		}
		if (!string.IsNullOrEmpty(_formLocation))
		{
			text = SiteAndWebCache.ConvertFromListRelativeUrl(list, _formLocation);
		}
		else
		{
			SPContentType val2 = null;
			val2 = GetContentType(list, _contentTypeId);
			if (val2 != null && ListItemSolution.IsListInfoPathEnabled(list, val2.Id, out var oldSoutionName))
			{
				text = ListItemSolution.SoutionFileUrl(val2, oldSoutionName);
			}
		}
		if (!string.IsNullOrEmpty(text))
		{
			xsnLocation = text;
			listItemEditingMode = true;
		}
	}

	private void SetSubmitBehaviorInternal(SubmitBehavior behavior)
	{
		if (_form != null)
		{
			if (UsesMasterDetailsConsumerWebPartConnection && behavior == SubmitBehavior.OpenNew)
			{
				_form.SubmitBehavior = SubmitBehavior.KeepOpen;
			}
			else
			{
				_form.SubmitBehavior = behavior;
			}
		}
	}

	private void EnsureDataBinding()
	{
		if (_dataBindCalled)
		{
			return;
		}
		_dataBindCalled = true;
		SetInlineErrorMessage(string.Empty, fatalMessage: false);
		if (_rowProvider != null && _rowConsumerData == null)
		{
			_rowProvider.GetRowData(ProcessRowData);
		}
		else
		{
			if (Designing)
			{
				return;
			}
			((Control)(object)this).EnsureChildControls();
			if (_form.EditingStatus == XmlFormView.EditingState.Init)
			{
				AssignFiles(!((Control)(object)this).Page.IsPostBack);
				if (!_inlineErrorMessageFatal)
				{
					string resetFormSolutionLocation = _form.ResetFormSolutionLocation;
					if (!string.IsNullOrEmpty(resetFormSolutionLocation))
					{
						ResetForm();
						FormLocation = resetFormSolutionLocation;
						AssignFiles(ignorePostbackDataOnInit: true);
					}
				}
			}
			else
			{
				UpdatePartToPartConnections();
			}
		}
	}

	private void AssignFiles(bool ignorePostbackDataOnInit)
	{
		//IL_032f: Expected O, but got Unknown
		//IL_00e6: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ec: Invalid comparison between Unknown and I4
		//IL_023d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0247: Expected O, but got Unknown
		if (_inlineErrorMessageFatal)
		{
			return;
		}
		((Control)(object)this).EnsureChildControls();
		string xsnLocation;
		string xmlLocation;
		string saveLocation;
		bool listItemEditingMode;
		SPList list;
		using (new AllowAccessDeniedException(allowAccessDenied: true))
		{
			try
			{
				GetFilenames(out xsnLocation, out xmlLocation, out saveLocation, out listItemEditingMode, out list);
			}
			catch (UnauthorizedAccessException)
			{
				xsnLocation = _formLocation;
				xmlLocation = string.Empty;
				saveLocation = string.Empty;
				listItemEditingMode = false;
				list = null;
			}
		}
		if (_inlineErrorMessageFatal)
		{
			return;
		}
		_form.XsnLocation = xsnLocation;
		_form.XmlLocation = xmlLocation;
		_form.SaveLocation = saveLocation;
		_form.DefaultView = DefaultView;
		_form.ShowFooter = ShowFormRibbon;
		_form.ShowHeader = ShowFormRibbon;
		FormServerPageQueryParameters queryParameters = new FormServerPageQueryParameters(HttpContext.Current.Request);
		_form.QueryParameters = queryParameters;
		SetSubmitBehaviorInternal(_submitBehavior);
		if (listItemEditingMode)
		{
			_form.SetListItemEditing((int)_pageType == 4, ComputeIsFullPageFormForListForm());
		}
		_form.ReadOnlyRendering = ListFormMode == ListFormMode.ReadOnly;
		if (!string.IsNullOrEmpty(_formLocation) && !IsListItemForm)
		{
			string location = string.Empty;
			NameValueCollection parameters;
			bool flag = FormServerPageQueryParameters.TryParseAndSplitUrl(_formLocation, out location, out parameters);
			if (!flag)
			{
				location = _formLocation;
			}
			if (!location.EndsWith(".xml", StringComparison.OrdinalIgnoreCase) && list != null && !(list is SPDocumentLibrary))
			{
				if (flag)
				{
					SetPostLoadScriptOnForm(parameters);
				}
				else
				{
					AddCheckListSchemaScript();
				}
			}
		}
		UpdatePartToPartConnections();
		if (!string.IsNullOrEmpty(_form.XsnLocation) || !string.IsNullOrEmpty(_form.XmlLocation))
		{
			ULS.SendTraceTag(1819965746u, ULSCat.msoulscat_formservices_runtime, ULSTraceLevel.Verbose, "BrowserFormWebPart: Setting form to editing (Xsn: {0}, Xml: {1})", _form.XsnLocation, _form.XmlLocation);
			_form.EditingStatus = XmlFormView.EditingState.Editing;
		}
		else if (UsesMasterDetailsConsumerWebPartConnection)
		{
			SetInlineErrorMessage(InfoPathResourceManager.GetString(InfoPathResourceManager.Ids.BrowserFormWebPartFailedToLoad), fatalMessage: true);
		}
		else if (!_inlineErrorMessageFatal)
		{
			ScriptIncludes.RegisterWebPartMinimalScriptLinks(((Control)(object)this).Page);
		}
		if (ignorePostbackDataOnInit)
		{
			_form.IgnorePostBackDataOnInit = true;
		}
		EnsureFormId();
		try
		{
			if (IsListItemForm)
			{
				((Control)(object)this).Controls.Add((Control)new InformationBar());
			}
			((Control)(object)this).Controls.Add(_form);
		}
		catch (InfoPathLocalizedException ex2)
		{
			ULS.SendTraceTag(1819965747u, ULSCat.msoulscat_formservices_runtime, ULSTraceLevel.Medium, "BrowserFormWebPart: Error setting up form (FormLocation: {0}, Xsn: {1}, Xml: {2}).  Message: {3}", FormLocation, _form.XsnLocation, _form.XmlLocation, ex2.Message);
			SetInlineErrorMessage(ex2.Message, fatalMessage: true);
		}
		catch (InfoPathException ex3)
		{
			ULS.SendTraceTag(1819965748u, ULSCat.msoulscat_formservices_runtime, ULSTraceLevel.Medium, "BrowserFormWebPart: Error setting up form (FormLocation: {0}, Xsn: {1}, Xml: {2}).  Message: {3}", FormLocation, _form.XsnLocation, _form.XmlLocation, ex3.Message);
			SetInlineErrorMessage(InfoPathResourceManager.GetString(InfoPathResourceManager.Ids.FormLoadFailure), fatalMessage: true);
		}
		catch (SPException ex4)
		{
			SPException ex5 = ex4;
			ULS.SendTraceTag(1819965749u, ULSCat.msoulscat_formservices_runtime, ULSTraceLevel.Medium, "BrowserFormWebPart: Error setting up form (FormLocation: {0}, Xsn: {1}, Xml: {2}).  Message: {3}", FormLocation, _form.XsnLocation, _form.XmlLocation, ((Exception)(object)ex5).Message);
			SetInlineErrorMessage(InfoPathResourceManager.GetString(InfoPathResourceManager.Ids.FormLoadFailure), fatalMessage: true);
		}
		if (ignorePostbackDataOnInit)
		{
			_form.IgnorePostBackDataOnInit = false;
		}
	}

	private void EnsureFormId()
	{
		if (string.IsNullOrEmpty(_form.ID))
		{
			_form.ID = "FormControl" + _controlId.ToString(CultureInfo.InvariantCulture);
		}
	}

	private bool ComputeIsFullPageFormForListForm()
	{
		WebPartManager currentWebPartManager = WebPartManager.GetCurrentWebPartManager(((Control)(object)this).Page);
		if (currentWebPartManager == null || (currentWebPartManager.DisplayMode == WebPartManager.BrowseDisplayMode && currentWebPartManager.WebParts.Count <= 1))
		{
			return true;
		}
		return false;
	}

	private void AddCheckListSchemaScript()
	{
		PartToPartScript partToPartScript = new PartToPartScript();
		partToPartScript.Add(new CheckSchemaScript());
		_form.SetPostLoadScript(partToPartScript);
	}

	private void SetPostLoadScriptOnForm(NameValueCollection parameters)
	{
		string text = parameters["ID"];
		if (!string.IsNullOrEmpty(text) && int.TryParse(text, out var result) && result > 0)
		{
			PartToPartScript partToPartScript = new PartToPartScript();
			partToPartScript.Add(new SetNodeValue("//*[local-name()='queryFields']/*[local-name()='SharePointListItem_RW']/*[local-name()='ID']", text));
			partToPartScript.Add(new QueryMainDataSource());
			_form.SetPostLoadScript(partToPartScript);
		}
	}

	private void LoadPostbackData()
	{
		string value = ((Control)(object)this).Page.Request.Form[PostbackData];
		if (string.IsNullOrEmpty(value))
		{
			return;
		}
		StreamUtils.DeserializeObjectsFromString(value, delegate(EnhancedBinaryReader binaryReader)
		{
			_formLocation = binaryReader.ReadStringOrNull();
			_contentTypeId = binaryReader.ReadStringOrNull();
			_listFormMode = ((!binaryReader.ReadBoolean()) ? ListFormMode.ReadOnly : ListFormMode.Editable);
			_rowConsumerListItemId = binaryReader.ReadStringOrNull();
			_rowConsumerFilename = binaryReader.ReadStringOrNull();
			_defaultView = binaryReader.ReadStringOrNull();
			_submitBehavior = (SubmitBehavior)binaryReader.ReadCompressedInt();
			_showFormRibbon = binaryReader.ReadBoolean();
			_sendDataOnPostback = binaryReader.ReadBoolean();
			_controlId = binaryReader.ReadCompressedInt();
			int num = binaryReader.ReadCompressedInt();
			if (num > 0)
			{
				_paramConsumerData = new Dictionary<string, string>();
				for (int i = 0; i < num; i++)
				{
					_paramConsumerData.Add(binaryReader.ReadStringOrNull(), binaryReader.ReadStringOrNull());
				}
			}
			else
			{
				_paramConsumerData = null;
			}
		});
	}

	private void WritePostbackData(HtmlTextWriter output)
	{
		string text = StreamUtils.SerializeObjectsToString(delegate(EnhancedBinaryWriter binaryWriter)
		{
			binaryWriter.WriteStringOrNull(_formLocation);
			binaryWriter.WriteStringOrNull(_contentTypeId);
			binaryWriter.Write(_listFormMode == ListFormMode.Editable);
			binaryWriter.WriteStringOrNull(_rowConsumerListItemId);
			binaryWriter.WriteStringOrNull(_rowConsumerFilename);
			binaryWriter.WriteStringOrNull(_defaultView);
			binaryWriter.WriteCompressedInt((int)_submitBehavior);
			binaryWriter.Write(_showFormRibbon);
			binaryWriter.Write(_sendDataOnPostback);
			binaryWriter.WriteCompressedInt(_controlId);
			binaryWriter.WriteCompressedInt((_paramConsumerData != null) ? _paramConsumerData.Count : 0);
			if (_paramConsumerData != null)
			{
				foreach (DictionaryEntry paramConsumerDatum in _paramConsumerData)
				{
					binaryWriter.WriteStringOrNull(paramConsumerDatum.Key as string);
					binaryWriter.WriteStringOrNull(paramConsumerDatum.Value as string);
				}
			}
		});
		SPPageContentManager.RegisterHiddenField(((Control)(object)this).Page, PostbackData, text);
	}

	protected override void RenderWebPart(HtmlTextWriter output)
	{
		if (((Control)(object)this).Parent is WebPartPreview)
		{
			ULS.SendTraceTag(1819965753u, ULSCat.msoulscat_formservices_runtime, ULSTraceLevel.Verbose, "BrowserFormWebPart: Rendering preview mode");
			output.RenderBeginTag(HtmlTextWriterTag.Center);
			output.AddAttribute(HtmlTextWriterAttribute.Alt, InfoPathResourceManager.GetString(InfoPathResourceManager.Ids.ApplicationName));
			output.AddAttribute(HtmlTextWriterAttribute.Src, UrlManager.GetFilePath(ServerFile.IPFSWebPartPreviewImage));
			output.AddAttribute("lang", CultureUtils.DefaultCultureName);
			output.RenderBeginTag(HtmlTextWriterTag.Img);
			output.RenderEndTag();
			output.RenderEndTag();
			return;
		}
		SiteAndWebCache siteAndWebCache = SiteAndWebCache.Fetch();
		((Control)(object)this).EnsureChildControls();
		if (!Designing && _form != null && ((Control)(object)this).Controls.Count == 0)
		{
			AssignFiles(ignorePostbackDataOnInit: false);
		}
		RenderInlineErrorMessageIfNeeded(output);
		if (_inlineErrorMessageFatal && !string.IsNullOrEmpty(_inlineErrorMessage))
		{
			return;
		}
		if (!Designing && _form.EditingStatus == XmlFormView.EditingState.Init && !siteAndWebCache.IsUserLicensedForIPFS())
		{
			XmlFormView.RenderNonLicensedInline(output);
			return;
		}
		if (Designing || _form.EditingStatus == XmlFormView.EditingState.Init)
		{
			ULS.SendTraceTag(1819966000u, ULSCat.msoulscat_formservices_runtime, ULSTraceLevel.Verbose, "BrowserFormWebPart: Rendering initial UI");
			RenderInitialUI(output);
			return;
		}
		WritePostbackData(output);
		ULS.SendTraceTag(1819966001u, ULSCat.msoulscat_formservices_runtime, ULSTraceLevel.Verbose, "BrowserFormWebPart: Starting to render the form");
		using (new AllowAccessDeniedException(allowAccessDenied: true))
		{
			((Control)(object)this).RenderChildren(output);
		}
		ULS.SendTraceTag(1819966002u, ULSCat.msoulscat_formservices_runtime, ULSTraceLevel.Verbose, "BrowserFormWebPart: Form is rendered");
	}

	private void RenderInlineErrorMessageIfNeeded(HtmlTextWriter output)
	{
		if (!string.IsNullOrEmpty(_inlineErrorMessage))
		{
			output.AddAttribute(HtmlTextWriterAttribute.Class, "webPartInfoBar");
			output.AddAttribute(HtmlTextWriterAttribute.Title, _inlineErrorMessage);
			output.RenderBeginTag(HtmlTextWriterTag.Div);
			output.WriteLine(_inlineErrorMessage);
			output.RenderEndTag();
		}
	}

	private bool DoesUserHavePermissionsToEdit()
	{
		if (!Designing && ((Control)(object)this).Parent is WebPartManager && SPContext.Current != null && SPContext.Current.Web != null)
		{
			return ((SPSecurableObject)SPContext.Current.Web).DoesUserHavePermissions((SPBasePermissions)4);
		}
		return false;
	}

	private void RenderInitialUI(HtmlTextWriter writer)
	{
		if (!Designing && !SiteAndWebCache.Fetch().IsUserLicensedForIPFS())
		{
			writer.Write("<span>{0}</span>", XmlFormView.RequiredUserLicenseMissingMessage);
			return;
		}
		ULS.SendTraceTag(1819966003u, ULSCat.msoulscat_formservices_runtime, ULSTraceLevel.Verbose, "BrowserFormWebPart: Rendering CSS for Initial UI");
		XmlFormView.RenderCssReference(writer, HttpContext.Current, (Control)(object)this, null, null);
		ULS.SendTraceTag(1819966004u, ULSCat.msoulscat_formservices_runtime, ULSTraceLevel.Verbose, "BrowserFormWebPart: Done rendering CSS for Initial UI");
		bool flag = ((Control)(object)this).Parent is WebPartManager;
		bool flag2 = DoesUserHavePermissionsToEdit();
		string value = (Designing ? InfoPathResourceManager.GetString(InfoPathResourceManager.Ids.BrowserFormSharePointDesignerTitle) : ((!flag) ? InfoPathResourceManager.GetString(InfoPathResourceManager.Ids.BrowserFormDesignerDialogTitle) : (flag2 ? InfoPathResourceManager.GetString(InfoPathResourceManager.Ids.BrowserFormDialogTitle) : InfoPathResourceManager.GetString(InfoPathResourceManager.Ids.BrowserFormNoPermissionsTitle))));
		string format = "\r\n<table style='margin:22px;' cellpadding='0' cellspacing='0' lang='{0}'>\r\n\t<tr class='WebPartInitialUITitle'>\r\n\t\t<td>\r\n\t\t\t<span style='width:100%'>";
		writer.Write(string.Format(CultureInfo.InvariantCulture, format, new object[1] { CultureUtils.DefaultCultureName }));
		writer.Write(value);
		writer.Write("\r\n\t\t\t</span>\r\n\t\t</td>\r\n\t</tr><tr style='height:22px;'><td></td></tr><tr>\r\n\t\t<td>\r\n\t\t\t<table>\r\n\t\t\t\t<tr>\r\n\t\t\t\t\t<td>\r\n\t\t\t\t\t\t<img style='width:48px;height:48px;' alt='");
		writer.Write(value);
		writer.Write("\t\t\t\t' src='");
		writer.Write(UrlManager.GetFilePath(ServerFile.IPFSWebPartPreviewImage));
		writer.Write("' />\r\n\t\t\t\t\t</td><td style='padding-left:7px;padding-right:7px;'></td><td class='WebPartInitialUIBody'>");
		if (Designing)
		{
			writer.Write(InfoPathResourceManager.GetString(InfoPathResourceManager.Ids.BrowserFormSharePointDesignerSelectForm));
			writer.WriteBreak();
			writer.WriteBreak();
		}
		else if (!flag)
		{
			writer.Write(InfoPathResourceManager.GetString(InfoPathResourceManager.Ids.BrowserFormDesignerDialogSelectForm));
			writer.WriteBreak();
			writer.WriteBreak();
		}
		else if (!flag2)
		{
			writer.Write(InfoPathResourceManager.GetString(InfoPathResourceManager.Ids.BrowserFormNoPermissionsConfigureForm));
		}
		else
		{
			writer.Write(InfoPathResourceManager.GetString(InfoPathResourceManager.Ids.BrowserFormDialogSelectForm));
			writer.WriteBreak();
			writer.WriteBreak();
			writer.Write("<a color='#3a8bde' href='#' onclick=\"");
			writer.Write(ToolPane.GetShowToolPaneEvent((WebPart)(object)this, WebPartManager.EditDisplayMode));
			writer.Write("\">");
			writer.Write(InfoPathResourceManager.GetString(InfoPathResourceManager.Ids.BrowserFormDialogToolPaneLink));
			writer.Write("</a>");
		}
		writer.Write("\r\n\t\t\t\t\t</td>\r\n\t\t\t\t</tr>\r\n\t\t\t</table>\r\n\t\t</td>\r\n\t</tr>\r\n</table>");
	}

	private DataTable GetTable(bool input)
	{
		DataTable dataTable = new DataTable();
		GetParamBindingsForP2PDesignTime(input, out var internalNames, out var externalNames);
		_usedDisplayNames = externalNames.Count > 0;
		dataTable.Locale = CultureInfo.InvariantCulture;
		if (internalNames != null && internalNames.Count > 0)
		{
			for (int i = 0; i < internalNames.Count; i++)
			{
				DataColumn dataColumn = new DataColumn();
				dataColumn.ColumnName = internalNames[i];
				if (_usedDisplayNames && !string.IsNullOrEmpty(externalNames[i]))
				{
					dataColumn.Caption = externalNames[i];
				}
				try
				{
					dataTable.Columns.Add(dataColumn);
				}
				catch (DuplicateNameException)
				{
				}
			}
		}
		return dataTable;
	}

	private PropertyDescriptorCollection GetSchema(bool input)
	{
		DataTable dataTable = ((!input) ? ProviderTable : ConsumerTable);
		DataRow row = dataTable.NewRow();
		dataTable.Rows.Add(row);
		try
		{
			DataRowView component = dataTable.DefaultView[0];
			PropertyDescriptorCollection properties = TypeDescriptor.GetProperties(component);
			if (_usedDisplayNames)
			{
				PropertyDescriptorCollection propertyDescriptorCollection = new PropertyDescriptorCollection(null);
				foreach (PropertyDescriptor item in properties)
				{
					string text = dataTable.Columns[item.Name].Caption;
					if (string.IsNullOrEmpty(text))
					{
						text = item.Name;
					}
					propertyDescriptorCollection.Add(new NamedPropertyDescriptor(item, text));
				}
				return propertyDescriptorCollection;
			}
			return properties;
		}
		catch (NotSupportedException)
		{
			return new PropertyDescriptorCollection(null);
		}
	}

	private void GetParamBindingsForP2PDesignTime(bool input, out List<string> internalNames, out List<string> externalNames)
	{
		SPSite val = null;
		FormInvocation formInvocation = new FormInvocation();
		bool isClientOnlyCrossServer = false;
		internalNames = new List<string>();
		externalNames = new List<string>();
		using (new GlobalStorageSingleContext())
		{
			val = SiteAndWebCache.Fetch().EnsureRequestSite(InfoPathResourceManager.Ids.ErrorRequestSiteMissing);
			try
			{
				GetFilenames(out var xsnLocation, out var xmlLocation, out var saveLocation, out var _, out var list);
				if (!formInvocation.TryFetchMetaInformation(val, xmlLocation, xsnLocation, saveLocation, null, out var _, out var solutionMetaInformation, out var _, out var _, out isClientOnlyCrossServer) || isClientOnlyCrossServer)
				{
					return;
				}
				Solution solutionById = SolutionCache.GetSolutionById(val, solutionMetaInformation.SolutionId);
				if (solutionById == null)
				{
					return;
				}
				if (solutionById.DataAdapters.MainQueryAdapter is Microsoft.Office.InfoPath.Server.SolutionLifetime.DataAdapterListDataProvider dataAdapterListDataProvider)
				{
					{
						foreach (ListField listField in dataAdapterListDataProvider.ListFields)
						{
							ItemFieldConnector fieldConnector = ItemFieldConnector.GetFieldConnector(listField);
							if ((!input || !fieldConnector.CanUseInInputP2P()) && (input || !fieldConnector.CanUseInOutputP2P()))
							{
								continue;
							}
							if (list != null)
							{
								bool flag = false;
								if (list.Fields.ContainsField(listField.FieldInternalName))
								{
									SPField field = list.Fields.GetField(listField.FieldInternalName);
									if (listField != null && !string.IsNullOrEmpty(field.Title))
									{
										flag = true;
										externalNames.Add(field.Title);
									}
								}
								if (!flag)
								{
									externalNames.Add(listField.FieldInternalName);
								}
							}
							internalNames.Add(listField.FieldInternalName);
						}
						return;
					}
				}
				Dictionary<string, WebPartPromotedField> dictionary = ((!input) ? solutionById.WebPartFields.OutputFields : solutionById.WebPartFields.InputFields);
				foreach (KeyValuePair<string, WebPartPromotedField> item in dictionary)
				{
					internalNames.Add(item.Key);
				}
			}
			catch (InfoPathException ex)
			{
				ULS.SendTraceTag(1819966006u, ULSCat.msoulscat_formservices_runtime, ULSTraceLevel.Verbose, "Failed to get part-to-part data ({0}).", ex.Message);
				internalNames.Clear();
				externalNames.Clear();
			}
		}
	}

	[BrowserFormConnectionConsumer(InfoPathResourceManager.Ids.BrowserFormWebPartPartToPartRow, "BrowserFormWebPartRowConsumer", AllowsMultipleConnections = false)]
	public void SetRowProvider(IWebPartRow provider)
	{
		//IL_013f: Expected O, but got Unknown
		//IL_005b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0062: Expected O, but got Unknown
		//IL_00aa: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b1: Expected O, but got Unknown
		//IL_00fa: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ff: Unknown result type (might be due to invalid IL or missing references)
		if (provider == null)
		{
			return;
		}
		_rowProvider = provider;
		FormLocation = string.Empty;
		ContentTypeId = string.Empty;
		DataFormWebPart val = (DataFormWebPart)((provider is DataFormWebPart) ? provider : null);
		if (!Designing && val != null)
		{
			SPSite site = SiteAndWebCache.Fetch().EnsureRequestSite(InfoPathResourceManager.Ids.ErrorRequestSiteMissing);
			SPList val2 = null;
			SPList currentList = null;
			SetSubmitBehaviorInternal(_submitBehavior);
			SuppressAccessDeniedRedirectInScope val3 = new SuppressAccessDeniedRedirectInScope();
			try
			{
				val2 = GetSPListFromDataFormWebPartUnsafe(val);
				if (!string.IsNullOrEmpty(FormLocation))
				{
					currentList = GetSPListFromLocation(FormLocation);
				}
				if (val2 != null && !IsSameList(val2, currentList))
				{
					foreach (SPContentType item in (SPBaseCollection)val2.ContentTypes)
					{
						SPContentType val4 = item;
						if (BrowserFormToolPart.IsValidContentType(val4))
						{
							SiteAndWebCache.TryCreateAbsoluteUrl(site, val2.DefaultNewFormUrl, SiteAndWebCache.UrlSyntaxType.RelativeToSiteCollection, out _formLocation);
							if (!string.IsNullOrEmpty(_rowConsumerListItemId))
							{
								FormLocation = _formLocation + "?ID=" + _rowConsumerListItemId;
							}
							ContentTypeId = ((object)val4.Id/*cast due to .constrained prefix*/).ToString();
							break;
						}
					}
				}
			}
			catch (UnauthorizedAccessException)
			{
			}
			catch (ArgumentException)
			{
			}
			catch (SPException ex3)
			{
				SPException ex4 = ex3;
				ULS.SendTraceTag(1819966008u, ULSCat.msoulscat_formservices_runtime, ULSTraceLevel.Verbose, "BrowserFormWebPart: Unable to access the list ({0})", ((Exception)(object)ex4).Message);
			}
			finally
			{
				((IDisposable)val3)?.Dispose();
			}
		}
		BrowserFormToolPart toolPart = ToolPart;
		if (toolPart != null && ((Control)(object)toolPart).Visible && ((Control)(object)toolPart).Parent != null)
		{
			((EditorPart)(object)toolPart).SyncChanges();
		}
	}

	private static SPList GetSPListFromDataFormWebPartUnsafe(DataFormWebPart dfwp)
	{
		SPList result = null;
		IDataSource dataSource = dfwp.DataSource;
		SPDataSource val = (SPDataSource)((dataSource is SPDataSource) ? dataSource : null);
		if (val != null)
		{
			result = val.GetList();
		}
		return result;
	}

	private static bool IsSameList(SPList newList, SPList currentList)
	{
		if (newList == null && currentList == null)
		{
			return true;
		}
		if (newList == null || currentList == null)
		{
			return false;
		}
		if (currentList.ParentWeb.ID == currentList.ParentWeb.ID)
		{
			return currentList.ID == newList.ID;
		}
		return false;
	}

	private void ProcessRowData(object rowData)
	{
		bool flag = false;
		bool flag2 = false;
		_rowConsumerData = rowData as DataRowView;
		if (_rowConsumerData != null && _rowConsumerData.Row != null && _rowConsumerData.Row.Table != null && _rowConsumerData.Row.Table.Columns != null)
		{
			DataRow row = _rowConsumerData.Row;
			DataColumnCollection columns = row.Table.Columns;
			SPList sPListFromLocation = GetSPListFromLocation(_formLocation);
			string text = "";
			if (sPListFromLocation != null && !(sPListFromLocation is SPDocumentLibrary) && !string.IsNullOrEmpty(_formLocation))
			{
				if (columns.Contains("@ID"))
				{
					text = row["@ID"] as string;
				}
				else if (columns.Contains("ID"))
				{
					text = row["ID"] as string;
				}
				if (!string.IsNullOrEmpty(text))
				{
					flag2 = true;
					if (string.CompareOrdinal(text, _rowConsumerListItemId) != 0)
					{
						_rowConsumerListItemId = text;
						flag = true;
					}
				}
			}
			if (!flag2)
			{
				string[] array = new string[4] { "FileRef", "@FileRef", "DocUrl", "@DocUrl" };
				for (int i = 0; i < array.Length; i++)
				{
					if (!columns.Contains(array[i]))
					{
						continue;
					}
					string text2 = MakeFilePathRelative(row[array[i]] as string);
					if (!string.IsNullOrEmpty(text2))
					{
						if (string.CompareOrdinal(text2, _rowConsumerFilename) != 0)
						{
							_rowConsumerFilename = text2;
							flag = true;
						}
						_formLocation = text2;
						flag2 = true;
						break;
					}
				}
			}
			else if (!string.IsNullOrEmpty(text))
			{
				if (FormServerPageQueryParameters.TryParseAndSplitUrl(_formLocation, out var text2, out var _))
				{
					_formLocation = text2 + "?ID=" + text;
				}
				else
				{
					_formLocation = _formLocation + "?ID=" + text;
				}
			}
		}
		if (flag)
		{
			ResetForm(forceReset: true);
		}
		AssignFiles(flag);
	}

	[BrowserFormConnectionConsumer(InfoPathResourceManager.Ids.BrowserFormWebPartPartToPartParameter, "BrowserFormWebPartParameterConsumer", AllowsMultipleConnections = false)]
	public void SetParameterProvider(IWebPartParameters provider)
	{
		if (provider != null)
		{
			_paramProvider = provider;
			provider.SetConsumerSchema(SchemaParameterConsumer);
			provider.GetParametersData(GetParametersData);
		}
	}

	public void GetParametersData(IDictionary parametersData)
	{
		_paramConsumerDataUpdated = true;
		if (parametersData != null && _paramConsumerData != null)
		{
			_paramConsumerDataUpdated = false;
			foreach (DictionaryEntry parametersDatum in parametersData)
			{
				string key = parametersDatum.Key as string;
				string strA = parametersDatum.Value as string;
				string strB = string.Empty;
				if (_paramConsumerData.Contains(key))
				{
					strB = _paramConsumerData[key] as string;
				}
				if (string.Compare(strA, strB, StringComparison.Ordinal) != 0)
				{
					_paramConsumerDataUpdated = true;
					break;
				}
			}
		}
		else if (parametersData == null)
		{
			SetInlineErrorMessage(InfoPathResourceManager.GetString(InfoPathResourceManager.Ids.BrowserFormWebPartPartToPartDataError), fatalMessage: false);
		}
		_paramConsumerData = parametersData;
		UpdatePartToPartConnections();
	}

	[BrowserFormConnectionProvider(InfoPathResourceManager.Ids.BrowserFormWebPartPartToPartParameter, "BrowserFormWebPartRowProvider", AllowsMultipleConnections = true)]
	public IWebPartRow GetProvider()
	{
		return this;
	}

	void IWebPartRow.GetRowData(RowCallback callback)
	{
		if (_rowProviderCallbacks == null)
		{
			_rowProviderCallbacks = new List<RowCallback>();
		}
		_rowProviderCallbacks.Add(callback);
		UpdatePartToPartConnections();
	}

	private static bool IsCrossPage(SPWebPartConnection conn)
	{
		if (conn.SourcePageUrl.Length <= 0)
		{
			return conn.TargetPageUrl.Length > 0;
		}
		return true;
	}

	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	public bool IsCompatibleWith(WebPart consumerWebPart, ConnectionPoint srcConnectionPoint, ConnectionPoint targetConnectionPoint)
	{
		//IL_00ee: Expected O, but got Unknown
		//IL_0171: Unknown result type (might be due to invalid IL or missing references)
		//IL_0178: Expected O, but got Unknown
		string text = ((targetConnectionPoint != null) ? targetConnectionPoint.ID : string.Empty);
		string text2 = ((srcConnectionPoint != null) ? srcConnectionPoint.ID : string.Empty);
		if (consumerWebPart == null)
		{
			return false;
		}
		if ((text == "WorkbookUrl" || text == "NamedObject" || text2 == "WorkbookUrl" || text2 == "NamedObject") && consumerWebPart.GetType().AssemblyQualifiedName.StartsWith("Microsoft.Office.Excel.WebUI.ExcelWebRenderer, Microsoft.Office.Excel.WebUI, "))
		{
			return false;
		}
		if (text == "BrowserFormWebPartRowConsumer" || text2 == "BrowserFormWebPartRowConsumer")
		{
			if (IsListItemForm || IsListItemPage)
			{
				return false;
			}
			DataFormWebPart val = (DataFormWebPart)(object)((consumerWebPart is DataFormWebPart) ? consumerWebPart : null);
			if (val == null)
			{
				return false;
			}
			using (new AllowAccessDeniedException(allowAccessDenied: true))
			{
				try
				{
					SPList sPListFromDataFormWebPartUnsafe = GetSPListFromDataFormWebPartUnsafe(val);
					if (sPListFromDataFormWebPartUnsafe == null || sPListFromDataFormWebPartUnsafe.HasExternalDataSource)
					{
						return false;
					}
				}
				catch (UnauthorizedAccessException)
				{
					ULS.SendTraceTag(1819966009u, ULSCat.msoulscat_formservices_runtime, ULSTraceLevel.Verbose, "BrowserFormWebPart: Insufficient permissions to access the list");
				}
				catch (SPException ex2)
				{
					SPException ex3 = ex2;
					ULS.SendTraceTag(1831874608u, ULSCat.msoulscat_formservices_runtime, ULSTraceLevel.Verbose, "BrowserFormWebPart: Unable to access the list ({0})", ((Exception)(object)ex3).Message);
				}
			}
		}
		if (((Control)(object)this).Page != null && text2 != "BrowserFormWebPartRowProvider")
		{
			WebPartManager currentWebPartManager = WebPartManager.GetCurrentWebPartManager(((Control)(object)this).Page);
			SPWebPartManager val2 = (SPWebPartManager)(object)((currentWebPartManager is SPWebPartManager) ? currentWebPartManager : null);
			if (val2 != null)
			{
				foreach (SPWebPartConnection item in (CollectionBase)(object)val2.SPWebPartConnections)
				{
					SPWebPartConnection val3 = item;
					if ((object)val3.Consumer == this && text2 != val3.ConsumerConnectionPointID && text != val3.ConsumerConnectionPointID)
					{
						return false;
					}
				}
			}
		}
		return true;
	}
}
