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

namespace Microsoft.SharePoint
{
	// Token: 0x0200130E RID: 4878
	[SubsetCallableType]
	[Parent(typeof(SPContentType))]
	[ClientCallableType(Name = "FieldLinkCollection", ServerTypeId = "{6d87e76a-b8a8-4634-8170-082b1d454bfd}", CollectionCreateEntityMethodClientName = "Create", CollectionIndexerMethodClientName = "GetById", CollectionChildItemType = typeof(SPFieldLink), SampleUrl = "{apiroot}/web/lists({listid})/contenttypes({contenttypeid})/fieldlinks")]
	[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	public class SPFieldLinkCollection : SPBaseCollection
	{
		// Token: 0x17003A2A RID: 14890
		// (get) Token: 0x0600C254 RID: 49748 RVA: 0x004E9CFB File Offset: 0x004E7EFB
		// (set) Token: 0x0600C255 RID: 49749 RVA: 0x004E9D03 File Offset: 0x004E7F03
		[Container]
		internal SPContentType Parent
		{
			get
			{
				return this.m_ct;
			}
			set
			{
				this.m_ct = value;
			}
		}

		// Token: 0x14000028 RID: 40
		// (add) Token: 0x0600C256 RID: 49750 RVA: 0x004E9D0C File Offset: 0x004E7F0C
		// (remove) Token: 0x0600C257 RID: 49751 RVA: 0x004E9D44 File Offset: 0x004E7F44
		internal event EventHandler<SPChangeEntry> Changed;

		// Token: 0x0600C258 RID: 49752 RVA: 0x004E9D79 File Offset: 0x004E7F79
		private void OnChanged(SPChangeEntry ce)
		{
			this.EnsureLoaded();
			if (this.Changed == null || this.m_bLoading)
			{
				return;
			}
			this.Changed(this, ce);
		}

		// Token: 0x0600C259 RID: 49753 RVA: 0x004E9DA0 File Offset: 0x004E7FA0
		internal void AttachMonitor(SPChangeMonitor cm)
		{
			this.EnsureLoaded();
			if (this.m_cm != null)
			{
				this.DetachMonitor();
			}
			this.m_cm = cm;
			foreach (object obj in this.m_rg)
			{
				SPFieldLink spfieldLink = (SPFieldLink)obj;
				spfieldLink.AttachMonitor(this.m_cm);
			}
			this.m_cm.Attach(ref this.Changed);
		}

		// Token: 0x0600C25A RID: 49754 RVA: 0x004E9E2C File Offset: 0x004E802C
		internal void DetachMonitor()
		{
			this.EnsureLoaded();
			if (this.m_cm != null)
			{
				this.m_cm.Detach(ref this.Changed);
			}
			foreach (object obj in this.m_rg)
			{
				SPFieldLink spfieldLink = (SPFieldLink)obj;
				spfieldLink.DetachMonitor();
			}
			this.m_cm = null;
		}

		// Token: 0x17003A2B RID: 14891
		// (get) Token: 0x0600C25B RID: 49755 RVA: 0x004E9EAC File Offset: 0x004E80AC
		internal bool PushingDown
		{
			get
			{
				return this.m_ct != null && this.m_ct.PushingDown;
			}
		}

		// Token: 0x17003A2C RID: 14892
		// (get) Token: 0x0600C25C RID: 49756 RVA: 0x004E9EC4 File Offset: 0x004E80C4
		internal bool HasOverrides
		{
			get
			{
				foreach (object obj in this)
				{
					SPFieldLink spfieldLink = (SPFieldLink)obj;
					if (spfieldLink.HasOverrides)
					{
						return true;
					}
				}
				return false;
			}
		}

		// Token: 0x0600C25D RID: 49757 RVA: 0x004E9F20 File Offset: 0x004E8120
		[Blank]
		internal SPFieldLinkCollection()
		{
			this.m_rg = new ArrayList();
			this.m_htName = new Hashtable(StringComparer.Create(CultureInfo.InvariantCulture, false));
			this.m_htDispName = new Hashtable(StringComparer.Create(CultureInfo.InvariantCulture, true));
			this.m_dictId = new HybridDictionary();
		}

		// Token: 0x0600C25E RID: 49758 RVA: 0x004E9F80 File Offset: 0x004E8180
		internal void SetLoading(bool bLoading)
		{
			this.m_bLoading = bLoading;
		}

		// Token: 0x0600C25F RID: 49759 RVA: 0x004E9F8C File Offset: 0x004E818C
		public void Add(SPFieldLink fieldLink)
		{
			this.EnsureLoaded();
			SPFieldLink spfieldLink = null;
			string scope = fieldLink.Scope;
			SPFieldLookup spfieldLookup = fieldLink.GetField() as SPFieldLookup;
			if (scope != null && this.Scope != null && this.Scope.DecodedUrl.Length < scope.Length)
			{
				throw new SPException(SPResource.GetString("FieldNotAccessible", new object[]
				{
					fieldLink.Name,
					fieldLink.Id.ToString("B")
				}));
			}
			if (!this.m_ct.Upgrading && this.Exists(fieldLink.Name, out spfieldLink))
			{
				if (spfieldLookup != null && spfieldLookup.IsDependentLookup)
				{
					return;
				}
				if (spfieldLink.Id == fieldLink.Id)
				{
					return;
				}
				if (this.m_ct == null || !this.m_ct.PushingDown)
				{
					throw new SPException(SPResource.GetString("DuplicateFieldName", new object[] { fieldLink.Name }));
				}
			}
			if (!this.m_ct.Upgrading && this.Exists(fieldLink.Id, out spfieldLink))
			{
				if (spfieldLookup != null && spfieldLookup.IsDependentLookup)
				{
					return;
				}
				if (this.m_ct == null || !this.m_ct.PushingDown)
				{
					throw new SPException(SPResource.GetString("DuplicateFieldName", new object[] { fieldLink.Id.ToString() }));
				}
			}
			else
			{
				string text = null;
				if (this.Parent != null)
				{
					SPList list = this.Parent.List;
					if (list != null)
					{
						SPFieldCollection fields = list.Fields;
						if (fieldLink.ListId != Guid.Empty && fieldLink.ListId != list.ID)
						{
							throw new SPException(SPResource.GetString("FieldNotAccessible", new object[]
							{
								fieldLink.Name,
								fieldLink.Id.ToString("B")
							}));
						}
						try
						{
							SPField spfield = fields[fieldLink.Id];
						}
						catch (ArgumentException)
						{
							SPField spfield2 = null;
							try
							{
								spfield2 = this.Parent.Web.AvailableFields[fieldLink.Id];
							}
							catch (ArgumentException)
							{
								throw new SPException(SPResource.GetString("FieldNotAccessible", new object[]
								{
									fieldLink.Name,
									fieldLink.Id.ToString("B")
								}));
							}
							if (spfield2.Type != SPFieldType.Attachments)
							{
								try
								{
									SPFieldCalculated spfieldCalculated = spfield2 as SPFieldCalculated;
									string text2 = string.Empty;
									if (spfieldCalculated != null)
									{
										XmlNode nodeFromXmlDom = spfieldCalculated.GetNodeFromXmlDom("Formula");
										if (nodeFromXmlDom != null)
										{
											text2 = nodeFromXmlDom.InnerText;
											if (!string.IsNullOrEmpty(text2))
											{
												spfieldCalculated.Formula = spfieldCalculated.Formula;
											}
										}
									}
									bool? allowDeletion = spfield2.AllowDeletion;
									if (this.m_ct != null && this.m_ct.PushingDown && fieldLink != null && fieldLink.AllowDeletion)
									{
										try
										{
											spfield2.AllowDeletion = new bool?(true);
										}
										catch
										{
										}
									}
									text = fields.AddFieldAsXmlInternal(spfield2.SchemaXmlWithResourceTokens, false, SPAddFieldOptions.AddToNoContentType | SPAddFieldOptions.AddFieldInternalNameHint);
									if (spfield2.AllowDeletion != allowDeletion)
									{
										spfield2.AllowDeletion = allowDeletion;
									}
									if (spfieldCalculated != null && !string.IsNullOrEmpty(text2))
									{
										spfieldCalculated.Formula = text2;
									}
								}
								catch (SPException)
								{
									if (!(spfield2 is SPFieldCalculated) && string.IsNullOrEmpty(spfield2.DefaultFormula))
									{
										throw;
									}
								}
								if (list.BaseType == SPBaseType.DocumentLibrary && spfield2.Type == SPFieldType.Note && (spfield2 as SPFieldMultiLineText).RichText)
								{
									SPFieldMultiLineText spfieldMultiLineText = list.Fields[spfield2.Id] as SPFieldMultiLineText;
									if (spfieldMultiLineText != null && spfieldMultiLineText.RichText)
									{
										spfieldMultiLineText.RichText = false;
										spfieldMultiLineText.Update();
									}
								}
								SPContentType spcontentType = list.ContentTypes[this.Parent.Id];
								if (this.Parent != null && spcontentType.GetHashCode() != this.Parent.GetHashCode() && !spcontentType.FieldLinks.Exists(fieldLink.Id, out spfieldLink))
								{
									bool pushingDown = spcontentType.PushingDown;
									spcontentType.PushingDown = this.PushingDown;
									spcontentType.FieldLinks.Add(fieldLink);
									spcontentType.PushingDown = pushingDown;
								}
							}
						}
						if (this.Parent != null && this.Parent.Collection != null)
						{
							this.Parent.Collection.RefreshListVersion();
						}
					}
				}
				if (fieldLink.Field != null && !this.m_bLoading)
				{
					fieldLink.Field.OnAddingToContentType(this.m_ct);
				}
				if (!this.m_ct.Upgrading || (!this.Exists(fieldLink.Id, out spfieldLink) && !this.Exists(fieldLink.Name, out spfieldLink)))
				{
					this.m_rg.Add(fieldLink);
					this.m_htName[fieldLink.Name] = fieldLink;
					this.m_htDispName[fieldLink.DisplayName] = fieldLink;
					this.m_dictId[fieldLink.Id] = fieldLink;
					this.m_bDirty = true;
					if (text != null && text != fieldLink.Name)
					{
						this.Rename(fieldLink, text);
					}
				}
				SPChangeEntry spchangeEntry = null;
				if (!this.m_bLoading)
				{
					spchangeEntry = new SPChangeEntry(SPChangeAction.Add, null, fieldLink, MethodBase.GetCurrentMethod());
				}
				if (this.m_cm != null)
				{
					fieldLink.AttachMonitor(this.m_cm);
				}
				fieldLink.Parent = this;
				this.OnChanged(spchangeEntry);
			}
			if (spfieldLookup != null && !spfieldLookup.IsDependentLookup)
			{
				foreach (string text3 in spfieldLookup.GetDependentLookupInternalNames().ToArray())
				{
					SPField fieldByInternalName = spfieldLookup.Fields.GetFieldByInternalName(text3, false);
					if (fieldByInternalName != null)
					{
						SPFieldLink spfieldLink2 = new SPFieldLink(fieldByInternalName);
						this.Add(spfieldLink2);
					}
				}
			}
		}

		// Token: 0x0600C260 RID: 49760 RVA: 0x004EA5BC File Offset: 0x004E87BC
		[ClientCallableMethod(ReturnObjectIdentity = true, AddReturnValueToCollection = true, ClientLibraryTargets = ClientLibraryTargets.NonRESTful, ClientMethodEndCodeSnippet = "ret.InitFromCreationInformation({0});")]
		internal SPFieldLink Add([ClientCallableConstraint(Type = ClientCallableConstraintType.NotNull)] SPFieldLinkCreationInformation parameters)
		{
			if (parameters == null)
			{
				throw new ArgumentNullException("parameters");
			}
			SPFieldLink spfieldLink = new SPFieldLink(parameters.Field);
			this.Add(spfieldLink);
			return spfieldLink;
		}

		// Token: 0x0600C261 RID: 49761 RVA: 0x004EA5EC File Offset: 0x004E87EC
		[ClientCallableExceptionConstraint(FixedId = "1", ErrorCode = -2146232832, Condition = "The field is not accessible or A duplicate field name was found\r\n                         or This functionality is unavailable for field collections not associated with a list\r\n                         or Can not add a field without a Display Name", ErrorType = typeof(SPException))]
		[ClientCallableMethod(Name = "Create", ReturnObjectIdentity = true, AddReturnValueToCollection = true, ClientLibraryTargets = ClientLibraryTargets.IntrinsicRESTful)]
		internal SPFieldLink Create_Client([ClientCallableConstraint(Type = ClientCallableConstraintType.NotNull)] SPFieldLinkEntityData parameters)
		{
			if (parameters == null || string.IsNullOrEmpty(parameters.FieldInternalName))
			{
				throw new ArgumentNullException("parameters");
			}
			SPField spfield = null;
			if (this.Parent != null && this.Parent.Fields != null)
			{
				spfield = this.Parent.Fields.GetFieldByInternalName(parameters.FieldInternalName, true);
			}
			SPFieldLink spfieldLink = new SPFieldLink(spfield);
			if (spfieldLink != null)
			{
				spfieldLink.Hidden = parameters.Hidden;
				spfieldLink.Required = parameters.Required;
				spfieldLink.Parent = this;
				this.Add(spfieldLink);
			}
			return spfieldLink;
		}

		// Token: 0x0600C262 RID: 49762 RVA: 0x004EA674 File Offset: 0x004E8874
		public void Delete(string name)
		{
			this.EnsureLoaded();
			SPFieldLink spfieldLink = null;
			if (this.Exists(name, out spfieldLink))
			{
				this.Delete(spfieldLink.Id);
			}
		}

		// Token: 0x0600C263 RID: 49763 RVA: 0x004EA6A0 File Offset: 0x004E88A0
		public void Delete(Guid id)
		{
			this.EnsureLoaded();
			SPFieldLink spfieldLink = null;
			if (this.Exists(id, out spfieldLink))
			{
				SPField spfield = spfieldLink.Field;
				if (spfield == null && spfieldLink.Parent != null && spfieldLink.Parent.Parent != null && spfieldLink.Parent.Parent.Fields != null)
				{
					spfield = spfieldLink.Parent.Parent.Fields.GetFieldById(id, false);
				}
				if (spfield != null)
				{
					spfield.OnDeletingFromContentType(this.m_ct);
				}
				SPFieldLookup spfieldLookup = spfieldLink.GetField() as SPFieldLookup;
				if (spfieldLookup != null && !spfieldLookup.IsDependentLookup)
				{
					foreach (string text in spfieldLookup.GetDependentLookupInternalNames().ToArray())
					{
						SPField fieldByInternalName = spfieldLookup.Fields.GetFieldByInternalName(text, false);
						if (fieldByInternalName != null)
						{
							SPFieldLink spfieldLink2 = null;
							if (this.Exists(fieldByInternalName.Id, out spfieldLink2))
							{
								this.Delete(fieldByInternalName.Id);
							}
						}
					}
				}
				this.m_rg.Remove(spfieldLink);
				this.m_htName.Remove(spfieldLink.Name);
				this.m_htDispName.Remove(spfieldLink.DisplayName);
				this.m_dictId.Remove(spfieldLink.Id);
				this.m_bDirty = true;
				SPChangeEntry spchangeEntry = null;
				if (!this.m_bLoading)
				{
					spchangeEntry = new SPChangeEntry(SPChangeAction.Delete, spfieldLink.Id, null, MethodBase.GetCurrentMethod());
				}
				this.OnChanged(spchangeEntry);
				spfieldLink.DetachMonitor();
				spfieldLink.Parent = null;
			}
		}

		// Token: 0x0600C264 RID: 49764 RVA: 0x004EA810 File Offset: 0x004E8A10
		[ClientCallableMethod]
		public void Reorder(string[] internalNames)
		{
			if (internalNames == null)
			{
				throw new ArgumentNullException("internalNames");
			}
			this.EnsureLoaded();
			int num = 0;
			SPFieldCollection fields = this.Parent.Fields;
			foreach (string text in internalNames)
			{
				SPField spfield = fields.GetFieldByInternalName(text, false);
				if (spfield == null && this.Parent.List != null)
				{
					SPContentType spcontentType = this.Parent.List.ParentWeb.AvailableContentTypes[this.Parent.Id.Parent];
					if (spcontentType != null)
					{
						SPFieldLink spfieldLink = spcontentType.FieldLinks[text];
						if (spfieldLink != null)
						{
							spfield = fields.GetFieldById(spfieldLink.Id, false);
						}
					}
				}
				if (spfield == null && !SPKillSwitch.IsActivated(SPFieldLinkCollection.s_startDateFieldNameKillswitch, "11/21/2017", "SNAP ContentStore StartDateFieldName killswitch"))
				{
					SPContentType parent = this.Parent.Parent;
					if (parent != null)
					{
						spfield = parent.Fields.GetFieldByInternalName(text, false);
					}
				}
				if (spfield != null)
				{
					Guid id = spfield.Id;
					if ((this.m_rg[num] as SPFieldLink).Id == id)
					{
						num++;
					}
					else
					{
						int num2 = num;
						while (num2 < this.m_rg.Count && !((this.m_rg[num2] as SPFieldLink).Id == id))
						{
							num2++;
						}
						if (num2 < this.m_rg.Count)
						{
							SPFieldLink spfieldLink = this.m_rg[num2] as SPFieldLink;
							this.m_rg[num2] = this.m_rg[num];
							this.m_rg[num] = spfieldLink;
						}
						num++;
					}
				}
			}
			SPChangeEntry spchangeEntry = null;
			if (!this.m_bLoading)
			{
				spchangeEntry = new SPChangeEntry(SPChangeAction.Update, null, internalNames, MethodBase.GetCurrentMethod());
			}
			this.OnChanged(spchangeEntry);
		}

		// Token: 0x17003A2D RID: 14893
		public SPFieldLink this[int index]
		{
			get
			{
				this.EnsureLoaded();
				return this.m_rg[index] as SPFieldLink;
			}
		}

		// Token: 0x17003A2E RID: 14894
		public SPFieldLink this[string name]
		{
			get
			{
				this.EnsureLoaded();
				SPFieldLink spfieldLink = this.m_htName[name] as SPFieldLink;
				if (spfieldLink == null)
				{
					spfieldLink = this.m_htDispName[name] as SPFieldLink;
				}
				return spfieldLink;
			}
		}

		// Token: 0x17003A2F RID: 14895
		[Child(typeof(SPFieldLink))]
		public SPFieldLink this[Guid id]
		{
			[ClientCallableMethod(Name = "GetById", CacheReturnValue = true, OperationType = OperationType.Read)]
			get
			{
				this.EnsureLoaded();
				return this.m_dictId[id] as SPFieldLink;
			}
		}

		// Token: 0x0600C268 RID: 49768 RVA: 0x004EAA61 File Offset: 0x004E8C61
		internal bool Exists(string name, out SPFieldLink fldFound)
		{
			this.EnsureLoaded();
			fldFound = this.m_htName[name] as SPFieldLink;
			if (fldFound == null)
			{
				fldFound = this.m_htDispName[name] as SPFieldLink;
			}
			return fldFound != null;
		}

		// Token: 0x0600C269 RID: 49769 RVA: 0x004EAA9B File Offset: 0x004E8C9B
		internal bool Exists(Guid id, out SPFieldLink fldFound)
		{
			this.EnsureLoaded();
			fldFound = this.m_dictId[id] as SPFieldLink;
			return fldFound != null;
		}

		// Token: 0x17003A30 RID: 14896
		// (get) Token: 0x0600C26A RID: 49770 RVA: 0x004EAAC3 File Offset: 0x004E8CC3
		// (set) Token: 0x0600C26B RID: 49771 RVA: 0x004EAACB File Offset: 0x004E8CCB
		internal SPResourcePath Scope
		{
			get
			{
				return this.m_strScope;
			}
			set
			{
				this.m_strScope = value;
			}
		}

		// Token: 0x0600C26C RID: 49772 RVA: 0x004EAAD4 File Offset: 0x004E8CD4
		[LoadXml]
		internal void Load(XmlReader xrdr)
		{
			this.m_bLoading = true;
			if (this.m_rg != null)
			{
				this.m_rg.Clear();
			}
			else
			{
				this.m_rg = new ArrayList();
			}
			if (this.m_htName != null)
			{
				this.m_htName.Clear();
			}
			else
			{
				this.m_htName = new Hashtable(StringComparer.Create(CultureInfo.InvariantCulture, false));
			}
			if (this.m_htDispName != null)
			{
				this.m_htDispName.Clear();
			}
			else
			{
				this.m_htDispName = new Hashtable(StringComparer.Create(CultureInfo.InvariantCulture, true));
			}
			if (xrdr.IsEmptyElement)
			{
				this.m_bLoading = false;
				return;
			}
			xrdr.Read();
			while (xrdr.LocalName == "FieldRef" || xrdr.LocalName == "RemoveFieldRef")
			{
				if (xrdr.LocalName == "RemoveFieldRef")
				{
					xrdr.Read();
				}
				else
				{
					xrdr.MoveToAttribute("Name");
					SPFieldLink spfieldLink = new SPFieldLink(xrdr.Value);
					spfieldLink.Load(xrdr);
					spfieldLink.Parent = this;
					if (spfieldLink.Name == null && spfieldLink.Id != Guid.Empty && this.Parent != null && this.Parent.Web != null)
					{
						SPField spfield = this.Parent.Web.AvailableFields[spfieldLink.Id];
						if (spfield != null)
						{
							spfieldLink.SetName(spfield.Title);
						}
					}
					if (this.m_cm != null)
					{
						spfieldLink.AttachMonitor(this.m_cm);
					}
					this.m_rg.Add(spfieldLink);
					this.m_htName[spfieldLink.Name] = spfieldLink;
					this.m_htDispName[spfieldLink.DisplayName] = spfieldLink;
					this.m_dictId[spfieldLink.Id] = spfieldLink;
				}
			}
			this.m_strXml = string.Empty;
			this.m_bLoading = false;
		}

		// Token: 0x0600C26D RID: 49773 RVA: 0x004EACB0 File Offset: 0x004E8EB0
		internal void Update(XmlReader xrdr)
		{
			if (xrdr.IsEmptyElement)
			{
				return;
			}
			bool bLoading = this.m_bLoading;
			this.m_bLoading = false;
			xrdr.Read();
			while (xrdr.LocalName == "FieldRef" || xrdr.LocalName == "RemoveFieldRef")
			{
				if (xrdr.LocalName == "RemoveFieldRef")
				{
					xrdr.Read();
				}
				else
				{
					xrdr.MoveToAttribute("Name");
					SPFieldLink spfieldLink = new SPFieldLink(xrdr.Value);
					spfieldLink.Load(xrdr);
					if (spfieldLink.Name == null && spfieldLink.Id != Guid.Empty && this.Parent != null && this.Parent.Web != null)
					{
						SPField spfield = this.Parent.Web.AvailableFields[spfieldLink.Id];
						if (spfield != null)
						{
							spfieldLink.SetName(spfield.Title);
						}
					}
					SPFieldLink spfieldLink2 = null;
					if (!this.Exists(spfieldLink.Name, out spfieldLink2) && !this.Exists(spfieldLink.Id, out spfieldLink2))
					{
						this.Add(spfieldLink);
					}
				}
			}
			xrdr.ReadInnerXml();
			this.m_strXml = string.Empty;
			this.m_bLoading = bLoading;
		}

		// Token: 0x0600C26E RID: 49774 RVA: 0x004EADE3 File Offset: 0x004E8FE3
		internal void SetXml(string strXml)
		{
			this.m_strXml = strXml;
		}

		// Token: 0x0600C26F RID: 49775 RVA: 0x004EADEC File Offset: 0x004E8FEC
		private void EnsureLoaded()
		{
			if (this.m_strXml.Length > 0)
			{
				XmlTextReader xmlTextReader = new XmlTextReader(new StringReader(this.m_strXml));
				xmlTextReader.DtdProcessing = DtdProcessing.Prohibit;
				xmlTextReader.MoveToContent();
				this.Load(xmlTextReader);
			}
		}

		// Token: 0x0600C270 RID: 49776 RVA: 0x004EAE2D File Offset: 0x004E902D
		[SaveXml]
		internal void Save(XmlTextWriter xwtr)
		{
			this.Save(xwtr, false);
		}

		// Token: 0x0600C271 RID: 49777 RVA: 0x004EAE38 File Offset: 0x004E9038
		internal void Save(XmlTextWriter xwtr, bool isForDb)
		{
			this.EnsureLoaded();
			xwtr.WriteStartElement("FieldRefs");
			foreach (object obj in this.m_rg)
			{
				SPFieldLink spfieldLink = (SPFieldLink)obj;
				spfieldLink.Save(xwtr, isForDb);
			}
			xwtr.WriteEndElement();
		}

		// Token: 0x17003A31 RID: 14897
		// (get) Token: 0x0600C272 RID: 49778 RVA: 0x004EAEAC File Offset: 0x004E90AC
		internal override bool IsDirty
		{
			get
			{
				return this.m_bDirty;
			}
		}

		// Token: 0x17003A32 RID: 14898
		// (get) Token: 0x0600C273 RID: 49779 RVA: 0x004EAEB4 File Offset: 0x004E90B4
		public override int Count
		{
			[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
			get
			{
				this.EnsureLoaded();
				return this.m_rg.Count;
			}
		}

		// Token: 0x0600C274 RID: 49780 RVA: 0x004EAEC7 File Offset: 0x004E90C7
		internal override object ItemAtIndex(int iIndex)
		{
			this.EnsureLoaded();
			return this.m_rg[iIndex];
		}

		// Token: 0x0600C275 RID: 49781 RVA: 0x004EAEDB File Offset: 0x004E90DB
		internal override void Undirty()
		{
			this.m_bDirty = false;
		}

		// Token: 0x0600C276 RID: 49782 RVA: 0x004EAEE4 File Offset: 0x004E90E4
		internal void Rename(SPFieldLink flnk, string strNewName)
		{
			this.EnsureLoaded();
			this.m_htName.Remove(flnk.Name);
			flnk.SetName(strNewName);
			this.m_htName[flnk.Name] = flnk;
		}

		// Token: 0x0600C277 RID: 49783 RVA: 0x004EAF16 File Offset: 0x004E9116
		internal void RenameDisplay(SPFieldLink flnk, string strNewName)
		{
			this.EnsureLoaded();
			this.m_htDispName.Remove(flnk.DisplayName);
			flnk.SetDisplayName(strNewName);
			this.m_htDispName[flnk.DisplayName] = flnk;
		}

		// Token: 0x0600C278 RID: 49784 RVA: 0x004EAF48 File Offset: 0x004E9148
		internal string SqlMapFieldsToContentType(SPContentType ct)
		{
			this.EnsureLoaded();
			SPContentTypeId id = ct.Id;
			StringBuilder stringBuilder = new StringBuilder();
			string text = ct.Web.ID.ToString("D");
			string text2 = ct.Web.Site.ID.ToString("D");
			string text3 = id.ToString();
			stringBuilder.AppendFormat("\nEXEC proc_UnmapFieldsFromContentType '{0}', '{1}', {2};", text2, text, text3);
			foreach (object obj in this.m_dictId.Keys)
			{
				stringBuilder.AppendFormat("\nEXEC proc_MapFieldToContentType '{0}', '{1}', {2}, '{3}';", new object[]
				{
					text2,
					text,
					text3,
					((Guid)obj).ToString("D")
				});
			}
			return stringBuilder.ToString();
		}

		// Token: 0x04007244 RID: 29252
		private ArrayList m_rg;

		// Token: 0x04007245 RID: 29253
		private Hashtable m_htName;

		// Token: 0x04007246 RID: 29254
		private Hashtable m_htDispName;

		// Token: 0x04007247 RID: 29255
		private HybridDictionary m_dictId;

		// Token: 0x04007248 RID: 29256
		private bool m_bDirty;

		// Token: 0x04007249 RID: 29257
		private SPResourcePath m_strScope;

		// Token: 0x0400724A RID: 29258
		private bool m_bLoading;

		// Token: 0x0400724B RID: 29259
		private SPChangeMonitor m_cm;

		// Token: 0x0400724C RID: 29260
		private SPContentType m_ct;

		// Token: 0x0400724D RID: 29261
		private string m_strXml = string.Empty;

		// Token: 0x0400724F RID: 29263
		private static readonly Guid s_startDateFieldNameKillswitch = new Guid("7dadada0-6cd3-4139-b47c-a18780ccaf5a");
	}
}
