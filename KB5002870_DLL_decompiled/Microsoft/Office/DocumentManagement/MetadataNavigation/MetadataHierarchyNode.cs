using System;
using System.Globalization;
using System.Text;
using System.Text.RegularExpressions;
using System.Web.UI;
using Microsoft.Office.Server.Utilities;
using Microsoft.SharePoint;
using Microsoft.SharePoint.Navigation;
using Microsoft.SharePoint.Publishing;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.Office.DocumentManagement.MetadataNavigation;

internal abstract class MetadataHierarchyNode : IHierarchyData, ISPHierarchyData, IDisposable, IComparable<MetadataHierarchyNode>
{
	internal const string FieldNameNode = "FieldNameNode";

	internal const string ChoiceNode = "ChoiceNode";

	internal const string TaxTermNode = "TaxTermNode";

	internal const string ContentTypeNode = "ContentTypeNode";

	internal const string FoldersLabelNode = "FoldersLabelNode";

	internal const string QParamTreeField = "TreeField";

	internal const string QParamTreeValue = "TreeValue";

	internal const string ListNode = "ListNode";

	internal const string WebTopType = "WebTopNode";

	internal const string WebType = "WebNode";

	internal const string FolderNode = "FolderNode";

	internal const string QParamContentTypeFilterFieldName = "ContentType";

	internal const string QParamFilterDesc1 = "FilterDesc1";

	internal const string QParamTaxDesc = "TaxDesc";

	internal const string QParamFallbackLimit = "FallbackLimit";

	internal const string QParamIndexKey = "IndexKey";

	internal const string QParamMDNWebId = "MDWeb";

	internal const string QParamListId = "List";

	internal const string QStringFormatTreeField = "TreeField={0}";

	internal const string QStringFormatFilter = "TreeField={0}&TreeValue={1}";

	internal const string DataPathPrefix = "30:";

	internal const string DataPathSeparator = ":";

	internal const string DataPathEncodedSep = "|";

	protected MetadataHierarchyNode parentNode;

	protected MetadataHierarchyNodes mylocalchildren;

	protected MetadataHierarchyDataSource mylocalds;

	internal MetadataNavigationHierarchy myhierarchy;

	protected string mylocalpath;

	protected string mylocalname;

	protected string mylocalurl = "#";

	protected string mylocaltype;

	protected string mylocalimageUrl;

	protected Guid mylocallistId = Guid.Empty;

	protected Guid mylocalwebId = Guid.Empty;

	protected Guid mylocalfieldId = Guid.Empty;

	protected Guid mylocalsettingsnodeId;

	protected bool isConfigPageMode;

	protected bool isConfigPageModeInitialized;

	internal static string FieldNameNodeIcon = CommonUtility.GetVersionedLayoutsImageSource("EMMTermSet.png");

	internal static string FoldersLabelNodeIcon = CommonUtility.GetVersionedLayoutsImageSource("mdnfolderslabel.png");

	internal static string MetaDataValueNodeIcon = CommonUtility.GetVersionedLayoutsImageSource("EMMTerm.png");

	internal static string PlvFolderIcon = CommonUtility.GetVersionedLayoutsImageSource("PLV_fldr.png");

	internal static string PlvFolderLabelIcon = CommonUtility.GetVersionedLayoutsImageSource("PLV_fldr_lbl.png");

	internal static string PlvMdnIcon = CommonUtility.GetVersionedLayoutsImageSource("PLV_mdn.png");

	internal static string PlvMdnLabelIcon = CommonUtility.GetVersionedLayoutsImageSource("PLV_mdn_lbl.png");

	private bool mylocalchildrenLoaded;

	private string baseAdditionalQueryString;

	protected bool viewPathVarsInitialized;

	internal bool IsConfigPageMode
	{
		get
		{
			if (!isConfigPageModeInitialized)
			{
				isConfigPageModeInitialized = true;
				isConfigPageMode = MetadataNavigationContext.Current.IsConfigPageMode;
			}
			return isConfigPageMode;
		}
	}

