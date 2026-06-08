using System;
using System.Collections.Specialized;
using System.IO;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Xml;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Utilities;
using Microsoft.SharePoint.WebControls;

namespace Microsoft.SharePoint.ApplicationPages;

public class ManageFieldPage : WebAdminPageBase
{
	protected DropDownList GroupFilter;

	protected FieldListRenderer FieldList;

	private SPList m_list;

	private int VersionLastSeen
	{
		get
		{
			int? value = SPRequestParameterUtility.GetValue<int?>(((Page)(object)this).Request, "owshiddenversion", (SPRequestParameterSource)1);
			if (!value.HasValue)
			{
				value = SPRequestParameterUtility.GetValue<int?>(((Page)(object)this).Request, "owshiddenversion");
			}
			if (!value.HasValue)
			{
				return 0;
			}
			return value.Value;
		}
	}

	private SPList CurrentList
	{
		get
		{
			if (m_list == null)
			{
				string valueCheckType = SPRequestParameterUtility.GetValueCheckType<Guid>(((Page)(object)this).Request, "List");
				if (!string.IsNullOrEmpty(valueCheckType))
				{
					m_list = ((UnsecuredLayoutsPageBase)this).Web.Lists[new Guid(valueCheckType)];
				}
			}
			return m_list;
		}
	}

	protected override SPBasePermissions RightsRequired
	{
		get
		{
			if (CurrentList != null)
			{
				return (SPBasePermissions)2048;
			}
			return (SPBasePermissions)256;
		}
	}

	protected override void OnLoad(EventArgs e)
	{
		base.OnLoad(e);
		SPFeatureActivationManager.ProvisionFieldsAndContentTypes(((Control)(object)this).Context);
		if (SPRequestParameterUtility.HasParameter(((Control)(object)this).Context.Request, "Cmd"))
		{
			if (CurrentList == null)
			{
				ProcessWeb();
			}
			else
			{
				ProcessList();
			}
		}
		FieldList.Web = ((UnsecuredLayoutsPageBase)this).Web;
		FieldList.GroupFilter = GroupFilter;
	}

