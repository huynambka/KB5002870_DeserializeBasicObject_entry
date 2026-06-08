using System;

namespace Microsoft.SharePoint.Applications.GroupBoard
{
	// Token: 0x020034B7 RID: 13495
	internal sealed class CirculationAlertHandlerAttacher : SPItemEventReceiver
	{
		// Token: 0x0601F834 RID: 129076 RVA: 0x00AF4086 File Offset: 0x00AF2286
		public override void ItemAdding(SPItemEventProperties properties)
		{
			CirculationAlertHandlerAttacher.RegisterAlert(properties);
		}

		// Token: 0x0601F835 RID: 129077 RVA: 0x00AF4090 File Offset: 0x00AF2290
		private static void RegisterAlert(SPItemEventProperties properties)
		{
			SPWeb web = properties.Web;
			SPList list = properties.List;
			if (list == null || list.BaseTemplate != SPListTemplateType.Circulation)
			{
				return;
			}
			string text = "GbwListTemplateType.Circulation";
			string fullName = typeof(CirculationAlertHandler).Assembly.FullName;
			string fullName2 = typeof(CirculationAlertHandler).FullName;
			string text2 = "CLCustomAlertTemplate";
			CustomAlert customAlert = new CustomAlert();
			customAlert.Register(web, text, fullName, fullName2, text2, list);
		}
	}
}