	public Guid FieldId
	{
		get
		{
			if (myhierarchy == null)
			{
				return mylocalfieldId;
			}
			return myhierarchy.FieldId;
		}
	}

	public abstract object UniqueNodeId { get; }

	public string UniqueNodeIdString
	{
		get
		{
			if (UniqueNodeId != null)
			{
				return UniqueNodeId.ToString();
			}
			return string.Empty;
		}
	}

	public virtual string Path => mylocalpath;

	protected virtual string AdditionalQueryString => BaseAdditionalQueryString;

	private string BaseAdditionalQueryString
	{
		get
		{
			if (baseAdditionalQueryString == null)
			{
				baseAdditionalQueryString = MetadataNavigationContext.Current.HierarchyDataSourceControl.AdditionalQueryString ?? string.Empty;
			}
			return baseAdditionalQueryString;
		}
	}

	public virtual string Type => mylocaltype;

	public virtual object Item => this;

	public string UrlSegment => Name;

	public virtual string Name => mylocalname;

	public virtual string ToolTip => Name;

	public string EncodedName => SPEncode.HtmlEncode(Name);

	public virtual string ImageUrl
	{
		get
		{
			if (mylocalimageUrl == null)
			{
				string text;
				if ((text = mylocaltype) != null && text == "FieldNameNode")
				{
					if (myhierarchy != null && myhierarchy.IsFolderHierarchy)
					{
						mylocalimageUrl = (IsPlvBreakawayNode ? PlvFolderLabelIcon : FoldersLabelNodeIcon);
					}
					else
					{
						mylocalimageUrl = (IsPlvBreakawayNode ? PlvMdnLabelIcon : FieldNameNodeIcon);
					}
				}
				else
				{
					mylocalimageUrl = (IsPlvBreakawayNode ? PlvMdnIcon : MetaDataValueNodeIcon);
				}
			}
			return mylocalimageUrl;
		}
	}

	protected virtual bool IsPlvBreakawayNode
	{
		get
		{
			if (FieldId == Guid.Empty)
			{
				return false;
			}
			if (MetadataNavigationContext.Current.IsConfigPageMode)
			{
				return IsBreakawayNode;
			}
			return false;
		}
	}

	protected bool IsBreakawayNode
	{
		get
		{
			MetadataNavigationContext current = MetadataNavigationContext.Current;
			if (current.IsConfigPageFoldersOnly)
			{
				if (current.ConfigPageBreakawayUrls != null)
				{
					return current.ConfigPageBreakawayUrls.Contains(ServerRelativeUrl.ToUpperInvariant());
				}
				return false;
			}
			MetadataNavigationSettings navigationSettings = current.NavigationSettings;
			if (navigationSettings == null)
			{
				return false;
			}
			NodeViewSettings nodeViewSettings = navigationSettings.LookupNodeSettings(FieldId, UniqueNodeIdString);
			if (nodeViewSettings != null)
			{
				return nodeViewSettings.Count != 0;
			}
			return false;
		}
	}

	public virtual string ServerRelativeUrl => CommonUtilities.EnsureUrlStartsWithSlash(mylocalurl);

	public virtual bool IsContextListNode => ListId == SPContext.Current.ListId;

