using System;
using System.Collections;
using System.Globalization;
using System.Text;
using System.Web.UI;
using Microsoft.SharePoint.Internal;
using Microsoft.SharePoint.Utilities;
using Microsoft.SharePoint.WebControls;

namespace Microsoft.SharePoint.ApplicationPages;

public class VersionsPage : LayoutsPageBase
{
	public interface ISPFileVersion
	{
		DateTime Created { get; }

		int ID { get; }

		long Size { get; }

		string CreatedBy { get; }

		string Url { get; }

		string ParentFolder { get; }

		string CheckInComment { get; }

		string VersionLabel { get; }

		bool IsCur { get; }

		SPFileLevel Level { get; }

		bool CanViewProperty { get; }

		string ProgId { get; }
	}

	public class CurrentFileVersion : ISPFileVersion
	{
		private SPFile m_file;

		private SPListItem m_item;

		private SPRegionalSettings m_rs;

		public DateTime Created
		{
			get
			{
				if (m_item != null && m_rs != null)
				{
					return m_rs.TimeZone.LocalTimeToUTC((DateTime)((SPItem)m_item)["Modified"]);
				}
				return m_file.TimeLastModified;
			}
		}

		public int ID => m_file.UIVersion;

		public long Size => m_file.Length;

		public string CreatedBy => (string)m_file.Properties["vti_modifiedby"];

		public string Url => m_file.Url;

		public string ParentFolder
		{
			get
			{
				if (!SPKillSwitch.IsActivated(EncodeRootFoldeKillSwitch, "6/12/2017", "Encode ParentFolder Querystring"))
				{
					return SPHttpUtility.UrlKeyValueEncode(m_file.ParentFolder.ServerRelativeUrl);
				}
				return m_file.ParentFolder.ServerRelativeUrl;
			}
		}

		public string CheckInComment => m_file.CheckInComment;

		public string VersionLabel => m_file.UIVersionLabel;

		public bool IsCur => true;

		public SPFileLevel Level => m_file.Level;

		public bool CanViewProperty => m_item != null;

		public string ProgId => m_file.ProgID;

		public CurrentFileVersion(SPFile file, SPListItem item, SPRegionalSettings regionalsetting)
		{
			m_file = file;
			m_item = item;
			m_rs = regionalsetting;
		}
	}

	public class OldFileVersion : ISPFileVersion
	{
		private SPFileVersion m_fileversion;

		private SPListItemVersion m_itemversion;

		public DateTime Created
		{
			get
			{
				if (m_itemversion != null)
				{
					return m_itemversion.Created;
				}
				return m_fileversion.Created;
			}
		}

		public int ID => m_fileversion.ID;

		public long Size => m_fileversion.Length;

		public string CreatedBy => (string)m_fileversion.Properties["vti_modifiedby"];

		public string Url => m_fileversion.Url;

		public string ParentFolder
		{
			get
			{
				if (!SPKillSwitch.IsActivated(EncodeRootFoldeKillSwitch, "6/12/2017", "Encode ParentFolder Querystring"))
				{
					return SPHttpUtility.UrlKeyValueEncode(m_fileversion.File.ParentFolder.ServerRelativeUrl);
				}
				return m_fileversion.File.ParentFolder.ServerRelativeUrl;
			}
		}

		public string CheckInComment => m_fileversion.CheckInComment;

		public string VersionLabel => m_fileversion.VersionLabel;

		public bool IsCur => m_fileversion.IsCurrentVersion;

		public SPFileLevel Level => m_fileversion.Level;

		public bool CanViewProperty => m_itemversion != null;

		public string ProgId => (string)m_fileversion.Properties["vti_progid"];

		public OldFileVersion(SPFileVersion fileversion, SPListItemVersion itemversion)
		{
			m_fileversion = fileversion;
			m_itemversion = itemversion;
		}
	}

	public interface ISPItemVersion
	{
		DateTime Created { get; }

		int ID { get; }

		string CreatedBy { get; }

