using System;
using System.Globalization;
using System.IO;
using System.Security;
using System.Security.Permissions;
using System.Text;
using System.Text.RegularExpressions;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Xml;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;
using Microsoft.SharePoint.WebControls;

namespace Microsoft.SharePoint.Publishing.Internal.CodeBehind;

[PermissionSet(SecurityAction.InheritanceDemand, Name = "FullTrust")]
[PermissionSet(SecurityAction.LinkDemand, Name = "FullTrust")]
public abstract class VariationLogsPage : BasePublishingPage, IPostBackEventHandler
{
	internal const string Url = "VariationLogs.aspx";

	protected Literal browserWindowTitle;

	protected Literal pageTitle;

	protected Literal pageDescription;

	protected Literal pageError;

	protected SPGridView variationLogsGridView;

	protected SPDataSource listItemDataSource;

	protected MenuTemplate variationLogMenuTemplate;

	protected MenuItemTemplate variationLogMenuDelete;

	protected override bool RequireSiteAdministrator => true;

	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	protected override void OnInit(EventArgs e)
	{
		((UnsecuredLayoutsPageBase)this).OnInit(e);
		if (SPContext.Current.Site.CompatibilityLevel >= 15)
		{
			string text = VariationsLog.VariationsLogListUrl(SPContext.Current.Site);
			if (!string.IsNullOrEmpty(text))
			{
				SPUtility.Redirect(text, (SPRedirectFlags)0, HttpContext.Current);
			}
			else
			{
				SPUtility.TransferToErrorPage(Resources.GetString("VariationsLogListNotFoundExceptionText"));
			}
		}
		ParameterCollection selectParameters = listItemDataSource.SelectParameters;
		selectParameters.Add("ListName", "Long Running Operation Status");
		listItemDataSource.SelectCommand = string.Format(CultureInfo.InvariantCulture, "<Query><Where><Contains><FieldRef Name=\"{0}\"/><Value Type=\"Text\">{1}</Value></Contains></Where> <OrderBy><FieldRef Name=\"{2}\" Ascending=\"FALSE\"></FieldRef></OrderBy></Query>", new object[3] { "Type_x0020_Of_x0020_Job", "Variation", "Created" });
		if (((Page)(object)this).IsPostBack)
		{
			listItemDataSource.SelectCommand = string.Format(CultureInfo.InvariantCulture, "<Query><Where><Contains><FieldRef Name=\"{0}\"/><Value Type=\"Text\">{1}</Value></Contains></Where></Query>", new object[2] { "Type_x0020_Of_x0020_Job", "Variation" });
		}
	}

	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	public void RaisePostBackEvent(string eventArgument)
	{
		if (!SPUtility.ValidateFormDigest() || !((Control)(object)this).Page.IsPostBack)
		{
			throw new SecurityException(Resources.GetString("ErrorSecurityValidationFailed"));
		}
		CommonUtilities.ConfirmNotNull(eventArgument, "eventArgument");
		string[] array = eventArgument.Split(',');
		if (array == null || array.Length != 2)
		{
			return;
		}
		string text = array[0];
		string s = array[1];
		string text2;
		if ((text2 = text) == null || !(text2 == "delete"))
		{
			return;
		}
		int num = -1;
		try
		{
			num = int.Parse(s, CultureInfo.InvariantCulture);
		}
		catch (FormatException)
		{
			num = -1;
		}
		if (num <= 0)
		{
			return;
		}
		try
		{
			SPList listByUrl = Store.GetListByUrl(((UnsecuredLayoutsPageBase)this).Site.RootWeb, "Long Running Operation Status");
			SPListItem itemById = listByUrl.GetItemById(num);
			((SPItem)itemById).Delete();
		}
		catch (ArgumentException)
		{
			pageError.Text = SPHttpUtility.NoEncode(Resources.GetString("VariationLogDoesNotExist"));
		}
	}

	protected static string GetLogSuccessDetailsHtml(string xmlData)
	{
		if (string.IsNullOrEmpty(xmlData))
		{
			return string.Empty;
		}
		return GetLogDetailsHtml(xmlData, "success");
	}

	protected static string GetLogFailureDetailsHtml(string xmlData)
	{
		if (string.IsNullOrEmpty(xmlData))
		{
			return string.Empty;
		}
		return GetLogDetailsHtml(xmlData, "error");
	}

	private static string GetLogDetailsHtml(string xmlData, string wrapperTag)
	{
		xmlData = xmlData.Replace("&", "&amp;");
		StringBuilder stringBuilder = new StringBuilder();
		using StringReader input = new StringReader(xmlData);
		XmlReaderSettings xmlReaderSettings = new XmlReaderSettings();
		xmlReaderSettings.ConformanceLevel = ConformanceLevel.Auto;
		xmlReaderSettings.IgnoreComments = true;
		xmlReaderSettings.IgnoreWhitespace = true;
		xmlReaderSettings.IgnoreProcessingInstructions = true;
		XmlReader xmlReader = XmlReader.Create(input, xmlReaderSettings);
		stringBuilder.Append("<ul>");
		while (xmlReader.ReadToFollowing(wrapperTag))
		{
			string text = xmlReader.ReadString();
			string text2 = wrapperTag;
			if (xmlReader.NodeType == XmlNodeType.Element && xmlReader.LocalName == "customData")
			{
				text = xmlReader.ReadString();
				text2 = "customData";
			}
			if (xmlReader.NodeType != XmlNodeType.EndElement || !(xmlReader.LocalName == text2))
			{
				continue;
			}
			string text3 = text;
			Regex regex = new Regex("(http|https)\\://[^\\s]+/[^\\s]*", RegexOptions.IgnoreCase);
			MatchCollection matchCollection = regex.Matches(text3);
			foreach (Match item in matchCollection)
			{
				text3 = text3.Replace(item.Value, "<span dir=\"ltr\">" + item.Value + "</span>");
			}
			stringBuilder.Append("<li>");
			stringBuilder.Append(text3);
			stringBuilder.Append("</li>");
		}
		stringBuilder.Append("</ul>");
		return stringBuilder.ToString();
	}

	protected static string GetFormattedWebLocalDate(DateTime dateTimeToFormat)
	{
		SPTimeZone timeZone = SPContext.Current.RegionalSettings.TimeZone;
		DateTime value = timeZone.LocalTimeToUTC(dateTimeToFormat);
		value = DateTime.SpecifyKind(value, DateTimeKind.Utc);
		return SPUtility.FormatDate(SPContext.Current.Web, value, (SPDateFormat)0);
	}
}
