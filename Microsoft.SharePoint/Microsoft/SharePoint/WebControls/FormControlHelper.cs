using System;
using System.Globalization;
using System.Web;
using System.Web.UI;
using System.Web.UI.HtmlControls;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.WebControls
{
	// Token: 0x020022BE RID: 8894
	internal class FormControlHelper
	{
		// Token: 0x06015D51 RID: 89425 RVA: 0x0085D485 File Offset: 0x0085B685
		public FormControlHelper(Control c, HttpContext context)
		{
			this.m_control = c;
			this.m_context = context;
		}

		// Token: 0x170067E4 RID: 26596
		// (get) Token: 0x06015D52 RID: 89426 RVA: 0x0085D4A6 File Offset: 0x0085B6A6
		public HttpContext Context
		{
			get
			{
				return this.m_context;
			}
		}

		// Token: 0x170067E5 RID: 26597
		// (get) Token: 0x06015D53 RID: 89427 RVA: 0x0085D4B0 File Offset: 0x0085B6B0
		// (set) Token: 0x06015D54 RID: 89428 RVA: 0x0085D5CC File Offset: 0x0085B7CC
		public SPControlMode ControlMode
		{
			get
			{
				if (this.m_renderMode == SPControlMode.Invalid)
				{
					Control parentFormComponentControl = FormControlHelper.GetParentFormComponentControl(this.m_control);
					if (parentFormComponentControl != null)
					{
						if (parentFormComponentControl is FormComponent)
						{
							this.m_renderMode = ((FormComponent)parentFormComponentControl).ControlMode;
						}
						else
						{
							this.m_renderMode = ((TemplateContainer)parentFormComponentControl).ControlMode;
						}
					}
					if (this.m_renderMode == SPControlMode.Invalid)
					{
						SPContext context = SPContext.GetContext(this.Context);
						this.m_renderMode = context.FormContext.FormMode;
					}
					if (this.m_renderMode == SPControlMode.Invalid)
					{
						string value = SPRequestParameterUtility.GetValue<string>(this.Context.Request, "ControlMode");
						if (!string.IsNullOrEmpty(value))
						{
							try
							{
								this.m_renderMode = (SPControlMode)Enum.Parse(typeof(SPControlMode), value, true);
							}
							catch (ArgumentException)
							{
								this.m_renderMode = SPControlMode.Invalid;
							}
						}
					}
					if (this.m_renderMode == SPControlMode.Invalid && SPContext.Current != null && SPContext.Current.IsDesignTime)
					{
						this.m_renderMode = SPControlMode.Display;
					}
					if (this.m_renderMode == SPControlMode.Invalid)
					{
						throw new SPException(SPResource.GetString("ControlModeNotSet", new object[0]));
					}
				}
				return this.m_renderMode;
			}
			set
			{
				if (value == SPControlMode.Invalid)
				{
					throw new ArgumentException();
				}
				this.m_renderMode = value;
			}
		}

		// Token: 0x170067E6 RID: 26598
		// (get) Token: 0x06015D55 RID: 89429 RVA: 0x0085D5E0 File Offset: 0x0085B7E0
		// (set) Token: 0x06015D56 RID: 89430 RVA: 0x0085D81A File Offset: 0x0085BA1A
		public SPContext ItemContext
		{
			get
			{
				if (this.m_itemContext == null)
				{
					SPContext spcontext = null;
					Control parentFormComponentControl = FormControlHelper.GetParentFormComponentControl(this.m_control);
					if (parentFormComponentControl != null)
					{
						if (parentFormComponentControl is FormComponent)
						{
							spcontext = ((FormComponent)parentFormComponentControl).ItemContext;
						}
						else
						{
							spcontext = ((TemplateContainer)parentFormComponentControl).ItemContext;
						}
					}
					bool flag = ((this.m_itemId == null || this.m_itemId == 0) && this.m_listId == Guid.Empty) || (spcontext != null && (this.m_itemId == null || !(this.m_itemId != 0) || !(this.m_itemId != spcontext.ItemId)) && (!(this.m_listId != Guid.Empty) || !(this.m_listId != spcontext.ListId)));
					if (flag)
					{
						if (spcontext != null)
						{
							this.m_itemContext = spcontext;
							if (this.m_renderMode == SPControlMode.Invalid && !this.m_itemContext.FormContext.IsMixedModeForm)
							{
								this.m_renderMode = this.m_itemContext.FormContext.FormMode;
							}
						}
						else
						{
							this.m_itemContext = SPContext.GetContext(this.Context);
						}
					}
					else
					{
						int num = ((this.m_itemId != null) ? this.m_itemId.Value : 0);
						if (num == 0 && this.ControlMode != SPControlMode.New && spcontext != null)
						{
							num = spcontext.ItemId;
							this.m_itemId = new int?(num);
						}
						if (this.m_listId == Guid.Empty && spcontext != null)
						{
							this.m_listId = spcontext.ListId;
						}
						HttpContext context = this.Context;
						SPWeb contextWeb = SPControl.GetContextWeb(context);
						if (num == 0)
						{
							this.m_itemContext = SPContext.GetContext(context, this.m_strItemId, this.m_listId, contextWeb);
						}
						else
						{
							this.m_itemContext = SPContext.GetContext(context, num, this.m_listId, contextWeb);
						}
					}
					this.m_itemContext.FormContext.FormMode = this.ControlMode;
				}
				return this.m_itemContext;
			}
			set
			{
				this.m_itemContext = value;
			}
		}

		// Token: 0x170067E7 RID: 26599
		// (get) Token: 0x06015D57 RID: 89431 RVA: 0x0085D823 File Offset: 0x0085BA23
		// (set) Token: 0x06015D58 RID: 89432 RVA: 0x0085D84E File Offset: 0x0085BA4E
		public Guid ListId
		{
			get
			{
				if (this.m_listId == Guid.Empty)
				{
					this.m_listId = this.ItemContext.ListId;
				}
				return this.m_listId;
			}
			set
			{
				this.m_listId = value;
			}
		}

		// Token: 0x170067E8 RID: 26600
		// (get) Token: 0x06015D59 RID: 89433 RVA: 0x0085D858 File Offset: 0x0085BA58
		// (set) Token: 0x06015D5A RID: 89434 RVA: 0x0085D8DF File Offset: 0x0085BADF
		public int ItemId
		{
			get
			{
				if (this.m_itemId == null)
				{
					if (this.ControlMode == SPControlMode.New)
					{
						this.ItemId = 0;
					}
					else if (this.m_strItemId != null)
					{
						int num;
						bool flag = int.TryParse(this.m_strItemId, out num);
						if (flag)
						{
							this.ItemId = num;
						}
						else
						{
							this.ItemId = 0;
						}
					}
					else
					{
						this.ItemId = this.ItemContext.ItemId;
					}
					if (this.m_itemId == null)
					{
						this.ItemId = 0;
					}
				}
				return this.m_itemId.Value;
			}
			set
			{
				this.m_itemId = new int?(value);
				this.m_strItemId = null;
			}
		}

		// Token: 0x170067E9 RID: 26601
		// (get) Token: 0x06015D5B RID: 89435 RVA: 0x0085D8F4 File Offset: 0x0085BAF4
		// (set) Token: 0x06015D5C RID: 89436 RVA: 0x0085D927 File Offset: 0x0085BB27
		public string ItemIdAsString
		{
			get
			{
				if (this.m_strItemId == null)
				{
					int itemId = this.ItemId;
					this.m_strItemId = Convert.ToString(itemId, CultureInfo.InvariantCulture);
				}
				return this.m_strItemId;
			}
			set
			{
				this.m_strItemId = value;
				this.m_itemId = null;
			}
		}

		// Token: 0x170067EA RID: 26602
		// (get) Token: 0x06015D5D RID: 89437 RVA: 0x0085D93C File Offset: 0x0085BB3C
		// (set) Token: 0x06015D5E RID: 89438 RVA: 0x0085D96B File Offset: 0x0085BB6B
		public string RecurrenceID
		{
			get
			{
				if (this.ControlMode != SPControlMode.New && string.IsNullOrEmpty(this.m_instanceItemId))
				{
					this.m_instanceItemId = this.ItemContext.RecurrenceID;
				}
				return this.m_instanceItemId;
			}
			set
			{
				this.m_instanceItemId = value;
			}
		}

		// Token: 0x06015D5F RID: 89439 RVA: 0x0085D974 File Offset: 0x0085BB74
		internal static Control GetParentFormComponentControl(Control control)
		{
			Control control2 = control.Parent;
			while (control2 != null && !(control2 is HtmlForm))
			{
				if (control2 is FormComponent || control2 is TemplateContainer)
				{
					return control2;
				}
				control2 = control2.Parent;
			}
			return null;
		}

		// Token: 0x0400E07D RID: 57469
		private Control m_control;

		// Token: 0x0400E07E RID: 57470
		private HttpContext m_context;

		// Token: 0x0400E07F RID: 57471
		private SPControlMode m_renderMode;

		// Token: 0x0400E080 RID: 57472
		private SPContext m_itemContext;

		// Token: 0x0400E081 RID: 57473
		private Guid m_listId = Guid.Empty;

		// Token: 0x0400E082 RID: 57474
		private int? m_itemId;

		// Token: 0x0400E083 RID: 57475
		private string m_strItemId;

		// Token: 0x0400E084 RID: 57476
		private string m_instanceItemId;
	}
}