		string Url { get; }

		string ParentFolder { get; }

		string VersionLabel { get; }

		bool IsCur { get; }

		SPListItemVersion Item { get; }

		SPFileLevel Level { get; }

		object GetFieldValue(SPField field);

		string GetFieldValueAsHtml(SPField field, string source);

		string GetTruncatedFieldValueAsText(SPField field);

		string GetTruncatedFieldValueAsHtml(SPField field);

		string GetFieldValueAsText(SPField field);
	}

	public class ItemVersion : ISPItemVersion
	{
		private const int MaxTextFieldLength = 250;

		private SPListItemVersion m_itemversion;

		public DateTime Created => m_itemversion.Created;

		public int ID => m_itemversion.VersionId;

		public string CreatedBy
		{
			get
			{
				string text = (string)m_itemversion["Editor"];
				string result = null;
				if (text.IndexOf(';') != -1)
				{
					result = text.Split(';')[1];
				}
				return result;
			}
		}

		public string Url => m_itemversion.Url;

		public string ParentFolder
		{
			get
			{
				SPFile file = m_itemversion.ListItem.File;
				if (file != null)
				{
					return file.ParentFolder.ServerRelativeUrl;
				}
				return m_itemversion.ListItem.ParentList.RootFolder.ServerRelativeUrl;
			}
		}

		public string VersionLabel => m_itemversion.VersionLabel;

		public bool IsCur => m_itemversion.IsCurrentVersion;

		public SPListItemVersion Item => m_itemversion;

		public SPFileLevel Level => m_itemversion.Level;

		public ItemVersion(SPListItemVersion itemversion)
		{
			m_itemversion = itemversion;
		}

		public object GetFieldValue(SPField field)
		{
			return Item[field.InternalName];
		}

		public string GetFieldValueAsHtml(SPField field, string source)
		{
			object obj = Item[field.InternalName];
			string text = ((!(field is SPFieldUser)) ? field.GetFieldValueAsHtml(obj) : ((SPFieldUser)((field is SPFieldUser) ? field : null)).GetFieldValueAsHtml(obj, ID, source));
			if (text == null)
			{
				text = "";
			}
			return text;
		}

		public string GetFieldValueAsText(SPField field)
		{
			object obj = Item[field.InternalName];
			string text = field.GetFieldValueAsText(obj);
			if (text == null)
			{
				text = "";
			}
			return text;
		}

		public string GetTruncatedFieldValueAsText(SPField field)
		{
			string fieldValueAsText = GetFieldValueAsText(field);
			if (string.IsNullOrEmpty(fieldValueAsText) || fieldValueAsText.Length <= 250)
			{
				return fieldValueAsText;
			}
			return fieldValueAsText.Substring(0, 250) + "...";
		}

		public string GetTruncatedFieldValueAsHtml(SPField field)
		{
			string fieldValueAsHtml = GetFieldValueAsHtml(field, null);
			if (string.IsNullOrEmpty(fieldValueAsHtml) || fieldValueAsHtml.Length < 250)
			{
				return fieldValueAsHtml;
			}
			bool flag = fieldValueAsHtml.IndexOf("<div>") == 0;
			bool flag2 = fieldValueAsHtml.IndexOf("<a href") == 0;
			bool flag3 = false;
			bool flag4 = false;
			int num = 0;
			for (int i = 0; i < fieldValueAsHtml.Length; i++)
			{
				if (flag3)
				{
					if (fieldValueAsHtml[i] == '>')
					{
						flag3 = false;
					}
				}
				else if (flag4)
				{
					if (fieldValueAsHtml[i] == ';')
					{
						flag4 = false;
						num++;
					}
				}
				else if (fieldValueAsHtml[i] == '<')
				{
					flag3 = true;
				}
				else if (fieldValueAsHtml[i] == '&')
				{
					flag4 = true;
				}
				else
				{
					num++;
				}
				if (!flag3 && !flag4 && num > 250)
				{
					fieldValueAsHtml = fieldValueAsHtml.Substring(0, i + 1) + "...";
					if (flag)
					{
						fieldValueAsHtml += "</div>";
					}
					if (flag2)
					{
						fieldValueAsHtml += "</a>";
					}
					if (field is SPFieldMultiLineText && ((SPFieldMultiLineText)((field is SPFieldMultiLineText) ? field : null)).RichText)
					{
						string text = "vfv" + ID + field.InternalName;
						string text2 = "<div id=\"" + text + "\"></div>";
						text2 += "<script type=\"text/javascript\">\n";
						text2 += "// <![CDATA[\n";
						text2 = text2 + "document.getElementById(\"" + text + "\").innerHTML=\"";
						text2 += SPHttpUtility.EcmaScriptStringLiteralEncode(fieldValueAsHtml);
						text2 += "\";";
						text2 += "\n// ]]>\n";
						return text2 + "</script>";
					}
					return fieldValueAsHtml;
				}
			}
			return fieldValueAsHtml;
		}
	}

