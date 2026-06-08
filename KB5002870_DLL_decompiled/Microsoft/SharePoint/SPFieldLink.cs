using System;
using System.Globalization;
using System.Reflection;
using System.Security.Permissions;
using System.Xml;
using Microsoft.SharePoint.Client;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint;

[ClientCallableType(Name = "FieldLink", ServerTypeId = "e2d99203-868f-4211-ac76-f6bca0ff94ee", FactoryType = typeof(SPObjectFactory), ObjectUrlPathPropertyName = "Microsoft.SharePoint.SPObjectUrlPath.GetUrlPath", ObjectIdentityPropertyName = "CanonicalId", EntityKeyPropertyNames = "Id", DeleteMethodClientName = "DeleteObject", SampleUrl = "{apiroot}/web/lists({listid})/contenttypes({contenttypeid})/fieldlinks({fieldlinkid})")]
[Parent(typeof(SPFieldLinkCollection))]
[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
[SubsetCallableType]
public class SPFieldLink
{
	private bool m_bRequired;

	private bool m_bHidden;

	private bool m_bReadOnly;

	private string m_strDefault;

	private string m_strName = string.Empty;

	private string m_strDisp = string.Empty;

	private string m_strCust;

	private string m_strScope;

	private string m_strAggregation;

	private string m_strPITarget;

	private string m_strPIAttribute;

	private string m_strPrimaryPITarget;

	private string m_strPrimaryPIAttribute;

	private string m_strXPath;

	private string m_strFormat;

	private Guid m_id = Guid.Empty;

	private bool m_bLoading;

	private SPChangeMonitor m_cm;

	private SPFieldLinkCollection m_flnks;

	private SPField m_fld;

	private bool m_bEdited;

	private bool m_bRequiredExplicit;

	private bool m_bHiddenExplicit;

	private string m_strHiddenUnlocalized;

	private bool m_bNewFormExplicit;

	private bool m_bEditFormExplicit;

	private bool m_bDisplayFormExplicit;

	private bool m_bAggregationExplicit;

	private bool m_bReadOnlyExplicit;

	private bool m_bPITargetExplicit;

	private bool m_bPIAttributeExplicit;

	private bool m_bPrimaryPITargetExplicit;

	private bool m_bPrimaryPIAttributeExplicit;

	private bool m_bXPathExplicit;

	private bool m_bDispExplicit;

	private bool m_bShowInNewForm = true;

	private bool m_bShowInEditForm = true;

	private bool m_bShowInDisplayForm = true;

	private bool m_bFormatExplicit;

	private bool m_bShowInFileDlg = true;

	private bool m_bFileDlgExplicit;

	private bool m_bAllowDeletion;

	private bool m_bAllowDeletionExplicit;

	private Guid m_listId = Guid.Empty;

	private static readonly string[] s_rgattrOverride = new string[17]
	{
		"Required", "Hidden", "Customization", "ShowInNewForm", "ShowInEditForm", "ShowInFileDlg", "DisplayName", "ReadOnly", "PITarget", "PrimaryPITarget",
		"PIAttribute", "PrimaryPIAttribute", "Aggregation", "Node", "Format", "ShowInDisplayForm", "AllowDeletion"
	};

	[Container]
	internal SPFieldLinkCollection Parent
	{
		get
		{
			return m_flnks;
		}
		set
		{
			m_flnks = value;
		}
	}

	internal SPField Field => m_fld;

	[ClientCallable(ClientLibraryTargets = ClientLibraryTargets.RESTful)]
	internal string FieldInternalName
	{
		get
		{
			if (Field == null)
			{
				return null;
			}
			return Field.InternalName;
		}
	}

	internal Guid ListId => m_listId;

	internal bool ExplicitRequired => m_bRequiredExplicit;

	internal bool ExplicitHidden => m_bHiddenExplicit;

	internal bool PushingDown
	{
		get
		{
			if (m_flnks != null)
			{
				return m_flnks.PushingDown;
			}
			return false;
		}
	}

	[ClientCallableConstraint(Type = ClientCallableConstraintType.NotEmpty)]
	[ClientCallable]
	[Index]
	public Guid Id => m_id;

	internal string CanonicalId => SPObjectFactory.GetFieldLinkCanonicalId(this);

	[ClientCallable]
	public bool Required
	{
		get
		{
			return m_bRequired;
		}
		set
		{
			SPChangeEntry ce = null;
			if (!m_bLoading)
			{
				ce = new SPChangeEntry(SPChangeAction.Update, m_bRequired, value, MethodBase.GetCurrentMethod());
				m_bEdited = true;
			}
			m_bRequired = value;
			OnChanged(ce);
		}
	}

	[ClientCallable]
	public bool Hidden
	{
		get
		{
			return m_bHidden;
		}
		set
		{
			SPChangeEntry ce = null;
			if (!m_bLoading)
			{
				ce = new SPChangeEntry(SPChangeAction.Update, m_bHidden, value, MethodBase.GetCurrentMethod());
				m_bEdited = true;
			}
			m_bHidden = value;
			OnChanged(ce);
		}
	}

	internal string Default
	{
		get
		{
			return m_strDefault;
		}
		set
		{
			m_strDefault = value;
		}
	}

	[ClientCallableConstraint(Type = ClientCallableConstraintType.NotNull)]
	[ClientCallable]
	public string Name => m_strName;

	[ClientCallableProperty(ExcludeFromDefaultRetrieve = true)]
	public string DisplayName
	{
		get
		{
			string text = m_strDisp;
			if (string.IsNullOrEmpty(text))
			{
				text = m_strName;
			}
			if (!string.IsNullOrEmpty(text) && SPLocalizationCollection.HasLocalizations(text))
			{
				text = SPUtility.GetLocalizedString(text, null, (uint)CultureInfo.CurrentUICulture.LCID);
			}
			return text;
		}
		set
		{
			string strDisp = m_strDisp;
			SPChangeEntry ce = null;
			if (m_flnks != null)
			{
				m_flnks.RenameDisplay(this, value);
			}
			else
			{
				SetDisplayName(value);
			}
			if (!m_bLoading)
			{
				ce = new SPChangeEntry(SPChangeAction.Update, strDisp, m_strDisp, MethodBase.GetCurrentMethod());
				m_bEdited = true;
			}
			m_bDispExplicit = true;
			OnChanged(ce);
		}
	}

	internal string DisplayNameInternal => m_strDisp;

	[ClientCallableProperty(ExcludeFromDefaultRetrieve = true)]
	public bool ReadOnly
	{
		get
		{
			return m_bReadOnly;
		}
		set
		{
			SPChangeEntry ce = null;
			if (!m_bLoading)
			{
				ce = new SPChangeEntry(SPChangeAction.Update, m_bReadOnly, value, MethodBase.GetCurrentMethod());
				m_bEdited = true;
			}
			m_bReadOnly = value;
			OnChanged(ce);
		}
	}

	[ClientCallableProperty(ExcludeFromDefaultRetrieve = true)]
	public bool ShowInDisplayForm
	{
		get
		{
			return m_bShowInDisplayForm;
		}
		set
		{
			SPChangeEntry ce = null;
			if (!m_bLoading)
			{
				ce = new SPChangeEntry(SPChangeAction.Update, m_bShowInDisplayForm, value, MethodBase.GetCurrentMethod());
				m_bEdited = true;
			}
			m_bShowInDisplayForm = value;
			m_bDisplayFormExplicit = true;
			OnChanged(ce);
		}
	}

	public string PIAttribute
	{
		get
		{
			return m_strPIAttribute;
		}
		set
		{
			string pIAttribute = PIAttribute;
			m_strPIAttribute = value;
			SPChangeEntry ce = null;
			if (!m_bLoading)
			{
				ce = new SPChangeEntry(SPChangeAction.Update, pIAttribute, m_strPIAttribute, MethodBase.GetCurrentMethod());
				m_bEdited = true;
			}
			OnChanged(ce);
		}
	}

	public string PrimaryPIAttribute
	{
		get
		{
			return m_strPrimaryPIAttribute;
		}
		set
		{
			string primaryPIAttribute = PrimaryPIAttribute;
			m_strPrimaryPIAttribute = value;
			SPChangeEntry ce = null;
			if (!m_bLoading)
			{
				ce = new SPChangeEntry(SPChangeAction.Update, primaryPIAttribute, m_strPrimaryPIAttribute, MethodBase.GetCurrentMethod());
				m_bEdited = true;
			}
			OnChanged(ce);
		}
	}

	public string PITarget
	{
		get
		{
			return m_strPITarget;
		}
		set
		{
			string pITarget = PITarget;
			m_strPITarget = value;
			SPChangeEntry ce = null;
			if (!m_bLoading)
			{
				ce = new SPChangeEntry(SPChangeAction.Update, pITarget, m_strPITarget, MethodBase.GetCurrentMethod());
				m_bEdited = true;
			}
			OnChanged(ce);
		}
	}

	public string PrimaryPITarget
	{
		get
		{
			return m_strPrimaryPITarget;
		}
		set
		{
			string primaryPITarget = PrimaryPITarget;
			m_strPrimaryPITarget = value;
			SPChangeEntry ce = null;
			if (!m_bLoading)
			{
				ce = new SPChangeEntry(SPChangeAction.Update, primaryPITarget, m_strPrimaryPITarget, MethodBase.GetCurrentMethod());
				m_bEdited = true;
			}
			OnChanged(ce);
		}
	}

	public string AggregationFunction
	{
		get
		{
			return m_strAggregation;
		}
		set
		{
			string aggregationFunction = AggregationFunction;
			m_strAggregation = value;
			SPChangeEntry ce = null;
			if (!m_bLoading)
			{
				ce = new SPChangeEntry(SPChangeAction.Update, aggregationFunction, m_strAggregation, MethodBase.GetCurrentMethod());
				m_bEdited = true;
			}
			OnChanged(ce);
		}
	}

	public string XPath
	{
		get
		{
			return m_strXPath;
		}
		set
		{
			string xPath = XPath;
			m_strXPath = value;
			SPChangeEntry ce = null;
			if (!m_bLoading)
			{
				ce = new SPChangeEntry(SPChangeAction.Update, xPath, m_strXPath, MethodBase.GetCurrentMethod());
				m_bEdited = true;
			}
			OnChanged(ce);
		}
	}

	internal bool AllowDeletion
	{
		get
		{
			return m_bAllowDeletion;
		}
		set
		{
			m_bAllowDeletion = value;
			m_bAllowDeletionExplicit = true;
		}
	}

	public string SchemaXml
	{
		get
		{
			using SPChunkedStringBuffer sPChunkedStringBuffer = new SPChunkedStringBuffer();
			using (SPXmlTextWriter sPXmlTextWriter = new SPXmlTextWriter(sPChunkedStringBuffer))
			{
				GetSchemaXml(sPXmlTextWriter);
				sPXmlTextWriter.Flush();
			}
			return sPChunkedStringBuffer.ToString();
		}
	}

	internal bool HasDisplayNameOverride => m_bDispExplicit;

	public string Customization
	{
		get
		{
			return m_strCust;
		}
		set
		{
			SPChangeEntry ce = null;
			if (!m_bLoading)
			{
				ce = new SPChangeEntry(SPChangeAction.Update, m_strCust, value, MethodBase.GetCurrentMethod());
				m_bEdited = true;
			}
			m_strCust = value;
			OnChanged(ce);
		}
	}

	internal bool HasOverrides
	{
		get
		{
			if (!m_bRequiredExplicit && !m_bHiddenExplicit && m_strCust == null && !m_bNewFormExplicit && !m_bEditFormExplicit && !m_bDisplayFormExplicit && !m_bFileDlgExplicit && !m_bDispExplicit && !m_bAggregationExplicit && !m_bReadOnlyExplicit && !m_bPITargetExplicit && !m_bPrimaryPITargetExplicit && !m_bPIAttributeExplicit && !m_bPrimaryPIAttributeExplicit && !m_bXPathExplicit && !m_bFormatExplicit)
			{
				return m_bAllowDeletionExplicit;
			}
			return true;
		}
	}

	internal string Scope => m_strScope;

	internal event EventHandler<SPChangeEntry> Changed;

	private void OnChanged(SPChangeEntry ce)
	{
		if (this.Changed != null && !m_bLoading)
		{
			this.Changed(this, ce);
		}
	}

	internal void AttachMonitor(SPChangeMonitor cm)
	{
		if (m_cm != null)
		{
			DetachMonitor();
		}
		cm.Attach(ref this.Changed);
	}

	internal void DetachMonitor()
	{
		if (m_cm != null)
		{
			m_cm.Detach(ref this.Changed);
		}
		m_cm = null;
	}

	public SPFieldLink(SPField field)
	{
		m_strName = field.InternalName;
		m_id = field.Id;
		m_fld = field;
		if (m_id == Guid.Empty)
		{
			m_id = Guid.NewGuid();
		}
		m_strScope = field.Fields.Web.ServerRelativeUrl;
		if (field.Fields.List != null)
		{
			m_listId = field.Fields.List.ID;
		}
		m_bHidden = field.Hidden;
		m_bRequired = field.Required;
	}

	internal SPFieldLink(string name)
	{
		m_strName = name;
	}

	[Blank]
	internal SPFieldLink()
	{
	}

	internal void SetLoading(bool bLoading)
	{
		m_bLoading = bLoading;
	}

	internal SPField GetField()
	{
		if (m_fld != null)
		{
			return m_fld;
		}
		SPField sPField = null;
		if (Parent != null && Parent.Parent != null)
		{
			SPContentType parent = Parent.Parent;
			SPList list = parent.List;
			if (list != null)
			{
				if (ListId != Guid.Empty && ListId != list.ID)
				{
					return null;
				}
				SPFieldCollection fields = list.Fields;
				sPField = fields.GetFieldById(Id, bThrowException: false);
			}
			if (sPField == null)
			{
				sPField = parent.Web.AvailableFields.GetFieldById(Id, bThrowException: false);
			}
		}
		return sPField;
	}

	internal void GetSchemaXml(XmlTextWriter w)
	{
		Save(w);
	}

	internal void SetDisplayName(string str)
	{
		m_strDisp = str;
	}

	internal void SetName(string str)
	{
		m_strName = str;
	}

	private string GetOverrideValue(string strName)
	{
		string result = null;
		switch (strName)
		{
		case "Required":
			if (m_bRequiredExplicit)
			{
				result = (Required ? "TRUE" : "FALSE");
			}
			break;
		case "Hidden":
			if (m_bHiddenExplicit)
			{
				result = (Hidden ? "TRUE" : "FALSE");
			}
			break;
		case "Customization":
			if (m_strCust != null)
			{
				result = m_strCust;
			}
			break;
		case "ShowInNewForm":
			if (m_bNewFormExplicit)
			{
				result = (m_bShowInNewForm ? "TRUE" : "FALSE");
			}
			break;
		case "ShowInFileDlg":
			if (m_bFileDlgExplicit)
			{
				result = (m_bShowInFileDlg ? "TRUE" : "FALSE");
			}
			break;
		case "ShowInEditForm":
			if (m_bEditFormExplicit)
			{
				result = (m_bShowInEditForm ? "TRUE" : "FALSE");
			}
			break;
		case "ShowInDisplayForm":
			if (m_bDisplayFormExplicit)
			{
				result = (m_bShowInDisplayForm ? "TRUE" : "FALSE");
			}
			break;
		case "DisplayName":
			if (m_bDispExplicit)
			{
				result = DisplayNameInternal;
			}
			break;
		case "ReadOnly":
			if (m_bReadOnlyExplicit)
			{
				result = (ReadOnly ? "TRUE" : "FALSE");
			}
			break;
		case "PITarget":
			if (m_bPITargetExplicit)
			{
				result = m_strPITarget;
			}
			break;
		case "PrimaryPITarget":
			if (m_bPrimaryPITargetExplicit)
			{
				result = m_strPrimaryPITarget;
			}
			break;
		case "PIAttribute":
			if (m_bPIAttributeExplicit)
			{
				result = m_strPIAttribute;
			}
			break;
		case "PrimaryPIAttribute":
			if (m_bPrimaryPIAttributeExplicit)
			{
				result = m_strPrimaryPIAttribute;
			}
			break;
		case "Aggregation":
			if (m_bAggregationExplicit)
			{
				result = m_strAggregation;
			}
			break;
		case "Node":
			if (m_bXPathExplicit)
			{
				result = m_strXPath;
			}
			break;
		case "Format":
			if (m_bFormatExplicit)
			{
				result = m_strFormat;
			}
			break;
		case "AllowDeletion":
			if (m_bAllowDeletionExplicit)
			{
				result = (m_bAllowDeletion ? "TRUE" : "FALSE");
			}
			break;
		}
		return result;
	}

	internal void MergeField(XmlTextReader rdr, XmlTextWriter wtr)
	{
		wtr.WriteStartElement("Field");
		int attributeCount = rdr.AttributeCount;
		for (int i = 0; i < attributeCount; i++)
		{
			rdr.MoveToAttribute(i);
			string localName = rdr.LocalName;
			string value = rdr.Value;
			string overrideValue = GetOverrideValue(localName);
			wtr.WriteAttributeString(localName, (overrideValue != null) ? overrideValue : value);
		}
		rdr.MoveToElement();
		string[] array = s_rgattrOverride;
		foreach (string text in array)
		{
			if (rdr[text] == null)
			{
				string overrideValue2 = GetOverrideValue(text);
				if (overrideValue2 != null)
				{
					wtr.WriteAttributeString(text, overrideValue2);
				}
			}
		}
	}

	[LoadXml]
	internal void Load(XmlReader xrdr)
	{
		m_bLoading = true;
		xrdr.MoveToContent();
		if (m_strName.Length == 0)
		{
			m_strName = xrdr["Name"];
		}
		if (xrdr.MoveToAttribute("Required"))
		{
			m_bRequiredExplicit = true;
			Required = xrdr.Value == "TRUE" || xrdr.Value == "-1";
		}
		if (xrdr.MoveToAttribute("Hidden"))
		{
			m_bHiddenExplicit = true;
			if (xrdr.Value == "$Resources:core,True_Unless_Jpn" || xrdr.Value == "$Resources:core,True_Unless_Jpn;")
			{
				m_strHiddenUnlocalized = "$Resources:core,True_Unless_Jpn";
				Hidden = CultureInfo.CurrentUICulture.LCID != 1041;
			}
			else
			{
				Hidden = xrdr.Value == "TRUE" || xrdr.Value == "-1";
			}
		}
		if (xrdr.MoveToAttribute("Customization"))
		{
			Customization = xrdr.Value;
		}
		else
		{
			Customization = string.Empty;
		}
		if (xrdr.MoveToAttribute("ID"))
		{
			m_id = new Guid(xrdr.Value);
		}
		if (xrdr.MoveToAttribute("ShowInNewForm"))
		{
			m_bNewFormExplicit = true;
			m_bShowInNewForm = xrdr.Value == "TRUE";
		}
		if (xrdr.MoveToAttribute("ShowInFileDlg"))
		{
			m_bFileDlgExplicit = true;
			m_bShowInFileDlg = xrdr.Value == "TRUE";
		}
		if (xrdr.MoveToAttribute("ShowInEditForm"))
		{
			m_bEditFormExplicit = true;
			m_bShowInEditForm = xrdr.Value == "TRUE";
		}
		if (xrdr.MoveToAttribute("ShowInDisplayForm"))
		{
			m_bDisplayFormExplicit = true;
			m_bShowInDisplayForm = xrdr.Value == "TRUE";
		}
		if (xrdr.MoveToAttribute("DisplayName"))
		{
			m_bDispExplicit = true;
			m_strDisp = xrdr.Value;
		}
		if (xrdr.MoveToAttribute("Aggregation"))
		{
			m_bAggregationExplicit = true;
			m_strAggregation = xrdr.Value;
		}
		if (xrdr.MoveToAttribute("ReadOnly"))
		{
			m_bReadOnlyExplicit = true;
			ReadOnly = xrdr.Value == "TRUE" || xrdr.Value == "-1";
		}
		if (xrdr.MoveToAttribute("PITarget"))
		{
			m_bPITargetExplicit = true;
			m_strPITarget = xrdr.Value;
		}
		if (xrdr.MoveToAttribute("PrimaryPITarget"))
		{
			m_bPrimaryPITargetExplicit = true;
			m_strPrimaryPITarget = xrdr.Value;
		}
		if (xrdr.MoveToAttribute("PIAttribute"))
		{
			m_bPIAttributeExplicit = true;
			m_strPIAttribute = xrdr.Value;
		}
		if (xrdr.MoveToAttribute("PrimaryPIAttribute"))
		{
			m_bPrimaryPIAttributeExplicit = true;
			m_strPrimaryPIAttribute = xrdr.Value;
		}
		if (xrdr.MoveToAttribute("Node"))
		{
			m_bXPathExplicit = true;
			m_strXPath = xrdr.Value;
		}
		if (xrdr.MoveToAttribute("Format"))
		{
			m_bFormatExplicit = true;
			m_strFormat = xrdr.Value;
		}
		if (xrdr.MoveToAttribute("AllowDeletion"))
		{
			m_bAllowDeletionExplicit = true;
			m_bAllowDeletion = xrdr.Value == "TRUE";
		}
		xrdr.Read();
		if (xrdr.LocalName == "Default")
		{
			m_strDefault = xrdr.ReadInnerXml();
			xrdr.Read();
		}
		m_bLoading = false;
	}

	[SaveXml]
	internal void Save(XmlTextWriter xwtr)
	{
		Save(xwtr, isForDb: false);
	}

	internal void Save(XmlTextWriter xwtr, bool isForDb)
	{
		xwtr.WriteStartElement("FieldRef");
		xwtr.WriteAttributeString("ID", Id.ToString("B"));
		xwtr.WriteAttributeString("Name", Name);
		if (m_bDispExplicit)
		{
			xwtr.WriteAttributeString("DisplayName", isForDb ? DisplayNameInternal : DisplayName);
		}
		if (Required || m_bEdited || m_bRequiredExplicit)
		{
			xwtr.WriteAttributeString("Required", Required ? "TRUE" : "FALSE");
		}
		if (Hidden || m_bEdited || m_bHiddenExplicit)
		{
			if (!m_bEdited && !string.IsNullOrEmpty(m_strHiddenUnlocalized))
			{
				xwtr.WriteAttributeString("Hidden", m_strHiddenUnlocalized);
			}
			else
			{
				xwtr.WriteAttributeString("Hidden", Hidden ? "TRUE" : "FALSE");
			}
		}
		if (m_bAllowDeletionExplicit)
		{
			xwtr.WriteAttributeString("AllowDeletion", m_bAllowDeletion ? "TRUE" : "FALSE");
		}
		if (m_bNewFormExplicit)
		{
			xwtr.WriteAttributeString("ShowInNewForm", m_bShowInNewForm ? "TRUE" : "FALSE");
		}
		if (m_bEditFormExplicit)
		{
			xwtr.WriteAttributeString("ShowInEditForm", m_bShowInEditForm ? "TRUE" : "FALSE");
		}
		if (m_bDisplayFormExplicit)
		{
			xwtr.WriteAttributeString("ShowInDisplayForm", m_bShowInDisplayForm ? "TRUE" : "FALSE");
		}
		if (m_bFileDlgExplicit)
		{
			xwtr.WriteAttributeString("ShowInFileDlg", m_bShowInFileDlg ? "TRUE" : "FALSE");
		}
		if ((Customization != null && Customization.Length > 0) || m_bEdited)
		{
			xwtr.WriteAttributeString("Customization", (Customization != null) ? Customization : string.Empty);
		}
		if (ReadOnly || m_bEdited || m_bReadOnlyExplicit)
		{
			xwtr.WriteAttributeString("ReadOnly", ReadOnly ? "TRUE" : "FALSE");
		}
		if (PITarget != null || m_bEdited || m_bPITargetExplicit)
		{
			xwtr.WriteAttributeString("PITarget", PITarget);
		}
		if (PrimaryPITarget != null || m_bEdited || m_bPrimaryPITargetExplicit)
		{
			xwtr.WriteAttributeString("PrimaryPITarget", PrimaryPITarget);
		}
		if (PIAttribute != null || m_bEdited || m_bPIAttributeExplicit)
		{
			xwtr.WriteAttributeString("PIAttribute", PIAttribute);
		}
		if (PrimaryPIAttribute != null || m_bEdited || m_bPrimaryPIAttributeExplicit)
		{
			xwtr.WriteAttributeString("PrimaryPIAttribute", PrimaryPIAttribute);
		}
		if (AggregationFunction != null || m_bEdited || m_bAggregationExplicit)
		{
			xwtr.WriteAttributeString("Aggregation", AggregationFunction);
		}
		if (XPath != null || m_bEdited || m_bXPathExplicit)
		{
			xwtr.WriteAttributeString("Node", XPath);
		}
		if (!string.IsNullOrEmpty(m_strFormat) && (m_bEdited || m_bFormatExplicit))
		{
			xwtr.WriteAttributeString("Format", m_strFormat);
		}
		if (m_strDefault != null)
		{
			xwtr.WriteStartElement("Default");
			xwtr.WriteString(m_strDefault);
			xwtr.WriteEndElement();
		}
		xwtr.WriteEndElement();
	}

	[ClientCallableMethod(Name = "DeleteObject", RemoveThisObjectFromParentCollection = true)]
	internal void Delete()
	{
		Parent.Delete(Id);
	}
}
