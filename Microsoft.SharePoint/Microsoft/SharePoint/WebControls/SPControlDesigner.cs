using System;
using System.ComponentModel;
using System.ComponentModel.Design;
using System.Security.Permissions;
using System.Web.UI;
using System.Web.UI.Design;
using Microsoft.SharePoint.Internal;

namespace Microsoft.SharePoint.WebControls
{
	// Token: 0x02002260 RID: 8800
	[PermissionSet(SecurityAction.LinkDemand, Name = "FullTrust")]
	public sealed class SPControlDesigner : ControlDesigner
	{
		// Token: 0x060158A5 RID: 88229 RVA: 0x00844E40 File Offset: 0x00843040
		[PermissionSet(SecurityAction.Demand, Name = "FullTrust")]
		public override void Initialize(IComponent component)
		{
			base.Initialize(component);
			IDesignerHost designerHost = component.Site.GetService(typeof(IDesignerHost)) as IDesignerHost;
			if (designerHost != null)
			{
				WebFormsRootDesigner webFormsRootDesigner = designerHost.GetDesigner(designerHost.RootComponent) as WebFormsRootDesigner;
				if (webFormsRootDesigner != null)
				{
					webFormsRootDesigner.LoadComplete += this.OnLoadComplete;
				}
			}
		}

		// Token: 0x1700664A RID: 26186
		// (get) Token: 0x060158A6 RID: 88230 RVA: 0x00844E99 File Offset: 0x00843099
		[Obsolete("We could use SetViewFlag instead")]
		public override bool DesignTimeHtmlRequiresLoadComplete
		{
			[PermissionSet(SecurityAction.Demand, Name = "FullTrust")]
			get
			{
				return true;
			}
		}

		// Token: 0x060158A7 RID: 88231 RVA: 0x00844E9C File Offset: 0x0084309C
		internal static PropertyDescriptor GetComplexProperty(object target, string propName, out object realTarget)
		{
			realTarget = null;
			string[] array = propName.Split(new char[] { '.' });
			PropertyDescriptor propertyDescriptor = null;
			string[] array2 = array;
			int i = 0;
			while (i < array2.Length)
			{
				string text = array2[i];
				PropertyDescriptor propertyDescriptor2;
				if (string.IsNullOrEmpty(text))
				{
					propertyDescriptor2 = null;
				}
				else
				{
					propertyDescriptor = TypeDescriptor.GetProperties(target)[text];
					if (propertyDescriptor != null)
					{
						realTarget = target;
						target = propertyDescriptor.GetValue(target);
						i++;
						continue;
					}
					propertyDescriptor2 = null;
				}
				return propertyDescriptor2;
			}
			return propertyDescriptor;
		}

		// Token: 0x060158A8 RID: 88232 RVA: 0x00844F10 File Offset: 0x00843110
		internal void SetOnDesignerLoad(Control ctl, EventArgs e)
		{
			IDesignerEventAccessor designerEventAccessor = ctl as IDesignerEventAccessor;
			if (designerEventAccessor != null)
			{
				designerEventAccessor.OnDesignerLoad(e);
			}
			foreach (object obj in ctl.Controls)
			{
				Control control = (Control)obj;
				this.SetOnDesignerLoad(control, e);
			}
		}

		// Token: 0x060158A9 RID: 88233 RVA: 0x00844F7C File Offset: 0x0084317C
		internal void SetOnDesignerPreRender(Control ctl)
		{
			IDesignerEventAccessor designerEventAccessor = ctl as IDesignerEventAccessor;
			if (designerEventAccessor != null)
			{
				designerEventAccessor.OnDesignerPreRender(EventArgs.Empty);
			}
			foreach (object obj in ctl.Controls)
			{
				Control control = (Control)obj;
				this.SetOnDesignerPreRender(control);
			}
		}

		// Token: 0x060158AA RID: 88234 RVA: 0x00844FEC File Offset: 0x008431EC
		internal void SetChildrenExpressionBinding()
		{
			Control control = base.Component as Control;
			if (control == null)
			{
				return;
			}
			foreach (object obj in control.Controls)
			{
				Control control2 = (Control)obj;
				IExpressionsAccessor expressionsAccessor = control2;
				foreach (object obj2 in expressionsAccessor.Expressions)
				{
					ExpressionBinding expressionBinding = (ExpressionBinding)obj2;
					if (!expressionBinding.Generated)
					{
						string propertyName = expressionBinding.PropertyName;
						object obj3;
						PropertyDescriptor complexProperty = SPControlDesigner.GetComplexProperty(control2, propertyName, out obj3);
						if (complexProperty != null)
						{
							try
							{
								ExpressionEditor expressionEditor = ExpressionEditor.GetExpressionEditor(expressionBinding.ExpressionPrefix, base.Component.Site);
								if (expressionEditor != null)
								{
									object parsedExpressionData = expressionBinding.ParsedExpressionData;
									if (parsedExpressionData != null)
									{
										object obj4 = expressionEditor.EvaluateExpression(expressionBinding.Expression, parsedExpressionData, complexProperty.PropertyType, base.Component.Site);
										if (obj4 != null)
										{
											if (obj4 is string)
											{
												TypeConverter converter = complexProperty.Converter;
												if (converter != null && converter.CanConvertFrom(typeof(string)))
												{
													obj4 = converter.ConvertFromInvariantString((string)obj4);
												}
											}
											complexProperty.SetValue(obj3, obj4);
										}
										else
										{
											complexProperty.SetValue(obj3, SPResource.GetString(expressionBinding.Expression, new object[0]));
										}
									}
								}
								else
								{
									complexProperty.SetValue(obj3, SPResource.GetString(expressionBinding.Expression, new object[0]));
								}
							}
							catch
							{
							}
						}
					}
				}
			}
		}

		// Token: 0x060158AB RID: 88235 RVA: 0x008451DC File Offset: 0x008433DC
		public void OnLoadComplete(object sender, EventArgs e)
		{
			Control control = base.Component as Control;
			if (control == null)
			{
				return;
			}
			this.SetOnDesignerLoad(control, e);
			this.SetChildrenExpressionBinding();
		}

		// Token: 0x060158AC RID: 88236 RVA: 0x00845208 File Offset: 0x00843408
		[PermissionSet(SecurityAction.Demand, Name = "FullTrust")]
		public override string GetDesignTimeHtml()
		{
			if (!SPKillSwitch.IsActivated(UserControlContainerDesigner.ReturnEmptyDesignTimeHtmlKillSwitch, "03/10/2018", "ReturnEmptyDesignTimeHtmlKillSwitch"))
			{
				return string.Empty;
			}
			if (!this._isPreRendered)
			{
				Control control = base.Component as Control;
				if (control != null)
				{
					this.SetOnDesignerPreRender(control);
				}
				this._isPreRendered = true;
			}
			IDesignTimeHtmlProvider designTimeHtmlProvider = base.Component as IDesignTimeHtmlProvider;
			if (designTimeHtmlProvider != null)
			{
				return designTimeHtmlProvider.GetDesignTimeHtml();
			}
			return base.GetDesignTimeHtml();
		}

		// Token: 0x0400DEB3 RID: 57011
		private bool _isPreRendered;
	}
}