	internal class FileVersionComparer : IComparer
	{
		public int Compare(object x, object y)
		{
			return ((ISPFileVersion)x).ID.CompareTo(((ISPFileVersion)y).ID);
		}
	}

	internal class FileModifiedComparer : IComparer
	{
		public int Compare(object x, object y)
		{
			return ((ISPFileVersion)x).Created.CompareTo(((ISPFileVersion)y).Created);
		}
	}

	internal class FileModifiedByComparer : IComparer
	{
		public int Compare(object x, object y)
		{
			ISPFileVersion iSPFileVersion = (ISPFileVersion)x;
			ISPFileVersion iSPFileVersion2 = (ISPFileVersion)y;
			int num = iSPFileVersion.CreatedBy.CompareTo(iSPFileVersion2.CreatedBy);
			if (num == 0)
			{
				num = iSPFileVersion.Created.CompareTo(iSPFileVersion2.Created);
			}
			return num;
		}
	}

	internal class FileSizeComparer : IComparer
	{
		public int Compare(object x, object y)
		{
			ISPFileVersion iSPFileVersion = (ISPFileVersion)x;
			ISPFileVersion iSPFileVersion2 = (ISPFileVersion)y;
			int num = iSPFileVersion.Size.CompareTo(iSPFileVersion2.Size);
			if (num == 0)
			{
				num = iSPFileVersion.Created.CompareTo(iSPFileVersion2.Created);
			}
			return num;
		}
	}

	internal class FileCommentsComparer : IComparer
	{
		public int Compare(object x, object y)
		{
			ISPFileVersion iSPFileVersion = (ISPFileVersion)x;
			ISPFileVersion iSPFileVersion2 = (ISPFileVersion)y;
			string text = iSPFileVersion.CheckInComment;
			string text2 = iSPFileVersion2.CheckInComment;
			if (text == null)
			{
				text = "";
			}
			if (text2 == null)
			{
				text2 = "";
			}
			int num = text.CompareTo(text2);
			if (num == 0)
			{
				num = iSPFileVersion.Created.CompareTo(iSPFileVersion2.Created);
			}
			return num;
		}
	}

	internal class ItemVersionComparer : IComparer
	{
		public int Compare(object x, object y)
		{
			return ((ISPItemVersion)x).ID.CompareTo(((ISPItemVersion)y).ID);
		}
	}

	internal class ItemModifiedComparer : IComparer
	{
		public int Compare(object x, object y)
		{
			return ((ISPItemVersion)x).Created.CompareTo(((ISPItemVersion)y).Created);
		}
	}

	internal class ItemModifiedByComparer : IComparer
	{
		public int Compare(object x, object y)
		{
			ISPItemVersion iSPItemVersion = (ISPItemVersion)x;
			ISPItemVersion iSPItemVersion2 = (ISPItemVersion)y;
			int num = iSPItemVersion.CreatedBy.CompareTo(iSPItemVersion2.CreatedBy);
			if (num == 0)
			{
				num = iSPItemVersion.Created.CompareTo(iSPItemVersion2.Created);
			}
			return num;
		}
	}