	protected void ProcessList()
	{
		//IL_030f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0316: Invalid comparison between Unknown and I4
		//IL_017a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0181: Invalid comparison between Unknown and I4
		//IL_0223: Unknown result type (might be due to invalid IL or missing references)
		//IL_023d: Unknown result type (might be due to invalid IL or missing references)
		//IL_024a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0258: Unknown result type (might be due to invalid IL or missing references)
		//IL_0253: Unknown result type (might be due to invalid IL or missing references)
		//IL_02fc: Unknown result type (might be due to invalid IL or missing references)
		SPList val = (SPList)(object)(((LayoutsPageBase)this).PageTarget = (ISecurableObject)(object)CurrentList);
		if (SPRequestParameterUtility.HasParameter(((Page)(object)this).Request, "Cmd") && val.Version != VersionLastSeen)
		{
			ContentTypePageUtil.RedirectOnSaveConflict();
		}
		string value = SPRequestParameterUtility.GetValue(((Page)(object)this).Request, "Cmd", new string[3] { "DeleteField", "UpdateField", "NewField" }, StringComparison.Ordinal);
		if (value == null)
		{
			return;
		}
		switch (value)
		{
		case "DeleteField":
		{
			string text = SPRequestParameterUtility.GetValue<string>(((Page)(object)this).Request, "Field");
			val.Fields.Delete(text);
			break;
		}
		case "UpdateField":
		case "NewField":
		{
			string value2 = SPRequestParameterUtility.GetValue<string>(((Page)(object)this).Request, "FieldXML", (SPRequestParameterSource)1);
			XmlDocument xmlDocument = new XmlDocument();
			using (XmlTextReader xmlTextReader = new XmlTextReader(new StringReader(value2)))
			{
				xmlTextReader.DtdProcessing = DtdProcessing.Prohibit;
				xmlDocument.Load(xmlTextReader);
			}
			XmlAttribute xmlAttribute = xmlDocument.DocumentElement.Attributes["Name"];
			string text = ((xmlAttribute == null) ? SPRequestParameterUtility.GetValue<string>(((Page)(object)this).Request, "FieldName", (SPRequestParameterSource)1) : xmlAttribute.Value);
			bool flag = false;
			xmlAttribute = xmlDocument.DocumentElement.Attributes["Indexed"];
			if (xmlAttribute != null)
			{
				flag = xmlAttribute.Value == "TRUE";
			}
			bool flag2 = (int)val.BaseTemplate != 102;
			if (value == "UpdateField")
			{
				SPField fieldByInternalName = val.Fields.GetFieldByInternalName(text);
				UpdateFieldWithPropertiesFromXml(fieldByInternalName, value2);
				break;
			}
			bool flag3 = SPRequestParameterUtility.GetValue<string>(((Page)(object)this).Request, "AddToAllContentTypes", (SPRequestParameterSource)1) == "ON";
			bool flag4 = false;
			xmlAttribute = xmlDocument.DocumentElement.Attributes["EnforceUniqueValues"];
			if (xmlAttribute != null && xmlAttribute.Value == "TRUE")
			{
				flag4 = true;
			}
			if (flag4 && val.ReadSecurity == 2)
			{
				throw new SPException(SPResource.GetString("EnforceUniqueValuesDisallowedOnListWithReadYourOwnSet", new object[0]));
			}
			if (flag)
			{
				BasicFieldEditPage.ThrowIfTooManyFieldsIndexed(CurrentList);
			}
			SPAddFieldOptions val2 = ((!flag2) ? ((SPAddFieldOptions)2) : ((!val.ContentTypesEnabled) ? ((SPAddFieldOptions)1) : ((!flag3) ? ((SPAddFieldOptions)2) : ((SPAddFieldOptions)4))));
			string value3 = SPRequestParameterUtility.GetValue<string>(((Page)(object)this).Request, "AddToDefaultView", (SPRequestParameterSource)1);
			string value4 = SPRequestParameterUtility.GetValue<string>(((Page)(object)this).Request, "RelativeToField", (SPRequestParameterSource)1);
			string value5 = SPRequestParameterUtility.GetValue<string>(((Page)(object)this).Request, "LTR", (SPRequestParameterSource)1);
			if (!string.IsNullOrEmpty(value4))
			{
				((UnsecuredLayoutsPageBase)this).Web.Request.SetVar(((UnsecuredLayoutsPageBase)this).Web.ServerRelativeUrl, "RelativeToField", value4);
			}
			if (!string.IsNullOrEmpty(value5))
			{
				((UnsecuredLayoutsPageBase)this).Web.Request.SetVar(((UnsecuredLayoutsPageBase)this).Web.ServerRelativeUrl, "LTR", value5);
			}
			string internalName = val.Fields.AddFieldAsXml(value2, value3 == "ON", val2);
			ProcessList_AddToView(val, internalName);
			break;
		}
		}
		string text2 = (((int)val.BaseTemplate != 102) ? (SPUtility.GetWebLayoutsFolder(((UnsecuredLayoutsPageBase)this).Web) + "listedit.aspx?List=" + val.ID.ToString("B")) : (SPUtility.GetWebLayoutsFolder(((UnsecuredLayoutsPageBase)this).Web) + "survedit.aspx?List=" + val.ID.ToString("B")));
		if (((UnsecuredLayoutsPageBase)this).IsDialogMode)
		{
			((LayoutsPageBase)this).SendResponseForPopUI();
		}
		SPUtility.Redirect(text2, (SPRedirectFlags)17, ((Control)(object)this).Context);
	}

