using System;
using System.Globalization;
using System.Reflection;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Web.UI.WebControls.WebParts;
using Microsoft.Office.Server.Internal.Resources;
using Microsoft.Office.Server.WebControls;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.Portal.WebControls;

internal abstract class SimplePropertyEditor<WPType, RawValueType, LogicalValueType, ControlType> : ComposedPropertyEditor<WPType> where WPType : WebPart where ControlType : Control
{
	private string controlId;

	private ControlType editControl;

	private string propertyName;

	private PropertyValidationType validation;

	public string WebPartProperty
	{
		get
		{
			return propertyName;
		}
		set
		{
			propertyName = value;
		}
	}

	protected ControlType EditControl
	{
		get
		{
			if (editControl == null)
			{
				base.Host.EnsureChildControls();
			}
			return editControl;
		}
	}

	protected abstract LogicalValueType Value { get; set; }

	protected abstract RawValueType RawValue { get; set; }

	protected virtual bool ValueProvided => true;

	protected bool ValueRequired => (validation & PropertyValidationType.Required) != 0;

	private bool CustomValidation => (validation & PropertyValidationType.Custom) != 0;

	public event EventHandler ValueChanged;

	protected SimplePropertyEditor(string controlId)
		: this(controlId, PropertyValidationType.None)
	{
	}

	protected SimplePropertyEditor(string controlId, PropertyValidationType validation)
	{
		if (string.IsNullOrEmpty(controlId))
		{
			throw new ArgumentException("controlId must not be empty.", "controlId");
		}
		this.controlId = "SPE_" + controlId;
		this.validation = validation;
	}

	protected override void ApplyChanges(WPType webPart)
	{
		if (WebPartProperty != null)
		{
			SetWebPartProperty(webPart);
			return;
		}
		throw new NotImplementedException();
	}

	protected override void SyncChanges(WPType webPart)
	{
		if (WebPartProperty != null)
		{
			Value = GetWebPartProperty(webPart);
			return;
		}
		throw new NotImplementedException();
	}

	protected override void CreateChildControls()
	{
		editControl = CreateEditControl();
		ref ControlType reference = ref editControl;
		string iD = controlId;
		reference.ID = iD;
		if (!ValueRequired)
		{
			base.Host.Controls.Add(editControl);
		}
		else
		{
			Panel panel = new Panel();
			panel.Controls.Add(editControl);
			panel.Controls.Add(base.Host.CreateRequiredValueMarkerLabel());
			base.Host.Controls.Add(panel);
		}
		if (validation != PropertyValidationType.None)
		{
			CustomValidator customValidator = base.Host.CreateCustomValidator();
			customValidator.ServerValidate += validator_ServerValidate;
			base.Host.Controls.Add(customValidator);
		}
	}

	protected abstract ControlType CreateEditControl();

	protected override void OnInit()
	{
		if (validation != PropertyValidationType.None)
		{
			base.Host.EnsureChildControls();
		}
	}

	protected virtual void OnValueChanged()
	{
		if (this.ValueChanged != null)
		{
			this.ValueChanged(this, EventArgs.Empty);
		}
	}

	protected virtual string Validate()
	{
		return null;
	}

	private void validator_ServerValidate(object source, ServerValidateEventArgs args)
	{
		string text = null;
		if (ValueProvided)
		{
			if (CustomValidation)
			{
				text = Validate();
			}
		}
		else if (ValueRequired)
		{
			text = WCUtil.Text(htmlEncode: false, LocStringId.SlicerBaseToolpart_ValueRequired_Text);
		}
		args.IsValid = text == null;
		if (!args.IsValid)
		{
			((BaseValidator)source).ErrorMessage = SPHttpUtility.HtmlEncode(text);
		}
	}

	private LogicalValueType GetWebPartProperty(WPType webPart)
	{
		PropertyInfo property = webPart.GetType().GetProperty(propertyName);
		MethodInfo methodInfo = ((property == null || !property.CanRead) ? null : property.GetGetMethod());
		if (methodInfo == null || methodInfo.GetParameters().Length != 0)
		{
			throw new InvalidOperationException("Webpart of type " + webPart.GetType().FullName + "has no gettable property named " + propertyName);
		}
		object obj = methodInfo.Invoke(webPart, null);
		return (LogicalValueType)(typeof(LogicalValueType).IsAssignableFrom(property.PropertyType) ? obj : Convert.ChangeType(obj, typeof(LogicalValueType), CultureInfo.InvariantCulture));
	}

	private void SetWebPartProperty(WPType webPart)
	{
		PropertyInfo property = webPart.GetType().GetProperty(propertyName);
		MethodInfo methodInfo = ((property == null || !property.CanWrite) ? null : property.GetSetMethod());
		if (methodInfo == null || methodInfo.GetParameters().Length != 1)
		{
			throw new InvalidOperationException("Webpart of type " + webPart.GetType().FullName + "has no settable property named " + propertyName);
		}
		object obj = (property.PropertyType.IsAssignableFrom(typeof(LogicalValueType)) ? ((object)Value) : Convert.ChangeType(Value, property.PropertyType, CultureInfo.InvariantCulture));
		methodInfo.Invoke(webPart, new object[1] { obj });
	}
}