	private static readonly Guid EncodeRootFoldeKillSwitch = new Guid("9AB1DC9D-1885-4A6B-9951-156042C13332");

	public string m_listId;

	public string m_itemId;

	public string m_urlSource;

	public string m_sortCol;

	public string m_sortOrder;

	public string m_fileName;

	public bool m_hasDocumentStream;

	public bool m_isWebPartPage;

	public SPFile m_file;

	public ArrayList m_fileversions;

	public Hashtable m_fileversionsmap;

	public Hashtable m_prevfileversion;

	public SPListItem m_item;

	public ArrayList m_itemversions;

	public Hashtable m_itemversionsmap;

	public Hashtable m_previtemversion;

	public SPList m_list;

	public SPRegionalSettings m_rs;

	public string m_strsource;

	private SPWeb m_web;

	public bool m_hasRemoteContext;

	private static IComparer s_fileVersionComparer = new FileVersionComparer();

	private static IComparer s_fileModifiedComparer = new FileModifiedComparer();

	private static IComparer s_fileModifiedByComparer = new FileModifiedByComparer();

	private static IComparer s_fileSizeComparer = new FileSizeComparer();

	private static IComparer s_fileCommentsComparer = new FileCommentsComparer();

	private static IComparer s_itemVersionComparer = new ItemVersionComparer();

	private static IComparer s_itemModifiedComparer = new ItemModifiedComparer();

	private static IComparer s_itemModifiedByComparer = new ItemModifiedByComparer();

	public SPWeb EffectiveWeb
	{
		get
		{
			if (m_web != null)
			{
				return m_web;
			}
			if (SPContext.Current != null && SPContext.Current.HasRemoteContext)
			{
				m_hasRemoteContext = true;
				m_web = SPContext.Current.GetRemoteContext().Web;
			}
			else
			{
				m_web = ((UnsecuredLayoutsPageBase)this).Web;
				m_hasRemoteContext = false;
			}
			return m_web;
		}
	}

	public SPList List => m_list;

	public bool VersioningEnabled
	{
		get
		{
			if (List != null)
			{
				return List.EnableVersioning;
			}
			return false;
		}
	}

	public string ListId => m_listId;

	public string ItemId => m_itemId;

	public bool Moderated
	{
		get
		{
			if (List != null)
			{
				return List.EnableModeration;
			}
			return false;
		}
	}

	public bool MinorVersionEnabled
	{
		get
		{
			if (List != null)
			{
				return List.EnableMinorVersions;
			}
			return false;
		}
	}

	public string OpenControl
	{
		get
		{
			if (m_hasDocumentStream && ((LayoutsPageBase)this).PageTarget.DoesUserHavePermissions((SPBasePermissions)68719476736L))
			{
				string htmlType = HtmlType;
				return SPUtility.MapToControl(EffectiveWeb, m_file.Url, htmlType);
			}
			return "";
		}
	}

	public string OpenApp
	{
		get
		{
			if (m_hasDocumentStream && ((LayoutsPageBase)this).PageTarget.DoesUserHavePermissions((SPBasePermissions)68719476736L))
			{
				string htmlType = HtmlType;
				return SPUtility.MapToApp(EffectiveWeb, m_file.Url, htmlType);
			}
			return "";
		}
	}

	public string HtmlType
	{
		get
		{
			if (m_hasDocumentStream)
			{
				string result = "";
				if (m_list != null && m_item != null && ((SPItem)m_item)["HTML_x0020_File_x0020_Type"] != null)
				{
					result = ((SPItem)m_item)["HTML_x0020_File_x0020_Type"].ToString();
				}
				return result;
			}
			return "";
		}
	}