	private void ProcessList_AddToView(SPList list, string internalName)
	{
		if (list == null || string.IsNullOrEmpty(internalName))
		{
			return;
		}
		Guid? guid = SPRequestParameterUtility.TryGetValue<Guid?>(((Page)(object)this).Request, "AddToView");
		if (guid.HasValue)
		{
			SPView view = list.GetView(guid.Value);
			if (view != null)
			{
				view.ViewFields.Add(internalName);
				view.Update();
			}
		}
	}

	protected void ProcessWeb()
	{
		//IL_006c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0129: Unknown result type (might be due to invalid IL or missing references)
		//IL_01cc: Unknown result type (might be due to invalid IL or missing references)
		//IL_01d2: Expected O, but got Unknown
		//IL_0237: Unknown result type (might be due to invalid IL or missing references)
		//IL_029e: Unknown result type (might be due to invalid IL or missing references)
		//IL_02bd: Unknown result type (might be due to invalid IL or missing references)
		//IL_02c4: Expected O, but got Unknown
		string value = SPRequestParameterUtility.GetValue(((Page)(object)this).Request, "Cmd", new string[3] { "DeleteField", "UpdateField", "NewField" }, StringComparison.Ordinal);
		SPLongOperation val = null;
		try
		{
			if (!SPRequestParameterUtility.HasParameter(((Page)(object)this).Request, "Cmd"))
			{
				return;
			}
			string text = "mngfield.aspx";
			if (!SPUtility.ValidateFormDigest())
			{
				throw new SPException(SPResource.GetString("PageSecurityValidationFailed", new object[0]));
			}
			switch (value)
			{
			case "DeleteField":
			{
				string text2 = SPRequestParameterUtility.GetValue<string>(((Page)(object)this).Request, "Field");
				Guid? value4 = SPRequestParameterUtility.GetValue<Guid?>(((Page)(object)this).Request, "FieldId");
				SPField fieldByInternalName = ((!value4.HasValue) ? ((UnsecuredLayoutsPageBase)this).Web.Fields.GetFieldByInternalName(text2) : ((UnsecuredLayoutsPageBase)this).Web.Fields.GetFieldById(value4.Value, true));
				if (fieldByInternalName.Version != VersionLastSeen)
				{
					throw new SPException(SPResource.GetString("UpdatedConcurrencyException", new object[0]));
				}
				((UnsecuredLayoutsPageBase)this).Web.Fields.Delete(fieldByInternalName.InternalName);
				break;
			}
			case "UpdateField":
			case "NewField":
			{
				string value2 = SPRequestParameterUtility.GetValue<string>(((Page)(object)this).Request, "FieldXML", (SPRequestParameterSource)1);
				XmlDocument xmlDocument = new XmlDocument();
				using (XmlTextReader xmlTextReader = new XmlTextReader(new StringReader(value2)))
				{
					xmlTextReader.DtdProcessing = DtdProcessing.Prohibit;
					xmlDocument.Load(xmlTextReader);
				}
				XmlAttribute xmlAttribute = xmlDocument.DocumentElement.Attributes["Name"];
				bool flag = SPRequestParameterUtility.GetValue<string>(((Page)(object)this).Request, "PushDown", (SPRequestParameterSource)1) == "1";
				if (flag)
				{
					val = new SPLongOperation((Page)(object)this);
					val.Begin();
				}
				string text2 = ((xmlAttribute == null) ? SPRequestParameterUtility.GetValue<string>(((Page)(object)this).Request, "FieldName", (SPRequestParameterSource)1) : xmlAttribute.Value);
				if (value == "UpdateField")
				{
					SPField fieldByInternalName = ((UnsecuredLayoutsPageBase)this).Web.Fields.GetFieldByInternalName(text2);
					if (fieldByInternalName.Version != VersionLastSeen)
					{
						throw new SPException(SPResource.GetString("UpdatedConcurrencyException", new object[0]));
					}
					fieldByInternalName.PushChangesToLists = flag;
					UpdateFieldWithPropertiesFromXml(fieldByInternalName, value2);
				}
				else
				{
					string text3 = ((UnsecuredLayoutsPageBase)this).Web.Fields.AddFieldAsXml(value2);
					string value3 = SPRequestParameterUtility.GetValue<string>(((Page)(object)this).Request, "CTypeId", (SPRequestParameterSource)1);
					if (value3 != null && value3.Length > 0)
					{
						SPContentTypeId val2 = default(SPContentTypeId);
						((SPContentTypeId)(ref val2))._002Ector(value3);
						SPContentType val3 = ((UnsecuredLayoutsPageBase)this).Web.ContentTypes[val2];
						SPField fieldByInternalName2 = ((UnsecuredLayoutsPageBase)this).Web.Fields.GetFieldByInternalName(text3);
						SPFieldLink val4 = new SPFieldLink(fieldByInternalName2);
						val3.FieldLinks.Add(val4);
						text = "ManageContentType.aspx?" + SPHttpUtility.UrlKeyValueEncode("ctype", value3);
						val3.Update(flag);
					}
				}
				if (val != null)
				{
					val.End(text, (SPRedirectFlags)21, ((Control)(object)this).Context, string.Empty);
				}
				break;
			}
			}
			if (val == null)
			{
				SPUtility.Redirect(text, (SPRedirectFlags)21, ((Control)(object)this).Context);
			}
		}
		finally
		{
			if (val != null)
			{
				val.Dispose();
			}
		}
	}

