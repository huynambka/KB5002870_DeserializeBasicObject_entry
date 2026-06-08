using System;
using System.Globalization;
using System.IO;
using System.Security.Permissions;
using System.Text;
using System.Web.UI;
using Microsoft.Office.Server.UserProfiles;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;
using Microsoft.SharePoint.WebControls;

namespace Microsoft.SharePoint.Portal.WebControls;

internal abstract class PeopleMosaicBase : Control
{
	private bool m_fShowError;

	private string strTitle;

	private PeopleRenderer m_people;

	private int m_iPeopleCount;

	private string m_strPeopleRenderMarkup;

	private string m_nodataMessage;

	protected Guid TermID { get; set; }

	internal bool ShowError
	{
		get
		{
			return m_fShowError;
		}
		set
		{
			m_fShowError = value;
		}
	}

	internal string Title
	{
		get
		{
			return strTitle;
		}
		set
		{
			strTitle = value;
		}
	}

	internal string NoDataMessage
	{
		get
		{
			return m_nodataMessage;
		}
		set
		{
			m_nodataMessage = value;
		}
	}

	private string InitializeJSFuncName => ClientID + GetType().Name;

	internal string ClientRenderFunction => "MySite_RenderPeople";

	internal PeopleMosaicBase(Guid termID)
	{
		TermID = termID;
	}

	private void GeneratePeopleRenderMarkUp()
	{
		EnsureChildControls();
		StringWriter stringWriter = new StringWriter(CultureInfo.InvariantCulture);
		using (new HtmlTextWriter(stringWriter))
		{
			m_iPeopleCount = m_people.RenderPeople(ClientID, ClientRenderFunction);
			m_strPeopleRenderMarkup = stringWriter.GetStringBuilder().ToString();
		}
	}

	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	protected override void OnPreRender(EventArgs e)
	{
		base.OnPreRender(e);
		GeneratePeopleRenderMarkUp();
		RenderScript();
	}

	private void RenderScript()
	{
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.Append("(function ");
		stringBuilder.Append(InitializeJSFuncName);
		stringBuilder.Append("() {");
		stringBuilder.Append(m_people.SLGenerateScript);
		stringBuilder.Append(";");
		if (SPContext.Current.IsPopUI)
		{
			stringBuilder.Append("var rgATag = document.getElementsByTagName('a');");
			stringBuilder.Append("if (!rgATag) return; for (var i = 0; i < rgATag.length; i++) {rgATag[i].setAttribute('target','_parent');}");
		}
		stringBuilder.Append("})();");
		SPPageContentManager.RegisterStartupScript(Page, GetType(), InitializeJSFuncName, stringBuilder.ToString());
	}

	internal virtual void RenderCustomHeader(HtmlTextWriter writer)
	{
	}

	internal abstract UserProfile[] GetUsers();

	internal virtual void SetPeopleRenderParameter(PeopleRenderer people)
	{
		people.Initialize(Page);
		people.DisplayStyle.MaxRows = 1;
		people.DisplayStyle.ShowCaption = true;
		people.OutputSLGenerateScript = false;
		UserProfile[] users = GetUsers();
		people.AttachDataSource(users);
	}

	protected override void CreateChildControls()
	{
		base.CreateChildControls();
		m_people = new PeopleRenderer();
		m_people.DelayUntilPageLoad = false;
		SetPeopleRenderParameter(m_people);
	}

	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	protected override void Render(HtmlTextWriter writer)
	{
		EnsureChildControls();
		writer.Write("<div class=\"ms-WPBody\" style=\"width:100%;\">");
		if (!string.IsNullOrEmpty(strTitle))
		{
			writer.Write("<div style=\"padding-top:5px;\" class=\"ms-sectionheader\">");
			writer.Write(strTitle);
			writer.Write("</div>");
		}
		if (Page.IsPostBack && ShowError)
		{
			writer.Write("<span style=\"padding:5px;\" class=\"ms-errorinl\">");
			writer.Write(SPHttpUtility.HtmlEncode(StringResourceManager.GetString((LocStringId)7553)));
			writer.Write("</span>");
		}
		else
		{
			writer.Write("<div>");
			RenderCustomHeader(writer);
			writer.Write("</div>");
			if (m_iPeopleCount > 0)
			{
				writer.Write("<div class=\"ms-my-people\" id=\"" + ClientID + "_div\">");
				writer.Write(m_strPeopleRenderMarkup);
				writer.Write("</div>");
			}
			else if (!string.IsNullOrEmpty(NoDataMessage) && m_iPeopleCount == 0)
			{
				writer.Write("<span style=\"display:none;padding:5px\">");
				if (!string.IsNullOrEmpty(NoDataMessage))
				{
					writer.Write(NoDataMessage);
				}
				writer.Write("</span>");
			}
		}
		writer.Write("</div>");
	}
}
