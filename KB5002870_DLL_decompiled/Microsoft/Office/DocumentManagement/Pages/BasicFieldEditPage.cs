using System;
using System.Globalization;
using System.Web.UI;
using System.Web.UI.WebControls;
using Microsoft.Office.Server.Utilities;
using Microsoft.SharePoint;
using Microsoft.SharePoint.Utilities;
using Microsoft.SharePoint.WebControls;

namespace Microsoft.Office.DocumentManagement.Pages;

public class BasicFieldEditPage : LayoutsPageBase
{
	private const int TitleMax = 90;

	protected PlaceHolder GroupNameSection;

	protected DropDownList idLCID1;

	protected DropDownList idLCID2;

	protected SPSite spServer;

	protected SPListCollection spLists;

	protected SPList spList;

	protected string strDefaultViewUrl;

	protected string strLinkTitle;

	protected SPBaseType iBaseType;

	protected SPListTemplateType iServerTemplate;

	protected string strContainerParam = string.Empty;

	protected bool bListHasVersioning;

	protected string strHttpPath = "";

	protected string strNextUsing = "";

	protected SPFieldCollection spFields;

	protected string strField = "";

	protected string strFieldId = "";

	protected SPField spField;

	protected int cFieldUsage;

	protected string strListId;

	protected int indexOfCurrentField;

	protected bool bHideTaiwanCalendar;

	private string m_strDefaultEditPage;

	private string m_strCtId;

	private int m_iListVersion;

	private string m_strFieldType = string.Empty;

	private string m_strDdlInputName = "LCID";

	private int m_lcidCurrency;

	private SPRegionalSettings m_rs;

	public string DefaultEditPage
	{
		get
		{
			if (m_strDefaultEditPage == null)
			{
				m_strDefaultEditPage = "ListEdit.aspx";
			}
			return m_strDefaultEditPage;
		}
		set
		{
			m_strDefaultEditPage = value;
		}
	}

	public string ContentTypeId
	{
		get
		{
			if (m_strCtId == null)
			{
				if (Microsoft.Office.Server.Utilities.CommonUtility.CurrentUri.ToString().IndexOf("ctype", StringComparison.Ordinal) != -1)
				{
					m_strCtId = ((Page)this).Request.QueryString.GetValues("ctype")[0];
					strNextUsing = null;
				}
				if (m_strCtId == null)
				{
					m_strCtId = string.Empty;
				}
			}
			return m_strCtId;
		}
	}

	public int Version
	{
		get
		{
			return m_iListVersion;
		}
		set
		{
			m_iListVersion = value;
		}
	}

	public string FieldTypeName
	{
		get
		{
			return m_strFieldType;
		}
		set
		{
			m_strFieldType = value;
		}
	}

	public string CurrencyFormInputName
	{
		get
		{
			return m_strDdlInputName;
		}
		set
		{
			m_strDdlInputName = value;
		}
	}

	public int CurrencyLocaleId
	{
		get
		{
			//IL_0016: Unknown result type (might be due to invalid IL or missing references)
			//IL_001d: Invalid comparison between Unknown and I4
			//IL_003d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0044: Invalid comparison between Unknown and I4
			//IL_0026: Unknown result type (might be due to invalid IL or missing references)
			//IL_004d: Unknown result type (might be due to invalid IL or missing references)
			if (m_lcidCurrency == 0)
			{
				if (spField != null)
				{
					if ((int)spField.Type == 10)
					{
						m_lcidCurrency = ((SPFieldCurrency)spField).CurrencyLocaleId;
					}
					else if ((int)spField.Type == 17)
					{
						m_lcidCurrency = ((SPFieldCalculated)spField).CurrencyLocaleId;
					}
				}
				if (m_lcidCurrency == 0)
				{
					m_lcidCurrency = ((UnsecuredLayoutsPageBase)this).Web.CurrencyLocaleID;
				}
			}
			return m_lcidCurrency;
		}
		set
		{
			m_lcidCurrency = value;
		}
	}

	public SPRegionalSettings RegionalSettings
	{
		get
		{
			if (m_rs == null)
			{
				SPContext context = SPContext.GetContext(((Control)(object)this).Context);
				m_rs = context.RegionalSettings;
			}
			return m_rs;
		}
	}

