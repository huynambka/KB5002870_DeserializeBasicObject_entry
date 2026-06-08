using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Security.Permissions;
using System.Text.RegularExpressions;
using System.Web;
using System.Web.UI;
using System.Web.UI.HtmlControls;
using System.Web.UI.WebControls;
using Microsoft.Office.Server.SocialData;
using Microsoft.Office.Server.UserProfiles;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;
using Microsoft.SharePoint.WebControls;

namespace Microsoft.SharePoint.Portal.WebControls;

[AspNetHostingPermission(SecurityAction.InheritanceDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
public sealed class ThoughtItemList : WebControl
{
	private UserProfile _userCurrent;

	private UserProfile _userDataOwner;

	private UpdatePanel _upd1;

	private Panel _pnlLoadingArea;

	private Panel _pnlLoadingImage;

	private Repeater _rep1;

	private LinkButton _lnkMore;

	private Label _litMsg;

	private List<ThoughtData> _dt;

	private THOUGHT_VIEWMODE _currentViewMode;

	private int? _showCount = null;

	private DateTime? _modifiedFirst;

	private DateTime? _modifiedLast;

	private string _selectedTagID = "";

	internal string ClientIDOfLoading => _pnlLoadingArea.ClientID;

	internal string ClientIDOfLoadingImage => _pnlLoadingImage.ClientID;

	internal THOUGHT_VIEWMODE CurrentViewMode
	{
		get
		{
			return _currentViewMode;
		}
		set
		{
			_currentViewMode = value;
		}
	}

	internal int? ShowCount
	{
		set
		{
			_showCount = value;
		}
	}

	internal UserProfile UserCurrent
	{
		set
		{
			_userCurrent = value;
		}
	}

	internal UserProfile UserDataOwner
	{
		set
		{
			_userDataOwner = value;
		}
	}

	internal DateTime? ModifiedFirst
	{
		set
		{
			_modifiedFirst = value;
		}
	}

	internal DateTime? ModifiedLast
	{
		set
		{
			_modifiedLast = value;
		}
	}

	internal string SelectedTagID
	{
		set
		{
			_selectedTagID = value;
		}
	}

	internal event EventHandler EventMore
	{
		add
		{
			_lnkMore.Click += value;
		}
		remove
		{
			_lnkMore.Click -= value;
		}
	}

	public ThoughtItemList()
	{
		_upd1 = new UpdatePanel();
		_upd1.UpdateMode = UpdatePanelUpdateMode.Conditional;
		_rep1 = new Repeater();
		_rep1.HeaderTemplate = new ThoughtItemListTemplate(ListItemType.Header);
		_rep1.FooterTemplate = new ThoughtItemListTemplate(ListItemType.Footer);
		_litMsg = new Label();
		_litMsg.Text = string.Empty;
		_lnkMore = new LinkButton();
		_lnkMore.ID = "lnkmore";
		_pnlLoadingImage = new Panel();
		_pnlLoadingImage.CssClass = "loading";
		_pnlLoadingImage.ID = "pnlID";
		_pnlLoadingImage.Style.Add(HtmlTextWriterStyle.Display, "none");
		HtmlImage child = new HtmlImage
		{
			Src = "/_layouts/images/hig_progcircle_loading24.gif"
		};
		_pnlLoadingImage.Controls.Add(child);
		_pnlLoadingArea = new Panel();
		_pnlLoadingArea.ID = "ClearArea";
	}

	protected override void OnInit(EventArgs e)
	{
		base.OnInit(e);
	}

	protected override void OnLoad(EventArgs e)
	{
		if (_userDataOwner == null)
		{
			return;
		}
		SocialScriptSafeFunctionRunnerRegister.RegisterSafeFunctionRunner(Page);
		ScriptLink.RegisterOnDemand(Page, "SocialData.js", false);
		bool flag = _userCurrent == _userDataOwner;
		ThoughtItemListTemplate thoughtItemListTemplate = new ThoughtItemListTemplate(ListItemType.Item);
		if (!flag)
		{
			thoughtItemListTemplate.DeleteEventHandler -= _lnkDel_Click;
			thoughtItemListTemplate.VisbleScopeChangeEventHandler -= private_Changed;
		}
		else
		{
			thoughtItemListTemplate.DeleteEventHandler += _lnkDel_Click;
			thoughtItemListTemplate.VisbleScopeChangeEventHandler += private_Changed;
		}
		_rep1.ItemTemplate = thoughtItemListTemplate;
		_pnlLoadingArea.Controls.Add(_litMsg);
		_pnlLoadingArea.Controls.Add(_rep1);
		_pnlLoadingArea.Controls.Add(_lnkMore);
		_upd1.ContentTemplateContainer.Controls.Add(_pnlLoadingImage);
		_upd1.ContentTemplateContainer.Controls.Add(_pnlLoadingArea);
		Controls.Add(_upd1);
		if (!Page.IsPostBack)
		{
			try
			{
				UpdateManually();
			}
			catch (SqlException)
			{
				Visible = false;
				return;
			}
		}
		base.OnLoad(e);
	}

	internal void UpdateManually()
	{
		bool includePrivate = ((_userCurrent == _userDataOwner) ? true : false);
		checked
		{
			int? num = ((!_showCount.HasValue) ? ((int?)null) : (_showCount + 1));
			switch (CurrentViewMode)
			{
			case THOUGHT_VIEWMODE.ALL:
				_dt = getSocialItemByPeriod(_modifiedFirst.Value, _modifiedLast.Value, includePrivate, num);
				break;
			case THOUGHT_VIEWMODE.TAG:
				_dt = getTaggedItemsByPeriod(_modifiedFirst, _modifiedLast, includePrivate, num);
				break;
			case THOUGHT_VIEWMODE.NOTE:
				_dt = getCommentsByPeriod(_modifiedFirst, _modifiedLast, num);
				break;
			case THOUGHT_VIEWMODE.PRIVATE:
				_dt = getPrivateTaggedItemByPeriod(_modifiedFirst.Value, _modifiedLast.Value, num);
				break;
			case THOUGHT_VIEWMODE.PUBLIC:
				_dt = getSocialItemByPeriod(_modifiedFirst.Value, _modifiedLast.Value, includePrivate: false, num);
				break;
			case THOUGHT_VIEWMODE.NO_SELECTION:
				if (!string.IsNullOrEmpty(_selectedTagID))
				{
					_dt = getSocialItemWithTag(_selectedTagID, includePrivate, num);
				}
				break;
			}
			if (!Page.IsPostBack && _dt.Count == 0)
			{
				if (_userCurrent == _userDataOwner)
				{
					_litMsg.Text = SPHttpUtility.HtmlEncode(StringResourceManager.GetString((LocStringId)7797));
				}
				else
				{
					_litMsg.Text = string.Empty;
				}
			}
			else
			{
				_litMsg.Text = string.Empty;
			}
			if (num.HasValue && _dt.Count == num)
			{
				_dt.RemoveAt(_dt.Count - 1);
				_lnkMore.Text = SPHttpUtility.HtmlEncode(StringResourceManager.GetString((LocStringId)7794));
			}
			else
			{
				_lnkMore.Text = string.Empty;
			}
			ThoughtItemListTemplate thoughtItemListTemplate = (ThoughtItemListTemplate)_rep1.ItemTemplate;
			if (string.IsNullOrEmpty(_selectedTagID) && thoughtItemListTemplate != null)
			{
				thoughtItemListTemplate.IsFilteredByTag = false;
			}
			else
			{
				thoughtItemListTemplate.IsFilteredByTag = true;
			}
			_rep1.DataSource = _dt;
			_rep1.DataBind();
			_upd1.Update();
		}
	}

	private void _lnkDel_Click(object sender, EventArgs e)
	{
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		if (!SPUtility.ValidateFormDigest())
		{
			throw new SPException("FormDigest validation failed.");
		}
		LinkButton linkButton = (LinkButton)sender;
		RepeaterItem repeaterItem = (RepeaterItem)linkButton.Parent.Parent;
		int itemIndex = repeaterItem.ItemIndex;
		ThoughtData data = _dt[itemIndex];
		deleteSocialItem(data);
		_dt.RemoveAt(itemIndex);
		_rep1.DataSource = _dt;
		_rep1.DataBind();
		_upd1.Update();
	}

	private void private_Changed(object sender, EventArgs e)
	{
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		if (!SPUtility.ValidateFormDigest())
		{
			throw new SPException("FormDigest validation failed.");
		}
		CheckBox checkBox = (CheckBox)sender;
		RepeaterItem repeaterItem = (RepeaterItem)checkBox.Parent.Parent;
		int itemIndex = repeaterItem.ItemIndex;
		ThoughtData thoughtData = _dt[itemIndex];
		if (checkBox.Checked)
		{
			thoughtData.IsPrivate = true;
		}
		else
		{
			thoughtData.IsPrivate = false;
		}
		SocialTagManager socialTagManager = new SocialTagManager();
		thoughtData.LastModified = socialTagManager.UpdateTag(new Uri(thoughtData.URL), new Guid(thoughtData.TagID), null, thoughtData.IsPrivate);
		_rep1.DataSource = _dt;
		_rep1.DataBind();
	}

	private static bool deleteSocialItem(ThoughtData data)
	{
		Uri url = new Uri(data.URL);
		switch (data.Kind)
		{
		case SocialItemKind.Tag:
		{
			SocialTagManager socialTagManager = new SocialTagManager();
			Guid termID = new Guid(data.TagID);
			socialTagManager.DeleteTag(url, termID);
			return true;
		}
		case SocialItemKind.Note:
		{
			SocialCommentManager socialCommentManager = new SocialCommentManager();
			long commentID = data.CommentID;
			socialCommentManager.DeleteComment(commentID, fRequireCredential: true);
			return true;
		}
		default:
			return false;
		}
	}

	private List<ThoughtData> getSocialItemByPeriod(DateTime? fromEqual, DateTime? toEqual, bool includePrivate, int? top)
	{
		List<ThoughtData> list = new List<ThoughtData>();
		SocialTagManager socialTagManager = new SocialTagManager();
		SocialTag[] tags = socialTagManager.GetTags(_userDataOwner, 0, 0, includePrivate, fromEqual, toEqual);
		SocialTag[] array = tags;
		foreach (SocialTag st in array)
		{
			ThoughtData item = buildSocialItemFrom(st);
			list.Add(item);
		}
		SocialCommentManager socialCommentManager = new SocialCommentManager();
		SocialComment[] comments = socialCommentManager.GetComments(_userDataOwner, 0, 0, fromEqual, toEqual);
		SocialComment[] array2 = comments;
		foreach (SocialComment sc in array2)
		{
			ThoughtData item2 = buildSocialItemFrom(sc);
			list.Add(item2);
		}
		list.Sort((ThoughtData t1, ThoughtData t2) => DateTime.Compare(t2.LastModified, t1.LastModified));
		if (top.HasValue && list.Count > top.Value)
		{
			list.RemoveRange(top.Value, checked(list.Count - top.Value));
		}
		return list;
	}

	private List<ThoughtData> getPrivateTaggedItemByPeriod(DateTime? fromEqual, DateTime? toEqual, int? top)
	{
		List<ThoughtData> list = new List<ThoughtData>();
		SocialTagManager socialTagManager = new SocialTagManager();
		SocialTag[] tags = socialTagManager.GetTags(_userDataOwner, 0, 0, includePrivate: true, fromEqual, toEqual);
		SocialTag[] array = tags;
		foreach (SocialTag socialTag in array)
		{
			if (socialTag.IsPrivate)
			{
				ThoughtData item = buildSocialItemFrom(socialTag);
				list.Add(item);
			}
		}
		list.Sort((ThoughtData t1, ThoughtData t2) => DateTime.Compare(t2.LastModified, t1.LastModified));
		if (top.HasValue && list.Count > top.Value)
		{
			list.RemoveRange(top.Value, checked(list.Count - top.Value));
		}
		return list;
	}

	private List<ThoughtData> getSocialItemWithTag(string tagID, bool includePrivate, int? top)
	{
		List<ThoughtData> list = new List<ThoughtData>();
		Guid termID = new Guid(tagID);
		SocialTagManager socialTagManager = new SocialTagManager();
		SocialTag[] tags = socialTagManager.GetTags(_userDataOwner, 0, 0, includePrivate, null, null, new Guid(tagID));
		SocialCommentManager socialCommentManager = new SocialCommentManager();
		SocialComment[] comments = socialCommentManager.GetComments(_userDataOwner, termID);
		SocialTag[] array = tags;
		foreach (SocialTag st in array)
		{
			ThoughtData item = buildSocialItemFrom(st);
			list.Add(item);
		}
		SocialComment[] array2 = comments;
		foreach (SocialComment sc in array2)
		{
			ThoughtData item2 = buildSocialItemFrom(sc);
			list.Add(item2);
		}
		list.Sort((ThoughtData t1, ThoughtData t2) => DateTime.Compare(t2.LastModified, t1.LastModified));
		if (top.HasValue && list.Count > top.Value)
		{
			list.RemoveRange(top.Value, checked(list.Count - top.Value));
		}
		return list;
	}

	private List<ThoughtData> getTaggedItemsByPeriod(DateTime? fromEqual, DateTime? toEqual, bool includePrivate, int? top)
	{
		SocialTagManager socialTagManager = new SocialTagManager();
		SocialTag[] tags = socialTagManager.GetTags(_userDataOwner, 0, 0, includePrivate, fromEqual, toEqual);
		List<ThoughtData> list = new List<ThoughtData>();
		SocialTag[] array = tags;
		foreach (SocialTag st in array)
		{
			ThoughtData item = buildSocialItemFrom(st);
			list.Add(item);
		}
		list.Sort((ThoughtData t1, ThoughtData t2) => DateTime.Compare(t2.LastModified, t1.LastModified));
		if (top.HasValue && list.Count > top.Value)
		{
			list.RemoveRange(top.Value, checked(list.Count - top.Value));
		}
		return list;
	}

	private List<ThoughtData> getCommentsByPeriod(DateTime? fromEqual, DateTime? toEqual, int? top)
	{
		List<ThoughtData> list = new List<ThoughtData>();
		SocialCommentManager socialCommentManager = new SocialCommentManager();
		SocialComment[] comments = socialCommentManager.GetComments(_userDataOwner, top.HasValue ? top.Value : 0, 0, fromEqual, toEqual);
		SocialComment[] array = comments;
		foreach (SocialComment sc in array)
		{
			ThoughtData item = buildSocialItemFrom(sc);
			list.Add(item);
		}
		return list;
	}

	private static string getPlainTextFromComment(string targetStr)
	{
		Regex regex = new Regex("<.*?>", RegexOptions.Singleline);
		if (!string.IsNullOrEmpty(targetStr))
		{
			return regex.Replace(targetStr, "");
		}
		return string.Empty;
	}

	private static ThoughtData buildSocialItemFrom(SocialTag st)
	{
		ThoughtData thoughtData = new ThoughtData();
		thoughtData.Kind = SocialItemKind.Tag;
		thoughtData.TagID = st.Term.Id.ToString();
		thoughtData.Tag = st.Term.Name;
		thoughtData.Title = (string.IsNullOrEmpty(st.Title) ? st.Url.ToString() : st.Title);
		thoughtData.URL = st.Url.AbsoluteUri;
		thoughtData.LastModified = st.LastModifiedTime;
		thoughtData.IsPrivate = st.IsPrivate;
		return thoughtData;
	}

	private static ThoughtData buildSocialItemFrom(SocialComment sc)
	{
		ThoughtData thoughtData = new ThoughtData();
		thoughtData.Kind = SocialItemKind.Note;
		thoughtData.LastModified = sc.LastModifiedTime;
		thoughtData.Title = (string.IsNullOrEmpty(sc.Title) ? sc.Url.AbsoluteUri : sc.Title);
		thoughtData.URL = sc.Url.AbsoluteUri;
		thoughtData.Note = getPlainTextFromComment(sc.Comment);
		thoughtData.CommentID = sc.CommentID;
		thoughtData.IsPrivate = false;
		return thoughtData;
	}

	protected override object SaveViewState()
	{
		object obj = base.SaveViewState();
		return new object[2] { obj, _dt };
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
				_dt = (List<ThoughtData>)array[1];
				_rep1.DataSource = _dt;
			}
		}
	}
}
