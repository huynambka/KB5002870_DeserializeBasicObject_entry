using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Globalization;
using System.Security.Permissions;
using System.Web;
using System.Web.UI;
using Microsoft.SharePoint.Security;

namespace Microsoft.Office.Server.Search.WebControls;

[AspNetHostingPermission(SecurityAction.InheritanceDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[ParseChildren(true)]
[PersistChildren(false)]
[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
[Themeable(true)]
public abstract class ExtenderControlBase : ExtenderControl, IControlResolver
{
	private Dictionary<string, Control> _findControlHelperCache = new Dictionary<string, Control>();

	private bool _renderingScript;

	private bool _isDisposed;

	private static string[] NoSerializeProps = new string[2] { "TargetControlID", "ProfileBindings" };

	[Browsable(true)]
	public override string SkinID
	{
		get
		{
			return base.SkinID;
		}
		set
		{
			base.SkinID = value;
		}
	}

	protected virtual bool AllowScriptPath => true;

	protected virtual string ClientControlType
	{
		get
		{
			ScriptDescriptorComponentTypeAttribute scriptDescriptorComponentTypeAttribute = (ScriptDescriptorComponentTypeAttribute)TypeDescriptor.GetAttributes(this)[typeof(ScriptDescriptorComponentTypeAttribute)];
			return scriptDescriptorComponentTypeAttribute.ComponentType;
		}
	}

	public bool Enabled
	{
		get
		{
			if (_isDisposed)
			{
				return false;
			}
			return GetPropertyValue("Enabled", nullValue: true);
		}
		set
		{
			SetPropertyValue("Enabled", value);
		}
	}

	protected bool IsRenderingScript => _renderingScript;

	public string ScriptPath
	{
		get
		{
			return GetPropertyValue<string>("ScriptPath", null);
		}
		set
		{
			if (!AllowScriptPath)
			{
				throw new InvalidOperationException("This class does not allow setting of ScriptPath.");
			}
			SetPropertyValue("ScriptPath", value);
		}
	}

	protected Control TargetControl => FindControlHelper(base.TargetControlID);

	[ClientPropertyName("id")]
	[ExtenderControlProperty]
	public string BehaviorID
	{
		get
		{
			string propertyValue = GetPropertyValue("BehaviorID", "");
			if (!string.IsNullOrEmpty(propertyValue))
			{
				return propertyValue;
			}
			return ClientID;
		}
		set
		{
			SetPropertyValue("BehaviorID", value);
		}
	}

	public event ResolveControlEventHandler ResolveControlID;

	public override void Dispose()
	{
		_isDisposed = true;
		base.Dispose();
	}

	protected Control FindControlHelper(string id)
	{
		Control control = null;
		if (_findControlHelperCache.ContainsKey(id))
		{
			control = _findControlHelperCache[id];
		}
		else
		{
			control = base.FindControl(id);
			Control namingContainer = NamingContainer;
			while (control == null && namingContainer != null)
			{
				control = namingContainer.FindControl(id);
				namingContainer = namingContainer.NamingContainer;
			}
			if (control == null)
			{
				ResolveControlEventArgs e = new ResolveControlEventArgs(id);
				OnResolveControlID(e);
				control = e.Control;
			}
			if (control != null)
			{
				_findControlHelperCache[id] = control;
			}
		}
		return control;
	}

	public override Control FindControl(string id)
	{
		return FindControlHelper(id);
	}

	protected string GetClientID(string controlId)
	{
		Control control = FindControlHelper(controlId);
		if (control != null)
		{
			controlId = control.ClientID;
		}
		return controlId;
	}

	protected override void Render(HtmlTextWriter writer)
	{
		if (Page != null)
		{
			Page.VerifyRenderingInServerForm(this);
		}
		base.Render(writer);
	}

	protected virtual void OnResolveControlID(ResolveControlEventArgs e)
	{
		if (this.ResolveControlID != null)
		{
			this.ResolveControlID(this, e);
		}
	}

	protected virtual void RenderInnerScript(ScriptBehaviorDescriptor descriptor)
	{
	}

	protected virtual void RenderScriptAttributes(ScriptBehaviorDescriptor descriptor)
	{
		try
		{
			_renderingScript = true;
			ScriptObjectBuilder.DescribeComponent(this, descriptor, this, this);
		}
		finally
		{
			_renderingScript = false;
		}
	}

	protected override IEnumerable<ScriptDescriptor> GetScriptDescriptors(Control targetControl)
	{
		if (!Enabled || !TargetControl.Visible)
		{
			return null;
		}
		EnsureValid();
		ScriptBehaviorDescriptor scriptBehaviorDescriptor = new ScriptBehaviorDescriptor(ClientControlType, targetControl.ClientID);
		RenderScriptAttributes(scriptBehaviorDescriptor);
		RenderInnerScript(scriptBehaviorDescriptor);
		return new List<ScriptDescriptor>(new ScriptDescriptor[1] { scriptBehaviorDescriptor });
	}

	protected override IEnumerable<ScriptReference> GetScriptReferences()
	{
		return null;
	}

	private bool ShouldSerializeBehaviorID()
	{
		if (!IsRenderingScript)
		{
			return 0 != string.Compare(ClientID, BehaviorID, ignoreCase: true, CultureInfo.InvariantCulture);
		}
		return true;
	}

	protected static void SuppressUnusedParameterWarning(object unused)
	{
		unused?.GetType();
	}

	protected virtual bool CheckIfValid(bool throwException)
	{
		bool result = true;
		foreach (PropertyDescriptor property in TypeDescriptor.GetProperties(this))
		{
			if (property.Attributes[typeof(RequiredPropertyAttribute)] != null && (property.GetValue(this) == null || !property.ShouldSerializeValue(this)))
			{
				result = false;
				if (throwException)
				{
					throw new ArgumentException(string.Format(CultureInfo.CurrentCulture, "{0} missing required {1} property value for {2}.", new object[3]
					{
						GetType().ToString(),
						property.Name,
						ID
					}), property.Name);
				}
			}
		}
		return result;
	}

	public virtual void EnsureValid()
	{
		CheckIfValid(throwException: true);
	}

	protected V GetPropertyValue<V>(string propertyName, V nullValue)
	{
		if (ViewState[propertyName] == null)
		{
			return nullValue;
		}
		return (V)ViewState[propertyName];
	}

	protected void SetPropertyValue<V>(string propertyName, V value)
	{
		ViewState[propertyName] = value;
	}

	[AspNetHostingPermission(SecurityAction.Demand, Level = AspNetHostingPermissionLevel.Minimal)]
	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	public Control ResolveControl(string controlId)
	{
		return FindControl(controlId);
	}
}
