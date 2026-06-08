using System.Web.UI;
using Microsoft.SharePoint.WebControls;

namespace Microsoft.Office.Project.PWA.CommonControls;

public class SectionDefinition
{
	private readonly SectionLink[] Links;

	private bool _needToDisplay;

	private LinkSection _ctlSection;

	public string SectionID { get; private set; }

	public string SectionTitle { get; private set; }

	public LinkSection SectionControl => _ctlSection;

	public bool IsVisible => _needToDisplay;

	public SectionDefinition(LinkSections linkSections, string sectionID, string sectionTitle, SectionLink[] links)
	{
		_ctlSection = null;
		SectionID = sectionID;
		SectionTitle = sectionTitle;
		Links = links;
		_needToDisplay = false;
		SectionLink[] links2 = Links;
		foreach (SectionLink sectionLink in links2)
		{
			if (sectionLink.IsDisplayed)
			{
				_needToDisplay = true;
				break;
			}
		}
		if (_needToDisplay)
		{
			ref LinkSection ctlSection = ref _ctlSection;
			Control control = ((Control)(object)linkSections).Page.LoadControl(((FeatureLinkSections)linkSections).LinkSectionPath + ((FeatureLinkSections)linkSections).LinkSectionControl);
			ctlSection = (LinkSection)(object)((control is LinkSection) ? control : null);
			((Control)(object)_ctlSection).ID = SectionID;
			_ctlSection.Title = PJUtility.GetLocalizedString(SectionTitle);
			_ctlSection.Description = string.Empty;
			for (int j = 0; j < Links.Length; j++)
			{
				Links[j].CreateSectionLink(this);
			}
		}
	}
}
