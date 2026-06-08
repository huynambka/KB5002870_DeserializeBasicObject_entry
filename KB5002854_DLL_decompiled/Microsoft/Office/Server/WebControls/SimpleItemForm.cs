using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Web;
using System.Web.UI;
using System.Xml;
using Microsoft.Office.DocumentManagement.Internal;
using Microsoft.Office.DocumentManagement.MetadataNavigation;
using Microsoft.Office.Server.Diagnostics;
using Microsoft.SharePoint;
using Microsoft.SharePoint.Taxonomy;
using Microsoft.SharePoint.WebControls;

namespace Microsoft.Office.Server.WebControls;

public class SimpleItemForm : FormComponent
{
	private const string FieldsBeginTag = "<Fields>";

	private const string FieldsEndTag = "</Fields>";

	private const string FieldsEmptyXml = "<Fields></Fields>";

	private const string FieldAttributeNameActualFieldType = "ActualFieldType";

	private string fieldCollectionXml = "<Fields></Fields>";

	private SPFieldCollection simpleItemFieldCollection;

	private SPSimpleItem currentSimpleItem;

	private XmlDocument fieldCollectionSchema;

	internal SPFieldCollection SimpleItemFieldCollection
	{
		get
		{
			return simpleItemFieldCollection;
		}
		set
		{
			simpleItemFieldCollection = value;
		}
	}

	public string FieldCollectionXml
	{
		get
		{
			if (simpleItemFieldCollection == null)
			{
				return "<Fields></Fields>";
			}
			return simpleItemFieldCollection.SchemaXml;
		}
		set
		{
			if (string.IsNullOrEmpty(value))
			{
				fieldCollectionXml = "<Fields></Fields>";
			}
			else
			{
				fieldCollectionXml = value;
			}
		}
	}

	public SimpleItemForm()
	{
		((TemplateBasedControl)this).TemplateOverride = (TemplateOverride)1;
	}

	public SimpleItemForm(SPWeb web)
		: this()
	{
		//IL_000d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0017: Expected O, but got Unknown
		simpleItemFieldCollection = new SPFieldCollection(web, "<Fields></Fields>");
	}

	public SPFieldCollection CreateSimpleItemFieldsSchema(ICollection<SPField> collectionOfFields)
	{
		BuildFieldsCollection(collectionOfFields);
		((Control)(object)this).EnsureChildControls();
		return SimpleItemFieldCollection;
	}

	protected override void CreateChildControls()
	{
		((Control)(object)this).ID = "SimpleItemForm";
		((FormComponent)this).ItemContext = CreateSimpleItemContext();
		((FormComponent)this).ControlMode = (SPControlMode)2;
		KeyFiltersFormIterator keyFiltersFormIterator = new KeyFiltersFormIterator();
		if (((TemplateBasedControl)this).AlternateTemplate == null)
		{
			((TemplateBasedControl)keyFiltersFormIterator).TemplateName = "TwoRowFieldIterator";
		}
		else
		{
			((TemplateBasedControl)keyFiltersFormIterator).Template = ((TemplateBasedControl)this).AlternateTemplate;
		}
		((Control)(object)this).Controls.Add((Control)(object)keyFiltersFormIterator);
		int count = ((Control)(object)keyFiltersFormIterator).Controls.Count;
		ULS.SendTraceTag(943023459u, ULSCat.msoulscat_DLC_DM, ULSTraceLevel.Verbose, "KeyFilters form iterator Controls[{0}] FormContext field controls[{1}]", count.ToString(CultureInfo.InvariantCulture), ((FormComponent)this).ItemContext.FormContext.FieldControlCollection.Count.ToString(CultureInfo.InvariantCulture));
	}

	private SPContext CreateSimpleItemContext()
	{
		//IL_0019: Unknown result type (might be due to invalid IL or missing references)
		//IL_0023: Expected O, but got Unknown
		object[] array = new object[((SPBaseCollection)simpleItemFieldCollection).Count];
		currentSimpleItem = new SPSimpleItem(simpleItemFieldCollection, array);
		SPContext context = SPContext.GetContext(HttpContext.Current, (SPItem)(object)currentSimpleItem, MetadataNavigationContext.Current.Web);
		context.FormContext.FormMode = (SPControlMode)2;
		return context;
	}

