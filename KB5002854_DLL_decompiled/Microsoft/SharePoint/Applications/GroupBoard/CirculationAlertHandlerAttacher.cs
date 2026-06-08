namespace Microsoft.SharePoint.Applications.GroupBoard;

internal sealed class CirculationAlertHandlerAttacher : SPItemEventReceiver
{
	public override void ItemAdding(SPItemEventProperties properties)
	{
		RegisterAlert(properties);
	}

	private static void RegisterAlert(SPItemEventProperties properties)
	{
		SPWeb web = properties.Web;
		SPList list = properties.List;
		if (list != null && list.BaseTemplate == SPListTemplateType.Circulation)
		{
			string alertName = "GbwListTemplateType.Circulation";
			string fullName = typeof(CirculationAlertHandler).Assembly.FullName;
			string fullName2 = typeof(CirculationAlertHandler).FullName;
			string alertTemplateName = "CLCustomAlertTemplate";
			CustomAlert customAlert = new CustomAlert();
			customAlert.Register(web, alertName, fullName, fullName2, alertTemplateName, list);
		}
	}
}
