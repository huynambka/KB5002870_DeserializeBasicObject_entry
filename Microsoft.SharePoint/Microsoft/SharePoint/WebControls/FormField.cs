using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Security.Permissions;
using System.Text;
using System.Web;
using System.Web.Script.Serialization;
using System.Web.UI;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;
using Microsoft.SharePoint.WebPartPages;

namespace Microsoft.SharePoint.WebControls
{
	// Token: 0x0200226F RID: 8815
	[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
	[AspNetHostingPermission(SecurityAction.InheritanceDemand, Level = AspNetHostingPermissionLevel.Minimal)]
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
	public class FormField : BaseFieldControl
	{
		// Token: 0x1400004E RID: 78
		// (add) Token: 0x060159C4 RID: 88516 RVA: 0x0084B4CC File Offset: 0x008496CC
		// (remove) Token: 0x060159C5 RID: 88517 RVA: 0x0084B4DF File Offset: 0x008496DF
		public event EventHandler ValueChanged
		{
			add
			{
				base.Events.AddHandler(FormField.EventValueChanged, value);
			}
			remove
			{
				base.Events.RemoveHandler(FormField.EventValueChanged, value);
			}
		}

		// Token: 0x170066AD RID: 26285
		// (get) Token: 0x060159C6 RID: 88518 RVA: 0x0084B4F2 File Offset: 0x008496F2
		public EventHandler ValueChangedHandler
		{
			get
			{
				return (EventHandler)base.Events[FormField.EventValueChanged];
			}
		}

		// Token: 0x060159C7 RID: 88519 RVA: 0x0084B50C File Offset: 0x0084970C
		protected internal void OnValueChanged(EventArgs e)
		{
			EventHandler eventHandler = (EventHandler)base.Events[FormField.EventValueChanged];
			if (eventHandler != null)
			{
				eventHandler(this, e);
			}
		}

		// Token: 0x060159C8 RID: 88520 RVA: 0x0084B53A File Offset: 0x0084973A
		protected override void RegisterFieldControl()
		{
		}

		// Token: 0x170066AE RID: 26286
		// (get) Token: 0x060159C9 RID: 88521 RVA: 0x0084B53C File Offset: 0x0084973C
		internal BaseFieldControl ChildControl
		{
			get
			{
				this.EnsureChildControls();
				return this.m_childControl;
			}
		}

		// Token: 0x170066AF RID: 26287
		// (get) Token: 0x060159CA RID: 88522 RVA: 0x0084B54A File Offset: 0x0084974A
		// (set) Token: 0x060159CB RID: 88523 RVA: 0x0084B567 File Offset: 0x00849767
		public override object Value
		{
			get
			{
				this.EnsureChildControls();
				if (this.m_childControl == null)
				{
					return null;
				}
				return this.m_childControl.Value;
			}
			set
			{
				this.EnsureChildControls();
				if (this.m_childControl != null)
				{
					this.m_childControl.Value = value;
				}
			}
		}

		// Token: 0x170066B0 RID: 26288
		// (get) Token: 0x060159CC RID: 88524 RVA: 0x0084B583 File Offset: 0x00849783
		internal override bool WpcmEnabled
		{
			get
			{
				return this.ChildControl.WpcmEnabled;
			}
		}

		// Token: 0x170066B1 RID: 26289
		// (get) Token: 0x060159CD RID: 88525 RVA: 0x0084B590 File Offset: 0x00849790
		public override bool ComponentRequiresPostback
		{
			get
			{
				return false;
			}
		}

		// Token: 0x060159CE RID: 88526 RVA: 0x0084B593 File Offset: 0x00849793
		public override void UpdateFieldValueInItem()
		{
		}

		// Token: 0x060159CF RID: 88527 RVA: 0x0084B598 File Offset: 0x00849798
		[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
		public override void Focus()
		{
			if (!this.m_registeredForClientRender)
			{
				this.EnsureChildControls();
				if (this.m_childControl != null)
				{
					this.m_childControl.Focus();
					return;
				}
			}
			else if (base.ItemContext != null && base.ItemContext.FormContext != null && this.Field != null)
			{
				base.ItemContext.FormContext.CSRFormInitialFocusFieldName = this.Field.InternalName;
			}
		}

		// Token: 0x060159D0 RID: 88528 RVA: 0x0084B600 File Offset: 0x00849800
		[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
		protected override void OnInit(EventArgs e)
		{
			this.m_listFormWP = base.ListFormWP;
			this.m_clientManager = base.ClientFormManager;
			if (this.Visible && this.m_clientManager != null && this.Field != null && this.Field.HasClientFieldTemplate)
			{
				this.m_registeredForClientRender = true;
				this.m_clientManager.RegisterFormField(this.Field, base.ControlMode);
			}
			base.OnInit(e);
		}

		// Token: 0x060159D1 RID: 88529 RVA: 0x0084B670 File Offset: 0x00849870
		[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
		protected override void Render(HtmlTextWriter output)
		{
			if (base.IsFieldValueCached || base.HasPrecomputedHtml)
			{
				base.Render(output);
				return;
			}
			if (this.m_registeredForClientRender)
			{
				JavaScriptSerializer javaScriptSerializer = new JavaScriptSerializer();
				Dictionary<string, object> dictionary = new Dictionary<string, object>();
				dictionary["mode"] = base.ControlMode;
				dictionary["source"] = this.Field.InternalName;
				string text = SPHttpUtility.HtmlEncode(javaScriptSerializer.Serialize(dictionary));
				string text2 = this.m_listFormWP.Qualifier + this.m_listFormWP.ListId + this.Field.InternalName;
				StringBuilder stringBuilder = new StringBuilder();
				stringBuilder.Append("<span id='");
				stringBuilder.Append(SPHttpUtility.HtmlEncode(text2));
				stringBuilder.Append("' data-sp-control='SPField");
				stringBuilder.Append(SPHttpUtility.HtmlEncode(this.Field.TypeAsString));
				stringBuilder.Append("' data-sp-options='");
				stringBuilder.Append(text);
				stringBuilder.Append("'></span>");
				output.WriteLine(stringBuilder.ToString());
				return;
			}
			HtmlTextWriter htmlTextWriter = output;
			StringBuilder stringBuilder2 = new StringBuilder();
			bool flag = false;
			if (SPContext.Current.FieldControlCacheSetCallback != null)
			{
				flag = true;
				TextWriter textWriter = new StringWriter(stringBuilder2, CultureInfo.InvariantCulture);
				htmlTextWriter = new HtmlTextWriter(textWriter);
			}
			this.RenderChildren(htmlTextWriter);
			if (flag)
			{
				string text3 = stringBuilder2.ToString();
				if (base.CanCacheRenderedFieldValue)
				{
					SPContext.Current.FieldControlCacheSetCallback(this.UniqueID, text3);
				}
				output.Write(text3);
			}
		}

		// Token: 0x060159D2 RID: 88530 RVA: 0x0084B7F8 File Offset: 0x008499F8
		[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
		protected override void CreateChildControls()
		{
			this.Controls.Clear();
			if (base.IsFieldValueCached || this.Field == null || base.HasPrecomputedHtml)
			{
				return;
			}
			if (this.m_listFormWP != null && this.m_listFormWP.Hidden)
			{
				this.Visible = false;
				return;
			}
			if (this.m_registeredForClientRender)
			{
				return;
			}
			if (this.m_childControl == null)
			{
				try
				{
					this.m_childControl = this.Field.FieldRenderingControl;
					if (this.m_childControl == null)
					{
						return;
					}
					this.Controls.Add(this.m_childControl);
				}
				catch (UnauthorizedAccessException)
				{
					throw;
				}
				catch (Exception ex)
				{
					ULS.SendTraceTag(959473786U, ULSCat.msoulscat_WSS_WebControls, ULSTraceLevel.Verbose, "FormField Control: Exception thrown while adding child control for field '{0}': of field type {1}. \n{2}\n{3}", new object[]
					{
						this.Field.Title,
						this.Field.FieldTypeDefinition.TypeDisplayName,
						ex.Message,
						ex.ToString()
					});
					if (this.m_childControl != null)
					{
						try
						{
							this.Controls.Remove(this.m_childControl);
						}
						catch
						{
						}
					}
					this.m_childControl = null;
					this.Visible = false;
					return;
				}
			}
			this.m_childControl.ControlMode = base.ControlMode;
			if (base.TemplateName != null)
			{
				this.m_childControl.TemplateName = base.TemplateName;
			}
			if (base.Template != null)
			{
				this.m_childControl.Template = base.Template;
			}
			if (base.AlternateTemplateName != null)
			{
				this.m_childControl.AlternateTemplateName = base.AlternateTemplateName;
			}
			if (base.AlternateTemplate != null)
			{
				this.m_childControl.AlternateTemplate = base.AlternateTemplate;
			}
			if (this.DisplayTemplateName != null)
			{
				this.m_childControl.DisplayTemplateName = this.DisplayTemplateName;
			}
			if (base.DisplayTemplate != null)
			{
				this.m_childControl.DisplayTemplate = base.DisplayTemplate;
			}
			if (!string.IsNullOrEmpty(this.InputFieldLabel))
			{
				this.m_childControl.InputFieldLabel = this.InputFieldLabel;
			}
			if (this.DisplaySize > 0)
			{
				this.m_childControl.DisplaySize = this.DisplaySize;
			}
		}

		// Token: 0x0400DF50 RID: 57168
		private bool m_registeredForClientRender;

		// Token: 0x0400DF51 RID: 57169
		private ListFormWebPart m_listFormWP;

		// Token: 0x0400DF52 RID: 57170
		private ClientFormManager m_clientManager;

		// Token: 0x0400DF53 RID: 57171
		private BaseFieldControl m_childControl;

		// Token: 0x0400DF54 RID: 57172
		private static readonly object EventValueChanged = new object();
	}
}