	public virtual string NavigateUrl
	{
		get
		{
			StringBuilder stringBuilder = new StringBuilder();
			bool flag = SPContext.Current.ListId != Guid.Empty && SPContext.Current.ItemId != 0;
			bool flag2 = IsConfigPageMode || (IsContextListNode && !flag && MetadataNavigationContext.Current.XsltListViewWebPart != null);
			string serverRelativeUrl = ServerRelativeUrl;
			if (!MetadataNavigationContext.Current.UseCurrentPageUrl && (!IsContextListNode || flag) && !string.IsNullOrEmpty(AdditionalQueryString))
			{
				serverRelativeUrl = ServerRelativeUrl + (string.IsNullOrEmpty(AdditionalQueryString) ? string.Empty : ("?" + AdditionalQueryString));
			}
			else if (MetadataNavigationContext.Current.UseCurrentPageUrl)
			{
				flag2 = false;
				serverRelativeUrl = Microsoft.Office.Server.Utilities.CommonUtility.CurrentUri.AbsolutePath;
				serverRelativeUrl += "?";
				if (ListId != Guid.Empty)
				{
					serverRelativeUrl = RemoveQP("List", serverRelativeUrl);
					serverRelativeUrl += "&List=";
					serverRelativeUrl += SPHttpUtility.UrlKeyValueEncode(ListId.ToString());
				}
				if (mylocalwebId != Guid.Empty)
				{
					serverRelativeUrl = RemoveQP("MDWeb", serverRelativeUrl);
					serverRelativeUrl = serverRelativeUrl + "&MDWeb=" + SPHttpUtility.UrlKeyValueEncode(mylocalwebId.ToString());
				}
				if (!string.IsNullOrEmpty(AdditionalQueryString))
				{
					serverRelativeUrl = serverRelativeUrl + (AdditionalQueryString.StartsWith("&", StringComparison.OrdinalIgnoreCase) ? string.Empty : "&") + AdditionalQueryString;
				}
				if (Type == "FolderNode")
				{
					serverRelativeUrl = RemoveQP("RootFolder", serverRelativeUrl);
					serverRelativeUrl += "&RootFolder=";
					serverRelativeUrl += SPHttpUtility.UrlKeyValueEncode(ServerRelativeUrl);
					serverRelativeUrl = RemoveQP("AssetUrl", serverRelativeUrl);
					serverRelativeUrl += "&AssetUrl=";
					serverRelativeUrl += SPHttpUtility.UrlKeyValueEncode((mylocalurl != "#") ? mylocalurl : ServerRelativeUrl);
				}
				serverRelativeUrl = serverRelativeUrl.Replace("?&", "?");
			}
			stringBuilder.Append("javascript:_spNavigateHierarchy(this,");
			stringBuilder.Append("'','");
			stringBuilder.Append(SPHttpUtility.EcmaScriptStringLiteralEncode(Path) + "','");
			if (flag2 && !IsConfigPageMode && AdjustUrlForViewSwitching(ref serverRelativeUrl))
			{
				flag2 = false;
			}
			stringBuilder.Append(SPHttpUtility.EcmaScriptStringLiteralEncode(serverRelativeUrl));
			stringBuilder.Append("',");
			stringBuilder.Append(flag2 ? "true" : "false");
			stringBuilder.Append(",'" + SPHttpUtility.EcmaScriptStringLiteralEncode(mylocaltype) + "', ");
			string text = AdditionalQueryString;
			if (IsConfigPageMode)
			{
				text = string.Format(CultureInfo.InvariantCulture, "List={0}{1}{2}", new object[3]
				{
					ListId.ToString(),
					string.IsNullOrEmpty(text) ? string.Empty : "&",
					text
				});
			}
			stringBuilder.Append("'" + SPHttpUtility.EcmaScriptStringLiteralEncode(text) + "')");
			return stringBuilder.ToString();
		}
	}

	public virtual bool HasChildren => false;

	public virtual Guid ListId => mylocallistId;

	internal Guid WebId => mylocalwebId;

	internal string SortKey
	{
		get
		{
			string name = Name;
			if (IsWebType)
			{
				return "W" + name;
			}
			return "N" + name;
		}
	}

	internal bool IsWebType
	{
		get
		{
			if (!string.IsNullOrEmpty(Type) && string.CompareOrdinal(Type, "WebTopNode") != 0)
			{
				return 0 == string.CompareOrdinal(Type, "WebNode");
			}
			return true;
		}
	}

	internal MetadataHierarchyNode()
	{
	}

	public virtual IHierarchicalEnumerable GetChildren()
	{
		if (!mylocalchildrenLoaded)
		{
			PopulateChildren();
		}
		return mylocalchildren;
	}

	protected void PopulateChildren()
	{
		MetadataHierarchyDataView metadataHierarchyDataView = (MetadataHierarchyDataView)mylocalds.GetHierarchicalView(mylocalpath);
		mylocalchildren = (MetadataHierarchyNodes)metadataHierarchyDataView.Select();
		mylocalchildrenLoaded = true;
	}

