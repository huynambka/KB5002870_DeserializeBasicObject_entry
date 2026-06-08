using System;
using System.Collections;
using System.Globalization;
using System.Web.Services;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.SoapServer;

internal class AlertsImpl : SPBaseImpl, IAlerts
{
	public AlertsImpl(WebService webService)
		: base(webService)
	{
	}

	public AlertInfo GetAlerts()
	{
		//IL_00f5: Unknown result type (might be due to invalid IL or missing references)
		//IL_00fc: Expected O, but got Unknown
		//IL_0171: Unknown result type (might be due to invalid IL or missing references)
		//IL_022e: Unknown result type (might be due to invalid IL or missing references)
		//IL_029e: Unknown result type (might be due to invalid IL or missing references)
		SPUtility.EnsureAuthentication(base.Web);
		AlertInfo result = default(AlertInfo);
		SPUser currentUser = base.Web.CurrentUser;
		SPAlertCollection alerts = currentUser.Alerts;
		IEnumerator enumerator = ((IEnumerable)alerts).GetEnumerator();
		result.CurrentUser = ((SPPrincipal)currentUser).Name;
		result.AlertServerName = base.Site.HostName;
		result.AlertWebTitle = base.Web.Title;
		result.AlertServerUrl = base.Web.Url;
		result.AlertServerType = "STS";
		result.AlertWebId = base.Web.ID.ToString();
		result.AlertsManagementUrl = SPUtility.GetWebLayoutsFolder(base.Web) + "MySubs.aspx";
		result.NewAlertUrl = SPUtility.GetWebLayoutsFolder(base.Web) + "SubChoos.aspx";
		result.Alerts = new Alert[((SPBaseCollection)alerts).Count];
		int num = 0;
		while (enumerator.MoveNext())
		{
			SPAlert val = (SPAlert)enumerator.Current;
			result.Alerts[num].Id = val.ID.ToString("B", CultureInfo.InvariantCulture).ToUpper(CultureInfo.InvariantCulture);
			result.Alerts[num].Active = true;
			result.Alerts[num].Title = val.Title;
			result.Alerts[num].EventType = ((object)val.EventType).ToString();
			result.Alerts[num].AlertForUrl = base.Web.Url + "/" + val.ListUrl;
			result.Alerts[num].EditAlertUrl = SPUtility.GetWebLayoutsFolder(base.Web) + "SubEdit.aspx?Alert=" + result.Alerts[num].Id + "&List=" + val.ListID.ToString("B").ToUpper();
			if ((int)val.AlertType != 0)
			{
				ref Alert reference = ref result.Alerts[num];
				reference.EditAlertUrl = reference.EditAlertUrl + "&ID=" + val.ItemID;
				ref Alert reference2 = ref result.Alerts[num];
				reference2.AlertForUrl = reference2.AlertForUrl + "?ID=" + val.ItemID;
			}
			EmailChannel emailChannel = new EmailChannel();
			emailChannel.Frequency = ((object)val.AlertFrequency).ToString();
			emailChannel.Address = currentUser.Email;
			result.Alerts[num].DeliveryChannels = new DeliveryChannel[1];
			result.Alerts[num].DeliveryChannels[0] = emailChannel;
			num++;
		}
		return result;
	}

	public DeleteFailure[] DeleteAlerts(string[] IDs)
	{
		SPUtility.EnsureAuthentication(base.Web);
		SPUser currentUser = base.Web.CurrentUser;
		SPAlertCollection alerts = currentUser.Alerts;
		ArrayList arrayList = new ArrayList();
		int num = 0;
		foreach (string text in IDs)
		{
			try
			{
				alerts.Delete(new Guid(text));
			}
			catch (Exception ex)
			{
				if (!(ex is ArgumentException) && !(ex is FormatException))
				{
					DeleteFailure deleteFailure = new DeleteFailure
					{
						ID = text
					};
					if (ex is UnauthorizedAccessException)
					{
						deleteFailure.Error = ErrorType.AccessDenied;
					}
					else
					{
						deleteFailure.Error = ErrorType.ServerError;
					}
					arrayList.Add(deleteFailure);
				}
				Globals.DebugWrite2Log(ex);
				num++;
				if (num >= 20)
				{
					arrayList.Add(new DeleteFailure
					{
						Error = ErrorType.TooManyErrors
					});
					break;
				}
			}
		}
		DeleteFailure[] array = new DeleteFailure[arrayList.Count];
		int num2 = 0;
		foreach (DeleteFailure item in arrayList)
		{
			array[num2] = item;
			num2++;
		}
		return array;
	}
}
