using System;
using System.Collections;
using System.Globalization;
using System.IO;
using System.Security.Permissions;
using System.Text;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Xml;
using Microsoft.Office.Server.Diagnostics;
using Microsoft.SharePoint.Utilities;
using Microsoft.SharePoint.WebControls;

namespace Microsoft.SharePoint.Publishing.Internal.CodeBehind;

[PermissionSet(SecurityAction.Demand, Name = "FullTrust")]
public class TranslatableColumns : BasePublishingPage
{
	protected const string StrValidation = "CollectionValidation";

	protected const string TranslatablePropertyKey = "Translatable";

	internal const string TranslateFieldName = "TranslateFields";

	protected Label translateColumnMessage;

	protected Button btnSave;

	protected SPWeb contextWeb;

	protected SPFieldCollection fields;

	protected string sourceUrl;

	protected ArrayList orderedFields;

	private XmlNode fieldSchema;

	private bool setAsDirty;

	protected XmlNode FieldSchema
	{
		get
		{
			//IL_0031: Unknown result type (might be due to invalid IL or missing references)
			//IL_003b: Expected O, but got Unknown
			if (fieldSchema == null)
			{
				Guid siteID = SPContext.Current.Site.ID;
				SPSecurity.RunWithElevatedPrivileges((CodeToRunElevated)delegate
				{
					//IL_0006: Unknown result type (might be due to invalid IL or missing references)
					//IL_000c: Expected O, but got Unknown
					SPSite val = new SPSite(siteID);
					try
					{
						SPFolder translatablePropertyStorage = GetTranslatablePropertyStorage(val);
						XmlDocument xmlDocument = new XmlDocument();
						if (!translatablePropertyStorage.Properties.ContainsKey("TranslateFields"))
						{
							fieldSchema = xmlDocument.CreateElement("Fields");
						}
						else
						{
							string s = translatablePropertyStorage.Properties["TranslateFields"] as string;
							using (XmlTextReader xmlTextReader = new XmlTextReader(new StringReader(s)))
							{
								xmlTextReader.DtdProcessing = DtdProcessing.Prohibit;
								xmlDocument.Load(xmlTextReader);
							}
							fieldSchema = xmlDocument.DocumentElement;
						}
					}
					finally
					{
						((IDisposable)val)?.Dispose();
					}
				});
			}
			return fieldSchema;
		}
	}

	protected override bool RequireSiteAdministrator => true;

	protected override void OnLoad(EventArgs e)
	{
		base.OnLoad(e);
		contextWeb = SPControl.GetContextWeb(((Control)(object)this).Context);
		fields = contextWeb.Fields;
		sourceUrl = "settings.aspx";
		orderedFields = UnsecuredLayoutsPageBase.SortFields(fields, contextWeb.Locale);
		if (!((Page)(object)this).IsPostBack)
		{
			RenderValidationField();
		}
	}

	private void RenderValidationField()
	{
		SPPageContentManager.RegisterHiddenField(((Control)(object)this).Page, "CollectionValidation", GetFieldCollectValidationCookie());
	}

	protected static bool IsFieldTranslatable(SPField fld)
	{
		//IL_002a: Unknown result type (might be due to invalid IL or missing references)
		//IL_002f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0030: Unknown result type (might be due to invalid IL or missing references)
		//IL_0032: Invalid comparison between Unknown and I4
		//IL_0034: Unknown result type (might be due to invalid IL or missing references)
		//IL_0036: Invalid comparison between Unknown and I4
		//IL_0038: Unknown result type (might be due to invalid IL or missing references)
		//IL_003a: Invalid comparison between Unknown and I4
		//IL_003c: Unknown result type (might be due to invalid IL or missing references)
		//IL_003f: Invalid comparison between Unknown and I4
		//IL_0041: Unknown result type (might be due to invalid IL or missing references)
		//IL_0044: Invalid comparison between Unknown and I4
		//IL_0046: Unknown result type (might be due to invalid IL or missing references)
		//IL_0048: Invalid comparison between Unknown and I4
		//IL_004a: Unknown result type (might be due to invalid IL or missing references)
		//IL_004c: Invalid comparison between Unknown and I4
		//IL_004e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0051: Invalid comparison between Unknown and I4
		bool result = true;
		if (fld.Hidden || fld.ReadOnlyField || fld.Group.Equals("_Hidden", StringComparison.OrdinalIgnoreCase))
		{
			result = false;
		}
		else
		{
			SPFieldType type = fld.Type;
			if ((int)type == 1 || (int)type == 4 || (int)type == 8 || (int)type == 9 || (int)type == 10 || (int)type == 6 || (int)type == 7 || (int)type == 20)
			{
				result = false;
			}
		}
		return result;
	}

	public bool GetTranslatablePropertyValue(SPField fld)
	{
		CommonUtilities.ConfirmNotNull(fld, "fld");
		bool nonSchemaCustomProperty = GetNonSchemaCustomProperty(fld.Id.ToString());
		if (IsFieldTranslatable(fld))
		{
			return nonSchemaCustomProperty;
		}
		return false;
	}

	private bool GetNonSchemaCustomProperty(string fieldId)
	{
		XmlNode attributeNode = CommonUtilities.GetAttributeNode(FieldSchema, "Id", fieldId);
		if (attributeNode != null)
		{
			return true;
		}
		return false;
	}

