using System;
using System.Collections;
using System.Collections.Specialized;
using System.Globalization;
using System.IO;
using System.Reflection;
using System.Security.Permissions;
using System.Text;
using System.Xml;
using Microsoft.SharePoint.Client;
using Microsoft.SharePoint.Internal;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint;

[ClientCallableType(Name = "FieldLinkCollection", ServerTypeId = "{6d87e76a-b8a8-4634-8170-082b1d454bfd}", CollectionCreateEntityMethodClientName = "Create", CollectionIndexerMethodClientName = "GetById", CollectionChildItemType = typeof(SPFieldLink), SampleUrl = "{apiroot}/web/lists({listid})/contenttypes({contenttypeid})/fieldlinks")]
[Parent(typeof(SPContentType))]
[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
[SubsetCallableType]
public class SPFieldLinkCollection : SPBaseCollection
{
	private ArrayList m_rg;

	private Hashtable m_htName;

	private Hashtable m_htDispName;

	private HybridDictionary m_dictId;

	private bool m_bDirty;

	private SPResourcePath m_strScope;

	private bool m_bLoading;

	private SPChangeMonitor m_cm;

	private SPContentType m_ct;

	private string m_strXml = string.Empty;

	private static readonly Guid s_startDateFieldNameKillswitch = new Guid("7dadada0-6cd3-4139-b47c-a18780ccaf5a");

	[Container]
	internal SPContentType Parent
	{
		get
		{
			return m_ct;
		}
		set
		{
			m_ct = value;
		}
	}

	internal bool PushingDown
	{
		get
		{
			if (m_ct != null)
			{
				return m_ct.PushingDown;
			}
			return false;
		}
	}

	internal bool HasOverrides
	{
		get
		{
			IEnumerator enumerator = GetEnumerator();
			try
			{
				while (enumerator.MoveNext())
				{
					SPFieldLink sPFieldLink = (SPFieldLink)enumerator.Current;
					if (sPFieldLink.HasOverrides)
					{
						return true;
					}
				}
			}
			finally
			{
				IDisposable disposable = enumerator as IDisposable;
				if (disposable != null)
				{
					disposable.Dispose();
				}
			}
			return false;
		}
	}

	public SPFieldLink this[int index]
	{
		get
		{
			EnsureLoaded();
			return m_rg[index] as SPFieldLink;
		}
	}

	public SPFieldLink this[string name]
	{
		get
		{
			EnsureLoaded();
			SPFieldLink sPFieldLink = m_htName[name] as SPFieldLink;
			if (sPFieldLink == null)
			{
				sPFieldLink = m_htDispName[name] as SPFieldLink;
			}
			return sPFieldLink;
		}
	}

	[Child(typeof(SPFieldLink))]
	public SPFieldLink this[Guid id]
	{
		[ClientCallableMethod(Name = "GetById", CacheReturnValue = true, OperationType = OperationType.Read)]
		get
		{
			EnsureLoaded();
			return m_dictId[id] as SPFieldLink;
		}
	}

	internal SPResourcePath Scope
	{
		get
		{
			return m_strScope;
		}
		set
		{
			m_strScope = value;
		}
	}

	internal override bool IsDirty => m_bDirty;

	public override int Count
	{
		[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
		get
		{
			EnsureLoaded();
			return m_rg.Count;
		}
	}

	internal event EventHandler<SPChangeEntry> Changed;

	private void OnChanged(SPChangeEntry ce)
	{
		EnsureLoaded();
		if (this.Changed != null && !m_bLoading)
		{
			this.Changed(this, ce);
		}
	}

	internal void AttachMonitor(SPChangeMonitor cm)
	{
		EnsureLoaded();
		if (m_cm != null)
		{
			DetachMonitor();
		}
		m_cm = cm;
		foreach (SPFieldLink item in m_rg)
		{
			item.AttachMonitor(m_cm);
		}
		m_cm.Attach(ref this.Changed);
	}

	internal void DetachMonitor()
	{
		EnsureLoaded();
		if (m_cm != null)
		{
			m_cm.Detach(ref this.Changed);
		}
		foreach (SPFieldLink item in m_rg)
		{
			item.DetachMonitor();
		}
		m_cm = null;
	}

	[Blank]
	internal SPFieldLinkCollection()
	{
		m_rg = new ArrayList();
		m_htName = new Hashtable(StringComparer.Create(CultureInfo.InvariantCulture, ignoreCase: false));
		m_htDispName = new Hashtable(StringComparer.Create(CultureInfo.InvariantCulture, ignoreCase: true));
		m_dictId = new HybridDictionary();
	}

	internal void SetLoading(bool bLoading)
	{
		m_bLoading = bLoading;
	}

	public void Add(SPFieldLink fieldLink)
	{
		EnsureLoaded();
		SPFieldLink fldFound = null;
		string scope = fieldLink.Scope;
		SPFieldLookup sPFieldLookup = fieldLink.GetField() as SPFieldLookup;
		if (scope != null && Scope != null && Scope.DecodedUrl.Length < scope.Length)
		{
			throw new SPException(SPResource.GetString("FieldNotAccessible", fieldLink.Name, fieldLink.Id.ToString("B")));
		}
		if (!m_ct.Upgrading && Exists(fieldLink.Name, out fldFound))
		{
			if ((sPFieldLookup != null && sPFieldLookup.IsDependentLookup) || fldFound.Id == fieldLink.Id)
			{
				return;
			}
			if (m_ct == null || !m_ct.PushingDown)
			{
				throw new SPException(SPResource.GetString("DuplicateFieldName", fieldLink.Name));
			}
		}
		if (!m_ct.Upgrading && Exists(fieldLink.Id, out fldFound))
		{
			if (sPFieldLookup != null && sPFieldLookup.IsDependentLookup)
			{
				return;
			}
			if (m_ct == null || !m_ct.PushingDown)
			{
				throw new SPException(SPResource.GetString("DuplicateFieldName", fieldLink.Id.ToString()));
			}
		}
		else
		{
			string text = null;
			if (Parent != null)
			{
				SPList list = Parent.List;
				if (list != null)
				{
					SPFieldCollection fields = list.Fields;
					if (fieldLink.ListId != Guid.Empty && fieldLink.ListId != list.ID)
					{
						throw new SPException(SPResource.GetString("FieldNotAccessible", fieldLink.Name, fieldLink.Id.ToString("B")));
					}
					try
					{
						_ = fields[fieldLink.Id];
					}
					catch (ArgumentException)
					{
						SPField sPField = null;
						try
						{
							sPField = Parent.Web.AvailableFields[fieldLink.Id];
						}
						catch (ArgumentException)
						{
							throw new SPException(SPResource.GetString("FieldNotAccessible", fieldLink.Name, fieldLink.Id.ToString("B")));
						}
						if (sPField.Type != SPFieldType.Attachments)
						{
							try
							{
								SPFieldCalculated sPFieldCalculated = sPField as SPFieldCalculated;
								string text2 = string.Empty;
								if (sPFieldCalculated != null)
								{
									XmlNode nodeFromXmlDom = sPFieldCalculated.GetNodeFromXmlDom("Formula");
									if (nodeFromXmlDom != null)
									{
										text2 = nodeFromXmlDom.InnerText;
										if (!string.IsNullOrEmpty(text2))
										{
											sPFieldCalculated.Formula = sPFieldCalculated.Formula;
										}
									}
								}
								bool? allowDeletion = sPField.AllowDeletion;
								if (m_ct != null && m_ct.PushingDown && fieldLink != null && fieldLink.AllowDeletion)
								{
									try
									{
										sPField.AllowDeletion = true;
									}
									catch
									{
									}
								}
								text = fields.AddFieldAsXmlInternal(sPField.SchemaXmlWithResourceTokens, addToDefaultView: false, SPAddFieldOptions.AddToNoContentType | SPAddFieldOptions.AddFieldInternalNameHint);
								if (sPField.AllowDeletion != allowDeletion)
								{
									sPField.AllowDeletion = allowDeletion;
								}
								if (sPFieldCalculated != null && !string.IsNullOrEmpty(text2))
								{
									sPFieldCalculated.Formula = text2;
								}
							}
							catch (SPException)
							{
								if (!(sPField is SPFieldCalculated) && string.IsNullOrEmpty(sPField.DefaultFormula))
								{
									throw;
								}
							}
							if (list.BaseType == SPBaseType.DocumentLibrary && sPField.Type == SPFieldType.Note && (sPField as SPFieldMultiLineText).RichText && list.Fields[sPField.Id] is SPFieldMultiLineText { RichText: not false } sPFieldMultiLineText)
							{
								sPFieldMultiLineText.RichText = false;
								sPFieldMultiLineText.Update();
							}
							SPContentType sPContentType = list.ContentTypes[Parent.Id];
							if (Parent != null && sPContentType.GetHashCode() != Parent.GetHashCode() && !sPContentType.FieldLinks.Exists(fieldLink.Id, out fldFound))
							{
								bool pushingDown = sPContentType.PushingDown;
								sPContentType.PushingDown = PushingDown;
								sPContentType.FieldLinks.Add(fieldLink);
								sPContentType.PushingDown = pushingDown;
							}
						}
					}
					if (Parent != null && Parent.Collection != null)
					{
						Parent.Collection.RefreshListVersion();
					}
				}
			}
			if (fieldLink.Field != null && !m_bLoading)
			{
				fieldLink.Field.OnAddingToContentType(m_ct);
			}
			if (!m_ct.Upgrading || (!Exists(fieldLink.Id, out fldFound) && !Exists(fieldLink.Name, out fldFound)))
			{
				m_rg.Add(fieldLink);
				m_htName[fieldLink.Name] = fieldLink;
				m_htDispName[fieldLink.DisplayName] = fieldLink;
				m_dictId[fieldLink.Id] = fieldLink;
				m_bDirty = true;
				if (text != null && text != fieldLink.Name)
				{
					Rename(fieldLink, text);
				}
			}
			SPChangeEntry ce = null;
			if (!m_bLoading)
			{
				ce = new SPChangeEntry(SPChangeAction.Add, null, fieldLink, MethodBase.GetCurrentMethod());
			}
			if (m_cm != null)
			{
				fieldLink.AttachMonitor(m_cm);
			}
			fieldLink.Parent = this;
			OnChanged(ce);
		}
		if (sPFieldLookup == null || sPFieldLookup.IsDependentLookup)
		{
			return;
		}
		string[] array = sPFieldLookup.GetDependentLookupInternalNames().ToArray();
		foreach (string strName in array)
		{
			SPField fieldByInternalName = sPFieldLookup.Fields.GetFieldByInternalName(strName, bThrowException: false);
			if (fieldByInternalName != null)
			{
				SPFieldLink fieldLink2 = new SPFieldLink(fieldByInternalName);
				Add(fieldLink2);
			}
		}
	}

	[ClientCallableMethod(ReturnObjectIdentity = true, AddReturnValueToCollection = true, ClientLibraryTargets = ClientLibraryTargets.NonRESTful, ClientMethodEndCodeSnippet = "ret.InitFromCreationInformation({0});")]
	internal SPFieldLink Add([ClientCallableConstraint(Type = ClientCallableConstraintType.NotNull)] SPFieldLinkCreationInformation parameters)
	{
		if (parameters == null)
		{
			throw new ArgumentNullException("parameters");
		}
		SPFieldLink sPFieldLink = new SPFieldLink(parameters.Field);
		Add(sPFieldLink);
		return sPFieldLink;
	}

	[ClientCallableExceptionConstraint(FixedId = "1", ErrorCode = -2146232832, Condition = "The field is not accessible or A duplicate field name was found\r\n                         or This functionality is unavailable for field collections not associated with a list\r\n                         or Can not add a field without a Display Name", ErrorType = typeof(SPException))]
	[ClientCallableMethod(Name = "Create", ReturnObjectIdentity = true, AddReturnValueToCollection = true, ClientLibraryTargets = ClientLibraryTargets.IntrinsicRESTful)]
	internal SPFieldLink Create_Client([ClientCallableConstraint(Type = ClientCallableConstraintType.NotNull)] SPFieldLinkEntityData parameters)
	{
		if (parameters == null || string.IsNullOrEmpty(parameters.FieldInternalName))
		{
			throw new ArgumentNullException("parameters");
		}
		SPField field = null;
		if (Parent != null && Parent.Fields != null)
		{
			field = Parent.Fields.GetFieldByInternalName(parameters.FieldInternalName, bThrowException: true);
		}
		SPFieldLink sPFieldLink = new SPFieldLink(field);
		if (sPFieldLink != null)
		{
			sPFieldLink.Hidden = parameters.Hidden;
			sPFieldLink.Required = parameters.Required;
			sPFieldLink.Parent = this;
			Add(sPFieldLink);
		}
		return sPFieldLink;
	}

	public void Delete(string name)
	{
		EnsureLoaded();
		SPFieldLink fldFound = null;
		if (Exists(name, out fldFound))
		{
			Delete(fldFound.Id);
		}
	}

	public void Delete(Guid id)
	{
		EnsureLoaded();
		SPFieldLink fldFound = null;
		if (!Exists(id, out fldFound))
		{
			return;
		}
		SPField sPField = fldFound.Field;
		if (sPField == null && fldFound.Parent != null && fldFound.Parent.Parent != null && fldFound.Parent.Parent.Fields != null)
		{
			sPField = fldFound.Parent.Parent.Fields.GetFieldById(id, bThrowException: false);
		}
		sPField?.OnDeletingFromContentType(m_ct);
		if (fldFound.GetField() is SPFieldLookup { IsDependentLookup: false } sPFieldLookup)
		{
			string[] array = sPFieldLookup.GetDependentLookupInternalNames().ToArray();
			foreach (string strName in array)
			{
				SPField fieldByInternalName = sPFieldLookup.Fields.GetFieldByInternalName(strName, bThrowException: false);
				if (fieldByInternalName != null)
				{
					SPFieldLink fldFound2 = null;
					if (Exists(fieldByInternalName.Id, out fldFound2))
					{
						Delete(fieldByInternalName.Id);
					}
				}
			}
		}
		m_rg.Remove(fldFound);
		m_htName.Remove(fldFound.Name);
		m_htDispName.Remove(fldFound.DisplayName);
		m_dictId.Remove(fldFound.Id);
		m_bDirty = true;
		SPChangeEntry ce = null;
		if (!m_bLoading)
		{
			ce = new SPChangeEntry(SPChangeAction.Delete, fldFound.Id, null, MethodBase.GetCurrentMethod());
		}
		OnChanged(ce);
		fldFound.DetachMonitor();
		fldFound.Parent = null;
	}

	[ClientCallableMethod]
	public void Reorder(string[] internalNames)
	{
		if (internalNames == null)
		{
			throw new ArgumentNullException("internalNames");
		}
		EnsureLoaded();
		int num = 0;
		SPFieldCollection fields = Parent.Fields;
		foreach (string text in internalNames)
		{
			SPFieldLink sPFieldLink = null;
			SPField sPField = fields.GetFieldByInternalName(text, bThrowException: false);
			if (sPField == null && Parent.List != null)
			{
				SPContentType sPContentType = Parent.List.ParentWeb.AvailableContentTypes[Parent.Id.Parent];
				if (sPContentType != null)
				{
					sPFieldLink = sPContentType.FieldLinks[text];
					if (sPFieldLink != null)
					{
						sPField = fields.GetFieldById(sPFieldLink.Id, bThrowException: false);
					}
				}
			}
			if (sPField == null && !SPKillSwitch.IsActivated(s_startDateFieldNameKillswitch, "11/21/2017", "SNAP ContentStore StartDateFieldName killswitch"))
			{
				SPContentType parent = Parent.Parent;
				if (parent != null)
				{
					sPField = parent.Fields.GetFieldByInternalName(text, bThrowException: false);
				}
			}
			if (sPField == null)
			{
				continue;
			}
			Guid id = sPField.Id;
			if ((m_rg[num] as SPFieldLink).Id == id)
			{
				num++;
				continue;
			}
			int j;
			for (j = num; j < m_rg.Count && !((m_rg[j] as SPFieldLink).Id == id); j++)
			{
			}
			if (j < m_rg.Count)
			{
				sPFieldLink = m_rg[j] as SPFieldLink;
				m_rg[j] = m_rg[num];
				m_rg[num] = sPFieldLink;
			}
			num++;
		}
		SPChangeEntry ce = null;
		if (!m_bLoading)
		{
			ce = new SPChangeEntry(SPChangeAction.Update, null, internalNames, MethodBase.GetCurrentMethod());
		}
		OnChanged(ce);
	}

	internal bool Exists(string name, out SPFieldLink fldFound)
	{
		EnsureLoaded();
		fldFound = m_htName[name] as SPFieldLink;
		if (fldFound == null)
		{
			fldFound = m_htDispName[name] as SPFieldLink;
		}
		return fldFound != null;
	}

	internal bool Exists(Guid id, out SPFieldLink fldFound)
	{
		EnsureLoaded();
		fldFound = m_dictId[id] as SPFieldLink;
		return fldFound != null;
	}

	[LoadXml]
	internal void Load(XmlReader xrdr)
	{
		m_bLoading = true;
		if (m_rg != null)
		{
			m_rg.Clear();
		}
		else
		{
			m_rg = new ArrayList();
		}
		if (m_htName != null)
		{
			m_htName.Clear();
		}
		else
		{
			m_htName = new Hashtable(StringComparer.Create(CultureInfo.InvariantCulture, ignoreCase: false));
		}
		if (m_htDispName != null)
		{
			m_htDispName.Clear();
		}
		else
		{
			m_htDispName = new Hashtable(StringComparer.Create(CultureInfo.InvariantCulture, ignoreCase: true));
		}
		if (xrdr.IsEmptyElement)
		{
			m_bLoading = false;
			return;
		}
		xrdr.Read();
		while (xrdr.LocalName == "FieldRef" || xrdr.LocalName == "RemoveFieldRef")
		{
			if (xrdr.LocalName == "RemoveFieldRef")
			{
				xrdr.Read();
				continue;
			}
			xrdr.MoveToAttribute("Name");
			SPFieldLink sPFieldLink = new SPFieldLink(xrdr.Value);
			sPFieldLink.Load(xrdr);
			sPFieldLink.Parent = this;
			if (sPFieldLink.Name == null && sPFieldLink.Id != Guid.Empty && Parent != null && Parent.Web != null)
			{
				SPField sPField = Parent.Web.AvailableFields[sPFieldLink.Id];
				if (sPField != null)
				{
					sPFieldLink.SetName(sPField.Title);
				}
			}
			if (m_cm != null)
			{
				sPFieldLink.AttachMonitor(m_cm);
			}
			m_rg.Add(sPFieldLink);
			m_htName[sPFieldLink.Name] = sPFieldLink;
			m_htDispName[sPFieldLink.DisplayName] = sPFieldLink;
			m_dictId[sPFieldLink.Id] = sPFieldLink;
		}
		m_strXml = string.Empty;
		m_bLoading = false;
	}

	internal void Update(XmlReader xrdr)
	{
		if (xrdr.IsEmptyElement)
		{
			return;
		}
		bool bLoading = m_bLoading;
		m_bLoading = false;
		xrdr.Read();
		while (xrdr.LocalName == "FieldRef" || xrdr.LocalName == "RemoveFieldRef")
		{
			if (xrdr.LocalName == "RemoveFieldRef")
			{
				xrdr.Read();
				continue;
			}
			xrdr.MoveToAttribute("Name");
			SPFieldLink sPFieldLink = new SPFieldLink(xrdr.Value);
			sPFieldLink.Load(xrdr);
			if (sPFieldLink.Name == null && sPFieldLink.Id != Guid.Empty && Parent != null && Parent.Web != null)
			{
				SPField sPField = Parent.Web.AvailableFields[sPFieldLink.Id];
				if (sPField != null)
				{
					sPFieldLink.SetName(sPField.Title);
				}
			}
			SPFieldLink fldFound = null;
			if (!Exists(sPFieldLink.Name, out fldFound) && !Exists(sPFieldLink.Id, out fldFound))
			{
				Add(sPFieldLink);
			}
		}
		xrdr.ReadInnerXml();
		m_strXml = string.Empty;
		m_bLoading = bLoading;
	}

	internal void SetXml(string strXml)
	{
		m_strXml = strXml;
	}

	private void EnsureLoaded()
	{
		if (m_strXml.Length > 0)
		{
			XmlTextReader xmlTextReader = new XmlTextReader(new StringReader(m_strXml));
			xmlTextReader.DtdProcessing = DtdProcessing.Prohibit;
			xmlTextReader.MoveToContent();
			Load(xmlTextReader);
		}
	}

	[SaveXml]
	internal void Save(XmlTextWriter xwtr)
	{
		Save(xwtr, isForDb: false);
	}

	internal void Save(XmlTextWriter xwtr, bool isForDb)
	{
		EnsureLoaded();
		xwtr.WriteStartElement("FieldRefs");
		foreach (SPFieldLink item in m_rg)
		{
			item.Save(xwtr, isForDb);
		}
		xwtr.WriteEndElement();
	}

	internal override object ItemAtIndex(int iIndex)
	{
		EnsureLoaded();
		return m_rg[iIndex];
	}

	internal override void Undirty()
	{
		m_bDirty = false;
	}

	internal void Rename(SPFieldLink flnk, string strNewName)
	{
		EnsureLoaded();
		m_htName.Remove(flnk.Name);
		flnk.SetName(strNewName);
		m_htName[flnk.Name] = flnk;
	}

	internal void RenameDisplay(SPFieldLink flnk, string strNewName)
	{
		EnsureLoaded();
		m_htDispName.Remove(flnk.DisplayName);
		flnk.SetDisplayName(strNewName);
		m_htDispName[flnk.DisplayName] = flnk;
	}

	internal string SqlMapFieldsToContentType(SPContentType ct)
	{
		EnsureLoaded();
		SPContentTypeId id = ct.Id;
		StringBuilder stringBuilder = new StringBuilder();
		string text = ct.Web.ID.ToString("D");
		string text2 = ct.Web.Site.ID.ToString("D");
		string text3 = id.ToString();
		stringBuilder.AppendFormat("\nEXEC proc_UnmapFieldsFromContentType '{0}', '{1}', {2};", text2, text, text3);
		foreach (Guid key in m_dictId.Keys)
		{
			stringBuilder.AppendFormat("\nEXEC proc_MapFieldToContentType '{0}', '{1}', {2}, '{3}';", text2, text, text3, key.ToString("D"));
		}
		return stringBuilder.ToString();
	}
}
