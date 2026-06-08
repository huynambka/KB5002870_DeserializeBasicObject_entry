using System;
using System.Collections;
using System.Globalization;
using System.IO;
using System.Threading;
using System.Web.UI;
using System.Web.UI.WebControls;
using Microsoft.SharePoint.Utilities;
using Microsoft.SharePoint.WebControls;

namespace Microsoft.SharePoint.ApplicationPages;

public class BasicFieldEditPage : LayoutsPageBase
{
	protected const string m_strIdPrefix = "onetidCurrency";

	protected const double m_valExample = 123456.0;

	private const int m_cchTitleMax = 90;

	private const string m_strCurrencyDescBase = "currency_desc_lcid_";

	protected PlaceHolder GroupNameSection;

	protected DropDownList idLCID1;

	protected DropDownList idLCID2;

	internal CurrencyInformationCollection currencyInfo;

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

	private Hashtable m_htFmtSamples;

	private string m_strDefaultEditPage;

	private string m_strCtId;

	private int m_iListVersion;

	private string m_strFieldType = string.Empty;

	private string m_strDdlInputName = "LCID";

	private int m_lcidCurrency;

	private SPRegionalSettings m_rs;

	protected object[,] m_rgCurr;

	private string m_strCurrencyFmt;

	private NumberFormatInfo m_nfi;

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
				if (SPRequestParameterUtility.HasParameter(((Page)this).Request, "ctype"))
				{
					m_strCtId = SPRequestParameterUtility.GetValue<string>(((Page)this).Request, "ctype", (SPRequestParameterSource)2);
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

	private object[,] Currencies
	{
		get
		{
			if (m_rgCurr == null)
			{
				m_rgCurr = ((UnsecuredLayoutsPageBase)this).Web.RegionalSettings.GetCurrencyList();
			}
			return m_rgCurr;
		}
	}

	private string CurrencyFormatString
	{
		get
		{
			if (m_strCurrencyFmt == null)
			{
				m_strCurrencyFmt = ((UnsecuredLayoutsPageBase)this).GetResourceString("currency_sample_format", new object[0]);
			}
			return m_strCurrencyFmt;
		}
	}

	private NumberFormatInfo CurrencyFormat
	{
		get
		{
			if (m_nfi == null)
			{
				m_nfi = (NumberFormatInfo)Thread.CurrentThread.CurrentCulture.NumberFormat.Clone();
			}
			return m_nfi;
		}
	}

	protected void PopulateCurrencyList(DropDownList ddl)
	{
		if (ddl == null)
		{
			return;
		}
		CurrencyFormInputName = ddl.ClientID;
		for (int i = 0; i < Currencies.GetLength(1); i++)
		{
			int num = Convert.ToInt32(Currencies[0, i]);
			if (num >= 0 || num == CurrencyLocaleId)
			{
				string value = num.ToString(CultureInfo.InvariantCulture);
				string currencyItemString = GetCurrencyItemString(num);
				ListItem listItem = new ListItem(currencyItemString, value);
				listItem.Selected = CurrencyLocaleId == num;
				ddl.Items.Add(listItem);
			}
		}
		if (CurrencyLocaleId == -1055)
		{
			ListItem listItem2 = ddl.Items.FindByValue("1055");
			if (listItem2 != null)
			{
				listItem2.Selected = true;
			}
		}
	}

	protected override void OnLoad(EventArgs e)
	{
		//IL_0018: Unknown result type (might be due to invalid IL or missing references)
		//IL_001f: Expected O, but got Unknown
		//IL_019c: Unknown result type (might be due to invalid IL or missing references)
		//IL_01a3: Unknown result type (might be due to invalid IL or missing references)
		//IL_0104: Unknown result type (might be due to invalid IL or missing references)
		//IL_0109: Unknown result type (might be due to invalid IL or missing references)
		//IL_0115: Unknown result type (might be due to invalid IL or missing references)
		//IL_011a: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b1: Unknown result type (might be due to invalid IL or missing references)
		//IL_0264: Unknown result type (might be due to invalid IL or missing references)
		//IL_03c3: Unknown result type (might be due to invalid IL or missing references)
		//IL_03c9: Invalid comparison between Unknown and I4
		//IL_02df: Unknown result type (might be due to invalid IL or missing references)
		//IL_02e5: Invalid comparison between Unknown and I4
		//IL_02fd: Unknown result type (might be due to invalid IL or missing references)
		//IL_0303: Expected O, but got Unknown
		((LayoutsPageBase)this).OnLoad(e);
		spLists = ((UnsecuredLayoutsPageBase)this).Web.Lists;
		SuppressAccessDeniedRedirectInScope val = new SuppressAccessDeniedRedirectInScope();
		try
		{
			spLists.ListsForCurrentUser = true;
			string value = SPRequestParameterUtility.GetValue<string>(((Page)this).Request, "List", (SPRequestParameterSource)2);
			if (value != null)
			{
				strListId = value;
			}
		}
		catch
		{
		}
		finally
		{
			((IDisposable)val)?.Dispose();
		}
		bHideTaiwanCalendar = SPUtility.HideTaiwanCalendar(((UnsecuredLayoutsPageBase)this).Web, ((UnsecuredLayoutsPageBase)this).Web.Locale.LCID);
		if (strListId != null)
		{
			GroupNameSection.Visible = false;
			Guid guid = default(Guid);
			if (!SPUtility.TryParseGuid(strListId, ref guid))
			{
				throw new SPException(SPResource.GetString("ListGone", new object[0]));
			}
			spList = spLists.GetList(guid, true);
			((SPSecurableObject)spList).CheckPermissions((SPBasePermissions)2048);
			strDefaultViewUrl = spList.DefaultViewUrl;
			strLinkTitle = spList.Title;
			iBaseType = spList.BaseType;
			iServerTemplate = spList.BaseTemplate;
			strContainerParam = "List=" + SPHttpUtility.UrlKeyValueEncode(spList.ID.ToString("B").ToUpper());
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
			strContainerParam = "Web=" + SPHttpUtility.UrlKeyValueEncode(((UnsecuredLayoutsPageBase)this).Web.ID.ToString("B").ToUpper());
		}
		spFields = ((spList == null) ? ((UnsecuredLayoutsPageBase)this).Web.Fields : spList.Fields);
		strField = SPRequestParameterUtility.GetValue<string>(((Page)this).Request, "Field");
		strFieldId = SPRequestParameterUtility.GetValue<string>(((Page)this).Request, "FieldId");
		if (!string.IsNullOrEmpty(strFieldId))
		{
			Guid? guid2 = SPRequestParameterUtility.TryGetValue<Guid?>(((Page)this).Request, "FieldId");
			if (!guid2.HasValue)
			{
				throw new SPException(SPResource.GetString("FieldGone", new object[0]));
			}
			spField = spFields.GetFieldById(guid2.Value, true);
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
					SPField val2 = item;
					if (val2.InternalName != spField.InternalName)
					{
						indexOfCurrentField++;
						continue;
					}
					break;
				}
			}
		}
		strHttpPath = SPUtility.GetWebLayoutsFolder(((UnsecuredLayoutsPageBase)this).Web) + "mngfield.aspx?i=1";
		strNextUsing = SPRequestParameterUtility.GetValue<string>(((Page)this).Request, "Source");
		if (strNextUsing != null && !strNextUsing.StartsWith("http") && !strNextUsing.StartsWith("/"))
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
		if (SPRequestParameterUtility.QueryStringEquals(((Page)this).Request, "FieldTypeParam", "Calculated", StringComparison.Ordinal) || (spField != null && spField is SPFieldCalculated))
		{
			PopulateCurrencyList(idLCID1);
		}
		else
		{
			PopulateCurrencyList(idLCID2);
		}
	}

	protected bool BranchingAllowedTo(SPField spFieldTmp)
	{
		//IL_0011: Unknown result type (might be due to invalid IL or missing references)
		//IL_0018: Invalid comparison between Unknown and I4
		//IL_001b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0022: Invalid comparison between Unknown and I4
		if (!spFieldTmp.Hidden && !spFieldTmp.ReadOnlyField && (int)spFieldTmp.Type != 26)
		{
			return (int)spFieldTmp.Type != 12;
		}
		return false;
	}

	protected string TruncatedTitle(string title)
	{
		if (title.Length <= 90)
		{
			return title;
		}
		return title.Substring(0, 90) + "...";
	}

	protected bool IsPreviewableCalType(int iCalType)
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

	protected bool ShouldShowEnforceUniqueValuesValidationWarning(out string validationMessage)
	{
		return ShouldShowEnforceUniqueValuesValidationWarningCore(spList, out validationMessage);
	}

	protected bool CanSetUniquenessOnNewField(string fldTypeName)
	{
		return CanSetUniquenessOnNewFieldCore(((UnsecuredLayoutsPageBase)this).Web, fldTypeName);
	}

	internal static bool ShouldShowEnforceUniqueValuesValidationWarningCore(SPList list, out string validationMessage)
	{
		validationMessage = string.Empty;
		if (list != null)
		{
			bool hasUniqueScopes = list.HasUniqueScopes;
			if (list.EnableModeration && hasUniqueScopes)
			{
				validationMessage = SPResource.GetString("EnforceUniqueValuesValidationWarningContentApprovalAndUniquePerms", new object[0]);
				return true;
			}
			if (list.EnableModeration)
			{
				validationMessage = SPResource.GetString("EnforceUniqueValuesValidationWarningContentApproval", new object[0]);
				return true;
			}
			if (hasUniqueScopes)
			{
				validationMessage = SPResource.GetString("EnforceUniqueValuesValidationWarningUniquePerms", new object[0]);
				return true;
			}
		}
		return false;
	}

	private static bool? CanSetUniquenessOnNewFieldForTypeName(string fldTypeName)
	{
		switch (fldTypeName)
		{
		case "Boolean":
		case "BusinessData":
		case "URL":
		case "Calculated":
		case "Geolocation":
			return false;
		case "Integer":
		case "Text":
		case "DateTime":
		case "Number":
		case "Currency":
		case "Choice":
		case "Lookup":
			return true;
		default:
			return null;
		}
	}

	internal static bool CanSetUniquenessOnNewFieldCore(SPWeb web, string fldTypeName)
	{
		bool? flag = CanSetUniquenessOnNewFieldForTypeName(fldTypeName);
		if (flag.HasValue)
		{
			return flag.Value;
		}
		string text = null;
		try
		{
			SPFieldTypeDefinition val = web.FieldTypeDefinitionCollection[fldTypeName];
			text = val.BaseRenderingTypeName;
		}
		catch (ArgumentException)
		{
		}
		if (!string.IsNullOrEmpty(text))
		{
			flag = CanSetUniquenessOnNewFieldForTypeName(text);
			if (flag.HasValue)
			{
				return flag.Value;
			}
		}
		return false;
	}

	protected bool CanSetUniquenessOnField(SPField field)
	{
		return CanSetUniquenessOnFieldCore(field);
	}

	protected internal static void ThrowIfTooManyFieldsIndexed(SPList list)
	{
		//IL_001f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0025: Expected O, but got Unknown
		//IL_0076: Unknown result type (might be due to invalid IL or missing references)
		int num = 0;
		foreach (SPField item in (SPBaseCollection)SPContext.Current.List.Fields)
		{
			SPField val = item;
			if (val.Indexed)
			{
				num++;
			}
		}
		if (num >= SPFieldIndexCollection.Capacity)
		{
			throw new SPException(SPResource.GetString("TooManyIndexedFieldsFromFldEdit", new object[1] { SPFieldIndexCollection.Capacity }));
		}
	}

	protected internal static void WriteFieldNamesForFormulaColumnPicker(TextWriter output, SPFieldCollection fields, string currentDisplayName)
	{
		//IL_0030: Unknown result type (might be due to invalid IL or missing references)
		//IL_0036: Expected O, but got Unknown
		//IL_00f9: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ff: Expected O, but got Unknown
		SortedList sortedList = new SortedList(new Comparer(fields.Web.Locale), ((SPBaseCollection)fields).Count);
		foreach (SPField item in (SPBaseCollection)fields)
		{
			SPField val = item;
			if ((val is SPFieldText || val is SPFieldCalculated || val is SPFieldNumber || val is SPFieldDateTime || (val is SPFieldChoice && !(val is SPFieldWorkflowStatus)) || (val is SPFieldBoolean && !(val is SPFieldAllDayEvent))) && val.InternalName != "_UIVersionString" && !val.Hidden && val.Title != currentDisplayName)
			{
				sortedList.Add(val.Title + "_" + val.InternalName, val);
			}
		}
		bool flag = true;
		foreach (SPField value in sortedList.Values)
		{
			SPField val2 = value;
			string title = val2.Title;
			SPHttpUtility.NoEncode((object)"<option value=\"[", output);
			SPHttpUtility.HtmlEncode(title, output);
			SPHttpUtility.NoEncode((object)"]\"", output);
			if (flag)
			{
				SPHttpUtility.NoEncode((object)" selected=\"selected\"", output);
				flag = false;
			}
			SPHttpUtility.NoEncode((object)">", output);
			SPHttpUtility.HtmlEncode((title.Length > 20) ? (title.Substring(0, 20) + "...") : title, output);
			SPHttpUtility.NoEncode((object)"</option>", output);
		}
	}

	internal static bool CanSetUniquenessOnFieldCore(SPField field)
	{
		//IL_001b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0021: Invalid comparison between Unknown and I4
		if (!IndexColumns.IsFieldIndexable(field, ignoreMvlCheck: true))
		{
			return false;
		}
		if (SPUtility.IsBuiltInFieldDisallowingUniqueness(field.Id))
		{
			return false;
		}
		if ((int)field.Type != 8)
		{
			return !(field is SPBusinessDataField);
		}
		return false;
	}

	private string GetCurrencyItemString(int lcidCurrency)
	{
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		//IL_0083: Unknown result type (might be due to invalid IL or missing references)
		//IL_0040: Unknown result type (might be due to invalid IL or missing references)
		//IL_0047: Invalid comparison between Unknown and I4
		//IL_0062: Unknown result type (might be due to invalid IL or missing references)
		//IL_0069: Invalid comparison between Unknown and I4
		//IL_004f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0054: Unknown result type (might be due to invalid IL or missing references)
		//IL_0059: Unknown result type (might be due to invalid IL or missing references)
		//IL_0071: Unknown result type (might be due to invalid IL or missing references)
		//IL_0076: Unknown result type (might be due to invalid IL or missing references)
		//IL_007b: Unknown result type (might be due to invalid IL or missing references)
		if (m_htFmtSamples == null)
		{
			m_htFmtSamples = new Hashtable();
		}
		string text = (string)m_htFmtSamples[lcidCurrency];
		if (text == null)
		{
			SPNumberFormatTypes val = (SPNumberFormatTypes)(-1);
			if (spField != null)
			{
				if ((int)spField.Type == 10)
				{
					val = ((SPFieldNumber)(SPFieldCurrency)spField).DisplayFormat;
				}
				else if ((int)spField.Type == 17)
				{
					val = ((SPFieldCalculated)spField).DisplayFormat;
				}
			}
			SPFieldCurrency.GetCombinedNumberFormatInfo(CurrencyFormat, lcidCurrency, val);
			string arg = SPFieldCurrency.FormatValue(123456.0, CurrencyFormat);
			string text2 = "currency_desc_lcid_" + lcidCurrency;
			string resourceString = ((UnsecuredLayoutsPageBase)this).GetResourceString(text2, new object[0]);
			text = string.Format(CurrencyFormatString, arg, resourceString);
			m_htFmtSamples[lcidCurrency] = text;
		}
		return text;
	}
}
