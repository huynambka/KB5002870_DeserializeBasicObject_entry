using System;
using System.Globalization;
using System.Reflection;
using System.Text;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using Microsoft.Office.DocumentManagement.MetadataNavigation;
using Microsoft.Office.Server.Diagnostics;
using Microsoft.SharePoint;
using Microsoft.SharePoint.Utilities;
using Microsoft.SharePoint.WebControls;

namespace Microsoft.Office.Server.WebControls;

[MdsCompliant(IsCompliant = true)]
[ParseChildren(ChildrenAsProperties = false)]
public class NavResizerControl : WebControl
{
	private const string widthFieldName = "Width";

	private const string heightFieldName = "Height";

	private Control m_controlToResize;

	private string m_resizeTargetControlName;

	private string m_width;

	private string m_height;

	public string ResizeTargetControlName
	{
		get
		{
			return m_resizeTargetControlName;
		}
		set
		{
			m_resizeTargetControlName = value;
		}
	}

	public string WidthFieldName => ClientID + "Width";

	public string HeightFieldName => ClientID + "Height";

	public string TargetControlClientID
	{
		get
		{
			if (m_controlToResize != null && m_controlToResize.Visible)
			{
				return m_controlToResize.ClientID;
			}
			if (MetadataNavigationContext.Current.HideTreeWhenKeyFiltersOnly)
			{
				return FilterFormContainerElementId;
			}
			return "";
		}
	}

	public static string FilterFormContainerElementId
	{
		get
		{
			if (MetadataNavigationContext.Current.ShowKeyFilters)
			{
				return MetadataNavigationContext.Current.KeyFiltersControl.FilterFormContainerElementId;
			}
			return string.Empty;
		}
	}

	public int ResizerWidth => SafeParseInt32(m_width);

	public int ResizerHeight => SafeParseInt32(m_height);

	protected override void OnInit(EventArgs e)
	{
		base.OnInit(e);
	}

	private void AdjustDependentControlSize()
	{
		if (m_controlToResize == null)
		{
			return;
		}
		Type type = m_controlToResize.GetType();
		if (ResizerWidth != 0)
		{
			try
			{
				PropertyInfo property = type.GetProperty("Width");
				property.SetValue(m_controlToResize, new Unit(ResizerWidth), null);
			}
			catch
			{
			}
		}
		if (ResizerHeight == 0)
		{
			return;
		}
		try
		{
			PropertyInfo property2 = type.GetProperty("Height");
			property2.SetValue(m_controlToResize, new Unit(ResizerHeight), null);
		}
		catch
		{
		}
	}

	protected override void CreateChildControls()
	{
		base.CreateChildControls();
		if (!string.IsNullOrEmpty(ResizeTargetControlName))
		{
			m_controlToResize = FindControl(ResizeTargetControlName);
		}
		if (SPContext.Current.Web.UIVersion == 3)
		{
			AdjustDependentControlSize();
		}
		SPPageContentManager.RegisterHiddenField(Page, WidthFieldName, ResizerWidth.ToString(CultureInfo.InvariantCulture));
		SPPageContentManager.RegisterHiddenField(Page, HeightFieldName, ResizerHeight.ToString(CultureInfo.InvariantCulture));
	}

	protected override void OnLoad(EventArgs e)
	{
		base.OnLoad(e);
		if (Visible)
		{
			m_width = HttpContext.Current.Request.Params[WidthFieldName];
			m_height = HttpContext.Current.Request.Params[HeightFieldName];
		}
	}

	protected override void OnPreRender(EventArgs e)
	{
		base.OnPreRender(e);
		RegisterScripts();
	}

	internal static void RegisterForceInitScript(Page pageToRegister)
	{
		if (pageToRegister != null && SPUtility.ContextCompatibilityLevel >= 15)
		{
			string text = "function forceInitLoadNavResizer()\r\n            {\r\n                if(null != document.body) document.body.className += ' ms-navresizer-enabled';\r\n                if (typeof(loadNavResizer) == 'function') loadNavResizer();\r\n            }\r\n            _spBodyOnLoadFunctionNames.push('forceInitLoadNavResizer');";
			SPPageContentManager.RegisterClientScriptBlock(pageToRegister, typeof(NavResizerControl), "forceInitLoadNavResizer", text);
		}
	}

	private static int SafeParseInt32(string value)
	{
		if (!int.TryParse(value, out var result) || result < 0)
		{
			result = 0;
			ULS.SendTraceTag(8271512u, ULSCat.msoulscat_DLC_DM, ULSTraceLevel.Medium, "NavResizer.SafeParseInt32() given non-integer value: '{0}'", value);
		}
		return result;
	}

	private void RegisterScripts()
	{
		ScriptLink.RegisterOnDemand(Page, "NavResizer.js", false);
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.Append("function initNavResizer(){");
		stringBuilder.AppendFormat(CultureInfo.InvariantCulture, "var resizer = new Microsoft.Office.Server.Ajax.NavResizer('{0}','{1}','{2}','{3}','{4}');", WidthFieldName, HeightFieldName, TargetControlClientID, FilterFormContainerElementId, ClientID);
		if (SPUtility.ContextCompatibilityLevel < 15)
		{
			stringBuilder.Append("}\r\nfunction loadSPJS()\r\n{\r\n    if (typeof(Microsoft) == 'undefined' || typeof(Microsoft.Office) == 'undefined' ||\r\n        typeof(Microsoft.Office.Server) == 'undefined' ||\r\n        typeof(Microsoft.Office.Server.Ajax) == 'undefined')\r\n        EnsureScript('NavResizer.js', 'undefined', initNavResizer);\r\n}\r\n_spBodyOnLoadFunctionNames.push('loadSPJS');");
		}
		else
		{
			stringBuilder.Append("}\r\nfunction loadNavResizer()\r\n{\r\n    if (typeof(Microsoft) == 'undefined' || typeof(Microsoft.Office) == 'undefined' ||\r\n        typeof(Microsoft.Office.Server) == 'undefined' ||\r\n        typeof(Microsoft.Office.Server.Ajax) == 'undefined') {\r\n\r\n        // document body style class that allows navresizer download and init whenever there is a tree view instead of just MDN cases\r\n        navresizerDefaultEnabled = (null != document.body && /ms-navresizer-enabled/.test(document.body.className));\r\n\r\n        // document body style class that disables the navresizer download even for MDN cases\r\n        navresizerDisabled = (null != document.body && /ms-navresizer-disabled/.test(document.body.className));\r\n\r\n        // Test whether we should download and activate the navresizer controls\r\n        if(!navresizerDisabled && navresizerDefaultEnabled)\r\n        {\r\n            EnsureScript('NavResizer.js', TypeofFullName('Microsoft.Office.Server.Ajax.NavResizer'), initNavResizer);\r\n        }\r\n    }\r\n}\r\n_spBodyOnLoadFunctionNames.push('loadNavResizer');");
		}
		SPPageContentManager.RegisterClientScriptBlock(Page, GetType(), "load_NavResizer", stringBuilder.ToString());
	}
}