	public int CheckoutUserID
	{
		get
		{
			//IL_000e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0014: Invalid comparison between Unknown and I4
			if (m_file != null && (int)m_file.CheckOutType != 2)
			{
				try
				{
					return ((SPMember)m_file.CheckedOutByUser).ID;
				}
				catch
				{
					return 0;
				}
			}
			return 0;
		}
	}

	public string Sourceparameters => m_strsource;

	protected override SPBasePermissions RightsRequired => (SPBasePermissions)64;

	protected override void OnLoad(EventArgs e)
	{
		//IL_035d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0364: Expected O, but got Unknown
		//IL_014c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0153: Expected O, but got Unknown
		((LayoutsPageBase)this).OnLoad(e);
		InitializeQueryStringMembers();
		HtcMenuClientFiles.RegisterScript((Page)(object)this, ((Control)(object)this).Context);
		string value = SPRequestParameterUtility.GetValue(((Page)this).Request, "op", new string[5] { "DeleteAll", "Delete", "Restore", "TakeOffline", "DeleteAllMinor" }, StringComparison.Ordinal);
		string value2 = SPRequestParameterUtility.GetValue<string>(((Page)this).Request, "ver");
		switch (value)
		{
		case "DeleteAll":
			DeleteAll();
			break;
		case "Delete":
			Delete(value2);
			break;
		case "Restore":
			Restore(value2);
			break;
		case "TakeOffline":
			TakeOffline();
			break;
		case "DeleteAllMinor":
			DeleteAllMinors();
			break;
		}
		if (m_hasDocumentStream)
		{
			int num = 0;
			m_fileversions = new ArrayList();
			CurrentFileVersion value3 = new CurrentFileVersion(m_file, m_item, m_rs);
			m_fileversions.Add(value3);
			SPListItemVersionCollection val = null;
			if (m_item != null)
			{
				val = m_item.Versions;
			}
			foreach (SPFileVersion item in (SPBaseCollection)m_file.Versions)
			{
				SPFileVersion val2 = item;
				int iD = val2.ID;
				SPListItemVersion itemversion = null;
				if (val != null)
				{
					itemversion = val.GetVersionFromID(iD);
				}
				OldFileVersion value4 = new OldFileVersion(val2, itemversion);
				m_fileversions.Add(value4);
			}
			m_fileversions.Sort(s_fileVersionComparer);
			m_prevfileversion = new Hashtable();
			for (num = 1; num < m_fileversions.Count; num++)
			{
				m_prevfileversion[((ISPFileVersion)m_fileversions[num]).ID] = ((ISPFileVersion)m_fileversions[num - 1]).ID;
			}
			if (m_sortCol == "Modified")
			{
				m_fileversions.Sort(s_fileModifiedComparer);
			}
			else if (m_sortCol == "ModifiedBy")
			{
				m_fileversions.Sort(s_fileModifiedByComparer);
			}
			else if (m_sortCol == "Size")
			{
				m_fileversions.Sort(s_fileSizeComparer);
			}
			else if (m_sortCol == "Comments")
			{
				m_fileversions.Sort(s_fileCommentsComparer);
			}
			else
			{
				m_fileversions.Sort(s_fileVersionComparer);
			}
			if (m_sortOrder != "a")
			{
				m_fileversions.Reverse();
			}
			m_fileversionsmap = new Hashtable();
			for (num = 0; num < m_fileversions.Count; num++)
			{
				ISPFileVersion iSPFileVersion = (ISPFileVersion)m_fileversions[num];
				m_fileversionsmap[iSPFileVersion.ID] = num;
			}
		}
		if (m_item == null)
		{
			return;
		}
		int num2 = 0;
		m_itemversions = new ArrayList();
		foreach (SPListItemVersion item2 in (SPBaseCollection)m_item.Versions)
		{
			SPListItemVersion itemversion2 = item2;
			ItemVersion value5 = new ItemVersion(itemversion2);
			m_itemversions.Add(value5);
		}
		m_itemversions.Sort(s_itemVersionComparer);
		m_previtemversion = new Hashtable();
		for (num2 = 1; num2 < m_itemversions.Count; num2++)
		{
			m_previtemversion[((ISPItemVersion)m_itemversions[num2]).ID] = ((ISPItemVersion)m_itemversions[num2 - 1]).ID;
		}
		if (m_sortCol == "Modified")
		{
			m_itemversions.Sort(s_itemModifiedComparer);
		}
		else if (m_sortCol == "ModifiedBy")
		{
			m_itemversions.Sort(s_itemModifiedByComparer);
		}
		else
		{
			m_itemversions.Sort(s_itemVersionComparer);
		}
		if (m_sortOrder != "a")
		{
			m_itemversions.Reverse();
		}
		m_itemversionsmap = new Hashtable();
		for (num2 = 0; num2 < m_itemversions.Count; num2++)
		{
			ISPItemVersion iSPItemVersion = (ISPItemVersion)m_itemversions[num2];
			m_itemversionsmap[iSPItemVersion.ID] = num2;
		}
	}

