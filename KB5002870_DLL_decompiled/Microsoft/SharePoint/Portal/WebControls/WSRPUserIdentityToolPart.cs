using System.Web.UI;
using System.Web.UI.WebControls;
using System.Web.UI.WebControls.WebParts;
using Microsoft.SharePoint.Utilities;
using Microsoft.SharePoint.WebPartPages;

namespace Microsoft.SharePoint.Portal.WebControls;

internal class WSRPUserIdentityToolPart : ToolPart
{
	private const string InitializedKey = "WSRP:Initialized";

	private RadioButton anonymousRadioButton;

	private RadioButton currentUserNameRadioButton;

	private bool Initialized
	{
		get
		{
			object obj = ((Control)(object)this).ViewState["WSRP:Initialized"];
			if (obj == null)
			{
				obj = false;
				((Control)(object)this).ViewState.Add("WSRP:Initialized", obj);
			}
			return (bool)obj;
		}
		set
		{
			((Control)(object)this).ViewState.Add("WSRP:Initialized", value);
		}
	}

	internal WSRPUserIdentityToolPart()
	{
		((Part)(object)this).Title = WSRPDisplayStrings.UserIdentification;
	}

	protected override void CreateChildControls()
	{
		AddRadioButton(ref anonymousRadioButton, WSRPDisplayStrings.Anonymous);
		AddRadioButton(ref currentUserNameRadioButton, WSRPDisplayStrings.CurrentUserName);
		if (!Initialized)
		{
			WSRPConsumerWebPart wSRPConsumerWebPart = ((ToolPart)this).ParentToolPane.SelectedWebPart as WSRPConsumerWebPart;
			if (wSRPConsumerWebPart.IsAnonymous)
			{
				anonymousRadioButton.Checked = true;
			}
			else
			{
				currentUserNameRadioButton.Checked = true;
			}
			Initialized = true;
		}
	}

	public override void ApplyChanges()
	{
		WSRPConsumerWebPart wSRPConsumerWebPart = ((ToolPart)this).ParentToolPane.SelectedWebPart as WSRPConsumerWebPart;
		wSRPConsumerWebPart.IsAnonymous = anonymousRadioButton.Checked;
	}

	private void AddLineBreak()
	{
		AddLineBreaks(1);
	}

	private void AddLineBreaks(int count)
	{
		for (int i = 0; i < count; i = checked(i + 1))
		{
			((Control)(object)this).Controls.Add(new LiteralControl(HtmlConstants.BRTag));
		}
	}

	private void AddRadioButton(ref RadioButton radioButton, string label)
	{
		radioButton = new RadioButton();
		radioButton.GroupName = "userIdentityRadioButtons";
		radioButton.Text = SPHttpUtility.HtmlEncode(label);
		((Control)(object)this).Controls.Add(radioButton);
		AddLineBreak();
	}
}
