using System;
using System.Globalization;
using System.Reflection;
using System.Security.Permissions;
using System.Xml;
using Microsoft.SharePoint.Client;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint
{
	// Token: 0x0200130B RID: 4875
	[Parent(typeof(SPFieldLinkCollection))]
	[ClientCallableType(Name = "FieldLink", ServerTypeId = "e2d99203-868f-4211-ac76-f6bca0ff94ee", FactoryType = typeof(SPObjectFactory), ObjectUrlPathPropertyName = "Microsoft.SharePoint.SPObjectUrlPath.GetUrlPath", ObjectIdentityPropertyName = "CanonicalId", EntityKeyPropertyNames = "Id", DeleteMethodClientName = "DeleteObject", SampleUrl = "{apiroot}/web/lists({listid})/contenttypes({contenttypeid})/fieldlinks({fieldlinkid})")]
	[SubsetCallableType]
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
	public class SPFieldLink
	{
		// Token: 0x14000027 RID: 39
		// (add) Token: 0x0600C20A RID: 49674 RVA: 0x004E87DC File Offset: 0x004E69DC
		// (remove) Token: 0x0600C20B RID: 49675 RVA: 0x004E8814 File Offset: 0x004E6A14
		internal event EventHandler<SPChangeEntry> Changed;

		// Token: 0x0600C20C RID: 49676 RVA: 0x004E8849 File Offset: 0x004E6A49
		private void OnChanged(SPChangeEntry ce)
		{
			if (this.Changed == null || this.m_bLoading)
			{
				return;
			}
			this.Changed(this, ce);
		}

		// Token: 0x0600C20D RID: 49677 RVA: 0x004E8869 File Offset: 0x004E6A69
		internal void AttachMonitor(SPChangeMonitor cm)
		{
			if (this.m_cm != null)
			{
				this.DetachMonitor();
			}
			cm.Attach(ref this.Changed);
		}

		// Token: 0x0600C20E RID: 49678 RVA: 0x004E8885 File Offset: 0x004E6A85
		internal void DetachMonitor()
		{
			if (this.m_cm != null)
			{
				this.m_cm.Detach(ref this.Changed);
			}
			this.m_cm = null;
		}

		// Token: 0x17003A09 RID: 14857
		// (get) Token: 0x0600C20F RID: 49679 RVA: 0x004E88A7 File Offset: 0x004E6AA7
		// (set) Token: 0x0600C210 RID: 49680 RVA: 0x004E88AF File Offset: 0x004E6AAF
		[Container]
		internal SPFieldLinkCollection Parent
		{
			get
			{
				return this.m_flnks;
			}
			set
			{
				this.m_flnks = value;
			}
		}

		// Token: 0x17003A0A RID: 14858
		// (get) Token: 0x0600C211 RID: 49681 RVA: 0x004E88B8 File Offset: 0x004E6AB8
		internal SPField Field
		{
			get
			{
				return this.m_fld;
			}
		}

		// Token: 0x17003A0B RID: 14859
		// (get) Token: 0x0600C212 RID: 49682 RVA: 0x004E88C0 File Offset: 0x004E6AC0
		[ClientCallable(ClientLibraryTargets = ClientLibraryTargets.RESTful)]
		internal string FieldInternalName
		{
			get
			{
				if (this.Field == null)
				{
					return null;
				}
				return this.Field.InternalName;
			}
		}

		// Token: 0x0600C213 RID: 49683 RVA: 0x004E88D8 File Offset: 0x004E6AD8
		public SPFieldLink(SPField field)
		{
			this.m_strName = field.InternalName;
			this.m_id = field.Id;
			this.m_fld = field;
			if (this.m_id == Guid.Empty)
			{
				this.m_id = Guid.NewGuid();
			}
			this.m_strScope = field.Fields.Web.ServerRelativeUrl;
			if (field.Fields.List != null)
			{
				this.m_listId = field.Fields.List.ID;
			}
			this.m_bHidden = field.Hidden;
			this.m_bRequired = field.Required;
		}

		// Token: 0x0600C214 RID: 49684 RVA: 0x004E89C0 File Offset: 0x004E6BC0
		internal SPFieldLink(string name)
		{
			this.m_strName = name;
		}

		// Token: 0x0600C215 RID: 49685 RVA: 0x004E8A24 File Offset: 0x004E6C24
		[Blank]
		internal SPFieldLink()
		{
		}

		// Token: 0x17003A0C RID: 14860
		// (get) Token: 0x0600C216 RID: 49686 RVA: 0x004E8A7F File Offset: 0x004E6C7F
		internal Guid ListId
		{
			get
			{
				return this.m_listId;
			}
		}

		// Token: 0x0600C217 RID: 49687 RVA: 0x004E8A87 File Offset: 0x004E6C87
		internal void SetLoading(bool bLoading)
		{
			this.m_bLoading = bLoading;
		}

		// Token: 0x17003A0D RID: 14861
		// (get) Token: 0x0600C218 RID: 49688 RVA: 0x004E8A90 File Offset: 0x004E6C90
		internal bool ExplicitRequired
		{
			get
			{
				return this.m_bRequiredExplicit;
			}
		}

		// Token: 0x17003A0E RID: 14862
		// (get) Token: 0x0600C219 RID: 49689 RVA: 0x004E8A98 File Offset: 0x004E6C98
		internal bool ExplicitHidden
		{
			get
			{
				return this.m_bHiddenExplicit;
			}
		}

		// Token: 0x17003A0F RID: 14863
		// (get) Token: 0x0600C21A RID: 49690 RVA: 0x004E8AA0 File Offset: 0x004E6CA0
		internal bool PushingDown
		{
			get
			{
				return this.m_flnks != null && this.m_flnks.PushingDown;
			}
		}

		// Token: 0x17003A10 RID: 14864
		// (get) Token: 0x0600C21B RID: 49691 RVA: 0x004E8AB7 File Offset: 0x004E6CB7
		[Index]
		[ClientCallable]
		[ClientCallableConstraint(Type = ClientCallableConstraintType.NotEmpty)]
		public Guid Id
		{
			get
			{
				return this.m_id;
			}
		}

		// Token: 0x17003A11 RID: 14865
		// (get) Token: 0x0600C21C RID: 49692 RVA: 0x004E8ABF File Offset: 0x004E6CBF
		internal string CanonicalId
		{
			get
			{
				return SPObjectFactory.GetFieldLinkCanonicalId(this);
			}
		}

		// Token: 0x17003A12 RID: 14866
		// (get) Token: 0x0600C21D RID: 49693 RVA: 0x004E8AC7 File Offset: 0x004E6CC7
		// (set) Token: 0x0600C21E RID: 49694 RVA: 0x004E8AD0 File Offset: 0x004E6CD0
		[ClientCallable]
		public bool Required
		{
			get
			{
				return this.m_bRequired;
			}
			set
			{
				SPChangeEntry spchangeEntry = null;
				if (!this.m_bLoading)
				{
					spchangeEntry = new SPChangeEntry(SPChangeAction.Update, this.m_bRequired, value, MethodBase.GetCurrentMethod());
					this.m_bEdited = true;
				}
				this.m_bRequired = value;
				this.OnChanged(spchangeEntry);
			}
		}

		// Token: 0x17003A13 RID: 14867
		// (get) Token: 0x0600C21F RID: 49695 RVA: 0x004E8B19 File Offset: 0x004E6D19
		// (set) Token: 0x0600C220 RID: 49696 RVA: 0x004E8B24 File Offset: 0x004E6D24
		[ClientCallable]
		public bool Hidden
		{
			get
			{
				return this.m_bHidden;
			}
			set
			{
				SPChangeEntry spchangeEntry = null;
				if (!this.m_bLoading)
				{
					spchangeEntry = new SPChangeEntry(SPChangeAction.Update, this.m_bHidden, value, MethodBase.GetCurrentMethod());
					this.m_bEdited = true;
				}
				this.m_bHidden = value;
				this.OnChanged(spchangeEntry);
			}
		}

		// Token: 0x17003A14 RID: 14868
		// (get) Token: 0x0600C221 RID: 49697 RVA: 0x004E8B6D File Offset: 0x004E6D6D
		// (set) Token: 0x0600C222 RID: 49698 RVA: 0x004E8B75 File Offset: 0x004E6D75
		internal string Default
		{
			get
			{
				return this.m_strDefault;
			}
			set
			{
				this.m_strDefault = value;
			}
		}

		// Token: 0x17003A15 RID: 14869
		// (get) Token: 0x0600C223 RID: 49699 RVA: 0x004E8B7E File Offset: 0x004E6D7E
		[ClientCallableConstraint(Type = ClientCallableConstraintType.NotNull)]
		[ClientCallable]
		public string Name
		{
			get
			{
				return this.m_strName;
			}
		}

		// Token: 0x17003A16 RID: 14870
		// (get) Token: 0x0600C224 RID: 49700 RVA: 0x004E8B88 File Offset: 0x004E6D88
		// (set) Token: 0x0600C225 RID: 49701 RVA: 0x004E8BD0 File Offset: 0x004E6DD0
		[ClientCallableProperty(ExcludeFromDefaultRetrieve = true)]
		public string DisplayName
		{
			get
			{
				string text = this.m_strDisp;
				if (string.IsNullOrEmpty(text))
				{
					text = this.m_strName;
				}
				if (!string.IsNullOrEmpty(text) && SPLocalizationCollection.HasLocalizations(text))
				{
					text = SPUtility.GetLocalizedString(text, null, (uint)CultureInfo.CurrentUICulture.LCID);
				}
				return text;
			}
			set
			{
				string strDisp = this.m_strDisp;
				SPChangeEntry spchangeEntry = null;
				if (this.m_flnks != null)
				{
					this.m_flnks.RenameDisplay(this, value);
				}
				else
				{
					this.SetDisplayName(value);
				}
				if (!this.m_bLoading)
				{
					spchangeEntry = new SPChangeEntry(SPChangeAction.Update, strDisp, this.m_strDisp, MethodBase.GetCurrentMethod());
					this.m_bEdited = true;
				}
				this.m_bDispExplicit = true;
				this.OnChanged(spchangeEntry);
			}
		}

		// Token: 0x17003A17 RID: 14871
		// (get) Token: 0x0600C226 RID: 49702 RVA: 0x004E8C34 File Offset: 0x004E6E34
		internal string DisplayNameInternal
		{
			get
			{
				return this.m_strDisp;
			}
		}

		// Token: 0x17003A18 RID: 14872
		// (get) Token: 0x0600C227 RID: 49703 RVA: 0x004E8C3C File Offset: 0x004E6E3C
		// (set) Token: 0x0600C228 RID: 49704 RVA: 0x004E8C44 File Offset: 0x004E6E44
		[ClientCallableProperty(ExcludeFromDefaultRetrieve = true)]
		public bool ReadOnly
		{
			get
			{
				return this.m_bReadOnly;
			}
			set
			{
				SPChangeEntry spchangeEntry = null;
				if (!this.m_bLoading)
				{
					spchangeEntry = new SPChangeEntry(SPChangeAction.Update, this.m_bReadOnly, value, MethodBase.GetCurrentMethod());
					this.m_bEdited = true;
				}
				this.m_bReadOnly = value;
				this.OnChanged(spchangeEntry);
			}
		}

		// Token: 0x17003A19 RID: 14873
		// (get) Token: 0x0600C229 RID: 49705 RVA: 0x004E8C8D File Offset: 0x004E6E8D
		// (set) Token: 0x0600C22A RID: 49706 RVA: 0x004E8C98 File Offset: 0x004E6E98
		[ClientCallableProperty(ExcludeFromDefaultRetrieve = true)]
		public bool ShowInDisplayForm
		{
			get
			{
				return this.m_bShowInDisplayForm;
			}
			set
			{
				SPChangeEntry spchangeEntry = null;
				if (!this.m_bLoading)
				{
					spchangeEntry = new SPChangeEntry(SPChangeAction.Update, this.m_bShowInDisplayForm, value, MethodBase.GetCurrentMethod());
					this.m_bEdited = true;
				}
				this.m_bShowInDisplayForm = value;
				this.m_bDisplayFormExplicit = true;
				this.OnChanged(spchangeEntry);
			}
		}

		// Token: 0x17003A1A RID: 14874
		// (get) Token: 0x0600C22B RID: 49707 RVA: 0x004E8CE8 File Offset: 0x004E6EE8
		// (set) Token: 0x0600C22C RID: 49708 RVA: 0x004E8CF0 File Offset: 0x004E6EF0
		public string PIAttribute
		{
			get
			{
				return this.m_strPIAttribute;
			}
			set
			{
				string piattribute = this.PIAttribute;
				this.m_strPIAttribute = value;
				SPChangeEntry spchangeEntry = null;
				if (!this.m_bLoading)
				{
					spchangeEntry = new SPChangeEntry(SPChangeAction.Update, piattribute, this.m_strPIAttribute, MethodBase.GetCurrentMethod());
					this.m_bEdited = true;
				}
				this.OnChanged(spchangeEntry);
			}
		}

		// Token: 0x17003A1B RID: 14875
		// (get) Token: 0x0600C22D RID: 49709 RVA: 0x004E8D36 File Offset: 0x004E6F36
		// (set) Token: 0x0600C22E RID: 49710 RVA: 0x004E8D40 File Offset: 0x004E6F40
		public string PrimaryPIAttribute
		{
			get
			{
				return this.m_strPrimaryPIAttribute;
			}
			set
			{
				string primaryPIAttribute = this.PrimaryPIAttribute;
				this.m_strPrimaryPIAttribute = value;
				SPChangeEntry spchangeEntry = null;
				if (!this.m_bLoading)
				{
					spchangeEntry = new SPChangeEntry(SPChangeAction.Update, primaryPIAttribute, this.m_strPrimaryPIAttribute, MethodBase.GetCurrentMethod());
					this.m_bEdited = true;
				}
				this.OnChanged(spchangeEntry);
			}
		}

		// Token: 0x17003A1C RID: 14876
		// (get) Token: 0x0600C22F RID: 49711 RVA: 0x004E8D86 File Offset: 0x004E6F86
		// (set) Token: 0x0600C230 RID: 49712 RVA: 0x004E8D90 File Offset: 0x004E6F90
		public string PITarget
		{
			get
			{
				return this.m_strPITarget;
			}
			set
			{
				string pitarget = this.PITarget;
				this.m_strPITarget = value;
				SPChangeEntry spchangeEntry = null;
				if (!this.m_bLoading)
				{
					spchangeEntry = new SPChangeEntry(SPChangeAction.Update, pitarget, this.m_strPITarget, MethodBase.GetCurrentMethod());
					this.m_bEdited = true;
				}
				this.OnChanged(spchangeEntry);
			}
		}

		// Token: 0x17003A1D RID: 14877
		// (get) Token: 0x0600C231 RID: 49713 RVA: 0x004E8DD6 File Offset: 0x004E6FD6
		// (set) Token: 0x0600C232 RID: 49714 RVA: 0x004E8DE0 File Offset: 0x004E6FE0
		public string PrimaryPITarget
		{
			get
			{
				return this.m_strPrimaryPITarget;
			}
			set
			{
				string primaryPITarget = this.PrimaryPITarget;
				this.m_strPrimaryPITarget = value;
				SPChangeEntry spchangeEntry = null;
				if (!this.m_bLoading)
				{
					spchangeEntry = new SPChangeEntry(SPChangeAction.Update, primaryPITarget, this.m_strPrimaryPITarget, MethodBase.GetCurrentMethod());
					this.m_bEdited = true;
				}
				this.OnChanged(spchangeEntry);
			}
		}

		// Token: 0x17003A1E RID: 14878
		// (get) Token: 0x0600C233 RID: 49715 RVA: 0x004E8E26 File Offset: 0x004E7026
		// (set) Token: 0x0600C234 RID: 49716 RVA: 0x004E8E30 File Offset: 0x004E7030
		public string AggregationFunction
		{
			get
			{
				return this.m_strAggregation;
			}
			set
			{
				string aggregationFunction = this.AggregationFunction;
				this.m_strAggregation = value;
				SPChangeEntry spchangeEntry = null;
				if (!this.m_bLoading)
				{
					spchangeEntry = new SPChangeEntry(SPChangeAction.Update, aggregationFunction, this.m_strAggregation, MethodBase.GetCurrentMethod());
					this.m_bEdited = true;
				}
				this.OnChanged(spchangeEntry);
			}
		}

		// Token: 0x17003A1F RID: 14879
		// (get) Token: 0x0600C235 RID: 49717 RVA: 0x004E8E76 File Offset: 0x004E7076
		// (set) Token: 0x0600C236 RID: 49718 RVA: 0x004E8E80 File Offset: 0x004E7080
		public string XPath
		{
			get
			{
				return this.m_strXPath;
			}
			set
			{
				string xpath = this.XPath;
				this.m_strXPath = value;
				SPChangeEntry spchangeEntry = null;
				if (!this.m_bLoading)
				{
					spchangeEntry = new SPChangeEntry(SPChangeAction.Update, xpath, this.m_strXPath, MethodBase.GetCurrentMethod());
					this.m_bEdited = true;
				}
				this.OnChanged(spchangeEntry);
			}
		}

		// Token: 0x17003A20 RID: 14880
		// (get) Token: 0x0600C237 RID: 49719 RVA: 0x004E8EC6 File Offset: 0x004E70C6
		// (set) Token: 0x0600C238 RID: 49720 RVA: 0x004E8ECE File Offset: 0x004E70CE
		internal bool AllowDeletion
		{
			get
			{
				return this.m_bAllowDeletion;
			}
			set
			{
				this.m_bAllowDeletion = value;
				this.m_bAllowDeletionExplicit = true;
			}
		}

		// Token: 0x0600C239 RID: 49721 RVA: 0x004E8EE0 File Offset: 0x004E70E0
		internal SPField GetField()
		{
			if (this.m_fld != null)
			{
				return this.m_fld;
			}
			SPField spfield = null;
			if (this.Parent != null && this.Parent.Parent != null)
			{
				SPContentType parent = this.Parent.Parent;
				SPList list = parent.List;
				if (list != null)
				{
					if (this.ListId != Guid.Empty && this.ListId != list.ID)
					{
						return null;
					}
					SPFieldCollection fields = list.Fields;
					spfield = fields.GetFieldById(this.Id, false);
				}
				if (spfield == null)
				{
					spfield = parent.Web.AvailableFields.GetFieldById(this.Id, false);
				}
			}
			return spfield;
		}

		// Token: 0x0600C23A RID: 49722 RVA: 0x004E8F81 File Offset: 0x004E7181
		internal void GetSchemaXml(XmlTextWriter w)
		{
			this.Save(w);
		}

		// Token: 0x17003A21 RID: 14881
		// (get) Token: 0x0600C23B RID: 49723 RVA: 0x004E8F8C File Offset: 0x004E718C
		public string SchemaXml
		{
			get
			{
				string text;
				using (SPChunkedStringBuffer spchunkedStringBuffer = new SPChunkedStringBuffer())
				{
					using (SPXmlTextWriter spxmlTextWriter = new SPXmlTextWriter(spchunkedStringBuffer))
					{
						this.GetSchemaXml(spxmlTextWriter);
						spxmlTextWriter.Flush();
					}
					text = spchunkedStringBuffer.ToString();
				}
				return text;
			}
		}

		// Token: 0x0600C23C RID: 49724 RVA: 0x004E8FF0 File Offset: 0x004E71F0
		internal void SetDisplayName(string str)
		{
			this.m_strDisp = str;
		}

		// Token: 0x17003A22 RID: 14882
		// (get) Token: 0x0600C23D RID: 49725 RVA: 0x004E8FF9 File Offset: 0x004E71F9
		internal bool HasDisplayNameOverride
		{
			get
			{
				return this.m_bDispExplicit;
			}
		}

		// Token: 0x0600C23E RID: 49726 RVA: 0x004E9001 File Offset: 0x004E7201
		internal void SetName(string str)
		{
			this.m_strName = str;
		}

		// Token: 0x17003A23 RID: 14883
		// (get) Token: 0x0600C23F RID: 49727 RVA: 0x004E900A File Offset: 0x004E720A
		// (set) Token: 0x0600C240 RID: 49728 RVA: 0x004E9014 File Offset: 0x004E7214
		public string Customization
		{
			get
			{
				return this.m_strCust;
			}
			set
			{
				SPChangeEntry spchangeEntry = null;
				if (!this.m_bLoading)
				{
					spchangeEntry = new SPChangeEntry(SPChangeAction.Update, this.m_strCust, value, MethodBase.GetCurrentMethod());
					this.m_bEdited = true;
				}
				this.m_strCust = value;
				this.OnChanged(spchangeEntry);
			}
		}

		// Token: 0x17003A24 RID: 14884
		// (get) Token: 0x0600C241 RID: 49729 RVA: 0x004E9054 File Offset: 0x004E7254
		internal bool HasOverrides
		{
			get
			{
				return this.m_bRequiredExplicit || this.m_bHiddenExplicit || this.m_strCust != null || this.m_bNewFormExplicit || this.m_bEditFormExplicit || this.m_bDisplayFormExplicit || this.m_bFileDlgExplicit || this.m_bDispExplicit || this.m_bAggregationExplicit || this.m_bReadOnlyExplicit || this.m_bPITargetExplicit || this.m_bPrimaryPITargetExplicit || this.m_bPIAttributeExplicit || this.m_bPrimaryPIAttributeExplicit || this.m_bXPathExplicit || this.m_bFormatExplicit || this.m_bAllowDeletionExplicit;
			}
		}

		// Token: 0x0600C242 RID: 49730 RVA: 0x004E90EC File Offset: 0x004E72EC
		private string GetOverrideValue(string strName)
		{
			string text = null;
			switch (strName)
			{
			case "Required":
				if (this.m_bRequiredExplicit)
				{
					text = (this.Required ? "TRUE" : "FALSE");
				}
				break;
			case "Hidden":
				if (this.m_bHiddenExplicit)
				{
					text = (this.Hidden ? "TRUE" : "FALSE");
				}
				break;
			case "Customization":
				if (this.m_strCust != null)
				{
					text = this.m_strCust;
				}
				break;
			case "ShowInNewForm":
				if (this.m_bNewFormExplicit)
				{
					text = (this.m_bShowInNewForm ? "TRUE" : "FALSE");
				}
				break;
			case "ShowInFileDlg":
				if (this.m_bFileDlgExplicit)
				{
					text = (this.m_bShowInFileDlg ? "TRUE" : "FALSE");
				}
				break;
			case "ShowInEditForm":
				if (this.m_bEditFormExplicit)
				{
					text = (this.m_bShowInEditForm ? "TRUE" : "FALSE");
				}
				break;
			case "ShowInDisplayForm":
				if (this.m_bDisplayFormExplicit)
				{
					text = (this.m_bShowInDisplayForm ? "TRUE" : "FALSE");
				}
				break;
			case "DisplayName":
				if (this.m_bDispExplicit)
				{
					text = this.DisplayNameInternal;
				}
				break;
			case "ReadOnly":
				if (this.m_bReadOnlyExplicit)
				{
					text = (this.ReadOnly ? "TRUE" : "FALSE");
				}
				break;
			case "PITarget":
				if (this.m_bPITargetExplicit)
				{
					text = this.m_strPITarget;
				}
				break;
			case "PrimaryPITarget":
				if (this.m_bPrimaryPITargetExplicit)
				{
					text = this.m_strPrimaryPITarget;
				}
				break;
			case "PIAttribute":
				if (this.m_bPIAttributeExplicit)
				{
					text = this.m_strPIAttribute;
				}
				break;
			case "PrimaryPIAttribute":
				if (this.m_bPrimaryPIAttributeExplicit)
				{
					text = this.m_strPrimaryPIAttribute;
				}
				break;
			case "Aggregation":
				if (this.m_bAggregationExplicit)
				{
					text = this.m_strAggregation;
				}
				break;
			case "Node":
				if (this.m_bXPathExplicit)
				{
					text = this.m_strXPath;
				}
				break;
			case "Format":
				if (this.m_bFormatExplicit)
				{
					text = this.m_strFormat;
				}
				break;
			case "AllowDeletion":
				if (this.m_bAllowDeletionExplicit)
				{
					text = (this.m_bAllowDeletion ? "TRUE" : "FALSE");
				}
				break;
			}
			return text;
		}

		// Token: 0x0600C243 RID: 49731 RVA: 0x004E9420 File Offset: 0x004E7620
		internal void MergeField(XmlTextReader rdr, XmlTextWriter wtr)
		{
			wtr.WriteStartElement("Field");
			int attributeCount = rdr.AttributeCount;
			for (int i = 0; i < attributeCount; i++)
			{
				rdr.MoveToAttribute(i);
				string localName = rdr.LocalName;
				string value = rdr.Value;
				string overrideValue = this.GetOverrideValue(localName);
				wtr.WriteAttributeString(localName, (overrideValue != null) ? overrideValue : value);
			}
			rdr.MoveToElement();
			foreach (string text in SPFieldLink.s_rgattrOverride)
			{
				if (rdr[text] == null)
				{
					string overrideValue2 = this.GetOverrideValue(text);
					if (overrideValue2 != null)
					{
						wtr.WriteAttributeString(text, overrideValue2);
					}
				}
			}
		}

		// Token: 0x0600C244 RID: 49732 RVA: 0x004E94C4 File Offset: 0x004E76C4
		[LoadXml]
		internal void Load(XmlReader xrdr)
		{
			this.m_bLoading = true;
			xrdr.MoveToContent();
			if (this.m_strName.Length == 0)
			{
				this.m_strName = xrdr["Name"];
			}
			if (xrdr.MoveToAttribute("Required"))
			{
				this.m_bRequiredExplicit = true;
				this.Required = xrdr.Value == "TRUE" || xrdr.Value == "-1";
			}
			if (xrdr.MoveToAttribute("Hidden"))
			{
				this.m_bHiddenExplicit = true;
				if (xrdr.Value == "$Resources:core,True_Unless_Jpn" || xrdr.Value == "$Resources:core,True_Unless_Jpn;")
				{
					this.m_strHiddenUnlocalized = "$Resources:core,True_Unless_Jpn";
					this.Hidden = CultureInfo.CurrentUICulture.LCID != 1041;
				}
				else
				{
					this.Hidden = xrdr.Value == "TRUE" || xrdr.Value == "-1";
				}
			}
			if (xrdr.MoveToAttribute("Customization"))
			{
				this.Customization = xrdr.Value;
			}
			else
			{
				this.Customization = string.Empty;
			}
			if (xrdr.MoveToAttribute("ID"))
			{
				this.m_id = new Guid(xrdr.Value);
			}
			if (xrdr.MoveToAttribute("ShowInNewForm"))
			{
				this.m_bNewFormExplicit = true;
				this.m_bShowInNewForm = xrdr.Value == "TRUE";
			}
			if (xrdr.MoveToAttribute("ShowInFileDlg"))
			{
				this.m_bFileDlgExplicit = true;
				this.m_bShowInFileDlg = xrdr.Value == "TRUE";
			}
			if (xrdr.MoveToAttribute("ShowInEditForm"))
			{
				this.m_bEditFormExplicit = true;
				this.m_bShowInEditForm = xrdr.Value == "TRUE";
			}
			if (xrdr.MoveToAttribute("ShowInDisplayForm"))
			{
				this.m_bDisplayFormExplicit = true;
				this.m_bShowInDisplayForm = xrdr.Value == "TRUE";
			}
			if (xrdr.MoveToAttribute("DisplayName"))
			{
				this.m_bDispExplicit = true;
				this.m_strDisp = xrdr.Value;
			}
			if (xrdr.MoveToAttribute("Aggregation"))
			{
				this.m_bAggregationExplicit = true;
				this.m_strAggregation = xrdr.Value;
			}
			if (xrdr.MoveToAttribute("ReadOnly"))
			{
				this.m_bReadOnlyExplicit = true;
				this.ReadOnly = xrdr.Value == "TRUE" || xrdr.Value == "-1";
			}
			if (xrdr.MoveToAttribute("PITarget"))
			{
				this.m_bPITargetExplicit = true;
				this.m_strPITarget = xrdr.Value;
			}
			if (xrdr.MoveToAttribute("PrimaryPITarget"))
			{
				this.m_bPrimaryPITargetExplicit = true;
				this.m_strPrimaryPITarget = xrdr.Value;
			}
			if (xrdr.MoveToAttribute("PIAttribute"))
			{
				this.m_bPIAttributeExplicit = true;
				this.m_strPIAttribute = xrdr.Value;
			}
			if (xrdr.MoveToAttribute("PrimaryPIAttribute"))
			{
				this.m_bPrimaryPIAttributeExplicit = true;
				this.m_strPrimaryPIAttribute = xrdr.Value;
			}
			if (xrdr.MoveToAttribute("Node"))
			{
				this.m_bXPathExplicit = true;
				this.m_strXPath = xrdr.Value;
			}
			if (xrdr.MoveToAttribute("Format"))
			{
				this.m_bFormatExplicit = true;
				this.m_strFormat = xrdr.Value;
			}
			if (xrdr.MoveToAttribute("AllowDeletion"))
			{
				this.m_bAllowDeletionExplicit = true;
				this.m_bAllowDeletion = xrdr.Value == "TRUE";
			}
			xrdr.Read();
			if (xrdr.LocalName == "Default")
			{
				this.m_strDefault = xrdr.ReadInnerXml();
				xrdr.Read();
			}
			this.m_bLoading = false;
		}

		// Token: 0x0600C245 RID: 49733 RVA: 0x004E984E File Offset: 0x004E7A4E
		[SaveXml]
		internal void Save(XmlTextWriter xwtr)
		{
			this.Save(xwtr, false);
		}

		// Token: 0x0600C246 RID: 49734 RVA: 0x004E9858 File Offset: 0x004E7A58
		internal void Save(XmlTextWriter xwtr, bool isForDb)
		{
			xwtr.WriteStartElement("FieldRef");
			xwtr.WriteAttributeString("ID", this.Id.ToString("B"));
			xwtr.WriteAttributeString("Name", this.Name);
			if (this.m_bDispExplicit)
			{
				xwtr.WriteAttributeString("DisplayName", isForDb ? this.DisplayNameInternal : this.DisplayName);
			}
			if (this.Required || this.m_bEdited || this.m_bRequiredExplicit)
			{
				xwtr.WriteAttributeString("Required", this.Required ? "TRUE" : "FALSE");
			}
			if (this.Hidden || this.m_bEdited || this.m_bHiddenExplicit)
			{
				if (!this.m_bEdited && !string.IsNullOrEmpty(this.m_strHiddenUnlocalized))
				{
					xwtr.WriteAttributeString("Hidden", this.m_strHiddenUnlocalized);
				}
				else
				{
					xwtr.WriteAttributeString("Hidden", this.Hidden ? "TRUE" : "FALSE");
				}
			}
			if (this.m_bAllowDeletionExplicit)
			{
				xwtr.WriteAttributeString("AllowDeletion", this.m_bAllowDeletion ? "TRUE" : "FALSE");
			}
			if (this.m_bNewFormExplicit)
			{
				xwtr.WriteAttributeString("ShowInNewForm", this.m_bShowInNewForm ? "TRUE" : "FALSE");
			}
			if (this.m_bEditFormExplicit)
			{
				xwtr.WriteAttributeString("ShowInEditForm", this.m_bShowInEditForm ? "TRUE" : "FALSE");
			}
			if (this.m_bDisplayFormExplicit)
			{
				xwtr.WriteAttributeString("ShowInDisplayForm", this.m_bShowInDisplayForm ? "TRUE" : "FALSE");
			}
			if (this.m_bFileDlgExplicit)
			{
				xwtr.WriteAttributeString("ShowInFileDlg", this.m_bShowInFileDlg ? "TRUE" : "FALSE");
			}
			if ((this.Customization != null && this.Customization.Length > 0) || this.m_bEdited)
			{
				xwtr.WriteAttributeString("Customization", (this.Customization != null) ? this.Customization : string.Empty);
			}
			if (this.ReadOnly || this.m_bEdited || this.m_bReadOnlyExplicit)
			{
				xwtr.WriteAttributeString("ReadOnly", this.ReadOnly ? "TRUE" : "FALSE");
			}
			if (this.PITarget != null || this.m_bEdited || this.m_bPITargetExplicit)
			{
				xwtr.WriteAttributeString("PITarget", this.PITarget);
			}
			if (this.PrimaryPITarget != null || this.m_bEdited || this.m_bPrimaryPITargetExplicit)
			{
				xwtr.WriteAttributeString("PrimaryPITarget", this.PrimaryPITarget);
			}
			if (this.PIAttribute != null || this.m_bEdited || this.m_bPIAttributeExplicit)
			{
				xwtr.WriteAttributeString("PIAttribute", this.PIAttribute);
			}
			if (this.PrimaryPIAttribute != null || this.m_bEdited || this.m_bPrimaryPIAttributeExplicit)
			{
				xwtr.WriteAttributeString("PrimaryPIAttribute", this.PrimaryPIAttribute);
			}
			if (this.AggregationFunction != null || this.m_bEdited || this.m_bAggregationExplicit)
			{
				xwtr.WriteAttributeString("Aggregation", this.AggregationFunction);
			}
			if (this.XPath != null || this.m_bEdited || this.m_bXPathExplicit)
			{
				xwtr.WriteAttributeString("Node", this.XPath);
			}
			if (!string.IsNullOrEmpty(this.m_strFormat) && (this.m_bEdited || this.m_bFormatExplicit))
			{
				xwtr.WriteAttributeString("Format", this.m_strFormat);
			}
			if (this.m_strDefault != null)
			{
				xwtr.WriteStartElement("Default");
				xwtr.WriteString(this.m_strDefault);
				xwtr.WriteEndElement();
			}
			xwtr.WriteEndElement();
		}

		// Token: 0x17003A25 RID: 14885
		// (get) Token: 0x0600C247 RID: 49735 RVA: 0x004E9BE0 File Offset: 0x004E7DE0
		internal string Scope
		{
			get
			{
				return this.m_strScope;
			}
		}

		// Token: 0x0600C248 RID: 49736 RVA: 0x004E9BE8 File Offset: 0x004E7DE8
		[ClientCallableMethod(Name = "DeleteObject", RemoveThisObjectFromParentCollection = true)]
		internal void Delete()
		{
			this.Parent.Delete(this.Id);
		}

		// Token: 0x04007212 RID: 29202
		private bool m_bRequired;

		// Token: 0x04007213 RID: 29203
		private bool m_bHidden;

		// Token: 0x04007214 RID: 29204
		private bool m_bReadOnly;

		// Token: 0x04007215 RID: 29205
		private string m_strDefault;

		// Token: 0x04007216 RID: 29206
		private string m_strName = string.Empty;

		// Token: 0x04007217 RID: 29207
		private string m_strDisp = string.Empty;

		// Token: 0x04007218 RID: 29208
		private string m_strCust;

		// Token: 0x04007219 RID: 29209
		private string m_strScope;

		// Token: 0x0400721A RID: 29210
		private string m_strAggregation;

		// Token: 0x0400721B RID: 29211
		private string m_strPITarget;

		// Token: 0x0400721C RID: 29212
		private string m_strPIAttribute;

		// Token: 0x0400721D RID: 29213
		private string m_strPrimaryPITarget;

		// Token: 0x0400721E RID: 29214
		private string m_strPrimaryPIAttribute;

		// Token: 0x0400721F RID: 29215
		private string m_strXPath;

		// Token: 0x04007220 RID: 29216
		private string m_strFormat;

		// Token: 0x04007221 RID: 29217
		private Guid m_id = Guid.Empty;

		// Token: 0x04007222 RID: 29218
		private bool m_bLoading;

		// Token: 0x04007223 RID: 29219
		private SPChangeMonitor m_cm;

		// Token: 0x04007224 RID: 29220
		private SPFieldLinkCollection m_flnks;

		// Token: 0x04007225 RID: 29221
		private SPField m_fld;

		// Token: 0x04007226 RID: 29222
		private bool m_bEdited;

		// Token: 0x04007227 RID: 29223
		private bool m_bRequiredExplicit;

		// Token: 0x04007228 RID: 29224
		private bool m_bHiddenExplicit;

		// Token: 0x04007229 RID: 29225
		private string m_strHiddenUnlocalized;

		// Token: 0x0400722A RID: 29226
		private bool m_bNewFormExplicit;

		// Token: 0x0400722B RID: 29227
		private bool m_bEditFormExplicit;

		// Token: 0x0400722C RID: 29228
		private bool m_bDisplayFormExplicit;

		// Token: 0x0400722D RID: 29229
		private bool m_bAggregationExplicit;

		// Token: 0x0400722E RID: 29230
		private bool m_bReadOnlyExplicit;

		// Token: 0x0400722F RID: 29231
		private bool m_bPITargetExplicit;

		// Token: 0x04007230 RID: 29232
		private bool m_bPIAttributeExplicit;

		// Token: 0x04007231 RID: 29233
		private bool m_bPrimaryPITargetExplicit;

		// Token: 0x04007232 RID: 29234
		private bool m_bPrimaryPIAttributeExplicit;

		// Token: 0x04007233 RID: 29235
		private bool m_bXPathExplicit;

		// Token: 0x04007234 RID: 29236
		private bool m_bDispExplicit;

		// Token: 0x04007235 RID: 29237
		private bool m_bShowInNewForm = true;

		// Token: 0x04007236 RID: 29238
		private bool m_bShowInEditForm = true;

		// Token: 0x04007237 RID: 29239
		private bool m_bShowInDisplayForm = true;

		// Token: 0x04007238 RID: 29240
		private bool m_bFormatExplicit;

		// Token: 0x04007239 RID: 29241
		private bool m_bShowInFileDlg = true;

		// Token: 0x0400723A RID: 29242
		private bool m_bFileDlgExplicit;

		// Token: 0x0400723B RID: 29243
		private bool m_bAllowDeletion;

		// Token: 0x0400723C RID: 29244
		private bool m_bAllowDeletionExplicit;

		// Token: 0x0400723D RID: 29245
		private Guid m_listId = Guid.Empty;

		// Token: 0x0400723F RID: 29247
		private static readonly string[] s_rgattrOverride = new string[]
		{
			"Required", "Hidden", "Customization", "ShowInNewForm", "ShowInEditForm", "ShowInFileDlg", "DisplayName", "ReadOnly", "PITarget", "PrimaryPITarget",
			"PIAttribute", "PrimaryPIAttribute", "Aggregation", "Node", "Format", "ShowInDisplayForm", "AllowDeletion"
		};
	}
}