	protected ISPFileVersion GetFileVersionById(int ID)
	{
		object obj = m_fileversionsmap[ID];
		if (obj == null)
		{
			return null;
		}
		return (ISPFileVersion)m_fileversions[(int)obj];
	}

	protected int GetPrevFileVersionId(int ID)
	{
		object obj = m_prevfileversion[ID];
		if (obj == null)
		{
			return -1;
		}
		return (int)obj;
	}

	protected ISPItemVersion GetItemVersionById(int ID)
	{
		object obj = m_itemversionsmap[ID];
		if (obj == null)
		{
			return null;
		}
		return (ISPItemVersion)m_itemversions[(int)obj];
	}

	protected int GetPrevItemVersionId(int ID)
	{
		object obj = m_previtemversion[ID];
		if (obj == null)
		{
			return -1;
		}
		return (int)obj;
	}

	private void InitializeQueryStringMembers()
	{
		//IL_0069: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d1: Unknown result type (might be due to invalid IL or missing references)
		//IL_0146: Unknown result type (might be due to invalid IL or missing references)
		//IL_0280: Unknown result type (might be due to invalid IL or missing references)
		//IL_0285: Invalid comparison between I4 and Unknown
		//IL_0343: Unknown result type (might be due to invalid IL or missing references)
		m_fileName = SPRequestParameterUtility.GetValue<string>(((Page)this).Request, "FileName");
		m_listId = SPRequestParameterUtility.TryGetValueCheckType<Guid>(((Page)this).Request, "list");
		m_itemId = SPRequestParameterUtility.TryGetValueCheckType<int>(((Page)this).Request, "id");
		if (m_listId != null)
		{
			Guid guid = default(Guid);
			if (!SPUtility.TryParseGuid(m_listId, ref guid))
			{
				throw new SPException(SPResource.GetString("ListGone", new object[0]));
			}
			m_list = EffectiveWeb.Lists[guid];
		}
		m_urlSource = SPRequestParameterUtility.GetValue<string>(((Page)this).Request, "Source");
		if (m_listId != null && m_itemId != null)
		{
			if (!int.TryParse(m_itemId, NumberStyles.Integer, CultureInfo.InvariantCulture, out var result))
			{
				throw new SPException(SPResource.GetString("ItemGone", new object[0]));
			}
			m_item = m_list.GetItemById(result);
		}
		if (m_item != null && (string)((SPItem)m_item)["FSObjType"] == "1")
		{
			m_file = null;
		}
		else if (m_fileName != null)
		{
			if (m_fileName.Length == 0)
			{
				throw new SPException(SPResource.GetString("ItemGone", new object[0]));
			}
			if (!SPKillSwitch.IsActivated(new Guid("A05BA7E1-C641-47A4-AC39-83517D0D4FDC"), "09/05/2016", "Use SPResourcePath KillSwitch"))
			{
				m_file = EffectiveWeb.GetFile(SPResourcePath.FromDecodedUrl(m_fileName));
			}
			else
			{
				m_file = EffectiveWeb.GetFile(m_fileName);
			}
			if (m_file != null && !m_file.Exists)
			{
				m_file = null;
			}
			if (m_file != null && (m_itemId == null || m_listId == null) && m_file.Item != null)
			{
				if (m_item == null)
				{
					m_item = m_file.Item;
					m_itemId = ((SPItem)m_item).ID.ToString();
				}
				if (m_list == null)
				{
					m_listId = m_file.ParentFolder.ContainingDocumentLibrary.ToString();
					m_list = EffectiveWeb.Lists[new Guid(m_listId)];
				}
			}
		}
		else if (m_item != null && m_list != null && 1 == (int)m_list.BaseType)
		{
			m_file = m_item.File;
		}
		if (m_item != null)
		{
			((LayoutsPageBase)this).PageTarget = (ISecurableObject)(object)m_item;
		}
		else if (m_list != null)
		{
			((LayoutsPageBase)this).PageTarget = (ISecurableObject)(object)m_list;
		}
		m_hasDocumentStream = m_file != null && (m_item == null || m_file.InDocumentLibrary);
		if (m_hasDocumentStream)
		{
			string text = m_file.Name.ToLowerInvariant();
			if (SPUtility.StsEndsWith(text, ".aspx") || SPUtility.StsEndsWith(text, ".master"))
			{
				m_isWebPartPage = true;
			}
		}
		if (m_item == null && m_file == null)
		{
			throw new SPException(SPResource.GetString("ItemGone", new object[0]));
		}
		m_sortCol = SPRequestParameterUtility.GetValue<string>(((Page)this).Request, "col");
		m_sortOrder = SPRequestParameterUtility.GetValue<string>(((Page)this).Request, "order");
		if (m_sortCol == null || m_sortCol == "")
		{
			m_sortCol = "Number";
			m_sortOrder = "d";
		}
		if (m_sortOrder == null || m_sortOrder == "")
		{
			m_sortOrder = "a";
		}
		SPContext context = SPContext.GetContext(((Control)(object)this).Context);
		m_rs = context.RegionalSettings;
		if (((UnsecuredLayoutsPageBase)this).IsDialogMode)
		{
			m_strsource = "";
		}
		else
		{
			m_strsource = "&Source=" + SPHttpUtility.UrlKeyValueEncode(((UnsecuredLayoutsPageBase)this).CurrentRequestUrlAndQuery);
		}
	}

