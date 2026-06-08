using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Globalization;
using System.Security.Permissions;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using Microsoft.Office.Server.SocialData;
using Microsoft.Office.Server.UserProfiles;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.Portal.WebControls;

[AspNetHostingPermission(SecurityAction.InheritanceDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
public sealed class ThoughtTagList : CompositeControl
{
	private const int c_showCount = 200;

	private UpdatePanel _upd1;

	private List<string[]> _dt;

	private string _preSelected = string.Empty;

	private UserProfile _userDataOwner;

	private EventHandler _tagSelectedChanged;

	private string _selectedTagID = string.Empty;

	private string _selectedTag = string.Empty;

	private bool _isSortBySize;

	private string _onClientClickScript;

	internal UserProfile UserDataOwner
	{
		set
		{
			_userDataOwner = value;
		}
	}

	internal string SelectedTagID
	{
		get
		{
			return _selectedTagID;
		}
		set
		{
			_selectedTagID = value;
		}
	}

	internal string SelectedTag
	{
		get
		{
			return _selectedTag;
		}
		set
		{
			_selectedTag = value;
		}
	}

	internal bool IsSortBySize
	{
		get
		{
			return _isSortBySize;
		}
		set
		{
			_isSortBySize = value;
		}
	}

	internal string OnClientClickScript
	{
		set
		{
			_onClientClickScript = value;
		}
	}

	internal bool ShowAll { get; set; }

	private LinkButton ShowAllLink { get; set; }

	internal event EventHandler TagSelectedChanged
	{
		add
		{
			_tagSelectedChanged = (EventHandler)Delegate.Combine(_tagSelectedChanged, value);
		}
		remove
		{
			_tagSelectedChanged = (EventHandler)Delegate.Remove(_tagSelectedChanged, value);
		}
	}

	internal event EventHandler ShowAllEventHandler
	{
		add
		{
			ShowAllLink.Click += value;
		}
		remove
		{
			ShowAllLink.Click -= value;
		}
	}

	public ThoughtTagList()
	{
		_upd1 = new UpdatePanel();
		_upd1.RenderMode = UpdatePanelRenderMode.Inline;
		_upd1.UpdateMode = UpdatePanelUpdateMode.Conditional;
		ShowAllLink = new LinkButton();
		ShowAllLink.ID = "ShowAllTagLink";
		ShowAllLink.Text = SPHttpUtility.HtmlEncode(StringResourceManager.GetString((LocStringId)7794));
	}

	internal void UpdateManually()
	{
		SortCreateTagControls();
		_upd1.Update();
	}

	internal void UpdateManuallyForShowAll()
	{
		_dt = GetTags();
		EnsureTagControls();
		UpdateManually();
	}

	private void SortCreateTagControls()
	{
		checked
		{
			if (_isSortBySize)
			{
				_dt.Sort(delegate(string[] a, string[] b)
				{
					int num2 = int.Parse(b[2]) - int.Parse(a[2]);
					return (num2 != 0) ? num2 : string.Compare(a[0], b[0], StringComparison.CurrentCultureIgnoreCase);
				});
			}
			else
			{
				_dt.Sort((string[] a, string[] b) => string.Compare(a[0], b[0], StringComparison.CurrentCultureIgnoreCase));
			}
			ControlCollection controls = _upd1.ContentTemplateContainer.Controls;
			for (int num = 0; num < _dt.Count; num++)
			{
				LinkButton linkButton = (LinkButton)controls[num * 2];
				string[] array = _dt[num];
				linkButton.Text = array[0];
				linkButton.Attributes.Add("TagID", array[1]);
				if (_selectedTagID == array[1])
				{
					linkButton.CssClass = "rank" + array[2] + " ms-socialThoughtTagSelect";
					_preSelected = linkButton.ID;
				}
				else
				{
					linkButton.CssClass = "rank" + array[2] + " ms-socialThoughtTagDefault";
				}
			}
		}
	}

	protected override void OnLoad(EventArgs e)
	{
		base.OnLoad(e);
		if (!Page.IsPostBack)
		{
			try
			{
				_dt = GetTags();
			}
			catch (SqlException)
			{
				Visible = false;
				return;
			}
		}
		EnsureTagControls();
		Controls.Add(_upd1);
		if (!Page.IsPostBack)
		{
			SortCreateTagControls();
		}
	}

	private void EnsureTagControls()
	{
		_upd1.ContentTemplateContainer.Controls.Clear();
		if (_dt == null)
		{
			return;
		}
		if (_dt.Count == 0)
		{
			string text = SPHttpUtility.HtmlEncode(StringResourceManager.GetString((LocStringId)7796));
			Label label = new Label();
			label.Text = text;
			Controls.Add(label);
			return;
		}
		for (int i = 0; i < _dt.Count; i = checked(i + 1))
		{
			LinkButton linkButton = new LinkButton();
			linkButton.Click += lnk_Click;
			linkButton.OnClientClick = _onClientClickScript;
			linkButton.ID = i.ToString(CultureInfo.InvariantCulture);
			_upd1.ContentTemplateContainer.Controls.Add(linkButton);
			_upd1.ContentTemplateContainer.Controls.Add(new LiteralControl("<span class=\"spacer\"> </span>"));
		}
		if (!ShowAll && _dt.Count == 200 && _dt.Count <= GetTotalCount())
		{
			_upd1.ContentTemplateContainer.Controls.Add(new LiteralControl("<br />"));
			_upd1.ContentTemplateContainer.Controls.Add(ShowAllLink);
		}
	}

	private void lnk_Click(object sender, EventArgs e)
	{
		LinkButton linkButton = (LinkButton)sender;
		string selectedTagID = linkButton.Attributes["TagID"];
		if (string.IsNullOrEmpty(_preSelected))
		{
			_selectedTagID = selectedTagID;
			_selectedTag = linkButton.Text;
			_preSelected = linkButton.ID;
		}
		else
		{
			_selectedTagID = selectedTagID;
			_selectedTag = linkButton.Text;
			_preSelected = linkButton.ID;
		}
		OnTagSelectedChanged(new EventArgs());
	}

	internal void ResetSelectionState()
	{
		_selectedTagID = string.Empty;
		_selectedTag = string.Empty;
		_preSelected = string.Empty;
	}

	private void OnTagSelectedChanged(EventArgs e)
	{
		if (_tagSelectedChanged != null)
		{
			_tagSelectedChanged(this, e);
		}
	}

	private List<string[]> GetTags()
	{
		SocialTagManager socialTagManager = new SocialTagManager();
		SocialTerm[] array = new SocialTerm[0];
		array = ((!ShowAll) ? socialTagManager.GetTerms(_userDataOwner, 200) : socialTagManager.GetTerms(_userDataOwner));
		List<string[]> list = new List<string[]>();
		long min = long.MaxValue;
		long max = long.MinValue;
		Array.ForEach(array, delegate(SocialTerm st)
		{
			if (max < st.Count)
			{
				max = st.Count;
			}
			if (min > st.Count)
			{
				min = st.Count;
			}
		});
		for (int num = 0; num < array.Length; num = checked(num + 1))
		{
			list.Add(new string[3]
			{
				array[num].Term.Name,
				array[num].Term.Id.ToString(),
				GetTermRank(array[num], 9u, min, max).ToString(CultureInfo.InvariantCulture)
			});
		}
		return list;
	}

	private int GetTotalCount()
	{
		SocialTagManager socialTagManager = new SocialTagManager();
		return socialTagManager.GetCount(_userDataOwner);
	}

	private static uint GetTermRank(SocialTerm term, uint nMaxRank, long min, long max)
	{
		checked
		{
			if (min == max)
			{
				return 1 + unchecked(nMaxRank / 2);
			}
			uint num = 1 + (uint)((float)(nMaxRank - 1) * (float)(term.Count - min) / (float)(max - min));
			if (SocialDataGlobal.IsQuickTag(term.Term.Name) && num > 1 + unchecked(nMaxRank / 2))
			{
				num = 1 + unchecked(nMaxRank / 2);
			}
			return num;
		}
	}

	protected override object SaveViewState()
	{
		object obj = base.SaveViewState();
		return new object[7] { obj, _selectedTagID, _selectedTag, _preSelected, _dt, _isSortBySize, ShowAll };
	}

	protected override void LoadViewState(object savedState)
	{
		if (savedState != null)
		{
			object[] array = (object[])savedState;
			if (array[0] != null)
			{
				base.LoadViewState(array[0]);
			}
			if (array[1] != null)
			{
				_selectedTagID = (string)array[1];
			}
			if (array[2] != null)
			{
				_selectedTag = (string)array[2];
			}
			if (array[3] != null)
			{
				_preSelected = (string)array[3];
			}
			if (array[4] != null)
			{
				_dt = (List<string[]>)array[4];
			}
			if (array[5] != null)
			{
				_isSortBySize = (bool)array[5];
			}
			if (array[6] != null)
			{
				ShowAll = (bool)array[6];
			}
		}
	}
}