	internal virtual void EnsureViewPathVarsInitialized()
	{
		if (!viewPathVarsInitialized)
		{
			MetadataHierarchyDataView.ExtractFieldsFromPath(mylocalpath, out mylocaltype, out mylocalwebId, out mylocallistId, out mylocalfieldId);
			viewPathVarsInitialized = true;
		}
	}

	internal SPWeb GetWebForNode()
	{
		SPWeb val = SPContext.Current.Web;
		if (mylocalwebId != val.ID)
		{
			val = SPContext.Current.Site.OpenWeb(mylocalwebId);
		}
		return val;
	}

	private static string RemoveQP(string qpname, string url)
	{
		return Regex.Replace(url, "((?<delim>&+)|^|(?<=[&\\?]))" + Regex.Escape(qpname) + "(=[^&]*)?(?(delim)(&*$|(?=&.))|($|&+))", string.Empty, RegexOptions.IgnoreCase);
	}

	protected bool AdjustUrlForViewSwitching(ref string serverRelativeUrl)
	{
		MetadataNavigationContext current = MetadataNavigationContext.Current;
		MetadataNavigationSettings navigationSettings = current.NavigationSettings;
		if (navigationSettings == null)
		{
			return false;
		}
		NodeViewSettings nodeViewSettings = navigationSettings.LookupNodeSettingsRecursive(FieldId, UniqueNodeIdString, mylocalsettingsnodeId);
		if (!PerLocationViewManager.NeedToSwitchView(SPContext.Current.ViewContext.ViewId, nodeViewSettings))
		{
			return false;
		}
		ConfiguredView configuredView = nodeViewSettings[nodeViewSettings.DefaultViewId];
		serverRelativeUrl = string.Format(CultureInfo.InvariantCulture, "{0}{1}?RootFolder={2}&{3}", UrlUtility.EnsureTrailingSlash(current.Web.ServerRelativeUrl), configuredView.CachedUrl, serverRelativeUrl, AdditionalQueryString);
		return true;
	}

	public virtual IHierarchyData GetParent()
	{
		return parentNode;
	}

	internal void CopyListNodeData(MetadataHierarchyNode parentListNode)
	{
		mylocalurl = parentListNode.ServerRelativeUrl;
	}

	protected string AppendChildQueryStringSegment(string childSegment)
	{
		StringBuilder stringBuilder = new StringBuilder();
		if (!string.IsNullOrEmpty(childSegment))
		{
			stringBuilder.Append(childSegment);
		}
		if (!string.IsNullOrEmpty(BaseAdditionalQueryString))
		{
			if (stringBuilder.Length != 0 && stringBuilder[stringBuilder.Length - 1] == '&' && BaseAdditionalQueryString.StartsWith("&", StringComparison.Ordinal))
			{
				stringBuilder.Append(BaseAdditionalQueryString, 1, BaseAdditionalQueryString.Length - 1);
			}
			else if ((stringBuilder.Length == 0 || stringBuilder[stringBuilder.Length - 1] != '&') && !BaseAdditionalQueryString.StartsWith("&", StringComparison.Ordinal))
			{
				stringBuilder.Append("&").Append(BaseAdditionalQueryString);
			}
			else
			{
				stringBuilder.Append(BaseAdditionalQueryString);
			}
			if (!string.IsNullOrEmpty(childSegment) && childSegment.EndsWith("&", StringComparison.Ordinal) && !BaseAdditionalQueryString.EndsWith("&", StringComparison.Ordinal))
			{
				stringBuilder.Append("&");
			}
		}
		return stringBuilder.ToString();
	}

	public void Dispose()
	{
		if (mylocalds != null)
		{
			mylocalds.Dispose();
		}
	}

	public int CompareTo(MetadataHierarchyNode other)
	{
		if (other == null)
		{
			return -1;
		}
		return string.Compare(SortKey, other.SortKey, StringComparison.CurrentCultureIgnoreCase);
	}
}
