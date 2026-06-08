using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Security.Permissions;
using System.Web;
using System.Web.UI;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.WebControls
{
	// Token: 0x020023C6 RID: 9158
	[ParseChildren(true)]
	[Designer(typeof(UserControlContainerDesigner))]
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
	[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
	[AspNetHostingPermission(SecurityAction.InheritanceDemand, Level = AspNetHostingPermissionLevel.Minimal)]
	public sealed class DelegateControl : SPControl
	{
		// Token: 0x17006BD7 RID: 27607
		// (get) Token: 0x06016808 RID: 92168 RVA: 0x0089BDA1 File Offset: 0x00899FA1
		// (set) Token: 0x06016809 RID: 92169 RVA: 0x0089BDA9 File Offset: 0x00899FA9
		public string Scope
		{
			get
			{
				return this.m_sScope;
			}
			set
			{
				this.m_sScope = value;
			}
		}

		// Token: 0x17006BD8 RID: 27608
		// (get) Token: 0x0601680A RID: 92170 RVA: 0x0089BDB2 File Offset: 0x00899FB2
		// (set) Token: 0x0601680B RID: 92171 RVA: 0x0089BDBA File Offset: 0x00899FBA
		public string ControlId
		{
			get
			{
				return this.m_sControlId;
			}
			set
			{
				this.m_sControlId = value;
			}
		}

		// Token: 0x17006BD9 RID: 27609
		// (get) Token: 0x0601680C RID: 92172 RVA: 0x0089BDC3 File Offset: 0x00899FC3
		// (set) Token: 0x0601680D RID: 92173 RVA: 0x0089BDCB File Offset: 0x00899FCB
		public bool AllowMultipleControls
		{
			get
			{
				return this.m_fAllowMultipleControls;
			}
			set
			{
				this.m_fAllowMultipleControls = value;
			}
		}

		// Token: 0x17006BDA RID: 27610
		// (get) Token: 0x0601680E RID: 92174 RVA: 0x0089BDD4 File Offset: 0x00899FD4
		// (set) Token: 0x0601680F RID: 92175 RVA: 0x0089BDDC File Offset: 0x00899FDC
		public string PrefixHtml
		{
			get
			{
				return this.m_prefixHtml;
			}
			set
			{
				this.m_prefixHtml = value;
			}
		}

		// Token: 0x17006BDB RID: 27611
		// (get) Token: 0x06016810 RID: 92176 RVA: 0x0089BDE5 File Offset: 0x00899FE5
		// (set) Token: 0x06016811 RID: 92177 RVA: 0x0089BDED File Offset: 0x00899FED
		public string SuffixHtml
		{
			get
			{
				return this.m_suffixHtml;
			}
			set
			{
				this.m_suffixHtml = value;
			}
		}

		// Token: 0x17006BDC RID: 27612
		// (get) Token: 0x06016812 RID: 92178 RVA: 0x0089BDF6 File Offset: 0x00899FF6
		// (set) Token: 0x06016813 RID: 92179 RVA: 0x0089BDFE File Offset: 0x00899FFE
		[PersistenceMode(PersistenceMode.InnerProperty)]
		[TemplateInstance(TemplateInstance.Single)]
		[TemplateContainer(typeof(UserControl))]
		public ITemplate Template_Controls
		{
			get
			{
				return this.m_Template_Controls;
			}
			set
			{
				this.m_Template_Controls = value;
			}
		}

		// Token: 0x06016814 RID: 92180 RVA: 0x0089BE08 File Offset: 0x0089A008
		[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
		protected override void OnInit(EventArgs e)
		{
			DeltaPage deltaPage = this.Page as DeltaPage;
			if (!DeltaPage.IsStartPage && (deltaPage == null || !deltaPage.IsClientRender))
			{
				this.EnsureChildControls();
				base.OnInit(e);
				return;
			}
			this.Controls.Clear();
		}

		// Token: 0x06016815 RID: 92181 RVA: 0x0089BE4C File Offset: 0x0089A04C
		[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
		protected override void CreateChildControls()
		{
			this.CreateChildControlsInternal();
		}

		// Token: 0x06016816 RID: 92182 RVA: 0x0089BE54 File Offset: 0x0089A054
		internal void CreateChildControlsInternal()
		{
			SPElementProvider availableProvider = SPElementProvider.GetAvailableProvider();
			SPWeb contextWeb = SPControl.GetContextWeb(HttpContext.Current);
			if (contextWeb == null)
			{
				ULS.SendTraceTag(946892661U, ULSCat.msoulscat_WSS_WebControls, ULSTraceLevel.High, "DelegateControl: No context web available. Skipping child control creation.");
				return;
			}
			this.CreateChildControlsInternal(contextWeb, availableProvider);
		}

		// Token: 0x06016817 RID: 92183 RVA: 0x0089BE94 File Offset: 0x0089A094
		internal void CreateChildControlsInternal(SPWeb web)
		{
			if (web == null)
			{
				ULS.SendTraceTag(6568065U, ULSCat.msoulscat_WSS_WebControls, ULSTraceLevel.High, "DelegateControl: No web available. Skipping child control creation.");
				return;
			}
			SPElementProvider spelementProvider = new SPElementProvider();
			this.CreateChildControlsInternal(web, spelementProvider);
		}

		// Token: 0x06016818 RID: 92184 RVA: 0x0089BECC File Offset: 0x0089A0CC
		private void CreateChildControlsInternal(SPWeb web, SPElementProvider elempvdr)
		{
			bool flag = false;
			if (this.AllowMultipleControls)
			{
				List<SPControlElement> list = elempvdr.QueryForControlElements(web, this.Scope, this.ControlId);
				if (!((list != null) & (list.Count > 0)))
				{
					goto IL_00BC;
				}
				flag = true;
				this.Controls.Clear();
				using (List<SPControlElement>.Enumerator enumerator = list.GetEnumerator())
				{
					while (enumerator.MoveNext())
					{
						SPControlElement spcontrolElement = enumerator.Current;
						Control control = this.BuildCustomControlResilient(spcontrolElement, web);
						if (control != null)
						{
							this.AddControlResilient(control);
						}
					}
					goto IL_00BC;
				}
			}
			SPControlElement spcontrolElement2 = elempvdr.QueryForTopControlElement(web, this.Scope, this.ControlId);
			if (spcontrolElement2 != null)
			{
				flag = true;
				this.Controls.Clear();
				Control control2 = this.BuildCustomControlResilient(spcontrolElement2, web);
				if (control2 != null)
				{
					this.AddControlResilient(control2);
				}
			}
			IL_00BC:
			if (!flag && this.Template_Controls != null)
			{
				this.Template_Controls.InstantiateIn(this);
			}
		}

		// Token: 0x06016819 RID: 92185 RVA: 0x0089BFBC File Offset: 0x0089A1BC
		[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
		protected override void Render(HtmlTextWriter htmltwOutput)
		{
			if (this.HasControls())
			{
				if (!string.IsNullOrEmpty(this.PrefixHtml))
				{
					htmltwOutput.Write(this.PrefixHtml);
				}
				this.RenderChildren(htmltwOutput);
				if (!string.IsNullOrEmpty(this.SuffixHtml))
				{
					htmltwOutput.Write(this.SuffixHtml);
				}
			}
		}

		// Token: 0x0601681A RID: 92186 RVA: 0x0089C00A File Offset: 0x0089A20A
		[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
		protected override void RenderChildren(HtmlTextWriter htmltwOutput)
		{
			this.RenderChildrenResilient(htmltwOutput);
		}

		// Token: 0x0601681B RID: 92187 RVA: 0x0089C014 File Offset: 0x0089A214
		internal void AddControlResilient(Control ctl)
		{
			try
			{
				this.Controls.Add(ctl);
			}
			catch (Exception ex)
			{
				ULS.SendTraceTag(947088433U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.High, "DelegateControl: Exception thrown while adding control '{0}': {1}", new object[]
				{
					ctl.ToString(),
					ex
				});
				try
				{
					this.Controls.Remove(ctl);
				}
				catch
				{
				}
			}
		}

		// Token: 0x0601681C RID: 92188 RVA: 0x0089C08C File Offset: 0x0089A28C
		internal void RenderChildrenResilient(HtmlTextWriter htmltwOutput)
		{
			if (this.HasControls())
			{
				foreach (object obj in this.Controls)
				{
					Control control = (Control)obj;
					try
					{
						control.RenderControl(htmltwOutput);
					}
					catch (Exception ex)
					{
						ULS.SendTraceTag(947088434U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.High, "DelegateControl: Exception thrown while rendering child control '{0}': {1}", new object[]
						{
							control.ToString(),
							ex
						});
					}
				}
			}
		}

		// Token: 0x0601681D RID: 92189 RVA: 0x0089C12C File Offset: 0x0089A32C
		internal Control BuildCustomControlResilient(SPControlElement ctlelemDefinition, SPWeb web)
		{
			Control control = null;
			try
			{
				control = ctlelemDefinition.BuildCustomControl(this.Page, web);
			}
			catch (Exception ex)
			{
				ULS.SendTraceTag(947088435U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.High, "DelegateControl: Exception thrown while building custom control '{0}': {1}", new object[]
				{
					ctlelemDefinition.ToString(),
					ex
				});
			}
			return control;
		}

		// Token: 0x0601681E RID: 92190 RVA: 0x0089C18C File Offset: 0x0089A38C
		internal void CallFormInitForChildren(object objOfInterest)
		{
			if (objOfInterest == null)
			{
				return;
			}
			try
			{
				foreach (object obj in this.Controls)
				{
					Control control = (Control)obj;
					IFormDelegateControlSource formDelegateControlSource = control as IFormDelegateControlSource;
					if (formDelegateControlSource != null)
					{
						formDelegateControlSource.OnFormInit(objOfInterest);
					}
				}
			}
			catch (Exception ex)
			{
				ULS.SendTraceTag(959852897U, ULSCat.msoulscat_WSS_WebControls, ULSTraceLevel.High, "DelegateControl: Exception thrown in OnFormInit() method of child control for ControlId='{0}'. Exception: {1}", new object[] { this.ControlId, ex });
				throw;
			}
		}

		// Token: 0x0601681F RID: 92191 RVA: 0x0089C238 File Offset: 0x0089A438
		internal void CallFormSaveForChildren(object objOfInterest)
		{
			if (objOfInterest == null)
			{
				return;
			}
			SPSite spsite = objOfInterest as SPSite;
			bool flag = false;
			try
			{
				if (spsite != null && this.UseAdminMode)
				{
					flag = spsite.AdministratorOperationMode;
					spsite.AdministratorOperationMode = true;
				}
				foreach (object obj in this.Controls)
				{
					Control control = (Control)obj;
					IFormDelegateControlSource formDelegateControlSource = control as IFormDelegateControlSource;
					if (formDelegateControlSource != null)
					{
						formDelegateControlSource.OnFormSave(objOfInterest);
					}
				}
			}
			catch (Exception ex)
			{
				ULS.SendTraceTag(959852898U, ULSCat.msoulscat_WSS_WebControls, ULSTraceLevel.High, "DelegateControl: Exception thrown in OnFormSave() method of child control for ControlId='{0}'. Exception: {1}", new object[] { this.ControlId, ex });
				throw;
			}
			finally
			{
				if (spsite != null && this.UseAdminMode)
				{
					spsite.AdministratorOperationMode = flag;
				}
			}
		}

		// Token: 0x17006BDD RID: 27613
		// (get) Token: 0x06016820 RID: 92192 RVA: 0x0089C32C File Offset: 0x0089A52C
		// (set) Token: 0x06016821 RID: 92193 RVA: 0x0089C334 File Offset: 0x0089A534
		internal bool UseAdminMode
		{
			get
			{
				return this.m_fUseAdminMode;
			}
			set
			{
				this.m_fUseAdminMode = value;
			}
		}

		// Token: 0x0400E64A RID: 58954
		private string m_prefixHtml;

		// Token: 0x0400E64B RID: 58955
		private string m_suffixHtml;

		// Token: 0x0400E64C RID: 58956
		private ITemplate m_Template_Controls;

		// Token: 0x0400E64D RID: 58957
		private string m_sScope;

		// Token: 0x0400E64E RID: 58958
		private string m_sControlId;

		// Token: 0x0400E64F RID: 58959
		private bool m_fAllowMultipleControls;

		// Token: 0x0400E650 RID: 58960
		private bool m_fUseAdminMode;
	}
}
