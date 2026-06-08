using System;
using System.Collections;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Xml;
using System.Xml.XPath;
using Microsoft.Office.InfoPath.Server.DocumentLifetime;
using Microsoft.Office.InfoPath.Server.Util;
using Microsoft.Office.Server.Diagnostics;
using Microsoft.Office.Server.Utilities;
using Microsoft.SharePoint.WebControls;

namespace Microsoft.Office.InfoPath.Server.Controls;

internal sealed class PeopleEditorIInfoPathSupportImpl : InfoPathSupportImpl
{
	private const string JavaScriptFunctionDeclaration = "if(typeof(ExternalOnFocus)=='function') {{ ExternalOnFocus('{0}');}}";

	private static string _displayName = "*[local-name()='Person']";

	private static string _insertNodeString = "*[local-name()='{0}']";

	private ArrayList _resolvedEnitities;

	private static string _unresolvedEntityKey = "PEOPLE_PICKER_VALIDATION_ERROR";

	private readonly string _unresolvedDisplayName = "DisplayName";

	private readonly string _divopenTag = "<DIV";

	private readonly string _spanopenTag = "<SPAN";

	private readonly string _spancloseTag = "</SPAN>";

	private readonly int _spancloseTagLength = 7;

	private readonly int _divopenTagLength = 4;

	private readonly string _onActivate = "OnActivate";

	public override bool DoesDataNeedValidation => true;

	public override InfoPathBindDataType GetBindType => InfoPathBindDataType.BindAsXmlDocument;

	public override string GetXPath => "pc:Person";

	public override bool InsertIntoLocation => true;

	public override string GetInsertXPath => "AccountId";

	public override string XmlToEdit => "<pc:Person xmlns:pc=\"http://schemas.microsoft.com/office/infopath/2007/PartnerControls\"><pc:DisplayName/><pc:AccountId/><pc:AccountType/></pc:Person>";

	public override char[] GroupDelimiters => EntityEditor.GetStandardEntitySeparatorCharArray();

	public override char[] FieldDelimiters => new char[0];

	internal PeopleEditorIInfoPathSupportImpl()
	{
	}

	internal PeopleEditorIInfoPathSupportImpl(WebControl peopleEditor)
		: base(peopleEditor)
	{
	}

	protected override void OnPreRender(EventArgs e)
	{
		base.OnPreRender(e);
		WebControl partnerControl = base.PartnerControl;
		PeopleEditor val = (PeopleEditor)(object)((partnerControl is PeopleEditor) ? partnerControl : null);
		((WebControl)(object)val)?.Attributes.Add(_onActivate, $"if(typeof(ExternalOnFocus)=='function') {{ ExternalOnFocus('{((Control)(object)val).ClientID}');}}");
	}

	internal override void OnUpdate(XPathNavigator nav)
	{
		//IL_0054: Unknown result type (might be due to invalid IL or missing references)
		//IL_005a: Expected O, but got Unknown
		XPathNavigator xPathNavigator = nav.SelectSingleNode(string.Format(CultureInfo.CurrentCulture, _insertNodeString, new object[1] { GetInsertXPath }));
		if (xPathNavigator == null || _resolvedEnitities == null)
		{
			return;
		}
		foreach (PickerEntity resolvedEnitity in _resolvedEnitities)
		{
			PickerEntity val = resolvedEnitity;
			if (!string.Equals(val.Key, xPathNavigator.Value, StringComparison.OrdinalIgnoreCase))
			{
				continue;
			}
			XPathNavigator xPathNavigator2 = nav.SelectSingleNode(string.Format(CultureInfo.CurrentCulture, _insertNodeString, new object[1] { "DisplayName" }));
			if (val.IsResolved)
			{
				XPathNavigator xPathNavigator3 = nav.SelectSingleNode(string.Format(CultureInfo.CurrentCulture, _insertNodeString, new object[1] { "AccountType" }));
				if (xPathNavigator2 != null && xPathNavigator3 != null)
				{
					string text = val.EntityData[PeopleEditorEntityDataKeys.PrincipalType] as string;
					if (text == null)
					{
						text = val.EntityType;
					}
					XmlUtils.RemoveXsiNil(xPathNavigator2);
					XmlUtils.RemoveXsiNil(xPathNavigator3);
					xPathNavigator2.SetValue(val.DisplayText);
					if (text != null)
					{
						xPathNavigator3.SetValue(text);
					}
					break;
				}
			}
			else if (xPathNavigator2 != null && !string.IsNullOrEmpty(val.Key))
			{
				xPathNavigator.SetValue(string.Empty);
				EventChange.SetValue(xPathNavigator2, val.Key);
				break;
			}
		}
	}

