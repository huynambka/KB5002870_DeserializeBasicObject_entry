using System;
using System.ComponentModel;
using System.ComponentModel.Design;
using System.Security.Permissions;
using System.Web.UI;
using System.Web.UI.Design;
using Microsoft.SharePoint.Internal;

namespace Microsoft.SharePoint.WebControls;

[PermissionSet(SecurityAction.LinkDemand, Name = "FullTrust")]
public sealed class SPControlDesigner : ControlDesigner
{
	private bool _isPreRendered;

	[Obsolete("We could use SetViewFlag instead")]
	public override bool DesignTimeHtmlRequiresLoadComplete
	{
		[PermissionSet(SecurityAction.Demand, Name = "FullTrust")]
		get
		{
			return true;
		}
	}

	[PermissionSet(SecurityAction.Demand, Name = "FullTrust")]
	public override void Initialize(IComponent component)
	{
		base.Initialize(component);
		if (component.Site.GetService(typeof(IDesignerHost)) is IDesignerHost designerHost && designerHost.GetDesigner(designerHost.RootComponent) is WebFormsRootDesigner webFormsRootDesigner)
		{
			webFormsRootDesigner.LoadComplete += OnLoadComplete;
		}
	}

	internal static PropertyDescriptor GetComplexProperty(object target, string propName, out object realTarget)
	{
		realTarget = null;
		string[] array = propName.Split('.');
		PropertyDescriptor propertyDescriptor = null;
		string[] array2 = array;
		foreach (string text in array2)
		{
			if (string.IsNullOrEmpty(text))
			{
				return null;
			}
			propertyDescriptor = TypeDescriptor.GetProperties(target)[text];
			if (propertyDescriptor == null)
			{
				return null;
			}
			realTarget = target;
			target = propertyDescriptor.GetValue(target);
		}
		return propertyDescriptor;
	}

	internal void SetOnDesignerLoad(Control ctl, EventArgs e)
	{
		if (ctl is IDesignerEventAccessor designerEventAccessor)
		{
			designerEventAccessor.OnDesignerLoad(e);
		}
		foreach (Control control in ctl.Controls)
		{
			SetOnDesignerLoad(control, e);
		}
	}

	internal void SetOnDesignerPreRender(Control ctl)
	{
		if (ctl is IDesignerEventAccessor designerEventAccessor)
		{
			designerEventAccessor.OnDesignerPreRender(EventArgs.Empty);
		}
		foreach (Control control in ctl.Controls)
		{
			SetOnDesignerPreRender(control);
		}
	}

	internal void SetChildrenExpressionBinding()
	{
		if (!(base.Component is Control control))
		{
			return;
		}
		foreach (Control control2 in control.Controls)
		{
			IExpressionsAccessor expressionsAccessor = control2;
			foreach (ExpressionBinding expression in expressionsAccessor.Expressions)
			{
				if (expression.Generated)
				{
					continue;
				}
				string propertyName = expression.PropertyName;
				object realTarget;
				PropertyDescriptor complexProperty = GetComplexProperty(control2, propertyName, out realTarget);
				if (complexProperty == null)
				{
					continue;
				}
				try
				{
					ExpressionEditor expressionEditor = ExpressionEditor.GetExpressionEditor(expression.ExpressionPrefix, base.Component.Site);
					if (expressionEditor != null)
					{
						object parsedExpressionData = expression.ParsedExpressionData;
						if (parsedExpressionData == null)
						{
							continue;
						}
						object obj = expressionEditor.EvaluateExpression(expression.Expression, parsedExpressionData, complexProperty.PropertyType, base.Component.Site);
						if (obj != null)
						{
							if (obj is string)
							{
								TypeConverter converter = complexProperty.Converter;
								if (converter != null && converter.CanConvertFrom(typeof(string)))
								{
									obj = converter.ConvertFromInvariantString((string)obj);
								}
							}
							complexProperty.SetValue(realTarget, obj);
						}
						else
						{
							complexProperty.SetValue(realTarget, SPResource.GetString(expression.Expression));
						}
						continue;
					}
					complexProperty.SetValue(realTarget, SPResource.GetString(expression.Expression));
				}
				catch
				{
				}
			}
		}
	}

	public void OnLoadComplete(object sender, EventArgs e)
	{
		if (base.Component is Control ctl)
		{
			SetOnDesignerLoad(ctl, e);
			SetChildrenExpressionBinding();
		}
	}

	[PermissionSet(SecurityAction.Demand, Name = "FullTrust")]
	public override string GetDesignTimeHtml()
	{
		if (!SPKillSwitch.IsActivated(UserControlContainerDesigner.ReturnEmptyDesignTimeHtmlKillSwitch, "03/10/2018", "ReturnEmptyDesignTimeHtmlKillSwitch"))
		{
			return string.Empty;
		}
		if (!_isPreRendered)
		{
			if (base.Component is Control onDesignerPreRender)
			{
				SetOnDesignerPreRender(onDesignerPreRender);
			}
			_isPreRendered = true;
		}
		if (base.Component is IDesignTimeHtmlProvider designTimeHtmlProvider)
		{
			return designTimeHtmlProvider.GetDesignTimeHtml();
		}
		return base.GetDesignTimeHtml();
	}
}
