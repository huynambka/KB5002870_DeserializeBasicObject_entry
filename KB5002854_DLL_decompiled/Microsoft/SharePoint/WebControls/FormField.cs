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

namespace Microsoft.SharePoint.WebControls;

[AspNetHostingPermission(SecurityAction.InheritanceDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public class FormField : BaseFieldControl
{
	private bool m_registeredForClientRender;

	private ListFormWebPart m_listFormWP;

	private ClientFormManager m_clientManager;

	private BaseFieldControl m_childControl;

	private static readonly object EventValueChanged = new object();

	public EventHandler ValueChangedHandler => (EventHandler)base.Events[EventValueChanged];

	internal BaseFieldControl ChildControl
	{
		get
		{
			EnsureChildControls();
			return m_childControl;
		}
	}

	public override object Value
	{
		get
		{
			EnsureChildControls();
			if (m_childControl == null)
			{
				return null;
			}
			return m_childControl.Value;
		}
		set
		{
			EnsureChildControls();
			if (m_childControl != null)
			{
				m_childControl.Value = value;
			}
		}
	}

	internal override bool WpcmEnabled => ChildControl.WpcmEnabled;

	public override bool ComponentRequiresPostback => false;

	public event EventHandler ValueChanged
	{
		add
		{
			base.Events.AddHandler(EventValueChanged, value);
		}
		remove
		{
			base.Events.RemoveHandler(EventValueChanged, value);
		}
	}

	protected internal void OnValueChanged(EventArgs e)
	{
		((EventHandler)base.Events[EventValueChanged])?.Invoke(this, e);
	}

	protected override void RegisterFieldControl()
	{
	}

	public override void UpdateFieldValueInItem()
	{
	}

	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	public override void Focus()
	{
		if (!m_registeredForClientRender)
		{
			EnsureChildControls();
			if (m_childControl != null)
			{
				m_childControl.Focus();
			}
		}
		else if (base.ItemContext != null && base.ItemContext.FormContext != null && Field != null)
		{
			base.ItemContext.FormContext.CSRFormInitialFocusFieldName = Field.InternalName;
		}
	}

	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	protected override void OnInit(EventArgs e)
	{
		m_listFormWP = base.ListFormWP;
		m_clientManager = base.ClientFormManager;
		if (Visible && m_clientManager != null && Field != null && Field.HasClientFieldTemplate)
		{
			m_registeredForClientRender = true;
			m_clientManager.RegisterFormField(Field, base.ControlMode);
		}
		base.OnInit(e);
	}

	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	protected override void Render(HtmlTextWriter output)
	{
		if (base.IsFieldValueCached || base.HasPrecomputedHtml)
		{
			base.Render(output);
			return;
		}
		if (m_registeredForClientRender)
		{
			JavaScriptSerializer javaScriptSerializer = new JavaScriptSerializer();
			Dictionary<string, object> dictionary = new Dictionary<string, object>();
			dictionary["mode"] = base.ControlMode;
			dictionary["source"] = Field.InternalName;
			string value = SPHttpUtility.HtmlEncode(javaScriptSerializer.Serialize(dictionary));
			string valueToEncode = string.Concat(m_listFormWP.Qualifier, m_listFormWP.ListId, Field.InternalName);
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("<span id='");
			stringBuilder.Append(SPHttpUtility.HtmlEncode(valueToEncode));
			stringBuilder.Append("' data-sp-control='SPField");
			stringBuilder.Append(SPHttpUtility.HtmlEncode(Field.TypeAsString));
			stringBuilder.Append("' data-sp-options='");
			stringBuilder.Append(value);
			stringBuilder.Append("'></span>");
			output.WriteLine(stringBuilder.ToString());
			return;
		}
		HtmlTextWriter writer = output;
		StringBuilder stringBuilder2 = new StringBuilder();
		bool flag = false;
		if (SPContext.Current.FieldControlCacheSetCallback != null)
		{
			flag = true;
			TextWriter writer2 = new StringWriter(stringBuilder2, CultureInfo.InvariantCulture);
			writer = new HtmlTextWriter(writer2);
		}
		RenderChildren(writer);
		if (flag)
		{
			string text = stringBuilder2.ToString();
			if (base.CanCacheRenderedFieldValue)
			{
				SPContext.Current.FieldControlCacheSetCallback(UniqueID, text);
			}
			output.Write(text);
		}
	}

	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	protected override void CreateChildControls()
	{
		Controls.Clear();
		if (base.IsFieldValueCached || Field == null || base.HasPrecomputedHtml)
		{
			return;
		}
		if (m_listFormWP != null && m_listFormWP.Hidden)
		{
			Visible = false;
		}
		else
		{
			if (m_registeredForClientRender)
			{
				return;
			}
			if (m_childControl == null)
			{
				try
				{
					m_childControl = Field.FieldRenderingControl;
					if (m_childControl == null)
					{
						return;
					}
					Controls.Add(m_childControl);
				}
				catch (UnauthorizedAccessException)
				{
					throw;
				}
				catch (Exception ex2)
				{
					ULS.SendTraceTag(959473786u, ULSCat.msoulscat_WSS_WebControls, ULSTraceLevel.Verbose, "FormField Control: Exception thrown while adding child control for field '{0}': of field type {1}. \n{2}\n{3}", Field.Title, Field.FieldTypeDefinition.TypeDisplayName, ex2.Message, ex2.ToString());
					if (m_childControl != null)
					{
						try
						{
							Controls.Remove(m_childControl);
						}
						catch
						{
						}
					}
					m_childControl = null;
					Visible = false;
					return;
				}
			}
			m_childControl.ControlMode = base.ControlMode;
			if (base.TemplateName != null)
			{
				m_childControl.TemplateName = base.TemplateName;
			}
			if (base.Template != null)
			{
				m_childControl.Template = base.Template;
			}
			if (base.AlternateTemplateName != null)
			{
				m_childControl.AlternateTemplateName = base.AlternateTemplateName;
			}
			if (base.AlternateTemplate != null)
			{
				m_childControl.AlternateTemplate = base.AlternateTemplate;
			}
			if (DisplayTemplateName != null)
			{
				m_childControl.DisplayTemplateName = DisplayTemplateName;
			}
			if (base.DisplayTemplate != null)
			{
				m_childControl.DisplayTemplate = base.DisplayTemplate;
			}
			if (!string.IsNullOrEmpty(InputFieldLabel))
			{
				m_childControl.InputFieldLabel = InputFieldLabel;
			}
			if (DisplaySize > 0)
			{
				m_childControl.DisplaySize = DisplaySize;
			}
		}
	}
}