	private void BuildFieldsCollection(ICollection<SPField> collectionOfFields)
	{
		//IL_0052: Unknown result type (might be due to invalid IL or missing references)
		//IL_0057: Invalid comparison between I4 and Unknown
		//IL_005b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0060: Invalid comparison between I4 and Unknown
		//IL_0171: Unknown result type (might be due to invalid IL or missing references)
		//IL_017b: Expected O, but got Unknown
		//IL_0086: Unknown result type (might be due to invalid IL or missing references)
		//IL_008b: Invalid comparison between I4 and Unknown
		//IL_00a1: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a6: Invalid comparison between I4 and Unknown
		//IL_00b5: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ba: Invalid comparison between I4 and Unknown
		//IL_00dc: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e1: Invalid comparison between I4 and Unknown
		fieldCollectionSchema = new XmlDocument();
		XmlElement xmlElement = fieldCollectionSchema.CreateElement("Fields");
		fieldCollectionSchema.AppendChild(xmlElement);
		foreach (SPField collectionOfField in collectionOfFields)
		{
			XmlElement xmlElementFromFieldSchema = GetXmlElementFromFieldSchema(collectionOfField);
			XmlNode newChild = xmlElementFromFieldSchema;
			ModifyFieldSchemaBase(xmlElementFromFieldSchema, collectionOfField);
			if (15 == (int)collectionOfField.Type || 6 == (int)collectionOfField.Type)
			{
				xmlElementFromFieldSchema.SetAttribute("Type", "Choice");
				xmlElementFromFieldSchema.SetAttribute("Format", "Dropdown");
			}
			else if (4 == (int)collectionOfField.Type)
			{
				xmlElementFromFieldSchema.SetAttribute("Format", "DateOnly");
			}
			else if (8 == (int)collectionOfField.Type)
			{
				newChild = CreateFieldSchemaBoolean(collectionOfField);
			}
			else if (25 == (int)collectionOfField.Type)
			{
				newChild = CreateFieldSchemaContentTypeId(collectionOfField);
			}
			else if (collectionOfField is TaxonomyField)
			{
				newChild = ModifyFieldSchemaTaxonomy(xmlElementFromFieldSchema, collectionOfField);
			}
			else if (20 == (int)collectionOfField.Type)
			{
				xmlElementFromFieldSchema.SetAttribute("Type", "User");
				xmlElementFromFieldSchema.SetAttribute("Description", "");
			}
			xmlElement.AppendChild(newChild);
		}
		fieldCollectionXml = fieldCollectionSchema.OuterXml;
		ULS.SendTraceTag(959869490u, ULSCat.msoulscat_DLC_DM, ULSTraceLevel.Verbose, "<!-- Constructing the SPFieldCollection for the Key Filters form with this modified schema XML -->{0}", fieldCollectionXml);
		simpleItemFieldCollection = new SPFieldCollection(SPContext.Current.Web, fieldCollectionXml);
	}

	private XmlElement GetXmlElementFromFieldSchema(SPField field)
	{
		XmlDocument xmlDocument = new XmlDocument();
		using (XmlTextReader xmlTextReader = new XmlTextReader(new StringReader(field.SchemaXml)))
		{
			xmlTextReader.DtdProcessing = DtdProcessing.Prohibit;
			xmlDocument.Load(xmlTextReader);
		}
		return fieldCollectionSchema.ImportNode(xmlDocument.DocumentElement, deep: true) as XmlElement;
	}

	private static void ModifyFieldSchemaBase(XmlElement fieldSchema, SPField field)
	{
		fieldSchema.SetAttribute("Required", "FALSE");
		fieldSchema.SetAttribute("Mult", "FALSE");
		fieldSchema.SetAttribute("ReadOnly", "FALSE");
		fieldSchema.SetAttribute("FillInChoice", "FALSE");
		fieldSchema.SetAttribute("DisplayName", field.Title);
	}

