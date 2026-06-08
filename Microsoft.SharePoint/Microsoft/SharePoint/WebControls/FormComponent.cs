using System;
using System.Collections;
using System.ComponentModel;
using System.Security.Permissions;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls.WebParts;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;
using Microsoft.SharePoint.WebPartPages;

namespace Microsoft.SharePoint.WebControls
{
	// Token: 0x02002200 RID: 8704
	[PersistChildren(false)]
	[ParseChildren(true)]
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
	[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
	[AspNetHostingPermission(SecurityAction.InheritanceDemand, Level = AspNetHostingPermissionLevel.Minimal)]
	public class FormComponent : TemplateBasedControl
	{
		// Token: 0x17006573 RID: 25971
		// (get) Token: 0x060155BE RID: 87486 RVA: 0x00838A3F File Offset: 0x00836C3F
		// (set) Token: 0x060155BF RID: 87487 RVA: 0x00838A4C File Offset: 0x00836C4C
		[DefaultValue(SPControlMode.Invalid)]
		public SPControlMode ControlMode
		{
			get
			{
				return this.Helper.ControlMode;
			}
			set
			{
				this.Helper.ControlMode = value;
			}
		}

		// Token: 0x17006574 RID: 25972
		// (get) Token: 0x060155C0 RID: 87488 RVA: 0x00838A5A File Offset: 0x00836C5A
		// (set) Token: 0x060155C1 RID: 87489 RVA: 0x00838A67 File Offset: 0x00836C67
		public SPContext ItemContext
		{
			get
			{
				return this.Helper.ItemContext;
			}
			set
			{
				this.Helper.ItemContext = value;
			}
		}

		// Token: 0x17006575 RID: 25973
		// (get) Token: 0x060155C2 RID: 87490 RVA: 0x00838A75 File Offset: 0x00836C75
		protected virtual bool IsEditMode
		{
			get
			{
				return this.ItemContext != null && this.ItemContext.FormContext != null && this.ControlMode != SPControlMode.Display;
			}
		}

		// Token: 0x17006576 RID: 25974
		// (get) Token: 0x060155C3 RID: 87491 RVA: 0x00838A9A File Offset: 0x00836C9A
		protected virtual bool EnableInputFieldLabels
		{
			get
			{
				return this.ItemContext.FormContext.EnableInputFieldLabels;
			}
		}

		// Token: 0x17006577 RID: 25975
		// (get) Token: 0x060155C4 RID: 87492 RVA: 0x00838AAC File Offset: 0x00836CAC
		// (set) Token: 0x060155C5 RID: 87493 RVA: 0x00838AB9 File Offset: 0x00836CB9
		public Guid ListId
		{
			get
			{
				return this.Helper.ListId;
			}
			set
			{
				this.Helper.ListId = value;
			}
		}

		// Token: 0x17006578 RID: 25976
		// (get) Token: 0x060155C6 RID: 87494 RVA: 0x00838AC7 File Offset: 0x00836CC7
		// (set) Token: 0x060155C7 RID: 87495 RVA: 0x00838AD4 File Offset: 0x00836CD4
		public int ItemId
		{
			get
			{
				return this.Helper.ItemId;
			}
			set
			{
				this.Helper.ItemId = value;
			}
		}

		// Token: 0x17006579 RID: 25977
		// (get) Token: 0x060155C8 RID: 87496 RVA: 0x00838AE2 File Offset: 0x00836CE2
		// (set) Token: 0x060155C9 RID: 87497 RVA: 0x00838AEF File Offset: 0x00836CEF
		public string ItemIdAsString
		{
			get
			{
				return this.Helper.ItemIdAsString;
			}
			set
			{
				this.Helper.ItemIdAsString = value;
			}
		}

		// Token: 0x1700657A RID: 25978
		// (get) Token: 0x060155CA RID: 87498 RVA: 0x00838AFD File Offset: 0x00836CFD
		// (set) Token: 0x060155CB RID: 87499 RVA: 0x00838B0A File Offset: 0x00836D0A
		public string RecurrenceID
		{
			get
			{
				return this.Helper.RecurrenceID;
			}
			set
			{
				this.Helper.RecurrenceID = value;
			}
		}

		// Token: 0x1700657B RID: 25979
		// (get) Token: 0x060155CC RID: 87500 RVA: 0x00838B18 File Offset: 0x00836D18
		private FormControlHelper Helper
		{
			get
			{
				if (this.m_helper == null)
				{
					this.m_helper = new FormControlHelper(this, this.Context);
				}
				return this.m_helper;
			}
		}

		// Token: 0x1700657C RID: 25980
		// (get) Token: 0x060155CD RID: 87501 RVA: 0x00838B3A File Offset: 0x00836D3A
		public SPList List
		{
			get
			{
				return this.ItemContext.List;
			}
		}

		// Token: 0x1700657D RID: 25981
		// (get) Token: 0x060155CE RID: 87502 RVA: 0x00838B47 File Offset: 0x00836D47
		public SPItem Item
		{
			get
			{
				return this.ItemContext.Item;
			}
		}

		// Token: 0x1700657E RID: 25982
		// (get) Token: 0x060155CF RID: 87503 RVA: 0x00838B54 File Offset: 0x00836D54
		public virtual SPListItem ListItem
		{
			get
			{
				return this.ItemContext.ListItem;
			}
		}

		// Token: 0x1700657F RID: 25983
		// (get) Token: 0x060155D0 RID: 87504 RVA: 0x00838B61 File Offset: 0x00836D61
		internal string ListIdForUrlKeyValue
		{
			get
			{
				return this.ItemContext.ListIdForUrlKeyValue;
			}
		}

		// Token: 0x17006580 RID: 25984
		// (get) Token: 0x060155D1 RID: 87505 RVA: 0x00838B6E File Offset: 0x00836D6E
		// (set) Token: 0x060155D2 RID: 87506 RVA: 0x00838B80 File Offset: 0x00836D80
		public string RedirectUrl
		{
			get
			{
				return this.ItemContext.FormContext.RedirectUrl;
			}
			set
			{
				this.ItemContext.FormContext.RedirectUrl = value;
			}
		}

		// Token: 0x17006581 RID: 25985
		// (get) Token: 0x060155D3 RID: 87507 RVA: 0x00838B93 File Offset: 0x00836D93
		public SPFieldCollection Fields
		{
			get
			{
				return this.ItemContext.Fields;
			}
		}

		// Token: 0x17006582 RID: 25986
		// (get) Token: 0x060155D4 RID: 87508 RVA: 0x00838BA0 File Offset: 0x00836DA0
		internal ArrayList FieldControlCollection
		{
			get
			{
				return this.ItemContext.FormContext.FieldControlCollection;
			}
		}

		// Token: 0x17006583 RID: 25987
		// (get) Token: 0x060155D5 RID: 87509 RVA: 0x00838BB2 File Offset: 0x00836DB2
		// (set) Token: 0x060155D6 RID: 87510 RVA: 0x00838BBA File Offset: 0x00836DBA
		[Category("Behavior")]
		[DefaultValue("")]
		public string RibbonContextualGroupCommand
		{
			get
			{
				return this.m_contextualGroupCommand;
			}
			set
			{
				if (value == null)
				{
					value = string.Empty;
				}
				this.m_contextualGroupCommand = value;
				this.ViewState["RibbonContextualGroupCommand"] = value;
			}
		}

		// Token: 0x17006584 RID: 25988
		// (get) Token: 0x060155D7 RID: 87511 RVA: 0x00838BDE File Offset: 0x00836DDE
		// (set) Token: 0x060155D8 RID: 87512 RVA: 0x00838BE6 File Offset: 0x00836DE6
		[Category("Behavior")]
		[DefaultValue("")]
		public string RibbonTabCommand
		{
			get
			{
				return this.m_tabCommand;
			}
			set
			{
				if (value == null)
				{
					value = string.Empty;
				}
				this.m_tabCommand = value;
				this.ViewState["RibbonTabCommand"] = value;
			}
		}

		// Token: 0x17006585 RID: 25989
		// (get) Token: 0x060155D9 RID: 87513 RVA: 0x00838C0A File Offset: 0x00836E0A
		// (set) Token: 0x060155DA RID: 87514 RVA: 0x00838C12 File Offset: 0x00836E12
		[DefaultValue("")]
		[Category("Behavior")]
		public string RibbonGroupCommand
		{
			get
			{
				return this.m_groupCommand;
			}
			set
			{
				if (value == null)
				{
					value = string.Empty;
				}
				this.m_groupCommand = value;
				this.ViewState["RibbonGroupCommand"] = value;
			}
		}

		// Token: 0x17006586 RID: 25990
		// (get) Token: 0x060155DB RID: 87515 RVA: 0x00838C36 File Offset: 0x00836E36
		// (set) Token: 0x060155DC RID: 87516 RVA: 0x00838C3E File Offset: 0x00836E3E
		[DefaultValue("")]
		[Category("Behavior")]
		public virtual string RibbonCommand
		{
			get
			{
				return this.m_command;
			}
			set
			{
				if (value == null)
				{
					value = string.Empty;
				}
				this.m_command = value;
				this.ViewState["RibbonCommand"] = value;
			}
		}

		// Token: 0x17006587 RID: 25991
		// (get) Token: 0x060155DD RID: 87517 RVA: 0x00838C64 File Offset: 0x00836E64
		internal bool ShouldDisableFormButton
		{
			get
			{
				SPWebPartManager spwebPartManager = WebPartManager.GetCurrentWebPartManager(this.Page) as SPWebPartManager;
				return spwebPartManager != null && spwebPartManager.DisplayMode != WebPartManager.BrowseDisplayMode && (this.ControlMode == SPControlMode.Edit || this.ControlMode == SPControlMode.New || this.ControlMode == SPControlMode.Display) && this.ItemContext.ItemId == 0;
			}
		}

		// Token: 0x17006588 RID: 25992
		// (get) Token: 0x060155DE RID: 87518 RVA: 0x00838CBD File Offset: 0x00836EBD
		protected ListFormWebPart ListFormWP
		{
			get
			{
				if (this.m_lfwp == null && this.ItemContext != null && this.ItemContext.FormContext != null)
				{
					this.m_lfwp = this.ItemContext.FormContext.ListFormWP;
				}
				return this.m_lfwp;
			}
		}

		// Token: 0x17006589 RID: 25993
		// (get) Token: 0x060155DF RID: 87519 RVA: 0x00838CF8 File Offset: 0x00836EF8
		internal ClientFormManager ClientFormManager
		{
			get
			{
				if (this.m_clientFormManager == null && this.ItemContext != null && this.ItemContext.FormContext != null)
				{
					this.m_clientFormManager = this.ItemContext.FormContext.ClientFormManager;
				}
				return this.m_clientFormManager;
			}
		}

		// Token: 0x1700658A RID: 25994
		// (get) Token: 0x060155E0 RID: 87520 RVA: 0x00838D33 File Offset: 0x00836F33
		protected bool IsClientRenderedForm
		{
			get
			{
				return this.ItemContext != null && this.ItemContext.FormContext != null && this.ItemContext.FormContext.IsClientRenderedForm;
			}
		}

		// Token: 0x1700658B RID: 25995
		// (get) Token: 0x060155E1 RID: 87521 RVA: 0x00838D5C File Offset: 0x00836F5C
		// (set) Token: 0x060155E2 RID: 87522 RVA: 0x00838D64 File Offset: 0x00836F64
		public virtual bool ComponentRequiresPostback
		{
			get
			{
				return this.m_requiredPostback;
			}
			set
			{
				this.m_requiredPostback = value;
			}
		}

		// Token: 0x060155E3 RID: 87523 RVA: 0x00838D70 File Offset: 0x00836F70
		[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
		protected override void OnPreRender(EventArgs e)
		{
			base.OnPreRender(e);
			if (this.ControlMode != SPControlMode.Display)
			{
				ScriptLink.Register(this, this.Page, "form.js", SPUtility.ContextCompatibilityLevel < 15);
			}
			if ((this.ControlMode == SPControlMode.Edit || this.ControlMode == SPControlMode.New) && this.ComponentRequiresPostback && this.ClientFormManager != null)
			{
				this.ClientFormManager.FormControlRequiringPostback = true;
			}
		}

		// Token: 0x0400DDCC RID: 56780
		private FormControlHelper m_helper;

		// Token: 0x0400DDCD RID: 56781
		private string m_contextualGroupCommand;

		// Token: 0x0400DDCE RID: 56782
		private string m_tabCommand;

		// Token: 0x0400DDCF RID: 56783
		private string m_groupCommand;

		// Token: 0x0400DDD0 RID: 56784
		private string m_command;

		// Token: 0x0400DDD1 RID: 56785
		private ListFormWebPart m_lfwp;

		// Token: 0x0400DDD2 RID: 56786
		private ClientFormManager m_clientFormManager;

		// Token: 0x0400DDD3 RID: 56787
		private bool m_requiredPostback = true;
	}
}