	private void DeleteAll()
	{
		if (m_hasDocumentStream)
		{
			if (EffectiveWeb.Site.WebApplication.RecycleBinEnabled)
			{
				m_file.Versions.RecycleAll();
			}
			else
			{
				m_file.Versions.DeleteAll();
			}
		}
		else if (EffectiveWeb.Site.WebApplication.RecycleBinEnabled)
		{
			m_item.Versions.RecycleAll();
		}
		else
		{
			m_item.Versions.DeleteAll();
		}
		RefreshWithoutOp();
	}

	private void DeleteAllMinors()
	{
		if (EffectiveWeb.Site.WebApplication.RecycleBinEnabled)
		{
			m_file.Versions.RecycleAllMinorVersions();
		}
		else
		{
			m_file.Versions.DeleteAllMinorVersions();
		}
		RefreshWithoutOp();
	}

	private void Delete(string ver)
	{
		//IL_00ad: Unknown result type (might be due to invalid IL or missing references)
		//IL_005b: Unknown result type (might be due to invalid IL or missing references)
		int num = int.Parse(ver);
		if (m_hasDocumentStream)
		{
			SPFileVersion versionFromID = m_file.Versions.GetVersionFromID(num);
			if (versionFromID == null)
			{
				throw new SPException(SPResource.GetString("VersionMissingError", new object[0]));
			}
			if (EffectiveWeb.Site.WebApplication.RecycleBinEnabled)
			{
				versionFromID.Recycle();
			}
			else
			{
				versionFromID.Delete();
			}
		}
		else
		{
			SPListItemVersion versionFromID2 = m_item.Versions.GetVersionFromID(num);
			if (versionFromID2 == null)
			{
				throw new SPException(SPResource.GetString("VersionMissingError", new object[0]));
			}
			if (EffectiveWeb.Site.WebApplication.RecycleBinEnabled)
			{
				versionFromID2.Recycle();
			}
			else
			{
				versionFromID2.Delete();
			}
		}
		RefreshWithoutOp();
	}