	protected override void OnLoad(EventArgs e)
	{
		//IL_0229: Unknown result type (might be due to invalid IL or missing references)
		//IL_0230: Unknown result type (might be due to invalid IL or missing references)
		//IL_018c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0191: Unknown result type (might be due to invalid IL or missing references)
		//IL_019d: Unknown result type (might be due to invalid IL or missing references)
		//IL_01a2: Unknown result type (might be due to invalid IL or missing references)
		//IL_043b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0441: Invalid comparison between Unknown and I4
		//IL_034e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0354: Invalid comparison between Unknown and I4
		//IL_036c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0373: Expected O, but got Unknown
		((LayoutsPageBase)this).OnLoad(e);
		spLists = ((UnsecuredLayoutsPageBase)this).Web.Lists;
		bool catchAccessDeniedException = ((UnsecuredLayoutsPageBase)this).Web.Site.CatchAccessDeniedException;
		((UnsecuredLayoutsPageBase)this).Web.Site.CatchAccessDeniedException = false;
		try
		{
			spLists.ListsForCurrentUser = true;
			string[] values = ((Page)this).Request.QueryString.GetValues("List");
			if (values != null && values.Length > 0)
			{
				strListId = values[0];
			}
		}
		catch
		{
		}
		finally
		{
			((UnsecuredLayoutsPageBase)this).Web.Site.CatchAccessDeniedException = catchAccessDeniedException;
		}
		bHideTaiwanCalendar = true;
		int lCID = ((UnsecuredLayoutsPageBase)this).Web.Locale.LCID;
		if ((((UnsecuredLayoutsPageBase)this).Web.Language == 1028 && lCID != 2052 && lCID != 3076 && lCID != 5124) || (((UnsecuredLayoutsPageBase)this).Web.Language != 2052 && lCID == 1028))
		{
			CultureInfo cultureInfo = new CultureInfo(1028, useUserOverride: false);
			System.Globalization.Calendar calendar = new TaiwanCalendar();
			cultureInfo.DateTimeFormat.Calendar = calendar;
			if (cultureInfo.DateTimeFormat.GetEraName(1).Length > 0)
			{
				bHideTaiwanCalendar = false;
			}
		}
		if (strListId != null)
		{
			GroupNameSection.Visible = false;
			spList = spLists.GetList(new Guid(strListId), true);
			((SPSecurableObject)spList).CheckPermissions((SPBasePermissions)2048);
			strDefaultViewUrl = spList.DefaultViewUrl;
			strLinkTitle = spList.Title;
			iBaseType = spList.BaseType;
			iServerTemplate = spList.BaseTemplate;
			strContainerParam = "List=" + SPHttpUtility.UrlKeyValueEncode(spList.ID.ToString("B").ToUpper(CultureInfo.InvariantCulture));
			bListHasVersioning = spList.EnableVersioning;
			((LayoutsPageBase)this).PageTarget = (ISecurableObject)(object)spList;
		}
		else
		{
			spList = null;
			strDefaultViewUrl = ((UnsecuredLayoutsPageBase)this).Web.Url;
			strLinkTitle = ((UnsecuredLayoutsPageBase)this).Web.Title;
			iBaseType = (SPBaseType)(-1);
			iServerTemplate = (SPListTemplateType)(-1);
			strContainerParam = "Web=" + SPHttpUtility.UrlKeyValueEncode(((UnsecuredLayoutsPageBase)this).Web.ID.ToString("B").ToUpper(CultureInfo.InvariantCulture));
		}
		spFields = ((spList == null) ? ((UnsecuredLayoutsPageBase)this).Web.Fields : spList.Fields);
		strField = ((Page)this).Request.QueryString["Field"];
		strFieldId = ((Page)this).Request.QueryString["FieldId"];
		if (!string.IsNullOrEmpty(strFieldId))
		{
			spField = spFields[new Guid(strFieldId)];
		}
		if (spField == null && !string.IsNullOrEmpty(strField))
		{
			spField = spFields.GetFieldByInternalName(strField);
		}
		if (spField != null)
		{
			cFieldUsage = (spField.UsedInWebContentTypes ? 1 : 0);
			if (spList != null && (int)spList.BaseType == 4)
			{
				foreach (SPField item in (SPBaseCollection)spFields)
				{
					SPField val = item;
					if (val.InternalName != spField.InternalName)
					{
						indexOfCurrentField++;
						continue;
					}
					break;
				}
			}
		}
		strHttpPath = SPUtility.GetWebLayoutsFolder(((UnsecuredLayoutsPageBase)this).Web) + "mngfield.aspx?i=1";
		strNextUsing = ((Page)this).Request.QueryString["Source"];
		if (strNextUsing != null && !strNextUsing.StartsWith("http", StringComparison.Ordinal) && !strNextUsing.StartsWith("/", StringComparison.Ordinal))
		{
			strNextUsing = null;
		}
		if (strNextUsing == null)
		{
			if (spList != null)
			{
				if ((int)spList.BaseType == 4)
				{
					DefaultEditPage = "SurvEdit.aspx";
				}
				strNextUsing = SPUtility.GetWebLayoutsFolder(((UnsecuredLayoutsPageBase)this).Web) + DefaultEditPage + "?" + strContainerParam;
			}
			else
			{
				strNextUsing = SPUtility.GetWebLayoutsFolder(((UnsecuredLayoutsPageBase)this).Web) + "mngfield.aspx";
			}
		}
		if (spList != null)
		{
			Version = spList.Version;
		}
	}