	public override void Bind(object navigator)
	{
		if (!(navigator is XPathNavigator xPathNavigator))
		{
			return;
		}
		XmlNamespaceManager resolver = new XmlNamespaceManager(xPathNavigator.NameTable);
		XPathNodeIterator xPathNodeIterator = xPathNavigator.Select(_displayName, resolver);
		if (xPathNodeIterator == null)
		{
			return;
		}
		List<string> list = new List<string>();
		while (xPathNodeIterator.MoveNext())
		{
			string text = string.Format(CultureInfo.InvariantCulture, _insertNodeString, new object[1] { GetInsertXPath });
			if (string.IsNullOrEmpty(text))
			{
				continue;
			}
			XPathNavigator xPathNavigator2 = xPathNodeIterator.Current.SelectSingleNode(text, resolver);
			if (xPathNavigator2 != null)
			{
				if (string.IsNullOrEmpty(xPathNavigator2.Value))
				{
					text = string.Format(CultureInfo.InvariantCulture, _insertNodeString, new object[1] { _unresolvedDisplayName });
					xPathNavigator2 = xPathNodeIterator.Current.SelectSingleNode(text, resolver);
				}
				if (xPathNavigator2 != null && !string.IsNullOrEmpty(xPathNavigator2.Value))
				{
					list.Add(xPathNavigator2.Value);
				}
			}
		}
		string[] array = list.ToArray();
		if (IsResolvingOfDataNecessary(array))
		{
			WebControl partnerControl = base.PartnerControl;
			PeopleEditor val = (PeopleEditor)(object)((partnerControl is PeopleEditor) ? partnerControl : null);
			RemoveErrorBoardEntry(_unresolvedEntityKey);
			_resolvedEnitities = val.ResolveAccountsByArrKeys(array);
			if (!string.IsNullOrEmpty(((EntityEditor)val).ErrorMessage))
			{
				SetErrorBoard(_unresolvedEntityKey, ((EntityEditor)val).ErrorMessage);
			}
		}
	}

	private string[] ParseInputAliases(string aliases)
	{
		//IL_0042: Unknown result type (might be due to invalid IL or missing references)
		//IL_01cd: Unknown result type (might be due to invalid IL or missing references)
		//IL_011b: Unknown result type (might be due to invalid IL or missing references)
		//IL_013a: Unknown result type (might be due to invalid IL or missing references)
		if (string.IsNullOrEmpty(aliases))
		{
			return null;
		}
		aliases = StrEatUpNbsp(aliases);
		string[] array = null;
		Hashtable hashtable = new Hashtable(StringComparer.CurrentCultureIgnoreCase);
		string text = string.Empty;
		int num = 0;
		int num2 = aliases.IndexOf(_spanopenTag, StringComparison.InvariantCultureIgnoreCase);
		while (num2 > -1)
		{
			text = text + ((EntityEditor)(PeopleEditor)base.PartnerControl).EntitySeparator + HttpEncodingUtility.HtmlAttributeDecode(aliases.Substring(num, num2 - num).Trim());
			int num3 = aliases.IndexOf(_divopenTag, num2, StringComparison.InvariantCultureIgnoreCase);
			if (num3 != -1)
			{
				string input = aliases.Substring(num3);
				string attribute = GetAttribute("key", input);
				string attribute2 = GetAttribute("displaytext", input);
				string text2 = HttpEncodingUtility.HtmlAttributeDecode(attribute);
				string value = HttpEncodingUtility.HtmlAttributeDecode(attribute2);
				int startIndex = aliases.IndexOf(_spancloseTag, num2, StringComparison.InvariantCultureIgnoreCase) + _spancloseTagLength;
				startIndex = aliases.IndexOf(_spancloseTag, startIndex, StringComparison.InvariantCultureIgnoreCase) + _spancloseTagLength;
				if (!hashtable.ContainsKey(text2))
				{
					hashtable.Add(text2, value);
					object obj = text;
					text = string.Concat(obj, ((EntityEditor)(PeopleEditor)base.PartnerControl).EntitySeparator, text2, ((EntityEditor)(PeopleEditor)base.PartnerControl).EntitySeparator);
				}
				aliases.IndexOf(_divopenTag, num3 + _divopenTagLength, StringComparison.InvariantCultureIgnoreCase);
				num = startIndex;
				num2 = aliases.IndexOf(_spanopenTag, startIndex, StringComparison.InvariantCultureIgnoreCase);
				continue;
			}
			ULS.SendTraceTag(1831892835u, ULSCat.msoulscat_formservices_runtime, ULSTraceLevel.Medium, "Person/Group Picker: The following input to be resolved is not in the expected format: {0}", aliases);
			return null;
		}
		text += HttpEncodingUtility.HtmlAttributeDecode(aliases.Substring(num).Trim());
		return text.Split(((EntityEditor)(PeopleEditor)base.PartnerControl).EntitySeparators, StringSplitOptions.RemoveEmptyEntries);
	}