	private XmlElement CreateChoiceFieldXml(SPField field, ICollection<string> choices, string actualFieldType, string displayName)
	{
		XmlElement xmlElement = fieldCollectionSchema.CreateElement("Field");
		xmlElement.SetAttribute("Type", "Choice");
		xmlElement.SetAttribute("DisplayName", (displayName == null) ? field.Title : displayName);
		xmlElement.SetAttribute("Required", "FALSE");
		xmlElement.SetAttribute("Indexed", "FALSE");
		xmlElement.SetAttribute("Format", "Dropdown");
		xmlElement.SetAttribute("FillInChoice", "FALSE");
		xmlElement.SetAttribute("ID", field.Id.ToString());
		xmlElement.SetAttribute("Name", field.InternalName);
		xmlElement.SetAttribute("ActualFieldType", actualFieldType);
		XmlElement xmlElement2 = fieldCollectionSchema.CreateElement("CHOICES");
		foreach (string choice in choices)
		{
			XmlElement xmlElement3 = fieldCollectionSchema.CreateElement("CHOICE");
			xmlElement3.AppendChild(fieldCollectionSchema.CreateTextNode(choice));
			xmlElement2.AppendChild(xmlElement3);
		}
		xmlElement.AppendChild(xmlElement2);
		return xmlElement;
	}

	private XmlElement CreateChoiceFieldXml(SPField field, ICollection<string> choices, string actualFieldType)
	{
		return CreateChoiceFieldXml(field, choices, actualFieldType, null);
	}

	private XmlElement CreateFieldSchemaContentTypeId(SPField field)
	{
		//IL_0023: Unknown result type (might be due to invalid IL or missing references)
		//IL_0029: Expected O, but got Unknown
		SPList parentList = field.ParentList;
		List<string> list = new List<string>();
		foreach (SPContentType item in (SPBaseCollection)parentList.ContentTypes)
		{
			SPContentType val = item;
			list.Add(val.Name);
		}
		string title = parentList.Fields[SPBuiltInFieldId.ContentType].Title;
		return CreateChoiceFieldXml(field, list, ((object)(SPFieldType)25).ToString(), title);
	}

	private XmlNode ModifyFieldSchemaTaxonomy(XmlElement schema, SPField field)
	{
		TaxonomyField taxonomyField = field as TaxonomyField;
		schema.SetAttribute("Type", "TaxonomyFieldTypeMulti");
		schema.SetAttribute("Mult", "TRUE");
		XmlNodeList xmlNodeList = schema.SelectNodes("Customization/ArrayOfProperty/Property[Name='Open']/Value");
		foreach (XmlNode item in xmlNodeList)
		{
			item.InnerText = "false";
		}
		if (taxonomyField != null && taxonomyField.IsKeyword)
		{
			schema.SetAttribute("DisplayName", DocumentManagementResourceManager.GetString(DocumentManagementResourceManager.Ids.KeyFiltersKeywordsCatchAll_AllTags, CultureInfo.CurrentUICulture));
		}
		XmlDocumentFragment xmlDocumentFragment = fieldCollectionSchema.CreateDocumentFragment();
		xmlDocumentFragment.AppendChild(schema);
		xmlDocumentFragment.AppendChild(GetXmlElementFromFieldSchema(field.ParentList.Fields[taxonomyField.TextField]));
		return xmlDocumentFragment;
	}

	private XmlElement CreateFieldSchemaBoolean(SPField field)
	{
		return CreateChoiceFieldXml(field, new string[2]
		{
			SPResource.GetString(CultureInfo.CurrentUICulture, "YesNoFieldYes", (object[])null),
			SPResource.GetString(CultureInfo.CurrentUICulture, "YesNoFieldNo", (object[])null)
		}, ((object)(SPFieldType)8).ToString());
	}

	internal static bool IsFieldTypeRangeCapable(SPFieldType fieldTypeToCheck)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0002: Invalid comparison between I4 and Unknown
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Invalid comparison between I4 and Unknown
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_000c: Invalid comparison between I4 and Unknown
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0010: Invalid comparison between I4 and Unknown
		if (4 != (int)fieldTypeToCheck && 9 != (int)fieldTypeToCheck && 10 != (int)fieldTypeToCheck)
		{
			return 1 == (int)fieldTypeToCheck;
		}
		return true;
	}
}
