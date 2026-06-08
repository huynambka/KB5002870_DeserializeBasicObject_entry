using System;
using System.Security.Permissions;
using System.Web;
using System.Web.UI;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Library;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.WebControls;

[AspNetHostingPermission(SecurityAction.InheritanceDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[NonVisualControl]
[ParseChildren(ChildrenAsProperties = true)]
[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public class CTFieldRefs : SPControl, INamingContainer
{
	private string m_fieldList;

	private string m_prefix;

	private ITemplate m_template;

	private SPControl m_container;

	private bool m_bChildControlsCreated;

	public string FieldList
	{
		get
		{
			return m_fieldList;
		}
		set
		{
			m_fieldList = value;
		}
	}

	public string Prefix
	{
		get
		{
			return m_prefix;
		}
		set
		{
			m_prefix = value;
		}
	}

	[TemplateContainer(typeof(CTFieldRefsContainer))]
	public ITemplate Xml
	{
		get
		{
			return m_template;
		}
		set
		{
			m_template = value;
		}
	}

	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	protected override void Render(HtmlTextWriter output)
	{
	}

	protected override void OnInit(EventArgs e)
	{
		base.OnInit(e);
		CreateChildControls();
	}

	protected override void OnDataBinding(EventArgs e)
	{
		EnsureChildControls();
		base.OnDataBinding(e);
	}

	protected override void CreateChildControls()
	{
		if (m_bChildControlsCreated)
		{
			return;
		}
		if (Xml != null)
		{
			m_container = new CTFieldRefsContainer(this);
			Xml.InstantiateIn(m_container);
			Controls.Add(m_container);
		}
		else
		{
			Controls.Add(new LiteralControl());
		}
		foreach (Control control in m_container.Controls)
		{
			if (control is LiteralControl)
			{
				LiteralControl literalControl = control as LiteralControl;
				ParsePropertyXml(literalControl.Text);
				break;
			}
		}
		m_bChildControlsCreated = true;
	}

	private void ParsePropertyXml(string strXml)
	{
		SPContext current = SPContext.Current;
		if (current == null)
		{
			return;
		}
		SPWeb contextWeb = SPControl.GetContextWeb(Context);
		SPRequest request = contextWeb.Request;
		SP2DSafeArrayWriter sP2DSafeArrayWriter = new SP2DSafeArrayWriter();
		request.ParseOfficeXml(strXml, Prefix, (ISP2DSafeArrayWriter)(object)sP2DSafeArrayWriter);
		for (int i = 0; i < sP2DSafeArrayWriter.RowCount; i++)
		{
			SPDemotedFieldKey sPDemotedFieldKey = new SPDemotedFieldKey(sP2DSafeArrayWriter.DataArray[0, i] as string);
			if (current.ItemFromPage.ContainsKey(sPDemotedFieldKey))
			{
				string text = current.ItemFromPage[sPDemotedFieldKey] as string;
				if (text != sP2DSafeArrayWriter.DataArray[1, i] as string)
				{
					ULS.SendTraceTag(1664313713u, ULSCat.msoulscat_WSS_Performance, ULSTraceLevel.Unexpected, "ParsePropertyXml: duplicate entries with different values found: Field=[{0}], OldValue=[{1}], BlobValue=[{2}]", sPDemotedFieldKey.ToString(), text, sP2DSafeArrayWriter.DataArray[1, i]);
				}
			}
			else
			{
				current.ItemFromPage.Add(sPDemotedFieldKey, sP2DSafeArrayWriter.DataArray[1, i] as string);
			}
		}
	}
}