	private void Restore(string ver)
	{
		int num = int.Parse(ver);
		if (m_hasDocumentStream)
		{
			m_file.Versions.RestoreByID(num);
		}
		else
		{
			m_item.Versions.RestoreByID(num);
		}
		RefreshWithoutOp();
	}

	private void TakeOffline()
	{
		if (m_file != null)
		{
			m_file.TakeOffline();
		}
		RefreshWithoutOp();
	}

	private void RefreshWithoutOp()
	{
		SPUtility.Redirect(SortUrl(), (SPRedirectFlags)1, ((Control)(object)this).Context);
	}

	public string SortUrl(string col, string order)
	{
		StringBuilder stringBuilder = new StringBuilder(SPUtility.GetWebLayoutsFolder(((UnsecuredLayoutsPageBase)this).Web));
		stringBuilder.Append("versions.aspx");
		bool flag = true;
		if (m_fileName != null)
		{
			stringBuilder.Append(flag ? "?" : "&");
			stringBuilder.Append("FileName=");
			stringBuilder.Append(SPHttpUtility.UrlKeyValueEncode(m_fileName));
			flag = false;
		}
		if (m_listId != null)
		{
			stringBuilder.Append(flag ? "?" : "&");
			stringBuilder.Append("list=");
			stringBuilder.Append(SPHttpUtility.NoEncode(m_listId));
			flag = false;
		}
		if (m_itemId != null)
		{
			stringBuilder.Append(flag ? "?" : "&");
			stringBuilder.Append("ID=");
			stringBuilder.Append(SPHttpUtility.NoEncode(m_itemId));
			flag = false;
		}
		if (col != null)
		{
			stringBuilder.Append(flag ? "?" : "&");
			stringBuilder.Append("col=");
			stringBuilder.Append(SPHttpUtility.NoEncode(col));
			flag = false;
		}
		if (order != null)
		{
			stringBuilder.Append(flag ? "?" : "&");
			stringBuilder.Append("order=");
			stringBuilder.Append(SPHttpUtility.NoEncode(order));
			flag = false;
		}
		if (m_urlSource != null)
		{
			stringBuilder.Append(flag ? "?" : "&");
			stringBuilder.Append("Source=");
			stringBuilder.Append(SPHttpUtility.UrlKeyValueEncode(m_urlSource));
			flag = false;
		}
		if (m_hasRemoteContext)
		{
			string remoteListQueryStringParameters = SPUtility.GetRemoteListQueryStringParameters(false, false);
			if (remoteListQueryStringParameters != null)
			{
				stringBuilder.Append(SPHttpUtility.NoEncode(remoteListQueryStringParameters));
			}
		}
		return stringBuilder.ToString();
	}

	public string SortUrl(string col)
	{
		string order = "a";
		if (col == m_sortCol && m_sortOrder == "a")
		{
			order = "d";
		}
		return SortUrl(col, order);
	}

	public string SortUrl()
	{
		return SortUrl(m_sortCol, m_sortOrder);
	}

	public string SortImage()
	{
		if (m_sortOrder == "a")
		{
			return "/" + SPUtility.ContextLayoutsFolder + "/images/sort.gif";
		}
		return "/" + SPUtility.ContextLayoutsFolder + "/images/rsort.gif";
	}

	public string SortAlt()
	{
		if (m_sortOrder == "a")
		{
			return SPResource.GetString("VersionsSortAscending", new object[0]);
		}
		return SPResource.GetString("VersionsSortDescending", new object[0]);
	}
}
