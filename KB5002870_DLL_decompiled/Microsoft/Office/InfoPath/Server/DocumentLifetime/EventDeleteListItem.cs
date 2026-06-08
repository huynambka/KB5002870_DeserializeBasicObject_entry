using System.Web;
using Microsoft.Office.InfoPath.Server.Binding;
using Microsoft.Office.InfoPath.Server.Resources;
using Microsoft.Office.InfoPath.Server.SolutionLifetime;
using Microsoft.SharePoint;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.Office.InfoPath.Server.DocumentLifetime;

internal class EventDeleteListItem : Event
{
	private enum Arguments
	{
		ShouldRedirectResponse,
		Unused2,
		Unused3,
		ArgumentCount
	}

	private bool _shouldRedirectResponse;

	internal override int NumberOfArguments => 3;

	internal override EventType Type => EventType.DeleteListItem;

	internal override bool ChangesDocument => false;

	internal EventDeleteListItem()
	{
	}

	protected override bool TryParseArgument(int argumentIndex, string argument)
	{
		if (argumentIndex < 0 || argumentIndex >= NumberOfArguments)
		{
			return false;
		}
		if (argumentIndex == 0)
		{
			_shouldRedirectResponse = argument.Equals("1");
		}
		return true;
	}

	internal override void Play(Document document, BindingServices bindingServices, EventLogProcessor eventLogProcessor)
	{
		IListItemDataProvider listItemDataProvider = document.Solution.DataAdapters.MainQueryAdapter as IListItemDataProvider;
		SPContext currentListItemContext = listItemDataProvider.GetCurrentListItemContext(document);
		SPListItem val = ((currentListItemContext != null) ? currentListItemContext.ListItem : null);
		if (val == null)
		{
			return;
		}
		string redirectUrl = GetRedirectUrl(document, val);
		try
		{
			if (document.ContextSite.WebApplication.RecycleBinEnabled)
			{
				val.Recycle();
			}
			else
			{
				((SPItem)val).Delete();
			}
		}
		catch (SPException)
		{
			document.UserMessages.AddAlert(InfoPathResourceManager.GetString(InfoPathResourceManager.Ids.DeleteListItemFailed));
		}
		document.SetUrlToNavigateOnClose(document.ContextSite, HttpContext.Current, redirectUrl, failInsteadOfIgnoreCrossSiteCall: false);
		document.Close();
		if (_shouldRedirectResponse)
		{
			SPUtility.Redirect(redirectUrl, (SPRedirectFlags)0, HttpContext.Current);
		}
	}

	private static string GetRedirectUrl(Document document, SPListItem item)
	{
		return string.Concat(str2: (item.Folder == null) ? item.ParentList.RootFolder.Url : item.Folder.Url, str0: document.WebUrl, str1: "/");
	}
}