	private void UpdateFieldWithPropertiesFromXml(SPField fld, string strXml)
	{
		//IL_0018: Unknown result type (might be due to invalid IL or missing references)
		//IL_001e: Expected O, but got Unknown
		//IL_0058: Unknown result type (might be due to invalid IL or missing references)
		//IL_005e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0113: Unknown result type (might be due to invalid IL or missing references)
		//IL_01a3: Unknown result type (might be due to invalid IL or missing references)
		//IL_01a9: Invalid comparison between Unknown and I4
		//IL_01f4: Unknown result type (might be due to invalid IL or missing references)
		//IL_01fa: Invalid comparison between Unknown and I4
		//IL_0219: Unknown result type (might be due to invalid IL or missing references)
		//IL_021f: Invalid comparison between Unknown and I4
		//IL_01fd: Unknown result type (might be due to invalid IL or missing references)
		//IL_0203: Expected O, but got Unknown
		//IL_0204: Unknown result type (might be due to invalid IL or missing references)
		//IL_020b: Expected O, but got Unknown
		//IL_0225: Unknown result type (might be due to invalid IL or missing references)
		//IL_022c: Expected O, but got Unknown
		//IL_022d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0234: Expected O, but got Unknown
		//IL_0262: Unknown result type (might be due to invalid IL or missing references)
		//IL_034b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0351: Invalid comparison between Unknown and I4
		//IL_02b8: Unknown result type (might be due to invalid IL or missing references)
		//IL_02bf: Expected O, but got Unknown
		//IL_02c0: Unknown result type (might be due to invalid IL or missing references)
		//IL_02c7: Expected O, but got Unknown
		//IL_0296: Unknown result type (might be due to invalid IL or missing references)
		//IL_029c: Invalid comparison between Unknown and I4
		//IL_040b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0412: Invalid comparison between Unknown and I4
		//IL_0357: Unknown result type (might be due to invalid IL or missing references)
		//IL_035e: Expected O, but got Unknown
		//IL_035f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0366: Expected O, but got Unknown
		//IL_036a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0479: Unknown result type (might be due to invalid IL or missing references)
		//IL_047f: Invalid comparison between Unknown and I4
		//IL_0415: Unknown result type (might be due to invalid IL or missing references)
		//IL_041c: Expected O, but got Unknown
		//IL_041d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0424: Expected O, but got Unknown
		//IL_0385: Unknown result type (might be due to invalid IL or missing references)
		//IL_038b: Invalid comparison between Unknown and I4
		//IL_04c4: Unknown result type (might be due to invalid IL or missing references)
		//IL_04ca: Invalid comparison between Unknown and I4
		//IL_0507: Unknown result type (might be due to invalid IL or missing references)
		//IL_050e: Invalid comparison between Unknown and I4
		//IL_04cd: Unknown result type (might be due to invalid IL or missing references)
		//IL_04d4: Expected O, but got Unknown
		//IL_04d5: Unknown result type (might be due to invalid IL or missing references)
		//IL_04dc: Expected O, but got Unknown
		//IL_04e0: Unknown result type (might be due to invalid IL or missing references)
		//IL_04ee: Unknown result type (might be due to invalid IL or missing references)
		//IL_04fc: Unknown result type (might be due to invalid IL or missing references)
		//IL_048f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0495: Invalid comparison between Unknown and I4
		//IL_051b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0522: Expected O, but got Unknown
		//IL_0523: Unknown result type (might be due to invalid IL or missing references)
		//IL_052a: Expected O, but got Unknown
		//IL_052e: Unknown result type (might be due to invalid IL or missing references)
		//IL_054e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0555: Invalid comparison between Unknown and I4
		//IL_0511: Unknown result type (might be due to invalid IL or missing references)
		//IL_0518: Invalid comparison between Unknown and I4
		//IL_0498: Unknown result type (might be due to invalid IL or missing references)
		//IL_049f: Expected O, but got Unknown
		//IL_04a0: Unknown result type (might be due to invalid IL or missing references)
		//IL_04a7: Expected O, but got Unknown
		//IL_0568: Unknown result type (might be due to invalid IL or missing references)
		//IL_056f: Expected O, but got Unknown
		//IL_0570: Unknown result type (might be due to invalid IL or missing references)
		//IL_0577: Expected O, but got Unknown
		//IL_0586: Unknown result type (might be due to invalid IL or missing references)
		//IL_058d: Invalid comparison between Unknown and I4
		//IL_05bc: Unknown result type (might be due to invalid IL or missing references)
		//IL_05c3: Invalid comparison between Unknown and I4
		//IL_0590: Unknown result type (might be due to invalid IL or missing references)
		//IL_0597: Expected O, but got Unknown
		//IL_0598: Unknown result type (might be due to invalid IL or missing references)
		//IL_059f: Expected O, but got Unknown
		//IL_05a3: Unknown result type (might be due to invalid IL or missing references)
		//IL_05b1: Unknown result type (might be due to invalid IL or missing references)
		//IL_05c9: Unknown result type (might be due to invalid IL or missing references)
		//IL_05d0: Expected O, but got Unknown
		//IL_05d1: Unknown result type (might be due to invalid IL or missing references)
		//IL_05d8: Expected O, but got Unknown
		//IL_0610: Unknown result type (might be due to invalid IL or missing references)
		//IL_061c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0623: Invalid comparison between Unknown and I4
		//IL_0643: Unknown result type (might be due to invalid IL or missing references)
		//IL_064a: Invalid comparison between Unknown and I4
		//IL_0637: Unknown result type (might be due to invalid IL or missing references)
		//IL_066a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0670: Invalid comparison between Unknown and I4
		//IL_065e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0676: Unknown result type (might be due to invalid IL or missing references)
		string text = "<Fields>" + strXml + "</Fields>";
		SPFieldCollection val = new SPFieldCollection(((UnsecuredLayoutsPageBase)this).Web, text);
		SPField val2 = val[0];
		if (CurrentList == null && val2 is SPFieldCalculated)
		{
			SPFieldCalculated.CheckFormulaForTemplate(((UnsecuredLayoutsPageBase)this).Web, val2.Node.OwnerDocument, val2.Node as XmlElement);
		}
		if (fld.Type != val2.Type)
		{
			fld.SchemaXml = strXml;
			return;
		}
		fld.Title = val2.TitleAttribute;
		fld.Description = val2.GetFieldAttributeValueNotNull("Description");
		fld.CustomFormatter = val2.GetFieldAttributeValueNotNull("CustomFormatter");
		if (fld.Sealed)
		{
			fld.Update();
			return;
		}
		fld.Required = val2.Required;
		if (!fld.Indexed && val2.Indexed && CurrentList != null)
		{
			BasicFieldEditPage.ThrowIfTooManyFieldsIndexed(CurrentList);
		}
		fld.EnforceUniqueValues = val2.EnforceUniqueValues;
		if (CurrentList != null && CurrentList.ReadSecurity == 2 && val2.EnforceUniqueValues)
		{
			throw new SPException(SPResource.GetString("EnforceUniqueValuesDisallowedOnListWithReadYourOwnSet", new object[0]));
		}
		fld.Indexed = val2.Indexed;
		if (!string.IsNullOrEmpty(val2.DefaultValue))
		{
			fld.DefaultValue = val2.DefaultValue;
		}
		else if (!string.IsNullOrEmpty(val2.DefaultFormula))
		{
			fld.DefaultFormula = val2.DefaultFormula;
		}
		else
		{
			fld.ClearDefaultValueAndDefaultFormula();
		}
		if (fld.CanValidate)
		{
			fld.ValidationFormula = val2.ValidationFormula;
			fld.ValidationMessage = val2.ValidationMessage;
		}
		if (CurrentList == null)
		{
			fld.Group = val2.Group;
		}
		if (CurrentList != null && (int)CurrentList.BaseType == 4)
		{
			fld.JumpToField = val2.JumpToField;
		}
		if (val.Web.RegionalSettings.IsRightToLeft)
		{
			fld.Direction = val2.Direction;
		}
		if (val.Web.RegionalSettings.IsEastAsia)
		{
			fld.IMEMode = val2.IMEMode;
		}
		if ((int)fld.Type == 2)
		{
			SPFieldText val3 = (SPFieldText)fld;
			SPFieldText val4 = (SPFieldText)val2;
			val3.MaxLength = val4.MaxLength;
		}
		if ((int)fld.Type == 3)
		{
			SPFieldMultiLineText val5 = (SPFieldMultiLineText)fld;
			SPFieldMultiLineText val6 = (SPFieldMultiLineText)val2;
			val5.NumberOfLines = val6.NumberOfLines;
			val5.RichText = val6.RichText;
			val5.RestrictedMode = val6.RestrictedMode;
			val5.RichTextMode = val6.RichTextMode;
			val5.IsolateStyles = val6.IsolateStyles;
			val5.AppendOnly = val6.AppendOnly;
			if (CurrentList == null || (int)CurrentList.BaseType == 1)
			{
				val5.UnlimitedLengthInDocumentLibrary = val6.UnlimitedLengthInDocumentLibrary;
			}
		}
		if (fld is SPFieldMultiChoice)
		{
			SPFieldMultiChoice val7 = (SPFieldMultiChoice)fld;
			SPFieldMultiChoice val8 = (SPFieldMultiChoice)val2;
			val7.FillInChoice = val8.FillInChoice;
			val7.Choices.Clear();
			StringEnumerator enumerator = val8.Choices.GetEnumerator();
			try
			{
				while (enumerator.MoveNext())
				{
					string current = enumerator.Current;
					if (!string.IsNullOrEmpty(current) && !(current.Trim() == string.Empty))
					{
						val7.Choices.Add(current.Trim());
					}
				}
			}
			finally
			{
				if (enumerator is IDisposable disposable)
				{
					disposable.Dispose();
				}
			}
		}
		if ((int)fld.Type == 6)
		{
			SPFieldChoice val9 = (SPFieldChoice)fld;
			SPFieldChoice val10 = (SPFieldChoice)val2;
			val9.EditFormat = val10.EditFormat;
			if (CurrentList != null && (int)CurrentList.BaseType == 4)
			{
				val9.FillinChoiceJumpTo = val10.FillinChoiceJumpTo;
				val9.ChoicesJumpTo.Clear();
				StringEnumerator enumerator2 = val10.ChoicesJumpTo.GetEnumerator();
				try
				{
					while (enumerator2.MoveNext())
					{
						string current2 = enumerator2.Current;
						string value = ((!string.IsNullOrEmpty(current2)) ? current2.Trim() : string.Empty);
						val9.ChoicesJumpTo.Add(value);
					}
				}
				finally
				{
					if (enumerator2 is IDisposable disposable2)
					{
						disposable2.Dispose();
					}
				}
			}
		}
		if ((int)fld.Type == 16)
		{
			SPFieldRatingScale val11 = (SPFieldRatingScale)fld;
			SPFieldRatingScale val12 = (SPFieldRatingScale)val2;
			val11.GridStartNumber = val12.GridStartNumber;
			val11.GridEndNumber = val12.GridEndNumber;
			val11.GridTextRangeLow = val12.GridTextRangeLow;
			val11.GridTextRangeAverage = val12.GridTextRangeAverage;
			val11.GridTextRangeHigh = val12.GridTextRangeHigh;
			val11.GridNAOptionText = val12.GridNAOptionText;
		}
		if ((int)fld.Type == 8 && CurrentList != null && (int)CurrentList.BaseType == 4)
		{
			SPFieldBoolean val13 = (SPFieldBoolean)fld;
			SPFieldBoolean val14 = (SPFieldBoolean)val2;
			val13.JumpToYesField = val14.JumpToYesField;
			val13.JumpToNoField = val14.JumpToNoField;
		}
		if ((int)fld.Type == 4)
		{
			SPFieldDateTime val15 = (SPFieldDateTime)fld;
			SPFieldDateTime val16 = (SPFieldDateTime)val2;
			val15.CalendarType = val16.CalendarType;
			val15.DisplayFormat = val16.DisplayFormat;
			val15.FriendlyDisplayFormat = val16.FriendlyDisplayFormat;
		}
		if ((int)fld.Type == 9 || (int)fld.Type == 10)
		{
			SPFieldNumber val17 = (SPFieldNumber)fld;
			SPFieldNumber val18 = (SPFieldNumber)val2;
			val17.DisplayFormat = val18.DisplayFormat;
			val17.SetMinimumAndMaximum(val18.MinimumValue, val18.MaximumValue);
			if ((int)fld.Type == 9)
			{
				val17.ShowAsPercentage = val18.ShowAsPercentage;
			}
			else
			{
				SPFieldCurrency val19 = (SPFieldCurrency)fld;
				SPFieldCurrency val20 = (SPFieldCurrency)val2;
				val19.CurrencyLocaleId = val20.CurrencyLocaleId;
			}
		}
		if ((int)fld.Type == 11)
		{
			SPFieldUrl val21 = (SPFieldUrl)fld;
			SPFieldUrl val22 = (SPFieldUrl)val2;
			val21.DisplayFormat = val22.DisplayFormat;
			val21.DisplayFormat = val22.DisplayFormat;
		}
		if ((int)fld.Type == 17)
		{
			SPFieldCalculated val23 = (SPFieldCalculated)fld;
			SPFieldCalculated val24 = (SPFieldCalculated)val2;
			if (CurrentList != null)
			{
				val23.Formula = val24.Formula;
			}
			else
			{
				((SPField)val23).ReplaceFieldChild((SPField)(object)val24, "Formula");
				((SPField)val23).ReplaceFieldChild((SPField)(object)val24, "FieldRefs");
			}
			val23.OutputType = val24.OutputType;
			if ((int)val23.OutputType == 10)
			{
				val23.CurrencyLocaleId = val24.CurrencyLocaleId;
				val23.DisplayFormat = val24.DisplayFormat;
			}
			if ((int)val23.OutputType == 9)
			{
				val23.ShowAsPercentage = val24.ShowAsPercentage;
				val23.DisplayFormat = val24.DisplayFormat;
			}
			if ((int)val23.OutputType == 4)
			{
				val23.DateFormat = val24.DateFormat;
			}
		}
		fld.Update();
	}
}