	protected static bool BranchingAllowedTo(SPField spFieldTmp)
	{
		//IL_001f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0026: Invalid comparison between Unknown and I4
		//IL_0029: Unknown result type (might be due to invalid IL or missing references)
		//IL_0030: Invalid comparison between Unknown and I4
		if (spFieldTmp == null)
		{
			throw new ArgumentNullException("spFieldTmp");
		}
		if (!spFieldTmp.Hidden && !spFieldTmp.ReadOnlyField && (int)spFieldTmp.Type != 26)
		{
			return (int)spFieldTmp.Type != 12;
		}
		return false;
	}

	protected static string TruncatedTitle(string title)
	{
		if (title == null)
		{
			throw new ArgumentNullException("title");
		}
		if (title.Length <= 90)
		{
			return title;
		}
		return title.Substring(0, 90) + "...";
	}

	protected static bool IsPreviewableCalType(int iCalType)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0004: Unknown result type (might be due to invalid IL or missing references)
		//IL_0006: Invalid comparison between Unknown and I4
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		//IL_000a: Unknown result type (might be due to invalid IL or missing references)
		//IL_001c: Expected I4, but got Unknown
		//IL_001c: Unknown result type (might be due to invalid IL or missing references)
		//IL_001f: Invalid comparison between Unknown and I4
		bool flag = false;
		SPCalendarType val = (SPCalendarType)iCalType;
		if ((int)val != 1)
		{
			switch (val - 6)
			{
			default:
				if ((int)val != 16)
				{
					return false;
				}
				break;
			case 0:
			case 1:
			case 2:
				break;
			}
		}
		return true;
	}

	protected static bool CanSetUniquenessOnNewField(string fldTypeName)
	{
		return CanSetUniquenessOnNewFieldCore(fldTypeName);
	}

	internal static bool CanSetUniquenessOnNewFieldCore(string fldTypeName)
	{
		switch (fldTypeName)
		{
		case "Integer":
		case "Text":
		case "DateTime":
		case "Number":
		case "Currency":
		case "Choice":
		case "Lookup":
			return true;
		default:
			return false;
		}
	}

	protected internal static void ThrowIfTooManyFieldsIndexed()
	{
		//IL_001f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0025: Expected O, but got Unknown
		//IL_0066: Unknown result type (might be due to invalid IL or missing references)
		int num = 0;
		foreach (SPField item in (SPBaseCollection)SPContext.Current.List.Fields)
		{
			SPField val = item;
			if (val.Indexed)
			{
				num++;
			}
		}
		if (num >= 10)
		{
			throw new SPException(SPResource.GetString(CultureInfo.CurrentUICulture, "TooManyIndexedFieldsFromFldEdit", new object[0]));
		}
	}
}