	public override string[] ValidateData(string aliases)
	{
		//IL_009e: Unknown result type (might be due to invalid IL or missing references)
		string[] array = null;
		string[] array2 = null;
		array = ParseInputAliases(aliases);
		if (IsResolvingOfDataNecessary(array))
		{
			WebControl partnerControl = base.PartnerControl;
			PeopleEditor val = (PeopleEditor)(object)((partnerControl is PeopleEditor) ? partnerControl : null);
			RemoveErrorBoardEntry(_unresolvedEntityKey);
			_resolvedEnitities = val.ResolveAccountsByArrKeys(array);
			if (!string.IsNullOrEmpty(((EntityEditor)val).ErrorMessage))
			{
				SetErrorBoard(_unresolvedEntityKey, ((EntityEditor)val).ErrorMessage);
			}
		}
		if (_resolvedEnitities != null && _resolvedEnitities.Count > 0)
		{
			array2 = new string[_resolvedEnitities.Count];
			for (int i = 0; i < _resolvedEnitities.Count; i++)
			{
				array2[i] = ((PickerEntity)_resolvedEnitities[i]).Key;
			}
		}
		return array2;
	}

	public string ConvertEntitiesToXmlData()
	{
		//IL_00cb: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d1: Expected O, but got Unknown
		StringWriter stringWriter = new StringWriter(CultureInfo.InvariantCulture);
		XmlTextWriter xmlTextWriter = new XmlTextWriter(stringWriter);
		WebControl partnerControl = base.PartnerControl;
		PeopleEditor val = (PeopleEditor)(object)((partnerControl is PeopleEditor) ? partnerControl : null);
		if (val != null)
		{
			xmlTextWriter.WriteStartElement("Entities");
			xmlTextWriter.WriteAttributeString("Append", "False");
			xmlTextWriter.WriteAttributeString("Error", ((EntityEditor)val).ErrorMessage);
			xmlTextWriter.WriteAttributeString("DoEncodeErrorMessage", ((EntityEditor)val).DoEncodeErrorMessage.ToString(CultureInfo.InvariantCulture));
			xmlTextWriter.WriteAttributeString("Separator", ((EntityEditor)val).EntitySeparator.ToString(CultureInfo.InvariantCulture));
			xmlTextWriter.WriteAttributeString("MaxHeight", ((EntityEditor)val).MaximumHeight.ToString(CultureInfo.InvariantCulture));
			if (_resolvedEnitities != null)
			{
				foreach (PickerEntity resolvedEnitity in _resolvedEnitities)
				{
					PickerEntity val2 = resolvedEnitity;
					xmlTextWriter.WriteRaw(val2.ToXmlData());
				}
			}
			xmlTextWriter.WriteEndElement();
			xmlTextWriter.Close();
		}
		return stringWriter.ToString();
	}

	private static string StrEatUpNbsp(string strIn)
	{
		if (!string.IsNullOrEmpty(strIn))
		{
			string text = strIn.Replace("&nbsp;", "");
			text = text.Replace("&#160;", "");
			text = text.Replace("&nbsp,", "");
			text = text.Replace("&#160,", "");
			text = text.Replace("&nbsp", "");
			return text.Replace("&#160", "");
		}
		return strIn;
	}

	private static string GetAttribute(string key, string input)
	{
		int num = input.IndexOf(key + "=");
		if (num == -1)
		{
			return string.Empty;
		}
		string text = input.Substring(num + key.Length + 1, 1);
		int num2 = -1;
		if (text != "'" && text != "\"")
		{
			text = " ";
			num += key.Length + 1;
			num2 = input.IndexOfAny(new char[2] { ' ', '/' }, num);
		}
		else
		{
			num += key.Length + 2;
			num2 = input.IndexOf(text, num);
		}
		return input.Substring(num, num2 - num);
	}

	private bool IsResolvingOfDataNecessary(string[] bindingArray)
	{
		//IL_003f: Unknown result type (might be due to invalid IL or missing references)
		int num = ((bindingArray != null) ? bindingArray.Length : 0);
		int num2 = ((_resolvedEnitities != null) ? _resolvedEnitities.Count : 0);
		if (num2 == 0 && num == 0)
		{
			return true;
		}
		if (num2 != num)
		{
			return true;
		}
		for (int i = 0; i < bindingArray.Length; i++)
		{
			if (!string.Equals(((PickerEntity)_resolvedEnitities[i]).Key, bindingArray[i], StringComparison.OrdinalIgnoreCase))
			{
				return true;
			}
		}
		return false;
	}

	public override void ShowCannotBeBlankError(bool showError, string errorMessage)
	{
		//IL_001b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0009: Unknown result type (might be due to invalid IL or missing references)
		if (showError)
		{
			((PeopleEditor)base.PartnerControl).SetCannotBeBlankErrorMessage(errorMessage);
		}
		else
		{
			((PeopleEditor)base.PartnerControl).SetCannotBeBlankErrorMessage((string)null);
		}
	}
}
