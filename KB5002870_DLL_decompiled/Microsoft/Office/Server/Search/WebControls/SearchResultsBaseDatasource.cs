using System;
using System.Collections.Generic;
using System.Collections.Specialized;
using System.Globalization;
using System.Net;
using System.Security.Permissions;
using System.Web;
using System.Web.UI;
using Microsoft.Office.Server.Diagnostics;
using Microsoft.Office.Server.Search.Query;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.Office.Server.Search.WebControls;

[AspNetHostingPermission(SecurityAction.InheritanceDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public abstract class SearchResultsBaseDatasource : DataSourceControl
{
	private const string ASPNetEventTargetTagID = "__EVENTTARGET";

	private const string PoeplePopupControlID = "PopupControl51A944753DF0430C8FE1EBAA70F3E945";

	private SearchResultsBaseDatasourceView _View;

	private int _ResultsPerPage = 10;

	private string _Query;

	private string _SupplementalQuery;

	private bool _RemoveDuplicates = true;

	private bool _EnableStemming;

	private bool _EnablePhonetic;

	private bool _EnableNicknames;

	private bool _IgnoreNoise = true;

	private string _PropertiesToRetrieve;

	private bool _UseLocationVisualisation = true;

	private SearchResultsBaseWebPart _ParentWebpart;

	private SortCollection _SortOrder;

	private CultureInfo _QueryLanguage;

	private int _StartAt = 1;

	private Dictionary<string, ICredentials> _UserCredentials = new Dictionary<string, ICredentials>();

	private bool _isInPopupControlAsyncPostBackInitialized;

	private SPDateFormat _DateFormat = (SPDateFormat)1;

	private bool _isInPopupControlAsyncPostBack;

	private string _RankingModelID = string.Empty;

	private bool _IsLocationPeople;

	public bool IsInPopupControlAsyncPostBack
	{
		get
		{
			if (!_isInPopupControlAsyncPostBackInitialized)
			{
				if (ParentWebpart == null)
				{
					ULS.SendTraceTag(1684944179u, ULSCat.msoulscat_SEARCH_Query, ULSTraceLevel.Unexpected, "Parent webpart is null.");
					_isInPopupControlAsyncPostBack = false;
					_isInPopupControlAsyncPostBackInitialized = true;
					return _isInPopupControlAsyncPostBack;
				}
				Page page = ((Control)(object)ParentWebpart).Page;
				if (page == null)
				{
					ULS.SendTraceTag(1684944180u, ULSCat.msoulscat_SEARCH_Query, ULSTraceLevel.Unexpected, "control.Page is null.");
					_isInPopupControlAsyncPostBack = false;
					_isInPopupControlAsyncPostBackInitialized = true;
					return _isInPopupControlAsyncPostBack;
				}
				ScriptManager current = ScriptManager.GetCurrent(page);
				if (current == null)
				{
					ULS.SendTraceTag(1684944181u, ULSCat.msoulscat_SEARCH_Query, ULSTraceLevel.Unexpected, "page.ScriptManager is null.");
					_isInPopupControlAsyncPostBack = false;
					_isInPopupControlAsyncPostBackInitialized = true;
					return _isInPopupControlAsyncPostBack;
				}
				if (current.IsInAsyncPostBack)
				{
					string text = current.AsyncPostBackSourceElementID;
					if (string.IsNullOrEmpty(text))
					{
						HttpRequest request = page.Request;
						if (request == null)
						{
							ULS.SendTraceTag(1684944182u, ULSCat.msoulscat_SEARCH_Query, ULSTraceLevel.Unexpected, "page.Request is null.");
							_isInPopupControlAsyncPostBack = false;
							_isInPopupControlAsyncPostBackInitialized = true;
							return _isInPopupControlAsyncPostBack;
						}
						NameValueCollection form = request.Form;
						if (form == null)
						{
							ULS.SendTraceTag(1684944183u, ULSCat.msoulscat_SEARCH_Query, ULSTraceLevel.Unexpected, "page.Request.Form is null.");
							_isInPopupControlAsyncPostBack = false;
							_isInPopupControlAsyncPostBackInitialized = true;
							return _isInPopupControlAsyncPostBack;
						}
						text = form["__EVENTTARGET"];
					}
					if (string.IsNullOrEmpty(text))
					{
						ULS.SendTraceTag(1684944184u, ULSCat.msoulscat_SEARCH_Query, ULSTraceLevel.Unexpected, "Could not fetch asyncPostBackSourceElementID.");
						_isInPopupControlAsyncPostBack = false;
						_isInPopupControlAsyncPostBackInitialized = true;
						return _isInPopupControlAsyncPostBack;
					}
					if (text.IndexOf("PopupControl51A944753DF0430C8FE1EBAA70F3E945", StringComparison.Ordinal) != -1)
					{
						ULS.SendTraceTag(1684944185u, ULSCat.msoulscat_SEARCH_Query, ULSTraceLevel.Medium, "Special control id {0} found.", text);
						_isInPopupControlAsyncPostBack = true;
						_isInPopupControlAsyncPostBackInitialized = true;
						return _isInPopupControlAsyncPostBack;
					}
					ULS.SendTraceTag(1684944225u, ULSCat.msoulscat_SEARCH_Query, ULSTraceLevel.Verbose, "Control id {0} does not match special id.", text);
					_isInPopupControlAsyncPostBack = false;
					_isInPopupControlAsyncPostBackInitialized = true;
					return _isInPopupControlAsyncPostBack;
				}
				ULS.SendTraceTag(1684944226u, ULSCat.msoulscat_SEARCH_Query, ULSTraceLevel.Verbose, "not in async post back.");
				_isInPopupControlAsyncPostBack = false;
				_isInPopupControlAsyncPostBackInitialized = true;
				return _isInPopupControlAsyncPostBack;
			}
			return _isInPopupControlAsyncPostBack;
		}
	}

	public string Query
	{
		get
		{
			return _Query;
		}
		set
		{
			_Query = value;
		}
	}

	public string SupplementalQuery
	{
		get
		{
			return _SupplementalQuery;
		}
		set
		{
			_SupplementalQuery = value;
		}
	}

	public int ResultsPerPage
	{
		get
		{
			return _ResultsPerPage;
		}
		set
		{
			_ResultsPerPage = value;
			if (value < 0)
			{
				_ResultsPerPage = 0;
			}
		}
	}

	public bool RemoveDuplicates
	{
		get
		{
			return _RemoveDuplicates;
		}
		set
		{
			_RemoveDuplicates = value;
		}
	}

	public bool EnableStemming
	{
		get
		{
			return _EnableStemming;
		}
		set
		{
			_EnableStemming = value;
		}
	}

	public bool EnablePhonetic
	{
		get
		{
			return _EnablePhonetic;
		}
		set
		{
			_EnablePhonetic = value;
		}
	}

	public bool EnableNicknames
	{
		get
		{
			return _EnableNicknames;
		}
		set
		{
			_EnableNicknames = value;
		}
	}

	public bool IgnoreNoise
	{
		get
		{
			return _IgnoreNoise;
		}
		set
		{
			_IgnoreNoise = value;
		}
	}

	public string PropertiesToRetrieve
	{
		get
		{
			return _PropertiesToRetrieve;
		}
		set
		{
			_PropertiesToRetrieve = value;
		}
	}

	public bool UseLocationVisualization
	{
		get
		{
			return _UseLocationVisualisation;
		}
		set
		{
			_UseLocationVisualisation = value;
		}
	}

	public CultureInfo QueryLanguage
	{
		get
		{
			return _QueryLanguage;
		}
		set
		{
			_QueryLanguage = value;
		}
	}

	public int StartAt
	{
		get
		{
			return _StartAt;
		}
		set
		{
			_StartAt = value;
		}
	}

	public SortCollection SortOrder
	{
		get
		{
			if (_SortOrder == null)
			{
				_SortOrder = new SortCollection();
			}
			return _SortOrder;
		}
	}

	public string RankingModelID
	{
		get
		{
			return _RankingModelID;
		}
		set
		{
			_RankingModelID = value;
		}
	}

	internal bool IsLocationPeople
	{
		get
		{
			return _IsLocationPeople;
		}
		set
		{
			_IsLocationPeople = value;
		}
	}

	public virtual SearchResultsBaseWebPart ParentWebpart
	{
		get
		{
			return _ParentWebpart;
		}
		set
		{
			_ParentWebpart = value;
		}
	}

	public virtual bool IsTriggered
	{
		get
		{
			if (View == null)
			{
				ULS.SendTraceTag(1684944227u, ULSCat.msoulscat_SEARCH_Query, ULSTraceLevel.Medium, "No view is assoicated with the datasource");
				return false;
			}
			return View.IsTriggered;
		}
	}

	public Dictionary<string, ICredentials> UserCredentials => _UserCredentials;

	public SPDateFormat DateFormat
	{
		get
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			return _DateFormat;
		}
		set
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			//IL_0002: Unknown result type (might be due to invalid IL or missing references)
			_DateFormat = value;
		}
	}

	protected SearchResultsBaseDatasourceView View
	{
		get
		{
			return _View;
		}
		set
		{
			_View = value;
		}
	}

	public SearchResultsBaseDatasource(SearchResultsBaseWebPart ParentWebpart)
	{
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_ParentWebpart = ParentWebpart;
	}

	public virtual SearchResultsBaseDatasourceView GetView()
	{
		return View;
	}

	public void AllPropertiesSet()
	{
		if (View == null)
		{
			throw new InvalidOperationException();
		}
		View.SetPropertiesOnQdra();
	}

	protected override DataSourceView GetView(string viewName)
	{
		return GetView();
	}
}
