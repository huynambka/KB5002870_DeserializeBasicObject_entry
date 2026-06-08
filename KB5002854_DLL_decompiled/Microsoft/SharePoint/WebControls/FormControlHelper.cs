using System;
using System.Globalization;
using System.Web;
using System.Web.UI;
using System.Web.UI.HtmlControls;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.WebControls;

internal class FormControlHelper
{
	private Control m_control;

	private HttpContext m_context;

	private SPControlMode m_renderMode;

	private SPContext m_itemContext;

	private Guid m_listId = Guid.Empty;

	private int? m_itemId;

	private string m_strItemId;

	private string m_instanceItemId;

	public HttpContext Context => m_context;

	public SPControlMode ControlMode
	{
		get
		{
			if (m_renderMode == SPControlMode.Invalid)
			{
				Control parentFormComponentControl = GetParentFormComponentControl(m_control);
				if (parentFormComponentControl != null)
				{
					if (parentFormComponentControl is FormComponent)
					{
						m_renderMode = ((FormComponent)parentFormComponentControl).ControlMode;
					}
					else
					{
						m_renderMode = ((TemplateContainer)parentFormComponentControl).ControlMode;
					}
				}
				if (m_renderMode == SPControlMode.Invalid)
				{
					SPContext context = SPContext.GetContext(Context);
					m_renderMode = context.FormContext.FormMode;
				}
				if (m_renderMode == SPControlMode.Invalid)
				{
					string value = SPRequestParameterUtility.GetValue<string>(Context.Request, "ControlMode");
					if (!string.IsNullOrEmpty(value))
					{
						try
						{
							m_renderMode = (SPControlMode)Enum.Parse(typeof(SPControlMode), value, ignoreCase: true);
						}
						catch (ArgumentException)
						{
							m_renderMode = SPControlMode.Invalid;
						}
					}
				}
				if (m_renderMode == SPControlMode.Invalid && SPContext.Current != null && SPContext.Current.IsDesignTime)
				{
					m_renderMode = SPControlMode.Display;
				}
				if (m_renderMode == SPControlMode.Invalid)
				{
					throw new SPException(SPResource.GetString("ControlModeNotSet"));
				}
			}
			return m_renderMode;
		}
		set
		{
			if (value == SPControlMode.Invalid)
			{
				throw new ArgumentException();
			}
			m_renderMode = value;
		}
	}

	public SPContext ItemContext
	{
		get
		{
			SPContext sPContext;
			bool flag;
			if (m_itemContext == null)
			{
				sPContext = null;
				Control parentFormComponentControl = GetParentFormComponentControl(m_control);
				if (parentFormComponentControl != null)
				{
					sPContext = ((!(parentFormComponentControl is FormComponent)) ? ((TemplateContainer)parentFormComponentControl).ItemContext : ((FormComponent)parentFormComponentControl).ItemContext);
				}
				if (m_itemId.HasValue)
				{
					int? itemId = m_itemId;
					if (itemId.GetValueOrDefault() != 0 || !itemId.HasValue)
					{
						goto IL_0081;
					}
				}
				if (!(m_listId == Guid.Empty))
				{
					goto IL_0081;
				}
				flag = true;
				goto IL_010d;
			}
			goto IL_0227;
			IL_010d:
			if (flag)
			{
				if (sPContext != null)
				{
					m_itemContext = sPContext;
					if (m_renderMode == SPControlMode.Invalid && !m_itemContext.FormContext.IsMixedModeForm)
					{
						m_renderMode = m_itemContext.FormContext.FormMode;
					}
				}
				else
				{
					m_itemContext = SPContext.GetContext(Context);
				}
			}
			else
			{
				int num = (m_itemId.HasValue ? m_itemId.Value : 0);
				if (num == 0 && ControlMode != SPControlMode.New && sPContext != null)
				{
					num = sPContext.ItemId;
					m_itemId = num;
				}
				if (m_listId == Guid.Empty && sPContext != null)
				{
					m_listId = sPContext.ListId;
				}
				HttpContext context = Context;
				SPWeb contextWeb = SPControl.GetContextWeb(context);
				if (num == 0)
				{
					m_itemContext = SPContext.GetContext(context, m_strItemId, m_listId, contextWeb);
				}
				else
				{
					m_itemContext = SPContext.GetContext(context, num, m_listId, contextWeb);
				}
			}
			m_itemContext.FormContext.FormMode = ControlMode;
			goto IL_0227;
			IL_0227:
			return m_itemContext;
			IL_0081:
			if (sPContext != null)
			{
				if (m_itemId.HasValue)
				{
					int? itemId2 = m_itemId;
					if ((itemId2.GetValueOrDefault() != 0 || !itemId2.HasValue) && m_itemId != sPContext.ItemId)
					{
						goto IL_0103;
					}
				}
				if (m_listId != Guid.Empty && m_listId != sPContext.ListId)
				{
					goto IL_0103;
				}
				flag = true;
			}
			else
			{
				flag = false;
			}
			goto IL_010d;
			IL_0103:
			flag = false;
			goto IL_010d;
		}
		set
		{
			m_itemContext = value;
		}
	}

	public Guid ListId
	{
		get
		{
			if (m_listId == Guid.Empty)
			{
				m_listId = ItemContext.ListId;
			}
			return m_listId;
		}
		set
		{
			m_listId = value;
		}
	}

	public int ItemId
	{
		get
		{
			if (!m_itemId.HasValue)
			{
				if (ControlMode == SPControlMode.New)
				{
					ItemId = 0;
				}
				else if (m_strItemId != null)
				{
					if (int.TryParse(m_strItemId, out var result))
					{
						ItemId = result;
					}
					else
					{
						ItemId = 0;
					}
				}
				else
				{
					ItemId = ItemContext.ItemId;
				}
				if (!m_itemId.HasValue)
				{
					ItemId = 0;
				}
			}
			return m_itemId.Value;
		}
		set
		{
			m_itemId = value;
			m_strItemId = null;
		}
	}

	public string ItemIdAsString
	{
		get
		{
			if (m_strItemId == null)
			{
				int itemId = ItemId;
				m_strItemId = Convert.ToString(itemId, CultureInfo.InvariantCulture);
			}
			return m_strItemId;
		}
		set
		{
			m_strItemId = value;
			m_itemId = null;
		}
	}

	public string RecurrenceID
	{
		get
		{
			if (ControlMode != SPControlMode.New && string.IsNullOrEmpty(m_instanceItemId))
			{
				m_instanceItemId = ItemContext.RecurrenceID;
			}
			return m_instanceItemId;
		}
		set
		{
			m_instanceItemId = value;
		}
	}

	public FormControlHelper(Control c, HttpContext context)
	{
		m_control = c;
		m_context = context;
	}

	internal static Control GetParentFormComponentControl(Control control)
	{
		Control parent = control.Parent;
		while (parent != null && !(parent is HtmlForm))
		{
			if (parent is FormComponent || parent is TemplateContainer)
			{
				return parent;
			}
			parent = parent.Parent;
		}
		return null;
	}
}
