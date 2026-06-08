using System;
using System.Collections;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Security.Permissions;
using System.Text;
using System.Web;
using System.Web.UI;
using Microsoft.Office.Server.Diagnostics;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Taxonomy.Internal;
using Microsoft.SharePoint.Utilities;
using Microsoft.SharePoint.WebControls;

namespace Microsoft.SharePoint.Taxonomy;

[AspNetHostingPermission(SecurityAction.InheritanceDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public sealed class TaxonomyFieldControl : BaseFieldControl
{
	private string emptyValueDescriptionForTargetTemplate;

	private TaxonomyWebTaggingControl webTaggingUI;

	public override object Value
	{
		get
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			//IL_0007: Invalid comparison between Unknown and I4
			if ((int)((FormComponent)this).ControlMode == 1)
			{
				return null;
			}
			((Control)(object)this).EnsureChildControls();
			TaxonomyField taxonomyField = ((FieldMetadata)this).Field as TaxonomyField;
			((BaseFieldControl)this).Validate();
			if (taxonomyField != null && ((BaseFieldControl)this).IsValid)
			{
				if (((SPFieldLookup)taxonomyField).AllowMultipleValues)
				{
					TaxonomyFieldValueCollection taxonomyFieldValueCollection = new TaxonomyFieldValueCollection(((FieldMetadata)this).Field);
					taxonomyFieldValueCollection.PopulateFromLabelGuidPairs(webTaggingUI.Text);
					return taxonomyFieldValueCollection;
				}
				TaxonomyFieldValue taxonomyFieldValue = new TaxonomyFieldValue(((FieldMetadata)this).Field);
				taxonomyFieldValue.PopulateFromLabelGuidPair(webTaggingUI.Text);
				return taxonomyFieldValue;
			}
			return null;
		}
		set
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			//IL_0007: Invalid comparison between Unknown and I4
			if ((int)((FormComponent)this).ControlMode == 1)
			{
				return;
			}
			((Control)(object)this).EnsureChildControls();
			if (((FieldMetadata)this).Field is TaxonomyField taxonomyField)
			{
				if (((SPFieldLookup)taxonomyField).AllowMultipleValues)
				{
					if (!(value is TaxonomyFieldValueCollection taxonomyFieldValueCollection))
					{
						throw new ArgumentException(Resources.GetString("NotMultipleValueType"));
					}
					if (taxonomyField.IsKeyword && taxonomyFieldValueCollection.Count == 0 && ((FormComponent)this).Fields.ContainsField("Keywords") && ((FormComponent)this).Item["Keywords"] != null)
					{
						Hashtable emmKeywordsFromWssKeywords = TaxonomyItemEventReceiver.GetEmmKeywordsFromWssKeywords(((FormComponent)this).Item["Keywords"] as string, taxonomyField, ((TemplateBasedControl)this).Web.Site);
						StringBuilder stringBuilder = new StringBuilder();
						bool flag = true;
						foreach (object value3 in emmKeywordsFromWssKeywords.Values)
						{
							string value2 = value3 as string;
							if (!string.IsNullOrEmpty(value2))
							{
								if (flag)
								{
									flag = false;
								}
								else
								{
									stringBuilder.Append(';');
								}
								stringBuilder.Append(value2);
							}
						}
						webTaggingUI.Text = stringBuilder.ToString();
					}
					else
					{
						webTaggingUI.Text = GetMultipleValueText(taxonomyFieldValueCollection);
					}
				}
				else
				{
					if (!(value is TaxonomyFieldValue taxonomyFieldValue))
					{
						throw new ArgumentException(Resources.GetString("NotSingleValueType"));
					}
					webTaggingUI.Text = taxonomyFieldValue.ToString();
				}
				return;
			}
			throw new MissingMemberException(Resources.GetString("TaxonomyFieldNull"));
		}
	}

	public string EmptyValueDescriptionForTargetTemplate
	{
		get
		{
			return emptyValueDescriptionForTargetTemplate;
		}
		set
		{
			emptyValueDescriptionForTargetTemplate = value;
		}
	}

	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	public override void Validate()
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Invalid comparison between Unknown and I4
		if ((int)((FormComponent)this).ControlMode == 1)
		{
			return;
		}
		((BaseFieldControl)this).Validate();
		if (((FieldMetadata)this).Field == null)
		{
			return;
		}
		if (((FieldMetadata)this).Field.Required && ((FieldMetadata)this).Field is TaxonomyField && string.IsNullOrEmpty(webTaggingUI.Text))
		{
			((BaseFieldControl)this).IsValid = false;
			((BaseFieldControl)this).ErrorMessage = SPResource.GetString("MissingRequiredField", new object[0]);
			return;
		}
		((BaseFieldControl)this).IsValid = webTaggingUI.Validate(out var reason);
		if (!((BaseFieldControl)this).IsValid)
		{
			((BaseFieldControl)this).ErrorMessage = reason;
		}
	}

	public override void UpdateFieldValueInItem()
	{
		//IL_003c: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d2: Unknown result type (might be due to invalid IL or missing references)
		//IL_0225: Unknown result type (might be due to invalid IL or missing references)
		//IL_01b2: Unknown result type (might be due to invalid IL or missing references)
		//IL_011e: Unknown result type (might be due to invalid IL or missing references)
		((BaseFieldControl)this).UpdateFieldValueInItem();
		if (!((Control)(object)this).Visible)
		{
			return;
		}
		if (((FieldMetadata)this).Field is TaxonomyField taxonomyField)
		{
			EventHandler eventHandler = null;
			string x = string.Empty;
			if (((Control)(object)this).Parent is FormField)
			{
				eventHandler = ((FormField)((Control)(object)this).Parent).ValueChangedHandler;
				if (((FormComponent)this).Item["ID"] != null)
				{
					x = ((FormComponent)this).Item["ID"].ToString();
				}
			}
			if (((SPFieldLookup)taxonomyField).AllowMultipleValues)
			{
				if (((FormComponent)this).Item[((FieldMetadata)this).Field.InternalName] is TaxonomyFieldValueCollection taxCollection)
				{
					string internalName = ((FormComponent)this).Item.Fields[taxonomyField.TextField].InternalName;
					string multipleValueText = GetMultipleValueText(taxCollection);
					((FormComponent)this).Item[internalName] = multipleValueText;
					eventHandler?.Invoke(new Triplet(((FormComponent)this).ControlMode, internalName, new Pair(x, multipleValueText)), EventArgs.Empty);
				}
				if (taxonomyField.IsKeyword)
				{
					((FormComponent)this).Item[((SPField)taxonomyField).InternalName] = ";#";
					eventHandler?.Invoke(new Triplet(((FormComponent)this).ControlMode, ((SPField)taxonomyField).InternalName, new Pair(x, ";#")), EventArgs.Empty);
				}
			}
			else if (((FormComponent)this).Item[((FieldMetadata)this).Field.InternalName] is TaxonomyFieldValue taxonomyFieldValue)
			{
				string internalName2 = ((FormComponent)this).Item.Fields[taxonomyField.TextField].InternalName;
				if (string.IsNullOrEmpty(taxonomyFieldValue.TermGuid))
				{
					((FormComponent)this).Item[internalName2] = string.Empty;
					eventHandler?.Invoke(new Triplet(((FormComponent)this).ControlMode, internalName2, new Pair(x, string.Empty)), EventArgs.Empty);
				}
				else
				{
					((FormComponent)this).Item[((FormComponent)this).Item.Fields[taxonomyField.TextField].InternalName] = taxonomyFieldValue.Label + TaxonomyField.TaxonomyGuidLabelDelimiter + taxonomyFieldValue.TermGuid;
					eventHandler?.Invoke(new Triplet(((FormComponent)this).ControlMode, internalName2, new Pair(x, taxonomyFieldValue.Label + TaxonomyField.TaxonomyGuidLabelDelimiter + taxonomyFieldValue.TermGuid)), EventArgs.Empty);
				}
			}
			return;
		}
		throw new MissingMemberException(Resources.GetString("TaxonomyFieldNull"));
	}

	public static string GetMultipleValueText(TaxonomyFieldValueCollection taxCollection)
	{
		CommonUtilities.ConfirmNotNull(taxCollection, "taxCollection");
		StringBuilder stringBuilder = new StringBuilder();
		bool flag = true;
		foreach (TaxonomyFieldValue item in taxCollection)
		{
			if (flag)
			{
				flag = false;
			}
			else
			{
				stringBuilder.Append(';');
			}
			stringBuilder.Append(item.Label);
			stringBuilder.Append('|');
			stringBuilder.Append(item.TermGuid);
		}
		return stringBuilder.ToString();
	}

	public static TaxonomyFieldValueCollection GetTaxonomyCollection(string text)
	{
		TaxonomyFieldValueCollection taxonomyFieldValueCollection = new TaxonomyFieldValueCollection(string.Empty);
		taxonomyFieldValueCollection.PopulateFromLabelGuidPairs(text);
		return taxonomyFieldValueCollection;
	}

	public static TaxonomyFieldValue GetTaxonomyValue(string text)
	{
		TaxonomyFieldValue taxonomyFieldValue = null;
		if (!string.IsNullOrEmpty(text))
		{
			taxonomyFieldValue = new TaxonomyFieldValue(null, throwException: false);
			taxonomyFieldValue.PopulateFromLabelGuidPair(text);
		}
		return taxonomyFieldValue;
	}

	[AspNetHostingPermission(SecurityAction.InheritanceDemand, Level = AspNetHostingPermissionLevel.Minimal)]
	[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	protected override void RenderFieldForDisplay(HtmlTextWriter output)
	{
		CommonUtilities.ConfirmNotNull(output, "output");
		if (((FieldMetadata)this).Field is TaxonomyField taxonomyField && !string.IsNullOrEmpty(taxonomyField.TargetTemplate))
		{
			output.Write("<div>");
			bool flag = true;
			string text = null;
			if (!taxonomyField.IsKeyword)
			{
				try
				{
					object obj = ((FormComponent)this).ListItem[taxonomyField.TextField];
					if (obj != null)
					{
						string text2 = obj.ToString();
						if (text2.Length != 0)
						{
							string[] array = text2.Split(TaxonomyField.TaxonomyMultipleTermDelimiter);
							Dictionary<Guid, string> dictionary = new Dictionary<Guid, string>();
							string[] array2 = array;
							foreach (string text3 in array2)
							{
								string[] array3 = text3.Split(TaxonomyField.TaxonomyGuidLabelDelimiter);
								dictionary[new Guid(array3[1])] = array3[0];
							}
							TaxonomySession taxonomySession = new TaxonomySession(((TemplateBasedControl)this).Web.Site);
							if (taxonomySession != null)
							{
								TermStore termStore = taxonomySession.TermStores[taxonomyField.SspId];
								if (termStore != null)
								{
									Dictionary<Guid, List<Guid>> dictionary2 = new Dictionary<Guid, List<Guid>>();
									List<Guid> list = new List<Guid>();
									foreach (Guid key in dictionary.Keys)
									{
										list.Add(key);
									}
									dictionary2[taxonomyField.TermSetId] = list;
									List<TermCollection> terms = termStore.GetTerms(dictionary2);
									foreach (Term item in terms[0])
									{
										if (item != null)
										{
											dictionary[item.Id] = item.Name;
										}
									}
								}
							}
							StringBuilder stringBuilder = new StringBuilder();
							bool flag2 = true;
							foreach (KeyValuePair<Guid, string> item2 in dictionary)
							{
								if (!flag2)
								{
									stringBuilder.Append(TaxonomyField.TaxonomyMultipleTermDelimiter);
								}
								else
								{
									flag2 = false;
								}
								stringBuilder.Append(item2.Value);
								stringBuilder.Append(TaxonomyField.TaxonomyGuidLabelDelimiter);
								stringBuilder.Append(item2.Key);
							}
							text = stringBuilder.ToString();
						}
					}
				}
				catch (Exception ex)
				{
					ULS.SendTraceTag(1717777266u, ULSCat.msoulscat_OSRV_Taxonomy, ULSTraceLevel.Unexpected, "Error while trying to render taxonomy field on page.  Error was: {0}", ex.ToString());
				}
			}
			if (((SPFieldLookup)taxonomyField).AllowMultipleValues)
			{
				TaxonomyFieldValueCollection taxonomyFieldValueCollection = null;
				taxonomyFieldValueCollection = ((text == null) ? (((BaseFieldControl)this).ItemFieldValue as TaxonomyFieldValueCollection) : GetTaxonomyCollection(text));
				if (taxonomyFieldValueCollection != null)
				{
					foreach (TaxonomyFieldValue item3 in taxonomyFieldValueCollection)
					{
						OutputTargetUrlTemplateValue(taxonomyField.TargetTemplate, item3, flag, output);
						flag = false;
					}
				}
			}
			else
			{
				TaxonomyFieldValue taxonomyFieldValue = null;
				taxonomyFieldValue = ((text == null) ? (((BaseFieldControl)this).ItemFieldValue as TaxonomyFieldValue) : GetTaxonomyValue(text));
				if (taxonomyFieldValue != null)
				{
					OutputTargetUrlTemplateValue(taxonomyField.TargetTemplate, taxonomyFieldValue, flag, output);
					flag = false;
				}
			}
			if (flag && !string.IsNullOrEmpty(EmptyValueDescriptionForTargetTemplate))
			{
				output.Write("<span>");
				output.Write(SPHttpUtility.HtmlEncode(EmptyValueDescriptionForTargetTemplate));
				output.Write("</span>");
			}
			output.Write("</div>");
		}
		else
		{
			((BaseFieldControl)this).RenderFieldForDisplay(output);
		}
	}

	private void OutputTargetUrlTemplateValue(string webRelativeUrl, TaxonomyFieldValue taxValue, bool first, HtmlTextWriter output)
	{
		if (!first)
		{
			output.Write("<br />");
		}
		Uri uri = new Uri(((TemplateBasedControl)this).Web.Url + "/" + webRelativeUrl);
		output.Write("<a href=\"" + uri.AbsoluteUri);
		if (webRelativeUrl.Contains("?"))
		{
			output.Write("&");
		}
		else
		{
			output.Write("?");
		}
		SPHttpUtility.UrlKeyValueEncode("FieldName", ((FieldMetadata)this).Field.InternalName, (TextWriter)output);
		output.Write("&");
		SPHttpUtility.UrlKeyValueEncode("FieldValue", taxValue.TermGuid, (TextWriter)output);
		output.Write("&");
		SPHttpUtility.UrlKeyValueEncode("ListId", ((FormComponent)this).ListId.ToString(), (TextWriter)output);
		output.Write("\">" + SPHttpUtility.HtmlEncode(taxValue.Label) + "</a>");
	}

	protected override void OnLoad(EventArgs e)
	{
		((BaseFieldControl)this).OnLoad(e);
		if (((FieldMetadata)this).Field is TaxonomyField taxonomyField && !string.IsNullOrEmpty(taxonomyField.TargetTemplate))
		{
			CssRegistration.Register(SPUtility.GetServerRelativeUrlFromPrefixedUrl("~sitecollection" + CommonUtilities.LayoutsVersionUrl + CultureInfo.CurrentUICulture.LCID.ToString(CultureInfo.InvariantCulture) + "/styles/layouts.css"));
		}
	}

	protected override void CreateChildControls()
	{
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_000d: Invalid comparison between Unknown and I4
		((BaseFieldControl)this).CreateChildControls();
		if ((int)((FormComponent)this).ControlMode != 1 && ((FieldMetadata)this).Field is TaxonomyField taxField)
		{
			webTaggingUI = new TaxonomyWebTaggingControl();
			webTaggingUI.ScopeToField(taxField);
			((Control)(object)this).Controls.Add(webTaggingUI);
		}
	}
}
