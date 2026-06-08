using System.Globalization;
using System.Text;
using System.Web.UI;
using Microsoft.Office.Server.UserProfiles;
using Microsoft.SharePoint.WebControls;

namespace Microsoft.SharePoint.Portal.WebControls;

internal class PeopleRenderer
{
	private bool m_fPerson;

	private bool m_fData;

	private bool m_fDelayUntilPageLoad = true;

	private int m_numPeopleDisplayed;

	private Page m_page;

	private PeopleDisplayStyle m_peopleDisplay;

	private UserProfile[] m_userProfileList;

	private PeopleRendererWebPartBase.Person[] m_personList;

	private bool m_fOutputSLGenerateScript = true;

	private string m_strSLGenerateScript;

	internal string SLGenerateScript => m_strSLGenerateScript;

	internal bool OutputSLGenerateScript
	{
		get
		{
			return m_fOutputSLGenerateScript;
		}
		set
		{
			m_fOutputSLGenerateScript = value;
		}
	}

	public PeopleDisplayStyle DisplayStyle => m_peopleDisplay;

	public bool DelayUntilPageLoad
	{
		get
		{
			return m_fDelayUntilPageLoad;
		}
		set
		{
			m_fDelayUntilPageLoad = value;
		}
	}

	public PeopleRenderer()
	{
		m_peopleDisplay = new PeopleDisplayStyle();
		m_peopleDisplay.ShowCaption = true;
	}

	public void AttachDataSource(UserProfile[] peopleList)
	{
		m_userProfileList = peopleList;
		m_fPerson = false;
		m_fData = true;
	}

	public void AttachDataSource(PeopleRendererWebPartBase.Person[] peopleList)
	{
		m_personList = peopleList;
		m_fPerson = true;
		m_fData = true;
	}

	public void Initialize(Page page)
	{
		m_page = page;
		CssRegistration.Register("Themable/portal.css");
		ScriptLink.Register(page, "portal.js", false, true);
	}

	public int RenderPeople(string clientID, string clientRenderFunction)
	{
		if (!m_fData)
		{
			return 0;
		}
		m_numPeopleDisplayed = 0;
		m_strSLGenerateScript = CallJavascriptPeopleDisplay(clientID, clientRenderFunction);
		if (m_numPeopleDisplayed > 0 && OutputSLGenerateScript)
		{
			SPPageContentManager.RegisterStartupScript(m_page, GetType(), "PeopleRender_" + clientID, m_strSLGenerateScript);
		}
		return m_numPeopleDisplayed;
	}

	private string CallJavascriptPeopleDisplay(string clientID, string clientRenderFunction)
	{
		StringBuilder stringBuilder = new StringBuilder(1024);
		if (!string.IsNullOrEmpty(clientRenderFunction))
		{
			stringBuilder.Append("\nvar myColleaguesArr = new Array(");
			stringBuilder.Append(GenerateJavascriptPeopleList(clientID));
			stringBuilder.Append(");\n");
			if (m_numPeopleDisplayed > 0)
			{
				stringBuilder.Append(clientRenderFunction);
				stringBuilder.Append("('");
				stringBuilder.Append(clientID + "_div");
				stringBuilder.Append("', myColleaguesArr, ");
				bool flag = m_peopleDisplay == null || m_peopleDisplay.ShowCaption;
				stringBuilder.Append(((m_peopleDisplay == null) ? 1 : m_peopleDisplay.MaxRows).ToString(CultureInfo.InvariantCulture));
				stringBuilder.Append(", ");
				stringBuilder.Append(flag ? "true" : "false");
				stringBuilder.Append(", ");
				stringBuilder.Append(DelayUntilPageLoad ? "true" : "false");
				stringBuilder.Append(");");
			}
		}
		return stringBuilder.ToString();
	}

	private string GenerateJavascriptPeopleList(string clientID)
	{
		StringBuilder stringBuilder = new StringBuilder(1024);
		string resourceFileUrl = ResourceFilePath.GetResourceFileUrl(ResourceFileContext.SharedImage, UserProfileGlobal.PROFILEIMAGE_DEFAULT_SMALL);
		checked
		{
			if (m_fPerson)
			{
				bool flag = true;
				PeopleRendererWebPartBase.Person[] personList = m_personList;
				foreach (PeopleRendererWebPartBase.Person person in personList)
				{
					if (!flag)
					{
						stringBuilder.Append(", ");
					}
					else
					{
						flag = false;
					}
					stringBuilder.Append("new MySite_Person('");
					stringBuilder.Append(WCUtil.EcmaText(person.Name));
					stringBuilder.Append("', '");
					stringBuilder.Append(WCUtil.EcmaText(person.LinkUrl));
					stringBuilder.Append("', ");
					stringBuilder.Append(string.IsNullOrEmpty(person.ImageUrl) ? ("'" + resourceFileUrl + "'") : ("'" + WCUtil.EcmaText(person.ImageUrl) + "'"));
					stringBuilder.Append(", '");
					stringBuilder.Append(WCUtil.EcmaText(person.Group));
					stringBuilder.Append("', '");
					stringBuilder.Append(WCUtil.EcmaText(person.Email));
					stringBuilder.Append("', '");
					stringBuilder.Append(WCUtil.EcmaText(person.SipAddress));
					stringBuilder.Append("', '");
					stringBuilder.Append(WCUtil.EcmaText(clientID));
					stringBuilder.Append("')");
					m_numPeopleDisplayed++;
				}
			}
			else
			{
				bool flag2 = true;
				UserProfile[] userProfileList = m_userProfileList;
				foreach (UserProfile userProfile in userProfileList)
				{
					if (!flag2)
					{
						stringBuilder.Append(",\n");
					}
					else
					{
						flag2 = false;
					}
					string text = (string)userProfile["PictureURL"].Value;
					if (!string.IsNullOrEmpty(text))
					{
						text = UserProfileGlobal.GetSmallThumbnailUrl(text);
					}
					stringBuilder.Append("new MySite_Person('");
					stringBuilder.Append(WCUtil.EcmaText(userProfile.DisplayName));
					stringBuilder.Append("', '");
					stringBuilder.Append(WCUtil.EcmaText(userProfile.PublicUrl.ToString()));
					stringBuilder.Append("', ");
					stringBuilder.Append(string.IsNullOrEmpty(text) ? ("'" + resourceFileUrl + "'") : ("'" + WCUtil.EcmaText(text) + "'"));
					stringBuilder.Append(", null, '");
					stringBuilder.Append(WCUtil.EcmaText((string)userProfile["WorkEmail"].Value));
					stringBuilder.Append("', '");
					stringBuilder.Append(WCUtil.EcmaText((string)userProfile["SPS-SipAddress"].Value));
					stringBuilder.Append("', '");
					stringBuilder.Append(WCUtil.EcmaText(clientID));
					stringBuilder.Append("')");
					m_numPeopleDisplayed++;
				}
			}
			return stringBuilder.ToString();
		}
	}
}