	internal void SetNonSchemaCustomProperty()
	{
		//IL_0033: Unknown result type (might be due to invalid IL or missing references)
		//IL_003d: Expected O, but got Unknown
		string cachedSchema = FieldSchema.OuterXml;
		Guid siteID = SPContext.Current.Site.ID;
		SPSecurity.RunWithElevatedPrivileges((CodeToRunElevated)delegate
		{
			//IL_0006: Unknown result type (might be due to invalid IL or missing references)
			//IL_000c: Expected O, but got Unknown
			SPSite val = new SPSite(siteID);
			try
			{
				SPFolder translatablePropertyStorage = GetTranslatablePropertyStorage(val);
				if (!translatablePropertyStorage.Properties.ContainsKey("TranslateFields"))
				{
					translatablePropertyStorage.Properties.Add("TranslateFields", cachedSchema);
				}
				else
				{
					translatablePropertyStorage.Properties["TranslateFields"] = cachedSchema;
				}
				translatablePropertyStorage.Update();
			}
			finally
			{
				((IDisposable)val)?.Dispose();
			}
		});
	}

	private string GetFieldCollectValidationCookie()
	{
		//IL_001a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0020: Expected O, but got Unknown
		StringBuilder stringBuilder = new StringBuilder();
		foreach (SPField item in (SPBaseCollection)fields)
		{
			SPField val = item;
			stringBuilder.Append(val.Id.ToString("N", CultureInfo.InvariantCulture));
		}
		return ((SPBaseCollection)fields).Count.ToString(CultureInfo.InvariantCulture) + "-" + stringBuilder.ToString().GetHashCode().ToString(CultureInfo.InvariantCulture);
	}

	internal static SPFolder GetTranslatablePropertyStorage(SPSite site)
	{
		SPFolder val = null;
		using VariationSettings variationSettings = VariationSettingsFactory.CreateVariationSettings(site);
		return variationSettings.GlobalRelationshipList.RootFolder;
	}

	private void SetTranslFieldValue(SPField fld, bool isTranslatable)
	{
		XmlNode xmlNode = FieldSchema;
		XmlNode attributeNode = CommonUtilities.GetAttributeNode(xmlNode, "Id", fld.Id.ToString());
		XmlAttribute xmlAttribute = null;
		if (attributeNode == null && isTranslatable)
		{
			attributeNode = xmlNode.OwnerDocument.CreateElement("Field");
			xmlAttribute = xmlNode.OwnerDocument.CreateAttribute("Id");
			attributeNode.Attributes.Append(xmlAttribute);
			xmlAttribute.Value = fld.Id.ToString();
			attributeNode.InnerText = fld.Title;
			xmlNode.AppendChild(attributeNode);
			setAsDirty = true;
		}
		else if (attributeNode != null && !isTranslatable)
		{
			xmlNode.RemoveChild(attributeNode);
			setAsDirty = true;
		}
	}

	protected void BtnSaveClick(object sender, EventArgs e)
	{
		//IL_00db: Expected O, but got Unknown
		//IL_0011: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a5: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ab: Expected O, but got Unknown
		if (!SPUtility.ValidateFormDigest())
		{
			throw new SPException(Resources.GetString("ErrorSecurityValidationFailed"));
		}
		string b = ((Control)(object)this).Page.Request.Form["CollectionValidation"];
		if (string.Equals(GetFieldCollectValidationCookie(), b))
		{
			string text = ((Control)(object)this).Page.Request.Form["TranslateColumns"];
			if (!string.IsNullOrEmpty(text))
			{
				string[] array = text.Split(',');
				for (int i = 0; i < array.Length; i = checked(i + 1))
				{
					bool flag = array[i] == "1";
					SPField val = (SPField)orderedFields[i];
					bool nonSchemaCustomProperty = GetNonSchemaCustomProperty(val.Id.ToString());
					if (flag != nonSchemaCustomProperty)
					{
						try
						{
							SetTranslFieldValue(val, flag);
						}
						catch (SPException ex)
						{
							SPException ex2 = ex;
							ULS.SendTraceTag(942831924u, ULSCat.msoulscat_CMS_Publishing, ULSTraceLevel.Unexpected, "TranslatableSettings: Could not Update Field Schema {0}: Exception {1}", val.Title, ((Exception)(object)ex2).Message);
						}
					}
				}
				if (setAsDirty)
				{
					SetNonSchemaCustomProperty();
					setAsDirty = false;
				}
			}
			SPUtility.Redirect(sourceUrl, (SPRedirectFlags)21, ((Control)(object)this).Context);
		}
		else
		{
			translateColumnMessage.Text = SPHttpUtility.HtmlEncodeAllowSimpleTextFormatting(Resources.GetString("ErrorSettingsPageConflict"));
			SPPageContentManager.RegisterStartupScript(((Control)(object)this).Page, ((Control)(object)this).Page.GetType(), "ErrorScript", "ShowError();");
			RenderValidationField();
		}
	}

	protected override void OnUnload(EventArgs e)
	{
		((Control)(object)this).OnUnload(e);
		if (setAsDirty)
		{
			SetNonSchemaCustomProperty();
			setAsDirty = false;
		}
	}
}
